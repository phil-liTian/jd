package com.jd.mallcoo.mp.host.mp.controller.areas;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.client.fun.FunClient;
import com.jd.mallcoo.mp.common.client.fun.dto.response.LotteryInfoModel;
import com.jd.mallcoo.mp.common.client.gift.GiftClient;
import com.jd.mallcoo.mp.common.client.gift.dto.request.GetGiftListRequest;
import com.jd.mallcoo.mp.common.client.lottery.LotteryClient;
import com.jd.mallcoo.mp.common.client.lottery.dto.request.GetBasicInfoLotteryRequest;
import com.jd.mallcoo.mp.common.client.lottery.dto.response.BasicInfoLotteryResponse;
import com.jd.mallcoo.mp.common.client.lottery.dto.response.LotteryBasicInfoModel;
import com.jd.mallcoo.mp.common.client.mall.MallClient;
import com.jd.mallcoo.mp.common.client.shopping.ShoppingClient;
import com.jd.mallcoo.mp.common.client.shoppingmall.dto.request.MallShopRequest;
import com.jd.mallcoo.mp.common.client.shoppingmall.dto.request.ProductChannelRequest;
import com.jd.mallcoo.mp.common.client.shoppingmall.dto.request.ShoppingProductRequest;
import com.jd.mallcoo.mp.common.client.shoppingmall.dto.response.*;
import com.jd.mallcoo.mp.common.client.shoppingmall.dto.response.MallShopResponse;
import com.jd.mallcoo.mp.common.client.tuan.TuanClient;
import com.jd.mallcoo.mp.common.client.tuan.dto.request.GetTuanListRequest;
import com.jd.mallcoo.mp.common.client.mall.dto.request.*;
import com.jd.mallcoo.mp.common.client.mall.dto.response.*;
import com.jd.mallcoo.mp.common.client.tuan.dto.response.CategoryModel;
import com.jd.mallcoo.mp.common.client.tuan.dto.response.TuanItemModel;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.mp.common.enums.CommonEnum;
import com.jd.mallcoo.mp.common.enums.common.MSysfunctionList;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.host.mp.dto.TuanModel;
import com.jd.mallcoo.mp.host.mp.contract.base.BasePageModel;
import com.jd.mallcoo.mp.host.mp.contract.base.SysfunctionPageModel;
import com.jd.mallcoo.mp.host.mp.contract.model.SysfunctionMpModel;
import com.jd.mallcoo.mp.host.mp.contract.request.sysfunction.SysfunctionListViewRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.sysfunction.SysfunctionRequest;
import com.jd.mallcoo.mp.host.mp.controller.BaseController;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PromotionRepo;
import com.jd.mallcoo.mp.mp.contract.dto.SysfuncCategoryVM;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.user.PromotionDTO;
import com.jd.mallcoo.mp.mp.contract.response.user.PromotionMapper;
import com.jd.mallcoo.mp.mp.core.business.SysfuncBusiness;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionUsedForType;
import com.jd.mallcoo.mp.common.utils.ModelConverter;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ShopRepo;
import com.jd.mallcoo.mp.pojo.dto.SysfunctionResDTO;
import com.jd.mallcoo.mp.pojo.dto.SysfunctionResMapper;
import com.jd.mallcoo.mp.pojo.entity.Shop;
import com.jd.mallcoo.mp.pojo.entity.promotion.Promotion;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 系统功能 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.SysfunctionController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Sysfunction/")
@Tag(name = "系统功能")
public class SysfunctionController extends BaseController {

    @Autowired
    private PromotionRepo promotionRepo;

    @Autowired
    private ShopRepo shopRepository;

    @Autowired
    private SysfuncBusiness sysfuncBusiness;

    @Autowired
    private MallClient mallClient;

    @Autowired
    private GiftClient giftClient;

    @Autowired
    private LotteryClient lotteryClient;

    @Autowired
    private TuanClient tuanClient;

