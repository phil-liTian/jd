using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Inner
{
    public class MemberCardConfigModel
    {
        public bool IsOpenVipCard { get; set; } = false;

        public List<MemberCardModel> MemberCards;
    }

    public class MemberCardModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID;

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        ///会员卡名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 是否付费会员
        /// </summary>
        public bool IsVipCard { get; set; } = false;
    }
}
