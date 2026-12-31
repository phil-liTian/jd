package com.jd.mallcoo.service.core.service.coupon.send;

import com.jd.mallcoo.common.business.CouponBusiness;
import com.jd.mallcoo.common.business.NumberBusiness;
import com.jd.mallcoo.enums.info.OperationMethod;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.SendCouponParam;
import org.springframework.stereotype.Component;

/**
 * 发券接口公用逻辑
 */
@Component
public class SendCouponPub {

    /**
     * 发券接口入参校验
     *
     * @param request 接口入参
     * @param sendMax 单次最大发券量
     * @return APIResponse
     */
    public APIResponse checkSendRequest(SendCouponParam request, int sendMax) {
        APIResponse response = new APIResponse();

        // 基础校验
        if (request == null || request.getMallID() <= 0 || request.getUserList() == null || request.getUserList().isEmpty()) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        // "发券方"相关信息处理
        var tupSendInfo = CouponBusiness.getSendInfo(request.getSendType(), request.getSendShopID(), request.getChangeChannel());
        request.setSendType(tupSendInfo.getItem1());
        request.setSendShopID(tupSendInfo.getItem2());

        // 发券方验证（主动式发券）
        if (request.getSendType() == OperationMethod.Shop.getCode() && request.getSendShopID() <= 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc() + "【发券方为商户时，SendShopID必须有值】");
            return response;
        }

        // 每次最多发放卡券数量验证
        if (request.getUserList().size() > sendMax) {
            response.setCode(APIClientCode.DataOverflow.getCode());
            response.setMessage(String.format("%s【MaxCount：%d】", APIClientCode.DataOverflow.getDesc(), sendMax));
            return response;
        }

        for (var sendInfo : request.getUserList()) {
            // 生成券的全局唯一订单号
            if (sendInfo.getOrderNo() == null || sendInfo.getOrderNo().trim().isEmpty()) {
                sendInfo.setOrderNo(NumberBusiness.getSendCouponOrderNo(request.getMallID(), sendInfo.getUserID(), sendInfo.getTraceID()));
            }
        }

        return response;
    }
}