    @Autowired
    private FunClient funClient;

    @Autowired
    private ShoppingClient shoppingClient;

    /**
     * 通用系统功能
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("CommonSysfunction")
    @Operation(summary = "通用系统功能")
    public ApiResponse<List<SysFuncOptionModel>> commonSysfunction(@RequestBody SysfunctionRequest request) {
        GetSysFuncOptionListRequest req = new GetSysFuncOptionListRequest();
        req.setMallID(request.getMallID());
        var res = mallClient.getSysFuncOptionList(req);
        if (res != null && res.data != null) {
            return ApiResponse.success(res.data );
        }
        return ApiResponse.success(new ArrayList<>());
    }

    /**
     * 保存系统功能
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("UpdateSysfunctionRes")
    @Operation(summary = "保存系统功能")
    public ApiResponse<List<Long>> updateSysfunctionRes(@RequestBody SysfunctionRequest request) {
        try {
            UpdateSysfunctionResRequest req = new UpdateSysfunctionResRequest();
            req.setUpdateList(request.getUpdateList());
            var res = mallClient.updateSysfunctionRes(req);
            if (res != null && res.code == 1 && res.data != null) {
                return ApiResponse.success(res.data);
            }
            return ApiResponse.fail(res != null ? res.msg : "更新失败");
        } catch (Exception ex) {
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 获取系统功能资源列表
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("GetSysfunctionResList")
    @Operation(summary = "获取系统功能资源列表")
    public ApiResponse<List<SysfunctionResDTO>> getSysfunctionResList(@RequestBody SysfunctionRequest request) {
        try {
            GetSysfunctionResListRequest req = new GetSysfunctionResListRequest();
            req.setResIDList(request.getResIDList());
            var res = mallClient.getSysfunctionResList(req);
            
            if (res != null && res.code == 1 && res.data != null) {
                // 使用Mapper转换为DTO
                List<SysfunctionResDTO> dtoList = SysfunctionResMapper.INSTANCE.toDTOList(res.data);
                return ApiResponse.success(dtoList);
            } else {
                return ApiResponse.fail(res != null ? res.msg : "获取失败");
            }
        } catch (Exception ex) {
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 获取分类数据
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("GetSysfuncCategoryList")
    @Operation(summary = "获取分类数据")
    public ApiResponse<List<SysfuncCategoryVM>> getSysfuncCategoryList(@RequestBody SysfunctionRequest request) {
        try {
            List<SysfuncCategoryVM> list = sysfuncBusiness.getSysfuncCategoryList(
                    request.getMallID(),
                    CommonEnum.getEnum(request.getMSysfunction(),MSysfunctionList.class)
            );
            logger.info("分类数据:{}", JsonUtil.obj2String(list));
            return ApiResponse.success(list);
        } catch (Exception ex) {
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 系统功能数据列表
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("SysfunctionListView")
    @Operation(summary = "系统功能数据列表")
    public ApiResponse<BasePageModel<Object>> sysfunctionListView( @RequestBody SysfunctionListViewRequest request) {
        MSysfunctionList type = CommonEnum.getEnum(request.getType(), MSysfunctionList.class);

        switch (type) {
            case ActivityDetail: // 活动
                return getPromotionList(request, PromotionUsedForType.Activity);
            case PromotionDetail: // 优惠
                return getPromotionList(request, PromotionUsedForType.Promotion);
            case MallGrouponDetail: // 团购
                return getTuanList(request);
            case ShopDetail: // 商户
                return getShopList(request, null);
            case CinemaDetail: // 影院
                return getShopList(request, 1); // ShopType.Cinema = 1
            case LotteryDZP: // 抽奖--大转
                return getLotteryList(request, 4); // LotteryType.DZP = 4
            case LotteryGGL: // 刮刮
                return getLotteryList(request, 1); // LotteryType.GGL = 1
            case LotteryLHJ: // 老虎
                return getLotteryList(request, 3); // LotteryType.LHJ = 3
            case LotteryYYY: // 摇一
                return getLotteryList(request, 2); // LotteryType.YYY = 2
            case ContentDetail: // 内容
                // 内容详情暂不实现
                break;
            case GiftDetail: // 礼品详情
                return getGiftList(request);
            case ProductDetail: // 商品详情
                return getShoppingProductList(request);
            default:
                break;
        }

        return ApiResponse.fail("该类型不存在");
    }

    /**
     * 系统功能数据列表
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("SysfunctionList")
    @Operation(summary = "系统功能数据列表")
    public ApiResponse<SysfunctionPageModel<Object>> sysfunctionList( @RequestBody SysfunctionListViewRequest request) {
        MSysfunctionList type = CommonEnum.getEnum(request.getType(), MSysfunctionList.class);

        switch (type) {
            case ActivityDetail: // 活动
                return toSysfunctionPage(getPromotionList(request, PromotionUsedForType.Activity));
            case PromotionDetail: // 优惠
                return toSysfunctionPage(getPromotionList(request, PromotionUsedForType.Promotion));
            case MallGrouponDetail: // 团购
                return toSysfunctionPage(getTuanList(request));
            case ShopDetail: // 商户
                return toSysfunctionPage(getShopList(request, null));
            case CinemaDetail: // 影院
                return toSysfunctionPage(getShopList(request, 1)); // ShopType.Cinema = 1
            case LotteryDZP: // 抽奖--大转
                return toSysfunctionPage(getLotteryList(request, 4)); // LotteryType.DZP = 4
            case LotteryGGL: // 刮刮
                return toSysfunctionPage(getLotteryList(request, 1)); // LotteryType.GGL = 1
            case LotteryLHJ: // 老虎
                return toSysfunctionPage(getLotteryList(request, 3)); // LotteryType.LHJ = 3
            case LotteryYYY: // 摇一
                return toSysfunctionPage(getLotteryList(request, 2)); // LotteryType.YYY = 2
            case ContentDetail: // 内容
                // 内容详情暂不实现
                break;
            case GiftDetail: // 礼品详情
                return toSysfunctionPage(getGiftList(request));
            case ProductDetail: // 商品详情
                return toSysfunctionPage(getShoppingProductList(request));
            default:
                break;
        }

        return ApiResponse.fail("该类型不存在");
    }

    /**
     * 将 BasePageModel 响应转换为 SysfunctionPageModel 响应（对齐 C# 返回结构）
     */
    private ApiResponse<SysfunctionPageModel<Object>> toSysfunctionPage(ApiResponse<BasePageModel<Object>> source) {
        if (source.getData() == null) {
            return ApiResponse.fail(source.getMessage());
        }
        SysfunctionPageModel<Object> page = new SysfunctionPageModel<>();
        page.setDataList(source.getData().getItems());
        page.setTotalCount(source.getData().getTotalCount());
        return ApiResponse.success(page);
    }


