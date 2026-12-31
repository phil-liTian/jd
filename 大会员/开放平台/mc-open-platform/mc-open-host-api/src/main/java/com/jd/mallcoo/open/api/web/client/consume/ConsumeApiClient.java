package com.jd.mallcoo.open.api.web.client.consume;

import com.jd.mallcoo.open.api.web.client.consume.request.ConsumeRequest;
import com.jd.mallcoo.open.api.web.client.consume.request.ConsumeRequestV2;
import com.jd.mallcoo.open.api.web.client.consume.response.ConsumeResultModel;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.function.Supplier;

/**
 * 消费API客户端封装
 */
@Component
public class ConsumeApiClient {

    private static final Logger logger = LoggerFactory.getLogger(ConsumeApiClient.class);

    @Resource
    private ConsumeApi consumeApi;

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

    public ConsumeResultModel consume(ConsumeRequest request) {
        ResultVO<ConsumeResultModel> result = consumeRaw(request);
        return result != null && result.data != null ? result.data : null;
    }

    /**
     * 消费数据提交，返回完整结果（含 code），供业务层区分 403/2101 等场景
     */
    public ResultVO<ConsumeResultModel> consumeRaw(ConsumeRequest request) {
        try {
            return consumeApi.consume(request);
        } catch (Exception e) {
            logger.error("consume exception", e);
            return null;
        }
    }

    public ConsumeResultModel consumeV2(ConsumeRequestV2 request) {
        ResultVO<ConsumeResultModel> result = consumeV2Raw(request);
        return result != null && result.data != null ? result.data : null;
    }

    /**
     * 消费数据提交 V2，返回完整结果（含 code）
     */
    public ResultVO<ConsumeResultModel> consumeV2Raw(ConsumeRequestV2 request) {
        try {
            return consumeApi.consumeV2(request);
        } catch (Exception e) {
            logger.error("consumeV2 exception", e);
            return null;
        }
    }
}