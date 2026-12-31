using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3.DTO
{
    public class GetZsskHuiDouListRequest : BaseRequest
    {
        public long projectId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public long userId { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 开始日期
        /// </summary>
        public string beginDate { get; set; }

        /// <summary>
        /// 结束日期
        /// </summary>
        public string endDate { get; set; }

        /// <summary>
        /// 积分类型-1:赚取 2:消耗，默认全部")
        /// </summary>
        public int? transType { get; set; }

        /// <summary>
        /// 业务流水号
        /// </summary>
        public string refId { get; set; }

        /// <summary>
        /// 页索引
        /// </summary>
        public int currentPage { get; set; }
        /// <summary>
        /// 条数
        /// </summary>
        public int pageSize { get; set; }

        public GetZsskHuiDouListRequest()
        {
            this.currentPage = 1;
            this.pageSize = 10;
        }
    }

    public class GetZsskHuiDouListResponse
    {
        public List<BonusHistoryOneDetailDTO> list { get; set; }
        public int currentPage { get; set; }
        public int pageSize { get; set; }
        public int total { get; set; }
    }


    public class BonusHistoryOneDetailDTO
    {
        public string oneUserId { get; set; }
        public string transId { get; set; }
        public int? transType { get; set; }
        public string transTime { get; set; }
        public string expirationTime { get; set; }
        public decimal? points { get; set; }
        public string remark { get; set; }
        public string refId { get; set; }
        public decimal? remainPoints { get; set; }
        public string sceneId { get; set; }
        public string sceneName { get; set; }
        public string bizTypeName { get; set; }
        public string bizAccountName { get; set; }

    }

    public class GetZsskHuiDouDetailRequest : BaseRequest
    {
        public long projectId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public long userId { get; set; }

        /// <summary>
        /// PBS交易流水Id
        /// </summary>
        public string transId { get; set; }

        /// <summary>
        /// 1:赚取 2:消耗
        /// </summary>
        public int transType { get; set; }


        public GetZsskHuiDouDetailRequest()
        {
        }
    }

    public class GetZsskHuiDouDetailResponse: BonusHistoryOneDetailDTO
    {
        public string orderNo { get; set; }
        public string shopName { get; set; }
        public decimal? amount { get; set; }
        public DateTime? tradeTime { get; set; }
        public decimal? totalAmount { get; set; }
    }


    public class GetCrmUserBonusDetailListRequest : BaseRequest
    {
        public long projectId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public long userId { get; set; }

        public GetCrmUserBonusDetailListRequest()
        {
        }
    }

    public class GetCrmUserBonusDetailListResponse:List<GetCrmUserBonusDetailListModel>
    {
    }

    public class GetCrmUserBonusDetailListModel
    {
        public long id { get; set; }

        public long? groupId { get; set; }

        public long? bonusPoolId { get; set; }

        public long? projectId { get; set; }

        public long userId { get; set; }

        public string expireTime { get; set; }

        public string mobile { get; set; }

        public decimal bonus { get; set; }

        public string refId { get; set; }

        public int? asyncStaus { get; set; }

        public string callMessage { get; set; }

        public string createTime { get; set; }

        public string updateTime { get; set; }
    }

}
