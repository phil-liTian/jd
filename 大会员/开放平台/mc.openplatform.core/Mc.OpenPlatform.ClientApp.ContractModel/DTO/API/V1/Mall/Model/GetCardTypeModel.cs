using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Mall
{
    /// <summary>
    /// [获取商场会员卡列表]返回结果
    /// </summary>
    public class GetCardTypeModel
    {
        /// <summary>
        /// 猫酷会员卡类型ID
        /// </summary>
        public long MallCardTypeID { get; set; }
        /// <summary>
        /// 猫酷会员卡名称
        /// </summary>
        public string MallCardName { get; set; }
        /// <summary>
        /// 第三方卡代码
        /// </summary>
        public string CardCode { get; set; }
        /// <summary>
        /// 会员卡卡样（图片）
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 是否为默认等级
        /// </summary>
        public bool IsDefault { get; set; }

        //
        // 摘要:
        //     会员卡等级 [0~10 数字越大等级越高]
        public CardLevel CardLevel { get; set; }
    }
}
