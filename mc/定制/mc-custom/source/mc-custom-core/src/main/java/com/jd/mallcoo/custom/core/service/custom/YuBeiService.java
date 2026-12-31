package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSONArray;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ReduceFeeStatusEnum;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.common.utils.MyStrUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.yubei.*;
import com.jd.mallcoo.custom.contract.request.yubei.PunchInRecordRequest;
import com.jd.mallcoo.custom.contract.request.yubei.punchInRequest;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.PutInCouponEntity;
import com.jd.mallcoo.custom.core.client.coupon.dto.PutInCouponsParam;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponRequest;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponUserInfo;
import com.jd.mallcoo.custom.core.client.msg2.MessageCenterClient;
import com.jd.mallcoo.custom.core.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.custom.core.client.msg2.dto.UserAuth;
import com.jd.mallcoo.custom.core.client.thirdapi.SmsClinet;
import com.jd.mallcoo.custom.core.client.thirdapi.request.SendSmsRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.BonusPostRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetMemberCardConfigRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetUserRequest;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.core.repository.mongo.yubei.*;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.ReceiveOrderCouponInfoModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYDrawLots;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYDrawLotsRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.yubei.PunchInActivity;
import com.jd.mallcoo.custom.pojo.mongo.custom.yubei.PunchInConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.yubei.PunchInRecord;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.scheduling.annotation.Async;
import org.springframework.stereotype.Service;
import retrofit2.http.HEAD;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.*;
import java.util.function.Predicate;
import java.util.stream.Collectors;


/**
 * @author liuxiaoqing45
 * @date 2022-05-31
 */
@Service
public class YuBeiService extends ServiceBase {

    @Autowired
    private PunchInActivityRepository  punchInActivityRepository;

    @Autowired
    private PunchInRecordRepository punchInRecordRepository;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;

    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    @Autowired
    private RedisUtils redisTemplate;

    @Autowired
    private ClientCoupon clientCoupon;

    @Autowired
    private AsyncService asyncService;

    @Autowired
    private MessageCenterClient messageCenterClient;

    @Autowired
    private PunchInConfigRepository punchInConfigRepository;

    @Autowired
    private SmsClinet smsClinet;

    /**
     * 抽签 发券渠道
     */
    private final int drawLotsChannelID = 64;
    private final int drawLotsPutInChannelID = 51;


    //region 打卡

    /**
     * 获取打卡活动详情
     * @param request
     * @return
     */
    public BizResult<PunchInActivityDto> getPunchInActivity(IdRequest request){
        var activity=punchInActivityRepository.getActivityById(request.getId(),request.getMallID());
        if(activity==null){
            return  new BizResult<>(0,"活动不存在");
        }
        var result=ModelConverterUtil.toVo(activity,PunchInActivityDto.class);
        if(punchInRecordRepository.exists(activity.getId(),LoginUtil.getUserId(),request.getMallID())){
            result.setPunchIn(true);
        }
        return new BizResult<>(result);
    }

    /**
     * 分页获取打卡详情
     * @param request
     * @return
     */
    public BizResult<Pager<BasePunchInActivityDto>> getPunchInActivityList(BasePageRequest request){
        var where = Criteria.where("MallID").is(request.getMallID()).and("Status").ne(-2)
                .and("ShowStartTime").lte(LocalDateTime.now()).and("ShowEndTime").gt(LocalDateTime.now());
        ISortFunction sort=x->x.with(Sort.by(Sort.Direction.DESC, "Rank")).with(Sort.by(Sort.Direction.DESC, "Status")).with(Sort.by(Sort.Direction.ASC, "ShowStartTime"));
        return new BizResult<>(punchInActivityRepository.getPage(request.getPageIndex(),request.getPageSize(),
                where,
                BasePunchInActivityDto.class, sort,null));
    }

    /**
     *参加打卡
     * @param request
     * @return
     */
    public  BizResult  punchIn(punchInRequest request){
        var activity=punchInActivityRepository.getActivityById(request.getActivityId(),request.getMallID());
        if(activity==null){
            return  new BizResult<>(0,"活动不存在");
        }
        var record=new PunchInRecord();
        //region 查询用户信息
        var userRes = clientUser.getUser(new GetUserRequest(request.getMallID(), "", LoginUtil.getUserId()));
        if (userRes.getCode() != 1) {
            return new BizResult(userRes.getCode(), userRes.getMessage());
        }
        //region
        if(punchInRecordRepository.exists(request.getActivityId(),LoginUtil.getUserId(),request.getMallID())){
            return new BizResult(0, "您今日已参加过该活动，请勿重复添加");
        }
        //endregion
        record.setMallid(request.getMallID());
        record.setUserId(LoginUtil.getUserId());
        record.setMobile(userRes.getData().getMobile());
        record.setNickName(userRes.getData().getNickName());
        record.setUserName(userRes.getData().getUserName());
        record.setUserAvatar(userRes.getData().getAvatar());
        //endregion
        //region 查询会员
        var cardRes=clientUser.getMallCard(new GetMallCardRequest(request.getMallID(),LoginUtil.getUserId(),"",""));
        if (userRes.getCode() == 1) {
            record.setCardNo(cardRes.getData().getCardNo());
        }
        //endregion
        record.setActivityId(request.getActivityId());
        record.setActivityName(activity.getName());
        record.setDeclaration(request.getDeclaration());
        record.setPicture(request.getPicture());
        record.setStatus(0);
        record = punchInRecordRepository.addRecord(record);
        if (record.getId() <= 0) {
            return new BizResult(0, "报名失败");
        }
        return new BizResult(1,punchInConfigRepository.GetPunchInSuccessTip(request.getMallID()));
    }

