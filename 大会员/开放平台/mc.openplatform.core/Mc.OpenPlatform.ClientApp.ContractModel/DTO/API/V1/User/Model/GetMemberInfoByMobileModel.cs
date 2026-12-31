using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [获取会员信息接口]返回结果
    /// </summary>
    public class GetMemberInfoByMobileModel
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
        /// 身份证件号码
        /// </summary>
        public string IDNum { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 学历
        /// </summary>
        public Education? Education { get; set; }

        /// <summary>
        /// 婚姻状况
        /// </summary>
        public Marital? Marital { get; set; }

        /// <summary>
        /// 是否有子女
        /// </summary>
        public HasChildren? HasChildren { get; set; }

        /// <summary>
        /// 子女个数
        /// </summary>
        public int? ChildrenCount { get; set; }

        /// <summary>
        /// 省市区
        /// </summary>
        public object ProvincialAreas { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 职业
        /// </summary>
        public string Business { get; set; }

        /// <summary>
        /// 收入
        /// </summary>
        public Income? Income { get; set; }

        /// <summary>
        /// 交通工具
        /// </summary>
        public Conveyance? Conveyance { get; set; }

        /// <summary>
        /// 微信号
        /// </summary>
        public string Wechat { get; set; }

        /// <summary>
        /// 推荐人
        /// </summary>
        public string Reference { get; set; }

        /// <summary>
        /// 业余爱好
        /// </summary>
        public List<Hobby> HobbyList { get; set; }

        /// <summary>
        /// 第三方卡号
        /// </summary>
        public string ThirdCardNo { get; set; }

        /// <summary>
        /// 是否接受邮递
        /// </summary>
        public bool IsPostal { get; set; }

        /// <summary>
        /// 关注信息
        /// </summary>
        public List<FocusInfo> FocusInfoList { get; set; }

        /// <summary>
        /// 接收信息方式
        /// </summary>
        public List<AcceptInfoType> AcceptInfoTypeList { get; set; }

        /// <summary>
        /// 购物喜好
        /// </summary>
        public List<ShoppingInterest> ShoppingInterestList { get; set; }

        /// <summary>
        /// 活动喜好
        /// </summary>
        public List<ActiveInterest> ActiveInterestList { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNO { get; set; }

        /// <summary>
        /// 邀请码
        /// </summary>
        public string InviteCode { get; set; }

        /// <summary>
        /// 备注1
        /// </summary>
        public object Remark1 { get; set; }

        /// <summary>
        /// 备注2
        /// </summary>
        public object Remark2 { get; set; }

        /// <summary>
        /// 备注3
        /// </summary>
        public object Remark3 { get; set; }

        /// <summary>
        /// 备注4
        /// </summary>
        public object Remark4 { get; set; }

        /// <summary>
        /// 备注5
        /// </summary>
        public object Remark5 { get; set; }

        /// <summary>
        /// 备注6
        /// </summary>
        public object Remark6 { get; set; }

        /// <summary>
        /// 备注7
        /// </summary>
        public object Remark7 { get; set; }

        /// <summary>
        /// 备注8
        /// </summary>
        public object Remark8 { get; set; }

        /// <summary>
        /// 备注9
        /// </summary>
        public object Remark9 { get; set; }

        /// <summary>
        /// 备注10
        /// </summary>
        public object Remark10 { get; set; }

        /// <summary>
        /// 备注11
        /// </summary>
        public object Remark11 { get; set; }

        /// <summary>
        /// 备注12
        /// </summary>
        public object Remark12 { get; set; }

        /// <summary>
        /// 备注13
        /// </summary>
        public object Remark13 { get; set; }

        /// <summary>
        /// 备注14
        /// </summary>
        public object Remark14 { get; set; }

        /// <summary>
        /// 备注15
        /// </summary>
        public object Remark15 { get; set; }

        /// <summary>
        /// 备注16
        /// </summary>
        public object Remark16 { get; set; }

        /// <summary>
        /// 备注17
        /// </summary>
        public object Remark17 { get; set; }

        /// <summary>
        /// 备注18
        /// </summary>
        public object Remark18 { get; set; }

        /// <summary>
        /// 备注19
        /// </summary>
        public object Remark19 { get; set; }

        /// <summary>
        /// 备注20
        /// </summary>
        public object Remark20 { get; set; }


    }
}
