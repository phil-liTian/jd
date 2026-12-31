package com.jd.mallcoo.open.contract.utils;

import com.jd.mallcoo.open.contract.openapi.res.entity.HttpResponse;
import com.jd.mallcoo.open.enums.BizCodeEnum;

import java.util.Map;

public class HttpResponseBuilder {

    public static HttpResponse fail(BizCodeEnum code) {

        var httpResponse = new HttpResponse(code.getCode(), code.getDesc());
        return httpResponse;
    }

    public static HttpResponse fail(int code, String message) {

        var httpResponse = new HttpResponse(code, message);
        return httpResponse;
    }

    public static HttpResponse success(Map data) {

        var code = BizCodeEnum.SUCCESS.getCode();
        var msg = BizCodeEnum.SUCCESS.getDesc();
        var httpResponse = new HttpResponse(code, msg, data);
        return httpResponse;
    }
}
