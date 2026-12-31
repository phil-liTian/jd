package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.core.client.thirdapi.response.OrderStatusResponse;
import com.jd.mallcoo.custom.pojo.mongo.custom.shjl.SHJLTaskInfoDetail;
import org.springframework.data.mongodb.core.BulkOperations;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Update;

import cn.hutool.core.date.DatePattern;
import cn.hutool.core.date.LocalDateTimeUtil;
import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.*;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.base.PostionLotDto;
import com.jd.mallcoo.custom.contract.dto.taikoo.VicChangeProductDto;
import com.jd.mallcoo.custom.contract.dto.zhonghai.GetMemberCodeResponse;
import com.jd.mallcoo.custom.contract.request.taikoo.*;
import com.jd.mallcoo.custom.contract.request.tgl.vic.*;
import com.jd.mallcoo.custom.contract.response.taikoo.VicTableProductCategoryRes;
import com.jd.mallcoo.custom.contract.response.taikoo.VicTableProductInfoRes;
import com.jd.mallcoo.custom.contract.response.taikoo.vic.ProductCategoryResponse;
import com.jd.mallcoo.custom.contract.response.taikoo.vic.ProductInfoResponse;
import com.jd.mallcoo.custom.contract.response.taikoo.vic.VicReservationRecordResponse;
import com.jd.mallcoo.custom.contract.response.tgl.vic.*;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.*;
import com.jd.mallcoo.custom.core.client.custom.CustomClient;
import com.jd.mallcoo.custom.core.client.custom.dto.CustomBaseResponse;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigDto;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.dto.McBaseResponse;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.core.client.open.OpenServiceClient;
import com.jd.mallcoo.custom.core.client.thirdapi.TrdHttpClient;
import com.jd.mallcoo.custom.core.client.thirdapi.model.AnyInvokeBaseModel;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyHttpRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.response.ApiResult;
import com.jd.mallcoo.custom.core.client.thirdapi.response.OrderStatusResponse;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.core.repository.mongo.PurchaseStatisticsRepository;
import com.jd.mallcoo.custom.core.repository.mongo.suning.RecordOpLogRepository;
import com.jd.mallcoo.custom.core.repository.mongo.tgl.vic.*;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.CardTypeEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.PurchaseStatistics;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic.*;
import com.jd.mallcoo.mallservice.enums.BizCodeEnum;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.io.UnsupportedEncodingException;
import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.ZoneOffset;
import java.time.format.DateTimeFormatter;
import java.time.format.TextStyle;
import java.time.temporal.ChronoUnit;
import java.util.*;
import java.util.concurrent.TimeUnit;
import java.util.stream.Collectors;

/**
 * 太古里VIC预约服务
 *
 * @Author penghaiqing3
 * @Date 2025/10/14 10:57
 * @Desc 提供VIC预约相关的业务功能，包括预约资格检查、预约创建、桌台查询等
 */
@Service
public class VicReservationService extends ServiceBase {

    private static final Logger logger = LoggerFactory.getLogger(VicReservationService.class);

    @Autowired
    private ClientUser clientUser;
    @Autowired
    private VicReservationConfigRepository vicReservationConfigRepository;
    @Autowired
    private VicReservationRecordRepository vicReservationRecordRepository;
    @Autowired
    private VicReservationTableRepository vicReservationTableRepository;
    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;
    @Autowired
    private BaseIDRepository<VicReservationOperationLog> vicReservationOperationLogRepository;
    @Autowired
    private PurchaseStatisticsRepository purchaseStatisticsRepository;
    @Autowired
    private TrdHttpClient trdHttpClient;
    @Autowired
    private VicNotificationRepository vicNotificationRepository;
    @Autowired
    private CustomClient customClient;

    @Autowired
    private RedisUtils redisUtils;

    @Autowired
    @Qualifier("CustomRedissonClient")
    private RedissonClient redissonClient;

    @Autowired
    private AsyncService asyncService;

    @Autowired
    private VicUserReservationRemarkRepository vicUserReservationRemarkRepository;

    @Autowired
    private VicUserFreeReservationQuotaRepository vicUserFreeReservationQuotaRepository;

    @Autowired
    private VicReservationBlockDateRepository vicReservationBlockDateRepository;

    @Autowired
    private ClientCoupon clientCoupon;

    @Autowired
    private RecordOpLogRepository recordOpLogRepository;

    @Autowired
    private MallClient mallClient;

    @Autowired
    private OpenServiceClient openServiceClient;

    /**
     * 查询预约资格
     *
     * @param request 查询请求
     * @return 预约资格信息
     * @throws BizException 业务异常
     */
    public CheckReservationQualificationResponse checkReservationQualification(VicReservationQualificationRequest request) {

        try {
            // 获取用户会员卡信息
            GetMallCardResponse mallCardData = getUserMallCard(request);

            // 获取预约配置
            VicReservationConfig config = getReservationConfig(request.getMallID());

            // 验证会员卡级别
            validateCardLevel(mallCardData, config);

            // 构建返回结果
            CheckReservationQualificationResponse response = buildQualificationResponse(config, mallCardData);

            return response;

        } catch (Exception e) {
            logger.warn("检查预约资格失败，mallId: {}, userId: {}, error: {}",
                    request.getMallID(), request.getUserId(), e.getMessage(), e);
            throw new BizException(e.getMessage());
        }
    }

    /**
     * 客服台预约
     *
     * @param request 预约请求
     * @return 预约记录ID
     * @throws BizException 业务异常
     */
    public Long vicReservation(VicReservationRequest request) {

        String lockKey = "VicReservation:" + request.getMallID() + "_lock";
        RLock lock = redissonClient.getLock(lockKey);
        try {
            lock.tryLock(20, TimeUnit.SECONDS);
            return processReservation(request);
        }
        catch (Exception e) {throw new BizException(e.getMessage());}
        finally {
            if(lock.isHeldByCurrentThread())
                lock.unlock();
        }
    }

    /**
     * 处理预约流程
     */
    private Long processReservation(VicReservationRequest request) {
        // 1. 二次校验预约资格
        CheckReservationQualificationResponse qualification = validateReservationQualification(request);

        if(isBlockReservationDate(request.getMallID(), request.getReservationDate())){
            throw new BizException("该日期不可预约");
        }

        // 2. 获取用户信息
        request.setUserId(qualification.getUserId());
        UserCModel userInfo = getUserInfo(request);

        // 3. 验证重复预约
        validateDuplicateReservation(request);

        // 4. 验证预约参数
        validateReservationParams(request,qualification);

        // 5. 获取可用桌台
        List<VicReservationTable> availableTables = getAvailableTables(request);
        VicReservationTable selectedTable = availableTables.get(0);

        // 6. 获取预约配置
        VicReservationConfig config = getReservationConfig(request.getMallID());

        // 7. 创建预约记录
        VicReservationRecord record = createReservationRecord(request, qualification, userInfo, selectedTable, config);

        // 处理预约费用
        processReservationFee(record, config);

        // 处理下午茶费用
        processAfternoonTeaFee(record, request, config);

        // 8. 处理费用和积分
        processFeeAndBonus(record, config);

        // 9. 保存预约记录
        VicReservationRecord savedRecord = vicReservationRecordRepository.saveEntity(record);

        processUserVicRemark(savedRecord);

        // 10. 记录操作日志
        if (record.getRealDecBonus() > 0) {
            saveOperationLog(savedRecord, String.format("预约扣减成功，扣减积分%d", record.getRealDecBonus()));
        }

        // 11. 同步到第三方系统
        syncToThirdParty(savedRecord);
        if(savedRecord.getStatus() == 6)
            throw new BizException("预约申请失败");
        return savedRecord.getId();
    }

    /**
     * 获取用户会员卡信息
     */
    private GetMallCardResponse getUserMallCard(VicReservationQualificationRequest request) {
        UserBaseResponse<GetMallCardResponse> mallCardRes = clientUser.getMallCard(
                new GetMallCardRequest(request.getMallID(), Optional.ofNullable(request.getUserId()).orElse(0L), "", request.getSearchKey()));

        if (mallCardRes.getCode() != 1 || mallCardRes.getData() == null) {
            mallCardRes = clientUser.getMallCard(
                    new GetMallCardRequest(request.getMallID(), 0, request.getSearchKey(), ""));
        }

        if (mallCardRes.getCode() != 1 || mallCardRes.getData() == null) {
            throw new BizException("获取用户会员卡失败，" + mallCardRes.getMessage());
        }

        return mallCardRes.getData();
    }

    /**
     * 获取预约配置
     */
    private VicReservationConfig getReservationConfig(Long mallId) {
        VicReservationConfig config = vicReservationConfigRepository.findByMallId(mallId);
        if (config == null) {
            throw new BizException("未配置预约规则");
        }
        return config;
    }

    /**
     * 验证会员卡级别
     */
    private void validateCardLevel(GetMallCardResponse mallCardData, VicReservationConfig config) {
        boolean isSupported = config.getSupportCardLevels().stream()
                .anyMatch(cardLevel -> cardLevel.getCardTypeID().intValue() == mallCardData.getCardTypeID());

        if (!isSupported) {
            String tips = config.getSupportCardLevels().stream().map(e -> e.getCardTypeName())
                    .collect(Collectors.joining(","));
            throw new BizException("VIP 休息室服务\n" +
                    "仅限 " + tips + "会员预约 ");
        }
    }

    /**
     * 构建预约资格响应
     */
    private CheckReservationQualificationResponse buildQualificationResponse(
            VicReservationConfig config, GetMallCardResponse mallCardData) {

        CheckReservationQualificationResponse response = new CheckReservationQualificationResponse();
        response.setReservationDays(config.getReservationDays());
        response.setReservationDuration(config.getReservationDuration());
        response.setReservationInterval(config.getReservationInterval());
        response.setDailyReservationStartTime(config.getDailyReservationStartTime());
        response.setDailyReservationEndTime(config.getDailyReservationEndTime());
        response.setCardNo(mallCardData.getCardNo());
        response.setUserId(mallCardData.getUID());
        response.setMobile(mallCardData.getMobile());
        response.setCardTypeID(mallCardData.getCardTypeID());
        response.setPersonLimitCount(config.getPersonLimitCount());
        response.setCardTitle(mallCardData.getCardTitle());
        response.setCanReservation(true);
        response.setScanCodeDistance(config.getScanCodeDistance());
        response.setReservationDesc(config.getReservationDesc());

        return response;
    }

    /**
     * 验证预约资格
     */
    private CheckReservationQualificationResponse validateReservationQualification(VicReservationRequest request) {
        VicReservationQualificationRequest qualificationRequest = new VicReservationQualificationRequest();
        qualificationRequest.setUserId(request.getUserId());
        qualificationRequest.setSearchKey(request.getMobile());
        qualificationRequest.setMallID(request.getMallID());

        return checkReservationQualification(qualificationRequest);
    }

    /**
     * 获取用户信息
     */
    private UserCModel getUserInfo(VicReservationRequest request) {
        UserBaseResponse<UserCModel> userRes = clientUser.getUser(
                new GetUserRequest(request.getMallID(), request.getMobile(), request.getUserId()));

        if (userRes.getCode() != 1 || userRes.getData() == null) {
            throw new BizException("获取用户信息失败，" + userRes.getMessage());
        }

        return userRes.getData();
    }

    /**
     * 验证重复预约
     */
    private void validateDuplicateReservation(VicReservationRequest request) {
        if (request.getReservationType() == 1 &&  vicReservationRecordRepository.existReservationRecord(
                request.getMallID(), request.getUserId(), request.getReservationDate())) {
            throw new BizException("预约日期当天您已预约过，请勿重复预约");
        }
    }

    /**
     * 验证预约参数
     */
    private void validateReservationParams(VicReservationRequest request,CheckReservationQualificationResponse qualification) {
        if (request.getReservationCategory() == 2) {
            request.setReservationDate(LocalDate.now());
        }

        if (request.getReservationDate() == null) {
            throw new BizException("预约日期不能为空");
        }

        if(qualification.getPersonLimitCount()>0 && request.getPersonCount() > qualification.getPersonLimitCount()){
            throw new BizException("预约人数不能超过"+qualification.getPersonLimitCount()+"人");
        }

        // 预约日期合法性
        if(LocalDate.now()
                .plusDays(qualification.getReservationDays())
                .compareTo(request.getReservationDate())<0){
            throw new BizException("只能预约最近"+qualification.getReservationDays()+"天");
        }

        if (request.getReservationSession() == null) {
            throw new BizException("预约场次不能为空");
        }
        // 校验场次
        List<AvailableSessionModel> reservationSessions = getReservationSessions(qualification.getDailyReservationStartTime(),
                qualification.getDailyReservationEndTime(),
                qualification.getReservationInterval(),
                request.getReservationDate());
        if (!reservationSessions.stream()
                .anyMatch(e->e.getSessionTime()
                        .equals(request.getReservationSession()
                                .format(DateTimeFormatter.ofPattern("HH:mm"))))) {
            throw new BizException("预约场次不存在");
        }
        if(request.getReservationDate().compareTo(LocalDate.now()) == 0
                && request.getReservationSession()
                    .compareTo(LocalTime.now()) < 0){
            throw new BizException("选择场次无法预约");
        }
    }

    /**
     * 获取可用桌台
     */
    private List<VicReservationTable> getAvailableTables(VicAvailableTablesQueryRequest request) {
        List<VicReservationTable> allEnabledTables = vicReservationTableRepository
                .findAllEnabledTables(request.getMallID(), null);
        if(Optional.ofNullable(request.getAllTables()).orElse(false)){
            return allEnabledTables;
        }
        List<String> availableTableIds;
        if (request.getReservationDate().equals(LocalDate.now())) {
            // 临时入场，查询第三方系统
            availableTableIds = getAvailableTableIdsFromThirdParty(request);
        } else {
            // 提前预约，查询预约表（当天有预约即视为不可用，不再按场次区分）
            availableTableIds = getAvailableTableIdsFromReservationByDate(request, allEnabledTables);
        }

        if (CollectionUtils.isEmpty(availableTableIds)) {
            throw new BizException("无可用桌台");
        }

        List<VicReservationTable> availableTables = allEnabledTables.stream()
                .filter(table -> availableTableIds.contains(table.getTableId()))
                .sorted(Comparator.comparing(VicReservationTable::getCapacity))
                .collect(Collectors.toList());

        if (CollectionUtils.isEmpty(availableTables)) {
            throw new BizException("无可用桌台");
        }

        return availableTables;
    }

    /**
     * 从第三方系统获取可用桌台ID
     */
    private List<String> getAvailableTableIdsFromThirdParty(VicAvailableTablesQueryRequest request) {
        ApiResult result = trdHttpClient.Any(new AnyHttpRequest() {{
            setMethod("VicDeskOccupy");
            setMallID(request.getMallID());
            setRequestObjs(Arrays.asList(getThirdApiAuthorization(request.getMallID())));
        }});

        if (result.getCode() != 1) {
            throw new BizException("查询第三方桌台占用情况失败，" + result.getMessage());
        }

        AnyInvokeBaseModel mbRes = result.getFormatData(AnyInvokeBaseModel.class);
        if (mbRes == null || !mbRes.getSuccess()) {
            throw new BizException("查询第三方桌台占用情况失败，" +
                    (mbRes != null ? mbRes.getExceptionMessage() : "未知错误"));
        }

        VicTableOccupyRes vicTableOccupyRes = JsonUtil.string2Obj(mbRes.getResponse(), VicTableOccupyRes.class);
        if (CollectionUtils.isEmpty(vicTableOccupyRes.getData())) {
            throw new BizException("查询第三方桌台占用情况失败，无数据");
        }

        return vicTableOccupyRes.getData().stream()
                .filter(table -> table.getPeople()!=null && table.getPeople() >= request.getPersonCount() &&
                        table.getStatus() == 4)
                .map(table -> table.getId().toString())
                .collect(Collectors.toList());
    }

    /**
     * 从预约表获取可用桌台ID
     */
    private List<String> getAvailableTableIdsFromReservation(
            VicAvailableTablesQueryRequest request, List<VicReservationTable> allEnabledTables) {

        List<String> tableIds = allEnabledTables.stream()
                .filter(table -> table.getCapacity().intValue() >= request.getPersonCount())
                .map(VicReservationTable::getTableId)
                .collect(Collectors.toList());

        if (CollectionUtils.isEmpty(tableIds)) {
            return new ArrayList<>();
        }

        // 查询已被预订的桌台
        List<VicReservationRecord> reservedRecords = vicReservationRecordRepository.findByReservationDate(
                request.getMallID(), request.getReservationDate(), request.getReservationSession(), tableIds);

        List<String> reservedTableIds = reservedRecords.stream()
                .map(VicReservationRecord::getTableId)
                .collect(Collectors.toList());

        // 返回未被预订的桌台
        return tableIds.stream()
                .filter(tableId -> !reservedTableIds.contains(tableId))
                .collect(Collectors.toList());
    }

    /**
     * 从预约表获取可用桌台ID（按当天维度，只要当天有预约即视为不可用，不再按场次区分）
     */
    private List<String> getAvailableTableIdsFromReservationByDate(
            VicAvailableTablesQueryRequest request, List<VicReservationTable> allEnabledTables) {

        List<String> tableIds = allEnabledTables.stream()
                .filter(table -> table.getCapacity().intValue() >= request.getPersonCount())
                .map(VicReservationTable::getTableId)
                .collect(Collectors.toList());

        if (CollectionUtils.isEmpty(tableIds)) {
            return new ArrayList<>();
        }

        // 查询当天已被预订的桌台（不区分场次）
        List<VicReservationRecord> reservedRecords = vicReservationRecordRepository.findByReservationDate(
                request.getMallID(), request.getReservationDate(), tableIds);

        List<String> reservedTableIds = reservedRecords.stream()
                .map(VicReservationRecord::getTableId)
                .collect(Collectors.toList());

        // 返回当天未被预订的桌台
        return tableIds.stream()
                .filter(tableId -> !reservedTableIds.contains(tableId))
                .collect(Collectors.toList());
    }

