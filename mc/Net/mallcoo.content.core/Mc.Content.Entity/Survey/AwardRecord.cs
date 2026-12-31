using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Entity.Survey
{
    public class AwardRecord : IEntity<string>
    {
        /// <summary>
        /// 领奖记录
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        public long MallID { get; set; }

        /// <summary>
        /// 调查ID
        /// </summary>
        public long SurveyID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 用户卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 抽奖
        /// </summary>
        public Lottery Lottery { get; set; }
        /// <summary>
        /// 券
        /// </summary>
        public Voucher Voucher { get; set; }
        /// <summary>
        /// 赠送积分成功 1:成功,-1失败,0-NA
        /// </summary>
        public int IsBonusSuccess { get; set; }
        /// <summary>
        /// 赠送游戏机会成功
        /// </summary>
        public int IsLotterySuccess { get; set; }
        /// <summary>
        /// 赠送券成功
        /// </summary>
        public int IsVoucherSuccess { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// GUID
        /// </summary>
        public string TraceID { get; set; }
        /// <summary>
        /// 是否已答卷
        /// </summary>
        public bool IsAnswered { get; set; }
        public AwardRecord()
        {
            CreateTime = DateTime.Now;
        }
    }
}
