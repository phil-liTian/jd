package com.jd.mallcoo.crm.mp.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.crm.usercenter.contract.ChangeMobileUserCenterRequest;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 用户中心相关接口
 *
 * @author yuanchengman
 * @date 2021-08-30
 */
@RetrofitClient(baseUrl = "${usercenter.api.host}")
public interface UserCenterApi {
    /**
     * 修改用户中心用户手机号
     *
     * @param request
     * @return
     */
    @POST("LocalCRM/ChangeOnlineUserMobile")
    ResultVO changeUserMobile(@Body ChangeMobileUserCenterRequest request);
}
