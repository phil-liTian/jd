package com.jd.mallcoo.mp.mp.core.business.pqr;

import com.jd.mallcoo.mp.common.enums.ActivityType;
import com.jd.mallcoo.mp.common.enums.TargetPageType;
import com.jd.mallcoo.mp.mp.core.config.WebConfig;
import org.springframework.stereotype.Service;

/**
 * PQR公共服务
 * 对应C#的 Mc.Mall.MP.Service.PQR.PQRCommonService
 */
@Service
public class PqrCommonService {

    /**
     * 编译SP版URL
     *
     * @param type           活动类型
     * @param viewType       视图类型
     * @param mallId         商场ID
     * @param refId          关联ID
     * @param url            URL
     * @param categoryId     分类ID
     * @param subCategoryId  子分类ID
     * @return 编译后的URL
     */
    public String urlCompileSp(ActivityType type, TargetPageType viewType, Long mallId,
                               Long refId, String url, Long categoryId, Long subCategoryId) {
        return urlCompileSp(type != null ? type.getCode() : null, viewType, mallId, refId, url, categoryId, subCategoryId);
    }

    /**
     * 编译SP版URL (Integer类型活动类型版本)
     *
     * @param activityType   活动类型代码
     * @param viewType       视图类型
     * @param mallId         商场ID
     * @param refId          关联ID
     * @param url            URL
     * @param categoryId     分类ID
     * @param subCategoryId  子分类ID
     * @return 编译后的URL
     */
    public String urlCompileSp(Integer activityType, TargetPageType viewType, Long mallId,
                               Long refId, String url, Long categoryId, Long subCategoryId) {
        String link = "";
        Long cateId = categoryId != null ? categoryId : -1L;
        Long subCateId = subCategoryId != null ? subCategoryId : -1L;

        String activityIndexUrl = WebConfig.getSiteDomainSPLapp() + "a/home/{0}/promotion/index?t=1&orderF=5&IsNew=true";
        String activityListUrl = WebConfig.getSiteDomainSPLapp() + "a/home/{0}/promotion/list?t=1&cateID={1}&subCateID={2}&orderF=5&IsNew=true";
        String activityDetailUrl = WebConfig.getSiteDomainSPLapp() + "a/home/{0}/activity/detail?id={1}";
        String promotionIndexUrl = WebConfig.getSiteDomainSPLapp() + "a/home/{0}/promotion/index?t=2&orderF=5&IsNew=true";
        String promotionListUrl = WebConfig.getSiteDomainSPLapp() + "a/home/{0}/promotion/list?t=2&cateID={1}&subCateID={2}&orderF=5&IsNew=true";
        String promotionDetailUrl = WebConfig.getSiteDomainSPLapp() + "a/home/{0}/promotion/detail?id={1}";
        String tuanListUrl = WebConfig.getSiteDomainSPLapp() + "a/tuan/{0}/tuan/index";
        String tuanDetailUrl = WebConfig.getSiteDomainSPLapp() + "a/tuan/{0}/tuan/detail?tid={1}";
        String shopListUrl = WebConfig.getSiteDomainSPLapp() + "a/home/{0}/shop/list";
        String shopDetailUrl = WebConfig.getSiteDomainSPLapp() + "a/home/{0}/shop/detail?id={1}&_st_type={1}";
        String resShopListUrl = WebConfig.getSiteDomainSPLapp() + "a/home/{0}/food/list";
        String movieShopListUrl = WebConfig.getSiteDomainSPLapp() + "a/movie/{0}";
        String movieShopDetailUrl = WebConfig.getSiteDomainSPLapp() + "a/home/{0}/shop/detail?id={1}";
        String luckDrawDetailUrl = WebConfig.getSiteDomainSPLuckDraw() + "{0}/?biid={1}";
        String incentiveListUrl = WebConfig.getSiteDomainSPLapp() + "a/incentive/{0}/";
        String incentiveDetailUrl = WebConfig.getSiteDomainSPLapp() + "a/incentive/{0}/IncentiveInfo/detail?ibrID={1}";

        if (viewType == TargetPageType.List) {
            link = compileListUrl(activityType, mallId, cateId, subCateId, activityIndexUrl, activityListUrl,
                    promotionIndexUrl, promotionListUrl, tuanListUrl, shopListUrl, resShopListUrl,
                    movieShopListUrl, incentiveListUrl);
        } else if (viewType == TargetPageType.Detail) {
            link = compileDetailUrl(activityType, mallId, refId, activityDetailUrl, promotionDetailUrl, tuanDetailUrl,
                    shopDetailUrl, movieShopDetailUrl, luckDrawDetailUrl, incentiveDetailUrl);
        } else if (viewType == TargetPageType.WebView || viewType == TargetPageType.Link) {
            link = url;
        }
        return link;
    }

    private String compileListUrl(Integer activityType, Long mallId, Long cateId, Long subCateId,
                                   String activityIndexUrl, String activityListUrl,
                                   String promotionIndexUrl, String promotionListUrl,
                                   String tuanListUrl, String shopListUrl, String resShopListUrl,
                                   String movieShopListUrl, String incentiveListUrl) {
        if (activityType == null) {
            return "";
        }
        if (activityType == ActivityType.Activity.getCode()) {
            if (cateId == -1) {
                return String.format(activityIndexUrl, mallId);
            } else {
                return String.format(activityListUrl, mallId, cateId, subCateId);
            }
        } else if (activityType == ActivityType.Promotion.getCode()) {
            if (cateId == -1) {
                return String.format(promotionIndexUrl, mallId);
            } else {
                return String.format(promotionListUrl, mallId, cateId, subCateId);
            }
        } else if (activityType == ActivityType.MallGroupon.getCode()) {
            return String.format(tuanListUrl, mallId);
        } else if (activityType == ActivityType.Shop.getCode()) {
            return String.format(shopListUrl, mallId);
        } else if (activityType == ActivityType.ResShop.getCode()) {
            return String.format(resShopListUrl, mallId);
        } else if (activityType == ActivityType.Movie.getCode()) {
            return String.format(movieShopListUrl, mallId);
        } else if (activityType == ActivityType.Incentive.getCode()) {
            return String.format(incentiveListUrl, mallId);
        }
        return "";
    }

    private String compileDetailUrl(Integer activityType, Long mallId, Long refId,
                                     String activityDetailUrl, String promotionDetailUrl,
                                     String tuanDetailUrl, String shopDetailUrl,
                                     String movieShopDetailUrl, String luckDrawDetailUrl,
                                     String incentiveDetailUrl) {
        if (activityType == null) {
            return "";
        }
        if (activityType == ActivityType.Activity.getCode()) {
            return String.format(activityDetailUrl, mallId, refId);
        } else if (activityType == ActivityType.Promotion.getCode()) {
            return String.format(promotionDetailUrl, mallId, refId);
        } else if (activityType == ActivityType.MallGroupon.getCode()) {
            return String.format(tuanDetailUrl, mallId, refId);
        } else if (activityType == ActivityType.Shop.getCode() || activityType == ActivityType.ResShop.getCode()) {
            return String.format(shopDetailUrl, mallId, refId);
        } else if (activityType == ActivityType.Movie.getCode()) {
            return String.format(movieShopDetailUrl, mallId, refId);
        } else if (activityType == ActivityType.LuckDraw.getCode()) {
            return String.format(luckDrawDetailUrl, mallId, refId);
        } else if (activityType == ActivityType.Incentive.getCode()) {
            return String.format(incentiveDetailUrl, mallId, refId);
        }
        return "";
    }
}
