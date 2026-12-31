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
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;
import java.util.stream.IntStream;

@Service
@Component
public class HJEnergyService extends ServiceBase {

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

    //region 开放平台接口

    /**
     * 绿能查询
     */
    public BizResult<HJGetGreenEnergyResponse> getGreenEnergy(HJGetGreenEnergyRequest request)
    {
        var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), request.getMobile(), 0));
        if (userData.getCode() != 1) {
            return BizResultUtil.fail(userData.getCode(), userData.getMessage());
        }

        //todo 绿能黑名单 功能，非会员不可用 绿能
        var mallCardData = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), userData.getData().getID()));
        if (mallCardData.getCode() != 1) {
            return BizResultUtil.fail(mallCardData.getCode(), mallCardData.getMessage());
        }

        var result = new HJGetGreenEnergyResponse();

        String lockKey = String.format("HJ_Energy_User_Lock:%d_%d", request.getMallID(), mallCardData.getData().getUID());
        if (redisUtils.getLock(lockKey, 1, 3000L)) {
            try {

                Criteria userCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(userData.getData().getID());
                HJUserEnergy userEnergy = userEnergyRepository.queryOne(userCriteria, true);
                if(userEnergy == null){
                    userEnergy = HJUserEnergy.CreateEntity(HJUserEnergy.class);
                    userEnergy.setMallid(request.getMallID());
                    userEnergy.setUserId(userData.getData().getID());
                    userEnergy.setMobile(userData.getData().getMobile());
                    userEnergy.setUserName(userData.getData().getUserName());
                    userEnergy.setNickName(userData.getData().getNickName());
                    userEnergy.setActivationTime(LocalDateTime.now());
                    userEnergy.setActivationSource(EnergyActivationSourceEnum.QUERY.getCode());
                    userEnergyRepository.saveEntity(userEnergy);

                    result.setTotalEnergy(0L);
                    result.setCurrentEnergy(0L);
                    return BizResultUtil.success(result);

                }

                result.setTotalEnergy(userEnergy.getTotalEnergyValue());
                result.setCurrentEnergy(userEnergy.getRemainingEnergyValue());

            } finally {
                redisUtils.releaseLock(lockKey);
            }
        }else{
            return BizResultUtil.fail(0, "操作频繁，稍后再试");
        }


        return BizResultUtil.success(result);
    }

    /**
     * 绿能增减
     */
    public BizResult<Boolean> modifyEnergy(HJModifyEnergyRequest request)
    {
        if(request.getAction() == null || request.getAction() != 10000 || StringUtils.isEmpty(request.getOrderNo())){
            return BizResultUtil.fail(-2, "参数异常");
        }
        String redisKey = String.format("HJ_Energy:%d_%s", request.getMallID(), request.getOrderNo());
        if(!redisTemplate.getLock(redisKey, request.getOrderNo(), 2000L)){
            throw new BizException(0, "操作频繁，稍后再试");
        }

        Criteria where = Criteria.where("RefID").is(request.getOrderNo());
        HJGreenEnergyDetail dbEnergyDetail =  energyDetailRepository.queryOne(where);
        if(dbEnergyDetail != null){
            return BizResultUtil.fail(-2, "当前单号重复提交");
        }

        var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), request.getMobile(), 0));
        if (userData.getCode() != 1) {
            return BizResultUtil.fail(userData.getCode(), userData.getMessage());
        }

        //todo 绿能黑名单 功能，非会员不可用 绿能
        var mallCardData = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), userData.getData().getID()));
        if (mallCardData.getCode() != 1) {
            return BizResultUtil.fail(mallCardData.getCode(), mallCardData.getMessage());
        }

        //todo 防止异常创建 绿能账户
        String lockKey = String.format("HJ_Energy_User_Lock:%d_%d", request.getMallID(), mallCardData.getData().getUID());
        if (redisUtils.getLock(lockKey, 1, 3000L)) {
            try {

                Criteria userCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(userData.getData().getID());
                HJUserEnergy userEnergy = userEnergyRepository.queryOne(userCriteria, true);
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
                    userEnergy.setActivationSource(EnergyActivationSourceEnum.TRD_QUERY.getCode());
                    if(request.getEnergy() >= 0){
                        userEnergy.setTotalEnergyValue(request.getEnergy());
                        userEnergy.setRemainingEnergyValue(request.getEnergy());
                    }
                    userEnergyRepository.saveEntity(userEnergy);
                    if(request.getEnergy() < 0){
                        return BizResultUtil.fail(0, "当前用户能量值不足");
                    }

                    //HJGreenEnergyDetail 绿能明细
                    HJGreenEnergyDetail energyDetail = HJGreenEnergyDetail.CreateEntity(HJGreenEnergyDetail.class);
                    energyDetail.setMallid(request.getMallID());
                    energyDetail.setUserId(userData.getData().getID());
                    energyDetail.setMobile(userData.getData().getMobile());
                    energyDetail.setTaskNo("10000");
                    energyDetail.setTaskName(request.getDescription());
                    energyDetail.setReason(request.getRemark());
                    var energyNo = autoIncrementedStringRepository.
                            getNextCode("111", 100000, HJGreenEnergyDetail.class.getName(), "EnergyNo", 0L, "000000");
                    energyDetail.setEnergyNo(energyNo);
                    energyDetail.setEnergyValue(request.getEnergy().intValue());
                    energyDetail.setTaskClassification(TaskClassificationEnum.EXCHANGE.getCode());
                    energyDetail.setTaskForm(TaskFormEnum.EXCHANGE.getCode());
                    energyDetail.setRefID(request.getOrderNo());
                    energyDetail.setCollectTime(LocalDateTime.now());

                    energyDetailRepository.saveEntity(energyDetail);

                    return BizResultUtil.success();
                }
                if(request.getEnergy() < 0 && userEnergy.getRemainingEnergyValue() < Math.abs(request.getEnergy())){
                    return BizResultUtil.fail(0, "当前用户能量值不足");
                }


                boolean modifyResult = userEnergyRepository.modifyGreenEnergy(userEnergy.getId(), request.getEnergy(), userData.getData().getUserName(), userData.getData().getNickName());
                if(modifyResult){
                    HJGreenEnergyDetail energyDetail = HJGreenEnergyDetail.CreateEntity(HJGreenEnergyDetail.class);
                    energyDetail.setMallid(request.getMallID());
                    energyDetail.setUserId(userData.getData().getID());
                    energyDetail.setMobile(userData.getData().getMobile());
                    energyDetail.setTaskNo("10000");
                    energyDetail.setTaskName(request.getDescription());
                    energyDetail.setReason(request.getRemark());
                    var energyNo = autoIncrementedStringRepository.
                            getNextCode("111", 100000, HJGreenEnergyDetail.class.getName(), "EnergyNo", 0L, "000000");
                    energyDetail.setEnergyNo(energyNo);
                    energyDetail.setEnergyValue(request.getEnergy().intValue());
                    energyDetail.setTaskClassification(TaskClassificationEnum.EXCHANGE.getCode());
                    energyDetail.setTaskForm(TaskFormEnum.EXCHANGE.getCode());
                    energyDetail.setRefID(request.getOrderNo());
                    energyDetail.setCollectTime(LocalDateTime.now());

                    energyDetailRepository.saveEntity(energyDetail);
                    return BizResultUtil.success();

                }

            } finally {
                redisUtils.releaseLock(lockKey);
            }
        }else{
            return BizResultUtil.fail(0, "操作频繁，稍后再试");
        }

        return BizResultUtil.fail(0, "用户增减能量值失败");

    }

    //endregion

    //region service api

    /**
     * 物品租借归还成功事件
     * 办公楼 会员 完成任务，增加绿能
     * 绿色生活分类下的 循环任务：是商场的物品租借任务；
     * 荟聚办公分类下的循环任务：是办公楼的物品租借任务
     */
    public BizResult leaseSuccessNotify(HJLeaseSuccessNotify request)
    {
        if(request.getMallID() <= 0 || request.getUserId() <= 0 || request.getLeaseType() <= 0 || StringUtils.isEmpty(request.getOrderNo())){
            return BizResultUtil.fail(-2, "参数异常");
        }
        String redisKey = String.format("HJ_Energy_Lease:%d_%s", request.getMallID(), request.getOrderNo());
        if(!redisTemplate.getLock(redisKey, request.getOrderNo(), 2000L)){
            return BizResultUtil.fail(0, "操作频繁，稍后再试");
        }

        //todo 绿能黑名单 功能，非会员不可用 绿能
        var mallCardData = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), request.getUserId()));
        if (mallCardData.getCode() != 1) {
            return BizResultUtil.fail(mallCardData.getCode(), mallCardData.getMessage());
        }

        // 记录原始请求的MallID是否为办公MallID，默认为商场MallID
        // 用于区分循环任务的分类：办公MallID -> 荟聚办公分类(9)，商场MallID -> 绿色生活分类(5)
        boolean isOfficeMallId = false;

        //todo 校验 办公楼会员 - 获取对应 商场MID 和 商场 会员；
        //查询当前商场，配套办公商场
        var mallConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(
                10000L, "HuiJu_Energy_OfficeMall"));
        if(mallConfig.getCode() == 1 && mallConfig.getData() != null){

            // 创建一个JSONObject对象并将JSON字符串传递给它
            JSONObject jsonObject = JSON.parseObject(mallConfig.getData().getConfigValue());

            Map<String, OfficeValueDto> officeResult = new HashMap<>();
            // 遍历所有键，判断当前MallID是办公MallID还是商场MallID
            for (String key : jsonObject.keySet()) {
                // 获取每个键对应的子对象
                String subJson = jsonObject.getString(key);
                OfficeValueDto dto = JSON.parseObject(subJson, OfficeValueDto.class);
                // 判断Office字段匹配 - 当前是办公MallID
                if (dto != null && String.valueOf(request.getMallID()).equals(dto.Office)) {
                    officeResult.put(key, dto);
                    isOfficeMallId = true;
                }
            }
            if(!CollectionUtils.isEmpty(officeResult)){
                Map.Entry<String, OfficeValueDto> officeModel = officeResult.entrySet().iterator().next();
                String officeValue = officeModel.getKey();
                OfficeValueDto officeValueDto = officeModel.getValue();

                if(StringUtils.isNotEmpty(officeValue) && officeValueDto != null){
                    //todo 查询商场，当前用户身份 是否为 办公楼会员
                    if(mallCardData.getData().getCardLevel() == officeValueDto.Level){
                        //是办公楼认证会员
                        //查询商场会员信息
                        var mallCardRequest = new GetMallCardRequest();
                        mallCardRequest.setMallID(Long.valueOf(officeValue));
                        mallCardRequest.setMobile(mallCardData.getData().getMobile());
                        var mallMemberData = clientUser.getMallCard(mallCardRequest);
                        if(mallMemberData.getCode() == 1 && mallMemberData.getData() != null){

                            //后续流程中，直接转换为 商场会员，记录完成信息
                            request.setMallID(Long.valueOf(officeValue));
                            request.setUserId(mallMemberData.getData().getUID());

                            //更新 商户会员   用户绿能表 标记办公会员
                            userEnergyRepository.updateUserOfficeMember(request.getMallID(), request.getUserId(), true);

                        } else {
                            return BizResultUtil.fail(-2, "当前用户非商场会员");
                        }
                    }
                }
            }
        }

        Criteria where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId()).and("RefID").is(request.getOrderNo());
        HJTaskProgress dbProgressDetail =  taskProgressRepository.queryOne(where);
        if(dbProgressDetail != null){
            return BizResultUtil.fail(-2, "当前单号重复提交");
        }

        HJGreenEnergyConfig config = energyConfigRepository.queryOneByMallId(request.getMallID());
        if(config == null){
            return BizResultUtil.fail(0, "未查询到基础配置");
        }

        // 根据原始MallID类型确定任务分类
        // 办公MallID -> 荟聚办公分类(9)，商场MallID -> 绿色生活分类(5)
        Integer taskClassification = isOfficeMallId
                ? TaskClassificationEnum.HUIJU_OFFICE.getCode()
                : TaskClassificationEnum.GreenLiving.getCode();

        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("TaskStatus").is(TaskStatusEnum.NORMAL.getCode())
                .and("taskForm").is(TaskFormEnum.Recycling.getCode())//循环使用-任务
                .and("TaskClassification").is(taskClassification);
        var taskConfig = taskConfigRepository.queryOne(baseConfigWhere);
        if(taskConfig == null || taskConfig.getTaskType() == null){
            return BizResultUtil.fail(0, "未查询到相关任务配置");
        }

        //查询任务限额
        if(taskConfig.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
            long taskCount = taskProgressRepository.getCountByTaskNo(request.getMallID(), request.getUserId(), taskConfig.getTaskNo(), false, taskConfig.getTaskForm());
            //单次任务 //查询当前任务ID，所有已激活任务(待领取、领取成功、已过期)
            if(taskCount > 0){
                return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
            }
        }else if(taskConfig.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
            //周期任务，当日参与次数
            if(taskConfig.getTaskLimit() != null && taskConfig.getTaskLimit() > 0){
                long taskCount = taskProgressRepository.getCountByTaskNo(request.getMallID(), request.getUserId(), taskConfig.getTaskNo(), true, taskConfig.getTaskForm());
                if(taskCount >= taskConfig.getTaskLimit()){
                    return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                }
            }
            //todo 每周次数限制
            if(taskConfig.getWeekLimit() != null && taskConfig.getWeekLimit() > 0){
                long weekCount = taskProgressRepository.getWeekCountByTaskNo(request.getMallID(), request.getUserId(), taskConfig.getTaskNo(), taskConfig.getTaskForm());
                if(weekCount >= taskConfig.getWeekLimit()){
                    return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_WEEK_LIMIT);
                }
            }
        }

        var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), null, request.getUserId()));
        if (userData.getCode() != 1) {
            return BizResultUtil.fail(userData.getCode(), userData.getMessage());
        }

        //todo 防止异常创建 绿能账户
        String lockKey = String.format("HJ_Energy_User_Lock:%d_%d", request.getMallID(), mallCardData.getData().getUID());
        if (redisUtils.getLock(lockKey, 1, 3000L)) {
            try {

                Criteria userCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(request.getUserId());
                HJUserEnergy userEnergy = userEnergyRepository.queryOne(userCriteria, true);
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
                    userEnergy.setActivationSource(EnergyActivationSourceEnum.LEASE.getCode());
                    if(request.getLeaseType() == 2){
                        userEnergy.setActivationSource(EnergyActivationSourceEnum.HJ_LEASE.getCode());
                    }
                    userEnergyRepository.saveEntity(userEnergy);
                }

            } finally {
                redisUtils.releaseLock(lockKey);
            }
        }else{
            return BizResultUtil.fail(0, "操作频繁，稍后再试");
        }


        //任务进度表
        LocalDateTime nowDate = LocalDateTime.now();
        HJTaskProgress inviteTask = HJTaskProgress.CreateEntity(HJTaskProgress.class);
        var recordNo = autoIncrementedStringRepository.
                getNextCode("11", 100000, HJExchangeDetail.class.getName(), "RecordNo", 0L, "00000");
        inviteTask.setMallid(request.getMallID());
        inviteTask.setRecordNo(recordNo);
        inviteTask.setUserId(request.getUserId());
        inviteTask.setTaskNo(taskConfig.getTaskNo());
        inviteTask.setTaskName(taskConfig.getTaskName());
        inviteTask.setTaskIcon(taskConfig.getTaskIcon());
        inviteTask.setStatusUpdateTime(nowDate);
        inviteTask.setMobile(userData.getData().getMobile());
        inviteTask.setTaskClassification(taskConfig.getTaskClassification());
        inviteTask.setTaskForm(taskConfig.getTaskForm());
        inviteTask.setEnergyValue(taskConfig.getTaskEnergy());
        inviteTask.setAuditStatus(TaskAuditStatusEnum.NO_AUDIT.getCode());
        inviteTask.setRewardResult(TaskRewardResultEnum.WAIT_RECEIVE.getCode());
        inviteTask.setAchievementValue(String.valueOf(request.getItemID()));
        inviteTask.setAchievementValueDes(request.getItemTitle());
        inviteTask.setRefID(request.getOrderNo());
        if(request.getLeaseType() == 2){
            inviteTask.setAchievementValue(request.getDeviceNo());
        }
        if(config.getEnergyLife() != null && config.getEnergyLife() > 0){
            inviteTask.setExpirationTime(nowDate.plusDays(config.getEnergyLife()));
        }
        taskProgressRepository.saveEntity(inviteTask);

        return BizResultUtil.success();

    }

    /**
     * 订阅消费积分成功事件
     */
    public BizResult consumeBonus(MQConsumeBonus request) {

        if(request.MallID == null || request.MallID <= 0 || request.UserID == null || request.UserID <= 0 || request.ShopID == null || request.ShopID <= 0
                || StringUtils.isEmpty(request.TradeID) || request.Amount == null || request.Amount <= 0 || request.Bonus == null || request.Bonus <= 0){
            return BizResultUtil.fail("参数异常");
        }

        String redisKey = String.format("HJ_Energy_Consume:%d_%s", request.MallID, request.TradeID);
        if(!redisTemplate.getLock(redisKey, request.TradeID, 2000L)){
            return BizResultUtil.fail(0, "操作频繁，稍后再试");

        }

        HJGreenEnergyConfig config = energyConfigRepository.queryOneByMallId(request.MallID);
        if(config == null){
            throw new BizException(0, "未查询到基础配置");
        }

        //todo 绿能黑名单 功能，非会员不可用 绿能
        var mallCardData = clientUser.getMallCard(new GetMallCardRequest(request.MallID, request.UserID));
        if (mallCardData.getCode() != 1) {
            return BizResultUtil.fail(mallCardData.getCode(), mallCardData.getMessage());
        }

        Criteria where = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("UserId").is(request.UserID).and("RefID").is(request.TradeID);
        HJTaskProgress dbProgressDetail =  taskProgressRepository.queryOne(where);
        if(dbProgressDetail != null){
            return BizResultUtil.fail(-2, "当前单号重复提交");
        }

        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("TaskStatus").is(TaskStatusEnum.NORMAL.getCode())
                .and("taskForm").is(TaskFormEnum.GreenConsumption.getCode());
        var taskConfig = taskConfigRepository.queryOne(baseConfigWhere);
        if(taskConfig == null || taskConfig.getTaskType() == null){
            throw new BizException(0, "未查询到相关配置");
        }

        if(CollectionUtils.isEmpty(config.getBonusShopList())){
            throw new BizException(-2, "消费任务商户异常");
        }
        ShopInfo shopInfo = config.getBonusShopList().stream().filter(x -> x.getId() == request.ShopID).findFirst().orElse(null);
        if(shopInfo == null){
            throw new BizException(-2, "消费任务商户异常");
        }

        //查询 门店每日任务上限次数 ，校验
        if(taskConfig.getShopLimit() != null && taskConfig.getShopLimit() > 0){
            //查询当日，当前商户，用户提交次数
            long shopTaskCount = taskProgressRepository.getCountByShopID(request.MallID, request.UserID, String.valueOf(request.ShopID), taskConfig.getTaskNo(), true, taskConfig.getTaskForm());
            if(shopTaskCount >= taskConfig.getShopLimit()){
                throw new BizException(CodeEnum.BIZ_ENERGY_TASK_SHOP_LIMIT);
            }
        }

        long userTaskTotalEnergy = 0L;
        //查询任务限额
        if(taskConfig.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
            long taskCount = taskProgressRepository.getCountByTaskNo(request.MallID, request.UserID, taskConfig.getTaskNo(), false, taskConfig.getTaskForm());
            //单次任务 //查询当前任务ID，所有已激活任务(待领取、领取成功、已过期)
            if(taskCount > 0){
                return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
            }
        }else if(taskConfig.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
            //周期任务，当日参与次数
            if(taskConfig.getTaskLimit() != null && taskConfig.getTaskLimit() > 0){
                long taskCount = taskProgressRepository.getCountByTaskNo(request.MallID, request.UserID, taskConfig.getTaskNo(), true, taskConfig.getTaskForm());
                if(taskCount >= taskConfig.getTaskLimit()){
                    return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                }
            }
            //todo 每周次数限制
            if(taskConfig.getWeekLimit() != null && taskConfig.getWeekLimit() > 0){
                long weekCount = taskProgressRepository.getWeekCountByTaskNo(request.MallID, request.UserID, taskConfig.getTaskNo(), taskConfig.getTaskForm());
                if(weekCount >= taskConfig.getWeekLimit()){
                    return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_WEEK_LIMIT);
                }
            }
            //todo 消费任务 查询 任务每日上限绿能 ，校验
            if(taskConfig.getTaskForm().equals(TaskFormEnum.GreenConsumption.getCode())){
                if(taskConfig.getTaskEnergy() != null && taskConfig.getTaskEnergy() > 0){
                    long taskTotalEnergy = taskProgressRepository.getEnergyByTaskNo(request.MallID, request.UserID, taskConfig.getTaskNo(), true, taskConfig.getTaskForm());
                    if(taskTotalEnergy >= taskConfig.getTaskEnergy()){
                        return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                    }
                    userTaskTotalEnergy = taskTotalEnergy;
                }
            }
        }

        var userData = clientUser.getUser(new GetUserRequest(request.MallID, null, request.UserID));
        if (userData.getCode() != 1) {
            return BizResultUtil.fail(userData.getCode(), userData.getMessage());
        }

        //todo 防止异常创建 绿能账户
        String lockKey = String.format("HJ_Energy_User_Lock:%d_%d", request.MallID, mallCardData.getData().getUID());
        if (redisUtils.getLock(lockKey, 1, 3000L)) {
            try {

                Criteria userCriteria = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("UserId").is(request.UserID);
                HJUserEnergy userEnergy = userEnergyRepository.queryOne(userCriteria, true);
                if(userEnergy == null){
                    userEnergy = HJUserEnergy.CreateEntity(HJUserEnergy.class);
                    userEnergy.setMallid(request.MallID);
                    userEnergy.setUserId(userData.getData().getID());
                    userEnergy.setMobile(userData.getData().getMobile());
                    userEnergy.setUserName(userData.getData().getUserName());
                    userEnergy.setNickName(userData.getData().getNickName());
                    userEnergy.setActivationTime(LocalDateTime.now());
                    userEnergy.setTotalEnergyValue(0L);
                    userEnergy.setTotalCarbonValue(0L);
                    userEnergy.setActivationSource(EnergyActivationSourceEnum.CONSUME_BONUS.getCode());
                    userEnergyRepository.saveEntity(userEnergy);
                }

            } finally {
                redisUtils.releaseLock(lockKey);
            }
        }else{
            return BizResultUtil.fail(0, "操作频繁，稍后再试");
        }


        //任务进度表
        LocalDateTime nowDate = LocalDateTime.now();
        HJTaskProgress inviteTask = HJTaskProgress.CreateEntity(HJTaskProgress.class);
        var recordNo = autoIncrementedStringRepository.
                getNextCode("11", 100000, HJExchangeDetail.class.getName(), "RecordNo", 0L, "00000");
        inviteTask.setMallid(request.MallID);
        inviteTask.setRecordNo(recordNo);
        inviteTask.setUserId(request.UserID);
        inviteTask.setTaskNo(taskConfig.getTaskNo());
        inviteTask.setTaskName(taskConfig.getTaskName());
        inviteTask.setTaskIcon(taskConfig.getTaskIcon());
        inviteTask.setStatusUpdateTime(nowDate);
        inviteTask.setMobile(userData.getData().getMobile());
        inviteTask.setTaskClassification(taskConfig.getTaskClassification());
        inviteTask.setTaskForm(taskConfig.getTaskForm());

        //todo 消费任务，计算待领取 能量值
        //默认 1倍能量值
