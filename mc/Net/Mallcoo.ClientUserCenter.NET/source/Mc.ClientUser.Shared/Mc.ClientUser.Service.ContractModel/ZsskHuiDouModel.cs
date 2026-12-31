using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    public class GetZsskHuiDouListResponse : ResponseModel<GetZsskHuiDouListModel>
    {

    }

    public class GetZsskHuiDouListModel
    {
        public List<ZsskHuiDouModel> List { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
    }

    public class GetZsskHuiDouListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 记录创建时间-起始
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 记录创建时间-结束
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 条数
        /// </summary>
        public int PageSize { get; set; }
    }

    public class ZsskHuiDouModel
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


    public class GetZsskHuiDouDetailRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// PBS交易流水Id
        /// </summary>
        public string TransID { get; set; }

        /// <summary>
        /// 1:赚取 2:消耗
        /// </summary>
        public int TransType { get; set; }

    }

    public class GetZsskHuiDouDetailResponse : ResponseModel<ZsskHuiDouTransModel>
    {

    }
    public class ZsskHuiDouTransModel : ZsskHuiDouModel
    {
        public string OrderNo { get; set; }
        public string ShopName { get; set; }
        public decimal? Amount { get; set; }
        public DateTime? TradeTime { get; set; }
        public decimal? TotalAmount { get; set; }
    }


    public class GetCrmUserBonusDetailListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

    }

    public class GetCrmUserBonusDetailListResponse : ResponseModel<List<GetCrmUserBonusDetailListModel>>
    {

    }
    public class GetCrmUserBonusDetailListModel
    {
        public long ID { get; set; }

        public long? GroupID { get; set; }

        public long? BonusPoolID { get; set; }

        public long? ProjectID { get; set; }

        public long UserID { get; set; }

        public string ExpireTime { get; set; }

        public string Mobile { get; set; }

        public decimal Bonus { get; set; }

        public string RefID { get; set; }

        public int? AsyncStaus { get; set; }

        public string CallMessage { get; set; }

        public string CreateTime { get; set; }

        public string UpdateTime { get; set; }
    }
}
