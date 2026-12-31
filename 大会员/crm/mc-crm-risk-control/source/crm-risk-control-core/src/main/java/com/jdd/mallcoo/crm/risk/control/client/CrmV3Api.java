package com.jdd.mallcoo.crm.risk.control.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.crm.risk.control.client.vo.v3.ComsumeQueryRequest;
import com.jdd.mallcoo.crm.risk.control.client.vo.v3.ComsumeVO;
import com.jdd.mallcoo.crm.risk.control.client.vo.v3.UserBlackWhiteRequest;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * crm3.0相关接口定义
 *
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@RetrofitClient(baseUrl = "${crm.api.url}", connectTimeoutMs = 10000, readTimeoutMs = 10000, writeTimeoutMs = 10000)
//@Intercept(handler = TraceInterceptor.class, include = {"/**"})
public interface CrmV3Api {

    /**
     * 标记用户为黑白名单
     *
     * @param request
     * @return
     */
    @POST("/updateUserBlackWhite")
    ResultVO<BizResult> updateUserBlackWhite(@Body UserBlackWhiteRequest request);

    /**
     * 查询疑似重复积分列表
     *
     * @param request
     * @return
     */
    @POST("/getConsumeList")
    ResultVO<BizResult<List<ComsumeVO>>> getConsumeList(@Body ComsumeQueryRequest request);
}