    /**
     * 获取系统功能URL
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("GetSysfunctionUrl")
    @Operation(summary = "获取系统功能URL")
    public ApiResponse<SysfunctionModel> getSysfunctionUrl(@RequestBody SysfunctionRequest request) {
        GetSysfunctionUrlRequest req = new GetSysfunctionUrlRequest();
        req.setMallID(request.getMallID());
        req.setFuncCode(request.getResID() != null ? request.getResID().toString() : null);
        var res = mallClient.getSysfunctionUrl(req);
        if (res != null && res.code == 1 && res.data != null) {
            return ApiResponse.success(res.data);
        }
        return ApiResponse.fail(res != null ? res.msg : "获取URL失败");
    }

    /**
     * 根据对象获取系统功能URL
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("GetSysfunctionUrlByObj")
    @Operation(summary = "根据对象获取系统功能URL")
    public ApiResponse<SysfunctionModel> getSysfunctionUrlByObj(SysfunctionResModel resObj) {
        GetSysfunctionUrlRequest req = new GetSysfunctionUrlRequest();
        req.setMallID(resObj != null ? resObj.getMallID() : 0L);
        req.setSysResObj(resObj);
        var res = mallClient.getSysfunctionUrl(req);
        if (res != null && res.code == 1 && res.data != null) {
            return ApiResponse.success(res.data);
        }
        return ApiResponse.fail(res != null ? res.msg : "获取URL失败");
    }

    /**
     * 批量获取系统功能URL
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("GetSysfunctionUrlList")
    @Operation(summary = "批量获取系统功能URL")
    public ApiResponse<List<SysfunctionModel>> getSysfunctionUrlList(@RequestBody SysfunctionRequest request) {
        GetSysfunctionUrlListRequest req = new GetSysfunctionUrlListRequest();
        req.setMallID(request.getMallID());
        req.setSysfunctionResIDList(request.getResIDList());
        var res = mallClient.getSysfunctionUrlList(req);
        if (res != null && res.code == 1 && res.data != null) {
            return ApiResponse.success(res.data);
        }
        return ApiResponse.fail(res != null ? res.msg : "获取URL列表失败");
    }

    /**
     * 获取商场下的商户
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("GetShopListByMallID")
    @Operation(summary = "获取商场下的商户")
    public ApiResponse<List<MallShopResponse>> getShopListByMallID( MallShopRequest request) {
        try {
            var res = shoppingClient.getShopList(request);
            if (res != null && res.getCode() == 1 && res.getData() != null) {
                return ApiResponse.success(res.getData());
            }
            return ApiResponse.fail(res != null ? res.getMsg() : "获取商户列表失败");
        } catch (Exception e) {
            return ApiResponse.fail(e.getMessage());
        }
    }

    /**
     * 获取商场下的商品
     *
     * @param request 请求参数
     * @return 操作结果
     */
    @PostMapping("GetChannelListByMallID")
    @Operation(summary = "获取商场下的商品")
    public ApiResponse<List<ProductChannelResponse>> getChannelListByMallID() {
        try {
            var res = shoppingClient.getProductChannels(new ProductChannelRequest());
            if (res != null && res.getCode() == 1 && res.getData() != null) {
                return ApiResponse.success(res.getData());
            }
            return ApiResponse.fail(res != null ? res.getMsg() : "获取商品库列表失");
        } catch (Exception e) {
            return ApiResponse.fail(e.getMessage());
        }
    }

