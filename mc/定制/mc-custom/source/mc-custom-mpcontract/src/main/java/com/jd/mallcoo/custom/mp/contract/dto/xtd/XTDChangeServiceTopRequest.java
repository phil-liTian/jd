package com.jd.mallcoo.custom.mp.contract.dto.xtd;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 切换主服务置顶状态请求
 */
public class XTDChangeServiceTopRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "服务ID", required = true)
    private long id;

    @ApiModelProperty(value = "是否置顶：true=置顶，false=取消置顶", required = true)
    private Boolean top;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public Boolean getTop() {
        return top;
    }

    public void setTop(Boolean top) {
        this.top = top;
    }
}