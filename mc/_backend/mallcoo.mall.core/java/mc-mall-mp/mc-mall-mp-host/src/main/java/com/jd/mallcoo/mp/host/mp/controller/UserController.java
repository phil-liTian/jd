package com.jd.mallcoo.mp.host.mp.controller;

import com.jd.mallcoo.mp.common.enums.GiftPackageType;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.response.user.GiftPackageResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.user.PerfectDataGiftPackageResponse;
import com.jd.mallcoo.mp.host.mp.contract.response.user.PromotionListViewResponse;
import com.jd.mallcoo.mp.mp.contract.response.user.GiftPackageMapper;
import com.jd.mallcoo.mp.mp.contract.response.user.PromotionMapper;
import com.jd.mallcoo.mp.host.mp.contract.request.user.PromotionListViewRequest;
import com.jd.mallcoo.mp.mp.contract.request.user.GiftPackageRequest;
import com.jd.mallcoo.mp.mp.contract.request.user.GiftPackageRequestMapper;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.GiftPackageRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.PromotionRepo;
import com.jd.mallcoo.mp.pojo.entity.GiftPackage;
import com.jd.mallcoo.mp.pojo.entity.promotion.Promotion;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.Parameter;
import io.swagger.v3.oas.annotations.tags.Tag;
import jakarta.websocket.server.PathParam;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.util.StringUtils;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 用户 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.UserController
 *
 * @author mallcoo
 */
@RestController
@Tag(name = "用户")
@RequestMapping("user")
public class UserController extends BaseController {

    @Autowired
    private GiftPackageRepo giftPackageRepository;

    @Autowired
    private PromotionRepo promotionRepo;

