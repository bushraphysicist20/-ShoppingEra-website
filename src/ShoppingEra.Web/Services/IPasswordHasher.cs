namespace ShoppingEra.Web.Services;

public interface IPasswordHasher
{
    /// <summary>Creates a PBKDF2 hash and a unique salt for the supplied password.</summary>
    string Hash(string password, out string salt);

    /// <summary>Verifies a password against a stored hash and salt in constant time.</summary>
    bool Verify(string password, string hash, string salt);
}