    /**
     * 创建预约记录
     */
    private VicReservationRecord createReservationRecord(
            VicReservationRequest request, CheckReservationQualificationResponse qualification,
            UserCModel userInfo, VicReservationTable selectedTable, VicReservationConfig config) {

        VicReservationRecord record = new VicReservationRecord();

        // 基本信息
        record.setMallid(request.getMallID());
        record.setReservationNo(autoIncrementedRepository.getNextCodeUseMallId(
                "VICR", request.getMallID(), "VicReservationRecord",
                "ReservationNo", "000000"));
        record.setUserId(request.getUserId());
        record.setMobile(userInfo.getMobile());
        record.setUserName(StringUtils.isEmpty(userInfo.getUserName())
                ?userInfo.getNickName():userInfo.getUserName());
        record.setGender(userInfo.getGender_New());
        record.setAvatar(userInfo.getAvatar());
        // 会员卡信息
        CardTypeEntity cardTypeEntity = new CardTypeEntity();
        cardTypeEntity.setCardTypeID(qualification.getCardTypeID());
        cardTypeEntity.setCardTypeName(qualification.getCardTitle());
        record.setMemberCardLevel(cardTypeEntity);
        record.setCardNo(qualification.getCardNo());

        // 预约信息
        record.setRemark(request.getRemark());
        record.setReservationCategory(request.getReservationCategory());
        record.setTableId(selectedTable.getTableId());
        record.setTableName(selectedTable.getTableName());
        record.setReservationDate(request.getReservationDate());
        record.setReservationSession(request.getReservationSession());
        record.setReservationTime(LocalDateTime.now());
        record.setPersonCount(request.getPersonCount());
        record.setReservationType(request.getReservationType());
        record.setHasAfternoonTea(Optional.ofNullable(request.getHasAfternoonTea()).orElse(false));
        record.setPackageNum(request.getPackageNum());

        // 状态信息
        record.setStatus(1);
        record.setIsServed(0);
        record.setReservationFree(true);
        record.setTeaFree(true);// 默认值
        record.setRealDecBonus(0);
        record.setReservationDecBonus(0);
        record.setTeaDecBonus(0);
        record.setSyncStatus(true);
        record.setReservationOrderType(0);

        // 时间信息
        record.setExpireTime(record.getReservationSession()
                .atDate(record.getReservationDate())
                .plusMinutes(config.getReservationDuration()));
        record.setTeaReturnTime(config.getTeaCancellationDeadlineTime()
                .atDate(record.getReservationDate().plusDays(-1)));

        record.setReservationDateTime(record.getReservationSession()
                .atDate(record.getReservationDate()));

        // 审计信息
        request.setOperatorName(Optional.ofNullable(request.getOperatorName()).orElse(record.getUserName()));
        request.setOperatorId(Optional.ofNullable(request.getOperatorId()).orElse(record.getUserId()));
        if (record.getId() == 0) {
            record.setCreateTime(LocalDateTime.now());
            record.setCreator(request.getOperatorName());
            record.setCreatorId(request.getOperatorId());
            record.setIsDel(false);
        }
        record.setUpdateTime(LocalDateTime.now());
        record.setUpdator(request.getOperatorName());
        record.setUpdatorId(request.getOperatorId());

        return record;
    }

    /**
     * 处理费用和积分
     */
    private void processFeeAndBonus(VicReservationRecord record, VicReservationConfig config) {
        // 计算实际扣减积分
        calculateRealDecBonus(record);

        // 扣减积分
        if (record.getRealDecBonus() > 0) {
            deductBonus(record);
        }
    }

    /**
     * 处理预约费用
     */
    private void processReservationFee(VicReservationRecord record, VicReservationConfig config) {
        if (record.getReservationType() == 1) { // 线上预约需要校验免费次数

            String stat_month = LocalDateTimeUtil.format(record.getReservationTime().toLocalDate(), DatePattern.SIMPLE_MONTH_FORMATTER);

            String statsId = BusinessStatsKeyHelper.getTaiKooVicReservationKey(
                    record.getMallid(), record.getReservationCategory(), record.getUserId(),
                    stat_month);

            VicReservationConfig.SupportCardLevel supportCardLevel = getSupportCardLevel(record, config);

            int freeCount = record.getReservationCategory() == 1 ?
                    supportCardLevel.getAdvanceReservationFreeCount() : supportCardLevel.getTempEntryFreeCount();

            VicUserFreeReservationQuota userFreeReservationQuota = vicUserFreeReservationQuotaRepository.findByUserIdAndYearMonth(record.getMallid(), record.getUserId(), stat_month);
            if(userFreeReservationQuota!=null)
                freeCount = Math.max(freeCount+(record.getReservationCategory() == 1 ?
                        userFreeReservationQuota.getAdvanceReservationFreeCount() : userFreeReservationQuota.getTemporaryReservationFreeCount()),0);
            boolean freeReservation = purchaseStatisticsRepository.incPurchaseCount(statsId, 1, freeCount);
            record.setReservationFree(freeReservation);
            if (!freeReservation && record.getReservationCategory() == 2) {
                throw new BizException(supportCardLevel.getExceedPromptText());
            }
        }
    }

    private static   VicReservationConfig.SupportCardLevel getSupportCardLevel(VicReservationRecord record, VicReservationConfig config) {
        VicReservationConfig.SupportCardLevel supportCardLevel = config.getSupportCardLevels().stream().filter(e -> e.getCardTypeID() == record.getMemberCardLevel().getCardTypeID().intValue()).findFirst().orElse(null);


        if(supportCardLevel == null)
        {
            supportCardLevel = new VicReservationConfig.SupportCardLevel();
            supportCardLevel.setAdvanceReservationFreeCount(0);
            supportCardLevel.setExceedPointsPerTime(0);
            supportCardLevel.setTempEntryFreeCount(0);
            supportCardLevel.setExceedPromptText("");
            supportCardLevel.setCardTypeID(record.getMemberCardLevel().getCardTypeID().intValue());
            supportCardLevel.setCardTypeName(record.getMemberCardLevel().getCardTypeName());
        }
        return supportCardLevel;
    }

    private static   VicReservationConfig.SupportCardLevel getSupportCardLevel(int cardTypeId, VicReservationConfig config) {
        VicReservationConfig.SupportCardLevel supportCardLevel = config.getSupportCardLevels().stream().filter(e -> e.getCardTypeID() == cardTypeId).findFirst().orElse(null);


        if(supportCardLevel == null)
        {
            supportCardLevel = new VicReservationConfig.SupportCardLevel();
            supportCardLevel.setAdvanceReservationFreeCount(0);
            supportCardLevel.setExceedPointsPerTime(0);
            supportCardLevel.setTempEntryFreeCount(0);
            supportCardLevel.setExceedPromptText("");
            supportCardLevel.setCardTypeID(cardTypeId);
        }
        return supportCardLevel;
    }

    /**
     * 处理下午茶费用
     */
    private void processAfternoonTeaFee(VicReservationRecord record, VicReservationRequest request, VicReservationConfig config) {

        if (request.getReservationType() == 1 && request.getReservationCategory() == 1
                && Optional.ofNullable(record.getHasAfternoonTea()).orElse(false)
                && !StringUtils.isEmpty(request.getPackageId())) {
            // 设置下午茶套餐
            Optional.ofNullable(config.getAfternoonTeaPackages())
                    .orElse(new ArrayList<>())
                    .stream()
                    .filter(pkg -> pkg.getPackageId().equals(request.getPackageId()))
                    .findFirst()
                    .ifPresent(record::setAfternoonTeaPackage);

            if (record.getAfternoonTeaPackage() == null) {
                throw new BizException("下午茶套餐不存在");
            }

            String stat_month = LocalDateTimeUtil.format(record.getReservationTime().toLocalDate(), DatePattern.SIMPLE_MONTH_FORMATTER);
            // 处理下午茶免费次数
            String teaStatsId = BusinessStatsKeyHelper.getTaiKooVicReservationTeaKey(
                    record.getMallid(), record.getUserId(),
                    stat_month);

            VicUserFreeReservationQuota userFreeReservationQuota = vicUserFreeReservationQuotaRepository.findByUserIdAndYearMonth(record.getMallid(), record.getUserId(), stat_month);
            int freeCount = config.getAfternoonTeaFreeCount();
            if(userFreeReservationQuota!=null)
                freeCount = Math.max(freeCount + userFreeReservationQuota.getFreeAfternoonTeaCount(),0);

            boolean freeTea = purchaseStatisticsRepository.incPurchaseCount(
                    teaStatsId, 1, freeCount);
            record.setTeaFree(freeTea);

            record.setPackageNum(request.getPackageNum()==0?1:request.getPackageNum());
        }
        else if (request.getReservationType() == 2 && Optional.ofNullable(record.getHasAfternoonTea()).orElse(false)
                && !StringUtils.isEmpty(request.getPackageId())){// 客服台预约
            // 设置下午茶套餐
            Optional.ofNullable(config.getAfternoonTeaPackages())
                    .orElse(new ArrayList<>())
                    .stream()
                    .filter(pkg -> pkg.getPackageId().equals(request.getPackageId()))
                    .findFirst()
                    .ifPresent(record::setAfternoonTeaPackage);

            if (record.getAfternoonTeaPackage() == null) {
                throw new BizException("下午茶套餐不存在");
            }
            //需要扣除下午茶次数
            String stat_month = LocalDateTimeUtil.format(record.getReservationTime().toLocalDate(), DatePattern.SIMPLE_MONTH_FORMATTER);
            // 处理下午茶免费次数
            String teaStatsId = BusinessStatsKeyHelper.getTaiKooVicReservationTeaKey(
                    record.getMallid(), record.getUserId(),
                    stat_month);

            VicUserFreeReservationQuota userFreeReservationQuota = vicUserFreeReservationQuotaRepository.findByUserIdAndYearMonth(record.getMallid(), record.getUserId(), stat_month);
            int freeCount = config.getAfternoonTeaFreeCount();
            if(userFreeReservationQuota!=null)
                freeCount = Math.max(freeCount + userFreeReservationQuota.getFreeAfternoonTeaCount(),0);

            boolean freeTea = purchaseStatisticsRepository.incPurchaseCount(
                    teaStatsId, request.getPackageNum(), freeCount);
            if(!freeTea){
                throw new BizException("下午茶免费次数不足");
            }
            record.setTeaFree(true);
            record.setPackageNum(request.getPackageNum()==0?1:request.getPackageNum());
        }
    }

    /**
     * 计算实际扣减积分
     */
    private void calculateRealDecBonus(VicReservationRecord record) {
        if(!record.getReservationFree() && record.getHasAfternoonTea() && record.getTeaFree()){
            return;
        }
        VicReservationConfig config = getReservationConfig(record.getMallid());
        VicReservationConfig.SupportCardLevel supportCardLevel = getSupportCardLevel(record, config);
        if (!record.getReservationFree() && record.getHasAfternoonTea() && !record.getTeaFree()) {
            // 预约和下午茶都收费
            record.setReservationDecBonus(supportCardLevel.getExceedPointsPerTime());
            record.setTeaDecBonus(record.getAfternoonTeaPackage().getExceedDeductPoints());
            record.setRealDecBonus(record.getTeaDecBonus());
        } else if (!record.getReservationFree()) {
            // 只有预约收费
            record.setReservationDecBonus(supportCardLevel.getExceedPointsPerTime());
            record.setRealDecBonus(record.getReservationDecBonus());
        } else if (record.getHasAfternoonTea() && !record.getTeaFree()) {
            // 只有下午茶收费
            record.setTeaDecBonus(record.getAfternoonTeaPackage().getExceedDeductPoints());
            record.setRealDecBonus(record.getTeaDecBonus());
        }
    }

    /**
     * 扣减积分
     */
    private void deductBonus(VicReservationRecord record) {
        BonusPostRequest bonusPost = createBonusPostRequest(record,
                -record.getRealDecBonus(), "vic预约扣减积分", record.getReservationNo());

        UserBaseResponse<BonusPostModel> bonusModifyResponse = clientUser.ModifyVipBonus(bonusPost);
        if (bonusModifyResponse.getCode() != 1) {
            // 回滚统计数据
            rollbackStatistics(record);
            throw new BizException("扣减积分失败，" + bonusModifyResponse.getMessage());
        }
    }

    /**
     * 创建积分操作请求
     */
    private BonusPostRequest createBonusPostRequest(VicReservationRecord record, int bonus, String reason, String refId) {
        BonusPostRequest bonusPost = new BonusPostRequest();
        bonusPost.setBonus(bonus);
        bonusPost.setBonusAction(2000);
        bonusPost.setBonusTime(LocalDateTime.now());
        bonusPost.setCreatorID(record.getUpdatorId());
        bonusPost.setCreator(record.getUpdator());
        bonusPost.setMallID(record.getMallid());
        bonusPost.setReason(reason);
        bonusPost.setUserID(record.getUserId());
        bonusPost.setCost(0);
        bonusPost.setPwd("");
        bonusPost.setRefID(refId);
        return bonusPost;
    }

    /**
     * 回滚统计数据
     */
    private void rollbackStatistics(VicReservationRecord record) {
        if (record.getReservationType() == 1 &&  record.getReservationFree()) {
            String revStatsId = BusinessStatsKeyHelper.getTaiKooVicReservationKey(
                    record.getMallid(), record.getReservationCategory(), record.getUserId(),
                    LocalDateTimeUtil.format(record.getReservationTime().toLocalDate(), DatePattern.SIMPLE_MONTH_FORMATTER));
            purchaseStatisticsRepository.resetPurchaseCount(revStatsId, 1);
        }

        if (record.getReservationType() == 1 && record.getHasAfternoonTea() && record.getTeaFree()) {
            String teaStatsId = BusinessStatsKeyHelper.getTaiKooVicReservationTeaKey(
                    record.getMallid(), record.getUserId(),
                    LocalDateTimeUtil.format(record.getReservationTime().toLocalDate(), DatePattern.SIMPLE_MONTH_FORMATTER));
            purchaseStatisticsRepository.resetPurchaseCount(teaStatsId, 1);
        }

        if (record.getReservationType() == 2 && record.getHasAfternoonTea() && record.getTeaFree()) {
            String teaStatsId = BusinessStatsKeyHelper.getTaiKooVicReservationTeaKey(
                    record.getMallid(), record.getUserId(),
                    LocalDateTimeUtil.format(record.getReservationTime().toLocalDate(), DatePattern.SIMPLE_MONTH_FORMATTER));
            purchaseStatisticsRepository.resetPurchaseCount(teaStatsId, record.getPackageNum());
        }
    }

    /**
     * 同步到第三方系统
     */
    private void syncToThirdParty(VicReservationRecord savedRecord) {
        try {
            SycVicOrderToTrdRequest syncRequest = createSyncRequest(savedRecord);
            ApiResult result = trdHttpClient.Any(new AnyHttpRequest() {{
                setMethod("VicOrderCreate");
                setMallID(savedRecord.getMallid());
                setRequestObjs(Arrays.asList(getThirdApiAuthorization(savedRecord.getMallid()), JsonUtil.obj2String(syncRequest)));
            }});

            if (result.getCode() == 1) {
                handleSyncSuccess(result, savedRecord);
            } else {
                AnyInvokeBaseModel mbRes = result.getFormatData(AnyInvokeBaseModel.class);
                if(StringUtils.isEmpty(result.getMessage()) && mbRes!=null){
                    result.setMessage(mbRes.getExceptionMessage());
                }
                handleSyncFailure(result.getMessage(), savedRecord);
                if(result.getCode()== -1)
                {
                    // 超时释放桌台,调用第三方接口
                    asyncService.asyncDo(() -> {
                        try {
                            updateVicOrderStatus(savedRecord, 2, "'已取消'");
                        } catch (Exception e) {
                        }
                    });
                }
            }
        } catch (Exception e) {
            handleSyncFailure(e.getMessage(), savedRecord);
        }
    }

    /**
     * 创建同步请求
     */
    private SycVicOrderToTrdRequest createSyncRequest(VicReservationRecord record) {
        SycVicOrderToTrdRequest syncRequest = new SycVicOrderToTrdRequest();
        syncRequest.setMallCardNo(record.getCardNo());
        syncRequest.setRealName(record.getUserName());
        syncRequest.setUserPhone(record.getMobile());
        syncRequest.setDeskId(Long.parseLong(record.getTableId()));
        syncRequest.setDeskPeople(record.getPersonCount());
        syncRequest.setOrderId(record.getReservationNo());
        syncRequest.setDueStatus(1);
        syncRequest.setDueTime(record.getReservationSession()
                .atDate(record.getReservationDate()).toInstant(ZoneOffset.of("+8"))
                .toEpochMilli());
        syncRequest.setMark(record.getRemark());

        // 添加产品信息
        List<SycVicOrderToTrdRequest.OrderProduct> productList = new ArrayList<>();
        if (record.getAfternoonTeaPackage() != null) {
            SycVicOrderToTrdRequest.OrderProduct orderProduct = new SycVicOrderToTrdRequest.OrderProduct();
            orderProduct.setProductId(record.getAfternoonTeaPackage().getPackageCode());
            orderProduct.setNumber(record.getPackageNum());
            productList.add(orderProduct);
        }
        syncRequest.setProductList(productList);

        return syncRequest;
    }

    /**
     * 处理同步成功
     */
    private void handleSyncSuccess(ApiResult result, VicReservationRecord savedRecord) {
        AnyInvokeBaseModel mbRes = result.getFormatData(AnyInvokeBaseModel.class);
        if (mbRes != null && mbRes.getSuccess()) {
            saveOperationLog(savedRecord, String.format("订单'%s'同步点餐系统成功", savedRecord.getReservationNo()));
            saveOperationLog(savedRecord, "VIC预约成功");
        } else {
            String errorMsg = mbRes != null ? mbRes.getExceptionMessage() : "未知错误";
            handleSyncFailure(errorMsg, savedRecord);
        }
    }

