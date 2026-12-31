package com.jd.mallcoo.cardvoucher.client.user;

// ponytail: DTOs duplicated here vs proxy; extract to shared contract module if/when a third consumer appears.

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.cardvoucher.client.user.dto.request.NodeGetAuthStatusByOauthIDRequest;
import com.jd.mallcoo.cardvoucher.client.user.dto.request.NodeGetUserBatchRequest;
import com.jd.mallcoo.cardvoucher.client.user.dto.request.NodeUserGetRequest;
import com.jd.mallcoo.cardvoucher.client.user.dto.response.NodeUserBatchDicCModel;
import com.jd.mallcoo.cardvoucher.client.user.dto.response.NodeUserCModel;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 调用「出向兼容代理服务」（端口 8082）的 Retrofit 客户端。
 * <p>
 * 对 coupon2 而言统一使用 NodeID 形态的 DTO：coupon2 传出 NodeID，由代理服务反查转换为老 user-service 所需的 MallID 后转发。
 * 与直连老 user-service 的 {@code UserClient} 平行、方法签名一致，具体走代理还是直连由上层业务逻辑决定。
 */
@Retry(maxRetries = 0)
@RetrofitClient(baseUrl = "${outbound.proxy.baseUrl:http://localhost:8082/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientUserProxyClient {

    /**
     * 单个用户查询：经代理服务查询用户详情。
     *
     * @param request 用户查询请求（NodeID/手机号/UID/OpenID 等条件，NodeID 形态）
     * @return 用户详情响应
     */
    @POST("User/GetUser")
    ResultVO<NodeUserCModel> getUser(@Body NodeUserGetRequest request);

    /**
     * 批量用户查询：经代理服务按多个条件批量查询用户。
     *
     * @param request 批量查询请求（含多条查询项列表）
     * @return 以查询项标识为 key 的用户信息字典响应
     */
    @POST("User/GetUserBatch")
    ResultVO<NodeUserBatchDicCModel> getUserBatch(@Body NodeGetUserBatchRequest request);

    @POST("User/GetAuthStatusByOauthID")
    ResultVO<Integer> getAuthStatusByOauthID(@Body NodeGetAuthStatusByOauthIDRequest request);
}
