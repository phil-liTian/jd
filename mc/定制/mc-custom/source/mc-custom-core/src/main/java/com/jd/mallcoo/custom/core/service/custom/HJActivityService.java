package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.enums.PayStatusEnum;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ReduceFeeStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.LeaseOrderStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.enums.BlacklistAddType;
import com.jd.mallcoo.custom.common.enums.hj.enums.RestrictionStatus;
import com.jd.mallcoo.custom.common.enums.hj.enums.SessionType;
import com.jd.mallcoo.custom.common.enums.hj.enums.ViolationType;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.*;
import com.jd.mallcoo.custom.contract.request.hjactivity.*;
import com.jd.mallcoo.custom.contract.dto.hjactivity.QueueInfoRecordDTO;
import com.jd.mallcoo.custom.contract.response.hjactivity.*;
import com.jd.mallcoo.custom.core.client.common.CommonClient;
import com.jd.mallcoo.custom.core.client.common.dto.GetHolidayRequest;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopInfoRequest;
import com.jd.mallcoo.custom.core.client.msg2.MessageCenterClient;
import com.jd.mallcoo.custom.core.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.custom.core.client.msg2.dto.UserAuth;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.BonusPostRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetUserRequest;
import com.jd.mallcoo.custom.core.client.user.dto.ModifyVipBonusRevokeRequest;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.core.repository.mongo.hj.OnlineQueueActivityRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.QueueConfigRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.QueueInfoRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.queue.HJBlacklistConfigRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.queue.HJBlacklistRecordRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.queue.QueueActivitySessionInfoRepository;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.model.CardDepositBonusConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease.HJLeaseDeductionRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease.HJLeaseOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredOrder;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import reactor.util.function.Tuple2;
import reactor.util.function.Tuples;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.*;
import java.time.temporal.TemporalAdjusters;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;

@Service
@Component
public class HJActivityService extends ServiceBase {
    @Autowired
    private ClientUser clientUser;
    @Resource
    private MallClient mallClient;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private MessageCenterClient messageCenterClient;
    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private CommonClient commonClient;
    @Autowired
    private OnlineQueueActivityRepository queueActivityRepository;
    @Autowired
    private QueueInfoRepository queueInfoRepository;
    @Autowired
    private QueueConfigRepository queueConfigRepository;
    @Autowired
    AutoIncrementedStringRepository autoIncrementedStringRepository;
    @Autowired
    private HJBlacklistRecordRepository blacklistRecordRepository;
    @Autowired
    private QueueActivitySessionInfoRepository sessionInfoRepository;
    @Autowired
    private HJBlacklistConfigRepository blacklistConfigRepository;


    //region API
    public QueueActivityResponse getQueueActivityDetail(BaseMallIDRequest request){
        Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        HJOnlineQueueActivity dbActivity = queueActivityRepository.queryOne(whereCriteria);
        if(dbActivity == null){
            throw new BizException(0, "未查询到相关活动！");
        }
        LocalDateTime nowTime = LocalDateTime.now();
        LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(),nowTime.getMonth(),nowTime.getDayOfMonth(),0,0,0);

        var result = ModelConverterUtil.toVo(dbActivity, QueueActivityResponse.class);

        if(dbActivity.getDailyEndTime() != null && dbActivity.getDailyEndTime().isBefore(nowTime.toLocalTime())){
            result.setEndQueue(true); //营业时间已结束，最晚入场时间
        }
        if(dbActivity.getDailyStartTime() != null && dbActivity.getDailyStartTime().isAfter(nowTime.toLocalTime())){
            result.setEndQueue(true); //营业时间未开始，最早入场时间
        }
        //查询 商户信息
        if(dbActivity.getShopInfo() != null){
            var shopData = mallClient.GetShopInfo(new GetShopInfoRequest(request.getMallID(), dbActivity.getShopInfo().getId()));
            if (shopData.getCode() == 1) {
                var shopInfo = shopData.getData();
                result.setShopID(shopInfo.ShopID);
                result.setShopName(shopInfo.ShopName);
                result.setFloorID(shopInfo.FloorID);
                result.setFloorName(shopInfo.FloorName);
                result.setDoorNo(shopInfo.DoorNo);
                result.setAddress(shopInfo.Address);
                result.setShopLogo(shopInfo.Logo);
                result.setShopPhoto(shopInfo.Photo);
                result.setCommercialTypeName(shopInfo.CommercialTypeName);
                result.setSubCommercialTypeName(shopInfo.SubCommercialTypeName);
                result.setCategoryColor(shopInfo.CategoryColor);
                result.setPerCost(shopInfo.PerCost);
            }
        }

