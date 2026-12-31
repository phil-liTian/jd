package com.jd.mallcoo.custom.contract.response.xingheCZK;

public class XingHeBaseRes {

    /**
     * 应答码，两位字符
     */
    private String code;


    /**
     * 应答信息，应答码的文字信息描述
     */
    private String msg;

    /**
     * 是否成功
     */
    private boolean success;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }

    public boolean isSuccess() {
        return success;
    }

    public void setSuccess(boolean success) {
        this.success = success;
    }
}
