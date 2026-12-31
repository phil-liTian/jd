package com.jd.mallcoo.custom.mp.contract.request.yubei;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;


public class WYDrawLotsUserRequest extends BasePageRequest {

    @ApiModelProperty(value = "手机号")
    private String mobile;
    @ApiModelProperty(value = "卡号")
    private String cardNo;
    @ApiModelProperty(value = "商品ID")
    private List<Long> idList;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public List<Long> getIdList() {
        return idList;
    }

    public void setIdList(List<Long> idList) {
        this.idList = idList;
    }
}
