using System;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System.Text;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// App 推送消息消费者信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AppPushMsgConsumer : IEntity<string>
    {

        /// <summary>
        /// 唯一标识，有用户和无用户都可以记录。
        /// //唯一标识由设备IMEI和AppId与MallID组成
        /// </summary>
        //[BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// UUId，应用生成
        /// </summary>
        public string UUId { get; set; }

        /// <summary>
        /// 集团Id
        /// </summary>
        public long ProjectConfigId { get; set; }

        /// <summary>
        /// 用户唯一标识，可为null。
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// app唯一标识,不能为null
        /// </summary>
        public long AppInfoId { get; set; }

        /// <summary>
        /// 设备唯一标识,不能为null
        /// </summary>
        public string IMEI { get; set; }

        /// <summary>
        /// DeviceToken 由服务提供方生成变记录，同一个IMEI设备token都有可能变化
        /// token有必要check和update
        /// </summary>
        public string DeviceToken { get; set; }

        /// <summary>
        /// 消息推送供应商
        /// </summary>
        //public PushMsgProviderType PushMsgProviderType { get; set; }

        /// <summary>
        /// 最后一次更新时间
        /// </summary>
        public DateTime LastActiveTime { get; set; }


        /// <summary>
        /// 操作系统类型
        /// </summary>
        public MobileOSType OSType { get; set; }
        /// <summary>
        /// 集团App配置ID
        /// </summary>
        public long ProjectAppId { get; set; }
        /// <summary>
        /// 当前登录商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 证书类型
        /// </summary>
        public int CertType { get; set; }

        /// <summary>
        /// 生成客户端唯一ID
        /// </summary>
        /// <returns></returns>
        public string IdBuilder()
        {
            return string.Format("{0}-{2}-{1}", AppInfoId,ProjectConfigId,IMEI);
        }
        /// <summary>
        /// 验证传入参数
        /// 添加或更新客户端信息时，必须传入appinfoid,userid,projectconfigid
        /// </summary>
        /// <param name="errMsg"></param>
        /// <returns></returns>
        public bool ValidateConsumer(out string errMsg)
        {
            StringBuilder sb = new StringBuilder();
            if (AppInfoId < 1)
                sb.Append("AppInfoId不能小于1;");
            if (String.IsNullOrEmpty(DeviceToken))
                sb.Append("必须传入DeviceToken;");
            if (ProjectConfigId < 1)
                sb.Append("集团ID不能小于1;");
            if (string.IsNullOrEmpty(IMEI))
                sb.Append("IMEI不能为空");
            errMsg = sb.ToString();
            return string.IsNullOrEmpty(errMsg);
        }
    }
}
