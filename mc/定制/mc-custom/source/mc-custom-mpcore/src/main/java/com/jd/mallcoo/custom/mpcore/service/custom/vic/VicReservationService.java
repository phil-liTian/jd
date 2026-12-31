package com.jd.mallcoo.custom.mpcore.service.custom.vic;

import cn.hutool.core.date.DatePattern;
import cn.hutool.core.date.LocalDateTimeUtil;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.AdviceConvert;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.BusinessStatsKeyHelper;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.request.tgl.vic.*;
import com.jd.mallcoo.custom.contract.response.tgl.vic.AvailableSessionModel;
import com.jd.mallcoo.custom.contract.response.tgl.vic.VicReservationTableResult;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.taikoo.vic.*;
import com.jd.mallcoo.custom.mp.contract.request.taikoo.vic.VicReservationQualificationRequest;
import com.jd.mallcoo.custom.mp.contract.response.taikoo.vic.*;
import com.jd.mallcoo.custom.mp.contract.response.taikoo.vic.QueryBlockDatesResponse;
import com.jd.mallcoo.custom.mpcore.client.bi.ClientBI;
import com.jd.mallcoo.custom.mpcore.client.bi.dto.BIAnalysisResponseModel;
import com.jd.mallcoo.custom.mpcore.client.bi.dto.AnalysisAttributeRequest;
import com.jd.mallcoo.custom.mpcore.client.bi.dto.AnalysisBehaviorRequest;
import com.jd.mallcoo.custom.mpcore.client.custom.CustomV3Client;
import com.jd.mallcoo.custom.mpcore.client.dto.BaseMcAPIResponse;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.PurchaseStatisticsRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo.vic.*;
import com.jd.mallcoo.custom.mpcore.service.RedisUtils;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.CardTypeEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.PurchaseStatistics;
import com.jd.mallcoo.custom.pojo.mongo.common.PostionLot;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.Duration;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.ThreadPoolExecutor;
import java.util.stream.Collectors;

/**
 * @Author penghaiqing3
 * @Date 2025/10/10
 * @Desc 太古汇VIC预约服务类
 */
@Service
public class VicReservationService extends ServiceBase {

    // BI分析API常量
    private static final String BI_API_MEMBER_BASIC_INFO = "60D388C262B54766A4BFDB2FF92B07CB";
    private static final String BI_API_CONSUMPTION_INFO = "1EB9C0C5AEF5499FA64ACA10EEA212C1";
    private static final String BI_API_SHOP_INFO = "F9527176EB014D54958562D1E0FDA8B4";

    @Autowired
    private VicReservationConfigRepository vicReservationConfigRepository;

    @Autowired
    private VicReservationRecordRepository vicReservationRecordRepository;

    @Autowired
    private VicNotificationRepository vicNotificationRepository;

    @Autowired
    private VicReservationTableRepository vicReservationTableRepository;

    @Autowired
    private VicReservationOperationLogRepository vicReservationOperationLogRepository;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private PurchaseStatisticsRepository purchaseStatisticsRepository;

    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;

    @Autowired
    private RedisUtils redisTemplate;

    @Autowired
    private CustomV3Client customV3Client;

    @Autowired
    private ThreadPoolExecutor threadPoolExecutor;

    @Autowired
    private ClientBI clientBI;

    @Autowired
    private VicUserFreeReservationQuotaRepository vicUserFreeReservationQuotaRepository;

    @Autowired
    private VicUserReservationRemarkRepository vicUserReservationRemarkRepository;

    @Autowired
    private VicReservationBlockDateRepository vicReservationBlockDateRepository;

    /**
     * 查询预约配置
     * @param request 查询请求
     * @return 预约配置响应
     */
    public VicReservationConfigResponse getReservationConfig(VicReservationConfigQueryRequest request) {
        VicReservationConfig config = vicReservationConfigRepository.findByMallId(request.getMallID());
        if (config == null) {
            throw new BizException("未找到预约配置信息");
        }
        return ModelConverterUtil.toVo(config, VicReservationConfigResponse.class);
    }

