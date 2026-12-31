using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    /// <summary>
    /// 商场信息审核
    /// </summary>
    public class AuditInfoRequest
    {
        /// <summary>
        /// 运营区域ID
        /// </summary>
        public long AreaID { get; set; }

        /// <summary>
        /// 运营区域
        /// </summary>
        public string AreaName { get; set; }

        /// <summary>
        /// 城市片区ID
        /// </summary>
        public long CityAreaID { get; set; }

        /// <summary>
        /// 城市片区
        /// </summary>
        public string CityAreaName { get; set; }

        /// <summary>
        /// 项目经理
        /// </summary>
        public string ProjectManager { get; set; }

        /// <summary>
        /// 客户经理
        /// </summary>
        public string CustomerManager { get; set; }

        #region  项目集团信息
        /// <summary>
        /// 1|单项目  2|集团项目
        /// </summary>
        public int ProjectType { get; set; }
        /// <summary>
        /// 所属集团ID
        /// </summary>
        public long? GroupID { get; set; }
        /// <summary>
        /// 新增集团名称(没有所属集团时需创建集团)
        /// </summary>
        public string AddGroupName { get; set; }
        /// <summary>
        /// 集团CRM类型
        /// </summary>
        public CRMType GroupCRMType { get; set; }
        /// <summary>
        /// 私有化CRM集团编号
        /// </summary>
        public long? PrivateCRMGroupID { get; set; }
        /// <summary>
        /// 简介(可选)
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 私有化CRM项目id
        /// </summary>
        public long? PrivateCRMMallID { get; set; }
        /// <summary>
        /// 主数据系统项目id
        /// </summary>
        public string MainID { get; set; }
        /// <summary>
        /// 会员池ID
        /// </summary>
        public long? UserBusinessMemberPoolID { get; set; }
        /// <summary>
        /// 积分池ID
        /// </summary>
        public long? UserBusinessBonusPoolID { get; set; }
        /// <summary>
        /// 会员积分池ID
        /// </summary>
        public long? UserBusinessMemberBonusPoolID { get; set; }
        /// <summary>
        /// 会员池或会员积分池 ID
        /// </summary>
        public long? MemberBonusOrMemberPoolID { get; set; }
        /// <summary>
        /// 会员池名称
        /// </summary>
        public string UserBusinessMemberPoolName { get; set; }
        /// <summary>
        /// 积分池名称
        /// </summary>
        public string UserBusinessBonusPoolName { get; set; }
        /// <summary>
        /// 会员积分池名称
        /// </summary>
        public string UserBusinessMemberBonusPoolName { get; set; }

        /// <summary>
        /// 集团会员积分模式
        /// </summary>
        public GroupBonusType GroupBonusType { get; set; }

        /// <summary>
        /// 业务池类型 1|会员、积分合并业务池  2|会员积分单独业务池
        /// </summary>
        public int? BusinessPoolType { get; set; }



        #endregion

    }

}