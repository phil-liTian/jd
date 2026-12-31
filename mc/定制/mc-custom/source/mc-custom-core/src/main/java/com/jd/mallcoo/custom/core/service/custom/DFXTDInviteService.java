package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSONArray;
import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.enums.dfxtd.MemberUPStatusEnum;
import com.jd.mallcoo.custom.common.enums.dfxtd.RewardStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.dfxtd.GetInviteActivityDetailRequest;
import com.jd.mallcoo.custom.contract.response.dfxtd.ConfirmOpenResponse;
import com.jd.mallcoo.custom.contract.response.dfxtd.InviteActivityDtoResponse;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponModel;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponRequest;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponUserInfo;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.AddProtectionRecordRequest;
import com.jd.mallcoo.custom.core.client.user.dto.UpdateMallCardRequest;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.OrderConciseOperateLogRepository;
import com.jd.mallcoo.custom.core.repository.mongo.common.CurrentRewardSendTaskRepository;
import com.jd.mallcoo.custom.core.repository.mongo.dfxtd.InviteActivityRepository;
import com.jd.mallcoo.custom.core.repository.mongo.dfxtd.InviteRecordRepository;
import com.jd.mallcoo.custom.core.repository.mongo.dfxtd.InviteRewardRecordRepository;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.common.CurrentRewardSendTask;
import com.jd.mallcoo.custom.pojo.mongo.custom.dfxtd.DFXTDInviteRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.dfxtd.DFXTDRewardRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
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

/**
 * @author liupeng
 */
@Service
public class DFXTDInviteService extends ServiceBase {

    @Autowired
    private InviteActivityRepository activityRepository;
    @Autowired
    private InviteRecordRepository inviteRecordRepository;
    @Autowired
    private InviteRewardRecordRepository rewardRecordRepository;
    @Autowired
    private ClientCoupon clientCoupon;
    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private OrderConciseOperateLogRepository operateLogRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;
    @Autowired
    private CurrentRewardSendTaskRepository rewardSendTaskRepository;
    /**
     * 定制项目统一 券投放渠道ID
     * 定制发券
     * 投放渠道 57
     * 发券/核销枚举 71
     */
    private final int inviteChannelID = 71;




    /**
     * 查询活动列表
     */
    public Pager<InviteActivityDtoResponse> getActivityList(BasePageRequest request){
        Pager<InviteActivityDtoResponse> pageInfo = activityRepository.qryInviteActivityPage(request);
        return pageInfo;
    }


    /**
     * 查询活动详情
     */
    public InviteActivityDtoResponse getActivityDetail(GetInviteActivityDetailRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ActivityNo")
                .is(request.getActivityNo()).and("Status").in(1, 2);
        var activity = activityRepository.queryOne(criteria);
        if(activity != null){

            InviteActivityDtoResponse result = ModelConverterUtil.toVo(activity, InviteActivityDtoResponse.class);
            LocalDateTime nowDate = LocalDateTime.now();
            result.setSystemTime(nowDate);

            return result;
        }
        throw new BizException(0, "未查到数据");
    }


