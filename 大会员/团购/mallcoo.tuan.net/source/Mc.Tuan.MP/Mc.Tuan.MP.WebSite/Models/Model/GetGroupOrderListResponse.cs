using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace Mc.Tuan.MP.WebSite.Models.Model
{
    public class GetGroupOrderListResponse : ResponseModel<List<GetGroupOrderListModel>>
    {
        [DataMember(Name = "totalCount")]
        public long Count { get; set; }
    }


    public class GetGroupOrderListModel
    {
        /// <summary>
        ///主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        ///拼单编号
        /// </summary>
        public string GroupOrderId { get; set; }

        /// <summary>
        /// 成团方式
        /// </summary>
        public string FoundGroupWayDesc { get; set; }

        #region 团购信息
        /// <summary>
        /// 团购Id
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 团购名称
        /// </summary>
        public string GoodsName { get; set; }
        /// <summary>
        /// 成团人数
        /// </summary>
        public int GroupPeopleNumber { get; set; }
        /// <summary>
        /// 参团人数
        /// </summary>
        public int OfferedNumber { get; set; }
        /// <summary>
        /// 是否有拼主价
        /// </summary>
        public string HasMasterPriceDesc { get; set; }

        #endregion

        #region 状态
        /// <summary>
        /// 拼单状态描述
        /// </summary>
        public string GroupStatusDesc { get; set; }

        #endregion

        #region 时间
        /// <summary>
        /// 开团时间
        /// </summary>
        public string OpenGroupTime { get; set; }
        /// <summary>
        /// 成团时间
        /// </summary>
        public string FoundGroupSuccessTime { get; set; }
        #endregion

        #region  团长信息
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        #endregion
    }

}