        Criteria configWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.CREATE_TIME).gte(dayTime);//当天开启排队
        HJQueueConfig config = queueConfigRepository.queryOne(configWhere);
        if(config == null){
            result.setOpenQueue(false);
            return result;
        }
        //todo 场次时间替换每日入参时间
        if(config.getSessionEndTime() != null && config.getSessionStartTime() != null){
            // 将 LocalTime 转换为 LocalDateTime，日期部分为当前日期
//            if(config.getSessionStartTime().isAfter(nowTime.toLocalTime()) || config.getSessionEndTime().isBefore(nowTime.toLocalTime())){
//                result.setEndQueue(true);
//            }
        }

        result.setOpenQueue(true);
        if(config.getOpenQueue() != null){
            result.setOpenQueue(config.getOpenQueue());
        }

        result.setId(config.getId());
        result.setQueueNumber(config.getQueueCount());
        result.setTotalNumber(config.getMaxQueue());
        result.setRemainCount(config.getMaxQueue() - config.getQueueCount() - config.getEntryCount());
        if(config.getMaxQueue() < config.getQueueCount() + config.getEntryCount()){
            result.setRemainCount(0);
        }
        return result;
    }

    public GetQueueResponse getQueueDetail(BaseUserIdRequest request){
        Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        HJOnlineQueueActivity dbActivity = queueActivityRepository.queryOne(whereCriteria);
        if(dbActivity == null){
            throw new BizException(0, "未查询到相关活动！");
        }
        if(dbActivity.getEntryMethodType() == null || (dbActivity.getEntryMethodType() != 0 && dbActivity.getEntryMethodType() != 1)){
            throw new BizException(0, "当前活动未设置排队！");
        }
        LocalDateTime nowTime = LocalDateTime.now();

        //短期活动时间 限制
        if(dbActivity.getType() != null && dbActivity.getType() == 2){
            if(dbActivity.getStartDate().isAfter(nowTime) || dbActivity.getEndDate().isBefore(nowTime)){
                throw new BizException(0, "当前未在活动有效期！");
            }
        }

        //todo 场次时间替换每日入参时间
//        if(dbActivity.getDailyEndTime() != null && dbActivity.getDailyStartTime() != null){
//            // 将 LocalTime 转换为 LocalDateTime，日期部分为当前日期
//            LocalDateTime dailyStartDateTime = LocalDateTime.of(nowTime.toLocalDate(), dbActivity.getDailyStartTime());
//            LocalDateTime dailyEndDateTime = LocalDateTime.of(nowTime.toLocalDate(), dbActivity.getDailyEndTime());
//            if(dailyStartDateTime.isAfter(nowTime) || dailyEndDateTime.isBefore(nowTime)){
//                throw new BizException(0, "当前未在活动开始时间！");
//            }
//        }

        //短期活动时间 限制
        if(dbActivity.getType() != null && dbActivity.getType() == 2){
            if(dbActivity.getStartDate().isAfter(nowTime) || dbActivity.getEndDate().isBefore(nowTime)){
                throw new BizException(0, "当前未在活动有效期！");
            }
        }

        var userInfo = getMallcard(request, true);
        if(userInfo == null){
            throw new BizException(0, "未查询到相关会员信息！");
        }
        var result = new GetQueueResponse();
        result.setMobile(userInfo.getMobile());
        result.setCardTitle(userInfo.getCardTitle());
        result.setCardLevel(userInfo.getCardLevel());
        result.setCardTypeID(userInfo.getCardTypeID());

        if(dbActivity.getQueueSetting() != null){
            result.setQueueDes(dbActivity.getQueueSetting().getQueueDes());
        }


        //todo 场次时间替换每日入参时间
//        if(config.getSessionEndTime() != null && config.getSessionStartTime() != null){
//            // 将 LocalTime 转换为 LocalDateTime，日期部分为当前日期
//            if(config.getSessionStartTime().isAfter(nowTime.toLocalTime()) || config.getSessionEndTime().isBefore(nowTime.toLocalTime())){
//                throw new BizException(0, "当前未在活动开始时间！");
//            }
//        }

        //获取当日最近场次
        var nowSessionRes = getNowSessionInfo(request.getMallID(), dbActivity);
        if(nowSessionRes.getBizCode() != 1){
            throw new BizException(nowSessionRes.getBizCode(), nowSessionRes.getMsg());
        }

        result.setDateType(nowSessionRes.getData().getT1());
        result.setDateTypeName(dbActivity.getDateTypeName());
        result.setSessionInfoDTOList(ModelConverterUtil.toVos(nowSessionRes.getData().getT2(), SessionInfoDTO.class));

        //获取付费配置
        if(dbActivity.getFeeSetting() != null){
            result.setFeeSetting(ModelConverterUtil.toVo(dbActivity.getFeeSetting(), FeeSettingDTO.class));
            if(result.getDateType() == 1){
                var nowBonusConfig = ModelConverterUtil.toVos(dbActivity.getFeeSetting().getWorkdayBonusConfig(), CardDepositBonusConfigDTO.class);
                result.getFeeSetting().setNowBonusConfig(nowBonusConfig);
            } else if (result.getDateType() == 2){
                var nowBonusConfig = ModelConverterUtil.toVos(dbActivity.getFeeSetting().getHolidayBonusConfig(), CardDepositBonusConfigDTO.class);
                result.getFeeSetting().setNowBonusConfig(nowBonusConfig);

            } else if (result.getDateType() == 3) {
                var nowBonusConfig = ModelConverterUtil.toVos(dbActivity.getFeeSetting().getCustomTimeBonusConfig(), CardDepositBonusConfigDTO.class);
                result.getFeeSetting().setNowBonusConfig(nowBonusConfig);
            }

            //todo 是否首次排号
            if(dbActivity.getFeeSetting().getEnableMonthlyJointDiscount() != null && dbActivity.getFeeSetting().getEnableMonthlyJointDiscount()){
                //查询 用户 当前月 当前卡级排号次数
                Criteria queueWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserID").is(userInfo.getUID())
                        .and("Status").ne(5).and("FirstQueuedOfMonth").is(true).and("CardLevel").is(userInfo.getCardLevel()) // 联名会员 卡等级
                        .and("CreateTime").gte(LocalDate.now().withDayOfMonth(1).atStartOfDay());
                long count = queueInfoRepository.count(queueWhere);
                if(count > 0){
                    result.setFirstQueueFree(false);
                } else {
                    result.setFirstQueueFree(true);
                }
            }else{
                result.setFirstQueueFree(false);
            }
        }

        if(dbActivity.getApplicantSetting() != null){
            result.setEnableLimitNumber(dbActivity.getApplicantSetting().isEnableLimitNumber());
            result.setLimitNumber(dbActivity.getApplicantSetting().getLimitNumber());
        }

        LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(),nowTime.getMonth(),nowTime.getDayOfMonth(),0,0,0);;
        Criteria configWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.CREATE_TIME).gte(dayTime);//当天开启排队
        HJQueueConfig config = queueConfigRepository.queryOne(configWhere);
        if(config == null){
            result.setOpenQueue(false);
            return result;
        }

        result.setConfigNo(config.getConfigNo());
        result.setOpenQueue(true);
        if(config.getOpenQueue() != null){
            result.setOpenQueue(config.getOpenQueue());
        }
        result.setQueueNumber(config.getQueueCount());
        result.setRemainCount(config.getMaxQueue() - config.getQueueCount() - config.getEntryCount());
        if(config.getMaxQueue() < config.getQueueCount() + config.getEntryCount()){
            result.setRemainCount(0);
        }
        //todo 根据当日 场次 最后一场的截止时间
        if(dbActivity.getDailyEndTime() != null && dbActivity.getDailyEndTime().isBefore(nowTime.toLocalTime())){
            result.setEndQueue(true); //排队已结束，最晚入场时间
        }
        if(dbActivity.getDailyStartTime() != null && dbActivity.getDailyStartTime().isAfter(nowTime.toLocalTime())){
            result.setEndQueue(true); //营业时间未开始，最早入场时间
        }
        //todo 场次时间替换每日入参时间
        if(config.getSessionEndTime() != null && config.getSessionStartTime() != null){
            // 将 LocalTime 转换为 LocalDateTime，日期部分为当前日期
            //排队已结束，最晚入场时间 排队已结束，未到入场时间
//            if(config.getSessionStartTime().isAfter(nowTime.toLocalTime()) || config.getSessionEndTime().isBefore(nowTime.toLocalTime())){
//                result.setEndQueue(true);
//            }
        }

        return result;
    }


    /**
     * 获取当前场次信息
     */
    public BizResult<Tuple2<Integer, List<HJSessionInfo>>> getNowSessionInfo(long mallId, HJOnlineQueueActivity dbActivity){

        //查询活动配置
        if(dbActivity == null){
            return BizResultUtil.fail(0, "此排队活动不存在！");
        }

        //查询 场次配置
        Criteria sessionCriteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("ActivityId").is(dbActivity.getId());
        List<HJSessionInfo> sessionInfoList = sessionInfoRepository.query(sessionCriteria, query -> query.with(Sort.by(Sort.Direction.ASC, "StartTime")));
        if(CollectionUtils.isEmpty(sessionInfoList)){
            return BizResultUtil.fail(0, "此排队活动未配置场次！");
        }

        //查询当前日期
        LocalDateTime nowTime = LocalDateTime.now();
        //查询当前场次
        List<HJSessionInfo> nowSessionInfoList = new ArrayList<>();
        Integer type = 0;
        if(dbActivity.getType() == 1){
            //周期 活动
            var dayString = DateTimeUtil.getLocalDateTimeToStr(nowTime, DateTimeUtil.YEAR_MONTH_DAY_FORMAT);
            //region 加缓存
            var redisKey = String.format("%d_%s", mallId, dayString);
            if(redisTemplate.exists(redisKey)){
                var isWeekday = redisTemplate.get(redisKey);
                if(isWeekday.equals("1")){
                    //工作日
                    type = 1;
                    nowSessionInfoList = sessionInfoList.stream().filter(item -> item.getType() == SessionType.WORKDAY.getCode()).collect(Collectors.toList());
                }else if(isWeekday.equals("0")){
                    //节假日
                    type = 2;
                    nowSessionInfoList = sessionInfoList.stream().filter(item -> item.getType() == SessionType.HOLIDAY.getCode()).collect(Collectors.toList());
                }
            }else{
                var weekdayInfo = commonClient.GetHoliday(new GetHolidayRequest(LocalDateTime.now()));
                if(weekdayInfo.getCode() == 1 && weekdayInfo.getData() != null){
                    if(weekdayInfo.getData().IsWeekday){
                        //工作日
                        type = 1;
                        nowSessionInfoList = sessionInfoList.stream().filter(item -> item.getType() == SessionType.WORKDAY.getCode()).collect(Collectors.toList());
                        //记录
                        redisTemplate.set(redisKey, "1",12 * 60 * 60L);//24小时
                    }else{
                        //节假日
                        type = 2;
                        nowSessionInfoList = sessionInfoList.stream().filter(item -> item.getType() == SessionType.HOLIDAY.getCode()).collect(Collectors.toList());
                        //记录
                        redisTemplate.set(redisKey, "0",12 * 60 * 60L);//24小时
                    }
                }else{
                    return BizResultUtil.fail(weekdayInfo.getCode(), weekdayInfo.getMessage());
                }
            }

        }else if(dbActivity.getType() == 2){
            if(nowTime.isAfter(dbActivity.getStartDate()) && nowTime.isBefore(dbActivity.getEndDate())){
                type = 3;
                nowSessionInfoList = sessionInfoList.stream().filter(item -> item.getType() == SessionType.CUSTOM_DAY.getCode()).collect(Collectors.toList());
            }
        }
        if(CollectionUtils.isEmpty(nowSessionInfoList)){
            return BizResultUtil.fail(10002, "当前日期活动未配置场次！");

        }

        var result = Tuples.of(type, nowSessionInfoList);
        return BizResultUtil.success(result);

//        //确定当前场次信息
//        // 情况1: 当前时间小于所有场次，选择最近的场次（第一个场次）
//        if (nowTime.toLocalTime().isBefore(nowSessionInfoList.get(0).getStartTime())) {
//            return BizResultUtil.success(nowSessionInfoList.get(0));
//        }
//
//        // 情况2: 当前时间大于所有场次，提示无可用场次（返回null）
//        if (nowTime.toLocalTime().isAfter(nowSessionInfoList.get(nowSessionInfoList.size() - 1).getEndTime())) {
//            return BizResultUtil.fail(10001, "所有场次已结束");
//        }
//
//        for (int i = 0; i < nowSessionInfoList.size() - 1; i++) {
//            HJSessionInfo session = nowSessionInfoList.get(i);
//            // 情况3: 当前时间处于某一场次中，选择当前场次
//            if ((nowTime.toLocalTime().equals(session.getStartTime()) || nowTime.toLocalTime().isAfter(session.getStartTime()))
//                    && (nowTime.toLocalTime().equals(session.getEndTime()) || nowTime.toLocalTime().isBefore(session.getEndTime()))) {
//                return BizResultUtil.success(session);
//            }
//
//            // 情况4: 当前时间处在相邻两个场次之间，选择当前时间之后的场次
//            HJSessionInfo lastSession = nowSessionInfoList.get(i+1);
//            if (nowTime.toLocalTime().isAfter(session.getEndTime())
//                    && nowTime.toLocalTime().isBefore(lastSession.getStartTime())) {
//                return BizResultUtil.success(lastSession);
//            }
//        }
//
//        return BizResultUtil.fail(10003, "无可用场次");
    }


    /**
     * 获取下一场次信息
     */
    public BizResult<HJSessionInfo> getNextSessionInfo(long mallId){

        //查询活动配置
        Criteria activityCriteria = Criteria.where(DBConsts.MAll_ID).is(mallId);
        HJOnlineQueueActivity dbActivity = queueActivityRepository.queryOne(activityCriteria);
        if(dbActivity == null){
            return BizResultUtil.fail(0, "此排队活动不存在！");
        }

        //查询 场次配置
        Criteria sessionCriteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("ActivityId").is(dbActivity.getId());
        List<HJSessionInfo> sessionInfoList = sessionInfoRepository.query(sessionCriteria, query -> query.with(Sort.by(Sort.Direction.ASC, "StartTime")));
        if(CollectionUtils.isEmpty(sessionInfoList)){
            return BizResultUtil.fail(0, "此排队活动未配置场次！");
        }

        //查询当前日期
        LocalDateTime nowTime = LocalDateTime.now();
        //查询当前场次
        List<HJSessionInfo> nowSessionInfoList = new ArrayList<>();
        if(dbActivity.getType() == 1){
            //周期 活动
            var dayString = DateTimeUtil.getLocalDateTimeToStr(nowTime, DateTimeUtil.YEAR_MONTH_DAY_FORMAT);
            //region 加缓存
            var redisKey = String.format("%d_%s", mallId, dayString);
            if(redisTemplate.exists(redisKey)){
                var isWeekday = redisTemplate.get(redisKey);
                if(isWeekday.equals("1")){
                    //工作日
                    nowSessionInfoList = sessionInfoList.stream().filter(item -> item.getType() == SessionType.WORKDAY.getCode()).collect(Collectors.toList());
                }else if(isWeekday.equals("0")){
                    //节假日
                    nowSessionInfoList = sessionInfoList.stream().filter(item -> item.getType() == SessionType.HOLIDAY.getCode()).collect(Collectors.toList());
                }
            }else{
                var weekdayInfo = commonClient.GetHoliday(new GetHolidayRequest(LocalDateTime.now()));
                if(weekdayInfo.getCode() == 1 && weekdayInfo.getData() != null){
                    if(weekdayInfo.getData().IsWeekday){
                        //工作日
                        nowSessionInfoList = sessionInfoList.stream().filter(item -> item.getType() == SessionType.WORKDAY.getCode()).collect(Collectors.toList());
                        //记录
                        redisTemplate.set(redisKey, "1",12 * 60 * 60L);//24小时
                    }else{
                        //节假日
                        nowSessionInfoList = sessionInfoList.stream().filter(item -> item.getType() == SessionType.HOLIDAY.getCode()).collect(Collectors.toList());
                        //记录
                        redisTemplate.set(redisKey, "0",12 * 60 * 60L);//24小时
                    }
                }else{
                    return BizResultUtil.fail(weekdayInfo.getCode(), weekdayInfo.getMessage());
                }
            }

        }else if(dbActivity.getType() == 2){
            nowSessionInfoList = sessionInfoList.stream().filter(item -> item.getType() == SessionType.CUSTOM_DAY.getCode()).collect(Collectors.toList());
        }
        if(CollectionUtils.isEmpty(nowSessionInfoList)){
            return BizResultUtil.fail(10002, "当前日期活动未配置场次！");

        }

        //确定当前场次信息
        // 情况1: 当前时间小于所有场次，选择最近的场次（第一个场次）
        if (nowTime.toLocalTime().isBefore(nowSessionInfoList.get(0).getStartTime())) {
            return BizResultUtil.success(nowSessionInfoList.get(0));
        }

        // 情况2: 当前时间大于所有场次，提示无可用场次（返回null）
        if (nowTime.toLocalTime().isAfter(nowSessionInfoList.get(nowSessionInfoList.size() - 1).getEndTime())) {
            return BizResultUtil.fail(10001, "所有场次已结束");
        }

        for (int i = 0; i <= nowSessionInfoList.size() - 1; i++) {
            HJSessionInfo session = nowSessionInfoList.get(i);
            // 情况3: 当前时间处于某一场次中，选择当前场次
            if ((nowTime.toLocalTime().equals(session.getStartTime()) || nowTime.toLocalTime().isAfter(session.getStartTime()))
                    && (nowTime.toLocalTime().equals(session.getEndTime()) || nowTime.toLocalTime().isBefore(session.getEndTime()))) {
                return BizResultUtil.success(session);
            }

            // 情况4: 当前时间处在相邻两个场次之间，选择当前时间之后的场次
            if(i < nowSessionInfoList.size()-1){
                HJSessionInfo lastSession = nowSessionInfoList.get(i+1);
                if (nowTime.toLocalTime().isAfter(session.getEndTime())
                        && nowTime.toLocalTime().isBefore(lastSession.getStartTime())) {
                    return BizResultUtil.success(lastSession);
                }
            }
        }

        return BizResultUtil.fail(10003, "无可用场次");
    }



    public FillQueueInfoResponse confirmQueue(FillQueueInfoRequest request){

        var result = new FillQueueInfoResponse();

        Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        HJOnlineQueueActivity dbActivity = queueActivityRepository.queryOne(whereCriteria);
        if(dbActivity == null){
            throw new BizException(0, "未查询到相关活动！");
        }
        LocalDateTime nowTime = LocalDateTime.now();

        //短期活动时间 限制
        if(dbActivity.getType() != null && dbActivity.getType() == 2){
            if(dbActivity.getStartDate().isAfter(nowTime) || dbActivity.getEndDate().isBefore(nowTime)){
                throw new BizException(0, "当前未在活动有效期！");
            }
        }
//        if(dbActivity.getDailyEndTime() != null && dbActivity.getDailyStartTime() != null){
//            // 将 LocalTime 转换为 LocalDateTime，日期部分为当前日期
//            LocalDateTime dailyStartDateTime = LocalDateTime.of(nowTime.toLocalDate(), dbActivity.getDailyStartTime());
//            LocalDateTime dailyEndDateTime = LocalDateTime.of(nowTime.toLocalDate(), dbActivity.getDailyEndTime());
//            if(dailyStartDateTime.isAfter(nowTime) || dailyEndDateTime.isBefore(nowTime)){
//                throw new BizException(0, "当前未在活动开始时间！");
//            }
//        }

        var userInfo = getMallcard(request, true);
        if(userInfo == null){
            throw new BizException(0, "未查询到相关会员信息！");
        }

        //判断是否是黑名单
        Criteria blackCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("RestrictionStatus").is(RestrictionStatus.RESTRICTING.getCode());
        blackCriteria.orOperator(Criteria.where("Mobile").is(userInfo.getMobile()), Criteria.where("UserId").is(request.getUserId()));

        HJBlacklistRecord dbBlacklist = blacklistRecordRepository.queryOne(blackCriteria);
        if(dbBlacklist != null){
            throw new BizException(10001, "当前用户限制排号中！");
        }

        //查询可用排队人数
        LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(),nowTime.getMonth(),nowTime.getDayOfMonth(),0,0,0);;
        Criteria configWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.CREATE_TIME).gte(dayTime);//当天开启排队
        HJQueueConfig config = queueConfigRepository.queryOne(configWhere);
        if(config == null || !config.getOpenQueue()){
            throw new BizException(0, "当前活动排队未开始！");
        }
        if(request.getCount() > config.getMaxQueue() - config.getQueueCount() - config.getEntryCount()){
            throw new BizException(0, "选择排队活动人数超过当前可排队人数！");
        }

        //todo 场次时间替换每日入参时间
        if(config.getSessionEndTime() != null && config.getSessionStartTime() != null){
            // 将 LocalTime 转换为 LocalDateTime，日期部分为当前日期
            if(config.getSessionStartTime().isAfter(nowTime.toLocalTime()) || config.getSessionEndTime().isBefore(nowTime.toLocalTime())){
                throw new BizException(0, "当前未在活动开始时间！");
            }
        }

        Criteria queueWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserID").is(request.getUserId())
                .and(DBConsts.CREATE_TIME).gte(dayTime).and("EntryMethodType").is(1).and("Status").in(1,2);//当天排队
        HJQueueInfo oldQueue = queueInfoRepository.queryOne(queueWhere);
        if(oldQueue != null){
            throw new BizException(0, "当前会员已有待入场排队记录！");
        }

        //查询 申请人限制
        if(dbActivity.getApplicantSetting() != null){
            if(dbActivity.getApplicantSetting().isEnableLimitNumber() && dbActivity.getApplicantSetting().getLimitNumber() < request.getCount()){
                throw new BizException(0, "单次申请最大活动人数超限！");
            }
            if(dbActivity.getApplicantSetting().isEnableLimitFrequency() && dbActivity.getApplicantSetting().getLimitFrequency() > 0){
                //查询当天 该用户 排队次数
                Criteria queuesWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserID").is(request.getUserId()).and("Status").in(1,2,3,4,5).and("QueueTime").gte(dayTime);;
                var queueListCount = queueInfoRepository.count(queuesWhere);
                if(dbActivity.getApplicantSetting().getLimitFrequency() <= queueListCount){
                    throw new BizException(0, "每日最多申请次数超限！");
                }
            }
        }

        //扣减库存 原子性操作
        var cg_card = queueConfigRepository.changeQueueCount(config.getId(), request.getCount());
        if(cg_card == null)
        {
            throw new BizException(0, "排队失败，活动人数已超过可排队人数！");
        }
        if(0 > cg_card.getMaxQueue() - cg_card.getQueueCount() - cg_card.getEntryCount()){
            queueConfigRepository.changeQueueCount(config.getId(), -request.getCount());
            throw new BizException(0, "排队失败，活动人数已超过可排队人数！");
        }
        //todo 同步更新 扣减 场次库存
        sessionInfoRepository.changeRemainingQuota(config.getSessionID(), -request.getCount());

        HJQueueInfo entity = HJQueueInfo.CreateEntity(HJQueueInfo.class);
        entity.setMallid(request.getMallID());
        entity.setNumber(request.getCount());
        List<OperateLog> logs = new ArrayList<>();
        logs.add(new OperateLog(request.getUserId(), userInfo.getMobile(), LocalDateTime.now(), String.format("用户小程序取号")));
        var recordNo = autoIncrementedStringRepository.getNextCode("No", request.getMallID(), HJQueueInfo.class.getName(),
                "RecordNo", "000000");
        entity.setRecordNo(recordNo);
        entity.setEntryMethodType(1);
        var signNO = autoIncrementedStringRepository.getNextId(Long.parseLong(config.getConfigNo()), HJQueueInfo.class.getName(),"SignNo", 0L);
        entity.setSignNo(signNO.toString());
        entity.setActivityID(dbActivity.getId());
        entity.setActivityTitle(dbActivity.getTitle());
        entity.setActivityImage(dbActivity.getImage());
        entity.setConfigID(config.getId());
        entity.setConfigNo(config.getConfigNo());
        if(dbActivity.getQueueSetting() != null){
            entity.setCallAheadTime(dbActivity.getQueueSetting().getCallAheadTime());
        }
        entity.setMobile(userInfo.getMobile());
        entity.setUserID(userInfo.getUID());
        entity.setCardNo(userInfo.getCardNo());
        entity.setCardTitle(userInfo.getCardTitle());
        entity.setCardLevel(userInfo.getCardLevel());
        entity.setCardTypeID(userInfo.getCardTypeID());

        entity.setLogs(logs);
        entity.setStatus(2);
        entity.setQueueTime(LocalDateTime.now());
        //添加 场次 信息
        entity.setSessionTime(config.getSessionTime());
        entity.setSessionID(config.getSessionID());
        entity.getLogs().add(new OperateLog(userInfo.getUID(), userInfo.getMobile(), LocalDateTime.now(), String.format("用户确认取号")));


        //todo 排号 扣减积分
        if(dbActivity.getFeeSetting() != null && dbActivity.getFeeSetting().isEnablePayBonus()){
            //通用 积分配置
            Integer configBonus = dbActivity.getFeeSetting().getBonus();
            //卡级配置
            if(dbActivity.getFeeSetting().isEnableMemberCard()){
                //通过场次信息，查询当前场次 卡级配置
                HJSessionInfo sessionInfo = sessionInfoRepository.queryOne(Criteria.where(DBConsts.MAll_ID)
                        .is(request.getMallID()).and(DBConsts.ID).is(config.getSessionID()));
                if(sessionInfo != null){
                    if(sessionInfo.getType() == SessionType.WORKDAY.getCode()){
                        CardDepositBonusConfig bonusConfig = dbActivity.getFeeSetting().getWorkdayBonusConfig().stream()
                                .filter(x -> x.getCardLevel() == userInfo.getCardLevel()).findFirst().orElse(null);
                        if(bonusConfig != null){
                            configBonus = bonusConfig.getBonus();
                        }
                    } else if (sessionInfo.getType() == SessionType.HOLIDAY.getCode()){
                        CardDepositBonusConfig bonusConfig = dbActivity.getFeeSetting().getHolidayBonusConfig().stream()
                                .filter(x -> x.getCardLevel() == userInfo.getCardLevel()).findFirst().orElse(null);
                        if(bonusConfig != null){
                            configBonus = bonusConfig.getBonus();
                        }
                    } else if (sessionInfo.getType() == SessionType.CUSTOM_DAY.getCode()){
                        CardDepositBonusConfig bonusConfig = dbActivity.getFeeSetting().getCustomTimeBonusConfig().stream()
                                .filter(x -> x.getCardLevel() == userInfo.getCardLevel()).findFirst().orElse(null);
                        if(bonusConfig != null){
                            configBonus = bonusConfig.getBonus();
                        }
                    }
                }
            }
            //todo 是否首次排号
            if(dbActivity.getFeeSetting().getEnableMonthlyJointDiscount() != null && dbActivity.getFeeSetting().getEnableMonthlyJointDiscount()){
                //查询 用户 当前月 当前卡级排号次数
                if(userInfo.getCardLevel() == 2 && configBonus > 0){
                    Criteria queueCountWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserID").is(userInfo.getUID())
                            .and("Status").ne(5).and("FirstQueuedOfMonth").is(true).and("CardLevel").is(userInfo.getCardLevel()) // 联名会员 卡等级
                            .and("CreateTime").gte(LocalDate.now().withDayOfMonth(1).atStartOfDay());
                    long count = queueInfoRepository.count(queueCountWhere);
                    if(count == 0){
                        //符合 联名会员 当月首次免
                        configBonus = 0;
                        entity.setFirstQueuedOfMonth(true);
                    }
                }
            }

            //计算  实际支付 积分
            int payBonus = request.getCount() * configBonus;
            if(payBonus > userInfo.getBonus()){

                queueConfigRepository.changeQueueCount(config.getId(), -request.getCount());
                //todo 同步更新 返还 场次库存
                sessionInfoRepository.changeRemainingQuota(config.getSessionID(), request.getCount());

                throw new BizException(0, "会员剩余积分不足");
            }

            if(payBonus > 0){
                //region 抵扣积分
                ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
                String reduceFeeMsg = "";

                BonusPostRequest bonusPost = new BonusPostRequest();
                bonusPost.setBonus(-payBonus);
                bonusPost.setBonusAction(2000);
                bonusPost.setBonusTime(LocalDateTime.now());
                bonusPost.setCreatorID(userInfo.getUID());
                bonusPost.setMallID(request.getMallID());
                bonusPost.setReason("儿童乐园线上排号-支付积分");
                bonusPost.setUserID(userInfo.getUID());
                bonusPost.setCost(0);
                bonusPost.setPwd("");
                bonusPost.setRefID(request.getMallID() + "_" + userInfo.getUID() + "_" + entity.getRecordNo());

                entity.setBonusRefID(bonusPost.getRefID());
                entity.setPayBonus(payBonus);

                try {

                    entity.getLogs().add(new OperateLog(userInfo.getUID(), userInfo.getMobile(), LocalDateTime.now(), String.format("用户发起积分支付")));
                    var bonusResult = clientUser.ModifyVipBonus(bonusPost);
                    if (bonusResult.getCode() != 1) {
                        reduceFeeStatus = ReduceFeeStatusEnum.Failed;
                        reduceFeeMsg = bonusResult.getMessage();
                    }
                } catch (Exception ex) {
                    reduceFeeStatus = ReduceFeeStatusEnum.Timeout;
                    reduceFeeMsg = ex.getMessage();
                }
                if (reduceFeeStatus == ReduceFeeStatusEnum.Failed || reduceFeeStatus == ReduceFeeStatusEnum.Timeout) {
                    entity.setStatus(5);//积分支付失败
                    entity.setBonusStatus(-1);
                    entity.getLogs().add(new OperateLog(userInfo.getUID(), userInfo.getMobile(), LocalDateTime.now(), String.format("积分支付失败: %s", reduceFeeMsg)));

                    queueInfoRepository.saveEntity(entity);
                    queueConfigRepository.changeQueueCount(config.getId(), -request.getCount());
                    //todo 同步更新 返还 场次库存
                    sessionInfoRepository.changeRemainingQuota(config.getSessionID(), request.getCount());

                    throw new BizException(0, "线上排号支付积分失败");
                }

                //endregion
                entity.setBonusStatus(1);
                entity.getLogs().add(new OperateLog(userInfo.getUID(), userInfo.getMobile(), LocalDateTime.now(), "支付积分成功"));
            }else{
                entity.getLogs().add(new OperateLog(userInfo.getUID(), userInfo.getMobile(), LocalDateTime.now(), "优惠免积分"));
            }

        }

        entity = queueInfoRepository.saveEntity(entity);

        result.setId(entity.getId());
        result.setRecordNo(recordNo);

        //region 发消息模板 推送消息
        try {
            CompletableFuture.runAsync( () -> {
//            asyncService.asyncDo(() -> {
                var sendRequest = new SendMessageRequest();
                sendRequest.Module = "custombusiness";
                sendRequest.Event = "HuiJuActivityConfirmQueueNotice";//确认排队

                //查询可用排队人数
                Criteria queueCountWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).ne(result.getId()).and("QueueTime").gte(dayTime)
                        .and("SessionID").is(config.getSessionID())
                        .and("EntryMethodType").is(1).and("Status").in(1,2);//当天排队
//                long queueCount = 0;
//                List<HJQueueInfo> queueInfoList = queueInfoRepository.query(queueCountWhere);
//                if(!CollectionUtils.isEmpty(queueInfoList)){
//                    queueCount = queueInfoList.stream().mapToInt(HJQueueInfo::getNumber).sum();
//                }
                long queueCount = queueInfoRepository.count(queueCountWhere);
                Map<String, String> parameters = new HashMap<>();
                parameters.put("Title", dbActivity.getTitle());// String.format("%s,%s,下单成功", ServiceTypeEnum.getDesc(entity.getType()), entity.getName()));
                parameters.put("SignNo", signNO.toString());
                parameters.put("Number", String.valueOf(request.getCount()));
                parameters.put("QueueCount", String.format("%d", queueCount));//还需等待xx人
                parameters.put("WaitTime", "0 min");
                parameters.put("QueueStatus", "取号成功");
                sendRequest.Parameters = parameters;
                sendRequest.MallId = request.getMallID();
                var userAuth = new UserAuth();
                userAuth.UserId = request.getUserId();
                userAuth.UserType = 1;
                sendRequest.UserAuth = userAuth;
                messageCenterClient.sendMessage(sendRequest);
            });
        } catch (Exception exception) {

        }
        //endregion

        return result;
    }


    public BizResult<BlackInfoResponse> getBlacklistInfo(BaseUserIdRequest request){

        var userInfo = getMallcard(request, true);
        if(userInfo == null){
            throw new BizException(0, "未查询到相关会员信息！");
        }

        //判断是否是黑名单
        Criteria blackCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("RestrictionStatus").is(RestrictionStatus.RESTRICTING.getCode());
        blackCriteria.orOperator(Criteria.where("Mobile").is(userInfo.getMobile()), Criteria.where("UserId").is(request.getUserId()));

        HJBlacklistRecord dbBlacklist = blacklistRecordRepository.queryOne(blackCriteria);
        if(dbBlacklist == null){
            return BizResultUtil.fail(0, "无限制");
        }

        BlackInfoResponse result = ModelConverterUtil.toVo(dbBlacklist, BlackInfoResponse.class);
        // 查询黑名单规则
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        HJBlacklistConfig config = blacklistConfigRepository.queryOne(criteria);
        if(config != null){
            result.setCustomerService(config.getCustomerService());
        }
        return BizResultUtil.success(result);
    }

    /**
     * 排队活动规则
     */
    public BizResult<String> getActivityConfig(BaseMallIDRequest request){

        // 查询活动规则
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        HJOnlineQueueActivity config = queueActivityRepository.queryOne(criteria);

        if(config == null || config.getQueueSetting() == null || StringUtils.isEmpty(config.getActivityRule())){
            return BizResultUtil.fail(0, "查询活动规则异常");
        }
        return BizResultUtil.success(config.getActivityRule());
    }



    @Deprecated
    public FillQueueInfoResponse fillQueueInfo(FillQueueInfoRequest request){

        var result = new FillQueueInfoResponse();

        Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        HJOnlineQueueActivity dbActivity = queueActivityRepository.queryOne(whereCriteria);
        if(dbActivity == null){
            throw new BizException(0, "未查询到相关活动！");
        }
        LocalDateTime nowTime = LocalDateTime.now();

        //短期活动时间 限制
        if(dbActivity.getType() != null && dbActivity.getType() == 2){
            if(dbActivity.getStartDate().isAfter(nowTime) || dbActivity.getEndDate().isBefore(nowTime)){
                throw new BizException(0, "当前未在活动有效期！");
            }
        }
//        if(dbActivity.getDailyEndTime() != null && dbActivity.getDailyStartTime() != null){
//            // 将 LocalTime 转换为 LocalDateTime，日期部分为当前日期
//            LocalDateTime dailyStartDateTime = LocalDateTime.of(nowTime.toLocalDate(), dbActivity.getDailyStartTime());
//            LocalDateTime dailyEndDateTime = LocalDateTime.of(nowTime.toLocalDate(), dbActivity.getDailyEndTime());
//            if(dailyStartDateTime.isAfter(nowTime) || dailyEndDateTime.isBefore(nowTime)){
//                throw new BizException(0, "当前未在活动开始时间！");
//            }
//        }

        var userInfo = getMallcard(request, true);
        if(userInfo == null){
            throw new BizException(0, "未查询到相关会员信息！");
        }

        //查询可用排队人数
        LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(),nowTime.getMonth(),nowTime.getDayOfMonth(),0,0,0);;
        Criteria configWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.CREATE_TIME).gte(dayTime);//当天开启排队
        HJQueueConfig config = queueConfigRepository.queryOne(configWhere);
        if(config == null){
            throw new BizException(0, "当前活动排队未开始！");
        }
        if(request.getCount() > config.getMaxQueue() - config.getQueueCount() - config.getEntryCount()){
            throw new BizException(0, "选择排队活动人数超过当前可排队人数！");
        }

        //todo 场次时间替换每日入参时间
        if(config.getSessionEndTime() != null && config.getSessionStartTime() != null){
            // 将 LocalTime 转换为 LocalDateTime，日期部分为当前日期
            if(config.getSessionStartTime().isAfter(nowTime.toLocalTime()) || config.getSessionEndTime().isBefore(nowTime.toLocalTime())){
                throw new BizException(0, "当前未在活动开始时间！");
            }
        }

        Criteria queueWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserID").is(request.getUserId())
                .and(DBConsts.CREATE_TIME).gte(dayTime).and("EntryMethodType").is(1).and("Status").in(1,2);//当天排队
        HJQueueInfo queueInfo = queueInfoRepository.queryOne(queueWhere);
        if(queueInfo != null){
            throw new BizException(0, "当前会员已有待入场排队记录！");
        }

        //查询 申请人限制
        if(dbActivity.getApplicantSetting() != null){
            if(dbActivity.getApplicantSetting().isEnableLimitNumber() && dbActivity.getApplicantSetting().getLimitNumber() < request.getCount()){
                throw new BizException(0, "单次申请最大活动人数超限！");
            }
            if(dbActivity.getApplicantSetting().isEnableLimitFrequency() && dbActivity.getApplicantSetting().getLimitFrequency() > 0){
                //查询当天 该用户 排队次数
                Criteria queuesWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserID").is(request.getUserId()).and("Status").in(1,2,3,4,5).and("QueueTime").gte(dayTime);;
                var queueListCount = queueInfoRepository.count(queuesWhere);
                if(dbActivity.getApplicantSetting().getLimitFrequency() <= queueListCount){
                    throw new BizException(0, "每日最多申请次数超限！");
                }
            }
        }