    /**
     * 确认开通
     */
    public ConfirmOpenResponse confirmOpen(GetInviteActivityDetailRequest request){

        if(request.getMallID() <= 0 || request.getUserId() <= 0 || StringUtils.isEmpty(request.getActivityNo())){
            throw new BizException(-2, "参数异常");
        }
        //查询当前活动信息，校验活动时间、校验活动余额
        Criteria criteriaActivity = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ActivityNo")
                .is(request.getActivityNo()).and("Status").is(1);
        var activity = activityRepository.queryOne(criteriaActivity);
        if(activity == null){
            throw new BizException(0, "未查到数据");
        }
        var nowTime = LocalDateTime.now();
        if(activity.getStartTime().isAfter(nowTime)){
            throw new BizException(10001, "活动未开始");
        }
        //查询当前用户是否已参与 该活动
        Criteria criteriaRecord = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ActivityNo")
                .is(request.getActivityNo()).and("UserID").is(request.getUserId()).and("UPStatus").is(MemberUPStatusEnum.Success.getCode());
        var record = inviteRecordRepository.queryOne(criteriaRecord, true);
        if(record != null){
            throw new BizException(10004, "当前活动已参与");
        }
        if(activity.getEndTime().isBefore(nowTime)){
            throw new BizException(10002, "活动已结束");
        }
        if(activity.getJoinCount() != null && activity.getLimitCount() != null){
            if(activity.getJoinCount() >= activity.getLimitCount()){
                throw new BizException(10003, "活动名额已满");
            }
        }


        //查询当前用户卡级
        //region 查询用户 可用积分
        var userCModel= getMallcard(request, true);
        //endregion

        //加锁 防止重复触发
        String redisKey = String.format("DFXTD_CustomInvite:%d_%d_%s", request.getMallID(), request.getUserId(), request.getActivityNo());
        if(!redisTemplate.getLock(redisKey, request.getUserId(), 5000L)){
            throw new BizException(0, "操作频繁，稍后再试");
        }

        var response = new ConfirmOpenResponse();

        try {
            //创建活动记录
            DFXTDInviteRecord inviteRecord = DFXTDInviteRecord.CreateEntity(DFXTDInviteRecord.class);
            inviteRecord.setMallid(request.getMallID());
            inviteRecord.setUserID(request.getUserId());
            inviteRecord.setMobile(userCModel.getMobile());
            inviteRecord.setActivityID(activity.getId());
            inviteRecord.setActivityNo(activity.getActivityNo());
            inviteRecord.setActivityTitle(activity.getTitle());
            inviteRecord.setUpStatus(MemberUPStatusEnum.None.getCode());
            var recordNo = autoIncrementedStringRepository.getNextCode(""+request.getMallID(), request.getMallID(), DFXTDInviteRecord.class.getName(),
                    "RecordNo", "000000");
            inviteRecord.setRecordNo(recordNo);
            inviteRecord.setCardLevel(userCModel.getCardLevel());
            inviteRecord.setCardTypeID(userCModel.getCardTypeID());
            inviteRecord.setCardTitle(userCModel.getCardTitle());
            inviteRecord.setCardLevelUP(activity.getCardLevel());
            inviteRecord.setCardTypeIdUP(activity.getCardTypeID());
            inviteRecord.setCardTitleUP(activity.getCardTitle());
            inviteRecord.setRewardStatus(RewardStatusEnum.None.getCode());
            if(activity.isHasRewardCoupon() || activity.isHasRewardPoint()){
                inviteRecord.setRewardStatus(RewardStatusEnum.Waiting.getCode());
            }

            //比较用户等级 与 目标等级， 确定是保级还是升级
            if(userCModel.getCardLevel() < activity.getCardLevel()){
                inviteRecord.setType(1);
                //region 更新线上卡级
                UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
                updateMallCardRequest.setMallId(request.getMallID());
                updateMallCardRequest.setuId(userCModel.getUID());
                updateMallCardRequest.setDesc("定制:邀请开通");
                Map<String, String> map = new HashMap<>();
                map.put("MemberCardConfigID", activity.getCardTypeID().toString());
                map.put("GraderecordRemark", "定制功能：更新线上卡等级");
                updateMallCardRequest.setUpdateDic(map);
                var updateCardRes = clientUser.updateMallCard(updateMallCardRequest);
                if (updateCardRes.getCode() != 1) {

                    var log1 = new ConciseOperateLog(request.getUserId() == null ? 0 : request.getUserId(), "邀请开通", LocalDateTime.now(), "升级失败：".concat(updateCardRes.getMessage()));
                    operateLogRepository.save(request.getMallID(), recordNo, DFXTDInviteRecord.class.getName(), log1);
                    inviteRecord.setUpStatus(MemberUPStatusEnum.UP_Fail.getCode());
                    inviteRecordRepository.saveEntity(inviteRecord);

                    throw new BizException(-3, updateCardRes.getMessage());
                }

                var log1 = new ConciseOperateLog(request.getUserId() == null ? 0 : request.getUserId(), "邀请开通", LocalDateTime.now(), "升级成功");
                operateLogRepository.save(request.getMallID(), recordNo, DFXTDInviteRecord.class.getName(), log1);
                inviteRecord.setUpStatus(MemberUPStatusEnum.Success.getCode());
                inviteRecord = inviteRecordRepository.saveEntity(inviteRecord);
                if(activity.isHasRewardCoupon() || activity.isHasRewardPoint()){
                    //需要发奖励
                    createRewardSendTask(inviteRecord);
                }

                //更新参与人数
                activityRepository.incJoinCount(activity.getId());

                response.setType(1);
                response.setCardTitleUp(activity.getCardTitle());
                response.setCardTitle(userCModel.getCardTitle());
                return response;

                //endregion

            }else if(userCModel.getCardLevel() >= activity.getCardLevel() && activity.isHasProtection()){

                inviteRecord.setType(2);
                //添加保级记录 //卡级相同，更新有效期
                var addProtectionRecordRes = clientUser.addProtectionRecord(new AddProtectionRecordRequest(request.getMallID(), request.getUserId()));
                if (addProtectionRecordRes.getCode() != 1) {
                    var log1 = new ConciseOperateLog(request.getUserId() == null ? 0 : request.getUserId(), "邀请开通", LocalDateTime.now(), "保级失败：".concat(addProtectionRecordRes.getMessage()));
                    operateLogRepository.save(request.getMallID(), recordNo, DFXTDInviteRecord.class.getName(), log1);
                    inviteRecord.setUpStatus(MemberUPStatusEnum.Protection_Fail.getCode());
                    inviteRecordRepository.saveEntity(inviteRecord);

                    throw new BizException(-4, addProtectionRecordRes.getMessage());
                }

                var log1 = new ConciseOperateLog(request.getUserId() == null ? 0 : request.getUserId(), "邀请开通", LocalDateTime.now(), "保级成功");
                operateLogRepository.save(request.getMallID(), recordNo, DFXTDInviteRecord.class.getName(), log1);
                inviteRecord.setUpStatus(MemberUPStatusEnum.Success.getCode());
                inviteRecord = inviteRecordRepository.saveEntity(inviteRecord);
                if(activity.isHasRewardCoupon() || activity.isHasRewardPoint()){
                    //需要发奖励
                    createRewardSendTask(inviteRecord);
                }
                //更新参与人数
                activityRepository.incJoinCount(activity.getId());

                response.setType(2);
                response.setCardTitleUp(activity.getCardTitle());
                response.setCardTitle(userCModel.getCardTitle());
                return response;

            }else if(activity.isHasProtection() != true){
                //不保级
                throw new BizException(10004, "您当前会员等级已满足要求，谢谢参与活动");

            }

        }finally {
            redisTemplate.remove(redisKey);
        }

        throw new BizException(0, "操作异常");
    }

