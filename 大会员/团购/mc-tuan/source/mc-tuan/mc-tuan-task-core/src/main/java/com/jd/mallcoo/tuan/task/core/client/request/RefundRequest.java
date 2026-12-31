package com.jd.mallcoo.tuan.task.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import org.apache.commons.lang3.StringUtils;

import java.math.BigDecimal;
import java.math.RoundingMode;

/**
 * 退款请求参数
 */
public class RefundRequest {

    @Schema(description = "退款单号")
    @JsonProperty("RefundNo")
    private String refundNo;

    @Schema(description = "支付单号")
    @JsonProperty("OrderNo")
    private String orderNo;

    @Schema(description = "退款金额")
    @JsonProperty("Amount")
    private BigDecimal amount;

    @Schema(description = "操作员用户ID")
    @JsonProperty("OperatorUserId")
    private long operatorUserId;

    @Schema(description = "操作员名字")
    @JsonProperty("OperatorName")
    private String operatorName;

    @Schema(description = "退款原因")
    @JsonProperty("RefundDes")
    private String refundDes;

    @Schema(description = "发起退款的应用ID")
    @JsonProperty("AppId")
    private int appId;

    public String getSearchKey() {
        return orderNo;
    }

    /**
     * 验证请求参数
     */
    public static boolean validate(RefundRequest request, StringBuilder errMsg) {
        errMsg.setLength(0);
        if (request == null) {
            errMsg.append("对象不能为空");
            return false;
        }

        if (StringUtils.isEmpty(request.getRefundNo())) {
            errMsg.append("必须传入退款单号");
        }

        if (StringUtils.isEmpty(request.getOrderNo())) {
            errMsg.append("必须传入支付单号;");
        }

        if (request.getAmount().setScale(2, RoundingMode.HALF_UP).compareTo(new BigDecimal("0.01")) < 0) {
            errMsg.append("退款金额必须大于0;");
        }

        return errMsg.length() == 0;
    }

    public String getRefundNo() {
        return refundNo;
    }

    public void setRefundNo(String refundNo) {
        this.refundNo = refundNo;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public long getOperatorUserId() {
        return operatorUserId;
    }

    public void setOperatorUserId(long operatorUserId) {
        this.operatorUserId = operatorUserId;
    }

    public String getOperatorName() {
        return operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
    }

    public String getRefundDes() {
        return refundDes;
    }

    public void setRefundDes(String refundDes) {
        this.refundDes = refundDes;
    }

    public int getAppId() {
        return appId;
    }

    public void setAppId(int appId) {
        this.appId = appId;
    }
}
