package com.jd.mallcoo.service.core.service.openapi;


import com.jd.mallcoo.common.business.CouponBusiness;
import com.jd.mallcoo.enums.basic.CouponChangeChannelV2;
import com.jd.mallcoo.enums.basic.CouponChangePlatformV2;
import com.jd.mallcoo.enums.basic.ReceiveState;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.openapi.entity.GetCoupon_UserInfo;
import com.jd.mallcoo.service.contract.dto.v1.openapi.model.GetCouponModel;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetMultiCouponParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.SendCouponUserParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.SendCoupon_UserInfo;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.SendCouponModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.SendCouponParam;
import com.jd.mallcoo.service.core.service.coupon.send.SendCouponService;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.time.LocalDateTime;

/**
 * 开放平台 发券service
 */
@Service
public class OpenSendService {

    // 服务注入
    /**
     * 发券service
     */
    private final SendCouponService sendService;

    /**
     * 构造函数
     * @param sendCouponService 发券service
     */
    public OpenSendService(SendCouponService sendCouponService) {
        this.sendService = sendCouponService;
    }

    /**
     * 多券领取接口【第三方平台专用】
     * @param param 参数
     * @return APIResponse<List<GetCouponModel>>
     */
    public APIResponse<List<GetCouponModel>> getMultiCoupon(GetMultiCouponParam param) throws Exception {
        APIResponse<List<GetCouponModel>> result = new APIResponse<>();
        result.setData(new ArrayList<>());
        if (param.getUserList() == null || param.getUserList().isEmpty() || param.getMallID() < 1) {
            result.setCode(APIClientCode.ParamError.getCode());
            result.setMessage(APIClientCode.ParamError.getDesc());
            return result;
        }

        SendCouponParam sendParam = new SendCouponParam();
        sendParam.setChangeChannel(CouponChangeChannelV2.OpenPlatform.getCode());
        sendParam.setChangePlatform(CouponChangePlatformV2.Web.getCode());
        sendParam.setIsAllSuccess(false);
        sendParam.setMallID(param.getMallID());
        sendParam.setReceiveState(ReceiveState.Receive.getCode());

        // 拼接发券用户数据
        List<SendCoupon_UserInfo> userList = new ArrayList<>();
        List<SendCouponUserParam> sendCouponUserParamList = new ArrayList<>();
        GetCouponModel model;
        for (GetCoupon_UserInfo item : param.getUserList()) {
            model = new GetCouponModel();
            model.setTraceID(item.getTraceID());
            model.setOpenUserID(item.getOpenUserID());
            model.setBussinessID(item.getBussinessID());
            model.setPICMID(item.getPICMID());
            model.setMobile(item.getMobile());

            if (item.getOpenUserID() == null || item.getOpenUserID().trim().isEmpty()) {
                item.setOpenUserID("0");
            }
            long userID = Long.parseLong(item.getOpenUserID());

            // 参数验证
            if (item.getTraceID() == null || item.getTraceID().trim().isEmpty() || "null".equals(item.getTraceID())) {
                model.setIsSuccess(false);
                model.setFailReason("【追踪ID】不能为空!");
                model.setCode(APIClientCode.TraceIDNotEmpty.getCode());
                result.getData().add(model);
                continue;
            }

            if (userID < 1) {
                model.setIsSuccess(false);
                model.setFailReason("【OpenID(用户ID)】错误!");
                model.setCode(APIClientCode.ParamError.getCode());
                result.getData().add(model);
                continue;
            }

            if (item.getPICMID() == null || item.getPICMID().trim().isEmpty()) {
                model.setIsSuccess(false);
                model.setFailReason("【投放ID】错误!");
                model.setCode(APIClientCode.ParamError.getCode());
                result.getData().add(model);
                continue;
            }

            // 解析投放ID
            long picmID = 0;
            try {
                picmID = CouponBusiness.picmIDDecrypt(item.getPICMID());
            } catch (Exception e) {
                model.setIsSuccess(false);
                model.setFailReason("【投放ID】错误!");
                model.setCode(APIClientCode.ParamError.getCode());
                result.getData().add(model);
                continue;
            }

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

            SendCouponUserParam sendCouponUserParamEn = new SendCouponUserParam();
            sendCouponUserParamEn.setMobile(item.getMobile());
            sendCouponUserParamEn.setTracID(item.getTraceID());
            sendCouponUserParamEn.setUserID(userID);
            sendCouponUserParamList.add(sendCouponUserParamEn);
        }

        // 发券
        if (!userList.isEmpty()) {
            sendParam.setUserList(userList);
            APIResponse<List<SendCouponModel>> sendCouponResult = sendService.sendCoupon(sendParam,100);
            if (sendCouponResult.getCode() == APIClientCode.Success.getCode()) {
                for (SendCouponModel item : sendCouponResult.getData()) {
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
                    model.setPICMID(CouponBusiness.picmIDEncrypt(item.getPICMID()));
                    if (item.getCode() == APIClientCode.Success.getCode()) {
                        model.setCode(APIClientCode.Success.getCode());
                        model.setVCode(CouponBusiness.getVCodeByShowType(item.getVCode(), item.getShowType()));
                        model.setEnableTime(item.getEnableTime());
                        model.setOverdueTime(item.getOverdueTime());
                        model.setIsSuccess(true);
                        result.getData().add(model);
                    } else {
                        model.setIsSuccess(false);
                        model.setCode(item.getCode());
                        model.setFailReason(String.format("[%d]%s", item.getCode(), item.getCodeMsg()));
                        if (item.getCode() == APIClientCode.CouponReceive.getCode()) {
                            model.setVCode(CouponBusiness.getVCodeByShowType(item.getVCode(), item.getShowType()));
                            model.setEnableTime(item.getEnableTime());
                            model.setOverdueTime(item.getOverdueTime());
                        }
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
                    model.setPICMID(CouponBusiness.picmIDEncrypt(item.getPICMID()));
                    model.setIsSuccess(false);
                    model.setCode(sendCouponResult.getCode());
                    model.setFailReason(String.format("[%d]%s", sendCouponResult.getCode(), sendCouponResult.getMessage()));

                    result.getData().add(model);
                }
            }
        }

        result.setCode(APIClientCode.Success.getCode());
        result.setMessage(APIClientCode.Success.getDesc());
        return result;
    }
}
