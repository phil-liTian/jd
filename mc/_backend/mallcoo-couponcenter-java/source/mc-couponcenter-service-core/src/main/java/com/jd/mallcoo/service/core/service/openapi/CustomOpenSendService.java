/*
package com.jd.mallcoo.service.core.service.openapi;


import com.jd.mallcoo.common.business.CouponBusiness;
import com.jd.mallcoo.enums.basic.CouponChangeChannelV2;
import com.jd.mallcoo.enums.basic.CouponChangePlatformV2;
import com.jd.mallcoo.enums.basic.ReceiveState;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.openapi.model.GetCouponModel;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetMultiCouponASParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.SendCouponUserParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.SendCoupon_UserInfo;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.SendCouponParam;
import com.jd.mallcoo.service.core.service.coupon.send.SendCouponService;

import java.util.ArrayList;
import java.util.List;

*/
/**
 * 定制开放平台发券service
 *//*

public class CustomOpenSendService {

    */
/**
     * 发券service
     *//*

    private final SendCouponService sendService;

    */
/**
     * 构造函数
     *
     * @param sendCouponService 发券service
     *//*

    public CustomOpenSendService(SendCouponService sendCouponService) {
        this.sendService = sendCouponService;
    }

    */
/**
     * 多券领取接口 - 入参支持全部成功或失败
     *
     * @param param 参数
     * @return APIResponse<List<GetCouponModel>>
     *//*

    public APIResponse<List<GetCouponModel>> getMultiCouponAS(GetMultiCouponASParam param) {
        APIResponse<List<GetCouponModel>> result = new APIResponse<>();
        result.setData(new ArrayList<>());

        // 基础入参校验
        APIResponse checkParamResult = checkGetMultiCouponASRequest(param);
        if (checkParamResult.getCode() != APIClientCode.Success.getCode()) {
            return result.setResponse(checkParamResult);
        }

        // 根据手机号获取对应用户信息
        var getUserBatchResponse = getUserBatch(param);
        if (getUserBatchResponse.getCode() != APIClientCode.Success.getCode()) {
            return result.setResponse(APIClientCode.valueOf(getUserBatchResponse.getCode()), getUserBatchResponse.getMessage());
        }

        // 商家发券还是商场发券
        SendCouponParam sendParam = new SendCouponParam();
        sendParam.setChangeChannel(CouponChangeChannelV2.OpenPlatform.getCode());
        sendParam.setChangePlatform(CouponChangePlatformV2.Web.getCode());
        sendParam.setIsAllSuccess(param.getIsAllSuccess());
        sendParam.setMallID(param.getMallID());
        sendParam.setReceiveState(ReceiveState.Receive.getCode());

        // 拼接发券用户数据
        List<SendCoupon_UserInfo> userList = new ArrayList<>();
        List<SendCouponUserParam> sendCouponUserParamList = new ArrayList<>();
        GetCouponModel model;
        for (GetMultiCouponASParam.UserInfo item : param.getUserList()) {
            // 获取手机号对应的用户信息
            if (!getUserBatchResponse.getData().getUserBatchDic().containsKey(item.getMobile())) {
                return result.setResponse(APIClientCode.DataError, "未找到对应用户信息【用户身份验证失败】");
            }
            ClientUser.Service.ContractModel.UserBatchModel userBatchModel = getUserBatchResponse.getData().getUserBatchDic().get(item.getMobile());
            if (userBatchModel == null) {
                return result.setResponse(APIClientCode.DataError, "未找到对应用户信息【用户身份验证失败】");
            }

            long userID = userBatchModel.getUserID();
            long picmID = Long.parseLong(CouponBusiness.PICMIDDecrypt(item.getPICMID()));

            SendCouponUserParam sendCouponUserParamEn = new SendCouponUserParam();
            SendCoupon_UserInfo userParam = new SendCoupon_UserInfo();
            userParam.setBussinessID(item.getBussinessID());
            userParam.setCardNo(item.getCardNo());
            userParam.setMobile(item.getMobile());
            userParam.setNickName(item.getNickName());
            userParam.setPICMID(picmID);
            userParam.setTraceID(item.getTraceID());
            userParam.setUserID(userID);
            userParam.setUserName(item.getUserName());
            userList.add(userParam);
            sendCouponUserParamEn.setMobile(item.getMobile());
            sendCouponUserParamEn.setTracID(item.getTraceID());
            sendCouponUserParamEn.setUserID(userID);
            sendCouponUserParamList.add(sendCouponUserParamEn);
        }

        // 发券
        sendParam.setUserList(userList);
        APIResponse<List<SendCouponResult>> sendCouponResult = sendService.sendCoupon(sendParam,100);
        if (sendCouponResult.getCode() == APIClientCode.Success.getCode()) {
            for (SendCouponResult item : sendCouponResult.getData()) {
                SendCouponUserParam userModel = sendCouponUserParamList.stream()
                        .filter(x -> x.getTracID().equals(item.getTraceID()))
                        .findFirst()
                        .orElse(null);
                model = new GetCouponModel();
                model.setTraceID(item.getTraceID());
                if (userModel != null) {
                    model.setOpenUserID(String.valueOf(userModel.getUserID()));
                    model.setMobile(userModel.getMobile());
                }
                model.setBussinessID(item.getBussinessID());
                model.setPICMID(CouponBusiness.PICMIDEncrypt(item.getPICMID()));
                if (item.getCode() == APIClientCode.Success.getCode() || item.getCode() == APIClientCode.CouponReceive.getCode()) {
                    model.setCode(item.getCode());
                    model.setVCode(CouponBusiness.GetVCodeByShowType(item.getVCode(), item.getShowType()));
                    model.setEnableTime(item.getEnableTime());
                    model.setOverdueTime(item.getOverdueTime());
                    model.setIsSuccess(true);
                    result.getData().add(model);
                } else {
                    model.setIsSuccess(false);
                    model.setCode(item.getCode());
                    model.setFailReason(String.format("[%d]%s", item.getCode(), item.getCodeMsg()));
                    result.getData().add(model);
                }
            }
        } else {
            for (SendCoupon_UserInfo item : sendParam.getUserList()) {
                model = new GetCouponModel();
                model.setTraceID(item.getTraceID());
                model.setOpenUserID(String.valueOf(item.getUserID()));
                model.setMobile(item.getMobile());
                model.setBussinessID(item.getBussinessID());
                model.setPICMID(CouponBusiness.PICMIDEncrypt(item.getPICMID()));
                model.setSuccess(false);
                model.setCode(sendCouponResult.getCode());
                model.setFailReason(String.format("[%d]%s", sendCouponResult.getCode(), sendCouponResult.getMessage()));

                result.getData().add(model);
            }
        }

        result.setCode(sendCouponResult.getCode());
        result.setMessage(sendCouponResult.getMessage());
        return result;
    }

    */
