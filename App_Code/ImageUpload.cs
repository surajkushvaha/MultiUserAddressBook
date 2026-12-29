using System;
using System.IO;
using System.Linq;

/// <summary>
/// Files under userContent are served by the web site, so only pictures may be saved there.
/// </summary>
namespace MultiUserAddressBook
{
    public static class ImageUpload
    {
        private static readonly string[] Extensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        public static bool IsAllowed(string fileName)
        {
            return Extensions.Contains(Path.GetExtension(fileName).ToLowerInvariant());
        }
    }
}