//        //查 询 是否 被惩罚
//        if(dbActivity.getQueueSetting() != null && dbActivity.getQueueSetting().isEnableNoShowPenalty()){
//            //是否开启排队未入场惩罚的开关
//            if(dbActivity.getQueueSetting().getNoShowPenaltyMoths() > 0 && dbActivity.getQueueSetting().getNoShowLimit() > 0 && dbActivity.getQueueSetting().getNoShowPenaltyDurationMonths() > 0){
//                LocalDateTime penaltyMoths = nowTime.minusMonths(dbActivity.getQueueSetting().getNoShowPenaltyMoths());
//                Criteria queuesWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserID").is(request.getUserId()).and("Status").is(3).and("QueueTime").gte(penaltyMoths);;
//                var queueListCount = queueInfoRepository.count(queuesWhere);
//                if(queueListCount >= dbActivity.getQueueSetting().getNoShowLimit()){
//                    //满足条件
//
//                }
//            }
//        }


        HJQueueInfo entity = HJQueueInfo.CreateEntity(HJQueueInfo.class);
        entity.setMallid(request.getMallID());
        entity.setNumber(request.getCount());
        List<OperateLog> logs = new ArrayList<>();
        logs.add(new OperateLog(request.getUserId(), userInfo.getMobile(), LocalDateTime.now(), String.format("用户小程序取号")));
        var recordNo = autoIncrementedStringRepository.getNextCode("No", request.getMallID(), HJQueueInfo.class.getName(),
                "RecordNo", "000000");
        entity.setRecordNo(recordNo);
        entity.setEntryMethodType(1);
        var signNO = autoIncrementedStringRepository.getNextId(Long.parseLong(config.getConfigNo()), HJQueueInfo.class.getName(),"SignNo", 0L);
        entity.setSignNo(signNO.toString());
        entity.setQueueTime(LocalDateTime.now());
        entity.setActivityID(dbActivity.getId());
        entity.setActivityTitle(dbActivity.getTitle());
        entity.setActivityImage(dbActivity.getImage());
        entity.setConfigID(config.getId());
        entity.setConfigNo(config.getConfigNo());
        if(dbActivity.getQueueSetting() != null){
            entity.setCallAheadTime(dbActivity.getQueueSetting().getCallAheadTime());
        }

        entity.setMobile(userInfo.getMobile());
        entity.setUserID(userInfo.getUID());
        entity.setCardNo(userInfo.getCardNo());
        entity.setCardTitle(userInfo.getCardTitle());


        entity.setLogs(logs);
        entity.setStatus(0);
        entity = queueInfoRepository.saveEntity(entity);

        result.setId(entity.getId());
        result.setRecordNo(recordNo);

        return result;
    }


    public GetQueueInfoResponse getQueueInfo(IdRequest request){

        Criteria whereQueue = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        HJQueueInfo queueInfo = queueInfoRepository.queryOne(whereQueue);
        if(queueInfo == null){
            throw new BizException(0, "未查询到相关排号信息！");
        }

        Criteria whereActivity = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(queueInfo.getActivityID());
        HJOnlineQueueActivity queueActivity = queueActivityRepository.queryOne(whereActivity);
        if(queueActivity == null){
            throw new BizException(0, "未查询到相关活动信息！");
        }

        Criteria configWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(queueInfo.getConfigID());
        HJQueueConfig config = queueConfigRepository.queryOne(configWhere);
        if(config == null){
            throw new BizException(0, "未查询到相关排队信息！");
        }

        GetQueueInfoResponse result = ModelConverterUtil.toVo(queueInfo, GetQueueInfoResponse.class);
        result.setQueueCount(config.getQueueCount());
        if(queueActivity.getEntryMethodType() != null && (queueActivity.getEntryMethodType() == 0 || queueActivity.getEntryMethodType() == 1)){
            var queueSetting = queueActivity.getQueueSetting();
            result.setQueueDes(queueSetting.getQueueDes());
            result.setCallAheadTime(queueSetting.getCallAheadTime());
            result.setEnableNoShowPenalty(queueSetting.isEnableNoShowPenalty());
            result.setNoShowPenaltyMoths(queueSetting.getNoShowPenaltyMoths());
            result.setNoShowLimit(queueSetting.getNoShowLimit());
            result.setNoShowPenaltyDurationMonths(queueSetting.getNoShowPenaltyDurationMonths());
            result.setRemark(queueSetting.getRemark());
        }

        //计算 等位时长、等位人数(排队中、已叫号未入场)
        LocalDateTime nowTime = LocalDateTime.now();
        LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(),nowTime.getMonth(),nowTime.getDayOfMonth(),0,0,0);
        LocalDateTime queueTime = queueInfo.getCreateTime();
        if(queueInfo.getQueueTime() != null){
            queueTime = queueInfo.getQueueTime();
        }
        Criteria waitCountWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).ne(queueInfo.getId())
                .and("SessionID").is(config.getSessionID()) //过滤 当前场次排队信息
                .and("EntryMethodType").is(1).and("Status").in(1,2);
        waitCountWhere.andOperator(Criteria.where("QueueTime").gt(dayTime).andOperator(
                Criteria.where("QueueTime").lt(queueTime)
        ));

        long waitCount = queueInfoRepository.count(waitCountWhere); // 0;// queueInfoRepository.count(waitCountWhere);
