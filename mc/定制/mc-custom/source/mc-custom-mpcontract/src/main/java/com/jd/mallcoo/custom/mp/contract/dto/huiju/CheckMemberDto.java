package com.jd.mallcoo.custom.mp.contract.dto.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-04-20
 */
@ApiModel("验证会员")
public class CheckMemberDto {
    /**
     * 手机号
     */
    @ApiModelProperty(value = "联系人手机号",name = "Mobile")
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 用户ID
     */
    @ApiModelProperty(value = "联系人手机号",name = "UserID")
    @JsonProperty("UserID")
    private long userID;

    /**
     * 会员卡号
     */
    @ApiModelProperty(value = "会员卡号",name = "CardNo")
    @JsonProperty("CardNo")
    private String cardNo;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }
}
