package com.jd.paas.custom.mp.contract.response.dto.point;


import com.fasterxml.jackson.annotation.JsonProperty;

public class ScrollMessageConfigDto {

    /**
     * 是否展示
     */
    @JsonProperty(value = "HasShow")
    private boolean hasShow;
    /**
     * 消息内容
     */
    @JsonProperty(value = "Message")
    private  String message;

    /**
     * url
     */
    @JsonProperty(value = "Url")
    private String url;
    /**
     * 选择链接组件的ID
     */
    @JsonProperty(value = "SystemId")
    private String systemId;

    public boolean isHasShow() {
        return hasShow;
    }

    public void setHasShow(boolean hasShow) {
        this.hasShow = hasShow;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getSystemId() {
        return systemId;
    }

    public void setSystemId(String systemId) {
        this.systemId = systemId;
    }
}
