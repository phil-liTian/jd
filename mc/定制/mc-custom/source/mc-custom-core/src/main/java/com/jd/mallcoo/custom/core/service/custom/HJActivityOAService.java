package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.enums.hj.enums.BlacklistAddType;
import com.jd.mallcoo.custom.common.enums.hj.enums.RestrictionStatus;
import com.jd.mallcoo.custom.common.enums.hj.enums.SessionType;
import com.jd.mallcoo.custom.common.enums.hj.enums.ViolationType;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.*;
import com.jd.mallcoo.custom.contract.dto.hjactivity.QueueInfoRecordDTO;
import com.jd.mallcoo.custom.contract.request.hjactivity.*;
import com.jd.mallcoo.custom.contract.response.hjactivity.*;
import com.jd.mallcoo.custom.core.client.common.CommonClient;
import com.jd.mallcoo.custom.core.client.common.dto.GetHolidayRequest;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopInfoRequest;
import com.jd.mallcoo.custom.core.client.msg2.MessageCenterClient;
import com.jd.mallcoo.custom.core.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.custom.core.client.msg2.dto.UserAuth;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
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
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Component;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.time.*;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;

@Service
@Component
public class HJActivityOAService extends ServiceBase {
    @Autowired
    private ClientUser clientUser;
    @Resource
    private MallClient mallClient;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private MessageCenterClient messageCenterClient;
    @Autowired
    private QueueActivitySessionInfoRepository sessionInfoRepository;
    @Autowired
    private OnlineQueueActivityRepository queueActivityRepository;
    @Autowired
    private QueueInfoRepository queueInfoRepository;
    @Autowired
    private QueueConfigRepository queueConfigRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;
    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private CommonClient commonClient;
    @Autowired
    private HJBlacklistConfigRepository blacklistConfigRepository;
    @Autowired
    private HJBlacklistRecordRepository blacklistRecordRepository;


