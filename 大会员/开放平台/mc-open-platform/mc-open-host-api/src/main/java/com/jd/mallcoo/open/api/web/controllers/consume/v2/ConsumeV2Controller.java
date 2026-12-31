package com.jd.mallcoo.open.api.web.controllers.consume.v2;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.consume.model.ConsumePay;
import com.jd.mallcoo.open.api.web.model.consume.model.ConsumePromotion;
import com.jd.mallcoo.open.api.web.model.consume.param.v2.DataInformParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.consume.ConsumeServiceV2;
import com.jd.mallcoo.open.api.web.service.shop.ShopService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * 消费控制器 V2
 */
@Api(tags = "消费接口 V2")
@RestController
@RequestMapping("/Consume/V2")
public class ConsumeV2Controller extends BaseController {

    @Autowired
    private ConsumeServiceV2 consumeServiceV2;

    @Autowired
    private ShopService shopService;

    /**
     * 消费数据通知 单日800
     * @param param 消费参数
     * @return API响应
     */
    @ApiOperation("消费数据通知 V2")
    @PostMapping("/Data/Inform")
    @OpenAuthCheck(clientName = "OpenApi")
    public APIResponse<Void> dataInform(@RequestBody DataInformParam param) {

        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 验证必填参数
        if (StringUtils.isEmpty(param.getTransID()) || param.getPayAmount() == null || param.getPayAmount() < 0 || param.getTradeTime() == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 没有传入商户时
        if (param.getMcShopID() == null && StringUtils.isEmpty(param.getCrmShopID()) && StringUtils.isEmpty(param.getDevShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 验证订单总金额和优惠金额
        if (param.getTotalAmount() != null && param.getTotalAmount() < 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "订单总金额或优惠总金额格式错误");
        }

        if (param.getPromotionAmount() != null && param.getPromotionAmount() < 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "订单总金额或优惠总金额格式错误");
        }

        // 验证优惠明细
        List<ConsumePromotion> consumePromotionList = param.getConsumePromotionList();
        if (consumePromotionList != null && !consumePromotionList.isEmpty()) {
            for (ConsumePromotion item : consumePromotionList) {
                if (item.getAmount() == null || item.getAmount() <= 0) {
                    return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "优惠明细列表优惠金额格式错误");
                }
            }
        }

        // 验证支付明细
        List<ConsumePay> consumePayList = param.getConsumePayList();
        if (consumePayList != null && !consumePayList.isEmpty()) {
            for (ConsumePay item : consumePayList) {
                if (item.getAmount() == null || item.getAmount() <= 0) {
                    return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "付费明细列表优惠金额格式错误");
                }
            }
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        Long sid = shopService.getShopID(basicInfo.getMallID(), param.getMcShopID(), param.getCrmShopID(), param.getDevShopID(), basicInfo.getDevID());
        if (sid == 0 && StringUtils.isBlank(param.getCrmShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常:未找到相关商家");
        }

        param.setMcShopID(sid);

        // 调用服务并等待结果
        APIResponse<Void> result = consumeServiceV2.dataInform(basicInfo, param).join();

        return result;
    }
}
