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
    public class VVipMemberBottomMenu : VPageItem
    {
        public VVipMemberBottomMenu(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo, long mallID, long userID, string userName, bool isPubModel)
                   : base(pageItem, sysResList, repo, mallID, userID, userName, isPubModel)
        {
        }
        protected override void ConvertPubModel()
        {
            PageItem = JsonConvert.DeserializeObject<VipMemberBottomMenuPageItem>(JsonConvert.SerializeObject(PageItem));
        }
        protected override IPageItem SetData(IPageItem orgPageItem)
        {
            var orginModel = orgPageItem as VipMemberBottomMenuPageItem;
            var model = PageItem as VipMemberBottomMenuPageItem;

            //update
            orginModel.CardStyle = model.CardStyle;
            orginModel.LeftBtnBGColor = model.LeftBtnBGColor;
            orginModel.LeftBtnFontColor = model.LeftBtnFontColor;
            orginModel.BtnBGColor = model.BtnBGColor;
            orginModel.BtnFontColor = model.BtnFontColor;
            orginModel.BottomColor = model.BottomColor;
            orginModel.ShareBtnImg = model.ShareBtnImg;
            orginModel.ExchangeBtnImg = model.ExchangeBtnImg;
            orginModel.ShareImg = model.ShareImg;
            orginModel.ShareContent = model.ShareContent;
            return orginModel;
        }
    }
}
