package com.jd.mallcoo.open.api.web.service.groupon;

import com.jd.mallcoo.open.api.web.client.groupon.GrouponApiClient;
import com.jd.mallcoo.open.api.web.client.groupon.request.AddUserBuyChanceRequest;
import com.jd.mallcoo.open.api.web.client.groupon.request.GetCategoryListRequest;
import com.jd.mallcoo.open.api.web.client.groupon.request.GetTuanListRequest;
import com.jd.mallcoo.open.api.web.client.groupon.request.TuanDetailRequest;
import com.jd.mallcoo.open.api.web.client.groupon.response.GetTuanListResponse;
import com.jd.mallcoo.open.api.web.client.groupon.response.GrouponCategoryDto;
import com.jd.mallcoo.open.api.web.client.groupon.response.TuanDetailModel;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.groupon.model.GrouponCategoryModel;
import com.jd.mallcoo.open.api.web.model.groupon.model.GrouponDetailModel;
import com.jd.mallcoo.open.api.web.model.groupon.model.GrouponModel;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.Data;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 团购服务
 * 作者：景江涛
 * 创建时间：2018/3/27 13:53:36
 */
@Slf4j
@Service
public class GrouponService {

    @Autowired
    private GrouponApiClient grouponApiClient;

    /**
     * 获取团购分类列表
     * 单日300
     */
    public APIResponse<List<GrouponCategoryModel>> getCategoryList(Long mallID) {
        try {
            GetCategoryListRequest request = new GetCategoryListRequest();
            request.setMallID(mallID);

            List<GrouponCategoryDto> categoryList = grouponApiClient.getCategorys(request);

            if (categoryList != null) {
                List<GrouponCategoryModel> result = categoryList.stream()
                        .map(x -> {
                            GrouponCategoryModel model = new GrouponCategoryModel();
                            model.setCategoryID(x.getId());
                            model.setName(x.getName());
                            model.setWeight(x.getWeight());
                            return model;
                        })
                        .collect(Collectors.toList());
                return ResponseBuilder.create(ClientCode.SUCCESS, result);
            } else {
                return ResponseBuilder.create(ClientCode.ERROR);
            }
        } catch (Exception ex) {
            log.error("GrouponService.getCategoryList error", ex);
            return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
        }
    }

