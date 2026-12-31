using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity.AutoUpgrade
{
    /// <summary>
    /// 微信小程序隐私接口关联关系
    /// 本数据会按时刷新，如果是已经审核通过了就不在刷新了
    /// </summary>
    public class WxMiniAppPrivacyInterfaceApply : IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 接口审核状态：审核通过，审核中，审核失败
        /// 目前多个接口都申请通过才审核通过，有审核中就审核中，其余都审核失败
        /// </summary>
        public int ApplyResult { get; set; }



    }
}
