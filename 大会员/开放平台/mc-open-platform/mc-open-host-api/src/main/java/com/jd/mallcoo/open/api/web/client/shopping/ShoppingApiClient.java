package com.jd.mallcoo.open.api.web.client.shopping;

import com.jd.mallcoo.open.api.web.client.shopping.request.*;
import com.jd.mallcoo.open.api.web.client.shopping.response.*;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.List;
import java.util.function.Supplier;

/**
 * 电商服务API客户端封装
 */
@Component
public class ShoppingApiClient {

    private static final Logger logger = LoggerFactory.getLogger(ShoppingApiClient.class);

    @Resource
    private ShoppingApi shoppingApi;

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

    public List<CategoryDTO> getParentCategoryList(GetParentCategoryRequest request) {
        return execute("getParentCategoryList", () -> shoppingApi.getParentCategoryList(request));
    }

    public List<CategoryDTO> getChildrenCategoryList(GetChildrenCategoryRequest request) {
        return execute("getChildrenCategoryList", () -> shoppingApi.getChildrenCategoryList(request));
    }

    public List<ProductListDTO> getListForSumPriceLowest(GetProductListRequest request) {
        return execute("getListForSumPriceLowest", () -> shoppingApi.getListForSumPriceLowest(request));
    }

    public ProductDTO getDetailForSumPriceLowest(GetDetailRequest request) {
        return execute("getDetailForSumPriceLowest", () -> shoppingApi.getDetailForSumPriceLowest(request));
    }

    public WxShortCodeDTO getWxShortCode(GetWxShortCodeRequest request) {
        return execute("getWxShortCode", () -> shoppingApi.getWxShortCode(request));
    }

    public List<ActivityPriceDTO> getProductActivityPrice(GetActivityPriceRequest request) {
        return execute("getProductActivityPrice", () -> shoppingApi.getProductActivityPrice(request));
    }
}