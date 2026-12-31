package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.enums.jth.CouponRecordStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQSendCouponRequest;
import com.jd.mallcoo.custom.contract.request.jiaTingHui.ParkCouponUseRequest;
import com.jd.mallcoo.custom.contract.request.jiaTingHui.ReadingKeyRequest;
import com.jd.mallcoo.custom.contract.response.jiatinghui.TRDSendCouponRes;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.UseCouponInputModel;
import com.jd.mallcoo.custom.core.client.coupon.dto.UseCouponRequest;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.core.client.open.OpenServiceClient;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.GetUserRequest;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.OrderConciseOperateLogRepository;
import com.jd.mallcoo.custom.core.repository.mongo.jiatinghui.*;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.jiatinghui.JTHCouponStatusTask;
import com.jd.mallcoo.custom.pojo.mongo.custom.jiatinghui.JTHSendCouponRecord;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;


@Service
public class JiaTingHuiService extends ServiceBase {
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private ThirdApi trdApiClient;
    @Autowired
    private ClientCoupon clientCoupon;
    @Autowired
    private JTHCouponRecordRepository couponRecordRepository;
    @Autowired
    private OrderConciseOperateLogRepository operateLogRepository;
    @Autowired
    private JTHCouponStatusTaskRepository couponStatusTaskRepository;
    @Autowired
    private JTHCouponMappingConfigRepository couponMappingConfigRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;
    @Autowired
    private JTHPointsExchangeForReadingRepository exchangeForReadingRepository;



    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private MallClient mallClient;
    @Autowired
    private OpenServiceClient openServiceClient;

    //region 嘉亭荟 停车券 相关接口
    /**
     * 核销通知接口
     */
    public BizResult<Boolean> parkCouponUse(ParkCouponUseRequest request) {

        if (StringUtils.isEmpty(request.getCouponCode()) && StringUtils.isEmpty(request.getCouponRuleID()) && StringUtils.isEmpty(request.getUseTime()))
        {
            return BizResultUtil.fail(-1, "参数异常");
        }

        //查询券码，对应 券发放明细表，核销对应的猫酷券
        Criteria recordCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("RefRuleID").is(request.getCouponRuleID())
                .and("RefVCode").is(request.getCouponCode());
        var dbRecord = couponRecordRepository.queryOne(recordCriteria);
        if(dbRecord == null){
            //重复通知
            return BizResultUtil.fail(0, "未查询到对应券信息");
        }

        if(dbRecord.getStatus() == CouponRecordStatusEnum.USEING.getCode() || dbRecord.getStatus() == CouponRecordStatusEnum.USEED.getCode()){
            //非已发放状态
            return BizResultUtil.fail(0, "券已核销");
        }
        if(dbRecord.getStatus() != CouponRecordStatusEnum.SENDED.getCode()){
            //非已发放状态
            return BizResultUtil.fail(0, "券状态异常");
        }

        //更新记录 核销时间、核销车牌 、 记录状态
        JTHSendCouponRecord newRecord = dbRecord.CreateEntity();
        newRecord.setRefUseTime(request.getUseTime());
        newRecord.setStatus(CouponRecordStatusEnum.WAIT_USE.getCode());
        newRecord.setPlateNo(request.getPlateNo());
        couponRecordRepository.saveEntity(newRecord);

        //记录轮询任务
        JTHCouponStatusTask orderMsgTask = JTHCouponStatusTask.CreateEntity(JTHCouponStatusTask.class);
        orderMsgTask.setMallid(dbRecord.getMallid());
        orderMsgTask.setRecordNo(dbRecord.getRecordNo());
        orderMsgTask.setTaskType(2);
        orderMsgTask.setTaskStatus(0);
        orderMsgTask.setCount(0);
        LocalDateTime taskTime = LocalDateTime.now();
        orderMsgTask.setExpireTime(taskTime);
        couponStatusTaskRepository.saveEntity(orderMsgTask);

        var log = new ConciseOperateLog(dbRecord.getUserID(), "", LocalDateTime.now(),
                String.format("第三方券核销成功"));
        operateLogRepository.save(dbRecord.getMallid(), dbRecord.getRecordNo(), JTHSendCouponRecord.class.getName(), log);


        return BizResultUtil.success(true);
    }

