package com.jd.mallcoo.open.api.web.service.coupon;

import com.jd.mallcoo.open.api.web.client.ApiResponse;
import com.jd.mallcoo.open.api.web.client.coupon.CouponApiClient;
import com.jd.mallcoo.open.api.web.client.coupon.CouponClient;
import com.jd.mallcoo.open.api.web.client.coupon.request.GetMultiCouponParam;
import com.jd.mallcoo.open.api.web.client.coupon.response.GetCouponResult;
import com.jd.mallcoo.open.api.web.client.user.UserApiClient;
import com.jd.mallcoo.open.api.web.client.user.request.GetUserBatchModel;
import com.jd.mallcoo.open.api.web.client.user.request.GetUserBatchRequest;
import com.jd.mallcoo.open.api.web.client.user.response.UserBatchCModel;
import com.jd.mallcoo.open.api.web.client.user.response.UserBatchModel;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.coupon.entity.GetCouponUserInfo;
import com.jd.mallcoo.open.api.web.model.coupon.model.*;
import com.jd.mallcoo.open.api.web.model.coupon.param.*;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.*;
import java.util.concurrent.CompletableFuture;

/**
 * 券发放服务
 */
@Slf4j
@Service
public class CouponSendService {

    @Autowired
    private CouponApiClient couponApiClient;

    @Autowired
    private CouponClient couponClient;

    @Autowired
    private UserApiClient userApiClient;

    /**
     * 通过用户ID发券接口
     */
    public CompletableFuture<APIResponse<List<SendByOpenUserIDModel>>> sendByOpenUserID(
            SendByOpenUserIDParam param, BasicInfo basicInfo, boolean isV1) {
        return CompletableFuture.supplyAsync(() -> {
            try {
                if (param.getUserList() == null || param.getUserList().isEmpty()) {
                    return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
                }

                if (basicInfo == null) {
                    return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
                }

                List<SendByOpenUserIDModel> resultList = new ArrayList<>();
                List<com.jd.mallcoo.open.api.web.client.coupon.request.GetCouponUserInfo> validUserList = new ArrayList<>();

                // 验证参数并转换OpenUserID到UserID
                for (GetCouponUserInfo item : param.getUserList()) {
                    // traceID必须包含AppID（非V1版本）
                    if (StringUtils.isBlank(item.getTraceID()) ||
                            (!isV1 && !item.getTraceID().contains(basicInfo.getAppID()))) {
                        SendByOpenUserIDModel failResult = new SendByOpenUserIDModel();
                        failResult.setBussinessID(item.getBussinessID());
                        failResult.setCode(ClientCode.TRACE_ID_MUST_CONTAIN_APP_ID.getCode());
                        failResult.setFailReason(ClientCode.TRACE_ID_MUST_CONTAIN_APP_ID.getDescription());
                        failResult.setIsSuccess(false);
                        failResult.setPicmid(item.getPicmid());
                        failResult.setTraceID(item.getTraceID());
                        failResult.setOpenUserID(item.getOpenUserID());
                        resultList.add(failResult);
                        continue;
                    }

                    if (StringUtils.isBlank(item.getOpenUserID())) {
                        SendByOpenUserIDModel failResult = new SendByOpenUserIDModel();
                        failResult.setBussinessID(item.getBussinessID());
                        failResult.setCode(ClientCode.USER_IS_NULL.getCode());
                        failResult.setFailReason(ClientCode.USER_IS_NULL.getDescription());
                        failResult.setIsSuccess(false);
                        failResult.setPicmid(item.getPicmid());
                        failResult.setTraceID(item.getTraceID());
                        failResult.setOpenUserID(item.getOpenUserID());
                        resultList.add(failResult);
                        continue;
                    }

                    if (StringUtils.isBlank(item.getPicmid())) {
                        SendByOpenUserIDModel failResult = new SendByOpenUserIDModel();
                        failResult.setBussinessID(item.getBussinessID());
                        failResult.setCode(ClientCode.PICMID_ERROR.getCode());
                        failResult.setFailReason(ClientCode.PICMID_ERROR.getDescription());
                        failResult.setIsSuccess(false);
                        failResult.setPicmid(item.getPicmid());
                        failResult.setTraceID(item.getTraceID());
                        failResult.setOpenUserID(item.getOpenUserID());
                        resultList.add(failResult);
                        continue;
                    }

                    // TODO: OpenUserID转换成UserID
                    com.jd.mallcoo.open.api.web.client.coupon.request.GetCouponUserInfo userInfo = new com.jd.mallcoo.open.api.web.client.coupon.request.GetCouponUserInfo();
                    userInfo.setOpenUserID(item.getOpenUserID());
                    userInfo.setTraceID(item.getTraceID());
                    userInfo.setBussinessID(item.getBussinessID());
                    userInfo.setPicmid(item.getPicmid());
                    userInfo.setUserName(item.getUserName());
                    userInfo.setNickName(item.getNickName());
                    validUserList.add(userInfo);
                }

                if (validUserList.isEmpty()) {
                    return ResponseBuilder.create(ClientCode.USER_IS_NULL, "未找到有效用户");
                }

                // 调用卡券系统接口领券
                GetMultiCouponParam couponParam = new GetMultiCouponParam();
                couponParam.setMallID(basicInfo.getMallID());
                couponParam.setChangePlatform(1); // Web
                couponParam.setUserList(validUserList);

                List<GetCouponResult> couponResponse = couponClient.getMultiCoupon(couponParam);

                if (couponResponse != null) {
                    for (GetCouponResult item : couponResponse) {
                        SendByOpenUserIDModel model = new SendByOpenUserIDModel();
                        model.setOpenUserID(item.getOpenUserID());
                        model.setTraceID(isV1 ? (item.getTraceID() + basicInfo.getAppID()) : item.getTraceID());
                        model.setBussinessID(item.getBussinessID());
                        model.setFailReason(item.getFailReason());
                        model.setIsSuccess(item.getIsSuccess());
                        model.setCode(item.getCode());
                        model.setOverdueTime(item.getOverdueTime());
                        model.setEnableTime(item.getEnableTime());
                        model.setPicmid(item.getPicmid());
                        model.setVCode(item.getVCode());
                        resultList.add(model);
                    }
                }

                APIResponse<List<SendByOpenUserIDModel>> result = new APIResponse<>();
                result.setCode(ClientCode.SUCCESS.getCode());
                result.setMessage(ClientCode.SUCCESS.getDescription());
                result.setData(resultList);
                return result;
            } catch (Exception ex) {
                log.error("通过OpenUserID发券异常", ex);
                return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
            }
        });
    }

