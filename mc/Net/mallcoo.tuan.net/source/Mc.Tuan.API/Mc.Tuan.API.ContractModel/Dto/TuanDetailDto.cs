using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Dto
{
    /// <summary>
    /// 团购详情传输对象
    /// </summary>
    public class TuanDetailDto : TuanDto
    {
        /// <summary>
        /// 购买须知
        /// </summary>
        public string Readme { get; set; }
        /// <summary>
        /// 团购说明
        /// </summary>
        public string Detail { get; set; }

        /// <summary>
        /// 图片地址
        /// </summary>
        public string SharePicture { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string ShareTitle { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        public string ShareContent { get; set; }
        /// <summary>
        /// 版本
        /// </summary>
        public int Version { get; set; }
        /// <summary>
        /// 会员卡类型
        /// </summary>
        public List<string> CardTypes { get; set; }

        /// <summary>
        /// 买家留言标题
        /// </summary>
        public string BuyerMsgTitle { get; set; }
        /// <summary>
        /// 买家留言提示文案
        /// </summary>
        public string BuyerMsgTip { get; set; }
        /// <summary>
        /// 是否必须填写留言
        /// </summary>
        public bool BuyerMsgRequired { get; set; }
        /// <summary>
        /// 起购数量
        /// </summary>
        public int BuyMinLimit { get; set; }

        /// <summary>
        /// H5分享图片地址
        /// </summary>
        public string HSharePicture { get; set; }
        /// <summary>
        /// H5分享标题
        /// </summary>
        public string HShareTitle { get; set; }
        /// <summary>
        /// H5分享内容
        /// </summary>
        public string HShareContent { get; set; }
        /// <summary>
        /// 是否支持用户转发和分享朋友圈
        /// </summary>
        public bool AllowShare { get; set; }
    }
}
