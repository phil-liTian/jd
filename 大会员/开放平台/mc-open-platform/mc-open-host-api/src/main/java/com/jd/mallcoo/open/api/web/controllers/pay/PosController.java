package com.jd.mallcoo.open.api.web.controllers.pay;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.shop.ShopService;
import com.jd.mallcoo.open.api.web.service.pay.PosService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * POS支付接口
 */
@Slf4j
@RestController
@RequestMapping("/Pay/Pos/V1")
@Api(tags = "POS支付接口")
public class PosController extends BaseController {

    @Autowired
    private ShopService shopService;

    @Autowired
    private PosService posService;

    /**
     * 创建订单
     * @param param 订单参数
     * @return 订单结果
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Order/Add")
    @ApiOperation(value = "创建订单", notes = "创建POS订单")
    public APIResponse<PosService.PosOrderModel> orderAdd(@RequestBody PosService.PosOrderParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 商家校验
        if (StringUtils.isNotBlank(param.getDevShopID())) {
            APIResponse<PosService.PosOrderModel> valid = shopValidate(param.getDevShopID());
            if (valid.getCode() != 1) {
                return valid;
            }
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }
        param.setMallID(basicInfo.getMallID());

        return posService.orderAdd(param);
    }

    /**
     * 订单同步
     * @param param 同步参数
     * @return 结果
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Order/Sync")
    @ApiOperation(value = "订单同步", notes = "同步POS订单")
    public APIResponse<Void> orderSync(@RequestBody PosService.SyncOrderParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        return posService.orderSync(param);
    }

    /**
     * 订单支付结果通知
     * @param param 通知参数
     * @return 结果
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Order/Inform")
    @ApiOperation(value = "订单支付结果通知", notes = "订单支付结果通知")
    public APIResponse<Void> orderInform(@RequestBody PosService.OrderInformParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        return posService.orderInform(param);
    }

    /**
     * 订单查询
     * @param param 查询参数
     * @return 订单信息
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Order/Records")
    @ApiOperation(value = "订单查询", notes = "查询POS订单记录")
    public APIResponse<PosService.OrderInfoResponseModel> orderRecords(@RequestBody PosService.OrderRecordsParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 商家校验
        if (StringUtils.isNotBlank(param.getDevShopID())) {
            APIResponse<PosService.OrderInfoResponseModel> valid = shopValidate(param.getDevShopID());
            if (valid.getCode() != 1) {
                return valid;
            }
        }

        return posService.orderRecords(param);
    }

    /**
     * 退款单创建
     * @param param 退款参数
     * @return 退款结果
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Refund/Add")
    @ApiOperation(value = "退款单创建", notes = "创建退款单")
    public APIResponse<PosService.RefundModel> refundAdd(@RequestBody PosService.RefundParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 商家校验
        if (StringUtils.isNotBlank(param.getDevShopID())) {
            APIResponse<PosService.RefundModel> valid = shopValidate(param.getDevShopID());
            if (valid.getCode() != 1) {
                return valid;
            }
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }
        param.setMallID(basicInfo.getMallID());

        return posService.refundAdd(param);
    }

    /**
     * 退款单退款结果通知
     * @param param 通知参数
     * @return 结果
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Refund/Inform")
    @ApiOperation(value = "退款单退款结果通知", notes = "退款单退款结果通知")
    public APIResponse<Void> refundInform(@RequestBody PosService.RefundResultParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        return posService.refundInform(param);
    }

    /**
     * 退款单查询
     * @param param 查询参数
     * @return 退款信息
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Refund/Records")
    @ApiOperation(value = "退款单查询", notes = "查询退款单记录")
    public APIResponse<PosService.RefundInfoResponseModel> refundRecords(@RequestBody PosService.RefundQueryParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 商家校验
        if (StringUtils.isNotBlank(param.getDevShopID())) {
            APIResponse<PosService.RefundInfoResponseModel> valid = shopValidate(param.getDevShopID());
            if (valid.getCode() != 1) {
                return valid;
            }
        }

        return posService.refundRecords(param);
    }

    /**
     * 订单取消
     * @param param 取消参数
     * @return 结果
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Order/Cancel")
    @ApiOperation(value = "订单取消", notes = "取消POS订单")
    public APIResponse<Void> orderCancel(@RequestBody PosService.OrderCancelParam param) {
        if (param == null) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        return posService.orderCancel(param);
    }

    /**
     * 参数校验
     * @param devShopID 开发者商家ID
     * @return 校验结果
     */
    private <T> APIResponse<T> shopValidate(String devShopID) {
        BasicInfo basicInfo = getBasicInfo();

        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        long mallID = basicInfo.getMallID();
        if (mallID <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isBlank(devShopID)) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        long shopId = shopService.getShopID(mallID, null, "", devShopID, basicInfo.getDevID());
        if (shopId <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常：未找到相关商家");
        }

        return ResponseBuilder.create(ClientCode.SUCCESS);
    }
}
