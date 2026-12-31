package com.jd.mallcoo.custom.contract.request.henglong;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

/**
 * 恒隆券核销入参，镜像 C# RedeemCouponPara。
 * appId / requestTime / signature 由 C# 侧内部补齐，Java 仅传 C# 实际读取的业务字段。
 *
 * @author liupeng
 */
public class RedeemCouponRequest extends BaseUserIdRequest {

    @ApiModelProperty(value = "手机号（不带国家代码）")
    private String mobileNumber;

    @ApiModelProperty(value = "待核销的优惠券编码")
    private String couponCode;

    @ApiModelProperty(value = "核销门店ID（核销商户ID）")
    private String tenantId;

    @ApiModelProperty(value = "核销金额（代金券/折扣券场景传入实际消费金额）")
    private BigDecimal redeemAmount;

    @ApiModelProperty(value = "消费订单号（用于关联消费记录）")
    private String transactionNo;

    public String getMobileNumber() {
        return mobileNumber;
    }

    public void setMobileNumber(String mobileNumber) {
        this.mobileNumber = mobileNumber;
    }

    public String getCouponCode() {
        return couponCode;
    }

    public void setCouponCode(String couponCode) {
        this.couponCode = couponCode;
    }

    public String getTenantId() {
        return tenantId;
    }

    public void setTenantId(String tenantId) {
        this.tenantId = tenantId;
    }

    public BigDecimal getRedeemAmount() {
        return redeemAmount;
    }

    public void setRedeemAmount(BigDecimal redeemAmount) {
        this.redeemAmount = redeemAmount;
    }

    public String getTransactionNo() {
        return transactionNo;
    }

    public void setTransactionNo(String transactionNo) {
        this.transactionNo = transactionNo;
    }
}
