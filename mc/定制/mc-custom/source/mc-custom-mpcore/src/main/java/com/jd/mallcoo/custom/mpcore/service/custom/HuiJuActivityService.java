package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.enums.hj.enums.BlacklistAddType;
import com.jd.mallcoo.custom.common.enums.hj.enums.RestrictionStatus;
import com.jd.mallcoo.custom.common.enums.hj.enums.SessionType;
import com.jd.mallcoo.custom.common.enums.hj.enums.ViolationType;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

import com.jd.mallcoo.custom.mpcore.client.common.CommonClient;
import com.jd.mallcoo.custom.mpcore.client.common.dto.GetHolidayRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetUserRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.ModifyVipBonusRevokeRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.hj.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.hj.queue.HJBlacklistConfigRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.hj.queue.HJBlacklistRecordRepository;
import com.jd.mallcoo.custom.mpcore.service.RedisUtils;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease.HJLeaseOrder;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.domain.Sort;

import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.request.hjactivity.*;
import com.jd.mallcoo.custom.mp.contract.response.hjactivity.BlacklistConfigResponse;
import com.jd.mallcoo.custom.mp.contract.response.hjactivity.BlacklistRecordDTO;
import com.jd.mallcoo.custom.mp.contract.request.huiju.UpdateQueueActivityRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjactivity.*;
import com.jd.mallcoo.custom.mpcore.client.custom.CustomClient;
import com.jd.mallcoo.custom.mpcore.client.msg2.MessageCenterClient;
import com.jd.mallcoo.custom.mpcore.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.custom.mpcore.client.msg2.dto.UserAuth;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetMemberCardConfigRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.mpcore.repository.mongo.OrderConciseOperateLogRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.hj.queue.QueueActivitySessionInfoRepository;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.HJBlacklistConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.HJBlacklistRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.HJOnlineQueueActivity;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.HJQueueConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.HJQueueInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.HJSessionInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.OnlineQueuingReservationSystem.model.*;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.*;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;

@Service
public class HuiJuActivityService extends ServiceBase {

    @Autowired
    private ClientUser clientUser;
    @Autowired
    private CustomClient customClient;
    @Autowired
    private MessageCenterClient messageCenterClient;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private CommonClient commonClient;
    @Autowired
    private OnlineQueueActivityRepository queueActivityRepository;
    @Autowired
    private QueueActivitySessionInfoRepository sessionInfoRepository;
    @Autowired
    private QueueInfoRepository queueInfoRepository;
    @Autowired
    private QueueConfigRepository queueConfigRepository;
    @Autowired
    private HJBlacklistConfigRepository blacklistConfigRepository;
    @Autowired
    private HJBlacklistRecordRepository blacklistRecordRepository;
    @Autowired
    AutoIncrementedStringRepository autoIncrementedStringRepository;
    @Autowired
    private OrderConciseOperateLogRepository operateLogRepository;

    public Pager<QueueActivityResponse> getQueueActivityList(BaseMallIDRequest request){
        return null;
    }

