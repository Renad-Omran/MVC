using Microsoft.AspNetCore.Http;

namespace Demo.PL.Utilities
{
    public static class DocumentSettings
    {
        public static string UploadFile(IFormFile file, string folderName)
        {
            // 1. Build the folder path (cross-platform)
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", folderName);
            Directory.CreateDirectory(folderPath);

            // 2. Create a unique file name
            string fileName = $"{Guid.NewGuid()}-{file.FileName}";

            // 3. Build the full file path
            string filePath = Path.Combine(folderPath, fileName);

            // 4. Open a stream and copy the file into it
            using var stream = new FileStream(filePath, FileMode.Create);
            file.CopyTo(stream);

            // 5. Return the file name to store in the DB
            return fileName;
        }

        public static void DeleteFile(string fileName, string folderName)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", folderName, fileName);

            // Fixed: was checking File.Exists(fileName) instead of filePath
            if (File.Exists(filePath))
                File.Delete(filePath);
        }
    }
}
