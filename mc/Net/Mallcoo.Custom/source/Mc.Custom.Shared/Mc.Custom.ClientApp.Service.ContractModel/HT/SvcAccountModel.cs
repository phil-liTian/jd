using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.HT
{
    public class SvcAccountModel
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 储值卡金额
        /// </summary>
        public string Amount { get; set; }

        /// <summary>
        /// 储值卡列表
        /// </summary>
        public List<SvcItem> Svcs { get; set; }
        /// <summary>
        /// 微钱包金额
        /// </summary>
        public double WxAmount { get; set; } = 0d;
    }

    public class SvcItem
    {
        /// <summary>
        /// 储值卡名称
        /// </summary>
        public string Name { get; set; } = "储值卡";

        /// <summary>
        /// 储值卡号
        /// </summary>
        public string SvcNo { get; set; }

        /// <summary>
        /// 储值卡金额
        /// </summary>
        public string Amount { get; set; }
    }
}