    // ============ 私有方法 ============

    /**
     * 获取活动优惠数据
     */
    private ApiResponse<BasePageModel<Object>> getPromotionList(SysfunctionListViewRequest request, PromotionUsedForType actType) {
        BasePageModel<Object> res = new BasePageModel<>();
        try {
            String sf = "_id";
            String sd = "desc";
            PromotionUsedForType usedForType = (actType == PromotionUsedForType.Activity)
                    ? PromotionUsedForType.Activity
                    : PromotionUsedForType.Promotion;

            List<Promotion> list = promotionRepo.getList(
                    usedForType,
                    request.getMallId(),
                    Status.Normal,
                    null, null, null, null, null, null, null, null, null,
                    request.getKeyword(),
                    sf, sd,
                    request.getPageIndex(),
                    request.getPageSize()
            );

            long count = promotionRepo.getCount(
                    usedForType,
                    request.getMallId(),
                    Status.Normal,
                    null, null, null, null, null, null, null, null, null,
                    request.getKeyword()
            );

            res.setDataList(PromotionMapper.INSTANCE.toDtoList(list));
            res.setTotalCount(count);
        } catch (Exception e) {
            return ApiResponse.fail(e.getMessage());
        }
        return ApiResponse.success(res);
    }

    /**
     * 获取团购列表
     */
    private ApiResponse<BasePageModel<Object>> getTuanList(SysfunctionListViewRequest request) {
        BasePageModel<Object> res = new BasePageModel<>();
        try {
            // 获取分类列表
            List<CategoryModel> categoryList = new ArrayList<>();
            var categoryResult = tuanClient.getCategorys(new com.jd.mallcoo.mp.common.client.tuan.dto.request.GetCategorysRequest(request.getMallId()));
            if (categoryResult != null && categoryResult.code == 1 && categoryResult.data != null) {
                categoryList = categoryResult.data;
            }

            GetTuanListRequest req = new GetTuanListRequest();
            req.setMallID(request.getMallId());
            req.setPageIndex(request.getPageIndex());
            req.setPageSize(request.getPageSize());
            req.setTuanName(request.getKeyword());
            req.setCategoryID(request.getCategoryId());
            req.setTuanType(request.getDataType() != null ? request.getDataType().toString() : null);
            req.setShowHide(request.getShowHide());

            var result = tuanClient.getList(req);
            if (result != null && result.code == 1 && result.data != null) {
                List<TuanModel> tuanList = new ArrayList<>();
                if (result.data.getTuans() != null && !result.data.getTuans().isEmpty()) {
                    for (TuanItemModel item : result.data.getTuans()) {
                        String tuanTypeDesc = "";
                        if (item.getType() != null) {
                            switch (item.getType()) {
                                case 1:
                                    tuanTypeDesc = "团购";
                                    break;
                                case 2:
                                    tuanTypeDesc = "拼团";
                                    break;
                                case 3:
                                    tuanTypeDesc = "秒杀";
                                    break;
                                default:
                                    break;
                            }
                        }
                        String categoryName = categoryList.stream()
                                .filter(x -> x.getId() != null && x.getId().equals(item.getCategoryID()))
                                .map(CategoryModel::getName)
                                .findFirst()
                                .orElse("");
                        TuanModel model = new TuanModel();
                        model.setId(item.getId());
                        model.setName(item.getName());
                        model.setCategoryName(categoryName);
                        model.setType(tuanTypeDesc);
                        model.setPrice(item.getPrice());
                        model.setStock(item.getStock());
                        model.setShowStartTime(item.getShowBeginTime());
                        model.setShowEndTime(item.getShowEndTime());
                        model.setStartTime(item.getBeginTime());
                        model.setEndTime(item.getEndTime());
                        model.setUpdateTime(item.getUpdateTime());
                        model.setUpdator(item.getUpdator());
                        model.setStatus(item.getStatus());
                        model.setShelfStatus(item.getShelfStatus());
                        tuanList.add(model);
                    }
                }
                res.setDataList(tuanList);
                res.setTotalCount(result.data.getCount());
            } else {
                res.setDataList(new ArrayList<>());
                res.setTotalCount(0L);
            }
        } catch (Exception e) {
            return ApiResponse.fail(e.getMessage());
        }
        return ApiResponse.success(res);
    }

