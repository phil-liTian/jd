using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HGY
{
    /// <summary>
    /// 获取商场会员卡详情
    /// </summary>
    public class HGYCradDetail : BaseRequest
    {
        /// <summary>
        /// 会员卡id
        /// </summary>
        public long CardId { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallId { get; set; }
    }

    /// <summary>
    /// 会员卡详情
    /// </summary>
    public class CardDetail
    {
        /// <summary>
        /// 权益名称
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 权益图标
        /// </summary>
        public string TitleImage { get; set; }
        /// <summary>
        /// 权益内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 是否使用外部页面
        /// </summary>
        public bool IsOuterLink { get; set; }

        /// <summary>
        /// 外部页面地址
        /// </summary>
        public string OuterLinkUrl { get; set; }
    }
}
