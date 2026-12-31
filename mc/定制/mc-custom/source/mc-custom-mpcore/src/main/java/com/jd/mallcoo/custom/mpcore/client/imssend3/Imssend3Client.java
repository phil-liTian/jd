package com.jd.mallcoo.custom.mpcore.client.imssend3;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.imssend3.dto.GetReceiptMarketingRequest;
import com.jd.mallcoo.custom.mpcore.client.imssend3.dto.GetReceiptPlanListRequest;
import com.jd.mallcoo.custom.mpcore.client.imssend3.dto.ReceiptMarketingResultDTO;
import com.jd.mallcoo.custom.mpcore.client.imssend3.dto.ReceiptPlanListDTO;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import io.swagger.annotations.ApiOperation;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;


@RetrofitClient(baseUrl = "${imssend3.service.url:http://imssend3.service-t.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface Imssend3Client{



    @ApiOperation("活动取计划")
    @POST("api/dz/ifs/GetReceiptPlanList")
    ResultVO<List<ReceiptPlanListDTO>> getReceiptPlanList(@Body GetReceiptPlanListRequest var1);



    @ApiOperation("批量获取小票计划")
    @POST("api/dz/ifs/GetReceiptMarketingResult")
    ResultVO<List<ReceiptMarketingResultDTO>> getReceiptMarketingResult(@Body GetReceiptMarketingRequest var1);


}


