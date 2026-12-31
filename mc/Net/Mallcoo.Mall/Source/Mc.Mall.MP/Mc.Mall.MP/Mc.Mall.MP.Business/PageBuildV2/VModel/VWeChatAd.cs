using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    /// <summary>
    /// 微信广告
    /// </summary>
    public class VWeChatAd : VPageItem
    {
        public VWeChatAd(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo, long mallID, long userID, string userName, bool isPubModel)
                   : base(pageItem, sysResList, repo, mallID, userID, userName, isPubModel)
        {
        }
        protected override void ConvertPubModel()
        {
            PageItem = JsonConvert.DeserializeObject<WeChatAdPageItem>(JsonConvert.SerializeObject(PageItem));
        }
        protected override IPageItem SetData(IPageItem orgPageItem)
        {
            var orginModel = orgPageItem as WeChatAdPageItem;
            var model = PageItem as WeChatAdPageItem;

            //update
            orginModel.AdvertisingChannel = model.AdvertisingChannel;
            orginModel.WeChatID = model.WeChatID;
            orginModel.WechatAdType = model.WechatAdType;
            return orginModel;
        }
    }
}
