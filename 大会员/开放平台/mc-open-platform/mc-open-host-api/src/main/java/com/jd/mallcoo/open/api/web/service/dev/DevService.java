package com.jd.mallcoo.open.api.web.service.dev;

import com.jd.mallcoo.open.api.web.client.dev.DevApiClient;
import com.jd.mallcoo.open.api.web.client.dev.request.GetAppListRequest;
import com.jd.mallcoo.open.api.web.client.dev.response.AppInfo;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.dev.model.AppModel;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.CompletableFuture;

/**
 * 开发服务
 * 访问量很少，一年才100次左右
 */
@Slf4j
@Service
public class DevService {

    @Autowired(required = false)
    private DevApiClient devApiClient;

    /**
     * 获取应用列表
     * @param devID 开发者ID
     * @param mallID 商场ID（可选）
     * @return 应用列表
     */
    public CompletableFuture<APIResponse<List<AppModel>>> getAppList(Long devID, Long mallID) {
        return CompletableFuture.supplyAsync(() -> {
            try {
                if (devApiClient == null) {
                    log.warn("DevApiClient not configured");
                    return ResponseBuilder.create(ClientCode.ERROR, "服务未配置");
                }

                GetAppListRequest request = new GetAppListRequest();
                request.setDevID(devID);
                request.setMallID(mallID);

                List<AppInfo> response = devApiClient.getAppList(request);

                if (response == null || response.isEmpty()) {
                    return ResponseBuilder.create(ClientCode.DATA_IS_NULL);
                }

                List<AppModel> result = new ArrayList<>();
                for (AppInfo item : response) {
                    AppModel model = new AppModel();
                    model.setAppID(item.getAppID());
                    model.setAppName(item.getAppName());
                    model.setPrivateKey(item.getPrivateKey());
                    model.setPublicKey(item.getPublicKey());
                    model.setIsPerpetual(item.getIsPerpetual());
                    model.setBeginTime(item.getBeginTime());
                    model.setEndTime(item.getEndTime());
                    model.setMallID(item.getMallID());
                    model.setMallName(item.getMallName());
                    result.add(model);
                }

                return ResponseBuilder.create(ClientCode.SUCCESS, result);
            } catch (Exception ex) {
                log.error("DevService.getAppList error: ", ex);
                return ResponseBuilder.create(ClientCode.ERROR, "接口异常：" + ex.getMessage());
            }
        });
    }
}