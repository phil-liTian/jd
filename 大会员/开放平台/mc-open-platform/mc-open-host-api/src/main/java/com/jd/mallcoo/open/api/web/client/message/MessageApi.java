package com.jd.mallcoo.open.api.web.client.message;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.api.web.client.message.request.OpenBatchMessageRequest;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.open.api.web.client.message.request.ParkEnterRequest;
import com.jd.mallcoo.open.api.web.client.message.request.SendTemplateMessageRequest;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 消息API客户端
 */
@RetrofitClient(baseUrl = "${message.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface MessageApi {

    /**
     * 发送模板消息
     */
    @POST("message/template/send")
    ResultVO<Void> sendTemplateMessage(@Body SendTemplateMessageRequest request);

    /**
     * App批量推送消息
     */
    @POST("message/app/batch")
    ResultVO<Void> openBatchMessage(@Body OpenBatchMessageRequest request);

    /**
     * 会员等级变更消息
     */
    @POST("message/member/changegrade")
    ResultVO<Void> memberChangeGrade(@Body Object request);

    /**
     * 会员升级消息
     */
    @POST("message/member/upgrade")
    ResultVO<Void> memberUpGrade(@Body Object request);

    /**
     * 会员降级消息
     */
    @POST("message/member/downgrade")
    ResultVO<Void> memberDownGrade(@Body Object request);

    /**
     * 车场入场消息
     */
    @POST("message/park/enter")
    ResultVO<Void> parkEnter(@Body ParkEnterRequest request);

    /**
     * 微信模板消息
     */
    @POST("message/weixin/template")
    ResultVO<Void> weixinTemplateMessage(@Body Object request);
}