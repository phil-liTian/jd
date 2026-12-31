package com.jd.mallcoo.mp.mp.core.business.PageBuild.VModel;

import com.jd.mallcoo.mp.common.enums.CommonEnum;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.IPageItem;
import com.jd.mallcoo.mp.pojo.entity.SysfunctionRes;
import com.jd.mallcoo.mp.mp.core.business.PageBuild.VPageItem;
import org.springframework.stereotype.Component;

import java.util.List;

@Component
public class VPageItemFactory {

    public VPageItem getVPageItem(IPageItem pageItem, Object repo, List<SysfunctionRes> sysResList,
            List<SysfunctionRes> rowResList, List<SysfunctionRes> bottomResList, List<SysfunctionRes> userInfoResList,
            long mallID, long userID, String userName, boolean isPubModel, IPageItem bottomOrgPageItem,
            boolean isCopyDraft) {
        
        if (pageItem == null || pageItem.getPageAsse() == null) {
            return null;
        }
        
        VPageItem vPageItem = null;
        PageAsse pageAsse = CommonEnum.getEnum(pageItem.getPageAsse(), PageAsse.class);
        
        switch (pageAsse) {
            case Navigator:
                vPageItem = new VNavi(pageItem, sysResList, repo, mallID, userID, userName, isPubModel);
                break;

            case FocusPhotos:
                vPageItem = new VFPhoto(pageItem, sysResList, repo, mallID, userID, userName, isPubModel);
                break;

            case Menu:
                vPageItem = new VMenu(pageItem, sysResList, repo, mallID, userID, userName, isPubModel);
                break;

            case Row:
            case LongGraph:
                vPageItem = new VRow(pageItem, rowResList, repo, mallID, userID, userName, isPubModel);
                break;

            case BottomMenu:
                vPageItem = new VBottomMenu(pageItem, bottomOrgPageItem, bottomResList, repo, mallID, userID, userName, isPubModel, isCopyDraft);
                break;

            case Article:
                vPageItem = new VArticle(pageItem, null, repo, mallID, userID, userName, isPubModel);
                break;

            case Activity:
            case Discount:
            case Integral:
            case Member:
            case DyLongGraph:
            case GoodsFlow:
                vPageItem = new VFlow(pageItem, null, repo, mallID, userID, userName, isPubModel);
                break;

            case Custom:
                vPageItem = new VCustom(pageItem, null, repo, mallID, userID, userName, isPubModel);
                break;

            case UC_UserInfo:
                vPageItem = new VUserInfo(pageItem, null, userInfoResList, repo, mallID, userID, userName, isPubModel);
                break;

            case UC_UserCard:
                vPageItem = new VUserCard(pageItem, null, repo, mallID, userID, userName, isPubModel);
                break;

            case UC_UserCardPlus:
                vPageItem = new VUserCardPlus(pageItem, null, repo, mallID, userID, userName, isPubModel);
                break;

            case Empty:
                vPageItem = new VEmptyPageItem(pageItem, null, repo, mallID, userID, userName, isPubModel);
                break;

            default:
                break;
        }

        if (vPageItem != null) {
            vPageItem.setCopyDraft(isCopyDraft);
        }
        return vPageItem;
    }

    public VPageItem getVPageItem(IPageItem pageItem, Object repo, List<SysfunctionRes> sysResList,
            List<SysfunctionRes> rowResList, List<SysfunctionRes> bottomResList, List<SysfunctionRes> userInfoResList,
            long mallID, long userID, String userName, boolean isPubModel) {
        return getVPageItem(pageItem, repo, sysResList, rowResList, bottomResList, userInfoResList,
                mallID, userID, userName, isPubModel, null, false);
    }
}