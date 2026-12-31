package com.jd.mallcoo.tuan.host.open.controller;

import com.alibaba.fastjson.TypeReference;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.api.contract.dto.*;
import com.jd.mallcoo.tuan.api.contract.request.*;
import com.jd.mallcoo.tuan.api.contract.response.*;
import com.jd.mallcoo.tuan.api.core.repository.mongo.CategoryRepository;
import com.jd.mallcoo.tuan.api.core.service.*;
import com.jd.mallcoo.tuan.common.enums.BuyLimitType;
import com.jd.mallcoo.tuan.common.enums.CodeEnum;
import com.jd.mallcoo.tuan.common.enums.TuanImageShowType;
import com.jd.mallcoo.tuan.common.utils.EnumUtil;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.common.utils.TimeUtil;
import com.jd.mallcoo.tuan.pojo.mongo.GlobalConfig;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.jd.mallcoo.user.login.AuthenticationModeEnum;
import com.jd.mallcoo.user.login.LoginUtil;
import com.jd.mallcoo.user.login.UserLoginValidate;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

@RestController
@RequestMapping("/Tuan/")
@Tag(name = "团购管理")
public class TuanController {

    @Autowired
    private TuanQueryService tuanQueryService;

    @Autowired
    private TuanService tuanService;

    @Autowired
    private ApplyMsgService msgService;

    @Autowired
    private TradeCache tradeCache;

    @Autowired
    private TuanSettingService tuanSettingService;

    @Autowired
    private UserRiskService userRiskService;

    @Autowired
    private ClientUserService clientUserService;

    @PostMapping("List")
    @Operation(summary = "团购列表页查询接口")
    public ResultVO<TuanListModel> list(@RequestBody TuanListRequest request) {
        var result = tradeCache.getCache(request.getCacheKey(), () -> tuanQueryService.getTuanList(request), null, new TypeReference<ResultVO<TuanListModel>>() {}, 5, request.getPageIndex() < 3);

        if (result.code == CodeEnum.SUCCESS.getCode()) {
            GlobalConfig globalconfig = tuanQueryService.getGlobalConfig(request.getMallId());
            result.data.setTuanListType(globalconfig == null ? 0 : (int) globalconfig.getTuanListType());
            result.data.setServerTime(TimeUtil.convertDateTimeInt(LocalDateTime.now()));
            result.data.setShowSoldout(globalconfig != null && globalconfig.isShowSoldout());
            result.data.setTuanImageShowType(globalconfig == null || globalconfig.getImageShowType() == TuanImageShowType.None.getCode() ? 1 : globalconfig.getImageShowType());
        }
        return result;
    }

    @PostMapping("CategoryList")
    @Operation(summary = "查询团购的分类列表")
    public CategoryListResponse categoryList(@RequestBody CategoryListRequest request) {
        CategoryListResponse response = new CategoryListResponse();
        List<CategoryDto> categoryList = tuanQueryService.categoryList(request.getMallId());
        response.setList(categoryList);
        return response;
    }

    @PostMapping("GetTuanCategoryList")
    @Operation(summary = "查询团购的分类列表")
    public CategoryListResponse getTuanCategoryList(@RequestBody @Validated CategoryListRequest request) {
        CategoryListResponse response = new CategoryListResponse();
        List<CategoryDto> categoryList = tuanQueryService.categoryList(request.getMallId());
        response.setList(categoryList);
        return response;
    }

    @PostMapping("CheckUserMember")
    @Operation(summary = "检查用户的会员属性是否满足")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<CheckUserMemberModel> checkUserMember(@RequestBody CheckUserMemberRequest request) {
        request.setUserId(LoginUtil.getUserId());
        return tuanQueryService.checkUserMember(request);
    }

