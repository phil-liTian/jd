using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Open.ContractModel
{
    public class GetUserBindCarListModel
    {
    }

    public class GetUserBindCarListRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 猫酷卡号
        /// </summary>
        public string CardNo { get; set; }

        public string GetSearchKey()
        {
            return !string.IsNullOrEmpty(Mobile) ? Mobile : CardNo;
        }

        ///// <summary>
        ///// 用户id
        ///// </summary>
        //public long UID { get; set; }

        ///// <summary>
        ///// 车牌号
        ///// </summary>
        //public string PlateNo { get; set; }
    }

    public class GetUserBindCarListResponse : ResponseModel<List<string>>
    {

    }
}