    /**
     * 获取团购列表
     * 单日3000
     */
    public APIResponse<List<GrouponModel>> getList(GrouponParam request, Long mallID) {
        if (mallID == null || mallID <= 0) {
            return ResponseBuilder.create(ClientCode.ERROR);
        }

        GetTuanListRequest req = new GetTuanListRequest();
        req.setMallID(mallID);
        req.setCategoryID(request.getCategoryID());
        req.setPageIndex(request.getPageIndex());
        req.setPageSize(request.getPageSize());
        req.setTuanType(request.getTuanType() != null ? request.getTuanType().toString() : null);

        GetTuanListResponse response = grouponApiClient.getList(req);

        if (response != null) {
            List<GrouponModel> models = response.getTuans().stream()
                    .map(x -> {
                        GrouponModel model = new GrouponModel();
                        model.setGrouponID(x.getId());
                        model.setName(x.getName());
                        model.setCategoryID(x.getCategoryId());
                        model.setType(x.getType());
                        model.setShowable(x.getShowable());
                        model.setStartTime(x.getBeginTime());
                        model.setEndTime(x.getEndTime());
                        model.setShowStartTime(x.getShowBeginTime());
                        model.setShowEndTime(x.getShowEndTime());
                        model.setBigImage(getImageUrl(x.getBigImage()));
                        model.setSmallImage(getImageUrl(x.getSmallImage()));
                        model.setPrice(x.getPrice());
                        model.setMarketPrice(x.getMarketPrice());
                        model.setSaled(x.getSaled());
                        model.setRefundable(x.getRefundable());
                        model.setShelfStatus(x.getShelfStatus());
                        model.setStock(x.getStock());
                        return model;
                    })
                    .collect(Collectors.toList());
            return ResponseBuilder.create(ClientCode.SUCCESS, models);
        } else {
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }

    /**
     * 获取团购详情
     * 单日60000
     */
    public APIResponse<GrouponDetailModel> getDetail(GrouponDetailParam request, Long mallID) {
        if (request.getGrouponID() == null || request.getGrouponID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        TuanDetailRequest req = new TuanDetailRequest();
        req.setMallId(mallID);
        req.setTuanId(request.getGrouponID());

        TuanDetailModel x = grouponApiClient.getTuan(req);

        if (x != null) {
            GrouponDetailModel model = new GrouponDetailModel();
            model.setGrouponID(x.getId());
            model.setName(x.getName());
            model.setCategoryID(x.getCategoryId());
            model.setType(x.getType());
            model.setShowable(x.getShowable());
            model.setStartTime(x.getBeginTime());
            model.setEndTime(x.getEndTime());
            model.setShowStartTime(x.getShowBeginTime());
            model.setShowEndTime(x.getShowEndTime());
            model.setBigImage(getImageUrl(x.getBigImage()));
            model.setPrice(x.getPrice());
            model.setMarketPrice(x.getMarketPrice());
            model.setBuyLimit(x.getBuyLimit());
            model.setBuyMinLimit(x.getBuyMinLimit());
            model.setSaled(x.getSaled());
            model.setRefundable(x.getRefundable());
            model.setNeedMallCard(x.getNeedMallCard());
            model.setMallCardIDs(x.getMallCardIDs());
            model.setShelfStatus(x.getShelfStatus());
            model.setTuanDetail(x.getTuanDetail());
            model.setTuanReadme(x.getTuanReadme());
            model.setTuanUrl(x.getTuanUrl());
            model.setStock(x.getStock());
            return ResponseBuilder.create(ClientCode.SUCCESS, model);
        }
        return ResponseBuilder.create(ClientCode.FAIL);
    }

    /**
     * 增加团购机会
     * 1年没有访问量
     */
    public APIResponse<Void> addTuanChance(AddTuanChanceParam request, Long userID, Long mallID) {
        if (request.getActivityID() == null || request.getActivityID() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        try {
            AddUserBuyChanceRequest req = new AddUserBuyChanceRequest();
            req.setMallID(mallID);
            req.setActivityId(request.getActivityID());
            req.setUserId(userID);
            req.setBusinessOrderId(request.getBusinessOrderID());
            req.setBusinessType("OpenPlatform");  // BuyChanceBusinessType.OpenPlatform
            req.setCount(request.getCount());
            req.setBusinessCode("openapi10");

            grouponApiClient.addUserExtraBuyChance(req);

            return ResponseBuilder.create(ClientCode.SUCCESS);
        } catch (Exception e) {
            log.error("GrouponService.addTuanChance error", e);
            return ResponseBuilder.create(ClientCode.ERROR, e.getMessage());
        }
    }

    /**
     * 获取图片完整URL
     * 对应C#中的 Mc.Web.Util.ImageUtility.GetPhotoByUrl
     */
    private String getImageUrl(String photo) {
        if (photo == null || photo.isEmpty()) {
            return "";
        }
        // 如果已经是完整URL，直接返回
        if (photo.startsWith("http://") || photo.startsWith("https://")) {
            return photo;
        }
        // 否则需要拼接CDN域名等
        return photo;
    }

    // ========== 参数模型 ==========

    @Data
    public static class GrouponParam {
        private Long categoryID;
        private Integer pageIndex;
        private Integer pageSize;
        private Integer tuanType;
    }

    @Data
    public static class GrouponDetailParam {
        private Long grouponID;
    }

    @Data
    public static class AddTuanChanceParam {
        private Long activityID;
        private String businessOrderID;
        private Integer count;
    }
}
