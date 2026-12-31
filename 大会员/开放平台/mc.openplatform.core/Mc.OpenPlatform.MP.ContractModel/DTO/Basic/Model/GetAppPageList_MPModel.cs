using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// [应用后台分页查询接口]返回结果
    /// </summary>
    public class GetAppPageList_MPModel
    {
        /// <summary>
        /// 应用ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long? MallGroupID { get; set; }

        /// <summary>
        /// 集团名称
        /// </summary>
        public string MallGroupName { get; set; }

        /// <summary>
        /// 组织类型  1集团  2 商场
        /// </summary>
        public int? OrgType { get; set; }

        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DeveloperInfoID { get; set; }

        /// <summary>
        /// 开发者名称
        /// </summary>
        public string DeveloperInfoName { get; set; }

        /// <summary>
        /// 应用名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 应用密钥集合
        /// </summary>
        public List<APPKey_App> KeyList { get; set; }

        /// <summary>
        /// 私钥(永久有效的)
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// 公钥(永久有效的)
        /// </summary>
        public string PublicKey { get; set; }

        /// <summary>
        /// 是否永久有效
        /// </summary>
        public bool IsPerpetual { get; set; }

        /// <summary>
        /// 应用有效开始时间[IsPerpetual等于false时有效]
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 应用有效结束时间[IsPerpetual等于false时有效]
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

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
        public int State { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public GetAppPageList_MPModel()
        {
            KeyList = new List<APPKey_App>();
        }
    }
}
