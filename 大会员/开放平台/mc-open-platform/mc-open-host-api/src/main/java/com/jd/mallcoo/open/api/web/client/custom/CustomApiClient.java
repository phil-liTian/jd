package com.jd.mallcoo.open.api.web.client.custom;

import com.jd.mallcoo.open.api.web.client.custom.request.*;
import com.jd.mallcoo.open.api.web.client.custom.response.*;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.List;
import java.util.function.Supplier;

/**
 * 定制服务API客户端封装
 */
@Component
public class CustomApiClient {

    private static final Logger logger = LoggerFactory.getLogger(CustomApiClient.class);

    @Resource
    private CustomApi customApi;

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

    public List<ShopModel> getShopList(GetShopListRequest request) {
        return execute("getShopList", () -> customApi.getShopList(request));
    }

    public Void addGateData(GateDataRequest request) {
        return execute("addGateData", () -> customApi.addGateData(request));
    }

    public Void addBodyData(BodyDataRequest request) {
        return execute("addBodyData", () -> customApi.addBodyData(request));
    }

    public Void addRunningStoreData(RunningStoreDataRequest request) {
        return execute("addRunningStoreData", () -> customApi.addRunningStoreData(request));
    }

    public MallExtensionConfigResult getMallExtensionConfig(MallExtensionConfigRequest request) {
        return execute("getMallExtensionConfig", () -> customApi.getMallExtensionConfig(request));
    }
}