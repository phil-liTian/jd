using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Facial.Entity
{
    /// <summary>
    /// 图片上传（返回）
    /// </summary>
    public class Upload2Result
    {
        public string filePath { set; get; }
        public string fileName { set; get; }
        public string fileGuid { set; get; }
        public string fileType { set; get; }
        public string fileSize { set; get; }

        public string err { set; get; }
    }
}
