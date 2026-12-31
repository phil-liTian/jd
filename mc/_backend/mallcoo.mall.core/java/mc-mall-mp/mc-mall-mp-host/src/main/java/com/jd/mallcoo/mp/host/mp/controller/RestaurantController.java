package com.jd.mallcoo.mp.host.mp.controller;

import com.alibaba.excel.EasyExcel;
import com.jd.mallcoo.mp.common.client.catering.CateringClient;
import com.jd.mallcoo.mp.common.client.catering.dto.request.OpenVipRequest;
import com.jd.mallcoo.mp.common.enums.CommonEnum;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.common.enums.restaurant.BookStatus;
import com.jd.mallcoo.mp.common.enums.restaurant.QueuePlatForm;
import com.jd.mallcoo.mp.common.enums.restaurant.TicketOrderStatus;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.common.utils.ModelConverter;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.model.BookExportDto;
import com.jd.mallcoo.mp.host.mp.model.TicketExportDto;
import com.jd.mallcoo.mp.mp.contract.dto.catering.*;
import com.jd.mallcoo.mp.mp.contract.request.catering.*;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.catering.*;
import com.jd.mallcoo.mp.mp.contract.response.shop.ShopSimpleDto;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.*;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallCategoryRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ShopRepo;
import com.jd.mallcoo.mp.pojo.entity.ExportExcel;
import com.jd.mallcoo.mp.pojo.entity.Shop;
import com.jd.mallcoo.mp.pojo.entity.MallCategory;
import com.jd.mallcoo.mp.pojo.entity.restaurant.*;
import com.jd.mallcoo.mp.pojo.entity.shop.ThirdPartyShopCode;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 餐饮管理 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.RestaurantController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Restaurant/")
@Tag(name = "餐饮管理")
public class RestaurantController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(RestaurantController.class);

    @Autowired
    private MallQueueConfigRepo mallQueueConfigRepo;

    @Autowired
    private MallCateringConfigRepo mallCateringConfigRepo;

    @Autowired
    private ShopQueueConfigRepo shopQueueConfigRepo;

    @Autowired
    private ShopCateringConfigRepo shopCateringConfigRepo;

    @Autowired
    private ThirdPartyShopCodeRepo thirdPartyShopCodeRepo;

    @Autowired
    private BookRepo bookRepo;

    @Autowired
    private TicketRepo ticketRepo;

    @Autowired
    private TicketLogRepo ticketLogRepo;

    @Autowired
    private ExportExcelRepo exportExcelRepo;

    @Autowired
    private MallCategoryRepo mallCategoryRepo;

    @Autowired
    private ShopRepo shopRepo;

    @Autowired
    private CateringClient cateringClient;

    // 默认排序规则
    private static final List<OrderItem> defaultOrderRules = Arrays.asList(
        createOrderItem(1, "默认排序", true),
        createOrderItem(7, "排号优先", false),
        createOrderItem(8, "订座优先", false),
        createOrderItem(10, "点菜优先", false),
        createOrderItem(2, "点赞最多", false),
        createOrderItem(3, "优惠优先", false),
        createOrderItem(4, "团购优先", false),
        createOrderItem(9, "活动优先", false),
        createOrderItem(5, "名称A~Z", false),
        createOrderItem(6, "名称Z~A", false)
    );
    
    private static OrderItem createOrderItem(int key, String name, boolean isDefault) {
        OrderItem item = new OrderItem();
        item.setKey(key);
        item.setName(name);
        item.setIsDefault(isDefault);
        item.setIsSelected(isDefault);
        return item;
    }

    // 默认人数选择
    private static final List<Integer> defaultPeopleCount = Arrays.asList(1, 2, 3, 4, 5, 6, 7, 8, 9, 10);

    /**
     * 商场餐饮配置
     *
     * @param mallID 商场ID
     * @return 配置响应
     */
    @GetMapping("MallCateringConfig")
    @CheckPermission(Permission.CATERING_CONFIG)
    @Operation(summary = "商场餐饮配置")
    public ApiResponse<MallCateringConfigResponse> mallCateringConfig(@RequestParam("mallID") Long mallID) {
        try {
            List<MallCategory> list = mallCategoryRepo.findListByMallIDAndParentIDAndStatus(mallID, 0, Status.Normal.getCode());
            
            MallQueueConfig entity = mallQueueConfigRepo.findByMallID(mallID);
            
    MallCateringConfigResponse response = new MallCateringConfigResponse();
            response.setMallID(mallID);
            response.setMallCategoryList(list);
            response.setMallQueueConfig(entity);
            response.setRules(defaultOrderRules);
            response.setViewName("MallCateringConfig");
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取商场餐饮配置失败", ex);
            return ApiResponse.fail("获取商场餐饮配置失败: " + ex.getMessage());
        }
    }

    /**
     * 保存商场餐饮配置
     *
     * @param request 保存请求
     * @return 操作结果
     */
    @PostMapping("DoMallCateringConfigEdit")
    @CheckPermission(Permission.CATERING_CONFIG)
    @Operation(summary = "保存商场餐饮配置")
    public ApiResponse<Boolean> doMallCateringConfigEdit(@RequestBody MallCateringConfigSaveRequest request) {
        boolean success = false;
        try {
            if (request != null && request.getPostData() != null) {
                MallQueueConfig model = request.getPostData();
                MallQueueConfig entity = mallQueueConfigRepo.findById(model.getId());
                
                Long userID = getCurrentUserId();
                String userName = getCurrentUserName();
                
                if (entity != null) {
                    entity.setIsQueueUp(model.getIsQueueUp());
                    entity.setQueuePlatForm(model.getQueuePlatForm());
                    entity.setIsBook(model.getIsBook());
                    entity.setIsOrderDishes(model.getIsOrderDishes());
                    entity.setUpdateTime(LocalDateTime.now());
                    entity.setUpdatorID(userID);
                    entity.setUpdator(userName);
                    entity.setOrderRules(model.getOrderRules());
                    mallQueueConfigRepo.update(entity.getId(), entity);
                    success = true;
                } else {
                    // add
                    model.setCreateTime(LocalDateTime.now());
                    model.setUpdateTime(LocalDateTime.now());
                    model.setCreator(userName);
                    model.setCreatorID(userID);
                    model.setUpdator(userName);
                    model.setUpdatorID(userID);
                    mallQueueConfigRepo.insert(model);
                    success = true;
                }
            }
        } catch (Exception ex) {
            logger.error("保存商场餐饮配置失败", ex);
            return ApiResponse.fail("操作失败，请重试！");
        }
        return ApiResponse.success(success);
    }

    /**
     * 商家排号配置列表
     *
     * @param mallID 商场ID
     * @return 列表响应
     */
    @GetMapping("ShopQueueUpConfigList")
    @CheckPermission(Permission.CATERING_VIEW)
    @Operation(summary = "商家排号配置列表")
    public ApiResponse<ShopCateringConfigListResponse> shopQueueUpConfigList(@RequestParam("mallID") Long mallID) {
        return shopCateringConfigList(mallID, 1);
    }

    /**
     * 商家订座配置列表
     *
     * @param mallID 商场ID
     * @return 列表响应
     */
    @GetMapping("ShopBookConfigList")
    @CheckPermission(Permission.CATERING_VIEW)
    @Operation(summary = "商家订座配置列表")
    public ApiResponse<ShopCateringConfigListResponse> shopBookConfigList(@RequestParam("mallID") Long mallID) {
        return shopCateringConfigList(mallID, 2);
    }

    /**
     * 商家点菜配置列表
     *
     * @param mallID 商场ID
     * @return 列表响应
     */
    @GetMapping("ShopOrderDishesConfigList")
    @CheckPermission(Permission.CATERING_VIEW)
    @Operation(summary = "商家点菜配置列表")
    public ApiResponse<ShopCateringConfigListResponse> shopOrderDishesConfigList(@RequestParam("mallID") Long mallID) {
        return shopCateringConfigList(mallID, 3);
    }

    /**
     * 商家餐饮配置列表
     */
    private ApiResponse<ShopCateringConfigListResponse> shopCateringConfigList(Long mallID, int type) {
        try {
            List<MallCategory> category = mallCategoryRepo.findListByMallIDAndParentIDAndStatus(mallID, 0, Status.Normal.getCode());
            List<MallCategory> cateringCategory = category.stream()
                .filter(m -> m.getCategoryType() != null && m.getCategoryType() == 1)
                .collect(Collectors.toList());
            
            List<CategoryOptionDto> list = new ArrayList<>();
            for (MallCategory item : cateringCategory) {
                MallCategory parent = category.stream()
                    .filter(m -> m.getCode().equals(item.getParentID()))
                    .findFirst()
                    .orElse(null);
                String parentName = parent != null ? parent.getName() : "";
                list.add(new CategoryOptionDto(item.getCode(), parentName + "_" + item.getName()));
            }
            
            ShopCateringConfigListResponse response = new ShopCateringConfigListResponse();
            response.setMallID(mallID);
            response.setCategoryOptions(list);
            response.setType(type);
            response.setViewName("ShopCateringConfigList");
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取商家餐饮配置列表失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 获取排号配置列表
     */
    @GetMapping("ShopQueueUpConfigListView")
    @CheckPermission(Permission.CATERING_VIEW)
    @Operation(summary = "获取排号配置列表")
    public ApiResponse<ShopQueueUpConfigListResponse> shopQueueUpConfigListView(@ModelAttribute ShopCateringConfigListRequest request) {
        return shopCateringConfigListView(request, 1);
    }

    /**
     * 获取订座配置列表
     */
    @GetMapping("ShopBookConfigListView")
    @CheckPermission(Permission.CATERING_VIEW)
    @Operation(summary = "获取订座配置列表")
    public ApiResponse<ShopBookConfigListResponse> shopBookConfigListView(@ModelAttribute ShopCateringConfigListRequest request) {
        return shopCateringConfigListView(request, 2);
    }

    /**
     * 获取点菜配置列表
     */
    @GetMapping("ShopOrderDishesConfigListView")
    @CheckPermission(Permission.CATERING_VIEW)
    @Operation(summary = "获取点菜配置列表")
    public ApiResponse<ShopOrderDishesConfigListResponse> shopOrderDishesConfigListView(@ModelAttribute ShopCateringConfigListRequest request) {
        return shopCateringConfigListView(request, 3);
    }

    /**
     * 商家餐饮配置列表视图
     */
    private <T extends ShopCateringConfigListResponse> ApiResponse<T> shopCateringConfigListView(ShopCateringConfigListRequest request, int businessType) {
        try {
            Long mallID = request.getMallID();
            int pageIndex = request.getPageIndex() != null ? request.getPageIndex() : 1;
            int pageSize = request.getPageSize() != null ? request.getPageSize() : 20;
            
            // 同步数据（仅在第一页时）
            if (pageIndex == 1) {
                syncShopCateringData(mallID);
            }
            
            long count = shopCateringConfigRepo.getCount(
                mallID, request.getShopName(), request.getCategoryID(),
                request.getIsBindThirdParty(), request.getIsQueueUp(), 
                request.getQueueUpQualification() != null ? request.getQueueUpQualification() : 0,
                request.getHasQueueUpBonusSetting(), request.getIsVipQueueUp(),
                request.getVipQueueUpQualification() != null ? request.getVipQueueUpQualification() : 0,
                request.getHasVipQueueUpBonusSetting(), request.getIsBook(),
                request.getBookQualification() != null ? request.getBookQualification() : 0,
                request.getHasBookBonusSetting(), request.getIsOrderDishes()
            );
            
            List<ShopCateringConfig> list = shopCateringConfigRepo.getList(
                mallID, request.getShopName(), request.getCategoryID(),
                request.getIsBindThirdParty(), request.getIsQueueUp(),
                request.getQueueUpQualification() != null ? request.getQueueUpQualification() : 0,
                request.getHasQueueUpBonusSetting(), request.getIsVipQueueUp(),
                request.getVipQueueUpQualification() != null ? request.getVipQueueUpQualification() : 0,
                request.getHasVipQueueUpBonusSetting(), request.getIsBook(),
                request.getBookQualification() != null ? request.getBookQualification() : 0,
                request.getHasBookBonusSetting(), request.getIsOrderDishes(),
                pageIndex, pageSize
            );
            
            ShopCateringConfigListResponse response;
            switch (businessType) {
                case 1:
                    response = new ShopQueueUpConfigListResponse();
                    break;
                case 2:
                    response = new ShopBookConfigListResponse();
                    break;
                case 3:
                    response = new ShopOrderDishesConfigListResponse();
                    break;
                default:
                    response = new ShopCateringConfigListResponse();
            }
            
            response.setList(list);
            response.setTotalCount(count);
            response.setPageIndex(pageIndex);
            response.setPageSize(pageSize);
            response.setTotalPages((int) Math.ceil((double) count / pageSize));
            response.setType(businessType);
            response.setViewName("ShopCateringConfigListView");
            
            return ApiResponse.success((T) response);
        } catch (Exception ex) {
            logger.error("获取商家餐饮配置列表视图失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 同步商户餐饮数据
     */
    private void syncShopCateringData(Long mallID) {
        try {
            // 获取商场排号配置
            MallQueueConfig mallQueueConfig = mallQueueConfigRepo.findByMallID(mallID);
            if (mallQueueConfig == null) {
                mallQueueConfig = new MallQueueConfig();
                mallQueueConfig.setMallID(mallID);
                mallQueueConfig.setQueuePlatForm(QueuePlatForm.MeiWeiBuYongDeng.getCode());
                mallQueueConfig.setCreateTime(LocalDateTime.now());
                mallQueueConfigRepo.insert(mallQueueConfig);
            }
            
            // 获取餐饮商户列表
            List<Shop> shopList = shopRepo.findByMallIDAndStatusNot(mallID, Status.Deleted.getCode());
            
            Map<QueuePlatForm, String> dict = new HashMap<>();
            dict.put(QueuePlatForm.MeiWeiBuYongDeng, "美味不用等");
            
            for (Shop item : shopList) {
                // 如果商户类型不是餐饮则把状态改为删除
                if (item.getShopType() == null || item.getShopType() != 2) {
                    shopCateringConfigRepo.updateStatus(mallID, item.getId(), Status.Deleted);
                    continue;
                }
                
                ShopCateringConfig model = shopCateringConfigRepo.get(mallID, item.getId());
                ThirdPartyShopCode thirdID = thirdPartyShopCodeRepo.getByShopID(
                    mallID, item.getId(), CommonEnum.getEnum(mallQueueConfig.getQueuePlatForm(),QueuePlatForm.class).getDesc()
                );
                
                if (model == null) {
                    model = new ShopCateringConfig();
                    model.setCreateTime(LocalDateTime.now());
                    model.setMallID(mallID);
                    model.setCreator("System");
                }
                
                model.setStatus(item.getStatus());
                model.setShopName(item.getName());
                model.setCategoryName(item.getCommercialTypeName() + "_" + item.getSubCommercialTypeName());
                model.setCategoryID(Long.valueOf(item.getSubCommercialTypeID()));
                model.setShopID(item.getId());
                
                if (thirdID != null) {
                    model.setThirdPartyShopID(thirdID.getThirdPartyCode());
                    model.setThirdPartyName("平台_" + dict.get(mallQueueConfig.getQueuePlatForm()));
                } else {
                    model.setThirdPartyShopID(null);
                    model.setThirdPartyName(null);
                }
                
                shopCateringConfigRepo.updateOrInsertOne(mallID, item.getId(), model);
            }
        } catch (Exception ex) {
            logger.error("同步商户餐饮数据失败", ex);
        }
    }

    /**
     * 修改状态
     */
    @PostMapping("ChangeStatus")
    @CheckPermission(Permission.CATERING_EDIT)
    @Operation(summary = "修改状态")
    public ApiResponse<CateringOperationResponse> changeStatus(@RequestBody ChangeStatusRequest request) {
        boolean success = false;
        String err = "错误，操作失败！";
        
        try {
            Long mallID = request.getMallID();
            Long shopId = request.getShopId();
            Boolean status = request.getStatus();
            Integer itemID = request.getItemID();
            
            String field = "";
            switch (itemID) {
                case 1: field = "IsQueueUp"; break;
                case 2: field = "IsVIPQueueUp"; break;
                case 3: field = "IsBook"; break;
                case 4: field = "IsOrderDishes"; break;
            }
            
            Long userID = getCurrentUserId();
            String userName = getCurrentUserName();
            LocalDateTime now = LocalDateTime.now();
            
            ShopCateringConfig config = shopCateringConfigRepo.get(mallID, shopId);
            if (config != null) {
                if (itemID == 1 || itemID == 2) {
                    config.setIsQueueUp(status);
                    config.setQueueUpUpdateTime(now);
                    config.setQueueUpUpdatorID(userID);
                    config.setQueueUpUpdator(userName);
                } else if (itemID == 3) {
                    config.setIsBook(status);
                    config.setBookUpdateTime(now);
                    config.setBookUpdatorID(userID);
                    config.setBookUpdator(userName);
                } else if (itemID == 4) {
                    config.setIsOrderDishes(status);
                    config.setOrderDishesUpdateTime(now);
                    config.setOrderDishesUpdatorID(userID);
                    config.setOrderDishesUpdator(userName);
                }
                config.setUpdateTime(now);
                config.setUpdatorID(userID);
                config.setUpdator(userName);
                shopCateringConfigRepo.update(config.getId(),config);
                success = true;
            }
        } catch (Exception ex) {
            logger.error("修改状态失败", ex);
            err = ex.getMessage();
        }
        
        return ApiResponse.success(success ? CateringOperationResponse.ok() : CateringOperationResponse.fail(err));
    }

    /**
     * 批量修改状态
     */
    @PostMapping("ChangeStatusBatch")
    @CheckPermission(Permission.CATERING_EDIT)
    @Operation(summary = "批量修改状态")
    public ApiResponse<CateringOperationResponse> changeStatusBatch(@RequestBody ChangeStatusBatchRequest request) {
        boolean success = false;
        String err = "错误，操作失败！";
        
        try {
            Long mallID = request.getMallID();
            String shopIds = request.getShopIds();
            Boolean status = request.getStatus();
            Integer itemID = request.getItemID();
            
            String field = "";
            switch (itemID) {
                case 1: field = "IsQueueUp"; break;
                case 3: field = "IsBook"; break;
                case 4: field = "IsOrderDishes"; break;
            }
            
            String[] shops = shopIds.split(",");
            List<Long> shopIDs = Arrays.stream(shops)
                .map(Long::parseLong)
                .collect(Collectors.toList());
            
            Long userID = getCurrentUserId();
            String userName = getCurrentUserName();
            LocalDateTime now = LocalDateTime.now();
            
            for (Long shopId : shopIDs) {
                ShopCateringConfig config = shopCateringConfigRepo.get(mallID, shopId);
                if (config != null) {
                    if (itemID == 1 || itemID == 2) {
                        config.setIsQueueUp(status);
                        config.setQueueUpUpdateTime(now);
                        config.setQueueUpUpdatorID(userID);
                        config.setQueueUpUpdator(userName);
                    } else if (itemID == 3) {
                        config.setIsBook(status);
                        config.setBookUpdateTime(now);
                        config.setBookUpdatorID(userID);
                        config.setBookUpdator(userName);
                    } else if (itemID == 4) {
                        config.setIsOrderDishes(status);
                        config.setOrderDishesUpdateTime(now);
                        config.setOrderDishesUpdatorID(userID);
                        config.setOrderDishesUpdator(userName);
                    }
                    config.setUpdateTime(now);
                    config.setUpdatorID(userID);
                    config.setUpdator(userName);
                    shopCateringConfigRepo.update(config.getId(),config);
                }
            }
            success = true;
        } catch (Exception ex) {
            logger.error("批量修改状态失败", ex);
            err = ex.getMessage();
        }
        
        return ApiResponse.success(success ? CateringOperationResponse.ok() : CateringOperationResponse.fail(err));
    }

    /**
     * 排号配置编辑
     */
    @GetMapping("ShopQueueUpConfigEdit")
    @CheckPermission(Permission.CATERING_EDIT)
    @Operation(summary = "排号配置编辑")
    public ApiResponse<ShopQueueUpConfigEditResponse> shopQueueUpConfigEdit(
            @RequestParam("id") Long id,
            @RequestParam("shopID") Long shopID,
            @RequestParam("mallID") Long mallID) {
        return shopCateringConfigEdit(id, shopID, mallID, 1);
    }

    /**
     * 订座配置编辑
     */
    @GetMapping("ShopBookConfigEdit")
    @CheckPermission(Permission.CATERING_EDIT)
    @Operation(summary = "订座配置编辑")
    public ApiResponse<ShopBookConfigEditResponse> shopBookConfigEdit(
            @RequestParam("id") Long id,
            @RequestParam("shopID") Long shopID,
            @RequestParam("mallID") Long mallID) {
        return shopCateringConfigEdit(id, shopID, mallID, 2);
    }

    /**
     * 商家餐饮配置编辑
     */
    private <T extends ShopCateringConfigEditResponse> ApiResponse<T> shopCateringConfigEdit(Long id, Long shopID, Long mallID, int type) {
        try {
            ShopCateringConfig model = shopCateringConfigRepo.findById(id);
            
            ShopCateringConfigEditResponse response;
            if (type == 1) {
                ShopQueueUpConfigEditResponse queueResponse = new ShopQueueUpConfigEditResponse();
                queueResponse.setDefaultPeopleCount(defaultPeopleCount);
                response = queueResponse;
            } else {
                ShopBookConfigEditResponse bookResponse = new ShopBookConfigEditResponse();
                bookResponse.setDefaultPeopleCount(defaultPeopleCount);
                response = bookResponse;
            }
            
            response.setId(id);
            response.setShopID(shopID);
            response.setMallID(mallID);
            response.setEntity(ModelConverter.convertObject(model, ShopCateringConfigEditResponse.ShopCateringConfigDto.class));
            response.setType(type);
            response.setViewName(type == 1 ? "ShopQueueUpConfigEdit" : "ShopBookConfigEdit");
            
            return ApiResponse.success((T) response);
        } catch (Exception ex) {
            logger.error("获取商家餐饮配置编辑失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 保存排号配置
     */
    @PostMapping("DoShopQueueUpConfigEdit")
    @CheckPermission(Permission.CATERING_EDIT)
    @Operation(summary = "保存排号配置")
    public ApiResponse<CateringOperationResponse> doShopQueueUpConfigEdit(@RequestBody DoShopQueueUpConfigEditRequest request) {
        return doShopCateringConfigEdit(request.getPostData(), 1);
    }

    /**
     * 保存订座配置
     */
    @PostMapping("DoShopBookConfigEdit")
    @CheckPermission(Permission.CATERING_EDIT)
    @Operation(summary = "保存订座配置")
    public ApiResponse<CateringOperationResponse> doShopBookConfigEdit(@RequestBody DoShopBookConfigEditRequest request) {
        return doShopCateringConfigEdit(request.getPostData(), 2);
    }

    /**
     * 保存商家餐饮配置
     */
    private ApiResponse<CateringOperationResponse> doShopCateringConfigEdit(ShopCateringConfig postData, int type) {
        boolean success = false;
        String err = "";
        
        try {
            ShopCateringConfig entity = shopCateringConfigRepo.findById(postData.getId());
            
            if (entity == null) {
                return ApiResponse.success(CateringOperationResponse.fail("更新的数据不存在"));
            }
            
            Long userID = getCurrentUserId();
            String userName = getCurrentUserName();
            LocalDateTime now = LocalDateTime.now();
            
            if (type == 1) {
                // 排号配置
                entity.setIsQueueUp(postData.getIsQueueUp());
                entity.setQueueUpQualification(postData.getQueueUpQualification());
                if (entity.getQueueUpQualification() != null) {
                    entity.getQueueUpQualification().setHasMobile(true);
                }
                entity.setQueueUpBonusSetting(postData.getQueueUpBonusSetting());
                entity.setQueueUpNotice(postData.getQueueUpNotice());
                entity.setQueueUpGuide(postData.getQueueUpGuide());
                entity.setQueueUnit(postData.getQueueUnit());
                entity.setIsHidePeopleNum(postData.getIsHidePeopleNum());
                entity.setLineUpPeopleCount(postData.getLineUpPeopleCount());
                
                entity.setVipQueueUnit(postData.getVipQueueUnit());
                entity.setIsVipHidePeopleNum(postData.getIsVipHidePeopleNum());
                entity.setVipLineUpPeopleCount(postData.getVipLineUpPeopleCount());
                entity.setIsVIPQueueUp(postData.getIsVIPQueueUp());
                entity.setVipQueueUpQualification(postData.getVipQueueUpQualification());
                entity.setVipQueueUpBonusSetting(postData.getVipQueueUpBonusSetting());
                entity.setVipQueueUpNotice(postData.getVipQueueUpNotice());
                entity.setVipQueueUpGuide(postData.getVipQueueUpGuide());
                if (entity.getVipQueueUpQualification() != null) {
                    entity.getVipQueueUpQualification().setHasMobile(true);
                }
                
                entity.setQueueUpUpdateTime(now);
                entity.setQueueUpUpdatorID(userID);
                entity.setQueueUpUpdator(userName);
                
                if (!postData.getIsQueueUp()) {
                    entity.setIsVIPQueueUp(false);
                }
                
                // 开启VIP
                if (entity.getIsVIPQueueUp()) {
                    OpenVipRequest openVipRequest = new OpenVipRequest();
                    openVipRequest.setMallID(entity.getMallID());
                    openVipRequest.setShopID(entity.getShopID());
                    openVipRequest.setType(1);
                    
                    ClientResponse<Void> openFlag = cateringClient.openVip(openVipRequest);
                    if (openFlag == null || openFlag.getCode() != 1) {
                        return ApiResponse.success(CateringOperationResponse.fail(
                            openFlag != null ? openFlag.getMessage() : "开启VIP失败"));
                    }
                }
            } else if (type == 2) {
                // 订座配置
                entity.setIsBook(postData.getIsBook());
                entity.setBookQualification(postData.getBookQualification());
                entity.setBookBonusSetting(postData.getBookBonusSetting());
                entity.setBookNotice(postData.getBookNotice());
                entity.setBookGuide(postData.getBookGuide());
                entity.setBookPeopleCount(postData.getBookPeopleCount());
                
                entity.setBookUpdateTime(now);
                entity.setBookUpdatorID(userID);
                entity.setBookUpdator(userName);
            }
            
            entity.setUpdateTime(now);
            entity.setUpdatorID(userID);
            entity.setUpdator(userName);
            shopCateringConfigRepo.update(entity.getId(),entity);
            success = true;
        } catch (Exception ex) {
            logger.error("保存商家餐饮配置失败", ex);
            err = ex.getMessage();
        }
        
        return ApiResponse.success(success ? CateringOperationResponse.ok() : CateringOperationResponse.fail(err));
    }

    /**
     * 订座列表
     */
    @GetMapping("BookList")
    @CheckPermission(Permission.CATERING_VIEW)
    @Operation(summary = "订座列表")
    public ApiResponse<BookListResponse> bookList(@RequestParam("mallID") Long mallID) {
        try {
            List<Shop> shop = shopRepo.findByMallIDAndStatusNot(mallID, Status.Deleted.getCode());
            
            BookListResponse response = new BookListResponse();
            response.setMallID(mallID);
            response.setShopList(shop);
            response.setViewName("BookList");
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取订座列表失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 订座列表数据
     */
    @GetMapping("BookListView")
    @CheckPermission(Permission.CATERING_VIEW)
    @Operation(summary = "订座列表数据")
    public ApiResponse<BookListViewResponse> bookListView(@ModelAttribute BookListRequest request) {
        try {
            Long mallID = request.getMallID();
            Long shopID = request.getShopID();
            String userId = request.getUserId();
            LocalDateTime startDate = request.getStartDate();
            LocalDateTime endDate = request.getEndDate();
            BookStatus status = CommonEnum.getEnum(request.getStatus(), BookStatus.class);
            int pageIndex = request.getPageIndex() != null ? request.getPageIndex() : 1;
            int pageSize = request.getPageSize() != null ? request.getPageSize() : 20;
            
            long count = bookRepo.getCount(mallID, shopID, userId, startDate, endDate, status);
            List<Book> list = bookRepo.getList(mallID, shopID, userId, startDate, endDate, status, pageIndex, pageSize, 0L);
            
            BookListViewResponse response = new BookListViewResponse();
            response.setList(ModelConverter.convertList(list,BookItemDto.class));
            response.setTotalCount(count);
            response.setPageIndex(pageIndex);
            response.setPageSize(pageSize);
            response.setViewName("BookListView");
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取订座列表数据失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 导出订座记录
     */
    @PostMapping("ExportBookRecordData")
    @CheckPermission(Permission.CATERING_VIEW)
    @Operation(summary = "导出订座记录")
    public ApiResponse<CateringOperationResponse> exportBookRecordData(@RequestBody ExportBookRecordRequest request) {
        try {
            // 异步导出Excel
            new Thread(() -> {
                try {
                    exportBookExcel(request);
                } catch (Exception ex) {
                    logger.error("导出订座记录失败", ex);
                }
            }).start();
            
            return ApiResponse.success(CateringOperationResponse.ok("稍后查看下载结果"));
        } catch (Exception ex) {
            logger.error("导出订座记录失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 导出订座Excel
     */
    private void exportBookExcel(ExportBookRecordRequest request) {
        ExportExcel exportExcel = null;
        try {
            Long mallID = request.getMallID();
            Long shopID = request.getShopID();
            String userId = request.getUserId();
            LocalDateTime startDate = request.getStartDate();
            LocalDateTime endDate = request.getEndDate();
            BookStatus status = CommonEnum.getEnum(request.getStatus(), BookStatus.class);
            
            long count = bookRepo.getCount(mallID, shopID, userId, startDate, endDate, status);
            
            if (count == 0) {
                return;
            }
            
            // 创建导出记录
            exportExcel = new ExportExcel();
            exportExcel.setUid(getCurrentUserId());
            exportExcel.setMallID(mallID);
            exportExcel.setExportType(1); // ExportExcelType.BookList = 1
            exportExcel.setFilterExp(JsonUtil.obj2String(request));
            exportExcel.setExportExcelStatus(1); // ExportExcelStatus.ExportIn = 1
            exportExcel.setExportInTime(LocalDateTime.now());
            exportExcelRepo.insert(exportExcel);
            
            final Long exportId = exportExcel.getId();
            
            // 分页导出
            int pageSize = 10000;
            int pageCount = (int) Math.ceil((double) count / pageSize);
            String title = "订座明细列表";
            String timestamp = java.time.format.DateTimeFormatter.ofPattern("yyyyMMddHHmmss").format(LocalDateTime.now());
            String fileName = title + timestamp + ".xlsx";
            java.io.File tempDir = new java.io.File(System.getProperty("java.io.tmpdir"), "export/book/" + timestamp);
            tempDir.mkdirs();
            java.io.File outputFile = new java.io.File(tempDir, fileName);
            
            java.util.List<BookExportDto> allData = new java.util.ArrayList<>();
            Long lastId = 0L;
            
            for (int i = 0; i < pageCount; i++) {
                java.util.List<Book> list = bookRepo.getList(mallID, shopID, userId, startDate, endDate, status, i + 1, pageSize, lastId);
                if (list == null || list.isEmpty()) {
                    break;
                }
                
                for (Book book : list) {
                    BookExportDto dto = new BookExportDto();
                    dto.setShopID(book.getShopID() != null ? book.getShopID().toString() : "");
                    dto.setShopName(book.getShopName());
                    dto.setShopBookID(book.getShopBookID() != null ? book.getShopBookID().toString() : "");
                    dto.setPeopleNumber(book.getPeopleNumber() != null ? book.getPeopleNumber().toString() : "");
                    dto.setBookingTime(book.getBookingTime() != null ? book.getBookingTime().toString() : "");
                    dto.setCreateTime(book.getCreateTime() != null ? book.getCreateTime().toString() : "");
                    
                    // 订单状态转换
                    String statusStr = "";
                    if (book.getStatus() != null) {
                        switch (CommonEnum.getEnum(book.getStatus(), BookStatus.class)) {
                            case Confirm: statusStr = "已确认"; break;
                            case Untreated: statusStr = "未处理"; break;
                            case Eated: statusStr = "已就餐"; break;
                            case UnEated: statusStr = "未就餐"; break;
                            case Canceled: statusStr = "已取消"; break;
                            case Reserved: statusStr = "留座"; break;
                            case Eating: statusStr = "就餐中"; break;
                            case Refused: statusStr = "商户拒绝"; break;
                            case Processing: statusStr = "未处理"; break;
                            default: statusStr = "";
                        }
                    }
                    dto.setStatus(statusStr);
                    dto.setUid(book.getUid() != null ? book.getUid().toString() : "");
                    dto.setName(book.getName());
                    dto.setPhone(book.getPhone());
                    dto.setGender(book.getGender() != null && book.getGender() == 1 ? "男" : "女");
                    allData.add(dto);
                }
                
                lastId = list.get(list.size() - 1).getId();
            }
            
            // 使用 EasyExcel 导出
            EasyExcel.write(outputFile, BookExportDto.class).sheet("订座明细").doWrite(allData);
            
            // 更新导出状态为成功
            exportExcelRepo.updateStatus(exportId, 2, null, outputFile.getAbsolutePath()); // ExportSuccess = 2
            logger.info("订座记录导出完成，导出文件: {}", outputFile.getAbsolutePath());
            
        } catch (Exception ex) {
            logger.error("导出订座Excel失败", ex);
            if (exportExcel != null && exportExcel.getId() != null) {
                exportExcelRepo.updateStatus(exportExcel.getId(), 3, ex.getMessage(), null); // Failure = 3
            }
        }
    }

    /**
     * 无权限页面
     */
    @GetMapping("NoPermission")
    @Operation(summary = "无权限页面")
    public ApiResponse<MallCateringConfigResponse> noPermission() {
        MallCateringConfigResponse response = new MallCateringConfigResponse();
        response.setViewName("NoPermission");
        return ApiResponse.success(response);
    }

    /**
     * 排号列表
     */
    @GetMapping("QueueList")
    @CheckPermission(Permission.CATERING_VIEW)
    @Operation(summary = "排号列表")
    public ApiResponse<QueueListResponse> queueList(
            @RequestParam("mallID") Long mallID,
            @RequestParam(value = "shopID", defaultValue = "0") Long shopID) {
        try {
            List<Shop> shops = shopRepo.findByMallIDAndStatusNot(mallID, Status.Deleted.getCode());
            
            QueueListResponse response = new QueueListResponse();
            response.setMallId(mallID);
            response.setShopId(shopID);
            response.setList(ModelConverter.convertList(shops, ShopSimpleDto.class));
            response.setViewName("QueueList");
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取排号列表失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 排号列表数据
     */
    @GetMapping("QueueListView")
    @CheckPermission(Permission.CATERING_VIEW)
    @Operation(summary = "排号列表数据")
    public ApiResponse<QueueListViewResponse> queueListView(@ModelAttribute QueueListRequest request) {
        try {
            Long mallID = request.getMallID();
            Long shopID = request.getShopID();
            Long userId = request.getUserId();
            LocalDateTime startDate = request.getStartDate();
            LocalDateTime endDate = request.getEndDate();
            TicketOrderStatus orderStatus =CommonEnum.getEnum(request.getOrderStatus(), TicketOrderStatus.class);;
            Integer vipStatus = request.getVipStatus();
            String mobile = request.getMobile();
            int pageIndex = request.getPageIndex() != null ? request.getPageIndex() : 1;
            int pageSize = request.getPageSize() != null ? request.getPageSize() : 20;
            
            long count = ticketRepo.getCount(mallID, shopID, userId, startDate, endDate, orderStatus, vipStatus, mobile);
            List<Ticket> list = ticketRepo.getList(mallID, shopID, userId, startDate, endDate, orderStatus,
                    vipStatus, mobile, pageIndex, pageSize,0L);
            
            QueueListViewResponse response = new QueueListViewResponse();
            response.setList(ModelConverter.convertList(list,TicketItemModel.class));
            response.setTotalCount(count);
            response.setPageIndex(pageIndex);
            response.setPageSize(pageSize);
            response.setViewName("QueueListView");
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取排号列表数据失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 排号日志查看
     */
    @GetMapping("TicketLogView")
    @Operation(summary = "排号日志查看")
    public ApiResponse<TicketLogResponse> ticketLogView(@RequestParam("tid") Long tid) {
        try {
            List<TicketLog> logList = ticketLogRepo.findByTicketID(tid);
            
            TicketLogResponse response = new TicketLogResponse();
            response.setTid(tid);
            response.setLogList(ModelConverter.convertList(logList,TicketLogItemDto.class));
            response.setViewName("TicketLogView");
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取排号日志失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 导出排号记录
     */
    @PostMapping("ExportQueueRecordData")
    @CheckPermission(Permission.CATERING_VIEW)
    @Operation(summary = "导出排号记录")
    public ApiResponse<CateringOperationResponse> exportQueueRecordData(@RequestBody ExportQueueRecordRequest request) {
        try {
            // 异步导出Excel
            new Thread(() -> {
                try {
                    exportQueueExcel(request);
                } catch (Exception ex) {
                    logger.error("导出排号记录失败", ex);
                }
            }).start();
            
            return ApiResponse.success(CateringOperationResponse.ok("稍后查看下载结果"));
        } catch (Exception ex) {
            logger.error("导出排号记录失败", ex);
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 导出排号Excel
     */
    private void exportQueueExcel(ExportQueueRecordRequest request) {
        ExportExcel exportExcel = null;
        try {
            Long mallID = request.getMallID();
            Long shopID = request.getShopID();
            LocalDateTime startDate = request.getStartDate();
            LocalDateTime endDate = request.getEndDate();
            TicketOrderStatus orderStatus =CommonEnum.getEnum(request.getOrderStatus(), TicketOrderStatus.class);;
            Integer vipStatus = request.getVipStatus();
            String mobile = request.getMobile();
            
            long count = ticketRepo.getCount(mallID, shopID, request.getUserId(), startDate, endDate, orderStatus, vipStatus, mobile);
            
            if (count == 0) {
                return;
            }
            
            // 创建导出记录
            exportExcel = new ExportExcel();
            exportExcel.setUid(getCurrentUserId());
            exportExcel.setMallID(mallID);
            exportExcel.setExportType(2); // ExportExcelType.QueueList = 2
            exportExcel.setFilterExp(JsonUtil.obj2String(request));
            exportExcel.setExportExcelStatus(1); // ExportExcelStatus.ExportIn = 1
            exportExcel.setExportInTime(LocalDateTime.now());
            exportExcelRepo.insert(exportExcel);
            
            final Long exportId = exportExcel.getId();
            
            // 分页导出
            int pageSize = 10000;
            int pageCount = (int) Math.ceil((double) count / pageSize);
            String title = "排号订单列表";
            String timestamp = java.time.format.DateTimeFormatter.ofPattern("yyyyMMddHHmmss").format(LocalDateTime.now());
            String fileName = title + timestamp + ".xlsx";
            java.io.File tempDir = new java.io.File(System.getProperty("java.io.tmpdir"), "export/queue/" + timestamp);
            tempDir.mkdirs();
            java.io.File outputFile = new java.io.File(tempDir, fileName);
            
            java.util.List<TicketExportDto> allData = new java.util.ArrayList<>();
            
            for (int i = 1; i <= pageCount; i++) {
                java.util.List<Ticket> list = ticketRepo.getList(mallID, shopID, request.getUserId(), startDate,
                        endDate, orderStatus, vipStatus, mobile, i, pageSize,0L);
                if (list == null || list.isEmpty()) {
                    break;
                }
                
                for (Ticket ticket : list) {
                    TicketExportDto dto = new TicketExportDto();
                    dto.setShopTicketID(ticket.getShopTicketID() != null ? ticket.getShopTicketID().toString() : "");
                    dto.setShopID(ticket.getShopID() != null ? ticket.getShopID().toString() : "");
                    dto.setShopName(ticket.getShopName());
                    dto.setUserID(ticket.getUserID() != null ? ticket.getUserID().toString() : "");
                    dto.setMobile(ticket.getMobile());
                    dto.setTicketDate(ticket.getTicketDate() != null ? ticket.getTicketDate().toString() : "");
                    dto.setBonus(ticket.getBonusRecord() != null && ticket.getBonusRecord().getBonus() != null ? 
                        ticket.getBonusRecord().getBonus().toString() : "");
                    TicketOrderStatus orderStatuse =CommonEnum.getEnum(request.getOrderStatus(), TicketOrderStatus.class);;
                    dto.setOrderStatus(orderStatuse.getDesc());
                    dto.setIsCancelReturnBonus(ticket.getIsCancelReturnBonus() != null && ticket.getIsCancelReturnBonus() ? "是" : "否");
                    dto.setPeopleNum(ticket.getPeopleNum() != null ? ticket.getPeopleNum().toString() : "");
                    dto.setRevertRemark(ticket.getBonusRecord() != null ? ticket.getBonusRecord().getRevertRemark() : "");
                    dto.setQueueType(ticket.getIsVipQueue() != null && ticket.getIsVipQueue() ? "VIP排号" : "普通排号");
                    allData.add(dto);
                }
            }
            
            // 使用 EasyExcel 导出
            EasyExcel.write(outputFile, TicketExportDto.class).sheet("排号订单").doWrite(allData);
            
            // 更新导出状态为成功
            exportExcelRepo.updateStatus(exportId, 2, null, outputFile.getAbsolutePath()); // ExportSuccess = 2
            logger.info("排号记录导出完成，导出文件: {}", outputFile.getAbsolutePath());
            
        } catch (Exception ex) {
            logger.error("导出排号Excel失败", ex);
            if (exportExcel != null && exportExcel.getId() != null) {
                exportExcelRepo.updateStatus(exportExcel.getId(), 3, ex.getMessage(), null); // Failure = 3
            }
        }
    }
}