    private void createRewardSendTask(DFXTDInviteRecord record) {
        CurrentRewardSendTask rewardSendTask = CurrentRewardSendTask.CreateEntity(CurrentRewardSendTask.class);
        rewardSendTask.setMallid(record.getMallid());
        rewardSendTask.setUserId(record.getUserID());
        rewardSendTask.setSourceID(record.getId());
        rewardSendTask.setSourceNo(record.getRecordNo());
        rewardSendTask.setSourceTable(DFXTDInviteRecord.class.getName());
        rewardSendTask.setTaskStatus(1);
        rewardSendTask.setType(1);

        rewardSendTaskRepository.saveEntity(rewardSendTask);
    }




    /**
     * 奖励发放定时任务
     */
    public ResultVO<Boolean> recordRewardSendJob()
    {
        var response = new ResultVO<Boolean>();

        //获取一条任务数据
        var task = rewardSendTaskRepository.dequeue(3, DFXTDInviteRecord.class.getName());
        //var task= payBonusTaskRep.getByID(23);
        if(task==null)
        {
            return response;
        }
        //获取 订单明细
        var dbOrder = inviteRecordRepository.queryById(task.getSourceID());
        if(dbOrder ==null)
        {
            rewardSendTaskRepository.failTask(task.getId(),"未找到对应订单表",task.getCount(),true);
            response.code = CodeEnum.FAIL.getCode();
            response.msg = "未找到对应订单表";
            return response;
        }

        if(!dbOrder.getRewardStatus().equals(RewardStatusEnum.Waiting.getCode())){
            rewardSendTaskRepository.failTask(task.getId(),"奖励发放状态异常",task.getCount(),false);
            response.code = CodeEnum.FAIL.getCode();
            response.msg = "奖励发放状态异常";
            return response;
        }

        //已完成 且 待发放奖励订单
        var dbConfig = activityRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(dbOrder.getMallid()).and(DBConsts.ID).is(dbOrder.getActivityID()));
        if(dbConfig == null){
            rewardSendTaskRepository.failTask(task.getId(),"邀新活动配置为空", task.getCount(),false);
            response.code = CodeEnum.FAIL.getCode();
            response.msg = "活动配置为空";
            return response;
        }
        //设置 奖励发放中 状态
        boolean changeStatus = inviteRecordRepository.changeRewardStatus(dbOrder.getId(), RewardStatusEnum.Sending.getCode());
        if(!changeStatus){
            rewardSendTaskRepository.failTask(task.getId(),"订单状态修改异常",task.getCount(),false);
            response.code = CodeEnum.FAIL.getCode();
            response.msg = "订单状态修改异常";
            return response;
        }

        List<DFXTDRewardRecord> rewardRecordList = new ArrayList<>();

