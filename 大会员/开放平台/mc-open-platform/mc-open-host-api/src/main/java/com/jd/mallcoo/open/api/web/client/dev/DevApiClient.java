package com.jd.mallcoo.open.api.web.client.dev;

import com.jd.mallcoo.open.api.web.client.dev.request.GetAppListRequest;
import com.jd.mallcoo.open.api.web.client.dev.response.AppInfo;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.List;
import java.util.function.Supplier;

/**
 * 开发者服务API客户端封装
 */
@Component
public class DevApiClient {

    private static final Logger logger = LoggerFactory.getLogger(DevApiClient.class);

    @Resource
    private DevApi devApi;

    private <T> T execute(String methodName, Supplier<ResultVO<T>> supplier) {
        try {
            ResultVO<T> result = supplier.get();
            if (result != null && result.data != null) {
                return result.data;
            } else {
                logger.info("{} failed", methodName);
                return null;
            }
        } catch (Exception e) {
            logger.error("{} exception", methodName, e);
            return null;
        }
    }

    // TODO: 2026/6/6 能不能直接读库
    public List<AppInfo> getAppList(GetAppListRequest request) {
        return execute("getAppList", () -> devApi.getAppList(request));
    }
}