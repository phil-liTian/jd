package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotEmpty;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-08
 */
public class MemberInsertWithCardNoRequest extends MemberInsertRequest {
    /**
     * 卡号
     */
    @NotBlank
    @Length(max = 20)
    @ApiModelProperty(value = "卡号，不超过20个字符")
    private String cardNo;

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }
}
