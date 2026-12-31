package com.jd.mallcoo.mp.common.client.catering;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.catering.dto.request.GetOrderRulesRequest;
import com.jd.mallcoo.mp.common.client.catering.dto.request.OpenVipRequest;
import com.jd.mallcoo.mp.common.client.catering.dto.request.GetOrderDishesStatusRequest;
import com.jd.mallcoo.mp.common.client.catering.dto.response.GetOrderRulesModel;
import com.jd.mallcoo.mp.common.client.catering.dto.response.GetOrderDishesStatusModel;
import com.jd.mallcoo.mp.common.client.catering.dto.response.ResponseModel;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 餐饮服务客户端
 * 对应 C#: Mc.Catering.Client.APIClient
 */
@RetrofitClient(baseUrl = "${catering.service.url:http://catering.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface CateringClient {

    /**
     * 获取默认订单规则
     * @param request 订单规则请求
     * @return 订单规则响应
     */
    @POST("Restaurant/GetDefaultOrderRule")
    ClientResponse<GetOrderRulesModel> getDefaultOrderRule(@Body GetOrderRulesRequest request);

    /**
     * 批量获取点菜状态
     * @param request 点菜状态请求
     * @return 点菜状态响应
     */
    @POST("Restaurant/GetOrderDishesBatch")
    ClientResponse<GetOrderDishesStatusModel> getOrderDishesBatch(@Body GetOrderDishesStatusRequest request);

    /**
     * 开通/关闭VIP排队
     * @param request VIP开通请求
     * @return 操作结果
     */
    @POST("Restaurant/OpenVip")
    ClientResponse<Void> openVip(@Body OpenVipRequest request);
}