package com.jd.mallcoo.custom.core.service.custom;


import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQGradeChangeModel;
import com.jd.mallcoo.custom.contract.dto.shangjia.*;
import com.jd.mallcoo.custom.contract.dto.xadyc.CardLevelMappingResponse;
import com.jd.mallcoo.custom.core.client.bi.BIOpenService;
import com.jd.mallcoo.custom.core.client.bi.dto.UserTagsRequest;
import com.jd.mallcoo.custom.core.client.bi.dto.UserTagsResponse;
import com.jd.mallcoo.custom.core.client.common.CommonClient;
import com.jd.mallcoo.custom.core.client.common.dto.GetHolidayRequest;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.IRepository;
import com.jd.mallcoo.custom.core.repository.mongo.shangjia.*;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.shangjia.ParkPointDeductionRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.shangjia.PlateNoBindingRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.shangjia.SJPhotoPointConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.shangjia.UserBindingRecord;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@Service
public class ShangJiaService extends ServiceBase {
    @Autowired
    private ParkPointDeductionRuleRepository parkPointDeductionRuleRepository;
    @Autowired
    private ParkPlateNoBindingRecordRepository parkPlateNoBindingRecordRepository;
    @Autowired
    private ParkPlateNoBindingConfigRepository parkPlateNoBindingConfigRepository;
    @Autowired
    private ParkPointDeductionRecordRepository parkPointDeductionRecordRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;
    @Autowired
    private ParkUserBindingRecordRepository parkUserBindingRecordRepository;

    @Autowired
    private IRepository<SJPhotoPointConfig> sjPhotoPointConfigIRepository;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private ClientCoupon clientCoupon;
    @Autowired
    private CommonClient commonClient;
    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private BIOpenService clientBI;

