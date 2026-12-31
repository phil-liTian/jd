using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    public class XTDBigScreenLoginResponse : ResponseModel<XTDBigScreenUserModel>
    {
    }

    public class XTDBigScreenUserModel
    {
        /// <summary>
        /// 设备号
        /// </summary>
        public string DeviceNo { get; set; }
       
        /// <summary>
        /// 第三方会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 卡等级
        /// </summary>
        public CardLevel CardLevel { get; set; }

        /// <summary>
        /// 猫酷会员卡名称
        /// </summary>
        public string MallCardName { get; set; }
        /// <summary>
        /// 猫酷会员卡类型ID
        /// </summary>
        public long MallCardTypeID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 微信Id
        /// </summary>
        public string OpenId { get; set; }
    }
}
