package com.jd.mallcoo.open.api.web.service.score;

import com.jd.mallcoo.open.api.web.client.user.UserApiClient;
import com.jd.mallcoo.open.api.web.client.user.request.*;
import com.jd.mallcoo.open.api.web.client.user.response.*;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.score.model.GetUserExpiredBounsModel;
import com.jd.mallcoo.open.api.web.model.score.param.*;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.ZoneId;
import java.util.Date;

/**
 * 积分服务
 */
@Slf4j
@Service
public class ScoreService {

    @Autowired
    private UserApiClient userApiClient;

    /**
     * 积分变更通知 (CRM调用)
     */
    public APIResponse<Void> changeInform(BasicInfo basicInfo, Long shopId, ScoreChangeInformParam param) {
        log.info("积分变更通知开始 - MallID: {}, ShopID: {}, TransID: {}, CardID: {}, ScoreEvent: {}",
                basicInfo.getMallID(), shopId, param.getTransID(), param.getThirdPartyCardID(), param.getScoreEvent());

        UpdateCRMConsumeBonusRequest request = new UpdateCRMConsumeBonusRequest();
        request.setMallID(basicInfo.getMallID());
        request.setTradeNo(param.getTransID());
        request.setCardID(param.getThirdPartyCardID());
        request.setBonusAction(param.getScoreEvent());
        request.setAmount(param.getTradeAmount());
        request.setShopID(shopId);
        request.setBonus(param.getScore() != null ? param.getScore().doubleValue() : null);

        userApiClient.updateCRMConsumeBonus(request);

        log.info("积分变更通知成功 - TransID: {}", param.getTransID());
        return ResponseBuilder.success();
    }

    /**
     * 查询会员即将清零积分
     */
    public APIResponse<GetUserExpiredBounsModel> getUserExpiredBouns(BasicInfo basicInfo, Long userId, GetUserExpiredBounsParam param) {
        log.info("查询会员即将清零积分开始 - MallID: {}, UserID: {}, Mobile: {}, CardNo: {}",
                basicInfo.getMallID(), userId, param.getMobile(), param.getMallCardNo());

        UserExpiredBonusRequest request = new UserExpiredBonusRequest();
        request.setMallID(basicInfo.getMallID());
        request.setUserID(userId);

        ExpiredBonusModel result = userApiClient.getUserExpiredBonus(request);

        GetUserExpiredBounsModel model = new GetUserExpiredBounsModel();
        if (result != null) {
            model.setUserID(userId);
            model.setExpiredBonus(result.getBonus() != null ? result.getBonus().intValue() : 0);
            if (result.getClearTime() != null) {
                model.setExpireTime(result.getClearTime().toInstant()
                        .atZone(ZoneId.systemDefault()).toLocalDateTime());
            }
        }

        log.info("查询会员即将清零积分成功 - UserID: {}, ExpiredBonus: {}", userId, model.getExpiredBonus());
        return ResponseBuilder.success(model);
    }

    /**
     * 积分超上限事件通知
     */
    public APIResponse<Void> uploadBonusLimitMQ(BasicInfo basicInfo, UploadBonusLimitMQParam param) {
        log.info("积分超上限事件通知开始 - MallID: {}, RefID: {}", basicInfo.getMallID(), param.getRefID());

        SendBonusLimitMQRequest request = new SendBonusLimitMQRequest();
        request.setMallID(basicInfo.getMallID());
        request.setRefID(param.getRefID());

        userApiClient.sendBonusLimitMQ(request);

        log.info("积分超上限事件通知成功 - RefID: {}", param.getRefID());
        return ResponseBuilder.success();
    }

    /**
     * CRM积分变更事件
     */
    public APIResponse<Void> modifyVipBonusMQ(BasicInfo basicInfo, ModifyVipBonusMQParam param) {
        log.info("CRM积分变更事件开始 - MallID: {}, RefID: {}, CardRefID: {}, BonusAction: {}",
                basicInfo.getMallID(), param.getRefID(), param.getCardRefID(), param.getBonusAction());

        ModifyVipBonusMQRequest request = new ModifyVipBonusMQRequest();
        request.setMallID(basicInfo.getMallID());
        request.setCardRefID(param.getCardRefID());
        request.setGetBonus(param.getGetBonus() != null ? param.getGetBonus().doubleValue() : null);
        request.setAfterBonus(param.getAfterBonus() != null ? param.getAfterBonus().doubleValue() : null);
        request.setBonusAction(param.getBonusAction());
        request.setRefID(param.getRefID());

        if (param.getCreateTime() != null) {
            request.setCreateTime(Date.from(param.getCreateTime().atZone(ZoneId.systemDefault()).toInstant()));
        }

        userApiClient.modifyVipBonusMQ(request);

        log.info("CRM积分变更事件成功 - RefID: {}", param.getRefID());
        return ResponseBuilder.success();
    }

    /**
     * CRM积分处理结果通知
     */
    public APIResponse<Void> crmBonusVerifyInform(BasicInfo basicInfo, BonusVerifyInformParam param) {
        log.info("CRM积分处理结果通知开始 - MallID: {}, RefID: {}, BonusAction: {}, BonusVerifyStatus: {}",
                basicInfo.getMallID(), param.getRefID(), param.getBonusAction(), param.getBonusVerifyStatus());

        CRMBonusVerifyCallBackRequest request = new CRMBonusVerifyCallBackRequest();
        request.setMallID(basicInfo.getMallID());
        request.setBonusAction(param.getBonusAction());
        request.setRefID(param.getRefID());
        request.setDesc(param.getDesc());
        request.setBonus(param.getBonus() != null ? param.getBonus().doubleValue() : null);
        request.setBonusVerifyStatus(param.getBonusVerifyStatus());

        if (param.getBonusVerifyTime() != null) {
            request.setBonusVerifyTime(Date.from(param.getBonusVerifyTime().atZone(ZoneId.systemDefault()).toInstant()));
        }

        request.setCurrentBonus(param.getCurrentBonus() != null ? param.getCurrentBonus().doubleValue() : null);

        userApiClient.crmBonusVerifyCallback(request);

        log.info("CRM积分处理结果通知成功 - RefID: {}", param.getRefID());
        return ResponseBuilder.success();
    }

    /**
     * 线下积分作废回调
     */
    public APIResponse<Void> crmBonusInvalidCallBack(BasicInfo basicInfo, CRMBonusInvalidCallBackParam param) {
        log.info("线下积分作废回调开始 - MallID: {}, RefID: {}, CardRefID: {}, BonusAction: {}",
                basicInfo.getMallID(), param.getRefID(), param.getCardRefID(), param.getBonusAction());

        CRMBonusVerifyCallBackRequest request = new CRMBonusVerifyCallBackRequest();
        request.setMallID(basicInfo.getMallID());
        request.setRefID(param.getRefID());
        request.setBonusAction(param.getBonusAction());
        request.setDesc(param.getDesc());

        userApiClient.crmBonusVerifyCallback(request);

        log.info("线下积分作废回调成功 - RefID: {}", param.getRefID());
        return ResponseBuilder.success();
    }
}