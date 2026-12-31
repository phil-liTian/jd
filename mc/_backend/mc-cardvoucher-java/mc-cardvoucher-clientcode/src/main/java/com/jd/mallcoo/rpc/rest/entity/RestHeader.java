package com.jd.mallcoo.rpc.rest.entity;

/**
 * REST 请求头
 * 从 mc-common-entity 迁移，消除 classpath 冲突
 */
public class RestHeader {

    public String TraceID;
    public String Version;
    public String RpcID;
    public String Token;

    public RestHeader() {
    }
}
