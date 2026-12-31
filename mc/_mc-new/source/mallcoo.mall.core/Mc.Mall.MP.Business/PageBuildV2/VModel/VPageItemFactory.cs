using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public class VPageItemFactory
    {
        public VPageItem GetVPageItem(IPageItem pageItem, IBaseETRepo repo, List<SysfunctionRes> sysResList, List<SysfunctionRes> rowResList, List<SysfunctionRes> bottomResList, List<SysfunctionRes> userInfoResList,
            long mallID,long userID,string userName, bool isPubModel, IPageItem bottomOrgPageItem = null, bool isCopyDraft = false)
        {
            VPageItem vPageItem = null;
            switch (pageItem.PageAsse)
            {
                case PageAsse.Navigator:
                    vPageItem = new VNavi(pageItem, sysResList, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.FocusPhotos:
                    vPageItem = new VFPhoto(pageItem, sysResList, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.Menu:
                    vPageItem = new VMenu(pageItem, sysResList, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.Row:
                case PageAsse.LongGraph:
                    vPageItem = new VRow(pageItem, rowResList, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.BottomMenu:
                    vPageItem = new VBottomMenu(pageItem, bottomOrgPageItem, bottomResList, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.Article:
                    vPageItem = new VArticle(pageItem, null, repo, mallID, userID, userName, isPubModel);
                    break;
                case PageAsse.Activity:
                case PageAsse.Discount:
                case PageAsse.Integral:
                case PageAsse.Member:
                case PageAsse.DyLongGraph:
                case PageAsse.GoodsFlow:
                    vPageItem = new VFlow(pageItem, null, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.Custom:
                    vPageItem = new VCustom(pageItem, null, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.UC_UserInfo:
                    vPageItem = new VUserInfo(pageItem, null, userInfoResList, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.UC_UserCard:
                    vPageItem = new VUserCard(pageItem, null, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.UC_UserCardPlus:
                    vPageItem = new VUserCardPlus(pageItem, null, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.UC_ECommerce:
                    vPageItem = new VECommerce(pageItem, null, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.Tuan_Seckill:
                    vPageItem = new VTuanSeckill(pageItem, null, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.Seckill:
                    vPageItem = new VSeckill(pageItem, null, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.General_Seckill:
                    vPageItem = new VGeneralSeckill(pageItem, null, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.Buoy:
                    vPageItem = new VBuoy(pageItem, null, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.Shop_Goods:
                    vPageItem = new VShopGoods(pageItem, null, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.VipMember:
                    vPageItem = new VVipMember(pageItem, null, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.VipMemberBottomMenu:
                    vPageItem = new VVipMemberBottomMenu(pageItem, null, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.VipMemberInterests:
                    vPageItem = new VVipInterests(pageItem, null, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.WechatAd:
                    vPageItem = new VWeChatAd(pageItem, null, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.Medal:
                    vPageItem = new VMedal(pageItem, null, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.AlipayMember:
                    vPageItem = new VAlipayMember(pageItem, null, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.Merchant_List:
                    vPageItem = new VMerchant(pageItem, null, repo, mallID, userID, userName, isPubModel);
                    break;

                case PageAsse.Empty:
                    vPageItem = new VEmptyPageItem(pageItem, null, repo, mallID, userID, userName, isPubModel);
                    break;

                default:
                    break;
            }

            vPageItem.IsCopyDraft = isCopyDraft;
            return vPageItem;
        }
    }
}
