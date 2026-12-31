package com.jd.mallcoo.custom.mpcore.client.tuan;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.McBaseResponse;
import com.jd.mallcoo.custom.mpcore.client.tuan.dto.CategoryResult;
import com.jd.mallcoo.custom.mpcore.client.tuan.dto.GetCategorysRequest;
import com.jd.mallcoo.custom.mpcore.client.tuan.dto.GetTuanListByIdsRequest;
import com.jd.mallcoo.custom.mpcore.client.tuan.dto.TuanListResult;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${tuan.service.url:http://tuan.service.mallcoo.cn/}" )
@Intercept(handler = TraceInterceptor.class)
public interface ClientTuan {
    /**
     *根据TuanIds获取团购列表
     * @param request
     * @return
     */
    @POST("Tuan/GetTuanListByIds")
    McBaseResponse<TuanListResult> GetTuanListByIds(@Body GetTuanListByIdsRequest request);

    /**
     * 团购分类
     * @return
     */
    @POST("Tuan/GetCategorys")
    McBaseResponse<List<CategoryResult>> GetCategorys(@Body GetCategorysRequest request);
}