    //region Service OA API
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
            //todo 场次时间替换每日入参时间
            if(config.getSessionEndTime() != null && config.getSessionStartTime() != null){
                // 将 LocalTime 转换为 LocalDateTime，日期部分为当前日期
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

        LocalDateTime nowTime = LocalDateTime.now();
        LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(),nowTime.getMonth(),nowTime.getDayOfMonth(),0,0,0);;
        Criteria configWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.CREATE_TIME).gte(dayTime);//当天开启排队
        HJQueueConfig config = queueConfigRepository.queryOne(configWhere);
        if(config == null){

            //获取当日最近场次
            var nowSessionRes = getNowSessionInfo(request.getMallID());
            if(nowSessionRes.getBizCode() != 1){
                throw new BizException(nowSessionRes.getBizCode(), nowSessionRes.getMsg());
            }
            HJSessionInfo nowSession = nowSessionRes.getData();


            //直接新增
            HJQueueConfig entity = HJQueueConfig.CreateEntity(HJQueueConfig.class);
            entity.setMallid(request.getMallID());
            entity.setMaxQueue(nowSession.getTotalQuota());
            entity.setSessionID(nowSession.getId());
            entity.setSessionTime(nowSession.getSessionTime());
            entity.setSessionStartTime(nowSession.getStartTime());
            entity.setSessionEndTime(nowSession.getEndTime());

            var configNo = autoIncrementedStringRepository.getNextCode(""+request.getMallID(), request.getMallID(), HJQueueConfig.class.getName(),
                    "ConfigNo", "0000");
            entity.setConfigNo(configNo);

            List<OperateLog> logs = new ArrayList<>();
            logs.add(new OperateLog(request.getUpdatorID(), request.getUpdator(), LocalDateTime.now(), String.format("猫管家-开启排队：%d 位", entity.getMaxQueue())));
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
        dbEntity.getLogs().add(new OperateLog(request.getUpdatorID(), request.getUpdator(), LocalDateTime.now(), String.format("猫管家-开启排队")));
        dbEntity.setUpdateTime(LocalDateTime.now());
        dbEntity.setUpdator(request.getUpdator());
        dbEntity.setUpdatorId(request.getUpdatorID());
        dbEntity.setOpenQueue(true);

        queueConfigRepository.saveEntity(dbEntity);

        return true;
    }


    /**
     * 获取当前场次信息
     */
    public BizResult<HJSessionInfo> getNowSessionInfo(long mallId){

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
            if(i< nowSessionInfoList.size()-1){
                HJSessionInfo lastSession = nowSessionInfoList.get(i+1);
                if (nowTime.toLocalTime().isAfter(session.getEndTime())
                        && nowTime.toLocalTime().isBefore(lastSession.getStartTime())) {
                    return BizResultUtil.success(lastSession);
                }
            }
        }

        return BizResultUtil.fail(10003, "无可用场次");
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

    /**
     * 修改用户排号状态-过号入场等
     */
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

                    if(request.getStatus() == 4){
                        queueConfigRepository.changeEntryCount(queueInfo.getConfigID(), queueInfo.getNumber());
                    }else{
                        //todo 同步更新 返还 场次库存 //非入场，返回库存
                        sessionInfoRepository.changeRemainingQuota(queueInfo.getSessionID(), queueInfo.getNumber());
                    }

                    //todo 返还抵扣积分
                    if(request.getStatus() == 3){
                        //过号 需查询当用户 、当月、累计过号次数；达到上限进黑名单
                        checkMissedNumber(queueInfo, request);
                    }

                    if(request.getStatus() == 3 || request.getStatus() == 5){
                        //过号、取消排队 退积分
                        revokePayBonus(queueInfo, request);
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

        Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        HJOnlineQueueActivity dbActivity = queueActivityRepository.queryOne(whereCriteria);
        if(dbActivity == null){
            throw new BizException(0, "未查到相关活动！");
        }
        //付费排号，不允许线下取号
        if(dbActivity.getFeeSetting() != null && dbActivity.getFeeSetting().isEnablePayBonus()){
            throw new BizException(0, "付费排号，不允许线下取号!");
        }

        //黑名单限制处理
        //判断是否是黑名单
        Criteria blackCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("Mobile").is(request.getMobile())
                .and("RestrictionStatus").is(RestrictionStatus.RESTRICTING.getCode());
        HJBlacklistRecord dbBlacklist = blacklistRecordRepository.queryOne(blackCriteria);
        if(dbBlacklist != null){
            throw new BizException(0, "黑名单用户，限制取号!");
        }

        //查询 申请人限制
        if(dbActivity.getApplicantSetting() != null){
            if(dbActivity.getApplicantSetting().isEnableLimitNumber() && dbActivity.getApplicantSetting().getLimitNumber() < request.getCount()) {
                throw new BizException(0, "单次申请最大活动人数超限！");
            }
        }

        LocalDateTime nowTime = LocalDateTime.now();
        LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(),nowTime.getMonth(),nowTime.getDayOfMonth(),0,0,0);;
        Criteria queueWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("Mobile").is(request.getMobile())
                .and(DBConsts.CREATE_TIME).gte(dayTime).and("EntryMethodType").is(1).and("Status").in(1,2);//当天排队
        HJQueueInfo queueInfo = queueInfoRepository.queryOne(queueWhere);
        if(queueInfo != null){
            throw new BizException(0, "当前会员已有排队记录！");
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

        //todo 场次时间替换每日入参时间
        if(config.getSessionEndTime() != null && config.getSessionStartTime() != null){
            // 将 LocalTime 转换为 LocalDateTime，日期部分为当前日期
            if(config.getSessionStartTime().isAfter(nowTime.toLocalTime()) || config.getSessionEndTime().isBefore(nowTime.toLocalTime())){
                throw new BizException(0, "当前未在活动开始时间！");
            }
        }


//        if(config.getQueueCount() + request.getCount() > config.getMaxQueue()){
//            throw new BizException(0, "排队活动人数已超过当前可排队人数！");
//        }
        if(request.getCount() > config.getMaxQueue() - config.getQueueCount() - config.getEntryCount()){
            throw new BizException(0, "选择排队活动人数超过当前可排队人数！");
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
        entity.setSessionID(config.getSessionID());
        entity.setSessionTime(config.getSessionTime());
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
                Criteria queueCountWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).ne(finalEntity.getId())
                        .and("SessionID").is(config.getSessionID()) //过滤 当前场次排队信息
                        .and("QueueTime").gte(dayTime).and("EntryMethodType").is(1).and("Status").in(1,2);//当天排队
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

    /**
     * 取消排号 - 回滚积分支付
     */
    public void  revokePayBonus(HJQueueInfo order, ChangeQueueStatusRequest request){
        //todo 归还积分
        if(order.getPayBonus() != null && order.getPayBonus() > 0 && order.getBonusStatus() == 1){
            //查记录
            Criteria wherePoint = Criteria.where(DBConsts.MAll_ID).is(order.getMallid()).and(DBConsts.ID).is(order.getId());
            HJQueueInfo queueRecord = queueInfoRepository.queryOne(wherePoint, true);
            if(queueRecord != null){
                HJQueueInfo dbEntity = queueRecord.CreateEntity();
                dbEntity.setLogs(queueRecord.getLogs());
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
                    var revokeResult=clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
                    if(revokeResult.getCode() == 1){
                        dbEntity.getLogs().add(new OperateLog(request.getUpdatorID(), request.getUpdator(), LocalDateTime.now(), String.format("回滚积分成功")));
                        dbEntity.setBonusStatus(2);
                        dbEntity.setPayBonus(null);
                    }else{
                        dbEntity.getLogs().add(new OperateLog(request.getUpdatorID(), request.getUpdator(), LocalDateTime.now(), String.format("回滚积分失败: %s", revokeResult.getMessage())));
                        dbEntity.setBonusStatus(-2);
                    }
                }catch (Exception ex){
                    dbEntity.getLogs().add(new OperateLog(request.getUpdatorID(), request.getUpdator(), LocalDateTime.now(), String.format("回滚积分失败: %s", ex.getMessage())));
                    dbEntity.setBonusStatus(-2);
                }
                //endregion
                queueInfoRepository.saveEntity(dbEntity);
            }
        }
    }


    /**
     * 查询黑名单配置、过号信息、加入黑名单
     */
    public void checkMissedNumber(HJQueueInfo order, ChangeQueueStatusRequest request){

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
                logs.add(new OperateLog(request.getUpdatorID(), request.getUpdator(), LocalDateTime.now(),
                        String.format("添加黑名单，违规类型：%s，限制周期：%s",
                                ViolationType.getByCode(blacklistRecord.getViolationType()).getDesc(),
                                blacklistRecord.getRestrictionPeriod() != null ? blacklistRecord.getRestrictionPeriod() + "个月" : "永久")));
                blacklistRecord.setLogs(logs);

                // 保存黑名单记录
                blacklistRecordRepository.saveEntity(blacklistRecord);
            }
        }

    }

    //endregion service oa api

}
