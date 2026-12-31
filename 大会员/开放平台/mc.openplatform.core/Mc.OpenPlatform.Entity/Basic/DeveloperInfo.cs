using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Entity
{
    /// <summary>
    /// 开发者信息表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DeveloperInfo : IAutoIncr<long>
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
        /// 第三方开发者logo
        /// </summary>
        public string Logo { get; set; }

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
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 创建人名称
        /// </summary>
        public string CreateName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改人ID
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        /// 最后修改人名称
        /// </summary>
        public string UpdateName { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status? State { get; set; }  
        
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
        public DeveloperInfo()
        {
            State = null;
            CreateTime = DateTime.Now;            
        }
    }
}
