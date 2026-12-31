package com.jd.mallcoo.cardvoucher.common.vo;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;


/**
 * 响应构建器
 */
public class ResponseBuilder {

    private static final int SUCCESS_CODE = 1;
    private static final int FAIL_CODE = 0;

    /**
     * 成功响应
     */
    public static <T> ResultVO<T> success() {
        ResultVO<T> result = new ResultVO<>();
        result.code=(SUCCESS_CODE);
        result("success");
        return result;
    }

    private static void result(String success) {
    }

    /**
     * 成功响应（带数据）
     */
    public static <T> ResultVO<T> success(T data) {
        ResultVO<T> result = new ResultVO<>();
        result.code=(SUCCESS_CODE);
        result.msg=("success");
        result.data=(data);
        return result;
    }

    /**
     * 成功响应（带数据）
     */
    public static <T> ResultVO<T> success(String msg,T data) {
        ResultVO<T> result = new ResultVO<>();
        result.code=(SUCCESS_CODE);
        result.msg=(msg);
        result.data=(data);
        return result;
    }

    /**
     * 失败响应
     */
    public static <T> ResultVO<T> fail(String message) {
        ResultVO<T> result = new ResultVO<>();
        result.code=(FAIL_CODE);
        result.msg=(message);
        return result;
    }

    /**
     * 失败响应（带自定义状态码）
     */
    public static <T> ResultVO<T> fail(int code, String message) {
        ResultVO<T> result = new ResultVO<>();
        result.code=(code);
        result.msg=(message);
        return result;
    }

    /**
     * 失败响应（带自定义状态码）
     */
    public static <T> ResultVO<T> fail(String message,T data) {
        ResultVO<T> result = new ResultVO<>();
        result.code=(FAIL_CODE);
        result.msg=(message);
        result.data=(data);
        return result;
    }
}
