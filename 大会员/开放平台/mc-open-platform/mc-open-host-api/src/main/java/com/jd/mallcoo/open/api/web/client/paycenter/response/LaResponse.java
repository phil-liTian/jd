package com.jd.mallcoo.open.api.web.client.paycenter.response;

import lombok.Data;

/**
 * 拉卡拉响应基类
 */
@Data
public class LaResponse {
    private int code;
    private String message;

    public LaResponse() {
        this.code = 1;
        this.message = "ok";
    }

    public LaResponse(int code, String message) {
        this.code = code;
        this.message = message;
    }

    public boolean isSuccess() {
        return code == 1;
    }

    public static LaResponse error(int code, String msg) {
        return new LaResponse(code, msg);
    }
}