package com.jd.mallcoo.open.api.web.controllers.returns;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.mallservice.contract.service.pojo.Loc;
import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.open.api.web.filters.OpenAuthCheck;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.oauth.OAuthServiceV2;
import com.jd.mallcoo.open.api.web.service.returns.ReturnService;
import com.jd.mallcoo.open.api.web.service.shop.ShopService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import lombok.Data;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 退货
 */
@Slf4j
@RestController
@RequestMapping("/Return/v1")
@Api(tags = "退货接口")
public class ReturnController extends BaseController {

    @Autowired
    @JsonProperty("ReturnService")
    private ReturnService returnService;

    @Autowired
    @JsonProperty("ShopService")
    private ShopService shopService;

    @Autowired
    @JsonProperty("OauthService")
    private OAuthServiceV2 oauthService;

    /**
     * 获取某用户某商户下的消费记录
     * @param param 查询参数
     * @return 消费记录
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Consume/Records/ByMobile")
    @ApiOperation(value = "通过手机号查询消费记录", notes = "获取某用户某商户下的消费记录")
    public APIResponse<ReturnService.ConsumeRecordResponseModel> consumeRecordsByMobile(
            @RequestBody ConsumeRecordsParam param) {
        if (StringUtils.isBlank(param.getMobile())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getMcShopID() == null && StringUtils.isBlank(param.getCrmShopID())
                && StringUtils.isBlank(param.getDevShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        long mallID = basicInfo.getMallID();
        long sid = shopService.getShopID(mallID, param.getMcShopID(), param.getCrmShopID(),
                param.getDevShopID(), basicInfo.getDevID());
        if (sid == 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 转换参数
        ReturnService.ConsumeRecordsParam serviceParam = new ReturnService.ConsumeRecordsParam();
        serviceParam.setMobile(param.getMobile());
        serviceParam.setTradeStartTime(formatDate(param.getTradeStartTime()));
        serviceParam.setTradeEndTime(formatDate(param.getTradeEndTime()));
        serviceParam.setAmount(param.getAmount() != null ? param.getAmount().intValue() : null);
        serviceParam.setPosID(param.getPosID());
        serviceParam.setTradeSerialNo(param.getTradeSerialNo());
        serviceParam.setPagingID(param.getPagingID());
        serviceParam.setPageSize(param.getPageSize());

        return returnService.getConsumeRecords(basicInfo, sid, serviceParam, 1);
    }

    /**
     * 获取某商户下的消费记录
     * @param param 查询参数
     * @return 消费记录
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Consume/Records/ByShop")
    @ApiOperation(value = "通过商户查询消费记录", notes = "获取某商户下的消费记录")
    public APIResponse<ReturnService.ConsumeRecordResponseModel> consumeRecordsByShop(
            @RequestBody ConsumeRecordsParam param) {
        if (param.getMcShopID() == null && StringUtils.isBlank(param.getCrmShopID())
                && StringUtils.isBlank(param.getDevShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        long mallID = basicInfo.getMallID();
        long sid = shopService.getShopID(mallID, param.getMcShopID(), param.getCrmShopID(),
                param.getDevShopID(), basicInfo.getDevID());
        if (sid == 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        // 转换参数
        ReturnService.ConsumeRecordsParam serviceParam = new ReturnService.ConsumeRecordsParam();
        serviceParam.setMobile(param.getMobile());
        serviceParam.setTradeStartTime(formatDate(param.getTradeStartTime()));
        serviceParam.setTradeEndTime(formatDate(param.getTradeEndTime()));
        serviceParam.setAmount(param.getAmount() != null ? param.getAmount().intValue() : null);
        serviceParam.setPosID(param.getPosID());
        serviceParam.setTradeSerialNo(param.getTradeSerialNo());
        serviceParam.setPagingID(param.getPagingID());
        serviceParam.setPageSize(param.getPageSize());

        return returnService.getConsumeRecords(basicInfo, sid, serviceParam, 2);
    }

    /**
     * 通过OpenUserID查询消费记录
     * @param param 查询参数
     * @return 消费记录
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Consume/Records/ByOpenUserID")
    @ApiOperation(value = "通过OpenUserID查询消费记录", notes = "通过OpenUserID查询消费记录")
    public APIResponse<ReturnService.ConsumeRecordsByOpenUserIDResponseModel> consumeRecordsByOpenUserID(
            @RequestBody ConsumeRecordsByOpenUserIDParam param) {
        if (StringUtils.isBlank(param.getOpenUserID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        // 查询用户是否存在
        var ou = oauthService.getOpenUserByOpenUserID(param.getOpenUserID()).join();
        if (ou == null) {
            return ResponseBuilder.create(ClientCode.USER_IS_NULL);
        }

        // 转换参数
        ReturnService.ConsumeRecordsByOpenUserIDParam serviceParam = new ReturnService.ConsumeRecordsByOpenUserIDParam();
        serviceParam.setStartTime(formatDate(param.getStartTime()));
        serviceParam.setEndTime(formatDate(param.getEndTime()));
        serviceParam.setPagingID((long) param.getPagingID());
        serviceParam.setPageSize(param.getPageSize());

        return returnService.getConsumeRecordsByOpenUserID(basicInfo, ou.getUserID(), serviceParam);
    }

    /**
     * 退货检查（查询消费数据是否参与消费积分或满赠）
     * @param param 检查参数
     * @return 检查结果
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Consume/Check")
    @ApiOperation(value = "退货检查", notes = "查询消费数据是否参与消费积分或满赠")
    public APIResponse<ReturnService.ConsumeOrderCheckModel> consumeCheck(
            @RequestBody ConsumeOrderCheckParam param) {
        if (param.getAmount() == null || param.getAmount() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getMcShopID() == null && StringUtils.isBlank(param.getCrmShopID())
                && StringUtils.isBlank(param.getDevShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        long mallID = basicInfo.getMallID();
        long sid = shopService.getShopID(mallID, param.getMcShopID(), param.getCrmShopID(),
                param.getDevShopID(), basicInfo.getDevID());
        if (sid == 0 && StringUtils.isBlank(param.getCrmShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常：未找到相关商家");
        }

        // 转换参数
        ReturnService.ConsumeOrderCheckParam serviceParam = new ReturnService.ConsumeOrderCheckParam();
        serviceParam.setCrmShopID(param.getCrmShopID());
        serviceParam.setAmount(param.getAmount().intValue());
        serviceParam.setTradeTime(formatDate(param.getTradeTime()));
        serviceParam.setPosID(param.getPosID());

        return returnService.consumeCheck(basicInfo, sid, serviceParam);
    }

    /**
     * 执行退货（1：成功 2：失败 3：需补差价，无法退积分  4：参与满赠，无法退积分）
     * @param param 执行参数
     * @return 执行结果
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Execute")
    @ApiOperation(value = "执行退货", notes = "执行退货（1：成功 2：失败 3：需补差价，无法退积分 4：参与满赠，无法退积分）")
    public APIResponse<ReturnService.ConsumeOrderExecuteModel> execute(
            @RequestBody ConsumeOrderExecuteParam param) {
        if (param.getAmount() != null && param.getAmount() < 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isBlank(param.getReturnTradeID()) || param.getReturnAmount() == null
                || param.getReturnAmount() < 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getMcShopID() == null && StringUtils.isBlank(param.getCrmShopID())
                && StringUtils.isBlank(param.getDevShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        long mallID = basicInfo.getMallID();
        long sid = shopService.getShopID(mallID, param.getMcShopID(), param.getCrmShopID(),
                param.getDevShopID(), basicInfo.getDevID());
        if (sid == 0 && StringUtils.isBlank(param.getCrmShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常：未找到相关商家");
        }

        // 转换参数
        ReturnService.ConsumeOrderExecuteParam serviceParam = convertToExecuteParam(param);

        return returnService.execute(basicInfo, sid, serviceParam);
    }

    /**
     * 退货退积分预计算接口
     * @param param 计算参数
     * @return 计算结果
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/PreCalculate")
    @ApiOperation(value = "退货退积分预计算", notes = "退货退积分预计算接口")
    public APIResponse<ReturnService.ConsumeOrderExecuteModel> preCalculate(
            @RequestBody ConsumeOrderExecuteParam param) {
        if (param.getAmount() != null && param.getAmount() < 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (StringUtils.isBlank(param.getReturnTradeID()) || param.getReturnAmount() == null
                || param.getReturnAmount() < 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getMcShopID() == null && StringUtils.isBlank(param.getCrmShopID())
                && StringUtils.isBlank(param.getDevShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        long mallID = basicInfo.getMallID();
        long sid = shopService.getShopID(mallID, param.getMcShopID(), param.getCrmShopID(),
                param.getDevShopID(), basicInfo.getDevID());
        if (sid == 0 && StringUtils.isBlank(param.getCrmShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常：未找到相关商家");
        }

        // 转换参数
        ReturnService.ConsumeOrderExecuteParam serviceParam = convertToExecuteParam(param);

        return returnService.preCalculate(basicInfo, sid, serviceParam);
    }

    /**
     * 查询消费是否参与IMS满赠
     * @param param 查询参数
     * @return 查询结果
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Consume/CheckIMS")
    @ApiOperation(value = "查询消费是否参与IMS满赠", notes = "查询消费是否参与IMS满赠")
    public APIResponse<ReturnService.ConsumeCheckIMSResponseModel> consumeCheckIMS(
            @RequestBody ConsumeCheckIMSParam param) {
        if (param.getAmount() == null || param.getAmount() <= 0) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        if (param.getMcShopID() == null && StringUtils.isBlank(param.getCrmShopID())
                && StringUtils.isBlank(param.getDevShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
        }

        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.BASIC_INFO_IS_NULL);
        }

        long mallID = basicInfo.getMallID();
        long sid = shopService.getShopID(mallID, param.getMcShopID(), param.getCrmShopID(),
                param.getDevShopID(), basicInfo.getDevID());
        if (sid == 0 && StringUtils.isBlank(param.getCrmShopID())) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常：未找到相关商家");
        }

        // 转换参数
        ReturnService.ConsumeCheckIMSParam serviceParam = new ReturnService.ConsumeCheckIMSParam();
        serviceParam.setCrmShopID(param.getCrmShopID());
        serviceParam.setAmount(param.getAmount().intValue());
        serviceParam.setTradeTime(formatDate(param.getTradeTime()));
        serviceParam.setPosID(param.getPosID());

        return returnService.consumeCheckIMS(basicInfo, sid, serviceParam);
    }

    // 以下接口暂时不做

    /**
     * 退消费积分
     * @return 结果
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Score/Execute")
    @ApiOperation(value = "退消费积分", notes = "退消费积分（暂时不做）")
    public APIResponse<Void> scoreExecute() {
        return null;
    }

    /**
     * 退消费积分-查询订单记录详情,积分及退货记录
     * @return 结果
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Score/Order/Detail")
    @ApiOperation(value = "查询订单记录详情", notes = "退消费积分-查询订单记录详情,积分及退货记录（暂时不做）")
    public APIResponse<Object> scoreOrderDetail() {
        return null;
    }

    /**
     * 退消费积分-补消费积分差价流程
     * @return 结果
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Score/Execute/DifferentPrice")
    @ApiOperation(value = "补消费积分差价", notes = "退消费积分-补消费积分差价流程（暂时不做）")
    public APIResponse<Void> scoreExecuteDifferentPrice() {
        return null;
    }

    /**
     * 退消费积分-取消退消费积分
     * @return 结果
     */
    @OpenAuthCheck(clientName = "OpenApi")
    @PostMapping("/Score/Cancel")
    @ApiOperation(value = "取消退消费积分", notes = "退消费积分-取消退消费积分（暂时不做）")
    public APIResponse<Void> scoreCancel() {
        return null;
    }

