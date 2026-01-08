// Product Tour JavaScript Helper Functions

window.TourHelper = {
    /**
     * Scroll to element smoothly
     * @param {string} elementId - ID của element cần scroll tới
     */
    scrollToElement: function(elementId) {
        const element = document.getElementById(elementId);
        if (element) {
            element.scrollIntoView({ 
                behavior: 'smooth', 
                block: 'center',
                inline: 'center'
            });
            return true;
        }
        return false;
    },

    /**
     * Get element position and dimensions
     * @param {string} elementId - ID của element
     * @returns {object} Position object with top, left, width, height
     */
    getElementPosition: function(elementId) {
        const element = document.getElementById(elementId);
        if (!element) {
            console.warn(`Element with ID "${elementId}" not found`);
            return null;
        }

        const rect = element.getBoundingClientRect();
        return {
            top: rect.top,
            left: rect.left,
            right: rect.right,
            bottom: rect.bottom,
            width: rect.width,
            height: rect.height,
            centerX: rect.left + rect.width / 2,
            centerY: rect.top + rect.height / 2
        };
    },

    /**
     * Calculate optimal popover position
     * @param {object} targetPosition - Position của target element
     * @param {string} preferredPosition - Vị trí ưu tiên (top, bottom, left, right)
     * @param {number} popoverWidth - Width của popover
     * @param {number} popoverHeight - Height của popover
     * @returns {object} Calculated position with top, left and actual position
     */
    calculatePopoverPosition: function(targetPosition, preferredPosition, popoverWidth, popoverHeight) {
        if (!targetPosition) return null;

        const padding = 20; // Khoảng cách giữa target và popover
        const viewportWidth = window.innerWidth;
        const viewportHeight = window.innerHeight;

        let position = { top: 0, left: 0, placement: preferredPosition };

        // Calculate based on preferred position
        switch (preferredPosition) {
            case 'top':
                position.top = targetPosition.top - popoverHeight - padding;
                position.left = targetPosition.centerX - (popoverWidth / 2);
                break;
            case 'bottom':
                position.top = targetPosition.bottom + padding;
                position.left = targetPosition.centerX - (popoverWidth / 2);
                break;
            case 'left':
                position.top = targetPosition.centerY - (popoverHeight / 2);
                position.left = targetPosition.left - popoverWidth - padding;
                break;
            case 'right':
                position.top = targetPosition.centerY - (popoverHeight / 2);
                position.left = targetPosition.right + padding;
                break;
            case 'center':
                position.top = (viewportHeight / 2) - (popoverHeight / 2);
                position.left = (viewportWidth / 2) - (popoverWidth / 2);
                return position;
        }

        // Auto-adjust if out of viewport
        if (position.top < 20) {
            position.top = targetPosition.bottom + padding;
            position.placement = 'bottom';
        }
        if (position.top + popoverHeight > viewportHeight - 20) {
            position.top = targetPosition.top - popoverHeight - padding;
            position.placement = 'top';
        }
        if (position.left < 20) {
            position.left = 20;
        }
        if (position.left + popoverWidth > viewportWidth - 20) {
            position.left = viewportWidth - popoverWidth - 20;
        }

        return position;
    },

    /**
     * Add spotlight/highlight effect to element
     * @param {string} elementId - ID của element
     */
    highlightElement: function(elementId) {
        const element = document.getElementById(elementId);
        if (element) {
            element.classList.add('tour-spotlight', 'tour-active-element');
            
            // Scroll to element
            this.scrollToElement(elementId);
            
            return true;
        }
        return false;
    },

    /**
     * Remove spotlight/highlight effect
     * @param {string} elementId - ID của element
     */
    removeHighlight: function(elementId) {
        if (elementId) {
            const element = document.getElementById(elementId);
            if (element) {
                element.classList.remove('tour-spotlight', 'tour-active-element');
            }
        } else {
            // Remove from all elements
            document.querySelectorAll('.tour-spotlight').forEach(el => {
                el.classList.remove('tour-spotlight', 'tour-active-element');
            });
        }
    },

    /**
     * Lock body scroll (prevent scroll khi tour active)
     */
    lockScroll: function() {
        document.body.style.overflow = 'hidden';
    },

    /**
     * Unlock body scroll
     */
    unlockScroll: function() {
        document.body.style.overflow = '';
    },

    /**
     * Check if element exists and is visible
     * @param {string} elementId - ID của element
     * @returns {boolean}
     */
    isElementVisible: function(elementId) {
        const element = document.getElementById(elementId);
        if (!element) return false;

        const rect = element.getBoundingClientRect();
        return (
            rect.top >= 0 &&
            rect.left >= 0 &&
            rect.bottom <= window.innerHeight &&
            rect.right <= window.innerWidth
        );
    },

    /**
     * Add keyboard event listener
     * @param {function} callback - Callback function nhận keyCode
     */
    addKeyboardListener: function(dotNetHelper, methodName) {
        const handler = function(e) {
            dotNetHelper.invokeMethodAsync(methodName, e.key, e.keyCode);
        };
        
        document.addEventListener('keydown', handler);
        
        // Return cleanup function
        return {
            dispose: function() {
                document.removeEventListener('keydown', handler);
            }
        };
    },

    /**
     * Focus trap - trap focus inside tour popover
     * @param {string} popoverId - ID của popover
     */
    trapFocus: function(popoverId) {
        const popover = document.getElementById(popoverId);
        if (!popover) return;

        const focusableElements = popover.querySelectorAll(
            'button, [href], input, select, textarea, [tabindex]:not([tabindex="-1"])'
        );

        if (focusableElements.length === 0) return;

        const firstElement = focusableElements[0];
        const lastElement = focusableElements[focusableElements.length - 1];

        popover.addEventListener('keydown', function(e) {
            if (e.key !== 'Tab') return;

            if (e.shiftKey) {
                if (document.activeElement === firstElement) {
                    lastElement.focus();
                    e.preventDefault();
                }
            } else {
                if (document.activeElement === lastElement) {
                    firstElement.focus();
                    e.preventDefault();
                }
            }
        });

        // Focus first element
        firstElement.focus();
    },

    /**
     * Animate element with CSS animation
     * @param {string} elementId - ID của element
     * @param {string} animationClass - CSS animation class
     * @param {number} duration - Duration in ms
     */
    animateElement: function(elementId, animationClass, duration = 600) {
        const element = document.getElementById(elementId);
        if (!element) return;

        element.classList.add(animationClass);
        
        setTimeout(() => {
            element.classList.remove(animationClass);
        }, duration);
    },

    /**
     * Get viewport dimensions
     * @returns {object} Width and height of viewport
     */
    getViewportSize: function() {
        return {
            width: window.innerWidth,
            height: window.innerHeight
        };
    },

    /**
     * Save tour state to localStorage
     * @param {string} key - Storage key
     * @param {object} data - Data to save
     */
    saveToLocalStorage: function(key, data) {
        try {
            localStorage.setItem(key, JSON.stringify(data));
            return true;
        } catch (e) {
            console.error('Failed to save to localStorage:', e);
            return false;
        }
    },

    /**
     * Load tour state from localStorage
     * @param {string} key - Storage key
     * @returns {object} Saved data or null
     */
    loadFromLocalStorage: function(key) {
        try {
            const data = localStorage.getItem(key);
            return data ? JSON.parse(data) : null;
        } catch (e) {
            console.error('Failed to load from localStorage:', e);
            return null;
        }
    },

    /**
     * Clear tour state from localStorage
     * @param {string} key - Storage key
     */
    clearFromLocalStorage: function(key) {
        try {
            localStorage.removeItem(key);
            return true;
        } catch (e) {
            console.error('Failed to clear localStorage:', e);
            return false;
        }
    },

    /**
     * Create overlay element programmatically
     */
    createOverlay: function() {
        let overlay = document.getElementById('tour-overlay');
        if (!overlay) {
            overlay = document.createElement('div');
            overlay.id = 'tour-overlay';
            overlay.className = 'tour-overlay';
            document.body.appendChild(overlay);
        }
        return overlay;
    },

    /**
     * Remove overlay element
     */
    removeOverlay: function() {
        const overlay = document.getElementById('tour-overlay');
        if (overlay) {
            overlay.remove();
        }
    },

    /**
     * Initialize tour system
     */
    initialize: function() {
        console.log('Product Tour Helper initialized');
        return true;
    }
};

// Auto-initialize on load
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', function() {
        window.TourHelper.initialize();
    });
} else {
    window.TourHelper.initialize();
}
