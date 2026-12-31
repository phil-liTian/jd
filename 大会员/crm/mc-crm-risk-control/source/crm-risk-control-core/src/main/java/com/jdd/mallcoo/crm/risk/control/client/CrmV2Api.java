package com.jdd.mallcoo.crm.risk.control.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jdd.mallcoo.crm.risk.control.client.vo.v2.Comsume2VO;
import com.jdd.mallcoo.crm.risk.control.client.vo.v2.Consume2QueryRequest;
import com.jdd.mallcoo.crm.risk.control.client.vo.v2.UserBlackWhite2Request;
import com.jdd.mallcoo.risk.control.common.encrypt.Encrypt;
import com.jdd.mallcoo.risk.control.common.encrypt.EncryptInterceptor;
import com.jdd.mallcoo.risk.control.common.vo.CrmV2Result;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * crm2.0相关接口定义
 *
 * @author yuanchengman
 * @date 2020-12-09
 */
@RetrofitClient(baseUrl = "${crm.api.url}", connectTimeoutMs = 10000, readTimeoutMs = 10000, writeTimeoutMs = 10000)
//@Intercept(handler = TraceInterceptor.class, include = {"/**"})
@Encrypt(handler = EncryptInterceptor.class)
public interface CrmV2Api {
    /**
     * 标记用户为黑白名单
     *
     * @param request
     * @return
     */
    @POST("/Member/ChangeUserAccessType")
    CrmV2Result updateUserBlackWhite(@Body UserBlackWhite2Request request);

    /**
     * 查询疑似重复积分列表
     *
     * @param request
     * @return
     */
    @POST("/Consume/GetRepeatConsume")
    CrmV2Result<List<Comsume2VO>> getConsumeList(@Body Consume2QueryRequest request);
}
