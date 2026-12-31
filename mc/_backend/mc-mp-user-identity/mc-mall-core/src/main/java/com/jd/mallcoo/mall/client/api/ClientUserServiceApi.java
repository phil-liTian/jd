package com.jd.mallcoo.mall.client.api;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.mall.client.request.AuditingOrderCountRequest;
import com.jd.mallcoo.mall.client.request.GetFailPosTicketBonusRequest;
import com.jd.mallcoo.mall.client.request.GetWaitApproveBonusLimitRequest;
import com.jd.mallcoo.mall.client.request.GetWaitApprovePTBonusRequest;
import com.jd.mallcoo.mall.client.response.AuditingOrderCountModel;
import com.jd.mallcoo.mall.client.response.BonusLimitCModel;
import com.jd.mallcoo.mall.client.response.GetFailPosTicketBonusCModel;
import com.jd.mallcoo.mall.client.response.GetWaitApprovePTBonusCModel;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${client.user.service.url}", poolName = "tuan")
public interface ClientUserServiceApi {

    @POST("Bonus/GetWaitApprovePTBonus")
    ResultVO<GetWaitApprovePTBonusCModel> getWaitApprovePTBonus(@Body GetWaitApprovePTBonusRequest request);

    @POST("Bonus/GetWaitApproveBonusLimit")
    ResultVO<BonusLimitCModel> getWaitApproveBonusLimit(@Body GetWaitApproveBonusLimitRequest request);

    @POST("Bonus/GetFailPosTicketBonus")
    ResultVO<GetFailPosTicketBonusCModel> getFailPosTicketBonus(@Body GetFailPosTicketBonusRequest request);



}
