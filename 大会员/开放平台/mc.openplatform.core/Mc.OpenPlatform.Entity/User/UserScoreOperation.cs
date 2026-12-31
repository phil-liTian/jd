using Mc.OpenPlatform.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Entity
{
    /// <summary>
    /// 用户积分操作表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserScoreOperation : IEntity<string>
    {
        /// <summary>
        /// 主建 = MD5(TransID + AppID)
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 事物ID（当前应用下不得重复，保证提交的唯一性）
        /// </summary>
        public string TransID { get; set; }

        /// <summary>
        /// 猫酷交易ID（消费积分猫酷交易ID）
        /// </summary>
        public string TradeID { get; set; }

        /// <summary>
        /// 用户在当前【开发者账号+项目（集团）】下的唯一标识(相当于用户ID)
        /// </summary>
        public string OpenUserID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }


        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ? ShopID { get; set; }

        /// <summary>
        /// 积分动作
        /// </summary>
        public ScoreEvent? ScoreEvent { get; set; }


        /// <summary>
        /// 积分操作类型
        /// </summary>
        public ScoreOperationType Type { get; set; }

        /// <summary>
        /// 接口名称
        /// </summary>
        public string APIName { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public int Score { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 成功时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SuccessTime { get; set; }

        /// <summary>
        /// 错误描述
        /// </summary>
        public string ErrorDesc { get; set; }
    }
}
