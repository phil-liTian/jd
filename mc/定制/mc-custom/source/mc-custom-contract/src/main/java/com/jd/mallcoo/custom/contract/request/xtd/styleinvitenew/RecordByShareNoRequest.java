package com.jd.mallcoo.custom.contract.request.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class RecordByShareNoRequest extends BaseMallIDRequest {
    /**
     * 分享编号
     */
    @ApiModelProperty(value = "分享编号",name = "ShareNo")
    @JsonProperty("ShareNo")
     private String shareNo;

    public String getShareNo() {
        return shareNo;
    }

    public void setShareNo(String shareNo) {
        this.shareNo = shareNo;
    }
}
