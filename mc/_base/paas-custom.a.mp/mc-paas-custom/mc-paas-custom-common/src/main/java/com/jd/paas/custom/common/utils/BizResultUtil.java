package com.jd.paas.custom.common.utils;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.enums.CodeEnum;

/**
 * @author mallcoo
 * @date 2022-01-28
 */
public class BizResultUtil {
    public static <T> BizResult<T> success(T val) {
        return new BizResult<>(val);
    }

    public static <T> BizResult<T> success(CodeEnum codeEnum, T val) {
        return new BizResult<>(codeEnum.getCode(),"",val);
    }

    public static <T> BizResult<T> success() {
        return new BizResult<>();
    }

    public static <T> BizResult<T> fail() {
        return BizResultUtil.fail(CodeEnum.FAIL);
    }

    public static <T> BizResult<T> fail(CodeEnum codeEnum) {
        return BizResultUtil.fail(codeEnum.getCode(), codeEnum.getDesc());
    }

    public static <T> BizResult<T> fail(CodeEnum codeEnum, String msg) {
        return BizResultUtil.fail(codeEnum.getCode(), msg);
    }

    public static <T> BizResult<T> fail(String msg) {
        return BizResultUtil.fail(CodeEnum.FAIL.getCode(), msg);
    }

    public static <T> BizResult<T> fail(int code, String msg) {
        return new BizResult<>(code, msg);
    }

    public static boolean isSuccess(BizResult<?> bizResult) {
        return bizResult != null && bizResult.getBizCode() == 1;
    }
}
