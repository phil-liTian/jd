package com.jd.mallcoo.custom.contract.request.taikoo;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 开台请求
 */
public class OpenDeskRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "桌面id", required = true)
    private Long deskId;

    @ApiModelProperty(value = "订单备注")
    private String mark;

    public Long getDeskId() {
        return deskId;
    }

    public void setDeskId(Long deskId) {
        this.deskId = deskId;
    }

    public String getMark() {
        return mark;
    }

    public void setMark(String mark) {
        this.mark = mark;
    }
}