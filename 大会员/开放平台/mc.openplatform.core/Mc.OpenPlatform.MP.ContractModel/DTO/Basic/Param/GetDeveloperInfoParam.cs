using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// 根据 MallID 获取开发者
    /// </summary>
    public class GetDeveloperInfoParam : BasePageListParam
    {
        #region 常量

        /// <summary>
        /// 开发者ID
        /// </summary>
        public const string DevID = "DevID";

        #endregion

        /// <summary>
        /// 开发者ID
        /// </summary>
        [BsonId]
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
    }
}
