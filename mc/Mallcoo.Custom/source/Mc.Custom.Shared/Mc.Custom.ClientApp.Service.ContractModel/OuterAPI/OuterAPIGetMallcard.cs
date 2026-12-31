using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.OuterAPI
{
    public class OuterAPIYTGetMallcardRequest : RequestModel
    {
        public long MallID { get; set; }
        public string from { get; set; }
        public string timestamp { get; set; }
        public string nonce { get; set; }
        public string sign { get; set; }
        public OuterAPIYTGetMallcardRequestDataModel data { get; set; }
    }
    public class OuterAPIYTGetMallcardRequestDataModel
    {
        public string cardno { get; set; }
        public string storeno { get; set; }
        /// <summary>
        /// 1:会员卡号，2:手机号
        /// </summary>
        public string type { get; set; }
        public string qrCodeType { get; set; }
    }

    public class OuterAPIYTGetMallcardResponse : ResponseModel<OuterAPIYTGetMallcardResponseModel>
    {
        public OuterAPIYTGetMallcardResponse()
        {
            Code = 1;
            Data = new OuterAPIYTGetMallcardResponseModel();
        }
    }
    public class OuterAPIYTGetMallcardResponseModel
    {
        public bool status { get; set; } = false;
        public string message { get; set; }
        public string code { get; set; }
        public OuterAPIYTGetMallcardResponseDataModel data { get; set; }
        public OuterAPIYTGetMallcardResponseModel()
        {
            //data = new OuterAPIYTGetMallcardResponseDataModel();
        }
    }
    public class OuterAPIYTGetMallcardResponseDataModel
    {
        public string cardno { get; set; } = "";
        public string discounttype { get; set; } = "";
        public string cardtype { get; set; } = "";
        public string status { get; set; } = "";
        public string score { get; set; } = "";
        public string message { get; set; } = "";
        public string memo { get; set; } = "";
        public string usejf { get; set; } = "";
        public string usetag { get; set; } = "";
        public string seqno { get; set; } = "";
        public string mjcardno { get; set; } = "";
        public string attributes { get; set; } = "";
        public string codetype { get; set; } = "";
        public string bizid { get; set; } = "";
    }
}
