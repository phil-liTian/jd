package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.selbusiness.*;
import com.jd.mallcoo.mp.mp.contract.dto.ShopCommercial;
import com.jd.mallcoo.mp.mp.contract.dto.ShopDataModel;
import com.jd.mallcoo.mp.mp.contract.dto.ShopSelModel;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ShopRepo;
import com.jd.mallcoo.mp.pojo.entity.Shop;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.ArrayList;
import java.util.List;

/**
 * 选择商户 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.SelBusinessController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("SelBusiness/")
@Tag(name = "选择商户")
public class SelBusinessController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(SelBusinessController.class);

    @Autowired
    private ShopRepo shopRepo;

    /**
     * 首页
     *
     * @param mallId 商场ID
     * @return 首页响应
     */
    @GetMapping("Index")
    @Operation(summary = "首页")
    public ApiResponse<com.jd.mallcoo.mp.mp.contract.response.selbusiness.IndexResponse> index(@RequestParam(value = "mallId", required = false) Long mallId) {
        com.jd.mallcoo.mp.mp.contract.response.selbusiness.IndexResponse response = new com.jd.mallcoo.mp.mp.contract.response.selbusiness.IndexResponse();
        response.setViewName("Index");
        return ApiResponse.success(response);
    }

    /**
     * 获取商户数据
     * 对应 .NET: SelBusinessController.GetShopItem
     *
     * @param mallId 商场ID
     * @return 商户数据
     */
    @PostMapping("GetShopItem")
    @Operation(summary = "获取商户数据")
    public ApiResponse<ShopDataModel> getShopItem(@RequestParam("mallId") Long mallId) {
        try {
            ShopDataModel shopData = new ShopDataModel();
            List<ShopCommercial> commercialList = new ArrayList<>();
            List<ShopSelModel> shopList = new ArrayList<>();

            // 查询商场下所有正常状态的商户
            List<Shop> list = shopRepo.getShopListByMallId(mallId);

            if (list != null && !list.isEmpty()) {
                for (Shop item : list) {
                    // 处理业态（去重）
                    Long commercialTypeId = item.getCommercialTypeID() != null ? item.getCommercialTypeID().longValue() : null;
                    if (commercialTypeId != null) {
                        boolean exists = commercialList.stream()
                                .anyMatch(x -> x.getId() != null && x.getId().equals(commercialTypeId));
                        if (!exists) {
                            ShopCommercial commercial = new ShopCommercial();
                            commercial.setId(commercialTypeId);
                            commercial.setName(item.getCommercialTypeName());
                            commercialList.add(commercial);
                        }
                    }

                    // 处理商户（去重）
                    boolean shopExists = shopList.stream()
                            .anyMatch(x -> x.getId() != null && x.getId().equals(item.getId()));
                    if (!shopExists) {
                        ShopSelModel shopEn = new ShopSelModel();
                        shopEn.setId(item.getId());
                        shopEn.setName(item.getName());
                        shopEn.setLogo(item.getLogo());
                        shopEn.setTypeID(commercialTypeId);
                        shopEn.setHasPasswordForVerify(false);
                        shopList.add(shopEn);
                    }
                }
            }

            shopData.setData2(commercialList);
            shopData.setData(shopList);

            return ApiResponse.success(shopData);
        } catch (Exception ex) {
            logger.error("获取商户数据失败, mallId={}", mallId, ex);
            return ApiResponse.fail("获取商户数据失败: " + ex.getMessage());
        }
    }
}
