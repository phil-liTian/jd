package com.jd.mallcoo.custom.mpcore.client.promotion;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.McBaseResponse;
import com.jd.mallcoo.custom.mpcore.client.promotion.dto.GetInformationListRequest;
import com.jd.mallcoo.custom.mpcore.client.promotion.dto.InformationModel;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-22
 */
@RetrofitClient(baseUrl = "${promotion.service.url: https://hui.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface PromotionClient {
    /**
     * 根据Ids查询活动优惠信息
     * @param request
     * @return
     */
    @POST("Activity/GetInformationList")
    McBaseResponse<List<InformationModel>> GetInformationList(@Body GetInformationListRequest request);
}
