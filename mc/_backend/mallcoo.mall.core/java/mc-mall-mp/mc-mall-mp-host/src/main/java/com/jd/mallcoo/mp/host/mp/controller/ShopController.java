package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.common.client.coupon.CouponClient;
import com.jd.mallcoo.mp.common.client.clientuser.ClientUserClient;
import com.jd.mallcoo.mp.common.client.clientuser.dto.request.GetMallCardSettingRequest;
import com.jd.mallcoo.mp.common.client.clientuser.dto.response.MallCardSettingModel;
import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.DeserializationFeature;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.fasterxml.jackson.databind.SerializationFeature;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.common.enums.*;
import com.jd.mallcoo.mp.host.mp.converter.ShopConverter;
import com.jd.mallcoo.mp.mp.contract.dto.ShopConfigDTO;
import com.jd.mallcoo.mp.mp.contract.dto.ShopDTO;
import com.jd.mallcoo.mp.mp.contract.request.shop.ShopListRequest;
import com.jd.mallcoo.mp.mp.contract.request.shop.FrozenShopRequest;
import com.jd.mallcoo.mp.mp.contract.request.shop.UpdateRankRequest;
import com.jd.mallcoo.mp.mp.contract.request.shop.UpdateShopStatusRequest;
import com.jd.mallcoo.mp.mp.contract.response.mapper.MallConfigMapper;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallConfigRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallCategoryRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ShopConfigRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.ShopRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.ShopQueryCondition;
import com.jd.mallcoo.mp.mp.core.service.ShopService;
import com.jd.mallcoo.mp.pojo.entity.*;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.mp.core.business.shop.ShopBusiness;
import com.jd.mallcoo.mp.mp.core.config.WebConfig;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallFloorPlanRepo;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.shop.*;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.bson.Document;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;


import jakarta.servlet.http.HttpServletRequest;
import java.time.LocalDateTime;
import java.util.*;

