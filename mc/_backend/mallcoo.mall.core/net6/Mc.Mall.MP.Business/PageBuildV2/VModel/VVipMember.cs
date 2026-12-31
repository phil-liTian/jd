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
    /// 付费会员卡片
    /// </summary>
    public class VVipMember : VPageItem
    {
        public VVipMember(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo, long mallID, long userID, string userName, bool isPubModel)
                   : base(pageItem, sysResList, repo, mallID, userID, userName, isPubModel)
        {
        }
        protected override void ConvertPubModel()
        {
            PageItem = JsonConvert.DeserializeObject<VipMemberPageItem>(JsonConvert.SerializeObject(PageItem));
        }
        protected override IPageItem SetData(IPageItem orgPageItem)
        {
            var orginModel = orgPageItem as VipMemberPageItem;
            var model = PageItem as VipMemberPageItem;

            //update
            orginModel.ChoiseStyle = model.ChoiseStyle;
            orginModel.TitleColor = model.TitleColor;
            orginModel.TitleColorStyle = model.TitleColorStyle;
            orginModel.MemberFontColor = model.MemberFontColor;
            orginModel.FontColor = model.FontColor;
            orginModel.PriceColor = model.PriceColor;
            orginModel.BtnBgColor = model.BtnBgColor;
            orginModel.BtnFontColor = model.BtnFontColor;
            orginModel.InterestsImg = model.InterestsImg;
            return orginModel;
        }
    }
}
