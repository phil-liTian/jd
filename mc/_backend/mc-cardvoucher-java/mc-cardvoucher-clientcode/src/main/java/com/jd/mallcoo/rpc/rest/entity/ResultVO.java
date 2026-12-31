package com.jd.mallcoo.rpc.rest.entity;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.io.Serializable;

/**
 * RPC返回结果包装类
 * <p>对应.NET迁移的通用返回结果</p>
 *
 * @param <T> 数据类型
 */
@Data
public class ResultVO<T> implements Serializable {

    private static final long serialVersionUID = 1L;

    @JsonProperty("m")
    public Integer code;
    @JsonProperty("e")
    public String msg;
    @JsonProperty("d")
    public T data;

    /**
     * 成功代码
     */
    public static final int SUCCESS_CODE = 1;

    /**
     * 失败代码
     */
    public static final int ERROR_CODE = 500;

    public ResultVO() {
    }

    public ResultVO(T data) {
        this.code = SUCCESS_CODE;
        this.msg = "";
        this.data = data;
    }

    public ResultVO(Integer code, String msg) {
        this.code = code;
        this.msg = msg;
    }

    public ResultVO(int code, String msg) {
        this.code = code;
        this.msg = msg;
    }

    public ResultVO(Integer code, String msg, T data) {
        this.code = code;
        this.msg = msg;
        this.data = data;
    }

    public ResultVO(int code, String msg, T data) {
        this.code = code;
        this.msg = msg;
        this.data = data;
    }

    /**
     * 成功返回
     */
    public static <T> ResultVO<T> success(T data) {
        return new ResultVO<>(SUCCESS_CODE, "success", data);
    }

    /**
     * 成功返回（无数据）
     */
    public static <T> ResultVO<T> success() {
        return success(null);
    }

    /**
     * 失败返回
     */
    public static <T> ResultVO<T> error(String msg) {
        return new ResultVO<>(ERROR_CODE, msg, null);
    }

    /**
     * 失败返回（带代码）
     */
    public static <T> ResultVO<T> error(Integer code, String msg) {
        return new ResultVO<>(code, msg, null);
    }

    /**
     * 获取返回码
     */
    public Integer getCode() {
        return code;
    }

    /**
     * 获取返回消息
     */
    public String getMsg() {
        return msg;
    }

    /**
     * 获取返回数据
     */
    public T getData() {
        return data;
    }

    /**
     * 判断是否成功
     */
    @JsonIgnore
    public boolean isSuccess() {
        return SUCCESS_CODE == code;
    }

    /**
     * 获取返回消息
     */
    public void setMessage(String msg) {
        this.msg = msg;
    }

    @JsonIgnore
    public String getMessage() {
        return this.msg;
    }
}
