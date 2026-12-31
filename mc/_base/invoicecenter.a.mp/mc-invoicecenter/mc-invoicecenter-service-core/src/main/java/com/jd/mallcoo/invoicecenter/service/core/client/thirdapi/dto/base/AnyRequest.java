package com.jd.mallcoo.invoicecenter.service.core.client.thirdapi.dto.base;


import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

public class AnyRequest {
    private String Method;
    private List<String> Args;
    private long MallID;

    /**
     * 方法名
     */
    @JsonProperty("Method")
    private String method;
    /**
     * 入参
     */
    @JsonProperty("Args")
    private List<String> args;
    /**
     * 项目ID
     */
    @JsonProperty("MallID")
    private long mallID;

    /**
     * 无参构造函数
     */
    public AnyRequest(){

    }

    /**
     * 有参构造函数
     * @param method
     * @param args
     * @param mallID
     */
    public AnyRequest(String method,List<String> args,long mallID){
        this.method=method;
        this.args=args;
        this.mallID=mallID;
    }

    public String getMethod() {
        return method;
    }

    public void setMethod(String method) {
        this.method = method;
    }

    public List<String> getArgs() {
        return args;
    }

    public void setArgs(List<String> args) {
        this.args = args;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }
}
