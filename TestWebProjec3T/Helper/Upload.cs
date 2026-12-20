namespace TestWebProjec3T.Helper
{
    public static class Upload
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaxFileSizeBytes = 2 * 1024 * 1024;

        public static bool IsAllowed(IFormFile? file, out string error)
        {
            error = string.Empty;

            if (file is null || file.Length == 0)
            {
                error = "Please choose an image.";
                return false;
            }

            if (file.Length > MaxFileSizeBytes)
            {
                error = "The image must be 2 MB or smaller.";
                return false;
            }

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                error = "Only .jpg, .jpeg, .png and .webp images are allowed.";
                return false;
            }

            return true;
        }

        public static string UploadFile(string folderName, IFormFile file)
        {
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", folderName);
            Directory.CreateDirectory(folderPath);

            string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName).ToLowerInvariant();
            string filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            return fileName;
        }

        public static string RemoveFile(string folderName, string fileName)
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", folderName, fileName);

            if (!File.Exists(path))
                return "File not found";

            File.Delete(path);
            return "File deleted";
        }
    }
}
