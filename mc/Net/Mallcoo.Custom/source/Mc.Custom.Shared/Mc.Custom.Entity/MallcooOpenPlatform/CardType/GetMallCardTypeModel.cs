using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.MallcooOpenPlatform.CardType
{
    public class GetMallCardTypeModel
    {
        /// <summary>
        /// 猫酷会员卡名称
        /// </summary>
        public string MallCardName { get; set; }
        /// <summary>
        /// 猫酷会员卡类型ID
        /// </summary>
        public long MallCardTypeID { get; set; }
        /// <summary>
        /// 卡代码（非必填，第三方crm才有）
        /// </summary>
        public string CardCode { get; set; }
        /// <summary>
        /// 会员卡卡样（图片）
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 是否为默认会员卡
        /// </summary>
        public bool IsDefault { get; set; }
    }
}
