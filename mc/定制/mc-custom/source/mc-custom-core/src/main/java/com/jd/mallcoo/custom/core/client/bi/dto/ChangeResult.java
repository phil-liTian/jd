package com.jd.mallcoo.custom.core.client.bi.dto;

import java.util.List;

public class ChangeResult {
    private Integer code;
    private String message;
    private Object data;

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public Object getData() {
        return data;
    }

    public void setData(Object data) {
        this.data = data;
    }

    public Boolean success() {
        return 1 == code && "ok".equals(message);
    }
}
