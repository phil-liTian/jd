
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.API.Privilege
{

    /// <summary>
    /// 付费会员权益表 列表返回Model
    /// </summary>
    public class PrivilegeGetListModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }

        #region 通用字段

        /// <summary>
        /// 逻辑删除
        /// </summary>
        public bool Del { get; set; }

        /// <summary>
        /// 状态（冻结或禁用|0，正常或启用|1）
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion

        /// <summary>
        /// 权益名称
        /// </summary>
        public string Name { get; set; }
      
        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }
      
        /// <summary>
        /// 权益类型
        /// </summary>
        public PrivilegeType PrivilegeType { get; set; }

      
        #region 支持的付费会员卡等级

        /// <summary>
        /// 是否包含全部会员卡级
        /// </summary>
        public bool IncludeAllCardConfig { get; set; }

        /// <summary>
        /// 支持切换到的卡ID集合
        /// </summary>
        public string SupportCardList { get; set; }
        #endregion

        #region 展示时间
        /// <summary>
        /// 永久展示
        /// </summary>
        public bool ShowForever { get; set; }

        /// <summary>
        /// 展示开始时间
        /// </summary>
        public DateTime? ShowStartTime { get; set; }

        /// <summary>
        /// 展示截止时间
        /// </summary>
        public DateTime? ShowEndTime { get; set; }

        #endregion

        #region 自动化营销规则
        public List<AutoMarketingRuleModel> AutoMarketingRules { get; set; }
        #endregion
    }


    public class PrivilegeGetListResponse
    {
        public List<PrivilegeGetListModel> List { get; set; }

        public long Count { get; set; }

        public int PageIndex { get; set; }

        public int PageSize { get; set; }

        public PrivilegeGetListResponse()
        {
            List = new List<PrivilegeGetListModel>();
            PageIndex = 1;
            PageSize = 10;
        }

    }

    /// <summary>
    /// 付费会员权益列表 入参DTO
    /// </summary>
    public class PrivilegeGetListRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 权益名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 权益类型
        /// </summary>
        public int? PrivilegeType { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int? Status { get; set; }

        /// <summary>
        /// 展示开始时间
        /// </summary>
        public DateTime? ShowStartTime { get; set; }

        /// <summary>
        /// 展示截止时间
        /// </summary>
        public DateTime? ShowEndTime { get; set; }

        public int PageIndex { get; set; }

        public int PageSize { get; set; }

        public PrivilegeGetListRequest()
        {
            PageIndex = 1;
            PageSize = 10;
        }

    }
}
