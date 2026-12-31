package com.jd.mallcoo.open.api.web.service.event;

import com.jd.mallcoo.open.api.web.client.promotion.PromotionApiClient;
import com.jd.mallcoo.open.api.web.client.promotion.request.PromotionCategoryListRequest;
import com.jd.mallcoo.open.api.web.client.promotion.request.PromotionListRequest;
import com.jd.mallcoo.open.api.web.client.promotion.request.PromotionRequest;
import com.jd.mallcoo.open.api.web.client.promotion.response.PromotionCategoryModel;
import com.jd.mallcoo.open.api.web.client.promotion.response.PromotionModel;
import com.jd.mallcoo.open.api.web.client.promotion.response.UsedForType;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.event.*;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.Date;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 优惠促销服务
 * 对应C#: Mc.OpenPlatform.ClientApp.Service.Promotion.PromotionService
 */
@Slf4j
@Service
public class PromotionService {

    @Autowired
    private PromotionApiClient promotionApiClient;

    @Value("${web.image-cdn-domain:https://img.mallcoo.cn}")
    private String imageCdnDomain;

    // EventStateType 枚举值
    private static final int EVENT_STATE_NO_START = 0;    // 即将开始
    private static final int EVENT_STATE_IN_PROGRESS = 1; // 进行中
    private static final int EVENT_STATE_OVER = 2;        // 已结束

    /**
     * 活动优惠列表 (一年无访问)
     *
     * @param mallID 商场ID
     * @param sortField 排序字段 默认1
     * @param pageIndex 页码 默认1
     * @param pageSize 每页数量 默认10
     * @return 活动优惠列表
     */
    public APIResponse<List<EventModel>> getEventList(Long mallID, Integer sortField, Integer pageIndex, Integer pageSize) {
        if (mallID == null || mallID <= 0) {
            return APIResponse.fail(ClientCode.FAIL.getCode(), ClientCode.FAIL.getDescription());
        }

        try {
            PromotionListRequest request = new PromotionListRequest();
            request.setMallID(mallID);
            request.setSortField(sortField != null ? sortField : 1);
            request.setPageIndex(pageIndex != null ? pageIndex : 1);
            request.setPageSize(pageSize != null ? pageSize : 10);

            List<PromotionModel> listRes = promotionApiClient.getList(request);
            if (listRes == null) {
                return APIResponse.fail(ClientCode.FAIL.getCode(), "调用接口失败");
            }

            List<EventModel> eventList = listRes.stream()
                .map(x -> {
                    EventModel model = new EventModel();
                    model.setId(x.getId());
                    model.setName(x.getName());
                    model.setPhoto(getPhotoByUrl(x.getPhoto()));
                    model.setSubTitle(x.getSubTitle());
                    model.setStartTime(x.getStartTime());
                    model.setEndTime(x.getEndTime());
                    model.setState(x.getState());
                    return model;
                })
                .collect(Collectors.toList());

            return APIResponse.success(eventList);
        } catch (Exception ex) {
            log.error("PromotionService.getEventList error: ", ex);
            return APIResponse.fail(ClientCode.FAIL.getCode(), ClientCode.FAIL.getDescription());
        }
    }

    /**
     * 活动优惠详情 (一年无访问)
     *
     * @param id 活动ID
     * @param mallID 商场ID
     * @return 活动优惠详情
     */
    public APIResponse<EventDetailModel> getEvent(Long id, Long mallID) {
        if (id == null || id <= 0) {
            return APIResponse.fail(ClientCode.FAIL.getCode(), ClientCode.FAIL.getDescription());
        }

        try {
            PromotionRequest request = new PromotionRequest();
            request.setId(id);
            request.setMallID(mallID);

            PromotionModel promotion = promotionApiClient.get(request);
            if (promotion == null) {
                return APIResponse.fail(ClientCode.FAIL.getCode(), "调用接口失败");
            }

            EventDetailModel model = new EventDetailModel();
            model.setId(promotion.getId());
            model.setName(promotion.getName());
            model.setPhoto(getPhotoByUrl(promotion.getPhoto()));
            model.setArticle(promotion.getArticle());
            model.setPact(promotion.getPact());
            model.setStartTime(promotion.getStartTime());
            model.setEndTime(promotion.getEndTime());

            return APIResponse.success(model);
        } catch (Exception ex) {
            log.error("PromotionService.getEvent error: ", ex);
            return APIResponse.fail(ClientCode.FAIL.getCode(), ClientCode.FAIL.getDescription());
        }
    }

    // ========== 活动相关方法 ==========

