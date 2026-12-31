using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class CreateQrCodeRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public int w { get; set; }

        public int h { get; set; }

        public int l { get; set; } = 4;

    }

    public class CreateBarCodeRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public int w { get; set; }

        public int h { get; set; }
    }

    public class CreateColorQrCodeRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public int w { get; set; }

        public int h { get; set; }

        public int l { get; set; } = 4;

        public string foreColor { get; set; } = "#000000";

        public string backColor { get; set; } = "#FFFFFF";
    }
}
