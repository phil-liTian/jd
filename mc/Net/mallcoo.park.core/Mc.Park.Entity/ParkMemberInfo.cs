using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 停车场会员信息
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkMemberInfo
    {
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string UserMobile { get; set; }

        /// <summary>
        /// 卡手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 卡ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 卡等级
        /// </summary>
        public string CardGrade { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }

        public ParkMemberInfo() { }

        public ParkMemberInfo(string ub, string b, string cardId, string cardNo, string cardGrade, double bonus)
        {
            UserMobile = ub;
            Mobile = b;
            CardID = cardId;
            CardNo = cardNo;
            CardGrade = cardGrade;
            Bonus = bonus;
        }
    }
}
