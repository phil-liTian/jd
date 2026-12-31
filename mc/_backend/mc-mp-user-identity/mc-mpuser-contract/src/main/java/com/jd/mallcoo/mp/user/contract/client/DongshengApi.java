package com.jd.mallcoo.mp.user.contract.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.mp.user.contract.passport.DongShengQueryUserInfoRequest;
import com.jd.mallcoo.mp.user.contract.passport.dto.DongShengQueryUserInfoResponse;
import com.jd.mallcoo.mp.user.contract.passport.dto.DongShengUserDTO;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${dongsheng.service.url}", poolName = "dongsheng")
public interface DongshengApi {

    @POST("dsipms/permission/screen/member/findByMobile")
    DongShengQueryUserInfoResponse<DongShengUserDTO> queryUserInfo(@Body DongShengQueryUserInfoRequest request);
}