    /**
     * 发券通知
     */
    public BizResult<Boolean> sendCoupon(MQSendCouponRequest request) {
        //校验券类型
        if(request.Type == 5){
            var notDeal =  redisTemplate.getLock("CustomMQSwitchJTH:"+request.MallID+"_"+request.VCode,request.VCode,1000*60*5L);
            if(!notDeal){
                return BizResultUtil.success(true);
            }
            //停车券
            //校验券ID，是否配置
            Criteria configCriteria = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("RuleID").is(request.CardVoucherRuleID).and("Status").is(1);
            var config = couponMappingConfigRepository.queryOne(configCriteria);
            if(config != null && StringUtils.isNotEmpty(config.getRefRuleID())){

                //校验是否重复通知
                Criteria recordCriteria = Criteria.where(DBConsts.MAll_ID).is(request.MallID).and("RuleID").is(request.CardVoucherRuleID).and("VCode").is(request.VCode);
                var dbRecord = couponRecordRepository.queryOne(recordCriteria);
                if(dbRecord != null){
                    //重复通知
                    return BizResultUtil.success(true);
                }

                JTHSendCouponRecord orderEntity = JTHSendCouponRecord.CreateEntity(JTHSendCouponRecord.class);
                var orderNo = autoIncrementedStringRepository.getNextCode("CR"+config.getMallid(), config.getMallid(), JTHSendCouponRecord.class.getName()
                        , "RecordNo", 0L, "00000000");
                orderEntity.setMallid(config.getMallid());
                orderEntity.setRecordNo(orderNo);
                orderEntity.setUserID(request.UserID);

                orderEntity.setRuleID(request.CardVoucherRuleID);
                orderEntity.setRuleNo(request.RuleNo);
                orderEntity.setName(request.Name);
                orderEntity.setvCode(request.VCode);

                orderEntity.setRefRuleID(config.getRefRuleID());
                orderEntity.setRefName(config.getRefName());

                orderEntity.setStatus(CouponRecordStatusEnum.WAIT_SEND.getCode());
                couponRecordRepository.saveEntity(orderEntity);

                JTHCouponStatusTask orderMsgTask = JTHCouponStatusTask.CreateEntity(JTHCouponStatusTask.class);
                orderMsgTask.setMallid(config.getMallid());
                orderMsgTask.setRecordNo(orderNo);
                orderMsgTask.setTaskType(1);
                orderMsgTask.setTaskStatus(0);
                orderMsgTask.setCount(0);
                LocalDateTime taskTime = LocalDateTime.now();
                orderMsgTask.setExpireTime(taskTime);
                couponStatusTaskRepository.saveEntity(orderMsgTask);


                var log = new ConciseOperateLog(orderEntity.getUserID(), "", LocalDateTime.now(),
                        String.format("猫酷发券券成功"));
                operateLogRepository.save(request.MallID, orderNo, JTHSendCouponRecord.class.getName(), log);


            }

        }

        return BizResultUtil.success(true);
    }

