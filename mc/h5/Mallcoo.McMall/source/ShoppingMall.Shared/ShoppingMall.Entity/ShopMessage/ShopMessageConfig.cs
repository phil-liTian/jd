using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.ShopMessage
{
    [BsonIgnoreExtraElements]
    public class ShopMessageConfig : IEntity<long>, Repository.IEntity.IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        #region 下单提醒
        
        /// <summary>
        /// 是否提醒
        /// </summary>
        public bool IsRemind { get; set; }

        /// <summary>
        ///手机号
        /// </summary>
        public string Phone { get; set; }
        /// <summary>
        /// 短信模板
        /// </summary>
        public string SmsTemplate { get; set; }

        #endregion

        #region 退单提醒

        /// <summary>
        /// 退单是否提醒
        /// </summary>
        public bool IsReturnRemind { get; set; }

        /// <summary>
        /// 退单提醒手机号
        /// </summary>
        public string ReturnRemindPhone { get; set; }

        /// <summary>
        /// 退单提醒短信模板
        /// </summary>
        public string ReturnSmsTemplate { get; set; }

        #endregion

        #region 待发货提醒
        /// <summary>
        /// 待发货是否提醒
        /// </summary>
        public bool IsWaitSendRemind { get; set; }

        /// <summary>
        /// 待发货提醒手机号
        /// </summary>
        public string WaitSendRemindPhone { get; set; }

        /// <summary>
        /// 待发货提醒短信模板
        /// </summary>
        public string WaitSendSmsTemplate { get; set; }

        #endregion

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 最后修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }
}