    public QueueActivityResponse getQueueActivityDetail(BaseMallIDRequest request){

        var result = new QueueActivityResponse();
        Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        HJOnlineQueueActivity dbActivity = queueActivityRepository.queryOne(whereCriteria);

        //region 获取商场卡信息
        var cardData = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
        if (cardData.getCode() != 1) {
            throw new BizException(cardData.getCode(), cardData.getMessage());
        }
        //endregion

        if(dbActivity == null){
            result.setId(0L);
            result.setQueueSetting(new QueueActivityResponse.QueueSystemConfig());
            result.setReserveSetting(new QueueActivityResponse.ReserveSettings());
            result.setApplicantSetting(new QueueActivityResponse.ApplicantSetting());
            List<CardDepositBonusConfigDTO> cardModelList = ModelConverterUtil.toVos(cardData.getData(), CardDepositBonusConfigDTO.class);
            var feeSetting = new FeeSettingDTO();
            feeSetting.setWorkdayBonusConfig(cardModelList);
            feeSetting.setHolidayBonusConfig(cardModelList);
            feeSetting.setCustomTimeBonusConfig(cardModelList);
            result.setFeeSetting(feeSetting);

            result.setWorkdaySessions(new ArrayList<>());
            result.setHolidaySessions(new ArrayList<>());
            result.setCustomDaySessions(new ArrayList<>());
            return result;
        }
        if(dbActivity.getQueueSetting() == null){
            dbActivity.setQueueSetting(new QueueSystemConfig());
        }
        if(dbActivity.getReserveSetting() == null){
            dbActivity.setReserveSetting(new ReserveSettings());
        }
        if(dbActivity.getApplicantSetting() == null){
            dbActivity.setApplicantSetting(new ApplicantSetting());
        }


        result = ModelConverterUtil.toVo(dbActivity, QueueActivityResponse.class);
        result.setCycleTypeStr(new ArrayList<>());
        result.setWorkdaySessions(new ArrayList<>());
        result.setHolidaySessions(new ArrayList<>());
        result.setCustomDaySessions(new ArrayList<>());

        if(!CollectionUtils.isEmpty(dbActivity.getCycleTypes())){
            if(dbActivity.getCycleTypes().contains(SessionType.WORKDAY.getCode())){
                result.getCycleTypeStr().add("工作日");
            }
            if(dbActivity.getCycleTypes().contains(SessionType.HOLIDAY.getCode())){
                result.getCycleTypeStr().add("节假日");
            }
        }

        List<CardDepositBonusConfigDTO> cardModelList = ModelConverterUtil.toVos(cardData.getData(), CardDepositBonusConfigDTO.class);
        if(result.getFeeSetting() != null){
            // 同步WorkdayBonusConfig与cardModelList的卡级信息
            result.getFeeSetting().setWorkdayBonusConfig(syncCardConfig(result.getFeeSetting().getWorkdayBonusConfig(), cardModelList));

            // 同步HolidayBonusConfig与cardModelList的卡级信息
            result.getFeeSetting().setHolidayBonusConfig(syncCardConfig(result.getFeeSetting().getHolidayBonusConfig(), cardModelList));

            // 同步CustomTimeBonusConfig与cardModelList的卡级信息
            result.getFeeSetting().setCustomTimeBonusConfig(syncCardConfig(result.getFeeSetting().getCustomTimeBonusConfig(), cardModelList));

        }else{
            var feeSetting = new FeeSettingDTO();
            feeSetting.setWorkdayBonusConfig(cardModelList);
            feeSetting.setHolidayBonusConfig(cardModelList);
            feeSetting.setCustomTimeBonusConfig(cardModelList);
            result.setFeeSetting(feeSetting);
        }

        //查询 场次
        if(dbActivity.getId() > 0){
            Criteria sessionCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ActivityId").is(dbActivity.getId());
            List<HJSessionInfo> sessionInfoList = sessionInfoRepository.query(sessionCriteria, query -> query.with(Sort.by(Sort.Direction.ASC, "StartTime")));
            if(!CollectionUtils.isEmpty(sessionInfoList)){
                List<HJSessionInfo> workdaySessionList = sessionInfoList.stream().filter(item -> item.getType() == SessionType.WORKDAY.getCode()).collect(Collectors.toList());
                if(!CollectionUtils.isEmpty(workdaySessionList)){
                    result.setWorkdaySessions(ModelConverterUtil.toVos(workdaySessionList, SessionInfoDTO.class));
                }

                List<HJSessionInfo> holidaySessionList = sessionInfoList.stream().filter(item -> item.getType() == SessionType.HOLIDAY.getCode()).collect(Collectors.toList());
                if(!CollectionUtils.isEmpty(holidaySessionList)){
                    result.setHolidaySessions(ModelConverterUtil.toVos(holidaySessionList, SessionInfoDTO.class));
                }

                List<HJSessionInfo> customDaySessionList = sessionInfoList.stream().filter(item -> item.getType() == SessionType.CUSTOM_DAY.getCode()).collect(Collectors.toList());
                if(!CollectionUtils.isEmpty(customDaySessionList)){
                    result.setCustomDaySessions(ModelConverterUtil.toVos(customDaySessionList, SessionInfoDTO.class));
                }
            }
        }


        return result;
    }


    public Boolean updateQueueActivity(UpdateQueueActivityRequest request){
        //实体构建
        HJOnlineQueueActivity entity = HJOnlineQueueActivity.CreateEntity(HJOnlineQueueActivity.class);
        BeanUtils.copyProperties(request, entity);
        entity.setMallid(request.getMallID());

        if(request.getId() == null || request.getId() <= 0 ){
            Criteria queueActivityWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
            HJOnlineQueueActivity dbActivity = queueActivityRepository.queryOne(queueActivityWhere);
            if(dbActivity != null){
                entity.setId(dbActivity.getId());
            }else{
                entity.setId(0);
            }
        }

        entity.setShopInfo(null);
        if(request.getShopInfo() != null){
            var shopInfo = new ShopInfo(request.getShopInfo().getId(), request.getShopInfo().getName());
            entity.setShopInfo(shopInfo);
        }
        if(request.getQueueSetting() != null){
            entity.setQueueSetting(ModelConverterUtil.toVo(request.getQueueSetting(), QueueSystemConfig.class));
        }
        if(request.getApplicantSetting() != null){
            if(request.getApplicantSetting().isEnableLimitNumber() && request.getApplicantSetting().getLimitNumber() <= 0){
                throw new BizException(0, "操作失败，请设置单次申请获得人数！");
            }
            entity.setApplicantSetting(ModelConverterUtil.toVo(request.getApplicantSetting(), ApplicantSetting.class));
        }
        if(request.getFeeSetting() != null){
            entity.setFeeSetting(ModelConverterUtil.toVo(request.getFeeSetting(), FeeSetting.class));
        }
        if(request.getReserveSetting() != null){
            entity.setReserveSetting(ModelConverterUtil.toVo(request.getReserveSetting(), ReserveSettings.class));

            if(!CollectionUtils.isEmpty(request.getReserveSetting().getSessionSettings())){
                entity.getReserveSetting().setSessionSettings(new ArrayList<>());
                for (var sessionModel : request.getReserveSetting().getSessionSettings()) {
                    if(StringUtils.isEmpty(sessionModel.getSessionID())){
                        SessionSetting sessionCopy = new SessionSetting(sessionModel.getStartTime(), sessionModel.getEndTime(), sessionModel.getMaxReservation());
                        entity.getReserveSetting().getSessionSettings().add(sessionCopy);
                    }else{
                        SessionSetting sessionSetting = ModelConverterUtil.toVo(sessionModel, SessionSetting.class);
                        entity.getReserveSetting().getSessionSettings().add(sessionSetting);
                    }
                }
            }
        }
        entity.setCycleTypes(new ArrayList<>());
        if(!CollectionUtils.isEmpty(request.getCycleTypeStr())){
            if(request.getCycleTypeStr().contains("工作日")){
                entity.getCycleTypes().add(SessionType.WORKDAY.getCode());
            }
            if(request.getCycleTypeStr().contains("节假日")){
                entity.getCycleTypes().add(SessionType.HOLIDAY.getCode());
            }
        }

        defaualVal(entity);

        //修改或新增
        HJOnlineQueueActivity globalConfigSaveOrUpdate = queueActivityRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }

