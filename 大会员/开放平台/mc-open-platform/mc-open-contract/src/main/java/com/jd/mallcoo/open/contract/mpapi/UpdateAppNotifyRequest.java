package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * @author zhangzhiheng19
 */
public class UpdateAppNotifyRequest {

    /**
     * 主键id
     */
    @NotNull(message = "通知业务id不能为空")
    @Min(value = 1, message = "通知业务id格式格式不正确")
    private Long id;

    /**
     * 回调通知url
     */
    @NotBlank(message = "URL不能为空")
    private String notifyUrl;

    public Long getId() {
        return this.id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getNotifyUrl() {
        return this.notifyUrl;
    }

    public void setNotifyUrl(String notifyUrl) {
        this.notifyUrl = notifyUrl;
    }
}
