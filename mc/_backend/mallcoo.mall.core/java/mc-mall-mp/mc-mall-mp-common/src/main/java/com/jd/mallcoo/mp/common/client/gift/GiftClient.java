package com.jd.mallcoo.mp.common.client.gift;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.jd.mallcoo.mp.common.client.gift.dto.request.*;
import com.jd.mallcoo.mp.common.client.gift.dto.response.*;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * 礼品服务客户端
 * 对应 C#: Mc.Gift.Client.APIClient
 */
@RetrofitClient(baseUrl = "${gift.service.url:http://gift.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface GiftClient {

    /**
     * 获取礼品列表V2
     */
    @POST("Gift/GetListV2")
    ClientResponse<List<GiftModel>> getListV2(@Body GetGiftListRequest request);

    /**
     * 获取分类列表
     */
    @POST("GiftManager/GetGiftCategoryList")
    GiftCategoryResponse<List<GiftCategoryModel>> getCategoryList(@Body GiftCategoryRequest request);

    /**
     * 保存礼品
     */
    @POST("Gift/Save")
    ClientResponse<Long> saveGift(@Body SaveGiftRequest request);

    /**
     * 更新礼品状态
     */
    @POST("Gift/UpdateStatus")
    ClientResponse<Boolean> updateGiftStatus(@Body UpdateGiftStatusRequest request);

    /**
     * 删除礼品
     */
    @POST("Gift/Delete")
    ClientResponse<Boolean> deleteGift(@Body DeleteGiftRequest request);

    /**
     * 兑换礼品
     */
    @POST("Gift/Exchange")
    ClientResponse<GiftExchangeResultModel> exchangeGift(@Body ExchangeGiftRequest request);

    /**
     * 获取礼品订单列表
     */
    @POST("Gift/GetOrderList")
    ClientResponse<GiftOrderListModel> getGiftOrderList(@Body GetGiftOrderListRequest request);

    @POST("Gift/GetTodoItemList")
    ResultVO<TodoItemsModel> getTodoItemList(@Body BaseMallIDRequest request);
}