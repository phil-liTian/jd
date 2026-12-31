using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Facial.Entity
{
    /// <summary>
    /// 图片上传（参数）
    /// </summary>
    public class ImageUp
    {
        public string fileName { set; get; }
        public string folder { set; get; }
        public string data { set; get; }
        public bool IsWaterMark { set; get; }
        public int WaterMarkType{ set; get; }
    }
}
