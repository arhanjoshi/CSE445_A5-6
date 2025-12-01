using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Xml.Linq;
using CSE445_A5_Lib;

namespace CSE445_A5.Models
{
    public static class XmlAccountStore
    {
        private static string AppDataPath =>
            Path.Combine(HttpRuntime.AppDomainAppPath, "App_Data");

        private static string MemberFile =>
            Path.Combine(AppDataPath, "Member.xml");

        private static string StaffFile =>
            Path.Combine(AppDataPath, "Staff.xml");

     
        public static void EnsureFiles()
        {
            Directory.CreateDirectory(AppDataPath);

            if (!File.Exists(MemberFile))
            {
                new XDocument(new XElement("Members")).Save(MemberFile);
            }

            if (!File.Exists(StaffFile))
            {
                var doc = new XDocument(new XElement("Staff"));
                string user = "TA";
                string plainPw = "Cse445!";
                string hash = Hasher.HashString(plainPw);

                doc.Root.Add(
                    new XElement("User",
                        new XElement("Username", user),
                        new XElement("PasswordHash", hash)
                    )
                );

                doc.Save(StaffFile);
            }
        }

        public static bool AddMember(string username, string plainPassword, out string error)
        {
            error = null;
            EnsureFiles();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(plainPassword))
            {
                error = "Username and password are required.";
                return false;
            }

            if (!IsStrongPassword(plainPassword))
            {
                error = "Password must be at least 8 chars and include upper, lower, digit, and special character.";
                return false;
            }

            var doc = XDocument.Load(MemberFile);
            bool exists = doc.Root.Elements("User")
                                   .Any(u => (string)u.Element("Username") == username);
            if (exists)
            {
                error = "This username is already taken.";
                return false;
            }

            string hash = Hasher.HashString(plainPassword);

            doc.Root.Add(
                new XElement("User",
                    new XElement("Username", username),
                    new XElement("PasswordHash", hash)
                )
            );
            doc.Save(MemberFile);
            return true;
        }

        public static string ValidateCredentials(string username, string plainPassword)
        {
            EnsureFiles();

            string hash = Hasher.HashString(plainPassword);

           
            var staffDoc = XDocument.Load(StaffFile);
            bool isStaff = staffDoc.Root.Elements("User")
                             .Any(u =>
                                 (string)u.Element("Username") == username &&
                                 (string)u.Element("PasswordHash") == hash);
            if (isStaff)
            {
                return "Staff";
            }

            var memberDoc = XDocument.Load(MemberFile);
            bool isMember = memberDoc.Root.Elements("User")
                               .Any(u =>
                                   (string)u.Element("Username") == username &&
                                   (string)u.Element("PasswordHash") == hash);
            if (isMember)
            {
                return "Member";
            }

            return null;
        }

        public static bool ChangeMemberPassword(string username, string oldPassword, string newPassword, out string error)
        {
            error = null;
            EnsureFiles();

            var doc = XDocument.Load(MemberFile);
            var userElem = doc.Root.Elements("User")
                                   .FirstOrDefault(u => (string)u.Element("Username") == username);

            if (userElem == null)
            {
                error = "User not found.";
                return false;
            }

            string oldHash = Hasher.HashString(oldPassword);
            if ((string)userElem.Element("PasswordHash") != oldHash)
            {
                error = "Old password is incorrect.";
                return false;
            }

            if (!IsStrongPassword(newPassword))
            {
                error = "New password is not strong enough.";
                return false;
            }

            string newHash = Hasher.HashString(newPassword);
            userElem.Element("PasswordHash").Value = newHash;
            doc.Save(MemberFile);
            return true;
        }

        public static string[] GetAllMembers()
        {
            EnsureFiles();
            var doc = XDocument.Load(MemberFile);
            return doc.Root.Elements("User")
                           .Select(u => (string)u.Element("Username"))
                           .ToArray();
        }

        private static bool IsStrongPassword(string password)
        {
            if (password.Length < 8) return false;

            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSpecial = password.Any(ch => !char.IsLetterOrDigit(ch));

            return hasUpper && hasLower && hasDigit && hasSpecial;
        }
    }
}
