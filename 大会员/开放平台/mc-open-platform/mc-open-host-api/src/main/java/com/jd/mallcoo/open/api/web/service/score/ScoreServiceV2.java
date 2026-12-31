package com.jd.mallcoo.open.api.web.service.score;

import com.jd.mallcoo.open.api.web.client.user.UserApi;
import com.jd.mallcoo.open.api.web.client.user.request.UpdateCRMConsumeBonusV2Request;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.score.param.v2.ScoreChangeInformParamV2;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 积分服务V2
 * 单日调用量: 80万次
 */
@Slf4j
@Service
public class ScoreServiceV2 {

    @Autowired
    private UserApi userApiClient;

    /**
     * 积分变更通知 V2
     * 单日调用量: 80万次
     *
     * @param basicInfo 基础信息
     * @param shopId 商户ID
     * @param param 积分变更通知参数
     * @return 响应结果
     */
    public APIResponse<Void> changeInform(BasicInfo basicInfo, Long shopId, ScoreChangeInformParamV2 param) {
        try {
            log.info("积分变更通知V2开始 - MallID: {}, ShopID: {}, TransID: {}, CardID: {}, ScoreEvent: {}",
                    basicInfo.getMallID(), shopId, param.getTransID(), param.getThirdPartyCardID(), param.getScoreEvent());

            // 构建请求
            UpdateCRMConsumeBonusV2Request request = new UpdateCRMConsumeBonusV2Request();
            request.setMallID(basicInfo.getMallID());
            request.setTradeNo(param.getTransID());
            request.setCardID(param.getThirdPartyCardID());
            request.setBonusAction(param.getScoreEvent());
            request.setPayAmount(param.getPayAmount());
            request.setTradeTime(param.getTradeTime());
            request.setShopID(shopId);
            request.setShopCode(param.getCrmShopID());
            request.setConsumeTradeNo(param.getTradeSerialNo());
            request.setDeviceNO(param.getPosID());
            request.setReturnTime(param.getReturnTime());
            request.setReturnAmount(param.getReturnAmount());
            request.setBonus(param.getScore() != null ? param.getScore().doubleValue() : null);
            request.setAppChannelID(basicInfo.getAppID());
            request.setAppChannelName(basicInfo.getAppName());
            request.setTotalAmount(param.getTotalAmount());
            request.setPromotionAmount(param.getPromotionAmount());
            request.setConsumePromotionList(param.getConsumePromotionList());
            request.setConsumePayList(param.getConsumePayList());
            request.setBusinessSourceID(1);
            request.setBusinessSourceData(basicInfo.getAppID());
            request.setBonusChannel(param.getBonusChannel());
            request.setMobile(param.getMobile());
            request.setRemark(param.getRemark());

            // 调用API
            com.jd.mallcoo.rpc.rest.entity.ResultVO<Void> response = userApiClient.updateCRMConsumeBonusV2(request);

            if (response == null || response.code != 1) {
                log.error("积分变更通知V2失败 - TransID: {}, ErrorCode: {}, ErrorMsg: {}",
                        param.getTransID(), response != null ? response.code : "null", response != null ? response.msg : "null");
                return ResponseBuilder.create(ClientCode.FAIL, response != null ? response.msg : "接口调用失败");
            }

            log.info("积分变更通知V2成功 - TransID: {}", param.getTransID());
            return ResponseBuilder.success();

        } catch (Exception ex) {
            log.error("积分变更通知V2异常 - TransID: " + (param != null ? param.getTransID() : "null"), ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }
}
