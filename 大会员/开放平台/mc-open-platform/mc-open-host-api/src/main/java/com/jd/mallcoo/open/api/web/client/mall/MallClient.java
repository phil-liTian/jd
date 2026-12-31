package com.jd.mallcoo.open.api.web.client.mall;

import com.jd.mallcoo.open.api.web.client.mall.request.GetMallCateListRequest;
import com.jd.mallcoo.open.api.web.client.mall.request.GetMallCateListV2Request;
import com.jd.mallcoo.open.api.web.client.mall.request.InsertMallCateRequest;
import com.jd.mallcoo.open.api.web.client.mall.request.MallApplicationRequest;
import com.jd.mallcoo.open.api.web.client.mall.request.UpdateMallCateRequest;
import com.jd.mallcoo.open.api.web.client.mall.request.UpdateMallCategoryListRequest;
import com.jd.mallcoo.open.api.web.client.mall.response.MallApplicationResponse;
import com.jd.mallcoo.open.api.web.client.mall.response.MallCategoryModel;
import com.jd.mallcoo.open.api.web.model.mall.AddShopFieldRequest;
import com.jd.mallcoo.open.api.web.model.mall.AddShopFieldResponse;
import com.jd.mallcoo.open.api.web.model.mall.GetShopInfoRequest;
import com.jd.mallcoo.open.api.web.model.mall.GetShopListRequest;
import com.jd.mallcoo.open.api.web.model.mall.GetShopPageListRequest;
import com.jd.mallcoo.open.api.web.model.mall.MallCategoryV2Model;
import com.jd.mallcoo.open.api.web.model.mall.ShopInfoResponse;
import com.jd.mallcoo.open.api.web.model.mall.ShopModelRequest;
import com.jd.mallcoo.open.api.web.model.mall.UpdateShopFieldRequest;
import com.jd.mallcoo.open.api.web.model.mall.UpdateShopFieldResponse;
import com.jd.mallcoo.open.api.web.model.mall.UpdateShopListRequest;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.List;
import java.util.function.Supplier;

/**
 * Mall服务API客户端封装
 */
@Component
public class MallClient {

    private static final Logger logger = LoggerFactory.getLogger(MallClient.class);

    @Resource
    private MallApi mallApi;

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

    private Boolean executeVoid(String methodName, Supplier<ResultVO<Void>> supplier) {
        try {
            ResultVO<Void> result = supplier.get();
            if (result != null && result.data != null) {
                return true;
            } else {
                logger.info("{} failed", methodName);
                return false;
            }
        } catch (Exception e) {
            logger.error("{} exception", methodName, e);
            return false;
        }
    }

    public List<ShopInfoResponse> getShopList(GetShopListRequest request) {
        return execute("getShopList", () -> mallApi.getShopList(request));
    }

    public List<ShopInfoResponse> getShopPageList(GetShopPageListRequest request) {
        return execute("getShopPageList", () -> mallApi.getShopPageList(request));
    }

    public ShopInfoResponse getShopInfo(GetShopInfoRequest request) {
        return execute("getShopInfo", () -> mallApi.getShopInfo(request));
    }

    public Boolean updateShopList(UpdateShopListRequest request) {
        return executeVoid("updateShopList", () -> mallApi.updateShopList(request));
    }

    public Boolean updateShopField(ShopModelRequest request) {
        return executeVoid("updateShopField", () -> mallApi.updateShopField(request));
    }

    public AddShopFieldResponse addShopField(AddShopFieldRequest request) {
        return execute("addShopField", () -> mallApi.addShopField(request));
    }

    public UpdateShopFieldResponse updateShopFieldV2(UpdateShopFieldRequest request) {
        return execute("updateShopFieldV2", () -> mallApi.updateShopFieldV2(request));
    }

    public List<MallCategoryModel> getMallCategoryList(GetMallCateListRequest request) {
        return execute("getMallCategoryList", () -> mallApi.getMallCategoryList(request));
    }

    public List<MallCategoryV2Model> getMallCategoryListV2(GetMallCateListV2Request request) {
        return execute("getMallCategoryListV2", () -> mallApi.getMallCategoryListV2(request));
    }

    public Boolean updateMallCategoryList(UpdateMallCategoryListRequest request) {
        return executeVoid("updateMallCategoryList", () -> mallApi.updateMallCategoryList(request));
    }

    public MallCategoryV2Model insertMallCategory(InsertMallCateRequest request) {
        return execute("insertMallCategory", () -> mallApi.insertMallCategory(request));
    }

    public MallCategoryV2Model updateMallCategory(UpdateMallCateRequest request) {
        return execute("updateMallCategory", () -> mallApi.updateMallCategory(request));
    }

    /**
     * 创建商场申请工单
     * 保留 ResultVO 以便调用方判断 code==3(商场名已存在)与 message
     */
    public ResultVO<MallApplicationResponse> createMallApplication(MallApplicationRequest request) {
        try {
            return mallApi.createMallApplication(request);
        } catch (Exception e) {
            logger.error("createMallApplication exception", e);
            return null;
        }
    }
}
