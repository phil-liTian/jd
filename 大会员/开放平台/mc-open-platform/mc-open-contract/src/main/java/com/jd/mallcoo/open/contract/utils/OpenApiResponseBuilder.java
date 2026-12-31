package com.jd.mallcoo.open.contract.utils;

import com.jd.mallcoo.open.contract.openapi.res.entity.OpenApiResponse;
import com.jd.mallcoo.open.enums.BizCodeEnum;

public class OpenApiResponseBuilder {

    public static OpenApiResponse fail(BizCodeEnum code) {

        var openApiResponse = new OpenApiResponse(code.getCode(), code.getDesc());
        return openApiResponse;
    }

    public static OpenApiResponse success(Object data) {

        var code = BizCodeEnum.SUCCESS.getCode();
        var msg = BizCodeEnum.SUCCESS.getDesc();
        var openApiResponse = new OpenApiResponse(code, msg, data);
        return openApiResponse;
    }
}
