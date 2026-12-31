package com.jd.mallcoo.mp.user.contract.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.mp.user.contract.clientUser.GetMallCardSettingRequest;
import com.jd.mallcoo.mp.user.contract.clientUser.GetMallCardSettingResponse;
import com.jd.mallcoo.mp.user.contract.sms.GetCrmSmsConfigRequest;
import com.jd.mallcoo.mp.user.contract.sms.GetCrmSmsConfigResponse;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import retrofit2.http.Body;
import retrofit2.http.POST;

@RetrofitClient(baseUrl = "${clientuser.service.url}", poolName = "clientuser")
public interface ClientUserApi {
    @POST("MallCardSetting/GetMallCardSetting")
    ResultVO<GetMallCardSettingResponse> getMallCardSetting(@Body GetMallCardSettingRequest request);
}