    //region customV3.service
    /**
     * 尚嘉车场可用优惠查询
     * @param request
     * @return
     */
    public ParkDiscountResponse getParkDiscount(ParkDiscountRequest request) {
        if(request.getAmount() == null || request.getAmount().doubleValue() <= 0){
            throw new BizException(0, "待支付金额异常");
        }
        if(StringUtils.isEmpty(request.getPlateNo())){
            throw new BizException(0, "参数异常");
        }
        //根据 车牌号 查询会员信息
        var criteria = Criteria.where("PlateNo").is(request.getPlateNo()).and("MallID").is(request.getMallID()).and("BindingStatus").is(1);
        var plateNoBindingRecord = parkPlateNoBindingRecordRepository.queryOne(criteria);
        if(plateNoBindingRecord == null){
            throw new BizException(0, "当前车牌号未被绑定");
        }
        //查询用户信息
        var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), "", plateNoBindingRecord.getUserId()));
        if (userData.getCode() != 1) {
            throw new BizException(userData.getCode(), userData.getMessage());
        }
        var cardData = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), plateNoBindingRecord.getUserId(), "", ""));
        if (cardData.getCode() != 1) {
            throw new BizException(cardData.getCode(), cardData.getMessage());
        }
        var result = new ParkDiscountResponse();
        result.setType(plateNoBindingRecord.getType());
        result.setAvatar(userData.getData().Avatar);
        result.setCardName(cardData.getData().getCardTitle());
        result.setCardNo(cardData.getData().getCardNo());
        result.setNickName(userData.getData().NickName);
        result.setCardTypeID(cardData.getData().getCardTypeID());
        result.setScore(cardData.getData().getBonus());

        if(plateNoBindingRecord.getType().equals(1)){
            //region 券
            //            //type:2;至尊卡车牌，不获取券信息，及，积分抵扣信息
//            //type:1;普通车牌查询会员可用停车券
//            List<Integer> couponType = new ArrayList<>();
//            couponType.add(5);//停车券
//            var couponListData = clientCoupon.getMyCouponList(new GetMyCouponListParam() {{
//                MallID = request.getMallID();
//                UserID = plateNoBindingRecord.getUserId();
//                SearchType = 1;//可用券
//                CouponTypeList = couponType;
//            }});
//            List<ParkDiscountCouponInfoModel> couponInfoModels = new ArrayList<>();
//            if (couponListData.getCode() == 1) {
//                DateTimeFormatter df = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");
//                for (var coupon : couponListData.getData()) {
//                    couponInfoModels.add(new ParkDiscountCouponInfoModel() {{
//                        setCouponName(coupon.Name);
//                        setCouponID(coupon.CouponID);
//                        setCouponRuleNo(coupon.RuleNo);
//                        setCouponSubtitle(coupon.Subtitle);
//                        setCouponType(coupon.Type);
//                        setvCode(coupon.VCode);
//                        setEnableTime(LocalDateTime.parse(coupon.EnableTime.replace("T", " ").replace("+08:00", ""), df));
//                        setOverdueTime(LocalDateTime.parse(coupon.OverdueTime.replace("T", " ").replace("+08:00", ""), df));
//                        setCouponDesc(StringUtils.isNotEmpty(coupon.ValidityPeriodDescNew)?coupon.ValidityPeriodDescNew:coupon.ValidityPeriodDesc);
//                        setReduceMoney(coupon.ReduceMoney);
//                        setDeductible(coupon.Deductible);
//                        setDiscountAmount(coupon.DiscountAmount);
//                        setInsteadMoney(coupon.InsteadMoney);
//                        setInsteadTime(coupon.InsteadTime);
//                    }});
//                }
//                result.setCouponInfoList(couponInfoModels);
//            }

            //endregion

            //查询会员当前可用积分抵扣
            Criteria userCriteria = Criteria.where("CardLevel").is(cardData.getData().getCardLevel()).and("MallID").is(request.getMallID()).and("RuleStatus").is(1);
            var now= LocalDateTime.now();
            Criteria endTime = Criteria.where("EffectiveEndTime").gte(now); //截止时间 大于等于 当前时间
            Criteria startTime = Criteria.where("EffectiveStartTime").lte(now); //开始时间 小于等于 当前时间
            userCriteria.andOperator(endTime, startTime);
            var pointConfig = parkPointDeductionRuleRepository.queryOne(userCriteria);
            if(pointConfig != null){
                //有符合当前用户的规则配置（卡级、时间、状态）
                ParkDiscountPointInfoModel infoModel = new ParkDiscountPointInfoModel();
//                long ratio = pointConfig.getNonWeekdayIntegral()/pointConfig.getNonWeekdayAmount();
                long configIntegral = 0;// pointConfig.getNonWeekdayIntegral();
                long configAmount = 0;// pointConfig.getNonWeekdayAmount();

                var dayString = DateTimeUtil.getLocalDateTimeToStr(now, DateTimeUtil.YEAR_MONTH_DAY_FORMAT);
                //region 加缓存
                var redisKey = String.format("%d_%s", request.getMallID(), dayString);
                if(redisTemplate.exists(redisKey)){
                    var isWeekday = redisTemplate.get(redisKey);
                    if(isWeekday.equals("1")){
//                        ratio = pointConfig.getWeekdayIntegral()/pointConfig.getWeekdayAmount();
                        configIntegral = pointConfig.getWeekdayIntegral();
                        configAmount = pointConfig.getWeekdayAmount();
                    }else if(isWeekday.equals("0")){
                        configIntegral = pointConfig.getNonWeekdayIntegral();
                        configAmount = pointConfig.getNonWeekdayAmount();
                    }
                }else{
//                    try{
                        var weekdayInfo = commonClient.GetHoliday(new GetHolidayRequest(LocalDateTime.now()));
                        if(weekdayInfo.getCode() == 1 && weekdayInfo.getData() != null){
                            if(weekdayInfo.getData().IsWeekday){
//                                ratio = pointConfig.getWeekdayIntegral()/pointConfig.getWeekdayAmount();
                                configIntegral = pointConfig.getWeekdayIntegral();
                                configAmount = pointConfig.getWeekdayAmount();

                                //记录
                                redisTemplate.set(redisKey, "1",12 * 60 * 60L);//24小时
                            }else{
//                                ratio = pointConfig.getNonWeekdayIntegral()/pointConfig.getNonWeekdayAmount();
                                configIntegral = pointConfig.getNonWeekdayIntegral();
                                configAmount = pointConfig.getNonWeekdayAmount();

                                //记录
                                redisTemplate.set(redisKey, "0",12 * 60 * 60L);//24小时
                            }
                        }else{
                            throw new BizException(weekdayInfo.getCode(), weekdayInfo.getMessage());
                        }
//                    }catch (Exception exception){
//
//                    }

                }
                //endregion

                if(configIntegral == 0 || configAmount == 0){
                    throw new BizException(0, "抵扣金额及使用积分兑换比例异常");
                }

                //查询当前车牌 当日抵扣次数
                if(pointConfig.getMaxTimesPerDay() != null && pointConfig.getMaxTimesPerDay() > 0){
                    var plateNoRecordCount = parkPointDeductionRecordRepository.getPlateNoRecordCountByDay(request.getMallID(), request.getPlateNo());
                    if(pointConfig.getMaxTimesPerDay() <= plateNoRecordCount){
                        //抵扣次数已用光
                        return result;
                    }
                }

                //查询当前用户当天已使用抵扣额度
                var records = parkPointDeductionRecordRepository.getRecordByDay(request.getMallID(), cardData.getData().getUID());
                if(!records.isEmpty()){
                    //计算今天已使用额度
                    double dayAmount = records.stream().mapToDouble(ParkPointDeductionRecord::getAmount).sum();
                    double bAmount = pointConfig.getMaxAmount() - dayAmount;//剩余可使用金额
                    if(bAmount > 0){
                        double dAmount = request.getAmount().doubleValue();
                        if(request.getAmount() >= bAmount){
                           //计算兑换比例，一元=多少积分
                           dAmount = bAmount;
                       }
                        if(dAmount >= configAmount){
                            // 待抵扣金额，小于最小抵扣单位，不进行抵扣计算
                            int bonusAmount = (int)Math.floor(dAmount / configAmount);
                            infoModel.setUseScore( (double)bonusAmount * configIntegral);
                            infoModel.setDeductionAmount( (double)bonusAmount * configAmount);
                            if(infoModel.getUseScore().doubleValue() > cardData.getData().getBonus()){
                                //可用积分余额不足
                                if(cardData.getData().getBonus() >= configIntegral){

                                    bonusAmount = (int) Math.floor(cardData.getData().getBonus() / configIntegral);
                                    infoModel.setDeductionAmount( (double)bonusAmount * configAmount );//当前积分，可兑换金额
                                    infoModel.setUseScore( (double)bonusAmount * configIntegral );

                                    result.setPointDiscount(infoModel);
                                }
                            }else{
                                result.setPointDiscount(infoModel);
                            }
                        }

                    }else{
                        //没有额度
                    }
                }else{
                    var dAmount = request.getAmount().doubleValue();
                    if(pointConfig.getMaxAmount() < request.getAmount()){
                        dAmount = pointConfig.getMaxAmount().doubleValue();
                    }
                    if(dAmount >= configAmount){
                        // 待抵扣金额，小于最小抵扣单位，不进行抵扣计算
                        int bonusAmount = (int)Math.floor(dAmount / configAmount);

                        infoModel.setUseScore((double)bonusAmount * configIntegral);
                        infoModel.setDeductionAmount((double)bonusAmount * configAmount);

                        if(infoModel.getUseScore().doubleValue() > cardData.getData().getBonus()){
                            //可用积分余额不足
                            if(cardData.getData().getBonus() >= configIntegral){

                                bonusAmount = (int)Math.floor((cardData.getData().getBonus() / configIntegral));
                                infoModel.setDeductionAmount( (double)bonusAmount * configAmount );//当前积分，可兑换金额
                                infoModel.setUseScore( (double)bonusAmount * configIntegral );

                                result.setPointDiscount(infoModel);
                            }
                        }else{
                            result.setPointDiscount(infoModel);
                        }
                    }
                }
            }
        }
        return result;
    }

    /**
     * 尚嘉车场 - 积分抵扣
     * @param request
     * @return
     */
    public ParkPointDeductionResponse parkPointDeduction(ParkPointDeductionRequest request) {
        if(StringUtils.isEmpty(request.getPlateNo())){
            throw new BizException(0, "参数异常");
        }
        //查询会员信息
        var cardData = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, request.getCardNo(), ""));
        if (cardData.getCode() != 1) {
            throw new BizException(cardData.getCode(), cardData.getMessage());
        }
        //查询车牌信息是否已绑定
        Criteria rCriteria = Criteria.where("MallID").is(request.getMallID()).and("UserId").is(cardData.getData().getUID()).and("PlateNo").is(request.getPlateNo()).and("BindingStatus").is(1);
        var bindingRecord = parkPlateNoBindingRecordRepository.queryOne(rCriteria);
        if(bindingRecord == null){
            throw new BizException(0, "车牌信息未绑定");
        }
        //校验积分及金额是否符合规则
        //查询会员当前可用积分抵扣 有符合当前用户的规则配置（卡级、时间、状态）
        Criteria userCriteria = Criteria.where("CardLevel").is(cardData.getData().getCardLevel()).and("MallID").is(request.getMallID()).and("RuleStatus").is(1);
        var now= LocalDateTime.now();
        Criteria endTime = Criteria.where("EffectiveEndTime").gte(now); //截止时间 大于等于 当前时间
        Criteria startTime = Criteria.where("EffectiveStartTime").lte(now); //开始时间 小于等于 当前时间
        userCriteria.andOperator(endTime, startTime);
        var pointConfig = parkPointDeductionRuleRepository.queryOne(userCriteria);
        if(pointConfig == null){
            throw new BizException(0, "未查到相关积分兑换规则");
        }
        if(request.getUsePoint().doubleValue() > cardData.getData().getBonus()){
            throw new BizException(0, "当前用户可用积分不足");
        }

        //查询当前车牌 当日抵扣次数
        if(pointConfig.getMaxTimesPerDay() != null && pointConfig.getMaxTimesPerDay() > 0){
            var plateNoRecordCount = parkPointDeductionRecordRepository.getPlateNoRecordCountByDay(request.getMallID(), request.getPlateNo());
            if(pointConfig.getMaxTimesPerDay() <= plateNoRecordCount){
                //抵扣次数已用光
                throw new BizException(0, "车牌当日积分抵扣次数已用尽");
            }
        }

        //查询当前用户当天已使用抵扣额度
        var records = parkPointDeductionRecordRepository.getRecordByDay(request.getMallID(), cardData.getData().getUID());
        if(!records.isEmpty()){
            //计算今天已使用额度
            double dayAmount = records.stream().mapToDouble(ParkPointDeductionRecord::getAmount).sum();
            double bAmount = pointConfig.getMaxAmount().doubleValue() - dayAmount;//剩余可使用金额
            if(bAmount < 0){
                throw new BizException(0, "当日抵扣额度已用尽");
            }
            if(request.getDeductionAmount() > bAmount){
                throw new BizException(0, "当日抵扣额度不足");
            }
        }else{
            if(pointConfig.getMaxAmount().doubleValue() < request.getDeductionAmount().doubleValue()){
                throw new BizException(0, "当日抵扣额度不足");
            }
        }
        //积分兑换比例（待处理平日 非平日）
