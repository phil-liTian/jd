package com.jd.mallcoo.open.contract.utils;


import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.util.StringUtils;


/**
 * @author fanweihua3
 */
public class BizResultBuilder {

    public static BizResult Create(BizCodeEnum code) {
        var result = new BizResult(code.getCode(), code.getDesc());
        return result;
    }

    public static BizResult Create(BizCodeEnum code, String msg) {
        var message = StringUtils.isEmpty(msg) ? code.getDesc() : msg;

        var result = new BizResult(code.getCode(), message);

        return result;
    }

    public static <T> BizResult<T> Create(BizCodeEnum code, T data) {
        BizResult<T> result = new BizResult(code.getCode(), code.getDesc(), data);

        return result;
    }

    public static <T> BizResult<T> Create(BizCodeEnum code, String msg, T data) {
        var message = StringUtils.isEmpty(msg) ? code.getDesc() : msg;

        BizResult<T> result = new BizResult(code.getCode(), message, data);

        return result;
    }


    public static BizResult Success() {
        BizResult result = new BizResult(BizCodeEnum.SUCCESS.getCode(), BizCodeEnum.SUCCESS.getDesc());

        return result;
    }

    public static BizResult Success(String msg) {
        var message = StringUtils.isEmpty(msg) ? BizCodeEnum.SUCCESS.getDesc() : msg;

        BizResult result = new BizResult(BizCodeEnum.SUCCESS.getCode(), message);

        return result;
    }

    public static <T> BizResult<T> Success(T data) {
        BizResult<T> result = new BizResult(BizCodeEnum.SUCCESS.getCode(), BizCodeEnum.SUCCESS.getDesc(), data);

        return result;
    }

    public static <T> BizResult<T> Success(String msg, T data) {
        var message = StringUtils.isEmpty(msg) ? BizCodeEnum.SUCCESS.getDesc() : msg;

        BizResult<T> result = new BizResult(BizCodeEnum.SUCCESS.getCode(), message, data);

        return result;
    }


    public static BizResult Fail() {
        BizResult result = new BizResult(BizCodeEnum.FAIL.getCode(), BizCodeEnum.FAIL.getDesc());

        return result;
    }

    public static BizResult Fail(String msg) {
        var message = StringUtils.isEmpty(msg) ? BizCodeEnum.FAIL.getDesc() : msg;

        BizResult result = new BizResult(BizCodeEnum.FAIL.getCode(), message);

        return result;
    }

    public static <T> BizResult<T> Fail(T data) {
        BizResult<T> result = new BizResult(BizCodeEnum.FAIL.getCode(), BizCodeEnum.FAIL.getDesc(), data);

        return result;
    }

    public static <T> BizResult<T> Fail(String msg, T data) {
        var message = StringUtils.isEmpty(msg) ? BizCodeEnum.FAIL.getDesc() : msg;

        BizResult<T> result = new BizResult(BizCodeEnum.FAIL.getCode(), message, data);

        return result;
    }

}
