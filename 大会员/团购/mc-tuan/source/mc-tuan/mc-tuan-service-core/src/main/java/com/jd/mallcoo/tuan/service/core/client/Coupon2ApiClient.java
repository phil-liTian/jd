package com.jd.mallcoo.tuan.service.core.client;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.tuan.service.core.client.request.CancelByBusinessIDParam;
import com.jd.mallcoo.tuan.service.core.client.request.FreezeAndThawParam;
import com.jd.mallcoo.tuan.service.core.client.response.CancelByBusinessIDModel;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${coupon2.api.url}")
@Intercept(handler = TraceInterceptor.class)
public interface Coupon2ApiClient {

    /**
     * 券冻结与解冻(恢复正常)【此接口执行的结果要么成功要么失败，不会存在部分成功的情况】
     * 可能会返回的Code有：1、2、3、6、649
     */
    @POST("Coupon/Operating/v1/FreezeAndThaw")
    ResponseModel<Void> freezeAndThaw(@Body FreezeAndThawParam param);

    /**
     * 券领取撤销（券作废）（根据三级渠道ID作废）【异步】 注：有主操作结果（本次的整体流程结果），每张券也有自己的操作结果（每张券实际的操作结果）
     */
    @POST("Coupon/Operating/v1/CancelByBusinessID")
    ResponseModel<List<CancelByBusinessIDModel>> cancelByBusinessID(@Body CancelByBusinessIDParam param);
}
