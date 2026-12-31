package com.jd.paas.custom.service.core.service;

import cn.hutool.core.collection.CollUtil;
import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.enums.CodeEnum;
import com.jd.paas.custom.common.enums.CommonEnum;
import com.jd.paas.custom.common.enums.CouponStackTypeEnum;
import com.jd.paas.custom.common.enums.CouponVerificationOrderStatusEnum;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.pojo.mongo.pos.CouponVerificationOrder;
import com.jd.paas.custom.pojo.mongo.pos.CouponVerificationRule;
import com.jd.paas.custom.service.contract.request.coupon.*;
import com.jd.paas.custom.service.contract.response.dto.coupon.*;
import com.jd.paas.custom.service.core.client.coupon.ClientCoupon;
import com.jd.paas.custom.service.core.client.coupon.dto.*;
import com.jd.paas.custom.service.core.client.mall.ClientMall;
import com.jd.paas.custom.service.core.client.mall.dto.GetShopInfoRequest;
import com.jd.paas.custom.service.core.client.mall.dto.ShopInfoModel;
import com.jd.paas.custom.service.core.client.user.ClientUser;
import com.jd.paas.custom.service.core.client.user.dto.GetMallCardRequest;
import com.jd.paas.custom.service.core.client.user.dto.GetMallCardResponse;
import com.jd.paas.custom.service.core.client.user.dto.UserBaseResponse;
import com.jd.paas.custom.service.core.repository.mongo.AutoIncrementedRepository;
import com.jd.paas.custom.service.core.repository.mongo.CouponVerificationOrderRepository;
import com.jd.paas.custom.service.core.repository.mongo.CouponVerificationRuleRepository;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.collections4.CollectionUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;
import java.util.stream.Stream;

/**
 * @Author penghaiqing3
 * @Date 2025/6/5
 * @Desc 组合券核销服务
 */
@Service
@Slf4j
public class CombinationCouponService {

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private ClientMall clientMall;

    @Autowired
    private ClientCoupon clientCoupon;

    @Autowired
    private CouponVerificationRuleRepository couponVerificationRuleRepository;

    @Autowired
    private CouponVerificationOrderRepository couponVerificationOrderRepository;

    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;

