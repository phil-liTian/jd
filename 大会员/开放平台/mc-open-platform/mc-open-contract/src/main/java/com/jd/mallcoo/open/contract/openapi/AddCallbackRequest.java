package com.jd.mallcoo.open.contract.openapi;

import javax.validation.constraints.NotBlank;

/**
 * @author zhangzhiheng19
 */
public class AddCallbackRequest {

    /**
     * 唯一id
     */
    @NotBlank(message = "不能为空")
    private String uniqueId;

    /**
     * JSON格式的业务回调数据
     */
    @NotBlank(message = "不能为空")
    private String bizData;

    /**
     * 回调url，如果业务系统自己配置了回调url，则可以上送
     */
    private String url;

    public String getUniqueId() {
        return this.uniqueId;
    }

    public void setUniqueId(String uniqueId) {
        this.uniqueId = uniqueId;
    }

    public String getBizData() {
        return this.bizData;
    }

    public void setBizData(String bizData) {
        this.bizData = bizData;
    }

    public String getUrl() {
        return this.url;
    }

    public void setUrl(String url) {
        this.url = url;
    }
}
