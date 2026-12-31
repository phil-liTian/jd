package com.jd.mallcoo.custom.contract.request.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class HJModifyEnergyRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "会员手机号",name = "Mobile")
    @JsonProperty("Mobile")
    private String mobile;

    @ApiModelProperty(value = "第三方扣减类型",name = "Action")
    @JsonProperty("Action")
    private Integer action;

    @ApiModelProperty(value = "能量值",name = "Energy")
    @JsonProperty("Energy")
    private Long energy;

    @ApiModelProperty(value = "第三方扣减描述",name = "Description")
    @JsonProperty("Description")
    private String description;


    @ApiModelProperty(value = "第三方扣减备注",name = "Remark")
    @JsonProperty("Remark")
    private String remark;

    @ApiModelProperty(value = "第三方唯一单号",name = "OrderNo")
    @JsonProperty("OrderNo")
    private String orderNo;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getAction() {
        return action;
    }

    public void setAction(Integer action) {
        this.action = action;
    }

    public Long getEnergy() {
        return energy;
    }

    public void setEnergy(Long energy) {
        this.energy = energy;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