    /**
     * 分页查询打卡记录
     * @return
     */
    public BizResult<Pager<PunchInRecordDto>> getPunchInRecordList(PunchInRecordRequest request){
        var where = Criteria.where("MallID").is(request.getMallID());
        if(request.isMyPunchIn()){
            where=where.and("UserId").is(LoginUtil.getUserId());
        }
        if(request.getActivityId()!=null){
            where=where.and("ActivityId").is(request.getActivityId()).and("Status").is(1);
        }
        ISortFunction sort=null;
        sort=x->x.with(Sort.by(Sort.Direction.DESC, "CreateTime"));
        return new BizResult<>(punchInRecordRepository.getPage(request.getPageIndex(),request.getPageSize(),
                where,
                PunchInRecordDto.class, sort,null));
    }

    /**
     * 获取
     * @return
     */
    public BizResult changeStatusJob(){
       var toBeStartedCount= punchInActivityRepository.updateActivityByJob(0);
       var progressCount=punchInActivityRepository.updateActivityByJob(1);
        var endCount=punchInActivityRepository.updateActivityByJob(-1);
       return  new BizResult("未开始：".concat(String.valueOf(toBeStartedCount)).concat("；进行中：").concat(String.valueOf(progressCount)).concat(";已结束：").concat(String.valueOf(endCount)));
    }

    /**
     * 自动审核
     * @return
     */
    public BizResult  autoAuditJob() {
        var activities = punchInActivityRepository.autoAuditActivity();
        if (activities == null || activities.size() <= 0) {
            return new BizResult(1, "无审核活动");
        }
        for (var activity:
                activities) {
            asyncService.asyncDo(() -> {
                autoAuditActivity(activity.getId());
            });
        }
        return new BizResult(1, "");
    }

    @Async
    public void autoAuditActivity(long id){
        var records=punchInRecordRepository.autoAuditRecord(id);
        if(records!=null&&records.size()>0){
            for (var record: records) {
                autoAuditRecord(record.getId(),record.getMallid());
            }
        }
    }

    public void autoAuditRecord(long id,long mallId)
    {
        var record=punchInRecordRepository.getRecordById(id,mallId);
        if(record.getStatus()!=0){
            return;
        }
        var activity=punchInActivityRepository.getActivityById(record.getActivityId(),record.getMallid());
        if(activity.isRewardCoupon()&&activity.getEstimatePunchInCount()<=activity.getPunchInCount()){
            punchInRecordRepository.addLogs(record.getId(),new OperateLog(0,"自动审核",LocalDateTime.now(),"审核失败：券库存不够"));
            return;
        }
        activity= punchInActivityRepository.changeCount(activity.getId(),activity.isRewardCoupon()?-1:null,activity.isRewardCoupon()?1:null,1,null);
        if(activity==null){
            return;
        }
        record=punchInRecordRepository.autoChangeStatus(record.getId());
        if(record==null){
            punchInActivityRepository.changeCount(activity.getId(),activity.isRewardCoupon()?1:null,activity.isRewardCoupon()?-1:null,-1,null);
            return;
        }
        //region  发送积分
        if(activity.isRewardBonus()){
            //region 扣减积分
            BonusPostRequest bonusPost = new BonusPostRequest();
            bonusPost.setBonus(activity.getRewardBonus());
            bonusPost.setBonusAction(2000);
            bonusPost.setBonusTime(LocalDateTime.now());
            bonusPost.setMallID(record.getMallid());
            bonusPost.setReason("定制到店打卡-".concat(activity.getName()));
            bonusPost.setUserID(record.getUserId());
            bonusPost.setRefID("DZ_punchIn_"+record.getMallid() + "_" + record.getUserId() + "_" + record.getId() );
            try {
                var bonusResult = clientUser.ModifyVipBonus(bonusPost);
                if (bonusResult.getCode() != 1) {
                    record=punchInRecordRepository.autoChangeRewardBonusStatus(record.getId(),-1,new OperateLog(0,"自动审核",LocalDateTime.now(),"送积分失败：".concat(bonusResult.getMessage())));
                }else{
                    record=punchInRecordRepository.autoChangeRewardBonusStatus(record.getId(),1,new OperateLog(0,"自动审核",LocalDateTime.now(),"送积分成功"));
                }
            } catch (Exception ex) {
                record=punchInRecordRepository.autoChangeRewardBonusStatus(record.getId(),-2,new OperateLog(0,"自动审核",LocalDateTime.now(),"送积分失败：".concat(ex.getMessage())));
            }
            //endregion
        }else{
            record=punchInRecordRepository.autoChangeRewardBonusStatus(record.getId(),0,new OperateLog(0,"自动审核",LocalDateTime.now(),"该活动没有配置奖励积分"));
        }
        //endregion

        //region 发券
        if(activity.isRewardCoupon()&&activity.getCouponRuleList()!=null&&activity.getCouponRuleList().size()>0) {
            var userCouponList = new ArrayList<SendCouponUserInfo>();
            var coupons = new ArrayList<PunchInRecord.CouponInfo>();
            for (var coupon : activity.getCouponRuleList()) {
                SendCouponUserInfo userCoupon = new SendCouponUserInfo();
                userCoupon.CardNo = record.getCardNo();
                userCoupon.Mobile = record.getMobile();
                userCoupon.PICMID = coupon.getPutID();
                userCoupon.UserID = record.getUserId();
                userCoupon.UserName = record.getUserName();
                userCoupon.TraceID = record.getId() + "_" +
                        coupon.getRuleID();
                userCoupon.BussinessID = record.getId() + "_" + coupon.getRuleID();
                userCouponList.add(userCoupon);
                PunchInRecord.CouponInfo couponInfo = new PunchInRecord.CouponInfo();
                couponInfo.setPutID(coupon.getPutID());
                couponInfo.setRuleID(coupon.getRuleID());
                coupons.add(couponInfo);
            }
            SendCouponRequest sendCouponRequest = new SendCouponRequest();
            sendCouponRequest.MallID = record.getMallid();
            sendCouponRequest.ReceiveState = 1;
            sendCouponRequest.ChangeChannel = 62;
            sendCouponRequest.IsAllSuccess = true;
            sendCouponRequest.ChangePlatform = 11;
            sendCouponRequest.UserList = userCouponList;
            try {
                var sendCoupon = clientCoupon.SendCoupon(sendCouponRequest);
                var sendCouponThirdMsg = JSONArray.toJSON(sendCoupon).toString();
                if (sendCoupon.getCode() != 1) {
                    //发券失败
                    record=punchInRecordRepository.autoChangeRewardCouponStatus(
                            record.getId(),
                            -1,
                            new OperateLog(0, "自动审核", LocalDateTime.now(), "发券失败：".concat(sendCoupon.getMessage()).concat(";返回值:").concat(sendCouponThirdMsg)), coupons
                    );
                } else if (sendCoupon.getData() == null || sendCoupon.getData().size() <= 0) {
                    record=punchInRecordRepository.autoChangeRewardCouponStatus(
                            record.getId(),
                            -1,
                            new OperateLog(0, "自动审核", LocalDateTime.now(), "发券失败：".concat(sendCoupon.getMessage()).concat(";返回值:").concat(sendCouponThirdMsg)), coupons
                    );
                } else {
                    for (var sendCouponItem : sendCoupon.getData()) {
                        var couponItem= coupons.stream().filter(x->x.getRuleID()==sendCouponItem.CVRID).findFirst().orElse(null);
                        if(couponItem!=null){
                            couponItem.setvCode(sendCouponItem.VCode);
                        }
                    }
                    record=punchInRecordRepository.autoChangeRewardCouponStatus(
                            record.getId(),
                            1,
                            new OperateLog(0, "自动审核", LocalDateTime.now(), "发券成功"), coupons
                    );
                }
            } catch (Exception ex) {
                record=punchInRecordRepository.autoChangeRewardCouponStatus(
                        record.getId(),
                        -2,
                        new OperateLog(0, "自动审核", LocalDateTime.now(), "发券失败：".concat(ex.getMessage()).concat(";请求值:").concat(JSONArray.toJSON(sendCouponRequest).toString())), coupons
                );
            }
        }else{
            record=punchInRecordRepository.autoChangeRewardCouponStatus(record.getId(),0,new OperateLog(0,"自动审核",LocalDateTime.now(),"该活动没有配置奖励券"),new ArrayList<>());
        }
        punchInRecordRepository.addLogs(record.getId(),new OperateLog(0,"自动审核",LocalDateTime.now(),"审核结束"));
        //endregion
    }