    /**
     * 处理同步失败
     */
    private void handleSyncFailure(String errorMsg, VicReservationRecord savedRecord) {
        saveOperationLog(savedRecord, String.format("订单'%s'同步点餐系统失败，%s", savedRecord.getReservationNo(), errorMsg));

        // 退还积分
        refundBonusOnFailure(savedRecord);

        // 回滚统计数据
        rollbackStatistics(savedRecord);

        // 更新订单状态为失败
        savedRecord.setStatus(6);
        updateReservationStatus(savedRecord.getId(), 6);

        saveOperationLog(savedRecord, "VIC预约失败");
    }

    /**
     * 失败时退还积分
     */
    private void refundBonusOnFailure(VicReservationRecord savedRecord) {
        if (savedRecord.getRealDecBonus() > 0) {
            try {
                BonusPostRequest bonusPost = createBonusPostRequest(savedRecord,
                        savedRecord.getRealDecBonus(), "vic预约扣减积分返还", "R" + savedRecord.getReservationNo());

                UserBaseResponse<BonusPostModel> bonusModifyResponse = clientUser.ModifyVipBonus(bonusPost);
                if (bonusModifyResponse.getCode() != 1) {
                    saveOperationLog(savedRecord, String.format("预约扣减积分返还失败，%s", bonusModifyResponse.getMessage()));
                } else {
                    saveOperationLog(savedRecord, String.format("预约扣减积分返还成功，返还%d积分", savedRecord.getRealDecBonus()));
                }
            } catch (Exception e) {
                logger.warn("退还积分失败，预约号: {}, error: {}", savedRecord.getReservationNo(), e.getMessage(), e);
                saveOperationLog(savedRecord, String.format("预约扣减积分返还异常，%s", e.getMessage()));
            }
        }
    }

    /**
     * 更新预约状态
     */
    private void updateReservationStatus(Long recordId, int status) {
        Map<String, Object> fields = new HashMap<>();
        fields.put("status", status);
        fields.put(DBConsts.UPDATE_TIME, LocalDateTime.now());
        vicReservationRecordRepository.updateFieldsById(recordId, fields);
    }

    /**
     * 保存操作日志
     *
     * @param record        预约记录
     * @param operationDesc 操作描述
     */
    private void saveOperationLog(VicReservationRecord record, String operationDesc) {
        VicReservationOperationLog log = new VicReservationOperationLog();
        log.setOperationInfo(operationDesc);
        log.setDel(false);
        log.setUpdateTime(LocalDateTime.now());
        log.setMallid(record.getMallid());
        log.setReservationRecordId(record.getId());
        log.setOperatorId(record.getUpdatorId());
        log.setOperatorName(record.getUpdator());
        log.setCreateTime(LocalDateTime.now());
        vicReservationOperationLogRepository.saveEntity(log);
    }

    /**
     * 获取第三方API授权信息
     *
     * @return Base64编码的授权字符串
     */
    private String getThirdApiAuthorization(Long mallid) {
        try {
            String vicApiBasicAuthConfig = getVicApiBasicAuthConfig(mallid);
            byte[] token = vicApiBasicAuthConfig.getBytes("utf-8");
            return "Basic "+ new String(Base64.getEncoder().encode(token), "utf-8");
        } catch (UnsupportedEncodingException e) {
            logger.warn("生成第三方API授权信息失败", e);
            return "";
        }
    }

    /**
     * 取消预约
     *
     * @param request
     * @return
     */
    public Boolean cancelVicReservation(VicCancelReservationRequest request) {
        VicReservationRecord record = vicReservationRecordRepository.findById(request.getMallID(), request.getReservationId());
        if (record == null) {
            throw new BizException("预约记录不存在");
        }
        if(request.getUserId()!=null&& request.getUserId()>0 && request.getUserId().longValue()!=record.getUserId())
        {
            throw new BizException("预约记录不存在");
        }
        if(request.getCancelType()!=null && request.getCancelType() == 1) {
            request.setOperatorId(record.getUserId());
            request.setOperatorName(record.getUserName());
        }
        record.setUpdator(request.getOperatorName());
        record.setUpdatorId(request.getOperatorId());

        if (record.getStatus() != 1) {
            throw new BizException("非待使用状态不能取消");
        }
        // 释放桌台,调用第三方接口
        updateVicOrderStatus(record, 2,"'已取消'");
        // 是否返还权益
        VicReservationConfig reservationConfig = vicReservationConfigRepository.findByMallId(request.getMallID());
        if(reservationConfig!=null)
        {
            record.setTeaReturnTime(reservationConfig.getTeaCancellationDeadlineTime()
                    .atDate(record.getReservationDate().plusDays(-1)));
        }
        boolean returnRights = true;
        if (record.getHasAfternoonTea() && record.getTeaReturnTime() != null &&
                record.getTeaReturnTime().isBefore(LocalDateTime.now())) {
            returnRights = false;
        }
        if (returnRights) {
            // 退还积分
            refundBonusOnFailure(record);

            // 回滚统计数据
            rollbackStatistics(record);
        }
        request.setCancelReason(Optional.ofNullable(request.getCancelReason()).orElse(""));
        // 记录操作日志
        saveOperationLog(record,
                (Optional.ofNullable(request.getCancelType()).orElse(1)==1?"用户取消":"客服台取消")+"成功 " + request.getCancelReason());
        record = record.CreateEntity();
        record.setStatus(4); // 已取消
        record.setCancelTime(LocalDateTime.now());
        record.setUpdateTime(LocalDateTime.now());
        record.setUpdator(request.getOperatorName());
        record.setUpdatorId(request.getOperatorId());
        record = vicReservationRecordRepository.saveEntity(record);

        return true;
    }

    /**
     * 更新预约单
     * @param record
     * @param dueStatus 1:预约中 2:取消预约 3:已完成 4:已过期 5:已开台
     * @param dueRemark 描述
     * @return
     */
    private void updateVicOrderStatus(VicReservationRecord record, int dueStatus,String dueRemark) {
        Map<String, Object> updateOrderStatus = new HashMap<>();
        updateOrderStatus.put("orderId", record.getReservationNo());
        updateOrderStatus.put("dueStatus",dueStatus);
        updateOrderStatus.put("dueTime", record.getReservationSession()
                .atDate(record.getReservationDate()).toInstant(ZoneOffset.of("+8"))
                .toEpochMilli());
        updateOrderStatus.put("deskId", record.getTableId());
        updateOrderStatus.put("deskPeople", record.getPersonCount());
        ApiResult result = trdHttpClient.Any(new AnyHttpRequest() {{
            setMethod("UpdateVicOrderStatus");
            setMallID(record.getMallid());
            setRequestObjs(Arrays.asList(getThirdApiAuthorization(record.getMallid()),JsonUtil.obj2String(updateOrderStatus)));
        }});
        AnyInvokeBaseModel mbRes = result.getFormatData(AnyInvokeBaseModel.class);
        String syncToThirdResult = "通知点餐系统预约单"+dueRemark+",通知成功";
        if (result.getCode() != 1 ||  mbRes == null || !mbRes.getSuccess()) {
            if(mbRes == null)
            {
                mbRes = new AnyInvokeBaseModel();
                mbRes.setExceptionMessage(result.getMessage());
            }

            syncToThirdResult = "通知点餐系统预约单"+dueRemark+"，通知失败："+
                    mbRes.getExceptionMessage();
            saveOperationLog(record,syncToThirdResult);
            // 设置订单的通知状态为失败
            vicReservationRecordRepository.updateRecordSyncStatus(record.getId(),false);
            throw new BizException(syncToThirdResult);
        }
        // 设置订单的通知状态为失败
        vicReservationRecordRepository.updateRecordSyncStatus(record.getId(),true);
        saveOperationLog(record,syncToThirdResult);
    }



    /**
     * 关闭桌台
     * @param record
     * @param dueRemark 描述
     * @return
     */
    private void closeDesk(VicReservationRecord record, String dueRemark) {
        Map<String, Object> closeDeskReq = new HashMap<>();
        closeDeskReq.put("deskId", record.getTableId());
        closeDeskReq.put("mark",dueRemark);
        ApiResult result = trdHttpClient.Any(new AnyHttpRequest() {{
            setMethod("CloseDesk");
            setMallID(record.getMallid());
            setRequestObjs(Arrays.asList(getThirdApiAuthorization(record.getMallid()),JsonUtil.obj2String(closeDeskReq)));
        }});
        AnyInvokeBaseModel mbRes = result.getFormatData(AnyInvokeBaseModel.class);
        String syncToThirdResult = "通知点餐系统桌台'"+record.getTableName()+"'关闭,通知成功";
        if (result.getCode() != 1 ||  mbRes == null || !mbRes.getSuccess()) {
            if(mbRes == null)
            {
                mbRes = new AnyInvokeBaseModel();
                mbRes.setExceptionMessage(result.getMessage());
            }

            syncToThirdResult = "通知点餐系统桌台'"+record.getTableName()+"'关闭,通知失败:"+
                    mbRes.getExceptionMessage();
            saveOperationLog(record,syncToThirdResult);
            // 设置订单的通知状态为失败
            throw new BizException(syncToThirdResult);
        }
        // 设置订单的通知状态为成功
        vicReservationRecordRepository.updateRecordSyncStatus(record.getId(),true);
        saveOperationLog(record,syncToThirdResult);
    }


    public Boolean adjustReservation(VicAdjustReservationRequest request) {
        VicReservationRecord record = vicReservationRecordRepository
                .findById(request.getMallID(), request.getReservationId());
        if (record == null) {
            throw new BizException("预约记录不存在");
        }
        record.setUpdator(request.getOperatorName());
        record.setUpdatorId(request.getOperatorId());
        VicReservationConfig vicReservationConfig = vicReservationConfigRepository.findByMallId(request.getMallID());
        if (vicReservationConfig == null)
            throw new BizException("未配置预约信息");

        VicReservationConfig.VicAfternoonTeaPackage vicAfternoonTeaPackage = null;
        // 是否更换商品
        boolean changePackage = false;
        // 设置下午茶套餐
        if(!StringUtils.isEmpty(request.getPackageId())){
            vicAfternoonTeaPackage = Optional.ofNullable(vicReservationConfig.getAfternoonTeaPackages())
                    .orElse(new ArrayList<>())
                    .stream()
                    .filter(pkg -> pkg.getPackageId().equals(request.getPackageId()))
                    .findFirst()
                    .orElse(null);

            if (vicAfternoonTeaPackage == null) {
                throw new BizException("下午茶套餐不存在");
            }
            if(request.getChangePackageNum()!=0)
            {
                teaCountChange(request, record,record.getAfternoonTeaPackage(),vicAfternoonTeaPackage);
            }
        }
        else if(Optional.ofNullable(record.getHasAfternoonTea()).orElse(false)
                && record.getAfternoonTeaPackage() != null
                && !StringUtils.isEmpty(record.getAfternoonTeaPackage().getPackageId()))
        {
            // 下午查清空
            request.setChangePackageNum(-record.getPackageNum());
            teaCountChange(request, record,record.getAfternoonTeaPackage(),null);
        }

        if(record.getReservationDate().compareTo(request.getNewReservationDate())==0&&
            request.getNewReservationSession().compareTo(record.getReservationSession())==0&&
            request.getNewTableId().equals(record.getTableId()))
        {
            // 只更新remark
            record = record.CreateEntity();
            record.setAfternoonTeaPackage(vicAfternoonTeaPackage);
            record.setUpdateTime(LocalDateTime.now());
            record.setRemark(request.getRemark());
            record.setUpdator(request.getOperatorName());
            record.setUpdatorId(request.getOperatorId());
            record = vicReservationRecordRepository.saveEntity(record);
            processUserVicRemark(record);
            return true;
        }
        VicAvailableTablesQueryRequest vicAvailableTablesQueryRequest = new VicAvailableTablesQueryRequest();
        vicAvailableTablesQueryRequest.setReservationDate(request.getNewReservationDate());
        vicAvailableTablesQueryRequest.setReservationSession(request.getNewReservationSession());
        vicAvailableTablesQueryRequest.setPersonCount(record.getPersonCount());
        vicAvailableTablesQueryRequest.setMallID(record.getMallid());
        List<VicReservationTable> vicReservationTables = getAvailableTables(vicAvailableTablesQueryRequest);
        VicReservationTable vicReservationTable = vicReservationTables.stream().filter(e -> e.getTableId().equals(request.getNewTableId())).findFirst().orElse(null);
        if (vicReservationTable == null) {
            throw new BizException("新桌台该预约时间不可用");
        }
        record.setTableId(request.getNewTableId());
        record.setTableName(vicReservationTable.getTableName());
        record.setReservationDate(request.getNewReservationDate());
        record.setReservationSession(request.getNewReservationSession());

        updateVicOrderStatus(record,1,"'已调整");

        // 记录操作日志
        saveOperationLog(record,
                "客服台调整预约信息：" + LocalDateTimeUtil.format(record.getReservationDate(), DatePattern.NORM_DATE_PATTERN)
                        + " " + record.getReservationSession().format(DateTimeFormatter.ofPattern("HH:mm")) + "," + record.getTableName());
        record = record.CreateEntity();
        record.setTableId(request.getNewTableId());
        record.setTableName(vicReservationTable.getTableName());
        record.setReservationDate(request.getNewReservationDate());
        record.setReservationSession(request.getNewReservationSession());
        record.setAfternoonTeaPackage(vicAfternoonTeaPackage);
        record.setExpireTime(record.getReservationSession()
                .atDate(record.getReservationDate())
                .plusMinutes(vicReservationConfig.getReservationDuration()));
        record.setTeaReturnTime(vicReservationConfig.getTeaCancellationDeadlineTime()
                .atDate(record.getReservationDate().plusDays(-1)));
        record.setReservationCategory(request.getNewReservationDate()
                .compareTo(LocalDate.now())==0?2:1);
        record.setReservationDateTime(record.getReservationSession()
                .atDate(record.getReservationDate()));
        record.setRemark(request.getRemark());
        record.setUpdateTime(LocalDateTime.now());
        record.setUpdator(request.getOperatorName());
        record.setUpdatorId(request.getOperatorId());
        record = vicReservationRecordRepository.saveEntity(record);
        processUserVicRemark(record);
        return true;
    }


    private boolean teaCountChange(VicAdjustReservationRequest request, VicReservationRecord record,
                                VicReservationConfig.VicAfternoonTeaPackage oldTeaPackage,VicReservationConfig.VicAfternoonTeaPackage newTeaPackage) {
        // 如果是增加 判断次数还有没有
        String stat_month = LocalDateTimeUtil.format(record.getReservationTime().toLocalDate(), DatePattern.SIMPLE_MONTH_FORMATTER);
        // 处理下午茶免费次数
        String teaStatsId = BusinessStatsKeyHelper.getTaiKooVicReservationTeaKey(
                record.getMallid(), record.getUserId(),
                stat_month);
        VicReservationConfig config = getReservationConfig(request.getMallID());
        VicUserFreeReservationQuota userFreeReservationQuota = vicUserFreeReservationQuotaRepository.findByUserIdAndYearMonth(record.getMallid(), record.getUserId(), stat_month);
        int freeCount = config.getAfternoonTeaFreeCount();
        if(userFreeReservationQuota!=null)
            freeCount = Math.max(freeCount + userFreeReservationQuota.getFreeAfternoonTeaCount(),0);

        boolean freeTea = purchaseStatisticsRepository.incPurchaseCount(
                teaStatsId, request.getChangePackageNum(), freeCount);
        if(!freeTea){
            throw new BizException("下午茶免费次数不足");
        }
        var new_record = vicReservationRecordRepository.updateRecordPackageNum(record.getId(), request.getChangePackageNum());
        if(new_record == null){
            purchaseStatisticsRepository.resetPurchaseCount(teaStatsId,
                    request.getChangePackageNum());
            throw new BizException("下午茶份数不足");
        }
        // 下午茶变更同步给点餐系统
        boolean changeFlag = changeProduct(new_record,
                new_record.getPackageNum() == 0 ? oldTeaPackage.getPackageCode() : newTeaPackage.getPackageCode(),
                new_record.getPackageNum());
        if(!changeFlag)
        {
            // 还原库存及限购
            purchaseStatisticsRepository.resetPurchaseCount(teaStatsId,
                    request.getChangePackageNum());
            throw new BizException("点餐系统下午茶库存不足");
        }
        if(new_record.getPackageNum() == 0)
        {
            Map<String, Object> fields = new HashMap<>();
            fields.put("hasAfternoonTea",false);
            fields.put("afternoonTeaPackage",new VicReservationConfig.VicAfternoonTeaPackage());
            return vicReservationRecordRepository.updateFieldsById(new_record.getId(), fields);
        }
        return true;
    }


    /**
     * 更改商品信息
     * @param record
     * @param productId
     * @param count
     */
    private boolean changeProduct(VicReservationRecord record,String productId,int count) {
        Map<String, Object> updateOrderStatus = new HashMap<>();
        updateOrderStatus.put("orderId", record.getReservationNo());
        List<VicChangeProductDto> productList = new ArrayList<>();
        VicChangeProductDto vicChangeProductDto = new VicChangeProductDto();
        vicChangeProductDto.setProductId(Long.parseLong(productId));
        vicChangeProductDto.setNumber(count);
        productList.add(vicChangeProductDto);
        updateOrderStatus.put("productList",productList);

        ApiResult result = trdHttpClient.Any(new AnyHttpRequest() {{
            setMethod("UpdateOrderProduct");
            setMallID(record.getMallid());
            setRequestObjs(Arrays.asList(getThirdApiAuthorization(record.getMallid()),JsonUtil.obj2String(updateOrderStatus)));
        }});
        AnyInvokeBaseModel mbRes = result.getFormatData(AnyInvokeBaseModel.class);
        String syncToThirdResult = "通知点餐系统预约单调整商品,通知成功";
        if (result.getCode() != 1 ||  mbRes == null || !mbRes.getSuccess()) {
            if(mbRes == null)
            {
                mbRes = new AnyInvokeBaseModel();
                mbRes.setExceptionMessage(result.getMessage());
            }

            syncToThirdResult = "通知点餐系统预约单调整商品，通知失败："+
                    mbRes.getExceptionMessage();
            saveOperationLog(record,syncToThirdResult);
            return false;
        }
        // 设置订单的通知状态为成功
        saveOperationLog(record,syncToThirdResult);
        return true;
    }

