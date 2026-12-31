package com.jd.paas.custom.mp.core.client.lite.dto;

/**
 * @author wangchongfei
 * @date 2021/6/15 21:11
 */
public class ResultV1<T> {
    /**
     * 状态码，比如1代表响应成功
     */
    public int Code;

    /**
     * 响应信息，用来说明响应情况
     */
    public String Message;

    /**
     * 响应的具体数据
     */
    public T Data;
}