    /**
     * 券记录定时任务
     * 发券
     * 核销
     */
    public BizResult couponRecordTaskJob() {

        CompletableFuture.runAsync(()->{

            LocalDateTime nowTime = LocalDateTime.now();
            Criteria recordTaskWhere = Criteria.where("TaskStatus").is(0);
            recordTaskWhere.orOperator(Criteria.where("Count").is(0), Criteria.where("Count").gt(0).lt(3).and("ExpireTime").lte(nowTime));
            Query recordQuery = new Query(recordTaskWhere);
            recordQuery.with(Sort.by(Sort.Direction.ASC, DBConsts.ID));
            recordQuery.limit(20);
            var taskList = couponStatusTaskRepository.query(recordQuery);
            if(!CollectionUtils.isEmpty(taskList)){
                //更新 次数、下次执行时间、任务状态
                var taskIDList = taskList.stream().map(JTHCouponStatusTask::getId).collect(Collectors.toList());
                if(!CollectionUtils.isEmpty(taskIDList)){
                    couponStatusTaskRepository.updateTaskStatus(taskIDList);
                }

                for (JTHCouponStatusTask taskInfo : taskList) {
                    try {
                        Criteria recordWhere = Criteria.where(DBConsts.MAll_ID).is(taskInfo.getMallid()).and("RecordNo").is(taskInfo.getRecordNo());
                        JTHSendCouponRecord recordInfo = couponRecordRepository.queryOne(recordWhere);
                        if(recordInfo != null){
                            if(recordInfo.getStatus() == CouponRecordStatusEnum.WAIT_SEND.getCode()){
                                //待发放，发放第三方券
                                JTHSendCouponRecord dbRecord = recordInfo.CreateEntity();
                                dbRecord.setStatus(CouponRecordStatusEnum.SENDING.getCode());
                                couponRecordRepository.saveEntity(dbRecord);

                                var userData = clientUser.getUser(new GetUserRequest(recordInfo.getMallid(), null, recordInfo.getUserID()));
                                String errorMsg = StringUtils.isNotEmpty(userData.getMessage()) ? userData.getMessage() :  "";

                                if (userData.getCode() == 1 && userData.getData() != null && StringUtils.isNotEmpty(userData.getData().Mobile)) {

                                    JTHSendCouponRecord finalRecordInfo = recordInfo;
                                    var queryRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                                        setMallID(taskInfo.getMallid());
                                        setMethod("SendCoupon");
                                        setArgs(new ArrayList<>() {{
                                            add(finalRecordInfo.getRefRuleID());
                                            add(userData.getData().Mobile);
                                            add(recordInfo.getvCode());
                                        }});
                                    }});

                                    errorMsg = StringUtils.isNotEmpty(queryRes.getMessage()) ? queryRes.getMessage() :  "";

                                    if(queryRes.getCode() == 1 && queryRes.getData() != null){

                                        var queryResData = queryRes.getFormatData(TRDSendCouponRes.class);
                                        if(queryResData != null && queryResData.getData() != null){
                                            dbRecord = finalRecordInfo.CreateEntity();
                                            dbRecord.setStatus(CouponRecordStatusEnum.SENDED.getCode());
                                            dbRecord.setMobile(userData.getData().getMobile());
                                            dbRecord.setRefVCode(queryResData.getData().getCouponNo());
                                            dbRecord.setCouponTimeType(queryResData.getData().getCouponTimeType());
                                            dbRecord.setCouponTimeEnd(queryResData.getData().getCouponTimeStart());
                                            dbRecord.setCouponTimeEnd(queryResData.getData().getCouponTimeEnd());
                                            couponRecordRepository.saveEntity(dbRecord);

                                            var log = new ConciseOperateLog(recordInfo.getUserID(), userData.getData().Mobile, LocalDateTime.now(),
                                                    String.format("发放第三方券成功: %s", errorMsg));
                                            operateLogRepository.save(recordInfo.getMallid(), recordInfo.getRecordNo(), JTHSendCouponRecord.class.getName(), log);

                                            //发放成功
//                                      JTHCouponStatusTask dbTask = taskInfo.CreateEntity();
//                                      dbTask.setTaskStatus(2);
//                                      couponStatusTaskRepository.saveEntity(dbTask);
                                            couponStatusTaskRepository.successTask(taskInfo.getId());

                                            continue;

                                        }

                                    }

                                }

                                dbRecord = recordInfo.CreateEntity();
                                dbRecord.setStatus(CouponRecordStatusEnum.WAIT_SEND.getCode());
                                couponRecordRepository.saveEntity(dbRecord);

                                //发放失败，待执行
                                JTHCouponStatusTask dbTask = taskInfo.CreateEntity();
                                dbTask.setTaskStatus(0);
                                couponStatusTaskRepository.saveEntity(dbTask);

                                var log = new ConciseOperateLog(recordInfo.getUserID(), "", LocalDateTime.now(),
                                        String.format("发放第三方券失败: %s", errorMsg));
                                operateLogRepository.save(recordInfo.getMallid(), recordInfo.getRecordNo(), JTHSendCouponRecord.class.getName(), log);


                            }else if(recordInfo.getStatus() == CouponRecordStatusEnum.WAIT_USE.getCode()){
                                //待核销，核销猫酷券
                                JTHSendCouponRecord dbRecord = recordInfo.CreateEntity();
                                dbRecord.setStatus(CouponRecordStatusEnum.USEING.getCode());
                                couponRecordRepository.saveEntity(dbRecord);

                                var mall_res = mallClient.GetMallInfo(new GetMallInfoRequest(recordInfo.getMallid()));
                                String errorMsg = StringUtils.isNotEmpty(mall_res.getMessage()) ? mall_res.getMessage() :  "";

                                if (mall_res.getCode() == 1){

                                    UseCouponRequest useCouponRequest = new UseCouponRequest();
                                    useCouponRequest.MallID = recordInfo.getMallid();
                                    useCouponRequest.MallName = mall_res.getData().MallName;
                                    useCouponRequest.UseShopID = 0L;
                                    useCouponRequest.UseShopName = null;
                                    useCouponRequest.IsAllSuccess = true;
                                    useCouponRequest.ChangeChannel = 6;//通过开放平台核销
                                    useCouponRequest.ChangePlatform = 2;
                                    List<UseCouponInputModel> useInfoList = new ArrayList<>();
                                    var useInfo = new UseCouponInputModel();
                                    useInfo.VCode = recordInfo.getvCode();
                                    useInfoList.add(useInfo);

                                    useCouponRequest.UseInfoList = useInfoList;
                                    useCouponRequest.OperatorID = recordInfo.getUserID();
                                    useCouponRequest.OperatorName = "嘉亭荟-停车券-核销";
                                    useCouponRequest.OrderNo = recordInfo.getRecordNo();//记录编号

                                    var useRes= clientCoupon.UseCoupon(useCouponRequest);
                                    errorMsg = StringUtils.isNotEmpty(useRes.getMessage()) ? useRes.getMessage() :  "";

                                    if (useRes.getCode() == 1)
                                    { //核销成功
                                        dbRecord = recordInfo.CreateEntity();
                                        dbRecord.setStatus(CouponRecordStatusEnum.USEED.getCode());
                                        dbRecord.setUseTime(LocalDateTime.now());
                                        couponRecordRepository.saveEntity(dbRecord);

                                        var log = new ConciseOperateLog(recordInfo.getUserID(), recordInfo.getMobile(), LocalDateTime.now(),
                                                String.format("券核销成功"));
                                        operateLogRepository.save(recordInfo.getMallid(), recordInfo.getRecordNo(), JTHSendCouponRecord.class.getName(), log);

                                        //  核销成功
//                                    JTHCouponStatusTask dbTask = taskInfo.CreateEntity();
//                                    dbTask.setTaskStatus(2);
//                                    couponStatusTaskRepository.saveEntity(dbTask);
                                        couponStatusTaskRepository.successTask(taskInfo.getId());

                                        continue;
                                    }

                                }



                                var log = new ConciseOperateLog(recordInfo.getUserID(), recordInfo.getMobile(), LocalDateTime.now(),
                                        String.format("券核销失败：%s", errorMsg));
                                operateLogRepository.save(recordInfo.getMallid(), recordInfo.getRecordNo(), JTHSendCouponRecord.class.getName(), log);

                                dbRecord = recordInfo.CreateEntity();
                                dbRecord.setStatus(CouponRecordStatusEnum.FAIL_USE.getCode());
                                couponRecordRepository.saveEntity(dbRecord);

                                //核销失败，不处理 重试
                                JTHCouponStatusTask dbTask = taskInfo.CreateEntity();
                                dbTask.setTaskStatus(2);
                                couponStatusTaskRepository.saveEntity(dbTask);

                            }
                        }
                    }catch (Exception exception){

                    }
                }
            }

        });

        return BizResultUtil.success();
    }
    //endregion

    //region 嘉亭荟 品读接口
    /**
     * 品读
     */
    public String read(BaseUserIdRequest request) {
        //查询会员信息
        var mallCardInfo = getMallcard(request, true);

        //获取品读码
        var trdRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("ReadingKey");
            setArgs(new ArrayList<>() {{
                add(mallCardInfo.getCardNo());
            }});
        }});
        if (trdRes.getCode() != 1 || trdRes.getData() == null){
            throw new BizException(trdRes.getCode(), trdRes.getMessage());
        }

        return trdRes.getData();

    }

    /**
     * 捐书
     */
    public Boolean donateBook(ReadingKeyRequest request) {

        if(StringUtils.isEmpty(request.getReservationDate())){
            throw new BizException(0, "参数异常");
        }
        //查询会员信息
        var mallCardInfo = getMallcard(request, true);

        //获取品读码
        var trdRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("ReserveDonateBook");
            setArgs(new ArrayList<>() {{
                add(mallCardInfo.getCardNo());
                add(request.getReservationDate());
            }});
        }});
        if (trdRes.getCode() != 1 || trdRes.getData() == null){
            throw new BizException(trdRes.getCode(), trdRes.getMessage());
        }
        return true;
    }
    //endregion




}
