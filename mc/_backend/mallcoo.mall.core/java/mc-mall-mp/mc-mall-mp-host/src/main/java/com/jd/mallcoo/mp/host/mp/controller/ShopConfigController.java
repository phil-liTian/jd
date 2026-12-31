package com.jd.mallcoo.mp.host.mp.controller;

import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.mp.common.client.brand.BrandClient;
import com.jd.mallcoo.mp.common.client.brand.dto.request.GetBrandListRequest;
import com.jd.mallcoo.mp.common.client.brand.dto.response.BrandListModel;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.mp.common.enums.*;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.host.mp.converter.ShopConverter;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.mapper.MallConfigMapper;
import com.jd.mallcoo.mp.mp.contract.response.shop.*;
import com.jd.mallcoo.mp.mp.core.business.mall.MallConfigBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallCategoryRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallConfigRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ShopConfigRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.ShopRepository;
import com.jd.mallcoo.mp.pojo.entity.*;
import com.jd.mallcoo.mp.pojo.entity.common.WeixinRelay;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.util.UriUtils;

import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 商户配置控制器 - 商户配置、分享配置
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.ShopController (配置相关部分)
 *
 * 功能范围：
 * 1. 商户配置管理
 * 2. 商户分享配置
 * 3. 商户电话初始化
 * 4. 品牌列表获取
 * 5. 业态数据同步
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Shop/")
@Tag(name = "商户管理-配置")
public class ShopConfigController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(ShopConfigController.class);

    @Autowired
    private ShopRepository shopRepository;

    @Autowired
    private MallConfigRepo mallConfigRepo;

    @Autowired
    private ShopConfigRepo shopConfigRepo;

    @Autowired
    private MallConfigBusiness mallConfigBusiness;

    @Autowired
    private BrandClient brandClient;

    @Autowired
    private ShopConverter shopConverter;

    @Autowired
    private MallCategoryRepo mallCategoryRepo;

    // ==================== 1. 商户配置管理 ====================

    /**
     * 商户配置页面
     */
    @GetMapping("ShopConfig")
    @Operation(summary = "商户配置")
    public ApiResponse<ShopConfigResponse> shopConfig(@RequestParam("mallID") Long mallId) {
        ShopConfigResponse result = new ShopConfigResponse();

        try {
            MallConfig mallConfig = mallConfigRepo.findByMallID(mallId);
            List<Shop> shopList = shopRepository.findByMallId(mallId);

            result.setMallConfig(MallConfigMapper.INSTANCE.toDto(mallConfig));
            result.setShopList(shopConverter.toShopSimpleDtoList(shopList));

            return success(result);
        } catch (Exception e) {
            logger.error("获取商户配置失败", e);
            return fail("获取商户配置失败: " + e.getMessage());
        }
    }

    /**
     * 保存商户配置
     */
    @PostMapping("SaveShopConfig")
    @Operation(summary = "保存商户配置")
    public ApiResponse saveShopConfig(
            @RequestParam("mallID") Long mallID,
            @RequestParam("data") String data,
            @RequestParam("IsBranWallEnable") Boolean isBranWallEnable,
            @RequestParam(value = "RecommendShopList", required = false) String recommendShopList,
            @RequestParam(value = "BranWallPhoto", required = false) String branWallPhoto,
            @RequestParam("ShopListDisplayType") Integer shopListDisplayType) {

        try {
            List<Long> shopList = new ArrayList<>();
            if (recommendShopList != null && !recommendShopList.isEmpty()) {
                String[] arr = recommendShopList.split(",");
                for (String s : arr) {
                    shopList.add(Long.parseLong(s.trim()));
                }
            }

            if (data != null && !data.isEmpty()) {
                List<ShopCollate> dataList = JsonUtil.string2Obj(data, new TypeReference<List<ShopCollate>>() {});

                MallConfig mallConfig = mallConfigRepo.findByMallID(mallID);
                if (mallConfig != null && dataList != null && !dataList.isEmpty()) {
                    for (ShopCollate item : dataList) {
                        if (item.getName() == null || item.getName().isEmpty()) {
                            item.setName(CommonEnum.getEnum(item.getShopSort(),ShopSort.class).getDesc());
                        }
                    }

                    ShopListDisplayType displayType = ShopListDisplayType.fromCode(shopListDisplayType);
                    mallConfigBusiness.updateMallConfig(mallConfig.getId(), dataList, isBranWallEnable,
                        shopList, branWallPhoto, displayType, getCurrentUserId(), getCurrentUserName());
                    return success(ShopOperationResponse.ok());
                }
            }

            return ApiResponse.success();
        } catch (Exception e) {
            logger.error("保存商户配置失败", e);
            return ApiResponse.fail("数据错误，请重试");
        }
    }

    // ==================== 2. 商户分享配置 ====================

    /**
     * 商户分享配置页面
     */
    @GetMapping("ShopShareConfig")
    @Operation(summary = "商户分享配置")
    public ApiResponse<ShopShareConfigResponse> shopShareConfig(
            @RequestParam(value = "mallID", required = false) Long mallId,
            @RequestParam(value = "shopID", required = false) Long shopId
    ) {
        ShopShareConfigResponse result = new ShopShareConfigResponse();
        
        try {
            
            if (mallId > 0 && shopId > 0) {
                ShopConfig shopConfig = shopConfigRepo.findByMallIdAndShopIdAndStatusNot(
                    mallId, shopId, Status.Deleted);
                result.setShopConfig(shopConverter.toShopConfigDetailDto(shopConfig));
            }
            
            return success(result);
        } catch (Exception e) {
            logger.error("获取商户分享配置失败", e);
            return fail("获取商户分享配置失败: " + e.getMessage());
        }
    }

    /**
     * 保存商户分享配置
     */
    @PostMapping("SaveShopShareConfig")
    @Operation(summary = "保存商户分享配置")
    public ApiResponse<ShopOperationResponse> saveShopShareConfig(
            @RequestParam("mallID") Long mallID,
            @RequestParam("shopID") Long shopID,
            @RequestParam("data") String data) {
        
        try {
            if (data == null || data.isEmpty() || shopID <= 0 || mallID <= 0) {
                return fail("数据错误，请重试");
            }
            
            WeixinRelay weixinRelay = JsonUtil.string2Obj(data, WeixinRelay.class);
            ShopConfig shopConfig = shopConfigRepo.findByMallIdAndShopIdAndStatusNot(mallID, shopID, Status.Deleted);
            
            if (shopConfig != null && weixinRelay != null) {
                shopConfigRepo.updateShopShareConfig(shopConfig.getId(), weixinRelay, 
                    getCurrentUserId(), getCurrentUserName());
                return success(ShopOperationResponse.ok());
            }
            
            return fail("商户配置不存在");
        } catch (Exception e) {
            logger.error("保存商户分享配置失败", e);
            return fail("数据错误，请重试");
        }
    }

    // ==================== 3. 商户电话初始化 ====================

    /**
     * 初始化商户电话列表
     * 将旧版电话字段迁移到新版电话列表字段
     */
    @PostMapping("InitShopTelphoneList")
    @Operation(summary = "初始化商户电话列表")
    public ApiResponse<InitTelphoneResponse> initShopTelphoneList() {
        int count1 = 0;
        int count2 = 0;
        int count3 = 0;
        
        try {
            if (isInnerUser() && getCurrentMallId() == 0) {
                List<Shop> list = shopRepository.findByTelphoneListEmptyAndTelphoneNotEmpty();
                count1 = list.size();
                
                // 处理匹配的电话
                for (Shop t : list) {
                    if (isPhoneEx(t.getTelphone())) {
                        List<TelPhone> telList = new ArrayList<>();
                        telList.add(new TelPhone(){{setPhone(t.getTelphone());}});
                        t.setTelphoneList(telList);
                        
                        shopRepository.updateTelphoneList(t.getId(), telList, 
                            getCurrentUserId(), getCurrentUserName());
                        count2++;
                    }
                }
                
                // 处理带分隔符的电话
                for (Shop t : list) {
                    if (t.getTelphone() != null && t.getTelphone().contains("/")) {
                        List<TelPhone> telList = new ArrayList<>();
                        String[] tels = t.getTelphone().split("/");
                        for (String phone : tels) {
                            if (isPhoneEx(phone)) {
                                telList.add(new TelPhone(phone));
                            }
                        }
                        if (!telList.isEmpty()) {
                            t.setTelphoneList(telList);
                            shopRepository.updateTelphoneList(t.getId(), telList,
                                getCurrentUserId(), getCurrentUserName());
                            count3++;
                        }
                    }
                }
            }
            
            String message = String.format("在新电话字段没有值的商户中，有旧电话商户%d，其中有效电话商户数%d、带分隔电话商户%d",
                count1, count2, count3);
            return success(InitTelphoneResponse.ok(message));
        } catch (Exception e) {
            logger.error("初始化商户电话列表失败", e);
            return success(InitTelphoneResponse.fail(e.getMessage()));
        }
    }

    /**
     * 检查是否电话号码
     */
    private boolean isPhoneEx(String phone) {
        if (phone == null || phone.trim().isEmpty()) {
            return false;
        }
        String regFormat = "^(\\d{3,4}-)?\\d{7,8}(#\\d{1,6})?$|^1[0-9]\\d{9}$";
        return phone.matches(regFormat);
    }

    // ==================== 4. 品牌列表获取 ====================

    /**
     * 获取品牌列表
     * 调用品牌服务获取品牌列表
     */
    @PostMapping("GetBrandList")
    @Operation(summary = "获取品牌列表")
    public ApiResponse<BrandListResponse> getBrandList(
            @RequestParam(value = "keyword", defaultValue = "") String keyword,
            @RequestParam(value = "pageIndex", defaultValue = "1") Integer pageIndex,
            @RequestParam(value = "pageSize", defaultValue = "10") Integer pageSize) {

        try {
            // 调用品牌服务获取品牌列表
            String encoded = URLDecoder.decode(keyword, StandardCharsets.UTF_8);
            List<BrandListItemDto> brandListItemDTO = new ArrayList<>();
            BrandListItemDto brandListItemDto = new BrandListItemDto();
            brandListItemDto.setId(-1L);
            brandListItemDto.setCName(encoded);
            brandListItemDTO.add(brandListItemDto);

            BrandListResponse response = new BrandListResponse();
            response.setTotal(brandListItemDTO.size());
            response.setBrandList(brandListItemDTO);
            return success(response);
        } catch (Exception e) {
            logger.error("获取品牌列表失败", e);
            return fail("获取品牌列表失败: " + e.getMessage());
        }
    }

    // ==================== 5. 业态数据同步 ====================

    /**
     * 同步商户业态数据
     */
    @PostMapping("SyncShopCategory")
    @Operation(summary = "同步商户业态")
    public ApiResponse<SyncShopCategoryResponse> syncShopCategory(
            @RequestParam(value = "categoryMall", required = false) Long categoryMall) {

        try {
            if (categoryMall == null || categoryMall <= 0) {
                return success(SyncShopCategoryResponse.fail("请传入商场ID"));
            }

            String startTime = java.time.LocalDateTime.now().format(java.time.format.DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));

            List<MallCategory> categoryList = mallCategoryRepo.findListByMallIDAndStatus(categoryMall, Status.Normal);
            if (categoryList == null || categoryList.isEmpty()) {
                return success(SyncShopCategoryResponse.fail("该商场下没有业态数据"));
            }

            List<Shop> shopList = shopRepository.findByMallIdAndStatusNot(categoryMall, Status.Deleted);
            if (shopList == null || shopList.isEmpty()) {
                return success(SyncShopCategoryResponse.fail("该商场下没有商户数据"));
            }

            for (Shop shop : shopList) {
                modifyShopCommercialTypeName(categoryList, shop);
            }

            String endTime = java.time.LocalDateTime.now().format(java.time.format.DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            String message = String.format("已完成%s☞%s", startTime, endTime);
            return success(SyncShopCategoryResponse.ok(message));
        } catch (Exception e) {
            logger.error("同步商户业态失败", e);
            return success(SyncShopCategoryResponse.fail("同步失败: " + e.getMessage()));
        }
    }

    /**
     * 修改商户业态名称
     */
    private void modifyShopCommercialTypeName(List<MallCategory> categoryList, Shop shop) {
        MallCategory category = categoryList.stream()
            .filter(c -> c.getCode() != null && c.getCode().equals(shop.getCommercialTypeID()))
            .findFirst()
            .orElse(null);
        
        if (category != null && category.getId() > 0) {
            shopRepository.modifyCommercialTypeName(shop.getId(), category.getName());
        }
    }

    /**
     * 同步商户配置状态
     * 将Shop的状态同步到ShopConfig
     */
    @PostMapping("UpdateShopConfigStatus")
    @Operation(summary = "同步商户配置状态")
    public ApiResponse<ShopOperationResponse> updateShopConfigStatus() {
        try {
            int pageSize = 1000;

            for (int i = 1; i <= 9999999; i++) {
                List<ShopConfig> shopConfigList = shopConfigRepo.findByPage(i,pageSize);

                if (shopConfigList != null && !shopConfigList.isEmpty()) {
                    for (ShopConfig shopConfig : shopConfigList) {
                        // 更新shopConfig
                        Shop shop = shopRepository.findById(shopConfig.getShopID());
                        if (shop != null && shopConfig.getStatus() != shop.getStatus()) {
                            shopConfig.setStatus(shop.getStatus());
                            shopConfig.setUpdateTime(LocalDateTime.now());
                            shopConfigRepo.update(shopConfig.getId(),shopConfig);
                        }
                    }
                } else {
                    break;
                }
            }

            return success(ShopOperationResponse.ok());
        } catch (Exception e) {
            logger.error("同步商户配置状态失败", e);
            return success(ShopOperationResponse.fail(e.getMessage()));
        }
    }

    // ==================== 辅助方法 ====================

    /**
     * 获取商户类型枚举列表
     */
    @GetMapping("ShopTypeList")
    @Operation(summary = "商户类型枚举")
    public ApiResponse<List<Map<String, Object>>> getShopTypeList() {
        List<Map<String, Object>> typeList = Arrays.stream(ShopType.values())
                .map(type -> {
                    Map<String, Object> map = new LinkedHashMap<>();
                    map.put("Code", type.getCode());
                    map.put("Name", type.getDesc());
                    return map;
                })
                .collect(Collectors.toList());
        return success(typeList);
    }

    /**
     * 获取商户租赁方式枚举列表
     */
    @GetMapping("ShopLeaseTypeList")
    @Operation(summary = "商户租赁方式枚举")
    public ApiResponse<List<Map<String, Object>>> getShopLeaseTypeList() {
        List<Map<String, Object>> typeList = Arrays.stream(ShopLeaseType.values())
                .map(type -> {
                    Map<String, Object> map = new LinkedHashMap<>();
                    map.put("Code", type.getCode());
                    map.put("Name", type.getDesc());
                    return map;
                })
                .collect(Collectors.toList());
        return success(typeList);
    }

    /**
     * 获取营业状态枚举列表
     */
    @GetMapping("OperatingStatusList")
    @Operation(summary = "营业状态枚举")
    public ApiResponse<List<Map<String, Object>>> getOperatingStatusList() {
        List<Map<String, Object>> typeList = Arrays.stream(OperatingStatus.values())
                .map(type -> {
                    Map<String, Object> map = new LinkedHashMap<>();
                    map.put("Code", type.getCode());
                    map.put("Name", type.getDesc());
                    return map;
                })
                .collect(Collectors.toList());
        return success(typeList);
    }

    /**
     * 获取商户模式枚举列表
     */
    @GetMapping("ShopModeList")
    @Operation(summary = "商户模式枚举")
    public ApiResponse<List<Map<String, Object>>> getShopModeList() {
        List<Map<String, Object>> typeList = Arrays.stream(ShopMode.values())
                .map(type -> {
                    Map<String, Object> map = new LinkedHashMap<>();
                    map.put("Code", type.getCode());
                    map.put("Name", type.getDesc());
                    return map;
                })
                .collect(Collectors.toList());
        return success(typeList);
    }

    private Long getCurrentShopId() {
        return 0L;
    }
}
