using Mc.Coupon.API.ClientCode;
using Mc.Custom.Enum;
using Mc.Custom.Enum.PushPlan;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.PushPlan
{
    /// <summary>
    /// 推送计划
    /// </summary>
    public class PushPlan : LBaseMPEntity
    {
        /// <summary>
        /// 计划名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 营销对象
        /// </summary>
        public List<List<string>> MarketTargets { get; set; }

        /// <summary>
        /// 推送模板
        /// </summary>
        public PushTemplate Template { get; set; }

        /// <summary>
        /// 发布时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public virtual DateTime PublishTime { get; set; }

        /// <summary>
        /// 推送人数
        /// </summary>
        public int SendCount { get; set; }

        /// <summary>
        /// 发送状态
        /// </summary>
        public SendStatus SendStatus { get; set; } = SendStatus.UnSend;

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonIgnore]
        public string UpdateTimeStr
        {
            get
            {
                return this.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss");
            }
        }

        /// <summary>
        /// 发布时间
        /// </summary>
        [BsonIgnore]
        public string PublishTimeStr
        {
            get
            {
                if(this.SendStatus == SendStatus.Sended)
                {
                    return this.PublishTime.ToString("yyyy-MM-dd HH:mm:ss");
                }
                return "";
            }
        }

        /// <summary>
        /// 是否发送
        /// </summary>
        [BsonIgnore]
        public bool IsSend { get; set; }

        [BsonIgnore]
        public string SendStatusStr
        {
            get
            {
                return this.SendStatus.GetDesc();
            }
        }

        /// <summary>
        /// 营销消息类型
        /// </summary>
        public MsgType MsgType { get; set; } = MsgType.Message;

        [BsonIgnore]
        public string MsgTypeStr
        {
            get
            {
                return this.MsgType.GetDesc();
            }
        }

        /// <summary>
        /// 站内信
        /// </summary>
        public MailMessage MailMessage { get; set; }


        [BsonIgnore]
        public string SendMessage
        {
            get
            {
                if (this.MsgType == MsgType.Message)
                    return this.MailMessage?.Content??"";
                else
                {
                    if(this.Template.TemplateItems == null)
                    {
                        return this.Template.Example;
                    }
                    return string.Join("\n", this.Template.TemplateItems.Select(e => e.Label + "：" + e.Value));
                }
            }
        }
    }


    public class MailMessage
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }
    }

    /// <summary>
    /// 模板
    /// </summary>
    public class PushTemplate
    {
        /// <summary>
        /// 模板ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 模板名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 模板示例
        /// </summary>
        public string Example { get; set; }

        /// <summary>
        /// 模板内容
        /// </summary>
        public string Content { get; set; }

        public List<TemplateItem> TemplateItems { get; set; }

        /// <summary>
        /// 详情页
        /// </summary>
        public string TemplateUrl { get; set; }
    }

    public class TemplateItem
    {
        /// <summary>
        /// key: "character_string2"
        /// </summary>
        public string Key { get; set; }
        /// <summary>
        /// label: "积分余额"
        /// </summary>
        public string Label { get; set; }
        /// <summary>
        /// value: "222"
        /// </summary>
        public string Value { get; set; }
    }

    /// <summary>
    /// 营销对象
    /// </summary>
    public class MarketTarget
    {
        /// <summary>
        /// 标签
        /// </summary>
        public List<string> Targets { get; set; }
    }
}
