package com.jd.mallcoo.open.api.web.client.park;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.open.api.web.client.park.request.*;
import com.jd.mallcoo.open.api.web.client.park.response.*;
import com.jd.mallcoo.open.contract.proxy.intercept.OpenApiSignInterceptor;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 车场服务API客户端
 */
@RetrofitClient(baseUrl = "${park.service.url}")
//@Intercept(handler = OpenApiSignInterceptor.class)
@Intercept(handler = TraceInterceptor.class)
public interface ParkApi {

    /**
     * 车辆入场通知
     */
    @POST("ParkOpen/EnterInfoNotify")
    ResultVO<Void> enterInfoNotify(@Body EnterOrExitRequest request);

    /**
     * 车辆出场通知
     */
    @POST("ParkOpen/ExitInfoNotify")
    ResultVO<Void> exitInfoNotify(@Body EnterOrExitRequest request);

    /**
     * 寻车
     */
    @POST("ParkOpen/GetCarLocToOpen")
    ResultVO<List<CarLocationModel>> getCarLocation(@Body CarLocationRequest request);

    /**
     * 查询停车费
     */
    @POST("ParkOpen/GetParkFeeToOpen")
    ResultVO<ParkFeeModel> getParkFee(@Body GetParkFeeRequest request);

    /**
     * 缴费代扣
     */
    @POST("ParkOpen/PayOrder")
    ResultVO<PayOrderModel> payOrder(@Body PayOrderRequest request);

    /**
     * 获取会员信息(通过车牌)
     */
    @POST("ParkOpen/GetMemberInfo")
    ResultVO<MemberInfoModel> getMemberInfo(@Body GetMemberInfoRequest request);

    /**
     * 获取会员卡号(通过车牌)
     */
    @POST("ParkOpen/GetMemberCardNo")
    ResultVO<MemberCardNoModel> getMemberCardNo(@Body GetMemberCardNoRequest request);

    /**
     * 获取会员权益
     */
    @POST("ParkOpen/GetMemberRight")
    ResultVO<MemberRightModel> getMemberRight(@Body GetMemberRightRequest request);

    /**
     * 核销会员权益
     */
    @POST("ParkOpen/UseMemberRight")
    ResultVO<Void> useMemberRight(@Body UseMemberRightRequest request);

    /**
     * 获取用户绑定车牌列表
     */
    @POST("ParkOpen/GetUserBindCarList")
    ResultVO<List<String>> getUserBindCarList(@Body GetUserBindCarListRequest request);

    /**
     * 订单查询
     */
    @POST("ParkOpen/OrderQuery")
    ResultVO<OrderQueryModel> orderQuery(@Body OrderQueryRequest request);

    /**
     * 获取大悦城会员权益
     */
    @POST("DzDiscount/GetMemberRight")
    ResultVO<DzMemberRightModel> getDzMemberRight(@Body GetDzMemberRightRequest request);

    /**
     * 核销大悦城会员权益
     */
    @POST("DzDiscount/UseMemberRight")
    ResultVO<Void> useDzMemberRight(@Body UseDzMemberRightRequest request);
}