    /**
     * 活动分类列表 (一天100次)
     *
     * @param mallID 商场ID
     * @param parentID 父级分类ID 默认0
     * @return 活动分类列表
     */
    public APIResponse<List<ActivityCategoryModel>> getActivityCategoryList(Long mallID, Long parentID) {
        if (mallID == null || mallID <= 0) {
            return APIResponse.fail(ClientCode.PARAMS_ERROR.getCode(), ClientCode.PARAMS_ERROR.getDescription());
        }

        try {
            PromotionCategoryListRequest request = new PromotionCategoryListRequest();
            request.setMallID(mallID);
            request.setUsedForType(UsedForType.ACTIVITY);
            request.setParentID(parentID != null ? parentID : 0L);

            List<PromotionCategoryModel> listRes = promotionApiClient.getCategoryList(request);
            if (listRes == null) {
                return APIResponse.fail(ClientCode.FAIL.getCode(), "调用接口失败");
            }

            List<ActivityCategoryModel> categoryList = listRes.stream()
                .map(x -> {
                    ActivityCategoryModel model = new ActivityCategoryModel();
                    model.setActivityCategoryID(x.getId());
                    model.setName(x.getName());
                    model.setTypeIcon(getPhotoByUrl(x.getTypeIcon()));
                    return model;
                })
                .collect(Collectors.toList());

            return APIResponse.success(categoryList);
        } catch (Exception ex) {
            log.error("PromotionService.getActivityCategoryList error: ", ex);
            return APIResponse.fail(ClientCode.ERROR.getCode(), ClientCode.ERROR.getDescription());
        }
    }

    /**
     * 活动列表 (一天3000次)
     *
     * @param mallID 商场ID
     * @param categoryID 分类ID
     * @param subCategoryID 子分类ID
     * @param sortField 排序字段
     * @param pageIndex 页码
     * @param pageSize 每页数量
     * @param state 状态
     * @return 活动列表
     */
    public APIResponse<List<ActivityModel>> getActivityList(
            Long mallID,
            Long categoryID,
            Long subCategoryID,
            Integer sortField,
            Integer pageIndex,
            Integer pageSize,
            Integer state) {

        if (mallID == null || mallID <= 0) {
            return APIResponse.fail(ClientCode.PARAMS_ERROR.getCode(), ClientCode.PARAMS_ERROR.getDescription());
        }

        try {
            PromotionListRequest request = new PromotionListRequest();
            request.setMallID(mallID);
            request.setUsedForType(UsedForType.ACTIVITY);
            request.setCategoryID(categoryID);
            request.setSubCategoryID(subCategoryID);
            request.setSortField(sortField != null ? sortField : 1);
            request.setPageIndex(pageIndex != null ? pageIndex : 1);
            request.setPageSize(pageSize != null ? pageSize : 10);
            if (state != null) {
                request.setState(state);
            }

            List<PromotionModel> listRes = promotionApiClient.getList(request);
            if (listRes == null) {
                return APIResponse.fail(ClientCode.FAIL.getCode(), "调用接口失败");
            }

            Date now = new Date();
            List<ActivityModel> activityList = listRes.stream()
                .map(x -> {
                    ActivityModel model = new ActivityModel();
                    model.setActivityID(x.getId());
                    model.setName(x.getName());
                    model.setSubTitle(x.getSubTitle());
                    model.setPhoto(getPhotoByUrl(x.getPhoto()));
                    model.setStartTime(x.getStartTime());
                    model.setEndTime(x.getEndTime());
                    model.setShowStartTime(x.getShowStartTime());
                    model.setShowEndTime(x.getShowEndTime());
                    model.setActivityCategoryID(x.getCategoryID());
                    model.setActivitySubCategoryID(x.getSubCategoryID());
                    model.setRank(x.getRank());
                    model.setCreateTime(x.getCreateTime());

                    // 计算状态
                    if (x.getStartTime() != null && x.getStartTime().after(now)) {
                        model.setState(EVENT_STATE_NO_START); // 即将开始
                    } else if (x.getEndTime() != null && x.getEndTime().before(now)) {
                        model.setState(EVENT_STATE_OVER); // 已结束
                    } else {
                        model.setState(EVENT_STATE_IN_PROGRESS); // 进行中
                    }
                    return model;
                })
                .collect(Collectors.toList());

            return APIResponse.success(activityList);
        } catch (Exception ex) {
            log.error("PromotionService.getActivityList error: ", ex);
            return APIResponse.fail(ClientCode.ERROR.getCode(), ClientCode.ERROR.getDescription());
        }
    }

