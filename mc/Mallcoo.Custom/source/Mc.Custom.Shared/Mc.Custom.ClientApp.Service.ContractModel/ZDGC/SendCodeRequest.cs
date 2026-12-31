using Mc.ClientUser.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.ZDGC
{
    /// <summary>
    /// 发送短信验证码
    /// </summary>
    public class SendCodeRequest:BaseMallIdRequest
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"mobile:{Mobile};mallid:{Mallid}";
        }

    }
    /// <summary>
    /// 绑定业主
    /// </summary>
    public class BindOwnerRequest : BaseMallIdRequest
    {

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 验证码
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 关键字
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"mobile:{Mobile};mallid:{Mallid}";
        }
    }
    /// <summary>
    /// 配置信息
    /// </summary>
    public class AuthOwnerConfigModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long PromotionID { get; set; }
        /// <summary>
        /// 认证成功的显示的内容管理内容
        /// </summary>
        public long SuccessContentID { get; set; } = 0;
        /// <summary>
        /// 引导用户认证业主的图片链接
        /// </summary>
        public string GuideAuthImg { get; set; }
        /// <summary>
        /// 卡等级
        /// </summary>
        public CardLevel OwnerCardLevel { get; set; } = CardLevel.Level0;
        /// <summary>
        /// 卡id
        /// </summary>
        public long OwnerCardTypeID { get; set; } = 0;
        /// <summary>
        /// 卡名称
        /// </summary>
        public string OwnerCardName { get; set; }
    }
    /// <summary>
    /// 认证信息
    /// </summary>
    public class OwnerData 
    {
        /// <summary>
        /// 1:业主  0：非业主
        /// </summary>
        public string IsOwner { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public string Gender { get; set; }
        /// <summary>
        /// 年龄
        /// </summary>
        public string Age { get; set; }
        /// <summary>
        /// 生日
        /// </summary>
        public string Birthday { get; set; }
        /// <summary>
        /// 认证信息
        /// </summary>
        public List<OwnerInfoItem> OwnerInfo { get; set; }
    }
    /// <summary>
    /// 认证信息
    /// </summary>
    public class OwnerInfoItem 
    {
        /// <summary>
        /// 城市
        /// </summary>
        public string City { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string ProjName { get; set; }
    }
    /// <summary>
    /// 认证用户信息
    /// </summary>
    public class OwnerUser {
        /// <summary>
        /// 用户名称
        /// </summary>
        public string  UserName { get; set; }
        /// <summary>
        /// 卡名称
        /// </summary>
        public string  CardTitle { get; set; }

    }
}
