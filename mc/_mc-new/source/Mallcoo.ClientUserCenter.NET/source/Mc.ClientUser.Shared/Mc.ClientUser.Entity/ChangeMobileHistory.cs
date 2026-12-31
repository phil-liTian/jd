using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    [BsonIgnoreExtraElements]
    public class ChangeMobileHistory : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        ///修改之前手机号
        /// </summary>
        public string OldMobile { get; set; }
        /// <summary>
        /// 修改之后手机号
        /// </summary>
        public string NewMobile { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        public ChangeMobileHistory()
        {
            CreateTime = DateTime.Now;
        }


    }
}
