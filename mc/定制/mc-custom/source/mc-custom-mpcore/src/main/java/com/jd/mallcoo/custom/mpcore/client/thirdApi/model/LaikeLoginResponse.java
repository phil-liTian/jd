package com.jd.mallcoo.custom.mpcore.client.thirdApi.model;

/**
 * @author : penghaiqing3
 * @date : 2024/4/7 15:12
 * @desc : 文件描述
 */
public class LaikeLoginResponse {
    private int code;
    private String message;
    private LaikeLoginModel data;
    private String error;
    public int getCode() {
        return code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public LaikeLoginModel getData() {
        return data;
    }

    public void setData(LaikeLoginModel data) {
        this.data = data;
    }

    public String getError() {
        return error;
    }

    public void setError(String error) {
        this.error = error;
    }
}
