using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.UploadImg
{
    public class UploadImgResponse
    {
        public UploadImgResponse()
        {
        }

        public string filePath { get; set; }

        public string fileName { get; set; }

        public string fileGuid { get; set; }

        public string fileType { get; set; }

        public string fileSize { get; set; }

        public string err { get; set; }
        
    }
}
