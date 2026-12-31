using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.UnionPay
{
    public class UnionPayPayMemberInfo : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }
        public long UID { get; set; }
        /// <summary>
        /// 开卡时间 yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string OpenDate { get; set; }
        /// <summary>
        /// 领卡渠道  ALIPAY：支付宝，WECHAT：微信
        /// </summary>
        public string ChannelType { get; set; }
        /// <summary>
        /// 商户识别码
        /// </summary>
        public string MctCode { get; set; }
        /// <summary>
        /// 卡模板编码
        /// </summary>
        public string MbrSysCode { get; set; }
        /// <summary>
        /// 用户openId
        /// </summary>
        public string OpenId { get; set; }
        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 用户授权
        /// </summary>
        public string AuthToken { get; set; }
        /// <summary>
        /// 卡模板Id
        /// </summary>
        public string CardId { get; set; }
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string UserMobile { get; set; }
        /// <summary>
        /// 用户性别
        /// </summary>
        public string UserSex { get; set; }
        /// <summary>
        /// 用户生日 如1988-01-01
        /// </summary>
        public string UserBirth { get; set; }
        /// <summary>
        /// 用户邮箱
        /// </summary>
        public string UserEmail { get; set; }
        /// <summary>
        /// 用户身份证号
        /// </summary>
        public string UserIdCard { get; set; }
        /// <summary>
        /// 详细地址
        /// </summary>
        public string UseAddre { get; set; }
        /// <summary>
        /// 城市
        /// </summary>
        public string UserCity { get; set; }
        /// <summary>
        /// 教育背景
        /// </summary>
        public string UserEducationBackgro { get; set; }
        /// <summary>
        /// 行业
        /// </summary>
        public string UserIndustry { get; set; }
        /// <summary>
        /// 收入
        /// </summary>
        public string UserIncome { get; set; }
        /// <summary>
        /// 兴趣爱好
        /// </summary>
        public string UserHabit { get; set; }
        /// <summary>
        /// 用户昵称
        /// </summary>
        public string UserNickName { get; set; }
    }
}
