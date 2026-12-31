using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    [BsonIgnoreExtraElements]
    public class UserCenterSettingLog: UserCenterSetting
    {
        /// <summary>
        /// 修改备注
        /// </summary>
        public string Remark { get; set; }
    }
}
