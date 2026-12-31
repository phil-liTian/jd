using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 支付宝用户资料
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AlipayUserInfo : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// mallcoo用户ID
        /// </summary>
        public long UID { get; set; }
        //
        // 摘要:
        //     证件号码，结合证件类型使用.
        public string CertNo { get; set; }
        //
        // 摘要:
        //     0:身份证 1:护照 2:军官证 3:士兵证 4:回乡证 5:临时身份证 6:户口簿 7:警官证 8:台胞证 9:营业执照 10:其它证件 11:港澳居民来往内地通行证
        //     12:台湾居民来往大陆通行证
        public string CertType { get; set; }
        //
        // 摘要:
        //     用户所在城市
        public string City { get; set; }
        //
        // 摘要:
        //     用户所在国家
        public string Country { get; set; }
        //
        // 摘要:
        //     用户头像，最后一个数值代表正方形头像大小（有0、46、64、96、132数值可选，0代表640*640正方形头像），用户没有头像时该项为空。若用户更换头像，原有头像URL将失效。
        public string HeadImgUrl { get; set; }
        //
        // 摘要:
        //     是否通过实名认证。T是通过 F是没有实名认证。
        public string IsCertified { get; set; }
        //
        // 摘要:
        //     是否是学生
        public string IsStudentCertified { get; set; }
        //
        // 摘要:
        //     手机号码。
        public string Mobile { get; set; }
        //
        // 摘要:
        //     用户的昵称
        public string NickName { get; set; }
        //
        // 摘要:
        //     用户的标识，对当前公众号唯一（ali平台此字段为userID）
        public string OpenID { get; set; }
        //
        // 摘要:
        //     个人用户生日。
        public string PersonBirthday { get; set; }
        /// <summary>
        /// 权益
        /// </summary>
        public List<string> Privilege { get; set; }
        //
        // 摘要:
        //     用户所在省份
        public string Province { get; set; }
        //
        // 摘要:
        //     用户的性别，值为1时是男性，值为2时是女性，值为0时是未知
        public int Sex { get; set; }
        //
        // 摘要:
        //     只有在用户将公众号绑定到微信开放平台帐号后，才会出现该字段。
        public string Unionid { get; set; }
        //
        // 摘要:
        //     若用户是个人用户，则是用户的真实姓名；若是企业用户，则是企业名称。
        public string UserName { get; set; }
        //
        // 摘要:
        //     用户状态（Q/T/B/W）。 Q代表快速注册用户 T代表已认证用户 B代表被冻结账户 W代表已注册，未激活的账户
        public string UserStatus { get; set; }
        //
        // 摘要:
        //     用户类型（1/2） 1代表公司账户2代表个人账户
        public string UserType { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        public AlipayUserInfo()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }


    }
}
