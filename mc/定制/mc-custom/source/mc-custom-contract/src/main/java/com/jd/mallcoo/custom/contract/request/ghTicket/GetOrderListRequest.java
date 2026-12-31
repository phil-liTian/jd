package com.jd.mallcoo.custom.contract.request.ghTicket;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetOrderListRequest extends BasePageRequest {
    /**
     * 是否当日票：0否1是
     */
    @ApiModelProperty(value = "是否当日票：0否1是")
    private int isCurrentDate;

    public int getIsCurrentDate() {
        return isCurrentDate;
    }

    public void setIsCurrentDate(int isCurrentDate) {
        this.isCurrentDate = isCurrentDate;
    }

    @ApiModelProperty(value = "用户id")
    private long userId;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }
}

