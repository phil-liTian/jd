package com.jd.mallcoo.mall.client.api;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.mall.client.request.AuditingOrderCountRequest;
import com.jd.mallcoo.mall.client.request.BaseMallIDRequest;
import com.jd.mallcoo.mall.client.response.AuditingOrderCountModel;
import com.jd.mallcoo.mall.client.response.TodoItemsModel;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${gift.service.url}", poolName = "tuan")
public interface GiftServiceApi {

    @POST("Gift/GetTodoItemList")
    ResultVO<TodoItemsModel> getTodoItemList(@Body BaseMallIDRequest request);
}
