package com.jd.mallcoo.autoupdate.contract.client;

import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.autoupdate.contract.request.GetUpgradeClientConfigRequest;
import com.jd.mallcoo.autoupdate.contract.request.GetUpgradeUpdateCommandRequest;
import com.jd.mallcoo.autoupdate.contract.request.SetUpgradeUpdateLogRequest;
import com.jd.mallcoo.autoupdate.contract.response.dto.UpgradeClientConfigDTO;
import com.jd.mallcoo.autoupdate.contract.response.dto.UpgradeUpdateCommandDTO;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import retrofit2.http.Body;
import retrofit2.http.HeaderMap;
import retrofit2.http.POST;

import java.util.Map;

/**
 * 升级API的客户端
 *
 * @author liangjuntang
 */
@RetrofitClient(baseUrl = "${autoupdate.api.url}")
public interface AutoUpdateApi {
    /**
     * 获取升级指令
     *
     * @param headers
     * @param request
     * @return
     */
    @POST("/Upgrade/GetUpgradeUpdateCommand")
    ResultVO<UpgradeUpdateCommandDTO> getUpgradeUpdateCommand(@HeaderMap Map<String, String> headers, @Body GetUpgradeUpdateCommandRequest request);

    /**
     * 获取配置文件
     *
     * @param headers
     * @param request
     * @return
     */
    @POST("/Upgrade/GetUpgradeClientConfig")
    ResultVO<UpgradeClientConfigDTO> getUpgradeClientConfig(@HeaderMap Map<String, String> headers, @Body GetUpgradeClientConfigRequest request);

    /**
     * 记录更新日志（通知升级任务完成情况）
     *
     * @param headers
     * @param request
     * @return
     */
    @POST("/Upgrade/setUpgradeUpdateLog")
    ResultVO setUpgradeUpdateLog(@HeaderMap Map<String, String> headers, @Body SetUpgradeUpdateLogRequest request);
}
