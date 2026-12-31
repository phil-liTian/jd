package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

/**
 * 撤销核销 Check 实体
 */
@ApiModel("撤销核销 Check 实体")
public class CouponInfo_CancelVerifiCheck extends CouponInfo_CancelVerifi {

    @ApiModelProperty(value = "卡券类型（CardVoucherType枚举）", required = false)
    private int Type;

    @ApiModelProperty(value = "卡券名称", required = false)
    private String Name;

    @ApiModelProperty(value = "手机号码", required = false)
    private String Mobile;

    @ApiModelProperty(value = "卡券副标题", required = false)
    private String Subtitle;

    @ApiModelProperty(value = "核销时间（如果已核销的话，则有核销时间）", required = false)
    private LocalDateTime OperatorTime;

    public int getType() {
        return Type;
    }

    public void setType(int Type) {
        this.Type = Type;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String Mobile) {
        this.Mobile = Mobile;
    }

    public String getSubtitle() {
        return Subtitle;
    }

    public void setSubtitle(String Subtitle) {
        this.Subtitle = Subtitle;
    }

    public LocalDateTime getOperatorTime() {
        return OperatorTime;
    }

    public void setOperatorTime(LocalDateTime OperatorTime) {
        this.OperatorTime = OperatorTime;
    }
}
