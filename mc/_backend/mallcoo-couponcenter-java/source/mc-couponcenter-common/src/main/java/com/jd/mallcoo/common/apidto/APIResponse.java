package com.jd.mallcoo.common.apidto;


import com.jd.mallcoo.common.enums.CodeEnum;

/**
 * @author gelian
 * @date 2025/1/16
 */
public class APIResponse<TData> {
    public APIResponse() {
        Code = CodeEnum.SUCCESS.getCode();
    }

    public APIResponse(int code, String message) {
        Code = code;
        Message = message;
    }

    /**
     * 状态码
     */
    private int Code;

    /**
     * 泛型Data
     */
    private TData Data;

    /**
     * 状态描述
     */
    private String Message;

    public int getCode() {
        return this.Code;
    }

    public void setCode(int code) {
        this.Code = code;
    }

    public TData getData() {
        return this.Data;
    }

    public void setData(TData data) {
        this.Data = data;
    }

    public String getMessage() {
        return this.Message;
    }

    public void setMessage(String message) {
        this.Message = message;
    }
}
