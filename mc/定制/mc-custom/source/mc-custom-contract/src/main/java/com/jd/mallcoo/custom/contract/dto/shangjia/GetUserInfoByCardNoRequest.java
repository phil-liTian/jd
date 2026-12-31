package com.jd.mallcoo.custom.contract.dto.shangjia;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;
import org.apache.commons.lang3.StringUtils;

public class GetUserInfoByCardNoRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "猫酷会员卡号",name = "CardNo")
    @JsonProperty("CardNo")
    private String cardNo;

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    @Override
    public String validate() {
        if (!StringUtils.isNotEmpty(cardNo)) {
            return "会员卡号不能为空";
        }
        return null;
    }
}
