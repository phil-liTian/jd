package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONArray;
import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.custom.common.enums.BizStatusEnum;
import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ReduceFeeStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.*;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.base.mq.*;
import com.jd.mallcoo.custom.contract.dto.hj.GetWeChatStepInfoResponse;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.contract.dto.taikoo.TaikooTagConfigModel;
import com.jd.mallcoo.custom.contract.request.hj.HJGetGreenEnergyRequest;
import com.jd.mallcoo.custom.contract.request.hj.HJLeaseSuccessNotify;
import com.jd.mallcoo.custom.contract.request.hj.HJModifyEnergyRequest;
import com.jd.mallcoo.custom.contract.request.hjEnergy.*;
import com.jd.mallcoo.custom.contract.response.hjactivity.HJGetGreenEnergyResponse;
import com.jd.mallcoo.custom.contract.response.hjenergy.*;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponModel;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponRequest;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponUserInfo;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.liteapp.LiteAppClient;
import com.jd.mallcoo.custom.core.client.liteapp.dto.DecryptWeChatDataRequest;
import com.jd.mallcoo.custom.core.client.liteapp.dto.StepInfoListResponse;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopListByIDsRequest;
import com.jd.mallcoo.custom.core.client.msg2.MessageCenterClient;
import com.jd.mallcoo.custom.core.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.custom.core.client.msg2.dto.UserAuth;
import com.jd.mallcoo.custom.core.client.park.ClientPark;
import com.jd.mallcoo.custom.core.client.promotion.PromotionClient;
import com.jd.mallcoo.custom.core.client.promotion.dto.GetActivityBatchByIDRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.BonusPostRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetUserRequest;
import com.jd.mallcoo.custom.core.client.user.dto.UserCModel;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.energy.*;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.dfxtd.DFXTDRewardRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Component;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.*;
import java.time.format.DateTimeFormatter;
import java.time.temporal.TemporalAdjusters;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;
import java.util.stream.IntStream;

@Service
@Component
public class HJEnergyApiService extends ServiceBase {

    @Autowired
    private ClientUser clientUser;
    @Autowired
    private ClientPark clientPark;
    @Autowired
    private MessageCenterClient messageCenterClient;
    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private PromotionClient promotionClient;
    @Autowired
    private ThirdApi trdApiClient;
    @Autowired
    private MallClient mallServiceClient;
    @Autowired
    private LiteAppClient liteAppClient;
    @Autowired
    private ClientCoupon clientCoupon;
    @Autowired
    AutoIncrementedStringRepository autoIncrementedStringRepository;

    @Autowired
    private HJEnergyDetailRepository energyDetailRepository;
    @Autowired
    private HJUserEnergyRepository userEnergyRepository;
    @Autowired
    private HJGreenEnergyConfigRepository energyConfigRepository;
    @Autowired
    private HJTaskConfigRepository taskConfigRepository;
    @Autowired
    private HJTaskProgressRepository taskProgressRepository;
    @Autowired
    private HJCarbonDetailRepository carbonDetailRepository;
    @Autowired
    private HJExchangeOrderRepository exchangeOrderRepository;
    @Autowired
    private HJTreeSaplingRewardRepository treeSaplingRewardRepository;
    @Autowired
    private HJEnergyClearService energyClearService;

    //猫酷发碳 单位 kg
    private static final Double BRING_CAP_SCENE_CARBON = 0.0948;
    private static final Double WALKING_SCENE_CARBON = 0.0001666;//0.7 * 0.238 / 1000;

    /**
     * 定制项目统一 券投放渠道ID
     * 定制发券
     * 投放渠道 57
     * 发券/核销枚举 71
     */
    private final int customChannelID = 71;