/**
 * 商户控制器 - 核心商家管理
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.ShopController (核心功能部分)
 *
 * 功能范围：
 * 1. 商家列表查询
 * 2. 商家状态管理（启用/禁用/删除/冻结）
 * 3. 商家编辑保存
 * 4. 商家楼层信息编辑
 * 5. 楼层铺位数据获取
 * 6. 核销口令检查
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Shop/")
@Tag(name = "商户管理-核心")
public class ShopController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(ShopController.class);

    private final ObjectMapper objectMapper;

    public ShopController() {
        this.objectMapper = new ObjectMapper();
        this.objectMapper.configure(DeserializationFeature.FAIL_ON_UNKNOWN_PROPERTIES, false);
        this.objectMapper.configure(SerializationFeature.WRITE_DATES_AS_TIMESTAMPS, false);
    }

    @Autowired
    private MallRepository mallRepository;

    @Autowired
    private ShopRepository shopRepository;

    @Autowired
    private MallConfigRepo mallConfigRepo;

    @Autowired
    private MallCategoryRepo mallCategoryRepo;

    @Autowired
    private MallFloorPlanRepo mallFloorPlanRepo;

    @Autowired
    private ShopConfigRepo shopConfigRepo;

    @Autowired
    private ShopBusiness shopBusiness;

    @Autowired
    private ShopService shopService;

    @Autowired
    private ShopConverter shopConverter;

    @Autowired
    private ClientUserClient clientUserService;

    @Autowired
    private CouponClient couponApiClient;

    // ==================== 1. 商家列表查询 ====================

    /**
     * 商家列表页面
     *
     * @return 视图数据
     */
    @GetMapping("List")
    @Operation(summary = "商家列表")
    public ApiResponse<ShopListPageResponse> list(@RequestParam("mallID")Long mallId,@RequestParam(value = "sid" ,required = false)Long sid ) {
        ShopListPageResponse result = new ShopListPageResponse();
        
        if (isMallPlatform()) {
            Mall mall = mallRepository.findById(mallId);
            if (mall != null) {
                // 地图楼层功能暂停：列表不再返回楼层筛选数据
                // result.setFloorList(shopConverter.toFloorDtoList(mall.getFloorList()));
                result.setBlockList(shopConverter.toBlockDtoList(mall.getBlockList()));
            }

            List<MallCategory> categories = mallCategoryRepo.findListByMallIDAndParentIDAndStatus(
                mallId, 0, Status.Normal.getCode());
            result.setMallCategoryList(shopConverter.toMallCategoryDtoList(categories));
            result.setShopId(sid);
        }
        
        return success(result);
    }

    /**
     * 获取商家列表数据
     *
     * @param request 请求参数，包含分页信息和筛选条件
     * @return 分页结果，包含商家DTO列表
     */
    @GetMapping("ListView")
    @Operation(summary = "获取商家列表")
    public ApiResponse<Pager<ShopListItemDTO>> listView(@ModelAttribute ShopListRequest request) {
        try {
            // 构建排序
            String sf = request.getSf() != null ? request.getSf() : "Rank";
            String sd = request.getSd() != null ? request.getSd() : "desc";
            
            // 使用ShopQueryCondition构建查询条件
            ShopQueryCondition condition = new ShopQueryCondition();
            condition.setMallId(request.getMallid());
            condition.setShopType(request.getShopType());
            condition.setCommercialTypeId(request.getCommercialTypeID());
            condition.setStatus(request.getStatus());
            // 地图楼层功能暂停：列表不再按楼层、铺位筛选
            // condition.setFloorId(request.getFloorID());
            // condition.setDoorNo(request.getDoorNo());
            condition.setBlockId(request.getBlockID());
            condition.setShopCode(request.getShopCode());
            condition.setKeyword(request.getKeyword());
            condition.setShelfOffStatus(request.getShelfOffStatus());
            condition.setOpStatus(request.getOpStatus());
            condition.setInfoId(request.getInfoID());
            // 排序字段/方向与 C# ShopController.ListView 一致：透传 sf/sd（已默认 Rank/desc）
            condition.setSortField(sf);
            condition.setSortDirection(sd);
            condition.setPageIndex(request.getPageIndex());
            condition.setPageSize(request.getPageSize());
            
            // 分页查询
            Pager<Shop> shopPager = shopService.pageByCondition(condition);

            // 转换为DTO
            List<ShopListItemDTO> dtoList = shopConverter.toShopListItemDtoList(shopPager.getData());

            // 构建分页响应
            ShopListPager pager = new ShopListPager(
                    request.getPageIndex(),
                    request.getPageSize(),
                    shopPager.getTotalCount(),
                    dtoList
            );
            pager.setSortField(sf);
            pager.setSortDirection(sd);

            // 地图导航标志仅供列表落位链接使用，地图楼层功能暂停
            // MallConfig mallConfig = mallConfigRepo.findByMallID(getCurrentMallId());
            // if (mallConfig != null && mallConfig.getProductModuleList() != null) {
            //     boolean isBaseNavigate2 = mallConfig.getProductModuleList().stream()
            //             .anyMatch(t -> "BaseNavigate2.0".equals(t.getModuleCode()));
            //     pager.setIsBaseNavigate2(isBaseNavigate2);
            // }

            return success(pager);
        } catch (Exception e) {
            logger.error("获取商家列表失败", e);
            return fail("获取商家列表失败: " + e.getMessage());
        }
    }

    // ==================== 2. 商家状态管理 ====================

    /**
     * 修改商户状态
     */
    @PostMapping("UpdateShopStatus")
    @Operation(summary = "修改商户状态")
    public ApiResponse<ShopOperationResponse> updateShopStatus(@RequestBody UpdateShopStatusRequest request) {

        try {
            Shop shop = shopService.findByMallIdAndId(request.getMallid(), request.getShopid());
            if (shop == null) {
                return success(ShopOperationResponse.fail("参数错误，不存在此商家"));
            }

            shopService.updateStatus(request.getShopid(), request.getStatus(), getCurrentUserId(), getCurrentUserName());

            ShopConfig shopConfig = shopConfigRepo.findByShopId(shop.getId());
            if (shopConfig != null) {
                shopConfigRepo.updateStatus(shopConfig.getId(), request.getStatus(), getCurrentUserId() ,getCurrentUserName());
            }

            return success(ShopOperationResponse.ok());
        } catch (Exception e) {
            logger.error("修改商户状态失败", e);
            return success(ShopOperationResponse.fail(e.getMessage()));
        }
    }

    /**
     * 修改商户展示状态（上架/下架）
     */
    @PostMapping("UpdateShopShelfOff")
    @Operation(summary = "修改商户展示状态")
    public ApiResponse<ShopOperationResponse> updateShopShelfOff(@RequestBody UpdateShopStatusRequest request) {

        try {
            Shop shop = shopService.findByMallIdAndId(request.getMallid(), request.getShopid());
            if (shop == null) {
                return success(ShopOperationResponse.fail("参数错误，不存在此商家"));
            }

            shopService.updateShelfOff(request.getShopid(), request.getShelfOff(), getCurrentUserId(), getCurrentUserName());

            return success(ShopOperationResponse.ok());
        } catch (Exception e) {
            logger.error("修改商户展示状态失败", e);
            return success(ShopOperationResponse.fail(e.getMessage()));
        }
    }

    /**
     * 冻结/解冻商户
     */
    @PostMapping("FrozenShop")
    @Operation(summary = "冻结/解冻商户")
    public ApiResponse<ShopOperationResponse> frozenShop(@RequestBody FrozenShopRequest request) {

        Long mallid = request.getMallid() != null ? Long.parseLong(request.getMallid()) : null;
        List<String> sidStr = request.getSid();
        Integer status  = Status.Freezed.getCode();

        if (mallid == null || mallid <= 0 || sidStr == null || sidStr.isEmpty()) {
            return success(ShopOperationResponse.fail("参数异常"));
        }

        try {
            for (String shopidStr : sidStr) {
                Long shopid = Long.parseLong(shopidStr);
                shopRepository.updateStatus(shopid, status, getCurrentUserId(), getCurrentUserName());
                shopConfigRepo.updateStatus(shopid, status, getCurrentUserId(), getCurrentUserName());
            }

            return success(ShopOperationResponse.ok());
        } catch (Exception e) {
            logger.error("冻结商户失败", e);
            return success(ShopOperationResponse.fail(e.getMessage()));
        }
    }

    /**
     * 删除商户
     */
    @PostMapping("ChangeStatus")
    @Operation(summary = "删除商户")
    public ApiResponse<ShopOperationResponse> changeStatus(@RequestBody UpdateRankRequest request) {
        Shop shop = shopRepository.findById(request.getId());
        if (shop == null) {
            return success(ShopOperationResponse.fail("参数错误，不存在此商家"));
        }

        try {

            shopRepository.updateStatus(request.getId(), Status.Deleted.getCode(), getCurrentUserId(),getCurrentUserName());

            ShopConfig shopConfig = shopConfigRepo.findByShopIdAndStatusNot(request.getId(), Status.Freezed);
            if (shopConfig != null) {
                shopConfigRepo.updateStatus(shopConfig.getId(), Status.Deleted.getCode(), getCurrentUserId(),getCurrentUserName());
            }

            return success(ShopOperationResponse.ok());
        } catch (Exception e) {
            logger.error("删除商户失败", e);
            return success(ShopOperationResponse.fail(e.getMessage()));
        }
    }

    /**
     * 修改权重
     */
    @PostMapping("ChangeRank")
    @Operation(summary = "修改商户权重")
    public ApiResponse<ShopOperationResponse> changeRank(@RequestBody UpdateRankRequest request) {

        try {
            Shop shop = shopRepository.findById(request.getId());
            if (shop == null) {
                return success(ShopOperationResponse.fail("商户不存在"));
            }

            shopRepository.updateRank(request.getId(), request.getRank(), getCurrentUserId(), getCurrentUserName());
            return success(ShopOperationResponse.ok());
        } catch (Exception e) {
            logger.error("修改商户权重失败", e);
            return success(ShopOperationResponse.fail(e.getMessage()));
        }
    }

    // ==================== 3. 商家编辑保存 ====================

    /**
     * 商户编辑页面V2
     */
    @RequestMapping(value = "EditV2", method = {RequestMethod.GET, RequestMethod.POST})
    @Operation(summary = "商户编辑V2")
    public ApiResponse<ShopEditResponse> editV2(
            @RequestParam(value = "mallID", required = false) Long mallId,
            @RequestParam(value = "shopID", required = false) Long shopId) {
        ShopEditResponse result = new ShopEditResponse();

        try {
            // 如果参数为空，则从当前用户上下文获取
            if (mallId == null) {
                mallId = getCurrentMallId();
            }
            if (shopId == null) {
                shopId = getCurrentShopId();
            }

            Mall mall;
            Shop shop = new Shop();
            ShopConfig shopConfig = new ShopConfig();

            MallConfig mallConfig = mallConfigRepo.findByMallID(mallId);
            if (mallConfig != null) {
                result.setIsHaveBlock(mallConfig.getIsHaveBlock());
            } else {
                result.setIsHaveBlock(false);
            }

            String bonusRuleUrl = String.format("%sMember/MBonusRuleList?mallID=%s&groupID=1",
                getSiteDomainClientUserMP(), mallId);

            try {
                GetMallCardSettingRequest cardSettingRequest = new GetMallCardSettingRequest().setMallID(mallId);
                ResultVO<MallCardSettingModel> cardSettingResp = clientUserService.getMallCardSetting(cardSettingRequest);
                if (cardSettingResp != null) {
                    Integer crmType = cardSettingResp.data.getCRMType();
                    String crmDomain = getSiteDomainClientUserMP().replace("user", "crm");
                    if (crmType != null && crmType == 3) {
                        bonusRuleUrl = String.format("%sMember/MBonusRuleList?mallID=%s&groupID=5",
                                crmDomain, mallId);
                    } else if (crmType != null && crmType == 6) {
                        bonusRuleUrl = String.format("%sa/crm3/pointrule/consumepointrules?projectId=%s&groupID=5",
                                crmDomain, mallId);
                    }
                }
            } catch (Exception cardEx) {
                logger.warn("获取商场卡设置失败，使用默认bonusRuleUrl", cardEx);
            }
            result.setBonusRuleUrl(bonusRuleUrl);

            if (shopId == null || shopId == 0) {
                mall = mallRepository.findById(mallId);
                result.setMall(shopConverter.toMallDetailDto(mall));
            } else {
                shop = shopRepository.findById(shopId);
                mall = mallRepository.findById(mallId);
                shopConfig = shopConfigRepo.findByShopId(shopId);

                result.setShopConfig(shopConverter.toShopConfigDetailDto(shopConfig));
                result.setShop(ShopMapper.INSTANCE.toDTO(shop));
                result.setMall(shopConverter.toMallDetailDto(mall));
            }

            boolean isMallMap = false;
            if (shop != null && shop.getMallID() != null) {
                isMallMap = false;
            }
            result.setIsMallMap(isMallMap);

            List<MallCategory> categories = mallCategoryRepo.findListByMallIDAndStatus(mallId, Status.Normal);
            result.setMallCategoryList(shopConverter.toMallCategoryDtoList(categories));

            return success(result);
        } catch (Exception e) {
            logger.error("获取商户编辑页面失败", e);
            return fail("获取商户编辑页面失败: " + e.getMessage());
        }
    }

    /**
     * 商户保存
     */
    @PostMapping("DoEdit")
    @Operation(summary = "商户保存")
    public ApiResponse<ShopOperationResponse> doEdit(
            @RequestParam("formInfo") String formInfo,
            @RequestParam("isMallMap") Boolean isMallMap,
            @RequestParam("Desc") String desc) {

        try {
            // 先用 DTO 接收
            ShopDTO shopDTO = JsonUtil.string2Obj(formInfo, ShopDTO.class);
            ShopConfigDTO shopConfigDTO = JsonUtil.string2Obj(formInfo, ShopConfigDTO.class);

            // 转换为 Entity
            Shop shop = shopConverter.toEntity(shopDTO);
            ShopConfig shopConfig = shopConverter.toShopConfigEntity(shopConfigDTO);

            if (shop.getId() == null || shop.getId() == 0) {
                if (shop.getSearchNum() != null && !shop.getSearchNum().isEmpty()) {
                    Shop existing = shopRepository.findByMallIdAndSearchNumAndStatusNot(
                        shop.getMallID(), shop.getSearchNum(), Status.Deleted);
                    if (existing != null) {
                        return ApiResponse.fail("快速查询号已存在！");
                    }
                }

                shop.setStatus(Status.Normal.getCode());
                shop.setDesc(desc);
                shop.setUpdatorID(getCurrentUserId());
                shop.setUpdator(getCurrentUserName());
                shop.setUpdateTime(LocalDateTime.now());

                shopRepository.insert(shop);

                ShopConfig existingConfig = shopConfigRepo.findByMallIdAndShopId(shop.getMallID(), shop.getId());
                if (existingConfig == null) {
                    shopConfig.setShopID(shop.getId());
                    shopConfig.setMallID(shop.getMallID());
                    shopConfig.setStatus(Status.Normal.getCode());
                    shopConfig.setUpdatorID(getCurrentUserId());
                    shopConfig.setUpdator(getCurrentUserName());
                    shopConfig.setUpdateTime(LocalDateTime.now());
                    shopConfigRepo.insert(shopConfig);
                }

                return ApiResponse.success();
            } else {
                Shop existing = shopRepository.findById(shop.getId());
                if (existing != null) {
                    if (shop.getSearchNum() != null && !shop.getSearchNum().isEmpty()
                        && !shop.getSearchNum().equals(existing.getSearchNum())) {
                        Shop duplicate = shopRepository.findByMallIdAndSearchNumAndStatusNot(
                            shop.getMallID(), shop.getSearchNum(), Status.Deleted);
                        if (duplicate != null) {
                            return ApiResponse.fail("快速查询号已存在！");
                        }
                    }
                } else {
                    return ApiResponse.fail("未找到相关数据！");
                }

                shopRepository.updateShop(shop.getId(), shop, getCurrentUserId(), getCurrentUserName(), desc, isMallMap);

                ShopConfig config = shopConfigRepo.findByShopId(shop.getId());
                if (config != null) {
                    config.setPasswordForVerify(shopConfig.getPasswordForVerify());
                    config.setIsComment(shopConfig.getIsComment());
                    config.setMallID(shop.getMallID());
                    config.setUpdatorID(getCurrentUserId());
                    config.setUpdator(getCurrentUserName());
                    config.setUpdateTime(LocalDateTime.now());
                    shopConfigRepo.updateShopConfig(config.getId(), shop.getId(), config);
                } else {
                    config = new ShopConfig();
                    config.setPasswordForVerify(shopConfig.getPasswordForVerify());
                    config.setIsComment(shopConfig.getIsComment());
                    config.setMallID(shop.getMallID());
                    config.setUpdatorID(getCurrentUserId());
                    config.setUpdator(getCurrentUserName());
                    config.setUpdateTime(LocalDateTime.now());
                    config.setShopID(shop.getId());
                    shopConfigRepo.insert(config);
                }

                return ApiResponse.success();
            }
        } catch (Exception e) {
            logger.error("保存商户失败", e);
            return ApiResponse.fail(e.getMessage());
        }
    }

    // ==================== 4. 商家楼层信息编辑 ====================

    /**
     * 商户楼层信息编辑
     */
    @PostMapping("DoEditShopFloor")
    @Operation(summary = "商户楼层信息编辑")
    public ApiResponse<ShopOperationResponse> doEditShopFloor(
            @RequestParam("formInfo") String formInfo,
            @RequestParam("shopFloorInfo") String shopFloorInfo,
            @RequestParam("deleteLocInfo") String deleteLocInfo) {

        try {
            if (formInfo == null || formInfo.isEmpty()) {
                return success(ShopOperationResponse.fail("表单信息为空"));
            }

            Shop basicInfo = JsonUtil.string2Obj(formInfo, Shop.class);
            Mall mall = mallRepository.findById(basicInfo.getMallID());

            List<ShopFloor> shopFloorList = new ArrayList<>();
            if (shopFloorInfo != null && !shopFloorInfo.isEmpty()) {
                shopFloorList = JsonUtil.string2Obj(shopFloorInfo, new TypeReference<List<ShopFloor>>() {});
            }

            List<ShopFloor> deleteLocList = new ArrayList<>();
            if (deleteLocInfo != null && !deleteLocInfo.isEmpty()) {
                deleteLocList = JsonUtil.string2Obj(deleteLocInfo, new TypeReference<List<ShopFloor>>() {});
            }

            if (basicInfo.getId() != null && basicInfo.getId() > 0) {
                Shop shop = shopRepository.findById(basicInfo.getId());
                if (shop == null) {
                    return success(ShopOperationResponse.fail("商户不存在"));
                }
                
                Document oldShop = Document.parse(objectMapper.writeValueAsString(shop));
                
                if (shop.getShopFloorList() != null) {
                    deleteLocList.addAll(shop.getShopFloorList());
                }
                
                if (!shopFloorList.isEmpty()) {
                    shop.setDoorNo(shopFloorList.get(0).getDoorNo());
                    shop.setInnerLocation(new InnerLoc(shopFloorList.get(0).getInnerLocationX(), shopFloorList.get(0).getInnerLocationY()));
                    shop.setShopFloorList(shopFloorList);
                }
                
                shopRepository.updateWithAudit(shop.getId(), shop);

                if (!deleteLocList.isEmpty()) {
                    for (ShopFloor shopFloor : deleteLocList) {
                        if (shopFloor.getDelLoc() && shopFloor.getMapAreaID() != null && !shopFloor.getMapAreaID().isEmpty()) {
                        }
                    }
                }

                return success(ShopOperationResponse.ok());
            }

            return success(ShopOperationResponse.ok());
        } catch (Exception e) {
            logger.error("编辑商户楼层信息失败", e);
            return success(ShopOperationResponse.fail(e.getMessage()));
        }
    }

    // ==================== 5. 楼层铺位数据获取 ====================

    /**
     * 获取铺位/商家/车位位置数据
     */
    @PostMapping("GetFloorData")
    @Operation(summary = "获取楼层数据")
    public ApiResponse<FloorDataResponse> getFloorData(
            @RequestParam("mallID") Long mallID,
            @RequestParam("floorID") Integer floorID,
            @RequestParam(value = "dychCommercialTypeID", required = false) Integer dychCommercialTypeID) {

        FloorDataResponse result = new FloorDataResponse();

        try {
            MallFloorPlan mallFloorPlan = mallFloorPlanRepo.findByMallIdAndFloorId(mallID, floorID);

            String color = "#FFFFFF";
            Integer commercialTypeCode = dychCommercialTypeID != null ? dychCommercialTypeID : 0;
            MallCategory category = mallCategoryRepo.getByMallIDAndCode(mallID, commercialTypeCode);
            if (category != null) {
                color = category.getColor();
            }

            if (mallFloorPlan != null) {
                result.setSuccess(true);
                result.setShopList(shopConverter.toFloorShopDtoList(mallFloorPlan.getShopList()));
                // MapArea和ParkingList如果有对应的DTO需要添加转换
            } else {
                result.setSuccess(false);
            }
            result.setColor(color);

            return success(result);
        } catch (Exception e) {
            logger.error("获取楼层数据失败", e);
            result.setSuccess(false);
            return success(result);
        }
    }

    // ==================== 6. 核销口令检查 ====================

    /**
     * 检查核销口令是否重复
     */
    @PostMapping("CheckVerifyRepeatIsExist")
    @Operation(summary = "检查核销口令是否重复")
    public ApiResponse<CheckVerifyResponse> checkVerifyRepeatIsExist(
            @RequestParam("shopid") Long shopid,
            @RequestParam("mallId") Long mallId,
            @RequestParam("passwordforverify") String passwordforverify) {
        
        try {
            if (passwordforverify != null && !passwordforverify.isEmpty()) {
                ShopConfig config = shopConfigRepo.findByMallIdAndPasswordForVerifyAndShopIdNotAndStatusNot(
                    mallId, passwordforverify, shopid, Status.Deleted);
                if (config != null) {
                    return fail(("此口令已被使用"));
                }
            }
            return success(CheckVerifyResponse.ok());
        } catch (Exception e) {
            logger.error("检查核销口令失败", e);
            return fail((e.getMessage()));
        }
    }

    // ==================== 辅助方法 ====================

    private Long getCurrentShopId() {
        return 0L;
    }

    private String getSiteDomainClientUserMP() {
        String domain = WebConfig.getSiteDomainClientUserMP();
        return domain != null ? domain : "";
    }
}
