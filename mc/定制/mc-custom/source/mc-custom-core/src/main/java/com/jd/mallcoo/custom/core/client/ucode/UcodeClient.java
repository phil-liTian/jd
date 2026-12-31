package com.jd.mallcoo.custom.core.client.ucode;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import com.jd.mallcoo.custom.core.client.ucode.dto.UcodeByIDsResponse;
import retrofit2.http.GET;
import retrofit2.http.Query;

/**
 * 唯一码服务客户端
 *
 * @author liuxiaoqing45
 */
@RetrofitClient(baseUrl = "${ucode.service.url}")
@Intercept(handler = TraceInterceptor.class)
public interface UcodeClient {

    /**
     * 根据ID批量获取唯一码
     *
     * @param ucType 唯一码类型
     * @param ids    ID列表，逗号分隔
     * @param category  分类
     * @return 唯一码映射
     */
    @GET("UniqueCode/GetUniqueCodeByIDs")
    UcodeByIDsResponse getUniqueCodeByIDs(@Query("ucType") Integer ucType,
                                          @Query("ids") String ids,
                                          @Query("category") String category);
}