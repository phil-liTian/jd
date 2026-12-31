package com.jd.mallcoo.cardvoucher.contract.dto;


import com.jd.mallcoo.cardvoucher.enums.Client.Code;

public class ResultBuilder {
    /**
     * 成功响应
     */
    public static <T> Result<T> success() {
        Result<T> result = new Result<>();
        result.setCode(Code.Success.getCode());
        result.setMessage("success");
        return result;
    }

    /**
     * 成功响应（带数据）
     */
    public static <T> Result<T> success(T data) {
        Result<T> result = new Result<>();
        result.setCode(Code.Success.getCode());
        result.setMessage("success");
        result.setData(data);
        return result;
    }

    /**
     * 成功响应（带数据）
     */
    public static <T> Result<T> success(String msg,T data) {
        Result<T> result = new Result<>();
        result.setCode(Code.Success.getCode());
        result.setMessage(msg);
        result.setData(data);
        return result;
    }

    /**
     * 失败响应
     */
    public static <T> Result<T> fail(String message) {
        Result<T> result = new Result<>();
        result.setCode(Code.Failure.getCode());
        result.setMessage(message);
        return result;
    }

    /**
     * 失败响应（带自定义状态码）
     */
    public static <T> Result<T> fail(int code, String message) {
        Result<T> result = new Result<>();
        result.setCode(code);
        result.setMessage(message);
        return result;
    }

    /**
     * 失败响应（带自定义状态码）
     */
    public static <T> Result<T> fail(String message,T data) {
        Result<T> result = new Result<>();
        result.setCode(Code.Failure.getCode());
        result.setMessage(message);
        result.setData(data);
        return result;
    }
}
