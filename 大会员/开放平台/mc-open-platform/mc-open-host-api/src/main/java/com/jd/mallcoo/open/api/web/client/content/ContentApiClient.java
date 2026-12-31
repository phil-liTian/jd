package com.jd.mallcoo.open.api.web.client.content;

import com.jd.mallcoo.open.api.web.client.content.request.GetSalesDataRequest;
import com.jd.mallcoo.open.api.web.client.content.response.SalesData;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.List;
import java.util.function.Supplier;

/**
 * 内容服务API客户端封装
 */
@Component
public class ContentApiClient {

    private static final Logger logger = LoggerFactory.getLogger(ContentApiClient.class);

    @Resource
    private ContentClient contentClient;

    private<T> T execute(String methodName, Supplier<ResultVO<T>> supplier) {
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

    public List<SalesData> getSalesDataByTime(GetSalesDataRequest request) {
        return execute("getSalesDataByTime", () -> contentClient.getSalesDataByTime(request));
    }
}