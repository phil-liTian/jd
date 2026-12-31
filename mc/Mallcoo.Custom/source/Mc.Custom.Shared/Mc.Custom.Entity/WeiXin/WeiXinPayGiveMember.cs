using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.WeiXin
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class WeiXinPayGiveMember : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        public long MallID { get; set; }

        /// <summary>
        /// 微信会员卡ID
        /// </summary>
        public string card_id { get; set; }
        /// <summary>
        /// 单次消费送会员卡的金额下限 ，元   需转换为分
        /// </summary>
        public double least_cost { get; set; }
        /// <summary>
        /// 单次消费送会员卡的金额上限 ，元   需转换为分
        /// </summary>
        public double max_cost { get; set; }
        /// <summary>
        /// 商户自定义领卡网页链接，填入 后点击支付即会 员消息会跳转至商户网页领卡
        /// </summary>
        public string jump_url { get; set; }
        /// <summary>
        /// 商户号列表，是一个数组结构，建议单词 请求100个以下商户号
        /// </summary>
        public List<string> mchid_list { get; set; }
        /// <summary>
        /// 规则开始时间   需转换为时间戳
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime begin_time { get; set; }
        /// <summary>
        /// 规则结束时间   需转换为时间戳
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime end_time { get; set; }

        public bool Enable { get; set; }

        /// <summary>
        /// 规则id，供后续修改删除使用
        /// </summary>
        public string rule_id { get; set; }
        /// <summary>
        /// 设置成功的mchid列表
        /// </summary>
        public List<string> succ_list { get; set; }
        /// <summary>
        /// 设置失败的mchid列表
        /// </summary>
        public List<string> fail_list { get; set; }
    }
}
