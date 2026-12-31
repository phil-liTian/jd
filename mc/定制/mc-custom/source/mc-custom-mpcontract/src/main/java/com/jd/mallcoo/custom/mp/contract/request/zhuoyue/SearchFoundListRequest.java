package com.jd.mallcoo.custom.mp.contract.request.zhuoyue;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-02-13
 */
public class SearchFoundListRequest extends BasePageRequest {
    /**
     * 显示内容
     */
    @JsonProperty(value = "Content")
    private String content;

    /**
     * 备注
     */
    @JsonProperty(value = "Remarks")
    private String remarks;

    /**
     * 状态
     */
    @JsonProperty(value = "Status")
    private Integer status;

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