    /**
     * 获取商户列表
     */
    private ApiResponse<BasePageModel<Object>> getShopList(SysfunctionListViewRequest request, Integer shopType) {
        BasePageModel<Object> res = new BasePageModel<>();
        try {
            org.springframework.data.domain.Sort.Direction sortDirection = org.springframework.data.domain.Sort.Direction.ASC;
            List<Shop> list = shopRepository.getSuggestList(
                    request.getMallId(),
                    request.getKeyword(),
                    request.getPageIndex(),
                    request.getPageSize(),
                    "ID",
                    sortDirection,
                    null, null, false
            );

            long count = shopRepository.getCount(
                    request.getMallId(),
                    request.getKeyword(),
                    null, null
            );

            List<com.jd.mallcoo.mp.host.mp.dto.ShopModel> shopList = ModelConverter.convertList(list, com.jd.mallcoo.mp.host.mp.dto.ShopModel.class);
            res.setDataList(shopList);
            res.setTotalCount(count);
        } catch (Exception e) {
            return ApiResponse.fail(e.getMessage());
        }
        return ApiResponse.success(res);
    }

    /**
     * 获取抽奖列表
     */
    private ApiResponse<BasePageModel<Object>> getLotteryList(SysfunctionListViewRequest request, int lotteryType) {
        BasePageModel<Object> res = new BasePageModel<>();
        res.setTotalCount(0L);
        try {
            GetBasicInfoLotteryRequest req = new GetBasicInfoLotteryRequest();
            req.setMallID(request.getMallId());
            req.setName(request.getKeyword());
            req.setType(lotteryType);
            req.setPageIndex(request.getPageIndex());
            req.setPageSize(request.getPageSize());
            req.setSf("_id");
            req.setSd("desc");

            ClientResponse<BasicInfoLotteryResponse<List<LotteryBasicInfoModel>, Long>> result = lotteryClient.getBasicInfoLottery(req);
            if (result != null && result.getCode() == 1 && result.getData() != null) {
                List<LotteryInfoModel> lotteryList = new ArrayList<>();
                if (result.getData().getItem1() != null) {
                    for (var item : result.getData().getItem1()) {
                        LotteryInfoModel model = new LotteryInfoModel();
                        model.setId(item.getId());
                        model.setName(item.getName());
                        model.setType(item.getTypeStr());
                        model.setStartTime(item.getDisplayTimeBegin());
                        model.setEndTime(item.getDisplayTimeEnd());
                        model.setStatus(item.getStatus());
                        lotteryList.add(model);
                    }
                }
                res.setDataList(lotteryList);
                res.setTotalCount(result.getData().getItem2() != null ? result.getData().getItem2() : 0L);
            } else {
                res.setDataList(new ArrayList<>());
            }
        } catch (Exception e) {
            return ApiResponse.fail(e.getMessage());
        }
        return ApiResponse.success(res);
    }

