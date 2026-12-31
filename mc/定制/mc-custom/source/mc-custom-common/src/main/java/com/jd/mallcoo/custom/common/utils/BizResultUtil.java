package com.jd.mallcoo.custom.common.utils;

import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.rpc.rest.entity.BizResult;

/**
 * @author : penghaiqing3
 * @date : 2023/4/25 15:05
 * @desc : 文件描述
 */
public class BizResultUtil {
    public static <T> BizResult<T> success(T val) {
        return new BizResult<>(val);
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

    public static <T> BizResult<T> successMsg(String msg) {
        return new BizResult<>(1, msg);
    }

    public static <T> BizResult<T> fail(int code, String msg) {
        return new BizResult<>(code, msg);
    }

    public static boolean isSuccess(BizResult<?> bizResult) {
        return bizResult != null && bizResult.getBizCode() == 1;
    }
}