/**
     * 多券领取接口 - 入参支持全部成功或失败 - 接口入参校验
     *
     * @param param 参数
     * @return APIResponse
     *//*

    private APIResponse checkGetMultiCouponASRequest(GetMultiCouponASParam param) {
        APIResponse result = new APIResponse();
        if (param == null || param.getUserList() == null || param.getUserList().isEmpty() || param.getMallID() < 1) {
            return result.setResponse(APIClientCode.ParamError);
        }
        for (GetMultiCouponASParam.UserInfo item : param.getUserList()) {
            if (item.getTraceID() == null || item.getTraceID().trim().isEmpty() || "null".equals(item.getTraceID())) {
                return result.setResponse(APIClientCode.TraceIDNotEmpty, "【追踪ID】不能为空!");
            }

            if (item.getMobile() == null || item.getMobile().trim().isEmpty() || "null".equalsIgnoreCase(item.getMobile())) {
                return result.setResponse(APIClientCode.ParamError, "【用户手机号】不能为空!");
            }

            if (item.getPICMID() == null || item.getPICMID().trim().isEmpty()) {
                return result.setResponse(APIClientCode.ParamError, "【投放ID】不能为空!");
            }

            // 解析投放ID
            try {
                long picmID = Long.parseLong(CouponBusiness.PICMIDDecrypt(item.getPICMID()));
            } catch (Exception e) {
                return result.setResponse(APIClientCode.ParamError, "【投放ID】错误!");
            }
        }

        return result;
    }

    */
/**
     * 批量获取用户信息
     *
     * @param param 参数
     * @return GetUserBatchResponse
     *//*

    private GetUserBatchResponse getUserBatch(GetMultiCouponASParam param) {
        ClientUser.Service.ContractModel.GetUserBatchRequest request = new ClientUser.Service.ContractModel.GetUserBatchRequest();
        request.setGetList(new ArrayList<>(param.getUserList().size()));
        for (GetMultiCouponASParam.UserInfo item : param.getUserList()) {
            if (request.getGetList().stream().anyMatch(x -> x.getRefID().equals(item.getMobile()))) {
                continue;
            }

            ClientUser.Service.ContractModel.GetUserBatchModel getUserBatchModel = new ClientUser.Service.ContractModel.GetUserBatchModel();
            getUserBatchModel.setMallID(param.getMallID());
            getUserBatchModel.setParaType(2);
            getUserBatchModel.setParaValue(item.getMobile());
            getUserBatchModel.setRefID(item.getMobile());
            request.getGetList().add(getUserBatchModel);
        }
        ClientUser.Service.ContractModel.GetUserBatchResponse getUserBatchResponse = Mc.ClientUser.Service.Client.APIClient.getInstance().getUserBatch(request);
        if (getUserBatchResponse.getCode() != APIClientCode.Success.getCode()) {
            return getUserBatchResponse;
        }
        if (getUserBatchResponse.getData() == null || getUserBatchResponse.getData().getUserBatchDic() == null) {
            ClientUser.Service.ContractModel.GetUserBatchResponse response = new ClientUser.Service.ContractModel.GetUserBatchResponse();
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage("用户不存在或者已经冻结【用户身份验证失败】");
            return response;
        }

        return getUserBatchResponse;
    }
}
*/
