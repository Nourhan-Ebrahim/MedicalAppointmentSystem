using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstraction.Contracts
{
    public interface IAttachmentService
    {
        //Upload File
        public string ? UploadFile(IFormFile file,string FolderName);
        //Delete File
        public bool DeleteFile(string filePath);
    }
}