    private static final DateTimeFormatter DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    /**
     * 查询会员可用券
     *
     * @param request 请求参数
     * @return 可用券列表
     */
    public BizResult<AvailableCouponsDto> getAvailableCoupons(AvailableCouponsRequest request) {
        // 参数校验
        if (StrUtil.isBlank(request.getOrderNo()) || StrUtil.isBlank(request.getShopCode()) ||
                StrUtil.isBlank(request.getMemberCode()) || request.getAmount() <= 0) {
            return BizResultUtil.fail("订单号、商户编码、会员码和订单金额不能为空");
        }

        try {
            // 查询会员信息
            UserBaseResponse<GetMallCardResponse> mallCardResponse = clientUser.getMallCard(
                    new GetMallCardRequest(request.getMallID(),0, request.getMemberCode(),""));

            if (mallCardResponse.getCode() != 1 || mallCardResponse.getData() == null
                    || mallCardResponse.getData().getID() == 0) {
                return BizResultUtil.fail("会员信息查询失败: " + mallCardResponse.getMessage());
            }

            // 查询商户信息
            UserBaseResponse<ShopInfoModel> shopInfoResponse = clientMall.GetShopInfo(
                    new GetShopInfoRequest(request.getMallID(), request.getShopCode()));

            if (shopInfoResponse.getCode() != 1 || shopInfoResponse.getData() == null) {
                return BizResultUtil.fail("商户信息查询失败: " + shopInfoResponse.getMessage());
            }
            // 查询用户的可用券信息
            List<GetMyCouponListModel> userCouponList = getUserCouponList(request.getMallID(), mallCardResponse.getData().getUID(), shopInfoResponse.getData().ShopID);
            if (CollectionUtils.isEmpty(userCouponList))
                return BizResultUtil.fail("当前消费单无可用代金券");
            Map<String, List<GetMyCouponListModel>> groupedCouponList = userCouponList.stream().filter(e -> e.Deductible == null || e.Deductible.doubleValue() <= request.getAmount())
                    .collect(Collectors.groupingBy(e -> e.RuleNo));

            // 构建响应对象
            AvailableCouponsDto result = new AvailableCouponsDto();
            result.setNonStackableCouponList(new ArrayList<>());
            result.setStackableCouponList(new ArrayList<>());
            result.setNonAvailableCouponList(new ArrayList<>());

            if (groupedCouponList.keySet().isEmpty())
            {
                Map<String, List<GetMyCouponListModel>> nonAvailableGroupedCouponList = userCouponList.stream().filter(e -> e.Deductible != null && e.Deductible.doubleValue() > request.getAmount())
                        .sorted((a, b) -> b.Deductible.compareTo(a.Deductible))
                        .collect(Collectors.groupingBy(e -> e.RuleNo));
                result.setNonAvailableCouponList(getNonAvailableCoupons(nonAvailableGroupedCouponList));
                //return BizResultUtil.fail("当前消费单无可用代金券");
            }

            // 查询会员可用券核销规则
            List<CouponVerificationRule> allRules = couponVerificationRuleRepository.findValidRules(request.getMallID());
            // 可叠加券列表
            List<AvailableCouponsDto.CouponGroupDto> stackableCouponList = new ArrayList<>();
            // 不可叠加券列表
            List<AvailableCouponsDto.CouponGroupDto> nonStackableCouponList = new ArrayList<>();
            for (String ruleNo : groupedCouponList.keySet()) {
                List<GetMyCouponListModel> couponList = groupedCouponList.get(ruleNo)
                        .stream().sorted(Comparator.comparing(o -> o.OverdueTime))
                        .collect(Collectors.toList());
                GetMyCouponListModel coupon = couponList.stream().findFirst().get();

                // 是否可叠加券
                CouponVerificationRule couponVerificationRule = allRules.stream().filter(e -> e.getCouponTemplateCode().equals(ruleNo)).findFirst()
                        .orElse(null);
                int couponCount = couponList.size();
                int orderMatchCount = coupon.Deductible == null ? couponCount : (int) Math.floor(request.getAmount() / coupon.Deductible);
                int configCount = 1;// 默认为1
                if (couponVerificationRule != null)
                    configCount = Optional.ofNullable(couponVerificationRule.getMaxUsagePerOrder()).orElse(0) == 0 ? orderMatchCount
                            : couponVerificationRule.getMaxUsagePerOrder().intValue();
                couponCount = Math.min(Math.min(couponList.size(), orderMatchCount), configCount);
                AvailableCouponsDto.CouponGroupDto couponGroupDto = getCouponGroupDto(coupon, couponCount);
                couponList.subList(0, couponCount)
                        .forEach(e -> couponGroupDto.getCoupons()
                                .add(new AvailableCouponsDto.AvailableCouponDetailDto(false, e.VCode, e.OverdueTime)));
                couponGroupDto.setRatio((int) ((couponGroupDto.getTotalDiscountAmount() * 100 / request.getAmount()) / couponCount));

                if (couponVerificationRule == null || couponVerificationRule.getRuleType() == CouponStackTypeEnum.NON_STACKABLE.getCode()) {
                    // 不可叠加券
                    nonStackableCouponList.add(couponGroupDto);
                } else {
                    // 可叠加券
                    stackableCouponList.add(couponGroupDto);
                }
            }
            // 可叠加券 单张券折扣率最大排序进行券门槛累计
            double stackableDiscountAmount = 0;
            if (CollectionUtils.isNotEmpty(stackableCouponList)) {
                // 按照折扣率降序排序
                stackableCouponList.sort(Comparator.comparing(AvailableCouponsDto.CouponGroupDto::getRatio,
                        Comparator.reverseOrder()));

                double totalAmount = 0;
                double requestAmount = request.getAmount();
                // 使用Java 8 Stream API优化嵌套循环
                outerLoop:
                for (AvailableCouponsDto.CouponGroupDto couponGroup : stackableCouponList) {
                    // 预先计算每张券的有效金额，避免重复计算
                    double effectiveAmount = Optional.ofNullable(couponGroup.getThresholdAmount())
                            .orElse(0D) == 0 ? couponGroup.getDiscountAmount() : couponGroup.getThresholdAmount();

                    for (AvailableCouponsDto.AvailableCouponDetailDto coupon : couponGroup.getCoupons()) {
                        totalAmount += effectiveAmount;
                        // 如果累计金额已达到或超过请求金额，跳出所有循环
                        if (totalAmount > requestAmount) {
                            break outerLoop;
                        }
                        stackableDiscountAmount += couponGroup.getDiscountAmount();
                        coupon.setRecommended(true);
                    }
                }
            }

            // 先按totalDiscountAmount降序，然后按discountAmount降序，最后按Coupons中OverdueTime最小值升序排序
            Comparator<AvailableCouponsDto.CouponGroupDto> couponComparator = Comparator
                    .comparing(AvailableCouponsDto.CouponGroupDto::getTotalDiscountAmount, Comparator.reverseOrder())
                    .thenComparing(AvailableCouponsDto.CouponGroupDto::getDiscountAmount, Comparator.reverseOrder())
                    .thenComparing(AvailableCouponsDto.CouponGroupDto::getMinExpireTime);
            // 对不可叠加券列表排序
            nonStackableCouponList.sort(couponComparator);
            // 对可叠加券列表排序
            stackableCouponList.sort(couponComparator);
            // 不可叠加券折扣最大的为推荐的（若折扣率都大于1，则取最接近1的）
            double nonStackableDiscountAmount = 0;
            if (CollectionUtils.isNotEmpty(nonStackableCouponList)) {
                AvailableCouponsDto.CouponGroupDto couponGroupDto = nonStackableCouponList.stream()
                        .filter(coupon -> coupon.getRatio() >= 100)
                        .min(Comparator.comparingDouble(coupon -> coupon.getRatio()))
                        .orElse(nonStackableCouponList.stream()
                                .findFirst().get());
                nonStackableDiscountAmount = couponGroupDto.getDiscountAmount();
                if(stackableDiscountAmount <= nonStackableDiscountAmount)
                {
                    couponGroupDto.getCoupons().forEach(e -> e.setRecommended(true));
                    // 修改可叠加券的推荐组合
                    stackableCouponList.forEach(e -> e.getCoupons().forEach(coupon -> coupon.setRecommended(false)));
                }
            }
            result.setNonStackableCouponList(nonStackableCouponList);

            result.setStackableCouponList(stackableCouponList);
            // 新增计算不可用券逻辑(除了可叠加、不可叠加券外的所有券)
            List<AvailableCouponsDto.AvailableCouponDetailDto> canUseCouponList = new ArrayList<>();
            nonStackableCouponList.stream().forEach(e-> canUseCouponList.addAll(Optional.ofNullable(e.getCoupons()).orElse(new ArrayList<>())));
            stackableCouponList.stream().forEach(e-> canUseCouponList.addAll(Optional.ofNullable(e.getCoupons()).orElse(new ArrayList<>())));
            if(CollectionUtils.isNotEmpty(canUseCouponList)){
                List<String> canUseVCodes = canUseCouponList.stream().map(e -> e.getVCode()).collect(Collectors.toList());
                List<GetMyCouponListModel> nonAvailableCouponList = userCouponList.stream().filter(e -> !canUseVCodes.contains(e.VCode)).collect(Collectors.toList());
                if(CollectionUtils.isNotEmpty(nonAvailableCouponList))
                {
                    Map<String, List<GetMyCouponListModel>> nonAvailableGroupedCouponList = nonAvailableCouponList.stream()
                            .sorted((a, b) -> {
                                if (a.Deductible == null && b.Deductible == null) return 0;
                                if (a.Deductible == null) return -1; // null值排在前面
                                if (b.Deductible == null) return 1;  // null值排在前面
                                return a.Deductible.compareTo(b.Deductible); // 非null值升序排列
                            })
                            .collect(Collectors.groupingBy(e -> e.RuleNo));
                    result.setNonAvailableCouponList(getNonAvailableCoupons(nonAvailableGroupedCouponList));
                }
            }

            return BizResultUtil.success(result);
        } catch (Exception e) {
            log.error("查询会员可用券异常",e);
            return BizResultUtil.fail("查询会员可用券异常: " + e.getMessage());
        }
    }