//        var ratio = pointConfig.getNonWeekdayIntegral()/pointConfig.getNonWeekdayAmount();
        long configIntegral = 0;// pointConfig.getNonWeekdayIntegral();
        long configAmount = 0;// pointConfig.getNonWeekdayAmount();

        var dayString = DateTimeUtil.getLocalDateTimeToStr(now, DateTimeUtil.YEAR_MONTH_DAY_FORMAT);
        //region 加缓存
        var redisKey = String.format("%d_%s", request.getMallID(), dayString);
        if(redisTemplate.exists(redisKey)){
            var isWeekday = redisTemplate.get(redisKey);
            if(isWeekday.equals("1")){
//                ratio = pointConfig.getWeekdayIntegral()/pointConfig.getWeekdayAmount();
                 configIntegral = pointConfig.getWeekdayIntegral();
                 configAmount = pointConfig.getWeekdayAmount();
            }else if(isWeekday.equals("0")){
                configIntegral = pointConfig.getNonWeekdayIntegral();
                configAmount = pointConfig.getNonWeekdayAmount();
            }
        }else{
//            try{
                var weekdayInfo = commonClient.GetHoliday(new GetHolidayRequest(LocalDateTime.now()));
                if(weekdayInfo.getCode() == 1 && weekdayInfo.getData() != null){
                    if(weekdayInfo.getData().IsWeekday){
//                        ratio = pointConfig.getWeekdayIntegral()/pointConfig.getWeekdayAmount();
                        configIntegral = pointConfig.getWeekdayIntegral();
                        configAmount = pointConfig.getWeekdayAmount();

                        //记录
                        redisTemplate.set(redisKey, "1",12 * 60 * 60L);//24小时
                    }else{
//                        ratio = pointConfig.getNonWeekdayIntegral()/pointConfig.getNonWeekdayAmount();
                        configIntegral = pointConfig.getNonWeekdayIntegral();
                        configAmount = pointConfig.getNonWeekdayAmount();

                        //记录
                        redisTemplate.set(redisKey, "0",12 * 60 * 60L);//24小时
                    }
                }else{
                    throw new BizException(weekdayInfo.getCode(), weekdayInfo.getMessage());
                }
//            }catch (Exception exception){
//            }
        }
        if(configIntegral == 0 || configAmount == 0){
            throw new BizException(0, "抵扣金额及使用积分兑换比例异常");
        }
        int bonusAmount = (int)Math.floor(request.getDeductionAmount() / configAmount);

        if((double)bonusAmount * configIntegral != request.getUsePoint().doubleValue()){
            throw new BizException(0, "抵扣金额及使用积分兑换比例异常");
        }
        //endregion


        //创建记录
        ParkPointDeductionRecord record = ParkPointDeductionRecord.CreateEntity(ParkPointDeductionRecord.class);
        var recordNo = autoIncrementedStringRepository.getNextCode(""+request.getMallID(), request.getMallID(),"ParkPointDeductionRecord", "RecordNo", "0000000");
        record.setRecordNo(recordNo);
        record.setMallid(request.getMallID());
        record.setTradeSerialNo(request.getTradeSerialNo());
        record.setCardNo(cardData.getData().getCardNo());
        record.setCardLevel(cardData.getData().getCardLevel());
        record.setCardTypeID(cardData.getData().getCardTypeID());
        record.setMobile(cardData.getData().getMobile());
        record.setUserID(cardData.getData().getUID());
        record.setAmount(request.getDeductionAmount());
        record.setBonus(request.getUsePoint());
        record.setPlateNo(request.getPlateNo());
        List<OperateLog> logs = new ArrayList<>();
        logs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "用户创建积分抵扣记录"));
        record.setCreateTime(LocalDateTime.now());

        //region 扣减积分
        BonusPostRequest bonusPost = new BonusPostRequest();
        bonusPost.setBonus(-request.getUsePoint());
        bonusPost.setBonusAction(2000);
        bonusPost.setBonusTime(LocalDateTime.now());
        bonusPost.setCreatorID(cardData.getData().getUID());
        bonusPost.setMallID(request.getMallID());
        bonusPost.setReason(String.format("积分抵扣停车费"));
        bonusPost.setUserID(cardData.getData().getUID());
        bonusPost.setCost(0);
        bonusPost.setPwd("");
        bonusPost.setRefID(String.format("%d_%d_%s", request.getMallID(), cardData.getData().getUID(), recordNo));
        try {
            var bonusResult = clientUser.ModifyVipBonus(bonusPost);
            if (bonusResult.getCode() == 1) {
                record.setPointDeductionStatus(1);
                logs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "用户积分支付成功"));
            }
            if (bonusResult.getCode() != 1) {
                throw new BizException(0, bonusResult.getMessage());
            }
        } catch (Exception ex) {
            record.setPointDeductionStatus(-1);
            logs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), String.format("用户积分支付失败:%s", ex.getMessage())));
        }
        //endregion
        record.setLogs(logs);
        var dbRecord = parkPointDeductionRecordRepository.saveEntity(record);
        if(dbRecord.getPointDeductionStatus() != 1){
            throw new BizException(0, "用户积分支付失败");
        }
        ParkPointDeductionResponse result = new ParkPointDeductionResponse();
        result.setTradeSerialNo(request.getTradeSerialNo());
        result.setCardNo(cardData.getData().getCardNo());
        result.setRecordNo(dbRecord.getRecordNo());
        return result;
    }

    //region 查询用户信息

    /**
     * 尚嘉车场 - 积分抵扣
     * @param request
     * @return
     */
    public GetUserInfoByCardNoResponse getUserInfoByCardNo(GetUserInfoByCardNoRequest request) {
        //查询会员信息
        var cardData = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, request.getCardNo(), ""));
        if (cardData.getCode() != 1) {
            throw new BizException(cardData.getCode(), cardData.getMessage());
        }
        //查询车牌信息
        Criteria rCriteria = Criteria.where("MallID").is(request.getMallID()).and("UserId").is(cardData.getData().getUID()).and("BindingStatus").is(1);
        var bindingRecord = parkPlateNoBindingRecordRepository.query(rCriteria);
        if(bindingRecord == null){
            throw new BizException(0, "未查询到该用户车牌信息");
        }
        GetUserInfoByCardNoResponse result = new GetUserInfoByCardNoResponse();
        result.setCardLevel((long) cardData.getData().getCardLevel());
        result.setCardNo(cardData.getData().getCardNo());
        result.setCardTitle(cardData.getData().getCardTitle());
        result.setMobile(cardData.getData().getMobile());
        result.setCardTypeID(cardData.getData().getCardTypeID());
        for (var record : bindingRecord) {
            if(record.getType().equals(1)){
                result.setOrdinaryPlate(record.getPlateNo());
            }
            if(record.getType().equals(2)){
                result.setSupremePlate(record.getPlateNo());
            }
        }
        return result;
    }

    //endregion 查询用户信息

    //region 升降级回调
    public Boolean gradeChange(MQGradeChangeModel request) {
        //降级处理 车牌信息
        if(request.GradeType == 1){
            //查询卡级相关映射
            var cardLevelConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(
                    request.MallID, "ShangJia_CarPlateBCardTypeIDConfig"));
            if (cardLevelConfig.getCode() == 1 && cardLevelConfig.getData() != null && StringUtils.isNotEmpty(cardLevelConfig.getData().getConfigValue())) {
                var cardLevelList = com.jd.mallcoo.framework.utils.JsonUtil.json2List(cardLevelConfig.getData().getConfigValue(), CardLevelMappingResponse.class);
                if(!CollectionUtils.isEmpty(cardLevelList)){
                    var beforeInfo = cardLevelList.stream().filter(x -> x.getCardTypeID().intValue() == request.CardTypeBeforeID).findFirst().orElse(null);
                    if(beforeInfo != null){
                        //至尊会卡级 降级动作捕获
                        //查询 至尊车牌绑定情况
                        var plateNoBindingRecordList = parkPlateNoBindingRecordRepository.query(Criteria.where("UserId").is(request.UserID).and("MallID").is(request.MallID)
                                .and("BindingStatus").is(1).and("Type").is(2));
                        if (!CollectionUtils.isEmpty(plateNoBindingRecordList)) {
                            // 解绑至尊会 车牌
                            for (PlateNoBindingRecord record : plateNoBindingRecordList) {

                                //同步成功，修改记录状态
                                PlateNoBindingRecord dbRecord = record.CreateEntity();
                                dbRecord.setUnbindingType(3); //系统自动解绑
                                dbRecord.setBindingStatus(2);
                                dbRecord.setUnbindingTime(LocalDateTime.now());
                                dbRecord.setUpdateTime(LocalDateTime.now());
                                parkPlateNoBindingRecordRepository.saveEntity(dbRecord);

                                //region 同步信息 至 用户中心
                                Map<String, String> map = new HashMap<>();
                                if(record.getType() == 2){
                                    map.put("Remark10", "");
                                }else {
                                    map.put("CarNO", "");
                                }
                                PostUserRequest postUserRequest = new PostUserRequest();
                                postUserRequest.setUserInfo(JsonUtil.obj2String(map));
                                UserPostCModel userPostCModel = new UserPostCModel();
                                userPostCModel.setMallID(record.getMallid());
                                userPostCModel.setID(record.getUserId());
                                postUserRequest.setUserPostCModel(userPostCModel);
                                var updateCardRes = clientUser.postUser(postUserRequest);
                                if (updateCardRes.getCode() == 1) {

                                }
                                //endregion

                            }
                        }
                    }
                }
            }
        }

        return true;
    }
    //endregion 升降级回调

    //endregion

    //region API 接口
    /**
     * 获取用户绑定车牌
     * @return
     */
    public List<ParkBindPlateNoModel> getUserPlateNo(BaseUserIdRequest request){
        //当前用户，当前商场，正常绑定车牌号
        var plateNoBindingRecordList = parkPlateNoBindingRecordRepository.query(Criteria.where("UserId").is(LoginUtil.getUserId()).and("MallID").is(request.getMallID()).and("BindingStatus").is(1));
        if (plateNoBindingRecordList == null) {
            throw new BizException(0, "当前用户未绑定车牌");
        }
        var plateList = ModelConverterUtil.toVos(plateNoBindingRecordList, ParkBindPlateNoModel.class);
        return plateList;
    }

    /**
     * 绑定车牌
     * @return
     */
    public Boolean bindPlateNo(ParkBindPlateNoRequest request){
        //验证车牌信息是否已被其他用户绑定；
        if(request.getPlateNoModels().isEmpty()){
            throw new BizException(0, "车牌号参数异常");
        }
        if(request.getPlateNoModels().stream().count() > 2){
            throw new BizException(0, "车牌号参数输入异常");
        }else{
           var no1 = request.getPlateNoModels().stream().filter(x -> x.getType().equals(1)).collect(Collectors.toList()).stream().count();
           if(no1 > 1){
               throw new BizException(0, "车牌号类型输入异常");
           }
           var no2 = request.getPlateNoModels().stream().filter(x -> x.getType().equals(2)).collect(Collectors.toList()).stream().count();
           if(no2 > 1){
               throw new BizException(0, "车牌号类型输入异常");
           }
        }
        var plateList = request.getPlateNoModels().stream().map(ParkBindPlateNoModel::getPlateNo).collect(Collectors.toList());
        if(CollectionUtils.isEmpty(plateList)){
            throw new BizException(0, "车牌号参数输入异常");
        }
        long count = plateList.stream().distinct().count();
        if (plateList.size() != count) {
            throw new BizException(0, "车牌号参数输入重复");
        }
        //新车牌不为空，更换车牌操作
        //查询车牌绑定配置，校验绑定次数限制
        //管理员解绑 、 系统自动解绑 不占用次数
        var config = parkPlateNoBindingConfigRepository.queryOne(Criteria.where("MallID").is(request.getMallID()));
        if(config != null){
            if(config.getLimitCount() > 0){
                var parkConfigCount = config.getLimitCount();//绑定限制
                //当月绑定+解绑次数
                var limitCount = parkPlateNoBindingRecordRepository.GetPlateNoRecordByNowDate(LoginUtil.getUserId(), request.getMallID()).stream().count();
                if(limitCount >= parkConfigCount){
                    throw new BizException(0, "当月车牌解绑更换次数已达上限");
                }
            }
            if(config.getDailyLimitCount() > 0){
                for (String plateNo : plateList) {
                    var dailyLimitCount = parkPlateNoBindingRecordRepository.GetDailyPlateNoRecordByNowDate(plateNo, request.getMallID()).stream().count();
                    if(dailyLimitCount >= config.getDailyLimitCount()){
                        throw new BizException(0, "车牌当日解绑更换次数已达上限");
                    }
                }
            }
        }

        var criteria = Criteria.where("PlateNo").in(plateList).and("MallID").is(request.getMallID()).and("BindingStatus").is(1);
        var plateNoBindingRecordList = parkPlateNoBindingRecordRepository.query(criteria);
        if(!plateNoBindingRecordList.isEmpty()){
            var userPlate = plateNoBindingRecordList.stream().filter(x -> x.getUserId() != LoginUtil.getUserId()).collect(Collectors.toList());
            if(!userPlate.isEmpty()){
                throw new BizException(0, "车牌号已被绑定");
            }
        }
        //查询用户信息
        var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), "", LoginUtil.getUserId()));
        if (userData.getCode() != 1) {
            throw new BizException(userData.getCode(), userData.getMessage());
        }
        var mallCardData = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), LoginUtil.getUserId()));
        if (mallCardData.getCode() != 1) {
            throw new BizException(mallCardData.getCode(), mallCardData.getMessage());
        }

        //根据用户查，已绑定车牌；
        var userCriteria = Criteria.where("UserId").is(LoginUtil.getUserId()).and("MallID").is(request.getMallID()).and("BindingStatus").is(1);
        var userRecordList = parkPlateNoBindingRecordRepository.query(userCriteria);

        for (var plateNoModel : request.getPlateNoModels()) {
            //至尊会员车牌已绑定：不允许执行绑定操作；
            if(plateNoModel.getType() == 2) {
                //todo 至尊车牌不允许 用户操作 20230716
                //region 至尊车牌不允许 用户操作 20230716
//                PlateNoBindingRecord userTRecord = null;
//                if(!userRecordList.isEmpty()){
//                    userTRecord = userRecordList.stream().filter(x -> x.getType().equals(2)).findFirst().orElse(null);
//                }
//                if (userTRecord == null && StringUtils.isNotEmpty(plateNoModel.getPlateNo())) {
//                    //记录至尊车牌  //绑定车牌
//                    PlateNoBindingRecord nowRecord = PlateNoBindingRecord.CreateEntity(PlateNoBindingRecord.class);
//                    var recordNo = autoIncrementedStringRepository.getNextCode("PN"+request.getMallID(), request.getMallID(), "ParkPlateNoBindingRecord", "RecordNo", "0000000");
//                    nowRecord.setRecordNo(recordNo);
//                    nowRecord.setMobile(userData.getData().getMobile());
//                    nowRecord.setUserName(StringUtils.isNotEmpty(userData.getData().getUserName())?userData.getData().getUserName():userData.getData().getNickName());
//                    nowRecord.setPlateNo(plateNoModel.getPlateNo());
//                    nowRecord.setMallid(request.getMallID());
//                    nowRecord.setUserId(LoginUtil.getUserId());
//                    nowRecord.setBindingTime(LocalDateTime.now());
//                    nowRecord.setCreateTime(LocalDateTime.now());
//                    nowRecord.setBindingStatus(1);
//                    nowRecord.setType(2);
//                    nowRecord.setCardNo(mallCardData.getData().getCardNo());
//                    nowRecord.setCardTitle(mallCardData.getData().getCardTitle());
//                    nowRecord.setCardLevel(mallCardData.getData().getCardLevel());
//                    nowRecord.setCardTypeID(mallCardData.getData().getCardTypeID());
//                    var dbRecord = parkPlateNoBindingRecordRepository.saveEntity(nowRecord);
//                    //region 同步信息 至 用户中心
//                    Map<String, String> map = new HashMap<>();
//                    map.put("Remark10", plateNoModel.getPlateNo());
//                    PostUserRequest postUserRequest = new PostUserRequest();
//                    postUserRequest.setUserInfo(JsonUtil.obj2String(map));
//                    UserPostCModel userPostCModel = new UserPostCModel();
//                    userPostCModel.setMallID(request.getMallID());
//                    userPostCModel.setID(LoginUtil.getUserId());
//                    postUserRequest.setUserPostCModel(userPostCModel);
//                    var updateCardRes = clientUser.postUser(postUserRequest);
//                    if (updateCardRes.getCode() == 1) {
//                        //同步成功，修改记录状态
//                        PlateNoBindingRecord record = dbRecord.CreateEntity();
//                        record.setHasSync(true);
//                        parkPlateNoBindingRecordRepository.saveEntity(record);
//                    }
//                    //endregion
//                }
                //endregion
            }
            else if(plateNoModel.getType() == 1){
                //普通会员车牌已绑定：对比车牌信息；
                PlateNoBindingRecord userORecord = null;
                PlateNoBindingRecord userTRecord = null;
                if (!userRecordList.isEmpty()) {
                    userORecord = userRecordList.stream().filter(x -> x.getType().equals(1)).findFirst().orElse(null);
                    userTRecord = userRecordList.stream().filter(x -> x.getType().equals(2)).findFirst().orElse(null);
                    if(userTRecord != null){
                        //已有绑定至尊车牌
                        if(userTRecord.getPlateNo().equals(plateNoModel.getPlateNo())){
                            //车牌号相同，不处理
                            return true;
                        }
                    }
                }
                //region 验证高级配置
                if(config != null){
                    var userBindingCriteria = Criteria.where("MallID").is(request.getMallID())
                            .and("UserId").is(mallCardData.getData().getUID())
                            .and("PlateNo").ne(plateNoModel.getPlateNo())//重复车牌，不参与限制
                            .and("BindingStatus").is(1);
                    long userBindingCount = parkUserBindingRecordRepository.count(userBindingCriteria);

                    if(config.getLifetimeLimitCount() > 0 && userBindingCount >= config.getLifetimeLimitCount()){
                        throw new BizException(0, "用户绑定车牌数量已达生命周期上限");
//                        return true;
                    }
                    //region 高级配置限制
                    if(config.isAdvancedCondition()){
                        boolean conditionMet = false;

                        if (config.getConditionType() == 1) {
                            // 需要满足所有条件
                            boolean memberMet = false;
                            if (config.isMemberCardLevel()) {
                                memberMet = config.getSelectedCardLevels().contains(mallCardData.getData().getCardLevel());
                            }else{
                                memberMet = true;
                            }
                            boolean tagMet = false;
                            if (config.isUserTagCondition()) {
                                // 获取用户标签
                                List<String> userTags = getUserTags(request.getMallID(), mallCardData.getData().getUID());

                                switch (config.getTagLogic()) {
                                    case 1: // 有以上任意标签时
                                        tagMet = userTags.stream().anyMatch(config.getSelectedTagNames()::contains);
                                        break;
                                    case 2: // 需拥有以上全部时
                                        tagMet = userTags.containsAll(config.getSelectedTagNames());
                                        break;
                                    case 3: // 需拥有指定数量时
                                        long matchedTagCount = userTags.stream().filter(config.getSelectedTagNames()::contains).count();
                                        tagMet = matchedTagCount >= config.getTagCount();
                                        break;
                                }
                            }else{
                                tagMet = true;
                            }
                            if(memberMet && tagMet){
                                conditionMet = true;
                            }
                        } else {
                            // 需要满足任一条件
                            if (config.isMemberCardLevel() && config.getSelectedCardLevels().contains(mallCardData.getData().getCardLevel())) {
                                conditionMet = true;
                            }

                            if (!conditionMet && config.isUserTagCondition()) {
                                List<String> userTags = getUserTags(request.getMallID(), mallCardData.getData().getUID());

                                switch (config.getTagLogic()) {
                                    case 1: // 有以上任意标签时
                                        conditionMet = userTags.stream().anyMatch(config.getSelectedTagNames()::contains);
                                        break;
                                    case 2: // 需拥有以上全部时
                                        conditionMet = userTags.containsAll(config.getSelectedTagNames());
                                        break;
                                    case 3: // 需拥有指定数量时
                                        long matchedTagCount = userTags.stream().filter(config.getSelectedTagNames()::contains).count();
                                        conditionMet = matchedTagCount >= config.getTagCount();
                                        break;
                                }
                            }
                        }

                        if (conditionMet) {
                            if (config.getChildLifetimeLimitCount() > 0 && userBindingCount >= config.getChildLifetimeLimitCount()) {
                                throw new BizException(0, "用户绑定车牌数量已达生命周期上限");
//                                return true;
                            }
                        }
                        // 如果conditionMet为false，高级配置不限制本次绑定操作
                    }
                    //endregion 高级配置限制


                }
                //endregion

                if(userORecord != null){
                    //已有绑定会员车牌
                    if(userORecord.getPlateNo().equals(plateNoModel.getPlateNo())){
                        //车牌号相同，不处理
                        return true;
                    }

                    //为空，单纯解绑可以解绑，不校验车牌绑定限制；
                    //不为空，校验通过：原纪录解绑，新纪录绑定；
                    PlateNoBindingRecord dbRecord = userORecord.CreateEntity();
                    dbRecord.setUnbindingType(1);
                    dbRecord.setBindingStatus(2);
                    dbRecord.setUnbindingTime(LocalDateTime.now());
                    dbRecord.setUpdateTime(LocalDateTime.now());
                    parkPlateNoBindingRecordRepository.saveEntity(dbRecord);

                    //region 同步信息 至 用户中心
                    Map<String, String> map = new HashMap<>();
                    if(userORecord.getType() == 2){
                        map.put("Remark10", "");
                    }else {
                        map.put("CarNO", "");
                    }
                    PostUserRequest postUserRequest = new PostUserRequest();
                    postUserRequest.setUserInfo(JsonUtil.obj2String(map));
                    UserPostCModel userPostCModel = new UserPostCModel();
                    userPostCModel.setMallID(userORecord.getMallid());
                    userPostCModel.setID(userORecord.getUserId());
                    postUserRequest.setUserPostCModel(userPostCModel);
                    var updateCardRes = clientUser.postUser(postUserRequest);
                    if (updateCardRes.getCode() == 1) {

                    }
                    //endregion

                }
                //绑定车牌 车牌号不为空
                if(StringUtils.isNotEmpty(plateNoModel.getPlateNo())){
                    PlateNoBindingRecord nowRecord = PlateNoBindingRecord.CreateEntity(PlateNoBindingRecord.class);
                    var recordNo = autoIncrementedStringRepository.getNextCode(""+request.getMallID(), request.getMallID(), "ParkPlateNoBindingRecord", "RecordNo", "0000000");
                    nowRecord.setRecordNo(recordNo);
                    nowRecord.setMobile(userData.getData().getMobile());
                    nowRecord.setUserName(StringUtils.isNotEmpty(userData.getData().getUserName())?userData.getData().getUserName():userData.getData().getNickName());
//                    record.setCardNo(userData.getData().get);
                    nowRecord.setPlateNo(plateNoModel.getPlateNo());
                    nowRecord.setMallid(request.getMallID());
                    nowRecord.setUserId(LoginUtil.getUserId());
                    nowRecord.setBindingTime(LocalDateTime.now());
                    nowRecord.setCreateTime(LocalDateTime.now());
                    nowRecord.setBindingStatus(1);
                    nowRecord.setType(1);
                    nowRecord.setCardNo(mallCardData.getData().getCardNo());
                    nowRecord.setCardTitle(mallCardData.getData().getCardTitle());
                    nowRecord.setCardLevel(mallCardData.getData().getCardLevel());
                    nowRecord.setCardTypeID(mallCardData.getData().getCardTypeID());
                    var dbRecord = parkPlateNoBindingRecordRepository.saveEntity(nowRecord);

                    //todo 验证车牌是否已启用
                    var userPlateCriteria = Criteria.where("MallID").is(request.getMallID())
                            .and("UserId").is(mallCardData.getData().getUID())
                            .and("PlateNo").is(plateNoModel.getPlateNo())
                            .and("BindingStatus").is(1);
                    long userPlateCount = parkUserBindingRecordRepository.count(userPlateCriteria);
                    if(userPlateCount == 0){
                        UserBindingRecord userBindingRecord = UserBindingRecord.CreateEntity(UserBindingRecord.class);
                        var userRecordNo = autoIncrementedStringRepository.getNextCode("UPN"+nowRecord.getMallid(), nowRecord.getMallid(), UserBindingRecord.class.getName(), "RecordNo", "0000000");
                        userBindingRecord.setRecordNo(userRecordNo);
                        userBindingRecord.setMobile(userData.getData().getMobile());
                        userBindingRecord.setUserName(StringUtils.isNotEmpty(userData.getData().getUserName())?userData.getData().getUserName():userData.getData().getNickName());
//                    record.setCardNo(userData.getData().get);
                        userBindingRecord.setPlateNo(plateNoModel.getPlateNo());
                        userBindingRecord.setMallid(request.getMallID());
                        userBindingRecord.setUserId(LoginUtil.getUserId());
                        userBindingRecord.setBindingTime(LocalDateTime.now());
                        userBindingRecord.setCreateTime(LocalDateTime.now());
                        userBindingRecord.setBindingStatus(1);
                        userBindingRecord.setType(1);
                        userBindingRecord.setBindingType(1);
                        userBindingRecord.setCardNo(mallCardData.getData().getCardNo());
                        userBindingRecord.setCardTitle(mallCardData.getData().getCardTitle());
                        userBindingRecord.setCardLevel(mallCardData.getData().getCardLevel());
                        userBindingRecord.setCardTypeID(mallCardData.getData().getCardTypeID());
                        var dbUserRecord = parkUserBindingRecordRepository.saveEntity(userBindingRecord);
                    }

                    //region 同步信息 至 用户中心
                    Map<String, String> map = new HashMap<>();
                    map.put("CarNO", plateNoModel.getPlateNo());
                    PostUserRequest postUserRequest = new PostUserRequest();
                    postUserRequest.setUserInfo(JsonUtil.obj2String(map));
                    UserPostCModel userPostCModel = new UserPostCModel();
                    userPostCModel.setMallID(request.getMallID());
                    userPostCModel.setID(LoginUtil.getUserId());
                    postUserRequest.setUserPostCModel(userPostCModel);
                    var updateCardRes = clientUser.postUser(postUserRequest);
                    if (updateCardRes.getCode() == 1) {
                        //同步成功，修改记录状态
                        PlateNoBindingRecord record = dbRecord.CreateEntity();
                        record.setHasSync(true);
                        parkPlateNoBindingRecordRepository.saveEntity(record);
                    }
                    //endregion
                }
            }
        }
        return true;
    }


    private List<String> getUserTags(Long mallId, Long userId) {
        UserTagsRequest userTagsRequest = new UserTagsRequest();
        userTagsRequest.setUid(userId);
        userTagsRequest.setMallID(mallId);
        UserTagsResponse res = clientBI.GetUserTags(userTagsRequest);
        List<String> userTagList = new ArrayList<>();

        if (res.getStatus() == 1 && !CollectionUtils.isEmpty(res.getTags())) {
            for (UserTagsResponse.TagItem tag : res.getTags()) {
                String tagGroup = tag.getTag_group();
                String tagName = tag.getTag_name();
                String combinedTag = tagGroup + ":" + tagName;
                userTagList.add(combinedTag);
            }
        }
        return userTagList;
    }

    //region 尚佳拍照积分配置
    public PhotoPointConfigResponse getShopConfig(IdRequest request) {
        var where = createMallIdCriteria(request).and("ShopId").is(request.getId());
        var entity = sjPhotoPointConfigIRepository.queryOne(where);
        if (entity == null) {
            entity = sjPhotoPointConfigIRepository.queryOne(createMallIdCriteria(request).and("ShopId").is(0));
            if (entity == null) {
                entity = new SJPhotoPointConfig() {{
                    setShopId(0L);
                    setShopName("");
                    setOther(true);
                    setSmallTicket(true);
                    setVoucher(true);
                }};
            }
        }
        PhotoPointConfigResponse result = new PhotoPointConfigResponse();
        BeanUtils.copyProperties(entity, result);
        return result;
    }
    //endregion




    //endregion

}
