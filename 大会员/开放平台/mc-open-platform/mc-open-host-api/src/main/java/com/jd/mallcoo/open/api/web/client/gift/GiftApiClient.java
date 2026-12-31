package com.jd.mallcoo.open.api.web.client.gift;

import com.jd.mallcoo.open.api.web.client.gift.request.*;
import com.jd.mallcoo.open.api.web.client.gift.response.*;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.List;
import java.util.function.Supplier;

/**
 * 礼品服务API客户端封装
 */
@Component
public class GiftApiClient {

    private static final Logger logger = LoggerFactory.getLogger(GiftApiClient.class);

    @Resource
    private GiftApi giftApi;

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

    public List<GiftCategoryModel> getCategoryList(GiftCategoryRequest request) {
        return execute("getCategoryList", () -> giftApi.getCategoryList(request));
    }

    public List<GiftInfoModel> getList(GiftInfoListRequest request) {
        return execute("getList", () -> giftApi.getList(request));
    }

    public GiftDetailModel get(GiftInfoDetailRequest request) {
        return execute("get", () -> giftApi.get(request));
    }

    public Void addUserPackageLimit(AddUserPackageLimitRequest request) {
        return execute("addUserPackageLimit", () -> giftApi.addUserPackageLimit(request));
    }
}