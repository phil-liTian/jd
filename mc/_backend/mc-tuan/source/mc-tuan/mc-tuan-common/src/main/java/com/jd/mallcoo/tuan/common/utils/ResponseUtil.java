package com.jd.mallcoo.tuan.common.utils;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.exception.BizException;

public class ResponseUtil {

    @SuppressWarnings("unchecked")
    public static <T> T getOrNull(ResultVO<T> result) {
        if (isSuccess(result) && result.data != null) {
            T data = result.data;
            if (data instanceof BizResult<?> bizResult && isSuccess(bizResult)) {
                return (T) bizResult.getData();
            }
            return data;
        }
        return null;
    }

    public static <T> T getDataOrNull(ResultVO<T> result) {
        if (isSuccess(result)) {
            return result.data;
        }
        return null;
    }

    public static <T> T getDataOrThrow(ResultVO<T> result) {
        if (isSuccess(result)) {
            return result.data;
        }
        throw new BizException(getMsg(result));
    }

    public static boolean isSuccess(ResultVO<?> result) {
        return result != null && result.code == 1;
    }

    public static <T> T getDataOrNull(BizResult<T> result) {
        if (isSuccess(result)) {
            return result.getData();
        }
        return null;
    }

    public static <T> T getResultOrNull(ResultVO<BizResult<T>> result) {
        if (isSuccess(result) && isSuccess(result.data)) {
            return result.data.getData();
        }
        return null;
    }

    public static <T> T getResultOrThrow(ResultVO<BizResult<T>> result) {
        if (isSuccess(result) && isSuccess(result.data)) {
            return result.data.getData();
        }
        throw new BizException(getMsg(result.data));
    }

    public static <T> T getDataOrThrow(BizResult<T> result) {
        if (isSuccess(result)) {
            return result.getData();
        }
        throw new BizException(getMsg(result));
    }


    public static String getMsg(ResultVO<?> result) {
        return (result != null && result.msg != null) ? result.msg : "request fail";
    }

    public static String getMsg(BizResult<?> result) {
        return (result != null && result.getMsg() != null) ? result.getMsg() : "request fail";
    }

    public static boolean isSuccess(BizResult<?> result) {
        return result != null && result.getBizCode() == 1;
    }

    private ResponseUtil() {
    }
}
