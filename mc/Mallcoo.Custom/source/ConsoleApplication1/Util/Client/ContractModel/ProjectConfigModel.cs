using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MallCoo.CustomApi.Helper.MPUser.ContractModel
{

    public class ProjectConfigListModel {
        public int PageIndex { get; set; } 

        public int PageSize { get; set; } 

        public int TotalCount { get; set; }

        public List<ProjectConfigModel> List { get; set; }
    }

    public class ProjectConfigModel
    {
        /// <summary>
        /// 项目配置ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 联登ID
        /// </summary>
        public string IAuthID { get; set; }
        /// <summary>
        /// 项目名称
        /// </summary>
        public string ProjectName { get; set; }
        /// <summary>
        /// 项目代号
        /// </summary>
        public string ProjectCode { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }
        /// <summary>
        /// 集团名称
        /// </summary>
        public string GroupName { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 多商场ID
        /// </summary>
        public List<long> MallIDList { get; set; }
        /// <summary>
        /// 多商场名
        /// </summary>
        public string MallNames { get; set; }
        /// <summary>
        /// 项目类型 1：集团项目；2：单项目，3多项目
        /// </summary>
        public int ProjectType { get; set; }
        /// <summary>
        /// 第三方支持账号类型 1：集团账号；2：商场账号  3:商户账号  4:多商场账号
        /// </summary>
        public List<int> ThirdType { get; set; }
        /// <summary>
        /// 状态 0：未激活；1：启用；2：关闭
        /// </summary>
        public int ProjectStatus { get; set; }
    }
}
