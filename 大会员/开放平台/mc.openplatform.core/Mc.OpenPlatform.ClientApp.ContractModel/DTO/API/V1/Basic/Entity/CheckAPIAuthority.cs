using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic
{
    /// <summary>
    /// 【检查接口权限方法】返回结果实体
    /// </summary>
    public class CheckAPIAuthority
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long MallGroupID { get; set; }

        /// <summary>
        /// 应用商场集合
        /// </summary>
        public List<long> MallIDList { get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        public string AppName { get; set; }

        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DevID { get; set; }

        /// <summary>
        /// 开发者名称
        /// </summary>
        public string DevName { get; set; }

        /// <summary>
        /// 私钥（正在使用的）
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// 公钥（正在使用的）
        /// </summary>
        public string PublicKey { get; set; }

        /// <summary>
        /// 集团ID（项目ID）SP_Mall.ProjectConfig.ID
        /// </summary>
        public long ProjectID { get; set; }
        /// <summary>
        /// 组织类型 1集团 2商场
        /// </summary>
        public int? OrgType { get; set; }

        /// <summary>
        /// 接口地址
        /// </summary>
        public string APIName { get; set; }

        /// <summary>
        /// 日志追踪ID(第一次新增日志的主键ID)
        /// </summary>
        public string Mc_LogTraceID { get; set; }

        /// <summary>
        /// 是否启用敏感信息检查
        /// </summary>
        public bool IsCheckSensitiveInfo { get; set; }

        /// <summary>
        /// 禁止输出手机号码
        /// </summary>
        public bool DisableOutputMobile { get; set; }

        /// <summary>
        /// 禁止输出地址
        /// </summary>
        public bool DisableOutputAddress { get; set; }

        /// <summary>
        /// 禁止输出邮箱
        /// </summary>
        public bool DisableOutputEmail { get; set; }

        /// <summary>
        /// 禁止输出微信号
        /// </summary>
        public bool DisableOutputWXID { get; set; }

        /// <summary>
        /// 禁止输出QQ号码
        /// </summary>
        public bool DisableOutputQQ { get; set; }

        /// <summary>
        /// 禁止输出车牌号码
        /// </summary>
        public bool DisableOutputPlateNumber { get; set; }
    }
}
