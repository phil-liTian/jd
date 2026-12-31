package com.jd.mallcoo.sms.center.service.core.client.thirdapi.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-02-23
 */
public class ApiResult {
    @JsonProperty("m")
    private Integer code;

    //
    // 摘要:
    //     返回数据
    @JsonProperty("d")
    private String data;

    @JsonProperty("_e")
    private String message;
    private Object extension;

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getData() {
        return data;
    }

    public void setData(String data) {
        this.data = data;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public Object getExtension() {
        return extension;
    }

    public void setExtension(Object extension) {
        this.extension = extension;
    }
}
