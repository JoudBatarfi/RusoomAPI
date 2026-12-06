using Rusoom.Common.Results;

namespace Rusoom.Errors
{
    public static class RegistrationErrors
    {
        public static readonly Error EmailAlreadyExists = new Error("Registration.EmailAlreadyExists", "This email is already registered.");
        public static readonly Error UsernameAlreadyExists = new Error("Registration.UsernameAlreadyExists", "This username is already taken.");
    }
}
