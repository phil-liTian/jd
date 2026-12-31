package com.jd.mallcoo.custom.mpcore.client.content;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.McBaseResponse;
import com.jd.mallcoo.custom.mpcore.client.content.dto.GetModuleListRequest;
import com.jd.mallcoo.custom.mpcore.client.content.dto.ModuleModel;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

@RetrofitClient(baseUrl = "${content.service.url:http://content.service.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ContentClient {

    /**
     * 获取模块列表
     * @param request 请求参数
     * @return 模块列表
     */
    @POST("Module/GetModuleList")
    McBaseResponse<List<ModuleModel>> GetModuleList(@Body GetModuleListRequest request);
}