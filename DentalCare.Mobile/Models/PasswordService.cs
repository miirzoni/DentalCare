
using System.Security.Cryptography;

namespace DentalCare.Mobile.Services
{
    public class PasswordService
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 600_000;

        // Kreiranje sigurnog hash-a lozinke
        public (string Hash, string Salt) HashirajLozinku(string lozinka)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                lozinka,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize
            );

            return (
                Convert.ToBase64String(hash),
                Convert.ToBase64String(salt)
            );
        }

        // Provjera unesene lozinke
        public bool ProvjeriLozinku(
            string lozinka,
            string sacuvaniHash,
            string sacuvaniSalt)
        {
            if (string.IsNullOrWhiteSpace(lozinka) ||
                string.IsNullOrWhiteSpace(sacuvaniHash) ||
                string.IsNullOrWhiteSpace(sacuvaniSalt))
            {
                return false;
            }

            try
            {
                byte[] salt = Convert.FromBase64String(sacuvaniSalt);
                byte[] originalHash = Convert.FromBase64String(sacuvaniHash);

                byte[] noviHash = Rfc2898DeriveBytes.Pbkdf2(
                    lozinka,
                    salt,
                    Iterations,
                    HashAlgorithmName.SHA256,
                    HashSize
                );

                return CryptographicOperations.FixedTimeEquals(
                    originalHash,
                    noviHash
                );
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