//        List<HJQueueInfo> queueInfoList = queueInfoRepository.query(waitCountWhere);
//        if(!CollectionUtils.isEmpty(queueInfoList)){
//            waitCount = queueInfoList.stream().mapToInt(HJQueueInfo::getNumber).sum();
//        }
        result.setWaitCount(waitCount);
        if(queueInfo.getQueueTime() != null){
            ZonedDateTime zonedDateTime = queueInfo.getQueueTime().atZone(ZoneId.systemDefault());
            Instant instant = zonedDateTime.toInstant();
            Instant now = Instant.now();
            Duration duration = Duration.between(instant, now);
            long minutes = duration.toMinutes();
            result.setWaitTime(minutes);
        }
        return result;
    }


    @Deprecated
    public FillQueueInfoResponse confirmQueueInfo(IdRequest request){

        Criteria queueWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        HJQueueInfo queueInfo = queueInfoRepository.queryOne(queueWhere);
        if(queueInfo == null){
            throw new BizException(0, "未查询到已填写排号信息！");
        }
        //修改 config 表
        Criteria configWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(queueInfo.getConfigID());
        HJQueueConfig config = queueConfigRepository.queryOne(configWhere);
        if(config == null){
            throw new BizException(0, "未查询到相关排队信息！");
        }
        if(queueInfo.getNumber() > config.getMaxQueue() - config.getQueueCount() - config.getEntryCount()){
            throw new BizException(0, "排队活动人数已超过当前可排队人数！");
        }

        //扣减库存 原子性操作
        var cg_card = queueConfigRepository.changeQueueCount(config.getId(), queueInfo.getNumber());
        if(cg_card == null)
        {
            throw new BizException(0, "排队失败，活动人数已超过可排队人数！");
        }
        if(0 > cg_card.getMaxQueue() - cg_card.getQueueCount() - cg_card.getEntryCount()){
            queueConfigRepository.changeQueueCount(config.getId(), -queueInfo.getNumber());
            throw new BizException(0, "排队失败，活动人数已超过可排队人数！");
        }
        //todo 同步更新 扣减 场次库存
        sessionInfoRepository.changeRemainingQuota(config.getSessionID(), -queueInfo.getNumber());

        HJQueueInfo dbEntity = queueInfo.CreateEntity();
        dbEntity.setLogs(queueInfo.getLogs());
        dbEntity.setStatus(2);
        dbEntity.setQueueTime(LocalDateTime.now());
        dbEntity.getLogs().add(new OperateLog(queueInfo.getUserID(), queueInfo.getMobile(), LocalDateTime.now(), String.format("用户确认取号")));
        queueInfoRepository.saveEntity(dbEntity);


        FillQueueInfoResponse result = new FillQueueInfoResponse();
        result.setId(queueInfo.getId());
        result.setRecordNo(queueInfo.getRecordNo());
        result.setStatus(2);

        //region 发消息模板 推送消息
        try {
            CompletableFuture.runAsync( () -> {
//            asyncService.asyncDo(() -> {
                var sendRequest = new SendMessageRequest();
                sendRequest.Module = "custombusiness";
                sendRequest.Event = "HuiJuActivityConfirmQueueNotice";//确认排队

                //查询可用排队人数
                LocalDateTime nowTime = LocalDateTime.now();
                LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(),nowTime.getMonth(),nowTime.getDayOfMonth(),0,0,0);;

                Criteria queueCountWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).ne(request.getId()).and("QueueTime").gte(dayTime)
                        .and("SessionID").is(config.getSessionID()) //过滤 当前场次排队信息
                        .and("EntryMethodType").is(1).and("Status").in(1,2);//当天排队
//                long queueCount = 0;
//                List<HJQueueInfo> queueInfoList = queueInfoRepository.query(queueCountWhere);
//                if(!CollectionUtils.isEmpty(queueInfoList)){
//                    queueCount = queueInfoList.stream().mapToInt(HJQueueInfo::getNumber).sum();
//                }
                long queueCount = queueInfoRepository.count(queueCountWhere);
                Map<String, String> parameters = new HashMap<>();
                parameters.put("Title", queueInfo.getActivityTitle());// String.format("%s,%s,下单成功", ServiceTypeEnum.getDesc(entity.getType()), entity.getName()));
                parameters.put("SignNo", queueInfo.getSignNo());
                parameters.put("Number", queueInfo.getNumber().toString());
                parameters.put("QueueCount", String.format("%d", queueCount));//还需等待xx人
                parameters.put("WaitTime", "0 min");
                parameters.put("QueueStatus", "取号成功");
                sendRequest.Parameters = parameters;
                sendRequest.MallId = request.getMallID();
                var userAuth = new UserAuth();
                userAuth.UserId = request.getUserId();
                userAuth.UserType = 1;
                sendRequest.UserAuth = userAuth;
                messageCenterClient.sendMessage(sendRequest);
            });
        } catch (Exception exception) {

        }
        //endregion


        return result;
    }


    public Boolean cancelQueueInfo(IdRequest request){

        Criteria queueWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        HJQueueInfo queueInfo = queueInfoRepository.queryOne(queueWhere);
        if(queueInfo == null){
            throw new BizException(0, "未查询到相关排号信息！");
        }
        if(queueInfo.getStatus() != 2){
            throw new BizException(0, "当前排号状态异常不能取消排队！");
        }

        //扣减库存 原子性操作
        var cg_card = queueConfigRepository.changeQueueCount(queueInfo.getConfigID(), -queueInfo.getNumber());
        if(cg_card == null)
        {
            throw new BizException(0, "操作异常！");
        }
        //todo 同步更新 返还 场次库存
        sessionInfoRepository.changeRemainingQuota(queueInfo.getSessionID(), queueInfo.getNumber());

        HJQueueInfo dbEntity = queueInfo.CreateEntity();
        dbEntity.setLogs(queueInfo.getLogs());
        dbEntity.setStatus(5);
        dbEntity.getLogs().add(new OperateLog(queueInfo.getUserID(), queueInfo.getMobile(), LocalDateTime.now(), String.format("用户取消排号")));
        queueInfoRepository.saveEntity(dbEntity);

        //todo 用户主动取消排号，需要返还用户积分
        revokePayBonus(queueInfo);

        //region 发消息模板 推送消息
        try {
            CompletableFuture.runAsync( () -> {
//            asyncService.asyncDo(() -> {
                var sendRequest = new SendMessageRequest();
                sendRequest.Module = "custombusiness";
                sendRequest.Event = "HuiJuActivityQueueCancelNotice";// 取消排队

                Map<String, String> parameters = new HashMap<>();
                parameters.put("Title", queueInfo.getActivityTitle());
                parameters.put("SignNo", queueInfo.getSignNo());
                parameters.put("QueueStatus", "已取消");
                sendRequest.Parameters = parameters;
                sendRequest.MallId = request.getMallID();
                var userAuth = new UserAuth();
                userAuth.UserId = request.getUserId();
                userAuth.UserType = 1;
                sendRequest.UserAuth = userAuth;
                messageCenterClient.sendMessage(sendRequest);
            });
        } catch (Exception exception) {

        }
        //endregion

        return true;
    }


    /**
     * 取消排号 - 回滚积分支付
     */
    public void  revokePayBonus(HJQueueInfo order){
        //todo 归还积分
        if(order.getPayBonus() != null && order.getPayBonus() > 0 && order.getBonusStatus() == 1){
            //查记录
            Criteria wherePoint = Criteria.where(DBConsts.MAll_ID).is(order.getMallid()).and(DBConsts.ID).is(order.getId());
            HJQueueInfo queueRecord = queueInfoRepository.queryOne(wherePoint, true);
            if(queueRecord != null && queueRecord.getBonusStatus() == 1){
                HJQueueInfo dbEntity = queueRecord.CreateEntity();
                OperateLog log = null;
                //region 回滚积分
                try {
                    ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest = new ModifyVipBonusRevokeRequest();
                    modifyVipBonusRevokeRequest.setMallID(order.getMallid());
                    modifyVipBonusRevokeRequest.setUserID(order.getUserID());
                    modifyVipBonusRevokeRequest.setBonusAction(2000);
                    modifyVipBonusRevokeRequest.setBonus(order.getPayBonus());
                    modifyVipBonusRevokeRequest.setRollBackRefID(order.getBonusRefID() + "_Revoke");
                    modifyVipBonusRevokeRequest.setRefID(order.getBonusRefID());
                    modifyVipBonusRevokeRequest.setReason("儿童乐园线上排号-支付积分回滚");
                    var revokeResult = clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
                    if(revokeResult.getCode() == 1){
//                        dbEntity.getLogs().add(new OperateLog(queueRecord.getUserID(), queueRecord.getMobile(), LocalDateTime.now(),
//                                String.format("回滚积分成功")));
                        dbEntity.setBonusStatus(2);
                        log = new OperateLog(queueRecord.getUserID(), queueRecord.getMobile(), LocalDateTime.now(),
                                String.format("回滚积分成功"));
                    }else{
//                        dbEntity.getLogs().add(new OperateLog(queueRecord.getUserID(), queueRecord.getMobile(), LocalDateTime.now(),
//                                String.format("回滚积分失败: %s", revokeResult.getMessage())));
                        dbEntity.setBonusStatus(-2);
                        log = new OperateLog(queueRecord.getUserID(), queueRecord.getMobile(), LocalDateTime.now(),
                                String.format("回滚积分失败: %s", revokeResult.getMessage()));
                    }
                }catch (Exception ex){
//                    dbEntity.getLogs().add(new OperateLog(queueRecord.getUserID(), queueRecord.getMobile(), LocalDateTime.now(),
//                            String.format("回滚积分失败: %s", ex.getMessage())));
                    dbEntity.setBonusStatus(-2);
                    log = new OperateLog(queueRecord.getUserID(), queueRecord.getMobile(), LocalDateTime.now(),
                            String.format("回滚积分失败: %s", ex.getMessage()));
                }
                //endregion
                queueInfoRepository.updateQueueBonusStatus(dbEntity, log);
            }
        }
    }


    /**
     * 查询黑名单配置、过号信息、加入黑名单
     */
    public void checkMissedNumber(HJQueueInfo order){

        Criteria blackWhere = Criteria.where(DBConsts.MAll_ID).is(order.getMallid());
        HJBlacklistConfig blacklistConfig = blacklistConfigRepository.queryOne(blackWhere);
        if(blacklistConfig != null && blacklistConfig.getMissedCallLimit() > 0 && blacklistConfig.getQueueRestrictionCount() > 0){
            //查询 用户 当前月 过号次数
            Criteria queueWhere = Criteria.where(DBConsts.MAll_ID).is(order.getMallid()).and("UserID").is(order.getUserID())
                    .and("Status").is(3)
                    .and("CreateTime").gte(LocalDate.now().withDayOfMonth(1).atStartOfDay());

            long missedCount = queueInfoRepository.count(queueWhere);
            if(missedCount >= blacklistConfig.getMissedCallLimit()) {

                //加入黑名单
                HJBlacklistRecord blacklistRecord = HJBlacklistRecord.CreateEntity(HJBlacklistRecord.class);
                var recordNo = autoIncrementedStringRepository.getNextCode("BN", order.getMallid(), HJBlacklistRecord.class.getName(),
                        "RecordNo", "000000");
                blacklistRecord.setRecordNo(recordNo);
                blacklistRecord.setMallid(order.getMallid());
                blacklistRecord.setUserId(order.getUserID());
                blacklistRecord.setMobile(order.getMobile());

                //补充黑名单用户昵称
                GetUserRequest userRequest = new GetUserRequest(order.getMallid(), order.getMobile(), 0);
                var userInfo = clientUser.getUser(userRequest);
                if (userInfo != null && userInfo.getCode() == 1) {
                    blacklistRecord.setNickName(userInfo.getData().getNickName());
                }
                blacklistRecord.setViolationType(ViolationType.MISSED_CALL_VIOLATION.getCode());
                blacklistRecord.setAddType(BlacklistAddType.AUTO_ADD.getCode());
                blacklistRecord.setRemarks("过号次数超过上限");
                blacklistRecord.setRestrictionPeriod(blacklistConfig.getQueueRestrictionCount());
                blacklistRecord.setRestrictionStatus(RestrictionStatus.RESTRICTING.getCode());
                if(blacklistRecord.getRestrictionPeriod() != null && blacklistRecord.getRestrictionPeriod() > 0){
                    // 计算解除时间 - 增加指定月数后的23点59分59秒
                    LocalDateTime now = LocalDateTime.now();
                    LocalDateTime releaseTime = now.plusMonths(blacklistRecord.getRestrictionPeriod())
                            .withHour(23)
                            .withMinute(59)
                            .withSecond(59);
                    blacklistRecord.setReleaseTime(releaseTime);
                }

                // 添加操作日志
                List<OperateLog> logs = new ArrayList<>();
                logs.add(new OperateLog(0, "定时任务", LocalDateTime.now(),
                        String.format("添加黑名单，违规类型：%s，限制周期：%s",
                                ViolationType.getByCode(blacklistRecord.getViolationType()).getDesc(),
                                blacklistRecord.getRestrictionPeriod() != null ? blacklistRecord.getRestrictionPeriod() + "个月" : "永久")));
                blacklistRecord.setLogs(logs);

                // 保存黑名单记录
                blacklistRecordRepository.saveEntity(blacklistRecord);
            }
        }

    }


    //endregion api


    //region Service OA API  已废弃，迁移至  HJActivityOAService
    public GetQueueConfigResponse GetQueueConfig(GetQueueConfigRequest request){

        GetQueueConfigResponse response = new GetQueueConfigResponse();

        LocalDateTime nowTime = LocalDateTime.now();
        LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(),nowTime.getMonth(),nowTime.getDayOfMonth(),0,0,0);;
        Criteria configWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.CREATE_TIME).gte(dayTime);//当天开启排队
        HJQueueConfig config = queueConfigRepository.queryOne(configWhere);
        if(config == null){
            response.setOpenQueue(false);
            return response;
        }
        response.setOpenQueue(true);
        if(config.getOpenQueue() != null){
            response.setOpenQueue(config.getOpenQueue());
        }
        response.setConfigNo(config.getConfigNo());
        response.setId(config.getId());
        response.setQueueCount(config.getQueueCount());
        response.setRemainCount(config.getMaxQueue() - config.getQueueCount() - config.getEntryCount());
        if(config.getMaxQueue() < config.getQueueCount() + config.getEntryCount()){
            response.setRemainCount(0);
        }

        Criteria queueActivityWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        HJOnlineQueueActivity queueActivity = queueActivityRepository.queryOne(queueActivityWhere);
        if(queueActivity != null){
            if(queueActivity.getQueueSetting() != null){
                response.setAllowOffline(queueActivity.getQueueSetting().isAllowOffline());
            }
            if(queueActivity.getDailyEndTime() != null &&  queueActivity.getDailyEndTime().isBefore(nowTime.toLocalTime())) {
                response.setEndQueue(true); //排队获取已结束，最晚入场时间
            }
            if(queueActivity.getDailyStartTime() != null && queueActivity.getDailyStartTime().isAfter(nowTime.toLocalTime())){
                response.setEndQueue(true); //营业时间未开始，最早入场时间
            }
            if(config.getSessionEndTime() != null && config.getSessionStartTime() != null){
                // 将 LocalTime 转换为 LocalDateTime，日期部分为当前日期
                //排队已结束，最晚入场时间 //排队已结束，未到入场时间
//                if(config.getSessionStartTime().isAfter(nowTime.toLocalTime()) || config.getSessionEndTime().isBefore(nowTime.toLocalTime())){
//                    response.setEndQueue(true);
//                }
            }

            if(queueActivity.getApplicantSetting() != null){
                response.setEnableLimitNumber(queueActivity.getApplicantSetting().isEnableLimitNumber());
                response.setLimitNumber(queueActivity.getApplicantSetting().getLimitNumber());
            }
        }
        return response;

    }

    public Boolean ChangeQueueConfigStatus(ChangeQueueConfigStatusRequest request) {

        Criteria where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        HJQueueConfig queueConfig = queueConfigRepository.queryOne(where);
        if (queueConfig == null) {
            throw new BizException(0, "此排队配置不存在！");
        }
        if (queueConfig.getOpenQueue() != null && queueConfig.getOpenQueue() == request.isOpenQueue()) {
            throw new BizException(0, "此排队状态入参异常！");
        }
        HJQueueConfig entity = queueConfig.CreateEntity();
        entity.setOpenQueue(request.isOpenQueue());
        entity.setLogs(queueConfig.getLogs());
        entity.getLogs().add(new OperateLog(request.getUpdatorID(), request.getUpdator(), LocalDateTime.now(), String.format("猫管家-修改可排队状态: %s", request.isOpenQueue() ? "开启排队" : "关闭排队")));
        queueConfigRepository.saveEntity(entity);

        return true;

    }



    public Boolean UpdateQueueConfig(UpdateQueueConfigRequest request){

        if(request.getMaxQueue() < 0 ){
            request.setMaxQueue(0);
        }
        LocalDateTime nowTime = LocalDateTime.now();
        LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(),nowTime.getMonth(),nowTime.getDayOfMonth(),0,0,0);;
        Criteria configWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.CREATE_TIME).gte(dayTime);//当天开启排队
        HJQueueConfig config = queueConfigRepository.queryOne(configWhere);
        if(config == null){
            //直接新增
            HJQueueConfig entity = HJQueueConfig.CreateEntity(HJQueueConfig.class);
            entity.setMallid(request.getMallID());
            entity.setMaxQueue(request.getMaxQueue());
            var configNo = autoIncrementedStringRepository.getNextCode(""+request.getMallID(), request.getMallID(), HJQueueConfig.class.getName(),
                    "ConfigNo", "0000");
            entity.setConfigNo(configNo);

            List<OperateLog> logs = new ArrayList<>();
            logs.add(new OperateLog(request.getUpdatorID(), request.getUpdator(), LocalDateTime.now(), String.format("猫管家-开启排队：%d 位", request.getMaxQueue())));
            entity.setLogs(logs);

            entity.setCreateTime(LocalDateTime.now());
            entity.setCreator(request.getUpdator());
            entity.setCreatorId(request.getUpdatorID());
            entity.setIsDel(false);
            queueConfigRepository.saveEntity(entity);

            return true;
        }
        HJQueueConfig dbEntity = config.CreateEntity();
        dbEntity.setLogs(config.getLogs());
        dbEntity.getLogs().add(new OperateLog(request.getUpdatorID(), request.getUpdator(), LocalDateTime.now(), String.format("猫管家-修改可排队人数：%d 位", request.getMaxQueue())));
        dbEntity.setMaxQueue(request.getMaxQueue() + config.getQueueCount() + config.getEntryCount());
        dbEntity.setUpdateTime(LocalDateTime.now());
        dbEntity.setUpdator(request.getUpdator());
        dbEntity.setUpdatorId(request.getUpdatorID());
        dbEntity.setOpenQueue(true);

        queueConfigRepository.saveEntity(dbEntity);

        return true;
    }
    public Pager<QueueInfoRecordDTO> GetQueueList(BasePageRequest request){

        var pageInfo = queueInfoRepository.qryQueueInfoListPage(request);
        if(pageInfo != null){
            boolean callWaiting = true;
            for (QueueInfoRecordDTO info : pageInfo.getData()) {
                if(info.getStatus() == 1 && info.getCallTime() != null){
                    ZonedDateTime zonedDateTime = info.getCallTime().atZone(ZoneId.systemDefault());
                    Instant instant = zonedDateTime.toInstant();
                    Instant now = Instant.now();
                    Duration duration = Duration.between(instant, now);
                    long minutes = duration.toMinutes();
                    info.setCallWaitTime(minutes);
                }
//                if(info.getStatus() == 2 && callWaiting){
//                    info.setCallWaiting(callWaiting);
//                    callWaiting = false;
//                }
            }
        }

        return pageInfo;

    }

    public Boolean ChangeQueueStatus(ChangeQueueStatusRequest request){

        HJQueueInfo entity = HJQueueInfo.CreateEntity(HJQueueInfo.class);
        if (request.getStatus() != null) {

            Criteria where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
            HJQueueInfo queueInfo = queueInfoRepository.queryOne(where);
            if (queueInfo == null) {
                throw new BizException(0, "此排队信息不存在！");
            }
            if(queueInfo.getStatus() == request.getStatus()){
                throw new BizException(0, "此排队状态入参异常！");
            }
            //3 4 5
            if(Arrays.asList(3,4,5).contains(queueInfo.getStatus())){
                throw new BizException(0, "此排队信息状态不可变更！");
            }
            entity.setStatus(request.getStatus());
            if(request.getStatus() == 1){
                if(queueInfo.getStatus() != 2){
                    throw new BizException(0, "此排队状态入参异常！");
                }
                entity.setCallTime(LocalDateTime.now());
            }
            if(request.getStatus() == 2){
                if(queueInfo.getStatus() != 1){
                    throw new BizException(0, "此排队状态入参异常！");
                }
                entity.setStatus(1);
            }
            if(request.getStatus() == 5){
                if(queueInfo.getStatus() != 2){
                    throw new BizException(0, "此排队状态入参异常！");
                }
            }

            entity.setId(request.getId());
            entity.setLogs(queueInfo.getLogs());
            if(queueInfo.getLogs() == null)
            {
                entity.setLogs(new ArrayList<>());
            }
            String queueStatusStr = "";
            switch (request.getStatus()){
                case 1:
                    queueStatusStr = "叫号";
                    break;
                case 2:
                    queueStatusStr = "再次叫号";
                    break;
                case 3:
                    queueStatusStr = "过号";
                    break;
                case 4:
                    queueStatusStr = "入场";
                    break;
                case 5:
                    queueStatusStr = "取消排队";
                    break;
                default:
                    break;
            }
            entity.getLogs().add(new OperateLog(request.getUpdatorID(), request.getUpdator(), LocalDateTime.now(), String.format("猫管家-修改排队状态：%s", queueStatusStr)));
            entity.setUpdateTime(LocalDateTime.now());

            if (queueInfoRepository.updateById(entity)) {
                if(request.getStatus() == 3 || request.getStatus() == 4 || request.getStatus() == 5){
                    //修改排队人数
                    var cg_card = queueConfigRepository.changeQueueCount(queueInfo.getConfigID(), -queueInfo.getNumber());
                    //todo 同步更新 返换 场次库存
                    sessionInfoRepository.changeRemainingQuota(queueInfo.getSessionID(), queueInfo.getNumber());

                    if(request.getStatus() == 4){
                        queueConfigRepository.changeEntryCount(queueInfo.getConfigID(), queueInfo.getNumber());
                    }
                }

                //region 发消息模板 推送消息
                try {
                     CompletableFuture.runAsync( () -> {
//                        asyncService.asyncDo(() -> {

                        Criteria queueWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
                        HJQueueInfo dbEntity = queueInfoRepository.queryOne(queueWhere);

                        if(StringUtils.isNotEmpty(dbEntity.getMobile())){
                            //入场状态不做 通知
                            Map<String, String> parameters = new HashMap<>();
                            parameters.put("Title", queueInfo.getActivityTitle());
                            parameters.put("SignNo", queueInfo.getSignNo());
                            long minutes = 0;
                            var sendRequest = new SendMessageRequest();
                            sendRequest.Module = "custombusiness";

                            switch (request.getStatus()){
                                case 1://叫号
                                case 2://再次叫号
                                    sendRequest.Event = "HuiJuActivityQueueSuccessNotice";
                                    if(dbEntity.getQueueTime() != null){
                                        ZonedDateTime zonedDateTime = dbEntity.getQueueTime().atZone(ZoneId.systemDefault());
                                        Instant instant = zonedDateTime.toInstant();
                                        Instant now = Instant.now();
                                        Duration duration = Duration.between(instant, now);
                                        minutes = duration.toMinutes();
                                    }
                                    parameters.put("QueueStatus", String.format("已到号"));
                                    parameters.put("WaitTime", String.format("%d min",minutes));
                                    break;
                                case 3:
                                    sendRequest.Event = "HuiJuActivityQueuePassNotice";//过号
                                    parameters.put("QueueStatus", String.format("已过号"));
                                    break;
                                case 4:
                                    sendRequest.Event = "HuiJuActivityQueueInNotice";//入场
                                    if(dbEntity.getQueueTime() != null && dbEntity.getUpdateTime() != null){
                                        ZonedDateTime zonedDateTime = dbEntity.getQueueTime().atZone(ZoneId.systemDefault());
                                        Instant instant = zonedDateTime.toInstant();

                                        ZonedDateTime nowDateTime = dbEntity.getUpdateTime().atZone(ZoneId.systemDefault());
                                        Instant now = nowDateTime.toInstant();

                                        Duration duration = Duration.between(instant, now);
                                        minutes = duration.toMinutes();
                                    }
                                    parameters.put("QueueStatus", String.format("已入场活动"));
                                    parameters.put("WaitTime", String.format("%d min",minutes));
                                    break;
                                case 5:
                                    sendRequest.Event = "HuiJuActivityQueueCancelNotice";//取消
                                    parameters.put("QueueStatus", String.format("已取消"));
                                    break;
                                default:
                                    break;
                            }

                            sendRequest.Parameters = parameters;
                            sendRequest.MallId = request.getMallID();
                            var userAuth = new UserAuth();
                            userAuth.UserId = queueInfo.getUserID();
                            userAuth.Mobile = queueInfo.getMobile();
                            userAuth.UserType = 1;
                            sendRequest.UserAuth = userAuth;
                            messageCenterClient.sendMessage(sendRequest);
                        }

                        //超前叫号
                        if(request.getStatus() == 1){
                            Criteria configCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(dbEntity.getActivityID());
                            var activityQueue = queueActivityRepository.queryOne(configCriteria);
                            if(activityQueue != null && activityQueue.getEntryMethodType() != null && activityQueue.getEntryMethodType() == 1
                                    && activityQueue.getQueueSetting() != null && activityQueue.getQueueSetting().getAdvanceCall() != null && activityQueue.getQueueSetting().getAdvanceCall() > 0){

                                Criteria queueListWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("QueueTime").gte(dbEntity.getQueueTime()).and("EntryMethodType").is(1).and("Status").is(2).and("IsDel").ne(true);
                                Query query = new Query(queueListWhere);
                                query.limit(activityQueue.getQueueSetting().getAdvanceCall() + 1);
                                ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.ASC, "QueueTime")).with(Sort.by(Sort.Direction.ASC, DBConsts.CREATE_TIME));
                                List<HJQueueInfo> queueInfoList = queueInfoRepository.query(query, sortFunction);

                                //todo 根据当前提前叫号设置的人数，当到达设置的排队人数时发送叫号通知信息，此后每当排队人数减少，系统都自动发送叫号通知信息
                                if(!CollectionUtils.isEmpty(queueInfoList)){
                                    if(activityQueue.getQueueSetting().isAllowAdvance()){
                                        if(queueInfoList.stream().count() <= activityQueue.getQueueSetting().getAdvanceCall() + 1){
                                            for (int i = 1; i <= queueInfoList.size(); i++) {
                                                HJQueueInfo msgQueue = queueInfoList.get(i-1);

                                                var sendRequest = new SendMessageRequest();
                                                sendRequest.Module = "custombusiness";
                                                sendRequest.Event = "HuiJuActivityQueuingNotice";//排队中，进度通知

                                                long minutes = 0;
                                                if(msgQueue.getQueueTime() != null && msgQueue.getUpdateTime() != null){
                                                    ZonedDateTime zonedDateTime = dbEntity.getQueueTime().atZone(ZoneId.systemDefault());
                                                    Instant instant = zonedDateTime.toInstant();

                                                    ZonedDateTime nowDateTime = dbEntity.getUpdateTime().atZone(ZoneId.systemDefault());
                                                    Instant now = nowDateTime.toInstant();

                                                    Duration duration = Duration.between(instant, now);
                                                    minutes = duration.toMinutes();
                                                }
                                                Map<String, String> parameters = new HashMap<>();
                                                parameters.put("Title", msgQueue.getActivityTitle());
                                                parameters.put("SignNo", msgQueue.getSignNo());
                                                parameters.put("CallSignNo", queueInfo.getSignNo());
                                                parameters.put("QueueCount", String.format("%d", i>1 ? i-1 : 0));//还需等待xx 号
                                                parameters.put("WaitTime", String.format("%d min",minutes));
                                                parameters.put("QueueStatus", "即将到号请尽快前往");
                                                sendRequest.Parameters = parameters;
                                                sendRequest.MallId = msgQueue.getMallid();
                                                var userAuth = new UserAuth();
                                                userAuth.UserId = msgQueue.getUserID();
                                                userAuth.Mobile = msgQueue.getMobile();
                                                userAuth.UserType = 1;
                                                sendRequest.UserAuth = userAuth;
                                                messageCenterClient.sendMessage(sendRequest);
                                            }
                                        }
                                    }else {
                                        if(queueInfoList.stream().count() == activityQueue.getQueueSetting().getAdvanceCall() + 1){
                                            HJQueueInfo msgQueue = queueInfoList.get(activityQueue.getQueueSetting().getAdvanceCall());

                                            var sendRequest = new SendMessageRequest();
                                            sendRequest.Module = "custombusiness";
                                            sendRequest.Event = "HuiJuActivityQueuingNotice";//排队中，进度通知

                                            long minutes = 0;
                                            if(msgQueue.getQueueTime() != null && msgQueue.getUpdateTime() != null){
                                                ZonedDateTime zonedDateTime = dbEntity.getQueueTime().atZone(ZoneId.systemDefault());
                                                Instant instant = zonedDateTime.toInstant();

                                                ZonedDateTime nowDateTime = dbEntity.getUpdateTime().atZone(ZoneId.systemDefault());
                                                Instant now = nowDateTime.toInstant();

                                                Duration duration = Duration.between(instant, now);
                                                minutes = duration.toMinutes();
                                            }
                                            Map<String, String> parameters = new HashMap<>();
                                            parameters.put("Title", msgQueue.getActivityTitle());
                                            parameters.put("SignNo", msgQueue.getSignNo());
                                            parameters.put("CallSignNo", queueInfo.getSignNo());
                                            parameters.put("QueueCount", String.format("%d", activityQueue.getQueueSetting().getAdvanceCall()));//还需等待xx 号
                                            parameters.put("WaitTime", String.format("%d min",minutes));
                                            parameters.put("QueueStatus", "即将到号请尽快前往");
                                            sendRequest.Parameters = parameters;
                                            sendRequest.MallId = msgQueue.getMallid();
                                            var userAuth = new UserAuth();
                                            userAuth.UserId = msgQueue.getUserID();
                                            userAuth.Mobile = msgQueue.getMobile();
                                            userAuth.UserType = 1;
                                            sendRequest.UserAuth = userAuth;
                                            messageCenterClient.sendMessage(sendRequest);
                                        }
                                    }
                                }
                            }
                        }

                    });
                } catch (Exception exception) {

                }
                //endregion


                return true;
            }
            throw new BizException(0, "操作失败！");
        }
        throw new BizException(0, "此操作不存在！");
    }


    public Boolean OfflineQueue(OfflineQueueRequest request){

        if(request.getCount() == null || request.getCount() <= 0){
            throw new BizException(0, "参数异常！");
        }
        LocalDateTime nowTime = LocalDateTime.now();
        LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(),nowTime.getMonth(),nowTime.getDayOfMonth(),0,0,0);;
        Criteria queueWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("Mobile").is(request.getMobile())
                .and(DBConsts.CREATE_TIME).gte(dayTime).and("EntryMethodType").is(1).and("Status").in(1,2);//当天排队
        HJQueueInfo queueInfo = queueInfoRepository.queryOne(queueWhere);
        if(queueInfo != null){
            throw new BizException(0, "当前会员已有排队记录！");
        }

        Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        HJOnlineQueueActivity dbActivity = queueActivityRepository.queryOne(whereCriteria);
        if(dbActivity == null){
            throw new BizException(0, "未查到相关活动！");
        }

        //短期活动时间 限制
        if(dbActivity.getType() != null && dbActivity.getType() == 2){
            if(dbActivity.getStartDate().isAfter(nowTime) || dbActivity.getEndDate().isBefore(nowTime)){
                throw new BizException(0, "当前未在活动有效期！");
            }
        }
