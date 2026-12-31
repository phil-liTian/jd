package com.jd.mallcoo.open.tool.web.response;

public class SignatureResponse {
    private boolean success;
    private String sign;
    private String mess;

    public SignatureResponse() {
    }

    public SignatureResponse(boolean success, String sign, String mess) {
        this.success = success;
        this.sign = sign;
        this.mess = mess;
    }

    public boolean isSuccess() {
        return success;
    }

    public void setSuccess(boolean success) {
        this.success = success;
    }

    public String getSign() {
        return sign;
    }

    public void setSign(String sign) {
        this.sign = sign;
    }

    public String getMess() {
        return mess;
    }

    public void setMess(String mess) {
        this.mess = mess;
    }
}
