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
    public class VVipInterests : VPageItem
    {
        public VVipInterests(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo, long mallID, long userID, string userName, bool isPubModel)
                   : base(pageItem, sysResList, repo, mallID, userID, userName, isPubModel)
        {
        }
        protected override void ConvertPubModel()
        {
            PageItem = JsonConvert.DeserializeObject<VipInterestsPageItem>(JsonConvert.SerializeObject(PageItem));
        }
        protected override IPageItem SetData(IPageItem orgPageItem)
        {
            var orginModel = orgPageItem as VipInterestsPageItem ;
            var model = PageItem as VipInterestsPageItem;

            //update
            orginModel.MemberCardStyle = model.MemberCardStyle;
            orginModel.ShowCountByLine = model.ShowCountByLine;
            orginModel.Showeffect = model.Showeffect;
            orginModel.RevealRows = model.RevealRows;
            orginModel.MarginTop = model.MarginTop;
            orginModel.TitleStyle = model.TitleStyle;
            orginModel.TitleColer = model.TitleColer;
            orginModel.TitleImg = model.TitleImg;
            orginModel.NameColor = model.NameColor;
            orginModel.DescColor = model.DescColor;
            orginModel.SplitLineColor = model.SplitLineColor;
            return orginModel;
        }
    }
}
