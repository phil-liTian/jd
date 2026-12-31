using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// [开发者信息后台分页查询接口]参数
    /// </summary>
    public class GetDeveloperInfoPageList_MPParam : BasePageListParam
    {
        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DevID { get; set; }

        /// <summary>
        /// 第三方名称
        /// </summary>
        public string Title { get; set; }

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
        /// 状态
        /// </summary>
        public int? State { get; set; }
    }
}
