package com.jd.mallcoo.sms.center.mp.core.client.mall2;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.sms.center.mp.core.client.mall2.dto.MallBriDto;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-06-18
 */
@RetrofitClient(baseUrl = "${mall2.service.url:http://mall2.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface Mall2Service {

    /**
     * 获取商场数据
     * @return
     */
    @POST("/mall/getMallBriList")
    ResultVO<BizResult<List<MallBriDto>>> getMallBriList();
}