    /**
     * 活动详情 (一天30000次)
     *
     * @param id 活动ID
     * @param mallID 商场ID
     * @return 活动详情
     */
    public APIResponse<ActivityDetailModel> getActivity(Long id, Long mallID) {
        if (id == null || id <= 0 || mallID == null || mallID <= 0) {
            return APIResponse.fail(ClientCode.PARAMS_ERROR.getCode(), ClientCode.PARAMS_ERROR.getDescription());
        }

        try {
            PromotionRequest request = new PromotionRequest();
            request.setId(id);
            request.setMallID(mallID);

            PromotionModel promotion = promotionApiClient.get(request);
            if (promotion == null) {
                return APIResponse.fail(ClientCode.FAIL.getCode(), "调用接口失败");
            }

            ActivityDetailModel model = new ActivityDetailModel();
            model.setActivityID(promotion.getId());
            model.setName(promotion.getName());
            model.setSubTitle(promotion.getSubTitle());
            model.setPhoto(getPhotoByUrl(promotion.getPhoto()));
            model.setArticle(promotion.getArticle());
            model.setPact(promotion.getPact());
            model.setStartTime(promotion.getStartTime());
            model.setEndTime(promotion.getEndTime());
            model.setRank(promotion.getRank());
            model.setActivityCategoryID(promotion.getCategoryID());
            model.setActivitySubCategoryID(promotion.getSubCategoryID());
            model.setIsNeedSign(promotion.getIsNeedSign());
            model.setIsAudit(promotion.getIsAudit());
            model.setSignStartTime(promotion.getSignStartTime());
            model.setSignEndTime(promotion.getSignEndTime());
            model.setIsDeductionBonus(promotion.getIsDeductionBonus());
            model.setDeductionBonus(promotion.getDeductionBonus());
            model.setTotalCountLimit(promotion.getTotalCountLimit());
            model.setIsBindMobile(promotion.getIsBindMobile());
            model.setIsNeedCardType(promotion.getIsNeedCardType());
            model.setIsAllCardType(promotion.getIsAllCardType());
            model.setMallCardTypeName(promotion.getMallCardTypeName());
            model.setMiniPageUrl(String.format("https://m.mallcoo.cn/a/hui/%d/activity/detailV2?id=%d", mallID, id));

            return APIResponse.success(model);
        } catch (Exception ex) {
            log.error("PromotionService.getActivity error: ", ex);
            return APIResponse.fail(ClientCode.ERROR.getCode(), ClientCode.ERROR.getDescription());
        }
    }

    // ========== 优惠相关方法 ==========

    /**
     * 优惠分类列表 (一天600次)
     *
     * @param mallID 商场ID
     * @param parentID 父级分类ID 默认0
     * @return 优惠分类列表
     */
    public APIResponse<List<com.jd.mallcoo.open.api.web.model.event.PromotionCategoryModel>> getPromotionCategoryList(Long mallID, Long parentID) {
        if (mallID == null || mallID <= 0) {
            return APIResponse.fail(ClientCode.PARAMS_ERROR.getCode(), ClientCode.PARAMS_ERROR.getDescription());
        }

        try {
            PromotionCategoryListRequest request = new PromotionCategoryListRequest();
            request.setMallID(mallID);
            request.setUsedForType(UsedForType.PROMOTION);
            request.setParentID(parentID != null ? parentID : 0L);

            List<PromotionCategoryModel> listRes = promotionApiClient.getCategoryList(request);
            if (listRes == null) {
                return APIResponse.fail(ClientCode.FAIL.getCode(), "调用接口失败");
            }

            List<com.jd.mallcoo.open.api.web.model.event.PromotionCategoryModel> categoryList = listRes.stream()
                .map(x -> {
                    com.jd.mallcoo.open.api.web.model.event.PromotionCategoryModel model = new com.jd.mallcoo.open.api.web.model.event.PromotionCategoryModel();
                    model.setActivityCategoryID(x.getId());
                    model.setName(x.getName());
                    model.setTypeIcon(getPhotoByUrl(x.getTypeIcon()));
                    return model;
                })
                .collect(Collectors.toList());

            return APIResponse.success(categoryList);
        } catch (Exception ex) {
            log.error("PromotionService.getPromotionCategoryList error: ", ex);
            return APIResponse.fail(ClientCode.ERROR.getCode(), ClientCode.ERROR.getDescription());
        }
    }