    private static List<AvailableCouponsDto.CouponGroupDto> getNonAvailableCoupons(Map<String, List<GetMyCouponListModel>> nonAvailableGroupedCouponList) {
        List<AvailableCouponsDto.CouponGroupDto> nonAvailableCouponList = new ArrayList<>();
        if(!nonAvailableGroupedCouponList.isEmpty() && nonAvailableGroupedCouponList.size()>0){
            for (String ruleNo : nonAvailableGroupedCouponList.keySet()) {
                List<GetMyCouponListModel> couponList = nonAvailableGroupedCouponList.get(ruleNo)
                        .stream().sorted(Comparator.comparing(o -> o.OverdueTime))
                        .collect(Collectors.toList());
                GetMyCouponListModel coupon = couponList.stream().findFirst().get();
                int couponCount =  couponList.size();
                AvailableCouponsDto.CouponGroupDto couponGroupDto = getCouponGroupDto(coupon, couponCount);
                couponList.forEach(e -> couponGroupDto.getCoupons()
                                .add(new AvailableCouponsDto.AvailableCouponDetailDto(false, e.VCode, e.OverdueTime)));
                nonAvailableCouponList.add(couponGroupDto);
            }
        }
        return nonAvailableCouponList;
    }

    private static AvailableCouponsDto.CouponGroupDto getCouponGroupDto(GetMyCouponListModel coupon, int couponCount) {
        AvailableCouponsDto.CouponGroupDto couponGroupDto = new AvailableCouponsDto.CouponGroupDto();
        couponGroupDto.setCouponRuleNo(coupon.RuleNo);
        couponGroupDto.setThresholdAmount(coupon.Deductible);
        couponGroupDto.setCouponName(coupon.Name);
        couponGroupDto.setDiscountAmount(coupon.ReduceMoney);
        couponGroupDto.setAvailableCount(couponCount);
        couponGroupDto.setTotalDiscountAmount(couponCount * coupon.ReduceMoney);
        couponGroupDto.setMinExpireTime(coupon.OverdueTime);

        couponGroupDto.setCoupons(new ArrayList<>());
        return couponGroupDto;
    }


