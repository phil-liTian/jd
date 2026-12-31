package com.jd.mallcoo.mp.mp.core.business.PageBuildV2.VModel;


import com.jd.mallcoo.mp.common.enums.CommonEnum;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.IBaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import org.springframework.stereotype.Component;

import java.util.List;

/**
 * VPageItem工厂类 - 通过构造器注入SysfuncBusiness
 */
@Component
public class VPageItemFactoryV2 {

    private final SysfuncBusiness sysfuncBusiness;

    public VPageItemFactoryV2(SysfuncBusiness sysfuncBusiness) {
        this.sysfuncBusiness = sysfuncBusiness;
    }

    public VPageItemV2 getVPageItem(IPageItem pageItem, IBaseETRepo repo, List<SysfunctionRes> sysResList,
                                    List<SysfunctionRes> rowResList, List<SysfunctionRes> bottomResList, List<SysfunctionRes> userInfoResList,
                                    Long mallID, Long userID, String userName, Boolean isPubModel, IPageItem bottomOrgPageItem,
                                    Boolean isCopyDraft) {

        if (pageItem == null || pageItem.getPageAsse() == null) {
            return null;
        }

        VPageItemV2 vPageItem = null;
        PageAsse pageAsse = CommonEnum.getEnum(pageItem.getPageAsse(), PageAsse.class);

        switch (pageAsse) {
            case Navigator:
                vPageItem = new VNavi(pageItem, sysResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
                break;

            case FocusPhotos:
                vPageItem = new VFPhoto(pageItem, sysResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
                break;

            case Menu:
                vPageItem = new VMenu(pageItem, sysResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
                break;

            case Row:
            case LongGraph:
                vPageItem = new VRow(pageItem, rowResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
                break;

            case BottomMenu:
                vPageItem = new VBottomMenu(pageItem, bottomOrgPageItem, bottomResList, repo, mallID, userID, userName, isPubModel, isCopyDraft);
                break;

            case Article:
                vPageItem = new VArticle(pageItem, null, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
                break;

            case Activity:
            case Discount:
            case Integral:
            case Member:
            case DyLongGraph:
            case GoodsFlow:
                vPageItem = new VFlow(pageItem, null, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
                break;

            case Custom:
                vPageItem = new VCustom(pageItem, null, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
                break;

            case UC_UserInfo:
                vPageItem = new VUserInfo(pageItem, null, userInfoResList, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
                break;

            case UC_UserCard:
                vPageItem = new VUserCard(pageItem, null, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
                break;

            case UC_UserCardPlus:
                vPageItem = new VUserCardPlus(pageItem, null, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
                break;

            case Empty:
                vPageItem = new VEmptyPageItem(pageItem, null, repo, mallID, userID, userName, isPubModel, sysfuncBusiness);
                break;

            default:
                break;
        }

        if (vPageItem != null) {
            vPageItem.setIsCopyDraft(isCopyDraft);
        }
        return vPageItem;
    }

    public VPageItemV2 getVPageItem(IPageItem pageItem, IBaseETRepo repo, List<SysfunctionRes> sysResList,
                                    List<SysfunctionRes> rowResList, List<SysfunctionRes> bottomResList, List<SysfunctionRes> userInfoResList,
                                    Long mallID, Long userID, String userName, Boolean isPubModel) {
        return getVPageItem(pageItem, repo, sysResList, rowResList, bottomResList, userInfoResList,
                mallID, userID, userName, isPubModel, null, false);
    }
}