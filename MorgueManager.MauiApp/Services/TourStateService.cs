using MorgueManager.Core.DTOs;
using System;
using System.Collections.Generic;

namespace MorgueManager.MauiApp.Services
{
    /// <summary>
    /// Service quản lý state của Product Tour trong Blazor app
    /// </summary>
    public class TourStateService
    {
        private TourDto? _currentTour;
        private int _currentStepIndex = 0;
        private bool _isTourActive = false;
        private string _currentModule = string.Empty;

        // Events để notify components khi state thay đổi
        public event Action? OnTourStateChanged;
        public event Action<int>? OnStepChanged;
        public event Action? OnTourCompleted;
        public event Action? OnTourSkipped;

        // Properties
        public TourDto? CurrentTour => _currentTour;
        public int CurrentStepIndex => _currentStepIndex;
        public bool IsTourActive => _isTourActive;
        public string CurrentModule => _currentModule;
        
        public TourStepDto? CurrentStep => _currentTour != null && 
                                           _currentStepIndex >= 0 && 
                                           _currentStepIndex < _currentTour.Steps.Count
            ? _currentTour.Steps[_currentStepIndex]
            : null;

        public bool IsFirstStep => _currentStepIndex == 0;
        public bool IsLastStep => _currentTour != null && _currentStepIndex == _currentTour.Steps.Count - 1;

        /// <summary>
        /// Bắt đầu tour với configuration
        /// </summary>
        public void StartTour(TourDto tour, int startStep = 0)
        {
            _currentTour = tour;
            _currentModule = tour.ModuleName;
            _currentStepIndex = Math.Max(0, Math.Min(startStep, tour.Steps.Count - 1));
            _isTourActive = true;

            NotifyStateChanged();
            NotifyStepChanged();
        }

        /// <summary>
        /// Chuyển đến step tiếp theo
        /// </summary>
        public bool NextStep()
        {
            if (_currentTour == null || IsLastStep)
                return false;

            _currentStepIndex++;
            NotifyStepChanged();
            return true;
        }

        /// <summary>
        /// Quay lại step trước
        /// </summary>
        public bool PreviousStep()
        {
            if (_currentTour == null || IsFirstStep)
                return false;

            _currentStepIndex--;
            NotifyStepChanged();
            return true;
        }

        /// <summary>
        /// Chuyển đến step cụ thể
        /// </summary>
        public bool GoToStep(int stepIndex)
        {
            if (_currentTour == null || stepIndex < 0 || stepIndex >= _currentTour.Steps.Count)
                return false;

            _currentStepIndex = stepIndex;
            NotifyStepChanged();
            return true;
        }

        /// <summary>
        /// Hoàn thành tour
        /// </summary>
        public void CompleteTour()
        {
            _isTourActive = false;
            OnTourCompleted?.Invoke();
            ResetTour();
        }

        /// <summary>
        /// Skip tour
        /// </summary>
        public void SkipTour()
        {
            _isTourActive = false;
            OnTourSkipped?.Invoke();
            ResetTour();
        }

        /// <summary>
        /// Reset tour state
        /// </summary>
        public void ResetTour()
        {
            _currentTour = null;
            _currentStepIndex = 0;
            _isTourActive = false;
            _currentModule = string.Empty;
            NotifyStateChanged();
        }

        /// <summary>
        /// Pause tour (tạm dừng)
        /// </summary>
        public void PauseTour()
        {
            _isTourActive = false;
            NotifyStateChanged();
        }

        /// <summary>
        /// Resume tour
        /// </summary>
        public void ResumeTour()
        {
            if (_currentTour != null)
            {
                _isTourActive = true;
                NotifyStateChanged();
            }
        }

        private void NotifyStateChanged()
        {
            OnTourStateChanged?.Invoke();
        }

        private void NotifyStepChanged()
        {
            NotifyStateChanged();
            OnStepChanged?.Invoke(_currentStepIndex);
        }
    }
}
