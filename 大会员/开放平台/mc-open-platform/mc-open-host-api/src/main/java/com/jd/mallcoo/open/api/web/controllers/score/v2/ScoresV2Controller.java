package com.jd.mallcoo.open.api.web.controllers.score.v2;

import com.jd.mallcoo.open.api.web.client.user.UserApiClient;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.client.user.request.DiscardConsBonusMQRequest;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.enums.ScoreEvent;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.score.param.CRMBonusInvalidCallBackParam;
import com.jd.mallcoo.open.api.web.model.score.param.v2.ConsumePromotion;
import com.jd.mallcoo.open.api.web.model.score.param.v2.ScoreChangeInformParamV2;
import com.jd.mallcoo.open.api.web.model.score.param.v2.ConsumePay;
import com.jd.mallcoo.open.api.web.service.score.ScoreServiceV2;
import com.jd.mallcoo.open.api.web.service.shop.ShopService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.io.UnsupportedEncodingException;
import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;

/**
 * 积分接口 V2
 */
@Api(tags = "积分接口 V2")
@RestController
@RequestMapping("/Score/v2")
public class ScoresV2Controller extends BaseController {

    @Autowired
    private ScoreServiceV2 scoreServiceV2;

    @Autowired
    private ShopService shopService;

    @Autowired
    private UserApiClient userApiClient;

    /**
     * 积分变更通知(CRM调用)
     *
     * @param param 积分变更通知参数
     * @return 响应结果
     */
    @ApiOperation("积分变更通知 V2")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Change/Inform")
    public APIResponse<Void> changeInform(@RequestBody ScoreChangeInformParamV2 param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if ((StringUtils.isBlank(param.getThirdPartyCardID()) && StringUtils.isBlank(param.getMobile())) ||
                param.getPayAmount() == null || param.getPayAmount() < 0 ||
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

        if (param.getTotalAmount() != null && param.getTotalAmount() < 0 ||
                param.getPromotionAmount() != null && param.getPromotionAmount() < 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "订单总金额或优惠总金额格式错误");
        }

        // 验证优惠明细列表
        if (param.getConsumePromotionList() != null && !param.getConsumePromotionList().isEmpty()) {
            for (ConsumePromotion item : param.getConsumePromotionList()) {
                if (item.getAmount() == null || item.getAmount() <= 0) {
                    return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "优惠明细列表优惠金额格式错误");
                }
            }
        }

        // 验证支付明细列表
        if (param.getConsumePayList() != null && !param.getConsumePayList().isEmpty()) {
            for (ConsumePay item : param.getConsumePayList()) {
                if (item.getAmount() == null || item.getAmount() <= 0) {
                    return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "支付明细列表支付金额格式错误");
                }
            }
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 获取商户ID
        Long sid = shopService.getShopID(basicInfo.getMallID(), null, param.getCrmShopID(), "", basicInfo.getDevID());
        if (sid == null || sid == 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常：未找到相关商家,CrmShopID未绑定猫酷商户");
        }

        // 调用scoreServiceV2.changeInform
        return scoreServiceV2.changeInform(basicInfo, sid, param);
    }

    /**
     * 线下积分作废回调
     *
     * @param param 作废回调参数
     * @return 响应结果
     */
    @ApiOperation("线下积分作废回调 V2")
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

        // 调用客户用户服务API
        DiscardConsBonusMQRequest request = new DiscardConsBonusMQRequest();
        request.setMallID(basicInfo.getMallID());
        request.setBonusAction(param.getBonusAction());
        request.setRefID(param.getRefID());
        request.setDesc(urlDecode(param.getDesc()));
        request.setCardRefID(param.getCardRefID());

        userApiClient.discardConsBonusMQ(request);

        return ResponseBuilder.success();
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
