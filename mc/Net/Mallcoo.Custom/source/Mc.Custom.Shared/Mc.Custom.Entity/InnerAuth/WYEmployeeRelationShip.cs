using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.InnerAuth
{
    /// <summary>
    /// 员工关系数据
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WYEmployeeRelationShip : LBaseMPEntity
    {
        /// <summary>
        /// 关联的集团或者商场ID
        /// </summary>
        public long RelatedID { get; set; } = 0;

        /// <summary>
        /// 员工ID
        /// </summary>
        public string EmployeeID { get; set; }
       
        /// <summary>
        /// 岗位外键
        /// </summary>
        public string PositionID { get; set; }
        
        /// <summary>
        /// 关系表中的组织ID 
        /// </summary>
        public string OrgID { get; set; }
        
    }
}