    /**
     * 通过手机号码发券接口
     */
    public CompletableFuture<APIResponse<List<SendByMobileModel>>> sendByMobile(
            SendByMobileParam param, BasicInfo basicInfo, boolean isV1) {
        return CompletableFuture.supplyAsync(() -> {
            try {
                if (param.getUserList() == null || param.getUserList().isEmpty()) {
                    return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
                }

                if (basicInfo == null) {
                    return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
                }

                List<SendByMobileModel> resultList = new ArrayList<>();
                List<GetUserBatchModel> userBatchList = new ArrayList<>();

                // 参数验证
                for (GetCouponUserInfo item : param.getUserList()) {
                    if (StringUtils.isBlank(item.getMobile())) {
                        SendByMobileModel failResult = new SendByMobileModel();
                        failResult.setBussinessID(item.getBussinessID());
                        failResult.setCode(ClientCode.USER_IS_NULL.getCode());
                        failResult.setFailReason(ClientCode.USER_IS_NULL.getDescription());
                        failResult.setIsSuccess(false);
                        failResult.setPicmid(item.getPicmid());
                        failResult.setTraceID(item.getTraceID());
                        resultList.add(failResult);
                        continue;
                    }

                    if (StringUtils.isBlank(item.getTraceID())) {
                        SendByMobileModel failResult = new SendByMobileModel();
                        failResult.setBussinessID(item.getBussinessID());
                        failResult.setCode(ClientCode.TRACE_ID_NOT_EMPTY.getCode());
                        failResult.setFailReason(ClientCode.TRACE_ID_NOT_EMPTY.getDescription());
                        failResult.setIsSuccess(false);
                        failResult.setPicmid(item.getPicmid());
                        failResult.setTraceID(item.getTraceID());
                        resultList.add(failResult);
                        continue;
                    }

                    // traceID必须包含AppID（非V1版本）
                    if (!isV1 && !item.getTraceID().contains(basicInfo.getAppID())) {
                        SendByMobileModel failResult = new SendByMobileModel();
                        failResult.setBussinessID(item.getBussinessID());
                        failResult.setCode(ClientCode.TRACE_ID_MUST_CONTAIN_APP_ID.getCode());
                        failResult.setFailReason(ClientCode.TRACE_ID_MUST_CONTAIN_APP_ID.getDescription());
                        failResult.setIsSuccess(false);
                        failResult.setPicmid(item.getPicmid());
                        failResult.setTraceID(item.getTraceID());
                        resultList.add(failResult);
                        continue;
                    }

                    if (StringUtils.isBlank(item.getPicmid())) {
                        SendByMobileModel failResult = new SendByMobileModel();
                        failResult.setBussinessID(item.getBussinessID());
                        failResult.setCode(ClientCode.PICMID_ERROR.getCode());
                        failResult.setFailReason(ClientCode.PICMID_ERROR.getDescription());
                        failResult.setIsSuccess(false);
                        failResult.setPicmid(item.getPicmid());
                        failResult.setTraceID(item.getTraceID());
                        resultList.add(failResult);
                        continue;
                    }

                    GetUserBatchModel batchModel = new GetUserBatchModel();
                    batchModel.setMallID(basicInfo.getMallID());
                    batchModel.setParaType(2); // 2=手机号
                    batchModel.setParaValue(getInternationalMobile(item.getInternationalMobileCode(), item.getMobile()));
                    batchModel.setRefID(item.getTraceID());
                    userBatchList.add(batchModel);
                }

                if (userBatchList.isEmpty()) {
                    return ResponseBuilder.create(ClientCode.USER_IS_NULL, "未找到有效用户");
                }

                // 验证手机号码是否有注册过用户
                GetUserBatchRequest userRequest = new GetUserBatchRequest();
                userRequest.setGetList(userBatchList);
                UserBatchModel userResponse = userApiClient.getUserBatch(userRequest);

                if (userResponse == null || userResponse.getUserBatchDic() == null) {
                    return ResponseBuilder.create(ClientCode.USER_IS_NULL, "用户身份验证失败");
                }

                // 构建发券参数
                List<com.jd.mallcoo.open.api.web.client.coupon.request.GetCouponUserInfo> couponUserList = new ArrayList<>();
                Map<String, UserBatchCModel> userDic = userResponse.getUserBatchDic();

                for (GetCouponUserInfo item : param.getUserList()) {
                    if (!userDic.containsKey(item.getTraceID()) || userDic.get(item.getTraceID()) == null) {
                        SendByMobileModel failResult = new SendByMobileModel();
                        failResult.setBussinessID(item.getBussinessID());
                        failResult.setCode(ClientCode.USER_IS_NULL.getCode());
                        failResult.setFailReason(ClientCode.USER_IS_NULL.getDescription());
                        failResult.setIsSuccess(false);
                        failResult.setPicmid(item.getPicmid());
                        failResult.setTraceID(item.getTraceID());
                        resultList.add(failResult);
                        continue;
                    }

                    UserBatchCModel user = userDic.get(item.getTraceID());
                    com.jd.mallcoo.open.api.web.client.coupon.request.GetCouponUserInfo userInfo = new com.jd.mallcoo.open.api.web.client.coupon.request.GetCouponUserInfo();
                    userInfo.setBussinessID(item.getBussinessID());
                    userInfo.setMobile(item.getMobile());
                    userInfo.setNickName(user.getNickName());
                    userInfo.setOpenUserID(String.valueOf(user.getUserID()));
                    userInfo.setPicmid(item.getPicmid());
                    userInfo.setTraceID(item.getTraceID());
                    userInfo.setUserName(item.getUserName());
                    couponUserList.add(userInfo);
                }

                if (couponUserList.isEmpty()) {
                    return ResponseBuilder.create(ClientCode.USER_IS_NULL, "未找到有效用户");
                }

                // 调用卡券系统接口领券
                GetMultiCouponParam couponParam = new GetMultiCouponParam();
                couponParam.setMallID(basicInfo.getMallID());
                couponParam.setChangePlatform(1); // Web
                couponParam.setUserList(couponUserList);

                List<GetCouponResult> couponResponse = couponClient.getMultiCoupon(couponParam);

                if (couponResponse != null) {
                    for (GetCouponResult item : couponResponse) {
                        SendByMobileModel model = new SendByMobileModel();
                        model.setTraceID(isV1 ? (item.getTraceID() + basicInfo.getAppID()) : item.getTraceID());
                        model.setBussinessID(item.getBussinessID());
                        model.setCode(item.getCode());
                        model.setFailReason(item.getFailReason());
                        model.setIsSuccess(item.getIsSuccess());
                        model.setEnableTime(item.getEnableTime());
                        model.setOverdueTime(item.getOverdueTime());
                        model.setPicmid(item.getPicmid());
                        model.setVCode(item.getVCode());
                        resultList.add(model);
                    }
                }

                APIResponse<List<SendByMobileModel>> result = new APIResponse<>();
                result.setCode(couponResponse != null ? ClientCode.SUCCESS.getCode() : ClientCode.FAIL.getCode());
                result.setMessage(couponResponse != null ? ClientCode.SUCCESS.getDescription() : ClientCode.FAIL.getDescription());
                result.setData(resultList);
                return result;
            } catch (Exception ex) {
                log.error("通过手机号发券异常", ex);
                return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
            }
        });
    }

