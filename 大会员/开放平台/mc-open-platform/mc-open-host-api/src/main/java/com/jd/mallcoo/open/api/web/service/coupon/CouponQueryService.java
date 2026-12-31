package com.jd.mallcoo.open.api.web.service.coupon;

import com.jd.mallcoo.open.api.web.client.ApiResponse;
import com.jd.mallcoo.open.api.web.client.coupon.CouponApiClient;
import com.jd.mallcoo.open.api.web.client.coupon.CouponClient;
import com.jd.mallcoo.open.api.web.client.coupon.request.CouponByIDOrVCodeParam;
import com.jd.mallcoo.open.api.web.client.coupon.request.GetCouponByUserAndShopParam;
import com.jd.mallcoo.open.api.web.client.coupon.request.CouponPageByUIDParam;
import com.jd.mallcoo.open.api.web.client.coupon.response.CouponDetailModel;
import com.jd.mallcoo.open.api.web.client.coupon.response.GetCouponByUserAndShopModel;
import com.jd.mallcoo.open.api.web.client.coupon.response.CouponPageByUIDResult;
import com.jd.mallcoo.open.api.web.client.coupon.response.CouponPageItem;
import com.jd.mallcoo.open.api.web.client.user.UserApiClient;
import com.jd.mallcoo.open.api.web.client.user.request.GetUserBatchModel;
import com.jd.mallcoo.open.api.web.client.user.request.GetUserBatchRequest;
import com.jd.mallcoo.open.api.web.client.user.request.GetUserRequest;
import com.jd.mallcoo.open.api.web.client.user.response.UserBatchModel;
import com.jd.mallcoo.open.api.web.client.user.response.UserModel;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.coupon.model.*;
import com.jd.mallcoo.open.api.web.model.coupon.param.*;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;

/**
 * 券查询服务
 */
@Slf4j
@Service
public class CouponQueryService {

    @Autowired
    private CouponApiClient couponApiClient;

    @Autowired
    private CouponClient couponClient;

    @Autowired
    private UserApiClient userApiClient;

    /**
     * 通过CRM会员ID查询用户所有券列表(分页)
     */
    public CompletableFuture<APIResponse<GetPageByMemberIDModel>> getPageByMemberID(
            GetPageByMemberIDParam param, BasicInfo basicInfo) {
        return CompletableFuture.supplyAsync(() -> {
            try {
                // 1. 通过会员ID获取用户信息
                List<GetUserBatchModel> getList = new ArrayList<>();
                GetUserBatchModel batchModel = new GetUserBatchModel();
                batchModel.setMallID(basicInfo.getMallID());
                batchModel.setParaType(4); // 4=CRM会员ID
                batchModel.setParaValue(param.getMemberID());
                batchModel.setRefID(param.getMemberID());
                getList.add(batchModel);

                GetUserBatchRequest userRequest = new GetUserBatchRequest();
                userRequest.setGetList(getList);

                UserBatchModel userResponse = userApiClient.getUserBatch(userRequest);

                if (userResponse == null || userResponse.getUserBatchDic() == null
                        || !userResponse.getUserBatchDic().containsKey(param.getMemberID())) {
                    return ResponseBuilder.create(ClientCode.USER_IS_NULL, "用户身份验证失败");
                }

                Long userID = userResponse.getUserBatchDic().get(param.getMemberID()).getUserID();

                // 2. 调用卡券接口获取券列表
                return getCouponList(param.getCouponType(), basicInfo.getMallID(), userID,
                        param.getMinID(), param.getUseState(), param.getPageSize());
            } catch (Exception ex) {
                log.error("通过会员ID查询券列表异常", ex);
                return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
            }
        });
    }

    /**
     * 通过OpenUserID查询用户所有券列表(分页)
     */
    public CompletableFuture<APIResponse<GetPageByOpenUIDModel>> getPageByOpenUID(
            GetPageByOpenUIDParam param, BasicInfo basicInfo) {
        return CompletableFuture.supplyAsync(() -> {
            try {
                // TODO: 通过OpenUserID获取UserID
                Long userID = 0L;
                // 可以从OpenUser表查询或调用OAuth服务

                // 调用卡券接口获取券列表
                APIResponse<GetPageByMemberIDModel> couponResult = getCouponList(
                        param.getCouponType(), basicInfo.getMallID(), userID,
                        param.getMinID(), param.getUseState(), param.getPageSize());

                if (couponResult.getCode() != ClientCode.SUCCESS.getCode()) {
                    return ResponseBuilder.create(ClientCode.fromCode(couponResult.getCode()), couponResult.getMessage());
                }

                GetPageByOpenUIDModel result = new GetPageByOpenUIDModel();
                result.setCount(couponResult.getData().getCount());
                result.setCouponInfoList(couponResult.getData().getCouponInfoList());

                return ResponseBuilder.success(result);
            } catch (Exception ex) {
                log.error("通过OpenUserID查询券列表异常", ex);
                return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
            }
        });
    }