//        BigDecimal ratios = BigDecimal.valueOf(taskConfig.getAmountRatios() == null ? 1 : taskConfig.getAmountRatios());
//        var energy = BigDecimal.valueOf(request.Bonus).multiply(ratios).setScale(0, RoundingMode.HALF_UP).intValue();
//        inviteTask.setEnergyValue(energy);
//        if(taskConfig.getEnergyLimit() != null && taskConfig.getEnergyLimit() <= energy){
//            inviteTask.setEnergyValue(taskConfig.getEnergyLimit());
//        }
        //消费积分订阅，可积分商户 获取兑换比例，设置发放上限
        BigDecimal ratios = BigDecimal.valueOf(taskConfig.getShopAmountRatios() == null ? 1 : taskConfig.getShopAmountRatios());
        var energy = BigDecimal.valueOf(request.Bonus).multiply(ratios).setScale(0, RoundingMode.HALF_UP).intValue();
        inviteTask.setEnergyValue(energy);
        if(taskConfig.getShopEnergyLimit() != null && taskConfig.getShopEnergyLimit() > 0 && taskConfig.getShopEnergyLimit() <= energy){
            inviteTask.setEnergyValue(taskConfig.getShopEnergyLimit());
        }
        //todo 消费任务 查询 任务每日上限绿能 ，校验
        if(taskConfig.getTaskForm().equals(TaskFormEnum.GreenConsumption.getCode())){
            if(userTaskTotalEnergy > 0){
//                long taskTotalEnergy = taskProgressRepository.getEnergyByTaskNo(request.MallID, request.UserID, taskConfig.getTaskNo(), true, taskConfig.getTaskForm());
                long waitEnergy = taskConfig.getTaskEnergy() - userTaskTotalEnergy;
                if(waitEnergy < inviteTask.getEnergyValue()){
                    inviteTask.setEnergyValue((int) waitEnergy);
                }
            }
        }

        inviteTask.setAuditStatus(TaskAuditStatusEnum.NO_AUDIT.getCode());
        inviteTask.setRewardResult(TaskRewardResultEnum.WAIT_RECEIVE.getCode());
        inviteTask.setAchievementValueDes(String.valueOf(request.ShopID));
        inviteTask.setAchievementValue(request.ShopName);
        inviteTask.setRefID(request.TradeID);
        if(config.getEnergyLife() != null && config.getEnergyLife() > 0){
            inviteTask.setExpirationTime(nowDate.plusDays(config.getEnergyLife()));
        }
        taskProgressRepository.saveEntity(inviteTask);

        return BizResultUtil.success();


    }

    /**
     * 活动入场 券核销事件
     */
    public BizResult useCoupon(MQUseCouponRequest request) {

        if(request.MallID <= 0 || request.UserID <= 0 || request.CouponID <= 0
                || StringUtils.isEmpty(request.ThirdPartyID)){
            return BizResultUtil.fail("参数异常");
        }
        if (!request.Type.equals(7)) {
            return new BizResult(1, "非入场券");
        }

        //region 处理核销时间
        DateTimeFormatter formatter = DateTimeFormatter.ISO_DATE_TIME;
        ZonedDateTime zonedDateTime = ZonedDateTime.parse(request.OperatorTime, formatter);
        LocalDateTime operatorTime = zonedDateTime.toLocalDateTime();
        //endregion

        String redisKey = String.format("HJ_Energy_Coupon:%d_%d_%s", request.MallID, request.UserID, request.ThirdPartyID);
        if(!redisTemplate.getLock(redisKey, request.ThirdPartyID, 2000L)){
            return BizResultUtil.fail(0, "操作频繁，稍后再试");
        }

        HJGreenEnergyConfig config = energyConfigRepository.queryOneByMallId(request.MallID);
        if(config == null){
            throw new BizException(0, "未查询到基础配置");
        }

        //todo 绿能黑名单 功能，非会员不可用 绿能
        var mallCardData = clientUser.getMallCard(new GetMallCardRequest(request.MallID, request.UserID));
        if (mallCardData.getCode() != 1) {
            return BizResultUtil.fail(mallCardData.getCode(), mallCardData.getMessage());
        }

//        //todo 阅读/活动参与任务：任务全周期内单个id均不支持重复发放奖励，单日周期内N次指单日可获得奖励的最大上限次数，是否重复完成以改子任务是否触发奖励发放为准。
//        //活动 ID，作为外部ID
//        Criteria where = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("UserId").is(request.UserID).and("AchievementValue").is(request.ThirdPartyID);
//        HJTaskProgress dbProgressDetail =  taskProgressRepository.queryOne(where, true);
//        if(dbProgressDetail != null){
//            return BizResultUtil.fail(-2, "当前入场活动重复提交");
//        }


        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("TaskStatus").is(TaskStatusEnum.NORMAL.getCode())
                .and("taskForm").is(TaskFormEnum.EventEntry.getCode());
        var taskConfigList = taskConfigRepository.query(baseConfigWhere);
        if(CollectionUtils.isEmpty(taskConfigList)){
            throw new BizException(0, "未查询到相关配置");
        }

        var userData = clientUser.getUser(new GetUserRequest(request.MallID, null, request.UserID));
        if (userData.getCode() != 1) {
            return BizResultUtil.fail(userData.getCode(), userData.getMessage());
        }

        //todo 防止异常创建 绿能账户
        String lockKey = String.format("HJ_Energy_User_Lock:%d_%d", request.MallID, mallCardData.getData().getUID());
        if (redisUtils.getLock(lockKey, 1, 3000L)) {
            try {

                Criteria userCriteria = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("UserId").is(request.UserID);
                HJUserEnergy userEnergy = userEnergyRepository.queryOne(userCriteria, true);
                if(userEnergy == null){
                    userEnergy = HJUserEnergy.CreateEntity(HJUserEnergy.class);
                    userEnergy.setMallid(request.MallID);
                    userEnergy.setUserId(userData.getData().getID());
                    userEnergy.setMobile(userData.getData().getMobile());
                    userEnergy.setUserName(userData.getData().getUserName());
                    userEnergy.setNickName(userData.getData().getNickName());
                    userEnergy.setActivationTime(LocalDateTime.now());
                    userEnergy.setTotalEnergyValue(0L);
                    userEnergy.setTotalCarbonValue(0L);
                    userEnergy.setActivationSource(EnergyActivationSourceEnum.EVENT_ENTRY.getCode());
                    userEnergyRepository.saveEntity(userEnergy);
                }

            } finally {
                redisUtils.releaseLock(lockKey);
            }
        }else{
            return BizResultUtil.fail(0, "操作频繁，稍后再试");
        }



        for (HJTaskConfig taskConfig : taskConfigList) {

            //todo 阅读/活动参与任务：任务全周期内单个id均不支持重复发放奖励，单日周期内N次指单日可获得奖励的最大上限次数，是否重复完成以改子任务是否触发奖励发放为准。
            Criteria whereProgress = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("TaskNo").is(taskConfig.getTaskNo())
                    .and("UserId").is(request.UserID).and("AchievementValue").is(request.ThirdPartyID);
            HJTaskProgress dbProgressDetail =  taskProgressRepository.queryOne(whereProgress, true);
            if(dbProgressDetail != null){
//                return BizResultUtil.fail(-2, "当前入场活动重复提交");
                continue;
            }

            if(CollectionUtils.isEmpty(taskConfig.getActivityInfoList())){
//                throw new BizException(-2, "活动任务异常");
                continue;
            }
            ExternalTaskInfoModel activityInfo = taskConfig.getActivityInfoList().stream().filter(x -> x.getId().toString().equals(request.ThirdPartyID)).findFirst().orElse(null);
            if(activityInfo == null){
//                throw new BizException(-2, "活动任务异常");
                continue;
            }

            //查询任务限额
            if(taskConfig.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
                long taskCount = taskProgressRepository.getCountByTaskNo(request.MallID, request.UserID, taskConfig.getTaskNo(), false, taskConfig.getTaskForm());
                //单次任务 //查询当前任务ID，所有已激活任务(待领取、领取成功、已过期)
                if(taskCount > 0){
//                    return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                    continue;
                }
            }else if(taskConfig.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
                //周期任务，当日参与次数
                if(taskConfig.getTaskLimit() != null && taskConfig.getTaskLimit() > 0){
                    long taskCount = taskProgressRepository.getCountByTaskNo(request.MallID, request.UserID, taskConfig.getTaskNo(), true, taskConfig.getTaskForm());
                    if(taskCount >= taskConfig.getTaskLimit()){
//                        return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                        continue;
                    }
                }
                //todo 每周次数限制
                if(taskConfig.getWeekLimit() != null && taskConfig.getWeekLimit() > 0){
                    long weekCount = taskProgressRepository.getWeekCountByTaskNo(request.MallID, request.UserID, taskConfig.getTaskNo(), taskConfig.getTaskForm());
                    if(weekCount >= taskConfig.getWeekLimit()){
                        continue;
                    }
                }
            }
            //任务进度表
            LocalDateTime nowDate = LocalDateTime.now();
            HJTaskProgress inviteTask = HJTaskProgress.CreateEntity(HJTaskProgress.class);
            var recordNo = autoIncrementedStringRepository.
                    getNextCode("11", 100000, HJExchangeDetail.class.getName(), "RecordNo", 0L, "00000");
            inviteTask.setMallid(request.MallID);
            inviteTask.setRecordNo(recordNo);
            inviteTask.setUserId(request.UserID);
            inviteTask.setTaskNo(taskConfig.getTaskNo());
            inviteTask.setTaskName(taskConfig.getTaskName());
            inviteTask.setTaskIcon(taskConfig.getTaskIcon());
            inviteTask.setStatusUpdateTime(nowDate);
            inviteTask.setMobile(userData.getData().getMobile());
            inviteTask.setTaskClassification(taskConfig.getTaskClassification());
            inviteTask.setTaskForm(taskConfig.getTaskForm());
            inviteTask.setEnergyValue(taskConfig.getTaskEnergy());
            inviteTask.setAuditStatus(TaskAuditStatusEnum.NO_AUDIT.getCode());
            inviteTask.setRewardResult(TaskRewardResultEnum.WAIT_RECEIVE.getCode());
            inviteTask.setAchievementValue(request.ThirdPartyID);
            inviteTask.setAchievementValueDes(request.Name);
            inviteTask.setRefID(request.VCode);
            if(config.getEnergyLife() != null && config.getEnergyLife() > 0){
                inviteTask.setExpirationTime(nowDate.plusDays(config.getEnergyLife()));
            }
            taskProgressRepository.saveEntity(inviteTask);
        }

        return BizResultUtil.success();

    }

    /**
     * 车牌绑定事件
     */
    public BizResult parkBindCar(MQParkBindCarRequest request) {
        if(request.UID<=0){
            return new BizResult(1,"用户id不存在");
        }
        if(StringUtils.isEmpty(request.PlateNo)){
            return new BizResult(1,"车牌号为空");
        }
        if(!request.baseNew()){
            return new BizResult(1,"不是新能源车牌");
        }

        String redisKey = String.format("HJ_Energy_ParkBindCar:%d_%s", request.MallID, request.PlateNo);
        if(!redisTemplate.getLock(redisKey, request.PlateNo, 2000L)){
            return BizResultUtil.fail(0, "操作频繁，稍后再试");
        }

        HJGreenEnergyConfig config = energyConfigRepository.queryOneByMallId(request.MallID);
        if(config == null){
            throw new BizException(0, "未查询到基础配置");
        }

        //todo 绿能黑名单 功能，非会员不可用 绿能
        var mallCardData = clientUser.getMallCard(new GetMallCardRequest(request.MallID, request.UID));
        if (mallCardData.getCode() != 1) {
            return BizResultUtil.fail(mallCardData.getCode(), mallCardData.getMessage());
        }


        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("TaskStatus").is(TaskStatusEnum.NORMAL.getCode())
                .and("taskForm").is(TaskFormEnum.BindEnergyPlate.getCode());
        var taskConfig = taskConfigRepository.queryOne(baseConfigWhere);
        if(taskConfig == null || taskConfig.getTaskType() == null){
            throw new BizException(0, "未查询到相关配置");
        }

        //查询任务限额
        if(taskConfig.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
            long taskCount = taskProgressRepository.getCountByTaskNo(request.MallID, request.UID, taskConfig.getTaskNo(), false, taskConfig.getTaskForm());
            //单次任务 //查询当前任务ID，所有已激活任务(待领取、领取成功、已过期)
            if(taskCount > 0){
                return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
            }
        }else if(taskConfig.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
            //周期任务，当日参与次数
            if(taskConfig.getTaskLimit() != null && taskConfig.getTaskLimit() > 0){
                long taskCount = taskProgressRepository.getCountByTaskNo(request.MallID, request.UID, taskConfig.getTaskNo(), true, taskConfig.getTaskForm());
                if(taskCount >= taskConfig.getTaskLimit()){
                    return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                }
            }
            //todo 每周次数限制
            if(taskConfig.getWeekLimit() != null && taskConfig.getWeekLimit() > 0){
                long weekCount = taskProgressRepository.getWeekCountByTaskNo(request.MallID, request.UID, taskConfig.getTaskNo(), taskConfig.getTaskForm());
                if(weekCount >= taskConfig.getWeekLimit()){
                    return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_WEEK_LIMIT);
                }
            }
        }

        var userData = clientUser.getUser(new GetUserRequest(request.MallID, null, request.UID));
        if (userData.getCode() != 1) {
            return BizResultUtil.fail(userData.getCode(), userData.getMessage());
        }

        //todo 防止异常创建 绿能账户
        String lockKey = String.format("HJ_Energy_User_Lock:%d_%d", request.MallID, mallCardData.getData().getUID());
        if (redisUtils.getLock(lockKey, 1, 3000L)) {
            try {

                Criteria userCriteria = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("UserId").is(request.UID);
                HJUserEnergy userEnergy = userEnergyRepository.queryOne(userCriteria, true);
                if(userEnergy == null){
                    userEnergy = HJUserEnergy.CreateEntity(HJUserEnergy.class);
                    userEnergy.setMallid(request.MallID);
                    userEnergy.setUserId(userData.getData().getID());
                    userEnergy.setMobile(userData.getData().getMobile());
                    userEnergy.setUserName(userData.getData().getUserName());
                    userEnergy.setNickName(userData.getData().getNickName());
                    userEnergy.setActivationTime(LocalDateTime.now());
                    userEnergy.setTotalEnergyValue(0L);
                    userEnergy.setTotalCarbonValue(0L);
                    userEnergy.setActivationSource(EnergyActivationSourceEnum.BIND_CAR.getCode());
                    userEnergyRepository.saveEntity(userEnergy);
                }

            } finally {
                redisUtils.releaseLock(lockKey);
            }
        }else{
            return BizResultUtil.fail(0, "操作频繁，稍后再试");
        }


        //任务进度表
        LocalDateTime nowDate = LocalDateTime.now();
        HJTaskProgress inviteTask = HJTaskProgress.CreateEntity(HJTaskProgress.class);
        var recordNo = autoIncrementedStringRepository.
                getNextCode("11", 100000, HJExchangeDetail.class.getName(), "RecordNo", 0L, "00000");
        inviteTask.setMallid(request.MallID);
        inviteTask.setRecordNo(recordNo);
        inviteTask.setUserId(request.UID);
        inviteTask.setTaskNo(taskConfig.getTaskNo());
        inviteTask.setTaskName(taskConfig.getTaskName());
        inviteTask.setTaskIcon(taskConfig.getTaskIcon());
        inviteTask.setStatusUpdateTime(nowDate);
        inviteTask.setMobile(userData.getData().getMobile());
        inviteTask.setTaskClassification(taskConfig.getTaskClassification());
        inviteTask.setTaskForm(taskConfig.getTaskForm());
        inviteTask.setEnergyValue(taskConfig.getTaskEnergy());
        inviteTask.setAuditStatus(TaskAuditStatusEnum.NO_AUDIT.getCode());
        inviteTask.setRewardResult(TaskRewardResultEnum.WAIT_RECEIVE.getCode());
        inviteTask.setAchievementValue(request.PlateNo);
        inviteTask.setAchievementValueDes(request.PlateNo);
        if(config.getEnergyLife() != null && config.getEnergyLife() > 0){
            inviteTask.setExpirationTime(nowDate.plusDays(config.getEnergyLife()));
        }
        taskProgressRepository.saveEntity(inviteTask);

        return BizResultUtil.success();


    }

    /**
     * 车场缴费事件
     */
    public BizResult payParkFee(MQPayParkFeeRequest request) {
        if(request.UID==null||request.UID<=0){
            return new BizResult(1,"用户id不存在");
        }
        if(!StringUtils.isEmpty(request.Barcode)){
            return new BizResult(1,"无牌车");
        }
        if(StringUtils.isEmpty(request.PlateNo)){
            return new BizResult(1,"车牌号为空");
        }
        if(!request.baseNew()){
            return new BizResult(1,"不是新能源车牌");
        }

        String redisKey = String.format("HJ_Energy_ParkFee:%d_%s", request.MallID, request.PlateNo);
        if(!redisTemplate.getLock(redisKey, request.PlateNo, 2000L)){
            return BizResultUtil.fail(0, "操作频繁，稍后再试");
        }

        HJGreenEnergyConfig config = energyConfigRepository.queryOneByMallId(request.MallID);
        if(config == null){
            throw new BizException(0, "未查询到基础配置");
        }

        //todo 绿能黑名单 功能，非会员不可用 绿能
        var mallCardData = clientUser.getMallCard(new GetMallCardRequest(request.MallID, request.UID));
        if (mallCardData.getCode() != 1) {
            return BizResultUtil.fail(mallCardData.getCode(), mallCardData.getMessage());
        }


        Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("TaskStatus").is(TaskStatusEnum.NORMAL.getCode())
                .and("taskForm").is(TaskFormEnum.EnergyPayment.getCode());
        var taskConfig = taskConfigRepository.queryOne(baseConfigWhere);
        if(taskConfig == null || taskConfig.getTaskType() == null){
            throw new BizException(0, "未查询到相关配置");
        }

        //查询任务限额
        if(taskConfig.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
            long taskCount = taskProgressRepository.getCountByTaskNo(request.MallID, request.UID, taskConfig.getTaskNo(), false, taskConfig.getTaskForm());
            //单次任务 //查询当前任务ID，所有已激活任务(待领取、领取成功、已过期)
            if(taskCount > 0){
                return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
            }
        }else if(taskConfig.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
            //周期任务，当日参与次数
            if(taskConfig.getTaskLimit() != null && taskConfig.getTaskLimit() > 0){
                long taskCount = taskProgressRepository.getCountByTaskNo(request.MallID, request.UID, taskConfig.getTaskNo(), true, taskConfig.getTaskForm());
                if(taskCount >= taskConfig.getTaskLimit()){
                    return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                }
            }
            //todo 每周次数限制
            if(taskConfig.getWeekLimit() != null && taskConfig.getWeekLimit() > 0){
                long weekCount = taskProgressRepository.getWeekCountByTaskNo(request.MallID, request.UID, taskConfig.getTaskNo(), taskConfig.getTaskForm());
                if(weekCount >= taskConfig.getWeekLimit()){
                    return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_WEEK_LIMIT);
                }
            }
        }

        var userData = clientUser.getUser(new GetUserRequest(request.MallID, null, request.UID));
        if (userData.getCode() != 1) {
            return BizResultUtil.fail(userData.getCode(), userData.getMessage());
        }

        //todo 防止异常创建 绿能账户
        String lockKey = String.format("HJ_Energy_User_Lock:%d_%d", request.MallID, mallCardData.getData().getUID());
        if (redisUtils.getLock(lockKey, 1, 3000L)) {
            try {

                Criteria userCriteria = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("UserId").is(request.UID);
                HJUserEnergy userEnergy = userEnergyRepository.queryOne(userCriteria, true);
                if(userEnergy == null){
                    userEnergy = HJUserEnergy.CreateEntity(HJUserEnergy.class);
                    userEnergy.setMallid(request.MallID);
                    userEnergy.setUserId(userData.getData().getID());
                    userEnergy.setMobile(userData.getData().getMobile());
                    userEnergy.setUserName(userData.getData().getUserName());
                    userEnergy.setNickName(userData.getData().getNickName());
                    userEnergy.setActivationTime(LocalDateTime.now());
                    userEnergy.setTotalEnergyValue(0L);
                    userEnergy.setTotalCarbonValue(0L);
                    userEnergy.setActivationSource(EnergyActivationSourceEnum.PARK_FEE.getCode());
                    userEnergyRepository.saveEntity(userEnergy);
                }

            } finally {
                redisUtils.releaseLock(lockKey);
            }
        }else{
            return BizResultUtil.fail(0, "操作频繁，稍后再试");
        }


        //任务进度表
        LocalDateTime nowDate = LocalDateTime.now();
        HJTaskProgress inviteTask = HJTaskProgress.CreateEntity(HJTaskProgress.class);
        var recordNo = autoIncrementedStringRepository.
                getNextCode("11", 100000, HJExchangeDetail.class.getName(), "RecordNo", 0L, "00000");
        inviteTask.setMallid(request.MallID);
        inviteTask.setRecordNo(recordNo);
        inviteTask.setUserId(request.UID);
        inviteTask.setTaskNo(taskConfig.getTaskNo());
        inviteTask.setTaskName(taskConfig.getTaskName());
        inviteTask.setTaskIcon(taskConfig.getTaskIcon());
        inviteTask.setStatusUpdateTime(nowDate);
        inviteTask.setMobile(userData.getData().getMobile());
        inviteTask.setTaskClassification(taskConfig.getTaskClassification());
        inviteTask.setTaskForm(taskConfig.getTaskForm());
        inviteTask.setEnergyValue(taskConfig.getTaskEnergy());
        inviteTask.setAuditStatus(TaskAuditStatusEnum.NO_AUDIT.getCode());
        inviteTask.setRewardResult(TaskRewardResultEnum.WAIT_RECEIVE.getCode());
        inviteTask.setAchievementValue(request.PlateNo);
        inviteTask.setAchievementValueDes(request.PlateNo);
        if(config.getEnergyLife() != null && config.getEnergyLife() > 0){
            inviteTask.setExpirationTime(nowDate.plusDays(config.getEnergyLife()));
        }
        taskProgressRepository.saveEntity(inviteTask);

        return BizResultUtil.success();
    }

    /**
     * 卡等级变更事件
     */
    public BizResult gradeChange(MQGradeChangeModel request){

        if(request.GradeType == 0){
            //升级事件
            String redisKey = String.format("HJ_Energy_GradeChange:%d_%s", request.MallID, request.UserID);
            if(!redisTemplate.getLock(redisKey, request.UserID, 5000L)){
                return BizResultUtil.fail(0, "操作频繁，稍后再试");
            }

            HJGreenEnergyConfig config = energyConfigRepository.queryOneByMallId(request.MallID);
            if(config == null){
                throw new BizException(0, "未查询到基础配置");
            }

            //todo 绿能黑名单 功能，非会员不可用 绿能
            var mallCardData = clientUser.getMallCard(new GetMallCardRequest(request.MallID, request.UserID));
            if (mallCardData.getCode() != 1) {
                return BizResultUtil.fail(mallCardData.getCode(), mallCardData.getMessage());
            }


            Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("TaskStatus").is(TaskStatusEnum.NORMAL.getCode())
                    .and("taskForm").is(TaskFormEnum.UpgradeMembership.getCode());
            var taskConfig = taskConfigRepository.queryOne(baseConfigWhere);
            if(taskConfig == null || taskConfig.getTaskType() == null){
                throw new BizException(0, "未查询到相关配置");
            }

            //查询任务限额
            if(taskConfig.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
                long taskCount = taskProgressRepository.getCountByTaskNo(request.MallID, request.UserID, taskConfig.getTaskNo(), false, taskConfig.getTaskForm());
                //单次任务 //查询当前任务ID，所有已激活任务(待领取、领取成功、已过期)
                if(taskCount > 0){
                    return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                }
            }else if(taskConfig.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
                //周期任务，当日参与次数
                if(taskConfig.getTaskLimit() != null && taskConfig.getTaskLimit() > 0){
                    long taskCount = taskProgressRepository.getCountByTaskNo(request.MallID, request.UserID, taskConfig.getTaskNo(), true, taskConfig.getTaskForm());
                    if(taskCount >= taskConfig.getTaskLimit()){
                        return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                    }
                }
                //todo 每周次数限制
                if(taskConfig.getWeekLimit() != null && taskConfig.getWeekLimit() > 0){
                    long weekCount = taskProgressRepository.getWeekCountByTaskNo(request.MallID, request.UserID, taskConfig.getTaskNo(), taskConfig.getTaskForm());
                    if(weekCount >= taskConfig.getWeekLimit()){
                        return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_WEEK_LIMIT);
                    }
                }
            }

            var userData = clientUser.getUser(new GetUserRequest(request.MallID, null, request.UserID));
            if (userData.getCode() != 1) {
                return BizResultUtil.fail(userData.getCode(), userData.getMessage());
            }

            //todo 防止异常创建 绿能账户
            String lockKey = String.format("HJ_Energy_User_Lock:%d_%d", request.MallID, mallCardData.getData().getUID());
            if (redisUtils.getLock(lockKey, 1, 3000L)) {
                try {
                    Criteria userCriteria = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("UserId").is(request.UserID);
                    HJUserEnergy userEnergy = userEnergyRepository.queryOne(userCriteria, true);
                    if(userEnergy == null){
                        userEnergy = HJUserEnergy.CreateEntity(HJUserEnergy.class);
                        userEnergy.setMallid(request.MallID);
                        userEnergy.setUserId(userData.getData().getID());
                        userEnergy.setMobile(userData.getData().getMobile());
                        userEnergy.setUserName(userData.getData().getUserName());
                        userEnergy.setNickName(userData.getData().getNickName());
                        userEnergy.setActivationTime(LocalDateTime.now());
                        userEnergy.setTotalEnergyValue(0L);
                        userEnergy.setTotalCarbonValue(0L);
                        userEnergy.setActivationSource(EnergyActivationSourceEnum.UPGRADE_MEMBERSHIP.getCode());
                        userEnergyRepository.saveEntity(userEnergy);
                    }
                } finally {
                    redisUtils.releaseLock(lockKey);
                }
            }else{
                return BizResultUtil.fail(0, "操作频繁，稍后再试");
            }

            //任务进度表
            LocalDateTime nowDate = LocalDateTime.now();
            HJTaskProgress inviteTask = HJTaskProgress.CreateEntity(HJTaskProgress.class);
            var recordNo = autoIncrementedStringRepository.
                    getNextCode("11", 100000, HJExchangeDetail.class.getName(), "RecordNo", 0L, "00000");
            inviteTask.setMallid(request.MallID);
            inviteTask.setRecordNo(recordNo);
            inviteTask.setUserId(request.UserID);
            inviteTask.setTaskNo(taskConfig.getTaskNo());
            inviteTask.setTaskName(taskConfig.getTaskName());
            inviteTask.setTaskIcon(taskConfig.getTaskIcon());
            inviteTask.setStatusUpdateTime(nowDate);
            inviteTask.setMobile(userData.getData().getMobile());
            inviteTask.setTaskClassification(taskConfig.getTaskClassification());
            inviteTask.setTaskForm(taskConfig.getTaskForm());
            inviteTask.setEnergyValue(taskConfig.getTaskEnergy());
            inviteTask.setAuditStatus(TaskAuditStatusEnum.NO_AUDIT.getCode());
            inviteTask.setRewardResult(TaskRewardResultEnum.WAIT_RECEIVE.getCode());
            inviteTask.setAchievementValue(request.CreateTime);
            inviteTask.setAchievementValueDes(request.CreateTime);
            if(config.getEnergyLife() != null && config.getEnergyLife() > 0){
                inviteTask.setExpirationTime(nowDate.plusDays(config.getEnergyLife()));
            }
            taskProgressRepository.saveEntity(inviteTask);

        }

        return BizResultUtil.success();

    }

    /**
     * 开绑卡事件
     */
    public BizResult openOrBindingMallCard(MQOpenOrBindingMallCardModel request){

        if(request.CardLevel == 2){
            //直接开通联名会员
            String redisKey = String.format("HJ_Energy_OpenOrBinding:%d_%s", request.MallID, request.UID);
            if(!redisTemplate.getLock(redisKey, request.UID, 5000L)){
                return BizResultUtil.fail(0, "操作频繁，稍后再试");
            }

            HJGreenEnergyConfig config = energyConfigRepository.queryOneByMallId(request.MallID);
            if(config == null){
                throw new BizException(0, "未查询到基础配置");
            }

            Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("TaskStatus").is(TaskStatusEnum.NORMAL.getCode())
                    .and("taskForm").is(TaskFormEnum.UpgradeMembership.getCode());
            var taskConfig = taskConfigRepository.queryOne(baseConfigWhere);
            if(taskConfig == null || taskConfig.getTaskType() == null){
                throw new BizException(0, "未查询到相关配置");
            }

            //查询任务限额
            if(taskConfig.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
                long taskCount = taskProgressRepository.getCountByTaskNo(request.MallID, request.UID, taskConfig.getTaskNo(), false, taskConfig.getTaskForm());
                //单次任务 //查询当前任务ID，所有已激活任务(待领取、领取成功、已过期)
                if(taskCount > 0){
                    return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                }
            }else if(taskConfig.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
                //周期任务，当日参与次数
                if(taskConfig.getTaskLimit() != null && taskConfig.getTaskLimit() > 0){
                    long taskCount = taskProgressRepository.getCountByTaskNo(request.MallID, request.UID, taskConfig.getTaskNo(), true, taskConfig.getTaskForm());
                    if(taskCount >= taskConfig.getTaskLimit()){
                        return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_LIMIT);
                    }
                }
                //todo 每周次数限制
                if(taskConfig.getWeekLimit() != null && taskConfig.getWeekLimit() > 0){
                    long weekCount = taskProgressRepository.getWeekCountByTaskNo(request.MallID, request.UID, taskConfig.getTaskNo(), taskConfig.getTaskForm());
                    if(weekCount >= taskConfig.getWeekLimit()){
                        return BizResultUtil.fail(CodeEnum.BIZ_ENERGY_TASK_WEEK_LIMIT);
                    }
                }
            }

            var userData = clientUser.getUser(new GetUserRequest(request.MallID, null, request.UID));
            if (userData.getCode() != 1) {
                return BizResultUtil.fail(userData.getCode(), userData.getMessage());
            }

            //todo 防止异常创建 绿能账户
            String lockKey = String.format("HJ_Energy_User_Lock:%d_%d", request.getMallID(), request.UID);
            if (redisUtils.getLock(lockKey, 1, 3000L)) {
                try {
                    Criteria userCriteria = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("UserId").is(request.UID);
                    HJUserEnergy userEnergy = userEnergyRepository.queryOne(userCriteria, true);
                    if(userEnergy == null){
                        userEnergy = HJUserEnergy.CreateEntity(HJUserEnergy.class);
                        userEnergy.setMallid(request.MallID);
                        userEnergy.setUserId(userData.getData().getID());
                        userEnergy.setMobile(userData.getData().getMobile());
                        userEnergy.setUserName(userData.getData().getUserName());
                        userEnergy.setNickName(userData.getData().getNickName());
                        userEnergy.setActivationTime(LocalDateTime.now());
                        userEnergy.setTotalEnergyValue(0L);
                        userEnergy.setTotalCarbonValue(0L);
                        userEnergy.setActivationSource(EnergyActivationSourceEnum.UPGRADE_MEMBERSHIP.getCode());
                        userEnergyRepository.saveEntity(userEnergy);
                    }
                } finally {
                    redisUtils.releaseLock(lockKey);
                }
            }else{
                return BizResultUtil.fail(0, "操作频繁，稍后再试");
            }

            //任务进度表
            LocalDateTime nowDate = LocalDateTime.now();
            HJTaskProgress inviteTask = HJTaskProgress.CreateEntity(HJTaskProgress.class);
            var recordNo = autoIncrementedStringRepository.
                    getNextCode("11", 100000, HJExchangeDetail.class.getName(), "RecordNo", 0L, "00000");
            inviteTask.setMallid(request.MallID);
            inviteTask.setRecordNo(recordNo);
            inviteTask.setUserId(request.UID);
            inviteTask.setTaskNo(taskConfig.getTaskNo());
            inviteTask.setTaskName(taskConfig.getTaskName());
            inviteTask.setTaskIcon(taskConfig.getTaskIcon());
            inviteTask.setStatusUpdateTime(nowDate);
            inviteTask.setMobile(userData.getData().getMobile());
            inviteTask.setTaskClassification(taskConfig.getTaskClassification());
            inviteTask.setTaskForm(taskConfig.getTaskForm());
            inviteTask.setEnergyValue(taskConfig.getTaskEnergy());
            inviteTask.setAuditStatus(TaskAuditStatusEnum.NO_AUDIT.getCode());
            inviteTask.setRewardResult(TaskRewardResultEnum.WAIT_RECEIVE.getCode());
            inviteTask.setAchievementValue(request.CreateTime);
            inviteTask.setAchievementValueDes(request.CreateTime);
            if(config.getEnergyLife() != null && config.getEnergyLife() > 0){
                inviteTask.setExpirationTime(nowDate.plusDays(config.getEnergyLife()));
            }
            taskProgressRepository.saveEntity(inviteTask);

        }

        return BizResultUtil.success();

    }

    /**
     * 任务进度查询/每晚一次
     */
    public BizResult taskProgressExpire() {

        CompletableFuture.runAsync(()->{

            //todo 任务进度 查询 过期处理
            var nowDate = LocalDateTime.now();
            var orders = taskProgressRepository.query(Criteria.where("RewardResult").is(TaskRewardResultEnum.WAIT_RECEIVE.getCode()).and("ExpirationTime").lte(nowDate));
            for (var order : orders) {
                String redisKey = String.format("HJ_Energy_Expire_Order:%d_%s", order.getMallid(), order.getRecordNo());
                if(!redisTemplate.getLock(redisKey, order.getRecordNo(), 5000L)){
                    throw new BizException(0, "订单操作频繁");
                }
                try {
                    HJTaskProgress dbTaskProgress = order.CreateEntity();
                    dbTaskProgress.setRewardResult(TaskRewardResultEnum.EXPIRED.getCode());
                    dbTaskProgress.setStatusUpdateTime(nowDate);
                    dbTaskProgress.setReason("定时任务-自动过期");
                    taskProgressRepository.saveEntity(dbTaskProgress);

                }finally {
                    redisTemplate.remove(redisKey);
                }
            }
        });

        return BizResultUtil.success();
    }

    /**
     * 任务活跃度提醒/每晚处理
     */
    public BizResult taskProgressActiveReminder() {

        CompletableFuture.runAsync(()->{
            //todo 任务活跃度提醒 每日处理
            Criteria baseConfigWhere = Criteria.where(DBConsts.BIZSTATUS).is(BizStatusEnum.NORMAL.getCode());
            var baseConfigList = energyConfigRepository.query(baseConfigWhere);
            if(!CollectionUtils.isEmpty(baseConfigList)) {
                var nDate = LocalDateTime.now();
                for (HJGreenEnergyConfig baseConfig : baseConfigList) {
                    //todo 活跃度提醒
                    if(baseConfig.getTaskActiveReminder() != null && baseConfig.getTaskActiveReminder() > 0) {
                        var expiryEndDate = nDate.minusDays(baseConfig.getTaskActiveReminder());
                        var expiryStartDate = expiryEndDate.minusDays(1);
                        //任务活跃提醒时效 示例：如配置10天，会员最后一次能量变更在1号，则11号会对该会员推送提醒任务，如会员未回归操作，则21号会对该会员再次推送提醒任务
                        var userEnergyList = userEnergyRepository.query(Criteria.where(DBConsts.MAll_ID).is(baseConfig.getMallid()).and(DBConsts.UPDATE_TIME).gte(expiryStartDate).lt(expiryEndDate));
                        for (HJUserEnergy userEnergyModel : userEnergyList) {

                            String redisKey = String.format("HJ_Energy_Active_Reminder:%d_%s", userEnergyModel.getMallid(), userEnergyModel.getUserId());
                            //加缓存 //记录推送，防止重复推送
                            LocalDateTime midnight = nDate.toLocalDate().atTime(LocalTime.MIDNIGHT).plusDays(baseConfig.getTaskActiveReminder());
                            // 计算当前时间到 24 点的时间差
                            Duration duration = Duration.between(nDate, midnight);
                            if(!redisTemplate.getLock(redisKey, userEnergyModel.getUserId(), duration.toMillis())){
                                continue;
                            }
                            try {
                                var sendRequest = new SendMessageRequest();
                                sendRequest.Module = "custombusiness";
                                sendRequest.Event = "HuiJu_Energy_Active_Notice";//荟聚 能量 活跃提醒

                                Map<String, String> parameters = new HashMap<>();
                                parameters.put("UserName", Objects.requireNonNullElse(userEnergyModel.getUserName(), ""));
                                parameters.put("NickName", Objects.requireNonNullElse(userEnergyModel.getNickName(), ""));
                                parameters.put("TotalEnergyValue", Objects.requireNonNullElse(String.valueOf(userEnergyModel.getTotalEnergyValue()), ""));
                                parameters.put("RemainingEnergyValue", Objects.requireNonNullElse(String.valueOf(userEnergyModel.getRemainingEnergyValue()), ""));
                                parameters.put("TotalCarbonValue", Objects.requireNonNullElse(String.valueOf(userEnergyModel.getTotalCarbonValue()), ""));
                                sendRequest.Parameters = parameters;
                                sendRequest.MallId = userEnergyModel.getMallid();
                                var userAuth = new UserAuth();
                                userAuth.UserId = userEnergyModel.getUserId();
                                userAuth.Mobile = userEnergyModel.getMobile();
                                userAuth.UserType = 1;
                                sendRequest.UserAuth = userAuth;
                                messageCenterClient.sendMessage(sendRequest);

                            }finally {

                            }

                        }
                    }

                }
            }

        });

        return BizResultUtil.success();
    }


    /**
     * 能量过期提醒 / 每小时一次
     */
    public BizResult taskProgressHourJob() {

        CompletableFuture.runAsync(()->{

            Criteria baseConfigWhere = Criteria.where(DBConsts.BIZSTATUS).is(BizStatusEnum.NORMAL.getCode());
            var baseConfigList = energyConfigRepository.query(baseConfigWhere);
            if(!CollectionUtils.isEmpty(baseConfigList)){
                var nowDate = LocalDateTime.now();

                for (HJGreenEnergyConfig baseConfig : baseConfigList) {
                    //todo 每小时 过期提醒
                    if(baseConfig.getExpirationReminder() != null && baseConfig.getExpirationReminder() > 0){
                        var expiryStartDate = nowDate.plusHours(baseConfig.getExpirationReminder());
                        var expiryEndDate = expiryStartDate.plusHours(1);
                        //能量 过期提醒 示例：如配置24小时，则1号1点轮询任务获取将于2号1：00-2:00将过期的能量值明细，对去重后且今日未推送过提醒的会员创建推送任务
                        var orders = taskProgressRepository.query(Criteria.where(DBConsts.MAll_ID).is(baseConfig.getMallid())
                                .and("RewardResult").is(TaskRewardResultEnum.WAIT_RECEIVE.getCode()).and("ExpirationTime").gte(expiryStartDate).lt(expiryEndDate));
                        for (var order : orders) {
                            String redisKey = String.format("HJ_Energy_Expire_Reminder:%d_%s", order.getMallid(), order.getUserId());
                            //加缓存 //记录推送，防止重复推送  //ADD:同一天（自然日一天） 不做重复推送  // 获取当天的 24 点，也就是第二天的 0 点
                            LocalDateTime midnight = nowDate.toLocalDate().atTime(LocalTime.MIDNIGHT).plusDays(1);
                            // 计算当前时间到 24 点的时间差
                            Duration duration = Duration.between(nowDate, midnight);
                            if(!redisTemplate.getLock(redisKey, order.getUserId(), duration.toMillis())){
                                continue;
                            }
                            try {
                                var sendRequest = new SendMessageRequest();
                                sendRequest.Module = "custombusiness";
                                sendRequest.Event = "HuiJu_Energy_Expire_Notice";//荟聚 能量 过期提醒

                                Map<String, String> parameters = new HashMap<>();
                                parameters.put("TaskName", Objects.requireNonNullElse(order.getTaskName(), ""));//任务名称
                                parameters.put("ExpirationTime", Objects.requireNonNullElse(DateTimeUtil.getLocalDateTimeToStr(order.getExpirationTime(), null), ""));//过期时间
                                parameters.put("CreateTime", Objects.requireNonNullElse(DateTimeUtil.getLocalDateTimeToStr(order.getCreateTime(), null), ""));//记录创建时间
                                parameters.put("EnergyValue", Objects.requireNonNullElse(order.getEnergyValue().toString(), ""));//能量值
                                parameters.put("TaskForm", Objects.requireNonNullElse(TaskFormEnum.getDesc(order.getTaskForm()), ""));//任务形式
                                parameters.put("RecordNo", Objects.requireNonNullElse(order.getRecordNo(), ""));//任务明细编号
                                sendRequest.Parameters = parameters;
                                sendRequest.MallId = order.getMallid();
                                var userAuth = new UserAuth();
                                userAuth.UserId = order.getUserId();
                                userAuth.Mobile = order.getMobile();
                                userAuth.UserType = 1;
                                sendRequest.UserAuth = userAuth;
                                messageCenterClient.sendMessage(sendRequest);

                            }finally {

                            }

                        }
                    }

                }
            }
        });

        return BizResultUtil.success();
    }

    //endregion

}

