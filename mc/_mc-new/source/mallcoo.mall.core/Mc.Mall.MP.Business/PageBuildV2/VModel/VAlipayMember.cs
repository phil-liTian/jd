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
    public class VAlipayMember : VPageItem
    {
        public VAlipayMember(IPageItem pageItem, List<SysfunctionRes> sysResList, IBaseETRepo repo, long mallID, long userID, string userName, bool isPubModel)
                  : base(pageItem, sysResList, repo, mallID, userID, userName, isPubModel)
        {
        }
        protected override void ConvertPubModel()
        {
            PageItem = JsonConvert.DeserializeObject<AlipayMemberPageItem>(JsonConvert.SerializeObject(PageItem));
        }
        protected override IPageItem SetData(IPageItem orgPageItem)
        {
            var orginModel = orgPageItem as AlipayMemberPageItem;
            var model = PageItem as AlipayMemberPageItem;

            //update
            orginModel.SupportApplyList = model.SupportApplyList;
            orginModel.UserCardAvatar = model.UserCardAvatar;
            orginModel.UserCardName = model.UserCardName;
            orginModel.DisplayEffect = model.DisplayEffect;
            orginModel.UserCardColor = model.UserCardColor;
            orginModel.UserCardBgImg = model.UserCardBgImg;
            return orginModel;
        }
    }
}
