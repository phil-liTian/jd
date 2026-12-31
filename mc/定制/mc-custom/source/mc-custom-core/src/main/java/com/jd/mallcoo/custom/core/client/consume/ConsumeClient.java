package com.jd.mallcoo.custom.core.client.consume;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.consume.dto.*;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${user.service.url:http://user.service.mallcoo.cn/}" )
@Intercept(handler = TraceInterceptor.class)
public interface ConsumeClient {
    /**
     * 获取消费数据
     *
     * @param request
     * @return
     */
    @POST("Spend/GetConsumeByTradeID")
    UserBaseResponse<GetConsumeResponse> GetConsumeByTradeID(@Body GetConsumeByTradeIDRequest request);

    /**
     * 消费
     *
     * @param request
     * @return
     */
    @POST("Spend/ConsumeV2")
    UserBaseResponse<ConsumeBonus> ConsumeV2(@Body ConsumeRequestV2 request);

    /**
     * 获取消费
     *
     * @param request
     * @return
     */
    @POST("/Spend/GetConsume")
    UserBaseResponse<GetConsumeResponse> GetConsume(@Body GetConsumeRequest request);

    /**
     * 获取消费列表
     * @param request
     * @return
     */
    @POST("/Spend/GetConsumeList")
    UserBaseResponse<ConsumeCModel> GetConsumeList(@Body GetConsumeListRequest request);

    /**
     * 获取拍照申请记录列表V2（返回更多信息）
     *
     * @param request
     * @return
     */
    @POST("Bonus/GetPosTicketBonusV2")
    UserBaseResponse<List<PosTicketBonusModel>> GetPosTicketBonusV2(@Body GetPosTicketBonusV2Request request);

    /**
     * 获取拍照申请记录详情(含消费单的退货信息)
     *
     * @param request
     * @return
     */
    @POST("Bonus/GetPosTicketBonusDetails")
    UserBaseResponse<PosTicketBonusModel> GetPosTicketBonusDetails(@Body GetPosTicketBonusDetailsRequest request);
}
