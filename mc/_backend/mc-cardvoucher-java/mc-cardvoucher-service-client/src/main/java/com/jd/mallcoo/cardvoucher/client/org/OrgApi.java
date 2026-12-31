package com.jd.mallcoo.cardvoucher.client.org;

import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
import com.github.lianjiatech.retrofit.spring.boot.interceptor.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.retry.Retry;
import com.jd.mallcoo.cardvoucher.client.org.dto.request.*;
import com.jd.mallcoo.cardvoucher.client.org.dto.response.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.Query;

import java.util.List;

/**
 * 组织架构服务客户端
 */
@Retry(maxRetries = 0)
@RetrofitClient(baseUrl = "${auth.service.url:http://localhost:8080/}")
@Intercept(handler = TraceInterceptor.class)
public interface OrgApi {

    /**
     * 根据businessID集合获取对应节点基础信息集合
     * @param listByBusinessIds
     * @return
     */
    @GET("organization/listByBusinessIds")
    ResultVO<List<NodeInfoModel>> getNodeInfosByBusinessIDs(@Query("listByBusinessIds") List<Long> listByBusinessIds);

    /**
     * 根据nodeID集合获取对应节点基础信息集合
     * @param orgIds
     * @return
     */
    @POST("organization/listByIds")
    ResultVO<List<NodeInfoModel>> getNodeInfosByNodeIDs(@Query("orgIds") List<Long> orgIds);

    /**
     * 根据orgId获取所有上级节点信息
     * @param id
     * @return
     */
    @POST("organization/ancestors")
    ResultVO<List<NodeInfoModel>> getAncestors(@Query("id") Long id);

    /**
     * 根据businessId获取所有上级节点信息
     * @param id
     * @return
     */
    @POST("organization/ancestors/byBusinessId")
    ResultVO<List<NodeInfoModel>> getAncestorsByBusinessId(@Query("id") Long id);
}
