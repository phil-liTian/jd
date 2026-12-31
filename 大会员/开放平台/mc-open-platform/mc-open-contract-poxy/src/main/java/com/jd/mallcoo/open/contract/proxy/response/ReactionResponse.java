package com.jd.mallcoo.open.contract.proxy.response;

/**
 * 回调/通知返回数据
 *
 * @author zhangzhiheng19
 */
public class ReactionResponse {

    private int code;

    private String message;

    public ReactionResponse(int code, String message) {
        this.code = code;
        this.message = message;
    }

    public ReactionResponse() {
    }

    public int getCode() {
        return this.code;
    }

    public void setCode(int code) {
        this.code = code;
    }

    public String getMessage() {
        return this.message;
    }

    public void setMessage(String message) {
        this.message = message;
    }
}