    /**
     * 通过券码获取该券的详细信息
     */
    public CompletableFuture<APIResponse<GetByVCodeModel>> getByVCode(
            GetByVCodeParam param, BasicInfo basicInfo) {
        return CompletableFuture.supplyAsync(() -> {
            try {
                CouponByIDOrVCodeParam request = new CouponByIDOrVCodeParam();
                request.setMallID(basicInfo.getMallID());
                request.setVCode(param.getVCode());

                CouponDetailModel response = couponClient.couponByIDOrVCode(request);

                if (response == null) {
                    return ResponseBuilder.create(ClientCode.FAIL, "获取券详情失败");
                }

                GetByVCodeModel result = convertToGetByVCodeModel(response);
                return ResponseBuilder.success(result);
            } catch (Exception ex) {
                log.error("通过券码查询券详情异常", ex);
                return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
            }
        });
    }

    /**
     * 通过手机号码查询可以使用的券接口
     */
    public CompletableFuture<APIResponse<GetCanUseByMobileModel>> getCanUseByMobile(
            GetCanUseByMobileParam param, BasicInfo basicInfo) {
        return CompletableFuture.supplyAsync(() -> {
                       try {
                // 1. 获取用户信息
                GetUserRequest userRequest = new GetUserRequest();
                userRequest.setMallID(basicInfo.getMallID());
                userRequest.setMobile(getInternationalMobile(param.getInternationalMobileCode(), param.getMobile()));

                UserModel userResponse = userApiClient.getUser(userRequest);

                if (userResponse == null) {
                    return ResponseBuilder.create(ClientCode.USER_IS_NULL, "用户身份验证失败");
                }

                Long userID = userResponse.getId();

                // 2. 获取商户ID（如果有的话）
                Long shopID = getShopID(param.getMcShopID(), param.getCrmShopID(), param.getDevShopID(), basicInfo);

                // 3. 调用卡券接口查询数据
                GetCouponByUserAndShopParam couponRequest = new GetCouponByUserAndShopParam();
                couponRequest.setMallID(basicInfo.getMallID());
                couponRequest.setMinID(param.getMinID());
                couponRequest.setPageSize(param.getPageSize());
                couponRequest.setShopID(shopID);
                couponRequest.setUserID(userID);
                couponRequest.setType(param.getCouponType());

                GetCouponByUserAndShopModel couponResult = couponClient.getCouponByUserAndShop(couponRequest);

                GetCanUseByMobileModel result = new GetCanUseByMobileModel();
                if (couponResult != null) {
                    result.setCouponInfoList(couponResult.getCouponInfoList());
                    result.setCount(couponResult.getCount());
                }

                return ResponseBuilder.success(result);
            } catch (Exception ex) {
                log.error("通过手机号码查询可用券异常", ex);
                return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
            }
        });
    }

    /**
     * 通过猫酷会员卡号查询可以使用的券接口
     */
    public CompletableFuture<APIResponse<GetCanUseByMallCardNoModel>> getCanUseByMallCardNo(
            GetCanUseByMallCardNoParam param, BasicInfo basicInfo) {
        return CompletableFuture.supplyAsync(() -> {
            try {
                // 1. 获取用户信息
                List<GetUserBatchModel> getList = new ArrayList<>();
                GetUserBatchModel batchModel = new GetUserBatchModel();
                batchModel.setMallID(basicInfo.getMallID());
                batchModel.setParaType(3); // 3=会员卡号
                batchModel.setParaValue(param.getMallCardNo());
                batchModel.setRefID(param.getMallCardNo());
                getList.add(batchModel);

                GetUserBatchRequest userRequest = new GetUserBatchRequest();
                userRequest.setGetList(getList);

                UserBatchModel userResponse = userApiClient.getUserBatch(userRequest);

                if (userResponse == null || userResponse.getUserBatchDic() == null
                        || !userResponse.getUserBatchDic().containsKey(param.getMallCardNo())
                        || userResponse.getUserBatchDic().get(param.getMallCardNo()) == null
                        || userResponse.getUserBatchDic().get(param.getMallCardNo()).getUserID() <= 0) {
                    return ResponseBuilder.create(ClientCode.USER_IS_NULL, "用户身份验证失败");
                }

                Long userID = userResponse.getUserBatchDic().get(param.getMallCardNo()).getUserID();

                // 2. 获取商户ID（如果有的话）
                Long shopID = getShopID(param.getMcShopID(), param.getCrmShopID(), param.getDevShopID(), basicInfo);

                // 3. 调用卡券接口查询数据
                GetCouponByUserAndShopParam couponRequest = new GetCouponByUserAndShopParam();
                couponRequest.setMallID(basicInfo.getMallID());
                couponRequest.setMinID(param.getMinID());
                couponRequest.setPageSize(param.getPageSize());
                couponRequest.setShopID(shopID);
                couponRequest.setUserID(userID);
                couponRequest.setType(param.getCouponType());

                GetCouponByUserAndShopModel couponResult = couponClient.getCouponByUserAndShop(couponRequest);

                GetCanUseByMallCardNoModel result = new GetCanUseByMallCardNoModel();
                if (couponResult != null) {
                    result.setCouponInfoList(couponResult.getCouponInfoList());
                    result.setCount(couponResult.getCount());
                }

                return ResponseBuilder.success(result);
            } catch (Exception ex) {
                log.error("通过会员卡号查询可用券异常", ex);
                return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
            }
        });
    }