    private List<GetMyCouponListModel> getUserCouponList(long mallId, long userId, long shopId) {
        GetMyCouponListParam getMyCouponListParam = new GetMyCouponListParam();
        getMyCouponListParam.UserID = userId;
        getMyCouponListParam.MallID = mallId;
        getMyCouponListParam.JoinShopIDList = new ArrayList<>() {{
            add(shopId);
        }};
        getMyCouponListParam.Verification = 3;
        getMyCouponListParam.SearchType = 2;
        getMyCouponListParam.CouponTypeList = new ArrayList<>() {{
            add(1);
        }};
        getMyCouponListParam.MinID = 0L;
        getMyCouponListParam.PageIndex = 1;
        getMyCouponListParam.PageSize = 200;
        CouponBaseResponse<List<GetMyCouponListModel>> myCouponList = clientCoupon.getMyCouponList(getMyCouponListParam);
        if (myCouponList.getCode() == 1 && CollectionUtils.isNotEmpty(myCouponList.getData()))
            return myCouponList.getData();
        return new ArrayList<>();
    }

    /**
     * 券组合核销检查
     *
     * @param request 请求参数
     * @return 券组合核销检查结果
     */
    public BizResult<CouponVerifyCombinationDto> verifyCouponCombination(CouponVerifyCombinationRequest request) {
        // 参数校验
        if (StrUtil.isBlank(request.getOrderNo()) || StrUtil.isBlank(request.getShopCode()) ||
                request.getAmount() <= 0 || CollUtil.isEmpty(request.getVCodes())) {
            return BizResultUtil.fail("订单号、商户编码、订单金额和券码不能为空");
        }

        try {
            // 查询商户信息
            UserBaseResponse<ShopInfoModel> shopInfoResponse = clientMall.GetShopInfo(
                    new GetShopInfoRequest(request.getMallID(), request.getShopCode()));

            if (shopInfoResponse.getCode() != 1 || shopInfoResponse.getData() == null) {
                return BizResultUtil.fail("商户信息查询失败: " + shopInfoResponse.getMessage());
            }

            CouponVerificationOrder byOrderNo = couponVerificationOrderRepository.findByOrderNo(request.getMallID(), request.getOrderNo());
            if (byOrderNo != null)
                return BizResultUtil.fail(CodeEnum.COUPON_VERIFIED.getCode(),"该消费单已被核销过");

            BatchCheckUseParam batchCheckUseParam = new BatchCheckUseParam();
            batchCheckUseParam.setMallId(request.getMallID());
            batchCheckUseParam.setUseShopID(shopInfoResponse.getData().ShopID);
            batchCheckUseParam.setChangeChannel(6);
            batchCheckUseParam.setUseInfoList(request.getVCodes().stream().map(e -> new BatchCheckUseParam.CheckVCode(e))
                    .collect(Collectors.toList()));
            batchCheckUseParam.setOrderAmount(request.getAmount());
            CouponBaseResponse<List<BatchCheckUseModel>> checkUseCoupon_res = clientCoupon.BatchCheckUse(batchCheckUseParam);
            if (!checkUseCoupon_res.success()) {
                return BizResultUtil.fail("核销检查失败: " + checkUseCoupon_res.getMessage());
            }

            BatchCheckUseModel batchCheckUseNoOkModel = checkUseCoupon_res.getData().stream().filter(e -> e.getCode() != 1).findFirst().orElse(null);
            if (batchCheckUseNoOkModel != null)
                return BizResultUtil.fail("核销检查失败: " + batchCheckUseNoOkModel.getCodeMsg());


            // 判断是否为同一用户的券
            if (checkUseCoupon_res.getData().stream()
                    .collect(Collectors.groupingBy(e -> e.getUserId())).keySet().size() > 1) {
                return BizResultUtil.fail("只能核销使用同一用户的券");
            }

            // 查询券规则
            List<CouponVerificationRule> allRules = couponVerificationRuleRepository.findValidRules(request.getMallID());

            Map<String, List<BatchCheckUseModel>> groupedCouponList = checkUseCoupon_res.getData().stream().collect(Collectors.groupingBy(e -> e.getCvrNo()));
            // 数量检查
            // 可叠加券列表
            List<BatchCheckUseModel> stackableCouponList = new ArrayList<>();
            // 不可叠加券列表
            List<BatchCheckUseModel> nonStackableCouponList = new ArrayList<>();
            // 构建响应对象
            CouponVerifyCombinationDto result = new CouponVerifyCombinationDto();
            result.setTotalCouponCount(request.getVCodes().size());
            result.setShopID(shopInfoResponse.getData().ShopID);
            result.setShopName(shopInfoResponse.getData().ShopName);
            result.setMallID(shopInfoResponse.getData().MallID);
            result.setMallName(shopInfoResponse.getData().MallName);
            result.setTotalThresholdAmount(0);
            result.setTotalDiscountAmount(0);
            for (String ruleNo : groupedCouponList.keySet()) {
                List<BatchCheckUseModel> batchCheckUseModels = groupedCouponList.get(ruleNo);
                BatchCheckUseModel coupon = batchCheckUseModels.stream().findFirst().get();
                result.setTotalThresholdAmount(result.getTotalThresholdAmount() + Optional.ofNullable(coupon.getDeductible()).orElse(0D) * batchCheckUseModels.size());

                result.setTotalDiscountAmount(result.getTotalDiscountAmount() + coupon.getReduceMoney() * batchCheckUseModels.size());
                result.setUserId(coupon.getUserId());
                // 是否可叠加券
                CouponVerificationRule couponVerificationRule = allRules.stream().filter(e -> e.getCouponTemplateCode().equals(ruleNo)).findFirst()
                        .orElse(null);
                int couponCount = batchCheckUseModels.size();
                int orderMatchCount = coupon.getDeductible() == null ? couponCount : (int) Math.floor(request.getAmount() / coupon.getDeductible());
                int configCount = 1;// 默认为1
                if (couponVerificationRule != null)
                    configCount = Optional.ofNullable(couponVerificationRule.getMaxUsagePerOrder()).orElse(0) == 0 ? orderMatchCount
                            : couponVerificationRule.getMaxUsagePerOrder().intValue();
                orderMatchCount = Math.min(orderMatchCount, configCount);
                if (orderMatchCount < couponCount) {
                    return BizResultUtil.fail("券'" + coupon.getCouponName() + "'单次只能核销" + orderMatchCount + "张");
                }
                if (couponVerificationRule != null)
                    batchCheckUseModels.forEach(e -> e.setCouponVerifyRuleId(couponVerificationRule.getId()));
                if (couponVerificationRule == null
                        || couponVerificationRule.getRuleType() == CouponStackTypeEnum.NON_STACKABLE.getCode()) {
                    nonStackableCouponList.add(coupon);
                } else
                    stackableCouponList.add(coupon);
                if (nonStackableCouponList.size() > 1)
                    return BizResultUtil.fail("券'" + nonStackableCouponList.get(0).getCouponName() + "'与券'"
                            + nonStackableCouponList.get(1).getCouponName() + "'不可同时使用");
                if (nonStackableCouponList.size() > 0 && stackableCouponList.size() > 0) {
                    return BizResultUtil.fail("券'" + nonStackableCouponList.get(0).getCouponName() + "'与券'"
                            + stackableCouponList.get(0).getCouponName() + "'不可同时使用");
                }
            }
            if(result.getTotalThresholdAmount()>request.getAmount()){
                return BizResultUtil.fail("抵扣门槛" + result.getTotalThresholdAmount() + "元大于订单金额" + request.getAmount() + "元");
            }
            result.setCheckUseCoupons(ModelConverterUtil.toVos(checkUseCoupon_res.getData(), CouponVerifyCombinationDto.CheckUseCoupon.class));
            return BizResultUtil.success(result);
        } catch (Exception e) {
            return BizResultUtil.fail("券组合核销检查异常: " + e.getMessage());
        }
    }

