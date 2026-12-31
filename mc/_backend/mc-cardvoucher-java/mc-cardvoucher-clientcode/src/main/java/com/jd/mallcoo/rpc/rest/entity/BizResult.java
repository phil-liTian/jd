package com.jd.mallcoo.rpc.rest.entity;

/**
 * 业务结果包装类
 * 从 mc-common-entity 迁移，消除 classpath 冲突
 *
 * @param <T> 数据类型
 */
public class BizResult<T> {

    public int bizCode;
    public String msg;
    public T data;

    public BizResult() {
        bizCode=1;
    }

    public BizResult(T data) {
        bizCode=1;
        this.data = data;
    }

    public BizResult(int bizCode, String msg) {
        this.bizCode = bizCode;
        this.msg = msg;
    }

    public BizResult(int bizCode, String msg, T data) {
        this.bizCode = bizCode;
        this.msg = msg;
        this.data = data;
    }

    public int getBizCode() {
        return bizCode;
    }

    public void setBizCode(int bizCode) {
        this.bizCode = bizCode;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }

    public T getData() {
        return data;
    }

    public void setData(T data) {
        this.data = data;
    }
}
