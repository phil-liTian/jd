package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.common.utils.SnowflakeWorker;
import com.jd.mallcoo.custom.contract.request.yishidan.GetParkingBenefitRequest;
import com.jd.mallcoo.custom.contract.request.yishidan.UseByVCodesRequest;
import com.jd.mallcoo.custom.contract.response.yishidan.CouponInfo;
import com.jd.mallcoo.custom.contract.response.yishidan.CouponInfoResponse;
import com.jd.mallcoo.custom.contract.response.yishidan.DPTInfoDto;
import com.jd.mallcoo.custom.contract.response.yishidan.UseCouponResponse;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.open.OpenServiceClient;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.yishidan.MemberBenefitUsageRepository;
import com.jd.mallcoo.custom.core.repository.mongo.yishidan.ParkBenefitConfigRepository;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.TJYiShiDan.MemberLevelBenefit;
import com.jd.mallcoo.custom.pojo.mongo.custom.TJYiShiDan.TJYSDMemberBenefitUsage;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.DayOfWeek;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;


@Service
public class TJYiShiDanService extends ServiceBase {
    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private MallClient mallClient;
    @Autowired
    private OpenServiceClient openServiceClient;
    @Autowired
    private MemberBenefitUsageRepository memberBenefitUsageRepository;
    @Autowired
    private ParkBenefitConfigRepository parkBenefitConfigRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;
    private static SnowflakeWorker idWorker = new SnowflakeWorker();
    private static final String LOCK_PREFIX = "TJYiShiDan_ParkBenefit:";
    private static final String LOCK_PREFIX_USE = "TJYiShiDan_ParkBenefitUse:";


    //region service api

    /**
     * 查询权益接口
     */
    public BizResult<CouponInfoResponse> getParkingBenefit(GetParkingBenefitRequest request) {

        CouponInfoResponse response = new CouponInfoResponse();
        //查询权益配置，获取配置信息
        Criteria carConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.IS_DEL).is(false);
        var baseConfig = parkBenefitConfigRepository.queryOneSortId(carConfigWhere);
        if(baseConfig == null){
            return BizResultUtil.fail(-1, "未查询到相关参数配置");
        }