    /**
     * 券组合核销
     *
     * @param request 请求参数
     * @return 券组合核销结果
     */
    public BizResult<CouponVerifyDto> verifyCoupon(CouponVerifyRequest request) {
        // 参数校验
        if (StrUtil.isBlank(request.getOrderNo()) || StrUtil.isBlank(request.getShopCode()) ||
                request.getAmount() <= 0 || CollUtil.isEmpty(request.getVCodes())) {
            return BizResultUtil.fail("订单号、商户编码、订单金额和券码不能为空");
        }

        try {
            // 先进行核销检查
            CouponVerifyCombinationRequest checkRequest = new CouponVerifyCombinationRequest();
            checkRequest.setMallID(request.getMallID());
            checkRequest.setOrderNo(request.getOrderNo());
            checkRequest.setShopCode(request.getShopCode());
            checkRequest.setAmount(request.getAmount());
            checkRequest.setVCodes(request.getVCodes());

            BizResult<CouponVerifyCombinationDto> checkResult = verifyCouponCombination(checkRequest);
            if (checkResult.getBizCode() != 1) {
                return BizResultUtil.fail(checkResult.getBizCode(),checkResult.getMsg());
            }
            // 校验成功，核销券
            CouponVerifyCombinationDto couponVerify = checkResult.getData();

            // 生成核销单号
            String verifyNo = autoIncrementedRepository.getNextCode("" + request.getMallID(), CouponVerificationOrder.class.getName(),
                    "VerificationNo", "000000000");

            // 核销券
            UseCouponRequest useCouponRequest = new UseCouponRequest();
            useCouponRequest.MallID = request.getMallID();
            useCouponRequest.MallName = couponVerify.getMallName();
            useCouponRequest.UseShopID = couponVerify.getShopID();
            useCouponRequest.UseShopName = couponVerify.getShopName();

            useCouponRequest.IsAllSuccess = true;
            useCouponRequest.ChangeChannel = 6;//开放平台 核销
            useCouponRequest.ChangePlatform = 2;

            useCouponRequest.UseInfoList = request.getVCodes().stream().map(e -> new UseCouponInputModel(e))
                    .collect(Collectors.toList());
            var useInfo = new UseCouponInputModel();
            useCouponRequest.OperatorID = couponVerify.getUserId();
            useCouponRequest.OperatorName = "pos消费抵扣";
            useCouponRequest.OrderNo = request.getOrderNo();
            useCouponRequest.orderAmount = request.getAmount();
            CouponBaseResponse<UseCouponModel> use_res = clientCoupon.UseCoupon(useCouponRequest);
            if (use_res.getCode() != 1) {
                return BizResultUtil.fail(use_res.getMessage());
            }
            UseCouponModel useCouponModel = use_res.getData();
            if (useCouponModel == null || useCouponModel.UseInfoList == null
                    || useCouponModel.UseInfoList.size() == 0) {
                return BizResultUtil.fail("券码错误");
            }
            UseCouponOutModel userRet = useCouponModel.UseInfoList.stream()
                    .filter(e -> e.Code != 1)
                    .findFirst().orElse(null);
            if (userRet != null) {
                return BizResultUtil.fail(userRet.CodeMsg);
            }

            CouponVerificationOrder verificationOrder = new CouponVerificationOrder();
            verificationOrder.setVerificationNo(verifyNo);
            verificationOrder.setOrderNo(request.getOrderNo());
            verificationOrder.setUid(couponVerify.getUserId());
            UserBaseResponse<GetMallCardResponse> mallCard_res = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), verificationOrder.getUid()));
            if (mallCard_res.getCode() == 1 && mallCard_res.getData() !=null)
            {
                verificationOrder.setCardNo(mallCard_res.getData().getCardNo());
                verificationOrder.setMobile(mallCard_res.getData().getMobile());
            }
            verificationOrder.setShopName(couponVerify.getShopName());
            verificationOrder.setShopId(couponVerify.getShopID());
            verificationOrder.setShopCode(request.getShopCode());
            verificationOrder.setOrderAmount(request.getAmount());
            verificationOrder.setDeductionAmount(couponVerify.getTotalDiscountAmount());
            verificationOrder.setTotalThresholdAmount(couponVerify.getTotalThresholdAmount());
            verificationOrder.setDeductionCount(couponVerify.getTotalCouponCount());
            verificationOrder.setOrderStatus(CouponVerificationOrderStatusEnum.VERIFIED.getCode());
            verificationOrder.setCreateTime(LocalDateTime.now());
            verificationOrder.setUpdateTime(LocalDateTime.now());
            verificationOrder.setMallid(request.getMallID());
            verificationOrder.setCoupons(new ArrayList<>());
            couponVerify.getCheckUseCoupons()
                    .forEach(e -> {
                        CouponVerificationOrder.VerifyCoupon verifyCoupon = new CouponVerificationOrder.VerifyCoupon();
                        verifyCoupon.setCouponVerifyRuleId(Optional.ofNullable(e.getCouponVerifyRuleId()).orElse(0L));
                        verifyCoupon.setCouponTemplateId(e.getCvrId());
                        verifyCoupon.setCouponTemplateCode(e.getCvrNo());
                        verifyCoupon.setCouponTitle(e.getCouponName());
                        verifyCoupon.setVCode(e.getVCode());
                        verifyCoupon.setDeductible(e.getDeductible());
                        verifyCoupon.setDeductionAmount(e.getReduceMoney());
                        verifyCoupon.setEffectiveTimeStart(e.getEnableTime());
                        verifyCoupon.setEffectiveTimeEnd(e.getOverdueTime());
                        verifyCoupon.setRuleDesc("");
                        verificationOrder.getCoupons().add(verifyCoupon);
                    });
            // 保存核销单
            couponVerificationOrderRepository.insert(verificationOrder);

            // 构建响应对象
            CouponVerifyDto result = new CouponVerifyDto();
            result.setTotalCouponCount(couponVerify.getTotalCouponCount());
            result.setVerifyNo(verifyNo);
            result.setTotalThresholdAmount(couponVerify.getTotalThresholdAmount());
            result.setTotalDiscountAmount(couponVerify.getTotalDiscountAmount());
            return BizResultUtil.success(result);
        } catch (Exception e) {
            log.error("券组合核销异常", e);
            return BizResultUtil.fail("券组合核销异常: " + e.getMessage());
        }
    }

    /**
     * 券核销单查询
     *
     * @param request 请求参数
     * @return 券核销单信息
     */
    public BizResult<CouponVerifyOrderDto> getCouponVerifyOrder(CouponVerifyOrderRequest request) {
        // 参数校验
        if (StrUtil.isBlank(request.getOrderNo())) {
            return BizResultUtil.fail("订单号不能为空");
        }
        /*if (StrUtil.isBlank(request.getOrderNo()) && StrUtil.isBlank(request.getVerifyNo())) {
            return BizResultUtil.fail("订单号和核销单号不能同时为空");
        }*/

        try {
            // 查询核销单
            CouponVerificationOrder verificationOrder = couponVerificationOrderRepository.findByVerifyNoAndOrderNo(
                    request.getMallID(), request.getVerifyNo(), request.getOrderNo());

            if (verificationOrder == null) {
                return BizResultUtil.fail("未查询到对应的核销单");
            }

            // 构建响应对象
            CouponVerifyOrderDto result = new CouponVerifyOrderDto();
            result.setOrderInfo(getOrderInfoDto(verificationOrder));
            result.setVerifyNo(verificationOrder.getVerificationNo());
            result.setOrderStatus(verificationOrder.getOrderStatus());
            result.setOrderStatusDesc(CommonEnum.getEnum(verificationOrder.getOrderStatus(), CouponVerificationOrderStatusEnum.class).getDesc());
            result.setTotalCouponCount(verificationOrder.getDeductionCount());
            result.setTotalThresholdAmount(verificationOrder.getTotalThresholdAmount());
            result.setTotalDiscountAmount(verificationOrder.getDeductionAmount());
            result.setCouponDetails(verificationOrder.getCoupons().stream().map(e -> {
                CouponVerifyOrderDto.CouponDetailDto couponDetailDto = new CouponVerifyOrderDto.CouponDetailDto();
                couponDetailDto.setCouponName(e.getCouponTitle());
                couponDetailDto.setCouponId(e.getCouponTemplateId());
                couponDetailDto.setCouponRuleNo(e.getCouponTemplateCode());
                couponDetailDto.setThresholdAmount(e.getDeductible());
                couponDetailDto.setVCode(e.getVCode());
                couponDetailDto.setDiscountAmount(e.getDeductionAmount());
                couponDetailDto.setEffectiveTimeStart(e.getEffectiveTimeStart());
                couponDetailDto.setEffectiveTimeEnd(e.getEffectiveTimeEnd());
                return couponDetailDto;
            }).collect(Collectors.toList()));
            return BizResultUtil.success(result);
        } catch (Exception e) {
            log.error("券核销单查询异常", e);
            return BizResultUtil.fail("券核销单查询异常: " + e.getMessage());
        }
    }

    private static CouponVerifyOrderDto.OrderInfoDto getOrderInfoDto(CouponVerificationOrder verificationOrder) {
        CouponVerifyOrderDto.OrderInfoDto orderInfoDto = new CouponVerifyOrderDto.OrderInfoDto();
        orderInfoDto.setOrderNo(verificationOrder.getOrderNo());
        orderInfoDto.setShopCode(verificationOrder.getShopCode());
        orderInfoDto.setShopName(verificationOrder.getShopName());
        orderInfoDto.setAmount(verificationOrder.getOrderAmount());
        orderInfoDto.setMobile(verificationOrder.getMobile());
        orderInfoDto.setOrderTime(verificationOrder.getCreateTime());
        return orderInfoDto;
    }

    /**
     * 券撤销核销
     *
     * @param request 请求参数
     * @return 券撤销核销结果
     */
    public BizResult<CouponCancelVerifyDto> cancelCouponVerify(CouponCancelVerifyRequest request) {
        // 参数校验
        if (StrUtil.isBlank(request.getOrderNo()) || StrUtil.isBlank(request.getVerifyNo())) {
            return BizResultUtil.fail("订单号和核销单号不能为空");
        }

        try {
            // 查询核销单
            CouponVerificationOrder verificationOrder = couponVerificationOrderRepository.findByVerifyNoAndOrderNo(
                    request.getMallID(), request.getVerifyNo(), request.getOrderNo());

            if (verificationOrder == null) {
                return BizResultUtil.fail("未找到对应的核销单");
            }

            if (verificationOrder.getOrderStatus() == CouponVerificationOrderStatusEnum.CANCELLED.getCode()) {
                return BizResultUtil.fail("该核销单已被撤销，不能重复操作");
            }
            // 券撤销核销检查
            CancelVerifyParam cancelVerifyParam = new CancelVerifyParam();
            cancelVerifyParam.setAllowCouponConfig(false);
            cancelVerifyParam.setChangeChannel(6);
            cancelVerifyParam.setChangePeopleID(verificationOrder.getUid());
            cancelVerifyParam.setChangePeople(verificationOrder.getMobile());
            cancelVerifyParam.setChangePlatform(2);
            cancelVerifyParam.setCouponInfoList(verificationOrder.getCoupons()
                    .stream().map(e -> {
                        CancelVerifyParam.CancelVerifyCoupon cancelVerifyCoupon = new CancelVerifyParam.CancelVerifyCoupon();
                        cancelVerifyCoupon.setMallID(verificationOrder.getMallid());
                        cancelVerifyCoupon.setShopID(verificationOrder.getShopId());
                        cancelVerifyCoupon.setUserID(verificationOrder.getUid());
                        cancelVerifyCoupon.setVCode(e.getVCode());
                        cancelVerifyCoupon.setCancelTypeList(new ArrayList<>() {{
                            add(1);
                        }});
                        cancelVerifyCoupon.setCancelDesc("撤销核销");
                        return cancelVerifyCoupon;
                    }).collect(Collectors.toList()));

            CouponBaseResponse<CancelVerifiModel> checkCancel_res = clientCoupon.CancelVerifyCheck(cancelVerifyParam);
            if (checkCancel_res.getCode() != 1)
                return BizResultUtil.fail("撤销失败：" + checkCancel_res.getMessage());
            if (checkCancel_res.getCode() == 1 && checkCancel_res.getData() != null) {
                CancelVerifiModel.CouponInfo_CancelVerifi checkCancelModel = checkCancel_res.getData().CouponInfoList
                        .stream().filter(e -> e.Code != 1).findAny().orElse(null);
                if (checkCancelModel != null)
                    return BizResultUtil.fail("撤销失败：" + checkCancelModel.Msg);
            }
            // 执行撤销操作
            CouponBaseResponse<CancelVerifiModel> cancelVerifi_res = clientCoupon.CancelVerify(cancelVerifyParam);
            if (cancelVerifi_res.getCode() != 1)
                return BizResultUtil.fail("撤销失败：" + cancelVerifi_res.getMessage());
            if (cancelVerifi_res.getCode() == 1 && cancelVerifi_res.getData() != null) {
                CancelVerifiModel.CouponInfo_CancelVerifi checkCancelModel = cancelVerifi_res.getData().CouponInfoList
                        .stream().filter(e -> e.Code != 1).findAny().orElse(null);
                if (checkCancelModel != null)
                    return BizResultUtil.fail("撤销失败：" + checkCancelModel.Msg);
            }

            // 更新核销单状态
            verificationOrder.setOrderStatus(CouponVerificationOrderStatusEnum.CANCELLED.getCode()); // 已撤销
            couponVerificationOrderRepository.updateStatus(verificationOrder);

            // 构建响应对象
            CouponCancelVerifyDto result = new CouponCancelVerifyDto();
            result.setOrderInfo(getOrderInfoDto(verificationOrder));
            result.setTotalCouponCount(verificationOrder.getDeductionCount());
            result.setTotalThresholdAmount(verificationOrder.getTotalThresholdAmount());
            result.setTotalDiscountAmount(verificationOrder.getDeductionAmount());
            return BizResultUtil.success(result);
        } catch (Exception e) {
            log.error("券撤销核销异常", e);
            return BizResultUtil.fail("券撤销核销异常: " + e.getMessage());
        }
    }

    /**
     * 刷新券核销规则
     * @return
     */
    public BizResult refreshCouponVerifyRule() {
        couponVerificationRuleRepository.refreshCouponVerifyRule();
        return BizResultUtil.success();
    }
}