    // ========== 辅助方法 ==========

    private ReturnService.ConsumeOrderExecuteParam convertToExecuteParam(ConsumeOrderExecuteParam param) {
        ReturnService.ConsumeOrderExecuteParam serviceParam = new ReturnService.ConsumeOrderExecuteParam();
        serviceParam.setCrmShopID(param.getCrmShopID());
        serviceParam.setAmount(param.getAmount() != null ? param.getAmount().intValue() : null);
        serviceParam.setTradeTime(formatDate(param.getTradeTime()));
        serviceParam.setPosID(param.getPosID());
        serviceParam.setTradeSerialNo(param.getTradeSerialNo());
        serviceParam.setReturnTradeID(param.getReturnTradeID());
        serviceParam.setReturnAmount(param.getReturnAmount() != null ? param.getReturnAmount().intValue() : null);
        serviceParam.setIsCheckFullGift(param.getIsCheckFullGift());
        return serviceParam;
    }

    private String formatDate(LocalDateTime date) {
        if (date == null) {
            return null;
        }
        java.time.format.DateTimeFormatter formatter = java.time.format.DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        return date.format(formatter);
    }

    // ========== 请求参数类 ==========

    /**
     * 消费记录查询参数
     */
    @Data
    public static class ConsumeRecordsParam {
        /** 手机号 */
        @JsonProperty("Mobile")
        private String mobile;
        /** 猫酷商户ID */
        @JsonProperty("McShopID")
        private Long mcShopID;
        /** CRM商户ID */
        @JsonProperty("CrmShopID")
        private String crmShopID;
        /** 开发者商户ID */
        @JsonProperty("DevShopID")
        private String devShopID;
        /** 交易开始时间 */
        @JsonProperty("TradeStartTime")
        @JsonFormat(shape = JsonFormat.Shape.STRING, pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime tradeStartTime;
        /** 交易结束时间 */
        @JsonProperty("TradeEndTime")
        @JsonFormat(shape = JsonFormat.Shape.STRING, pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime tradeEndTime;
        /** 消费金额 */
        @JsonProperty("Amount")
        private Double amount;
        /** POS机编号 */
        @JsonProperty("PosID")
        private String posID;
        /** 交易流水号 */
        @JsonProperty("TradeSerialNo")
        private String tradeSerialNo;
        /** 分页ID */
        @JsonProperty("PagingID")
        private Long pagingID = 0L;
        /** 页大小 */
        @JsonProperty("PageSize")
        private Integer pageSize = 10;
    }

    /**
     * 通过OpenUserID查询消费记录参数
     */
    @Data
    public static class ConsumeRecordsByOpenUserIDParam {
        /** 用户OpenUserID */
        @JsonProperty("OpenUserID")
        private String openUserID;
        /** 开始时间 */
        @JsonProperty("StartTime")
        @JsonFormat(shape = JsonFormat.Shape.STRING, pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime startTime;
        /** 结束时间 */
        @JsonProperty("EndTime")
        @JsonFormat(shape = JsonFormat.Shape.STRING, pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime endTime;
        /** 分页ID */
        @JsonProperty("PagingID")
        private int pagingID;
        /** 页大小 */
        @JsonProperty("PageSize")
        private int pageSize = 10;
    }

    /**
     * 消费订单检查参数
     */
    @Data
    public static class ConsumeOrderCheckParam {
        /** 消费金额 */
        @JsonProperty("Amount")
        private Double amount;
        /** 交易时间 */
        @JsonProperty("TradeTime")
        @JsonFormat(shape = JsonFormat.Shape.STRING, pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime tradeTime;
        /** 猫酷商户ID */
        @JsonProperty("McShopID")
        private Long mcShopID;
        /** CRM商户ID */
        @JsonProperty("CrmShopID")
        private String crmShopID;
        /** 开发者商户ID */
        @JsonProperty("DevShopID")
        private String devShopID;
        /** POS机编号 */
        @JsonProperty("PosID")
        private String posID;
    }

    /**
     * 消费订单执行参数
     */
    @Data
    public static class ConsumeOrderExecuteParam {
        /** 消费金额 */
        @JsonProperty("Amount")
        private Double amount;
        /** 交易时间 */
        @JsonProperty("TradeTime")
        @JsonFormat(shape = JsonFormat.Shape.STRING, pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime tradeTime;
        /** 猫酷商户ID */
        @JsonProperty("McShopID")
        private Long mcShopID;
        /** CRM商户ID */
        @JsonProperty("CrmShopID")
        private String crmShopID;
        /** 开发者商户ID */
        @JsonProperty("DevShopID")
        private String devShopID;
        /** 交易流水号 */
        @JsonProperty("TradeSerialNo")
        private String tradeSerialNo;
        /** POS机编号 */
        @JsonProperty("PosID")
        private String posID;
        /** 外部退货单号 */
        @JsonProperty("ReturnTradeID")
        private String returnTradeID;
        /** 退货金额 */
        @JsonProperty("ReturnAmount")
        private Double returnAmount;
        /** 是否检查满赠 */
        @JsonProperty("IsCheckFullGift")
        private Boolean isCheckFullGift;
        /** 支付明细 */
        @JsonProperty("ConsumePayList")
        private List<ConsumePay> consumePayList;
    }

    /**
     * 支付明细
     */
    @Data
    public static class ConsumePay {
        /** 支付方式 */
        @JsonProperty("PayType")
        private String payType;
        /** 支付金额 */
        @JsonProperty("PayAmount")
        private Double payAmount;
    }

    /**
     * IMS满赠检查参数
     */
    @Data
    public static class ConsumeCheckIMSParam {
        /** 交易时间 */
        @JsonProperty("TradeTime")
        @JsonFormat(shape = JsonFormat.Shape.STRING, pattern = "yyyy-MM-dd HH:mm:ss")
        private LocalDateTime tradeTime;
        /** 消费金额 */
        @JsonProperty("Amount")
        private Double amount;
        /** 猫酷商户ID */
        @JsonProperty("McShopID")
        private Long mcShopID;
        /** CRM商户ID */
        @JsonProperty("CrmShopID")
        private String crmShopID;
        /** 开发者商户ID */
        @JsonProperty("DevShopID")
        private String devShopID;
        /** POS机编号 */
        @JsonProperty("PosID")
        private String posID;
    }
}
