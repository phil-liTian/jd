package com.jd.mallcoo.custom.mp.contract.request.dlsdgc;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author liuxiaoqing45
 * @date 2022-03-10
 */
public class UsableBonusRequest extends BaseMallIDRequest {
    /**ID*/
    @ApiModelProperty(value = "活动ID")
    @NotNull(message = "ID不能为空！")
    @JsonProperty("ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    @ApiModelProperty(value = "手机号")
//    @NotNull(message = "手机号不能为空！")
    @JsonProperty("Mobile")
    private String mobile;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    @ApiModelProperty(value = "会员卡号")
//    @NotNull(message = "手机号不能为空！")
    @JsonProperty("CardNO")
    private String cardNO;

    public String getCardNO() {
        return cardNO;
    }

    public void setCardNO(String cardNO) {
        this.cardNO = cardNO;
    }
}