    /**
     * 优惠列表 (一天700次)
     *
     * @param mallID 商场ID
     * @param categoryID 分类ID
     * @param subCategoryID 子分类ID
     * @param sortField 排序字段
     * @param pageIndex 页码
     * @param pageSize 每页数量
     * @param state 状态
     * @return 优惠列表
     */
    public APIResponse<List<com.jd.mallcoo.open.api.web.model.event.PromotionModel>> getPromotionList(
            Long mallID,
            Long categoryID,
            Long subCategoryID,
            Integer sortField,
            Integer pageIndex,
            Integer pageSize,
            Integer state) {

        if (mallID == null || mallID <= 0) {
            return APIResponse.fail(ClientCode.PARAMS_ERROR.getCode(), ClientCode.PARAMS_ERROR.getDescription());
        }

        try {
            PromotionListRequest request = new PromotionListRequest();
            request.setMallID(mallID);
            request.setUsedForType(UsedForType.PROMOTION);
            request.setCategoryID(categoryID);
            request.setSubCategoryID(subCategoryID);
            request.setSortField(sortField != null ? sortField : 1);
            request.setPageIndex(pageIndex != null ? pageIndex : 1);
            request.setPageSize(pageSize != null ? pageSize : 10);
            if (state != null) {
                request.setState(state);
            }

            List<PromotionModel> listRes = promotionApiClient.getList(request);
            if (listRes == null) {
                return APIResponse.fail(ClientCode.FAIL.getCode(), "调用接口失败");
            }

            Date now = new Date();
            List<com.jd.mallcoo.open.api.web.model.event.PromotionModel> promotionList = listRes.stream()
                .map(x -> {
                    com.jd.mallcoo.open.api.web.model.event.PromotionModel model = new com.jd.mallcoo.open.api.web.model.event.PromotionModel();
                    model.setPromotionID(x.getId());
                    model.setName(x.getName());
                    model.setSubTitle(x.getSubTitle());
                    model.setPhoto(getPhotoByUrl(x.getPhoto()));
                    model.setStartTime(x.getStartTime());
                    model.setEndTime(x.getEndTime());
                    model.setPromotionCategoryID(x.getCategoryID());
                    model.setPromotionSubCategoryID(x.getSubCategoryID());
                    model.setRank(x.getRank());
                    model.setCreateTime(x.getCreateTime());

                    // 计算状态
                    if (x.getStartTime() != null && x.getStartTime().after(now)) {
                        model.setState(EVENT_STATE_NO_START); // 即将开始
                    } else if (x.getEndTime() != null && x.getEndTime().before(now)) {
                        model.setState(EVENT_STATE_OVER); // 已结束
                    } else {
                        model.setState(EVENT_STATE_IN_PROGRESS); // 进行中
                    }
                    return model;
                })
                .collect(Collectors.toList());

            return APIResponse.success(promotionList);
        } catch (Exception ex) {
            log.error("PromotionService.getPromotionList error: ", ex);
            return APIResponse.fail(ClientCode.ERROR.getCode(), ClientCode.ERROR.getDescription());
        }
    }

    /**
     * 优惠详情 (一天5000次)
     *
     * @param id 优惠ID
     * @param mallID 商场ID
     * @return 优惠详情
     */
    public APIResponse<PromotionDetailModel> getPromotion(Long id, Long mallID) {
        if (id == null || id <= 0 || mallID == null || mallID <= 0) {
            return APIResponse.fail(ClientCode.PARAMS_ERROR.getCode(), ClientCode.PARAMS_ERROR.getDescription());
        }

        try {
            PromotionRequest request = new PromotionRequest();
            request.setId(id);
            request.setMallID(mallID);

            PromotionModel promotion = promotionApiClient.get(request);
            if (promotion == null) {
                return APIResponse.fail(ClientCode.FAIL.getCode(), "调用接口失败");
            }

            // 处理优惠券奖励列表 (暂不实现，需要调用CouponApiClient)
            List<PromotionDetailModel.PromotionCoupon> couponList = null;

            PromotionDetailModel model = new PromotionDetailModel();
            model.setPromotionID(promotion.getId());
            model.setName(promotion.getName());
            model.setSubTitle(promotion.getSubTitle());
            model.setPhoto(getPhotoByUrl(promotion.getPhoto()));
            model.setArticle(promotion.getArticle());
            model.setPact(promotion.getPact());
            model.setStartTime(promotion.getStartTime());
            model.setEndTime(promotion.getEndTime());
            model.setRank(promotion.getRank());
            model.setPromotionCategoryID(promotion.getCategoryID());
            model.setPromotionSubCategoryID(promotion.getSubCategoryID());
            model.setCouponList(couponList);
            model.setMiniPageUrl(String.format("https://m.mallcoo.cn/a/hui/%d/promotion/detail?id=%d", mallID, id));

            return APIResponse.success(model);
        } catch (Exception ex) {
            log.error("PromotionService.getPromotion error: ", ex);
            return APIResponse.fail(ClientCode.ERROR.getCode(), ClientCode.ERROR.getDescription());
        }
    }

    /**
     * 获取图片完整URL
     * 对应C#: Mc.Web.Util.ImageUtility.GetPhotoByUrl
     *
     * @param photoUrl 图片路径
     * @return 完整URL
     */
    private String getPhotoByUrl(String photoUrl) {
        if (photoUrl == null || photoUrl.isEmpty()) {
            return photoUrl;
        }
        // 如果已经是完整URL，直接返回
        if (photoUrl.startsWith("http://") || photoUrl.startsWith("https://")) {
            return photoUrl;
        }
        // 拼接CDN域名
        return imageCdnDomain + (photoUrl.startsWith("/") ? photoUrl : "/" + photoUrl);
    }
}