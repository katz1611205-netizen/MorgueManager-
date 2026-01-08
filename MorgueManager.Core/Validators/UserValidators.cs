using FluentValidation;
using MorgueManager.Core.DTOs;
using System.Text.RegularExpressions;

namespace MorgueManager.Core.Validators
{
    /// <summary>
    /// Validator for CreateUserRequest - validates user creation data
    /// </summary>
    public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
    {
        public CreateUserRequestValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Tên đăng nhập không được để trống")
                .MinimumLength(3).WithMessage("Tên đăng nhập phải có ít nhất 3 ký tự")
                .MaximumLength(50).WithMessage("Tên đăng nhập không được vượt quá 50 ký tự")
                .Must(BeValidUsername).WithMessage("Tên đăng nhập chỉ được chứa chữ cái, số và dấu gạch dưới");

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Họ và tên không được để trống")
                .MinimumLength(2).WithMessage("Họ và tên phải có ít nhất 2 ký tự")
                .MaximumLength(200).WithMessage("Họ và tên không được vượt quá 200 ký tự")
                .Must(BeValidName).WithMessage("Họ và tên chứa ký tự không hợp lệ");

            RuleFor(x => x.Role)
                .IsInEnum().WithMessage("Vai trò không hợp lệ");
        }

        /// <summary>
        /// Validate username contains only alphanumeric and underscore
        /// </summary>
        private bool BeValidUsername(string? username)
        {
            if (string.IsNullOrEmpty(username)) return false;
            return Regex.IsMatch(username, @"^[a-zA-Z0-9_]+$");
        }

        /// <summary>
        /// Validate name contains only valid characters
        /// </summary>
        private bool BeValidName(string? name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            return Regex.IsMatch(name, @"^[\p{L}\s\-\.]+$");
        }
    }

    /// <summary>
    /// Validator for LoginRequest
    /// </summary>
    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Tên đăng nhập không được để trống")
                .MaximumLength(50).WithMessage("Tên đăng nhập không hợp lệ");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Mật khẩu không được để trống")
                .MaximumLength(100).WithMessage("Mật khẩu không hợp lệ");
        }
    }
}
