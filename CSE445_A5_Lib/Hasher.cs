using System;
using System.Security.Cryptography;
using System.Text;

 // sha256 hash function resource
//https://stackoverflow.com/questions/12416249/hashing-a-string-with-sha256


namespace CSE445_A5_Lib
{
    public static class Hasher
    {
        public static string HashString(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            using (SHA256 sha = SHA256.Create())
            {
                byte[] computeBytes = Encoding.UTF8.GetBytes(input);
                byte[] computeHashs = sha.ComputeHash(computeBytes);
                StringBuilder sb = new StringBuilder();

                foreach (byte byt in computeHashs)
                {
                    sb.Append(byt.ToString("x2"));
                }

                return sb.ToString();
            }
        }
    }
}
