using FluentValidation;
using MorgueManager.Core.DTOs;
using System.Text.RegularExpressions;

namespace MorgueManager.Core.Validators
{
    /// <summary>
    /// Validator for CreateStorageRequest - validates storage creation data
    /// </summary>
    public class CreateStorageRequestValidator : AbstractValidator<CreateStorageRequest>
    {
        public CreateStorageRequestValidator()
        {
            RuleFor(x => x.LocationCode)
                .NotEmpty().WithMessage("Mã vị trí không được để trống")
                .MinimumLength(2).WithMessage("Mã vị trí phải có ít nhất 2 ký tự")
                .MaximumLength(20).WithMessage("Mã vị trí không được vượt quá 20 ký tự")
                .Must(BeValidLocationCode).WithMessage("Mã vị trí chỉ được chứa chữ cái, số và dấu gạch ngang");

            RuleFor(x => x.Zone)
                .InclusiveBetween(0, 1).WithMessage("Khu vực phải là 0 (A) hoặc 1 (B)");

            RuleFor(x => x.DeadlineDays)
                .InclusiveBetween(1, 365).WithMessage("Số ngày hạn lưu trữ phải từ 1 đến 365")
                .When(x => x.DeadlineDays.HasValue);
        }

        private bool BeValidLocationCode(string? code)
        {
            if (string.IsNullOrEmpty(code)) return false;
            return Regex.IsMatch(code, @"^[A-Za-z0-9\-]+$");
        }
    }

    /// <summary>
    /// Validator for UpdateStorageRequest
    /// </summary>
    public class UpdateStorageRequestValidator : AbstractValidator<UpdateStorageRequest>
    {
        public UpdateStorageRequestValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("ID không hợp lệ");

            RuleFor(x => x.LocationCode)
                .NotEmpty().WithMessage("Mã vị trí không được để trống")
                .MinimumLength(2).WithMessage("Mã vị trí phải có ít nhất 2 ký tự")
                .MaximumLength(20).WithMessage("Mã vị trí không được vượt quá 20 ký tự")
                .Must(BeValidLocationCode).WithMessage("Mã vị trí chỉ được chứa chữ cái, số và dấu gạch ngang");

            RuleFor(x => x.Zone)
                .InclusiveBetween(0, 1).WithMessage("Khu vực phải là 0 (A) hoặc 1 (B)");

            RuleFor(x => x.DeadlineDays)
                .InclusiveBetween(1, 365).WithMessage("Số ngày hạn lưu trữ phải từ 1 đến 365")
                .When(x => x.DeadlineDays.HasValue);
        }

        private bool BeValidLocationCode(string? code)
        {
            if (string.IsNullOrEmpty(code)) return false;
            return Regex.IsMatch(code, @"^[A-Za-z0-9\-]+$");
        }
    }

    /// <summary>
    /// Validator for UpdateSettingRequest
    /// </summary>
    public class UpdateSettingRequestValidator : AbstractValidator<UpdateSettingRequest>
    {
        private static readonly string[] ValidKeys = new[]
        {
            "OrgName", "OrgAddress", "OrgPhone", "OrgEmail",
            "PricePerDay", "WarningThreshold", "CriticalThreshold",
            "BackupPath", "EnableAutoBackup"
        };

        public UpdateSettingRequestValidator()
        {
            RuleFor(x => x.Key)
                .NotEmpty().WithMessage("Khóa cấu hình không được để trống")
                .MaximumLength(100).WithMessage("Khóa cấu hình không hợp lệ")
                .Must(BeValidKey).WithMessage("Khóa cấu hình không được phép");

            RuleFor(x => x.Value)
                .NotNull().WithMessage("Giá trị không được null")
                .MaximumLength(2000).WithMessage("Giá trị không được vượt quá 2000 ký tự");
        }

        private bool BeValidKey(string? key)
        {
            if (string.IsNullOrEmpty(key)) return false;
            return Array.Exists(ValidKeys, k => k.Equals(key, StringComparison.OrdinalIgnoreCase));
        }
    }
}
