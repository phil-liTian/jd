using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Open.ContractModel
{
    public class CheckUserBindCarModel
    {
        /// <summary>
        /// 是否绑定
        /// </summary>
        public bool IsBind { get; set; }
    }

    public class CheckUserBindCarRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        ///// <summary>
        ///// 用户id
        ///// </summary>
        //public long UID { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }
    }

    public class CheckUserBindCarResponse : ResponseModel<CheckUserBindCarModel>
    {

    }
}
