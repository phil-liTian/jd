using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class GetZsskHuiDouListCResponse : ResponseModel<GetZsskHuiDouListCModel>
    {

    }

    public class GetZsskHuiDouListCModel
    {
        public double TotalBonus { get; set; }

        public string TotalBonusStr
        {
            get
            {
                string[] str = TotalBonus.ToString().Split('.');
                if (str.Length > 1)
                {
                    return String.Format("{0:N" + str[1].ToString().Length + "}", TotalBonus);
                }
                else
                {
                    return String.Format("{0:N0}", TotalBonus);
                }
            }
        }
        /// <summary>
        /// 商家电话
        /// </summary>
        public string TelPhone { get; set; }

        public List<ZsskHuiDouCModel> List { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        
    }

    public class GetZsskHuiDouListCRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 记录创建时间-起始
        /// </summary>
        public string StartTime { get; set; }
        /// <summary>
        /// 记录创建时间-结束
        /// </summary>
        public string EndTime { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 条数
        /// </summary>
        public int PageSize { get; set; }
    }

    public class ZsskHuiDouCModel
    {
        /// <summary>
        /// OneUserId
        /// </summary>
        public string OneUserId { get; set; }

        /// <summary>
        /// TransId
        /// </summary>
        public string TransId { get; set; }

        public int? TransType { get; set; }

        public string TransTime { get; set; }
        public string ExpirationTime { get; set; }

        public decimal? Points { get; set; }

        public string Remark { get; set; }

        public string RefId { get; set; }

        public decimal? RemainPoints { get; set; }

        public string SceneId { get; set; }

        public string SceneName { get; set; }

        public string BizTypeName { get; set; }

        public string BizAccountName { get; set; }
    }


    public class GetZsskHuiDouDetailCRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// PBS交易流水Id
        /// </summary>
        public string TransID { get; set; }

        /// <summary>
        /// 1:赚取 2:消耗
        /// </summary>
        public int TransType { get; set; }

    }

    public class GetZsskHuiDouDetailCResponse : ResponseModel<ZsskHuiDouTransCModel>
    {

    }
    public class ZsskHuiDouTransCModel : ZsskHuiDouCModel
    {
        public string OrderNo { get; set; }
        public string ShopName { get; set; }
        public decimal? Amount { get; set; }
        public string TradeTime { get; set; }
        public decimal? TotalAmount { get; set; }
    }
}
