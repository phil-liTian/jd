package com.jd.mallcoo.custom.core.client.enterprisewx;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.core.client.dto.BaseResponseModel;
import com.jd.mallcoo.custom.core.client.enterprisewx.dto.CorpCustomerDto;
import com.jd.mallcoo.custom.core.client.enterprisewx.dto.GetCorpCustomerByMcUserIdRequest;
import com.jd.mallcoo.custom.core.client.enterprisewx.dto.WeComResponseModel;
import com.jd.mallcoo.custom.core.client.enterprisewx.dto.WecomSendRequest;
import com.jd.mallcoo.trace.utility.TraceInterceptor;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 11:07
 * @desc : 企业微信
 */
@RetrofitClient(baseUrl = "${enterprisewx.service.url:http://enterprisewx-service-mallcoo-cn.mp/}")
@Intercept(handler = TraceInterceptor.class)
public interface ClientEnterpriseWx {
    /**
     * 根据猫酷用户ID取企微客户信息
     * @param request
     * @return
     */
    @POST("corpCustomer/getCorpCustomerByMcUserId")
    BaseResponseModel<WeComResponseModel<CorpCustomerDto>> GetCorpCustomerByMcUserId(@Body GetCorpCustomerByMcUserIdRequest request);

    /**
     * 发送
     * @param request
     * @return
     */
    @POST("/message/send")
    BaseResponseModel<WeComResponseModel> Send(@Body WecomSendRequest request);
}
