package com.jd.mallcoo.open.api.web.client.incentive;

import com.jd.mallcoo.open.api.web.client.incentive.request.GetForRelationRequest;
import com.jd.mallcoo.open.api.web.client.incentive.request.SaveForRelationRequest;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.function.Supplier;

/**
 * 满赠服务API客户端封装
 */
@Component
public class IncentiveApiClient {

    private static final Logger logger = LoggerFactory.getLogger(IncentiveApiClient.class);

    @Resource
    private IncentiveApi incentiveApi;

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

    public Void saveForRelation(SaveForRelationRequest request) {
        return execute("saveForRelation", () -> incentiveApi.saveForRelation(request));
    }

    public Boolean getForRelation(GetForRelationRequest request) {
        return execute("getForRelation", () -> incentiveApi.getForRelation(request));
    }
}