package com.jd.mallcoo.service.contract.dto.v2.openapi.entity;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * 批量核销卡券返回券明细Model
 */
@ApiModel("批量核销卡券返回券明细Model")
public class BatchUseCoupon_Out {

    @ApiModelProperty(value = "券模板编号", required = false)
    private String CouponRuleNo;

    @ApiModelProperty(value = "券码", required = false)
    private String VCode;

    @ApiModelProperty(value = "核销时间", required = false)
    private LocalDateTime OperatorTime;

    @ApiModelProperty(value = "核销结果代码", required = false)
    private int Code; // APIClientCode 枚举类型转换为 int

    @ApiModelProperty(value = "核销结果描述", required = false)
    private String CodeMsg;

    public String getCouponRuleNo() {
        return CouponRuleNo;
    }

    public void setCouponRuleNo(String couponRuleNo) {
        CouponRuleNo = couponRuleNo;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }

    public LocalDateTime getOperatorTime() {
        return OperatorTime;
    }

    public void setOperatorTime(LocalDateTime operatorTime) {
        OperatorTime = operatorTime;
    }

    public int getCode() {
        return Code;
    }

    public void setCode(int code) {
        Code = code;
    }

    public String getCodeMsg() {
        return CodeMsg;
    }

    public void setCodeMsg(String codeMsg) {
        CodeMsg = codeMsg;
    }
}