//        if(dbActivity.getDailyEndTime() != null && dbActivity.getDailyStartTime() != null){
//            // 将 LocalTime 转换为 LocalDateTime，日期部分为当前日期
//            LocalDateTime dailyStartDateTime = LocalDateTime.of(nowTime.toLocalDate(), dbActivity.getDailyStartTime());
//            LocalDateTime dailyEndDateTime = LocalDateTime.of(nowTime.toLocalDate(), dbActivity.getDailyEndTime());
//            if(dailyStartDateTime.isAfter(nowTime) || dailyEndDateTime.isBefore(nowTime)){
//                throw new BizException(0, "当前未在活动开始时间！");
//            }
//        }


        //查询 申请人限制
        if(dbActivity.getApplicantSetting() != null){
            if(dbActivity.getApplicantSetting().isEnableLimitNumber() && dbActivity.getApplicantSetting().getLimitNumber() < request.getCount()) {
                throw new BizException(0, "单次申请最大活动人数超限！");
            }
        }

        Criteria configWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.CREATE_TIME).gte(dayTime);//当天开启排队
        HJQueueConfig config = queueConfigRepository.queryOne(configWhere);
        if(config == null){
            throw new BizException(0, "当天还未开启排队！");
        }
//        if(config.getQueueCount() + request.getCount() > config.getMaxQueue()){
//            throw new BizException(0, "排队活动人数已超过当前可排队人数！");
//        }
        if(request.getCount() > config.getMaxQueue() - config.getQueueCount() - config.getEntryCount()){
            throw new BizException(0, "选择排队活动人数超过当前可排队人数！");
        }

        //todo 场次时间替换每日入参时间
        if(config.getSessionEndTime() != null && config.getSessionStartTime() != null){
            // 将 LocalTime 转换为 LocalDateTime，日期部分为当前日期
            if(config.getSessionStartTime().isAfter(nowTime.toLocalTime()) || config.getSessionEndTime().isBefore(nowTime.toLocalTime())){
                throw new BizException(0, "当前未在活动开始时间！");
            }
        }

        //扣减库存 原子性操作
        var cg_card = queueConfigRepository.changeQueueCount(config.getId(), request.getCount());
        if(cg_card == null)
        {
            throw new BizException(0, "排队失败，活动人数已超过可排队人数！");
        }
        if(0 > cg_card.getMaxQueue() - cg_card.getQueueCount() - cg_card.getEntryCount()){
            queueConfigRepository.changeQueueCount(config.getId(), -request.getCount());
            throw new BizException(0, "排队失败，活动人数已超过可排队人数！");
        }

        //todo 同步更新 扣减 场次库存
        sessionInfoRepository.changeRemainingQuota(config.getSessionID(), -request.getCount());

        HJQueueInfo entity = HJQueueInfo.CreateEntity(HJQueueInfo.class);
        entity.setMallid(request.getMallID());
        List<OperateLog> logs = new ArrayList<>();
        logs.add(new OperateLog(request.getUpdatorID(), request.getUpdator(), LocalDateTime.now(), String.format("猫管家-线下取号")));
        var recordNo = autoIncrementedStringRepository.getNextCode("No", request.getMallID(), HJQueueInfo.class.getName(),
                "RecordNo", "000000");
        entity.setRecordNo(recordNo);
        entity.setMobile(request.getMobile());
        entity.setNumber(request.getCount());
        entity.setEntryMethodType(1);
        var signNO = autoIncrementedStringRepository.getNextId(Long.parseLong(config.getConfigNo()), HJQueueInfo.class.getName(),"SignNo", 0L);
        entity.setSignNo(signNO.toString());
        entity.setQueueTime(LocalDateTime.now());
        entity.setActivityID(dbActivity.getId());
        entity.setActivityTitle(dbActivity.getTitle());
        entity.setActivityImage(dbActivity.getImage());
        entity.setConfigID(config.getId());
        entity.setConfigNo(config.getConfigNo());
        if(dbActivity.getQueueSetting() != null){
            entity.setCallAheadTime(dbActivity.getQueueSetting().getCallAheadTime());
        }

        //查询会员
        var userData = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, "", request.getMobile()));
        if(userData.getCode() == 1 && userData.getData() != null){
            entity.setUserID(userData.getData().getUID());
            entity.setCardNo(userData.getData().getCardNo());
            entity.setCardTitle(userData.getData().getCardTitle());
        }
        entity.setLogs(logs);
        entity.setStatus(2);
        entity = queueInfoRepository.saveEntity(entity);

        //region 发消息模板 推送消息
        try {
            HJQueueInfo finalEntity = entity;
            CompletableFuture.runAsync( () -> {
//            asyncService.asyncDo(() -> {
                var sendRequest = new SendMessageRequest();
                sendRequest.Module = "custombusiness";
                sendRequest.Event = "HuiJuActivityConfirmQueueNotice";//确认排队

                //查询可用排队人数
                Criteria queueCountWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).ne(finalEntity.getId()).and("QueueTime").gte(dayTime).and("EntryMethodType").is(1).and("Status").in(1,2);//当天排队
                long queueCount = queueInfoRepository.count(queueCountWhere);
                Map<String, String> parameters = new HashMap<>();
                parameters.put("Title", dbActivity.getTitle());// String.format("%s,%s,下单成功", ServiceTypeEnum.getDesc(entity.getType()), entity.getName()));
                parameters.put("SignNo", signNO.toString());
                parameters.put("Number", String.valueOf(request.getCount()));
                parameters.put("QueueCount", String.format("%d", queueCount));//还需等待xx人
                parameters.put("WaitTime", "0 min");
                parameters.put("QueueStatus", "取号成功");
                sendRequest.Parameters = parameters;
                sendRequest.MallId = request.getMallID();
                var userAuth = new UserAuth();
                userAuth.UserId = finalEntity.getUserID();
                userAuth.Mobile = finalEntity.getMobile();
                userAuth.UserType = 1;
                sendRequest.UserAuth = userAuth;
                messageCenterClient.sendMessage(sendRequest);
            });
        } catch (Exception exception) {

        }
        //endregion

        return true;

    }
    //endregion service oa api


    //region 支付超时 取消订单
    public Boolean queueRecordExpire() {
        CompletableFuture.runAsync(() -> {
            var orders = queueInfoRepository.query(Criteria.where("Status").in(1,2));
            for (var order : orders) {
                if(order.getLogs() == null || order.getLogs().isEmpty()){
                    order.setLogs(new ArrayList<>());
                }
                order.getLogs().add(new OperateLog(0, "排队系统", LocalDateTime.now(), "自动关闭"));
                HJQueueInfo dbOrder = order.CreateEntity();
                dbOrder.setStatus(6);
                dbOrder.setLogs(order.getLogs());
                queueInfoRepository.saveEntity(dbOrder);
            }

        });

        return true;
    }


    /**
     * 每晚 执行
     * @return
     */
    public Boolean blacklistRelease() {
        //黑名单释放
        CompletableFuture.runAsync(() -> {
            var orders = blacklistRecordRepository.query(Criteria.where("RestrictionStatus").is(RestrictionStatus.RESTRICTING.getCode()));
            for (var order : orders) {
                if(order.getReleaseTime() != null && order.getReleaseTime().isBefore(LocalDateTime.now())){
                    if(order.getLogs() == null || order.getLogs().isEmpty()){
                        order.setLogs(new ArrayList<>());
                    }
                    order.getLogs().add(new OperateLog(0, "定时任务", LocalDateTime.now(), "自动解除"));
                    HJBlacklistRecord dbOrder = order.CreateEntity();
                    dbOrder.setRestrictionStatus(RestrictionStatus.RELEASED_AUTO.getCode());
                    dbOrder.setLogs(order.getLogs());
                    blacklistRecordRepository.saveEntity(dbOrder);
                }
            }

        });

        //初始化 场次信息 还原剩余库存
        CompletableFuture.runAsync(() -> {
            List<HJSessionInfo> orders = sessionInfoRepository.query();
            for (HJSessionInfo order : orders) {
                HJSessionInfo dbOrder = order.CreateEntity();
                dbOrder.setRemainingQuota(order.getTotalQuota());
                sessionInfoRepository.saveEntity(dbOrder);
            }
        });

        return true;
    }

    /**
     * 每 秒 执行
     * @return
     */
    public Boolean syncSessionInfo() {

        LocalDateTime nowTime = LocalDateTime.now();
        LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(),nowTime.getMonth(),nowTime.getDayOfMonth(),0,0,0);
        Criteria configWhere = Criteria.where(DBConsts.CREATE_TIME).gte(dayTime);//当日排队配置
        List<HJQueueConfig> configList = queueConfigRepository.query(configWhere);

        //场次处理
        CompletableFuture.runAsync(() -> {
            for (HJQueueConfig queueConfig : configList) {
                //当天排队配置
                //场次结束时间，小于 等于，当前时间
                if(queueConfig.getSessionEndTime() != null && queueConfig.getSessionEndTime().isBefore(LocalDateTime.now().toLocalTime())){
                    //当前 场次结束
                    //获取 下一最近场次
                    try{
                        var nowSessionRes = getNextSessionInfo(queueConfig.getMallid());
                        if(nowSessionRes.getBizCode() == 1){
                            HJSessionInfo nowSession = nowSessionRes.getData();

                            //更新 排号配置
                            HJQueueConfig dbConfig = queueConfig.CreateEntity();
                            dbConfig.setSessionID(nowSession.getId());
                            dbConfig.setSessionTime(nowSession.getSessionTime());
                            dbConfig.setSessionStartTime(nowSession.getStartTime());
                            dbConfig.setSessionEndTime(nowSession.getEndTime());

                            dbConfig.setMaxQueue(nowSession.getTotalQuota());
                            dbConfig.setQueueCount(0);
                            dbConfig.setEntryCount(0);
                            dbConfig.setLogs(queueConfig.getLogs());

                            dbConfig.getLogs().add(new OperateLog(0, "定时任务",
                                    LocalDateTime.now(), String.format("自动同步场次信息：%s - %d", nowSession.getSessionTime(), nowSession.getTotalQuota())));
                            queueConfigRepository.saveEntity(dbConfig);
                        }

                    }catch (Exception ex){

                    }

                }

            }
        });

        //排号处理
        CompletableFuture.runAsync(() -> {
            for (HJQueueConfig queueConfig : configList) {
                //当天排队配置
                //场次结束时间，小于 等于，当前时间
                if(queueConfig.getSessionEndTime() != null && queueConfig.getSessionEndTime().isBefore(LocalDateTime.now().toLocalTime())){

                    try {
                        // 更新当前场次，所有未完结订单
                        List<HJQueueInfo> queueInfoList = queueInfoRepository.query(Criteria.where("SessionID").is(queueConfig.getSessionID())
                                .and("Status").in(1,2));
                        //统一处理 排号 状态
                        for (HJQueueInfo queueInfo : queueInfoList) {
                            if(queueInfo.getStatus() == 1){
                                //已叫号 ， 自动过号
                                HJQueueInfo dbOrder = queueInfo.CreateEntity();
                                dbOrder.setLogs(queueInfo.getLogs());
                                dbOrder.getLogs().add(new OperateLog(0, "定时任务", LocalDateTime.now(), "场次结束，已叫号自动过号"));
                                dbOrder.setStatus(3);
                                queueInfoRepository.saveEntity(dbOrder);
                            } else if (queueInfo.getStatus() == 2) {
                                //排队中 ， 自动关闭
                                HJQueueInfo dbOrder = queueInfo.CreateEntity();
                                dbOrder.setLogs(queueInfo.getLogs());
                                dbOrder.getLogs().add(new OperateLog(0, "定时任务", LocalDateTime.now(), "场次结束，未叫号自动关闭"));
                                dbOrder.setStatus(6);
                                queueInfoRepository.saveEntity(dbOrder);
                            }
                        }
                        //统一处理 返还积分、黑名单
                        for (HJQueueInfo queueInfo : queueInfoList) {
                            if(queueInfo.getStatus() == 1){
                                //已叫号  //校验黑名单
                                checkMissedNumber(queueInfo);
                            }
                            //返还积分
                            revokePayBonus(queueInfo);
                        }

                    }catch (Exception ex){

                    }

                }

            }
        });

        return true;
    }



    /**
     * 每天 五点 执行
     * 1、未开启的场子，在营业时间自动开启
     */
    public Boolean syncStartActivity() {

        //自动开启排号
        CompletableFuture.runAsync(() -> {

            LocalDateTime nowTime = LocalDateTime.now();
            LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(),nowTime.getMonth(),nowTime.getDayOfMonth(),0,0,0);;

            //查询所有商场配置
            Criteria whereCriteria = Criteria.where(DBConsts.IS_DEL).is(false);
            List<HJOnlineQueueActivity> dbActivity = queueActivityRepository.query(whereCriteria);
            for (HJOnlineQueueActivity activity : dbActivity) {

                // 根据活动类型进行不同的校验
                boolean shouldProcess = false;
                
                if(activity.getType() != null && activity.getType() == 1) {
                    // 长期活动：原有逻辑不变，直接处理
                    shouldProcess = true;
                } else if(activity.getType() != null && activity.getType() == 2) {
                    // 短期活动：需要校验StartDate和EndDate是否包含当前时间
                    if(activity.getStartDate() != null && activity.getEndDate() != null) {
                        // 检查当前时间是否在活动有效期内（包含边界）
                        if((nowTime.isEqual(activity.getStartDate()) || nowTime.isAfter(activity.getStartDate()))
                            && (nowTime.isEqual(activity.getEndDate()) || nowTime.isBefore(activity.getEndDate()))) {
                            shouldProcess = true;
                        }
                    }
                }
                
                // 如果通过类型校验，继续原有逻辑
                if(shouldProcess && activity.getDailyStartTime() != null && activity.getDailyStartTime().isBefore(nowTime.toLocalTime())){

                    Criteria configWhere = Criteria.where(DBConsts.MAll_ID).is(activity.getMallid()).and(DBConsts.CREATE_TIME).gte(dayTime);//当天开启排队
                    HJQueueConfig config = queueConfigRepository.queryOne(configWhere);
                    if(config == null){

                        //获取当日最近场次
                        var nowSessionListRes = getNowSessionInfo(activity.getMallid(), activity);
                        if(nowSessionListRes.getBizCode() != 1){
                            logger.info("HJSyncStartActivity:获取当日最近场次失败:{}", nowSessionListRes.getMsg());

                        }else{
                            List<HJSessionInfo> nowSessionInfoList = nowSessionListRes.getData().getT2();

                            var nowSessionRes = getNowSessionInfo(nowTime, nowSessionInfoList);
                            if(nowSessionRes.getBizCode() != 1){
                                logger.info("HJSyncStartActivity:获取当日最近场次失败:{}", nowSessionRes.getMsg());

                            }else {
                                HJSessionInfo nowSession = nowSessionRes.getData();
                                //直接新增
                                HJQueueConfig entity = HJQueueConfig.CreateEntity(HJQueueConfig.class);
                                entity.setMallid(activity.getMallid());
                                entity.setMaxQueue(nowSession.getTotalQuota());
                                entity.setSessionID(nowSession.getId());
                                entity.setSessionTime(nowSession.getSessionTime());
                                entity.setSessionStartTime(nowSession.getStartTime());
                                entity.setSessionEndTime(nowSession.getEndTime());
                                var configNo = autoIncrementedStringRepository.getNextCode(""+activity.getMallid(), activity.getMallid(), HJQueueConfig.class.getName(),
                                        "ConfigNo", "0000");
                                entity.setConfigNo(configNo);
                                List<OperateLog> logs = new ArrayList<>();
                                logs.add(new OperateLog(0,"定时任务",LocalDateTime.now(), String.format("定时-开启排队：%d 位", nowSession.getTotalQuota())));
                                entity.setLogs(logs);
                                entity.setOpenQueue(true);
                                queueConfigRepository.saveEntity(entity);
                            }
                        }
                    }
                }
            }


        });


        return true;
    }

    public BizResult<HJSessionInfo> getNowSessionInfo(LocalDateTime nowTime, List<HJSessionInfo> nowSessionInfoList){

        //确定当前场次信息
        // 情况1: 当前时间小于所有场次，选择最近的场次（第一个场次）
        if (nowTime.toLocalTime().isBefore(nowSessionInfoList.get(0).getStartTime())) {
            return BizResultUtil.success(nowSessionInfoList.get(0));
        }

        // 情况2: 当前时间大于所有场次，提示无可用场次（返回null）
        if (nowTime.toLocalTime().isAfter(nowSessionInfoList.get(nowSessionInfoList.size() - 1).getEndTime())) {
            return BizResultUtil.fail(10001, "所有场次已结束");
        }

        for (int i = 0; i < nowSessionInfoList.size() - 1; i++) {
            HJSessionInfo session = nowSessionInfoList.get(i);
            // 情况3: 当前时间处于某一场次中，选择当前场次
            if ((nowTime.toLocalTime().equals(session.getStartTime()) || nowTime.toLocalTime().isAfter(session.getStartTime()))
                    && (nowTime.toLocalTime().equals(session.getEndTime()) || nowTime.toLocalTime().isBefore(session.getEndTime()))) {
                return BizResultUtil.success(session);
            }

            // 情况4: 当前时间处在相邻两个场次之间，选择当前时间之后的场次
            HJSessionInfo lastSession = nowSessionInfoList.get(i+1);
            if (nowTime.toLocalTime().isAfter(session.getEndTime())
                    && nowTime.toLocalTime().isBefore(lastSession.getStartTime())) {
                return BizResultUtil.success(lastSession);
            }
        }

        return BizResultUtil.fail(10003, "无可用场次");
    }

    //endregion

}
