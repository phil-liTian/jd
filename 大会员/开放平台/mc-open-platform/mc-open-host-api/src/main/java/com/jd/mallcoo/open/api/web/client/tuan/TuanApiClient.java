package com.jd.mallcoo.open.api.web.client.tuan;

import com.jd.mallcoo.open.api.web.client.tuan.request.GetShopTuanListRequest;
import com.jd.mallcoo.open.api.web.client.tuan.response.TuanListResultModel;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.function.Supplier;

/**
 * 团购服务API客户端封装
 */
@Component
public class TuanApiClient {

    private static final Logger logger = LoggerFactory.getLogger(TuanApiClient.class);

    @Resource
    private TuanApi tuanApi;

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

    public TuanListResultModel getShopTuanList(GetShopTuanListRequest request) {
        return execute("getShopTuanList", () -> tuanApi.getShopTuanList(request));
    }
}