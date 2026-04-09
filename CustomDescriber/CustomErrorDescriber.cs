
using Microsoft.AspNetCore.Identity;

namespace Identity.CustomDescriber
{
    



    public class CustomErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError PasswordTooShort(int length)
        {
            return new IdentityError
            {
                Code = nameof(PasswordTooShort),
                Description = $"Parola en az {length} karakter uzunluğunda olmalıdır."
            };
        }

        public override IdentityError PasswordRequiresNonAlphanumeric()
        {
            return new IdentityError
            {
                Code = nameof(PasswordRequiresNonAlphanumeric),
                Description = "Parola en az bir alfanümerik olmayan karakter içermelidir."
            };
        }

        public override IdentityError PasswordRequiresDigit()
        {
            return new IdentityError
            {
                Code = nameof(PasswordRequiresDigit),
                Description = "Parola en az bir rakam içermelidir."
            };
        }

        public override IdentityError PasswordRequiresLower()
        {
            return new IdentityError
            {
                Code = nameof(PasswordRequiresLower),
                Description = "Parola en az bir küçük harf içermelidir."
            };
        }

        public override IdentityError PasswordRequiresUpper()
        {
            return new IdentityError
            {
                Code = nameof(PasswordRequiresUpper),
                Description = "Parola en az bir büyük harf içermelidir."
            };
        }
        public override IdentityError DuplicateEmail(string email)
{
    return new IdentityError
    {
        Code = nameof(DuplicateEmail),
        Description = $"'{email}' e-posta adresi zaten sistemde kayıtlı."
    };
}

public override IdentityError DuplicateUserName(string userName)
{
    return new IdentityError
    {
        Code = nameof(DuplicateUserName),
        Description = $"'{userName}' kullanıcı adı daha önce alınmış. Lütfen başka bir tane deneyin."
    };
}
    }
}