    /**
     * 修改预约配置
     * @param request 修改请求
     * @return 操作结果
     */
    public Boolean updateReservationConfig(VicReservationConfigUpdateRequest request) {
        String lockKey = "UpdateReservationConfig:" + request.getMallID();
        Boolean lock = redisTemplate.getLock(lockKey, request.getMallID(), 3000L);
        if (lock == false){
            throw new BizException("操作过于频繁，请稍后再试");
        }
        try {
            VicReservationConfig config = vicReservationConfigRepository.findByMallId(request.getMallID());
            if (config == null) {
                // 创建新配置
                config = new VicReservationConfig();
            }
            config = config.CreateEntity();

            config.setMallid(request.getMallID());
            config.setReservationDesc(request.getReservationDesc());
            config.setTableImage(request.getTableImage());
            config.setAfternoonTeaFreeCount(request.getAfternoonTeaFreeCount());
            config.setPersonLimitCount(request.getPersonLimitCount());
            config.setComeInBefore(request.getComeInBefore());
            config.setReservationDays(request.getReservationDays());
            config.setReservationDuration(request.getReservationDuration());
            config.setReservationInterval(request.getReservationInterval());
            config.setTeaCancellationDeadlineTime(request.getTeaCancellationDeadlineTime());
            config.setDailyReservationStartTime(request.getDailyReservationStartTime());
            config.setDailyReservationEndTime(request.getDailyReservationEndTime());
            config.setSupportCardLevels(ModelConverterUtil.toVos(request.getSupportCardLevels(), VicReservationConfig.SupportCardLevel.class));
            List<VicReservationConfig.VicAfternoonTeaPackage> packages
                    = ModelConverterUtil.toVos(request.getAfternoonTeaPackages(),
                    VicReservationConfig.VicAfternoonTeaPackage.class, (AdviceConvert<VicAfternoonTeaPackageDto, VicReservationConfig.VicAfternoonTeaPackage>) (vicAfternoonTeaPackageDto, vicAfternoonTeaPackage) -> {
                        if(StringUtils.isEmpty(vicAfternoonTeaPackage.getPackageId()))
                        {
                            vicAfternoonTeaPackage.setPackageId(UUID.randomUUID().toString());
                        }
                    });
            config.setAfternoonTeaPackages(packages);
            config.setScanCodeDistance(request.getScanCodeDistance());
            config.setVicAddress(request.getVicAddress());
            config.setVicName(request.getVicName());
            config.setVicLocation(null);
            config.setCodeRefreshSecs(request.getCodeRefreshSecs());
            config.setHomePageImg(request.getHomePageImg());
            if(request.getVicLocation()!=null)
            {
                PostionLot postionLot = new PostionLot();
                postionLot.setLongitude(request.getVicLocation().getLongitude());
                postionLot.setLatitude(request.getVicLocation().getLatitude());
                config.setVicLocation(postionLot);
            }
            defaualVal(config);
            vicReservationConfigRepository.saveEntity(config);
        } catch (Exception e) {
            throw new BizException("发生异常,"+e.getMessage());
        } finally {
            redisTemplate.releaseLock(lockKey);
        }
        return true;
    }

    /**
     * 查询预约记录列表
     * @param request 查询请求
     * @return 分页结果
     */
    public Pager<VicReservationRecordResponse> getReservationRecordList(VicReservationRecordListRequest request) {
        if(request.getReservationStartDate() == null)
        {
            request.setReservationStartDate(LocalDateTime.now().plusDays(-30).toLocalDate());
            request.setReservationEndDate(LocalDateTime.now().plusDays(30).toLocalDate());
        }
        return vicReservationRecordRepository.pageQuery(request);
    }

    /**
     * 查询预约记录列表(日历)
     * @param request 查询请求
     * @return 分页结果
     */
    public List<ReservationRecordListByCalendarDayResponse> getReservationRecordListByCalendarDay(VicReservationRecordListByCalendarDayRequest request) {
        List<VicReservationTable> allEnabledTables = vicReservationTableRepository.findAllEnabledTables(request.getMallID());
        List<VicReservationRecord> reservationRecordListByCalendarDay = vicReservationRecordRepository.getReservationRecordListByCalendarDay(request);
        List<ReservationRecordListByCalendarDayResponse> responses = new ArrayList<>();
        allEnabledTables.forEach(table -> {
            ReservationRecordListByCalendarDayResponse reservationRecordListByCalendarDayResponse = new ReservationRecordListByCalendarDayResponse();
            reservationRecordListByCalendarDayResponse.setTableId(table.getTableId());
            reservationRecordListByCalendarDayResponse.setTableName(table.getTableName());
            reservationRecordListByCalendarDayResponse.setCapacity(table.getCapacity());
            reservationRecordListByCalendarDayResponse.setRecordList(new ArrayList<>());
            List<ReservationRecordListByCalendarDayResponse.ReservationRecordByCalendarDay> recordList = new ArrayList<>();
            reservationRecordListByCalendarDay.forEach(record -> {
                if (record.getTableId().equals(table.getTableId())) {
                    ReservationRecordListByCalendarDayResponse.ReservationRecordByCalendarDay reservationRecordByCalendarDay = new ReservationRecordListByCalendarDayResponse.ReservationRecordByCalendarDay();
                    reservationRecordByCalendarDay.setSessionStart(record.getReservationSession());
                    reservationRecordByCalendarDay.setHasAfternoonTea(record.getHasAfternoonTea());
                    reservationRecordByCalendarDay.setStatus(record.getStatus());
                    reservationRecordByCalendarDay.setId(record.getId());
                    if(record.getStatus() == 3){
                        reservationRecordByCalendarDay.setSessionEnd(record.getLeaveTime().toLocalTime());
                    }else{
                        reservationRecordByCalendarDay.setSessionEnd(record.getExpireTime().toLocalTime());
                    }
                    recordList.add(reservationRecordByCalendarDay);
            }});
            reservationRecordListByCalendarDayResponse.setRecordList(recordList);
            responses.add(reservationRecordListByCalendarDayResponse);
        });
        return responses;
    }