    /**
     * 库存提醒
     * @return
     */
    public BizResult ReminderStockJob(){
        var punchInConfigList=punchInConfigRepository.GetOpenStockReminderConfig();
        if(!CollectionUtils.isEmpty(punchInConfigList)){
            var nowHour = LocalDateTime.now().getHour();
            for (var config: punchInConfigList) {
                if(config.getStockReminder()!=null&&config.getStockReminder().getStartHour()<=nowHour&&config.getStockReminder().getEndHour()>=nowHour){
                    asyncService.asyncDo(() -> {
                        ReminderStockJob(config);
                    });
                }
            }
        }
        return  new BizResult();
    }
    @Async
    public void ReminderStockJob(PunchInConfig config){
        var activitys=punchInActivityRepository.GetPunchInActivityForReminderStockJob(config.getMallid());
        for (var activity: activitys) {
            var coupons=activity.getCouponRuleList().stream().filter(new Predicate<PunchInActivity.PutInCoupon>() {
                @Override
                public boolean test(PunchInActivity.PutInCoupon putInCoupon) {
                    return putInCoupon.getRewardCount()*(activity.getEstimatePunchInCount()-activity.getPunchInCount())<=config.getStockReminder().getCount();
                }
            }).collect(Collectors.toList());
            if(!CollectionUtils.isEmpty(coupons)){
                var couponNames=coupons.stream().map(x->x.getName()).collect(Collectors.toList());
                var messages= String.format("活动【%s】中%s等券已达预警，请及时处理",activity.getName(),String.join(",",couponNames));
                smsClinet.Sends(new SendSmsRequest(
                        activity.getMallid(),
                        "",
                        Arrays.stream(config.getStockReminder().getMobileList().split(",")).collect(Collectors.toList()),
                        messages,
                        0,
                        "",
                        1));
            }
        }
    }
    //endregion



    //region 潮物交易
    @Autowired
    private WYBestTradingRepository wyBestTradingRepository;
    /**
     * 获取潮物详情
     * @param request
     * @return
     */
    public BizResult<WYBestTradingDetailResponse> getBestTradingDetail(IdRequest request){
        var activity=wyBestTradingRepository.getBestTradingById(request.getId(),request.getMallID());
        if(activity==null){
            return  new BizResult<>(0,"物品不存在");
        }
        return  new BizResult<>(ModelConverterUtil.toVo(activity,WYBestTradingDetailResponse.class));
    }

    /**
     * 分页获取潮物信息
     * @param request
     * @return
     */
    public BizResult<Pager<WYBestTradingListResponse>> getBestTradingList(BasePageRequest request){
        var where = Criteria.where("MallID").is(request.getMallID());
        return new BizResult<>(wyBestTradingRepository.getPage(request.getPageIndex(),request.getPageSize(),
                where,
                WYBestTradingListResponse.class, "Rank",null));
    }

    /**
     * 潮物交易预约
     * @param request
     * @return
     */
    public BizResult subscribeApply(WYBestTradingRequest request){
        //region 参数校验
        if(request.getId() <= 0 || request.getMallID() <= 0 || request.getUserId() <= 0){
            return new BizResult<>(2, "参数异常");
        }
        var bestModel = wyBestTradingRepository.getBestTradingById(request.getId(), request.getMallID());
        if(bestModel == null){
            return new BizResult<>(0, "未查到相关信息");
        }
        //endregion

        return null;
    }


