package com.jd.mallcoo.mp.host.mp.util;

import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;

/**
 * 响应构建器
 */
public class ResponseBuilder {

    public static <TData> ApiResponse<TData> create(ClientCode code, String msg) {
        return new ApiResponse<>((int) code.getCode(), msg != null && !msg.trim().isEmpty() ? msg : code.getDesc());
    }

    public static <TData> ApiResponse<TData> create(ClientCode code, TData data, String msg) {
        return new ApiResponse<>((int) code.getCode(), msg != null && !msg.trim().isEmpty() ? msg : code.getDesc(), data);
    }


    public static <TData> ApiResponse<TData> success(String msg) {
        return new ApiResponse<>((int) ClientCode.SUCCESS.getCode(), msg != null && !msg.trim().isEmpty() ? msg : ClientCode.SUCCESS.getDesc());
    }

    public static <TData> ApiResponse<TData> fail(String msg) {
        return new ApiResponse<>((int) ClientCode.FAIL.getCode(), msg != null && !msg.trim().isEmpty() ? msg : ClientCode.FAIL.getDesc());
    }

    public static <TData> ApiResponse<TData> success(TData data, String msg) {
        return new ApiResponse<>((int) ClientCode.SUCCESS.getCode(), msg != null && !msg.trim().isEmpty() ? msg : ClientCode.SUCCESS.getDesc(), data);
    }

    public static <TData> ApiResponse<TData> fail(TData data, String msg) {
        return new ApiResponse<>((int) ClientCode.FAIL.getCode(), msg != null && !msg.trim().isEmpty() ? msg : ClientCode.FAIL.getDesc(), data);
    }
}
