package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.open.common.exception.BizException;
import com.jd.mallcoo.open.contract.openapi.res.entity.HttpResponse;
import com.jd.mallcoo.open.contract.utils.HttpResponseBuilder;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.util.Map;

@Service
public class HttpTransportService extends BaseHttpTransportService {

    @Autowired
    private HttpClient httpClient;

    protected HttpResponse postJson(String url, Map dataMap){

        if(StringUtils.isEmpty(url)){
            throw new BizException(BizCodeEnum.INNER_URI_NOT_EXISTS);
        }

        var map = httpClient.invoke(url, dataMap);
        var httpResponse = HttpResponseBuilder.success(map);
        return httpResponse;
    }
}
