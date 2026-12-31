using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.UploadImg
{
    public class UploadImgResquest
    {
        public UploadImgResquest(){}

        public string pid { get; set; }

        public int type { get; set; }

        public string folder { get; set; }

        public string fileType { get; set; }
        
    }
}
