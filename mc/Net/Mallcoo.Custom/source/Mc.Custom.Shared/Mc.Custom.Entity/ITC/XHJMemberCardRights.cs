using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.ITC
{
    /// <summary>
    /// 新鸿基 会员卡级对应会员权益列表
    /// </summary>
    public class XHJMemberCardRights : LBaseMPEntity
    {
        /// <summary>
        /// 权益名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 权益副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 权益描述
        /// </summary>
        public string Describe { get; set; }

        /// <summary>
        /// 权益Icon
        /// </summary>
        public string Image { get; set; }

        /// <summary>
        /// 是否是商户礼遇
        /// </summary>
        public bool IsShop { get; set; }

        /// <summary>
        /// 卡级名称
        /// </summary>
        public string CardTitle { get; set; }

        /// <summary>
        /// 卡级等级
        /// </summary>
        public int CardLevel { get; set; }

        /// <summary>
        /// 卡级图片
        /// </summary>
        public string CardPhoto { get; set; }

        /// <summary>
        /// 卡级ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; } = 0;

    }



}
