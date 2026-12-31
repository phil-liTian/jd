package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * @author zhangzhiheng19
 */
public class AddAppNotifyRequest {

    /**
     * 应用id
     */
    @NotBlank(message = "应用id不能为空")
    private String appId;

    /**
     * 通知业务id
     */
    @NotNull(message = "通知业务id不能为空")
    @Min(value = 1, message = "通知业务id格式格式不正确")
    private Long notifyId;

    /**
     * 回调通知url
     */
    @NotBlank(message = "URL不能为空")
    private String notifyUrl;

    public String getAppId() {
        return this.appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public Long getNotifyId() {
        return this.notifyId;
    }

    public void setNotifyId(Long notifyId) {
        this.notifyId = notifyId;
    }

    public String getNotifyUrl() {
        return this.notifyUrl;
    }

    public void setNotifyUrl(String notifyUrl) {
        this.notifyUrl = notifyUrl;
    }
}
