using Microsoft.AspNetCore.Identity;

namespace FinanceManager.Services;

public class RussianIdentityErrorDescriber : IdentityErrorDescriber
{
    public override IdentityError DefaultError() => Error("Произошла неизвестная ошибка.");
    public override IdentityError ConcurrencyFailure() => Error("Объект был изменён другим процессом. Повторите попытку.");
    public override IdentityError PasswordMismatch() => Error("Неверный пароль.");
    public override IdentityError InvalidToken() => Error("Неверный токен.");
    public override IdentityError LoginAlreadyAssociated() => Error("Пользователь с таким внешним входом уже существует.");
    public override IdentityError InvalidUserName(string? userName) => Error($"Имя пользователя «{userName}» недопустимо.");
    public override IdentityError InvalidEmail(string? email) => Error($"Email «{email}» недопустим.");
    public override IdentityError DuplicateUserName(string userName) => Error($"Имя пользователя «{userName}» уже занято.");
    public override IdentityError DuplicateEmail(string email) => Error($"Email «{email}» уже используется.");
    public override IdentityError InvalidRoleName(string? role) => Error($"Роль «{role}» недопустима.");
    public override IdentityError DuplicateRoleName(string role) => Error($"Роль «{role}» уже существует.");
    public override IdentityError UserAlreadyHasPassword() => Error("У пользователя уже задан пароль.");
    public override IdentityError UserLockoutNotEnabled() => Error("Блокировка для этого пользователя не включена.");
    public override IdentityError UserAlreadyInRole(string role) => Error($"Пользователь уже состоит в роли «{role}».");
    public override IdentityError UserNotInRole(string role) => Error($"Пользователь не состоит в роли «{role}».");
    public override IdentityError PasswordTooShort(int length) => Error($"Пароль должен содержать минимум {length} символов.");
    public override IdentityError PasswordRequiresNonAlphanumeric() => Error("Пароль должен содержать хотя бы один специальный символ.");
    public override IdentityError PasswordRequiresDigit() => Error("Пароль должен содержать хотя бы одну цифру.");
    public override IdentityError PasswordRequiresLower() => Error("Пароль должен содержать хотя бы одну строчную букву.");
    public override IdentityError PasswordRequiresUpper() => Error("Пароль должен содержать хотя бы одну заглавную букву.");
    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) => Error($"Пароль должен содержать минимум {uniqueChars} разных символов.");
    public override IdentityError RecoveryCodeRedemptionFailed() => Error("Резервный код недействителен.");

    private static IdentityError Error(string description) => new() { Description = description };
}
