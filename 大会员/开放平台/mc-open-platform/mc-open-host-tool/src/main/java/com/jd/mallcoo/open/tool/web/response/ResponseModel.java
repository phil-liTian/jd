package com.jd.mallcoo.open.tool.web.response;

public class ResponseModel {
    private String requestHeader;
    private String responseBody;
    private String responseHeader;
    private int statusCodeInt;
    private String statusCodeDes;

    public String getRequestHeader() {
        return requestHeader;
    }

    public void setRequestHeader(String requestHeader) {
        this.requestHeader = requestHeader;
    }

    public String getResponseBody() {
        return responseBody;
    }

    public void setResponseBody(String responseBody) {
        this.responseBody = responseBody;
    }

    public String getResponseHeader() {
        return responseHeader;
    }

    public void setResponseHeader(String responseHeader) {
        this.responseHeader = responseHeader;
    }

    public int getStatusCodeInt() {
        return statusCodeInt;
    }

    public void setStatusCodeInt(int statusCodeInt) {
        this.statusCodeInt = statusCodeInt;
    }

    public String getStatusCodeDes() {
        return statusCodeDes;
    }

    public void setStatusCodeDes(String statusCodeDes) {
        this.statusCodeDes = statusCodeDes;
    }
}