    /**
     * 新人大礼包页
     * 对应 .NET: GiftPackage
     *
     * @param mallID 商城ID
     * @return 礼包信息
     */
    @GetMapping("giftPackage")
    @Operation(summary = "新人大礼")
    @CheckPermission(Permission.GIFT_PACKAGE)
    public ApiResponse<GiftPackageResponse> giftPackage(@RequestParam(value = "mallID", required = false) Long mallID) {
        try {
            // 如果没有传入mallID，使用当前用户的商城ID
            if (mallID == null || mallID <= 0) {
                mallID = getCurrentMallId();
            }

            // 获取注册礼包
            GiftPackage giftPackage = giftPackageRepository.getByMallIdAndType(mallID, GiftPackageType.Register);
            Promotion promotion = null;

            if (giftPackage != null && giftPackage.getPid() != null && giftPackage.getPid() > 0) {
                promotion = promotionRepo.getByID(giftPackage.getPid());
            }

            GiftPackageResponse response = new GiftPackageResponse();
            response.setGiftPackage(GiftPackageMapper.INSTANCE.toDto(giftPackage));
            response.setPromotion(PromotionMapper.INSTANCE.toDto(promotion));
            response.setMallID(mallID);
            response.setGiftPackageType(GiftPackageType.Register.getCode());

            return ApiResponse.success(response);
        } catch (Exception ex) {
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 保存礼包编辑
     * 对应 .NET: DoGiftPackageEdit
     *
     * @param giftPackage 礼包实体
     * @return 操作结果
     */
    @PostMapping("doGiftPackageEdit")
    @Operation(summary = "保存礼包编辑")
    @CheckPermission(Permission.GIFT_PACKAGE_EDIT)
    public ApiResponse<Boolean> doGiftPackageEdit(@RequestParam("formData") String formData) {
        if (StringUtils.isEmpty(formData)) {
            return ApiResponse.fail("参数不能为空");
        }
        // 先转换为DTO
        GiftPackageRequest request = JsonUtil.string2Obj(formData, GiftPackageRequest.class);
        if (request == null) {
            return ApiResponse.fail("参数解析失败");
        }
        // 通过Mapper转换为Entity
        GiftPackage giftPackage = GiftPackageRequestMapper.INSTANCE.toEntity(request);
        try {
            boolean flag = false;
            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();

            if (giftPackage == null) {
                return ApiResponse.fail("参数不能为空");
            }

            if (giftPackage.getId() != null && giftPackage.getId() > 0) {
                // 更新现有礼包
                GiftPackage existingGiftPackage = giftPackageRepository.getById(giftPackage.getId());
                if (existingGiftPackage == null) {
                    return ApiResponse.fail("礼包不存");
                }

                // 查是否有其他礼包使用相同的优
                GiftPackage otherGiftPackage = giftPackageRepository.getOtherGiftPackage(
                        giftPackage.getId(), existingGiftPackage.getMallID(), existingGiftPackage.getPid());

                if (otherGiftPackage == null) {
                    // 之前选择的优惠需要设置为非礼包优
                    if (existingGiftPackage.getPid() != null && existingGiftPackage.getPid() > 0) {
                        promotionRepo.updateGiftPackageStatus(
                                existingGiftPackage.getPid(), false, userId, userName, LocalDateTime.now());
                    }
                }

                // 更新礼包信息
                giftPackage.setMallID(existingGiftPackage.getMallID());
                giftPackageRepository.updateGiftPackage(giftPackage.getId(), giftPackage, userId, userName);

                // 新�择的优惠设置为礼包优惠
                if (giftPackage.getPid() != null && giftPackage.getPid() > 0) {
                    promotionRepo.updateGiftPackageStatus(
                            giftPackage.getPid(), true, userId, userName, LocalDateTime.now());
                }

                flag = true;
            } else {
                // 新建礼包
                giftPackage.setGiftPackageType(GiftPackageType.Register.getCode());
                giftPackage.setStatus(Status.Normal.getCode());
                giftPackage.setCreatorID(userId);
                giftPackage.setCreator(userName);
                giftPackage.setCreateTime(LocalDateTime.now());
                giftPackage.setUpdateTime(LocalDateTime.now());
                giftPackage.setMallID(getCurrentMallId());

                giftPackageRepository.insert(giftPackage);

                // 设置优惠为礼包优
                if (giftPackage != null && giftPackage.getPid() != null && giftPackage.getPid() > 0) {
                    promotionRepo.updateGiftPackageStatus(
                            giftPackage.getPid(), true, userId, userName, LocalDateTime.now());
                }

                flag = true;
            }

            return flag ? ApiResponse.success(true) : ApiResponse.fail("操作失败");
        } catch (Exception ex) {
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 完善资料礼包页面
     * 对应 .NET: PerfectDataGiftPackage
     *
     * @param mallID 商城ID
     * @return 礼包信息
     */
    @GetMapping("perfectDataGiftPackage")
    @Operation(summary = "完善资料礼包")
    @CheckPermission(Permission.GIFT_PACKAGE)
    public ApiResponse<PerfectDataGiftPackageResponse> perfectDataGiftPackage(@RequestParam(value = "mallID", required = false) Long mallID) {
        try {
            // 如果没有传入mallID，使用当前用户的商城ID
            if (mallID == null || mallID <= 0) {
                mallID = getCurrentMallId();
            }

            // 获取完善资料礼包
            GiftPackage giftPackage = giftPackageRepository.getByMallIdAndType(mallID, GiftPackageType.PerfectData);
            Promotion promotion = null;

            if (giftPackage != null && giftPackage.getPid() != null && giftPackage.getPid() > 0) {
                promotion = promotionRepo.getByID(giftPackage.getPid());
            }

            PerfectDataGiftPackageResponse response = new PerfectDataGiftPackageResponse();
            response.setGiftPackage(GiftPackageMapper.INSTANCE.toDto(giftPackage));
            response.setPromotion(PromotionMapper.INSTANCE.toDto(promotion));
            response.setMallID(mallID);
            response.setGiftPackageType(GiftPackageType.PerfectData.getCode());

            return ApiResponse.success(response);
        } catch (Exception ex) {
            return ApiResponse.fail(ex.getMessage());
        }
    }

    /**
     * 优惠活动数据列表
     * 对应 .NET: PromotionListView
     *
     * @param mallID   商城ID
     * @param keyword  关键
     * @param pageIndex 页码
     * @param pageSize  页大
     * @return 优惠列表
     */
    @PostMapping("promotionListView")
    @Operation(summary = "优惠活动数据列表")
    public ApiResponse<PromotionListViewResponse> promotionListView(@RequestBody PromotionListViewRequest request) {
        try {
            // 构建查询条件
            Criteria criteria = Criteria
                    .where("MallID").is(request.getMallID())
                    .and("UsedForType").is(2) // PromotionUsedForType.PROMOTION
                    .and("Status").is(Status.Normal.getCode());

            if (request.getKeyword() != null && !request.getKeyword().isEmpty()) {
                criteria.and("Name").regex(request.getKeyword(), "i");
            }

            Query query = Query.query(criteria);
            query.skip((long) (request.getPageIndex() - 1) * request.getPageSize()).limit(request.getPageSize());

            // 查询数据
            List<Promotion> promotionList = promotionRepo.getList(query);
            long count = promotionRepo.count(query);

            // 构建响应
            PromotionListViewResponse response = new PromotionListViewResponse();
            response.setPromotionList(PromotionMapper.INSTANCE.toDtoList(promotionList));
            response.setTotal(count);
            response.setPageIndex(request.getPageIndex());
            response.setPageSize(request.getPageSize());

            return ApiResponse.success(response);
        } catch (Exception ex) {
            return ApiResponse.fail(ex.getMessage());
        }
    }
}
