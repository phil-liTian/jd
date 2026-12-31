package com.jd.mallcoo.open.tool.web.response;

public class ResponseWrapper {
    private boolean success;
    private ResponseModel data;
    private String mess;

    public ResponseWrapper() {
    }

    public ResponseWrapper(boolean success, ResponseModel data, String mess) {
        this.success = success;
        this.data = data;
        this.mess = mess;
    }

    public boolean isSuccess() {
        return success;
    }

    public void setSuccess(boolean success) {
        this.success = success;
    }

    public ResponseModel getData() {
        return data;
    }

    public void setData(ResponseModel data) {
        this.data = data;
    }

    public String getMess() {
        return mess;
    }

    public void setMess(String mess) {
        this.mess = mess;
    }
}