        //region 发券 新增支持 发放多种券
        if(dbConfig.isHasRewardCoupon() && !CollectionUtils.isEmpty(dbConfig.getRewardCouponInfoList())){
            //region 发券
            String sendCouponMsg = "";
            var userCouponList = new ArrayList<SendCouponUserInfo>();

            List<DFXTDRewardRecord> couponRewardRecord = new ArrayList<>();

            //region 发券 记录
            for (CouponInfoModel couponInfo : dbConfig.getRewardCouponInfoList()) {
                Integer sendCount = 1;
                if(couponInfo.getSendCount() != null){
                    sendCount = couponInfo.getSendCount();
                }
                for (int i = 0; i < sendCount ; i++) {
                    SendCouponUserInfo userCoupon = new SendCouponUserInfo();
                    userCoupon.Mobile = dbOrder.getMobile();
                    userCoupon.PICMID = couponInfo.getPutID(); //券 投放ID
                    userCoupon.UserID = dbOrder.getUserID();
                    userCoupon.TraceID = dbOrder.getMallid() + "_" + dbOrder.getActivityID() + "_" +
                            dbOrder.getId() + "_" + dbOrder.getUserID() + "_" + couponInfo.getPutID() + "_" + i;
                    userCoupon.BussinessID = dbOrder.getMallid() + "_" + dbOrder.getActivityID() + "_" +
                            dbOrder.getId() + "_" + dbOrder.getUserID() + "_" + couponInfo.getPutID() + "_" + i;
                    userCouponList.add(userCoupon);

                    //奖励券记录
                    DFXTDRewardRecord couponRecord = DFXTDRewardRecord.CreateEntity(DFXTDRewardRecord.class);
                    var recordNo = autoIncrementedStringRepository.getNextCode("RR"+dbOrder.getMallid(), dbOrder.getMallid(), "DFXTDRewardRecord", "RecordNo", 0L, "00000000");
                    List<ConciseOperateLog> logs = new ArrayList<>();
                    logs.add(new ConciseOperateLog(dbOrder.getUserID(), "", LocalDateTime.now(), "邀新开通-奖励券"));
                    couponRecord.setMallid(dbOrder.getMallid());
                    couponRecord.setUserID(dbOrder.getUserID());
                    couponRecord.setOrderNo(dbOrder.getRecordNo());
                    couponRecord.setOrderID(dbOrder.getId());
                    couponRecord.setType(2);//奖励券
                    couponRecord.setRecordNo(recordNo);
                    couponRecord.setCount(1);
                    couponRecord.setRuleID(couponInfo.getRuleID());
                    couponRecord.setName(couponInfo.getCouponName());
                    couponRecord.setPutID(couponInfo.getPutID());
                    couponRecord.setLogs(logs);
                    couponRecord.setRefID(userCoupon.TraceID);
                    couponRewardRecord.add(couponRecord);
                }
            }
            //endregion 发券记录

            List<SendCouponModel> sendCouponModels = new ArrayList<>();
            SendCouponRequest sendCouponRequest =new SendCouponRequest();
            sendCouponRequest.MallID = dbOrder.getMallid();
            sendCouponRequest.ReceiveState = 1;
            sendCouponRequest.ChangeChannel = inviteChannelID;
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
            if(!CollectionUtils.isEmpty(couponRewardRecord) && !CollectionUtils.isEmpty(sendCouponModels)){
                for(DFXTDRewardRecord couponRecord : couponRewardRecord){
                    var datum = sendCouponModels.stream().filter(x -> x.TraceID.equals(couponRecord.getRefID())).findFirst().get();
                    if(datum != null){
                        couponRecord.setvCode(datum.VCode);
                        couponRecord.setStatus(1);
                        if (datum.Code != 1) {
                            couponRecord.setStatus(-1);
                            couponRecord.getLogs().add(new ConciseOperateLog(dbOrder.getUserID(), "", LocalDateTime.now(), "奖励券发放失败".concat(datum.CodeMsg)));
                        }else{
                            couponRecord.getLogs().add(new ConciseOperateLog(dbOrder.getUserID(), "", LocalDateTime.now(), "奖励券发放成功"));
                        }
                    }else{
                        couponRecord.setStatus(-1);
                        couponRecord.getLogs().add(new ConciseOperateLog(dbOrder.getUserID(), "", LocalDateTime.now(), "奖励券发放失败".concat(sendCouponMsg)));
                    }
                }

                rewardRecordRepository.saveEntities(couponRewardRecord, couponRewardRecord.size());

                rewardRecordList.addAll(couponRewardRecord);
            }
            //endregion 发券

        }
        //endregion

        if(!CollectionUtils.isEmpty(rewardRecordList)){
            var count = rewardRecordList.stream().filter(x -> x.getStatus() == 1).collect(Collectors.toList()).size();

            DFXTDInviteRecord entityOrder = dbOrder.CreateEntity();
            if(count == rewardRecordList.stream().count()){
                entityOrder.setRewardStatus(RewardStatusEnum.Success.getCode());
                //全部发放成功后，更新order表的pay_bonus_send_status为发放成功
                rewardSendTaskRepository.successTask(task.getId());
            }else if(count == 0){
                entityOrder.setRewardStatus(RewardStatusEnum.Fail.getCode());
            }else{
                entityOrder.setRewardStatus(RewardStatusEnum.PartialSuccess.getCode());
            }
            inviteRecordRepository.saveEntity(entityOrder);
        }

        response.code = CodeEnum.SUCCESS.getCode();
        response.data = true;
        return response;

    }
}
