package com.jd.mallcoo.tuan.common.utils;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.enums.CodeEnum;
import lombok.val;

public class ResultVOUtil {
    public static <T> ResultVO<T> success(T val) {
        return new ResultVO<>(val);
    }

    public static <T> ResultVO<T> success(T val, String msg) {
        return new ResultVO<>(CodeEnum.SUCCESS.getCode(), msg, val);
    }

    public static <T> ResultVO<T> create(int code, String msg, T val) {
        return new ResultVO<>(code, msg, val);
    }

    public static <T> ResultVO<T> success() {
        return new ResultVO<>();
    }

    public static <T> ResultVO<T> fail() {
        return ResultVOUtil.fail(CodeEnum.FAIL);
    }

    public static <T> ResultVO<T> fail(ResultVO<?> result) {
        return ResultVOUtil.fail((int) result.code, result.msg);
    }

    public static <T> ResultVO<T> fail(CodeEnum codeEnum) {
        return ResultVOUtil.fail(codeEnum.getCode(), codeEnum.getDesc());
    }

    public static <T> ResultVO<T> fail(CodeEnum codeEnum, String msg) {
        return ResultVOUtil.fail(codeEnum.getCode(), msg);
    }

    public static <T> ResultVO<T> fail(String msg) {
        return ResultVOUtil.fail(CodeEnum.FAIL.getCode(), msg);
    }

    public static <T> ResultVO<T> fail(int code, String msg) {
        return new ResultVO<>(code, msg);
    }

    public static <T> ResultVO<T> fail(T val, String msg) {
        return new ResultVO<>(CodeEnum.FAIL.getCode(), msg, val);
    }

    public static boolean isSuccess(ResultVO<?> resultVO) {
        return resultVO != null && resultVO.code == 1;
    }
}
