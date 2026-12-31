package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.newV2.VModel;

import com.jd.mallcoo.mp.common.enums.CommonEnum;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;

/**
 * 页面组件 handler 工厂 - 对应 .NET VPageItemFactory
 *
 * <p>根据 {@link PageAsse} 枚举创建对应的 {@link VPageItem} 子类实例。
 * 纯静态工厂，无 Spring 依赖，不持有任何 repo / service。
 */
public class VPageItemFactory {

    private VPageItemFactory() {
    }

    /**
     * 根据组件类型创建对应的 handler
     *
     * @param pageItem 组件数据
     * @return 对应 handler，未匹配到类型时返回 null
     */
    public static VPageItem create(IPageItem pageItem) {
        if (pageItem == null || pageItem.getPageAsse() == null) {
            return null;
        }
        PageAsse pageAsse = CommonEnum.getEnum(pageItem.getPageAsse(), PageAsse.class);
        if (pageAsse == null) {
            return null;
        }
        switch (pageAsse) {
            case Navigator:
                return new VNavi(pageItem);
            case FocusPhotos:
                return new VFPhoto(pageItem);
            case Menu:
                return new VMenu(pageItem);
            case Row:
            case LongGraph:
                return new VRow(pageItem);
            case BottomMenu:
                return new VBottomMenu(pageItem);
            case Article:
                return new VArticle(pageItem);
            case Activity:
            case Discount:
            case Integral:
            case Member:
            case DyLongGraph:
            case GoodsFlow:
                return new VFlow(pageItem);
            case Custom:
                return new VCustom(pageItem);
            case UC_UserInfo:
                return new VUserInfo(pageItem);
            case UC_UserCard:
                return new VUserCard(pageItem);
            case UC_UserCardPlus:
                return new VUserCardPlus(pageItem);
            case UC_ECommerce:
                return new VECommerce(pageItem);
            case Tuan_Seckill:
                return new VTuanSeckill(pageItem);
            case Seckill:
                return new VSeckill(pageItem);
            case General_Seckill:
                return new VGeneralSeckill(pageItem);
            case Buoy:
                return new VBuoy(pageItem);
            case Merchant_List:
                return new VMerchant(pageItem);
            case Shop_Goods:
                return new VShopGoods(pageItem);
            case AlipayMember:
                return new VAlipayMember(pageItem);
            case VipMember:
                return new VVipMember(pageItem);
            case VipMemberBottomMenu:
                return new VVipMemberBottomMenu(pageItem);
            case VipMemberInterests:
                return new VVipInterests(pageItem);
            case WechatAd:
                return new VWeChatAd(pageItem);
            case Medal:
                return new VMedal(pageItem);
            case Empty:
                return new VEmptyPageItem(pageItem);
            default:
                return null;
        }
    }
}
