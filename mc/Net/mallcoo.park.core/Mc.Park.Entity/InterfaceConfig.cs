
using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 接口配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class InterfaceConfig : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 缴费供应商
        /// </summary>
        public string ParkFeeSupplier { get; set; }

        /// <summary>
        /// 寻车供应商
        /// </summary>
        public string FindCarSupplier { get; set; }

        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 车场ID，1、PID=0时为商场全局配置，2、PID！=0时为某个车场配置
        /// </summary>
        public long PID { get; set; }


        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 映射MallID
        /// </summary>
        public long MappingMallID { get; set; }

        /// <summary>
        /// 程序集名称
        /// </summary>
        public string AssemblyName { get; set; }

        /// <summary>
        /// 通知的手机号
        /// </summary>
        public string NotifyPerson { get; set; }

        /// <summary>
        /// 测试配置
        /// </summary>
        public BaseConfig PreConfig { get; set; }

        /// <summary>
        /// 正式配置
        /// </summary>
        public BaseConfig ProConfig { get; set; }

        /// <summary>
        /// 熔断配置
        /// </summary>
        public FuseConfig FuseConfig { get; set; }

        /// <summary>
        /// 方法配置
        /// </summary>
        public List<MethodConfig> MethodConfigs { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public InterfaceConfig()
        {
            PreConfig = new BaseConfig();
            ProConfig = new BaseConfig();
            MethodConfigs = new List<MethodConfig>();
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public InterfaceConfig(long mallID)
        {
            MallID = mallID;
            PreConfig = new BaseConfig();
            ProConfig = new BaseConfig();
            MethodConfigs = new List<MethodConfig>();
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }

    /// <summary>
    /// 基础配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class BaseConfig
    {
        /// <summary>
        /// 停车基地址
        /// </summary>
        public string ParkUrl { get; set; }

        /// <summary>
        /// 付费基地址
        /// </summary>
        public string ParkFeeUrl { get; set; }

        /// <summary>
        /// 停车密钥
        /// </summary>
        public string ParkEncryptKey { get; set; }

        /// <summary>
        /// 付费密钥
        /// </summary>
        public string ParkFeeEncryptKey { get; set; }

        /// <summary>
        /// 商户编号
        /// </summary>
        public string MerchantId { get; set; }

        /// <summary>
        /// 唯一标识Token
        /// </summary>
        public string Token { get; set; }

    }

    /// <summary>
    /// 接口参数
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class MethodConfig
    {
        /// <summary>
        /// 相对地址
        /// </summary>
        public string RelativeUrl { get; set; }

        /// <summary>
        /// 接口方法
        /// </summary>
        public string Method { get; set; }

        /// <summary>
        /// 方法类型 0|寻车  1|缴费
        /// </summary>
        public MethodType MethodType { get; set; }

        /// <summary>
        /// 通信类型
        /// </summary>
        public InterfaceType InterfaceType { get; set; }

        /// <summary>
        /// 发送数据
        /// </summary>
        public string PostData { get; set; }

        /// <summary>
        /// 内容类型
        /// </summary>
        public string ContentType { get; set; }

        /// <summary>
        ///  Http UserAgent
        /// </summary>
        public string UserAgent { get; set; }

        /// <summary>
        /// 自定义头
        /// </summary>
        public string Headers { get; set; }

        /// <summary>
        /// Http协议编码
        /// </summary>
        public string HttpEncoding { get; set; }

        /// <summary>
        /// 超时时间
        /// </summary>
        public int TimeOut { get; set; }

        /// <summary>
        /// 失败重试次数
        /// </summary>
        public int FailRetry { get; set; }

        /// <summary>
        /// 重试间隔
        /// </summary>
        public int RetryInterval { get; set; }

        /// <summary>
        /// 接口描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 该值确定是否使用 100-Continue 行为
        /// </summary>
        public bool? Expect100Continue { get; set; }

        /// <summary>
        /// 该值确定是否设置安全协议
        /// </summary>
        public bool? UseHttpsVersion { get; set; }

        /// <summary>
        /// 指定接受Accept
        /// </summary>
        public string Accept { get; set; }

        /// <summary>
        /// 设置Cookie
        /// </summary>
        public string Cookie { get; set; }

        /// <summary>
        /// Cookie类型
        /// </summary>
        public int? CookieType { get;set;}

        /// <summary>
        /// 设置CookieDomain
        /// </summary>
        public string CookieDomain { get; set; }
    }

    /// <summary>
    /// 熔断配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class FuseConfig
    {
        /// <summary>
        /// 秒
        /// </summary>
        public int Seconds { get; set; }

        /// <summary>
        /// 可超时次数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 预警标准
        /// </summary>
        public int WarningCount { get; set; }

        /// <summary>
        /// 通知人员
        /// </summary>
        public string NotifyPerson { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        //public Status Status { get; set; }

        public FuseConfig() { }

        public FuseConfig(int s, int c, string p) {
            Seconds = s;
            Count = c;
            NotifyPerson = p;
            //Status = Status.Normal;
        }
    }
}
