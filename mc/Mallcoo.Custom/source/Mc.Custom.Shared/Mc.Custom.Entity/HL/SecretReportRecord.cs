using Mc.Custom.Enum.GHHL;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.HL
{
    /// <summary>
    /// 恒隆 handsfree 回执消息
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class SecretReportRecord : LIDEntity
    {

        /// <summary>
        /// FC1234567   对应的号池Key。
        /// </summary>
        public string pool_key { get; set; }

        /// <summary>
        /// 123456	绑定关系ID。
        /// </summary>
        public long? sub_id { get; set; }

        /// <summary>
        /// https://*****.oss-cn-shanghai.aliyuncs.com	录音下载URL。
        /// </summary>
        public string record_url { get; set; }

        /// <summary>
        /// https://****.oss-cn-shanghai.aliyuncs.com	放音录音URL。
        /// </summary>
        public string ring_record_url { get; set; }

        /// <summary>
        /// abcdef1234  话记录ID。 说明 call_id长度限制在100个字符以内。
        /// </summary>
        public string call_id { get; set; }

        /// <summary>
        /// 150****0000	AXB中的A号码。
        /// </summary>
        public string phone_no { get; set; }

        /// <summary>
        /// 170****0000	AXB中的X号码。
        /// </summary>
        public string secret_no { get; set; }

        /// <summary>
        /// 158****0000	AXB中的B号码或者N号码。
        /// </summary>
        public string peer_no { get; set; }

        /// <summary>
        /// 158****0000	被叫显号。
        /// </summary>
        public string called_display_no { get; set; }

        /// <summary>
        /// 1	呼叫类型。取值：
        /// 0：主叫，即phone_no打给peer_no。
        /// 1：被叫，即peer_no打给phone_no。
        /// 2：短信发送。
        /// 3：短信接收。
        /// 4：呼叫拦截。
        /// 5：短信收发拦截。
        /// </summary>
        public int? call_type { get; set; }

        /// <summary>
        /// 2017-09-01 12:00:00	主叫拨打时间。
        /// </summary>
        public string call_time { get; set; }

        /// <summary>
        /// 2017-09-01 12:01:00	被叫接听时间（通话计费开始时间）。如未接通，则等于release_time的时间。短信话单时，此值传短信接收时间。
        /// </summary>
        public string start_time { get; set; }

        /// <summary>
        /// 2017-09-01 12:01:00	呼叫被叫侧发起的时间。如未发起，则等于call_time的时间；短信话单时，此值传短信接收时间。
        /// </summary>
        public string call_out_time { get; set; }

        /// <summary>
        /// 2017-09-01 12:01:00	被叫响铃时间。如没有响铃时间，则等于call_out_time的时间。短信话单时，此值传短信接收时间。
        /// </summary>
        public string ring_time { get; set; }

        /// <summary>
        /// 2017-09-01 12:01:00	被叫空闲振铃时间。
        /// free_ring_time大于call_out_time表示被叫真实发生了振铃事件。
        /// free_ring_time和call_out_time相等表示未振铃。
        /// 如获取不到，则等于ring_time的时间。
        /// </summary>
        public string free_ring_time { get; set; }

        /// <summary>
        /// 2017-09-01 12:02:00	通话释放时间（通话计费结束时间）；短信话单时，此值传短信接收时间。
        /// 说明 release_time和start_time之差表示通话时长， 如果结果为0，说明呼叫未接通。
        /// </summary>
        public string release_time { get; set; }

        /// <summary>
        /// 1	短信长度。
        /// </summary>
        public int? sms_number { get; set; }

        /// <summary>
        /// 0	通话释放方向。 取值：
        /// 0：平台释放。
        /// 1：主叫挂断。
        /// 2：被叫挂断。
        /// </summary>
        public int? release_dir { get; set; }

        /// <summary>
        /// 123456	外部业务ID。
        /// </summary>
        public string out_id { get; set; }

        /// <summary>
        /// 0	未接通通话的原因归类。取值：
        /// 0：正常通话。
        /// 1：黑名单拦截。
        /// 2：无绑定关系。
        /// 3：呼叫限制。
        /// 4：其他。
        /// </summary>
        public int? unconnected_cause { get; set; }

        /// <summary>
        /// 1	释放原因。更多详情，请参见释放原因。
        /// </summary>
        public int? release_cause { get; set; }

        /// <summary>
        /// NO_SUBS_EXIST   无绑定关系时返回NO_SUBS_EXIST。
        /// </summary>
        public string control_msg { get; set; }


        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public virtual DateTime CreateTime { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public SecretReportRecord()
        {
            CreateTime = DateTime.Now;
        }

    }



}
