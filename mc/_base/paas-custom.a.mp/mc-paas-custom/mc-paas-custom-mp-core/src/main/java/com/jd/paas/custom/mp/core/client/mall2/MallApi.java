package com.jd.paas.custom.mp.core.client.mall2;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;

import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.mp.core.client.mall2.dto.GetMallInfoRequest;
import com.jd.paas.custom.mp.core.client.mall2.dto.GetMallListRequest;
import com.jd.paas.custom.mp.core.client.mall2.dto.MallDTO;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 *项目API
 **/
@RetrofitClient(baseUrl = "${mall2.service.url:http://mall2.service.mallcoo.cn}")
@Intercept(handler = TraceInterceptor.class)
public interface MallApi {

    /**
     * 查询项目列表
     * @param request 入参mallIdList
     * @return 项目信息
     */
    @POST("/mall/getMallList")
    ResultVO<BizResult<Pager<MallDTO>>> getMallList(@Body GetMallListRequest request);

    @POST("/mall/getMallInfo")
    ResultVO<BizResult<MallDTO>> getMallInfo(@Body GetMallInfoRequest request);

}
