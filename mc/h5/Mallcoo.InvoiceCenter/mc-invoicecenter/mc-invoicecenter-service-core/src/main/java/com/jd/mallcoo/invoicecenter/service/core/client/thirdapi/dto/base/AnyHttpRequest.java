package com.jd.mallcoo.invoicecenter.service.core.client.thirdapi.dto.base;

import java.util.List;

public class AnyHttpRequest {
    private String Method;
    private List<String> RequestObjs;
    private long MallID;

    public AnyHttpRequest(){}

    public  AnyHttpRequest(Long mid,String method,List<String> objs){
        this.Method = method;
        this.MallID = mid;
        this.RequestObjs = objs;
    }

    public String getMethod() {
        return Method;
    }

    public void setMethod(String method) {
        Method = method;
    }

    public List<String> getRequestObjs() {
        return RequestObjs;
    }

    public void setRequestObjs(List<String> requestObjs) {
        RequestObjs = requestObjs;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }
}
