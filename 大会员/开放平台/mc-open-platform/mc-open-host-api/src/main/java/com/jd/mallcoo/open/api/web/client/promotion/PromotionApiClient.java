package com.jd.mallcoo.open.api.web.client.promotion;

import com.jd.mallcoo.open.api.web.client.promotion.request.*;
import com.jd.mallcoo.open.api.web.client.promotion.response.*;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.List;
import java.util.function.Supplier;

/**
 * 促销服务API客户端封装
 */
@Component
public class PromotionApiClient {

    private static final Logger logger = LoggerFactory.getLogger(PromotionApiClient.class);

    @Resource
    private PromotionApi promotionApi;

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

    public List<PromotionModel> getList(PromotionListRequest request) {
        return execute("getList", () -> promotionApi.getList(request));
    }

    public ActListModel getActList(GetActListRequest request) {
        return execute("getActList", () -> promotionApi.getActList(request));
    }

    public PromotionModel get(PromotionRequest request) {
        return execute("get", () -> promotionApi.get(request));
    }

    public List<PromotionCategoryModel> getCategoryList(PromotionCategoryListRequest request) {
        return execute("getCategoryList", () -> promotionApi.getCategoryList(request));
    }
}