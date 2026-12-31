using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    /// <summary>
    /// 运营管理入参
    /// </summary>
    public class ModifyOperation
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }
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
        /// 项目分级ID
        /// </summary>
        public long ProjectTypeID { get; set; }
        /// <summary>
        /// 项目分级
        /// </summary>
        public string ProjectTypeName { get; set; }

        /// <summary>
        /// 项目能级ID       
        /// /// </summary>
        public long ProjectLevelID { get; set; }

        /// <summary>
        /// 项目能级       
        /// </summary>
        public string ProjectLevelName { get; set; }

        /// <summary>
        /// 购买产品线 
        /// </summary>
        public List<long> Products { get; set; }

        /// <summary>
        /// 其他产品描述
        /// </summary>
        public string ProductDesc { get; set; }

        /// <summary>
        /// 商务经理
        /// </summary>
        public string BusinessManager { get; set; }

        /// <summary>
        /// 项目经理
        /// </summary>
        public string ProjectManager { get; set; }

        /// <summary>
        /// 客户经理
        /// </summary>
        public string CustomerManager { get; set; }

        /// <summary>
        /// 客户负责人
        /// </summary>
        public string Manager { get; set; }

        /// <summary>
        /// 负责人职位
        /// </summary>
        public string ManagerPosition { get; set; }

        /// <summary>
        /// 负责人电话
        /// </summary>
        public string ManagerMobile { get; set; }

        /// <summary>
        /// 负责人邮箱
        /// </summary>
        public string ManagerEmail { get; set; }

        /// <summary>
        /// 客户对接人
        /// </summary>
        public string Contacts { get; set; }

        /// <summary>
        /// 对接人职位
        /// </summary>
        public string ContactsPosition { get; set; }

        /// <summary>
        /// 对接人电话
        /// </summary>
        public string ContactsMobile { get; set; }

        /// <summary>
        /// 对接人邮箱
        /// </summary>
        public string ContactsEmail { get; set; }

        /// <summary>
        /// 流失情况
        /// </summary>
        public long? Loss { get; set; }

        /// <summary>
        /// 流失时间
        /// </summary>
        public DateTime? LossTime { get; set; }

        /// <summary>
        /// 流失原因
        /// </summary>
        public string LossReason { get; set; }

        /// <summary>
        /// 流失原因分类-选择
        /// </summary>
        public int? LossTypeID { get; set; }
        /// <summary>
        /// 流失原因分类-其他
        /// </summary>
        public string LossType { get; set; }

        /// <summary>
        /// 第三方供应商
        /// </summary>
        public string ThirdSupplier { get; set; }

        /// <summary>
        /// 服务到期时间
        /// </summary>
        public DateTime? ServiceEndTime { get; set; }

        /// <summary>
        /// 商场面积
        /// </summary>
        public string MallArea { get; set; }

        /// <summary>
        /// 开业时间
        /// </summary>
        public DateTime? OpenTime { get; set; }

    }
}