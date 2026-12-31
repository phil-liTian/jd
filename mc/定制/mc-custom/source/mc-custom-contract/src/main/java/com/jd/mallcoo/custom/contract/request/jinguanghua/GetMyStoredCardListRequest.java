package com.jd.mallcoo.custom.contract.request.jinguanghua;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.PageModel;
import com.jd.mallcoo.custom.contract.dto.hj.HuiJuPageDto;
import io.swagger.annotations.ApiModelProperty;

public class GetMyStoredCardListRequest extends BasePageRequest {

    @ApiModelProperty(value = "用户id",name = "userId")
    private long userId;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }


    /**
     * 储值卡状态：
     * 0-全部，
     * 1-可用，
     * 2-不可用
     */
    @ApiModelProperty(value = "储值卡状态：0-全部，1-可用，2-不可用",name = "storeCardStatus")
    private Integer storeCardStatus;

    public Integer getStoreCardStatus() {
        return storeCardStatus;
    }

    public void setStoreCardStatus(Integer storeCardStatus) {
        this.storeCardStatus = storeCardStatus;
    }
}
