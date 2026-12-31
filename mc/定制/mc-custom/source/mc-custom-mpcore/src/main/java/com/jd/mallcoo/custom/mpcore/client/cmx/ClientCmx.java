package com.jd.mallcoo.custom.mpcore.client.cmx;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.cmx.dto.*;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.ResponseModel;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 11:07
 * @desc : 客户经理
 */
@RetrofitClient(baseUrl = "${cmx.service.url:http://cmx-service-mallcoo-cn.mp/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientCmx {

    /**
     * 商场下有效客户经理
     * @param request
     * @return
     */
    @POST("CM/Manager/GetAccountManager")
    ResponseModel<List<AccountManagerDto>> GetAccountManager(@Body GetAccountManagerRequest request);


    /**
     * 客户经理管理客户
     * @param request
     * @return
     */
    @POST("CM/Manager/GetCustomerListByManager")
    ResponseModel<List<AccountManagerRelatedCustomersDto>> GetCustomerListByManager(@Body GetCustomerListByManagerRequest request);


    /**
     * 查询用户对应的客户经理
     * @param request
     * @return
     */
    @POST("CM/Manager/GetUserManager")
    ResponseModel<AccountManagerDto> GetUserManager(@Body GetAccountManagerByUserIdRequest request);

}