        var key = LOCK_PREFIX + request.getMallID() + "_" + request.getCardNo();
        if (!redisUtils.getLock(key, 1, 2000L)) {
            return BizResultUtil.fail(0, "当前繁忙中，请稍后重试");
        }
        try {
            //检查baseConfig.ValidType 是短期优惠还是长期优惠，若为短期优惠，当前时间是否有效
            if (baseConfig.getValidType() != null) {
                if (baseConfig.getValidType() == 2) { // 2-定期有效
                    LocalDateTime now = LocalDateTime.now();
                    // 检查当前时间是否在有效期内
                    if (baseConfig.getStartDate() != null && now.isBefore(baseConfig.getStartDate())) {
                        return BizResultUtil.fail(-6, "优惠活动尚未开始");
                    }
                    if (baseConfig.getEndDate() != null && now.isAfter(baseConfig.getEndDate())) {
                        return BizResultUtil.fail(-7, "优惠活动已结束");
                    }
                }
                // ValidType == 1 为长期有效，无需检查时间
            }

            //检查当前日期，是否符合 周可用时段集合 partTimeList
            LocalDate currentDate = LocalDate.now();
            DayOfWeek dayOfWeek = currentDate.getDayOfWeek();
            int currentDayValue = dayOfWeek.getValue(); // 1=周一, 2=周二, ..., 7=周日

            // 检查当前是周几，是否在允许的周时段内
            if (!CollectionUtils.isEmpty(baseConfig.getPartTimeList()) &&
                    !baseConfig.getPartTimeList().contains(currentDayValue)) {
                return BizResultUtil.fail(-3, "当前日期不在可用时段范围内");
            }

            //检查当前时间，是否符合 每日可用时间段 dptList
            if (baseConfig.getEnableDailyTimeLimit() != null && baseConfig.getEnableDailyTimeLimit()) {
                LocalTime currentTime = LocalTime.now();
                boolean timeValid = false;
                if (!CollectionUtils.isEmpty(baseConfig.getDptList())) {
                    for (var dptInfo : baseConfig.getDptList()) {
                        if (dptInfo.getTimeBegin() != null && dptInfo.getTimeEnd() != null) {
                            // 检查当前时间是否在时间段范围内
                            if (!currentTime.isBefore(dptInfo.getTimeBegin()) &&
                                    !currentTime.isAfter(dptInfo.getTimeEnd())) {
                                timeValid = true;
                                break;
                            }
                        }
                    }
                    if (!timeValid) {
                        return BizResultUtil.fail(-4, "当前时间不在可用时间段范围内");
                    }
                }
            }

            //会员卡号 查询会员卡信息
            var mallCardReq = new GetMallCardRequest();
            mallCardReq.setMallID(request.getMallID());
            mallCardReq.setCardNO(request.getCardNo());
            var mallCardRes = clientUser.getMallCard(mallCardReq);
            if (mallCardRes == null || mallCardRes.getData() == null) {
                return BizResultUtil.fail(-2, "参数异常：未查询到相关会员信息");
            }
            if (mallCardRes.getCode() != 1 ) {
                return BizResultUtil.fail(mallCardRes.getCode(), mallCardRes.getMessage());
            }
            var mallCardData = mallCardRes.getData();

            //查询权益记录表，当日权益
            List<TJYSDMemberBenefitUsage> memberUsageRecord = memberBenefitUsageRepository.findByUserAndDate(request.getMallID(), mallCardData.getUID(), currentDate);
            if(!CollectionUtils.isEmpty(memberUsageRecord)){
                //当日 已存在权益数据；
                List<TJYSDMemberBenefitUsage> usableRecord = memberUsageRecord.stream().filter(x -> x.getStatus() == 0).collect(Collectors.toList());
                if(!CollectionUtils.isEmpty(usableRecord)){
                    response.setCount(usableRecord.size());
                    // 将 usableRecord 转换为 CouponInfo 列表
                    List<CouponInfo> couponInfoList = usableRecord.stream().map(usage -> {
                        CouponInfo couponInfo = new CouponInfo();
                        couponInfo.setCouponID(usage.getId());
                        couponInfo.setCouponName(String.format("%s权益_%s元", usage.getCardTitle(), usage.getDiscountAmount())); // 使用卡片标题作为权益名称
                        couponInfo.setvCode(usage.getvCode());
                        if(usage.getDiscountAmount() != null){
                            couponInfo.setDiscountAmount(usage.getDiscountAmount().doubleValue());
                        }
                        // 设置启用时间和过期时间
                        if (usage.getUsageDate() != null) {
                            couponInfo.setEnableTime(String.format("%s 00:00:00",usage.getUsageDate().toString()));
                            couponInfo.setOverdueTime(String.format("%s 23:59:59",usage.getUsageDate().toString())); // 当日有效
                        }
                        if(baseConfig.getEnableDailyTimeLimit() != null && baseConfig.getEnableDailyTimeLimit() && !CollectionUtils.isEmpty(baseConfig.getDptList())){
                            couponInfo.setDptList(ModelConverterUtil.toVos(baseConfig.getDptList(), DPTInfoDto.class));
                        }
                        if(!CollectionUtils.isEmpty(baseConfig.getPartTimeList())){
                            couponInfo.setPartTimeList(baseConfig.getPartTimeList());
                        }
                        return couponInfo;
                    }).collect(Collectors.toList());

                    response.setCouponInfoList(couponInfoList);

                    return BizResultUtil.success(response);
                }

                return BizResultUtil.fail(0, "当前无可用权益");
            }

            //验证卡级 是否符合权益要求
            if(CollectionUtils.isEmpty(baseConfig.getMemberLevelBenefitList())){
                return BizResultUtil.fail(-5, "无可用权益");
            }
            MemberLevelBenefit memberBenefit = baseConfig.getMemberLevelBenefitList().stream().filter(x -> x.getCardLevel() == mallCardData.getCardLevel()).findFirst().orElse(null);
            if(memberBenefit == null || !memberBenefit.getEnabled()){
                return BizResultUtil.fail(-5, "无可用权益");
            }

            //无历史权益; 根据 每日可用份数 dailyQuota 和 每份优惠金额 discountAmount 批量生成待使用权益记录 TJYSDMemberBenefitUsage
            List<TJYSDMemberBenefitUsage> newBenefitUsageList = new ArrayList<>();
            
            // 根据每日可用份数批量生成权益记录
            for (int i = 0; i < memberBenefit.getDailyQuota(); i++) {
                TJYSDMemberBenefitUsage usage = TJYSDMemberBenefitUsage.CreateEntity(TJYSDMemberBenefitUsage.class);
                usage.setMallid(request.getMallID());
                // 设置用户信息
                usage.setUserId(mallCardData.getUID());
                usage.setUserName(mallCardData.getUserName());
                usage.setMobile(mallCardData.getMobile());
                
                // 设置卡片信息
                usage.setCardNo(mallCardData.getCardNo());
                usage.setCardTypeID(mallCardData.getCardTypeID());
                usage.setCardTitle(mallCardData.getCardTitle());
                usage.setCardLevel(mallCardData.getCardLevel());
                
                // 设置权益信息
                usage.setBenefitConfigId(baseConfig.getId());
                usage.setDiscountAmount(memberBenefit.getDiscountAmount());
                usage.setUsageDate(currentDate);
                
                // 生成唯一的权益核销码
                usage.setvCode(String.valueOf(idWorker.nextId()));
//                String vCode = autoIncrementedStringRepository.getNextCode(
//                    "TJYSD",
//                    request.getMallID(),
//                    "TJYSDMemberBenefitUsage",
//                    "VCode",
//                    "00000000"
//                );

                // 设置初始状态为待使用
                usage.setStatus(0);
                newBenefitUsageList.add(usage);
            }
            
            // 批量保存权益记录
            memberBenefitUsageRepository.saveEntities(newBenefitUsageList, newBenefitUsageList.size());

            List<TJYSDMemberBenefitUsage> usableRecord = memberBenefitUsageRepository.findByUserAndDate(
                    request.getMallID(), mallCardData.getUID(), currentDate, true);
            // 构建返回数据
            response.setCount(usableRecord.size());
            List<CouponInfo> couponInfoList = usableRecord.stream().map(usage -> {
                CouponInfo couponInfo = new CouponInfo();
                couponInfo.setCouponID(usage.getId());
                couponInfo.setCouponName(String.format("%s权益_%s元", usage.getCardTitle(), usage.getDiscountAmount()));
                couponInfo.setvCode(usage.getvCode());
                if(usage.getDiscountAmount() != null){
                    couponInfo.setDiscountAmount(usage.getDiscountAmount().doubleValue());
                }
                // 设置启用时间和过期时间
                if (usage.getUsageDate() != null) {
                    couponInfo.setEnableTime(String.format("%s 00:00:00", usage.getUsageDate().toString()));
                    couponInfo.setOverdueTime(String.format("%s 23:59:59", usage.getUsageDate().toString()));
                }
                if(baseConfig.getEnableDailyTimeLimit() != null && baseConfig.getEnableDailyTimeLimit() && !CollectionUtils.isEmpty(baseConfig.getDptList())){
                    couponInfo.setDptList(ModelConverterUtil.toVos(baseConfig.getDptList(), DPTInfoDto.class));
                }
                if(!CollectionUtils.isEmpty(baseConfig.getPartTimeList())){
                    couponInfo.setPartTimeList(baseConfig.getPartTimeList());
                }
                return couponInfo;
            }).collect(Collectors.toList());
            
            response.setCouponInfoList(couponInfoList);

            return BizResultUtil.success(response);

        }finally {
            redisUtils.releaseLock(key);
        }

    }

    /**
     * 权益核销接口
     */
    public BizResult<List<UseCouponResponse>> useByVCodes(UseByVCodesRequest request) {

        if(CollectionUtils.isEmpty(request.getUseInfoList())){
           return BizResultUtil.fail(-1, "参数异常：请传入核销信息");
        }
        if(request.getUseInfoList().size() > 100){
            return BizResultUtil.fail(-1, "参数异常：请核对核销信息");
        }
        Criteria carConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.IS_DEL).is(false);
        var baseConfig = parkBenefitConfigRepository.queryOneSortId(carConfigWhere);
        if(baseConfig == null){
            return BizResultUtil.fail(-1, "未查询到相关参数配置");
        }

        //各核销参数，单独缓存
        var useKey = LOCK_PREFIX_USE  + request.getMallID() + "_" ;
        List<String> keyList = request.getUseInfoList().stream().map(usage -> String.format("%s_%s", useKey, usage.getvCode())).distinct().collect(Collectors.toList());
        List<String> successList = new ArrayList<>();
        for (String key : keyList) {
            if (!redisUtils.getLock(key, 1, 3000L)) {
                //没有全部校验成功，返回失败
                for (String s : successList) {
                    redisUtils.releaseLock(s);
                }
                return BizResultUtil.fail(0, "当前繁忙中，请稍后重试");
            }
            successList.add(key);
        }
        try {
            //检查当前日期，是否符合 周可用时段集合 partTimeList
            LocalDate currentDate = LocalDate.now();
            LocalTime currentTime = LocalTime.now();
            //查询待核销权益
            List<String> codeList = request.getUseInfoList().stream().map(UseByVCodesRequest.UseInfo::getvCode).distinct().collect(Collectors.toList());
            List<TJYSDMemberBenefitUsage> useRecord = memberBenefitUsageRepository.findByCodeAndDate(request.getMallID(), codeList, currentDate);
            if(CollectionUtils.isEmpty(useRecord)){
                //没有当日权益 考虑当前时间是否 0点30分
                LocalTime halfPastMidnight = LocalTime.of(0, 30); // 00:30:00

                // 判断当前时间段的业务逻辑
                if (currentTime.isBefore(halfPastMidnight)) {
                    // 00:00:00 - 00:30:00 之间：仍可核销前一日权益
                    // 这个时间段内允许核销操作，使用前一日的日期进行权益校验
                    currentDate = currentDate.minusDays(1);
                    currentTime = LocalTime.of(23,59,59);//采用上一日 最后一秒 来进行时间段验证
                    // 可以在这里添加针对前一日权益的特殊处理逻辑
                    useRecord = memberBenefitUsageRepository.findByCodeAndDate(request.getMallID(), codeList, currentDate);
                }
            }

            //查询核销码是否存在
            if(CollectionUtils.isEmpty(useRecord)){
                return BizResultUtil.fail(0, "当前无可用权益");
            }
            if(useRecord.size() != codeList.size()){
                return BizResultUtil.fail(-2, "参数异常：请核对核销信息");
            }
            //非可核销的权益
            List<TJYSDMemberBenefitUsage> usableRecord = useRecord.stream().filter(usage -> usage.getStatus() != 0).collect(Collectors.toList());
            if(!CollectionUtils.isEmpty(usableRecord)){
                return BizResultUtil.fail(-3, "参数异常：不能重复核销");
            }

            DayOfWeek dayOfWeek = currentDate.getDayOfWeek();
            int currentDayValue = dayOfWeek.getValue(); // 1=周一, 2=周二, ..., 7=周日

            // 检查当前是周几，是否在允许的周时段内
            if (!CollectionUtils.isEmpty(baseConfig.getPartTimeList()) &&
                    !baseConfig.getPartTimeList().contains(currentDayValue)) {
                return BizResultUtil.fail(-3, "当前权益核销日期不在可用时段范围内");
            }

            //检查当前时间，是否符合 每日可用时间段 dptList
            if (baseConfig.getEnableDailyTimeLimit() != null && baseConfig.getEnableDailyTimeLimit()) {
                boolean timeValid = false;
                if (!CollectionUtils.isEmpty(baseConfig.getDptList())) {
                    for (var dptInfo : baseConfig.getDptList()) {
                        if (dptInfo.getTimeBegin() != null && dptInfo.getTimeEnd() != null) {
                            // 检查当前时间是否在时间段范围内
                            if (!currentTime.isBefore(dptInfo.getTimeBegin()) &&
                                    !currentTime.isAfter(dptInfo.getTimeEnd())) {
                                timeValid = true;
                                break;
                            }
                        }
                    }
                    if (!timeValid) {
                        return BizResultUtil.fail(-4, "当前时间不在可用时间段范围内");
                    }
                }
            }
            //核销券码
            LocalDateTime usageTime = LocalDateTime.now();
            List<Long> idList = useRecord.stream().map(TJYSDMemberBenefitUsage::getId).collect(Collectors.toList());
            memberBenefitUsageRepository.updateStatus(idList, usageTime);

            List<UseCouponResponse> couponInfoList = useRecord.stream().map(usage -> {
                UseCouponResponse couponInfo = new UseCouponResponse();
                couponInfo.setCouponID(usage.getId());
                couponInfo.setCodeMsg("成功");
                couponInfo.setCode(1L);
                couponInfo.setVCode(usage.getvCode());
                couponInfo.setOperatorTime(DateTimeUtil.getLocalDateTimeToStr(usageTime, ""));
                return couponInfo;
            }).collect(Collectors.toList());

            return BizResultUtil.success(couponInfoList);

        } catch (Exception e) {
            return BizResultUtil.fail(-1, String.format("核销异常：%s", e.getMessage()));
        } 
        finally {
            for (String s : successList) {
                redisUtils.releaseLock(s);
            }
        }
    }


    //endregion


}
