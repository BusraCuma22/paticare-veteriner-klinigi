using Microsoft.AspNetCore.Identity;

namespace PatiCare.Services;

public class TurkishIdentityErrorDescriber : IdentityErrorDescriber
{
    // Genel hata
    public override IdentityError DefaultError() => new()
    {
        Code = nameof(DefaultError),
        Description = "Beklenmeyen bir hata oluştu."
    };

    // Geçersiz e-posta
    public override IdentityError InvalidEmail(string? email) => new()
    {
        Code = nameof(InvalidEmail),
        Description = "Geçerli bir e-posta adresi giriniz."
    };

    // Kullanılan e-posta
    public override IdentityError DuplicateEmail(string email) => new()
    {
        Code = nameof(DuplicateEmail),
        Description = "Bu e-posta adresi zaten kullanılmaktadır."
    };

    // Kullanılan kullanıcı adı
    public override IdentityError DuplicateUserName(string userName) => new()
    {
        Code = nameof(DuplicateUserName),
        Description = "Bu kullanıcı adı veya e-posta adresi zaten kullanılmaktadır."
    };

    // Geçersiz kullanıcı adı
    public override IdentityError InvalidUserName(string? userName) => new()
    {
        Code = nameof(InvalidUserName),
        Description = "Geçersiz kullanıcı adı."
    };

    // Şifre uzunluğu
    public override IdentityError PasswordTooShort(int length) => new()
    {
        Code = nameof(PasswordTooShort),
        Description = $"Şifre en az {length} karakter olmalıdır."
    };

    // Rakam zorunluluğu
    public override IdentityError PasswordRequiresDigit() => new()
    {
        Code = nameof(PasswordRequiresDigit),
        Description = "Şifre en az bir rakam içermelidir."
    };

    // Büyük harf zorunluluğu
    public override IdentityError PasswordRequiresUpper() => new()
    {
        Code = nameof(PasswordRequiresUpper),
        Description = "Şifre en az bir büyük harf içermelidir."
    };

    // Küçük harf zorunluluğu
    public override IdentityError PasswordRequiresLower() => new()
    {
        Code = nameof(PasswordRequiresLower),
        Description = "Şifre en az bir küçük harf içermelidir."
    };

    // Özel karakter zorunluluğu
    public override IdentityError PasswordRequiresNonAlphanumeric() => new()
    {
        Code = nameof(PasswordRequiresNonAlphanumeric),
        Description = "Şifre en az bir özel karakter içermelidir."
    };

    // Farklı karakter zorunluluğu
    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) => new()
    {
        Code = nameof(PasswordRequiresUniqueChars),
        Description = $"Şifre en az {uniqueChars} farklı karakter içermelidir."
    };

    // Hatalı şifre
    public override IdentityError PasswordMismatch() => new()
    {
        Code = nameof(PasswordMismatch),
        Description = "Girdiğiniz şifre hatalıdır."
    };

    // Geçersiz doğrulama kodu
    public override IdentityError InvalidToken() => new()
    {
        Code = nameof(InvalidToken),
        Description = "Doğrulama kodu geçersiz veya süresi dolmuş."
    };

    // Kullanıcının zaten bir şifresi var
    public override IdentityError UserAlreadyHasPassword() => new()
    {
        Code = nameof(UserAlreadyHasPassword),
        Description = "Kullanıcının zaten bir şifresi bulunmaktadır."
    };

    // Kullanıcı zaten bu role sahip
    public override IdentityError UserAlreadyInRole(string role) => new()
    {
        Code = nameof(UserAlreadyInRole),
        Description = $"Kullanıcı zaten {role} rolüne sahiptir."
    };

    // Kullanıcı bu role sahip değil
    public override IdentityError UserNotInRole(string role) => new()
    {
        Code = nameof(UserNotInRole),
        Description = $"Kullanıcı {role} rolüne sahip değildir."
    };

    // Geçersiz rol adı
    public override IdentityError InvalidRoleName(string? role) => new()
    {
        Code = nameof(InvalidRoleName),
        Description = "Geçersiz rol adı."
    };

    // Kullanılan rol adı
    public override IdentityError DuplicateRoleName(string role) => new()
    {
        Code = nameof(DuplicateRoleName),
        Description = "Bu rol adı zaten kullanılmaktadır."
    };
}