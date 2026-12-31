using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 获取降级和积分清零的提示
    /// </summary>
    public class MemberTipsRequest : BaseMallIdRequest
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 来源  1:表示首页  2:表示会员权益 3：积分换礼， 4.积分明细
        /// </summary>
        public int Source { get; set; } = 1;
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"Source:{Source}"+ base.GetSearchKey();
        }
    }
    /// <summary>
    /// 获取降级和积分清零的提示返回值
    /// </summary>
    public class MemberTipsResponse : ResponseModel<List<MemberTipsModel>>
    { 
    
    }
    /// <summary>
    /// 会员提示
    /// </summary>
    public class MemberTipsModel
    {
        /// <summary>
        /// 提示类型  1:降级提示，2：清零积分提示
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 跳转链接
        /// </summary>
        public string LinkUrl { get; set; }
    }
    /// <summary>
    /// 设置
    /// </summary>
    public class TipsConfigModel 
    {
        /// <summary>
        /// 降级的提示文案
        /// </summary>
        public string downGradeTitle { get; set; }
        /// <summary>
        /// 降级的跳转链接
        /// </summary>
        public string downGradeLink { get; set; }
        /// <summary>
        /// 积分清零的链接
        /// </summary>
        public string expiredBounsLink { get; set; }
        /// <summary>
        /// 是否在首页显示
        /// </summary>
        public bool isShowIndex { get; set; }
        /// <summary>
        /// 是否在礼品首页展示
        /// </summary>
        public bool isShowGiftIndex { get; set; }
        /// <summary>
        /// 是否在礼品首页展示
        /// </summary>
        public bool isShowPointList { get; set; }
        /// <summary>
        /// 积分换礼首页链接
        /// </summary>

        public string expiredBounsLinkByGiftIndex { get; set; }
        /// <summary>
        /// 积分明细链接
        /// </summary>
        public string expiredBounsLinkByPointList { get; set; }
    }
}
