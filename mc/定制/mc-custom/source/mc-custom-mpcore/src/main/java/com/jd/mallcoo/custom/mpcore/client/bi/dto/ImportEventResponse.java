package com.jd.mallcoo.custom.mpcore.client.bi.dto;

public class ImportEventResponse {
    private Integer Code;
    private String Message;
    private String TraceID;

    public Boolean success(){
        return  Code==1;
    }

    public Integer getCode() {
        return Code;
    }

    public void setCode(Integer code) {
        Code = code;
    }

    public String getMessage() {
        return Message;
    }

    public void setMessage(String message) {
        Message = message;
    }

    public String getTraceID() {
        return TraceID;
    }

    public void setTraceID(String traceID) {
        TraceID = traceID;
    }
}
