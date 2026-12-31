using Mc.ClientUser.Enum;
using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.HGY
{
    /// <summary>
    /// 花果园会员卡类型信息
    /// </summary>
    public class HGYCardModel
    {
        /// <summary>
        /// 会员卡类型id
        /// </summary>
        public long id { get; set; }
        /// <summary>
        /// 会员卡中文名称
        /// </summary>
        public string CardName_cn { get; set; }
        /// <summary>
        /// 会员卡英文名称
        /// </summary>
        public string CardName_en { get; set; }
        /// <summary>
        /// 卡等级
        /// </summary>
        public CardLevel CardLevel { get; set; }
        /// <summary>
        /// 会员卡图
        /// </summary>
        public string CardImg { get; set; }

        /// <summary>
        /// 第三方卡关联代码
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 是否为默认
        /// </summary>
        public bool IsDefault { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class HGYCardList
    {
        /// <summary>
        /// 卡列表
        /// </summary>
        public List<HGYCardModel> list { get; set; } = new List<HGYCardModel>();
    }
}