    /**
     * 用户备注处理
     * @param record
     */
    private void processUserVicRemark(VicReservationRecord record) {
        VicUserReservationRemark userReservationRemark = vicUserReservationRemarkRepository.findByReservationId(record.getMallid(), record.getId());
        if(userReservationRemark == null)
        {
            if(StringUtils.isEmpty(record.getRemark()))
                return;
            userReservationRemark = new VicUserReservationRemark();
            userReservationRemark = userReservationRemark.CreateEntity();
            userReservationRemark.setCreator(record.getUpdator());
            userReservationRemark.setCreateTime(LocalDateTime.now());
            userReservationRemark.setCreatorId(record.getUpdatorId());
        }
        else {
            userReservationRemark = userReservationRemark.CreateEntity();
        }
        userReservationRemark.setUserId(record.getUserId());
        userReservationRemark.setReservationId(record.getId());
        userReservationRemark.setReservationType(record.getReservationType());
        userReservationRemark.setRemarkContent(record.getRemark());
        userReservationRemark.setRemarkType(2);
        userReservationRemark.setMallid(record.getMallid());
        userReservationRemark.setUpdatorId(record.getUpdatorId());
        userReservationRemark.setUpdator(record.getUpdator());
        userReservationRemark.setUpdateTime(LocalDateTime.now());
        userReservationRemark.setIsDel(false);
        vicUserReservationRemarkRepository.saveEntity(userReservationRemark);
    }

    public List<VicReservationTableResult> getRAvailableTables(VicAvailableTablesQueryRequest request) {
        List<VicReservationTable> availableTables = getAvailableTables(request);
        return availableTables.stream().map(e -> {
            VicReservationTableResult vicReservationTableResult = new VicReservationTableResult();
            vicReservationTableResult.setTableId(e.getTableId());
            vicReservationTableResult.setTableName(e.getTableName());
            vicReservationTableResult.setCapacity(e.getCapacity());
            return vicReservationTableResult;
        }).collect(Collectors.toList());
    }

    /**
     * 同步桌台信息
     *
     * @return
     */
    public BizResult syncThirdTables() {
        List<Long> mallIds = getVicMallIds();
        if (CollectionUtils.isEmpty(mallIds)) {
            return BizResultUtil.fail("暂未配置商场");
        }
        for (Long mallId:mallIds) {
            // 查询第三方所有桌台
            List<VicReservationTable> allEnabledTables = vicReservationTableRepository
                    .findAllTables(mallId);
            ApiResult result = trdHttpClient.Any(new AnyHttpRequest() {{
                setMethod("VicDeskList");
                setMallID(mallId);
                setRequestObjs(Arrays.asList(getThirdApiAuthorization(mallId)));
            }});

            if (result.getCode() != 1) {
                continue;
            }
            AnyInvokeBaseModel mbRes = result.getFormatData(AnyInvokeBaseModel.class);
            if(mbRes.getSuccess()==false)
            {
                continue;
            }
            VicTableListRes tables_res = JsonUtil.string2Obj(mbRes.getResponse(), VicTableListRes.class);
            if (tables_res.getCode() != 0) {
                throw new BizException("查询第三方桌台失败，" + tables_res.getMsg());
            }
            if (CollectionUtils.isEmpty(tables_res.getData()))
                throw new BizException("查询第三方桌台失败，无数据");

            // 更新桌台状态
            vicReservationTableRepository.updateAllTableStatus(mallId,false);
            tables_res.getData().stream().filter(e->e.getPeople()!=null
                    &&e.getPeople()>0).forEach(e -> {
                VicReservationTable table = allEnabledTables.stream().filter(t -> t.getTableId().equals(e.getId().toString()))
                        .findFirst().orElse(null);
                if (table == null) {
                    table = new VicReservationTable();
                    table = table.CreateEntity();
                    table.setMallid(mallId);
                    table.setDel(false);
                    table.setSortOrder(0);
                    table.setCreateTime(LocalDateTime.now());
                } else {
                    table = table.CreateEntity();
                }
                table.setTableId(e.getId().toString());
                table.setTableName(e.getTitle());
                table.setCapacity(e.getPeople());
                table.setEnabled(e.getStatus() == 1);
                table.setTableNum(e.getNumber());
                table.setCateName(e.getCateName());
                table.setUpdateTime(LocalDateTime.now());
                vicReservationTableRepository.saveEntity(table);
            });
        }
        return BizResultUtil.success();
    }

    /**
     * 太古里VIC-查询会员预约结果
     *
     * @param request
     * @return
     */
    public BizResult queryReservationResult(QueryReservationResultRequest request) {
        Object cardNo = redisUtils
                .get("MemberCode:" + request.getMemberCode());
        if(cardNo == null)
        {
            return BizResultUtil.fail("会员码已失效");
        }
        request.setMemberCode(cardNo.toString());
        UserBaseResponse<GetMallCardResponse> card_res = clientUser
                .getMallCard(new GetMallCardRequest(request.getMallID(),request.getMemberCode()));
        if (card_res.getCode() != 1 || card_res.getData() == null) {
            return BizResultUtil.fail(card_res.getMessage());
        }

        VicReservationConfig vicReservationConfig = vicReservationConfigRepository.findByMallId(request.getMallID());
        if (vicReservationConfig == null)
            return BizResultUtil.fail("未配置预约信息");
        // 查询的时间区间
        VicReservationRecord record = vicReservationRecordRepository.existUserCurrentReservation(card_res.getData().getUID(), vicReservationConfig.getComeInBefore());
        if (record!=null) {
            VicNotification vicNotification = new VicNotification();
            vicNotification.setUserId(card_res.getData().getUID());
            vicNotification.setMobile(card_res.getData().getMobile());
            vicNotification.setNotificationType(2);
            vicNotification.setNotificationTime(LocalDateTime.now());
            vicNotification.setReadStatus(0);
            vicNotification.setMallid(request.getMallID());
            vicNotification.setDel(false);
            vicNotification.setCreateTime(LocalDateTime.now());
            vicNotification.setUpdateTime(LocalDateTime.now());
            vicNotification.setIsDel(false);
            vicNotificationRepository.saveEntity(vicNotification);
            if(record.getStatus()==1){
                // 发送通知
                saveOperationLog(record,"预约"+"‘已进场‘");
                // 通知第三方
                VicReservationRecord finalRecord = record;
                asyncService.asyncDo(() -> {
                    try {
                        updateVicOrderStatus(finalRecord, 5, "'已开台'");
                    } catch (Exception e) {
                    }
                });
                // 入场
                int isServed = record.getHasAfternoonTea()?1:0;
                record = record.CreateEntity();
                record.setStatus(2);
                record.setIsServed(isServed);
                record.setUpdateTime(LocalDateTime.now());
                record = vicReservationRecordRepository.saveEntity(record);
                // 有下午茶的需要创建下午茶点单
                submitTeaOrder(record);
            }
        }
        return record != null ? BizResultUtil.success() : BizResultUtil.fail("您当前没有预约");
    }

    /**
     * 停车入场
     *
     * @param request
     * @return
     */
    public BizResult enterNotify(EnterOrExitNotifyRequest request) {
        if (request.getAction() == null || request.getAction() == 2)
            return BizResultUtil.success();
        List<Long> mallIds = getVicMallIds();
        if (CollectionUtils.isEmpty(mallIds)
                || !mallIds.contains(request.getMallId().longValue())) {
            return BizResultUtil.fail("暂未配置商场");
        }
        UserBaseResponse<GetMallCardResponse> card_res = clientUser.getMallCard(new GetMallCardRequest(request.getMallId(), request.getUid()));
        if (card_res.getCode() != 1 || card_res.getData() == null)
            return BizResultUtil.fail(card_res.getMessage());
        // 当天是够有预约记录
        if(vicReservationRecordRepository.existUserReservationRecord(card_res.getData().getUID())){
            VicNotification vicNotification = new VicNotification();
            vicNotification.setUserId(card_res.getData().getUID());
            vicNotification.setMobile(card_res.getData().getMobile());
            vicNotification.setNotificationType(1);
            vicNotification.setNotificationTime(LocalDateTime.now());
            vicNotification.setReadStatus(0);
            vicNotification.setMallid(request.getMallId());
            vicNotification.setDel(false);
            vicNotification.setCreateTime(LocalDateTime.now());
            vicNotification.setUpdateTime(LocalDateTime.now());
            vicNotification.setIsDel(false);
            vicNotificationRepository.saveEntity(vicNotification);
        }
        return BizResultUtil.success();
    }

    private List<Long> getVicMallIds() {
        ArrayList<Long> mallIdList = new ArrayList<>();
        mallIdList.add(11124L);
        mallIdList.add(11125L);
        mallIdList.add(10232L);
        return mallIdList;
        /*CustomBaseResponse<GetMallExtentionConfigDto> vicMallId_cnf = customClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(10000L, "VICMallIds"));
        if (vicMallId_cnf == null || vicMallId_cnf.getCode() != 1 || vicMallId_cnf.getData() == null)
            return new ArrayList<>();
        try {
            return Arrays.stream(vicMallId_cnf.getData().getConfigValue().split(","))
                    .map(e->Long.parseLong(e))
                    .collect(Collectors.toList());
        } catch (NumberFormatException e) {
            return new ArrayList<>();
        }*/
    }

