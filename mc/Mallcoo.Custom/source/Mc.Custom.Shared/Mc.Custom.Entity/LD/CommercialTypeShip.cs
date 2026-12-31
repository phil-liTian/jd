using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.LD
{
    /// <summary>
    /// 业态映射
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CommercialTypeShip : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// Crm 业态名称
        /// </summary>
        public string Crm_Name { get; set; }

        /// <summary>
        /// crm 一级业态编码
        /// </summary>
        public string Crm_First_Code { get; set; }

        /// <summary>
        /// crm 二级业态编码
        /// </summary>
        public string Crm_Second_Code { get; set; }

        /// <summary>
        /// crm 品牌分类
        /// </summary>
        public string Crm_Brand_Type { get; set; }

        /// <summary>
        /// Mallcoo 一级业态ID
        /// </summary>
        public string Mallcoo_First_Code { get; set; }
        public string Mallcoo_First_Name { get; set; }

        /// <summary>
        /// Mallcoo 二级业态ID
        /// </summary>
        public string Mallcoo_Second_Code { get; set; }
        public string Mallcoo_Second_Name { get; set; }

        /// <summary>
        /// 新增时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 是否默认业态
        /// </summary>
        public bool IsDefaultCommercialType { get; set; } = false;
    }

    public class CommercialModel
    {
        /// <summary>
        /// 父业态编码
        /// </summary>
        public string pcode { get; set; }
        /// <summary>
        /// 父业态名称
        /// </summary>
        public string pname { get; set; }
        /// <summary>
        /// 子业态编码
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 子业态名称
        /// </summary>
        public string name { get; set; }
    }
}
