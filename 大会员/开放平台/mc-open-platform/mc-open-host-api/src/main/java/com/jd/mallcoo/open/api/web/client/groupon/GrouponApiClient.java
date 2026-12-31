package com.jd.mallcoo.open.api.web.client.groupon;

import com.jd.mallcoo.open.api.web.client.groupon.request.*;
import com.jd.mallcoo.open.api.web.client.groupon.response.*;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.List;
import java.util.function.Supplier;

/**
 * 团购服务API客户端封装
 */
@Component
public class GrouponApiClient {

    private static final Logger logger = LoggerFactory.getLogger(GrouponApiClient.class);

    @Resource
    private GrouponApi grouponApi;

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

    public List<GrouponCategoryDto> getCategorys(GetCategoryListRequest request) {
        return execute("getCategorys", () -> grouponApi.getCategorys(request));
    }

    public GetTuanListResponse getList(GetTuanListRequest request) {
        return execute("getList", () -> grouponApi.getList(request));
    }

    public TuanDetailModel getTuan(TuanDetailRequest request) {
        return execute("getTuan", () -> grouponApi.getTuan(request));
    }

    public Void addUserExtraBuyChance(AddUserBuyChanceRequest request) {
        return execute("addUserExtraBuyChance", () -> grouponApi.addUserExtraBuyChance(request));
    }
}