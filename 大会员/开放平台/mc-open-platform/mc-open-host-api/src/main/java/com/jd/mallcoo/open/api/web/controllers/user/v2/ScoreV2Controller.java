package com.jd.mallcoo.open.api.web.controllers.user.v2;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.user.v2.model.ConsumeScoreByCardNoModel;
import com.jd.mallcoo.open.api.web.model.user.v2.model.ConsumeScoreByMobileModel;
import com.jd.mallcoo.open.api.web.model.user.v2.model.GetScoreRecordModel;
import com.jd.mallcoo.open.api.web.model.user.v2.param.GetScoreRecordParam;
import com.jd.mallcoo.open.api.web.model.user.v2.param.PlusConsumeScoreParam;
import com.jd.mallcoo.open.api.web.service.shop.ShopService;
import com.jd.mallcoo.open.api.web.service.user.UserV2Service;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.StringUtils;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 用户积分管理接口 V2
 *
 * @author converted from C#
 */
@Api(tags = "用户积分管理接口V2")
@Slf4j
@RestController
@RequestMapping("/User/Score/v2")
public class ScoreV2Controller extends BaseController {

    @Autowired
    private ShopService shopService;

    @Autowired
    private UserV2Service userV2Service;

    /**
     * 根据手机号消费增加积分
     *
     * @param param 消费积分参数
     * @return 消费积分结果
     */
    @ApiOperation("根据手机号消费增加积分")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Consume/Plus/ByMobile")
    public APIResponse<ConsumeScoreByMobileModel> consumePlusByMobile(@RequestBody @Validated PlusConsumeScoreParam param) {
        // 参数校验
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isEmpty(param.getMobile()) ||
                param.getPayAmount() == null || param.getPayAmount() < 0 ||
                param.getTradeTime() == null ||
                (param.getMcShopID() == null && StringUtils.isEmpty(param.getCrmShopID()) && StringUtils.isEmpty(param.getDevShopID()))) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if ((param.getTotalAmount() != null && param.getTotalAmount() < 0) ||
                (param.getPromotionAmount() != null && param.getPromotionAmount() < 0)) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "订单总金额或优惠总金额格式错误");
        }

        // 验证优惠明细列表
        if (param.getConsumePromotionList() != null && !param.getConsumePromotionList().isEmpty()) {
            for (PlusConsumeScoreParam.ConsumePromotion item : param.getConsumePromotionList()) {
                if (item.getAmount() == null || item.getAmount() <= 0) {
                    return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "优惠明细列表优惠金额格式错误");
                }
            }
        }

        // 验证付费明细列表
        if (param.getConsumePayList() != null && !param.getConsumePayList().isEmpty()) {
            for (PlusConsumeScoreParam.ConsumePay item : param.getConsumePayList()) {
                if (item.getAmount() == null || item.getAmount() <= 0) {
                    return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "付费明细列表优惠金额格式错误");
                }
            }
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 获取商户ID
        Long sid = shopService.getShopID(basicInfo.getMallID(), param.getMcShopID(), param.getCrmShopID(), param.getDevShopID(), basicInfo.getDevID());
        if (sid == 0 && StringUtils.isEmpty(param.getCrmShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常：未找到相关商家");
        }

        param.setMcShopID(sid);

        // 调用用户服务
        return userV2Service.consumePlusByMobile(param, basicInfo);
    }

    /**
     * 根据卡号增加消费积分
     *
     * @param param 消费积分参数
     * @return 消费积分结果
     */
    @ApiOperation("根据卡号增加消费积分")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Consume/Plus/ByMallCardNo")
    public APIResponse<ConsumeScoreByCardNoModel> consumePlusByMallCardNo(@RequestBody @Validated PlusConsumeScoreParam param) {
        // 参数校验
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isEmpty(param.getMallCardNo()) ||
                param.getPayAmount() == null || param.getPayAmount() < 0 ||
                param.getTradeTime() == null ||
                (param.getMcShopID() == null && StringUtils.isEmpty(param.getCrmShopID()) && StringUtils.isEmpty(param.getDevShopID()))) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if ((param.getTotalAmount() != null && param.getTotalAmount() < 0) ||
                (param.getPromotionAmount() != null && param.getPromotionAmount() < 0)) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "订单总金额或优惠总金额格式错误");
        }

        // 验证优惠明细列表
        if (param.getConsumePromotionList() != null && !param.getConsumePromotionList().isEmpty()) {
            for (PlusConsumeScoreParam.ConsumePromotion item : param.getConsumePromotionList()) {
                if (item.getAmount() == null || item.getAmount() <= 0) {
                    return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "优惠明细列表优惠金额格式错误");
                }
            }
        }

        // 验证付费明细列表
        if (param.getConsumePayList() != null && !param.getConsumePayList().isEmpty()) {
            for (PlusConsumeScoreParam.ConsumePay item : param.getConsumePayList()) {
                if (item.getAmount() == null || item.getAmount() <= 0) {
                    return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "付费明细列表优惠金额格式错误");
                }
            }
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 获取商户ID
        Long sid = shopService.getShopID(basicInfo.getMallID(), param.getMcShopID(), param.getCrmShopID(), param.getDevShopID(), basicInfo.getDevID());
        if (sid == 0 && StringUtils.isEmpty(param.getCrmShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常：未找到相关商家");
        }

        param.setMcShopID(sid);

        // 调用用户服务
        return userV2Service.consumePlusByCardNo(param, basicInfo);
    }

    /**
     * 根据微信OpenID增加消费积分
     *
     * @param param 消费积分参数
     * @return 消费积分结果
     */
    @ApiOperation("根据微信OpenID增加消费积分")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Consume/Plus/ByWXOpenID")
    public APIResponse<ConsumeScoreByMobileModel> consumePlusByWXOpenID(@RequestBody @Validated PlusConsumeScoreParam param) {
        // 参数校验
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isEmpty(param.getWxOpenID()) ||
                param.getPayAmount() == null || param.getPayAmount() < 0 ||
                param.getTradeTime() == null ||
                (param.getMcShopID() == null && StringUtils.isEmpty(param.getCrmShopID()) && StringUtils.isEmpty(param.getDevShopID()))) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if ((param.getTotalAmount() != null && param.getTotalAmount() <= 0) ||
                (param.getPromotionAmount() != null && param.getPromotionAmount() < 0)) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "订单总金额或优惠总金额格式错误");
        }

        // 验证优惠明细列表
        if (param.getConsumePromotionList() != null && !param.getConsumePromotionList().isEmpty()) {
            for (PlusConsumeScoreParam.ConsumePromotion item : param.getConsumePromotionList()) {
                if (item.getAmount() == null || item.getAmount() <= 0) {
                    return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "优惠明细列表优惠金额格式错误");
                }
            }
        }

        // 验证付费明细列表
        if (param.getConsumePayList() != null && !param.getConsumePayList().isEmpty()) {
            for (PlusConsumeScoreParam.ConsumePay item : param.getConsumePayList()) {
                if (item.getAmount() == null || item.getAmount() <= 0) {
                    return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "付费明细列表优惠金额格式错误");
                }
            }
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 获取商户ID
        Long sid = shopService.getShopID(basicInfo.getMallID(), param.getMcShopID(), param.getCrmShopID(), param.getDevShopID(), basicInfo.getDevID());
        if (sid == 0 && StringUtils.isEmpty(param.getCrmShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常：未找到相关商家");
        }

        param.setMcShopID(sid);

        // 调用用户服务
        return userV2Service.consumePlusByOpenID(param, basicInfo);
    }

    /**
     * 获取会员积分明细列表
     *
     * @param param 查询参数
     * @return 积分明细
     */
    @ApiOperation("获取会员积分明细列表")
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Get/Records")
    public APIResponse<GetScoreRecordModel> getRecords(@RequestBody @Validated GetScoreRecordParam param) {
        // 参数校验：手机号、卡号、OpenUserID至少提供一个
        if (StringUtils.isEmpty(param.getMobile()) &&
                StringUtils.isEmpty(param.getMallCardNo()) &&
                StringUtils.isEmpty(param.getOpenUserID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 获取基础信息
        var basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 调用用户服务
        return userV2Service.getScoreRecords(param, basicInfo);
    }
}
