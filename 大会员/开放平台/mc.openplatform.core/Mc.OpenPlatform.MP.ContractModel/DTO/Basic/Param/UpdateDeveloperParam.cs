using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// [修改开发者信息接口]参数
    /// </summary>
    public class UpdateDeveloperParam : BaseParam
    {
        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DevID { get; set; }

        /// <summary>
        /// 第三方名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 第三方简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 对接人手机号码
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// 对接人真实姓名
        /// </summary>
        public string RealName { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 权限ID集合
        /// </summary>
        public List<long> AuthIDList { get; set; }

        /// <summary>
        /// 角色列表
        /// </summary>
        public List<long> RoleIDList { get; set; }

        /// <summary>
        /// 是否启用敏感信息检查
        /// </summary>
        public bool IsCheckSensitiveInfo { get; set; }

        /// <summary>
        /// 禁止输出手机号码
        /// </summary>
        public bool DisableOutputMobile { get; set; }

        /// <summary>
        /// 禁止输出地址号码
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

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public UpdateDeveloperParam()
        {
            RoleIDList = new List<long>();
            AuthIDList = new List<long>();
        }
    }
}
