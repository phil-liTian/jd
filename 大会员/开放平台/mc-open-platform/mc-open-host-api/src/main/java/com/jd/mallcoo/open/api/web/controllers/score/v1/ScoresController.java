package com.jd.mallcoo.open.api.web.controllers.score.v1;

import com.jd.mallcoo.open.api.web.client.user.UserApi;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.client.user.UserApiClient;
import com.jd.mallcoo.open.api.web.client.user.response.UserBatchCModel;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.enums.ScoreEvent;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.client.user.request.BonusVerifyMQRequest;
import com.jd.mallcoo.open.api.web.client.user.request.ConsumeBonusMQRequest;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.score.model.GetUserExpiredBounsModel;
import com.jd.mallcoo.open.api.web.model.score.param.*;
import com.jd.mallcoo.open.api.web.service.score.ScoreService;
import com.jd.mallcoo.open.api.web.service.shop.ShopService;
import com.jd.mallcoo.open.api.web.service.user.UserService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.io.UnsupportedEncodingException;
import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;
import java.time.ZoneId;
import java.util.Date;
import java.util.stream.Collectors;

/**
 * 积分接口 V1
 */
@Api(tags = "积分接口 V1")
@RestController
@RequestMapping("/Score/v1")
public class ScoresController extends BaseController {

    @Autowired
    private ScoreService scoreService;

    @Autowired
    private ShopService shopService;

    @Autowired
    private UserService userService;

    @Autowired
    private UserApiClient userApiClient;

