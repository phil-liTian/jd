package com.jd.mallcoo.custom.mpcore.client.custom;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.request.tgl.vic.*;
import com.jd.mallcoo.custom.contract.response.tgl.vic.AvailableSessionModel;
import com.jd.mallcoo.custom.contract.response.tgl.vic.VicReservationTableResult;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.customv3.service.HJLeaseSuccessNotify;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.customv3.xtd.ModifyGreenIntegralRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-08-23
 */
@RetrofitClient(baseUrl = "${custom.v3.api.url: http://localhost:8080/}")
@Intercept(handler = TraceInterceptor.class)
public interface CustomV3Client {

    @POST("/XTD//GreenIntegral/Modify")
    ResultVO<BizResult> modifyGreenIntegral(@Body ModifyGreenIntegralRequest request);


    @POST("/HuiJu/LeaseSuccessNotify")
    ResultVO<BizResult> LeaseSuccessNotify(@Body HJLeaseSuccessNotify request);


    @POST("/Taikoo/Sync/Shop")
    ResultVO<BizResult> syncShop(@Body BaseMallIDRequest request);

    @POST("/Taikoo/Sync/Commercial")
    ResultVO<BizResult> syncCommercial(@Body BaseMallIDRequest request);

    /**
     * Vic预约
     * @param request
     * @return
     */
    @POST("/Taikoo/VIC/Reservation")
    ResultVO<BizResult<Long>> VicReservation(@Body VicReservationRequest request);

    /**
     * Vic预约
     * @param request
     * @return
     */
    @POST("/Taikoo/VIC/CancelReservation")
    ResultVO<BizResult> CancelReservation(@Body VicCancelReservationRequest request);

    /**
     * 调整桌位
     * @param request
     * @return
     */
    @POST("/Taikoo/VIC/AdjustReservation")
    ResultVO<BizResult> AdjustReservation(@Body VicAdjustReservationRequest request);

    /**
     * 可用的桌位
     * @param request
     * @return
     */
    @POST("/Taikoo/VIC/GetAvailableTables")
    ResultVO<BizResult<List<VicReservationTableResult>>> GetAvailableTables(@Body VicAvailableTablesQueryRequest request);

    /**
     * 标记离场
     * @param request
     * @return
     */
    @POST("/Taikoo/VIC/MarkLeave")
    ResultVO<BizResult<Boolean>> markLeave(@Body VicMarkLeaveRequest request);

    /**
     * 查询可预约场次
     * @param request
     * @return
     */
    @POST("/Taikoo/VIC/GetAvailableSessions")
    ResultVO<BizResult<List<AvailableSessionModel>>> GetAvailableSessions(
            @Body CheckAvailableReservationRequest request);

    /**
     * 全量同步商户及业态数据
     * @param mallID 商场ID
     * @return 操作结果
     */
    @POST("/XTD/SyncShopData")
    ResultVO<BizResult> syncShopData(@retrofit2.http.Query("MallID") Long mallID);
}
