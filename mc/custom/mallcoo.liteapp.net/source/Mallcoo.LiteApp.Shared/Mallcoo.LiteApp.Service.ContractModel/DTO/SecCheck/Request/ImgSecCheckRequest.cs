using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class ImgSecCheckRequest : RequestModel
    {
        public long MallId { get; set; }

        public string AppId { get; set; }
        /// <summary>
        /// 检测图片地址
        /// </summary>
        public string ImageUrl { get; set; }

    }
}