    //endregion


    //region 抽签
    @Autowired
    private WYDrawLotsRepository wyDrawLotsRepository;

    @Autowired
    private WYDrawLotsRecordRepository wyDrawLotsRecordRepository;

    @Autowired
    private WYDrawLotsConfigRepository wyDrawLotsConfigRepository;

    /**
     * 获取抽签列表头图
     * @param request
     * @return
     */
    public BizResult<String> getDrawLotsTopImage(BaseMallIDRequest request){
        var activity= wyDrawLotsConfigRepository.getDrawLotsConfigByMallID(request.getMallID());
        if(activity==null){
            return  new BizResult<>(0,"配置不存在");
        }
        return  new BizResult<>(activity.getImage());
    }

    /**
     * 分页获取抽签商品
     * @param request
     * @return
     */
    public BizResult<Pager<WYDrawLotsListResponse>> getDrawLotsList(WYDrawLotsListRequest request){
        var where = Criteria.where("MallID").is(request.getMallID()).and("Status").is(1);//上架抽奖
        LocalDateTime nowDate = LocalDateTime.now();
        where = where.and("ShowEndTime").gte(nowDate);//展示结束时间大于等于当前时间
        where = where.and("ShowStartTime").lt(nowDate);//展示开始时间 小于【等于】 当前时间

        if(request.getDataType() == 1){
            //过期数据，结束时间小于当前时间
            where = where.and("EndTime").lt(nowDate);
        }else{
            //有效数据，结束时间大于当前时间
            where = where.and("EndTime").gt(nowDate);
        }

        Pager<WYDrawLotsListResponse> pageInfo = wyDrawLotsRepository.getPage(request.getPageIndex(),request.getPageSize(),
                where,
                WYDrawLotsListResponse.class, "Rank",null);
        for (WYDrawLotsListResponse info : pageInfo.getData()) {
            if (info.getStartTime() != null && info.getEndTime() != null) {
                info.setTimeStr(DateTimeUtil.getLocalDateTimeToStr(info.getStartTime(), DateTimeUtil.DATA_FORMAT_MM_DD) + "-" + DateTimeUtil.getLocalDateTimeToStr(info.getEndTime(), DateTimeUtil.DATA_FORMAT_MM_DD));
            }
            info.setStatusCode(request.getDataType());
        }

        return new BizResult<>(pageInfo);
    }

    /**
     * 获取抽签商品详情
     * @param request
     * @return
     */
    public BizResult<WYDrawLotsDetailResponse> getDrawLotsDetail(WYDrawLotsDetailRequest request){

        //region 校验参数
        if(request.getId() <= 0){
            return  new BizResult<>(0,"抽奖商品不存在");
        }
        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getId()).and(DBConsts.MAll_ID).is(request.getMallID());
        var info = wyDrawLotsRepository.queryOne(criteria);
        if(info == null){
            return  new BizResult<>(0,"抽奖商品不存在");
        }
        if(info.getStatus() != 1){
            return  new BizResult<>(0,"抽奖商品已下架");
        }
        //endregion
        if(LoginUtil.getUserId() > 0){
            request.setUserId(LoginUtil.getUserId());
        }
        //region 获取抽签商品
        WYDrawLotsDetailResponse result = ModelConverterUtil.toVo(info, WYDrawLotsDetailResponse.class);
        if (result.getStartTime() != null && result.getEndTime() != null) {
            result.setTimeStr(DateTimeUtil.getLocalDateTimeToStr(info.getStartTime(), DateTimeUtil.DATA_FORMAT_MM_DD) + "-" + DateTimeUtil.getLocalDateTimeToStr(info.getEndTime(), DateTimeUtil.DATA_FORMAT_MM_DD));
        }

        LocalDateTime nowDate = LocalDateTime.now();
        result.setSystemTime(nowDate);

        if (nowDate.isBefore(result.getStartTime())) {
            result.setStatusCode(2);//预约未开始
            result.setStatusStr("未开始");
        }
        if (nowDate.isAfter(result.getEndTime())) {
            result.setStatusCode(5);//5:预约已结束;6:未中签;7:中签
            result.setStatusStr("已结束");
        }
        if(nowDate.isAfter(result.getStartTime()) && nowDate.isBefore(result.getEndTime())){
            result.setStatusCode(0);//可预约
            result.setStatusStr("预约开始");
        }
        //endregion

        //region 预约已结束，查询当前商品 中签名额
        if(result.getStatusCode() == 5){
            //已结束 获取中签列表
            var wonList = wyDrawLotsRecordRepository.getDrawLotsRecordByOwn(request.getMallID(), info.getId());
            if(wonList != null && !wonList.isEmpty()){
                var recordList = ModelConverterUtil.toVos(wonList, DrawLotsUserRecordModel.class);
                for (var recordInfo:recordList) {
                    var dName = MyStrUtil.nameDesensitization(recordInfo.getUserName());//用户名脱敏
                    recordInfo.setUserName(dName);

                    if (recordInfo.getApplyTime() != null) {
                        recordInfo.setApplyTimeStr(DateTimeUtil.getLocalDateTimeToStr(info.getStartTime(), DateTimeUtil.DATA_FORMAT_MM_DD_STR));
                    }
                }
                result.setUserRecordList(recordList);
            }
        }
        //endregion

        //region 获取卡级信息
        var cardListResult = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
        if(cardListResult.getCode() == 1 && !cardListResult.getData().isEmpty()){
            result.setMemberCardConfigString(new ArrayList<>());
            for(var cardID: result.getMemberCardConfigList()){
                var cardInfo = cardListResult.getData().stream().filter(item -> (int)item.getId() == cardID).findFirst().orElse(null);
                if(cardInfo != null){
                    result.getMemberCardConfigString().add(cardInfo.getTitle());
                }
            }
        }
        //endregion

