package com.jd.mallcoo.invoicecenter.service.contract.base;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 14:18
 * @desc : 文件描述
 */
public class BaseResultUtil {
    public static <T> BaseResult<T> success(T val) {
        return new BaseResult<>(val);
    }

    public static <T> BaseResult<T> success() {
        return new BaseResult<>();
    }

    public static <T> BaseResult<T> fail() {
        return new BaseResult<>(0, "");
    }

    public static <T> BaseResult<T> fail(String msg) {
        return new BaseResult<>(0, msg);
    }

    public static <T> BaseResult<T> fail(int code, String msg) {
        return new BaseResult<>(code, msg);
    }
}
