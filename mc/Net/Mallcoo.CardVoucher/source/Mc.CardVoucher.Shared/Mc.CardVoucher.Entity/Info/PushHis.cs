using Mc.CardVoucher.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 推送
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PushHis : IAutoIncr<long>
    {
        /// <summary>
        /// 自动增长列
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
        /// 当天日期天数
        /// </summary>
        public long NowaDays { get; set; }

        /// <summary>
        /// 推送类型
        /// </summary>
        public PushType PushType { get; set; }

        /// <summary>
        /// 推送状态
        /// </summary>
        public PushState PushState { get; set; }

        /// <summary>
        /// 返回描述
        /// </summary>
        [Obsolete("废弃，在券过期消息推送调用UpdatePushHisState时，会报错The property 'Code' of type 'Mc.MessageCenter.Protocol.Response' cannot use element name 'Code' because it is already being used by property 'Code' of type 'Raven.Rpc.IContractModel.ResponseModel`1[[System.Int32, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]]'.")]
        public Object ResponseMsg { get; set; }

        /// <summary>
        /// 返回描述String
        /// </summary>
        public string ResponseMsgStr { get; set; }




    }
}
