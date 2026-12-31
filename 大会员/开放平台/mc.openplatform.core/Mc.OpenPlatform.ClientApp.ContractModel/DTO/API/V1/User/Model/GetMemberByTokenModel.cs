using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [获取会员信息接口]返回结果
    /// </summary>
    public class GetMemberByTokenModel
    {
        /// <summary>
        /// 用户在当前应用下的唯一标识(相当于用户ID)
        /// </summary>
        public string OpenUserID { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 头像地址
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 国际电话区号
        /// </summary>
        public string InternationalMobileCode { get; set; }
        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户Token
        /// </summary>
        public string UserToken { get; set; }

        /// <summary>
        /// 微信OpenID
        /// </summary>
        public string WXOpenID { get; set; }

        /// <summary>
        /// 猫酷会员卡号
        /// </summary>
        public string MallCardNo { get; set; }

        /// <summary>
        /// 猫酷会员卡名称
        /// </summary>
        public string MallCardName { get; set; }

        /// <summary>
        /// 第三方会员ID
        /// </summary>
        public string ThirdPartyCardID { get; set; }

        /// <summary>
        /// 第三方会员卡号
        /// </summary>
        public string ThirdPartyCardNo { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double Score { get; set; }

        /// <summary>
        /// 过期时间（单位：分钟）
        /// </summary>
        public long Expires { get; set; }
        /// <summary>
        /// 猫酷会员卡类型ID
        /// </summary>
        public long MallCardTypeID { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 性别 1|男，2|女，0|不明的
        /// </summary>
        public int Gender { get; set; }

        /// <summary>
        /// 年龄
        /// </summary>
        public int? Age { get; set; }

        /// <summary>
        /// 生日
        /// </summary>
        public string Birthday { get; set; }

        /// <summary>
        /// 用户注册时间
        /// </summary>
        public DateTime? UserCreateTime { get; set; }

        /// <summary>
        /// 会员开卡时间
        /// </summary>
        public DateTime? MallCardApplyTime { get; set; }

        /// <summary>
        /// 开卡来源商场ID
        /// </summary>
        public long SourceMallID { get; set; }

    }
}
