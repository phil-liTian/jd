using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.CYDYC
{
    /// <summary>
    /// 龙湖 车牌信息
    /// </summary>
    public class RealNameRequest : RequestModel
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 姓名 
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 卡号 
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 用户身份证号
        /// </summary>
        public string IdCard { get; set; }

    }


    /// <summary>
    /// 朝阳大悦城实名认证
    /// </summary>
    public class RealNameResponse : ResponseModel<RealNameModel>
    {
    }
    /// <summary>
    /// 朝阳大悦城实名认证
    /// </summary>
    public class RealNameModel
    {
        public string code { get; set; }//": 0,
        public string result_code { get; set; }//": 0,

        //public string Address { get; set; }
        //public string Birthday { get; set; }
        //public string Gender { get; set; }
        //public string IdCode { get; set; }
        //public string Id_ { get; set; }
        //public object MobilePhone { get; set; }
        //public string Name { get; set; }
        //public string Nationality { get; set; }
        //public string Oid { get; set; }
        //public object Photo { get; set; }
        public string ResultCode { get; set; }
        public string ResultMsg { get; set; }
        //public string Seqno { get; set; }
        //public string Ssssxq { get; set; }
        //public bool TrainChecked { get; set; }
        //public string TransactionID { get; set; }

    }


}
