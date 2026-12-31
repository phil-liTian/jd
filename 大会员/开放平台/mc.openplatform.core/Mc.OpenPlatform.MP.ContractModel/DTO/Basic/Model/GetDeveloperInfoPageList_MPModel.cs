using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// [开发者信息后台分页查询接口]返回结果
    /// </summary>
    public class GetDeveloperInfoPageList_MPModel
    {
        /// <summary>
        /// 开发者ID
        /// </summary>
        public long ID { get; set; }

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
        /// 创建人名称
        /// </summary>
        public string CreateName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }
    }
}