    /**
     * 通过猫酷会员卡号发券
     */
    public CompletableFuture<APIResponse<List<SendByMallCardNoModel>>> sendByMallCardNo(
            SendByMallCardNoParam param, BasicInfo basicInfo, boolean isV1) {
        return CompletableFuture.supplyAsync(() -> {
            try {
                if (param.getUserList() == null || param.getUserList().isEmpty()) {
                    return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
                }

                if (basicInfo == null) {
                    return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
                }

                List<SendByMallCardNoModel> resultList = new ArrayList<>();
                List<GetUserBatchModel> userBatchList = new ArrayList<>();

                // 参数验证
                for (GetCouponUserInfo item : param.getUserList()) {
                    if (StringUtils.isBlank(item.getMallCardNo())) {
                        SendByMallCardNoModel failResult = new SendByMallCardNoModel();
                        failResult.setBussinessID(item.getBussinessID());
                        failResult.setCode(ClientCode.PARAMS_ERROR.getCode());
                        failResult.setFailReason("[MallCardNo]会员卡号不能为空");
                        failResult.setIsSuccess(false);
                        failResult.setPicmid(item.getPicmid());
                        failResult.setTraceID(item.getTraceID());
                        resultList.add(failResult);
                        continue;
                    }

                    if (StringUtils.isBlank(item.getTraceID())) {
                        SendByMallCardNoModel failResult = new SendByMallCardNoModel();
                        failResult.setBussinessID(item.getBussinessID());
                        failResult.setCode(ClientCode.TRACE_ID_NOT_EMPTY.getCode());
                        failResult.setFailReason(ClientCode.TRACE_ID_NOT_EMPTY.getDescription());
                        failResult.setIsSuccess(false);
                        failResult.setPicmid(item.getPicmid());
                        failResult.setTraceID(item.getTraceID());
                        resultList.add(failResult);
                        continue;
                    }

                    // traceID必须包含AppID（非V1版本）
                    if (!isV1 && !item.getTraceID().contains(basicInfo.getAppID())) {
                        SendByMallCardNoModel failResult = new SendByMallCardNoModel();
                        failResult.setBussinessID(item.getBussinessID());
                        failResult.setCode(ClientCode.TRACE_ID_MUST_CONTAIN_APP_ID.getCode());
                        failResult.setFailReason(ClientCode.TRACE_ID_MUST_CONTAIN_APP_ID.getDescription());
                        failResult.setIsSuccess(false);
                        failResult.setPicmid(item.getPicmid());
                        failResult.setTraceID(item.getTraceID());
                        resultList.add(failResult);
                        continue;
                    }

                    if (StringUtils.isBlank(item.getPicmid())) {
                        SendByMallCardNoModel failResult = new SendByMallCardNoModel();
                        failResult.setBussinessID(item.getBussinessID());
                        failResult.setCode(ClientCode.PICMID_ERROR.getCode());
                        failResult.setFailReason(ClientCode.PICMID_ERROR.getDescription());
                        failResult.setIsSuccess(false);
                        failResult.setPicmid(item.getPicmid());
                        failResult.setTraceID(item.getTraceID());
                        resultList.add(failResult);
                        continue;
                    }

                    GetUserBatchModel batchModel = new GetUserBatchModel();
                    batchModel.setMallID(basicInfo.getMallID());
                    batchModel.setParaType(3); // 3=会员卡号
                    batchModel.setParaValue(item.getMallCardNo());
                    batchModel.setRefID(item.getTraceID());
                    userBatchList.add(batchModel);
                }

                if (userBatchList.isEmpty()) {
                    return ResponseBuilder.create(ClientCode.USER_IS_NULL, "未找到有效用户");
                }

                // 验证会员卡号是否有注册过用户
                GetUserBatchRequest userRequest = new GetUserBatchRequest();
                userRequest.setGetList(userBatchList);
                UserBatchModel userResponse = userApiClient.getUserBatch(userRequest);

                if (userResponse == null || userResponse.getUserBatchDic() == null) {
                    return ResponseBuilder.create(ClientCode.USER_IS_NULL, "用户身份验证失败");
                }

                // 构建发券参数
                List<com.jd.mallcoo.open.api.web.client.coupon.request.GetCouponUserInfo> couponUserList = new ArrayList<>();
                Map<String, UserBatchCModel> userDic = userResponse.getUserBatchDic();

                for (GetCouponUserInfo item : param.getUserList()) {
                    if (!userDic.containsKey(item.getTraceID()) || userDic.get(item.getTraceID()) == null) {
                        SendByMallCardNoModel failResult = new SendByMallCardNoModel();
                        failResult.setBussinessID(item.getBussinessID());
                        failResult.setCode(ClientCode.USER_IS_NULL.getCode());
                        failResult.setFailReason(ClientCode.USER_IS_NULL.getDescription());
                        failResult.setIsSuccess(false);
                        failResult.setPicmid(item.getPicmid());
                        failResult.setTraceID(item.getTraceID());
                        resultList.add(failResult);
                        continue;
                    }

                    UserBatchCModel user = userDic.get(item.getTraceID());
                    com.jd.mallcoo.open.api.web.client.coupon.request.GetCouponUserInfo userInfo = new com.jd.mallcoo.open.api.web.client.coupon.request.GetCouponUserInfo();
                    userInfo.setBussinessID(item.getBussinessID());
                    userInfo.setMobile(item.getMobile());
                    userInfo.setNickName(user.getNickName());
                    userInfo.setOpenUserID(String.valueOf(user.getUserID()));
                    userInfo.setPicmid(item.getPicmid());
                    userInfo.setTraceID(item.getTraceID());
                    userInfo.setUserName(item.getUserName());
                    couponUserList.add(userInfo);
                }

                if (couponUserList.isEmpty()) {
                    return ResponseBuilder.create(ClientCode.USER_IS_NULL, "未找到有效用户");
                }

                // 调用卡券系统接口领券
                GetMultiCouponParam couponParam = new GetMultiCouponParam();
                couponParam.setMallID(basicInfo.getMallID());
                couponParam.setChangePlatform(1); // Web
                couponParam.setUserList(couponUserList);

                List<GetCouponResult> couponResponse = couponClient.getMultiCoupon(couponParam);

                if (couponResponse != null) {
                    for (GetCouponResult item : couponResponse) {
                        SendByMallCardNoModel model = new SendByMallCardNoModel();
                        model.setTraceID(isV1 ? (item.getTraceID() + basicInfo.getAppID()) : item.getTraceID());
                        model.setBussinessID(item.getBussinessID());
                        model.setFailReason(item.getFailReason());
                        model.setIsSuccess(item.getIsSuccess());
                        model.setCode(item.getCode());
                        model.setEnableTime(item.getEnableTime());
                        model.setOverdueTime(item.getOverdueTime());
                        model.setPicmid(item.getPicmid());
                        model.setVCode(item.getVCode());
                        resultList.add(model);
                    }
                }

                APIResponse<List<SendByMallCardNoModel>> result = new APIResponse<>();
                result.setCode(couponResponse != null ? ClientCode.SUCCESS.getCode() : ClientCode.FAIL.getCode());
                result.setMessage(couponResponse != null ? ClientCode.SUCCESS.getDescription() : ClientCode.FAIL.getDescription());
                result.setData(resultList);
                return result;
            } catch (Exception ex) {
                log.error("通过会员卡号发券异常", ex);
                return ResponseBuilder.create(ClientCode.ERROR, "接口异常:" + ex.getMessage());
            }
        });
    }

    /**
     * 获取国际手机号（带区号）
     */
    private String getInternationalMobile(String internationalCode, String mobile) {
        if (StringUtils.isNotBlank(internationalCode) && !internationalCode.equals("86")) {
            return internationalCode + mobile;
        }
        return mobile;
    }
}