        //todo 处理 场次信息
        List<SessionInfoDTO> sessionInfoList = new ArrayList<>();
        if(!CollectionUtils.isEmpty(request.getWorkdaySessions())){
            sessionInfoList.addAll(request.getWorkdaySessions());
        }
        if(!CollectionUtils.isEmpty(request.getHolidaySessions())){
            sessionInfoList.addAll(request.getHolidaySessions());
        }
        if(!CollectionUtils.isEmpty(request.getCustomDaySessions())){
            sessionInfoList.addAll(request.getCustomDaySessions());
        }
        if(!CollectionUtils.isEmpty(sessionInfoList)){
            // 处理场次信息
            for (SessionInfoDTO sessionInfo : sessionInfoList) {
                if (StringUtils.isNotEmpty(sessionInfo.getSessionNo())) {
                    // 当场次信息包含 sessionNo 字段且有值时，只更新场次名、场次时间，不更新场次库存、剩余库存
                    Criteria sessionCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                            .and("SessionNo").is(sessionInfo.getSessionNo());
                    HJSessionInfo existingSession = sessionInfoRepository.queryOne(sessionCriteria);

                    //已有场次编号的场次信息 不允许编辑 库存；
                    if (existingSession != null) {
                        // 创建更新实体
                        HJSessionInfo updateEntity = existingSession.CreateEntity();
                        // 只更新场次名和场次时间
                        updateEntity.setSessionTime(sessionInfo.getSessionTime());
                        updateEntity.setStartTime(sessionInfo.getStartTime());
                        updateEntity.setEndTime(sessionInfo.getEndTime());
                        // 保存更新
                        sessionInfoRepository.saveEntity(updateEntity);


                        //todo 当前排号中场次，同步库存
                        LocalDateTime nowTime = LocalDateTime.now();
                        LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(),nowTime.getMonth(),nowTime.getDayOfMonth(),0,0,0);;
                        Criteria configWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.CREATE_TIME).gte(dayTime).and("SessionID").is(existingSession.getId());//当天开启排队
                        HJQueueConfig config = queueConfigRepository.queryOne(configWhere);
                        if(config != null){
                            var configLog = new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                                    String.format("修改场次：变更场次 %s，变更前场次 %s", sessionInfo.getSessionTime(), config.getSessionTime()));

                            HJQueueConfig dbEntity = config.CreateEntity();
                            dbEntity.setLogs(config.getLogs());
                            dbEntity.getLogs().add(configLog);
                            // 更新场次名和场次时间
                            dbEntity.setSessionTime(sessionInfo.getSessionTime());
                            dbEntity.setSessionStartTime(sessionInfo.getStartTime());
                            dbEntity.setSessionEndTime(sessionInfo.getEndTime());
                            // 保存更新
                            queueConfigRepository.saveEntity(dbEntity);

                        }


                    }
                } else {
                    // 如果当前场次信息未包含 sessionNo 字段或 sessionNo 没有值，则直接将数据插入表
                    HJSessionInfo dbSessionInfo = ModelConverterUtil.toVo(sessionInfo, HJSessionInfo.class);
                    dbSessionInfo.setMallid(request.getMallID());
                    dbSessionInfo.setActivityId(globalConfigSaveOrUpdate.getId());
                    var configNo = autoIncrementedStringRepository.getNextCode(""+request.getMallID(), request.getMallID(), HJSessionInfo.class.getName(),
                            "SessionNo", "00000000");
                    dbSessionInfo.setSessionNo(configNo);
                    sessionInfoRepository.saveEntity(dbSessionInfo);
                }
            }
        }

        return true;
    }


    /**
     * 删除场次信息
     * @param request 请求参数，包含场次ID
     * @return 操作结果
     */
    public Boolean deleteSessionInfo(IdRequest request) {
        if (request.getId() <= 0) {
            throw new BizException(0, "场次ID不能为空！");
        }
        // 查询场次信息
        HJSessionInfo sessionInfo = sessionInfoRepository.queryById(request.getId());
        if (sessionInfo == null) {
            throw new BizException(0, "场次信息不存在！");
        }
        //todo 当前排号中场次，不可删除
        LocalDateTime nowTime = LocalDateTime.now();
        LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(),nowTime.getMonth(),nowTime.getDayOfMonth(),0,0,0);;
        Criteria configWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.CREATE_TIME).gte(dayTime);//当天开启排队
        HJQueueConfig config = queueConfigRepository.queryOne(configWhere);
        if(config != null && config.getSessionID() == sessionInfo.getId()){
            throw new BizException(0, "当前场次排号中不可删除！");
        }

        // 创建日志记录
        if (sessionInfo.getLogs() == null) {
            sessionInfo.setLogs(new ArrayList<>());
        }
        var log = new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "删除场次信息");
        operateLogRepository.save(request.getMallID(), sessionInfo.getSessionNo(), HJSessionInfo.class.getName(), log);

        // 设置删除标记
        HJSessionInfo updateEntity = sessionInfo.CreateEntity();
        updateEntity.setIsDel(true);
        // 保存更新
        return sessionInfoRepository.updateById(updateEntity);
    }

    /**
     * 修改场次库存
     * @param request 请求参数，包含场次编号和库存信息
     * @return 操作结果
     */
    public Boolean updateSessionQuota(UpdateSessionQuotaRequest request) {
        if (request.getMallID() == null || request.getMallID() <= 0) {
            throw new BizException(0, "商场ID不能为空！");
        }

        if (request.getUpdateQuota() == null || request.getUpdateQuota() == 0) {
            throw new BizException(0, "变更库存不能为空且不能等于0！");
        }

        // 查询场次信息
        Criteria sessionCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and(DBConsts.ID).is(request.getId());
        HJSessionInfo sessionInfo = sessionInfoRepository.queryOne(sessionCriteria);

        if (sessionInfo == null) {
            throw new BizException(0, "场次信息不存在！");
        }

        if (request.getUpdateQuota() < 0 &&  sessionInfo.getRemainingQuota() < request.getUpdateQuota() ) {
            throw new BizException(0, "变更库存减少值不能大于场次剩余库存！");
        }

        var log = new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("修改场次库存：变更库存 %d，变更前剩余库存 %d", request.getUpdateQuota(), sessionInfo.getRemainingQuota()));
        operateLogRepository.save(request.getMallID(), sessionInfo.getSessionNo(), HJSessionInfo.class.getName(), log);

        // 保存更新
        var dbEntity = sessionInfoRepository.changeQuota(sessionInfo.getId(), request.getUpdateQuota());
        //修改操作
        if (dbEntity == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }

        //todo 当前排号中场次，同步库存
        LocalDateTime nowTime = LocalDateTime.now();
        LocalDateTime dayTime = LocalDateTime.of(nowTime.getYear(),nowTime.getMonth(),nowTime.getDayOfMonth(),0,0,0);;
        Criteria configWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.CREATE_TIME).gte(dayTime);//当天开启排队
        HJQueueConfig config = queueConfigRepository.queryOne(configWhere);
        if(config != null && config.getSessionID() == sessionInfo.getId()){
            var configLog = new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("修改库存：变更库存 %d，变更前最大库存 %d", request.getUpdateQuota(), config.getMaxQueue()));
            queueConfigRepository.changeMaxCount(config.getId(), request.getUpdateQuota(), configLog);
        }

        return true;
    }



    //region API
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
        response.setMaxQueue(config.getMaxQueue());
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
//            if(queueActivity.getDailyEndTime() != null &&  queueActivity.getDailyEndTime().isBefore(nowTime.toLocalTime())) {
//                response.setEndQueue(true); //排队获取已结束，最晚入场时间
//            }
            if(config.getSessionEndTime() != null && config.getSessionStartTime() != null){
                // 将 LocalTime 转换为 LocalDateTime，日期部分为当前日期
                //排队已结束，最晚入场时间 //排队已结束，未到入场时间
                if(config.getSessionStartTime().isAfter(nowTime.toLocalTime()) || config.getSessionEndTime().isBefore(nowTime.toLocalTime())){
                    response.setEndQueue(true);
                }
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
        entity.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("后台-修改可排队状态: %s", request.isOpenQueue() ? "开启排队" : "关闭排队")));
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
            logs.add(new OperateLog(getCurrUser().getId(),getCurrUser().getName(),LocalDateTime.now(), String.format("后台-开启排队：%d 位", nowSession.getTotalQuota())));

            entity.setLogs(logs);
            entity.setOpenQueue(true); //创建 默认开启
            defaualVal(entity);
            queueConfigRepository.saveEntity(entity);

            return true;
        }

        HJQueueConfig dbEntity = config.CreateEntity();
        dbEntity.setLogs(config.getLogs());
        dbEntity.getLogs().add(new OperateLog(getCurrUser().getId(),getCurrUser().getName(),LocalDateTime.now(), String.format("后台-开启排队")));
        dbEntity.setOpenQueue(true);
        defaualVal(dbEntity);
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
            if(i<nowSessionInfoList.size()-1){
                HJSessionInfo lastSession = nowSessionInfoList.get(i+1);
                if (nowTime.toLocalTime().isAfter(session.getEndTime())
                        && nowTime.toLocalTime().isBefore(lastSession.getStartTime())) {
                    return BizResultUtil.success(lastSession);
                }
            }

        }

        return BizResultUtil.fail(10003, "无可用场次");
    }


    public Pager<QueueInfoRecordDTO> GetQueueList(QueueInfoRecordRequest request){

        var pageInfo = queueInfoRepository.qryQueueInfoListPage(request);
        if(pageInfo != null){
            boolean callWaiting = true;
            for (QueueInfoRecordDTO info : pageInfo.getData()) {
                if(info.getCallTime() != null){
                    ZonedDateTime zonedDateTime = info.getCallTime().atZone(ZoneId.systemDefault());
                    Instant instant = zonedDateTime.toInstant();
                    Instant now = Instant.now();
                    if(info.getStatus() != 1 && info.getUpdateTime() != null){
                        now = info.getUpdateTime().toInstant(ZoneOffset.UTC);
                    }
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

    public Pager<QueueInfoRecordDTO> GetQueueListV2(QueueInfoRecordRequest request){

        var pageInfo = queueInfoRepository.qryQueueInfoListPageV2(request);
        return pageInfo;
    }



    /**
     * 获取订单日志
     */
    public List<OperateLogDto> getQueueLogs(IdRequest request) {
        var record = queueInfoRepository.queryById(request.getId());
        if (record == null) {
            throw new BizException(0, "订单不存在");
        }
        return ModelConverterUtil.toVos(record.getLogs(), OperateLogDto.class);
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
            entity.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("后台-修改排队状态：%s", queueStatusStr)));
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
                        checkMissedNumber(queueInfo);
                    }

                    if(request.getStatus() == 3 || request.getStatus() == 5){
                        //取消排队 退积分
                        revokePayBonus(queueInfo);
                    }
                }


                //region 发消息模板 推送消息
                try {
                    CompletableFuture.runAsync( () -> {
//                    asyncService.asyncDo(() -> {

                        Criteria queueWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
                        HJQueueInfo dbEntity = queueInfoRepository.queryOne(queueWhere);

                        if(StringUtils.isNotEmpty(dbEntity.getMobile())){

                            //入场 状态 不做通知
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

                                Criteria queueListWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("QueueTime").gte(dbEntity.getQueueTime())
                                        .and("EntryMethodType").is(1).and("Status").is(2).and("IsDel").ne(true);
                                Query query = new Query(queueListWhere);
                                query.limit(activityQueue.getQueueSetting().getAdvanceCall() + 1);
                                ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.ASC, "QueueTime")).with(Sort.by(Sort.Direction.ASC, DBConsts.CREATE_TIME));
                                List<HJQueueInfo> queueInfoList = queueInfoRepository.query(query, sortFunction);

                                //todo 根据当前提前叫号设置的人数，当到达设置的排队人数时发送叫号通知信息，此后每当排队人数减少，系统都自动发送叫号通知信息
                                if(!CollectionUtils.isEmpty(queueInfoList)){

                                    if(activityQueue.getQueueSetting().isAllowAdvance()){
                                        if(queueInfoList.stream().count() <= activityQueue.getQueueSetting().getAdvanceCall() + 1){
                                            //超前排号 倒计时
                                            for (int i = 1; i <= queueInfoList.size(); i++) {
                                                HJQueueInfo msgQueue = queueInfoList.get(i-1);

                                                var sendRequest = new SendMessageRequest();
                                                sendRequest.Module = "custombusiness";
                                                sendRequest.Event = "HuiJuActivityQueuingNotice";//排队中 进度通知
                                                sendRequest.MallId = request.getMallID();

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
                                                var userAuth = new UserAuth();
                                                userAuth.UserId = msgQueue.getUserID();
                                                userAuth.Mobile = msgQueue.getMobile();
                                                userAuth.UserType = 1;
                                                sendRequest.UserAuth = userAuth;
                                                messageCenterClient.sendMessage(sendRequest);
                                            }
                                        }
                                    }else{

                                        if(queueInfoList.stream().count() == activityQueue.getQueueSetting().getAdvanceCall() + 1){
                                            HJQueueInfo msgQueue = queueInfoList.get(activityQueue.getQueueSetting().getAdvanceCall());

                                            var sendRequest = new SendMessageRequest();
                                            sendRequest.Module = "custombusiness";
                                            sendRequest.Event = "HuiJuActivityQueuingNotice";//排队中 进度通知
                                            sendRequest.MallId = request.getMallID();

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

    /**
     * 取消排号 - 回滚积分支付
     */
    public void  revokePayBonus(HJQueueInfo order){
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
                    ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest=new ModifyVipBonusRevokeRequest();
                    modifyVipBonusRevokeRequest.setMallID(order.getMallid());
                    modifyVipBonusRevokeRequest.setUserID(order.getUserID());
                    modifyVipBonusRevokeRequest.setBonusAction(2000);
                    modifyVipBonusRevokeRequest.setBonus(order.getPayBonus());
                    modifyVipBonusRevokeRequest.setRollBackRefID(order.getBonusRefID() + "_Revoke");
                    modifyVipBonusRevokeRequest.setRefID(order.getBonusRefID());
                    modifyVipBonusRevokeRequest.setReason("儿童乐园线上排号-支付积分回滚");
                    var revokeResult=clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
                    if(revokeResult.getCode() == 1){
                        dbEntity.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("回滚积分成功")));
                        dbEntity.setBonusStatus(2);
                        dbEntity.setPayBonus(null);
                    }else{
                        dbEntity.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("回滚积分失败: %s", revokeResult.getMessage())));
                        dbEntity.setBonusStatus(-2);
                    }
                }catch (Exception ex){
                    dbEntity.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("回滚积分失败: %s", ex.getMessage())));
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
                GetUserRequest userRequest = new GetUserRequest(order.getMallid(), order.getMobile());
                var userInfo = clientUser.getUser(userRequest);
                if (userInfo != null && userInfo.getCode() == 1) {
                    blacklistRecord.setNickName(userInfo.getData().getNickName());
                }
                blacklistRecord.setViolationType(ViolationType.MISSED_CALL_VIOLATION.getCode());
                blacklistRecord.setRemarks("过号次数超过上限");
                blacklistRecord.setAddType(BlacklistAddType.AUTO_ADD.getCode());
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
                logs.add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                        String.format("添加黑名单，违规类型：%s，限制周期：%s",
                                ViolationType.getByCode(blacklistRecord.getViolationType()).getDesc(),
                                blacklistRecord.getRestrictionPeriod() != null ? blacklistRecord.getRestrictionPeriod() + "个月" : "永久")));
                blacklistRecord.setLogs(logs);

                // 保存黑名单记录
                HJBlacklistRecord savedRecord = blacklistRecordRepository.saveEntity(blacklistRecord);
            }
        }

    }

    /**
     * 线下取号
     */
    public Boolean OfflineQueue(OfflineQueueRequest request){

        if(request.getNumber() == null || request.getNumber() <= 0){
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
            if(dbActivity.getApplicantSetting().isEnableLimitNumber() && dbActivity.getApplicantSetting().getLimitNumber() < request.getNumber()) {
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

        //todo 场次时间替换每日入参时间
//        if(dbActivity.getDailyEndTime() != null && dbActivity.getDailyStartTime() != null){
//            // 将 LocalTime 转换为 LocalDateTime，日期部分为当前日期
//            LocalDateTime dailyStartDateTime = LocalDateTime.of(nowTime.toLocalDate(), dbActivity.getDailyStartTime());
//            LocalDateTime dailyEndDateTime = LocalDateTime.of(nowTime.toLocalDate(), dbActivity.getDailyEndTime());
//            if(dailyStartDateTime.isAfter(nowTime) || dailyEndDateTime.isBefore(nowTime)){
//                throw new BizException(0, "当前未在活动开始时间！");
//            }
//        }


        Criteria configWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.CREATE_TIME).gte(dayTime);//当天开启排队
        HJQueueConfig config = queueConfigRepository.queryOne(configWhere);
        if(config == null){
            throw new BizException(0, "当天还未开启排队！");
        }
        if(request.getNumber() > config.getMaxQueue() - config.getQueueCount() - config.getEntryCount()){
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
        var cg_card = queueConfigRepository.changeQueueCount(config.getId(), request.getNumber());
        if(cg_card == null)
        {
            throw new BizException(0, "排队失败，活动人数已超过可排队人数！");
        }
        if(0 > cg_card.getMaxQueue() - cg_card.getQueueCount() - cg_card.getEntryCount()){
            queueConfigRepository.changeQueueCount(config.getId(), -request.getNumber());
            throw new BizException(0, "排队失败，活动人数已超过可排队人数！");
        }

        //todo 同步更新 扣减 场次库存
        sessionInfoRepository.changeRemainingQuota(config.getSessionID(), -request.getNumber());

        HJQueueInfo entity = HJQueueInfo.CreateEntity(HJQueueInfo.class);
        entity.setMallid(request.getMallID());
        List<OperateLog> logs = new ArrayList<>();
        logs.add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("后台-线下排队")));
        var recordNo = autoIncrementedStringRepository.getNextCode("No", request.getMallID(), HJQueueInfo.class.getName(),
                "RecordNo", "000000");
        entity.setRecordNo(recordNo);
        entity.setMobile(request.getMobile());
        entity.setNumber(request.getNumber());
        entity.setEntryMethodType(1);
        var signNO = autoIncrementedStringRepository.getNextId(Long.parseLong(config.getConfigNo()), HJQueueInfo.class.getName(),"SignNo", 0L);
        entity.setSignNo(signNO.toString());
        entity.setQueueTime(nowTime);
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
//                asyncService.asyncDo(() -> {
                var sendRequest = new SendMessageRequest();
                sendRequest.Module = "custombusiness";
                sendRequest.Event = "HuiJuActivityConfirmQueueNotice";//确认排队

                //查询可用排队人数
                Criteria queueCountWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).ne(finalEntity.getId()).and("QueueTime").gte(dayTime).and("EntryMethodType").is(1).and("Status").in(1,2);//当天排队
                long queueCount = queueInfoRepository.count(queueCountWhere);
                Map<String, String> parameters = new HashMap<>();
                parameters.put("Title", dbActivity.getTitle());// String.format("%s,%s,下单成功", ServiceTypeEnum.getDesc(entity.getType()), entity.getName()));
                parameters.put("SignNo", signNO.toString());
                parameters.put("Number", String.valueOf(request.getNumber()));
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
    //endregion  api

    /**
     * 同步卡级配置，确保configList与standardList中的卡级信息一致
     * 1. 如果configList中缺少standardList中的卡级，则添加
     * 2. 如果configList中有多余的卡级（standardList中不存在），则移除
     *
     * @param configList 需要同步的卡级配置列表
     * @param standardList 标准卡级列表
     * @return 同步后的卡级配置列表
     */
    private List<CardDepositBonusConfigDTO> syncCardConfig(List<CardDepositBonusConfigDTO> configList, List<CardDepositBonusConfigDTO> standardList) {
        if (configList == null || standardList == null || standardList.isEmpty()) {
            return standardList;
        }

        // 创建一个新的列表用于存储同步后的结果
        List<CardDepositBonusConfigDTO> syncedList = new ArrayList<>();

        // 创建一个Map来存储configList中的卡级信息，以cardTypeID为键
        Map<Long, CardDepositBonusConfigDTO> configMap = new HashMap<>();
        for (CardDepositBonusConfigDTO card : configList) {
            configMap.put(card.getId(), card);
        }

        // 遍历standardList，确保所有标准卡级都在结果列表中
        for (CardDepositBonusConfigDTO standardCard : standardList) {
            CardDepositBonusConfigDTO configCard = configMap.get(standardCard.getId());
            if (configCard != null) {
                // 如果configList中存在该卡级，使用configList中的配置，但确保卡级信息一致
                configCard.setId(standardCard.getId());
                configCard.setCardLevel(standardCard.getCardLevel());
                configCard.setTitle(standardCard.getTitle());
                syncedList.add(configCard);
            } else {
                // 如果configList中不存在该卡级，添加standardList中的卡级
                syncedList.add(standardCard);
            }
        }

        return syncedList;
    }

    /**
     * 查询黑名单规则
     * @param request 请求参数
     * @return 黑名单规则
     */
    public BlacklistConfigResponse getBlacklistConfig(BaseMallIDRequest request) {
        if (request.getMallID() <= 0) {
            throw new BizException(0, "商场ID不能为空！");
        }

        // 查询黑名单规则
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        HJBlacklistConfig config = blacklistConfigRepository.queryOne(criteria);

        BlacklistConfigResponse response = new BlacklistConfigResponse();
        if (config == null) {
            // 如果不存在配置，返回默认值
            response.setId(0);
            return response;
        }

        // 转换为响应对象
        response.setId(config.getId());
        response.setMissedCallLimit(config.getMissedCallLimit());
        response.setQueueRestrictionCount(config.getQueueRestrictionCount());
        response.setMinorViolationLimit(config.getMinorViolationLimit());
        response.setSeriousViolationLimit(config.getSeriousViolationLimit());
        response.setCustomerService(config.getCustomerService());

        return response;
    }

    /**
     * 更新黑名单规则
     * @param request 请求参数
     * @return 操作结果
     */
    public Boolean updateBlacklistConfig(BlacklistConfigRequest request) {
        if (request.getMallID() <= 0) {
            throw new BizException(0, "商场ID不能为空！");
        }

        // 查询黑名单规则
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        HJBlacklistConfig config = blacklistConfigRepository.queryOne(criteria);

        if (config == null) {
            // 如果不存在配置，创建新配置
            config = HJBlacklistConfig.CreateEntity(HJBlacklistConfig.class);
            config.setMallid(request.getMallID());
        } else {
            // 如果存在配置，创建更新实体
            config = config.CreateEntity();
        }

        // 设置配置值
        config.setMissedCallLimit(request.getMissedCallLimit());
        config.setQueueRestrictionCount(request.getQueueRestrictionCount());
        config.setMinorViolationLimit(request.getMinorViolationLimit());
        config.setSeriousViolationLimit(request.getSeriousViolationLimit());
        config.setCustomerService(request.getCustomerService());

        // 保存配置
        HJBlacklistConfig savedConfig = blacklistConfigRepository.saveEntity(config);
        if (savedConfig == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }

        return true;
    }

    /**
     * 添加黑名单
     * @param request 请求参数
     * @return 操作结果
     */
    public Boolean addBlacklist(AddBlacklistRequest request) {
        if (request.getMallID() <= 0) {
            throw new BizException(0, "商场ID不能为空！");
        }

        if (request.getMobile() == null || request.getMobile().isEmpty()) {
            throw new BizException(0, "用户手机号不能为空！");
        }

        if (request.getViolationType() == null) {
            throw new BizException(0, "违规类型不能为空！");
        }

        // 查询黑名单规则
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        HJBlacklistConfig config = blacklistConfigRepository.queryOne(criteria);
        if (config == null){
            throw new BizException(0, "黑名单规则不存在！");
        }

        // 检查是否已存在相同手机号的黑名单记录
        Criteria existsCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and("Mobile").is(request.getMobile())
                .and("RestrictionStatus").is(RestrictionStatus.RESTRICTING.getCode());
        HJBlacklistRecord existingRecord = blacklistRecordRepository.queryOne(existsCriteria);
        if (existingRecord != null) {
            throw new BizException(0, "该用户已在黑名单中！");
        }
        GetUserRequest userRequest = new GetUserRequest(request.getMallID(), request.getMobile());
        var userInfo = clientUser.getUser(userRequest);
        if (userInfo == null || userInfo.getCode() != 1) {
            throw new BizException(0, "用户信息获取失败！");
        }

        // 创建黑名单记录
        HJBlacklistRecord record = HJBlacklistRecord.CreateEntity(HJBlacklistRecord.class);
        record.setMallid(request.getMallID());
        record.setAddType(BlacklistAddType.MANUAL_ADD.getCode());
        // 生成黑名单记录编号
        String recordNo = autoIncrementedStringRepository.getNextCode("BL", request.getMallID(),
                HJBlacklistRecord.class.getName(), "RecordNo", "000000");
        record.setRecordNo(recordNo);

        record.setMobile(request.getMobile());
        record.setUserId(userInfo.getData().getId());
        record.setNickName(userInfo.getData().getNickName());
        record.setViolationType(request.getViolationType());
        if(request.getViolationType() == ViolationType.MINOR_VIOLATION.getCode()){
            record.setRestrictionPeriod(config.getMinorViolationLimit());
        }
        if(request.getViolationType() == ViolationType.SERIOUS_VIOLATION.getCode()){
            record.setRestrictionPeriod(config.getSeriousViolationLimit());
        }
        record.setRestrictionStatus(RestrictionStatus.RESTRICTING.getCode());
        record.setRemarks(request.getRemarks());

        if(record.getRestrictionPeriod() != null && record.getRestrictionPeriod() > 0){
            // 计算解除时间 - 增加指定月数后的23点59分59秒
            LocalDateTime now = LocalDateTime.now();
            LocalDateTime releaseTime = now.plusMonths(record.getRestrictionPeriod())
                    .withHour(23)
                    .withMinute(59)
                    .withSecond(59);
            record.setReleaseTime(releaseTime);
        }

        // 添加操作日志
        List<OperateLog> logs = new ArrayList<>();
        logs.add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(),
                String.format("添加黑名单，违规类型：%s，限制周期：%s",
                        ViolationType.getByCode(request.getViolationType()).getDesc(),
                        record.getRestrictionPeriod() != null ? record.getRestrictionPeriod() + "个月" : "永久")));
        record.setLogs(logs);

        // 保存黑名单记录
        HJBlacklistRecord savedRecord = blacklistRecordRepository.saveEntity(record);
        if (savedRecord == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }

        return true;
    }

    /**
     * 移除黑名单
     * @param request 请求参数
     * @return 操作结果
     */
    public Boolean removeBlacklist(IdRequest request) {
        if (request.getId() <= 0) {
            throw new BizException(0, "黑名单ID不能为空！");
        }

        // 查询黑名单记录
        HJBlacklistRecord record = blacklistRecordRepository.queryById(request.getId());
        if (record == null) {
            throw new BizException(0, "黑名单记录不存在！");
        }

        // 检查是否已解除
        if (record.getRestrictionStatus() != RestrictionStatus.RESTRICTING.getCode()) {
            throw new BizException(0, "该黑名单记录已解除！");
        }

        // 创建更新实体
        HJBlacklistRecord updateRecord = record.CreateEntity();
        updateRecord.setRestrictionStatus(RestrictionStatus.RELEASED_MANUAL.getCode());

        // 添加操作日志
        if (record.getLogs() == null) {
            updateRecord.setLogs(new ArrayList<>());
        } else {
            updateRecord.setLogs(record.getLogs());
        }
        updateRecord.getLogs().add(new OperateLog(getCurrUser().getId(), getCurrUser().getName(),
                LocalDateTime.now(), "手动解除黑名单"));

        // 保存更新
        boolean result = blacklistRecordRepository.updateById(updateRecord);
        if (!result) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }

        return true;
    }

    /**
     * 分页查询黑名单列表
     * @param request 请求参数
     * @return 黑名单列表
     */
    public Pager<BlacklistRecordDTO> getBlacklistPage(BlacklistQueryRequest request) {
        if (request.getMallID() <= 0) {
            throw new BizException(0, "商场ID不能为空！");
        }

        // 执行分页查询
        var pagerInfo = blacklistRecordRepository.qryListPage(request);

        List<BlacklistRecordDTO> dtoList = new ArrayList<>();
        for (BlacklistRecordDTO record : pagerInfo.getData()) {
            // 设置枚举描述
            if (record.getViolationType() != null) {
                ViolationType type = ViolationType.getByCode(record.getViolationType());
                if (type != null) {
                    record.setViolationTypeDesc(type.getDesc());
                }
            }
            if (record.getAddType() != null) {
                BlacklistAddType type = BlacklistAddType.getByCode(record.getAddType());
                if (type != null) {
                    record.setAddTypeDesc(type.getDesc());
                }
            }
            if (record.getRestrictionStatus() != null) {
                RestrictionStatus status = RestrictionStatus.getByCode(record.getRestrictionStatus());
                if (status != null) {
                    record.setRestrictionStatusDesc(status.getDesc());
                }
            }
            // 转换日志
            if (record.getLogs() != null) {
                record.setLogs(ModelConverterUtil.toVos(record.getLogs(), OperateLogDto.class));
            }
            dtoList.add(record);
        }
        return pagerInfo;
    }
    public List<OperateLogDto> getLogs(IdRequest request) {
        var record = blacklistRecordRepository.queryById(request.getId());
        if (record == null) {
            throw new BizException(0, "记录不存在");
        }
        return ModelConverterUtil.toVos(record.getLogs(), OperateLogDto.class);
    }


}
