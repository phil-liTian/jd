package com.jd.paas.custom.host.service.controller;

import cn.hutool.core.date.LocalDateTimeUtil;
import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.paas.custom.common.utils.JsonUtil;
import com.jd.paas.custom.common.utils.McHttpUtil;
import com.jd.paas.custom.common.utils.MyStrUtil;
import com.jd.paas.custom.service.contract.request.PersonalCheckRequest;
import com.jd.paas.custom.service.contract.request.RefundCheckByTradeNoRequest;
import com.jd.paas.custom.service.contract.response.PersonalCheckResponse;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.boot.system.ApplicationPid;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.Map;

/**
 * @Author penghaiqing3
 * @Date 2025/3/7 15:25
 * @Desc 实名认证控制器
 */
@Api(tags = "实名认证-大悦城定制")
@RestController
@RequestMapping("/PersonalCheck")
public class PersonalCheckController {

    @Value("${openapi.service.url}")
    private String openapiServiceUrl;

    @Value("${openapi.service.appId}")
    private String openapiServiceAppId;

    @Value("${openapi.service.publicKey}")
    private String openapiServicePublicKey;

    @Value("${openapi.service.privateKey}")
    private String openapiServicePrivateKey;

    @PostMapping("/Check")
    @ApiOperation("实名认证")
    @IgnoreResponseBodyAdvice
    public PersonalCheckResponse check(@RequestBody PersonalCheckRequest request) {
        String jsonData = String.format("{\"UserName\":\"%s\",\"IdCard\":\"%s\",\"AppId\":\"%s\"}",request.getUserName(),request.getIdCard(), openapiServiceAppId);
        String timeStamp = LocalDateTimeUtil.format(LocalDateTime.now(), "yyyyMMddHHmmss");
        String encryptString = "{publicKey:" + openapiServicePublicKey + ",timeStamp:" + timeStamp + ",data:" + jsonData + ",privateKey:" + openapiServicePrivateKey + "}";
        String sign = MyStrUtil.getOpenAPIMD5(encryptString);
        Map<String,String> headers = new HashMap<>();
        headers.put("AppID", openapiServiceAppId);
        headers.put("TimeStamp", timeStamp);
        headers.put("PublicKey", openapiServicePublicKey);
        headers.put("Sign", sign);
        // 调用实名认证接口
        PersonalCheckResponse result = new McHttpUtil<PersonalCheckResponse>().post(openapiServiceUrl + "Main/custom/V1/Service/PersonalCheck", jsonData, headers,PersonalCheckResponse.class);
        if(result.getCode() == 1)
            result.setCode(0);
        return result;
    }
}

