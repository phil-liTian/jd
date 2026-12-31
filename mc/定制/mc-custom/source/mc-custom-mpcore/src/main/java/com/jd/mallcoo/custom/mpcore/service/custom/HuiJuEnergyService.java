package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.date.DateTime;
import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.enums.hj.*;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.response.hjenergy.SceneCarbonRes;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.*;
import com.jd.mallcoo.custom.mp.contract.request.shangjia.ParkPlateNoListReq;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.*;
import com.jd.mallcoo.custom.mp.contract.response.huiju.CouponInformationModel;
import com.jd.mallcoo.custom.mp.contract.response.shangjia.ParkPlateNoRecordModelRes;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.mpcore.client.paycenter.ClientPay;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.AnyRequest;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.ThirdApi;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetUserRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.hj.energy.*;
import com.jd.mallcoo.custom.mpcore.service.RedisUtils;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.CommonUploadUtil;
import com.jd.mallcoo.custom.mpcore.utils.ExcelUtil;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.ExportRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.*;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDateTime;
import java.time.Period;
import java.time.format.DateTimeFormatter;
import java.time.LocalDate;
import java.time.LocalTime;
import java.time.temporal.TemporalAdjusters;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class HuiJuEnergyService extends ServiceBase {
    @Autowired
    private ClientPay clientPay;
    @Autowired
    private ThirdApi trdApiClient;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private MallClient mallServiceClient;
    @Autowired
    private CommonUploadUtil commonUploadUtil;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    @Autowired
    private HJGreenEnergyConfigRepository greenEnergyConfigRepository;
    @Autowired
    private HJTaskConfigRepository taskConfigRepository;
    @Autowired
    private HJTaskProgressRepository taskProgressRepository;
    @Autowired
    private HJExchangeOrderRepository exchangeDetailRepository;
    @Autowired
    private HJEnergyDetailRepository energyDetailRepository;
    @Autowired
    private HJCarbonDetailRepository carbonDetailRepository;
    @Autowired
    private HJUserEnergyRepository userEnergyRepository;

    //猫酷发碳 单位 kg
    private static final Double BRING_CAP_SCENE_CARBON = 0.0948;
    private static final Double WALKING_SCENE_CARBON = 0.0001666;//0.7 * 0.238 / 1000;;

    /**
     * 定制项目统一 券投放渠道ID
     * 定制发券
     * 投放渠道 57
     * 发券/核销枚举 71
     */
    private final int customChannelID = 57;



    //region 查询任务分类
    /**
     * 查询任务分类
     */
    public Map<Integer, String> getTaskClassification( BaseMallIDRequest request){
        Map<Integer, String> result = new HashMap<>();
        result.put(TaskClassificationEnum.NewUser.getCode(), TaskClassificationEnum.NewUser.getDesc());
        result.put(TaskClassificationEnum.Invite.getCode(), TaskClassificationEnum.Invite.getDesc());
        result.put(TaskClassificationEnum.GreenTravel.getCode(), TaskClassificationEnum.GreenTravel.getDesc());
        result.put(TaskClassificationEnum.GreenConsumption.getCode(), TaskClassificationEnum.GreenConsumption.getDesc());
        result.put(TaskClassificationEnum.GreenLiving.getCode(), TaskClassificationEnum.GreenLiving.getDesc());
        result.put(TaskClassificationEnum.IKEA.getCode(), TaskClassificationEnum.IKEA.getDesc());
        return result;
    }

    /**
     * 查询任务形式
     */
    public Map<Integer, String> getTaskType(GetTaskTypeRequest request){

        Map<Integer, String> result = new HashMap<>();
        switch (request.getTaskClassification()){
            case 0:
                result.put(TaskFormEnum.UpgradeMembership.getCode(), TaskFormEnum.UpgradeMembership.getDesc());
                result.put(TaskFormEnum.Invite.getCode(), TaskFormEnum.Invite.getDesc());
                result.put(TaskFormEnum.Walking.getCode(), TaskFormEnum.Walking.getDesc());
                result.put(TaskFormEnum.BindEnergyPlate.getCode(), TaskFormEnum.BindEnergyPlate.getDesc());
                result.put(TaskFormEnum.EnergyPayment.getCode(), TaskFormEnum.EnergyPayment.getDesc());
                result.put(TaskFormEnum.TimedReading.getCode(), TaskFormEnum.TimedReading.getDesc());
                result.put(TaskFormEnum.EventEntry.getCode(), TaskFormEnum.EventEntry.getDesc());
                result.put(TaskFormEnum.PhotoUpload.getCode(), TaskFormEnum.PhotoUpload.getDesc());
                result.put(TaskFormEnum.ScanCheckIn.getCode(), TaskFormEnum.ScanCheckIn.getDesc());
                result.put(TaskFormEnum.GreenConsumption.getCode(), TaskFormEnum.GreenConsumption.getDesc());
                result.put(TaskFormEnum.SignIn.getCode(), TaskFormEnum.SignIn.getDesc());
                result.put(TaskFormEnum.BringCup.getCode(), TaskFormEnum.BringCup.getDesc());
                result.put(TaskFormEnum.Recycling.getCode(), TaskFormEnum.Recycling.getDesc());
                break;
            case 1:
                result.put(TaskFormEnum.UpgradeMembership.getCode(), TaskFormEnum.UpgradeMembership.getDesc());
                break;
            case 2:
                result.put(TaskFormEnum.Invite.getCode(), TaskFormEnum.Invite.getDesc());
                break;
            case 3:
                result.put(TaskFormEnum.Walking.getCode(), TaskFormEnum.Walking.getDesc());
                result.put(TaskFormEnum.BindEnergyPlate.getCode(), TaskFormEnum.BindEnergyPlate.getDesc());
                result.put(TaskFormEnum.EnergyPayment.getCode(), TaskFormEnum.EnergyPayment.getDesc());
                result.put(TaskFormEnum.TimedReading.getCode(), TaskFormEnum.TimedReading.getDesc());
                result.put(TaskFormEnum.EventEntry.getCode(), TaskFormEnum.EventEntry.getDesc());
                result.put(TaskFormEnum.PhotoUpload.getCode(), TaskFormEnum.PhotoUpload.getDesc());
                result.put(TaskFormEnum.ScanCheckIn.getCode(), TaskFormEnum.ScanCheckIn.getDesc());
                break;
            case 4:
                result.put(TaskFormEnum.GreenConsumption.getCode(), TaskFormEnum.GreenConsumption.getDesc());
                break;
            case 5:
                result.put(TaskFormEnum.SignIn.getCode(), TaskFormEnum.SignIn.getDesc());
                result.put(TaskFormEnum.BringCup.getCode(), TaskFormEnum.BringCup.getDesc());
                result.put(TaskFormEnum.Recycling.getCode(), TaskFormEnum.Recycling.getDesc());
                result.put(TaskFormEnum.TimedReading.getCode(), TaskFormEnum.TimedReading.getDesc());
                result.put(TaskFormEnum.EventEntry.getCode(), TaskFormEnum.EventEntry.getDesc());
                result.put(TaskFormEnum.PhotoUpload.getCode(), TaskFormEnum.PhotoUpload.getDesc());
                result.put(TaskFormEnum.ScanCheckIn.getCode(), TaskFormEnum.ScanCheckIn.getDesc());
                break;
            case 6:
                result.put(TaskFormEnum.TimedReading.getCode(), TaskFormEnum.TimedReading.getDesc());
                result.put(TaskFormEnum.EventEntry.getCode(), TaskFormEnum.EventEntry.getDesc());
                result.put(TaskFormEnum.PhotoUpload.getCode(), TaskFormEnum.PhotoUpload.getDesc());
                result.put(TaskFormEnum.ScanCheckIn.getCode(), TaskFormEnum.ScanCheckIn.getDesc());
                break;

        }

        return result;
    }

    //endregion

    //region 基础配置
    /**
     * 查询绿能基础配置
     */
    public GetGreenEnergyConfigResponse getGreenEnergyConfig(BaseMallIDRequest request){

        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = greenEnergyConfigRepository.queryOne(baseConfigWhere);
        if(baseConfig != null){
            //region 查询券中心剩余库存
            if(!CollectionUtils.isEmpty(baseConfig.getTreeSaplingModelList())){
               var dbCouponInfoList = baseConfig.getTreeSaplingModelList().stream()
                        .filter(model -> model.getRewardType() == 3)
                        .map(TreeSaplingModel::getRewardCouponInfo)
                        .collect(Collectors.toList());

                var couponList = RefreshCouponInfo(dbCouponInfoList);
                if(!CollectionUtils.isEmpty(couponList)){

                    for(TreeSaplingModel treeSaplingModel : baseConfig.getTreeSaplingModelList()){
                        var rewardCoupon = couponList.stream().filter(cModel -> cModel.getRuleID() == treeSaplingModel.getRewardCouponInfo().getRuleID()).findFirst().orElse(null);
                        if(rewardCoupon != null){
                            treeSaplingModel.getRewardCouponInfo().setStoreOverCount(rewardCoupon.getStoreOverCount());
                            treeSaplingModel.getRewardCouponInfo().setStoreCount(rewardCoupon.getStoreCount());
                            treeSaplingModel.getRewardCouponInfo().setPutInCount(rewardCoupon.getPutInCount());
                            treeSaplingModel.getRewardCouponInfo().setRemainCount(rewardCoupon.getRemainCount());
                        }
                    }
                }
            }
            //endregion

            return ModelConverterUtil.toVo(baseConfig, GetGreenEnergyConfigResponse.class);
        }
        return null;
    }

    /**
     * 编辑更新 推广配置
     */
    public Boolean updateExtendConfig(UpdateExtendConfigRequest request){

        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = greenEnergyConfigRepository.queryOne(baseConfigWhere);
        if(baseConfig == null){
            HJGreenEnergyConfig config = HJGreenEnergyConfig.CreateEntity(HJGreenEnergyConfig.class);
            config.setMallid(request.getMallID());
            config.setHomeBanners(new ArrayList<>());
            if(!CollectionUtils.isEmpty(request.getHomeBanners())){
                config.setHomeBanners(ModelConverterUtil.toVos(request.getHomeBanners(), BannerItemModel.class));
            }
            config.setCenterBanners(new ArrayList<>());
            if(!CollectionUtils.isEmpty(request.getCenterBanners())){
                config.setCenterBanners(ModelConverterUtil.toVos(request.getCenterBanners(), BannerItemModel.class));
            }
            config.setAdBanners(new ArrayList<>());
            if(!CollectionUtils.isEmpty(request.getAdBanners())){
                config.setAdBanners(ModelConverterUtil.toVos(request.getAdBanners(), BannerItemModel.class));
            }

            greenEnergyConfigRepository.saveEntity(config);
            return true;
        }
        HJGreenEnergyConfig dbConfig = baseConfig.CreateEntity();
        dbConfig.setHomeBanners(new ArrayList<>());
        if(!CollectionUtils.isEmpty(request.getHomeBanners())){
            dbConfig.setHomeBanners(ModelConverterUtil.toVos(request.getHomeBanners(), BannerItemModel.class));
        }
        dbConfig.setCenterBanners(new ArrayList<>());
        if(!CollectionUtils.isEmpty(request.getCenterBanners())){
            dbConfig.setCenterBanners(ModelConverterUtil.toVos(request.getCenterBanners(), BannerItemModel.class));
        }
        dbConfig.setAdBanners(new ArrayList<>());
        if(!CollectionUtils.isEmpty(request.getAdBanners())){
            dbConfig.setAdBanners(ModelConverterUtil.toVos(request.getAdBanners(), BannerItemModel.class));
        }
        greenEnergyConfigRepository.saveEntity(dbConfig);

        return true;
    }

    /**
     * 保存/更新 绿能清零规则
     */
    public Boolean saveClearRule(UpdateClearRuleRequest request){

        // 后台配置入参校验：开启清零后，日期/提醒/通知配置必须完整合法，避免脏配置导致定时任务空跑或异常
        validateClearRule(request);

        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = greenEnergyConfigRepository.queryOne(baseConfigWhere);

        EnergyClearRuleModel ruleModel = new EnergyClearRuleModel();
        ruleModel.setEnabled(request.getEnabled() != null && request.getEnabled());
        ruleModel.setClearMonth(request.getClearMonth());
        ruleModel.setClearDay(request.getClearDay());
        ruleModel.setEnergyEndMonth(request.getEnergyEndMonth());
        ruleModel.setEnergyEndDay(request.getEnergyEndDay());
        // 被清零绿能获取截止年偏移：0=当年，1=去年，2=前年；为空兜底为去年(1)，与历史默认口径一致
        ruleModel.setEnergyYearType(request.getEnergyYearType() != null ? request.getEnergyYearType() : 1);
        ruleModel.setClearReminders(new ArrayList<>());
        if(!CollectionUtils.isEmpty(request.getClearReminders())){
            ruleModel.setClearReminders(ModelConverterUtil.toVos(request.getClearReminders(), EnergyClearReminderModel.class));
        }
        ruleModel.setRemindEnabled(request.getRemindEnabled() != null && request.getRemindEnabled());
        ruleModel.setClearedNoticeEnabled(request.getClearedNoticeEnabled() != null && request.getClearedNoticeEnabled());
        ruleModel.setClearedNoticeTime(request.getClearedNoticeTime());

        // C端提示起始时间：由 clearReminders 中最大 advanceDays + remindTime 自动推算（即最早一次提醒时刻），无需运营手填
        ruleModel.setTipStartTime(calcTipStartTime(ruleModel));

        if(baseConfig == null){
            HJGreenEnergyConfig config = HJGreenEnergyConfig.CreateEntity(HJGreenEnergyConfig.class);
            config.setMallid(request.getMallID());
            config.setClearRule(ruleModel);
            greenEnergyConfigRepository.saveEntity(config);
            return true;
        }
        HJGreenEnergyConfig dbConfig = baseConfig.CreateEntity();
        dbConfig.setClearRule(ruleModel);
        greenEnergyConfigRepository.saveEntity(dbConfig);
        return true;
    }

    /**
     * 校验绿能清零规则配置。
     * <p>
     * 未开启清零(enabled=false)时不做强校验，允许先保存草稿；开启后必须满足：
     * <ul>
     *   <li>清零日、绿能截止日必须填写且为合法月日（不接受 2-29，避免仅闰年生效）；</li>
     *   <li>必须开启提醒且至少配置 1 条提醒规则（业务约束：无提醒则不清零，因此提醒是清零执行的前置条件）；</li>
     *   <li>每条提醒的提前天数 >= 0，提醒时间格式为 HH:mm:ss，且提前天数不允许重复；</li>
     *   <li>开启清零后通知时，通知时间必填且格式为 HH:mm:ss。</li>
     * </ul>
     */
    private void validateClearRule(UpdateClearRuleRequest request){
        if(!Boolean.TRUE.equals(request.getEnabled())){
            return;
        }

        validateMonthDay(request.getClearMonth(), request.getClearDay(), "清零日期");
        validateMonthDay(request.getEnergyEndMonth(), request.getEnergyEndDay(), "绿能截止日期");

        // 业务约束：无提醒不清零，故开启清零时必须配置提醒
        if(!Boolean.TRUE.equals(request.getRemindEnabled())){
            throw new BizException(-2, "开启绿能清零时必须开启清零提醒");
        }
        if(CollectionUtils.isEmpty(request.getClearReminders())){
            throw new BizException(-2, "清零提醒规则至少需要配置一条");
        }

        Set<Integer> advanceDaysSet = new HashSet<>();
        for(EnergyClearReminderDto reminder : request.getClearReminders()){
            if(reminder == null || reminder.getAdvanceDays() == null){
                throw new BizException(-2, "清零提醒规则的提前天数不能为空");
            }
            // 提前天数取值范围 1~364：
            // 下限 >0——等于 0 表示「清零当天提醒」，而清零执行任务与提醒任务同日运行，
            //   若执行早于 remindTime，台账已置为已清零，提醒将查不到待清零记录而永远推不出去；
            // 上限 <365——等于 365 时提醒日恰好回落到上一年清零日当天，
            //   resolveClearYear 会判定为上一年度清零周期，该条提醒永远命中不到、空跑。
            if(reminder.getAdvanceDays() < 1 || reminder.getAdvanceDays() > 364){
                throw new BizException(-2, "清零提醒规则的提前天数必须在 1~364 之间");
            }
            if(!advanceDaysSet.add(reminder.getAdvanceDays())){
                throw new BizException(-2, String.format("清零提醒规则的提前天数重复：%d", reminder.getAdvanceDays()));
            }
            validateTimeFormat(reminder.getRemindTime(),
                    String.format("提前%d天的提醒时间", reminder.getAdvanceDays()));
        }

        if(Boolean.TRUE.equals(request.getClearedNoticeEnabled())){
            validateTimeFormat(request.getClearedNoticeTime(), "清零后通知时间");
        }
    }

    /**
     * 校验月日组合合法性；按平年校验，避免配置 2-29 导致规则每 4 年才生效一次
     */
    private void validateMonthDay(Integer month, Integer day, String fieldName){
        if(month == null || day == null){
            throw new BizException(-2, String.format("%s不能为空", fieldName));
        }
        if(month < 1 || month > 12){
            throw new BizException(-2, String.format("%s的月份必须在 1~12 之间", fieldName));
        }
        if(day < 1 || day > 31){
            throw new BizException(-2, String.format("%s的日期必须在 1~31 之间", fieldName));
        }
        // 用平年(2001)校验，2-29/2-30/4-31 等非法组合直接拒绝
        try{
            LocalDate.of(2001, month, day);
        }catch(Exception ex){
            throw new BizException(-2, String.format("%s不是合法日期：%d月%d日", fieldName, month, day));
        }
    }

    /**
     * 校验 HH:mm:ss 时间格式
     */
    private void validateTimeFormat(String time, String fieldName){
        if(StringUtils.isBlank(time)){
            throw new BizException(-2, String.format("%s不能为空", fieldName));
        }
        try{
            LocalTime.parse(time, DateTimeFormatter.ofPattern("HH:mm:ss"));
        }catch(Exception ex){
            throw new BizException(-2, String.format("%s格式不正确，需为 HH:mm:ss", fieldName));
        }
    }

    /**
     * 计算 C端提示起始时间（yyyy-MM-dd HH:mm:ss）
     * 取 clearReminders 中最大 advanceDays 及其 remindTime（即最早一次提醒时刻）：
     * 起点 = 清零日.minusDays(maxAdvanceDays) 当天 + 该 remindTime。
     * 清零年份按“当年清零日已过则取次年”推算；无有效提醒配置时返回 null（getClearTip 不做起点限制）。
     */
    private String calcTipStartTime(EnergyClearRuleModel rule){
        if(rule.getClearMonth() == null || rule.getClearDay() == null){
            return null;
        }
        if(!Boolean.TRUE.equals(rule.getRemindEnabled()) || CollectionUtils.isEmpty(rule.getClearReminders())){
            return null;
        }
        Integer maxAdvanceDays = null;
        String earliestRemindTime = null;
        for(EnergyClearReminderModel reminder : rule.getClearReminders()){
            // 提前天数有效范围 1~364，与提醒任务口径保持一致（历史脏配置直接跳过）
            if(reminder == null || reminder.getAdvanceDays() == null
                    || reminder.getAdvanceDays() < 1 || reminder.getAdvanceDays() > 364){
                continue;
            }
            if(maxAdvanceDays == null || reminder.getAdvanceDays() > maxAdvanceDays){
                maxAdvanceDays = reminder.getAdvanceDays();
                earliestRemindTime = reminder.getRemindTime();
            }
        }
        if(maxAdvanceDays == null){
            return null;
        }
        LocalDateTime now = LocalDateTime.now();
        int clearYear = now.getYear();
        // 当年清零日已过（严格晚于）才取下一年，口径与执行侧 resolveClearYear 一致：
        // 清零日当天仍归属本年度，用 isAfter 而非 !isBefore，避免清零日零点即切次年、比执行侧早一天错位。
        if(now.isAfter(LocalDateTime.of(clearDateOf(clearYear, rule), LocalTime.MIN))){
            clearYear = clearYear + 1;
        }
        LocalDate clearDay = clearDateOf(clearYear, rule);
        LocalTime remindLocalTime = LocalTime.MIN;
        if(StringUtils.isNotBlank(earliestRemindTime)){
            try{
                remindLocalTime = LocalTime.parse(earliestRemindTime, DateTimeFormatter.ofPattern("HH:mm:ss"));
            }catch(Exception ignore){
                remindLocalTime = LocalTime.MIN;
            }
        }
        LocalDateTime tipStart = LocalDateTime.of(clearDay.minusDays(maxAdvanceDays), remindLocalTime);
        return tipStart.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
    }

    /**
     * 取指定年份的清零日。
     * <p>
     * 对历史脏配置（如 2 月 29 日落在平年）做退化兜底：取该月最后一天，
     * 避免 {@code LocalDate.of} 抛 {@code DateTimeException} 导致保存草稿(enabled=false 跳过强校验)时接口直接报错。
     */
    private LocalDate clearDateOf(int year, EnergyClearRuleModel rule){
        try{
            return LocalDate.of(year, rule.getClearMonth(), rule.getClearDay());
        }catch(Exception ex){
            return LocalDate.of(year, rule.getClearMonth(), 1).with(TemporalAdjusters.lastDayOfMonth());
        }
    }

    /**
     * 查询 绿能清零规则
     */
    public GetClearRuleResponse getClearRule(BaseMallIDRequest request){

        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = greenEnergyConfigRepository.queryOne(baseConfigWhere);
        if(baseConfig == null || baseConfig.getClearRule() == null){
            return null;
        }
        GetClearRuleResponse response = ModelConverterUtil.toVo(baseConfig.getClearRule(), GetClearRuleResponse.class);
        // 旧数据无 energyYearType 时兜底为去年(1)，与历史「清除去年之前绿能」口径保持一致
        if(response != null && response.getEnergyYearType() == null){
            response.setEnergyYearType(1);
        }
        return response;
    }

    /**
     * 编辑更新 皮肤配置
     */
    public Boolean updateSkinConfig(UpdateSkinTypeRequest request){

        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = greenEnergyConfigRepository.queryOne(baseConfigWhere);
        if(baseConfig == null){
            HJGreenEnergyConfig config = HJGreenEnergyConfig.CreateEntity(HJGreenEnergyConfig.class);
            config.setMallid(request.getMallID());
            config.setEnergySkinType(request.getEnergySkinType());
            config.setSaplingImage(request.getSaplingImage());
            config.setSeedImage(request.getSeedImage());
            config.setTreeImage(request.getTreeImage());
            greenEnergyConfigRepository.saveEntity(config);
            return true;
        }
        HJGreenEnergyConfig dbConfig = baseConfig.CreateEntity();
        dbConfig.setEnergySkinType(request.getEnergySkinType());
        dbConfig.setSaplingImage(request.getSaplingImage());
        dbConfig.setSeedImage(request.getSeedImage());
        dbConfig.setTreeImage(request.getTreeImage());
        greenEnergyConfigRepository.saveEntity(dbConfig);

        return true;
    }


    /**
     * 编辑更新 分享配置
     */
    public Boolean updateShareConfig(UpdateShareConfigRequest request){

        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = greenEnergyConfigRepository.queryOne(baseConfigWhere);
        if(baseConfig == null){
            HJGreenEnergyConfig config = HJGreenEnergyConfig.CreateEntity(HJGreenEnergyConfig.class);
            config.setMallid(request.getMallID());
            config.setShareImage(request.getShareImage());
            config.setShareTitle(request.getShareTitle());
            config.setShareContent(request.getShareContent());
            greenEnergyConfigRepository.saveEntity(config);
            return true;
        }
        HJGreenEnergyConfig dbConfig = baseConfig.CreateEntity();
        dbConfig.setShareImage(request.getShareImage());
        dbConfig.setShareTitle(request.getShareTitle());
        dbConfig.setShareContent(request.getShareContent());
        greenEnergyConfigRepository.saveEntity(dbConfig);

        return true;
    }


    /**
     * 编辑更新 活动攻略配置
     */
    public Boolean updateActivityGuide(UpdateActivityGuideRequest request){

        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = greenEnergyConfigRepository.queryOne(baseConfigWhere);
        if(baseConfig == null){
            HJGreenEnergyConfig config = HJGreenEnergyConfig.CreateEntity(HJGreenEnergyConfig.class);
            config.setMallid(request.getMallID());
            config.setActivityGuide(request.getActivityGuide());
            greenEnergyConfigRepository.saveEntity(config);
            return true;
        }
        HJGreenEnergyConfig dbConfig = baseConfig.CreateEntity();
        dbConfig.setActivityGuide(request.getActivityGuide());
        greenEnergyConfigRepository.saveEntity(dbConfig);

        return true;
    }

    /**
     * 编辑更新 基础规则配置
     */
    public Boolean updateBaseConfig(UpdateBaseConfigRequest request){

        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = greenEnergyConfigRepository.queryOne(baseConfigWhere);
        if(baseConfig == null){
            HJGreenEnergyConfig config = HJGreenEnergyConfig.CreateEntity(HJGreenEnergyConfig.class);
            config.setMallid(request.getMallID());
            config.setSaplingEnergy(request.getSaplingEnergy());
            config.setTreeEnergy(request.getTreeEnergy());
            config.setEnergyLife(request.getEnergyLife());
            config.setExpirationReminder(request.getExpirationReminder());
            config.setTaskActiveReminder(request.getTaskActiveReminder());
            config.setUnitBonus(request.getUnitBonus());
            config.setUnitEnergy(request.getUnitEnergy());
            config.setSaplingRedemption(request.getSaplingRedemption());
            config.setUnitFund(request.getUnitFund());
            config.setUnitFundEnergy(request.getUnitFundEnergy());
            config.setFundDes(request.getFundDes());
            config.setRankDes(request.getRankDes());
            greenEnergyConfigRepository.saveEntity(config);
            return true;
        }
        HJGreenEnergyConfig dbConfig = baseConfig.CreateEntity();
        dbConfig.setSaplingEnergy(request.getSaplingEnergy());
        dbConfig.setTreeEnergy(request.getTreeEnergy());
        dbConfig.setEnergyLife(request.getEnergyLife());
        dbConfig.setExpirationReminder(request.getExpirationReminder());
        dbConfig.setTaskActiveReminder(request.getTaskActiveReminder());
        dbConfig.setUnitBonus(request.getUnitBonus());
        dbConfig.setUnitEnergy(request.getUnitEnergy());
        dbConfig.setSaplingRedemption(request.getSaplingRedemption());
        dbConfig.setUnitFund(request.getUnitFund());
        dbConfig.setUnitFundEnergy(request.getUnitFundEnergy());
        dbConfig.setFundDes(request.getFundDes());
        dbConfig.setRankDes(request.getRankDes());
        greenEnergyConfigRepository.saveEntity(dbConfig);

        return true;
    }


    /**
     * 编辑更新 联盟商户配置
     */
    public Boolean updateEnergyShop(UpdateEnergyShopRequest request){

        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = greenEnergyConfigRepository.queryOne(baseConfigWhere);
        if(baseConfig == null){
            HJGreenEnergyConfig config = HJGreenEnergyConfig.CreateEntity(HJGreenEnergyConfig.class);
            config.setMallid(request.getMallID());
            config.setPhotoShopList(new ArrayList<>());
            if(!CollectionUtils.isEmpty(request.getPhotoShopList())){
                config.setPhotoShopList(ModelConverterUtil.toVos(request.getPhotoShopList(), ShopInfo.class));
            }
            config.setBonusShopList(new ArrayList<>());
            if(!CollectionUtils.isEmpty(request.getBonusShopList())){
                config.setBonusShopList(ModelConverterUtil.toVos(request.getBonusShopList(), ShopInfo.class));
            }
            greenEnergyConfigRepository.saveEntity(config);
            return true;
        }
        HJGreenEnergyConfig dbConfig = baseConfig.CreateEntity();
        dbConfig.setPhotoShopList(new ArrayList<>());
        if(!CollectionUtils.isEmpty(request.getPhotoShopList())){
            dbConfig.setPhotoShopList(ModelConverterUtil.toVos(request.getPhotoShopList(), ShopInfo.class));
        }
        dbConfig.setBonusShopList(new ArrayList<>());
        if(!CollectionUtils.isEmpty(request.getBonusShopList())){
            dbConfig.setBonusShopList(ModelConverterUtil.toVos(request.getBonusShopList(), ShopInfo.class));
        }
        greenEnergyConfigRepository.saveEntity(dbConfig);

        return true;
    }

    /**
     * 编辑更新 GPS配置
     */
    public Boolean updateGPSConfig(UpdateGPSConfigRequest request){

        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = greenEnergyConfigRepository.queryOne(baseConfigWhere);
        if(baseConfig == null){
            HJGreenEnergyConfig config = HJGreenEnergyConfig.CreateEntity(HJGreenEnergyConfig.class);
            config.setMallid(request.getMallID());
            config.setGpsRadius(request.getGpsRadius());
            greenEnergyConfigRepository.saveEntity(config);
            return true;
        }
        HJGreenEnergyConfig dbConfig = baseConfig.CreateEntity();
        dbConfig.setGpsRadius(request.getGpsRadius());
        greenEnergyConfigRepository.saveEntity(dbConfig);

        return true;
    }

    /**
     * 编辑更新 树苗配置
     */
    public Boolean updateSaplingConfig(UpdateSaplingRequest request){

        List<CouponInformationModel> requestCouponInfoList = new ArrayList<>();
        if(!CollectionUtils.isEmpty(request.getTreeSaplingModelList())){
            requestCouponInfoList = request.getTreeSaplingModelList().stream()
                    .filter(model -> model.getRewardType() == 3)
                    .map(TreeSaplingModelDto::getRewardCouponInfo)
                    .collect(Collectors.toList());
            int index = 0;
            for (TreeSaplingModelDto treeModel : request.getTreeSaplingModelList()) {
                treeModel.setTreeLevel(index ++);
                if (StringUtils.isEmpty(treeModel.getTreeNo())){
                    var treeNo = autoIncrementedStringRepository.
                            getNextCode("T", 100000, TreeSaplingModel.class.getName(), "TreeNo", 0L, "000");
                    treeModel.setTreeNo(treeNo);
                }
            }
        }

        List<CouponInformationModel> oldCouponInfo = new ArrayList<>();
        List<CouponInformationModel> newCouponInfo = new ArrayList<>();
        HJGreenEnergyConfig dbConfig = HJGreenEnergyConfig.CreateEntity(HJGreenEnergyConfig.class);

        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = greenEnergyConfigRepository.queryOne(baseConfigWhere);

        if(baseConfig != null){
            dbConfig = baseConfig.CreateEntity();
            dbConfig.setTreeSaplingModelList(new ArrayList<>());
            if(!CollectionUtils.isEmpty(request.getTreeSaplingModelList())){
                dbConfig.setTreeSaplingModelList(ModelConverterUtil.toVos(request.getTreeSaplingModelList(), TreeSaplingModel.class));
            }

            if(!CollectionUtils.isEmpty(baseConfig.getTreeSaplingModelList())){
                List<CouponInfoModel> dbCouponInfoList = baseConfig.getTreeSaplingModelList().stream()
                        .filter(model -> model.getRewardType() == 3)
                        .map(TreeSaplingModel::getRewardCouponInfo)
                        .collect(Collectors.toList());

                if(!CollectionUtils.isEmpty(dbCouponInfoList)){
                    Set<Long> requestRuleIDs = new HashSet<>();
                    if(!CollectionUtils.isEmpty(requestCouponInfoList)){
                        requestRuleIDs = requestCouponInfoList.stream()
                                .map(CouponInformationModel::getRuleID)
                                .collect(Collectors.toSet());
                    }
                    Set<Long> finalRequestRuleIDs = requestRuleIDs;
                    List<CouponInfoModel> oldCouponInfoList = dbCouponInfoList.stream()
                            .filter(couponModel -> couponModel!= null && couponModel.getPutID() > 0)
                            .filter(couponModel ->!finalRequestRuleIDs.contains(couponModel.getRuleID()))
                            .collect(Collectors.toList());

                    oldCouponInfo = ModelConverterUtil.toVos(oldCouponInfoList, CouponInformationModel.class);
                }
            }
        } else {
            dbConfig.setMallid(request.getMallID());
            dbConfig.setTreeSaplingModelList(new ArrayList<>());
            if(!CollectionUtils.isEmpty(request.getTreeSaplingModelList())){
                dbConfig.setTreeSaplingModelList(ModelConverterUtil.toVos(request.getTreeSaplingModelList(), TreeSaplingModel.class));
            }
        }

        //todo 投放券  新增券可以投放
        try {
            if(!CollectionUtils.isEmpty(requestCouponInfoList)){
                newCouponInfo = ModelConverterUtil.toVos(requestCouponInfoList, CouponInformationModel.class);
                List<CouponInformationModel> hasPutIDList = newCouponInfo.stream().filter(cModel -> cModel!= null && cModel.getPutID() > 0).collect(Collectors.toList());
                if(!CollectionUtils.isEmpty(hasPutIDList)){
                    oldCouponInfo.addAll(hasPutIDList);
                }
            }
            if(!CollectionUtils.isEmpty(oldCouponInfo) || !CollectionUtils.isEmpty(newCouponInfo)){
                List<CouponInformationModel> couponList = ChangeCouponInfo(oldCouponInfo, newCouponInfo, request.getMallID(), String.valueOf(baseConfig.getId()), "绿能种树奖励"
                        , customChannelID);
                if(!CollectionUtils.isEmpty(couponList)){
                    for(TreeSaplingModel treeSaplingModel : dbConfig.getTreeSaplingModelList()){
                        var rewardCoupon = couponList.stream().filter(cModel -> cModel.getRuleID() == treeSaplingModel.getRewardCouponInfo().getRuleID()).findFirst().orElse(null);
                        if(rewardCoupon != null){
                            treeSaplingModel.getRewardCouponInfo().setPutID(rewardCoupon.getPutID());
                        }
                    }
                }
            }

        }catch (Exception ex){
            throw new BizException(0, String.format("券投放失败：%s", ex.getMessage()));
        }

        greenEnergyConfigRepository.saveEntity(dbConfig);

        return true;

    }
    //endregion

    //region 任务配置
    /**
     * 查询 任务列表
     */
    public Pager<TaskConfigResponse> getTaskList(GetTaskListRequest request){
        return taskConfigRepository.qryTaskConfigListPage(request);
    }

    /**
     * 查询 任务
     */
    public TaskConfigResponse getTaskDetail(IdRequest request){
        Criteria where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        HJTaskConfig taskInfo = taskConfigRepository.queryOne(where);
        if(taskInfo != null){

            return ModelConverterUtil.toVo(taskInfo, TaskConfigResponse.class);
        }
        return null;
    }

    /**
     * 更新扫码任务打卡点时间戳
     */
    public Boolean updateTaskCheckInPoint(IdRequest request){
        Criteria where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        HJTaskConfig taskInfo = taskConfigRepository.queryOne(where);
        if(taskInfo != null){
            List<CheckInPointModel> checkInPointModels = new ArrayList<>();
            for (CheckInPointModel checkIn : taskInfo.getCheckInPointList()) {
                checkIn.setTimeStamp(DateTimeUtil.getCurrentTimeStampOfSec());
                checkInPointModels.add(checkIn);
            }
            HJTaskConfig dbTaskInfo = taskInfo.CreateEntity();
            dbTaskInfo.setCheckInPointList(checkInPointModels);
            taskConfigRepository.saveEntity(dbTaskInfo);
            return true;
        }
        throw new BizException(0, "当前任务配置不存在！");
    }

    /**
     * 修改 任务状态
     */
    public Boolean changeTaskStatus(ChangeTaskStatusRequest request){
        if(request.getStatus() == null || request.getId() == null ){
            throw new BizException(-2, "参数异常！");
        }
        Criteria where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        HJTaskConfig taskInfo = taskConfigRepository.queryOne(where);
        if(taskInfo == null){
            throw new BizException(0, "当前任务配置不存在！");
        }
        if(taskInfo.getTaskStatus() != null && taskInfo.getTaskStatus().equals(request.getStatus())){
            throw new BizException(-2, "参数异常");
        }
        if(taskInfo.getTaskStatus() != null && taskInfo.getTaskStatus().equals(TaskStatusEnum.NORMAL.getCode()) && request.getStatus() == 3){
            throw new BizException(0, "启用状态任务不能删除");
        }

        HJTaskConfig entity = taskInfo.CreateEntity();
        entity.setTaskStatus(request.getStatus());
        taskConfigRepository.saveEntity(entity);

        return true;
    }

    /**
     * 修改 任务权重
     */
    public Boolean changeTaskRank(ChangeTaskRankRequest request){
        Criteria where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        HJTaskConfig taskInfo = taskConfigRepository.queryOne(where);
        if(taskInfo == null){
            throw new BizException(0, "当前任务配置不存在！");
        }

        HJTaskConfig entity = taskInfo.CreateEntity();
        entity.setRank(request.getRank());
        taskConfigRepository.saveEntity(entity);

        return true;
    }

    /**
     * 保存/更新任务详情
     */
    public Boolean updateTaskDetail(UpdateTaskDetailRequest request){

        //实体构建
        HJTaskConfig entity = ModelConverterUtil.toVo(request, HJTaskConfig.class);
        entity = entity.CreateEntity(true);
        entity.setId(request.getId());
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        if(!CollectionUtils.isEmpty(request.getCheckInPointList())){
            for (CheckInPointModel pointModel : entity.getCheckInPointList()) {
                if(StringUtils.isEmpty(pointModel.getPointId())){
                    pointModel.setPointId(UUID.randomUUID().toString());
                    pointModel.setTimeStamp(DateTimeUtil.getCurrentTimeStampOfSec());
                }
            }
        }

        if(request.getId() > 0){
            Criteria where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
            HJTaskConfig dbTaskConfig = taskConfigRepository.queryOne(where);
            if(dbTaskConfig == null){
                throw new BizException(-2, "ID参数异常");
            }
            if(dbTaskConfig.getTaskStatus() != null){
                if(!Objects.equals(request.getTaskClassification(), dbTaskConfig.getTaskClassification()) ||
                        !Objects.equals(request.getTaskType(), dbTaskConfig.getTaskType())){
                    throw new BizException(-2, "任务分类/任务形式,不支持修改");
                }
            }
        }
        if(request.getId() == 0){
            var taskNo = autoIncrementedStringRepository.
                    getNextCode("1", 100000, HJGreenEnergyDetail.class.getName(), "TaskNo", 0L, "0000");
            entity.setTaskNo(taskNo);
        }
        //修改或新增
        HJTaskConfig globalConfigSaveOrUpdate = taskConfigRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }

        return true;
    }

    //endregion

    //region 任务进度
    /**
     * 查询 任务进度表
     */
    public Pager<TaskProgressResponse> getTaskProgressList(GetTaskProgressListRequest request){

        //校验时间
        if(request.getTimeStart() == null || request.getTimeEnd() == null){
            throw new BizException(0, "仅支持查询时间范围一个月的任务");
        }
        Period period = Period.between(request.getTimeStart().toLocalDate(), request.getTimeEnd().toLocalDate());
        if(period.getMonths() >= 1 || period.getYears() >= 1){
            throw new BizException(0, "仅支持查询时间范围一个月的任务");
        }

        return taskProgressRepository.qryTaskProgressListPage(request);
    }

    /**
     * 查询 任务进度表 审核列表
     */
    public Pager<TaskProgressResponse> getTaskAuditList(GetTaskAuditListRequest request){
        //校验时间
        if(request.getTimeStart() == null || request.getTimeEnd() == null){
            throw new BizException(0, "仅支持查询时间范围一个月的任务");
        }
        Period period = Period.between(request.getTimeStart().toLocalDate(), request.getTimeEnd().toLocalDate());
        if(period.getMonths() >= 1 || period.getYears() >= 1){
            throw new BizException(0, "仅支持查询时间范围一个月的任务");
        }

        return taskProgressRepository.qryTaskAuditListPage(request);
    }

    /**
     * 查询 任务进度明细
     */
    public TaskProgressDetailResponse getTaskProgressDetail(IdRequest request){
        Criteria where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        HJTaskProgress taskInfo = taskProgressRepository.queryOne(where);
        if(taskInfo != null){
            TaskProgressDetailResponse response = ModelConverterUtil.toVo(taskInfo, TaskProgressDetailResponse.class);
            //查任务
            Criteria whereConfig = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("TaskNo").is(taskInfo.getTaskNo());
            HJTaskConfig taskConfig = taskConfigRepository.queryOne(whereConfig);
            if(taskConfig != null){
//                response.setSampleImage(taskConfig.getSampleImage());
                response.setReferencePhoto(taskConfig.getReferencePhoto());
                response.setReferencePhotoList(taskConfig.getReferencePhotoList());
            }
            return response;
        }
        return null;
    }

    /**
     * 审核 任务进度明细
     */
    public Boolean auditTaskProgress(AuditTaskProgressRequest request){
        if(request.getAuditStatus().equals(TaskAuditStatusEnum.FAIL.getCode()) && StringUtils.isEmpty(request.getReason())){
            throw new BizException(0, "审核驳回原因不能为空");
        }
        Criteria where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        HJTaskProgress taskInfo = taskProgressRepository.queryOne(where);
        if(taskInfo == null){
            throw new BizException(0, "未查询到任务详情");
        }

        var lock_key = "AuditTaskProgress:" + request.getMallID() + "_" + request.getId();
        var lock = redisTemplate.getLock(lock_key, 1, 15L);
        if (!lock)
            throw new BizException("请勿重复提交");

        try {

            var userData = clientuser.getUser(new GetUserRequest(request.getMallID(), "", taskInfo.getUserId()));
            if(userData.getCode() != 1 || userData.getData() == null){
                throw new BizException(0, "未查询到当前用户信息");
            }

            var mallRequest = new GetMallInfoRequest();
            mallRequest.setMallid(request.getMallID());
            var mallInfo = mallServiceClient.GetMallInfo(mallRequest);
            if(mallInfo == null || mallInfo.getData() == null){
                throw new BizException(0, "未查询到当前商场信息");
            }

            List<Integer> taskFormList = new ArrayList<>(){{
                add(TaskFormEnum.PhotoUpload.getCode());
                add(TaskFormEnum.GreenConsumption.getCode());
                add(TaskFormEnum.BringCup.getCode());
            }};
            if(!taskFormList.contains(taskInfo.getTaskForm())){
                throw new BizException(0, "当前任务形式不支持审核");
            }
            if(taskInfo.getAuditStatus() != TaskAuditStatusEnum.WAIT_AUDIT.getCode()){
                throw new BizException(0, "当前任务状态不是待审核");
            }
            if(taskInfo.getTaskForm().equals(TaskFormEnum.GreenConsumption.getCode()) && request.getAuditStatus() == 1 && (request.getAmount() == null || request.getAmount().compareTo(BigDecimal.ZERO) <= 0)){
                //绿色消费 金额必填
                throw new BizException(0, "消费任务，金额输入异常");
            }

            HJGreenEnergyConfig config = greenEnergyConfigRepository.queryOneByMallId(request.getMallID());
            if(config == null){
                throw new BizException(0, "未查询到基础配置");
            }
            Criteria taskConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("TaskNo").is(taskInfo.getTaskNo());
            HJTaskConfig taskConfig = taskConfigRepository.queryOne(taskConfigWhere);
            if(taskConfig == null || taskConfig.getTaskType() == null){
                throw new BizException(0, "未查询到任务配置");
            }

            var nowTime = LocalDateTime.now();
            HJTaskProgress dbTaskProgress = taskInfo.CreateEntity();
            dbTaskProgress.setConsumptionAmount(request.getAmount());
            dbTaskProgress.setAuditor(getCurrUser().getName());
            dbTaskProgress.setAuditorID(getCurrUser().getId());
            dbTaskProgress.setAuditTime(nowTime);
            dbTaskProgress.setAuditStatus(request.getAuditStatus());
            dbTaskProgress.setReason(request.getReason());
            dbTaskProgress.setStatusUpdateTime(nowTime);

            //todo 审核通过，自带杯 发碳
            if(dbTaskProgress.getAuditStatus().equals(TaskAuditStatusEnum.SUCCESS.getCode()) && taskInfo.getTaskForm().equals(TaskFormEnum.BringCup.getCode())){
                //todo 校验当前任务明细，是否已发碳
                Criteria carbonWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(taskInfo.getUserId()).and("TaskNo").is(taskInfo.getTaskNo())
                        .and("TaskRecordNo").is(taskInfo.getRecordNo());
                HJCarbonDetail carbonInfo = carbonDetailRepository.queryOne(carbonWhere);

                String energyNo = "";
                if(carbonInfo != null){
                    energyNo = carbonInfo.getCarbonNo();
                    if(carbonInfo.getGrantStatus().equals(CarbonDetailStatusEnum.SUCCESS.getCode())){
                        //碳已发放
                        return true;
                    }
                }
                if(carbonInfo == null){
                    energyNo = autoIncrementedStringRepository.
                            getNextCode("111", 100000, HJCarbonDetail.class.getName(), "CarbonNo", 0L, "000000");
                }
                //region 注释 绿豆芽 发碳
//            String finalEnergyNo = energyNo;
//            var queryRes = trdApiClient.AnyMallCard(new AnyRequest() {{
//                setMallID(request.getMallID());
//                setMethod("sceneCarbon");
//                setArgs(new ArrayList<>() {{
//                    add(TaskFormEnum.BringCup.getDesc());
//                    add("101");
//                    add("默认");
//                    add("消费");
//                    add("1");
//                    add(taskInfo.getMobile());
//                    add(formatImgUrl(userData.getData().getAvatar()));
//                    add(userData.getData().getNickName());
//                    add(finalEnergyNo);
//                    add(request.getMallID().toString());
//                    add(StringUtils.isNotEmpty(mallInfo.getData().MallName) ? mallInfo.getData().MallName : "");
//                }});
//            }});
//            String queryMsg = StringUtils.isNotEmpty(queryRes.getMessage()) ? queryRes.getMessage() :  "";
//            if(queryRes.getCode() != 1 || queryRes.getData() == null){
//                throw new BizException(0, queryMsg);
//            }
//
//            var queryResData = queryRes.getFormatData(SceneCarbonRes.class);
//            if(queryResData == null){
//                //查询失败
//                throw new BizException(0, "发放失败");
//            }
                //endregion



                if(carbonInfo == null){
                    carbonInfo = HJCarbonDetail.CreateEntity(HJCarbonDetail.class);
                    carbonInfo.setMallid(request.getMallID());
                    carbonInfo.setUserId(taskInfo.getUserId());
                    carbonInfo.setMobile(userData.getData().getMobile());
                    carbonInfo.setTaskIcon(taskConfig.getTaskIcon());
                    carbonInfo.setTaskNo(taskInfo.getTaskNo());
                    carbonInfo.setTaskName(taskInfo.getTaskName());
                    carbonInfo.setCarbonNo(energyNo);
                    carbonInfo.setTaskRecordNo(taskInfo.getRecordNo());
                    carbonInfo.setTaskForm(taskInfo.getTaskForm());
                    carbonInfo.setAchievementValue(1);
                    carbonInfo.setGrantStatus(CarbonDetailStatusEnum.SUCCESS.getCode());
//                carbonInfo.setRefOrderID(queryResData.getLvdoyaOrderId());
//                carbonInfo.setCarbonValue(queryResData.getCarbonNum());
                    carbonInfo.setCarbonValue(BRING_CAP_SCENE_CARBON);
                    carbonInfo.setExchangeTime(LocalDateTime.now());
                    carbonDetailRepository.saveEntity(carbonInfo);

                }else{
                    HJCarbonDetail dbCarbon = carbonInfo.CreateEntity();
//                dbCarbon.setRefOrderID(queryResData.getLvdoyaOrderId());
//                dbCarbon.setCarbonValue(queryResData.getCarbonNum());
                    carbonInfo.setCarbonValue(BRING_CAP_SCENE_CARBON);
                    dbCarbon.setGrantStatus(CarbonDetailStatusEnum.SUCCESS.getCode());
                    dbCarbon.setExchangeTime(LocalDateTime.now());
                    carbonDetailRepository.saveEntity(dbCarbon);
                }

                userEnergyRepository.modifyCarbonValue(request.getMallID(), taskInfo.getUserId(), BRING_CAP_SCENE_CARBON, taskInfo.getTaskForm());
            }

            if(dbTaskProgress.getAuditStatus().equals(TaskAuditStatusEnum.SUCCESS.getCode())){
                dbTaskProgress.setRewardResult(TaskRewardResultEnum.WAIT_RECEIVE.getCode());
                //激活成功，待领取，更新过期时间
                if(config.getEnergyLife() != null && config.getEnergyLife() > 0){
                    dbTaskProgress.setExpirationTime(nowTime.plusDays(config.getEnergyLife()));
                }
//            String reason = request.getReason();
//            if(StringUtils.isEmpty(request.getReason())){
//                reason = "";
//            }
                //todo 查询是否超上限，超上限之后改为 激活失败
                if(taskConfig.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
                    //单次任务
                    //查询当前任务ID，所有已激活任务(待领取、领取成功、已过期)
                    Long userTaskCount = taskProgressRepository.getCount(request.getMallID(), taskInfo.getId(), taskInfo.getTaskNo(), taskInfo.getUserId(), false, null);
                    if(userTaskCount > 0){
                        //激活失败
                        dbTaskProgress.setRewardResult(TaskRewardResultEnum.INIT_FAIL.getCode());
//                    dbTaskProgress.setReason(String.join(reason, "【单次任务，触发上限】"));
                    }
                }else if(taskConfig.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
                    //周期任务
                    //查询当前任务ID，当天 所有已激活任务(待激活、待领取、领取成功、已过期)
                    Long userTaskCount = taskProgressRepository.getCount(request.getMallID(), taskInfo.getId(), taskInfo.getTaskNo(), taskInfo.getUserId(), true, taskInfo.getCreateTime());
                    if(taskConfig.getTaskLimit() != null && userTaskCount >= taskConfig.getTaskLimit()){
                        //激活失败
                        dbTaskProgress.setRewardResult(TaskRewardResultEnum.INIT_FAIL.getCode());
//                    dbTaskProgress.setReason(String.join(reason,"【周期任务，触发单日上限】"));
                    }
                }
                //todo 消费任务，计算待领取 能量值
                if(taskInfo.getTaskForm().equals(TaskFormEnum.GreenConsumption.getCode()) ){
                    //默认 1倍能量值
                    BigDecimal ratios = BigDecimal.valueOf(taskConfig.getAmountRatios() == null ? 1 : taskConfig.getAmountRatios());
                    var energy = request.getAmount().multiply(ratios).setScale(0, RoundingMode.HALF_UP).intValue();
                    dbTaskProgress.setEnergyValue(energy);
                    if(taskConfig.getEnergyLimit() != null && taskConfig.getEnergyLimit() <= energy){
                        dbTaskProgress.setEnergyValue(taskConfig.getEnergyLimit());
                    }

                    //todo 消费任务 查询 任务每日上限绿能 ，校验
                    if(taskConfig.getTaskEnergy() != null && taskConfig.getTaskEnergy() > 0){
                        long taskTotalEnergy = taskProgressRepository.getEnergyByTaskNo(request.getMallID(), taskInfo.getUserId(), taskConfig.getTaskNo(), true, taskConfig.getTaskForm());
                        if(taskTotalEnergy >= taskConfig.getTaskEnergy()){
                            dbTaskProgress.setRewardResult(TaskRewardResultEnum.INIT_FAIL.getCode());
//                        return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                        }else{
                            long waitEnergy = taskConfig.getTaskEnergy() - taskTotalEnergy;
                            if(waitEnergy < dbTaskProgress.getEnergyValue()){
                                dbTaskProgress.setEnergyValue((int) waitEnergy);
                            }
                        }
                    }
                }
            }
            if(dbTaskProgress.getAuditStatus().equals(TaskAuditStatusEnum.FAIL.getCode())){
                dbTaskProgress.setRewardResult(TaskRewardResultEnum.INIT_FAIL.getCode());
            }

            taskProgressRepository.saveEntity(dbTaskProgress);


        }finally {
            redisTemplate.releaseLock(lock_key);
        }

        return true;
    }
    //endregion

    //region 兑换订单
    /**
     * 查询 兑换订单表
     */
    public Pager<ExchangeOrderResponse> getExchangeOrderList(GetExchangeOrderListRequest request){

        //校验时间
        if(request.getTimeStart() == null || request.getTimeEnd() == null){
            throw new BizException(0, "仅支持查询最近一年的订单");
        }
        Period period = Period.between(request.getTimeStart().toLocalDate(), request.getTimeEnd().toLocalDate());
        if(period.getYears() >= 1){
            throw new BizException(0, "仅支持查询最近一年内的订单");
        }


        return exchangeDetailRepository.qryExchangeOrderListPage(request);
    }
    //endregion

    //region 绿能明细
    /**
     * 查询 绿能明细表
     */
    public Pager<EnergyDetailResponse> getEnergyDetailList(GetEnergyDetailListRequest request){

        //校验时间
        if(request.getTimeStart() == null || request.getTimeEnd() == null){
            throw new BizException(0, "仅支持查询时间范围一个月的绿能");
        }
        Period period = Period.between(request.getTimeStart().toLocalDate(), request.getTimeEnd().toLocalDate());
        if(period.getMonths() >= 1 || period.getYears() >= 1){
            throw new BizException(0, "仅支持查询时间范围一个月的绿能");
        }


        return energyDetailRepository.qryEnergyDetailListPage(request);
    }
    //endregion

    //region 碳明细
    /**
     * 查询 碳明细
     */
    public Pager<CarbonDetailResponse> getCarbonList(GetCarbonListRequest request){

        //校验时间
        if(request.getTimeStart() == null || request.getTimeEnd() == null){
            throw new BizException(0, "仅支持查询最近一年的订单");
        }
        Period period = Period.between(request.getTimeStart().toLocalDate(), request.getTimeEnd().toLocalDate());
        if(period.getYears() >= 1){
            throw new BizException(0, "仅支持查询最近一年内的订单");
        }


        return carbonDetailRepository.qryCarbonDetailListPage(request);
    }

    /**
     * 碳发放 重试
     */
    public Boolean carbonRetry(IdRequest request){

        Criteria where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        HJCarbonDetail carbonInfo = carbonDetailRepository.queryOne(where);
        if(carbonInfo == null){
            throw new BizException(0, "未查询到碳明细");
        }
        var userData = clientuser.getUser(new GetUserRequest(request.getMallID(), "", carbonInfo.getUserId()));
        if(userData.getCode() != 1 || userData.getData() == null){
            throw new BizException(0, "未查询到当前用户信息");
        }
        var mallRequest = new GetMallInfoRequest();
        mallRequest.setMallid(request.getMallID());
        var mallInfo = mallServiceClient.GetMallInfo(mallRequest);
        if(mallInfo == null || mallInfo.getData() == null){
            throw new BizException(0, "未查询到当前商场信息");
        }

        if(carbonInfo.getGrantStatus().equals(CarbonDetailStatusEnum.FAIL.getCode())){
            //碳值
//            String name = TaskFormEnum.getDesc(carbonInfo.getTaskForm());
//            int type = 101;
//            String sceneType = "";

            Double carbonValue = 0D;
            String refID = "";

            if(carbonInfo.getTaskForm().equals(TaskFormEnum.EXCHANGE.getCode())){
//                name = "绿色能量";
//                type = 103;
//                sceneType = "兑换";
//
//                String finalName = name;
//                Integer finalType = type;
//                String finalSceneType = sceneType;
                var queryRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                    setMallID(carbonInfo.getMallid());
                    setMethod("sceneCarbon");
                    setArgs(new ArrayList<>() {{
                        add("绿色能量");
                        add("103");
                        add("默认");
                        add("兑换");
                        add(carbonInfo.getAchievementValue() != null ? carbonInfo.getAchievementValue().toString() : "");
                        add(carbonInfo.getMobile());
                        add(formatImgUrl(userData.getData().getAvatar()));
                        add(userData.getData().getNickName());
                        add(carbonInfo.getCarbonNo());
                        add(request.getMallID().toString());
                        add(StringUtils.isNotEmpty(mallInfo.getData().MallName) ? mallInfo.getData().MallName : "");
                    }});
                }});
                String queryMsg = StringUtils.isNotEmpty(queryRes.getMessage()) ? queryRes.getMessage() :  "";
                if(queryRes.getCode() != 1 || queryRes.getData() == null){
                    throw new BizException(0, queryMsg);
                }

                var queryResData = queryRes.getFormatData(SceneCarbonRes.class);
                if(queryResData == null){
                    //查询失败
                    throw new BizException(0, "发放失败");
                }

                refID = queryResData.getLvdoyaOrderId();
                carbonValue = queryResData.getCarbonNum();

            }else if(carbonInfo.getTaskForm().equals(TaskFormEnum.BringCup.getCode())){
//                type = 101;
//                sceneType = "消费";
                carbonValue = BRING_CAP_SCENE_CARBON;
            }else if(carbonInfo.getTaskForm().equals(TaskFormEnum.Walking.getCode())){
//                type = 102;
//                sceneType = "出行";
                //步行数量 * 0.7 * 0.238 / 1000 kg
                var walkingCarbonValue = carbonInfo.getAchievementValue() * WALKING_SCENE_CARBON;
                BigDecimal bd = new BigDecimal(Double.toString(walkingCarbonValue));
                bd = bd.setScale(4, RoundingMode.HALF_UP);
                carbonValue = bd.doubleValue();
            }

            HJCarbonDetail dbCarbon = carbonInfo.CreateEntity();
            dbCarbon.setRefOrderID(refID);
            dbCarbon.setCarbonValue(carbonValue);
            dbCarbon.setGrantStatus(CarbonDetailStatusEnum.SUCCESS.getCode());
            dbCarbon.setExchangeTime(LocalDateTime.now());
            carbonDetailRepository.saveEntity(dbCarbon);

            userEnergyRepository.modifyCarbonValue(carbonInfo.getMallid(), carbonInfo.getUserId(), carbonValue, carbonInfo.getTaskForm());

            return true;
        }
        throw new BizException(0, "状态异常不支持重试");

    }
    //endregion

    //region 绿能账户
    /**
     * 查询 绿能账户列表
     */
    public Pager<UserEnergyResponse> getUserEnergyList(GetUserEnergyListRequest request){

        //非 指定会员信息查询，校验激活时间
        if(StringUtils.isEmpty(request.getUserMobile())){
            //校验时间
            if(request.getTimeStart() == null || request.getTimeEnd() == null){
                throw new BizException(0, "仅支持查询时间范围一个月的数据");
            }
            Period period = Period.between(request.getTimeStart().toLocalDate(), request.getTimeEnd().toLocalDate());
            if(period.getMonths() >= 1 || period.getYears() >= 1){
                throw new BizException(0, "仅支持查询时间范围一个月的数据");
            }
        }

        return userEnergyRepository.qryUserEnergyListPage(request, false);
    }


    public BizResult<String> exportUserEnergyListV2(GetUserEnergyListRequest request){


        //校验时间
        if(request.getTimeStart() == null || request.getTimeEnd() == null){
            throw new BizException(0, "仅支持查询最近一年的订单");
        }
        Period period = Period.between(request.getTimeStart().toLocalDate(), request.getTimeEnd().toLocalDate());
        if(period.getYears() >= 1){
            throw new BizException(0, "仅支持查询最近一年内的订单");
        }


        // 全量查询
        request.setPageIndex(0);
        var data = userEnergyRepository.qryUserEnergyListPage(request, true);
        if (data == null || data.getData() == null) {
            throw new BizException(0, "导出数据为空");
        }

        long totalDataCount = data.getTotalCount();
        int pageSize = 5000;

        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(getCurrUser().getId());
        addExportRequest.setUserName(getCurrUser().getName());
        addExportRequest.setMallID(request.getMallID());
        addExportRequest.setExportType(20086);//绿能账户记录导出
        addExportRequest.setFilterExp("");
        addExportRequest.setGroupID(0L);

        String fileName = "绿能账户列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";

        // 使用通用方法写入数据
        commonUploadUtil.exportBigDataExcel(fileName, totalDataCount, pageSize, addExportRequest, UserEnergyResponse.class, (pageNumber, pageSizeParam) -> {
            request.setPageIndex(pageNumber);
            request.setPageSize(pageSizeParam);
            return userEnergyRepository.qryUserEnergyListPage(request, false).getData();
        });

//        commonUploadUtil.exportExcel(data, addExportRequest, fileName, ExcelUtil.XLSX, UserEnergyResponse.class);

        return new BizResult<>("");

    }

    /**
     * 管理员 手动调整绿能
     */
    public Boolean modifyEnergyByID(ModifyEnergyByIDRequest request){
        if(request.getValue() == 0){
            throw new BizException(0, "参数异常，调整值不能为空");
        }

        if(StringUtils.isEmpty(request.getReason())){
            throw new BizException(0, "原因不能为空");
        }
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();

        Criteria where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        HJUserEnergy userEnergyInfo = userEnergyRepository.queryOne(where);
        if(userEnergyInfo == null){
            throw new BizException(0, "未查询到绿能账户信息");
        }
        if(request.getValue() < 0 && Math.abs(request.getValue()) > userEnergyInfo.getRemainingEnergyValue()){
            throw new BizException(0, "扣减能量超出用户剩余能量");
        }

        boolean isUpdate = userEnergyRepository.modifyGreenEnergy(userEnergyInfo.getId(), request.getValue());
        if(isUpdate){
            //HJGreenEnergyDetail 绿能明细
            HJGreenEnergyDetail energyDetail = HJGreenEnergyDetail.CreateEntity(HJGreenEnergyDetail.class);
            energyDetail.setMallid(request.getMallID());
            energyDetail.setUserId(userEnergyInfo.getUserId());
            energyDetail.setMobile(userEnergyInfo.getMobile());
            energyDetail.setTaskNo("9999");
            energyDetail.setTaskName("客服调整");
            energyDetail.setTaskForm(TaskFormEnum.None.getCode());
            energyDetail.setTaskClassification(TaskClassificationEnum.ModifyEnergy.getCode());
            energyDetail.setExchangeType(ExchangeTypeEnum.None.getCode());
            var energyNo = autoIncrementedStringRepository.
                    getNextCode("111", 100000, HJGreenEnergyDetail.class.getName(), "EnergyNo", 0L, "000000");
            energyDetail.setEnergyNo(energyNo);
            energyDetail.setEnergyValue(request.getValue());
            energyDetail.setCreatorId(currentUser.getId());
            energyDetail.setCreator(currentUser.getName());
            energyDetail.setReason(request.getReason());
            energyDetail.setCollectTime(LocalDateTime.now());

            energyDetailRepository.saveEntity(energyDetail);

            return true;
        }

        throw new BizException(0, "修改用户能量值失败");

    }
    //endregion

}