        //region 获取用户信息
        if(request.getUserId() > 0 && result.getStatusCode() == 0){ //在预约范围，校验卡级和积分
            var memberInfo = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), request.getUserId(), null, null));
            if(memberInfo.getCode() == 1 && memberInfo.getData() != null && memberInfo.getData().getCardTypeID() > 0){
                if(result.getBonus() > memberInfo.getData().getBonus()){
                    result.setStatusCode(4);//兑换所需积分，大于 ，积分(当前拥有的)
                    result.setStatusStr("积分不足");
                }
                var userCard = result.getMemberCardConfigList().stream().filter(item -> item.equals(memberInfo.getData().getCardTypeID())).findFirst().orElse(null);
                if(userCard == null){
                    result.setStatusCode(3);
                    result.setStatusStr("当前等级不支持");
                }
            }
        }
        //endregion

        //region 验证用户参与情况
        if(request.getUserId() > 0){
            //查询用户订单
            var record = wyDrawLotsRecordRepository.getDrawLotsRecordByUser(request.getUserId(), request.getMallID(), info.getId());
            if(record != null){

                if (nowDate.isAfter(result.getDrawTime())) { //已开奖
                    result.setStatusCode(6);
                    result.setStatusStr("未中签");
                    if(record.isHasWon()){
                        result.setStatusCode(7);
                        result.setStatusStr("已中签");
                    }
                }else{
                    result.setStatusCode(1);
                    result.setStatusStr("用户已参与");
                }
                result.setSignNo(record.getSignNo());
                result.setRecordID(record.getId());
            }
        }
        //endregion

        //region 获取抽签说明
        var config = wyDrawLotsConfigRepository.getDrawLotsConfigByMallID(request.getMallID());
        if(config != null){
            result.setExplain(config.getExplain());
        }
        //endregion

        return new BizResult<>(result);
    }

    /**
     * 预约抽签
     * @param request
     * @return
     */
    public BizResult<WYConfirmDrawResponse> confirmTheDraw(WYConfirmDrawRequest request){

        //region 验证商品
        if(request.getMallID() <= 0 || request.getId() <= 0 || StringUtils.isEmpty(request.getSpecId())){
            return new BizResult<>(0,"参数异常");
        }
        request.setUserId(LoginUtil.getUserId());
        if(request.getUserId() <= 0){
            return new BizResult<>(320,"用户未登录");
        }
        var info = wyDrawLotsRepository.queryById(request.getId());
        if(info == null){
            return  new BizResult<>(0,"抽奖商品不存在");
        }
        LocalDateTime nowDate = LocalDateTime.now();
        if (nowDate.isBefore(info.getStartTime()) || nowDate.isAfter(info.getEndTime())) {
            return  new BizResult<>(0,"当前商品不在可预约时间");
        }
        //endregion

        //region 处理并发
        var redisKey = String.format("YuBeiDrawLots:%d_%d_%d", request.getMallID(), request.getId(), request.getUserId());
        if(!redisTemplate.getLock(redisKey, request.getUserId(), 5000L)){
            return new BizResult<>(0,"当前用户已参与该抽签");
        }
//        if(redisTemplate.exists(redisKey)){
//            return new BizResult<>(0,"当前用户已参与该抽签");
//        }
//        redisTemplate.set(redisKey, request.getUserId(),50L);
        //endregion

        var result = new WYConfirmDrawResponse();
        result.setItemTitle(info.getTitle());
        result.setSpecId(request.getSpecId());
        result.setDrawTime(info.getDrawTime());

        //region 验证用户
        //用户是否参与
        var userRecord = wyDrawLotsRecordRepository.getDrawLotsRecordByUser(request.getUserId(), request.getMallID(), info.getId());
        if(userRecord != null){
            redisTemplate.remove(redisKey);
            return new BizResult<>(0,"当前用户已参与");
        }

        var userRes=clientUser.getUser(new GetUserRequest(request.getMallID(),"", request.getUserId()));
        if(userRes.getCode()!=1){
            redisTemplate.remove(redisKey);
            return new BizResult<>(userRes.getCode(),userRes.getMessage());
        }
        if(userRes.getData()==null){
            redisTemplate.remove(redisKey);
            return  new BizResult<>(0,"获取用户信息失败");
        }
        var memberInfo = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), request.getUserId(), null, null));
        if(memberInfo.getCode()!=1){
            redisTemplate.remove(redisKey);
            return  new BizResult<>(memberInfo.getCode(),memberInfo.getMessage());
        }
        if(memberInfo.getData()==null){
            redisTemplate.remove(redisKey);
            return  new BizResult<>(0,"获取用户会员信息失败");
        }
        if(memberInfo.getData().getCardTypeID() > 0){
            if(info.getBonus() > memberInfo.getData().getBonus()){
                redisTemplate.remove(redisKey);
                return new BizResult<>(0,"当前用户积分不足");
            }
            var userCard = info.getMemberCardConfigList().stream().filter(item -> item.equals(memberInfo.getData().getCardTypeID())).findFirst().orElse(null);
            if(userCard == null){
                redisTemplate.remove(redisKey);
                return  new BizResult<>(0,"当前用户等级不符");
            }
        }
        //endregion

        //region 创建预约单记录
        WYDrawLotsRecord record = WYDrawLotsRecord.CreateEntity(WYDrawLotsRecord.class);
        var rno = autoIncrementedStringRepository.getNextCode("", request.getMallID(),"WYDrawLotsRecord", "RecordNo", 10000000L, "00000000");
        record.setRecordNo(rno);
        record.setMallid(request.getMallID());
        record.setAvatar(userRes.getData().getAvatar());
        record.setUserID(request.getUserId());
        record.setUserName(userRes.getData().getNickName());
        record.setMobile(userRes.getData().getMobile());
        record.setCardTitle(memberInfo.getData().getCardTitle());
        record.setCardLevel(memberInfo.getData().getCardLevel());
        record.setItemTitle(info.getTitle());
        record.setItemID(info.getId());
        record.setSpecId(request.getSpecId());
        record.setDrawTime(info.getDrawTime());
        var sn = info.getGoodsSpecModelList().stream().filter(item -> item.getSpecId().equals(request.getSpecId())).findFirst().orElse(null);
        if(sn != null){
            record.setSpecName(sn.getSpecName());
        }
        for (var specModel:info.getGoodsSpecModelList()) {
            if(specModel.getHasSecondSpec()){
                var ssn = specModel.getSecondSpec().stream().filter(item -> item.getSpecId().equals(request.getSpecId())).findFirst().orElse(null);
                if(ssn != null){
                    record.setSpecName(specModel.getSpecName() + " / " + ssn.getSpecName());
                }
            }
        }
        record.setPayBonus(info.getBonus());
        var couponInfo = ModelConverterUtil.toVo(info.getCouponInfo(), ReceiveOrderCouponInfoModel.class);
        record.setCouponInfoModel(couponInfo);
        record.setHasWhiteList(false);
        record.setApplyTime(nowDate);
        record.setApplyUser(userRes.getData().getNickName());
        record.setHasWon(false);
        var signNO = autoIncrementedStringRepository.getNextId(Long.parseLong(info.getItemNo()), "WYDrawLotsRecord","SignNo", 0L);
        record.setSignNo(signNO.toString());
        var entity = wyDrawLotsRecordRepository.saveEntity(record);
        if(entity == null){
            redisTemplate.remove(redisKey);
            return new BizResult<>(0,"下单失败");
        }

        //region 扣减积分
        ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
        String reduceFeeMsg = "";
        BonusPostRequest bonusPost = new BonusPostRequest();
        bonusPost.setBonus(-info.getBonus());
        bonusPost.setBonusAction(2000);
        bonusPost.setBonusTime(LocalDateTime.now());
        bonusPost.setCreatorID(request.getUserId());
        bonusPost.setCreator(userRes.getData().getUserName());
        bonusPost.setMallID(request.getMallID());
        bonusPost.setReason("定制预约抽奖-".concat(info.getTitle()));
        bonusPost.setUserID(request.getUserId());
        bonusPost.setCost(0);
        bonusPost.setPwd("");
        bonusPost.setRefID(request.getMallID() + "_" + request.getUserId() + "_" + info.getItemNo() + "_" + record.getRecordNo());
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

        if (reduceFeeStatus == ReduceFeeStatusEnum.Failed) {
            //扣减积分异常 删除改记录,保证可以继续下单
            wyDrawLotsRecordRepository.updateStatus(entity.getId(), true,
                    new OperateLog(request.getUserId(), userRes.getData().getUserName(), LocalDateTime.now(), "积分扣减失败:".concat(reduceFeeMsg)));
            redisTemplate.remove(redisKey);
            return  new BizResult<>(0,"预约抽签扣减积分失败");
        } else if (reduceFeeStatus == ReduceFeeStatusEnum.Timeout) {
            wyDrawLotsRecordRepository.updateStatus(entity.getId(), true,
                    new OperateLog(request.getUserId(), userRes.getData().getUserName(), LocalDateTime.now(), "积分扣减超时:".concat(reduceFeeMsg)));
            redisTemplate.remove(redisKey);
            return  new BizResult<>(0,"预约抽签扣减积分超时");

        }else{
            wyDrawLotsRecordRepository.updateStatus(entity.getId(), false,
                    new OperateLog(request.getUserId(), userRes.getData().getUserName(), LocalDateTime.now(), "积分扣减成功:".concat(String.valueOf(info.getBonus()))));
        }
        //endregion

        result.setId(entity.getId());
        result.setSpecName(record.getSpecName());
        result.setSignNo(record.getSignNo());
        result.setPayBonus(entity.getPayBonus());
        redisTemplate.remove(redisKey);
        return new BizResult<>(result);

    }


    /**
     * 获取当前用户参与抽奖记录
     * @param request
     * @return
     */
    public BizResult<Pager<WYDrawLotsRecordResponse>> getDrawLotsRecord(WYDrawLotsRecordRequest request){
        var where = Criteria.where("UserID")
                .is(LoginUtil.getUserId()).and("MallID").is(request.getMallID());

        var pageInfo =  wyDrawLotsRecordRepository.getPage(request.getPageIndex(),request.getPageSize(), where,
                WYDrawLotsRecordResponse.class);

        return new BizResult<>(pageInfo);
    }

    /**
     * 获取申请记录详情
     * @param request
     * @return
     */
    public BizResult<WYDrawLotsRecordResponse> getDrawLotsRecordInfo(IdRequest request){
        if(request.getId() <= 0){
            return  new BizResult<>(0,"抽奖记录不存在");
        }
        var info = wyDrawLotsRecordRepository.queryById(request.getId());
        if(info == null){
            return  new BizResult<>(0,"抽奖记录不存在");
        }
        var res = ModelConverterUtil.toVo(info, WYDrawLotsRecordResponse.class);

        var drawItem = wyDrawLotsRepository.queryById(info.getItemID());
        if(drawItem != null){
            res.setImage(drawItem.getImage());
        }
        return new BizResult<>(res);
    }

    //endregion


    //region 开奖服务
    public Boolean runTheLottery() {

        try {
            //region 查询待开奖商品: 上架、支持白名单、未开奖、开奖时间符合
            var criteria = Criteria.where("Status").is(1).and("DrawStatus").is(0);
            criteria.and("DrawTime").lte(LocalDateTime.now());
            var list = wyDrawLotsRepository.query(criteria);
            for (var item : list){
                //region 商品开奖状态变更
                WYDrawLots entity = WYDrawLots.CreateEntity(WYDrawLots.class);
                entity.setId(item.getId());
                entity.setDrawStatus(1);
                wyDrawLotsRepository.saveEntity(entity);
                //endregion

                //region 查询商品参与记录: MallID / 商品ID / 未中奖
                var recordCriteria = Criteria.where(DBConsts.MAll_ID).is(item.getMallid()).and("ItemID").is(item.getId()).and("HasWon").is(false);
                var recordList = wyDrawLotsRecordRepository.query(recordCriteria);
                var whiteList = recordList.stream().filter(x -> x.getHasWhiteList().equals(true)).collect(Collectors.toList());
                var normalList = recordList.stream().filter(x -> x.getHasWhiteList().equals(false)).collect(Collectors.toList());
                //endregion

                //region 中奖用户列表; 发奖操作，更新中奖状态操作
                List<WYDrawLotsRecord> ownRecord = new ArrayList<>();
                List<WYDrawLotsRecord> sendSuccessRecord = new ArrayList<>();
                //endregion

                //region 白名单减库存, 普通用户抽奖, 记录中奖名单
                for (var specOne : item.getGoodsSpecModelList()) {
                    if(specOne.getHasSecondSpec()){
                        for (var specTwo : specOne.getSecondSpec()) {
                            var wList = whiteList.stream().filter(x -> x.getSpecId().equals(specTwo.getSpecId())).collect(Collectors.toList());
                            var remainCount = specTwo.getSpecNum() - wList.size();
                            specTwo.setRemainSpecNum(remainCount);
                            ownRecord.addAll(wList);

                            //region 普通记录 签号整理， 根据剩余库存，生成随机数; 确定中签index;
                            var nList = normalList.stream().filter(x -> x.getSpecId().equals(specTwo.getSpecId())).collect(Collectors.toList());
                            if(nList.size() > 0){
                                if(nList.size() <= remainCount ){//库存充足不用抽奖，默认中奖
                                    specTwo.setRemainSpecNum(remainCount - nList.size());
                                    ownRecord.addAll(nList);//加入中奖列表
                                }else{
                                    specTwo.setRemainSpecNum(0);
                                    int[] ints = new Random().ints(0, nList.size()).distinct().limit(remainCount).toArray();
                                    for (int i = 0; i < ints.length; i++) {
                                        var index = ints[i];
                                        var normal = nList.get(index);//
                                        ownRecord.add(normal);//加入中奖列表
                                    }
//                                    for (int i=0; i<remainCount; i++) {
//                                        int ran = (int)(Math.random()*(nList.size() - i));//随机[0,nList)区间
//                                        var normal = nList.get(ran);//中奖的移除
//                                        ownRecord.add(normal);//加入中奖列表
//                                    }
                                }
                            }
                            //endregion
                        }
                    }else {
                        var wList = whiteList.stream().filter(x -> x.getSpecId().equals(specOne.getSpecId())).collect(Collectors.toList());
                        var remainCount = specOne.getSpecNum() - wList.size();
                        specOne.setRemainSpecNum(remainCount);
                        ownRecord.addAll(wList);

                        //region 普通记录 签号整理， 根据剩余库存，生成随机数; 确定中签index;
                        var nList = normalList.stream().filter(x -> x.getSpecId().equals(specOne.getSpecId())).collect(Collectors.toList());
                        if(nList.size() > 0){
                            if(nList.size() <= remainCount ){//库存充足不用抽奖，默认中奖
                                specOne.setRemainSpecNum(remainCount - nList.size());
                                ownRecord.addAll(nList);//加入中奖列表
                            }else{
                                specOne.setRemainSpecNum(0);
                                int[] ints = new Random().ints(0, nList.size()).distinct().limit(remainCount).toArray();
                                for (int i = 0; i < ints.length; i++) {
                                    var index = ints[i];
                                    var normal = nList.get(index);//中奖的移除
                                    ownRecord.add(normal);//加入中奖列表
                                }
//
//                                for (int i=0; i<remainCount; i++) {
//                                    int ran = (int)(Math.random()*(nList.size() - i));//随机[0,nList)区间
//                                    var normal = nList.get(ran);//中奖的移除
//                                    ownRecord.add(normal);//加入中奖列表
//                                }
                            }
                        }
                        //endregion
                    }
                }
                //endregion


                //region 获奖用户发券
                if(ownRecord.size() > 0){
                    //region 发券
                    String sendCouponMsg = "";
                    String sendCouponThirdMsg = "";
                    var userCouponList = new ArrayList<SendCouponUserInfo>();
                    for (var userModel : ownRecord) {
                        SendCouponUserInfo userCoupon = new SendCouponUserInfo();
                        userCoupon.Mobile = userModel.getMobile();
                        userCoupon.PICMID = item.getCouponInfo().getPutID();
                        userCoupon.UserID = userModel.getUserID();
                        userCoupon.UserName = userModel.getUserName();
                        userCoupon.TraceID = item.getId() + "_" + userModel.getUserID() + "_" +
                                userModel.getId();
                        userCoupon.BussinessID = userModel.getRecordNo();
                        userCouponList.add(userCoupon);
                    }

                    SendCouponRequest sendCouponRequest =new SendCouponRequest();
                    sendCouponRequest.MallID = item.getMallid();
                    sendCouponRequest.ReceiveState = 1;
                    sendCouponRequest.ChangeChannel = drawLotsChannelID;
                    sendCouponRequest.IsAllSuccess = false;
                    sendCouponRequest.ChangePlatform = 11;
                    sendCouponRequest.UserList = userCouponList;

                    try {
                        var sendCoupon=clientCoupon.SendCoupon(sendCouponRequest);
                        sendCouponThirdMsg= JSONArray.toJSON(sendCoupon).toString();

                        if (sendCoupon.getCode() == 1 && sendCoupon.getData() != null && !sendCoupon.getData().isEmpty()) {
                            for (var couponInfo : sendCoupon.getData()) {
                                var ownRecordModel = ownRecord.stream().filter(x -> x.getRecordNo().equals(couponInfo.BussinessID)).findFirst().get();
                                if (couponInfo.Code == 1) {
                                    wyDrawLotsRecordRepository.updateLogStatus(ownRecordModel.getId(), couponInfo.VCode, true,
                                            new OperateLog(0, "System", LocalDateTime.now(), "中奖-发券成功:".concat(sendCouponMsg).concat(sendCouponThirdMsg)));
                                    sendSuccessRecord.add(ownRecordModel);//发券成功用户，发消息；
                                } else {
                                    wyDrawLotsRecordRepository.updateLogStatus(ownRecordModel.getId(), null, null,
                                            new OperateLog(0, "System", LocalDateTime.now(), "中奖-发券失败:".concat(sendCouponMsg).concat(sendCouponThirdMsg)));
                                }
                            }
                            wyDrawLotsRepository.updateDrawLotsStatus(item.getId(), 1, item.getGoodsSpecModelList(),
                                    new OperateLog(0, "System", LocalDateTime.now(), "开奖成功，发券成功"));

                        } else { // 发券失败
                            sendCouponMsg = sendCoupon.getMessage();
                            wyDrawLotsRepository.updateDrawLotsStatus(item.getId(), 2, null,
                                    new OperateLog(0, "System", LocalDateTime.now(), "开奖后发券失败:".concat(sendCouponMsg).concat(sendCouponThirdMsg)));
                        }

                    }catch (Exception ex)
                    {
                        sendCouponMsg = ex.getMessage();
                        sendCouponThirdMsg=JSONArray.toJSON(sendCouponRequest).toString();
                        wyDrawLotsRepository.updateDrawLotsStatus(item.getId(), 2, null,
                                new OperateLog(0, "System", LocalDateTime.now(), "开奖后发券异常:".concat(sendCouponMsg).concat(sendCouponThirdMsg)));

                    }
                    //endregion

                }else{
                    wyDrawLotsRepository.updateDrawLotsStatus(item.getId(), 1, item.getGoodsSpecModelList(),
                            new OperateLog(0, "System", LocalDateTime.now(), "开奖成功，无人中奖"));
                }
                //endregion

                //region 释放剩余券库存 delete coupon
                try {
                    List<PutInCouponEntity> DeletePutInCoupon = new ArrayList<>();
                    PutInCouponEntity deleteEntity = new PutInCouponEntity();
                    deleteEntity.setId(item.getCouponInfo().getPutID());
                    deleteEntity.setPutInChannelID(drawLotsPutInChannelID);
                    deleteEntity.setThirdPartyID(item.getItemNo());
                    deleteEntity.setThirdPartyItemID(String.format("%s_%s",item.getItemNo(), item.getCouponInfo().getRuleID()));
                    deleteEntity.setThirdPartyName(item.getTitle());
                    deleteEntity.setType(item.getCouponInfo().getType());//投放券类型
                    DeletePutInCoupon.add(deleteEntity);

                    var requestModel = new PutInCouponsParam();
                    requestModel.setMallId(item.getMallid());
                    requestModel.setUserId(item.getCreatorId());
                    requestModel.setUserName(item.getCreator());
                    requestModel.setAddPutInCoupon(new ArrayList<>());
                    requestModel.setUpdatePutInCoupon(new ArrayList<>());
                    requestModel.setDeletePutInCoupon(DeletePutInCoupon);
                    var putInRes = clientCoupon.putInCouponBatch(requestModel);
                    if (putInRes.getCode() == 1)
                    {
                        if (StringUtils.isNotEmpty(putInRes.getData().getFailKey()))
                        {
//                        throw new BizException(0, String.format("券投放失败：%s", putInRes.getMessage()));
                            wyDrawLotsRepository.updateDrawLotsStatus(item.getId(), null, null,
                                    new OperateLog(0, "System", LocalDateTime.now(), "释放剩余库存：".concat(putInRes.getMessage())));
                        }
                    }
                    else
                    {
//                    throw new BizException(0, String.format("券投放失败：%s", putInRes.getMessage()));
                        wyDrawLotsRepository.updateDrawLotsStatus(item.getId(), null, null,
                                new OperateLog(0, "System", LocalDateTime.now(), "释放剩余库存：".concat(putInRes.getMessage())));
                    }
                }catch (Exception ex){
                    wyDrawLotsRepository.updateDrawLotsStatus(item.getId(), null, null,
                            new OperateLog(0, "System", LocalDateTime.now(), "释放投放券：".concat(ex.getMessage())));
                }
                //endregion


                //region 发消息模板
                try {
                    asyncService.asyncDo(() -> {

                        var sendRequest = new SendMessageRequest();
                        sendRequest.Module = "custombusiness";
                        sendRequest.Event = "DrawLotsWin";
                        for (var successRecord : sendSuccessRecord) {
                            Map<String, String> parameters = new HashMap<>();
                            parameters.put("Title", successRecord.getItemTitle());
                            parameters.put("UserName", successRecord.getUserName());
                            parameters.put("RecordID", String.valueOf(successRecord.getId()));
                            sendRequest.Parameters = parameters;
                            sendRequest.MallId = successRecord.getMallid();
                            var userAuth = new UserAuth();
                            userAuth.UserId = successRecord.getUserID();
                            userAuth.Mobile = successRecord.getMobile();
                            sendRequest.UserAuth = userAuth;
                            messageCenterClient.sendMessage(sendRequest);
                        }
                    });

                }catch (Exception exception){

                }

                //endregion

            }
            //endregion

            return true;

        }catch (Exception exception){
            return false;
        }

    }
    //endregion
}