    /**
     * 获取国际手机号码
     */
    private String getInternationalMobile(String internationalMobileCode, String mobile) {
        if (internationalMobileCode == null || internationalMobileCode.isEmpty() ||
            "86".equals(internationalMobileCode) || "+86".equals(internationalMobileCode)) {
            return mobile;
        }
        return internationalMobileCode + mobile;
    }

    /**
     * 获取商户ID
     */
    private Long getShopID(Long mcShopID, String crmShopID, String devShopID, BasicInfo basicInfo) {
        // TODO: 实现商户ID查询逻辑
        // 如果mcShopID > 0，直接返回
        // 如果crmShopID不为空，通过crmShopID查询
        // 如果devShopID不为空，通过devShopID查询
        if (mcShopID != null && mcShopID > 0) {
            return mcShopID;
        }
        return 0L;
    }

    // 私有方法：获取券列表
    private APIResponse<GetPageByMemberIDModel> getCouponList(Integer couponType, Long mallID, Long userID,
            Long minID, Integer useState, Integer pageSize) {
        CouponPageByUIDParam request = new CouponPageByUIDParam();
        request.setMallID(mallID);
        request.setUserID(userID);
        request.setCardVoucherType(couponType);
        request.setUseCouponState(useState);
        request.setMinID(minID);
        request.setPageSize(pageSize);

        CouponPageByUIDResult response = couponClient.couponPageByUID(request);

        if (response == null) {
            return ResponseBuilder.create(ClientCode.FAIL, "获取券列表失败");
        }

        List<CouponInfo> couponList = response.getCouponPageByUIDList().stream()
                .map(this::convertToCouponInfo)
                .collect(Collectors.toList());

        GetPageByMemberIDModel result = new GetPageByMemberIDModel();
        result.setCount(response.getCount());
        result.setCouponInfoList(couponList);

        return ResponseBuilder.success(result);
    }

    private CouponInfo convertToCouponInfo(CouponPageItem item) {
        CouponInfo info = new CouponInfo();
        info.setCouponID(item.getCouponID());
        info.setVCode(item.getVCode());
        info.setCouponRuleNo(item.getCouponRuleNo());
        info.setCouponType(item.getType());
        info.setName(item.getName());
        info.setSubtitle(item.getSubtitle());
        info.setDeductible(item.getDeductible());
        info.setDiscountAmount(item.getDiscountAmount());
        info.setReduceMoney(item.getReduceMoney());
        info.setInsteadMoney(item.getInsteadMoney());
        info.setEnableTime(item.getEnableTime());
        info.setOverdueTime(item.getOverdueTime());
        info.setInsteadTime(item.getInsteadTime());
        info.setUseState(item.getUseState());
        info.setExchangeInfo(item.getExchangeInfo());
        info.setYouHuiInfo(item.getYouHuiInfo());
        return info;
    }

    private GetByVCodeModel convertToGetByVCodeModel(CouponDetailModel detail) {
        GetByVCodeModel model = new GetByVCodeModel();
        model.setCouponID(detail.getCouponID());
        model.setVCode(detail.getVCode());
        model.setCouponRuleNo(detail.getCouponRuleNo());
        model.setCouponType(detail.getType());
        model.setName(detail.getName());
        model.setSubTitle(detail.getSubtitle());
        model.setDesc(detail.getDesc());
        model.setDeductible(detail.getDeductible());
        model.setDiscountAmount(detail.getDiscountAmount());
        model.setReduceMoney(detail.getReduceMoney());
        model.setInsteadMoney(detail.getInsteadMoney());
        model.setEnableTime(detail.getEnableTime());
        model.setOverdueTime(detail.getOverdueTime());
        model.setUseState(detail.getUseState());
        model.setShowType(detail.getShowType());
        model.setVerification(detail.getVerification());
        model.setIsPwdForVerify(detail.getIsPwdForVerify());
        model.setUseDesc(detail.getUseDesc());
        model.setOperationTips(detail.getOperationTips());
        model.setConsumerHotline(detail.getConsumerHotline());
        model.setExchangeInfo(detail.getExchangeInfo());
        model.setYouHuiInfo(detail.getYouHuiInfo());
        return model;
    }
}
