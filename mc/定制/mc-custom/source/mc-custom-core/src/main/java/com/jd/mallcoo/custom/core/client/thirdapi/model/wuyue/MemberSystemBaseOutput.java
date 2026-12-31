package com.jd.mallcoo.custom.core.client.thirdapi.model.wuyue;

/**
 * @author : penghaiqing3
 * @date : 2023/1/11 14:53
 * @desc : 文件描述
 */
public class MemberSystemBaseOutput<T> {
    private Boolean success;

    private int code;

    private String msg;

    private T data;

    public Boolean getSuccess() {
        return success;
    }

    public void setSuccess(Boolean success) {
        this.success = success;
    }

    public int getCode() {
        return code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }

    public T getData() {
        return data;
    }

    public void setData(T data) {
        this.data = data;
    }
}
