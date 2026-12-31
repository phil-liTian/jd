package com.jd.mallcoo.autoupdate.domain;

/**
 * 通用返回是否成功，以及成功或失败信息。方法需保证返回的BooleanResult不为NULL值
 * @author liangjuntang
 */
public class BooleanResult<T> {
    /**
     * 是否成功
     */
    private Boolean success;
    /**
     * 信息
     */
    private String message;
    /**
     * 扩展数据
     */
    private T data;

    public BooleanResult(Boolean success) {
        this.success = success;
    }

    public BooleanResult(Boolean success, String message) {
        this.success = success;
        this.message = message;
    }

    public Boolean getSuccess() {
        return success;
    }

    public void setSuccess(Boolean success) {
        this.success = success;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public T getData() {
        return data;
    }

    public void setData(T data) {
        this.data = data;
    }
}