    /**
     * 积分变更通知(CRM调用)
     *
     * @param param 积分变更通知参数
     * @return 响应结果
     */
    @ApiOperation("积分变更通知")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Change/Inform")
    public APIResponse<Void> changeInform(@RequestBody ScoreChangeInformParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isBlank(param.getTransID()) || StringUtils.isBlank(param.getThirdPartyCardID()) ||
                param.getTradeAmount() == null || param.getTradeAmount() <= 0 ||
                StringUtils.isBlank(param.getCrmShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 验证积分事件类型 (Cost=消费, Cost_Return=消费退货)
        if (!(param.getScoreEvent() != null && (param.getScoreEvent() == 1 || param.getScoreEvent() == 2))) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getScoreEvent() == 1 && param.getScore() != null && param.getScore() < 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getScoreEvent() == 2 && param.getScore() != null && param.getScore() > 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 获取商户ID
        Long sid = shopService.getShopID(basicInfo.getMallID(), null, param.getCrmShopID(), "", basicInfo.getDevID());

        // 调用scoreService.changeInform
        return scoreService.changeInform(basicInfo, sid, param);
    }

    /**
     * 查询会员即将清零积分
     *
     * @param param 查询参数
     * @return 即将清零积分信息
     */
    @ApiOperation("查询会员即将清零积分")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/UserExpiredBouns")
    public APIResponse<GetUserExpiredBounsModel> getUserExpiredBouns(@RequestBody GetUserExpiredBounsParam param) {
        if (param == null || (StringUtils.isBlank(param.getMobile()) && StringUtils.isBlank(param.getMallCardNo()))) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 获取用户信息
        UserBatchCModel user = null;
        try {
            if (StringUtils.isNotBlank(param.getMobile())) {
                user = userService.getUser(basicInfo.getMallID(), 2, param.getMobile());
            } else if (StringUtils.isNotBlank(param.getMallCardNo())) {
                user = userService.getUser(basicInfo.getMallID(), 3, param.getMallCardNo());
            }
        } catch (Exception e) {
            logger.error("获取用户信息异常", e);
            return ResponseBuilder.create(ClientCode.ERROR);
        }

        if (user == null) {
            return ResponseBuilder.create(ClientCode.USER_IS_NULL);
        }

        // 调用scoreService.getUserExpiredBouns
        return scoreService.getUserExpiredBouns(basicInfo, user.getUserID(), param);
    }

    /**
     * 积分超上限事件通知
     *
     * @param param 通知参数
     * @return 响应结果
     */
    @ApiOperation("积分超上限事件通知")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/OverLimit/Inform")
    public APIResponse<Void> uploadBonusLimitMQ(@RequestBody UploadBonusLimitMQParam param) {
        if (param == null || StringUtils.isBlank(param.getRefID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 调用scoreService.uploadBonusLimitMQ
        return scoreService.uploadBonusLimitMQ(basicInfo, param);
    }

    /**
     * CRM积分变更事件
     *
     * @param param 积分变更事件参数
     * @return 响应结果
     */
    @ApiOperation("CRM积分变更事件")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/VipBonus/Change")
    public APIResponse<Void> modifyVipBonusMQ(@RequestBody ModifyVipBonusMQParam param) {
        if (param == null || StringUtils.isBlank(param.getRefID()) ||
                param.getGetBonus() == null || param.getAfterBonus() == null ||
                param.getCreateTime() == null || StringUtils.isBlank(param.getCardRefID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 验证积分事件是否存在
        if (!ScoreEvent.isDefined(param.getBonusAction())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "该积分事件不存在");
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 调用scoreService.modifyVipBonusMQ
        return scoreService.modifyVipBonusMQ(basicInfo, param);
    }

    /**
     * CRM积分处理结果通知(第三方CRM专用)
     *
     * @param param 通知参数
     * @return 响应结果
     */
    @ApiOperation("CRM积分处理结果通知")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Verify/Inform")
    public APIResponse<Void> bonusVerifyInform(@RequestBody BonusVerifyInformParam param) {
        if (param == null || StringUtils.isBlank(param.getRefID()) ||
                param.getBonus() == null || param.getCurrentBonus() == null ||
                param.getBonusVerifyTime() == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 验证积分事件是否存在
        if (!ScoreEvent.isDefined(param.getBonusAction())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "该积分事件不存在");
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 调用scoreService.crmBonusVerifyInform
        return scoreService.crmBonusVerifyInform(basicInfo, param);
    }

    /**
     * CRM积分审核事件(猫酷CRM专用)
     *
     * @param param 审核参数
     * @return 响应结果
     */
    @ApiOperation("CRM积分审核事件")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Bonus/Audit")
    public APIResponse<Void> bonusAudit(@RequestBody BonusVerifyInformParam param) {
        if (param == null || StringUtils.isBlank(param.getRefID()) ||
                param.getBonus() == null || param.getCurrentBonus() == null ||
                param.getBonusVerifyTime() == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 验证积分事件是否存在
        if (!ScoreEvent.isDefined(param.getBonusAction())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "该积分事件不存在");
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 调用客户用户服务API
        BonusVerifyMQRequest request = new BonusVerifyMQRequest();
        request.setMallID(basicInfo.getMallID());
        request.setBonusAction(param.getBonusAction());
        request.setRefID(param.getRefID());
        request.setDesc(urlDecode(param.getDesc()));
        request.setBonus(param.getBonus() != null ? param.getBonus().doubleValue() : null);
        request.setBonusVerifyStatus(param.getBonusVerifyStatus());
        if (param.getBonusVerifyTime() != null) {
            request.setBonusVerifyTime(Date.from(param.getBonusVerifyTime().atZone(ZoneId.systemDefault()).toInstant()));
        }
        request.setCurrentBonus(param.getCurrentBonus() != null ? param.getCurrentBonus().doubleValue() : null);
        request.setAsyncStatus(param.getAsyncStatus());

        userApiClient.bonusVerifyMQ(request);

        return ResponseBuilder.success();
    }

    /**
     * 线下积分作废回调
     *
     * @param param 作废回调参数
     * @return 响应结果
     */
    @ApiOperation("线下积分作废回调")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Invalid/Inform")
    public APIResponse<Void> bonusInvalidCallBack(@RequestBody CRMBonusInvalidCallBackParam param) {
        if (param == null || StringUtils.isBlank(param.getRefID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 验证积分事件是否存在
        if (!ScoreEvent.isDefined(param.getBonusAction())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "该积分事件不存在");
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 调用scoreService.crmBonusInvalidCallBack
        return scoreService.crmBonusInvalidCallBack(basicInfo, param);
    }

    /**
     * 消费积分事件
     *
     * @param param 消费积分参数
     * @return 响应结果
     */
    @ApiOperation("消费积分事件")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/ConsumeBonus")
    public APIResponse<Void> consumeBonus(@RequestBody ConsumeBonusParam param) {
        try {
            if (StringUtils.isBlank(param.getCardRefID()) || StringUtils.isBlank(param.getRefID())) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
            }

            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
            }

            // URL解码活动规则名称
            if (param.getMBonusActivityRuleInfoList() != null && !param.getMBonusActivityRuleInfoList().isEmpty()) {
                for (MBonusActivityRuleInfo ruleInfo : param.getMBonusActivityRuleInfoList()) {
                    if (StringUtils.isNotBlank(ruleInfo.getRuleName())) {
                        ruleInfo.setRuleName(urlDecode(ruleInfo.getRuleName()));
                    }
                }
            }

            // 调用客户用户服务API
            ConsumeBonusMQRequest request = new ConsumeBonusMQRequest();
            request.setCardRefID(param.getCardRefID());
            request.setRefID(param.getRefID());
            request.setMobile(param.getMobile());
            request.setMallID(basicInfo.getMallID());
            request.setBonus(param.getBonus() != null ? param.getBonus().doubleValue() : null);
            request.setCurrentBonus(param.getCurrentBonus() != null ? param.getCurrentBonus().doubleValue() : null);
            request.setShopID(param.getShopID());
            request.setAmount(param.getAmount() != null ? param.getAmount().doubleValue() : null);
            request.setTradeNo(param.getTradeNo());
            request.setTradeSerialNo(param.getTradeSerialNo());
            request.setDeviceID(param.getDeviceID());
            if (param.getTradeTime() != null) {
                request.setTradeTime(Date.from(param.getTradeTime().atZone(ZoneId.systemDefault()).toInstant()));
            }
            request.setTradeID(param.getTradeID());
            request.setConsBonusOrigin(param.getConsBonusOrigin());
            request.setAppChannelID(param.getAppChannelID() != null ? String.valueOf(param.getAppChannelID()) : null);
            request.setAppChannelName(urlDecode(param.getAppChannelName()));
            request.setDesc(urlDecode(param.getRemark()));
            request.setBusinessSourceID(param.getBusinessSourceID());
            request.setBusinessSourceData(urlDecode(param.getBusinessSourceData()));
            request.setBasicConsumeBonus(param.getBasicConsumeBonus() != null ? param.getBasicConsumeBonus().doubleValue() : 0.0);
            request.setCardTypeID(param.getCardTypeID());
            request.setConsumePhotoList(param.getConsumePhotoList());
            if (param.getCreateTime() != null) {
                request.setCreateTime(Date.from(param.getCreateTime().atZone(ZoneId.systemDefault()).toInstant()));
            }

            // 转换活动规则列表
            if (param.getMBonusActivityRuleInfoList() != null) {
                request.setMBonusActivityRuleInfoList(
                        param.getMBonusActivityRuleInfoList().stream().map(rule -> {
                            ConsumeBonusMQRequest.BonusActivityRuleInfo info = new ConsumeBonusMQRequest.BonusActivityRuleInfo();
                            info.setRuleID(rule.getRuleID());
                            info.setRuleName(rule.getRuleName());
                            info.setBonus(rule.getBonus() != null ? rule.getBonus().doubleValue() : null);
                            return info;
                        }).collect(Collectors.toList())
                );
            }

            userApiClient.consumeBonusMQ(request);

            return ResponseBuilder.success();
        } catch (Exception e) {
            logger.error("ConsumeBonus error", e);
            return ResponseBuilder.create(ClientCode.ERROR);
        }
    }

    /**
     * URL解码辅助方法
     */
    private String urlDecode(String value) {
        if (StringUtils.isBlank(value)) {
            return value;
        }
        try {
            return URLDecoder.decode(value, StandardCharsets.UTF_8.name());
        } catch (UnsupportedEncodingException e) {
            logger.warn("URL解码失败: {}", value);
            return value;
        }
    }
}
