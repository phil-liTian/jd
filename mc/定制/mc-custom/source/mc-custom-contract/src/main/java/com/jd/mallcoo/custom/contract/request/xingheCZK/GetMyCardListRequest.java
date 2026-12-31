package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetMyCardListRequest extends BasePageRequest {

    @ApiModelProperty(value = "用户id")
    private long userId;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }


    @ApiModelProperty(value = "卡状态：1-可使用 , 2-转赠中 , 3-已使用 、 失效卡、 转增成功")
    private Integer cardStatus;

    public Integer getCardStatus() {
        return cardStatus;
    }

    public void setCardStatus(Integer cardStatus) {
        this.cardStatus = cardStatus;
    }
}
