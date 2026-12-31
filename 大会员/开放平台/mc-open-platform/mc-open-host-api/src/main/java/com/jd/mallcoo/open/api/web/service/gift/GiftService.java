package com.jd.mallcoo.open.api.web.service.gift;

import com.jd.mallcoo.open.api.web.client.gift.GiftApiClient;
import com.jd.mallcoo.open.api.web.client.gift.request.AddUserPackageLimitRequest;
import com.jd.mallcoo.open.api.web.client.gift.request.GiftCategoryRequest;
import com.jd.mallcoo.open.api.web.client.gift.request.GiftInfoDetailRequest;
import com.jd.mallcoo.open.api.web.client.gift.request.GiftInfoListRequest;
import com.jd.mallcoo.open.api.web.client.gift.response.GiftCategoryModel;
import com.jd.mallcoo.open.api.web.client.gift.response.GiftDetailModel;
import com.jd.mallcoo.open.api.web.client.gift.response.GiftInfoModel;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.gift.model.GiftModel;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;

/**
 * 礼品服务
 */
@Slf4j
@Service
public class GiftService {

    @Autowired
    private GiftApiClient giftApiClient;

    /**
     * 获取礼品分类列表
     * 单日16182
     */
    public CompletableFuture<APIResponse<List<com.jd.mallcoo.open.api.web.model.gift.model.GiftCategoryModel>>> getGiftCategoryList(Long mallID) {
        return CompletableFuture.supplyAsync(() -> {
            if (mallID == null || mallID <= 0) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
            }

            try {
                GiftCategoryRequest request = new GiftCategoryRequest();
                request.setMallID(mallID);

                List<GiftCategoryModel> response = giftApiClient.getCategoryList(request);

                if (response == null) {
                    return ResponseBuilder.create(ClientCode.FAIL);
                }

                List<com.jd.mallcoo.open.api.web.model.gift.model.GiftCategoryModel> result = response.stream()
                        .filter(x -> x.getId() != null && x.getId() > 0)
                        .map(x -> {
                            com.jd.mallcoo.open.api.web.model.gift.model.GiftCategoryModel model = new com.jd.mallcoo.open.api.web.model.gift.model.GiftCategoryModel();
                            model.setGiftCategoryID(x.getId());
                            model.setName(x.getName());
                            model.setRank(x.getSort());
                            return model;
                        })
                        .collect(Collectors.toList());

                return ResponseBuilder.success(result);
            } catch (Exception ex) {
                log.error("GiftService.getGiftCategoryList error: ", ex);
                return ResponseBuilder.create(ClientCode.ERROR);
            }
        });
    }

    /**
     * 获取礼品列表
     * 单日8000
     */
    public CompletableFuture<APIResponse<List<GiftModel>>> getGiftList(Long mallID, Long categoryID, Integer pageIndex, Integer pageSize) {
        return CompletableFuture.supplyAsync(() -> {
            if (mallID == null || mallID <= 0) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
            }

            try {
                GiftInfoListRequest request = new GiftInfoListRequest();
                request.setMallID(mallID);
                request.setCategoryID(categoryID);
                request.setPageIndex(pageIndex != null ? pageIndex : 1);
                request.setPageSize(pageSize != null ? pageSize : 10);

                List<GiftInfoModel> response = giftApiClient.getList(request);

                if (response == null) {
                    return ResponseBuilder.create(ClientCode.DATA_IS_NULL);
                }

                List<GiftModel> result = new ArrayList<>();
                for (GiftInfoModel x : response) {
                    GiftModel model = new GiftModel();
                    model.setGiftID(x.getId());
                    model.setName(x.getName());
                    model.setGiftCategoryID(x.getGiftCategoryID());
                    model.setPhoto(getPhotoUrl(x.getPhoto()));
                    model.setThumbnail(Boolean.TRUE.equals(x.getIsHaveThumbnail()) ? getPhotoUrl(x.getThumbnail()) : "");
                    model.setRank(x.getOrderRank());
                    model.setCurrencyType(x.getCurrencyType());
                    model.setCurrencyValue(x.getCurrencyValue() != null ? BigDecimal.valueOf(x.getCurrencyValue()) : null);
                    model.setStock(x.getStockCount());
                    model.setOnlineTime(x.getOnlineTime());
                    model.setOfflineTime(x.getOfflineTime());
                    model.setPayType(x.getPayType());
                    model.setPayMoney(x.getPayMoney() != null ? BigDecimal.valueOf(x.getPayMoney()) : null);
                    result.add(model);
                }

                return ResponseBuilder.success(result);
            } catch (Exception ex) {
                log.error("GiftService.getGiftList error: ", ex);
                return ResponseBuilder.create(ClientCode.ERROR);
            }
        });
    }

    /**
     * 获取礼品详情
     * 单日30000
     */
    public CompletableFuture<APIResponse<com.jd.mallcoo.open.api.web.model.gift.model.GiftDetailModel>> getGift(Long id, Long mallID) {
        return CompletableFuture.supplyAsync(() -> {
            if (id == null || id <= 0 || mallID == null || mallID <= 0) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
            }

            try {
                GiftInfoDetailRequest request = new GiftInfoDetailRequest();
                request.setGid(id);
                request.setMallID(mallID);

                GiftDetailModel gift = giftApiClient.get(request);

                if (gift == null) {
                    return ResponseBuilder.create(ClientCode.DATA_IS_NULL);
                }

                com.jd.mallcoo.open.api.web.model.gift.model.GiftDetailModel result = new com.jd.mallcoo.open.api.web.model.gift.model.GiftDetailModel();
                result.setGiftID(gift.getId());
                result.setName(gift.getName());
                result.setGiftCategoryID(gift.getGiftCategoryID());
                result.setPhoto(getPhotoUrl(gift.getPhoto()));
                result.setRank(gift.getOrderRank());
                result.setCurrencyType(gift.getCurrencyType());
                result.setCurrencyValue(gift.getCurrencyValue() != null ? BigDecimal.valueOf(gift.getCurrencyValue()) : null);
                result.setStock(gift.getStockCount());
                result.setOnlineTime(gift.getOnlineTime());
                result.setOfflineTime(gift.getOfflineTime());
                result.setIsNeedCard(gift.getIsNeedCard());
                if (gift.getMallCardTypeList() != null) {
                    result.setMallCardTypes(gift.getMallCardTypeList().stream()
                            .map(m -> m.getName())
                            .collect(Collectors.joining(",")));
                }
                result.setContent(gift.getContent());
                result.setPayType(gift.getPayType());
                result.setPayMoney(gift.getPayMoney() != null ? BigDecimal.valueOf(gift.getPayMoney()) : null);

                return ResponseBuilder.success(result);
            } catch (Exception ex) {
                log.error("GiftService.getGift error: ", ex);
                return ResponseBuilder.create(ClientCode.ERROR);
            }
        });
    }

    /**
     * 新增套餐大礼包机会
     * 1年1次
     */
    public CompletableFuture<APIResponse<Void>> addGiftBagChance(Long userId, Integer count, Long packageRuleId, Long mallId) {
        return CompletableFuture.supplyAsync(() -> {
            if (userId == null || userId <= 0 || count == null || count <= 0 ||
                    packageRuleId == null || packageRuleId <= 0 || mallId == null || mallId <= 0) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
            }

            try {
                AddUserPackageLimitRequest request = new AddUserPackageLimitRequest();
                request.setUserId(userId);
                request.setCount(count);
                request.setPackageRuleId(packageRuleId);
                request.setMallid(mallId);

                giftApiClient.addUserPackageLimit(request);

                return ResponseBuilder.success();
            } catch (Exception ex) {
                log.error("GiftService.addGiftBagChance error: ", ex);
                return ResponseBuilder.create(ClientCode.ERROR);
            }
        });
    }

    /**
     * 获取图片完整URL
     * 对应C#中的 Mc.Web.Util.ImageUtility.GetPhotoByUrl
     */
    private String getPhotoUrl(String photo) {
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
}