    /**
     * 获取礼品列表
     */
    private ApiResponse<BasePageModel<Object>> getGiftList(SysfunctionListViewRequest request) {
        BasePageModel<Object> res = new BasePageModel<>();
        try {
            GetGiftListRequest req = new GetGiftListRequest();
            req.setMallID(request.getMallId());
            req.setName(request.getKeyword());
            req.setPageIndex(request.getPageIndex());
            req.setPageSize(request.getPageSize());

            var result = giftClient.getListV2(req);
            if (result != null && result.getCode() == 1 && result.getData() != null) {
                res.setDataList(result.getData());
            } else {
                res.setDataList(new ArrayList<>());
                res.setTotalCount(0L);
            }
        } catch (Exception e) {
            return ApiResponse.fail(e.getMessage());
        }
        return ApiResponse.success(res);
    }

    /**
     * 获取商品列表
     */
    private ApiResponse<BasePageModel<Object>> getShoppingProductList(SysfunctionListViewRequest request) {
        BasePageModel<Object> res = new BasePageModel<>();
        try {
            ShoppingProductRequest req = new ShoppingProductRequest();
            req.setMallID(request.getMallId());
            req.setPageIndex(request.getPageIndex());
            req.setPageSize(request.getPageSize());
            req.setProductChannelId(request.getChannelID() != null ? request.getChannelID() : 0L);
            req.setKeyword(request.getKeyword());
            req.setShopID(request.getShopID() != null ? request.getShopID() : 0L);

            var result = shoppingClient.getProductList(req);
            if (result != null && result.getCode() == 1 && result.getData() != null) {
                res.setDataList(result.getData().getData());
                res.setTotalCount(result.getData().getCount());
            } else {
                res.setDataList(new ArrayList<>());
                res.setTotalCount(0L);
            }
        } catch (Exception e) {
            return ApiResponse.fail(e.getMessage());
        }
        return ApiResponse.success(res);
    }
}
