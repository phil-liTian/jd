package com.jd.mallcoo.open.contract.mpapi;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotEmpty;
import javax.validation.constraints.NotNull;

public class AddPutInInfoApp {

    /**
     * 券规则ID
     */
    @NotNull(message = "券规则ID不能为空")
    @ApiModelProperty(value = "券规则ID")
    private Long cvrId;

    /**
     * 券名称
     */
    @ApiModelProperty(value = "券名称")
    private String couponName;

    /**
     * 券规则编号
     */
    @NotEmpty(message = "券规则编号不能为空")
    @ApiModelProperty(value = "券规则编号")
    private String couponRuleNo;

    /**
     * 卡券类型
     */
    @ApiModelProperty(value = "卡券类型")
    private Integer couponType;

    public Long getCvrId() {
        return cvrId;
    }

    public void setCvrId(Long cvrId) {
        this.cvrId = cvrId;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getCouponRuleNo() {
        return couponRuleNo;
    }

    public void setCouponRuleNo(String couponRuleNo) {
        this.couponRuleNo = couponRuleNo;
    }

    public Integer getCouponType() {
        return couponType;
    }

    public void setCouponType(Integer couponType) {
        this.couponType = couponType;
    }
}