    /**
     * 查询客户消息通知
     * @param request 查询请求
     * @return 分页结果
     */
    public List<VicNotificationResponse> getNotificationList(VicNotificationQueryRequest request) {
        if(request.getStartTime() == null)
        {
            request.setStartTime(LocalDate.now().atStartOfDay());
            request.setEndTime(LocalDateTime.now());
        }

        List<VicNotificationResponse> notificationList = vicNotificationRepository.getNotificationList(request);
        // 异步设置未读为已读
        threadPoolExecutor.submit(() -> {
            try {
                List<Long> unreadIds = notificationList.stream()
                        .filter(e -> e.getReadStatus() == 0)
                        .map(e -> e.getId())
                        .collect(Collectors.toList());

                if (!CollectionUtils.isEmpty(unreadIds)) {
                    vicNotificationRepository.markAllAsRead(unreadIds, request.getMallID());
                }
            } catch (Exception e) {
            }
        });
        return notificationList;
    }

    /**
     * 查询预约资格
     * @param request 查询请求
     * @return 预约资格信息
     */
    public CheckReservationQualificationResponse checkReservationQualification(VicReservationQualificationRequest request) {
        // 这里可以根据用户等级、积分、历史记录等进行判断
        BaseMcAPIResponse<GetMallCardResponse> mallCard_res = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, "", request.getSearchKey()));
        if(mallCard_res.getCode() != 1 || mallCard_res.getData() == null)
            mallCard_res = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, request.getSearchKey(), ""));
        if(mallCard_res.getCode() != 1 || mallCard_res.getData() == null)
        {
            throw new BizException("获取用户会员卡失败，"+mallCard_res.getMessage());
        }
        VicReservationConfig config = vicReservationConfigRepository.findByMallId(request.getMallID());
        if (config == null) {
            throw new BizException("未配置预约规则");
        }
        BaseMcAPIResponse<GetMallCardResponse> finalMallCard_res = mallCard_res;
        if(config.getSupportCardLevels().stream().noneMatch(e->e.getCardTypeID().intValue() == finalMallCard_res.getData()
                .getCardTypeID()))
        {
            throw new BizException("用户会员卡级别‘"+finalMallCard_res.getData().getCardTitle()+"’不支持预约");
        }
        CheckReservationQualificationResponse checkReservationQualificationResponse
                = new CheckReservationQualificationResponse();
        checkReservationQualificationResponse.setReservationDays(config.getReservationDays());
        checkReservationQualificationResponse.setReservationDuration(config.getReservationDuration());
        checkReservationQualificationResponse.setReservationInterval(config.getReservationInterval());
        checkReservationQualificationResponse.setDailyReservationStartTime(config.getDailyReservationStartTime());
        checkReservationQualificationResponse.setDailyReservationEndTime(config.getDailyReservationEndTime());
        checkReservationQualificationResponse.setCardNo(mallCard_res.getData().getCardNo());
        checkReservationQualificationResponse.setUserId(mallCard_res.getData().getUID());
        checkReservationQualificationResponse.setMobile(mallCard_res.getData().getMobile());
        checkReservationQualificationResponse.setCardTypeID(mallCard_res.getData().getCardTypeID());
        checkReservationQualificationResponse.setCardTitle(mallCard_res.getData().getCardTitle());
        checkReservationQualificationResponse.setCanReservation(true);
        return checkReservationQualificationResponse;
    }

    /**
     * 客服台预约
     * @param request 预约请求
     * @return 预约记录ID
     */
    public BizResult<Long> createCustomerServiceReservation(VicReservationRequest request) {
        request.setHasAfternoonTea(false);
        request.setReservationType(2);
        request.setOperatorId(getCurrUser().getId());
        request.setOperatorName(getCurrUser().getName());
        if(StringUtils.isNotBlank(request.getPackageId())){
            request.setHasAfternoonTea(true);
        }
        else
            request.setPackageNum(0);
        ResultVO<BizResult<Long>> bizResultResultVO = customV3Client.VicReservation(request);
        return bizResultResultVO.data;
    }

    /**
     * 取消预约
     * @param request 取消请求
     * @return 操作结果
     */
    public BizResult cancelReservation(VicCancelReservationRequest request) {
        request.setOperatorId(getCurrUser().getId());
        request.setOperatorName(getCurrUser().getName());
        request.setCancelType(2);
        ResultVO<BizResult> bizResultResultVO = customV3Client.CancelReservation(request);
        return bizResultResultVO.data;
    }

    /**
     * 标记离场
     * @param request 离场请求
     * @return 操作结果
     */
    public BizResult<Boolean> markLeave(VicMarkLeaveRequest request) {
        request.setOperatorId(getCurrUser().getId());
        request.setOperatorName(getCurrUser().getName());
        ResultVO<BizResult<Boolean>> bizResultResultVO = customV3Client.markLeave(request);
        return bizResultResultVO.data;
    }

    /**
     * 标记出餐
     * @param request 出餐请求
     * @return 操作结果
     */
    public Boolean markServed(VicMarkServedRequest request) {
        VicReservationRecord record = vicReservationRecordRepository.findById(request.getMallID(),request.getReservationId());
        if (record == null) {
            throw new BizException("预约记录不存在");
        }
        record = record.CreateEntity();
        // 更新出餐状态
        record.setIsServed(1);
        defaualVal(record);
        vicReservationRecordRepository.saveEntity(record);
        // 记录操作日志
        saveOperationLog(request.getReservationId(), request.getMallID(),  "客服台标记已出餐");
        return true;
    }

    /**
     * 调整预约信息
     * @param request 调整请求
     * @return 操作结果
     */
    public BizResult adjustReservation(VicAdjustReservationRequest request) {
        VicReservationRecord record = vicReservationRecordRepository
                .findById(request.getMallID(),request.getReservationId());
        if (record == null) {
            throw new BizException("预约记录不存在");
        }

        request.setOperatorId(getCurrUser().getId());
        request.setOperatorName(getCurrUser().getName());
        ResultVO<BizResult> bizResultResultVO = customV3Client.AdjustReservation(request);
        return bizResultResultVO.data;
    }

    /**
     * 查询可用预约桌台
     * @param request 查询请求
     * @return 桌台列表
     */
    public BizResult<List<VicReservationTableResult>> getAvailableTables(VicAvailableTablesQueryRequest request) {
        ResultVO<BizResult<List<VicReservationTableResult>>> bizResultResultVO = customV3Client.GetAvailableTables(request);
        return bizResultResultVO.data;
    }

    /**
     * 查询预约记录详细日志
     * @param request 查询请求
     * @return 日志列表
     */
    public List<VicReservationOperationLogResponse> getReservationOperationLogs(VicReservationOperationLogQueryRequest request) {
        List<VicReservationOperationLog> logs = vicReservationOperationLogRepository.queryList(
                request.getMallID(), request.getReservationRecordId()
        );
        logs = logs.stream()
                .sorted(Comparator.comparing(VicReservationOperationLog::getId))
                .collect(Collectors.toList());
        return ModelConverterUtil.toVos(logs, VicReservationOperationLogResponse.class);
    }

    /**
     * 保存操作日志
     * @param reservationRecordId 预约记录ID
     * @param mallId 商场ID
     * @param operationDesc 操作描述
     */
    private void saveOperationLog(Long reservationRecordId, long mallId, String operationDesc) {
        VicReservationOperationLog log = new VicReservationOperationLog();
        log.setOperationInfo(operationDesc);
        log.setDel(false);
        log.setUpdateTime(LocalDateTime.now());
        log.setMallid(mallId);
        log.setReservationRecordId(reservationRecordId);
        log.setOperatorId(getCurrUser().getId()); // 从当前上下文获取操作人ID
        log.setOperatorName(getCurrUser().getName()); // 从当前上下文获取操作人姓名
        log.setCreateTime(LocalDateTime.now());
        vicReservationOperationLogRepository.saveEntity(log);
    }

    public BizResult<List<AvailableSessionModel>> getAvailableSessions(CheckAvailableReservationRequest request) {
        ResultVO<BizResult<List<AvailableSessionModel>>> bizResultResultVO = customV3Client.GetAvailableSessions(request);
        return bizResultResultVO.data;
    }

    /**
     * 查询预约记录详情
     * @param request
     * @return
     */
    public VicReservationRecordResponse getReservationRecord(IdRequest request) {
        VicReservationRecord record = vicReservationRecordRepository.findById(request.getMallID(),request.getId());
        if (record == null) {
            throw new BizException("预约记录不存在");
        }
        return ModelConverterUtil.toVo(record, VicReservationRecordResponse.class);
    }

    /**
     * 未读消息数量(当天的)
     * @param request
     * @return
     */
    public UnReadNotificationCountResponse getUnReadNotificationCount(BaseMallIDRequest request) {
        List<VicNotification> unreadNotifications = vicNotificationRepository.findUnreadNotifications(request.getMallID(), LocalDate.now().atStartOfDay(), LocalDateTime.now());
        UnReadNotificationCountResponse unReadNotificationCountResponse = new UnReadNotificationCountResponse();
        unReadNotificationCountResponse.setScanUnReadCount(unreadNotifications.stream().filter(e->e.getNotificationType()==2).count());
        unReadNotificationCountResponse.setEntranceUnReadCount(unreadNotifications.stream().filter(e->e.getNotificationType()==1).count());
        return unReadNotificationCountResponse;
    }

    /**
     * 获取会员画像信息
     *
     * @param request 会员画像请求参数
     * @return 会员画像数据
     */
    public BizResult<Map<String, String>> memberProfile(MemberProfileRequest request) {
        try {
            // 优先去取缓存数据
            String cacheKey = "memberProfile:" + LocalDateTimeUtil.formatNormal(LocalDate.now()) + ":" + request.getCardNo();
            Map<String, String> profile = (Map<String, String>)redisTemplate.get(cacheKey);
            if(profile != null)
            {
                return new BizResult<>(profile);
            }
            // 查询会员
            BaseMcAPIResponse<GetMallCardResponse> mallCard_res = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, request.getCardNo(), ""));
            if(mallCard_res.getCode()!=1)
                return new BizResult<>(0,mallCard_res.getMessage());


            // 并行获取三个维度的数据
            CompletableFuture<Map<String, String>> basicInfoFuture = CompletableFuture
                .supplyAsync(() -> getMemberProfileBasicInfo(request), threadPoolExecutor);
                
            CompletableFuture<Map<String, String>> consumptionInfoFuture = CompletableFuture
                .supplyAsync(() -> getMemberConsumptionProfileInfo(request), threadPoolExecutor);
                
            CompletableFuture<Map<String, String>> shopInfoFuture = CompletableFuture
                .supplyAsync(() -> getMemberShopProfileInfo(request), threadPoolExecutor);

            // 等待所有任务完成并合并结果
            Map<String, String> resultMap = new LinkedHashMap<>();
            
            try {
                CompletableFuture.allOf(basicInfoFuture, consumptionInfoFuture, shopInfoFuture)
                        .join();
                
                resultMap.putAll(basicInfoFuture.get());
                resultMap.putAll(consumptionInfoFuture.get());
                resultMap.putAll(shopInfoFuture.get());
                // 查询备注
                List<VicUserReservationRemark> remarks = vicUserReservationRemarkRepository.findByUserId(request.getMallID(), mallCard_res.getData().getUID());
                String remark = remarks.stream().filter(e->StringUtils.isNotBlank(e.getRemarkContent()))
                        .map(e -> e.getRemarkContent()).distinct().collect(Collectors.joining(","));
                resultMap.put("备注",remark);

                // 计算当前时间到当晚24点的剩余秒数
                if(!resultMap.isEmpty())
                {
                    LocalDateTime now = LocalDateTime.now();
                    LocalDateTime endOfDay = now.plusDays(1).toLocalDate().atStartOfDay();
                    long secondsUntilEndOfDay = Duration.between(now, endOfDay).getSeconds();
                    redisTemplate.set(cacheKey, resultMap, secondsUntilEndOfDay);//缓存到当晚24点
                }
                return BizResultUtil.success(resultMap);
                
            } catch (Exception e) {
                return BizResultUtil.fail("获取会员画像失败：" + e.getMessage());
            }
            
        } catch (Exception e) {
            return BizResultUtil.fail("系统异常，请稍后重试");
        }
    }

    /**
     * 获取会员基础信息
     *
     * @param request 请求参数
     * @return 基础信息Map
     */
    private Map<String, String> getMemberProfileBasicInfo(MemberProfileRequest request) {
        try {
            AnalysisAttributeRequest analysisRequest = createAnalysisAttributeRequest(
                request.getMallID(), request.getCardNo(), BI_API_MEMBER_BASIC_INFO);
            
            BIAnalysisResponseModel responseModel = clientBI.AnalysisAttribute(analysisRequest);
            return processBIAnalysisResponse(responseModel);
            
        } catch (Exception e) {
            logger.warn("获取会员基础信息失败，卡号：{}", request.getCardNo(), e);
            return new HashMap<>();
        }
    }

    /**
     * 获取会员消费信息
     *
     * @param request 请求参数
     * @return 消费信息Map
     */
    private Map<String, String> getMemberConsumptionProfileInfo(MemberProfileRequest request) {
        try {
            AnalysisBehaviorRequest analysisRequest = createAnalysisBehaviorRequest(
                request.getMallID(), request.getCardNo(), BI_API_CONSUMPTION_INFO);
            
            BIAnalysisResponseModel responseModel = clientBI.AnalysisBehavior(analysisRequest);
            return processBIAnalysisResponse(responseModel);
            
        } catch (Exception e) {
            return new HashMap<>();
        }
    }

    /**
     * 获取会员店铺信息
     *
     * @param request 请求参数
     * @return 店铺信息Map
     */
    private Map<String, String> getMemberShopProfileInfo(MemberProfileRequest request) {
        try {
            AnalysisBehaviorRequest analysisRequest = createAnalysisBehaviorRequest(
                request.getMallID(), request.getCardNo(), BI_API_SHOP_INFO);
            
            BIAnalysisResponseModel responseModel = clientBI.AnalysisBehavior(analysisRequest);
            return processBIAnalysisResponse(responseModel);
            
        } catch (Exception e) {
            return new HashMap<>();
        }
    }

    /**
     * 创建属性分析请求
     *
     * @param mallId 商场ID
     * @param cardNo 卡号
     * @param apiId API ID
     * @return 分析请求对象
     */
    private AnalysisAttributeRequest createAnalysisAttributeRequest(Long mallId, String cardNo, String apiId) {
        AnalysisAttributeRequest request = new AnalysisAttributeRequest();
        request.setMallID(mallId);
        request.setApiID(apiId);
        request.InjectionByCardNo(cardNo);
        return request;
    }

    /**
     * 创建行为分析请求
     *
     * @param mallId 商场ID
     * @param cardNo 卡号
     * @param apiId API ID
     * @return 分析请求对象
     */
    private AnalysisBehaviorRequest createAnalysisBehaviorRequest(Long mallId, String cardNo, String apiId) {
        AnalysisBehaviorRequest request = new AnalysisBehaviorRequest();
        request.setMallID(mallId);
        request.setApiID(apiId);
        request.InjectionByCardNo(cardNo);
        return request;
    }

    /**
     * 处理BI分析响应数据
     *
     * @param responseModel 响应模型
     * @return 处理后的数据Map
     */
    private Map<String, String> processBIAnalysisResponse(BIAnalysisResponseModel responseModel) {
        Map<String, String> resultMap = new HashMap<>();
        
        // 验证响应数据
        if (!isValidBIResponse(responseModel)) {
            return resultMap;
        }
        
        try {
            List<BIAnalysisResponseModel.BIColumn> columns = responseModel.getData().getSettings().getColumns();
            Map<String, String> rows = responseModel.getData().getRows()
                    .stream()
                    .findFirst().orElse(new HashMap<>());
            
            for (BIAnalysisResponseModel.BIColumn column : columns) {
                if (shouldProcessColumn(column)) {
                    String title = Optional.ofNullable(column.getTitle()).orElse("");
                    String alias = Optional.ofNullable(column.getAlias()).orElse("");
                    
                    if (StringUtils.isNotEmpty(title) && StringUtils.isNotEmpty(alias)
                         && !resultMap.containsKey(title)) {
                        resultMap.put(title,rows.containsKey(alias) ? rows.get(alias):"");
                    }
                }
            }
        } catch (Exception e) {
        }
        return resultMap;
    }

    /**
     * 验证BI响应数据是否有效
     *
     * @param responseModel 响应模型
     * @return 是否有效
     */
    private boolean isValidBIResponse(BIAnalysisResponseModel responseModel) {
        return responseModel != null
            && responseModel.getCode() == 200
            && responseModel.getData() != null
            && responseModel.getData().getRows() !=null
            && responseModel.getData().getSettings() != null
            && !CollectionUtils.isEmpty(responseModel.getData().getSettings().getColumns());
    }

    /**
     * 判断是否应该处理该列
     *
     * @param column 列信息
     * @return 是否处理
     */
    private boolean shouldProcessColumn(BIAnalysisResponseModel.BIColumn column) {
        return column != null && !Optional.ofNullable(column.isHidden()).orElse(false);
    }

    public UserFreeReservationCountResponse getUserFreeReservationCount(UserFreeReservationCountRequest request) {
        // 查询剩余免费次数
        VicReservationConfig config = vicReservationConfigRepository.findByMallId(request.getMallID());
        if (config == null) {
            throw new BizException("未找到预约配置信息");
        }
        // 查询会员及已使用预约次数
        BaseMcAPIResponse<GetMallCardResponse> mallCard_res = clientuser.getMallCard(new GetMallCardRequest(request.getMallID(), 0,"", request.getMobile()));
        if(mallCard_res.getCode()!=1)
            throw new BizException(mallCard_res.getMessage());
        String taiKooVicReservationKey = BusinessStatsKeyHelper.getTaiKooVicReservationKey(
                request.getMallID(), 1, mallCard_res.getData().getUID(),
                LocalDateTimeUtil.format(LocalDate.now(), DatePattern.SIMPLE_MONTH_FORMATTER));
        String taiKooVicReservationTempKey = BusinessStatsKeyHelper.getTaiKooVicReservationKey(
                request.getMallID(), 2, mallCard_res.getData().getUID(),
                LocalDateTimeUtil.format(LocalDate.now(), DatePattern.SIMPLE_MONTH_FORMATTER));
        String taiKooVicReservationTeaKey = BusinessStatsKeyHelper.getTaiKooVicReservationTeaKey(request.getMallID(), mallCard_res.getData().getUID(), LocalDateTimeUtil.format(LocalDate.now(), DatePattern.SIMPLE_MONTH_FORMATTER));
        List<String> statsIds = List.of(taiKooVicReservationKey, taiKooVicReservationTempKey, taiKooVicReservationTeaKey);
        List<PurchaseStatistics> revStatistics = purchaseStatisticsRepository.getStatisticsByIds(statsIds);
        // 查看客服台调整预约
        VicUserFreeReservationQuota userFreeReservationQuota = vicUserFreeReservationQuotaRepository.findByUserIdAndYearMonth(request.getMallID(), mallCard_res.getData().getUID(), LocalDateTimeUtil.format(LocalDate.now(), DatePattern.SIMPLE_MONTH_FORMATTER));
        if(userFreeReservationQuota == null)
            userFreeReservationQuota = new VicUserFreeReservationQuota();
        UserFreeReservationCountResponse userFreeReservationCountResponse = new UserFreeReservationCountResponse();
        userFreeReservationCountResponse.setUserId(mallCard_res.getData().getUID());
        userFreeReservationCountResponse.setMobile(mallCard_res.getData().getMobile());

        VicReservationConfig.SupportCardLevel supportCardLevel = config.getSupportCardLevels().stream().filter(e -> e.getCardTypeID()
                == mallCard_res.getData().getCardTypeID().intValue()).findFirst().orElse(null);
        if(supportCardLevel != null){
            userFreeReservationCountResponse.setTemporaryReservationRealFreeCount(supportCardLevel.getTempEntryFreeCount()
                    + userFreeReservationQuota.getTemporaryReservationFreeCount()
                    - revStatistics.stream().filter(e->e.getId().equals(taiKooVicReservationTempKey)).findFirst().map(e->e.getCount()).orElse(0L).intValue());
            userFreeReservationCountResponse.setAdvanceReservationRealFreeCount(supportCardLevel.getAdvanceReservationFreeCount()
                    + userFreeReservationQuota.getAdvanceReservationFreeCount()
                    - revStatistics.stream().filter(e->e.getId().equals(taiKooVicReservationKey)).findFirst().map(e->e.getCount()).orElse(0L).intValue());

            userFreeReservationCountResponse.setFreeAfternoonRealTeaCount(config.getAfternoonTeaFreeCount()
                    + userFreeReservationQuota.getFreeAfternoonTeaCount()
                    - revStatistics.stream().filter(e->e.getId().equals(taiKooVicReservationTeaKey)).findFirst().map(e->e.getCount()).orElse(0L).intValue());
        }



        userFreeReservationCountResponse.setTemporaryReservationFreeCount(Math.max(userFreeReservationCountResponse.getTemporaryReservationRealFreeCount(),0));
        userFreeReservationCountResponse.setAdvanceReservationFreeCount(Math.max(userFreeReservationCountResponse.getAdvanceReservationRealFreeCount(),0));
        userFreeReservationCountResponse.setFreeAfternoonTeaCount(Math.max(userFreeReservationCountResponse.getFreeAfternoonRealTeaCount(),0));
        return userFreeReservationCountResponse;
    }

    public Boolean addUserFreeReservationCount(AddUserFreeReservationCountRequest request) {
        // 查询会员及已使用预约次数
        BaseMcAPIResponse<GetMallCardResponse> mallCard_res = clientuser.getMallCard(new GetMallCardRequest(request.getMallID(), 0,"", request.getMobile()));
        if(mallCard_res.getCode()!=1)
            throw new BizException(mallCard_res.getMessage());
        String lockKey = "AddUserFreeReservationCountRequest:" + request.getMallID()+":"+request.getMobile();
        Boolean lock = redisTemplate.getLock(lockKey, request.getMallID(), 10000L);
        try {
            if (lock == false){
                throw new BizException("操作过于频繁，请稍后再试");
            }

            // 查询剩余免费次数
            UserFreeReservationCountRequest userFreeReservationCountRequest = new UserFreeReservationCountRequest();
            userFreeReservationCountRequest.setMobile(request.getMobile());
            userFreeReservationCountRequest.setMallID(request.getMallID());
            UserFreeReservationCountResponse userFreeReservationCount = getUserFreeReservationCount(userFreeReservationCountRequest);

            // 基础次数校验
            if((userFreeReservationCount.getTemporaryReservationFreeCount() + request.getTemporaryReservationFreeCount())<0){
                throw new BizException("临时预约免费次数不足,当前剩余"+userFreeReservationCount.getTemporaryReservationFreeCount());
            }
            if((userFreeReservationCount.getAdvanceReservationFreeCount()+request.getAdvanceReservationFreeCount())<0){
                throw new BizException("提前预约免费次数不足,当前剩余"+userFreeReservationCount.getAdvanceReservationFreeCount());
            }
            if((userFreeReservationCount.getFreeAfternoonTeaCount()+request.getFreeAfternoonTeaCount())<0){
                throw new BizException("下午茶免费次数不足,当前剩余"+userFreeReservationCount.getFreeAfternoonTeaCount());
            }
            // 免费机会冲正
            if(userFreeReservationCount.getTemporaryReservationRealFreeCount()<0){
                request.setTemporaryReservationFreeCount(request.getTemporaryReservationFreeCount()+Math.abs(userFreeReservationCount.getTemporaryReservationRealFreeCount()));
            }

            if(userFreeReservationCount.getAdvanceReservationRealFreeCount()<0)
            {
                request.setAdvanceReservationFreeCount(request.getAdvanceReservationFreeCount()+Math.abs(userFreeReservationCount.getAdvanceReservationRealFreeCount()));
            }

            if(userFreeReservationCount.getFreeAfternoonRealTeaCount()<0)
            {
                request.setFreeAfternoonTeaCount(request.getFreeAfternoonTeaCount()+Math.abs(userFreeReservationCount.getAdvanceReservationRealFreeCount()));
            }

            VicUserFreeReservationQuota userFreeReservationQuota = vicUserFreeReservationQuotaRepository.findByUserIdAndYearMonth(request.getMallID(), mallCard_res.getData().getUID(), LocalDateTimeUtil.format(LocalDate.now(), DatePattern.SIMPLE_MONTH_FORMATTER));
            if(userFreeReservationQuota == null)
            {
                userFreeReservationQuota = new VicUserFreeReservationQuota();
                userFreeReservationQuota.setUserId(mallCard_res.getData().getUID());
                userFreeReservationQuota.setMobile(mallCard_res.getData().getMobile());
                userFreeReservationQuota.setYearMonth(LocalDateTimeUtil.format(LocalDate.now(), DatePattern.SIMPLE_MONTH_FORMATTER));
                userFreeReservationQuota.setTemporaryReservationFreeCount(request.getTemporaryReservationFreeCount());
                userFreeReservationQuota.setAdvanceReservationFreeCount(request.getAdvanceReservationFreeCount());
                userFreeReservationQuota.setFreeAfternoonTeaCount(request.getFreeAfternoonTeaCount());
                userFreeReservationQuota.setMallid(request.getMallID());
            }
            else{
                // 直接更新
                VicUserFreeReservationQuota vicUserFreeReservationQuota = vicUserFreeReservationQuotaRepository.updateUserFreeReservationCount(userFreeReservationQuota.getId(),
                        request.getAdvanceReservationFreeCount(),
                        request.getTemporaryReservationFreeCount(),
                        request.getFreeAfternoonTeaCount());
                userFreeReservationQuota =userFreeReservationQuota.CreateEntity();
            }
            defaualVal(userFreeReservationQuota);
            vicUserFreeReservationQuotaRepository.saveEntity(userFreeReservationQuota);
        } finally {
            redisTemplate.releaseLock(lockKey);
        }
        return true;
    }

    /**
     * 查询指定月份的禁用日期集合
     * @param request 查询请求
     * @return 禁用日期响应
     */
    public QueryBlockDatesResponse queryBlockDates(QueryBlockDatesRequest request) {
        VicReservationBlockDate blockDate = vicReservationBlockDateRepository.findByYearMonth(request.getMallID(), request.getYearMonth());
        QueryBlockDatesResponse response = new QueryBlockDatesResponse();
        response.setYearMonth(request.getYearMonth());
        if (blockDate != null) {
            response.setBlockDates(blockDate.getBlockDates());
        } else {
            response.setBlockDates(new ArrayList<>());
        }
        return response;
    }

    /**
     * 保存禁用日期
     * @param request 保存请求
     * @return 操作结果
     */
    public Boolean saveBlockDates(SaveBlockDatesRequest request) {
        String lockKey = "SaveBlockDates:" + request.getMallID() + ":" + request.getYearMonth();
        Boolean lock = redisTemplate.getLock(lockKey, request.getMallID(), 3000L);
        if (lock == false) {
            throw new BizException("操作过于频繁，请稍后再试");
        }
        try {
            VicReservationBlockDate blockDate = vicReservationBlockDateRepository.findByYearMonth(request.getMallID(), request.getYearMonth());
            if (blockDate == null) {
                // 创建新的禁用日期配置
                blockDate = new VicReservationBlockDate();
                blockDate.setMallid(request.getMallID());
                blockDate.setYearMonth(request.getYearMonth());
            } else {
                blockDate = blockDate.CreateEntity();
            }
            blockDate.setBlockDates(request.getBlockDates());
            defaualVal(blockDate);
            vicReservationBlockDateRepository.saveEntity(blockDate);
        } catch (Exception e) {
            throw new BizException("保存禁用日期失败，" + e.getMessage());
        } finally {
            redisTemplate.releaseLock(lockKey);
        }
        return true;
    }

    public List<VicAfternoonTeaPackageDto> getAvailablePackages(BaseMallIDRequest request) {
        VicReservationConfig vicReservationConfig = vicReservationConfigRepository.queryOne(Criteria.where("MallID").is(request.getMallID()));
        if(vicReservationConfig!=null && vicReservationConfig.getAfternoonTeaPackages()!=null)
        {
            return ModelConverterUtil.toVos(vicReservationConfig.getAfternoonTeaPackages()
                    .stream().filter(e->e.getStatus()==1).collect(Collectors.toList()), VicAfternoonTeaPackageDto.class);
        }
        return new ArrayList<>();
    }
}