using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    public class CheckCodeRequest : RequestModel
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 验证码类型
        /// </summary>
        public SMSType SMSType { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string Code { get; set; }
    }

    public class GetMallCardRequest: CommonRequest
    {

    }

    public class CommonRequest:RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        //
        // 摘要:
        //     是否获取实时积分
        public bool ISRealBonus { get; set; }
        /// <summary>
        /// 根据卡号获取用户信息
        /// </summary>
        public string CardNo { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }

    public class IDCommonRequest : RequestModel, ISearchKey
    {
        public long ID { get; set; }
        public string GetSearchKey()
        {
            return $"id:{ID}";
        }
    }

    public class GetUserAndMallCardResponse : ResponseModel<GetUserAndMallCardModel>
    {

    }
    public class GetUserAndMallCardModel
    {
        //
        // 摘要:
        //     头像
        public string Avatar { get; set; }
        //
        // 摘要:
        //     生日
        public DateTime? Birthday { get; set; }
        //
        // 摘要:
        //     积分(当前拥有的)
        public double Bonus { get; set; }
        //
        // 摘要:
        //     手机号
        public string Mobile { get; set; }
        //
        // 摘要:
        //     会员卡等级
        public CardLevel CardLevel { get; set; }
        //
        // 摘要:
        //     卡号 （会员卡卡号）
        public string CardNo { get; set; }
        //
        // 摘要:
        //     卡图片
        public string CardPhoto { get; set; }
        //
        // 摘要:
        //     当前会员卡名称（等级）
        public string CardTitle { get; set; }

        //
        // 摘要:
        //     /// cardID ///
        public long? CardTypeID { get; set; }

        //
        // 摘要:
        //     升级后会员卡名称
        public string CardTitleUP { get; set; }
        //
        // 摘要:
        //     会员卡升级起始积分
        public double CardDegreedeBonus { get; set; }
        //
        // 摘要:
        //     积分(累计的)
        public double TotalBonus { get; set; }
        /// <summary>
        /// 消费总额(累计的)
        /// </summary>
        public double TotalConsume { get; set; }
        //
        // 摘要:
        //     升级所需积分
        public double UpdateBonus { get; set; }
        //
        // 摘要:
        //     姓名
        public string UserName { get; set; }
        //
        // 摘要:
        //     昵称
        public string NickName { get; set; }
        //
        // 摘要:
        //     会员卡二维码
        public string QrCode { get; set; }
        //
        // 摘要:
        //     外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
        public string RefID { get; set; }

        //
        // 摘要:
        //     性别
        public GenderType? Gender { get; set; }
        //
        // 摘要:
        //     邮箱
        public string Email { get; set; }

        //
        // 摘要:
        //     注册时间
        public DateTime RegisterTime { get; set; }
        //
        // 摘要:
        //     身份证件号码
        public string IDNum { get; set; }
    }



    public class XTDValidateRequest : RequestModel, ISearchKey
    {
        //
        // 摘要:
        //     商场ID
        public long MallID { get; set; }
        //
        // 摘要:
        //     手机
        public string Mobile { get; set; }
        //
        // 摘要:
        //     用户ID
        public long UserID { get; set; }

        //
        // 摘要:
        //     会员标签id
        public List<long> MemberTagIDs { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},mobile:{Mobile}";
        }

    }

    public class DelayRequest : RequestModel
    {
        public long MallID { get; set; } = 10232;

        public int MiniSeconds { get; set; } = 1000;
    }

    public class ExMallCardModel
    {
        //
        // 摘要:
        //     头像
        public string Avatar { get; set; }
       
        //
        // 摘要:
        //     积分(当前拥有的)
        public double Bonus { get; set; }
        //
        // 摘要:
        //     手机号
        public string Mobile { get; set; }
       
        //
        // 摘要:
        //     卡号 （会员卡卡号）
        public string CardNo { get; set; }
       
        //
        // 摘要:
        //     当前会员卡名称（等级）
        public string CardTitle { get; set; }
        //
        // 摘要:
        //     会员卡等级
        public CardLevel CardLevel { get; set; }
        //
        // 摘要:
        //     姓名
        public string UserName { get; set; }
       
        //
        // 摘要:
        //     二维码
        public string QrCode { get; set; }

        //
        // 摘要:
        //     外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
        public string RefID { get; set; }

    }

}
