package com.jd.mallcoo.open.api.web.service.shopping;

import com.jd.mallcoo.open.api.web.client.shopping.ShoppingApiClient;
import com.jd.mallcoo.open.api.web.client.shopping.request.GetActivityPriceRequest;
import com.jd.mallcoo.open.api.web.client.shopping.request.GetDetailRequest;
import com.jd.mallcoo.open.api.web.client.shopping.request.GetProductListRequest;
import com.jd.mallcoo.open.api.web.client.shopping.request.GetWxShortCodeRequest;
import com.jd.mallcoo.open.api.web.client.shopping.response.ActivityPriceDTO;
import com.jd.mallcoo.open.api.web.client.shopping.response.ProductDTO;
import com.jd.mallcoo.open.api.web.client.shopping.response.ProductListDTO;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.shopping.*;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 电商商品服务
 * Shopping Product Service
 */
@Slf4j
@Service
public class ShoppingProductService {

    @Autowired
    private ShoppingApiClient shoppingApiClient;

    /**
     * 获取商品列表
     * 单日访问量: 87次
     *
     * @param mallId 商场ID
     * @param param 查询参数
     * @return 商品列表
     */
    public APIResponse<List<GetProductListModel>> getList(Long mallId, GetProductListParam param) {
        try {
            log.info("获取商品列表开始 - MallID: {}, CategoryID: {}, PageIndex: {}, PageSize: {}",
                    mallId, param.getCategoryId(), param.getPageIndex(), param.getPageSize());

            GetProductListRequest request = new GetProductListRequest();
            request.setMallId(mallId);
            request.setCategoryId(param.getCategoryId());
            request.setPageIndex(param.getPageIndex());
            request.setPageSize(param.getPageSize());

            List<ProductListDTO> response = shoppingApiClient.getListForSumPriceLowest(request);

            if (response == null) {
                return ResponseBuilder.create(ClientCode.ERROR, "服务调用失败");
            }

            List<GetProductListModel> result = new ArrayList<>();
            result = response.stream().map(x -> {
                GetProductListModel model = new GetProductListModel();
                model.setId(x.getId());
                model.setName(x.getName());
                model.setCode(x.getCode());
                model.setMarketPrice(bigDecimalToDouble(x.getMarketPrice()));
                model.setSumPrice(bigDecimalToDouble(x.getSumPrice()));
                model.setPrice(bigDecimalToDouble(x.getPrice()));
                model.setBonus(bigDecimalToDouble(x.getBonus()));
                model.setPhoto(x.getPhoto());
                model.setPropertyValueIds(x.getPropertyValueIds());
                model.setPropertyValueNames(x.getPropertyValueNames());
                model.setSkuCode(x.getSkuCode());
                model.setHaveStock(x.getHaveStock());
                return model;
            }).collect(Collectors.toList());

            return ResponseBuilder.success(result);

        } catch (Exception ex) {
            log.error("获取商品列表异常 - MallID: {}", mallId, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }

    /**
     * 获取商品详情
     * 一年无访问量
     *
     * @param mallId 商场ID
     * @param param 查询参数
     * @return 商品详情
     */
    public APIResponse<GetProductDetailModel> getDetail(Long mallId, GetProductDetailParam param) {
        try {
            log.info("获取商品详情开始 - MallID: {}, ProductID: {}", mallId, param.getProductID());

            GetDetailRequest request = new GetDetailRequest();
            request.setMallId(mallId);
            request.setProductId(param.getProductID());

            ProductDTO response = shoppingApiClient.getDetailForSumPriceLowest(request);

            if (response == null) {
                return ResponseBuilder.create(ClientCode.DATA_IS_NULL);
            }

            GetProductDetailModel result = new GetProductDetailModel();
            result.setId(response.getId());
            result.setName(response.getName());
            result.setCode(response.getCode());
            result.setMarketPrice(bigDecimalToDouble(response.getMarketPrice()));
            result.setSumPrice(bigDecimalToDouble(response.getSumPrice()));
            result.setPrice(bigDecimalToDouble(response.getPrice()));
            result.setBonus(bigDecimalToDouble(response.getBonus()));
            result.setPhoto(response.getPhoto());
            result.setPropertyValueIds(response.getPropertyValueIds());
            result.setPropertyValueNames(response.getPropertyValueNames());
            result.setSkuCode(response.getSkuCode());
            result.setHaveStock(response.getHaveStock());
            result.setDesc(response.getDesc());

            return ResponseBuilder.success(result);

        } catch (Exception ex) {
            log.error("获取商品详情异常 - MallID: {}, ProductID: {}", mallId, param.getProductID(), ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }

    /**
     * 获取商品详情二维码(微信小程序太阳码)
     * 一年无访问量
     *
     * @param mallId 商场ID
     * @param param 查询参数
     * @return 二维码图片URL
     */
    public APIResponse<GetProductDetailQRCodeModel> getDetailQRCode(Long mallId, GetProductDetailQRCodeParam param) {
        try {
            // 参数校验
            if (StringUtils.isEmpty(param.getAppID()) ||
                    StringUtils.isEmpty(param.getPropertyValueIds()) ||
                    param.getProductID() == null || param.getProductID() < 0) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
            }

            log.info("获取商品详情二维码开始 - MallID: {}, ProductID: {}, AppID: {}, PropertyValueIds: {}",
                    mallId, param.getProductID(), param.getAppID(), param.getPropertyValueIds());

            GetWxShortCodeRequest request = new GetWxShortCodeRequest();
            request.setMallId(mallId);
            request.setProductId(param.getProductID());
            request.setAppId(param.getAppID());
            request.setChannelCode(param.getChannelCode());
            request.setPropertyValueIds(param.getPropertyValueIds());

            var response = shoppingApiClient.getWxShortCode(request);

            GetProductDetailQRCodeModel result = new GetProductDetailQRCodeModel();
            result.setImgUrl(response != null ? response.getImgUrl() : "");

            return ResponseBuilder.success(result);

        } catch (Exception ex) {
            log.error("获取商品详情二维码异常 - MallID: {}, ProductID: {}", mallId, param.getProductID(), ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }

    /**
     * 获取商品的营销活动价格
     * 一年无访问量
     *
     * @param mallId 商场ID
     * @param param 查询参数
     * @return 商品活动价格列表
     */
    public APIResponse<List<GetProductActivityPriceModel>> getActivityPrice(Long mallId, GetProductActivityPriceParam param) {
        try {
            // 参数校验
            if (param.getProductIds() == null || param.getProductIds().isEmpty()) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR);
            }

            log.info("获取商品营销活动价格开始 - MallID: {}, ProductCount: {}", mallId, param.getProductIds().size());

            GetActivityPriceRequest request = new GetActivityPriceRequest();
            request.setMallId(mallId);
            request.setProductIds(param.getProductIds());

            List<ActivityPriceDTO> response = shoppingApiClient.getProductActivityPrice(request);

            if (response == null) {
                return ResponseBuilder.create(ClientCode.ERROR, "服务调用失败");
            }

            List<GetProductActivityPriceModel> result = convertActivityPriceData(response);

            return ResponseBuilder.success(result);

        } catch (Exception ex) {
            log.error("获取商品营销活动价格异常 - MallID: " + mallId, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }

    /**
     * 转换活动价格数据
     */
    private List<GetProductActivityPriceModel> convertActivityPriceData(List<ActivityPriceDTO> list) {
        List<GetProductActivityPriceModel> data = new ArrayList<>();
        for (ActivityPriceDTO item : list) {
            GetProductActivityPriceModel info = new GetProductActivityPriceModel();
            info.setProductId(item.getProductId());

            if (item.getPriceList() != null) {
                info.setPriceList(item.getPriceList().stream().map(x -> {
                    ProductPriceModel dto = new ProductPriceModel();
                    dto.setPropertyValueIds(x.getPropertyValueIds());
                    dto.setSumPrice(bigDecimalToDouble(x.getSumPrice()));
                    dto.setBonus(bigDecimalToDouble(x.getBonus()));
                    dto.setPrice(bigDecimalToDouble(x.getPrice()));
                    dto.setType(x.getType());
                    dto.setOrlSumPrice(bigDecimalToDouble(x.getOrlSumPrice()));
                    return dto;
                }).collect(Collectors.toList()));
            } else {
                info.setPriceList(new ArrayList<>());
            }

            if (item.getJoinTypeList() != null) {
                info.setJoinTypeList(item.getJoinTypeList().stream()
                        .map(ActivityPriceDTO.PromotionTypeDTO::getPromotionType)
                        .collect(Collectors.toList()));
            } else {
                info.setJoinTypeList(new ArrayList<>());
            }

            data.add(info);
        }
        return data;
    }

    /**
     * BigDecimal转Double
     */
    private Double bigDecimalToDouble(BigDecimal value) {
        return value != null ? value.doubleValue() : null;
    }
}