    @PostMapping("Detail")
    @Operation(summary = "团购详情页查询接口")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ON_DEMAND)
    public ResultVO<TuanDetailModel> detail(@RequestBody TuanDetailRequest request) {

        var result = tuanQueryService.getTuanDetail(request.getMallId(), request.getTuanId(), true);
        if (result.code != CodeEnum.SUCCESS.getCode()) {
            return ResultVOUtil.fail(result);
        }

        var tuan = result.data.getFirst();

        boolean isLimit = tuan.getBuyLimitParams().getGeneralBuyLimit() > 0;
        int buyLimit = tuan.getBuyLimitParams().getGeneralBuyLimit();
        boolean applied = false;
        long uid = LoginUtil.getUserId();
        String extraChanceDesc = "";
        boolean displayRefund = false;
        if (tuan.isCanRefund() || tuan.isExpireAutoRefund()) {
            //这个地方可以缓存1分钟
            ResultVO<String> refundRes = tuanQueryService.getRefundReadme(request.getMallId());
            displayRefund = refundRes.code == CodeEnum.SUCCESS.getCode() && !StringUtils.isEmpty(refundRes.data);
        }

        //获取营销活动详情,以缓存5秒
        tuan = tuanQueryService.getActivityDetail(tuan, request.getMallId());
        //如果团购没有开始，查询是否设置开团提醒
        if (uid > 0 && (tuan.getBeginTime() - TimeUtil.convertDateTimeInt(LocalDateTime.now()) > 60)) {
            applied = msgService.exists(uid, request.getTuanId(), tuan.getVersion(), tuan.getBeginTime());
        }
        //获取全局配置
        GlobalConfig globalConfig = tuanQueryService.getGlobalConfig(request.getMallId());

        TuanDetailModel data = new TuanDetailModel();
        data.setServerTime(TimeUtil.convertDateTimeInt(LocalDateTime.now()));
        data.setStrServerTime(LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
        data.setTuan(tuan);
        data.setTuanGoods(result.data.getSecond());
        data.setLimit(isLimit);
        data.setBuyLimit(buyLimit);
        data.setDisplayRefund(displayRefund);
        data.setNewPay(tuanSettingService.useNewPay(request.getMallId()));
        data.setApplied(applied);
        data.setExtraChanceDesc(extraChanceDesc);
        data.setTuanImageShowType(globalConfig == null || globalConfig.getImageShowType() == TuanImageShowType.None.getCode() ? 1 : globalConfig.getImageShowType());
        return ResultVOUtil.success(data);
    }


    @PostMapping("DetailConfirm")
    @Operation(summary = "团购商品确定提交接口")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<TuanConfirmDetailModel> detailConfirm(@RequestBody TuanDetailRequest request) {
        //获取团购
        ResultVO<TuanOffer> tuanResult = tuanQueryService.getTuanDetailConfirm(request.getMallId(), request.getTuanId());
        //判断下单接口的逻辑
        userRiskService.analysisResponse(request.getMallId(), LoginUtil.getUserId(), tuanResult.code);
        if (tuanResult.code != CodeEnum.SUCCESS.getCode()) {
            return ResultVOUtil.fail(tuanResult);
        }
        TuanOffer tuan = tuanResult.data;

        //转换实体
        TuanDetailDto tuanDetailDto = tuanQueryService.convertDto(tuan);
        int buyLimit = 0;
        long totalScore = 0;

        boolean isBuyChanceLimit = false;
        int buyChanceTotalLimit = 0;
        int canUseBuyChance = 0;

        boolean isOpenBuyerMsg = true;
        //是否开启限购
        boolean isOpenBuyLimit = tuan.getBuyLimitParams() != null && tuan.getBuyLimitParams().isSetLimit();

        //判断是否属于营销活动机会购
        ResultVO<CheckBuyChanceForMarketingModel> checkBuyChanceActivity = tuanQueryService.checkBuyChanceForMarketing(request.getMallId(), request.getTuanId());
        if (checkBuyChanceActivity != null && checkBuyChanceActivity.data != null && checkBuyChanceActivity.data.isBuyChanceLimit()) {
            isBuyChanceLimit = true;
        }

        //全局限购以及周期性限购,单笔限购
        if (isOpenBuyLimit) {
            TuanBuyLimitDto buyLimitDto = tuanService.getTuanUserBuyLimit(tuan, LoginUtil.getUserId());
            buyLimit = buyLimitDto.getBuyableQuantity();
        }
        tuanDetailDto.getBuyLimitParams().setBuyableQuantity(buyLimit);
        tuanDetailDto.getBuyLimitParams().setOpenLimit(isOpenBuyLimit);

        if (isBuyChanceLimit) {
            ResultVO<GetBuyChanceActivityModel> buyChanceActivityInfo = tuanQueryService.getBuyChanceMarketingInfo(request.getMallId(), request.getTuanId(), LoginUtil.getUserId());
            if (buyChanceActivityInfo != null && buyChanceActivityInfo.data != null) {
                buyChanceTotalLimit = buyChanceActivityInfo.data.getBuyChanceTotalLimit();
                canUseBuyChance = buyChanceActivityInfo.data.getCanUseBuyChance();
            }
        }

        //废除detailDto中的是否可以使用积分抵扣的内容，逻辑不是很严谨
        tuanDetailDto.setAllowScoreDeduct(false);
        if (tuan.getIsAllowScoreDeduct() && request.getDataSource() != null && request.getDataSource() == 10) {
            tuanDetailDto.setAllowScoreDeduct(true);
            //查询不出来的积分情况，目前是给0
            ResponseModel<MallCardGetResponse> card = clientUserService.getMallCard(request.getMallId(), LoginUtil.getUserId(), true);
            if (card.getCode() == 1 && card.getData() != null) {
                totalScore = (long) card.getData().getBonus();
            }
        }

        //获取全局配置
        GlobalConfig globalconfig = tuanQueryService.getGlobalConfig(request.getMallId());
        //是否展示买家留言
        if (globalconfig != null && globalconfig.getIsOpenBuyerMsg() != null && !globalconfig.getIsOpenBuyerMsg()) {
            isOpenBuyerMsg = false;
        }

        TuanConfirmDetailModel data = new TuanConfirmDetailModel();
        data.setTuan(tuanDetailDto);
        data.setLimit(isOpenBuyLimit);
        data.setBuyLimit(buyLimit);
        data.setTotalScore(totalScore);
        data.setBuyChanceLimit(isBuyChanceLimit);
        data.setBuyChanceTotalLimit(buyChanceTotalLimit);
        data.setCanUseBuyChance(canUseBuyChance);
        data.setOpenBuyerMsg(isOpenBuyerMsg);
        return ResultVOUtil.create(tuanResult.code, tuanResult.msg, data);
    }

    @PostMapping("DetailSnapshot")
    @Operation(summary = "团购详情快照查询接口")
    public ResultVO<TuanDetailSnapshotModel> detailSnapshot(@RequestBody TuanDetailSnapshotRequest request) {
        ResultVO<TuanDetailSnapshotModel> result = tuanQueryService.getTuanDetailSnapshot(request);
        if (result.data != null) {
            result.data.setNewPay(tuanSettingService.useNewPay(request.getMallId()));
        }
        return result;
    }

    /**
     * 团购分享信息查询接口
     */
    @PostMapping("Share")
    @Operation(summary = "团购分享信息查询接口")
    public ResultVO<ShareModel> share(@RequestBody ShareRequest request) {
        ResultVO<TuanDetailDto> result = tuanQueryService.getTuanShare(request.getMallId(), request.getTuanId());
        if (result.code == CodeEnum.SUCCESS.getCode()) {
            ShareModel model = new ShareModel();
            model.setPicture(result.data.getSharePicture());
            model.setTitle(result.data.getShareTitle());
            model.setContent(result.data.getShareContent());
            return ResultVOUtil.success(model);
        } else {
            return ResultVOUtil.fail(result);
        }
    }

    /**
     * 团购券详情接口
     */
    @PostMapping("CouponDetail")
    @Operation(summary = "团购券详情接口")
    public ResultVO<RuleDetailModel> couponDetail(@RequestBody RuleDetailRequest request) {
        ResultVO<TuanGoodDetailDto> result = tuanQueryService.getCouponDetail(request.getMallId(), request.getCvrid());
        if (result.code == CodeEnum.SUCCESS.getCode()) {
            RuleDetailModel model = new RuleDetailModel();
            model.setTuanGoodDetail(result.data);
            return ResultVOUtil.success(model);
        } else {
            return ResultVOUtil.fail(result);
        }
    }

    /**
     * 团购退款说明查询接口
     */
    @PostMapping("RefundReadme")
    @Operation(summary = "团购退款说明查询接口")
    public ResultVO<String> refundReadme(@RequestBody RefundReadmeRequest request) {
        return tuanQueryService.getRefundReadme(request.getMallId());
    }

    /**
     * 获取正在拼单的拼单列表
     */
    @PostMapping("GetGroupOrderList")
    @Operation(summary = "获取正在拼单的拼单列表")
    public ResultVO<GroupFoundListModel> getGroupOrderList(@RequestBody GroupFoundListRequest request) {
        ResultVO<List<GroupFoundDto>> result = tuanQueryService.getGroupOrderList(request.getMallId(), request.getTuanId(), request.getUserId(), request.getCount());
        int totalNumber = tuanQueryService.getSpellingPerpleNumber(request.getMallId(), request.getTuanId());
        GroupFoundListModel model = new GroupFoundListModel();
        model.setServerTime(TimeUtil.convertDateTimeInt(LocalDateTime.now()));
        model.setGroupOrders(result.data);
        model.setTotalOfferedNumber(totalNumber);
        return ResultVOUtil.success(model);
    }

    /**
     * 获取拼团详情
     */
    @PostMapping("GetGroupDetail")
    @Operation(summary = "获取拼团详情")
    public ResultVO<GroupDetailModel> getGroupDetail(@RequestBody GroupDetailRequest request) {
        ResultVO<GroupFoundDto> result = tuanQueryService.getGroupOrderDetail(request.getMallId(), request.getTuanId(), request.getGroupId(), request.getUserId());
        GroupDetailModel model = new GroupDetailModel();
        model.setServerTime(TimeUtil.convertDateTimeInt(LocalDateTime.now()));
        model.setGroupInfo(result.data);

        return ResultVOUtil.success(model);
    }

    @PostMapping("CheckMarketActivityLimit")
    @Operation(summary = "验证营销活动限制")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<CheckActivityLimitModel> checkMarketActivityLimit(@RequestBody CheckActivityLimitRequest request) {
        request.setUserId(LoginUtil.getUserId());

        TuanOffer tuan = tuanQueryService.getTuan(request.getTuanId(), true);

        // 全局限购以及周期性限购
        if (tuan.getBuyLimitParams() != null && (tuan.getBuyLimitParams().getGeneralBuyLimit() > 0 || tuan.getBuyLimitParams().getDayBuyLimit() > 0 || tuan.getBuyLimitParams().getWeekBuyLimit() > 0 || tuan.getBuyLimitParams().getMonthBuyLimit() > 0)) {
            TuanBuyLimitDto buyLimitDto = tuanService.getTuanUserBuyLimit(tuan, request.getUserId());

            if (buyLimitDto != null && buyLimitDto.getBuyableQuantity() <= 0) {
                if (buyLimitDto.getBuyLimitType() == BuyLimitType.General.getCode() || buyLimitDto.getBuyLimitType() == BuyLimitType.SingleBuyLimit.getCode()) {
                    return ResultVOUtil.fail(CodeEnum.BuyLimit);
                } else {
                    return ResultVOUtil.fail(CodeEnum.CyclicBuyLimit.getCode(),
                            String.format(CodeEnum.CyclicBuyLimit.getDesc(),
                                    EnumUtil.getDesc(buyLimitDto.getBuyLimitType(), BuyLimitType.class), buyLimitDto.getBuyLimitQuantity()));
                }
            }
        }

        return tuanQueryService.checkMarketActivityLimit(request);
    }

    @PostMapping("TuanHomeShare")
    @Operation(summary = "团购首页分享信息查询接口")
    public ResultVO<ShareModel> tuanHomeShare(@RequestBody ShareRequest request) {
        ResultVO<TuanShareDto> result = tuanQueryService.getTuanHomeShare(request.getMallId());
        if (result.code == CodeEnum.SUCCESS.getCode()) {
            ShareModel model = new ShareModel();
            model.setPicture(result.data.getSharePicture());
            model.setTitle(result.data.getShareTitle());
            model.setContent(result.data.getShareContent());
            return ResultVOUtil.success(model);
        } else {
            return ResultVOUtil.fail(result);
        }
    }

    @PostMapping("HFiveShare")
    @Operation(summary = "H5团购分享信息查询接口")
    public ResultVO<ShareModel> hFiveShare(@RequestBody ShareRequest request) {
        ResultVO<TuanDetailDto> result = tuanQueryService.getTuanShare(request.getMallId(), request.getTuanId());
        if (result.code == CodeEnum.SUCCESS.getCode()) {
            ShareModel model = new ShareModel();
            model.setPicture(result.data.getHSharePicture());
            model.setTitle(result.data.getHShareTitle());
            model.setContent(result.data.getHShareContent());

            if (StringUtils.isEmpty(model.getTitle()) || StringUtils.isEmpty(model.getPicture())) {
                TuanOffer tuan = tuanQueryService.getTuan(request.getTuanId(), true);
                if (tuan != null) {
                    if (StringUtils.isEmpty(model.getTitle())) {
                        model.setTitle(tuan.getName());
                    }
                    if (StringUtils.isEmpty(model.getPicture())) {
                        model.setPicture(StringUtils.isEmpty(tuan.getSmallImage()) ? tuan.getBigImage() : tuan.getSmallImage());
                    }
                }
            }

            return ResultVOUtil.success(model);
        } else {
            return ResultVOUtil.fail(result);
        }
    }

    @PostMapping("GetTuanByShopList")
    @Operation(summary = "根据店铺获取团购列表")
    public ResultVO<List<TuanListByShopModel>> getTuanByShopList(@RequestBody GetTuanByShopRequest request) {
        return tuanService.getTuanByShop(request);
    }
}
