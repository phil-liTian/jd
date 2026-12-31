package com.jd.mallcoo.custom.mpcore.client.enterprisewx;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.enterprisewx.dto.*;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.ResponseModel;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 11:07
 * @desc : 企业微信
 */
@RetrofitClient(baseUrl = "${enterprisewx.service.url:http://enterprisewx-service-mallcoo-cn.mp/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientEnterpriseWx {

    /**
     * 企微客户经理信息
     * @param request
     * @return
     */
    @POST("corpUser/getList")
    ResponseModel<WeComResponseModel<List<CorpUserDto>>> GetCorpUserList(@Body GetCorpUserListRequest request);


    /**
     * 根据客户经理查询企微客户信息
     * @param request
     * @return
     */
    @POST("corpCustomer/batch/getCorpCustomerByUserId")
    ResponseModel<WeComResponseModel<GetCorpCustomerListResponse>> GetCorpCustomerList(@Body GetCorpCustomerListRequest request);
}