    /**
     * 查询是否为办公会员
     */
    public Boolean getOfficeMember(BaseUserIdRequest request){
        if(request.getMallID() <= 0 || request.getUserId() <= 0){
            throw new BizException(-2, "参数异常");
        }
        //todo 查询当前商场，用户会员信息
        var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), "", request.getUserId()));
        if (userData.getCode() != 1) {
            throw new BizException(userData.getCode(), userData.getMessage());
        }

        //todo 查询当前商场，配套办公商场
        var mallConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(
                10000L, "HuiJu_Energy_OfficeMall"));
        if(mallConfig.getCode() != 1 || mallConfig.getData() == null){
            return false;
        }
        // 创建一个JSONObject对象并将JSON字符串传递给它
        JSONObject jsonObject = JSON.parseObject(mallConfig.getData().getConfigValue());
        // 使用get方法获取给定key的value
        String officeValue = jsonObject.getString(String.valueOf(request.getMallID()));
        OfficeValueDto officeValueDto = JSON.parseObject(officeValue, OfficeValueDto.class);
        if(officeValueDto == null || StringUtils.isEmpty(officeValueDto.Office)){
            return false;
        }

        //todo 查询办公商场，当前用户身份
        var mallCardRequest = new GetMallCardRequest();
        mallCardRequest.setMallID(Long.valueOf(officeValueDto.Office));
        mallCardRequest.setMobile(userData.getData().Mobile);
        var officeMemberData = clientUser.getMallCard(mallCardRequest);
        if(officeMemberData.getCode() == 1 && officeMemberData.getData() != null){
            if(officeMemberData.getData().getCardLevel() == officeValueDto.Level){

                //更新 用户绿能表 标记办公会员
                userEnergyRepository.updateUserOfficeMember(request.getMallID(), request.getUserId(), true);
                return true;
            }
        }
        //更新 用户绿能表 标记办公会员
        userEnergyRepository.updateUserOfficeMember(request.getMallID(), request.getUserId(), false);
        return false;
    }


    /**
     * 查询用户绿能账户信息
     */
    public GetUserEnergyInfoResponse getUserEnergyInfo(GetUserEnergyInfoRequest request){

        var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), "", request.getUserId()));
        if (userData.getCode() != 1) {
            throw new BizException(userData.getCode(), userData.getMessage());
        }
        var result = new GetUserEnergyInfoResponse();

        //todo 防止异常创建 绿能账户
        String lockKey = String.format("HJ_Energy_User_Lock:%d_%d", request.getMallID(), request.getUserId());
        if (redisUtils.getLock(lockKey, 1, 3000L)) {
            try {
                HJUserEnergy userEnergy = userEnergyRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId()), true);
                if(userEnergy != null){
                    //更新 昵称
                    HJUserEnergy dbUser = userEnergy.CreateEntity();
                    dbUser.setUserName(userData.getData().getUserName());
                    dbUser.setNickName(userData.getData().getNickName());
                    userEnergyRepository.saveEntity(dbUser);
                }
                if(userEnergy == null && request.isCreateNew()){
                    userEnergy = HJUserEnergy.CreateEntity(HJUserEnergy.class);
                    userEnergy.setMallid(request.getMallID());
                    userEnergy.setUserId(userData.getData().getID());
                    userEnergy.setMobile(userData.getData().getMobile());
                    userEnergy.setUserName(userData.getData().getUserName());
                    userEnergy.setNickName(userData.getData().getNickName());
                    userEnergy.setActivationTime(LocalDateTime.now());
                    userEnergy.setTotalEnergyValue(0L);
                    userEnergy.setTotalCarbonValue(0L);
                    userEnergy.setActivationSource(EnergyActivationSourceEnum.QUERY.getCode());
                    userEnergyRepository.saveEntity(userEnergy);
                }
                var userInfoData = userData.getData();
                result.setAvatar(userInfoData.getAvatar());
                result.setUserId(userInfoData.getID());
                result.setMobile(userInfoData.getMobile());
                result.setNickName(userInfoData.getNickName());
                result.setUserName(userInfoData.getUserName());
                if(userEnergy != null){
                    result.setTotalEnergyValue(userEnergy.getTotalEnergyValue());
                    result.setTotalCarbonValue(userEnergy.getTotalCarbonValue());
                    result.setRemainingEnergyValue(userEnergy.getRemainingEnergyValue());
                    //计算激活时长
                    if(userEnergy.getActivationTime() != null){
                        ZonedDateTime zonedDateTime = userEnergy.getActivationTime().atZone(ZoneId.systemDefault());
                        Instant instant = zonedDateTime.toInstant();
                        Instant now = Instant.now();
                        Duration duration = Duration.between(instant, now);
                        long days = duration.toDays();
                        result.setTotalDay(days+1);
                    }
                }
            } finally {
                redisUtils.releaseLock(lockKey);
            }
        }else{
            throw new BizException(0, "操作频繁，稍后再试");
        }


        return result;
    }

    /**
     * 查询绿能配置信息
     */
    public GetGreenEnergyConfigResponse getGreenEnergyConfig(BaseUserIdRequest request){
        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = energyConfigRepository.queryOne(baseConfigWhere);
        if(baseConfig != null){
            return ModelConverterUtil.toVo(baseConfig, GetGreenEnergyConfigResponse.class);
        }
        throw new BizException(0, "未查询到基础配置");
    }


    /**
     * 查询绿能清零提示（首页/明细页）
     * 从后台设置的提示起始时间开始展示，展示值为实时动态计算的待清零绿能值
     */
    public GetClearTipResponse getClearTip(BaseUserIdRequest request){
        GetClearTipResponse result = new GetClearTipResponse();
        result.setShowTip(false);
        result.setPreClearEnergy(0L);

        EnergyClearRuleModel rule = energyClearService.getClearRule(request.getMallID());
        if(rule == null || !Boolean.TRUE.equals(rule.getEnabled())){
            return result;
        }
        if(rule.getClearMonth() == null || rule.getClearDay() == null
                || rule.getEnergyEndMonth() == null || rule.getEnergyEndDay() == null){
            return result;
        }

        LocalDateTime now = LocalDateTime.now();

        // 推算清零发生的年份：当年清零日<b>已过</b>（严格晚于）才取下一年。
        // 必须用 isAfter 而非 !isBefore：清零执行任务在清零日当天用 today.getYear() 作为 clearYear，
        // 清零日当天仍归属本年度清零周期；若此处 !isBefore（含等于）在清零日零点就切次年，
        // 会比执行侧早一天错位，导致 C 端在清零日当天去查尚未生成的次年台账。
        int clearYear = now.getYear();
        // 注意：此处的 thisYearClearDateTime 仅用于「当年清零日是否已过」的判定基准，判定后即失效；
        // 下方提示起点锚定必须用 clearDateTimeOf(clearYear, rule) 按更新后的 clearYear 重新构造。
        LocalDateTime thisYearClearDateTime = clearDateTimeOf(clearYear, rule);
        if(now.isAfter(thisYearClearDateTime)){
            clearYear = clearYear + 1;
        }

        // 提示起始时间控制：tipStartTime 为保存清零规则时自动计算的派生值（最早一次提醒时刻），未到该起点则不展示；
        // 无提醒配置时 tipStartTime 为空，则不做起点限制，直接展示实时待清零值。
        // 注意：tipStartTime 是保存规则时的静态值，其中的「年」会随时间推移过期，
        // 因此这里只取其「月日时分秒」，并按本次推算出的 clearYear 重新锚定到当前清零周期，避免跨年后条件恒成立。
        if(StringUtils.isNotBlank(rule.getTipStartTime())){
            LocalDateTime tipStart = resolveTipStartForClearYear(rule.getTipStartTime(), clearDateTimeOf(clearYear, rule));
            if(tipStart != null && now.isBefore(tipStart)){
                return result;
            }
        }

        String[] dates = energyClearService.resolveClearDates(rule, clearYear);
        // 复用定时任务生成的台账基线做增量叠加，避免每次实时查询全表重算
        long preClearEnergy = energyClearService.calculatePreClearEnergyByRecord(
                request.getMallID(), request.getUserId(), clearYear, dates[0], dates[1]);

        // 无待清零绿能(<=0)时不展示提示
        if(preClearEnergy <= 0){
            return result;
        }

        result.setShowTip(true);
        result.setPreClearEnergy(preClearEnergy);
        result.setClearDate(dates[1]);
        result.setTipText(String.format("您有 %d 绿能将于 %s 清零，请尽快使用", preClearEnergy, dates[1]));
        return result;
    }

    /**
     * 取指定年份的清零时刻（当年 clearMonth-clearDay 零点）。
     * <p>
     * 对历史脏配置（如 2 月 29 日落在平年）做退化兜底：取该月最后一天零点，
     * 避免 {@code LocalDateTime.of} 抛 {@code DateTimeException} 导致 C 端接口直接报错。
     */
    private LocalDateTime clearDateTimeOf(int clearYear, EnergyClearRuleModel rule){
        try{
            return LocalDateTime.of(clearYear, rule.getClearMonth(), rule.getClearDay(), 0, 0, 0);
        }catch (Exception ex){
            LocalDate lastDay = LocalDate.of(clearYear, rule.getClearMonth(), 1)
                    .with(TemporalAdjusters.lastDayOfMonth());
            return LocalDateTime.of(lastDay, LocalTime.MIN);
        }
    }

    /**
     * 将静态保存的提示起始时间(tipStartTime)重新锚定到本次清零周期。
     * <p>
     * tipStartTime 由后台保存规则时派生（形如 yyyy-MM-dd HH:mm:ss），其中的年份会随时间推移失效：
     * 例如保存于 2025 年、起点为 2025-12-01，到了 2026 年后 now 永远晚于该时刻，导致提示条件恒成立。
     * 因此此处只取其「月日时分秒」，按本次推算出的清零年份 clearYear 重新构造：
     * <ul>
     *   <li>若起点月日 <= 清零日月日：起点与清零日处于同一年，取 clearYear；</li>
     *   <li>若起点月日 > 清零日月日：说明提示窗口跨年（如起点 12-01、清零日 01-01），取 clearYear-1。</li>
     * </ul>
     *
     * @param tipStartTimeStr 库中保存的提示起点字符串
     * @param clearDateTime   本次推算出的清零时刻
     * @return 重新锚定后的提示起点；解析失败返回 null（表示不做起点限制）
     */
    private LocalDateTime resolveTipStartForClearYear(String tipStartTimeStr, LocalDateTime clearDateTime){
        LocalDateTime rawTipStart;
        try{
            rawTipStart = LocalDateTime.parse(tipStartTimeStr, DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }catch (Exception ex){
            // 脏数据：不以起点限制展示，交由待清零值本身决定是否提示
            return null;
        }

        MonthDay tipMonthDay = MonthDay.of(rawTipStart.getMonthValue(), rawTipStart.getDayOfMonth());
        MonthDay clearMonthDay = MonthDay.of(clearDateTime.getMonthValue(), clearDateTime.getDayOfMonth());
        // 起点月日晚于清零日月日 => 提示窗口跨年，起点应落在清零年的上一年
        int tipYear = tipMonthDay.isAfter(clearMonthDay) ? clearDateTime.getYear() - 1 : clearDateTime.getYear();

        try{
            return LocalDateTime.of(tipYear, rawTipStart.getMonthValue(), rawTipStart.getDayOfMonth(),
                    rawTipStart.getHour(), rawTipStart.getMinute(), rawTipStart.getSecond());
        }catch (Exception ex){
            // 2/29 落在平年等非法组合：退化为该月最后一天
            LocalDate lastDay = LocalDate.of(tipYear, rawTipStart.getMonthValue(), 1)
                    .with(TemporalAdjusters.lastDayOfMonth());
            return LocalDateTime.of(lastDay, rawTipStart.toLocalTime());
        }
    }

    /**
     * 对外第三方查询用户实时待清零绿能值
     * 支持按 userId 或 mobile 查询用户
     */
    public GetPreClearEnergyResponse getPreClearEnergyForThirdParty(GetPreClearEnergyRequest request){
        Long userId = request.getUserId();
        // 未传 userId 时通过手机号换取
        if(userId == null || userId <= 0){
            if(StringUtils.isBlank(request.getMobile())){
                throw new BizException(0, "mobile 与 userId 至少提供一个");
            }
            var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), request.getMobile(), 0));
            if(userData.getCode() != 1 || userData.getData() == null){
                throw new BizException(0, "未查询到用户信息");
            }
            userId = userData.getData().getID();
        }

        GetPreClearEnergyResponse result = new GetPreClearEnergyResponse();
        result.setUserId(userId);
        result.setHasPreClearEnergy(false);
        result.setPreClearEnergy(0L);

        EnergyClearRuleModel rule = energyClearService.getClearRule(request.getMallID());
        if(rule == null || !Boolean.TRUE.equals(rule.getEnabled())
                || rule.getClearMonth() == null || rule.getClearDay() == null
                || rule.getEnergyEndMonth() == null || rule.getEnergyEndDay() == null){
            return result;
        }

        // 推算清零发生的年份：当年清零日<b>已过</b>（严格晚于）才取下一年，口径与执行侧 resolveClearYear 一致，
        // 清零日当天仍归属本年度；用 isAfter 而非 !isBefore，避免清零日零点即切次年、比执行侧早一天错位。
        // 起点控制同 getClearTip：未到 tipStart 前不返回待清零值（见下方 tipStart 闸）。
        LocalDateTime now = LocalDateTime.now();
        int clearYear = now.getYear();
        if(now.isAfter(clearDateTimeOf(clearYear, rule))){
            clearYear = clearYear + 1;
        }

        // 提示起始时间控制：与 getClearTip 保持一致，未到 tipStart 起点则视为无待清零绿能返回默认值。
        // tipStart 为保存规则时派生的静态值，其中的年份会过期，故只取「月日时分秒」按本次 clearYear 重新锚定。
        // 无提醒配置(tipStartTime 为空)时不做起点限制，直接返回实时待清零值。
        if(StringUtils.isNotBlank(rule.getTipStartTime())){
            LocalDateTime tipStart = resolveTipStartForClearYear(rule.getTipStartTime(), clearDateTimeOf(clearYear, rule));
            if(tipStart != null && now.isBefore(tipStart)){
                return result;
            }
        }

        String[] dates = energyClearService.resolveClearDates(rule, clearYear);
        // 复用定时任务生成的台账基线做增量叠加，避免每次实时查询全表重算
        long preClearEnergy = energyClearService.calculatePreClearEnergyByRecord(
                request.getMallID(), userId, clearYear, dates[0], dates[1]);

        result.setHasPreClearEnergy(preClearEnergy > 0);
        result.setPreClearEnergy(preClearEnergy);
        result.setClearDate(dates[1]);
        return result;
    }

    /**
     * 查询绿能树苗配置信息
     */
    public GetEnergyTreeConfigResponse getEnergyTreeConfig(BaseUserIdRequest request){
        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = energyConfigRepository.queryOne(baseConfigWhere);
        if(baseConfig != null){
            return ModelConverterUtil.toVo(baseConfig, GetEnergyTreeConfigResponse.class);
        }
        throw new BizException(0, "未查询到基础配置");
    }

    /**
     * 待领取能量
     */
    public List<GetAvailableEnergyResponse> getAvailableEnergy(BaseUserIdRequest request){
        Criteria taskProgressWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId())
                .and("RewardResult").is(TaskRewardResultEnum.WAIT_RECEIVE.getCode());//待领取
        var taskProgressList = taskProgressRepository.query(taskProgressWhere);
        if(!CollectionUtils.isEmpty(taskProgressList)){
            List<GetAvailableEnergyResponse> result = new ArrayList<>();
            List<HJTaskProgress> expiredList = new ArrayList<>();
            LocalDateTime nowTime = LocalDateTime.now();
            for (HJTaskProgress taskProgress : taskProgressList) {
                if(taskProgress.getExpirationTime() != null && taskProgress.getExpirationTime().isBefore(nowTime)){
                    //已过期
                    HJTaskProgress dbTaskProgress = taskProgress.CreateEntity();
                    dbTaskProgress.setRewardResult(TaskRewardResultEnum.EXPIRED.getCode());
                    dbTaskProgress.setStatusUpdateTime(nowTime);
                    expiredList.add(dbTaskProgress);
                    continue;
                }
                GetAvailableEnergyResponse data = ModelConverterUtil.toVo(taskProgress, GetAvailableEnergyResponse.class);
                data.setSystemTime(nowTime);
                result.add(data);
            }
            if(!CollectionUtils.isEmpty(expiredList)){
                taskProgressRepository.saveEntities(expiredList, expiredList.size());
            }
            return result;
        }
        return new ArrayList<>();
    }

    /**
     * 领取能量
     */
    public ReceiveEnergyResponse receiveEnergy(ReceiveEnergyRequest request){

        ReceiveEnergyResponse response = new ReceiveEnergyResponse();

        //todo 查询 周限额
        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = energyConfigRepository.queryOne(baseConfigWhere);
        if(baseConfig == null){
            throw new BizException(0, "未查询到基础配置");
        }

        var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), "", request.getUserId()));
        if (userData.getCode() != 1) {
            throw new BizException(userData.getCode(), userData.getMessage());
        }

        //todo 绿能黑名单 功能，非会员不可用 绿能
        var mallCardData = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), request.getUserId()));
        if (mallCardData.getCode() != 1) {
            throw new BizException(mallCardData.getCode(), mallCardData.getMessage());
        }

        //todo 防并发  用户领取 加锁  验证是否已领取；领取状态，待领取；
        var userInfoData = userData.getData();
        if(request.getReceiveAll() == null || !request.getReceiveAll()){
            if(StringUtils.isEmpty(request.getRecordNo())){
                throw new BizException(-2, "参数异常");
            }
            String redisKey = String.format("HJ_Energy_Receive:%d_%s_%s", request.getMallID(), request.getUserId(),request.getRecordNo());
            if(!redisTemplate.getLock(redisKey, request.getRecordNo(), 3000L)){
                throw new BizException(0, "请勿频繁操作");
            }

            try{
                Criteria taskProgressWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId()).and("RecordNo").is(request.getRecordNo());
                var taskProgress = taskProgressRepository.queryOne(taskProgressWhere);
                if(taskProgress == null){
                    throw new BizException(0, "未查到待领取任务");
                }
                if(!taskProgress.getRewardResult().equals(TaskRewardResultEnum.WAIT_RECEIVE.getCode())){
                    throw new BizException(0, "当前任务领取状态异常");
                }
                LocalDateTime nowTime = LocalDateTime.now();
                if(taskProgress.getExpirationTime() != null && taskProgress.getExpirationTime().isBefore(nowTime)){
                    //已过期
                    HJTaskProgress dbTaskProgress = taskProgress.CreateEntity();
                    dbTaskProgress.setRewardResult(TaskRewardResultEnum.EXPIRED.getCode());
                    dbTaskProgress.setStatusUpdateTime(nowTime);
                    taskProgressRepository.saveEntity(dbTaskProgress);
                    throw new BizException(0, "该能量值已过期，领取失败");
                }

                //todo 领取能量 update绿能账户 update任务进度表 add绿能明细
                userEnergyRepository.modifyGreenEnergy(request.getMallID(), request.getUserId(), taskProgress.getEnergyValue(),
                        userInfoData.getUserName(), userInfoData.getNickName());

                HJTaskProgress dbTaskProgress = taskProgress.CreateEntity();
                dbTaskProgress.setRewardResult(TaskRewardResultEnum.RECEIVED.getCode());
                dbTaskProgress.setStatusUpdateTime(nowTime);
                taskProgressRepository.saveEntity(dbTaskProgress);

                HJGreenEnergyDetail energyDetail = HJGreenEnergyDetail.CreateEntity(HJGreenEnergyDetail.class);
                energyDetail.setMallid(request.getMallID());
                energyDetail.setUserId(userInfoData.getID());
                energyDetail.setMobile(userInfoData.getMobile());
                energyDetail.setTaskNo(taskProgress.getTaskNo());
                energyDetail.setTaskRecordNo(taskProgress.getRecordNo());
                energyDetail.setTaskRecordTime(taskProgress.getCreateTime());
                energyDetail.setTaskName(taskProgress.getTaskName());
                energyDetail.setTaskIcon(taskProgress.getTaskIcon());
                var energyNo = autoIncrementedStringRepository.
                        getNextCode("111", 100000, HJGreenEnergyDetail.class.getName(), "EnergyNo", 0L, "000000");
                energyDetail.setEnergyNo(energyNo);
                energyDetail.setEnergyValue(taskProgress.getEnergyValue());
                energyDetail.setTaskClassification(taskProgress.getTaskClassification());
                energyDetail.setTaskForm(taskProgress.getTaskForm());
                energyDetail.setCollectTime(LocalDateTime.now());
                energyDetailRepository.saveEntity(energyDetail);

                boolean hasPop = checkUserEnergyUnlockSapling(userInfoData, baseConfig);
                response.setHasPop(hasPop);
                response.setEnergyMessage(String.format("共收取 %d 绿色能量", taskProgress.getEnergyValue()));
                return response;
            }finally {
                redisTemplate.remove(redisKey);
            }

        }

        String redisKeyReceive = String.format("HJ_Energy_Receive:%d_%s", request.getMallID(), request.getUserId());
        if(!redisTemplate.getLock(redisKeyReceive, request.getUserId(), 3000L)){
            throw new BizException(0, "请勿频繁操作");
        }

        try{
            //todo 待领取能量
            Criteria taskProgressWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId())
                    .and("RewardResult").is(TaskRewardResultEnum.WAIT_RECEIVE.getCode());//待领取
            var taskProgressList = taskProgressRepository.query(taskProgressWhere);
            if(!CollectionUtils.isEmpty(taskProgressList)){
                List<HJTaskProgress> taskList = new ArrayList<>();
                List<HJGreenEnergyDetail> energyDetailList = new ArrayList<>();

                LocalDateTime nowTime = LocalDateTime.now();
                for (HJTaskProgress taskProgress : taskProgressList) {

                    if(taskProgress.getExpirationTime() != null && taskProgress.getExpirationTime().isBefore(nowTime)){
                        //已过期
                        HJTaskProgress dbTaskProgress = taskProgress.CreateEntity();
                        dbTaskProgress.setRewardResult(TaskRewardResultEnum.EXPIRED.getCode());
                        dbTaskProgress.setStatusUpdateTime(nowTime);
                        taskList.add(dbTaskProgress);
                        continue;
                    }

                    //领取能量 update绿能账户 update任务进度表 add绿能明细
                    HJTaskProgress dbTaskProgress = taskProgress.CreateEntity();
                    dbTaskProgress.setRewardResult(TaskRewardResultEnum.RECEIVED.getCode());
                    dbTaskProgress.setStatusUpdateTime(nowTime);
                    taskList.add(dbTaskProgress);

                    HJGreenEnergyDetail energyDetail = HJGreenEnergyDetail.CreateEntity(HJGreenEnergyDetail.class);
                    energyDetail.setMallid(request.getMallID());
                    energyDetail.setUserId(userInfoData.getID());
                    energyDetail.setMobile(userInfoData.getMobile());
                    energyDetail.setTaskNo(taskProgress.getTaskNo());
                    energyDetail.setTaskRecordNo(taskProgress.getRecordNo());
                    energyDetail.setTaskRecordTime(taskProgress.getCreateTime());
                    energyDetail.setTaskName(taskProgress.getTaskName());
                    energyDetail.setTaskIcon(taskProgress.getTaskIcon());
                    var energyNo = autoIncrementedStringRepository.
                            getNextCode("111", 100000, HJGreenEnergyDetail.class.getName(), "EnergyNo", 0L, "000000");
                    energyDetail.setEnergyNo(energyNo);
                    energyDetail.setEnergyValue(taskProgress.getEnergyValue());
                    energyDetail.setTaskClassification(taskProgress.getTaskClassification());
                    energyDetail.setTaskForm(taskProgress.getTaskForm());
                    energyDetail.setCollectTime(LocalDateTime.now());

                    energyDetailList.add(energyDetail);

                }
                if(!CollectionUtils.isEmpty(taskList)){
                    taskProgressRepository.saveEntities(taskList, taskList.size());
                }
                long totalEnergy = 0;

                if(!CollectionUtils.isEmpty(energyDetailList)){
                    energyDetailRepository.saveEntities(energyDetailList, energyDetailList.size());

                    //收取能量，更新绿能账户
                    totalEnergy = energyDetailList.stream().mapToLong(HJGreenEnergyDetail::getEnergyValue).sum();
                    userEnergyRepository.modifyGreenEnergy(request.getMallID(), request.getUserId(), totalEnergy,
                            userInfoData.getUserName(), userInfoData.getNickName());
                }

                var expiredCount = taskList.stream().filter(x -> x.getRewardResult().equals(TaskRewardResultEnum.EXPIRED.getCode())).count();
                if(expiredCount > 0){
                    boolean hasPop = checkUserEnergyUnlockSapling(userInfoData, baseConfig);
                    response.setHasPop(hasPop);
                    response.setEnergyMessage(String.format("%d笔能量值已过期，领取失败",expiredCount));
                    return response;
                }
                if(!CollectionUtils.isEmpty(energyDetailList)){
                    boolean hasPop = checkUserEnergyUnlockSapling(userInfoData, baseConfig);
                    response.setHasPop(hasPop);
                    response.setEnergyMessage(String.format("共收取 %d 绿色能量", totalEnergy));
                    return response;
                }
                boolean hasPop = checkUserEnergyUnlockSapling(userInfoData, baseConfig);
                response.setHasPop(hasPop);
                response.setEnergyMessage("领取成功");
                return response;
            }

        }finally {
            redisTemplate.remove(redisKeyReceive);
        }

        throw new BizException(0, "未查询到待领取能量");
    }

    /**
     * 计算最新能量值，判断是否解锁树苗
     */
    private Boolean checkUserEnergyUnlockSapling(UserCModel userInfo, HJGreenEnergyConfig baseConfig){
        Boolean response = false;
        //查商场配置
        if(!CollectionUtils.isEmpty(baseConfig.getTreeSaplingModelList())){
                //查当前用户总能量
                HJUserEnergy userEnergy = userEnergyRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(userInfo.getMallID())
                        .and("UserId").is(userInfo.getID()), true);
                if(userEnergy != null){
                    //树苗
                    var saplingList =  baseConfig.getTreeSaplingModelList().stream().filter(model -> model.getSaplingEnergy() != null && model.getSaplingEnergy() > 0 && model.getSaplingEnergy() <= userEnergy.getTotalEnergyValue())
                            .collect(Collectors.toList());
                    if(!CollectionUtils.isEmpty(saplingList)){
                        for (TreeSaplingModel treeModel : saplingList) {
                            HJTreeSaplingRewardRecord rewardRecord = treeSaplingRewardRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(userInfo.getMallID())
                                    .and("UserID").is(userInfo.getID()).and("TreeNo").is(treeModel.getTreeNo()).and("TreeState").is(1));
                            if(rewardRecord == null) {
                                //树苗无奖励，增加记录，有弹框
                                response = true;
                                HJTreeSaplingRewardRecord dbRecord = HJTreeSaplingRewardRecord.CreateEntity(HJTreeSaplingRewardRecord.class);
                                var recordNo = autoIncrementedStringRepository.getNextCode("" + userInfo.getMallID(), userInfo.getMallID(), HJTreeSaplingRewardRecord.class.getName(), "RecordNo", 0L, "000000");
                                dbRecord.setRecordNo(recordNo);
                                dbRecord.setMallid(userInfo.getMallID());
                                dbRecord.setTreeNo(treeModel.getTreeNo());
                                dbRecord.setTreeName(treeModel.getTreeName());
                                dbRecord.setTreeImage(treeModel.getSaplingImage());
                                dbRecord.setUserID(userInfo.getID());
                                dbRecord.setType(treeModel.getRewardType());
                                dbRecord.setTitle(treeModel.getRewardTitle());
                                dbRecord.setSubTitle(treeModel.getRewardSubTitle());
                                dbRecord.setCount(1);
                                dbRecord.setStatus(0);
                                dbRecord.setRewardStatus(0);
                                dbRecord.setTreeState(1);
                                dbRecord.setTreeLevel(treeModel.getTreeLevel());
                                dbRecord.setLogs(new ArrayList<>());
                                //记录 奖励信息
                                treeSaplingRewardRepository.saveEntity(dbRecord);
                            }
                        }
                    }
                    //幼树
                    var youngList =  baseConfig.getTreeSaplingModelList().stream().filter(model -> model.getYoungTreeEnergy() != null && model.getYoungTreeEnergy() > 0 && model.getYoungTreeEnergy() <= userEnergy.getTotalEnergyValue())
                            .collect(Collectors.toList());
                    if(!CollectionUtils.isEmpty(youngList)){
                        for (TreeSaplingModel treeModel : youngList) {
                            HJTreeSaplingRewardRecord rewardRecord = treeSaplingRewardRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(userInfo.getMallID())
                                    .and("UserID").is(userInfo.getID()).and("TreeNo").is(treeModel.getTreeNo()).and("TreeState").is(2));
                            if(rewardRecord == null) {
                                //幼树无奖励，增加记录，有弹框
                                response = true;
                                HJTreeSaplingRewardRecord dbRecord = HJTreeSaplingRewardRecord.CreateEntity(HJTreeSaplingRewardRecord.class);
                                var recordNo = autoIncrementedStringRepository.getNextCode("" + userInfo.getMallID(), userInfo.getMallID(), HJTreeSaplingRewardRecord.class.getName(), "RecordNo", 0L, "000000");
                                dbRecord.setRecordNo(recordNo);
                                dbRecord.setMallid(userInfo.getMallID());
                                dbRecord.setTreeNo(treeModel.getTreeNo());
                                dbRecord.setTreeName(treeModel.getTreeName());
                                dbRecord.setTreeImage(treeModel.getYoungTreeImage());
                                dbRecord.setUserID(userInfo.getID());
                                dbRecord.setType(treeModel.getRewardType());
                                dbRecord.setTitle(treeModel.getRewardTitle());
                                dbRecord.setSubTitle(treeModel.getRewardSubTitle());
                                dbRecord.setCount(1);
                                dbRecord.setStatus(0);
                                dbRecord.setRewardStatus(0);
                                dbRecord.setTreeState(2);
                                dbRecord.setTreeLevel(treeModel.getTreeLevel());
                                dbRecord.setLogs(new ArrayList<>());
                                //记录 奖励信息
                                treeSaplingRewardRepository.saveEntity(dbRecord);
                            }
                        }
                    }
                    //大树
                    var waitRewardList = baseConfig.getTreeSaplingModelList().stream()
                            .filter(model -> model.getTreeEnergy() != null && model.getTreeEnergy() > 0 && model.getTreeEnergy() <= userEnergy.getTotalEnergyValue())
                            .collect(Collectors.toList());
                    for (TreeSaplingModel treeModel : waitRewardList) {
                        //查是否已领取
                        HJTreeSaplingRewardRecord rewardRecord = treeSaplingRewardRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(userInfo.getMallID())
                                .and("UserID").is(userInfo.getID()).and("TreeNo").is(treeModel.getTreeNo()).and("TreeState").is(3));
                        if(rewardRecord == null){
                            //未领取、发放奖励
                            response = true;

                           HJTreeSaplingRewardRecord dbRecord = HJTreeSaplingRewardRecord.CreateEntity(HJTreeSaplingRewardRecord.class);
                           var recordNo = autoIncrementedStringRepository.getNextCode(""+userInfo.getMallID(), userInfo.getMallID(), HJTreeSaplingRewardRecord.class.getName(), "RecordNo", 0L, "000000");
                           dbRecord.setRecordNo(recordNo);
                           dbRecord.setMallid(userInfo.getMallID());
                           dbRecord.setTreeNo(treeModel.getTreeNo());
                           dbRecord.setTreeName(treeModel.getTreeName());
                           dbRecord.setTreeImage(treeModel.getTreeImage());
                           dbRecord.setUserID(userInfo.getID());
                           dbRecord.setType(treeModel.getRewardType());
                           dbRecord.setTitle(treeModel.getRewardTitle());
                           dbRecord.setSubTitle(treeModel.getRewardSubTitle());
                           dbRecord.setCount(1);
                           dbRecord.setStatus(0);
                           dbRecord.setRewardStatus(0);
                           dbRecord.setTreeState(3);
                           dbRecord.setTreeLevel(treeModel.getTreeLevel());
                           dbRecord.setLogs(new ArrayList<>());

                            switch (treeModel.getRewardType()){
                                case 1:
                                    //发绿能 Reward green energy
                                    dbRecord.setEnergy(treeModel.getRewardEnergy());
                                    dbRecord.setRewardStatus(1);

                                    // update绿能账户
                                    userEnergyRepository.modifyGreenEnergy(userInfo.getMallID(), userInfo.getID(), treeModel.getRewardEnergy(),
                                            userInfo.getUserName(), userInfo.getNickName());

                                    // add绿能明细
                                    HJGreenEnergyDetail energyDetail = HJGreenEnergyDetail.CreateEntity(HJGreenEnergyDetail.class);
                                    energyDetail.setMallid(userInfo.getMallID());
                                    energyDetail.setUserId(userInfo.getID());
                                    energyDetail.setMobile(userInfo.getMobile());
                                    energyDetail.setTaskNo("9998"); //树苗奖励
                                    energyDetail.setTaskName(treeModel.getRewardTitle());
                                    var energyNo = autoIncrementedStringRepository.
                                            getNextCode("111", 100000, HJGreenEnergyDetail.class.getName(), "EnergyNo", 0L, "000000");
                                    energyDetail.setEnergyNo(energyNo);
                                    energyDetail.setEnergyValue(treeModel.getRewardEnergy());
                                    energyDetail.setTaskClassification(TaskClassificationEnum.ENERGY_REWARD.getCode());
                                    energyDetail.setTaskForm(TaskFormEnum.EnergyReward.getCode());
                                    energyDetail.setCollectTime(LocalDateTime.now());
                                    energyDetailRepository.saveEntity(energyDetail);
                                    break;
                                case 2:
                                    //发树苗，证书  reward certificate
                                    dbRecord.setRewardStatus(1);

                                    //HJExchangeDetail 兑换记录
                                    var exchangeNo = autoIncrementedStringRepository.
                                            getNextCode(""+DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), DateTimeUtil.yyyyMMddHHmmss), 100000, HJExchangeDetail.class.getName(), "ExchangeNo", 0L, "0000");
                                    HJExchangeDetail exchangeDetail = HJExchangeDetail.CreateEntity(HJExchangeDetail.class);
                                    exchangeDetail.setMallid(userInfo.getMallID());
                                    exchangeDetail.setExchangeNo(exchangeNo);
                                    exchangeDetail.setUserId(userInfo.getID());
                                    exchangeDetail.setMobile(userEnergy.getMobile());
                                    exchangeDetail.setExchangeTime(LocalDateTime.now());
                                    exchangeDetail.setExchangeType(ExchangeTypeEnum.SAPLING.getCode());
                                    exchangeDetail.setExchangeValue(1D);
                                    exchangeDetail.setEnergyValue(0);//绿能奖励树苗
                                    exchangeDetail.setExchangeContent(treeModel.getRewardTitle());//绿能奖励树苗
                                    exchangeDetail.setExchangeStatus(ExchangeDetailStatusEnum.SUCCESS.getCode());
                                    exchangeOrderRepository.saveEntity(exchangeDetail);
                                    break;
                                case 3:
                                    //发券  reward coupon
                                    //region 发券
                                    if(treeModel.getRewardCouponInfo() != null){
                                        String sendCouponMsg = "";
                                        var userCouponList = new ArrayList<SendCouponUserInfo>();
                                        var couponInfo = treeModel.getRewardCouponInfo();
                                        SendCouponUserInfo userCoupon = new SendCouponUserInfo();
                                        userCoupon.Mobile = userInfo.getMobile();
                                        userCoupon.PICMID = couponInfo.getPutID(); //券 投放ID
                                        userCoupon.UserID = userInfo.getID();
                                        userCoupon.TraceID = userInfo.getMallID() + "_" + treeModel.getTreeNo() + "_" +
                                                recordNo + "_" + userInfo.getID() + "_" + couponInfo.getPutID();
                                        userCoupon.BussinessID = userCoupon.TraceID;
                                        userCouponList.add(userCoupon);
                                        dbRecord.setRefID(userCoupon.TraceID);
                                        dbRecord.setName(couponInfo.getCouponName());
                                        dbRecord.setRuleID(couponInfo.getRuleID());

                                        List<SendCouponModel> sendCouponModels = new ArrayList<>();
                                        SendCouponRequest sendCouponRequest =new SendCouponRequest();
                                        sendCouponRequest.MallID = userInfo.getMallID();
                                        sendCouponRequest.ReceiveState = 1;
                                        sendCouponRequest.ChangeChannel = customChannelID;
                                        sendCouponRequest.IsAllSuccess = true;
                                        sendCouponRequest.ChangePlatform = 11;
                                        sendCouponRequest.UserList = userCouponList;
                                        try {
                                            var sendCoupon= clientCoupon.SendCoupon(sendCouponRequest);
                                            if(sendCoupon.getCode()!=1) {
                                                sendCouponMsg = sendCoupon.getMessage();
                                            }else if(sendCoupon.getData() == null)
                                            {
                                                sendCouponMsg = "券返回参数异常".concat(JSONArray.toJSON(sendCoupon).toString());
                                            }else{
                                                sendCouponModels.addAll(sendCoupon.getData());
                                            }
                                        }catch (Exception ex)
                                        {
                                            sendCouponMsg = ex.getMessage();
                                        }
                                        if(!CollectionUtils.isEmpty(sendCouponModels)){

                                            var datum = sendCouponModels.stream().filter(x -> x.TraceID.equals(dbRecord.getRefID())).findFirst().get();
                                            if(datum != null){
                                                dbRecord.setvCode(datum.VCode);
                                                dbRecord.setRewardStatus(1);
                                                if (datum.Code != 1) {
                                                    dbRecord.setRewardStatus(-1);
                                                    dbRecord.getLogs().add(new ConciseOperateLog(userInfo.getID(), "", LocalDateTime.now(), "奖励券发放失败".concat(datum.CodeMsg)));
                                                }else{
                                                    dbRecord.getLogs().add(new ConciseOperateLog(userInfo.getID(), "", LocalDateTime.now(), "奖励券发放成功"));
                                                }
                                            }else{
                                                dbRecord.setRewardStatus(-1);
                                                dbRecord.getLogs().add(new ConciseOperateLog(userInfo.getID(), "", LocalDateTime.now(), "奖励券发放失败".concat(sendCouponMsg)));
                                            }
                                        }
                                    }
                                    //endregion 发券

                                    break;
                            }
                            //记录 奖励信息
                            treeSaplingRewardRepository.saveEntity(dbRecord);
                        }
                    }
                }
        }
        return response;
    }


    /**
     * 弹框信息
     */
    public List<GetTreeSaplingPopResponse> getTreeSaplingPop(BaseUserIdRequest request){

        var pageInfo = treeSaplingRewardRepository.qryRecordListPage(request);
        if(pageInfo != null && !CollectionUtils.isEmpty(pageInfo.getData())){
            return pageInfo.getData();
        }
        return null;
    }

    /**
     * 弹框确认
     */
    public Boolean popConfirm(PopConfirmByIDRequest request){
        treeSaplingRewardRepository.modifyPopStatus(request);
        return true;
    }


    /**
     * 任务列表
     */
    public Pager<GetTaskListResponse> getTaskList(GetTaskListRequest request){
        request.setUserId(LoginUtil.getUserId());
        //要求查全部
        request.setPageIndex(0);
        //非会员 可查
        Pager<GetTaskListResponse> pageInfo = taskConfigRepository.qryTaskConfigListPage(request);

        if(request.getUserId() > 0 && request.getTaskClassification().equals(0) && !CollectionUtils.isEmpty(pageInfo.getData())){
            //查询用户 是否为联名会员
            var mallCard = getCurrUserCard(new BaseUserIdRequest() {{
                setMallID(request.getMallID());
                setUserId(request.getUserId());
            }}, false);
            if(mallCard != null && mallCard.getCardLevel() == 2){
                //等级2 联名会员
                pageInfo.getData().removeIf(taskProgress -> taskProgress.getTaskForm().equals(TaskFormEnum.UpgradeMembership.getCode()));
            }
        }
        for (GetTaskListResponse taskInfo : pageInfo.getData()) {
            taskInfo.setReceived(false);
            if(request.getUserId() > 0){
                if(taskInfo.getTaskForm().equals(TaskFormEnum.ScanCheckIn.getCode())){
                    if(!CollectionUtils.isEmpty(taskInfo.getCheckInPointList())){
                        List<String> checkIDs = taskInfo.getCheckInPointList().stream().filter(x -> x.getPointStatus().equals(TaskStatusEnum.NORMAL.getCode())).map(CheckInPointModelDto::getPointId).collect(Collectors.toList());

                        List<CheckInPointModelDto> checkInPointModelDtos = new ArrayList<>();

                        if(taskInfo.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
                            List<HJTaskProgress> taskProgressList = taskProgressRepository.getTaskProgressByCheckIDList(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), checkIDs, false, taskInfo.getTaskForm());

                            for (CheckInPointModelDto model : taskInfo.getCheckInPointList()) {
                                if(model.getPointStatus() == 1){
                                    var checkList = taskProgressList.stream().filter(x -> x.getAchievementValueDes().equals(model.getPointId())).collect(Collectors.toList());
                                    if(!CollectionUtils.isEmpty(checkList)){
                                        //已打卡
                                        model.setCheckIn(true);
                                    }
                                    checkInPointModelDtos.add(model);
                                }
                            }
                            long taskCount = checkInPointModelDtos.stream().filter(CheckInPointModelDto::isCheckIn).count();
                            //单次任务 //已达限额
                            if(taskCount == checkInPointModelDtos.size()){
                                taskInfo.setReceived(true);
                            }
                        }else if(taskInfo.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
                            List<HJTaskProgress> taskProgressList = taskProgressRepository.getTaskProgressByCheckIDList(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), checkIDs, true, taskInfo.getTaskForm());
                            for (CheckInPointModelDto model : taskInfo.getCheckInPointList()) {
                                if(model.getPointStatus() == 1){
                                    var checkList = taskProgressList.stream().filter(x -> x.getAchievementValueDes().equals(model.getPointId())).collect(Collectors.toList());
                                    if(!CollectionUtils.isEmpty(checkList)){
                                        //已打卡
                                        model.setCheckIn(true);
                                    }
                                    checkInPointModelDtos.add(model);
                                }
                            }
                            long taskCount = checkInPointModelDtos.stream().filter(CheckInPointModelDto::isCheckIn).count();
                            //已达限额
                            if(taskCount == checkInPointModelDtos.size()){
                                taskInfo.setReceived(true);
                            }
                            if(taskInfo.getTaskLimit() != null && taskCount > 0 && taskInfo.getTaskLimit() > 0){
                                if(taskCount >= taskInfo.getTaskLimit()){
                                    taskInfo.setReceived(true);
                                }
                            }
                        }
                        taskInfo.setCheckInPointList(checkInPointModelDtos);
                    }
                }else if(taskInfo.getTaskForm().equals(TaskFormEnum.TimedReading.getCode()) || taskInfo.getTaskForm().equals(TaskFormEnum.EventEntry.getCode())){
                    List<ExternalTaskInfoModelDto> infoModelDtoList = new ArrayList<>();
                    if(taskInfo.getTaskForm().equals(TaskFormEnum.TimedReading.getCode())){
                        infoModelDtoList.addAll(taskInfo.getPageInfoList());
                    }else if(taskInfo.getTaskForm().equals(TaskFormEnum.EventEntry.getCode())){
                        infoModelDtoList.addAll(taskInfo.getActivityInfoList());
                    }

                    if(!CollectionUtils.isEmpty(infoModelDtoList)){
                        List<String> refIDs = infoModelDtoList.stream().filter(x -> x.getStatus().equals(TaskStatusEnum.NORMAL.getCode())).map(x -> x.getId().toString()).collect(Collectors.toList());

                        List<ExternalTaskInfoModelDto> newInfoDtos = new ArrayList<>();

                        if(taskInfo.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
                            List<HJTaskProgress> taskProgressList = taskProgressRepository.getTaskProgressByAchievementValue(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), refIDs, false, taskInfo.getTaskForm());

                            for (ExternalTaskInfoModelDto model : infoModelDtoList) {
                                if(model.getStatus() == 1){
                                    var checkList = taskProgressList.stream().filter(x -> x.getAchievementValue().equals(model.getId().toString())).collect(Collectors.toList());
                                    if(!CollectionUtils.isEmpty(checkList)){
                                        model.setReceived(true);
                                    }
                                    newInfoDtos.add(model);
                                }
                            }
                            long taskCount = newInfoDtos.stream().filter(x -> x.getReceived() != null && x.getReceived()).count();

                            //单次任务 //已达限额
                            if(taskCount == newInfoDtos.size()){
                                taskInfo.setReceived(true);
                            }
                        }else if(taskInfo.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
                            List<HJTaskProgress> taskProgressList = taskProgressRepository.getTaskProgressByAchievementValue(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), refIDs, true, taskInfo.getTaskForm());
                            for (ExternalTaskInfoModelDto model : infoModelDtoList) {
                                if(model.getStatus() == 1){
                                    var checkList = taskProgressList.stream().filter(x -> x.getAchievementValue().equals(model.getId().toString())).collect(Collectors.toList());
                                    if(!CollectionUtils.isEmpty(checkList)){
                                        model.setReceived(true);
                                    }
                                    newInfoDtos.add(model);
                                }
                            }
                            long taskCount = newInfoDtos.stream().filter(x -> x.getReceived() != null && x.getReceived()).count();
                            //已达限额
                            if(taskCount == newInfoDtos.size()){
                                taskInfo.setReceived(true);
                            }
                            if(taskInfo.getTaskLimit() != null && taskCount > 0 && taskInfo.getTaskLimit() > 0){
                                if(taskCount >= taskInfo.getTaskLimit()){
                                    taskInfo.setReceived(true);
                                }
                            }
                        }
                    }
                }else{
                    //todo 查询是否超上限，超上限之后改为 已获得
                    if(taskInfo.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
                        //单次任务
                        long taskCount = taskProgressRepository.getCountByTaskNo(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), false, taskInfo.getTaskForm());
                        if(taskCount > 0){
                            taskInfo.setReceived(true);
                        }
                    }else if(taskInfo.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
                        //周期任务
                        if(taskInfo.getTaskLimit() != null && taskInfo.getTaskLimit() > 0){
                            long taskCount = taskProgressRepository.getCountByTaskNo(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), true, taskInfo.getTaskForm());
                            if(taskCount >= taskInfo.getTaskLimit()){
                                taskInfo.setReceived(true);
                            }
                        }

                        //todo 每周次数限制
                        if(taskInfo.getWeekLimit() != null && taskInfo.getWeekLimit() > 0){
                            long weekCount = taskProgressRepository.getWeekCountByTaskNo(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), taskInfo.getTaskForm());
                            if(weekCount >= taskInfo.getWeekLimit()){
                                taskInfo.setReceived(true);
                            }
                        }

                        //todo 消费任务 查询 任务每日上限绿能 ，校验
                        if(taskInfo.getTaskForm().equals(TaskFormEnum.GreenConsumption.getCode())){
                            if(taskInfo.getTaskEnergy() != null && taskInfo.getTaskEnergy() > 0){
                                long taskTotalEnergy = taskProgressRepository.getEnergyByTaskNo(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), true, taskInfo.getTaskForm());
                                if(taskTotalEnergy >= taskInfo.getTaskEnergy()){
                                    taskInfo.setReceived(true);
                                }
                            }
                        }
                    }
                }
            }
        }

        if(!CollectionUtils.isEmpty(pageInfo.getData())){
             List<GetTaskListResponse> data =  pageInfo.getData().stream()
                    .sorted(Comparator.comparing(GetTaskListResponse::getReceived))
                    .collect(Collectors.toList());
             pageInfo.setData(data);
        }

        return pageInfo;
    }

    /**
     * 消费任务列表
     */
    public GetConsumptionTaskResponse getConsumptionTaskList(BaseMallIDRequest request){
        Criteria taskConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("taskForm").is(TaskFormEnum.GreenConsumption.getCode())
                .and("TaskClassification").is(TaskClassificationEnum.GreenConsumption.getCode()).and("TaskStatus").is(TaskStatusEnum.NORMAL.getCode());
        var taskConfig = taskConfigRepository.queryOne(taskConfigWhere);
        if(taskConfig == null){
            return null;
        }
        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = energyConfigRepository.queryOne(baseConfigWhere);
        if(baseConfig == null){
            return null;
        }

        GetConsumptionTaskResponse response = new GetConsumptionTaskResponse();
        response.setListPromptText(taskConfig.getListPromptText());
        response.setId(taskConfig.getId());
        response.setShopInfoDtoList(new ArrayList<>());

        /* 积分商户和拍照商户都要返回 */
//        var shopList = new ArrayList<ShopInfo>();
//        if(baseConfig.getPhotoShopList() != null) {
//            shopList.addAll(baseConfig.getPhotoShopList());
//        }
//        if(baseConfig.getBonusShopList() != null) {
//            shopList.addAll(baseConfig.getBonusShopList());
//        }

        if(!CollectionUtils.isEmpty(baseConfig.getPhotoShopList())){
            List<Long> shopIDList = baseConfig.getPhotoShopList().stream().map(ShopInfo::getId).collect(Collectors.toList());
            var shopRes = mallServiceClient.GetShopListByIDs(new GetShopListByIDsRequest(request.getMallID(), shopIDList));
            if(shopRes.getCode() == 1 && shopRes.getData() != null){
                if (!CollectionUtils.isEmpty(shopRes.getData().ShopList)) {
                    List<GetConsumptionTaskResponse.ConsumptionShopInfoDto> shopInfoDtoList = new ArrayList<>();
                    shopRes.getData().ShopList.forEach(item -> {
                        var shopDto = new GetConsumptionTaskResponse.ConsumptionShopInfoDto();
                        shopDto.setShopID(item.ShopID);
                        shopDto.setName(item.Name);
                        shopDto.setFloorID(item.FloorID);
                        shopDto.setFloorName(item.FloorName);
                        shopDto.setDoorNo(item.DoorNo);
                        shopDto.setCommercialTypeID(item.CommercialTypeID);
                        shopDto.setCommercialTypeName(item.CommercialTypeName);
                        shopDto.setLogo(item.Logo);
                        shopDto.setHasPointShop(false);
                        shopInfoDtoList.add(shopDto);
                    });
                    response.getShopInfoDtoList().addAll(shopInfoDtoList);
                }
            }
        }

        if(!CollectionUtils.isEmpty(baseConfig.getBonusShopList())){
            List<Long> shopIDList = baseConfig.getBonusShopList().stream().map(ShopInfo::getId).collect(Collectors.toList());
            var shopRes = mallServiceClient.GetShopListByIDs(new GetShopListByIDsRequest(request.getMallID(), shopIDList));
            if(shopRes.getCode() == 1 && shopRes.getData() != null){
                if (!CollectionUtils.isEmpty(shopRes.getData().ShopList)) {
                    List<GetConsumptionTaskResponse.ConsumptionShopInfoDto> shopInfoDtoList = new ArrayList<>();
                    shopRes.getData().ShopList.forEach(item -> {
                        var shopDto = new GetConsumptionTaskResponse.ConsumptionShopInfoDto();
                        shopDto.setShopID(item.ShopID);
                        shopDto.setName(item.Name);
                        shopDto.setFloorID(item.FloorID);
                        shopDto.setFloorName(item.FloorName);
                        shopDto.setDoorNo(item.DoorNo);
                        shopDto.setCommercialTypeID(item.CommercialTypeID);
                        shopDto.setCommercialTypeName(item.CommercialTypeName);
                        shopDto.setLogo(item.Logo);
                        shopDto.setHasPointShop(true);
                        shopInfoDtoList.add(shopDto);
                    });
                    response.getShopInfoDtoList().addAll(shopInfoDtoList);
                }
            }
        }

        return response;

    }

    /**
     * 绿能排行榜
     */
    public Pager<GetEnergyRankResponse> getEnergyRankList(GetEnergyRankListRequest request){
        request.setUserId(LoginUtil.getUserId());

        Pager<GetEnergyRankResponse> pageInfo = userEnergyRepository.qryUserEnergyListPage(request);

        if(pageInfo != null && !CollectionUtils.isEmpty(pageInfo.getData())){
            // 将列表中的索引赋值给 rank 字段
            List<GetEnergyRankResponse> rankedUsers = IntStream.range(0, pageInfo.getData().size())
                    .mapToObj(i -> {
                        GetEnergyRankResponse student = pageInfo.getData().get(i);
                        student.setRank((request.getPageIndex() - 1 ) * request.getPageSize() + i + 1); // 或者 i，如果你希望 rank 从 0 开始
                        return student;
                    })
                    .collect(Collectors.toList());
            pageInfo.setData(rankedUsers);
        }

        return pageInfo;
    }

    /**
     * 我的排名
     */
    public GetEnergyRankResponse getMyEnergyRank(GetMyEnergyRankRequest request){
        if(request.getUserId() <= 0){
            throw new BizException(-2, "参数异常");
        }
        var response = userEnergyRepository.getUserRankOrOffice(request.getMallID(), request.getUserId(), request.isOfficeMember());
        if(response == null){
            return null;
        }
        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = energyConfigRepository.queryOne(baseConfigWhere);
        if(baseConfig != null){
            response.setRankDes(baseConfig.getRankDes());
        }

        return response;
    }


    /**
     * 活动攻略
     */
    public String getActivityGuide(BaseMallIDRequest request){
        var config = energyConfigRepository.queryOneByMallId(request.getMallID());
        if(config == null){
            throw new BizException(0, "未查询到相关配置");
        }
        return config.getActivityGuide();
    }

    /**
     * 减碳列表
     */
    public GetCarbonResponse getCarbonList(GetEnergyRankListRequest request){
        request.setUserId(LoginUtil.getUserId());
        if(request.getUserId() <= 0){
            throw new BizException(-2, "参数异常");
        }
        var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), "", request.getUserId()));
        if (userData.getCode() != 1) {
            throw new BizException(userData.getCode(), userData.getMessage());
        }

        //todo 防止异常创建 绿能账户
        String lockKey = String.format("HJ_Energy_User_Lock:%d_%d", request.getMallID(), request.getUserId());
        if (redisUtils.getLock(lockKey, 1, 3000L)) {
            try {
                HJUserEnergy userEnergy = userEnergyRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId()), true);
                if(userEnergy == null){
                    userEnergy = HJUserEnergy.CreateEntity(HJUserEnergy.class);
                    userEnergy.setMallid(request.getMallID());
                    userEnergy.setUserId(userData.getData().getID());
                    userEnergy.setMobile(userData.getData().getMobile());
                    userEnergy.setUserName(userData.getData().getUserName());
                    userEnergy.setNickName(userData.getData().getNickName());
                    userEnergy.setActivationTime(LocalDateTime.now());
                    userEnergy.setTotalEnergyValue(0L);
                    userEnergy.setTotalCarbonValue(0L);
                    userEnergy.setActivationSource(EnergyActivationSourceEnum.QUERY.getCode());
                    userEnergyRepository.saveEntity(userEnergy);
                }
                Pager<GetCarbonResponse.CarbonDetailModel> pageInfo = carbonDetailRepository.qryUserCarbonListPage(request);

                var result = new GetCarbonResponse();
                result.setTotalCarbonValue(userEnergy.getTotalCarbonValue());
                if(pageInfo != null && pageInfo.getData() != null){
                    result.setCarbonDetailModelList(pageInfo.getData());
                }
                return result;

            } finally {
                redisUtils.releaseLock(lockKey);
            }
        }

        throw new BizException(0, "操作频繁，稍后再试");

    }

    /**
     * 绿能明细列表
     */
    public GetUserEnergyResponse getUserEnergyList(GetEnergyRankListRequest request){
        request.setUserId(LoginUtil.getUserId());

        if(request.getUserId() <= 0){
            throw new BizException(-2, "参数异常");
        }
        var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), "", request.getUserId()));
        if (userData.getCode() != 1) {
            throw new BizException(userData.getCode(), userData.getMessage());
        }
        var result = new GetUserEnergyResponse();

        //todo 防止异常创建 绿能账户
        String lockKey = String.format("HJ_Energy_User_Lock:%d_%d", request.getMallID(), request.getUserId());
        if (redisUtils.getLock(lockKey, 1, 3000L)) {
            try {
                HJUserEnergy userEnergy = userEnergyRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId()),true);
                if(userEnergy == null){
                    userEnergy = HJUserEnergy.CreateEntity(HJUserEnergy.class);
                    userEnergy.setMallid(request.getMallID());
                    userEnergy.setUserId(userData.getData().getID());
                    userEnergy.setMobile(userData.getData().getMobile());
                    userEnergy.setUserName(userData.getData().getUserName());
                    userEnergy.setNickName(userData.getData().getNickName());
                    userEnergy.setActivationTime(LocalDateTime.now());
                    userEnergy.setTotalEnergyValue(0L);
                    userEnergy.setTotalCarbonValue(0L);
                    userEnergy.setActivationSource(EnergyActivationSourceEnum.QUERY.getCode());
                    userEnergyRepository.saveEntity(userEnergy);
                }
                result.setTotalEnergyValue(userEnergy.getTotalEnergyValue());
            } finally {
                redisUtils.releaseLock(lockKey);
            }
        }else{
            throw new BizException(0, "操作频繁，稍后再试");
        }


        Pager<GetUserEnergyResponse.UserEnergyModel> pageInfo = energyDetailRepository.qryUserEnergyListPage(request);

        result.setTotalCount(pageInfo.getTotalCount());
        if(request.getType() == 2){
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId()).and("EnergyValue").lt(0);
            long totalValue =  energyDetailRepository.sum(criteria, "EnergyValue", HJGreenEnergyDetail::getEnergyValue, "UserId").longValue();
            result.setTotalDisburseEnergyValue(totalValue);
        }
        if(pageInfo != null && pageInfo.getData() != null){
            result.setUserEnergyModelList(pageInfo.getData());
        }
        return result;
    }


    /**
     * 绿能明细列表
     */
    public GetUserEnergyDetailResponse getUserEnergyDetail(IdRequest request){

        Criteria where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        HJGreenEnergyDetail energyDetail = energyDetailRepository.queryOne(where);

        if(energyDetail != null){
            return ModelConverterUtil.toVo(energyDetail, GetUserEnergyDetailResponse.class);
        }
        throw new BizException(0, "未查询到绿能明细");

    }

    /**
     * 兑换树苗
     */
    public Boolean exchangeSapling(ExchangeSaplingRequest request){
        var config = energyConfigRepository.queryOneByMallId(request.getMallID());
        if(config == null || config.getSaplingRedemption() == null){
            throw new BizException(0, "未查询到相关配置");
        }
        //todo 防并发
        String redisKey = String.format("HJ_Energy_ExchangeSapling:%d_%s", request.getMallID(), request.getUserId());
        if(!redisTemplate.getLock(redisKey, request.getUserId(), 3000L)){
            throw new BizException(0, "请勿频繁操作");
        }

        try{

            HJUserEnergy userEnergy = userEnergyRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId()), true);
            if(userEnergy != null && userEnergy.getRemainingEnergyValue() >= config.getSaplingRedemption()){
                //HJUserEnergy 绿能账户
                boolean isUpdate = userEnergyRepository.modifyGreenEnergyAndExchangeValue(userEnergy.getId(), -config.getSaplingRedemption(), null, 1, null);
                if(isUpdate){
                    //HJExchangeDetail 兑换记录
                    var exchangeNo = autoIncrementedStringRepository.
                            getNextCode(""+DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), DateTimeUtil.yyyyMMddHHmmss), 100000, HJExchangeDetail.class.getName(), "ExchangeNo", 0L, "0000");
                    HJExchangeDetail exchangeDetail = HJExchangeDetail.CreateEntity(HJExchangeDetail.class);
                    exchangeDetail.setMallid(request.getMallID());
                    exchangeDetail.setExchangeNo(exchangeNo);
                    exchangeDetail.setUserId(request.getUserId());
                    exchangeDetail.setMobile(userEnergy.getMobile());
                    exchangeDetail.setExchangeTime(LocalDateTime.now());
                    exchangeDetail.setExchangeType(ExchangeTypeEnum.SAPLING.getCode());
                    exchangeDetail.setExchangeValue(1D);
                    exchangeDetail.setEnergyValue(-config.getSaplingRedemption());
                    exchangeDetail.setExchangeContent("树苗");
                    exchangeDetail.setExchangeStatus(ExchangeDetailStatusEnum.SUCCESS.getCode());
                    exchangeOrderRepository.saveEntity(exchangeDetail);

                    //HJGreenEnergyDetail 绿能明细
                    HJGreenEnergyDetail energyDetail = HJGreenEnergyDetail.CreateEntity(HJGreenEnergyDetail.class);
                    energyDetail.setMallid(request.getMallID());
                    energyDetail.setUserId(userEnergy.getUserId());
                    energyDetail.setMobile(userEnergy.getMobile());
                    energyDetail.setTaskNo("10000");
                    energyDetail.setTaskName(ExchangeTypeEnum.SAPLING.getDesc());
                    energyDetail.setTaskForm(TaskFormEnum.EXCHANGE.getCode());
                    energyDetail.setTaskClassification(TaskClassificationEnum.EXCHANGE.getCode());
                    energyDetail.setExchangeType(ExchangeTypeEnum.SAPLING.getCode());
                    energyDetail.setRefID(exchangeNo);
                    var energyNo = autoIncrementedStringRepository.
                            getNextCode("111", 100000, HJGreenEnergyDetail.class.getName(), "EnergyNo", 0L, "000000");
                    energyDetail.setEnergyNo(energyNo);
                    energyDetail.setEnergyValue(-config.getSaplingRedemption());
                    energyDetail.setCollectTime(LocalDateTime.now());

                    energyDetailRepository.saveEntity(energyDetail);

                    return true;
                }
            }
            throw new BizException(0, "兑换失败");
        }finally {
            redisTemplate.remove(redisKey);
        }

    }

    /**
     * 兑换明细列表
     */
    public GetExchangeInfoResponse getExchangeList(GetEnergyRankListRequest request){
        request.setUserId(LoginUtil.getUserId());

        if(request.getUserId() <= 0){
            throw new BizException(-2, "参数异常");
        }

        Pager<GetExchangeInfoResponse.ExchangeOrderModel> pageInfo = exchangeOrderRepository.qryExchangeListPage(request);

        var result = new GetExchangeInfoResponse();
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId()).and("ExchangeType").is(request.getExchangeType());
        long totalCount = exchangeOrderRepository.count(criteria);

        long totalEnergy = exchangeOrderRepository.sum(criteria, "EnergyValue", HJExchangeDetail::getEnergyValue, "UserId").longValue();

        if(request.getExchangeType().equals(ExchangeTypeEnum.BONUS.getCode())){
            double totalBonus =  exchangeOrderRepository.sum(criteria, "ExchangeValue", HJExchangeDetail::getExchangeValue, "UserId");
            result.setTotalBonus(totalBonus);
        }else if(request.getExchangeType().equals(ExchangeTypeEnum.CARBON.getCode())){
            double totalCarbon = exchangeOrderRepository.sum(criteria, "ExchangeValue", HJExchangeDetail::getExchangeValue, "UserId");
            result.setTotalCarbon(totalCarbon);
        }else if(request.getExchangeType().equals(ExchangeTypeEnum.FUND.getCode())){
            double totalFund = exchangeOrderRepository.sum(criteria, "ExchangeValue", HJExchangeDetail::getExchangeValue, "UserId");
            result.setTotalFund(totalFund);
        }

        result.setTotalCount(totalCount);
        result.setTotalEnergyValue(Math.abs(totalEnergy));
        if(pageInfo != null && pageInfo.getData() != null){
            result.setExchangeOrderModelList(pageInfo.getData());
        }
        return result;
    }

    /**
     * 邀请好友记录
     */
    public Pager<GetUserInviteResponse> getInviteList(GetEnergyRankListRequest request){
        request.setUserId(LoginUtil.getUserId());

        return taskProgressRepository.qryUserInviteListPage(request);
    }

    /**
     * 兑换积分
     */
    public Long exchangeBonus(ExchangeSaplingRequest request){
        if(request.getEnergyValue() <= 0){
            throw new BizException(-2, "参数异常");
        }
        //todo 防并发
        String redisKey = String.format("HJ_Energy_ExchangeBonus:%d_%s", request.getMallID(), request.getUserId());
        if(!redisTemplate.getLock(redisKey, request.getUserId(), 3000L)){
            throw new BizException(0, "请勿频繁操作");
        }

        try {
            var config = energyConfigRepository.queryOneByMallId(request.getMallID());
            if(config == null || config.getUnitBonus() == null || config.getUnitBonus() == 0 || config.getUnitEnergy() == null || config.getUnitEnergy() == 0){
                throw new BizException(0, "未查询到相关配置");
            }
            //计算 积分
            if(request.getEnergyValue() % config.getUnitEnergy() != 0){
                throw new BizException(-2, "参数异常");
            }
            HJUserEnergy userEnergy = userEnergyRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId()), true);
            if(userEnergy != null && userEnergy.getRemainingEnergyValue() >= request.getEnergyValue()){

                long bonus = request.getEnergyValue() / config.getUnitEnergy();

                //HJUserEnergy 绿能账户
                boolean isUpdate = userEnergyRepository.modifyGreenEnergyAndExchangeValue(userEnergy.getId(), -request.getEnergyValue(), (int)bonus, null, null);
                if(isUpdate){

                    //HJExchangeDetail 兑换记录
                    var exchangeNo = autoIncrementedStringRepository.
                            getNextCode(""+DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), DateTimeUtil.yyyyMMddHHmmss), 100000, HJExchangeDetail.class.getName(), "ExchangeNo", 0L, "0000");
                    HJExchangeDetail exchangeDetail = HJExchangeDetail.CreateEntity(HJExchangeDetail.class);
                    exchangeDetail.setMallid(request.getMallID());
                    exchangeDetail.setExchangeNo(exchangeNo);
                    exchangeDetail.setUserId(request.getUserId());
                    exchangeDetail.setMobile(userEnergy.getMobile());
                    exchangeDetail.setExchangeTime(LocalDateTime.now());
                    exchangeDetail.setExchangeType(ExchangeTypeEnum.BONUS.getCode());
                    exchangeDetail.setExchangeValue((double) bonus);
                    exchangeDetail.setEnergyValue((int)-request.getEnergyValue());
                    exchangeDetail.setExchangeContent("积分");

                    //region 扣减积分
                    ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
                    String reduceFeeMsg = "";

                    BonusPostRequest bonusPost = new BonusPostRequest();
                    bonusPost.setBonus(bonus);
                    bonusPost.setBonusAction(2000);
                    bonusPost.setBonusTime(LocalDateTime.now());
                    bonusPost.setCreatorID(userEnergy.getUserId());
                    bonusPost.setMallID(userEnergy.getMallid());
                    bonusPost.setReason("绿能-兑换积分");
                    bonusPost.setUserID(userEnergy.getUserId());
                    bonusPost.setCost(0);
                    bonusPost.setPwd("");
                    bonusPost.setRefID(exchangeNo);

                    try {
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
                        //归还能量值 及 扣积分
                        userEnergyRepository.modifyGreenEnergyAndExchangeValue(userEnergy.getId(), request.getEnergyValue(), (int)-bonus, null, null);
                        throw new BizException(0, "兑换失败");

                    }
                    //endregion
                    exchangeDetail.setExchangeStatus(ExchangeDetailStatusEnum.SUCCESS.getCode());
                    exchangeOrderRepository.saveEntity(exchangeDetail);

                    //HJGreenEnergyDetail 绿能明细
                    HJGreenEnergyDetail energyDetail = HJGreenEnergyDetail.CreateEntity(HJGreenEnergyDetail.class);
                    energyDetail.setMallid(request.getMallID());
                    energyDetail.setUserId(userEnergy.getUserId());
                    energyDetail.setMobile(userEnergy.getMobile());
                    energyDetail.setTaskNo("10000");
                    energyDetail.setTaskName(ExchangeTypeEnum.BONUS.getDesc());
                    energyDetail.setTaskForm(TaskFormEnum.EXCHANGE.getCode());
                    energyDetail.setTaskClassification(TaskClassificationEnum.EXCHANGE.getCode());
                    energyDetail.setExchangeType(ExchangeTypeEnum.BONUS.getCode());
                    energyDetail.setRefID(exchangeNo);
                    var energyNo = autoIncrementedStringRepository.
                            getNextCode("111", 100000, HJGreenEnergyDetail.class.getName(), "EnergyNo", 0L, "000000");
                    energyDetail.setEnergyNo(energyNo);
                    energyDetail.setEnergyValue((int)-request.getEnergyValue());
                    energyDetail.setCollectTime(LocalDateTime.now());

                    energyDetailRepository.saveEntity(energyDetail);



                    return bonus;
                }
            }
            throw new BizException(0, "兑换失败");
        }finally {
            redisTemplate.remove(redisKey);
        }
    }

    /**
     * 兑换碳
     */
    public Double exchangeCarbon(ExchangeSaplingRequest request){
        if(request.getEnergyValue() <= 0){
            throw new BizException(-2, "参数异常");
        }
        var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), "", request.getUserId()));
        if (userData.getCode() != 1) {
            throw new BizException(userData.getCode(), userData.getMessage());
        }
        //todo 防并发
        String redisKey = String.format("HJ_Energy_ExchangeCarbon:%d_%s", request.getMallID(), request.getUserId());
        if(!redisTemplate.getLock(redisKey, request.getUserId(), 3000L)){
            throw new BizException(0, "请勿频繁操作");
        }

        try {
            HJUserEnergy userEnergy = userEnergyRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId()), true);
            if(userEnergy == null || userEnergy.getRemainingEnergyValue() < request.getEnergyValue()){
                throw new BizException(0, "兑换失败，没有足够的能量值");
            }

            var mallRequest = new GetMallInfoRequest();
            mallRequest.setMallid(request.getMallID());
            var mallInfo = mallServiceClient.GetMallInfo(mallRequest);
            if(mallInfo == null || mallInfo.getData() == null){
                throw new BizException(0, "未查询到当前商场信息");
            }
            //更新能量值
            boolean isUpdate = userEnergyRepository.modifyRemainingEnergy(userEnergy.getId(), -request.getEnergyValue());
            if(isUpdate){
                //兑换碳
                HJCarbonDetail carbonInfo = HJCarbonDetail.CreateEntity(HJCarbonDetail.class);
                carbonInfo.setMallid(request.getMallID());
                carbonInfo.setUserId(request.getUserId());
                carbonInfo.setMobile(userData.getData().getMobile());
                carbonInfo.setTaskName(ExchangeTypeEnum.CARBON.getDesc());
                var energyNo = autoIncrementedStringRepository.
                        getNextCode("111", 100000, HJCarbonDetail.class.getName(), "CarbonNo", 0L, "000000");
                carbonInfo.setCarbonNo(energyNo);
                carbonInfo.setTaskForm(TaskFormEnum.EXCHANGE.getCode());
                carbonInfo.setAchievementValue((int)request.getEnergyValue());

                var queryRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                    setMallID(request.getMallID());
                    setMethod("sceneCarbon");
                    setArgs(new ArrayList<>() {{
                        add("绿色能量");
                        add("103");
                        add("默认");
                        add("兑换");
                        add(String.valueOf(request.getEnergyValue()));
                        add(userData.getData().getMobile());
                        add(formatImgUrl(userData.getData().getAvatar()));
                        add(userData.getData().getNickName());
                        add(energyNo);
                        add(String.valueOf(request.getMallID()));
                        add(StringUtils.isNotEmpty(mallInfo.getData().MallName) ? mallInfo.getData().MallName : "");
                    }});
                }});
                String queryMsg = StringUtils.isNotEmpty(queryRes.getMessage()) ? queryRes.getMessage() :  "";
                if(queryRes.getCode() != 1 || queryRes.getData() == null){
                    //归还能量值
                    userEnergyRepository.modifyRemainingEnergy(userEnergy.getId(), request.getEnergyValue());
                    throw new BizException(0, queryMsg);
                }
                var queryResData = queryRes.getFormatData(SceneCarbonRes.class);
                if(queryResData == null){
                    //归还能量值
                    userEnergyRepository.modifyRemainingEnergy(userEnergy.getId(), request.getEnergyValue());
                    throw new BizException(0, "兑换失败");
                }

                carbonInfo.setRefOrderID(queryResData.getLvdoyaOrderId());
                carbonInfo.setCarbonValue(queryResData.getCarbonNum());
                carbonInfo.setGrantStatus(CarbonDetailStatusEnum.SUCCESS.getCode());
                carbonInfo.setExchangeTime(LocalDateTime.now());
                carbonDetailRepository.saveEntity(carbonInfo);

                //更新碳
                userEnergyRepository.modifyCarbonValue(carbonInfo.getMallid(), carbonInfo.getUserId(), queryResData.getCarbonNum(), carbonInfo.getTaskForm());

                //HJExchangeDetail 兑换记录
                var exchangeNo = autoIncrementedStringRepository.
                        getNextCode(""+DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), DateTimeUtil.yyyyMMddHHmmss), 100000, HJExchangeDetail.class.getName(), "ExchangeNo", 0L, "0000");
                HJExchangeDetail exchangeDetail = HJExchangeDetail.CreateEntity(HJExchangeDetail.class);
                exchangeDetail.setMallid(request.getMallID());
                exchangeDetail.setExchangeNo(exchangeNo);
                exchangeDetail.setUserId(request.getUserId());
                exchangeDetail.setMobile(userEnergy.getMobile());
                exchangeDetail.setExchangeTime(LocalDateTime.now());
                exchangeDetail.setExchangeType(ExchangeTypeEnum.CARBON.getCode());
                exchangeDetail.setExchangeValue(queryResData.getCarbonNum()); //碳值单位 kg 转换为 g
                exchangeDetail.setEnergyValue((int)-request.getEnergyValue());
                exchangeDetail.setExchangeContent("碳值");
                exchangeDetail.setExchangeStatus(ExchangeDetailStatusEnum.SUCCESS.getCode());
                exchangeOrderRepository.saveEntity(exchangeDetail);

                //HJGreenEnergyDetail 绿能明细
                HJGreenEnergyDetail energyDetail = HJGreenEnergyDetail.CreateEntity(HJGreenEnergyDetail.class);
                energyDetail.setMallid(request.getMallID());
                energyDetail.setUserId(userEnergy.getUserId());
                energyDetail.setMobile(userEnergy.getMobile());
                energyDetail.setTaskNo("10000");
                energyDetail.setTaskName(ExchangeTypeEnum.CARBON.getDesc());
                energyDetail.setTaskForm(TaskFormEnum.EXCHANGE.getCode());
                energyDetail.setTaskClassification(TaskClassificationEnum.EXCHANGE.getCode());
                energyDetail.setExchangeType(ExchangeTypeEnum.CARBON.getCode());
                energyDetail.setRefID(exchangeNo);
                var detailNo = autoIncrementedStringRepository.
                        getNextCode("111", 100000, HJGreenEnergyDetail.class.getName(), "EnergyNo", 0L, "000000");
                energyDetail.setEnergyNo(detailNo);
                energyDetail.setEnergyValue((int)-request.getEnergyValue());
                energyDetail.setCollectTime(LocalDateTime.now());

                energyDetailRepository.saveEntity(energyDetail);

                return queryResData.getCarbonNum();
            }

            throw new BizException(0, "兑换失败");

        }finally {
            redisTemplate.remove(redisKey);
        }

    }


    /**
     * 兑换公益金
     */
    public Long exchangeFund(ExchangeSaplingRequest request){
        if(request.getEnergyValue() <= 0){
            throw new BizException(-2, "参数异常");
        }
        //todo 防并发
        String redisKey = String.format("HJ_Energy_ExchangeFund:%d_%s", request.getMallID(), request.getUserId());
        if(!redisTemplate.getLock(redisKey, request.getUserId(), 3000L)){
            throw new BizException(0, "请勿频繁操作");
        }

        try {
            var config = energyConfigRepository.queryOneByMallId(request.getMallID());
            if(config == null || config.getUnitFund() == null || config.getUnitFund() == 0 || config.getUnitFundEnergy() == null || config.getUnitFundEnergy() == 0){
                throw new BizException(0, "未查询到相关配置");
            }
            //计算 公益金
            if(request.getEnergyValue() % config.getUnitFundEnergy() != 0){
                throw new BizException(-2, "参数异常");
            }
            HJUserEnergy userEnergy = userEnergyRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId()), true);
            if(userEnergy != null && userEnergy.getRemainingEnergyValue() >= request.getEnergyValue()){

                long fundValue = request.getEnergyValue() / config.getUnitFundEnergy();

                //HJUserEnergy 绿能账户
                boolean isUpdate = userEnergyRepository.modifyGreenEnergyAndExchangeValue(userEnergy.getId(), -request.getEnergyValue(), null, null, (int)fundValue);
                if(isUpdate){

                    //HJExchangeDetail 兑换记录
                    var exchangeNo = autoIncrementedStringRepository.
                            getNextCode(""+DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), DateTimeUtil.yyyyMMddHHmmss), 100000, HJExchangeDetail.class.getName(), "ExchangeNo", 0L, "0000");
                    HJExchangeDetail exchangeDetail = HJExchangeDetail.CreateEntity(HJExchangeDetail.class);
                    exchangeDetail.setMallid(request.getMallID());
                    exchangeDetail.setExchangeNo(exchangeNo);
                    exchangeDetail.setUserId(request.getUserId());
                    exchangeDetail.setMobile(userEnergy.getMobile());
                    exchangeDetail.setExchangeTime(LocalDateTime.now());
                    exchangeDetail.setExchangeType(ExchangeTypeEnum.FUND.getCode());
                    exchangeDetail.setExchangeValue((double) fundValue);
                    exchangeDetail.setEnergyValue((int)-request.getEnergyValue());
                    exchangeDetail.setExchangeContent("公益金");

                    exchangeDetail.setExchangeStatus(ExchangeDetailStatusEnum.SUCCESS.getCode());
                    exchangeOrderRepository.saveEntity(exchangeDetail);

                    //HJGreenEnergyDetail 绿能明细
                    HJGreenEnergyDetail energyDetail = HJGreenEnergyDetail.CreateEntity(HJGreenEnergyDetail.class);
                    energyDetail.setMallid(request.getMallID());
                    energyDetail.setUserId(userEnergy.getUserId());
                    energyDetail.setMobile(userEnergy.getMobile());
                    energyDetail.setTaskNo("10000");
                    energyDetail.setTaskName(ExchangeTypeEnum.FUND.getDesc());
                    energyDetail.setTaskForm(TaskFormEnum.EXCHANGE.getCode());
                    energyDetail.setTaskClassification(TaskClassificationEnum.EXCHANGE.getCode());
                    energyDetail.setExchangeType(ExchangeTypeEnum.FUND.getCode());
                    energyDetail.setRefID(exchangeNo);
                    var energyNo = autoIncrementedStringRepository.
                            getNextCode("111", 100000, HJGreenEnergyDetail.class.getName(), "EnergyNo", 0L, "000000");
                    energyDetail.setEnergyNo(energyNo);
                    energyDetail.setEnergyValue((int)-request.getEnergyValue());
                    energyDetail.setCollectTime(LocalDateTime.now());

                    energyDetailRepository.saveEntity(energyDetail);



                    return fundValue;
                }
            }
            throw new BizException(0, "兑换失败");
        }finally {
            redisTemplate.remove(redisKey);
        }
    }


    /**
     * 任务详情
     */
    public GetTaskDetailResponse getTaskDetail(GetTaskDetailRequest request){
        HJGreenEnergyConfig config = energyConfigRepository.queryOneByMallId(request.getMallID());
        if(config == null){
            throw new BizException(0, "未查询到基础配置");
        }

        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        var baseConfig = taskConfigRepository.queryOne(baseConfigWhere);
        if(baseConfig != null){
            var result = ModelConverterUtil.toVo(baseConfig, GetTaskDetailResponse.class);
            if((baseConfig.getTaskForm().equals(TaskFormEnum.BringCup.getCode()) || baseConfig.getTaskForm().equals(TaskFormEnum.PhotoUpload.getCode()) ||
                    baseConfig.getTaskForm().equals(TaskFormEnum.GreenConsumption.getCode()) || baseConfig.getTaskForm().equals(TaskFormEnum.Walking.getCode()))
                    && request.getUserId() > 0){

                if(baseConfig.getTaskForm().equals(TaskFormEnum.BringCup.getCode()) || baseConfig.getTaskForm().equals(TaskFormEnum.Walking.getCode())){
                    Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId()).and("taskForm").is(baseConfig.getTaskForm())
                            .and("GrantStatus").is(CarbonDetailStatusEnum.SUCCESS.getCode());
                    long totalCount = carbonDetailRepository.count(criteria);
                    double totalCarbon = carbonDetailRepository.sum(criteria, "CarbonValue", HJCarbonDetail::getCarbonValue, "UserId");
                    result.setTotalCarbonCount(totalCount);
                    result.setTotalCarbonValue(Math.abs(totalCarbon));
                }

                //todo 查询是否超上限
                if(baseConfig.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
                    long taskCount = taskProgressRepository.getCountByTaskNo(request.getMallID(), request.getUserId(), baseConfig.getTaskNo(), false, baseConfig.getTaskForm());
                    //单次任务 //查询当前任务ID，所有已激活任务(待领取、领取成功、已过期)
                    //邀新任务，单次任务，也有次数限制
                    if(taskCount > 0){
                        result.setReceived(true);
                    }
                }else if(baseConfig.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
                    //周期任务，当日参与次数
                    if(baseConfig.getTaskLimit() != null && baseConfig.getTaskLimit() > 0){
                        long taskCount = taskProgressRepository.getCountByTaskNo(request.getMallID(), request.getUserId(), baseConfig.getTaskNo(), true, baseConfig.getTaskForm());
                        if(taskCount >= baseConfig.getTaskLimit()){
                            result.setReceived(true);
                        }
                    }

                    //todo 每周次数限制
                    if(baseConfig.getWeekLimit() != null && baseConfig.getWeekLimit() > 0){
                        long weekCount = taskProgressRepository.getWeekCountByTaskNo(request.getMallID(), request.getUserId(), baseConfig.getTaskNo(), baseConfig.getTaskForm());
                        if(weekCount >= baseConfig.getWeekLimit()){
                            result.setReceived(true);
                        }
                    }
                    //todo 消费任务 查询 任务每日上限绿能 ，校验
                    if(baseConfig.getTaskForm().equals(TaskFormEnum.GreenConsumption.getCode())){
                        if(baseConfig.getTaskEnergy() != null && baseConfig.getTaskEnergy() > 0){
                            long taskTotalEnergy = taskProgressRepository.getEnergyByTaskNo(request.getMallID(), request.getUserId(), baseConfig.getTaskNo(), true, baseConfig.getTaskForm());
                            if(taskTotalEnergy >= baseConfig.getTaskEnergy()){
                                result.setReceived(true);
                            }
                        }
                    }
                }

                if(baseConfig.getTaskForm().equals(TaskFormEnum.GreenConsumption.getCode())){
                    if(request.getShopId() <= 0){
                        throw new BizException(-2, "消费任务参数异常");
                    }
                    if(CollectionUtils.isEmpty(config.getPhotoShopList())){
                        throw new BizException(-2, "消费任务商户异常");
                    }
                    ShopInfo shopInfo = config.getPhotoShopList().stream().filter(x -> x.getId() == request.getShopId()).findFirst().orElse(null);
                    if(shopInfo == null){
                        throw new BizException(-2, "消费任务商户异常");
                    }

                    //查询 门店每日任务上限次数 ，校验
                    if(baseConfig.getShopLimit() != null && baseConfig.getShopLimit() > 0){
                        //查询当日，当前商户，用户提交次数
                        long shopTaskCount = taskProgressRepository.getCountByShopID(request.getMallID(), request.getUserId(), String.valueOf(request.getShopId()), baseConfig.getTaskNo(), true, baseConfig.getTaskForm());
                        if(shopTaskCount >= baseConfig.getShopLimit()){
//                            throw new BizException(CodeEnum.BIZ_ENERGY_TASK_SHOP_LIMIT);
                            result.setReceived(true);
                        }
                    }
                }

            }else if(baseConfig.getTaskForm().equals(TaskFormEnum.ScanCheckIn.getCode()) && request.getUserId() > 0){
                if(!CollectionUtils.isEmpty(baseConfig.getCheckInPointList())){
                    List<String> checkIDs = baseConfig.getCheckInPointList().stream().filter(x -> x.getPointStatus().equals(TaskStatusEnum.NORMAL.getCode())).map(CheckInPointModel::getPointId).collect(Collectors.toList());

                    List<CheckInPointModelDto> checkInPointModelDtos = new ArrayList<>();

                    if(baseConfig.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
                        List<HJTaskProgress> taskProgressList = taskProgressRepository.getTaskProgressByCheckIDList(request.getMallID(), request.getUserId(), baseConfig.getTaskNo(), checkIDs, false, baseConfig.getTaskForm());

                        for (CheckInPointModel model : baseConfig.getCheckInPointList()) {
                            if(model.getPointStatus() == 1){
                                CheckInPointModelDto checkInPointModelDto = ModelConverterUtil.toVo(model, CheckInPointModelDto.class);
                                var checkList = taskProgressList.stream().filter(x -> x.getAchievementValueDes().equals(model.getPointId())).collect(Collectors.toList());
                                if(!CollectionUtils.isEmpty(checkList)){
                                    //已打卡
                                    checkInPointModelDto.setCheckIn(true);
                                }
                                checkInPointModelDtos.add(checkInPointModelDto);
                            }
                        }
                        long taskCount = checkInPointModelDtos.stream().filter(CheckInPointModelDto::isCheckIn).count();
                        //单次任务 //已达限额
                        if(taskCount == checkInPointModelDtos.size()){
                            result.setReceived(true);
                        }
                    }else if(baseConfig.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
                        List<HJTaskProgress> taskProgressList = taskProgressRepository.getTaskProgressByCheckIDList(request.getMallID(), request.getUserId(), baseConfig.getTaskNo(), checkIDs, true, baseConfig.getTaskForm());
                        for (CheckInPointModel model : baseConfig.getCheckInPointList()) {
                            if(model.getPointStatus() == 1){
                                CheckInPointModelDto checkInPointModelDto = ModelConverterUtil.toVo(model, CheckInPointModelDto.class);
                                var checkList = taskProgressList.stream().filter(x -> x.getAchievementValueDes().equals(model.getPointId())).collect(Collectors.toList());
                                if(!CollectionUtils.isEmpty(checkList)){
                                    //已打卡
                                    checkInPointModelDto.setCheckIn(true);
                                }
                                checkInPointModelDtos.add(checkInPointModelDto);
                            }
                        }
                        long taskCount = checkInPointModelDtos.stream().filter(CheckInPointModelDto::isCheckIn).count();
                        //已达限额
                        if(taskCount == checkInPointModelDtos.size()){
                            result.setReceived(true);
                        }
                        if(baseConfig.getTaskLimit() != null && taskCount > 0 && baseConfig.getTaskLimit() > 0){
                            if(taskCount >= baseConfig.getTaskLimit()){
                                result.setReceived(true);
                            }
                        }
                    }
                    result.setCheckInPointList(checkInPointModelDtos);
                }
            }

            return result;
        }
        throw new BizException(0, "未查询到基础配置");
    }

    /**
     * 查询任务关联页面
     */
    public List<ExternalTaskInfoDetailDto> getTaskAssociationList(GetTaskAssociationListRequest request){
        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        var baseConfig = taskConfigRepository.queryOne(baseConfigWhere);
        if(baseConfig != null){
            if(baseConfig.getTaskForm().equals(TaskFormEnum.TimedReading.getCode())){
                if(!CollectionUtils.isEmpty(baseConfig.getPageInfoList())){
                    List<ExternalTaskInfoDetailDto> result = new ArrayList<>();

//                    var pageIDs = baseConfig.getPageInfoList().stream().map(ExternalTaskInfoModel::getId).collect(Collectors.toList());
                    List<String> pageIDs = baseConfig.getPageInfoList().stream()
                            .map(pageInfo -> String.valueOf(pageInfo.getId()))
                            .collect(Collectors.toList());

                    Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("TaskForm").is(TaskFormEnum.TimedReading.getCode())
                            .and("AuditStatus").is(TaskAuditStatusEnum.NO_AUDIT.getCode())
                            .and("UserId").is(request.getUserId()).and("AchievementValue").in(pageIDs).and("TaskNo").is(baseConfig.getTaskNo());
                    List<HJTaskProgress> taskProgressList = taskProgressRepository.query(criteria);

                    for (ExternalTaskInfoModel model : baseConfig.getPageInfoList()) {
                        if(model.getStatus() == 1){
                            var receivedList = taskProgressList.stream().filter(x -> x.getAchievementValue().equals(model.getId().toString())).collect(Collectors.toList());
                            if(request.getType() == 1){
                                if(CollectionUtils.isEmpty(receivedList)){
                                    ExternalTaskInfoDetailDto detailDto = ModelConverterUtil.toVo(model, ExternalTaskInfoDetailDto.class);
                                    detailDto.setTaskEnergy(baseConfig.getTaskEnergy());
                                    detailDto.setReceived(false);
                                    result.add(detailDto);
                                }
                            }else if(request.getType() == 2){
                                if(!CollectionUtils.isEmpty(receivedList)){
                                    ExternalTaskInfoDetailDto detailDto = ModelConverterUtil.toVo(model, ExternalTaskInfoDetailDto.class);
                                    detailDto.setTaskEnergy(baseConfig.getTaskEnergy());
                                    detailDto.setReceived(true);
                                    result.add(detailDto);
                                }
                            }else{
                                ExternalTaskInfoDetailDto detailDto = ModelConverterUtil.toVo(model, ExternalTaskInfoDetailDto.class);
                                detailDto.setTaskEnergy(baseConfig.getTaskEnergy());
                                detailDto.setReceived(false);
                                if(!CollectionUtils.isEmpty(receivedList)){
                                    detailDto.setReceived(true);
                                }
                                result.add(detailDto);
                            }
                        }
                    }

                    result = result.stream()
                            .sorted(Comparator.comparing(ExternalTaskInfoDetailDto::getReceived))
                            .collect(Collectors.toList());

                    return result;
                }
            }else if(baseConfig.getTaskForm().equals(TaskFormEnum.EventEntry.getCode())){
                if(!CollectionUtils.isEmpty(baseConfig.getActivityInfoList())){
                    List<ExternalTaskInfoDetailDto> result = new ArrayList<>();

                    List<Long> promotionLongIDs = baseConfig.getActivityInfoList().stream().map(ExternalTaskInfoModel::getId).collect(Collectors.toList());
                    List<String> promotionIDs = baseConfig.getActivityInfoList().stream()
                            .map(activityInfo -> String.valueOf(activityInfo.getId()))
                            .collect(Collectors.toList());

                    Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("TaskForm").is(TaskFormEnum.EventEntry.getCode())
                            .and("AuditStatus").is(TaskAuditStatusEnum.NO_AUDIT.getCode())
                            .and("UserId").is(request.getUserId()).and("AchievementValue").in(promotionIDs).and("TaskNo").is(baseConfig.getTaskNo());
                    List<HJTaskProgress> taskProgressList = taskProgressRepository.query(criteria);

                    for (ExternalTaskInfoModel model : baseConfig.getActivityInfoList()) {
                        if(model.getStatus() == 1){
                            var receivedList = taskProgressList.stream().filter(x -> x.getAchievementValue().equals(model.getId().toString())).collect(Collectors.toList());
                            if(request.getType() == 1){
                                if(CollectionUtils.isEmpty(receivedList)){
                                    ExternalTaskInfoDetailDto detailDto = ModelConverterUtil.toVo(model, ExternalTaskInfoDetailDto.class);
                                    detailDto.setTaskEnergy(baseConfig.getTaskEnergy());
                                    detailDto.setReceived(false);
                                    result.add(detailDto);
                                }
                            }else if(request.getType() == 2){
                                if(!CollectionUtils.isEmpty(receivedList)){
                                    ExternalTaskInfoDetailDto detailDto = ModelConverterUtil.toVo(model, ExternalTaskInfoDetailDto.class);
                                    detailDto.setTaskEnergy(baseConfig.getTaskEnergy());
                                    detailDto.setReceived(true);
                                    result.add(detailDto);
                                }
                            }else{
                                ExternalTaskInfoDetailDto detailDto = ModelConverterUtil.toVo(model, ExternalTaskInfoDetailDto.class);
                                detailDto.setTaskEnergy(baseConfig.getTaskEnergy());
                                detailDto.setReceived(false);
                                if(!CollectionUtils.isEmpty(receivedList)){
                                    detailDto.setReceived(true);
                                }
                                result.add(detailDto);
                            }
                        }
                    }

                    var promotionRes = promotionClient.GetActivityBatchByIDList(new GetActivityBatchByIDRequest(promotionLongIDs));
                    if (promotionRes.getCode() == 1 && !CollectionUtils.isEmpty(promotionRes.getData())) {
                        result.forEach(item -> {
                            var promotion = promotionRes.getData().stream().filter(x -> x.ID == item.getId()).findFirst().orElse(null);
                            if (promotion != null) {
                                item.setSignStartTime(promotion.getSignStartTime());
                                item.setSignEndTime(promotion.getSignEndTime());
                                item.setStartTime(promotion.getStartTime());
                                item.setEndTime(promotion.getEndTime());
                            }
                        });



                    }

                    //todo 过滤 不在有效期的活动
                    LocalDateTime currentTime = LocalDateTime.now();
                    result = result.stream()
                            .filter(task -> isWithinTimeRange(task, currentTime))
                            .sorted(Comparator.comparing(ExternalTaskInfoDetailDto::getReceived))
                            .collect(Collectors.toList());

//                    result = result.stream()
//                            .sorted(Comparator.comparing(ExternalTaskInfoDetailDto::getReceived))
//                            .collect(Collectors.toList());

                    return result;
                }
            }
        }
        throw new BizException(0, "未查询到基础配置");
    }
    private boolean isWithinTimeRange(ExternalTaskInfoDetailDto task, LocalDateTime currentTime) {
        LocalDateTime startTime = task.getStartTime();
        LocalDateTime endTime = task.getEndTime();
        return (startTime == null || !currentTime.isBefore(startTime)) &&
                (endTime == null || !currentTime.isAfter(endTime));
    }


    /**
     * 完成阅读/签到任务/扫码打卡/步行/绿色消费
     */
    public Integer completeTask(CompleteTaskRequest request){

        if(request.getMallID() <= 0 || request.getUserId() <= 0 || request.getTaskForm() == null || request.getTaskForm() <= 0){
            throw new BizException(-2, "参数异常");
        }
        //request.getTaskForm() != 3 &&
        if(request.getTaskForm() != 6 && request.getTaskForm() != 8 && request.getTaskForm() != 9 && request.getTaskForm() != 10 && request.getTaskForm() != 11 && request.getTaskForm() != 12){
            throw new BizException(-2, "参数异常");
        }

        HJGreenEnergyConfig config = energyConfigRepository.queryOneByMallId(request.getMallID());
        if(config == null){
            throw new BizException(0, "未查询到基础配置");
        }

        //todo 绿能黑名单 功能，非会员不可用 绿能
        var mallCardData = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), request.getUserId()));
        if (mallCardData.getCode() != 1) {
            throw new BizException(mallCardData.getCode(), mallCardData.getMessage());
        }

        //todo 防并发
        String redisKey = String.format("HJ_Energy_CompleteTask:%d_%s", request.getMallID(), request.getUserId());
        if(!redisTemplate.getLock(redisKey, request.getUserId(), 3000L)){
            throw new BizException(0, "请勿频繁操作");
        }

        try {

            String achievementValueDes = "";

            Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("TaskStatus").is(TaskStatusEnum.NORMAL.getCode())
                    .and("taskForm").is(request.getTaskForm());
            if(!request.getTaskForm().equals(TaskFormEnum.SignIn.getCode())){
                baseConfigWhere.and(DBConsts.ID).is(request.getId());
            }
            var taskInfo = taskConfigRepository.queryOne(baseConfigWhere);
            if(taskInfo == null || taskInfo.getTaskType() == null){
                throw new BizException(0, "未查询到相关配置");
            }
            //todo 荟聚办公任务，需验证办公会员 待定


            if(taskInfo.getTaskForm().equals(TaskFormEnum.TimedReading.getCode())){
                if(request.getPageId() <= 0){
                    throw new BizException(-2, "阅读任务参数异常");
                }
                //查询是否完成阅读
                long helpCount = taskProgressRepository.getTimeReadingTask(request.getMallID(), request.getUserId(), request.getPageId(), taskInfo.getTaskNo());
                if(helpCount > 0){
                    throw new BizException(CodeEnum.BIZ_ENERGY_READING_COMPLETE);
                }
            }else if(taskInfo.getTaskForm().equals(TaskFormEnum.ScanCheckIn.getCode())){
                if(StringUtils.isEmpty(request.getPointId()) || request.getTimeStamp() <= 0){
                    throw new BizException(-2, "扫码打卡任务参数异常");
                }
                if(CollectionUtils.isEmpty(taskInfo.getCheckInPointList())){
                    throw new BizException(-2, "扫码打卡任务参数异常");
                }
                var checkInfo = taskInfo.getCheckInPointList().stream().filter(x -> x.getPointId().equals(request.getPointId())).findFirst().orElse(null);
                if(checkInfo == null || checkInfo.getTimeStamp() != request.getTimeStamp()){
                    throw new BizException(CodeEnum.BIZ_ENERGY_TASK_SCAN_FAIL);
                }
            }else if(taskInfo.getTaskForm().equals(TaskFormEnum.PhotoUpload.getCode()) || taskInfo.getTaskForm().equals(TaskFormEnum.BringCup.getCode())){
                if(StringUtils.isEmpty(request.getImgUrl())){
                    throw new BizException(-2, "拍照任务参数异常");
                }
            }else if(taskInfo.getTaskForm().equals(TaskFormEnum.GreenConsumption.getCode())){
                if(StringUtils.isEmpty(request.getImgUrl()) || request.getShopId() <= 0){
                    throw new BizException(-2, "消费任务参数异常");
                }
                if(CollectionUtils.isEmpty(config.getPhotoShopList())){
                    throw new BizException(-2, "消费任务商户异常");
                }
                ShopInfo shopInfo = config.getPhotoShopList().stream().filter(x -> x.getId() == request.getShopId()).findFirst().orElse(null);
                if(shopInfo == null){
                    throw new BizException(-2, "消费任务商户异常");
                }
                achievementValueDes = shopInfo.getName();

                //查询 门店每日单人任务上限次数 ，校验
                if(taskInfo.getShopLimit() != null && taskInfo.getShopLimit() > 0){
                    //查询当日，当前商户，用户提交次数
                    long shopTaskCount = taskProgressRepository.getCountByShopID(request.getMallID(), request.getUserId(), String.valueOf(request.getShopId()), taskInfo.getTaskNo(), true, taskInfo.getTaskForm());
                    if(shopTaskCount >= taskInfo.getShopLimit()){
                        throw new BizException(CodeEnum.BIZ_ENERGY_TASK_SHOP_LIMIT);
                    }
                }
            }

            //用户信息
            var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), "", request.getUserId()));
            if (userData.getCode() != 1) {
                throw new BizException(userData.getCode(), userData.getMessage());
            }

            //todo 查询是否超上限
            if(taskInfo.getTaskForm().equals(TaskFormEnum.SignIn.getCode()) || taskInfo.getTaskForm().equals(TaskFormEnum.Walking.getCode())
                    || taskInfo.getTaskForm().equals(TaskFormEnum.PhotoUpload.getCode()) || taskInfo.getTaskForm().equals(TaskFormEnum.BringCup.getCode())
                    || taskInfo.getTaskForm().equals(TaskFormEnum.GreenConsumption.getCode())){

                if(taskInfo.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
                    long taskCount = taskProgressRepository.getCountByTaskNo(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), false, taskInfo.getTaskForm());
                    //单次任务 //查询当前任务ID，所有已激活任务(待领取、领取成功、已过期)
                    if(taskCount > 0){
                        throw new BizException(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                    }
                }else if(taskInfo.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
                    //周期任务，当日参与次数
                    long taskCount = taskProgressRepository.getCountByTaskNo(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), true, taskInfo.getTaskForm());
                    if(taskInfo.getTaskForm().equals(TaskFormEnum.Walking.getCode()) || taskInfo.getTaskForm().equals(TaskFormEnum.SignIn.getCode())){
                        //步行周期任务，每日一次
                        if(taskCount > 0) {
                            throw new BizException(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                        }
                    }
                    //查询 任务上限次数 ，校验 //消费任务，每日次数上限
                    if(taskInfo.getTaskLimit() != null && taskCount > 0 && taskInfo.getTaskLimit() > 0){
                        if(taskCount >= taskInfo.getTaskLimit()){
                            throw new BizException(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                        }
                    }

                    //todo 每周次数限制
                    if(taskInfo.getWeekLimit() != null && taskInfo.getWeekLimit() > 0){
                        long weekCount = taskProgressRepository.getWeekCountByTaskNo(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), taskInfo.getTaskForm());
                        if(weekCount >= taskInfo.getWeekLimit()){
                            throw new BizException(CodeEnum.BIZ_ENERGY_TASK_WEEK_LIMIT);
                        }
                    }

                    //todo 消费任务 查询 任务每日上限绿能 ，校验
                    if(taskInfo.getTaskForm().equals(TaskFormEnum.GreenConsumption.getCode())){
                        if(taskInfo.getTaskEnergy() != null && taskInfo.getTaskEnergy() > 0){
                            long taskTotalEnergy = taskProgressRepository.getEnergyByTaskNo(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), true, taskInfo.getTaskForm());
                            if(taskTotalEnergy >= taskInfo.getTaskEnergy()){
                                throw new BizException(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                            }
                        }
                    }

                }
            }else if(taskInfo.getTaskForm().equals(TaskFormEnum.TimedReading.getCode())){
                List<String> refIDs = taskInfo.getPageInfoList().stream().filter(x -> x.getStatus().equals(TaskStatusEnum.NORMAL.getCode())).map(x -> x.getId().toString()).collect(Collectors.toList());

                var pageInfo = taskInfo.getPageInfoList().stream().filter(x -> x.getId() == request.getPageId()).findFirst().orElse(null);
                if(pageInfo != null){
                    achievementValueDes = pageInfo.getName();
                }
                List<ExternalTaskInfoDetailDto> detailDtos = new ArrayList<>();
                if(taskInfo.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
                    List<HJTaskProgress> taskProgressList = taskProgressRepository.getTaskProgressByAchievementValue(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), refIDs, false, taskInfo.getTaskForm());

                    for (ExternalTaskInfoModel model : taskInfo.getPageInfoList()) {
                        if(model.getStatus() == 1){
                            ExternalTaskInfoDetailDto externalModelDto = ModelConverterUtil.toVo(model, ExternalTaskInfoDetailDto.class);
                            var externalList = taskProgressList.stream().filter(x -> x.getAchievementValue().equals(model.getId().toString())).collect(Collectors.toList());
                            if(!CollectionUtils.isEmpty(externalList)){
                                //已完成
                                externalModelDto.setReceived(true);
                            }
                            detailDtos.add(externalModelDto);
                        }
                    }
                    //todo 当前文章重复阅读  重复打卡
                    long pageCount = detailDtos.stream().filter(x -> x.getReceived() != null && x.getReceived() && x.getId() == request.getPageId()).count();
                    if(pageCount > 0){
                        throw new BizException(CodeEnum.BIZ_ENERGY_TASK_REPEAT);
                    }

                    long taskCount = detailDtos.stream().filter(x -> x.getReceived() != null && x.getReceived()).count();
                    //单次任务 //已达限额
                    if(taskCount == detailDtos.size()){
                        throw new BizException(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                    }
                }else if(taskInfo.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
                    List<HJTaskProgress> taskProgressList = taskProgressRepository.getTaskProgressByAchievementValue(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), refIDs, true, taskInfo.getTaskForm());
                    for (ExternalTaskInfoModel model : taskInfo.getPageInfoList()) {
                        if(model.getStatus() == 1){
                            ExternalTaskInfoDetailDto externalModelDto = ModelConverterUtil.toVo(model, ExternalTaskInfoDetailDto.class);
                            var externalList = taskProgressList.stream().filter(x -> x.getAchievementValue().equals(model.getId().toString())).collect(Collectors.toList());
                            if(!CollectionUtils.isEmpty(externalList)){
                                //已完成
                                externalModelDto.setReceived(true);
                            }
                            detailDtos.add(externalModelDto);
                        }
                    }
                    //todo 当前文章重复阅读  重复打卡
                    long pageCount = detailDtos.stream().filter(x -> x.getReceived() != null && x.getReceived() && x.getId() == request.getPageId()).count();
                    if(pageCount > 0){
                        throw new BizException(CodeEnum.BIZ_ENERGY_TASK_REPEAT);
                    }

                    long taskCount = detailDtos.stream().filter(x -> x.getReceived() != null && x.getReceived()).count();
                    //任务 //已达限额
                    if(taskCount == detailDtos.size()){
                        throw new BizException(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                    }
                    if(taskInfo.getTaskLimit() != null && taskCount > 0 && taskInfo.getTaskLimit() > 0){
                        if(taskCount >= taskInfo.getTaskLimit()){
                            throw new BizException(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                        }
                    }
                }
            }else if(taskInfo.getTaskForm().equals(TaskFormEnum.ScanCheckIn.getCode())){
                List<String> refIDs = taskInfo.getCheckInPointList().stream().filter(x -> x.getPointStatus().equals(TaskStatusEnum.NORMAL.getCode())).map(CheckInPointModel::getPointId).collect(Collectors.toList());

                var checkInfo = taskInfo.getCheckInPointList().stream().filter(x -> x.getPointId().equals(request.getPointId())).findFirst().orElse(null);
                if(checkInfo != null){
                    achievementValueDes = checkInfo.getPointName();
                }

                List<CheckInPointModelDto> detailDtos = new ArrayList<>();
                if(taskInfo.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
                    List<HJTaskProgress> taskProgressList = taskProgressRepository.getTaskProgressByCheckIDList(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), refIDs, false, taskInfo.getTaskForm());

                    for (CheckInPointModel model : taskInfo.getCheckInPointList()) {
                        if(model.getPointStatus() == 1){
                            CheckInPointModelDto checkInPointModelDto = ModelConverterUtil.toVo(model, CheckInPointModelDto.class);
                            var checkList = taskProgressList.stream().filter(x -> x.getAchievementValueDes().equals(model.getPointId())).collect(Collectors.toList());
                            if(!CollectionUtils.isEmpty(checkList)){
                                //已打卡
                                checkInPointModelDto.setCheckIn(true);
                            }
                            detailDtos.add(checkInPointModelDto);
                        }
                    }
                    long checkCount = detailDtos.stream().filter(x -> x.isCheckIn() && x.getPointId().equals(request.getPointId())).count();
                    if(checkCount > 0){
                        throw new BizException(CodeEnum.BIZ_ENERGY_TASK_REPEAT);
                    }

                    long taskCount = detailDtos.stream().filter(CheckInPointModelDto::isCheckIn).count();
                    //单次任务 //已达限额
                    if(taskCount == detailDtos.size()){
                        throw new BizException(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                    }
                }else if(taskInfo.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
                    List<HJTaskProgress> taskProgressList = taskProgressRepository.getTaskProgressByCheckIDList(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), refIDs, true, taskInfo.getTaskForm());
                    for (CheckInPointModel model : taskInfo.getCheckInPointList()) {
                        if(model.getPointStatus() == 1){
                            CheckInPointModelDto checkInPointModelDto = ModelConverterUtil.toVo(model, CheckInPointModelDto.class);
                            var checkList = taskProgressList.stream().filter(x -> x.getAchievementValueDes().equals(model.getPointId())).collect(Collectors.toList());
                            if(!CollectionUtils.isEmpty(checkList)){
                                //已打卡
                                checkInPointModelDto.setCheckIn(true);
                            }
                            detailDtos.add(checkInPointModelDto);
                        }
                    }
                    long checkCount = detailDtos.stream().filter(x -> x.isCheckIn() && x.getPointId().equals(request.getPointId())).count();
                    if(checkCount > 0){
                        throw new BizException(CodeEnum.BIZ_ENERGY_TASK_REPEAT);
                    }
                    long taskCount = detailDtos.stream().filter(CheckInPointModelDto::isCheckIn).count();
                    //已达限额
                    if(taskCount == detailDtos.size()){
                        throw new BizException(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                    }
                    if(taskInfo.getTaskLimit() != null && taskCount > 0 && taskInfo.getTaskLimit() > 0){
                        if(taskCount >= taskInfo.getTaskLimit()){
                            throw new BizException(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                        }
                    }
                }
            }

            //todo 防止异常创建 绿能账户
            String lockKey = String.format("HJ_Energy_User_Lock:%d_%d", request.getMallID(), mallCardData.getData().getUID());
            if (redisUtils.getLock(lockKey, 1, 3000L)) {
                try {
                    HJUserEnergy userEnergy = userEnergyRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId()), true);
                    if(userEnergy == null){
                        //助力人绿能账户激活
                        userEnergy = HJUserEnergy.CreateEntity(HJUserEnergy.class);
                        userEnergy.setMallid(request.getMallID());
                        userEnergy.setUserId(userData.getData().getID());
                        userEnergy.setMobile(userData.getData().getMobile());
                        userEnergy.setUserName(userData.getData().getUserName());
                        userEnergy.setNickName(userData.getData().getNickName());
                        userEnergy.setActivationTime(LocalDateTime.now());
                        userEnergy.setTotalEnergyValue(0L);
                        userEnergy.setTotalCarbonValue(0L);
                        userEnergy.setActivationSource(EnergyActivationSourceEnum.COMPLETE_TASK.getCode());
                        userEnergyRepository.saveEntity(userEnergy);
                    }

                } finally {
                    redisUtils.releaseLock(lockKey);
                }
            }else{
                throw new BizException(0, "操作频繁，稍后再试");
            }


            //任务进度表
            LocalDateTime nowDate = LocalDateTime.now();
            HJTaskProgress inviteTask = HJTaskProgress.CreateEntity(HJTaskProgress.class);
            var recordNo = autoIncrementedStringRepository.
                    getNextCode("11", 100000, HJExchangeDetail.class.getName(), "RecordNo", 0L, "00000");
            inviteTask.setMallid(request.getMallID());
            inviteTask.setRecordNo(recordNo);
            inviteTask.setUserId(request.getUserId());
            inviteTask.setTaskNo(taskInfo.getTaskNo());
            inviteTask.setTaskName(taskInfo.getTaskName());
            inviteTask.setTaskIcon(taskInfo.getTaskIcon());
            inviteTask.setStatusUpdateTime(nowDate);
            inviteTask.setMobile(userData.getData().getMobile());
            inviteTask.setTaskClassification(taskInfo.getTaskClassification());
            inviteTask.setTaskForm(taskInfo.getTaskForm());
            inviteTask.setEnergyValue(taskInfo.getTaskEnergy());
            inviteTask.setAuditStatus(TaskAuditStatusEnum.NO_AUDIT.getCode());
            inviteTask.setRewardResult(TaskRewardResultEnum.WAIT_RECEIVE.getCode());

            if(taskInfo.getTaskForm().equals(TaskFormEnum.TimedReading.getCode())){
                inviteTask.setAchievementValue(String.valueOf(request.getPageId()));
                inviteTask.setAchievementValueDes(achievementValueDes);

            }else if(taskInfo.getTaskForm().equals(TaskFormEnum.ScanCheckIn.getCode())) {
                //达成值 打卡点名称
                inviteTask.setAchievementValueDes(request.getPointId());
                //达成值描述，具体打卡点名称
                inviteTask.setAchievementValue(achievementValueDes);

            }else if(taskInfo.getTaskForm().equals(TaskFormEnum.SignIn.getCode())){
                inviteTask.setAchievementValue(TaskFormEnum.SignIn.getDesc());
                inviteTask.setAchievementValueDes(TaskFormEnum.SignIn.getDesc());
                //连续签到 增加积分
                if(taskInfo.getContinuousSignIn() != null && taskInfo.getExtraEnergy() != null){
                    var now= LocalDateTime.now();
                    var endTime= LocalDateTime.of(now.getYear(),now.getMonth(),now.getDayOfMonth(),0,0,0);
                    var startTime= endTime.minusDays( taskInfo.getContinuousSignIn() - 1);
                    List<Integer> auditStatusList = new ArrayList<>(){{
                        add(TaskAuditStatusEnum.WAIT_AUDIT.getCode());
                        add(TaskAuditStatusEnum.SUCCESS.getCode());
                        add(TaskAuditStatusEnum.NO_AUDIT.getCode());
                    }};
                    Criteria userTaskWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("TaskNo").is(taskInfo.getTaskNo())
                            .and("UserId").is(request.getUserId()).and("AuditStatus").in(auditStatusList).and("TaskForm").is(taskInfo.getTaskForm());
                    Criteria endTimeWhere = Criteria.where("CreateTime").gte(startTime);
                    Criteria startTimeWhere = Criteria.where("CreateTime").lt(endTime);
                    userTaskWhere.andOperator(startTimeWhere, endTimeWhere);
                    long signCount = taskProgressRepository.count(userTaskWhere);
                    if(signCount == taskInfo.getContinuousSignIn() - 1){
                        inviteTask.setEnergyValue(taskInfo.getTaskEnergy() + taskInfo.getExtraEnergy());
                    }
                }

            }else if(taskInfo.getTaskForm().equals(TaskFormEnum.Walking.getCode())){
                inviteTask.setAchievementValue(String.valueOf(request.getStepNumber()));
                inviteTask.setAchievementValueDes(String.valueOf(request.getStepNumber()));

            }else if(taskInfo.getTaskForm().equals(TaskFormEnum.PhotoUpload.getCode()) || taskInfo.getTaskForm().equals(TaskFormEnum.BringCup.getCode())){
                inviteTask.setAchievementValue("图片");
                inviteTask.setAchievementValueDes(request.getImgUrl());
                //待审核 待激活
                inviteTask.setAuditStatus(TaskAuditStatusEnum.WAIT_AUDIT.getCode());
                inviteTask.setRewardResult(TaskRewardResultEnum.WAIT_INIT.getCode());

            }else if(taskInfo.getTaskForm().equals(TaskFormEnum.GreenConsumption.getCode())){
                inviteTask.setAchievementValue(achievementValueDes);
                inviteTask.setAchievementValueRemark(String.valueOf(request.getShopId()));
                inviteTask.setAchievementValueDes(request.getImgUrl());
                inviteTask.setEnergyValue(null);//未审核，无能量
                //待审核 待激活
                inviteTask.setAuditStatus(TaskAuditStatusEnum.WAIT_AUDIT.getCode());
                inviteTask.setRewardResult(TaskRewardResultEnum.WAIT_INIT.getCode());
            }

            if(config.getEnergyLife() != null && config.getEnergyLife() > 0){
                inviteTask.setExpirationTime(nowDate.plusDays(config.getEnergyLife()));
            }
            taskProgressRepository.saveEntity(inviteTask);

            if(taskInfo.getTaskForm().equals(TaskFormEnum.Walking.getCode())){
                //步数 发碳
                HJCarbonDetail carbonInfo = HJCarbonDetail.CreateEntity(HJCarbonDetail.class);
                carbonInfo.setMallid(request.getMallID());
                carbonInfo.setUserId(request.getUserId());
                carbonInfo.setMobile(userData.getData().getMobile());
                carbonInfo.setTaskIcon(taskInfo.getTaskIcon());
                carbonInfo.setTaskNo(taskInfo.getTaskNo());
                carbonInfo.setTaskName(taskInfo.getTaskName());
                var energyNo = autoIncrementedStringRepository.
                        getNextCode("111", 100000, HJCarbonDetail.class.getName(), "CarbonNo", 0L, "000000");
                carbonInfo.setCarbonNo(energyNo);
                carbonInfo.setTaskRecordNo(recordNo);
                carbonInfo.setTaskForm(taskInfo.getTaskForm());
                carbonInfo.setAchievementValue((int)request.getStepNumber());
//                carbonInfo.setGrantStatus(CarbonDetailStatusEnum.FAIL.getCode());
                carbonInfo.setGrantStatus(CarbonDetailStatusEnum.SUCCESS.getCode());
                carbonInfo.setExchangeTime(LocalDateTime.now());

                Double carbonValue = request.getStepNumber() * WALKING_SCENE_CARBON;
                BigDecimal bd = new BigDecimal(Double.toString(carbonValue));
                bd = bd.setScale(4, RoundingMode.HALF_UP);
                carbonInfo.setCarbonValue(bd.doubleValue());

                carbonDetailRepository.saveEntity(carbonInfo);
                userEnergyRepository.modifyCarbonValue(request.getMallID(), request.getUserId(), bd.doubleValue(), taskInfo.getTaskForm());

                //region 注释 绿豆芽 换碳
//                var mallRequest = new GetMallInfoRequest();
//                mallRequest.setMallid(request.getMallID());
//                var mallInfo = mallServiceClient.GetMallInfo(mallRequest);
//                if(mallInfo == null || mallInfo.getData() == null){
//                    throw new BizException(0, "未查询到当前商场信息");
//                }
//
//                var queryRes = trdApiClient.AnyMallCard(new AnyRequest() {{
//                    setMallID(request.getMallID());
//                    setMethod("sceneCarbon");
//                    setArgs(new ArrayList<>() {{
//                        add(TaskFormEnum.Walking.getDesc());
//                        add("102");
//                        add("默认");
//                        add("出行");
//                        add(String.valueOf(request.getStepNumber()));
//                        add(userData.getData().getMobile());
//                        add(formatImgUrl(userData.getData().getAvatar()));
//                        add(userData.getData().getNickName());
//                        add(energyNo);
//                        add(String.valueOf(request.getMallID()));
//                        add(StringUtils.isNotEmpty(mallInfo.getData().MallName) ? mallInfo.getData().MallName : "");
//                    }});
//                }});
//                String queryMsg = StringUtils.isNotEmpty(queryRes.getMessage()) ? queryRes.getMessage() :  "";
//                if(queryRes.getCode() != 1 || queryRes.getData() == null){
//                    throw new BizException(0, queryMsg);
//                }
//
//                var queryResData = queryRes.getFormatData(SceneCarbonRes.class);
//                if(queryResData == null){
//                    //查询失败
//                    throw new BizException(0, "发放失败");
//                }
                //endregion

//                HJCarbonDetail dbCarbon = carbonInfo.CreateEntity();
//                dbCarbon.setRefOrderID(queryResData.getLvdoyaOrderId());
//                dbCarbon.setCarbonValue(queryResData.getCarbonNum());
//                dbCarbon.setGrantStatus(CarbonDetailStatusEnum.SUCCESS.getCode());
//                dbCarbon.setExchangeTime(LocalDateTime.now());
//                carbonDetailRepository.saveEntity(dbCarbon);
//
//                userEnergyRepository.modifyCarbonValue(request.getMallID(), request.getUserId(), queryResData.getCarbonNum(), taskInfo.getTaskForm());
            }

            return inviteTask.getEnergyValue();
        }finally {
            redisTemplate.remove(redisKey);
        }
    }


    /**
     * 查询邀新人信息
     */
    public InvitedUserResponse getInvitedUser(InviteNewHelpRequest request){
        if(request.getMallID() <= 0 || request.getInviteUID() <= 0){
            throw new BizException(-2, "参数异常");
        }
        //邀请人信息
        var inviteUserData = clientUser.getUser(new GetUserRequest(request.getMallID(), "", request.getInviteUID()));
        if (inviteUserData.getCode() != 1) {
            throw new BizException(inviteUserData.getCode(), inviteUserData.getMessage());
        }
        InvitedUserResponse userResponse = new InvitedUserResponse();
        userResponse.setUserName(inviteUserData.getData().getUserName());
        userResponse.setID(inviteUserData.getData().getID());
        userResponse.setNickName(inviteUserData.getData().getNickName());
        userResponse.setAvatar(inviteUserData.getData().getAvatar());
        return userResponse;
    }


    /**
     * 邀新助力
     */
    public Boolean inviteNewHelp(InviteNewHelpRequest request){

        if(request.getMallID() <= 0 || request.getUserId() <= 0 || request.getInviteUID() <= 0){
            throw new BizException(-2, "参数异常");
        }
        if(request.getUserId() == request.getInviteUID()){
            throw new BizException(-2, "不能自我助力");
        }
        HJGreenEnergyConfig config = energyConfigRepository.queryOneByMallId(request.getMallID());
        if(config == null){
            throw new BizException(0, "未查询到基础配置");
        }

        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId()).and("TaskStatus").is(TaskStatusEnum.NORMAL.getCode());
        var taskInfo = taskConfigRepository.queryOne(baseConfigWhere);

        if(taskInfo == null || taskInfo.getTaskType() == null || !taskInfo.getTaskForm().equals(TaskFormEnum.Invite.getCode())){
            throw new BizException(0, "未查询到相关配置");
        }

        //邀请人信息
        var inviteUserData = clientUser.getUser(new GetUserRequest(request.getMallID(), "", request.getInviteUID()));
        if (inviteUserData.getCode() != 1) {
            throw new BizException(inviteUserData.getCode(), inviteUserData.getMessage());
        }

        //助力人信息
        var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), "", request.getUserId()));
        if (userData.getCode() != 1) {
            throw new BizException(userData.getCode(), userData.getMessage());
        }
        //查询是否已助力
        long helpCount = taskProgressRepository.getInviteNewHelp(request.getMallID(), request.getUserId(), request.getInviteUID(), taskInfo.getTaskNo());
        if(helpCount > 0){
            throw new BizException(CodeEnum.BIZ_ENERGY_INVITE_HELP);
        }
        //查询 邀新次数、助力次数
        //todo 查询是否超上限
        if(taskInfo.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
            //单次任务 //查询当前任务ID，所有已激活任务(待领取、领取成功、已过期)
            if(taskInfo.getTaskLimit() != null && taskInfo.getTaskLimit() > 0){
                long inviteTaskCount = taskProgressRepository.getCountByTaskNo(request.getMallID(), request.getInviteUID(), taskInfo.getTaskNo(), false, TaskFormEnum.Invite.getCode());
                if(inviteTaskCount >= taskInfo.getTaskLimit()){
                    throw new BizException(CodeEnum.BIZ_ENERGY_INVITE_HELP_LIMIT);
                }
            }
            if(taskInfo.getBeInviteLimit() != null && taskInfo.getBeInviteLimit() > 0){
                long beInviteTaskCount = taskProgressRepository.getCountByTaskNo(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), false, TaskFormEnum.BeInvite.getCode());
                if(beInviteTaskCount >= taskInfo.getBeInviteLimit()){
                    throw new BizException(CodeEnum.BIZ_ENERGY_INVITE_LIMIT_HELP);
                }
            }
        }else if(taskInfo.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
            //周期任务，当日参与次数
            if(taskInfo.getTaskLimit() != null && taskInfo.getTaskLimit() > 0){
                long inviteTaskCount = taskProgressRepository.getCountByTaskNo(request.getMallID(), request.getInviteUID(), taskInfo.getTaskNo(), true, TaskFormEnum.Invite.getCode());
                if(inviteTaskCount >= taskInfo.getTaskLimit()){
                    throw new BizException(CodeEnum.BIZ_ENERGY_INVITE_HELP_LIMIT);
                }
            }
            if(taskInfo.getBeInviteLimit() != null && taskInfo.getBeInviteLimit() > 0){
                long beInviteTaskCount = taskProgressRepository.getCountByTaskNo(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), true, TaskFormEnum.BeInvite.getCode());
                if(beInviteTaskCount >= taskInfo.getBeInviteLimit()){
                    throw new BizException(CodeEnum.BIZ_ENERGY_INVITE_LIMIT_HELP);
                }
            }

            //todo 每周次数限制
            if(taskInfo.getWeekLimit() != null && taskInfo.getWeekLimit() > 0){
                long inviteWeekCount = taskProgressRepository.getWeekCountByTaskNo(request.getMallID(), request.getInviteUID(), taskInfo.getTaskNo(), TaskFormEnum.Invite.getCode());
                if(inviteWeekCount >= taskInfo.getWeekLimit()){
                    throw new BizException(CodeEnum.BIZ_ENERGY_TASK_WEEK_LIMIT);
                }
                long beInviteWeekCount = taskProgressRepository.getWeekCountByTaskNo(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), TaskFormEnum.BeInvite.getCode());
                if(beInviteWeekCount >= taskInfo.getWeekLimit()){
                    throw new BizException(CodeEnum.BIZ_ENERGY_TASK_WEEK_LIMIT);
                }
            }
        }

        //todo 防止异常创建 绿能账户
        String lockKey = String.format("HJ_Energy_User_Lock:%d_%d", request.getMallID(), request.getUserId());
        if (redisUtils.getLock(lockKey, 1, 3000L)) {
            try {
                HJUserEnergy userEnergy = userEnergyRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId()), true);
                if(userEnergy == null){
                    //助力人绿能账户激活
                    userEnergy = HJUserEnergy.CreateEntity(HJUserEnergy.class);
                    userEnergy.setMallid(request.getMallID());
                    userEnergy.setUserId(userData.getData().getID());
                    userEnergy.setMobile(userData.getData().getMobile());
                    userEnergy.setUserName(userData.getData().getUserName());
                    userEnergy.setNickName(userData.getData().getNickName());
                    userEnergy.setActivationTime(LocalDateTime.now());
                    userEnergy.setTotalEnergyValue(0L);
                    userEnergy.setTotalCarbonValue(0L);
                    userEnergy.setActivationSource(EnergyActivationSourceEnum.COMPLETE_TASK.getCode());
                    userEnergyRepository.saveEntity(userEnergy);
                }
            } finally {
                redisUtils.releaseLock(lockKey);
            }
        }else{
            throw new BizException(0, "操作频繁，稍后再试");
        }


        //助力，任务进度表
        LocalDateTime nowDate = LocalDateTime.now();
        HJTaskProgress inviteTask = HJTaskProgress.CreateEntity(HJTaskProgress.class);
        var inviteNo = autoIncrementedStringRepository.
                getNextCode("11", 100000, HJExchangeDetail.class.getName(), "RecordNo", 0L, "00000");
        inviteTask.setMallid(request.getMallID());
        inviteTask.setRecordNo(inviteNo);
        inviteTask.setUserId(request.getInviteUID());
        inviteTask.setTaskNo(taskInfo.getTaskNo());
        inviteTask.setTaskName(taskInfo.getTaskName());
        inviteTask.setTaskIcon(taskInfo.getTaskIcon());
        inviteTask.setStatusUpdateTime(nowDate);
        inviteTask.setMobile(inviteUserData.getData().getMobile());
        inviteTask.setTaskClassification(taskInfo.getTaskClassification());
        inviteTask.setTaskForm(taskInfo.getTaskForm());
        inviteTask.setAchievementValue(request.getUserId().toString());
        inviteTask.setAchievementValueDes(userData.getData().getNickName());
        inviteTask.setAvatar(userData.getData().getAvatar());
        inviteTask.setEnergyValue(taskInfo.getTaskEnergy());
        inviteTask.setAuditStatus(TaskAuditStatusEnum.NO_AUDIT.getCode());
        inviteTask.setRewardResult(TaskRewardResultEnum.WAIT_RECEIVE.getCode());
        if(config.getEnergyLife() != null && config.getEnergyLife() > 0){
            inviteTask.setExpirationTime(nowDate.plusDays(config.getEnergyLife()));
        }
        taskProgressRepository.saveEntity(inviteTask);

        HJTaskProgress beInviteTask = HJTaskProgress.CreateEntity(HJTaskProgress.class);
        var beInviteNo = autoIncrementedStringRepository.
                getNextCode("11", 100000, HJExchangeDetail.class.getName(), "RecordNo", 0L, "00000");
        beInviteTask.setMallid(request.getMallID());
        beInviteTask.setRecordNo(beInviteNo);
        beInviteTask.setUserId(request.getUserId());
        beInviteTask.setTaskNo(taskInfo.getTaskNo());
        beInviteTask.setTaskName(taskInfo.getTaskName());
        beInviteTask.setTaskIcon(taskInfo.getTaskIcon());
        beInviteTask.setStatusUpdateTime(nowDate);
        beInviteTask.setMobile(userData.getData().getMobile());
        beInviteTask.setTaskClassification(taskInfo.getTaskClassification());
        beInviteTask.setTaskForm(TaskFormEnum.BeInvite.getCode());//助力人
        beInviteTask.setAchievementValue(String.valueOf(request.getInviteUID()));
        beInviteTask.setAchievementValueDes(inviteUserData.getData().getNickName());
        beInviteTask.setAvatar(inviteUserData.getData().getAvatar());
        beInviteTask.setEnergyValue(taskInfo.getBeInviteEnergy());
        beInviteTask.setAuditStatus(TaskAuditStatusEnum.NO_AUDIT.getCode());
        beInviteTask.setRewardResult(TaskRewardResultEnum.WAIT_RECEIVE.getCode());
        if(config.getEnergyLife() != null && config.getEnergyLife() > 0){
            beInviteTask.setExpirationTime(nowDate.plusDays(config.getEnergyLife()));
        }
        taskProgressRepository.saveEntity(beInviteTask);

        return true;
    }

    /**
     * 邀新任务详情
     */
    public GetInviteTaskDetailResponse getInviteTaskDetail(BaseMallIDRequest request){
        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("taskForm").is(TaskFormEnum.Invite.getCode())
                .and("TaskStatus").is(TaskStatusEnum.NORMAL.getCode());
        var baseConfig = taskConfigRepository.queryOne(baseConfigWhere);
        if(baseConfig != null){
            return ModelConverterUtil.toVo(baseConfig, GetInviteTaskDetailResponse.class);
        }
        throw new BizException(0, "未查询到基础配置");
    }

    /**
     * 查询是否已助力
     */
    public Boolean hasHelp(InviteNewHelpRequest request){

        if(request.getMallID() <= 0 || request.getUserId() <= 0 || request.getInviteUID() <= 0){
            throw new BizException(-2, "参数异常");
        }
        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId()).and("TaskStatus").is(TaskStatusEnum.NORMAL.getCode());
        var taskInfo = taskConfigRepository.queryOne(baseConfigWhere);

        if(taskInfo == null || taskInfo.getTaskType() == null || !taskInfo.getTaskForm().equals(TaskFormEnum.Invite.getCode())){
            throw new BizException(0, "未查询到相关配置");
        }
        //查询是否已助力
        long helpCount = taskProgressRepository.getInviteNewHelp(request.getMallID(), request.getUserId(), request.getInviteUID(), taskInfo.getTaskNo());
        if(helpCount > 0){
            throw new BizException(CodeEnum.BIZ_ENERGY_INVITE_HELP);
        }
        if(taskInfo.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
            //单次任务 //查询当前任务ID，所有已激活任务(待领取、领取成功、已过期)
            if(taskInfo.getTaskLimit() != null && taskInfo.getTaskLimit() > 0){
                long inviteTaskCount = taskProgressRepository.getCountByTaskNo(request.getMallID(), request.getInviteUID(), taskInfo.getTaskNo(), false, TaskFormEnum.Invite.getCode());
                if(inviteTaskCount >= taskInfo.getTaskLimit()){
                    throw new BizException(CodeEnum.BIZ_ENERGY_INVITE_HELP_LIMIT);
                }
            }
            if(taskInfo.getBeInviteLimit() != null && taskInfo.getBeInviteLimit() > 0){
                long beInviteTaskCount = taskProgressRepository.getCountByTaskNo(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), false, TaskFormEnum.BeInvite.getCode());
                if(beInviteTaskCount >= taskInfo.getBeInviteLimit()){
                    throw new BizException(CodeEnum.BIZ_ENERGY_INVITE_LIMIT_HELP);
                }
            }
        }else if(taskInfo.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
            //周期任务，当日参与次数
            if(taskInfo.getTaskLimit() != null && taskInfo.getTaskLimit() > 0){
                long inviteTaskCount = taskProgressRepository.getCountByTaskNo(request.getMallID(), request.getInviteUID(), taskInfo.getTaskNo(), true, TaskFormEnum.Invite.getCode());
                if(inviteTaskCount >= taskInfo.getTaskLimit()){
                    throw new BizException(CodeEnum.BIZ_ENERGY_INVITE_HELP_LIMIT);
                }
            }
            if(taskInfo.getBeInviteLimit() != null && taskInfo.getBeInviteLimit() > 0){
                long beInviteTaskCount = taskProgressRepository.getCountByTaskNo(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), true, TaskFormEnum.BeInvite.getCode());
                if(beInviteTaskCount >= taskInfo.getBeInviteLimit()){
                    throw new BizException(CodeEnum.BIZ_ENERGY_INVITE_LIMIT_HELP);
                }
            }

            //todo 每周次数限制
            if(taskInfo.getWeekLimit() != null && taskInfo.getWeekLimit() > 0){
                long inviteWeekCount = taskProgressRepository.getWeekCountByTaskNo(request.getMallID(), request.getInviteUID(), taskInfo.getTaskNo(), TaskFormEnum.Invite.getCode());
                if(inviteWeekCount >= taskInfo.getWeekLimit()){
                    throw new BizException(CodeEnum.BIZ_ENERGY_TASK_WEEK_LIMIT);
                }
                long beInviteWeekCount = taskProgressRepository.getWeekCountByTaskNo(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), TaskFormEnum.BeInvite.getCode());
                if(beInviteWeekCount >= taskInfo.getWeekLimit()){
                    throw new BizException(CodeEnum.BIZ_ENERGY_TASK_WEEK_LIMIT);
                }
            }
        }
        return true;
    }

    /**
     * 任务记录列表
     * 自带杯
     * 步行
     */
    public GetTaskProgressResponse getTaskProgressList(GetTaskProgressListRequest request){
        request.setUserId(LoginUtil.getUserId());
        if(request.getUserId() <= 0 || request.getTaskForm() == null || request.getTaskForm() <= 0){
            throw new BizException(-2, "参数异常");
        }
        var result = new GetTaskProgressResponse();

        //todo 防止异常创建 绿能账户
        String lockKey = String.format("HJ_Energy_User_Lock:%d_%d", request.getMallID(), request.getUserId());
        if (redisUtils.getLock(lockKey, 1, 3000L)) {
            try {

                HJUserEnergy userEnergy = userEnergyRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId()), true);
                if(userEnergy == null){
//            throw new BizException(-2, "参数异常");
                    var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), "", request.getUserId()));
                    if (userData.getCode() != 1) {
                        throw new BizException(userData.getCode(), userData.getMessage());
                    }
                    //助力人绿能账户激活
                    userEnergy = HJUserEnergy.CreateEntity(HJUserEnergy.class);
                    userEnergy.setMallid(request.getMallID());
                    userEnergy.setUserId(userData.getData().getID());
                    userEnergy.setMobile(userData.getData().getMobile());
                    userEnergy.setUserName(userData.getData().getUserName());
                    userEnergy.setNickName(userData.getData().getNickName());
                    userEnergy.setActivationTime(LocalDateTime.now());
                    userEnergy.setTotalEnergyValue(0L);
                    userEnergy.setTotalCarbonValue(0L);
                    userEnergy.setActivationSource(EnergyActivationSourceEnum.QUERY.getCode());
                    userEnergyRepository.saveEntity(userEnergy);
                }
                if(request.getTaskForm().equals(TaskFormEnum.Walking.getCode())){
                    result.setTotalCarbonValue(Math.abs(userEnergy.getWalkingCarbonValue()));
                }else if(request.getTaskForm().equals(TaskFormEnum.BringCup.getCode())){
                    result.setTotalCarbonValue(Math.abs(userEnergy.getCupCarbonValue()));
                }

            } finally {
                redisUtils.releaseLock(lockKey);
            }
        }else{
            throw new BizException(0, "操作频繁，稍后再试");
        }



        Pager<GetTaskProgressResponse.TaskProgressModel> pageInfo = taskProgressRepository.qryTaskProgressListPage(request);

        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId()).and("TaskForm").is(request.getTaskForm());
        long totalEnergy = taskProgressRepository.sum(criteria, "EnergyValue", HJTaskProgress::getEnergyValue, "UserId").longValue();
        if(request.getTaskForm().equals(TaskFormEnum.BringCup.getCode())){
            criteria.and("AuditStatus").is(TaskAuditStatusEnum.SUCCESS.getCode());
        }
        long totalCount = taskProgressRepository.count(criteria);
        result.setTotalCount(totalCount);

        result.setTotalEnergyValue(totalEnergy);

        if(pageInfo != null && pageInfo.getData() != null){
            result.setProgressList(pageInfo.getData());
        }
        return result;
    }

    /**
     * 获取微信步数
     */
    public GetWeChatStepInfoResponse getWeChatStepInfo(GetWeChatDataRequest request){

        if(StringUtils.isEmpty(request.getIv()) || StringUtils.isEmpty(request.getAppId())
                || StringUtils.isEmpty(request.getCode()) || StringUtils.isEmpty(request.getAppId())){
            throw new BizException(-2, "参数异常");
        }
        HJGreenEnergyConfig config = energyConfigRepository.queryOneByMallId(request.getMallID());
        if(config == null){
            throw new BizException(0, "未查询到基础配置");
        }
        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("TaskStatus").is(TaskStatusEnum.NORMAL.getCode())
                .and("taskForm").is(TaskFormEnum.Walking.getCode()).and(DBConsts.ID).is(request.getId());
        var taskInfo = taskConfigRepository.queryOne(baseConfigWhere);
        if(taskInfo == null || taskInfo.getTaskType() == null){
            throw new BizException(0, "未查询到相关配置");
        }

        //用户信息
        var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), "", request.getUserId()));
        if (userData.getCode() != 1) {
            throw new BizException(userData.getCode(), userData.getMessage());
        }

        GetWeChatStepInfoResponse result = new GetWeChatStepInfoResponse();

        //region 获取微信步数
        var decryptRes = liteAppClient.DecryptWeChatData(new DecryptWeChatDataRequest() {{
            setMallId(request.getMallID());
            setAppId(request.getAppId());
            setCode(request.getCode());
            setEncryptedData(request.getEncryptedData());
            setIv(request.getIv());

        }});
        if (decryptRes.getCode() != 1) {
            throw new BizException(decryptRes.getCode(), decryptRes.getMessage());
        }
        var data = decryptRes.getData().convert(StepInfoListResponse.class);
        //endregion
        if (!CollectionUtils.isEmpty(data.getStepInfoList())) {
            result.setStepNumber(data.getStepInfoList().get(data.getStepInfoList().size()-1).getStep());
        }
        //校验是否达标
        if(taskInfo.getTaskConditions() != null && taskInfo.getTaskConditions() > result.getStepNumber()){
            result.setStepStatus(CodeEnum.BIZ_ENERGY_TASK_WALKING_FAIL.getCode());
            result.setStatusDes(CodeEnum.BIZ_ENERGY_TASK_WALKING_FAIL.getDesc());
            return result;
        }

        //todo 查询是否超上限
        if(taskInfo.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
            long taskCount = taskProgressRepository.getCountByTaskNo(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), false, taskInfo.getTaskForm());
            //单次任务 //查询当前任务ID，所有已激活任务(待领取、领取成功、已过期)
            if(taskCount > 0){
                result.setStepStatus(CodeEnum.BIZ_ENERGY_TASK_LIMIT.getCode());
                result.setStatusDes(CodeEnum.BIZ_ENERGY_TASK_LIMIT.getDesc());
                return result;
            }
        }else if(taskInfo.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
            //周期任务，当日参与次数
            long taskCount = taskProgressRepository.getCountByTaskNo(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), true, taskInfo.getTaskForm());
            if(taskInfo.getTaskForm().equals(TaskFormEnum.Walking.getCode()) || taskInfo.getTaskForm().equals(TaskFormEnum.SignIn.getCode())){
                //步行周期任务，每日一次
                if(taskCount > 0) {
                    result.setStepStatus(CodeEnum.BIZ_ENERGY_TASK_LIMIT.getCode());
                    result.setStatusDes(CodeEnum.BIZ_ENERGY_TASK_LIMIT.getDesc());
                    return result;
                }
            }
            if(taskInfo.getTaskLimit() != null && taskCount > 0 && taskInfo.getTaskLimit() > 0){
                if(taskCount >= taskInfo.getTaskLimit()){
                    result.setStepStatus(CodeEnum.BIZ_ENERGY_TASK_LIMIT.getCode());
                    result.setStatusDes(CodeEnum.BIZ_ENERGY_TASK_LIMIT.getDesc());
                    return result;
                }
            }
            //todo 每周次数限制
            if(taskInfo.getWeekLimit() != null && taskInfo.getWeekLimit() > 0){
                long weekCount = taskProgressRepository.getWeekCountByTaskNo(request.getMallID(), request.getUserId(), taskInfo.getTaskNo(), taskInfo.getTaskForm());
                if(weekCount >= taskInfo.getWeekLimit()){
                    result.setStepStatus(CodeEnum.BIZ_ENERGY_TASK_WEEK_LIMIT.getCode());
                    result.setStatusDes(CodeEnum.BIZ_ENERGY_TASK_WEEK_LIMIT.getDesc());
                    return result;
                }
            }
        }

        //todo 防止异常创建 绿能账户
        String lockKey = String.format("HJ_Energy_User_Lock:%d_%d", request.getMallID(), request.getUserId());
        if (redisUtils.getLock(lockKey, 1, 3000L)) {
            try {

                HJUserEnergy userEnergy = userEnergyRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId()), true);
                if(userEnergy == null){
                    //助力人绿能账户激活
                    userEnergy = HJUserEnergy.CreateEntity(HJUserEnergy.class);
                    userEnergy.setMallid(request.getMallID());
                    userEnergy.setUserId(userData.getData().getID());
                    userEnergy.setMobile(userData.getData().getMobile());
                    userEnergy.setUserName(userData.getData().getUserName());
                    userEnergy.setNickName(userData.getData().getNickName());
                    userEnergy.setActivationTime(LocalDateTime.now());
                    userEnergy.setTotalEnergyValue(0L);
                    userEnergy.setTotalCarbonValue(0L);
                    userEnergy.setActivationSource(EnergyActivationSourceEnum.COMPLETE_TASK.getCode());
                    userEnergyRepository.saveEntity(userEnergy);
                }

            } finally {
                redisUtils.releaseLock(lockKey);
            }
        }else{
            throw new BizException(0, "操作频繁，稍后再试");
        }



        //任务进度表
        LocalDateTime nowDate = LocalDateTime.now();
        HJTaskProgress inviteTask = HJTaskProgress.CreateEntity(HJTaskProgress.class);
        var recordNo = autoIncrementedStringRepository.
                getNextCode("11", 100000, HJExchangeDetail.class.getName(), "RecordNo", 0L, "00000");
        inviteTask.setMallid(request.getMallID());
        inviteTask.setRecordNo(recordNo);
        inviteTask.setUserId(request.getUserId());
        inviteTask.setTaskNo(taskInfo.getTaskNo());
        inviteTask.setTaskName(taskInfo.getTaskName());
        inviteTask.setTaskIcon(taskInfo.getTaskIcon());
        inviteTask.setStatusUpdateTime(nowDate);
        inviteTask.setMobile(userData.getData().getMobile());
        inviteTask.setTaskClassification(taskInfo.getTaskClassification());
        inviteTask.setTaskForm(taskInfo.getTaskForm());
        inviteTask.setEnergyValue(taskInfo.getTaskEnergy());
        inviteTask.setAuditStatus(TaskAuditStatusEnum.NO_AUDIT.getCode());
        inviteTask.setRewardResult(TaskRewardResultEnum.WAIT_RECEIVE.getCode());
        inviteTask.setAchievementValue(String.valueOf(result.getStepNumber()));
        inviteTask.setAchievementValueDes(String.valueOf(result.getStepNumber()));

        if(config.getEnergyLife() != null && config.getEnergyLife() > 0){
            inviteTask.setExpirationTime(nowDate.plusDays(config.getEnergyLife()));
        }
        taskProgressRepository.saveEntity(inviteTask);

        if(taskInfo.getTaskForm().equals(TaskFormEnum.Walking.getCode())){
            //步数 发碳
            HJCarbonDetail carbonInfo = HJCarbonDetail.CreateEntity(HJCarbonDetail.class);
            carbonInfo.setMallid(request.getMallID());
            carbonInfo.setUserId(request.getUserId());
            carbonInfo.setMobile(userData.getData().getMobile());
            carbonInfo.setTaskIcon(taskInfo.getTaskIcon());
            carbonInfo.setTaskNo(taskInfo.getTaskNo());
            carbonInfo.setTaskName(taskInfo.getTaskName());
            var energyNo = autoIncrementedStringRepository.
                    getNextCode("111", 100000, HJCarbonDetail.class.getName(), "CarbonNo", 0L, "000000");
            carbonInfo.setCarbonNo(energyNo);
            carbonInfo.setTaskRecordNo(recordNo);
            carbonInfo.setTaskForm(taskInfo.getTaskForm());
            carbonInfo.setAchievementValue(result.getStepNumber().intValue());
//            carbonInfo.setGrantStatus(CarbonDetailStatusEnum.FAIL.getCode());

            carbonInfo.setGrantStatus(CarbonDetailStatusEnum.SUCCESS.getCode());
            carbonInfo.setExchangeTime(LocalDateTime.now());

//            Double carbonValue = result.getStepNumber() * WALKING_SCENE_CARBON;
//            carbonInfo.setCarbonValue(carbonValue);

            Double carbonValue = result.getStepNumber() * WALKING_SCENE_CARBON;
            BigDecimal bd = new BigDecimal(Double.toString(carbonValue));
            bd = bd.setScale(4, RoundingMode.HALF_UP);
            carbonInfo.setCarbonValue(bd.doubleValue());

            carbonDetailRepository.saveEntity(carbonInfo);
            userEnergyRepository.modifyCarbonValue(request.getMallID(), request.getUserId(), bd.doubleValue(), taskInfo.getTaskForm());

            //region 注释 绿豆芽兑碳
//            var mallRequest = new GetMallInfoRequest();
//            mallRequest.setMallid(request.getMallID());
//            var mallInfo = mallServiceClient.GetMallInfo(mallRequest);
//            if(mallInfo != null && mallInfo.getData() != null){
//
//                var queryRes = trdApiClient.AnyMallCard(new AnyRequest() {{
//                    setMallID(request.getMallID());
//                    setMethod("sceneCarbon");
//                    setArgs(new ArrayList<>() {{
//                        add(TaskFormEnum.Walking.getDesc());
//                        add("102");
//                        add("默认");
//                        add("出行");
//                        add(String.valueOf(result.getStepNumber()));
//                        add(userData.getData().getMobile());
//                        add(formatImgUrl(userData.getData().getAvatar()));
//                        add(userData.getData().getNickName());
//                        add(energyNo);
//                        add(String.valueOf(request.getMallID()));
//                        add(StringUtils.isNotEmpty(mallInfo.getData().MallName) ? mallInfo.getData().MallName : "");
//                    }});
//                }});
//                if(queryRes.getCode() == 1 && queryRes.getData() != null){
//                    var queryResData = queryRes.getFormatData(SceneCarbonRes.class);
//                    if(queryResData != null){
//                        HJCarbonDetail dbCarbon = carbonInfo.CreateEntity();
//                        dbCarbon.setRefOrderID(queryResData.getLvdoyaOrderId());
//                        dbCarbon.setCarbonValue(queryResData.getCarbonNum());
//                        dbCarbon.setGrantStatus(CarbonDetailStatusEnum.SUCCESS.getCode());
//                        dbCarbon.setExchangeTime(LocalDateTime.now());
//                        carbonDetailRepository.saveEntity(dbCarbon);
//                        userEnergyRepository.modifyCarbonValue(request.getMallID(), request.getUserId(), queryResData.getCarbonNum(), taskInfo.getTaskForm());
//                    }
//                }
//
//            }
            //endregion
        }

        result.setStepStatus(CodeEnum.SUCCESS.getCode());
        result.setStatusDes(CodeEnum.SUCCESS.getDesc());
        return result;
    }




}

