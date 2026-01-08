using FluentValidation;
using MorgueManager.Core.DTOs;
using System;
using System.Text.RegularExpressions;

namespace MorgueManager.Core.Validators
{
    /// <summary>
    /// Validator for CreateCorpseRequest - validates corpse reception data
    /// </summary>
    public class CreateCorpseRequestValidator : AbstractValidator<CreateCorpseRequest>
    {
        public CreateCorpseRequestValidator()
        {
            // === THÔNG TIN BẮT BUỘC ===
            
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Họ và tên không được để trống")
                .MaximumLength(200).WithMessage("Họ và tên không được vượt quá 200 ký tự")
                ;

            // StorageId là tùy chọn - có thể để trống nếu chưa xếp ngăn
            RuleFor(x => x.StorageId)
                .GreaterThan(0).WithMessage("Ngăn lưu trữ không hợp lệ")
                .When(x => x.StorageId.HasValue);

            RuleFor(x => x.ReceptionTime)
                .NotEmpty().WithMessage("Thời gian tiếp nhận không được để trống")
                ;

            // === THÔNG TIN TÙY CHỌN ===
            
            RuleFor(x => x.IdentityNumber)
                .MaximumLength(20).WithMessage("Số CCCD không được vượt quá 20 ký tự")
                .When(x => !string.IsNullOrEmpty(x.IdentityNumber))
                ;

            RuleFor(x => x.Age)
                .InclusiveBetween(0, 150).WithMessage("Tuổi phải từ 0 đến 150")
                .When(x => x.Age.HasValue);

            RuleFor(x => x.DeathTime)
                .LessThanOrEqualTo(x => x.ReceptionTime).WithMessage("Thời gian tử vong phải trước hoặc bằng thời gian tiếp nhận")
                .When(x => x.DeathTime.HasValue && x.ReceptionTime != default);

            // === THÔNG TIN Y TẾ ===
            
            RuleFor(x => x.CauseOfDeath)
                .MaximumLength(500).WithMessage("Nguyên nhân tử vong không được vượt quá 500 ký tự")
                .When(x => !string.IsNullOrEmpty(x.CauseOfDeath));

            RuleFor(x => x.HealthTags)
                .MaximumLength(500).WithMessage("Cảnh báo y tế không được vượt quá 500 ký tự")
                .When(x => !string.IsNullOrEmpty(x.HealthTags));

            RuleFor(x => x.Notes)
                .MaximumLength(2000).WithMessage("Ghi chú không được vượt quá 2000 ký tự")
                .When(x => !string.IsNullOrEmpty(x.Notes));

            // === THÔNG TIN THÂN NHÂN ===
            
            RuleFor(x => x.RelativeName)
                .MaximumLength(200).WithMessage("Tên thân nhân không được vượt quá 200 ký tự")
                .When(x => !string.IsNullOrEmpty(x.RelativeName));

            RuleFor(x => x.RelativePhone)
                .MaximumLength(20).WithMessage("Số điện thoại không được vượt quá 20 ký tự")
                .When(x => !string.IsNullOrEmpty(x.RelativePhone))
                ;

            RuleFor(x => x.RelativeAddress)
                .MaximumLength(500).WithMessage("Địa chỉ không được vượt quá 500 ký tự")
                .When(x => !string.IsNullOrEmpty(x.RelativeAddress));

            // === TÀI SẢN ===
            
            RuleFor(x => x.PersonalBelongings)
                .MaximumLength(1000).WithMessage("Thông tin tài sản không được vượt quá 1000 ký tự")
                .When(x => !string.IsNullOrEmpty(x.PersonalBelongings));

            // === FILE PATH / IMAGE ===
            // ImagePath có thể là đường dẫn file hoặc base64 data URI
            // Base64 data URI có thể rất dài nên không giới hạn độ dài
            RuleFor(x => x.ImagePath)
                .Must(BeValidImagePath).WithMessage("Đường dẫn ảnh không hợp lệ")
                .When(x => !string.IsNullOrEmpty(x.ImagePath));
        }

        /// <summary>
        /// Validate image path - accepts file paths or base64 data URIs
        /// </summary>
        private bool BeValidImagePath(string? imagePath)
        {
            if (string.IsNullOrEmpty(imagePath))
                return true;

            // Accept base64 data URIs (from camera/gallery in MAUI)
            if (imagePath.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase))
                return true;

            // Accept relative file paths
            if (!imagePath.Contains("..") && !imagePath.Contains("<") && !imagePath.Contains(">"))
                return true;

            // Accept absolute file paths on Windows
            if (imagePath.Length >= 3 && char.IsLetter(imagePath[0]) && imagePath[1] == ':')
                return true;

            // Accept Unix-style paths
            if (imagePath.StartsWith("/"))
                return true;

            return false;
        }
    }
}
