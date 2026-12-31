package com.jd.mallcoo.custom.mp.contract.request.zhuoyue;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-02-13
 */
public class UpdateSearchFoundRequest extends BaseIdRequest {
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
     * 权重
     */
    @JsonProperty(value = "Rank")
    private long rank;

    /**
     * 状态
     */
    @JsonProperty(value = "Status")
    private String status;
    /**
     * 系统组件ID
     */
    @JsonProperty(value = "SystemId")
    private String systemId;
    /**
     * 系统功能展示内容
     */
    @JsonProperty(value = "SystemDesc")
    private String systemDesc;
    /**
     * 跳转地址
     */
    @JsonProperty(value = "Url")
    private String url;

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

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public String getSystemId() {
        return systemId;
    }

    public void setSystemId(String systemId) {
        this.systemId = systemId;
    }

    public String getSystemDesc() {
        return systemDesc;
    }

    public void setSystemDesc(String systemDesc) {
        this.systemDesc = systemDesc;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }
}