    private String getVicApiBasicAuthConfig(long mallId) {
        CustomBaseResponse<GetMallExtentionConfigDto> vicMallId_cnf = customClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(mallId, "VicApiBasicAuthConfig"));
        if (vicMallId_cnf == null || vicMallId_cnf.getCode() != 1 || vicMallId_cnf.getData() == null)
            return "";
        try {
            return vicMallId_cnf.getData().getConfigValue();
        } catch (NumberFormatException e) {
            return "";
        }
    }


    /**
     * 查询预约信息
     */
    public BizResult<GetVicReservationInfoResponse> getVicReservationInfo(GetVicReservationInfoRequest request) {
        VicReservationQualificationRequest vicReservationQualificationRequest = new VicReservationQualificationRequest();
        vicReservationQualificationRequest.setUserId(request.getUserId());
        vicReservationQualificationRequest.setSearchKey("");
        vicReservationQualificationRequest.setMallID(request.getMallID());
        CheckReservationQualificationResponse checkReservationQualificationRes = checkReservationQualification(vicReservationQualificationRequest);

        // 获取最近的一个预约记录
        VicReservationRecord record = vicReservationRecordRepository.getNearlyReservationRecord(request.getMallID(),request.getUserId(),request.getReservationId(),LocalDate.now());

        GetVicReservationInfoResponse response = new GetVicReservationInfoResponse();
        response.setReservationDesc(checkReservationQualificationRes.getReservationDesc());
        response.setReservationDays(checkReservationQualificationRes.getReservationDays());
        response.setScanCodeDistance(checkReservationQualificationRes.getScanCodeDistance());
        if (record != null) {
            response.setReservationDate(record.getReservationDate());
            // 根据record.getReservationDate() 判断是今天、明天、后天
            response.setReservationDatePre(getLocalDateDesc(record.getReservationDate()));
            response.setReservationSession(record.getReservationSession());
            response.setPersonCount(record.getPersonCount());
            response.setHasAfternoonTea(record.getHasAfternoonTea());

            if (record.getAfternoonTeaPackage() != null) {
                GetVicReservationInfoResponse.AfternoonTeaPackageInfoDto packageInfo =
                        new GetVicReservationInfoResponse.AfternoonTeaPackageInfoDto();
                packageInfo.setPackageId(record.getAfternoonTeaPackage().getPackageId());
                packageInfo.setPackageName(record.getAfternoonTeaPackage().getPackageName());
                packageInfo.setPackageDescription(record.getAfternoonTeaPackage().getPackageDescription());
                packageInfo.setPackageImage(record.getAfternoonTeaPackage().getPackageImage());
                response.setAfternoonTeaPackage(packageInfo);
            }
            return BizResultUtil.success(response);
        }
        return BizResultUtil.success(response);
    }

    private static String getLocalDateDesc(LocalDate reservationDate) {
        LocalDate today = LocalDate.now();
        LocalDate tomorrow = today.plusDays(1);
        if (reservationDate.equals(today)) {
            return "今天";
        } else if (reservationDate.equals(tomorrow)) {
            return "明天";
        }
        else if (reservationDate.equals(today.plusDays(2))) {
            return "后天";
        }
        return reservationDate.getDayOfWeek()
                .getDisplayName(TextStyle.FULL, Locale.CHINESE);
    }

    private static List<AvailableSessionModel> getReservationSessions(LocalTime dailyReservationStartTime,
                                                                      LocalTime dailyReservationEndTime,
                                                                      int reservationInterval,
                                                                      LocalDate reservationDate) {
        List<AvailableSessionModel> sessions = new ArrayList<>();
        while (dailyReservationStartTime.compareTo(dailyReservationEndTime) <= 0) {
            AvailableSessionModel availableSessionModel = new AvailableSessionModel();
            availableSessionModel.setSessionTime(dailyReservationStartTime.format(DateTimeFormatter.ofPattern("HH:mm")));
            availableSessionModel.setAvailable(true);
            sessions.add(availableSessionModel);
            dailyReservationStartTime = dailyReservationStartTime
                    .plusMinutes(reservationInterval);
            if(reservationDate.compareTo(reservationDate.atTime(dailyReservationStartTime).toLocalDate())<0 || sessions.size()>50){
                break;
            }
        }
        return sessions;
    }

    /**
     * 查询预约场次
     */
    public BizResult<List<AvailableSessionModel>> getAvailableSessions(CheckAvailableReservationRequest request) {
        // 获取预约配置
        VicReservationConfig config = getReservationConfig(request.getMallID());
        // 判断request.getReservationDate()是否是禁止预约的日期
        if (isBlockReservationDate(request.getMallID(), request.getReservationDate())) {
            return BizResultUtil.success(new ArrayList<>());
        }
        
        List<AvailableSessionModel> availableSessionModels = getReservationSessions(config.getDailyReservationStartTime(),
                config.getDailyReservationEndTime(),
                config.getReservationInterval(),
                request.getReservationDate());
        if(request.getAllSessions()!=null && request.getAllSessions()){
            return BizResultUtil.success(availableSessionModels);
        }
        // 指定人数的台桌
        List<VicReservationTable> allEnabledTables = vicReservationTableRepository
                .findAllEnabledTables(request.getMallID(), request.getPersonCount());
        // 没有可预约的台桌，则全部不可预约
        if (allEnabledTables.isEmpty()) {
            availableSessionModels.forEach(e -> e.setAvailable(false));
            return BizResultUtil.success(new ArrayList<>());
        }
        // 获取可预约的时段
        if (request.getReservationDate().equals(LocalDate.now())) {
            // 临时入场，查询第三方系统
            VicAvailableTablesQueryRequest vicAvailableTablesThirdRequest = new VicAvailableTablesQueryRequest();
            vicAvailableTablesThirdRequest.setReservationDate(request.getReservationDate());
            vicAvailableTablesThirdRequest.setPersonCount(request.getPersonCount());
            vicAvailableTablesThirdRequest.setMallID(request.getMallID());

            List<String> availableThirdTableIds = getAvailableTableIdsFromThirdParty(vicAvailableTablesThirdRequest);
            for (AvailableSessionModel reservationSessionModel : availableSessionModels) {
                reservationSessionModel.setAvailable(!CollectionUtils.isEmpty(availableThirdTableIds));
                if(request.getReservationDate().compareTo(LocalDate.now()) == 0 && LocalTime.parse(reservationSessionModel.getSessionTime(), DateTimeFormatter.ofPattern("HH:mm"))
                        .compareTo(LocalTime.now()) < 0){
                    reservationSessionModel.setAvailable(false);
                }
            }
            return BizResultUtil.success(availableSessionModels.stream()
                    .filter(e->e.getAvailable()==true).collect(Collectors.toList()));
        }

        List<String> tableIds = allEnabledTables.stream().map(e -> e.getTableId()).collect(Collectors.toList());
        List<VicReservationRecord> recordList = vicReservationRecordRepository.findByReservationDate(request.getMallID(), request.getReservationDate(), tableIds);
        for (AvailableSessionModel reservationSessionModel : availableSessionModels) {
            long count = recordList.stream().filter(e -> e.getReservationSession()
                    .format(DateTimeFormatter.ofPattern("HH:mm"))
                    .equals(reservationSessionModel.getSessionTime())).count();
            reservationSessionModel.setAvailable(count < tableIds.size());

            if(request.getReservationDate().compareTo(LocalDate.now()) == 0 && LocalTime.parse(reservationSessionModel.getSessionTime(), DateTimeFormatter.ofPattern("HH:mm"))
                    .compareTo(LocalTime.now()) < 0){
                reservationSessionModel.setAvailable(false);
            }
        }
        return BizResultUtil.success(availableSessionModels.stream()
                .filter(e->e.getAvailable()==true).collect(Collectors.toList()));
    }

    public BizResult<List<GetVicReservationInfoResponse.AfternoonTeaPackageInfoDto>> getAfternoonTea(GetAfternoonTeaRequest request) {
        // 获取预约配置
        VicReservationConfig config = getReservationConfig(request.getMallID());
        // 获取下午茶套餐
        if(!CollectionUtils.isEmpty(config.getAfternoonTeaPackages()))
        {
            List<VicReservationConfig.VicAfternoonTeaPackage> teas = config.getAfternoonTeaPackages().stream().filter(e -> e.getStatus() == 1).collect(Collectors.toList());
            config.setAfternoonTeaPackages(teas);
        }
        List<GetVicReservationInfoResponse.AfternoonTeaPackageInfoDto> vos
                = ModelConverterUtil.toVos(config.getAfternoonTeaPackages(), GetVicReservationInfoResponse.AfternoonTeaPackageInfoDto.class);
        return BizResultUtil.success(vos);
    }

    /**
     * 查询用户免费预约次数
     */
    public BizResult<GetUserFreeReservationCountResponse> getUserFreeReservationCount(GetUserFreeReservationCountRequest request) {
        GetUserFreeReservationCountResponse response = new GetUserFreeReservationCountResponse();
        // 查询配置
        VicReservationConfig config = getReservationConfig(request.getMallID());

        VicReservationQualificationRequest vicReservationQualificationRequest = new VicReservationQualificationRequest();
        vicReservationQualificationRequest.setUserId(request.getUserId());
        vicReservationQualificationRequest.setSearchKey("");
        vicReservationQualificationRequest.setMallID(request.getMallID());

        GetMallCardResponse userMallCard = getUserMallCard(vicReservationQualificationRequest);
        VicReservationConfig.SupportCardLevel supportCardLevel = getSupportCardLevel(userMallCard.getCardTypeID().intValue(), config);


        String stat_month = LocalDateTimeUtil.format(LocalDate.now(), DatePattern.SIMPLE_MONTH_FORMATTER);
        String statsId = BusinessStatsKeyHelper.getTaiKooVicReservationKey(
                request.getMallID(), request.getReservationCategory(), request.getUserId(),stat_month);
        PurchaseStatistics revStatistics = purchaseStatisticsRepository.getStatisticsById(statsId);
        int cnfCount = request.getReservationCategory() == 1 ?
                supportCardLevel.getAdvanceReservationFreeCount()
                : supportCardLevel.getTempEntryFreeCount();
        int changeCount = 0;
        int usedCount = 0;
        response.setFreeReservationCount(request.getReservationCategory() == 1 ?
                supportCardLevel.getAdvanceReservationFreeCount()
                : supportCardLevel.getTempEntryFreeCount());
        if (revStatistics != null) {
            usedCount = (int)revStatistics.getCount();
        }
        VicUserFreeReservationQuota userFreeReservationQuota = vicUserFreeReservationQuotaRepository.findByUserIdAndYearMonth(request.getMallID(), request.getUserId(), stat_month);
        if(userFreeReservationQuota!=null) {
            changeCount = request.getReservationCategory() == 1 ?
                    userFreeReservationQuota.getAdvanceReservationFreeCount() : userFreeReservationQuota.getTemporaryReservationFreeCount();
        }
        response.setFreeReservationCount(Math.max(0, cnfCount+changeCount-usedCount));


        if (request.getReservationCategory() == 2 && response.getFreeReservationCount() == 0){
            return BizResultUtil.fail(supportCardLevel.getExceedPromptText());
        }

        String teaStatsId = BusinessStatsKeyHelper.getTaiKooVicReservationTeaKey(
                request.getMallID(), request.getUserId(),stat_month);
        PurchaseStatistics teaStatistics = purchaseStatisticsRepository.getStatisticsById(teaStatsId);

        int cnfTeaCount = config.getAfternoonTeaFreeCount();
        int changeTeaCount = 0;
        int usedTeaCount = 0;
        if (teaStatistics != null) {
            usedTeaCount = (int)teaStatistics.getCount();
        }
        if(userFreeReservationQuota!=null) {
            changeTeaCount = userFreeReservationQuota.getFreeAfternoonTeaCount();
        }
        response.setFreeAfternoonTeaCount(Math.max(0, cnfTeaCount+changeTeaCount-usedTeaCount));
        if (response.getFreeReservationCount() == 0) {
            // 预约和下午茶都收费
            response.setExceedReservationPoints(supportCardLevel.getExceedPointsPerTime());
        }
        if (response.getFreeAfternoonTeaCount() > 0 && !StringUtils.isEmpty(request.getPackageId())) {
            config.getAfternoonTeaPackages().stream().filter(e -> e.getPackageId().equals(request.getPackageId()))
                    .findFirst().ifPresent(e -> response.setExceedReservationPoints(0));
        }
        else if (response.getFreeAfternoonTeaCount() == 0 && !StringUtils.isEmpty(request.getPackageId())) {
            config.getAfternoonTeaPackages().stream().filter(e -> e.getPackageId().equals(request.getPackageId()))
                    .findFirst().ifPresent(e -> response.setExceedReservationPoints(e.getExceedDeductPoints()));
        }
        if (Optional.ofNullable(response.getExceedReservationPoints()).orElse(0) > 0) {
            UserBaseResponse<GetMallCardResponse> mallCardRes = clientUser.getMallCard(
                    new GetMallCardRequest(request.getMallID(), request.getUserId(), "", "", true));
            if (mallCardRes.getCode() != 1 || mallCardRes.getData() == null) {
                throw new BizException("获取用户会员卡失败，" + mallCardRes.getMessage());
            }
            response.setCurrentAvailablePoints(mallCardRes.getData().getBonus());
        }
        return BizResultUtil.success(response);
    }


    /**
     * 预约详情
     */
    public BizResult<GetReservationDetailModel> getReservationDetail(GetReservationDetailRequest request) {
        // 查询预约记录
        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getReservationId())
                .and("userId").is(request.getUserId());
        VicReservationRecord record = vicReservationRecordRepository.queryOne(criteria);
        if (record == null) {
            return BizResultUtil.fail("预约记录不存在");
        }

        VicReservationConfig reservationConfig = vicReservationConfigRepository.findByMallId(request.getMallID());

        GetReservationDetailModel response = new GetReservationDetailModel();
        response.setReservationId(record.getId());
        response.setReservationNo(record.getReservationNo());
        response.setStatus(record.getStatus());
        response.setReservationDate(record.getReservationDate());
        response.setReservationDatePre(getLocalDateDesc(record.getReservationDate()));
        response.setReservationSession(record.getReservationSession());
        response.setPersonCount(record.getPersonCount());
        response.setHasAfternoonTea(record.getHasAfternoonTea());
        response.setReservationTime(record.getReservationTime());

        response.setEntryTime(record.getEntryTime());
        response.setLeaveTime(record.getLeaveTime());
        response.setUpdateTime(record.getUpdateTime());
        response.setConsumedPoints(Optional.ofNullable(record.getRealDecBonus()).orElse(0));
        if(reservationConfig!=null)
        {
            response.setReservationDesc(reservationConfig.getReservationDesc());
            record.setTeaReturnTime(reservationConfig.getTeaCancellationDeadlineTime()
                    .atDate(record.getReservationDate().plusDays(-1)));
            response.setCancelReturnTime(record.getTeaReturnTime());
            response.setTeaReturnTime(record.getTeaReturnTime());
        }

        if (record.getAfternoonTeaPackage() != null) {
            GetReservationDetailModel.AfternoonTeaPackageInfo packageInfo =
                    new GetReservationDetailModel.AfternoonTeaPackageInfo();
            packageInfo.setPackageId(record.getAfternoonTeaPackage().getPackageId());
            packageInfo.setPackageName(record.getAfternoonTeaPackage().getPackageName());
            packageInfo.setPackageDescription(record.getAfternoonTeaPackage().getPackageDescription());
            packageInfo.setPackageImage(record.getAfternoonTeaPackage().getPackageImage());
            response.setAfternoonTeaPackage(packageInfo);
        }

        return BizResultUtil.success(response);

    }

    /**
     * 用户预约记录
     * @param request
     * @return
     */
    public BizResult<List<GetReservationDetailModel>> getReservationRecord(GetReservationRecordRequest request) {
        VicReservationConfig reservationConfig = vicReservationConfigRepository.findByMallId(request.getMallID());

        Criteria criteria = Criteria.where("userId")
                .is(LoginUtil.getUserId())
                .and(DBConsts.MAll_ID).is(request.getMallID());
        if(request.getStatus()!=null)
        {
            criteria = criteria.and("status").is(request.getStatus());
        }
        else
            criteria = criteria.and("status").ne(6);
        ISortFunction sortFunction = x ->
                x.with(Sort.by(Sort.Direction.ASC, "status"))
                .with(Sort.by(Sort.Direction.ASC, "reservationDateTime"));
        Pager<GetReservationDetailModel> reservationTime = vicReservationRecordRepository.getPage(request.getPageIndex(), request.getPageSize(),
                criteria, GetReservationDetailModel.class, sortFunction, (vicReservationRecord, getReservationDetailModel) -> {
                    getReservationDetailModel.setReservationId(vicReservationRecord.getId());
                    getReservationDetailModel.setReservationDatePre(getLocalDateDesc(vicReservationRecord.getReservationDate()));
                    getReservationDetailModel.setCancelReturnTime(vicReservationRecord.getTeaReturnTime());
                    getReservationDetailModel.setUpdateTime(vicReservationRecord.getUpdateTime());
                    if(reservationConfig!=null)
                    {
                        vicReservationRecord.setTeaReturnTime(reservationConfig.getTeaCancellationDeadlineTime()
                                .atDate(vicReservationRecord.getReservationDate().plusDays(-1)));
                        getReservationDetailModel.setCancelReturnTime(vicReservationRecord.getTeaReturnTime());
                        getReservationDetailModel.setTeaReturnTime(vicReservationRecord.getTeaReturnTime());
                    }
        });
        return BizResultUtil.success(reservationTime.getData());
    }

    public BizResult expiredOrder() {
        List<Long> mallIds = getVicMallIds();
        if (CollectionUtils.isEmpty(mallIds)) {
            return BizResultUtil.fail("暂未配置商场");
        }
        for (Long mallId: mallIds) {
            Criteria criteria = Criteria.where("status").in(1,2)
                    .and(DBConsts.MAll_ID).is(mallId)
                    .and("expireTime").gt(LocalDateTime.now().plusDays(-2))
                    .lt(LocalDateTime.now());
            List<VicReservationRecord> recordList = vicReservationRecordRepository.query(criteria);
            for (VicReservationRecord record : recordList){
                // 释放桌台,调用第三方接口
                try {
                    if(!CollectionUtils.isEmpty(record.getOrderDishes()))
                    {
                        List<VicReservationRecord.VicOrderDish> checkedDishes = record.getOrderDishes().stream()
                                .filter(dish -> !dish.getIsCheck())
                                .collect(Collectors.toList());
                        if(!CollectionUtils.isEmpty(checkedDishes))
                            continue;
                    }
                    
                    updateVicOrderStatus(record, record.getStatus() == 1 ? 4 : 3,(record.getStatus() == 1?"‘已过期‘":"’已完成‘"));
                } catch (Exception e) {
                }
                vicReservationRecordRepository.updateRecordStatus(record.getId(), record.getStatus() == 1 ? 5: 3);
                saveOperationLog(record,"预约单"+(record.getStatus() == 1?"‘已过期‘":"’已完成‘"));
            }
        }
        return BizResultUtil.success();
    }

    public BizResult<Boolean> markLeave(VicMarkLeaveRequest request) {
        VicReservationRecord record = vicReservationRecordRepository.findById(request.getMallID(),request.getReservationId());
        if (record == null) {
            throw new BizException("预约记录不存在");
        }
        CheckoutRequest checkoutRequest = new CheckoutRequest();
        checkoutRequest.setReservationNo(record.getReservationNo());
        checkoutRequest.setTableId(record.getTableId());
        checkoutRequest.setOperatorId(request.getOperatorId());
        checkoutRequest.setOperatorName(request.getOperatorName());
        checkoutRequest.setOrderBonus(0);
        checkoutRequest.setOrderRemark("客服台标记‘已离场’");
        checkoutRequest.setMallID(request.getMallID());
        return BizResultUtil.success(checkout(checkoutRequest));
    }


    public BizResult<Boolean> commonClose(VicMarkLeaveRequest request) {
        VicReservationRecord record = vicReservationRecordRepository.findById(request.getMallID(),request.getReservationId());
        if (record == null) {
            throw new BizException("预约记录不存在");
        }
        record.setUpdator(request.getOperatorName());
        record.setUpdatorId(request.getOperatorId());
        // 释放桌台,调用第三方接口
        updateVicOrderStatus(record, 3,"’已完成‘");

        // 记录操作日志
        saveOperationLog(record,"预约单’已完成‘");
        record = record.CreateEntity();
        record.setUpdator(request.getOperatorName());
        record.setUpdatorId(request.getOperatorId());
        record.setStatus(3);
        record.setLeaveTime(LocalDateTime.now());
        vicReservationRecordRepository.saveEntity(record);

        return BizResultUtil.success();
    }

    /**
     * 查询预约配置
     * @param request
     * @return
     */
    public BizResult<GetVicReservationConfigResponse> getVicReservationConfig(BaseMallIDRequest request) {
        VicReservationConfig config = vicReservationConfigRepository.findByMallId(request.getMallID());
        if(config  == null)
        {
            return BizResultUtil.fail("预约配置不存在");
        }
        GetVicReservationConfigResponse vicReservationConfigRes = new GetVicReservationConfigResponse();
        vicReservationConfigRes.setTableImage(config.getTableImage());
        vicReservationConfigRes.setReservationDesc(config.getReservationDesc());
        vicReservationConfigRes.setScanCodeDistance(config.getScanCodeDistance());
        if(config.getVicLocation()!=null){
            PostionLotDto postionLotDto = new PostionLotDto();
            postionLotDto.setLongitude(config.getVicLocation().getLongitude());
            postionLotDto.setLatitude(config.getVicLocation().getLatitude());
            vicReservationConfigRes.setVicLocation(postionLotDto);
        }
        vicReservationConfigRes.setVicName(config.getVicName());
        vicReservationConfigRes.setVicAddress(config.getVicAddress());
        vicReservationConfigRes.setHomePageImg(config.getHomePageImg());
        vicReservationConfigRes.setCodeRefreshSecs(config.getCodeRefreshSecs());
        vicReservationConfigRes.setComeInBefore(config.getComeInBefore());
        vicReservationConfigRes.setPersonLimitCount(config.getPersonLimitCount()==0 ? 4:config.getPersonLimitCount());
        
        // 可预约日期计算
        List<String> availableDates = getAvailableReservationDates(request.getMallID(), config.getReservationDays());
        vicReservationConfigRes.setAvailableDates(availableDates);

        return BizResultUtil.success(vicReservationConfigRes);
    }

    public GetMemberCodeResponse GetMemberCode(BaseUserIdRequest request) {
        VicReservationConfig config = vicReservationConfigRepository.findByMallId(request.getMallID());
        if(config  == null)
        {
            throw new BizException("预约配置不存在");
        }
        var mallCardRes = clientUser.getMallCard(new GetMallCardRequest() {{
            setMallID(request.getMallID());
            setUserID(request.getUserId());
        }});
        if (mallCardRes.getCode() != 1) {
            throw new BizException(mallCardRes.getMessage());
        }
        GetMemberCodeResponse getMemberCodeResponse = new GetMemberCodeResponse();
        try {
            // 组合会员卡号和时间戳作为种子
            String dynamicKey = new Random().nextInt(10) +""+ mallCardRes.getData().getUID()+ "" + System.currentTimeMillis();
            String dynamicCode = DESUtil.encryptByDes(dynamicKey, DESUtil.defaultDesKey);
            getMemberCodeResponse.setQrCode(dynamicCode);
        } catch (Exception e) {
            getMemberCodeResponse.setQrCode(mallCardRes.getData().getCardNo());
        }
        getMemberCodeResponse.setSystemTime(LocalDateTime.now());
        getMemberCodeResponse.setQrcodeExpireTime(LocalDateTimeUtil.formatNormal(LocalDateTime.now().plusSeconds(30)));
        getMemberCodeResponse.setStatus(1);
        getMemberCodeResponse.setValidSecs(Optional.ofNullable(config.getCodeRefreshSecs()).orElse(30));
        // 缓存code
        redisUtils.set("MemberCode:" + getMemberCodeResponse.getQrCode(),
                mallCardRes.getData().getCardNo(), getMemberCodeResponse.getValidSecs().longValue());
        return getMemberCodeResponse;
    }

    public void reSyncThird() {
        Criteria criteria = Criteria.where("syncStatus").is(false)
                .and(DBConsts.UPDATE_TIME).gt(LocalDateTime.now().plusDays(-2))
                .lt(LocalDateTime.now());
        List<VicReservationRecord> recordList = vicReservationRecordRepository.query(criteria);
        for (VicReservationRecord record : recordList){
            // 释放桌台,调用第三方接口
            try {
                if(record.getStatus()==1||record.getStatus()==2||record.getStatus()==6)
                    continue;
                int dueStatus = 3;
                String dueRemark = "'已完成'";
                if(record.getStatus()==4 ){
                     dueStatus = 2;
                     dueRemark = "'已取消'";
                }
                else if(record.getStatus()==5){
                    dueStatus = 4;
                    dueRemark = "'已过期'";
                }
                updateVicOrderStatus(record, dueStatus,dueRemark);
            } catch (Exception e) {
            }
        }
    }

    /**
     * 查询预约单信息
     * @param request
     * @return
     */
    public BizResult<List<ReservationOrderModel>> reservationOrderList(QueryReservationOrderListRequest request) {
        if(request.getStartTime()==null || request.getEndTime() == null)
            return BizResultUtil.fail("未传入查询日期");
        if(LocalDateTimeUtil.between(request.getStartTime(),request.getEndTime(), ChronoUnit.DAYS)>30)
        {
            return BizResultUtil.fail("仅支持查询时间范围是15天的预约单");
        }
        Criteria criteria = Criteria.where("status").ne(6)
                .and("reservationTime").gt(request.getStartTime()).lte(request.getEndTime());
        List<VicReservationRecord> recordList = vicReservationRecordRepository.query(criteria);
        List<ReservationOrderModel> retModelList = recordList.stream().map(e -> {
            ReservationOrderModel reservationOrderModel = new ReservationOrderModel();
            reservationOrderModel.setReservationNo(e.getReservationNo());
            if (e.getStatus() == 1 || e.getStatus() == 2)
                reservationOrderModel.setStatus(1);
            else if (e.getStatus() == 3)
                reservationOrderModel.setStatus(3);
            else if (e.getStatus() == 4)
                reservationOrderModel.setStatus(2);
            else if (e.getStatus() == 5)
                reservationOrderModel.setStatus(4);
            reservationOrderModel.setReservationDate(e.getReservationDate());
            reservationOrderModel.setReservationSession(e.getReservationSession());
            reservationOrderModel.setPersonCount(e.getPersonCount());
            reservationOrderModel.setHasAfternoonTea(e.getHasAfternoonTea());
            reservationOrderModel.setAfternoonTeaPackage(ModelConverterUtil.toVo(e.getAfternoonTeaPackage(), GetReservationDetailModel.AfternoonTeaPackageInfo.class));
            reservationOrderModel.setReservationTime(e.getReservationTime());
            reservationOrderModel.setEntryTime(e.getEntryTime());
            reservationOrderModel.setLeaveTime(e.getLeaveTime());
            reservationOrderModel.setConsumedPoints(e.getRealDecBonus());
            return reservationOrderModel;
        }).collect(Collectors.toList());
        return BizResultUtil.success(retModelList);
    }

    /**
     * 查询今日的预约单
     * @return
     */
    public BizResult<ReservationOrderCountModel> reservationToDayOrderList(BaseMallIDRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and("status").ne(6)
                .and("reservationOrderType").is(0)
                .and("reservationDate").is(LocalDate.now());
        List<VicReservationRecord> recordList = vicReservationRecordRepository.query(criteria);
        ReservationOrderCountModel model = new ReservationOrderCountModel();
        model.setTotalOrderCount(recordList.size());
        
        // 初始化计数器
        int notArrivedCount = 0;
        int arrivedCount = 0;
        int cancelledCount = 0;
        int expiredCount = 0;
        
        // 根据状态统计数量
        for (VicReservationRecord record : recordList) {
            switch (record.getStatus()) {
                case 1: // 待使用 - 未到店
                    notArrivedCount++;
                    break;
                case 2: // 使用中 - 已到店
                case 3: // 已使用 - 已到店
                    arrivedCount++;
                    break;
                case 4: // 已取消
                    cancelledCount++;
                    break;
                case 5: // 已过期
                    expiredCount++;
                    break;
                default:
                    // 其他状态不统计
                    break;
            }
        }
        
        // 设置统计结果
        model.setNotArrivedCount(notArrivedCount);
        model.setArrivedCount(arrivedCount);
        model.setCancelledCount(cancelledCount);
        model.setExpiredCount(expiredCount);

        return BizResultUtil.success(model);
    }

    /**
     * 判断指定日期是否是禁止预约的日期
     *
     * @param mallId 商场ID
     * @param reservationDate 预约日期
     * @return 是否是禁止预约的日期
     */
    private boolean isBlockReservationDate(Long mallId, LocalDate reservationDate) {
        return vicReservationBlockDateRepository.isBlockDate(mallId, reservationDate);
    }

    /**
     * 获取可预约日期列表
     * @param mallId 商场ID
     * @param reservationDays 可预约天数
     * @return 可预约日期列表
     */
    public List<String> getAvailableReservationDates(Long mallId, Integer reservationDays) {
        if (mallId == null || reservationDays == null || reservationDays <= 0) {
            return List.of();
        }

        LocalDate today = LocalDate.now();
        LocalDate endDate = today.plusDays(reservationDays - 1); // 包含当前日期，所以减1

        // 获取禁用日期列表
        List<String> blockDates = vicReservationBlockDateRepository.findBlockDatesInRange(mallId, today, endDate);

        // 生成所有可能的日期
        List<String> allDates = new ArrayList<>();
        LocalDate current = today;
        while (!current.isAfter(endDate)) {
            allDates.add(current.format(DateTimeFormatter.ofPattern("yyyy-MM-dd")));
            current = current.plusDays(1);
            if(allDates.size()>50)
                break;
        }

        // 过滤掉禁用日期
        return allDates.stream()
                .filter(date -> !blockDates.contains(date))
                .sorted()
                .collect(Collectors.toList());
    }


    /**
     * 桌位占用情况
     * @param request 查询请求
     * @return 列表
     */
    public List<VicTableOccupyRes.TableOccupyResult> getDeskOccupancy(BaseMallIDRequest request) {

        ApiResult result = trdHttpClient.Any(new AnyHttpRequest() {{
            setMethod("VicDeskOccupy");
            setMallID(request.getMallID());
            setRequestObjs(Arrays.asList(getThirdApiAuthorization(request.getMallID())));
        }});
        AnyInvokeBaseModel mbRes = result.getFormatData(AnyInvokeBaseModel.class);
        if (result.getCode() != 1 ||  mbRes == null || !mbRes.getSuccess()) {
            if(mbRes == null)
            {
                mbRes = new AnyInvokeBaseModel();
                mbRes.setExceptionMessage(result.getMessage());
            }
            throw new BizException(mbRes.getExceptionMessage());
        }
        VicTableOccupyRes vicTableOccupyRes = JsonUtil.string2Obj(mbRes.getResponse(), VicTableOccupyRes.class);
        if (CollectionUtils.isEmpty(vicTableOccupyRes.getData())) {
            throw new BizException("查询第三方桌台占用情况失败，无数据");
        }
        // 此处增加当日预约单的过滤
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and("status").in(1,2)
                .and("reservationDate").is(LocalDate.now());
        List<VicReservationRecord> recordList = vicReservationRecordRepository.query(criteria);
        if(!CollectionUtils.isEmpty(recordList))
        {

        }
        return vicTableOccupyRes.getData();
    }

    /**
     * 获取桌位基本信息
     * @param request 桌面id
     * @return 桌位基本信息列表
     */
    public BizResult<VicReservationRecordResponse> getDeskBasicInfo(GetDeskBasicInfoRequest request) {
        VicReservationRecord record = vicReservationRecordRepository.getDeskBasicInfo(request.getMallID(), request.getDeskId());
        if (record != null ){
            if(record.getOrderDishes() != null){
                for (VicReservationRecord.VicOrderDish vicOrderDish : record.getOrderDishes()){
                    // 出餐状态,调用第三方接口
                    try {
                        String orderServingStatus = getOrderServingStatus(request.getMallID(), vicOrderDish.getOrderId());
                        if (!vicOrderDish.getOrderStatus().equals(orderServingStatus)){
                            vicOrderDish.setOrderStatus(orderServingStatus);
                            vicOrderDish.setOrderTime(LocalDateTime.now());
                        }
                        // 下午茶的特殊处理
                        if(vicOrderDish.getOrderId().equals(record.getReservationNo()+"DC") && Optional.ofNullable(record.getIsServed()).orElse(0) == 0
                                && (orderServingStatus.equals("已出餐")||orderServingStatus.equals("已完成"))){
                            // 更新出餐状态
                            Map<String, Object> updateFields = new HashMap<String, Object>();
                            updateFields.put("isServed",1);
                            vicReservationRecordRepository.updateFieldsById(record.getId(),updateFields);
                        }

                    } catch (Exception e) {
                    }
                }
                List<VicReservationRecord.VicOrderDish> orderDishes = record.getOrderDishes();
                // 保存整个record对象到数据库，而不是单独更新字段
                record = record.CreateEntity();
                record.setOrderDishes(orderDishes);
                record.setUpdateTime(LocalDateTime.now());
                vicReservationRecordRepository.saveEntity(record);
            }
           VicReservationRecord record1 = vicReservationRecordRepository.getDeskBasicInfo(request.getMallID(), request.getDeskId());
            if(!CollectionUtils.isEmpty(record1.getOrderDishes()))
            {
                List<VicReservationRecord.VicOrderDish> orderDishes = record1.getOrderDishes().stream().filter(e -> !e.getOrderId().equals(record1.getReservationNo() + "DC"))
                        .collect(Collectors.toList());
                record1.setOrderDishes(orderDishes);
            }
            return BizResultUtil.success(ModelConverterUtil.toVo(record1, VicReservationRecordResponse.class));
        }else {
            record = new VicReservationRecord();
            BaseMallIDRequest baseMallIDRequest = new BaseMallIDRequest();
            baseMallIDRequest.setMallID(request.getMallID());
            List<VicTableOccupyRes.TableOccupyResult> deskOccupancy = getDeskOccupancy(baseMallIDRequest);
            VicTableOccupyRes.TableOccupyResult result = deskOccupancy.stream()
                .filter(table -> table.getId().toString().equals(request.getDeskId()))
                .findFirst()
                .orElseThrow(() -> new BizException("未找到指定的桌位信息"));
            record.setTableId(result.getId().toString());
            record.setTableName(result.getTitle());
            return BizResultUtil.success(ModelConverterUtil.toVo(record, VicReservationRecordResponse.class));
        }
    }


    /**
     * 扫描预约信息
     * @param request 会员码
     * @return 桌位基本信息列表
     */
    public BizResult<VicReservationRecordResponse> getReservationInfoByScan(QueryReservationResultRequest request) {
        VicReservationRecordResponse response = new VicReservationRecordResponse();
        
        // 1. 先判断核销码
        GetCouponByVCodeParam getCouponByVCodeParam = new GetCouponByVCodeParam();
        getCouponByVCodeParam.MallID = request.getMallID();
        getCouponByVCodeParam.VCode = request.getMemberCode();
        McBaseResponse<CouponByIDOrVCodeModel> coupon_res = clientCoupon.GetCouponByVCode(getCouponByVCodeParam);
        if (coupon_res.getCode() == 1 && coupon_res.getData()!=null){
            if(coupon_res.getData().UseState != 3){
                throw new BizException(0, "券已被使用或作废");
            }
            //判断CouponRuleNo是否在动态配置里，不是直接抛异常：不在核销范围内，是就继续往下走
            var extConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(request.getMallID(), "Taikoo_Vic_Coupon"));
            if (extConfig.getCode() == 1 && extConfig.getData() != null && !StringUtils.isEmpty(extConfig.getData().getConfigValue())) {
                if (extConfig.getData().getConfigValue().contains(coupon_res.getData().CouponRuleNo)) {
                        try {
                            // 查券
                            QuerySingleCouponParam querySingleCouponParam = new QuerySingleCouponParam();
                            querySingleCouponParam.setCardVoucherInfoID(0L);
                            querySingleCouponParam.setVCode(request.getMemberCode());
                            querySingleCouponParam.setMallID(request.getMallID());
                            querySingleCouponParam.setShopID(0L);
                            McBaseResponse<QuerySingleCouponModel> userCoupon_res = clientCoupon.querySingleCouponBasicMessage(querySingleCouponParam);
                            if (userCoupon_res.getCode() != 1)
                                throw new BizException(userCoupon_res.getCode(), userCoupon_res.getMessage());

                            var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), "", userCoupon_res.getData().UserID));
                            if (userData.getCode() != 1) {
                                throw new BizException(userData.getCode(), userData.getMessage());
                            }
                            VicReservationConfig vicReservationConfig = vicReservationConfigRepository.findByMallId(request.getMallID());
                            if (vicReservationConfig == null)
                                return BizResultUtil.fail("未配置预约信息");
                            // 查询的时间区间
                            VicReservationRecord record = vicReservationRecordRepository.existUserCurrentReservation(userCoupon_res.getData().UserID, vicReservationConfig.getComeInBefore());
                            if (record!=null) {
                                createNotification(userCoupon_res.getData().UserID, userCoupon_res.getData().Mobile, request.getMallID());
                                record = processReservationEntry(record);
                                return BizResultUtil.success( ModelConverterUtil.toVo(record, VicReservationRecordResponse.class));
                            }
                            response.setvCode(request.getMemberCode());
                            response.setStatus(7);
                            response.setUserId(userData.getData().getID());
                            response.setMobile(userData.getData().getMobile());
                            response.setUserName(StringUtils.isEmpty(userData.getData().getUserName())
                                    ?userData.getData().getNickName():userData.getData().getUserName());
                            return BizResultUtil.success(response);
                        } catch (Exception ex) {
                            throw new BizException(0, ex.getMessage());
                        }
                }
            }
        }
        
        // 2. 再判断会员码
        UserBaseResponse<GetMallCardResponse> card_res = clientUser
                .getMallCard(new GetMallCardRequest(request.getMallID(),request.getMemberCode()));
        if(card_res.getCode() != 1 || card_res.getData() == null){
            // 3. 最后判断预约码
            Object cardNo = redisUtils
                    .get("MemberCode:" + request.getMemberCode());
            if(cardNo == null)
            {
                return BizResultUtil.fail("无效的二维码");
            }
            request.setMemberCode(cardNo.toString());
            card_res = clientUser
                    .getMallCard(new GetMallCardRequest(request.getMallID(),request.getMemberCode()));
        }
        if (card_res.getCode() == 1 && card_res.getData() != null) {
            VicReservationConfig vicReservationConfig = vicReservationConfigRepository.findByMallId(request.getMallID());
            if (vicReservationConfig == null)
                return BizResultUtil.fail("未配置预约信息");
            // 查询的时间区间
            VicReservationRecord record = vicReservationRecordRepository.existUserCurrentReservationToDay(card_res.getData().getUID());
            if (record!=null) {
                if(record.getReservationSession().compareTo(LocalTime.now().plusMinutes(vicReservationConfig.getComeInBefore()))<=0) {
                    createNotification(card_res.getData().getUID(), card_res.getData().getMobile(), request.getMallID());
                    record = processReservationEntry(record);
                    return BizResultUtil.success(ModelConverterUtil.toVo(record, VicReservationRecordResponse.class));
                }
                return BizResultUtil.fail("您的预约单最早可入场时间"+record.getReservationSession()+"，请客服人员先至后台调整预约时间再入场");
            }
            var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), "", card_res.getData().getUID()));
            if (userData.getCode() != 1) {
                throw new BizException(userData.getCode(), userData.getMessage());
            }
            response.setStatus(7);
            response.setUserId(userData.getData().getID());
            response.setMobile(userData.getData().getMobile());
            response.setCardNo(userData.getData().CarNO);
            response.setUserName(StringUtils.isEmpty(userData.getData().getUserName())
                    ?userData.getData().getNickName():userData.getData().getUserName());
            return BizResultUtil.success(response);
        }
        return BizResultUtil.fail("无效的二维码");
    }

    private BizResult useVicCoupon(CreateVicReservationRecordRequest request) {
        GetCouponByVCodeParam getCouponByVCodeParam = new GetCouponByVCodeParam();
        getCouponByVCodeParam.MallID = request.getMallID();
        getCouponByVCodeParam.VCode = request.getvCode();
        McBaseResponse<CouponByIDOrVCodeModel> coupon_res = clientCoupon.GetCouponByVCode(getCouponByVCodeParam);
        boolean isVicCoupon = false;
        if (coupon_res.getCode() == 1 && coupon_res.getData()!=null){
            //判断CouponRuleNo是否在动态配置里，不是直接抛异常：不在核销范围内，是就继续往下走
            var extConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(request.getMallID(), "Taikoo_Vic_Coupon"));
            if (extConfig.getCode() == 1 && extConfig.getData() != null && !StringUtils.isEmpty(extConfig.getData().getConfigValue())) {
                if (extConfig.getData().getConfigValue().contains(coupon_res.getData().CouponRuleNo)) {
                    isVicCoupon = true;
                }
            }
        }
        if(!isVicCoupon)
            return BizResultUtil.success();
        // 查券
        QuerySingleCouponParam querySingleCouponParam = new QuerySingleCouponParam();
        querySingleCouponParam.setCardVoucherInfoID(0L);
        querySingleCouponParam.setVCode(request.getvCode());
        querySingleCouponParam.setMallID(request.getMallID());
        querySingleCouponParam.setShopID(0L);
        McBaseResponse<QuerySingleCouponModel> userCoupon_res = clientCoupon.querySingleCouponBasicMessage(querySingleCouponParam);
        if (userCoupon_res.getCode() != 1)
            throw new BizException(userCoupon_res.getCode(), userCoupon_res.getMessage());

        var mall_res = mallClient.GetMallInfo(new GetMallInfoRequest(request.getMallID()));
        if (mall_res.getCode() != 1)
            throw new BizException(mall_res.getCode(), mall_res.getMessage());
        // 核销券
        UseCouponRequest useCouponRequest = new UseCouponRequest();
        useCouponRequest.MallID = request.getMallID();
        useCouponRequest.MallName = mall_res.getData().MallName;
        useCouponRequest.UseShopID = request.getOperatorShopID();
        useCouponRequest.UseShopName = request.getOperatorShopName();
        useCouponRequest.IsAllSuccess = true;
        useCouponRequest.ChangeChannel = 1;//猫管家 核销
        useCouponRequest.ChangePlatform = 2;
        List<UseCouponInputModel> useInfoList = new ArrayList<>();

        var useInfo = new UseCouponInputModel();
        useInfo.VCode = request.getvCode();
        useInfoList.add(useInfo);

        useCouponRequest.UseInfoList = useInfoList;
        useCouponRequest.OperatorID = request.getOperatorId();
        useCouponRequest.OperatorName = request.getOperatorName();

        McBaseResponse<UseCouponModel> use_res = clientCoupon.UseCoupon(useCouponRequest);
        if (use_res.getCode() != 1) {
            throw new BizException(use_res.getCode(), use_res.getMessage());
        }
        UseCouponModel useCouponModel = use_res.getData();
        if (useCouponModel == null || CollectionUtils.isEmpty(useCouponModel.UseInfoList)) {
            throw new BizException(0, "券码错误");
        }
        UseCouponOutModel userRet = useCouponModel.UseInfoList.stream().findFirst().get();
        if (userRet.Code != 1) {
            throw new BizException(userRet.Code, userRet.CodeMsg);
        }
        return BizResultUtil.success();
    }

    /**
     * 创建通知记录
     */
    private void createNotification(Long userId, String mobile, Long mallId) {
        VicNotification vicNotification = new VicNotification();
        vicNotification.setUserId(userId);
        vicNotification.setMobile(mobile);
        vicNotification.setNotificationType(2);
        vicNotification.setNotificationTime(LocalDateTime.now());
        vicNotification.setReadStatus(0);
        vicNotification.setMallid(mallId);
        vicNotification.setDel(false);
        vicNotification.setCreateTime(LocalDateTime.now());
        vicNotification.setUpdateTime(LocalDateTime.now());
        vicNotification.setIsDel(false);
        vicNotificationRepository.saveEntity(vicNotification);
    }

    /**
     * 处理预约记录入场状态
     */
    private VicReservationRecord processReservationEntry(VicReservationRecord record) {
        if(record.getStatus()==1){
            // 发送通知
            saveOperationLog(record,"预约"+"‘已进场‘");
            // 通知第三方
            VicReservationRecord finalRecord = record;
            asyncService.asyncDo(() -> {
                try {
                    updateVicOrderStatus(finalRecord, 5, "'已开台'");
                } catch (Exception e) {
                }
            });
            // 入场
//            int isServed = record.getHasAfternoonTea()?1:0;
            record = record.CreateEntity();
            record.setStatus(2);
            record.setIsServed(0);
            record.setEntryTime(LocalDateTime.now());
            record.setUpdateTime(LocalDateTime.now());
            record = vicReservationRecordRepository.saveEntity(record);
            // 有下午茶的需要创建下午茶点单
            submitTeaOrder(record);
        }
        return record;
    }

    private void submitTeaOrder(VicReservationRecord record) {
        if(Optional.ofNullable(record.getHasAfternoonTea()).orElse(false) == true
                && record.getAfternoonTeaPackage() != null){
            if(CollectionUtils.isEmpty(record.getOrderDishes())){
                record.setOrderDishes(new ArrayList<>());
            }
            VicReservationRecord finalRecord1 = record;
            if(!record.getOrderDishes().stream().filter(e->e.getOrderId().equals(finalRecord1.getReservationNo()+"DC")).findFirst().isPresent()){
                VicReservationRecord.VicOrderDish vicOrderDish = new VicReservationRecord.VicOrderDish();
                vicOrderDish.setIsCheck(false);
                vicOrderDish.setOrderStatus("未出餐");
                vicOrderDish.setOrderTime(LocalDateTime.now());
                vicOrderDish.setOrderId(record.getReservationNo()+"DC");
                VicReservationRecord.VicOrderDish.Product product = new VicReservationRecord.VicOrderDish.Product();
                product.setId(Long.parseLong(record.getAfternoonTeaPackage().getPackageCode()));
                product.setStoreName(record.getAfternoonTeaPackage().getPackageName());
                product.setCateId(0L);
                product.setPrice(BigDecimal.ZERO);
                product.setSku("");
                product.setCount(record.getPackageNum());
                vicOrderDish.setProductList(new ArrayList<>(){{add(product);}});
                vicOrderDish.setSum(record.getPackageNum());
                record.getOrderDishes().add(vicOrderDish);
                // 更新订单
                Map<String, Object> fields = new HashMap<>();
                fields.put("orderDishes", record.getOrderDishes());
                vicReservationRecordRepository.updateFieldsById(record.getId(), fields);
            }
        }
    }

    /**
     * 生成临时单
     * @param request 临时单入参
     * @return 预约记录
     */
    public BizResult<VicReservationRecordResponse> createVicReservationRecord(CreateVicReservationRecordRequest request) {
        //判断一下今天是否已经生成了未使用使用中的临时单
        VicReservationRecord vicReservationRecord = vicReservationRecordRepository.existUserReservationRecordToday(request.getUserId());
        if(vicReservationRecord !=null){
           return BizResultUtil.success( ModelConverterUtil.toVo(vicReservationRecord, VicReservationRecordResponse.class));
        }
        // 获取用户信息
        request.setUserId(request.getUserId());
        UserBaseResponse<UserCModel> userRes = clientUser.getUser(
                new GetUserRequest(request.getMallID(), request.getMobile(), request.getUserId()));
        if (userRes.getCode() != 1 || userRes.getData() == null) {
            throw new BizException("获取用户信息失败，" + userRes.getMessage());
        }

        // 如果是券需要核销券
        if (!StringUtils.isEmpty(request.getvCode())) {
            useVicCoupon(request);
        }

        UserCModel userInfo =  userRes.getData();
        LocalDate from = LocalDate.from(LocalDateTime.now());
        LocalTime time = LocalTime.from(LocalDateTime.now());
        VicReservationRecord record = new VicReservationRecord();
        //  获取可用桌台
        if(StringUtils.isEmpty(request.getTableId()) && StringUtils.isEmpty(request.getTableName())){
            VicAvailableTablesQueryRequest vicAvailableTablesQueryRequest = new VicAvailableTablesQueryRequest();
            vicAvailableTablesQueryRequest.setReservationDate(from);
            vicAvailableTablesQueryRequest.setReservationSession(time);
            vicAvailableTablesQueryRequest.setMallID(request.getMallID());
            vicAvailableTablesQueryRequest.setPersonCount(request.getPersonCount());
            List<VicReservationTable> availableTables = getAvailableTables(vicAvailableTablesQueryRequest);
            VicReservationTable selectedTable = availableTables.get(0);
            record.setTableId(selectedTable.getTableId());
            record.setTableName(selectedTable.getTableName());
        }else {
            record.setTableId(request.getTableId());
            record.setTableName(request.getTableName());
        }
        // 获取用户会员卡信息
        VicReservationQualificationRequest vicReservationQualificationRequest = new VicReservationQualificationRequest();
        vicReservationQualificationRequest.setMallID(request.getMallID());
        vicReservationQualificationRequest.setUserId(request.getUserId());
        vicReservationQualificationRequest.setSearchKey(request.getMobile());
        GetMallCardResponse mallCardData = getUserMallCard(vicReservationQualificationRequest);
        // 基本信息
        record.setMallid(request.getMallID());
        record.setReservationNo(autoIncrementedRepository.getNextCodeUseMallId(
                "VICR", request.getMallID(), "VicReservationRecord",
                "ReservationNo", "000000"));
        record.setUserId(request.getUserId());
        record.setMobile(userInfo.getMobile());
        record.setUserName(StringUtils.isEmpty(userInfo.getUserName())
                ?userInfo.getNickName():userInfo.getUserName());
        record.setGender(userInfo.getGender_New());
        record.setAvatar(userInfo.getAvatar());
        // 会员卡信息
        CardTypeEntity cardTypeEntity = new CardTypeEntity();
        cardTypeEntity.setCardTypeID(mallCardData.getCardTypeID());
        cardTypeEntity.setCardTypeName(mallCardData.getCardTitle());
        record.setMemberCardLevel(cardTypeEntity);
        record.setCardNo(mallCardData.getCardNo());

        // 预约信息
        record.setRemark(request.getvCode());
        record.setReservationCategory(2);

        record.setReservationDate(from);
        record.setReservationSession(time);
        record.setReservationTime(LocalDateTime.now());
        record.setPersonCount(request.getPersonCount());
        record.setHasAfternoonTea(false);

        // 状态信息
        record.setIsServed(0);
        record.setReservationOrderType(1);

        // 时间信息
        record.setExpireTime(LocalDateTime.now().plusHours(5));
        record.setTeaReturnTime(LocalDateTime.now());

        record.setReservationDateTime(record.getReservationSession()
                .atDate(record.getReservationDate()));
        record.setEntryTime(LocalDateTime.now());
        // 审计信息
        request.setOperatorName(Optional.ofNullable(request.getOperatorName()).orElse(record.getUserName()));
        request.setOperatorId(Optional.ofNullable(request.getOperatorId()).orElse(record.getUserId()));
        if (record.getId() == 0) {
            record.setCreateTime(LocalDateTime.now());
            record.setCreator(request.getOperatorName());
            record.setCreatorId(request.getOperatorId());
            record.setIsDel(false);
        }
        record.setUpdateTime(LocalDateTime.now());
        record.setUpdator(request.getOperatorName());
        record.setUpdatorId(request.getOperatorId());
        // 发送通知
        saveOperationLog(record,"临时单"+"‘已进场‘");
        record.setStatus(2);
        syncToThirdParty(record);
        if(record.getStatus() == 6)
            throw new BizException("预约申请失败");
        // 通知第三方
        asyncService.asyncDo(() -> {
            try {
                updateVicOrderStatus(record, 5, "'已开台'");
            } catch (Exception e) {
            }
        });
        // 入场
        record.setStatus(2);
        record.setUpdateTime(LocalDateTime.now());
        vicReservationRecordRepository.saveEntity(record);
        return BizResultUtil.success( ModelConverterUtil.toVo(record, VicReservationRecordResponse.class));
    }

    /**
     * 获取商品分类
     * @param request 商品分类查询请求
     * @return 商品分类列表
     */
    public List<ProductCategoryResponse> getProductCategory(ProductCategoryRequest request) {
//        Map<String, Object> getProductCategory = new HashMap<>();
//        getProductCategory.put("name", request.getName());
//        getProductCategory.put("shopName",request.getShopName());
        ApiResult result = trdHttpClient.Any(new AnyHttpRequest() {{
            setMethod("VicGetProductCategory");
            setMallID(request.getMallID());
            setRequestObjs(Arrays.asList(getThirdApiAuthorization(request.getMallID()),request.getShopName(), request.getName()));
        }});
        AnyInvokeBaseModel mbRes = result.getFormatData(AnyInvokeBaseModel.class);
        if (result.getCode() != 1 ||  mbRes == null || !mbRes.getSuccess()) {
            if(mbRes == null)
            {
                mbRes = new AnyInvokeBaseModel();
                mbRes.setExceptionMessage(result.getMessage());
            }
            throw new BizException(mbRes.getExceptionMessage());
        }
        VicTableProductCategoryRes vicTableProductCategoryRes = JsonUtil.string2Obj(mbRes.getResponse(), VicTableProductCategoryRes.class);
        if (CollectionUtils.isEmpty(vicTableProductCategoryRes.getData())) {
            throw new BizException("查询第三方商品分类情况失败，无数据");
        }
        return ModelConverterUtil.toVos(vicTableProductCategoryRes.getData(),ProductCategoryResponse.class);
    }

    /**
     * 获取商品信息
     * @param request 分类id（可选）
     * @return 商品信息列表
     */
    public List<ProductInfoResponse> getProductInfo(ProductRequest request) {
//        Map<String, Object> getProductInfo = new HashMap<>();
//        getProductInfo.put("cateId", request.getCateId());
        ApiResult result = trdHttpClient.Any(new AnyHttpRequest() {{
            setMethod("VicGetProductInfo");
            setMallID(request.getMallID());
            setRequestObjs(Arrays.asList(getThirdApiAuthorization(request.getMallID()),request.getCateId().toString()));
//            setRequestObjs(Arrays.asList(getThirdApiAuthorization(request.getMallID()),JsonUtil.obj2String(getProductInfo)));
        }});
        AnyInvokeBaseModel mbRes = result.getFormatData(AnyInvokeBaseModel.class);
        if (result.getCode() != 1 ||  mbRes == null || !mbRes.getSuccess()) {
            if(mbRes == null)
            {
                mbRes = new AnyInvokeBaseModel();
                mbRes.setExceptionMessage(result.getMessage());
            }
            throw new BizException(mbRes.getExceptionMessage());
        }
        VicTableProductInfoRes vicTableProductInfoRes = JsonUtil.string2Obj(mbRes.getResponse(), VicTableProductInfoRes.class);
        if (CollectionUtils.isEmpty(vicTableProductInfoRes.getData())) {
            throw new BizException("查询第三方商品信息情况失败，无数据");
        }
        return ModelConverterUtil.toVos(vicTableProductInfoRes.getData(),ProductInfoResponse.class);

    }

    /**
     * 创建堂食订单
     * @param request 创建堂食订单请求
     * @return 创建结果消息
     */
    public String createOrder(CreateOrderRequest request) {
        VicReservationRecord record = vicReservationRecordRepository.findVicReservationRecordById(request.getMallID(), request.getDueOrderId(), request.getDeskId().toString());
        if (record == null) {
            throw new BizException("无此预约单");
        }
        if (record.getStatus() != 2) {
            throw new BizException("非使用中状态不能下单");
        }

        // 下午茶免费次数处理：统计本次下单中下午茶(cateId=22)总份数，先扣减免费次数，后续失败再返还
        AfternoonTeaDeductResult teaDeduct = deductAfternoonTeaFreeQuota(record, request);

        try {
            String nextCodeUseMallId = autoIncrementedRepository.getNextCodeUseMallId(
                    "VICRO", request.getMallID(), "VicOrderId",
                    "OrderId", "000000");
            // 更新发送结果
            HashMap<String, Object> update = new HashMap<>();
            Map<String, Object> createOrder = new HashMap<>();
            // 必填字段
            createOrder.put("orderId", nextCodeUseMallId);
            createOrder.put("mallCardNo", request.getMallCardNo());
            createOrder.put("realName", request.getRealName());
            createOrder.put("userPhone", request.getUserPhone());
            createOrder.put("deskId", request.getDeskId());
            createOrder.put("deskPeople", request.getDeskPeople());
            createOrder.put("dueOrderId", request.getDueOrderId());

            // 可选字段
            if (request.getIsSnack() != null) {
                createOrder.put("isSnack", request.getIsSnack());
            }
            if (request.getMark() != null && !request.getMark().trim().isEmpty()) {
                createOrder.put("mark", request.getMark());
            }

            List<Map<String, Object>> productList = new ArrayList<>();
            if (request.getProducts() != null && !request.getProducts().isEmpty()) {
                for (ProductItem product : request.getProducts()) {
                    Map<String, Object> productMap = new HashMap<>();
                    productMap.put("productId", product.getProductId());
                    productMap.put("sku", product.getSku());
                    productMap.put("number", product.getNumber());
                    productList.add(productMap);
                }
            }
            createOrder.put("productList", productList);
            ApiResult result = trdHttpClient.Any(new AnyHttpRequest() {{
                setMethod("VicApiCreateOrder");
                setMallID(request.getMallID());
                setRequestObjs(Arrays.asList(getThirdApiAuthorization(request.getMallID()),JsonUtil.obj2String(createOrder)));
            }});
            AnyInvokeBaseModel mbRes = result.getFormatData(AnyInvokeBaseModel.class);
            String syncToThirdResult = "通知点餐系统下单,通知成功";
            if (result.getCode() != 1 ||  mbRes == null || !mbRes.getSuccess()) {
                if(mbRes == null)
                {
                    mbRes = new AnyInvokeBaseModel();
                    mbRes.setExceptionMessage(result.getMessage());
                }

                syncToThirdResult = "通知点餐系统下单，通知失败："+
                        mbRes.getExceptionMessage();

                throw new BizException(syncToThirdResult);
            }


            // 创建新的订单菜品记录
            VicReservationRecord.VicOrderDish orderDish = new VicReservationRecord.VicOrderDish();
            orderDish.setOrderId(nextCodeUseMallId);
            orderDish.setOrderStatus("未出餐");
            orderDish.setOrderTime(LocalDateTime.now());

            // 设置商品列表
            List<VicReservationRecord.VicOrderDish.Product> products = new ArrayList<>();
            if (request.getProducts() != null && !request.getProducts().isEmpty()) {
                int totalCount = 0;
                for (ProductItem productItem : request.getProducts()) {
                    VicReservationRecord.VicOrderDish.Product product = new VicReservationRecord.VicOrderDish.Product();
                    product.setId(productItem.getProductId());
                    product.setStoreName(productItem.getStoreName());
                    product.setCateId(productItem.getCateId());
                    product.setPrice(productItem.getPrice());
                    product.setSku(productItem.getSku());
                    product.setCount(productItem.getNumber());
                    // 这里可以设置其他商品信息，如名称、价格等，如果有的话
                    products.add(product);
                    totalCount += productItem.getNumber();
                }
                orderDish.setProductList(products);
                orderDish.setSum(totalCount);
            }

            // 将新的订单菜品记录添加到列表中
            List<VicReservationRecord.VicOrderDish> updatedOrderDishes = record.getOrderDishes();
            if (updatedOrderDishes == null) {
                updatedOrderDishes = new ArrayList<>();
            }
            updatedOrderDishes.add(orderDish);
            update.put("orderDishes", updatedOrderDishes);

            // 更新预约记录
            vicReservationRecordRepository.updateFieldsById(record.getId(), update);

            // 免费下午茶次数不足时，下单不阻塞，仅在结果中附带提示文案
            if (teaDeduct != null && teaDeduct.freeNotEnough) {
                return CodeEnum.BIZ_VIC_FREE_TEA_NOT_ENOUGH.getDesc();
            }

            return "下单成功";
        } catch (RuntimeException e) {
            // 下单失败，返还已扣减的下午茶免费次数
            rollbackAfternoonTeaFreeQuota(teaDeduct);
            throw e;
        }
    }

    /**
     * 下午茶商品分类ID
     */
    private static final long AFTERNOON_TEA_CATE_ID = 22L;

    /**
     * 下午茶免费次数扣减结果，用于下单失败时返还
     */
    private static class AfternoonTeaDeductResult {
        /** 扣减使用的统计key */
        private final String teaStatsId;
        /** 本次扣减的下午茶份数 */
        private final int deductCount;
        /** 免费次数是否不足（不足时不扣减、不阻塞下单，仅用于返回提示文案） */
        private final boolean freeNotEnough;

        AfternoonTeaDeductResult(String teaStatsId, int deductCount, boolean freeNotEnough) {
            this.teaStatsId = teaStatsId;
            this.deductCount = deductCount;
            this.freeNotEnough = freeNotEnough;
        }
    }

    /**
     * 扣减下午茶免费次数
     * 统计本次下单商品中下午茶(cateId=22)的总份数，结合用户当月免费下午茶次数原子扣减，
     * 若免费次数不足则弹窗提示。扣减成功后返回扣减结果，供下单失败时返还。
     *
     * @param record  预约记录
     * @param request 下单请求
     * @return 扣减结果（无下午茶商品时返回 null）
     */
    private AfternoonTeaDeductResult deductAfternoonTeaFreeQuota(VicReservationRecord record, CreateOrderRequest request) {
        if (request.getProducts() == null || request.getProducts().isEmpty()) {
            return null;
        }

        // 统计本次下单中下午茶总份数
        int teaCount = request.getProducts().stream()
                .filter(p -> p.getCateId() != null && p.getCateId() == AFTERNOON_TEA_CATE_ID)
                .mapToInt(p -> Optional.ofNullable(p.getNumber()).orElse(0))
                .sum();

        // 无下午茶商品，无需扣减
        if (teaCount <= 0) {
            return null;
        }

        VicReservationConfig config = getReservationConfig(record.getMallid());

        // 计算当月总免费下午茶次数（基础免费次数 + 用户额外免费次数）
        String statMonth = LocalDateTimeUtil.format(record.getReservationTime().toLocalDate(), DatePattern.SIMPLE_MONTH_FORMATTER);
        int freeCount = config.getAfternoonTeaFreeCount();
        VicUserFreeReservationQuota userFreeReservationQuota =
                vicUserFreeReservationQuotaRepository.findByUserIdAndYearMonth(record.getMallid(), record.getUserId(), statMonth);
        if (userFreeReservationQuota != null) {
            freeCount = Math.max(freeCount + userFreeReservationQuota.getFreeAfternoonTeaCount(), 0);
        }

        // 原子扣减下午茶免费次数，超出免费额度会自动回滚并返回 false
        String teaStatsId = BusinessStatsKeyHelper.getTaiKooVicReservationTeaKey(
                record.getMallid(), record.getUserId(), statMonth);
        boolean freeTea = purchaseStatisticsRepository.incPurchaseCount(teaStatsId, teaCount, freeCount);
        if (!freeTea) {
            // 免费次数不足：不阻塞下单流程，不扣减免费次数，仅返回提示文案
            logger.info("会员本月免费下午茶次数不足，按正常流程下单。statsId:{}, teaCount:{}, freeCount:{}",
                    teaStatsId, teaCount, freeCount);
            return new AfternoonTeaDeductResult(teaStatsId, 0, true);
        }

        return new AfternoonTeaDeductResult(teaStatsId, teaCount, false);
    }

    /**
     * 返还已扣减的下午茶免费次数（下单失败时调用）
     *
     * @param teaDeduct 扣减结果
     */
    private void rollbackAfternoonTeaFreeQuota(AfternoonTeaDeductResult teaDeduct) {
        if (teaDeduct == null || teaDeduct.deductCount <= 0) {
            return;
        }
        try {
            purchaseStatisticsRepository.resetPurchaseCount(teaDeduct.teaStatsId, teaDeduct.deductCount);
        } catch (Exception ex) {
            logger.error("下单失败返还下午茶免费次数异常，statsId:{}, count:{}", teaDeduct.teaStatsId, teaDeduct.deductCount, ex);
        }
    }


    /**
     * 转台
     * @param request 转台请求
     * @return 转台结果消息
     */
    public String changeDesk(ChangeDeskRequest request) {
        BaseMallIDRequest baseMallIDRequest = new BaseMallIDRequest();
        baseMallIDRequest.setMallID(request.getMallID());
        List<VicTableOccupyRes.TableOccupyResult> deskOccupancy = getDeskOccupancy(baseMallIDRequest);

        // 检查目标桌台状态是否为未开台（status=4）或已预约（status=3）
        boolean targetDeskIsNotOpenOrReserved = deskOccupancy.stream()
                .filter(table -> table.getId().equals(request.getTargetId()))
                .anyMatch(table -> table.getStatus() != 4 && table.getStatus() != 3);
        
        if (targetDeskIsNotOpenOrReserved) {
            throw new BizException("目标桌台不是未开台或已预约状态");
        }

        Map<String, Object> changeDesk = new HashMap<>();
        changeDesk.put("sourceId", request.getSourceId());
        changeDesk.put("targetId", request.getTargetId());
        ApiResult result = trdHttpClient.Any(new AnyHttpRequest() {{
            setMethod("VicChangeDesk");
            setMallID(request.getMallID());
            setRequestObjs(Arrays.asList(getThirdApiAuthorization(request.getMallID()),JsonUtil.obj2String(changeDesk)));
        }});
        AnyInvokeBaseModel mbRes = result.getFormatData(AnyInvokeBaseModel.class);
        String syncToThirdResult = "通知点餐系统转台,通知成功";
        if (result.getCode() != 1 ||  mbRes == null || !mbRes.getSuccess()) {
            if(mbRes == null)
            {
                mbRes = new AnyInvokeBaseModel();
                mbRes.setExceptionMessage(result.getMessage());
            }

            syncToThirdResult = "通知点餐系统转台，通知失败："+
                    mbRes.getExceptionMessage();

            throw new BizException(syncToThirdResult);
        }
        VicReservationRecord record = vicReservationRecordRepository.findById(request.getMallID(), request.getId());
        record = record.CreateEntity();
        record.setTableId(request.getTargetId().toString());
        record.setTableName(request.getTargetName());
        record.setUpdateTime(LocalDateTime.now());
        vicReservationRecordRepository.saveEntity(record);
        return syncToThirdResult;
    }
    /**
     * 结账
     * @param request 结账请求
     * @return 结账结果消息
     */
    public Boolean checkout(CheckoutRequest request) {
        VicReservationRecord record = vicReservationRecordRepository.findVicReservationRecordById(request.getMallID(),request.getReservationNo(),request.getTableId());
        if (record == null) {
            throw new BizException("无此预约单");
        }
        if (record.getStatus() != 2) {
            throw new BizException("非使用中状态不能结账");
        }
        if (CollectionUtils.isEmpty(record.getOrderDishes())) {
            if(Optional.ofNullable(request.getOrderBonus()).orElse(0)>0){
                throw new BizException("当前预约单无需积分，请核对");
            }
            // 未点餐结单
            VicMarkLeaveRequest vicMarkLeaveRequest = new VicMarkLeaveRequest();
            vicMarkLeaveRequest.setReservationId(record.getId());
            vicMarkLeaveRequest.setOperatorId(request.getOperatorId());
            vicMarkLeaveRequest.setOperatorName(request.getOperatorName());
            vicMarkLeaveRequest.setMallID(request.getMallID());
            commonClose(vicMarkLeaveRequest);
            HashMap<String, Object> updateRemark = new HashMap<>();
            updateRemark.put("orderRemark", request.getOrderRemark());
            vicReservationRecordRepository.updateFieldsById(record.getId(), updateRemark);
            return true;
        }
        if(request.getOrderBonus()==null){
            request.setOrderBonus(0);
        } else if (request.getOrderBonus() < 0) {
            throw new BizException("积分无法为负数");
        }

        List<VicReservationRecord.VicOrderDish> checkedDishes = record.getOrderDishes().stream()
            .filter(dish -> !dish.getIsCheck())
            .collect(Collectors.toList());
        if(request.getOrderBonus()>0 && checkedDishes.stream().count() == 1 && checkedDishes.stream().filter(e->e.getOrderId().equals(record.getReservationNo()+"DC")).count() == 1){
            throw new BizException("当前预约单无需积分，请核对");
        }
        for (VicReservationRecord.VicOrderDish orderDish : checkedDishes) {
            Map<String, Object> checkout = new HashMap<>();
            checkout.put("orderId", orderDish.getOrderId());
            checkout.put("payPrice", 0.00);
            checkout.put("payType", "score");
            ApiResult result = trdHttpClient.Any(new AnyHttpRequest() {{
                setMethod("VicCheckout");
                setMallID(request.getMallID());
                setRequestObjs(Arrays.asList(getThirdApiAuthorization(request.getMallID()),JsonUtil.obj2String(checkout)));
            }});
            AnyInvokeBaseModel mbRes = result.getFormatData(AnyInvokeBaseModel.class);
            if (result.getCode() != 1 ||  mbRes == null || !mbRes.getSuccess()) {
                if(mbRes == null)
                {
                    mbRes = new AnyInvokeBaseModel();
                    mbRes.setExceptionMessage(result.getMessage());
                }
                OrderStatusResponse anyResponse = JsonUtil.string2Obj(mbRes.getResponse(), OrderStatusResponse.class);
                if(anyResponse ==null || anyResponse.getCode() != 202507251)
                {
                    String  syncToThirdResult ="订单号"+orderDish.getOrderId()+ "通知点餐系统结账，通知失败："+
                            mbRes.getExceptionMessage();

                    throw new BizException(syncToThirdResult);
                }
            }
            orderDish.setIsCheck(true);

        }
        // 检查是否所有订单菜品都已结账
        boolean allDishesChecked = record.getOrderDishes().stream()
            .allMatch(dish -> dish.getIsCheck());
        HashMap<String, Object> update = new HashMap<>();
        update.put("orderDishes", record.getOrderDishes());
        if (allDishesChecked && record.getStatus() != 3) {
            // 扣减积分
            if (request.getOrderBonus() > 0 && !record.getOrderBonusStatus()) {
                record.setOrderBonus(request.getOrderBonus());
                if(!orderBonus(record)){
                    throw new BizException("积分扣减异常");
                }
                update.put("orderBonusStatus",true);
                update.put("orderBonus",request.getOrderBonus());
            }
            // 释放桌台,调用第三方接口
            updateVicOrderStatus(record, 3,"’已完成‘");
            // 记录操作日志
            saveOperationLog(record,"预约单’已完成‘");
            update.put("orderBonus", request.getOrderBonus());
            update.put("orderRemark", request.getOrderRemark());
            update.put("status", 3);
            update.put("leaveTime", LocalDateTime.now());
        }
        update.put("UpdatorID",request.getOperatorId());
        update.put("Updator",request.getOperatorName());
        update.put("UpdateTime",LocalDateTime.now());
        vicReservationRecordRepository.updateFieldsById(record.getId(), update);
        return true;
    }

    /**
     * 订单扣减积分
     */
    private Boolean orderBonus(VicReservationRecord record) {
        BonusPostRequest bonusPost = createBonusPostRequest(record,
                -record.getOrderBonus(), "vic预约下单扣减积分", record.getReservationNo());

        UserBaseResponse<BonusPostModel> bonusModifyResponse = clientUser.ModifyVipBonus(bonusPost);
        return bonusModifyResponse.getCode() == 1;
    }




    /**
     * 出餐状态查询
     * @param orderId 订单id
     * @return 出餐状态信息
     */
    public String getOrderServingStatus(long mallID,String orderId) {
//        Map<String, Object> getOrderServingStatus = new HashMap<>();
//        getOrderServingStatus.put("orderId", orderId);
        ApiResult result = trdHttpClient.Any(new AnyHttpRequest() {{
            setMethod("VicGetOrderServingStatus");
            setMallID(mallID);
            setRequestObjs(Arrays.asList(getThirdApiAuthorization(mallID),orderId));
        }});
        AnyInvokeBaseModel mbRes = result.getFormatData(AnyInvokeBaseModel.class);
        if (result.getCode() != 1 ||  mbRes == null || !mbRes.getSuccess()) {
            if(mbRes == null)
            {
                mbRes = new AnyInvokeBaseModel();
                mbRes.setExceptionMessage(result.getMessage());
            }

            throw new BizException("通知点餐系统出餐状态，通知失败："+ mbRes.getExceptionMessage());
        }
        OrderStatusResponse anyResponse = JsonUtil.string2Obj(mbRes.getResponse(), OrderStatusResponse.class);
        return anyResponse.getData();
    }

    /**
     * 查询当天未出餐状态的订单
     * @return 出餐状态信息
     */
    public void updateOrderServingStatus() {
        List<VicReservationRecord> recordList = vicReservationRecordRepository.getToDayVicOrderDishStatus();
        for (VicReservationRecord record : recordList) {
            if (record != null && record.getOrderDishes() != null) {
                for (VicReservationRecord.VicOrderDish vicOrderDish : record.getOrderDishes()) {
                    // 出餐状态,调用第三方接口
                    try {
                        String orderServingStatus = getOrderServingStatus(record.getMallid(), vicOrderDish.getOrderId());
                        if (!orderServingStatus.equals(vicOrderDish.getOrderStatus())) {
                            vicOrderDish.setOrderStatus(orderServingStatus);
                            vicOrderDish.setOrderTime(LocalDateTime.now());
                            // 下午茶的特殊处理
                            if(vicOrderDish.getOrderId().equals(record.getReservationNo()+"DC") && Optional.ofNullable(record.getIsServed()).orElse(0) == 0
                                    && (orderServingStatus.equals("已出餐")||orderServingStatus.equals("已完成"))){
                                // 更新出餐状态
                                Map<String, Object> updateFields = new HashMap<String, Object>();
                                updateFields.put("isServed",1);
                                vicReservationRecordRepository.updateFieldsById(record.getId(),updateFields);
                            }
                        }
                    } catch (Exception e) {
                        // 记录异常但不中断处理
                    }
                }
                List<VicReservationRecord.VicOrderDish> orderDishes = record.getOrderDishes();
                // 保存整个record对象到数据库，而不是单独更新字段
                record = record.CreateEntity();
                record.setOrderDishes(orderDishes);
                record.setUpdateTime(LocalDateTime.now());
                vicReservationRecordRepository.saveEntity(record);
            }
        }

    }

    /**
     * 订单总计
     * @param request 入参
     * @return 订单总计结果
     */
    public BizResult<VicReservationRecord.VicOrderDish> getReservationInfoOrder(GetDeskBasicInfoOrderRequest request) {
        VicReservationRecord record = vicReservationRecordRepository.findVicReservationRecordByUserId(request.getMallID(), request.getUserId(), request.getDeskId());
        if (record == null) {
            throw new BizException("无此预约单");
        }
        
        // 检查是否有下午茶
        boolean hasAfternoonTea = record.getPackageNum() > 0 && record.getAfternoonTeaPackage() != null;
        
        // 如果没有点餐且没有下午茶，返回失败
        if (CollectionUtils.isEmpty(record.getOrderDishes()) && !hasAfternoonTea) {
            return BizResultUtil.fail("当前未点餐");
        }
        
        VicReservationRecord.VicOrderDish mergedOrderDish;
        
        // 如果有订单，合并订单中的商品
        if (!CollectionUtils.isEmpty(record.getOrderDishes())) {
            mergedOrderDish = mergeOrderDishes(record.getOrderDishes());
        } else {
            // 如果没有订单，创建一个新的订单对象
            mergedOrderDish = new VicReservationRecord.VicOrderDish();
            mergedOrderDish.setProductList(new ArrayList<>());
            mergedOrderDish.setSum(0);
        }
        
        // 如果有下午茶套餐且数量大于0，添加下午茶商品
        /*if (hasAfternoonTea) {
            // 创建下午茶商品
            VicReservationRecord.VicOrderDish.Product afternoonTeaProduct = new VicReservationRecord.VicOrderDish.Product();
            afternoonTeaProduct.setId(-1L); // 使用特殊ID标识下午茶商品
            afternoonTeaProduct.setStoreName(record.getAfternoonTeaPackage().getPackageName());
            afternoonTeaProduct.setCount(record.getPackageNum());
            
            // 添加到商品列表
            mergedOrderDish.getProductList().add(afternoonTeaProduct);
            
            // 更新总数
            mergedOrderDish.setSum(mergedOrderDish.getSum() + record.getPackageNum());
        }*/
        
        return BizResultUtil.success(mergedOrderDish);
    }
    
    /**
     * 合并多个订单中的商品，相同商品ID+相同SKU的数量相加
     * @param orderDishes 多个订单列表
     * @return 合并后的单个订单对象
     */
    private VicReservationRecord.VicOrderDish mergeOrderDishes(List<VicReservationRecord.VicOrderDish> orderDishes) {
        if (CollectionUtils.isEmpty(orderDishes)) {
            return null;
        }
        
        // 创建合并后的订单对象
        VicReservationRecord.VicOrderDish mergedOrderDish = new VicReservationRecord.VicOrderDish();
        
        // 使用Map来合并相同商品，key为商品ID+规格组合
        Map<String, VicReservationRecord.VicOrderDish.Product> productMap = new HashMap<>();
        
        // 遍历所有订单
        for (VicReservationRecord.VicOrderDish orderDish : orderDishes) {
            if (orderDish == null || CollectionUtils.isEmpty(orderDish.getProductList())) {
                continue;
            }
            
            // 遍历订单中的所有商品
            for (VicReservationRecord.VicOrderDish.Product product : orderDish.getProductList()) {
                if (product == null || product.getId() == null) {
                    continue;
                }
                
                // 构建唯一标识：商品ID + SKU规格
                String productKey = buildProductKey(product);
                
                // 如果已存在相同商品，则合并数量
                if (productMap.containsKey(productKey)) {
                    VicReservationRecord.VicOrderDish.Product existingProduct = productMap.get(productKey);
                    existingProduct.setCount(existingProduct.getCount() + product.getCount());
                } else {
                    // 否则添加新商品
                    productMap.put(productKey, product);
                }
            }
        }
        
        // 设置合并后的商品列表
        List<VicReservationRecord.VicOrderDish.Product> mergedProducts = new ArrayList<>(productMap.values());
        mergedOrderDish.setProductList(mergedProducts);
        
        // 设置商品总数
        int totalCount = mergedProducts.stream()
                .mapToInt(VicReservationRecord.VicOrderDish.Product::getCount)
                .sum();
        mergedOrderDish.setSum(totalCount);
        
        // 设置订单ID为第一个订单的ID（或其他逻辑）
        if (!orderDishes.isEmpty() && orderDishes.get(0) != null) {
            mergedOrderDish.setOrderId(orderDishes.get(0).getOrderId());
            mergedOrderDish.setOrderStatus(orderDishes.get(0).getOrderStatus());
            mergedOrderDish.setOrderTime(orderDishes.get(0).getOrderTime());
        }
        
        return mergedOrderDish;
    }
    
    /**
     * 构建商品的唯一标识key（商品ID+SKU规格）
     * @param product 商品对象
     * @return 唯一标识字符串
     */
    private String buildProductKey(VicReservationRecord.VicOrderDish.Product product) {
        StringBuilder keyBuilder = new StringBuilder();
        keyBuilder.append(product.getId()); // 商品ID
        
        // 添加SKU规格信息
        if (product.getSku() != null && !product.getSku().trim().isEmpty()) {
            keyBuilder.append("_").append(product.getSku());
        }
        
        return keyBuilder.toString();
    }

    /**
     * 查询会员卡
     */
    public GetMallCardResponse getMallCard(QueryGetMallCardRequest request) {
        var card = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), request.getUserId(), null, null,true));
        if (card.getCode() != 1) {
            throw new BizException(card.getCode(), card.getMessage());
        }
       return card.getData();
    }

}
