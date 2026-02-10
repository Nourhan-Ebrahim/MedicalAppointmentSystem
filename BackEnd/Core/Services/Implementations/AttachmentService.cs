using Microsoft.AspNetCore.Http;
using Services.Abstraction.Contracts;


namespace Services.Implementations
{
    public class AttachmentService : IAttachmentService
    {
        public bool DeleteFile(string filePath)
        {
            throw new NotImplementedException();
        }

        public string? UploadFile(IFormFile file, string FolderName)
        {
            List<string> allowedExtensions = new List<string>() { ".jpg", ".jpeg", ".png" };
            const int maxSize = 2 * 1024 * 1024; // 2MB
                                                 //check extension
            var extention = Path.GetExtension(file.FileName); // test.png ==> .png 
            if (!allowedExtensions.Contains(extention)) return null;
            //check size
            if (file.Length > maxSize || file.Length == 0) return null;
            //Get Located Path
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", FolderName);
            //Make Attachment Name Unique
            var uniqueName = file.FileName;
            //Get File Path
            var filePath = Path.Combine(folderPath, uniqueName);
            //create file stream
            using FileStream fs = new FileStream(filePath, FileMode.Create);
            //use stream to copy file
            file.CopyTo(fs);
            return Path.Combine(FolderName, uniqueName).Replace("\\", "/"); // images/doctors/my-pic.jpg

        }
    }
}
