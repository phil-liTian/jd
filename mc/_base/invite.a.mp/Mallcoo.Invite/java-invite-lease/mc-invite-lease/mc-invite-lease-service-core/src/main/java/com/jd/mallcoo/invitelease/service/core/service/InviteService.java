package com.jd.mallcoo.invitelease.service.core.service;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.invitelease.common.enums.*;
import com.jd.mallcoo.invitelease.common.utils.DateTimeUtil;
import com.jd.mallcoo.invitelease.common.utils.RedisUtils;
import com.jd.mallcoo.invitelease.pojo.mongo.invite.*;
import com.jd.mallcoo.invitelease.service.contract.request.StudentInvitSuccessRequest;
import com.jd.mallcoo.invitelease.service.contract.response.ResponseModel;
import com.jd.mallcoo.invitelease.service.contract.response.RewardResult;
import com.jd.mallcoo.invitelease.service.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.invitelease.service.core.client.coupon.dto.SendCouponRequest;
import com.jd.mallcoo.invitelease.service.core.client.coupon.dto.SendCouponUserInfo;
import com.jd.mallcoo.invitelease.service.core.client.game.ClientFun;
import com.jd.mallcoo.invitelease.service.core.client.game.ClientLottery;
import com.jd.mallcoo.invitelease.service.core.client.game.dto.AddUserChanceParam;
import com.jd.mallcoo.invitelease.service.core.client.game.dto.SendUserChance;
import com.jd.mallcoo.invitelease.service.core.client.game.dto.SendUserChanceItem;
import com.jd.mallcoo.invitelease.service.core.client.game.dto.UserAddChanceParam;
import com.jd.mallcoo.invitelease.service.core.client.mangzeng.ClientIncentive;
import com.jd.mallcoo.invitelease.service.core.client.mangzeng.dto.ChannelType;
import com.jd.mallcoo.invitelease.service.core.client.mangzeng.dto.SendChanceEntity;
import com.jd.mallcoo.invitelease.service.core.client.mangzeng.dto.SendChanceRequest;
import com.jd.mallcoo.invitelease.service.core.client.msg2.MessageCenterClient;
import com.jd.mallcoo.invitelease.service.core.client.msg2.dto.OrderCollection;
import com.jd.mallcoo.invitelease.service.core.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.invitelease.service.core.client.msg2.dto.UserAuth;
import com.jd.mallcoo.invitelease.service.core.client.tuan.ClientTuan;
import com.jd.mallcoo.invitelease.service.core.client.tuan.dto.AddUserBuyChanceRequest;
import com.jd.mallcoo.invitelease.service.core.client.user.ClientUser;
import com.jd.mallcoo.invitelease.service.core.client.user.dto.BonusPostRequest;
import com.jd.mallcoo.invitelease.service.core.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.invitelease.service.core.client.user.dto.GetUserRequest;
import com.jd.mallcoo.invitelease.service.core.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.invitelease.service.core.repository.mongo.invite.*;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.CollectionUtils;
import com.jd.mallcoo.invitelease.service.contract.request.InviteSuccessRequest;

import java.util.*;
import java.util.concurrent.CompletableFuture;

import java.time.LocalDateTime;
import java.util.stream.Collectors;

/**
 * 邀请服务实现类
 */
@Service
public class InviteService {

    private static final Logger logger = LoggerFactory.getLogger(InviteService.class);

    @Autowired
    private ClientUser mcClientUserService;
    @Autowired
    private ClientCoupon clientCoupon;
    @Autowired
    private ClientLottery clientLottery;
    @Autowired
    private ClientFun clientFun;
    @Autowired
    private ClientTuan clientTuan;
    @Autowired
    private ClientIncentive clientIncentive;
    @Autowired
    private MessageCenterClient messageCenterClient;

    @Autowired
    private RedisUtils redisLockService;

    @Autowired
    private AutoIncrementedRepository autoIncrementedRepo;
    @Autowired
    private InvitingLogRepository invitingLogRepo;
    @Autowired
    private InvitingActivityRepository invitingActivityRepo;
    @Autowired
    private InvitingRecordRepository invitingRecordRepo;
    @Autowired
    private InvitingRewardLogRepository invitingRewardLogRepo;
    @Autowired
    private InvitingRewardRecordRepository invitingRewardRecordRepository;
    @Autowired
    private InvitingAuthApplyIDRepository authApplyIDRepository;


    //region 学生邀新 成功
    /**
     * 学生邀新成功
     * 对应.NET方法：StudentInviteSuccess
     *
     * @param request 学生邀请成功请求
     * @return 响应结果
     */
    public ResponseModel<String> studentInviteSuccess(StudentInvitSuccessRequest request) {

        try {
            // 1. 验证请求参数
            if (request.getMallId() == null) {
                return ResponseModel.error("商场ID不能为空");
            }
            if (request.getInvitedUID() == null || request.getInvitedUID() == 0) {
                return ResponseModel.error("无邀请");
            }
            if (request.getUID() == null || request.getUID() == 0) {
                return ResponseModel.error("用户ID不能为空");
            }

            // 2. 查询邀新活动
            InvitingActivity invitingActivity = invitingActivityRepo.findByMallIdAndStatusAndActivityTypeAndTimeRange(
                    request.getMallId(), InviteStatus.ON_LINE.getCode(), InviteActivityType.STUDENT_INVITE.getCode(), LocalDateTime.now());
            if (invitingActivity == null) {
                return ResponseModel.error("当前商场没有有效的邀新活动");
            }

            // 3. 检查被邀请用户是否已存在邀请记录
            boolean existsRecord = invitingRecordRepo.existsByMallIdAndBeInviteUIDAndInviteType(
                    request.getMallId(),
                    request.getUID(), // 注意这里是被邀请用户的UID
                    InviteRecordType.STUDENT_INVITE.getCode()
            );

            if (existsRecord) {
                // 创建邀请日志记录
                InvitingLog log = new InvitingLog();
                log.setBeInviteUID(request.getUID());
                log.setCreateTime(LocalDateTime.now());
                log.setInviteUID(request.getInvitedUID());
                log.setInviteTime(request.getApplyTime());
                log.setMallId(request.getMallId());
                log.setMsg("用户" + request.getUID() + "已存在邀请记录");
                // 插入日志记录
                invitingLogRepo.insert(log);
                // 返回错误响应
                return ResponseModel.error("用户" + request.getUID() + "已存在邀请记录");
            }


            // 查询邀请人卡信息
            var inviteCardRes = mcClientUserService.getMallCard(new GetMallCardRequest(
                    request.getMallId(),
                    request.getInvitedUID()
            ));

            // 查询邀请人信息
            var inviteUser = mcClientUserService.getUser(new GetUserRequest(
                    request.getMallId(),
                    "",
                    request.getInvitedUID()
            ));

            if (inviteCardRes.getCode() != 1 || inviteUser.getCode() != 1) {
                // 创建邀请日志记录
                InvitingLog log = new InvitingLog();
                log.setActivityId(invitingActivity.getId());
                log.setActivityName(invitingActivity.getName());
                log.setBeInviteUID(request.getUID());
                log.setCreateTime(LocalDateTime.now());
                log.setInviteUID(request.getInvitedUID());
                log.setInviteTime(request.getApplyTime());
                log.setMallId(request.getMallId());
                log.setMsg("邀请会员不存在," + inviteCardRes.getMessage());
                // 插入日志记录
                invitingLogRepo.insert(log);
                // 返回错误响应
                return ResponseModel.error("邀请会员不存在," + inviteCardRes.getMessage());
            }

            // 查询被邀请人信息
            var beInviteUser = mcClientUserService.getUser(new GetUserRequest(
                    request.getMallId(),
                    "",
                    request.getUID()
            ));

            if (beInviteUser.getCode() != 1) {
                // 创建邀请日志记录
                InvitingLog log = new InvitingLog();
                log.setActivityId(invitingActivity.getId());
                log.setActivityName(invitingActivity.getName());
                log.setBeInviteUID(request.getUID());
                log.setCreateTime(LocalDateTime.now());
                log.setInviteUID(request.getInvitedUID());
                log.setInviteTime(request.getApplyTime());
                log.setMallId(request.getMallId());
                log.setMsg("被邀请用户不存在," + inviteCardRes.getMessage());
                // 插入日志记录
                invitingLogRepo.insert(log);
                // 返回错误响应
                return ResponseModel.error("被邀请用户不存在," + inviteCardRes.getMessage());
            }


            // 4. 使用Redis分布式锁确保并发安全
            String redisLock_InviteRewardSyncByMQNotify = "StudentInviteReward_" + request.getMallId() + "_" + invitingActivity.getId() + "_" + request.getUID();


            // 6. 创建邀请记录
            InvitingRecord inviteRecord = new InvitingRecord();
            inviteRecord.setMallId(request.getMallId());
            inviteRecord.setActivityId(invitingActivity.getId());
            inviteRecord.setActivityNo(invitingActivity.getActivityNo());
            inviteRecord.setActivityName(invitingActivity.getName());
            inviteRecord.setInviteType(InviteRecordType.STUDENT_INVITE.getCode());

            inviteRecord.setBeInviteUID(request.getUID());
            inviteRecord.setBeInviteName(StringUtils.isNotBlank(beInviteUser.getData().getUserName()) ? beInviteUser.getData().getUserName() : beInviteUser.getData().getNickName());
            inviteRecord.setBeInviteMobile(beInviteUser.getData().getMobile());

            inviteRecord.setInviteUID(request.getInvitedUID());
            inviteRecord.setInviteName(StringUtils.isNotBlank(inviteUser.getData().getUserName()) ? inviteUser.getData().getUserName() : inviteUser.getData().getNickName());
            inviteRecord.setInviteMobile(inviteUser.getData().getMobile());
            inviteRecord.setInviteCardNo(inviteCardRes.getData().getCardNo());

            inviteRecord.setInviteTime(request.getApplyTime());

            inviteRecord.setRecordStatus(InvitingRecordStatus.INVITE_SUCCESS.getCode());
            inviteRecord.setRewardStatus(RewardStatus.NOT_REWARD.getCode());
            inviteRecord.setBeRewardStatus(RewardStatus.WAIT_REWARD.getCode());

            // 生成邀请编号
            String inviteNo = autoIncrementedRepo.getNextCode(request.getMallId().toString(), 0L, "InvitingRecord", "InviteNo", 10000001L, null);
            inviteRecord.setInviteNo(inviteNo);


            try {
                // 1. 获取分布式锁
                Boolean lockValue = redisLockService.getLock(redisLock_InviteRewardSyncByMQNotify, "1", 5000L);
                if (!lockValue) {
                    return ResponseModel.error("用户" + request.getUID() + "已存在邀请记录");
                }

                // 2. 检查被邀请用户是否已存在邀请记录
                boolean existsInviteRecord = invitingRecordRepo.existsByMallIdAndInviteUIDAndBeInviteUIDAndInviteType(
                        request.getMallId(),
                        request.getInvitedUID(),
                        request.getUID(), // 注意这里是被邀请用户的UID
                        InviteRecordType.STUDENT_INVITE.getCode()
                );

                if (existsInviteRecord) {
                    return ResponseModel.error("用户" + request.getUID() + "已存在邀请记录");
                }

                // 7. 保存邀请记录
                inviteRecord = invitingRecordRepo.saveInsert(inviteRecord);

                // 8、被邀请人发放奖励
                if (invitingActivity.isHasRewardBonusFriends() || invitingActivity.isRewardCouponFriends()
                        || invitingActivity.isRewardGameFriends() || invitingActivity.isRewardTuanFriends()
                        || invitingActivity.isRewardManZengFriends()) {

                    // 被邀请人发放奖励
                    // 异步发奖励
                    InvitingRecord finalInviteRecord = inviteRecord;
                    CompletableFuture.runAsync(() -> {
                        try {
                            beInviteSendRewardAndSaveToRewardRecord(finalInviteRecord, invitingActivity);
                        } catch (Exception e) {
                            // 记录异步任务异常
                            logger.error("异步发放被邀请人奖励失败", e);
                        }
                    });
                }

                // 9. 处理奖励规则
                var result = processRewardRules(request, invitingActivity, inviteRecord);

                return result;

            } catch (Exception e) {
                logger.error("studentInviteSuccess：获取分布式锁失败", e);
                return ResponseModel.error("邀新处理失败：" + e.getMessage());

            } finally {
                // 释放分布式锁
                redisLockService.releaseLock(redisLock_InviteRewardSyncByMQNotify);
            }


        } catch (Exception e) {
            // 记录异常日志
            logger.error("学生邀新成功处理异常", e);
            return ResponseModel.error("邀新处理失败：" + e.getMessage());
        }

    }


    /**
     * 处理奖励规则
     * 对应.NET方法：ProcessRewardRules
     *
     * @param request 学生邀请成功请求
     * @param invitingActivity 邀新活动
     * @param inviteRecord 邀请记录
     */
    private ResponseModel<String> processRewardRules(StudentInvitSuccessRequest request, InvitingActivity invitingActivity, InvitingRecord inviteRecord) {
        // 获取活动奖励规则列表
        List<InviteRewardRule> rewardRules = invitingActivity.getInviteRewardRuleList();
        if (rewardRules == null || rewardRules.isEmpty()) {
            return ResponseModel.error("未配置阶梯奖励");
        }

        InviteRewardRule inviteRewardRule = null;

        // 查询邀请用户的邀请记录数量
        // 5. 查询当前总共邀请数量
        long totalInviteCount = invitingRecordRepo.countByMallIdAndActivityIdAndInviteUID(
                request.getMallId(),
                invitingActivity.getId(),
                request.getInvitedUID()
        );

        // 处理每个奖励规则
        for (InviteRewardRule rewardRule : rewardRules) {
            if (rewardRule == null) {
                continue;
            }
            long rewardLogCount = 0;
            //计算当前邀请次数，可执行奖励规则，有可能多次触发发放奖励
            var invitingCount = totalInviteCount % rewardRule.getInvitingCount();
            InvitingRewardLog invitingRewardLog = null;


            // 使用Redis锁处理每个奖励规则
            String ruleLockKey = "InviteRewardRule_" + request.getMallId() + "_" + invitingActivity.getId() + "_" + request.getInvitedUID() + "_" + rewardRule.getInviteRewardRuleNo();

            try {
                // 1. 获取分布式锁
                Boolean lockValue = redisLockService.getLock(ruleLockKey, "1", 3000L);
                if (!lockValue) {
                    logger.error("InviteSuccess_processRewardRules：获取分布式锁失败");
                    continue;
                }

                // 查询当前规则已奖励次数
                rewardLogCount = invitingRewardLogRepo.countByMallIdAndInviteUidAndActivityIdAndIsRewardAndInviteRewardRuleNo(
                        request.getMallId(),
                        request.getInvitedUID(),
                        invitingActivity.getId(),
                        true,
                        rewardRule.getInviteRewardRuleNo()
                );

                // 检查是否达到奖励条件
                if (invitingCount == 0 && rewardLogCount < rewardRule.getRewardUpperLimit()) {
                    //当前规则，达到发放奖励标准, 发放奖励 // 默认创建 已奖励邀新记录日志
                    invitingRewardLog = invitingRewardLogRepo.findOneAndUpdateOrCreate(request.getMallId(),
                            request.getInvitedUID(), invitingActivity.getId(), invitingActivity.getName(), true, rewardRule.getInviteRewardRuleNo(), inviteRecord.getInviteMobile(),
                            rewardRule.getInvitingCount(), inviteRecord.getId());

                    inviteRewardRule = rewardRule;

                    inviteRecord.setInvitingRewardLogId(invitingRewardLog.getId());
                    inviteRecord.setInviteRewardRuleNo(rewardRule.getInviteRewardRuleNo());

                    //同一邀请记录多次奖励 不重复重置 奖励状态；
                    if (inviteRecord.getRewardStatus() == RewardStatus.NOT_REWARD.getCode())
                    {
                        inviteRecord.setRewardStatus(RewardStatus.WAIT_REWARD.getCode());
                    }
                    //获取最新记录 ID
                    inviteRecord = invitingRecordRepo.findOneAndUpdateOrCreate(inviteRecord);

                    //邀请人 发放奖励
                    //异步发奖励
                    InvitingRecord finalInviteRecord = inviteRecord;
                    InvitingRewardLog finalInvitingRewardLog = invitingRewardLog;
                    InviteRewardRule finalInviteRewardRule = inviteRewardRule;
                    CompletableFuture.runAsync(() -> {

                        inviteSendRewardAndSaveToRewardRecord(finalInviteRecord, invitingActivity, finalInvitingRewardLog, finalInviteRewardRule);

                    });
                }


            } catch (Exception e) {
                logger.error("InviteSuccess_processRewardRules：获取分布式锁失败", e);
            } finally {
                // 释放分布式锁
                redisLockService.releaseLock(ruleLockKey);
            }

        }

        if (inviteRewardRule == null)
        {//没有可用奖励规则
            // 创建邀请日志记录
            InvitingLog log = new InvitingLog();
            log.setActivityId(invitingActivity.getId());
            log.setActivityName(invitingActivity.getName());
            log.setBeInviteUID(request.getUID());
            log.setCreateTime(LocalDateTime.now());
            log.setInviteUID(request.getInvitedUID());
            log.setInviteTime(request.getApplyTime());
            log.setMallId(request.getMallId());
            log.setMsg("未符合活动《" + invitingActivity.getName() + "》要求的奖励规则");
            // 插入日志记录
            invitingLogRepo.insert(log);
            // 返回错误响应
            return ResponseModel.error(log.getMsg());
        }

        return ResponseModel.success("success");
    }
    //endregion


    //region 被邀请人发放奖励并保存到奖励记录
    /**
     * 被邀请人发放奖励并保存到奖励记录
     * @param record 邀请记录
     * @param activity 邀请活动
     */
    public void beInviteSendRewardAndSaveToRewardRecord(InvitingRecord record, InvitingActivity activity) {

        try {
            List<RewardLog> rewardLogList = new ArrayList<>();
            List<CompletableFuture<RewardResult<List<RewardLog>>>> rewardFutures = new ArrayList<>();

            // 根据活动奖励类型异步执行相应的奖励发放
            if (activity.isHasRewardBonusFriends()) {
                rewardFutures.add(rewardBonusFriends(record, activity));
            }
            if (activity.isRewardCouponFriends()) {
                rewardFutures.add(rewardCouponFriends(record, activity));
            }
            if (activity.isRewardGameFriends()) {
                rewardFutures.add(rewardGamesFriends(record, activity));
            }
            if (activity.isRewardTuanFriends()) {
                rewardFutures.add(rewardTuanFriends(record, activity));
            }
            if (activity.isRewardManZengFriends()) {
                rewardFutures.add(rewardManZengFriends(record, activity));
            }

            // 等待所有奖励发放完成
            CompletableFuture<Void> allRewards = CompletableFuture.allOf(
                    rewardFutures.toArray(new CompletableFuture[0])
            );

            // 收集所有奖励日志，并按奖励类型处理
            Map<RewardType, List<RewardLog>> rewardLogsByType = new HashMap<>();

            allRewards.thenRun(() -> {
                for (CompletableFuture<RewardResult<List<RewardLog>>> future : rewardFutures) {
                    try {
                        RewardResult<List<RewardLog>> result = future.get();

                        rewardLogList.addAll(result.getResult());

                        if (result.isSuccess()) {
                            // 奖励发放成功，记录到奖励记录表
                            // 发放积分奖励
                            if(result.getRewardType() == RewardType.BONUS.getCode()){
                                InvitingRewardRecord rewardRecord = new InvitingRewardRecord();
                                rewardRecord.setIsBeInviteRecord(true);
                                rewardRecord.setMallId(record.getMallId());
                                rewardRecord.setInviteNo(record.getInviteNo());
                                rewardRecord.setUid(record.getBeInviteUID()); // 被邀请人UID
                                rewardRecord.setActivityId(record.getActivityId());
                                rewardRecord.setType(RewardType.BONUS.getCode());
                                rewardRecord.setName("积分");
                                rewardRecord.setRewardBonus(activity.getRewardBonusFriends());
                                rewardRecord.setRewardTime(LocalDateTime.now());

                                invitingRewardRecordRepository.insert(rewardRecord);

                            }

                            // 发放优惠券奖励
                            if (result.getRewardType() == RewardType.COUPON.getCode()) {
                                for (RewardedCoupon item : record.getRewardCouponListFriends()) {
                                    if (item.getCouponList() != null) {
                                        for (Coupon coupon : item.getCouponList()) {
                                            InvitingRewardRecord couponRecord = new InvitingRewardRecord();
                                            couponRecord.setIsBeInviteRecord(true);
                                            couponRecord.setMallId(record.getMallId());
                                            couponRecord.setInviteNo(record.getInviteNo());
                                            couponRecord.setUid(record.getBeInviteUID());
                                            couponRecord.setActivityId(record.getActivityId());
                                            couponRecord.setType(RewardType.COUPON.getCode());
                                            couponRecord.setName(item.getName());
                                            couponRecord.setPutId(item.getPutId());
                                            couponRecord.setRuleId(item.getRuleId());
                                            couponRecord.setvCode(coupon.getvCode());
                                            couponRecord.setEnableTime(coupon.getEnableTime());
                                            couponRecord.setExpiredTime(coupon.getExpiredTime());
                                            couponRecord.setCount(1);
                                            couponRecord.setRewardTime(LocalDateTime.now());

                                            invitingRewardRecordRepository.insert(couponRecord);
                                        }
                                    }
                                }
                            }

                            // 发放游戏机会奖励
                            if (result.getRewardType() == RewardType.GAME.getCode()) {
                                for (RewardedGame item : record.getRewardGameListFriends()) {
                                    InvitingRewardRecord gameRecord = new InvitingRewardRecord();
                                    gameRecord.setIsBeInviteRecord(true);
                                    gameRecord.setMallId(record.getMallId());
                                    gameRecord.setInviteNo(record.getInviteNo());
                                    gameRecord.setUid(record.getBeInviteUID());
                                    gameRecord.setActivityId(record.getActivityId());
                                    gameRecord.setType(RewardType.GAME.getCode());
                                    gameRecord.setItemId(item.getId());
                                    gameRecord.setName(item.getName());
                                    gameRecord.setEnableTime(item.getEnableTime());
                                    gameRecord.setExpiredTime(item.getExpiredTime());
                                    gameRecord.setCount(item.getCount());
                                    gameRecord.setRewardTime(LocalDateTime.now());

                                    // 处理URL赋值逻辑
                                    String url = activity.getRewardGameListFriends().stream()
                                            .filter(x -> Objects.equals(x.getId(), item.getId()))
                                            .findFirst()
                                            .map(RewardGame::getUrl)
                                            .orElse(null);
                                    gameRecord.setUrl(url);

                                    invitingRewardRecordRepository.insert(gameRecord);
                                }
                            }

                            // 发放团购奖励
                            if (result.getRewardType() == RewardType.TUAN.getCode()) {
                                for (RewardedTuan item : record.getRewardTuanListFriends()) {
                                    InvitingRewardRecord tuanRecord = new InvitingRewardRecord();
                                    tuanRecord.setIsBeInviteRecord(true);
                                    tuanRecord.setMallId(record.getMallId());
                                    tuanRecord.setInviteNo(record.getInviteNo());
                                    tuanRecord.setUid(record.getBeInviteUID());
                                    tuanRecord.setActivityId(record.getActivityId());
                                    tuanRecord.setType(RewardType.TUAN.getCode());
                                    tuanRecord.setItemId(item.getId());
                                    tuanRecord.setName(item.getName());
                                    tuanRecord.setCount(item.getCount());
                                    tuanRecord.setRewardTime(LocalDateTime.now());

                                    invitingRewardRecordRepository.insert(tuanRecord);
                                }

                            }

                            // 发放满赠奖励
                            if (result.getRewardType() == RewardType.MANZENG.getCode()) {
                                for (RewardedManZeng item : record.getRewardManZengListFriends()) {
                                    InvitingRewardRecord manZengRecord = new InvitingRewardRecord();
                                    manZengRecord.setIsBeInviteRecord(true);
                                    manZengRecord.setMallId(record.getMallId());
                                    manZengRecord.setInviteNo(record.getInviteNo());
                                    manZengRecord.setUid(record.getBeInviteUID());
                                    manZengRecord.setActivityId(record.getActivityId());
                                    manZengRecord.setType(RewardType.MANZENG.getCode());
                                    manZengRecord.setItemId(item.getIbrId().longValue());
                                    manZengRecord.setName(item.getIbrName());
                                    manZengRecord.setCount(1);
                                    manZengRecord.setRewardTime(LocalDateTime.now());

                                    invitingRewardRecordRepository.insert(manZengRecord);
                                }
                            }



                        } else {
                            // 记录失败的奖励类型
                            logger.warn("奖励类型 {} 发放失败: {}",
                                    result.getRewardType(), result.getErrorMessage());
                        }
                    } catch (Exception e) {
                        logger.error("获取奖励结果失败", e);
                    }
                }
            }).get(); // 等待收集完成


            // 更新奖励状态
            if (rewardLogList.stream().allMatch(RewardLog::isSuccess)) {
                record.setBeRewardStatus(RewardStatus.SUCCESS.getCode());
            } else if (rewardLogList.stream().noneMatch(RewardLog::isSuccess)) {
                record.setBeRewardStatus(RewardStatus.FAIL.getCode());
            } else {
                record.setBeRewardStatus(RewardStatus.PARTIAL_SUCCESS.getCode());
            }

            // 更新邀请记录
            invitingRecordRepo.updateBeInviteRewardFields(record);

            // 发送被邀请人领奖励消息
            beInviteActivitySendMessage(
                    record.getMallId(),
                    record.getActivityId(),
                    record.getBeInviteUID(),
                    rewardLogList,
                    LocalDateTime.now()
            );

        } catch (Exception e) {
            logger.error("被邀请人发放奖励失败", e);
        }
    }


    /**
     * 被邀请人发放奖励 - 积分奖励
     */
    public CompletableFuture<RewardResult<List<RewardLog>>> rewardBonusFriends(InvitingRecord record, InvitingActivity activity) {
        return CompletableFuture.supplyAsync(() -> {
            List<RewardLog> rewardLogList = new ArrayList<>();
            try {
                // 调用用户服务API修改用户积分
                BonusPostRequest bonusRequest = new BonusPostRequest();
                bonusRequest.setBonus(activity.getRewardBonusFriends());
                bonusRequest.setBonusAction(2000);
                bonusRequest.setReason("受邀送积分");
                bonusRequest.setBonusTime(LocalDateTime.now());
                bonusRequest.setCreatorID(record.getInviteUID());
                bonusRequest.setMallID(record.getMallId());
                bonusRequest.setUserID(record.getBeInviteUID());
                bonusRequest.setRefID("BeInvite_" + record.getId());

                var modifyRes = mcClientUserService.ModifyVipBonus(bonusRequest);

                RewardLog rewardLog = new RewardLog();
                rewardLog.setCount(activity.getRewardBonusFriends());
                rewardLog.setName("积分");
                rewardLog.setRewardType(RewardType.BONUS.getCode());
                rewardLog.setSuccess(false);
                rewardLog.setErrorMsg(modifyRes.getMessage());

                if (modifyRes.getCode() == 1) {
                    rewardLog.setSuccess(true);

                    record.setHasRewardBonusFriends(true);
                    record.setRewardBonusFriends(activity.getRewardBonusFriends());

                    rewardLogList.add(rewardLog);
                    return new RewardResult<>(true, RewardType.BONUS.getCode(), rewardLogList);
                }
                logger.error("rewardBonusFriends:发放积分奖励失败: recordId={}, activityId={}, msg={}", record.getId(), activity.getId(), modifyRes.getMessage());
                rewardLogList.add(rewardLog);
                return new RewardResult<>(false, RewardType.BONUS.getCode(), rewardLogList);

            } catch (Exception e) {
                logger.error("rewardBonusFriends:发放积分奖励失败: recordId={}, activityId={}", record.getId(), activity.getId(), e);
                RewardLog rewardLog = new RewardLog();
                rewardLog.setCount(activity.getRewardBonusFriends());
                rewardLog.setName("积分");
                rewardLog.setRewardType(RewardType.BONUS.getCode());
                rewardLog.setSuccess(false);
                rewardLog.setErrorMsg("发放积分奖励异常: " + e.getMessage());
                rewardLogList.add(rewardLog);
                return new RewardResult<>(false, RewardType.BONUS.getCode(), rewardLogList);
            }
        });

    }

    /**
     * 被邀请人发放奖励 - 优惠券奖励
     */
    public CompletableFuture<RewardResult<List<RewardLog>>> rewardCouponFriends(InvitingRecord record, InvitingActivity activity) {
        return CompletableFuture.supplyAsync(() -> {
            List<RewardLog> rewardLogList = new ArrayList<>();
            List<RewardedCoupon> rewardedCouponListFriends = new ArrayList<>();

            try {
                for (PutInCoupon couponRule : activity.getCouponRuleListFriends()) {
                    int ruleIndex = activity.getCouponRuleListFriends().indexOf(couponRule);
                    RewardedCoupon rewardedCoupon = new RewardedCoupon();
                    rewardedCoupon.setCount(couponRule.getRewardCount());
                    rewardedCoupon.setName(couponRule.getName());
                    rewardedCoupon.setPutId(couponRule.getPutId());
                    rewardedCoupon.setRuleId(couponRule.getRuleId());

                    List<SendCouponUserInfo> userCouponList = new ArrayList<>();
                    for (int i = 0; i < couponRule.getRewardCount(); i++) {
                        SendCouponUserInfo userInfo = new SendCouponUserInfo();
                        userInfo.CardNo = record.getBeInviteCardNo();
                        userInfo.Mobile = record.getBeInviteMobile();
                        userInfo.PICMID = couponRule.getPutId();
                        userInfo.UserID = record.getBeInviteUID();
                        userInfo.UserName = record.getBeInviteName();
                        userInfo.TraceID = record.getId() + "-n-" + ruleIndex + "-" + i;
                        userInfo.BussinessID = record.getInviteNo();
                        userCouponList.add(userInfo);
                    }

                    SendCouponRequest sendParam = new SendCouponRequest();
                    sendParam.MallID = record.getMallId();
                    sendParam.ReceiveState = 1; //已领取
                    sendParam.ChangeChannel = 24; //邀新
                    sendParam.IsAllSuccess = true;
                    sendParam.ChangePlatform = 3;// ChangePlatform.WEIXIN;
                    sendParam.UserList = userCouponList;

                    var sendRes = clientCoupon.SendCoupon(sendParam);

                    RewardLog rewardLog = new RewardLog();
                    rewardLog.setCount(couponRule.getRewardCount());
                    rewardLog.setName(couponRule.getName());
                    rewardLog.setRewardType(RewardType.COUPON.getCode());
                    rewardLog.setSuccess(false);
                    rewardLog.setErrorMsg(sendRes.getMessage());

                    if (sendRes.getCode() == 1) {
                        rewardLog.setSuccess(true);

                        // 转换优惠券列表
                        List<Coupon> couponList = sendRes.getData().stream()
                                .map(e -> {
                                    Coupon coupon = new Coupon();
                                    coupon.setId(e.CVIID);
                                    coupon.setvCode(e.VCode);
                                    coupon.setEnableTime(e.EnableTime);
                                    coupon.setExpiredTime(e.OverdueTime);
                                    return coupon;
                                })
                                .collect(Collectors.toList());
                        rewardedCoupon.setCouponList(couponList);

                        // 减库存 邀新活动 扣减券库存
                        invitingActivityRepo.reduceCouponRuleRemainCount(activity.getId(), ruleIndex, couponRule.getRewardCount());
                    }

                    rewardLogList.add(rewardLog);
                    rewardedCouponListFriends.add(rewardedCoupon);
                }

                record.setIsRewardCouponFriends(true);
                record.setRewardCouponListFriends(rewardedCouponListFriends);


            } catch (Exception e) {
                logger.error("发放优惠券奖励失败: recordId={}, activityId={}", record.getId(), activity.getId(), e);
                RewardLog errorLog = new RewardLog();
                errorLog.setCount(0);
                errorLog.setName("券");
                errorLog.setRewardType(RewardType.COUPON.getCode());
                errorLog.setSuccess(false);
                errorLog.setErrorMsg("发放被邀请人券奖励异常: " + e.getMessage());
                rewardLogList.add(errorLog);
            }

            return new RewardResult<>(true, RewardType.COUPON.getCode(), rewardLogList);

        });
    }

    /**
     * 被邀请人发放奖励 - 游戏机会奖励
     */
    public CompletableFuture<RewardResult<List<RewardLog>>> rewardGamesFriends(InvitingRecord record, InvitingActivity activity) {
        return CompletableFuture.supplyAsync(() -> {
            List<RewardLog> rewardLogList = new ArrayList<>();
            List<RewardedGame> rewardedGameListFriends = new ArrayList<>();

            try {
                for (RewardGame game : activity.getRewardGameListFriends()) {
                    RewardedGame rewardedGame = new RewardedGame();
                    rewardedGame.setId(game.getId());
                    rewardedGame.setName(game.getName());
                    rewardedGame.setCount(game.getRewardCount());
                    rewardedGame.setEnableTime(game.geteStartTime());
                    rewardedGame.setExpiredTime(game.geteEndTime());

                    RewardLog rewardLog = new RewardLog();
                    rewardLog.setCount(game.getRewardCount());
                    rewardLog.setName(game.getName());
                    rewardLog.setRewardType(RewardType.GAME.getCode());
                    rewardLog.setSuccess(false);

                    if (game.getTypeId() == 0) {
                        // 传统抽奖
                        AddUserChanceParam lotteryParam = new AddUserChanceParam();
                        lotteryParam.setBiId(game.getId());
                        lotteryParam.setChanceType(6); // 赠送
                        lotteryParam.setCount(game.getRewardCount());
                        lotteryParam.setMallId(record.getMallId());
                        lotteryParam.setUserId(record.getBeInviteUID());

                        var lotteryRes = clientLottery.addUserChance(lotteryParam);
                        rewardLog.setErrorMsg(lotteryRes.getMessage());

                        if (lotteryRes.getCode() == 1) {
                            rewardLog.setSuccess(true);
                        }
                        rewardLogList.add(rewardLog);
                    } else {
                        // 新抽奖系统
                        UserAddChanceParam funParam = new UserAddChanceParam();

                        SendUserChance sendChance = new SendUserChance();

                        SendUserChanceItem chanceItem = new SendUserChanceItem();
                        chanceItem.setCount(game.getRewardCount());
                        chanceItem.setLotteryId(game.getId());
                        chanceItem.setLotteryType(game.getTypeId());

                        sendChance.setSendUserChanceItems(List.of(chanceItem));
                        sendChance.setUserId(record.getBeInviteUID());

                        funParam.setSendUserChances(List.of(sendChance));
                        funParam.setChannelBusinessId(activity.getActivityNo() + "_" + record.getBeInviteUID() + "_" +
                                activity.getRewardGameListFriends().indexOf(game) + "_friends");
                        funParam.setChannelBusinessName(activity.getName());
                        funParam.setChannelNo(25);
                        funParam.setMallId(record.getMallId());
                        funParam.setTracId(activity.getActivityNo() + "_" + record.getBeInviteUID() + "_" +
                                activity.getRewardGameListFriends().indexOf(game) + "_friends");

                        var funRes = clientFun.SendUserChance(funParam);

                        if (funRes.getCode() == 1) {
                            rewardLog.setSuccess(true);
                        }
                        rewardLogList.add(rewardLog);
                    }

                    rewardedGameListFriends.add(rewardedGame);
                }

                record.setIsRewardGameFriends(true);
                record.setRewardGameListFriends(rewardedGameListFriends);

            } catch (Exception e) {
                logger.error("rewardGamesFriends——发放游戏机会奖励失败: recordId={}, activityId={}", record.getId(), activity.getId(), e);
                RewardLog errorLog = new RewardLog();
                errorLog.setCount(0);
                errorLog.setName("抽奖机会");
                errorLog.setRewardType(RewardType.GAME.getCode());
                errorLog.setSuccess(false);
                errorLog.setErrorMsg("发放游戏机会奖励异常: " + e.getMessage());
                rewardLogList.add(errorLog);
            }

            return new RewardResult<>(true, RewardType.GAME.getCode(), rewardLogList);

        });
    }

    /**
     * 被邀请人发放奖励 - 团购奖励
     */
    public CompletableFuture<RewardResult<List<RewardLog>>> rewardTuanFriends(InvitingRecord record, InvitingActivity activity) {
        return CompletableFuture.supplyAsync(() -> {
            List<RewardLog> rewardLogList = new ArrayList<>();
            List<RewardedTuan> rewardedTuanListFriends = new ArrayList<>();

            try {
                for (Tuan tuan : activity.getRewardTuanListFriends()) {
                    AddUserBuyChanceRequest tuanRequest = new AddUserBuyChanceRequest();
                    tuanRequest.setActivityId(tuan.getId());
                    tuanRequest.setBusinessCode(activity.getActivityNo());
                    tuanRequest.setBusinessOrderId(activity.getActivityNo() + "_" + record.getBeInviteUID() + "_" +
                            activity.getRewardTuanListFriends().indexOf(tuan) + "_friends");
                    tuanRequest.setBusinessType(5);
                    tuanRequest.setCount(tuan.getCount());
                    tuanRequest.setMallId(record.getMallId());
                    tuanRequest.setUserId(record.getBeInviteUID());

                    var result = clientTuan.AddUserExtraBuyChance(tuanRequest);

                    RewardLog rewardLog = new RewardLog();
                    rewardLog.setCount(tuan.getCount());
                    rewardLog.setErrorMsg(result.getMessage());
                    rewardLog.setName(tuan.getName());
                    rewardLog.setRewardType(RewardType.TUAN.getCode());
                    rewardLog.setSuccess(result.getCode() == 1);
                    rewardLog.setErrorMsg(result.getCode() != 1 ? result.getMessage() : "");
                    rewardLogList.add(rewardLog);

                    RewardedTuan rewardedTuan = new RewardedTuan();
                    rewardedTuan.setGoodsNumber(tuan.getGoodsNumber());
                    rewardedTuan.setId(tuan.getId());
                    rewardedTuan.setName(tuan.getName());
                    rewardedTuan.setTagName(tuan.getTagName());
                    rewardedTuan.setCount(tuan.getCount());
                    rewardedTuanListFriends.add(rewardedTuan);
                }

                record.setIsRewardTuanFriends(true);
                record.setRewardTuanListFriends(rewardedTuanListFriends);

            } catch (Exception e) {
                logger.error("发放团购奖励失败: recordId={}, activityId={}", record.getId(), activity.getId(), e);
                RewardLog errorLog = new RewardLog();
                errorLog.setCount(0);
                errorLog.setName("团购");
                errorLog.setRewardType(RewardType.TUAN.getCode());
                errorLog.setSuccess(false);
                errorLog.setErrorMsg("发放团购奖励异常: " + e.getMessage());
                rewardLogList.add(errorLog);
            }

            return new RewardResult<>(true, RewardType.TUAN.getCode(), rewardLogList);
        });
    }

    /**
     * 被邀请人发放奖励 - 满赠奖励
     */
    public CompletableFuture<RewardResult<List<RewardLog>>> rewardManZengFriends(InvitingRecord record, InvitingActivity activity) {
        return CompletableFuture.supplyAsync(() -> {
            List<RewardLog> rewardLogList = new ArrayList<>();
            List<RewardedManZeng> rewardedmanzengListFriends = new ArrayList<>();

            try {
                for (ManZeng manzeng : activity.getRewardManZengListFriends()) {
                    SendChanceRequest incentiveRequest = new SendChanceRequest();
                    incentiveRequest.Channel = ChannelType.InvitingActivity;

                    SendChanceEntity sendChance = new SendChanceEntity();
                    sendChance.ChannelTraceID = activity.getActivityNo() + "_" + record.getBeInviteUID() + "_" +
                            activity.getRewardManZengListFriends().indexOf(manzeng) + "_friends";
                    sendChance.EnableBeginTime = manzeng.getEnableBeginTime();
                    sendChance.EnableEndTime = manzeng.getEnableEndTime();
                    sendChance.MallID = record.getMallId();
                    sendChance.IBRID = manzeng.getIbrId();
                    sendChance.JoinLimitCount = manzeng.getCount();
                    sendChance.Mobile = record.getBeInviteMobile();
                    sendChance.UserID = record.getBeInviteUID();

                    incentiveRequest.SendChance = sendChance;

                    var result = clientIncentive.SendChance(incentiveRequest);

                    RewardLog rewardLog = new RewardLog();
                    rewardLog.setCount(manzeng.getCount());
                    rewardLog.setName(manzeng.getIbrName());
                    rewardLog.setRewardType(RewardType.MANZENG.getCode());
                    rewardLog.setSuccess(result.getCode() == 1);
                    rewardLog.setErrorMsg(result.getCode() != 1 ? result.getMessage() : "");

                    rewardLogList.add(rewardLog);

                    RewardedManZeng rewardedmanzeng = new RewardedManZeng();
                    rewardedmanzeng.setIbrId(manzeng.getIbrId());
                    rewardedmanzeng.setIbrName(manzeng.getIbrName());
                    rewardedmanzeng.setCount(manzeng.getCount());
                    rewardedmanzengListFriends.add(rewardedmanzeng);
                }

                record.setIsRewardManZengFriends(true);
                record.setRewardManZengListFriends(rewardedmanzengListFriends);

            } catch (Exception e) {
                logger.error("发放满赠奖励失败: recordId={}, activityId={}", record.getId(), activity.getId(), e);
                RewardLog errorLog = new RewardLog();
                errorLog.setCount(0);
                errorLog.setName("满赠");
                errorLog.setRewardType(RewardType.MANZENG.getCode());
                errorLog.setSuccess(false);
                errorLog.setErrorMsg("发放满赠奖励异常: " + e.getMessage());
                rewardLogList.add(errorLog);
            }

            return new RewardResult<>(true, RewardType.MANZENG.getCode(), rewardLogList);
        });
    }
    //endregion

    //region 邀请人发奖励
    /**
     * 邀请人发放奖励并保存到奖励记录
     * @param record 邀请记录
     * @param activity 邀请活动
     * @param irewardLog 奖励日志（可选）
     * @param inviteRewardRule 奖励规则（可选）
     */
    public CompletableFuture<Void> inviteSendRewardAndSaveToRewardRecord(
            InvitingRecord record,
            InvitingActivity activity,
            InvitingRewardLog irewardLog,
            InviteRewardRule inviteRewardRule) {

        try {
            // 1. 参数验证和奖励日志初始化
            if (irewardLog == null) {
                if (inviteRewardRule == null) {
                    irewardLog = invitingRewardLogRepo.findByMallIdAndInviteUidAndActivityIdAndIsRewardAndInviteCountLessThan(
                            record.getMallId(),
                            record.getInviteUID(),
                            activity.getId(),
                            false,
                            activity.getInvitingCount());
                } else {
                    irewardLog = invitingRewardLogRepo.findByMallIdAndInviteUidAndActivityIdAndIsRewardAndInviteCountLessThanAndRuleNo(
                            record.getMallId(),
                            record.getInviteUID(),
                            activity.getId(),
                            false,
                            activity.getInvitingCount(),
                            inviteRewardRule.getInviteRewardRuleNo());
                }
            }

            if (irewardLog == null) {
                logger.error("ID为【" + record.getInvitingRewardLogId() + "】的InvitingRewardLog未找到");
                return null;
//                throw new RuntimeException("ID为【" + record.getInvitingRewardLogId() + "】的InvitingRewardLog未找到");
            }

            List<RewardLog> rewardLogList = new ArrayList<>();

            // 根据奖励规则类型异步执行相应的奖励发放
            if (inviteRewardRule != null) {
                List<CompletableFuture<RewardResult<List<RewardLog>>>> rewardFutures = new ArrayList<>();
                
                if (inviteRewardRule.isHasRewardBonus()) {
                    rewardFutures.add(rewardBonus(record, activity, inviteRewardRule));
                }
                if (inviteRewardRule.isRewardCoupon()) {
                    rewardFutures.add(rewardCoupon(record, activity, inviteRewardRule));
                }
                if (inviteRewardRule.isRewardGame()) {
                    rewardFutures.add(rewardGames(record, inviteRewardRule, activity.getName()));
                }
                if (inviteRewardRule.isRewardTuan()) {
                    rewardFutures.add(rewardTuan(record, inviteRewardRule));
                }
                if (inviteRewardRule.isRewardManZeng()) {
                    rewardFutures.add(rewardManZeng(record, inviteRewardRule));
                }

                // 等待所有奖励发放完成
                CompletableFuture<Void> allRewards = CompletableFuture.allOf(
                        rewardFutures.toArray(new CompletableFuture[0])
                );

                // 收集所有奖励日志
                allRewards.thenRun(() -> {
                    for (CompletableFuture<RewardResult<List<RewardLog>>> future : rewardFutures) {
                        try {
                            RewardResult<List<RewardLog>> result = future.get();
                            rewardLogList.addAll(result.getResult());

                            if (result.isSuccess()) {
                                // 奖励发放成功，记录到奖励记录表
                                // 发放积分奖励
                                if(result.getRewardType() == RewardType.BONUS.getCode()){
                                    InvitingRewardRecord rewardRecord = new InvitingRewardRecord();
                                    rewardRecord.setIsBeInviteRecord(false);
                                    rewardRecord.setMallId(record.getMallId());
                                    rewardRecord.setInviteNo(record.getInviteNo());
                                    rewardRecord.setUid(record.getInviteUID()); // 邀新人UID
                                    rewardRecord.setActivityId(record.getActivityId());
                                    rewardRecord.setType(RewardType.BONUS.getCode());
                                    rewardRecord.setName("积分");
                                    rewardRecord.setRewardBonus(inviteRewardRule.getRewardBonus());
                                    rewardRecord.setRewardTime(LocalDateTime.now());

                                    invitingRewardRecordRepository.insert(rewardRecord);
                                }

                                // 发放优惠券奖励
                                if (result.getRewardType() == RewardType.COUPON.getCode()) {
                                    for (RewardedCoupon item : record.getRewardCouponList()) {
                                        if (item.getCouponList() != null) {
                                            for (Coupon coupon : item.getCouponList()) {
                                                InvitingRewardRecord couponRecord = new InvitingRewardRecord();
                                                couponRecord.setIsBeInviteRecord(false);
                                                couponRecord.setMallId(record.getMallId());
                                                couponRecord.setInviteNo(record.getInviteNo());
                                                couponRecord.setUid(record.getInviteUID());
                                                couponRecord.setActivityId(record.getActivityId());
                                                couponRecord.setType(RewardType.COUPON.getCode());
                                                couponRecord.setName(item.getName());
                                                couponRecord.setPutId(item.getPutId());
                                                couponRecord.setRuleId(item.getRuleId());
                                                couponRecord.setvCode(coupon.getvCode());
                                                couponRecord.setEnableTime(coupon.getEnableTime());
                                                couponRecord.setExpiredTime(coupon.getExpiredTime());
                                                couponRecord.setCount(1);
                                                couponRecord.setRewardTime(LocalDateTime.now());

                                                invitingRewardRecordRepository.insert(couponRecord);
                                            }
                                        }
                                    }
                                }

                                // 发放游戏机会奖励
                                if (result.getRewardType() == RewardType.GAME.getCode()) {
                                    for (RewardedGame item : record.getRewardGameList()) {
                                        InvitingRewardRecord gameRecord = new InvitingRewardRecord();
                                        gameRecord.setIsBeInviteRecord(false);
                                        gameRecord.setMallId(record.getMallId());
                                        gameRecord.setInviteNo(record.getInviteNo());
                                        gameRecord.setUid(record.getInviteUID());
                                        gameRecord.setActivityId(record.getActivityId());
                                        gameRecord.setType(RewardType.GAME.getCode());
                                        gameRecord.setItemId(item.getId());
                                        gameRecord.setName(item.getName());
                                        gameRecord.setEnableTime(item.getEnableTime());
                                        gameRecord.setExpiredTime(item.getExpiredTime());
                                        gameRecord.setCount(item.getCount());
                                        gameRecord.setRewardTime(LocalDateTime.now());

                                        // 处理URL赋值逻辑
                                        String url = activity.getRewardGameListFriends().stream()
                                                .filter(x -> Objects.equals(x.getId(), item.getId()))
                                                .findFirst()
                                                .map(RewardGame::getUrl)
                                                .orElse(null);
                                        gameRecord.setUrl(url);

                                        invitingRewardRecordRepository.insert(gameRecord);
                                    }
                                }

                                // 发放团购奖励
                                if (result.getRewardType() == RewardType.TUAN.getCode()) {
                                    for (RewardedTuan item : record.getRewardTuanList()) {
                                        InvitingRewardRecord tuanRecord = new InvitingRewardRecord();
                                        tuanRecord.setIsBeInviteRecord(false);
                                        tuanRecord.setMallId(record.getMallId());
                                        tuanRecord.setInviteNo(record.getInviteNo());
                                        tuanRecord.setUid(record.getInviteUID());
                                        tuanRecord.setActivityId(record.getActivityId());
                                        tuanRecord.setType(RewardType.TUAN.getCode());
                                        tuanRecord.setItemId(item.getId());
                                        tuanRecord.setName(item.getName());
                                        tuanRecord.setCount(item.getCount());
                                        tuanRecord.setRewardTime(LocalDateTime.now());

                                        invitingRewardRecordRepository.insert(tuanRecord);
                                    }
                                }

                                // 发放满赠奖励
                                if (result.getRewardType() == RewardType.MANZENG.getCode()) {
                                    for (RewardedManZeng item : record.getRewardManZengList()) {
                                        InvitingRewardRecord manzengRecord = new InvitingRewardRecord();
                                        manzengRecord.setIsBeInviteRecord(false);
                                        manzengRecord.setMallId(record.getMallId());
                                        manzengRecord.setInviteNo(record.getInviteNo());
                                        manzengRecord.setUid(record.getInviteUID());
                                        manzengRecord.setActivityId(record.getActivityId());
                                        manzengRecord.setType(RewardType.MANZENG.getCode());
                                        manzengRecord.setItemId(item.getIbrId().longValue());
                                        manzengRecord.setName(item.getIbrName());
                                        manzengRecord.setCount(item.getCount());
                                        manzengRecord.setRewardTime(LocalDateTime.now());

                                        invitingRewardRecordRepository.insert(manzengRecord);
                                    }
                                }
                            }
                        } catch (Exception e) {
                            logger.error("获取奖励结果失败", e);
                        }
                    }
                }).get(); // 等待收集完成

                // 更新奖励日志状态
//                if (rewardLogList.stream().allMatch(RewardLog::isSuccess)) {
//                    irewardLog.setRewardStatus(RewardStatus.SUCCESS.getCode());
//                } else if (rewardLogList.stream().noneMatch(RewardLog::isSuccess)) {
//                    irewardLog.setRewardStatus(RewardStatus.FAIL.getCode());
//                } else {
//                    irewardLog.setRewardStatus(RewardStatus.PARTIAL_SUCCESS.getCode());
//                }
//
//                // 更新奖励日志
//                invitingRewardLogRepo.updateRewardStatus(irewardLog.getId(), irewardLog.getRewardStatus());
//
//                // 发送邀新人领奖励消息
//                inviteActivitySendMessage(
//                        record.getMallId(),
//                        record.getActivityId(),
//                        record.getInviteUID(),
//                        rewardLogList,
//                        LocalDateTime.now()
//                );
            }

            // 更新奖励日志状态
            RewardStatus rewardStatus = RewardStatus.NOT_REWARD;

            if (rewardLogList.stream().allMatch(RewardLog::isSuccess))
            {
                rewardStatus = RewardStatus.SUCCESS;
            }
            else if (rewardLogList.stream().noneMatch(RewardLog::isSuccess))
            {
                rewardStatus = RewardStatus.FAIL;
            }
            else
            {
                rewardStatus = RewardStatus.PARTIAL_SUCCESS;
            }

            if (record.getRewardStatus() == RewardStatus.SUCCESS.getCode())
            {
                if (rewardStatus != RewardStatus.SUCCESS)
                {
                    record.setRewardStatus(RewardStatus.PARTIAL_SUCCESS.getCode());
                }
            }
            else if (record.getRewardStatus() == RewardStatus.FAIL.getCode())
            {
                if (rewardStatus == RewardStatus.SUCCESS)
                {
                    record.setRewardStatus(RewardStatus.PARTIAL_SUCCESS.getCode());
                }
                else if (rewardStatus == RewardStatus.FAIL)
                {
                    record.setRewardStatus(RewardStatus.FAIL.getCode());
                }
            }
            else if (record.getRewardStatus() == RewardStatus.PARTIAL_SUCCESS.getCode())
            {
                record.setRewardStatus(RewardStatus.PARTIAL_SUCCESS.getCode());
            }
            else
            {
                record.setRewardStatus(rewardStatus.getCode());
            }


            irewardLog.setIsReward(true);
            irewardLog.setRewardLogList(rewardLogList);

            // 5. 保存/更新 记录
            invitingRecordRepo.updateInviteRewardFields(record);

            invitingRewardLogRepo.updateRewardLogFields(irewardLog);

            // 6. 发送消息
            inviteActivitySendMessage(irewardLog);

        } catch (Exception e) {
            // 记录异常日志
            System.err.println("邀请人奖励发放失败: " + e.getMessage());
            e.printStackTrace();
        }

        return null;
    }
    /**
     * 邀新人发放奖励 - 积分奖励
     */
    public CompletableFuture<RewardResult<List<RewardLog>>> rewardBonus(InvitingRecord record, InvitingActivity activity, InviteRewardRule inviteRewardRule) {
        return CompletableFuture.supplyAsync(() -> {
            List<RewardLog> rewardLogList = new ArrayList<>();
            try {
                // 调用用户服务API修改用户积分
                BonusPostRequest bonusRequest = new BonusPostRequest();
                bonusRequest.setBonus(inviteRewardRule.getRewardBonus());
                bonusRequest.setBonusAction(2000);
                bonusRequest.setReason("邀新送积分");
                bonusRequest.setBonusTime(LocalDateTime.now());
                bonusRequest.setCreatorID(record.getBeInviteUID());
                bonusRequest.setMallID(record.getMallId());
                bonusRequest.setUserID(record.getInviteUID());
                bonusRequest.setRefID("Invite_" + record.getId() + "_" + inviteRewardRule.getInviteRewardRuleNo());

                var modifyRes = mcClientUserService.ModifyVipBonus(bonusRequest);

                RewardLog rewardLog = new RewardLog();
                rewardLog.setCount(inviteRewardRule.getRewardBonus());
                rewardLog.setName("积分");
                rewardLog.setRewardType(RewardType.BONUS.getCode());
                rewardLog.setSuccess(false);
                rewardLog.setErrorMsg(modifyRes.getMessage());

                if (modifyRes.getCode() == 1) {
                    rewardLog.setSuccess(true);

                    record.setHasRewardBonus(true);
                    record.setRewardBonus(inviteRewardRule.getRewardBonus());

                    rewardLogList.add(rewardLog);
                    return new RewardResult<>(true, RewardType.BONUS.getCode(), rewardLogList);
                }
                logger.error("rewardBonus:发放积分奖励失败: recordId={}, activityId={}, msg={}", record.getId(), activity.getId(), modifyRes.getMessage());
                rewardLogList.add(rewardLog);
                return new RewardResult<>(false, RewardType.BONUS.getCode(), rewardLogList);

            } catch (Exception e) {
                logger.error("rewardBonus:发放积分奖励失败: recordId={}, activityId={}", record.getId(), activity.getId(), e);
                RewardLog rewardLog = new RewardLog();
                rewardLog.setCount(inviteRewardRule.getRewardBonus());
                rewardLog.setName("积分");
                rewardLog.setRewardType(RewardType.BONUS.getCode());
                rewardLog.setSuccess(false);
                rewardLog.setErrorMsg("发放积分奖励异常: " + e.getMessage());
                rewardLogList.add(rewardLog);
                return new RewardResult<>(false, RewardType.BONUS.getCode(), rewardLogList);
            }
        });
    }

    /**
     * 邀新人发放奖励 - 优惠券奖励
     */
    public CompletableFuture<RewardResult<List<RewardLog>>> rewardCoupon(InvitingRecord record, InvitingActivity activity, InviteRewardRule inviteRewardRule) {
        return CompletableFuture.supplyAsync(() -> {
            List<RewardLog> rewardLogList = new ArrayList<>();
            List<RewardedCoupon> rewardedCouponList = new ArrayList<>();

            try {
                //第几个阶梯奖励
                var rewardRuleIndex = activity.getInviteRewardRuleList().indexOf(inviteRewardRule);

                for (PutInCoupon couponRule : activity.getCouponRuleList()) {
                    int ruleIndex = activity.getCouponRuleList().indexOf(couponRule);
                    RewardedCoupon rewardedCoupon = new RewardedCoupon();
                    rewardedCoupon.setCount(couponRule.getRewardCount());
                    rewardedCoupon.setName(couponRule.getName());
                    rewardedCoupon.setPutId(couponRule.getPutId());
                    rewardedCoupon.setRuleId(couponRule.getRuleId());

                    List<SendCouponUserInfo> userCouponList = new ArrayList<>();
                    for (int i = 0; i < couponRule.getRewardCount(); i++) {
                        SendCouponUserInfo userInfo = new SendCouponUserInfo();
                        userInfo.CardNo = record.getInviteCardNo();
                        userInfo.Mobile = record.getInviteMobile();
                        userInfo.PICMID = couponRule.getPutId();
                        userInfo.UserID = record.getInviteUID();
                        userInfo.UserName = record.getInviteName();
                        userInfo.TraceID = record.getId() + "-" + inviteRewardRule.getInviteRewardRuleNo()  + "-n" + ruleIndex + "-" + i;
                        userInfo.BussinessID = record.getInviteNo();
                        userCouponList.add(userInfo);
                    }

                    SendCouponRequest sendParam = new SendCouponRequest();
                    sendParam.MallID = record.getMallId();
                    sendParam.ReceiveState = 1; // 已领取
                    sendParam.ChangeChannel = 24; // 邀新
                    sendParam.IsAllSuccess = true;
                    sendParam.ChangePlatform = 3; // WEIXIN
                    sendParam.UserList = userCouponList;

                    var sendRes = clientCoupon.SendCoupon(sendParam);

                    RewardLog rewardLog = new RewardLog();
                    rewardLog.setCount(couponRule.getRewardCount());
                    rewardLog.setName(couponRule.getName());
                    rewardLog.setRewardType(RewardType.COUPON.getCode());
                    rewardLog.setSuccess(false);
                    rewardLog.setErrorMsg(sendRes.getMessage());

                    if (sendRes.getCode() == 1) {
                        rewardLog.setSuccess(true);

                        // 转换优惠券列表
                        List<Coupon> couponList = sendRes.getData().stream()
                                .map(e -> {
                                    Coupon coupon = new Coupon();
                                    coupon.setId(e.CVIID);
                                    coupon.setvCode(e.VCode);
                                    coupon.setEnableTime(e.EnableTime);
                                    coupon.setExpiredTime(e.OverdueTime);
                                    return coupon;
                                })
                                .collect(Collectors.toList());
                        rewardedCoupon.setCouponList(couponList);

                        // 减库存 邀新活动 扣减券库存
                        invitingActivityRepo.reduceCouponRuleRemainCount(activity.getId(), rewardRuleIndex, ruleIndex, couponRule.getRewardCount());
                    }

                    rewardLogList.add(rewardLog);
                    rewardedCouponList.add(rewardedCoupon);
                }

                record.setIsRewardCoupon(true);
                record.setRewardCouponList(rewardedCouponList);

            } catch (Exception e) {
                logger.error("发放优惠券奖励失败: recordId={}, activityId={}", record.getId(), activity.getId(), e);
                RewardLog errorLog = new RewardLog();
                errorLog.setCount(0);
                errorLog.setName("券");
                errorLog.setRewardType(RewardType.COUPON.getCode());
                errorLog.setSuccess(false);
                errorLog.setErrorMsg("发放邀新人券奖励异常: " + e.getMessage());
                rewardLogList.add(errorLog);
            }

            return new RewardResult<>(true, RewardType.COUPON.getCode(), rewardLogList);
        });
    }

    /**
     * 邀新人发放奖励 - 游戏机会奖励
     */
    public CompletableFuture<RewardResult<List<RewardLog>>> rewardGames(InvitingRecord record, InviteRewardRule rewardRuleModel, String activityName) {
        return CompletableFuture.supplyAsync(() -> {
            List<RewardLog> rewardLogList = new ArrayList<>();
            List<RewardedGame> rewardedGameList = new ArrayList<>();

            try {
                for (RewardGame game : rewardRuleModel.getRewardGameList()) {
                    RewardedGame rewardedGame = new RewardedGame();
                    rewardedGame.setId(game.getId());
                    rewardedGame.setName(game.getName());
                    rewardedGame.setCount(game.getRewardCount());
                    rewardedGame.setEnableTime(game.geteStartTime());
                    rewardedGame.setExpiredTime(game.geteEndTime());

                    RewardLog rewardLog = new RewardLog();
                    rewardLog.setCount(game.getRewardCount());
                    rewardLog.setName(game.getName());
                    rewardLog.setRewardType(RewardType.GAME.getCode());
                    rewardLog.setSuccess(false);

                    if (game.getTypeId() == 0) {
                        // 传统抽奖
                        AddUserChanceParam lotteryParam = new AddUserChanceParam();
                        lotteryParam.setBiId(game.getId());
                        lotteryParam.setChanceType(6); // 赠送
                        lotteryParam.setCount(game.getRewardCount());
                        lotteryParam.setMallId(record.getMallId());
                        lotteryParam.setUserId(record.getInviteUID());

                        var lotteryRes = clientLottery.addUserChance(lotteryParam);
                        rewardLog.setErrorMsg(lotteryRes.getMessage());

                        if (lotteryRes.getCode() == 1) {
                            rewardLog.setSuccess(true);
                        }
                    } else {
                        // 新抽奖系统
                        UserAddChanceParam funParam = new UserAddChanceParam();

                        SendUserChance sendChance = new SendUserChance();

                        SendUserChanceItem chanceItem = new SendUserChanceItem();
                        chanceItem.setCount(game.getRewardCount());
                        chanceItem.setLotteryId(game.getId());
                        chanceItem.setLotteryType(game.getTypeId());

                        sendChance.setSendUserChanceItems(List.of(chanceItem));
                        sendChance.setUserId(record.getInviteUID());

                        funParam.setSendUserChances(List.of(sendChance));
                        funParam.setChannelBusinessId(rewardRuleModel.getInviteRewardRuleNo() + "_" + record.getInviteUID() + "_" + record.getBeInviteUID() + "_" +
                                rewardRuleModel.getRewardGameList().indexOf(game));
                        funParam.setChannelBusinessName(activityName);
                        funParam.setChannelNo(25);
                        funParam.setMallId(record.getMallId());
                        funParam.setTracId(rewardRuleModel.getInviteRewardRuleNo() + "_" + record.getInviteUID() + "_" + record.getBeInviteUID() + "_" +
                                rewardRuleModel.getRewardGameList().indexOf(game));

                        var funRes = clientFun.SendUserChance(funParam);
                        rewardLog.setErrorMsg(funRes.getMessage());

                        if (funRes.getCode() == 1) {
                            rewardLog.setSuccess(true);
                        }
                    }

                    rewardLogList.add(rewardLog);
                    rewardedGameList.add(rewardedGame);
                }

                record.setIsRewardGame(true);
                record.setRewardGameList(rewardedGameList);

            } catch (Exception e) {
                logger.error("发放游戏机会奖励失败: recordId={}, activityRewardRuleNo={}", record.getId(), rewardRuleModel.getInviteRewardRuleNo(), e);
                RewardLog errorLog = new RewardLog();
                errorLog.setCount(0);
                errorLog.setName("游戏机会");
                errorLog.setRewardType(RewardType.GAME.getCode());
                errorLog.setSuccess(false);
                errorLog.setErrorMsg("发放邀新人游戏机会奖励异常: " + e.getMessage());
                rewardLogList.add(errorLog);
            }

            return new RewardResult<>(true, RewardType.GAME.getCode(), rewardLogList);
        });
    }

    /**
     * 邀新人发放奖励 - 团购奖励
     */
    public CompletableFuture<RewardResult<List<RewardLog>>> rewardTuan(InvitingRecord record, InviteRewardRule inviteRewardRule) {
        return CompletableFuture.supplyAsync(() -> {
            List<RewardLog> rewardLogList = new ArrayList<>();
            List<RewardedTuan> rewardedTuanList = new ArrayList<>();

            try {
                for (Tuan tuan : inviteRewardRule.getRewardTuanList()) {
                    AddUserBuyChanceRequest tuanRequest = new AddUserBuyChanceRequest();
                    tuanRequest.setActivityId(tuan.getId());
                    tuanRequest.setBusinessCode(inviteRewardRule.getInviteRewardRuleNo());
                    int tuanIndex = inviteRewardRule.getRewardTuanList() != null ? inviteRewardRule.getRewardTuanList().indexOf(tuan) : 0;
                    tuanRequest.setBusinessOrderId(inviteRewardRule.getInviteRewardRuleNo() + "_" + record.getInviteUID() + "_" + record.getBeInviteUID() +  "_" +
                            tuanIndex + "_invite");
                    tuanRequest.setBusinessType(5);
                    tuanRequest.setCount(tuan.getCount());
                    tuanRequest.setMallId(record.getMallId());
                    tuanRequest.setUserId(record.getInviteUID());

                    var result = clientTuan.AddUserExtraBuyChance(tuanRequest);

                    RewardLog rewardLog = new RewardLog();
                    rewardLog.setCount(tuan.getCount());
                    rewardLog.setErrorMsg(result.getMessage());
                    rewardLog.setName(tuan.getName());
                    rewardLog.setRewardType(RewardType.TUAN.getCode());
                    rewardLog.setSuccess(result.getCode() == 1);

                    if (result.getCode() == 1) {
                        RewardedTuan rewardedTuan = new RewardedTuan();
                        rewardedTuan.setId(tuan.getId());
                        rewardedTuan.setName(tuan.getName());
                        rewardedTuan.setCount(tuan.getCount());
                        rewardedTuanList.add(rewardedTuan);
                    }

                    rewardLogList.add(rewardLog);
                }

                record.setIsRewardTuan(true);
                record.setRewardTuanList(rewardedTuanList);

            } catch (Exception e) {
                logger.error("发放团购奖励失败: recordId={}, activityRewardRuleNo={}", record.getId(), inviteRewardRule.getInviteRewardRuleNo(), e);
                RewardLog errorLog = new RewardLog();
                errorLog.setCount(0);
                errorLog.setName("团购机会");
                errorLog.setRewardType(RewardType.TUAN.getCode());
                errorLog.setSuccess(false);
                errorLog.setErrorMsg("发放邀新人团购奖励异常: " + e.getMessage());
                rewardLogList.add(errorLog);
            }

            return new RewardResult<>(true, RewardType.TUAN.getCode(), rewardLogList);
        });
    }

    /**
     * 邀新人发放奖励 - 满赠奖励
     */
    public CompletableFuture<RewardResult<List<RewardLog>>> rewardManZeng(InvitingRecord record, InviteRewardRule inviteRewardRule) {
        return CompletableFuture.supplyAsync(() -> {
            List<RewardLog> rewardLogList = new ArrayList<>();
            List<RewardedManZeng> rewardedManZengList = new ArrayList<>();

            try {
                for (ManZeng manzeng : inviteRewardRule.getRewardManZengList()) {
                    SendChanceRequest incentiveRequest = new SendChanceRequest();
                    incentiveRequest.Channel = ChannelType.InvitingActivity;

                    SendChanceEntity sendChance = new SendChanceEntity();
                    sendChance.ChannelTraceID = inviteRewardRule.getInviteRewardRuleNo() + "_" + record.getInviteUID() + "_" + record.getBeInviteUID() + "_" +
                            inviteRewardRule.getRewardManZengList().indexOf(manzeng);
                    sendChance.EnableBeginTime = manzeng.getEnableBeginTime();
                    sendChance.EnableEndTime = manzeng.getEnableEndTime();
                    sendChance.MallID = record.getMallId();
                    sendChance.IBRID = manzeng.getIbrId();
                    sendChance.JoinLimitCount = manzeng.getCount();
                    sendChance.Mobile = record.getInviteMobile();
                    sendChance.UserID = record.getInviteUID();

                    incentiveRequest.SendChance = sendChance;

                    var result = clientIncentive.SendChance(incentiveRequest);

                    RewardLog rewardLog = new RewardLog();
                    rewardLog.setCount(manzeng.getCount());
                    rewardLog.setName(manzeng.getIbrName());
                    rewardLog.setRewardType(RewardType.MANZENG.getCode());
                    rewardLog.setSuccess(result.getCode() == 1);
                    rewardLog.setErrorMsg(result.getCode() != 1 ? result.getMessage() : "");

                    rewardLogList.add(rewardLog);

                    RewardedManZeng rewardedmanzeng = new RewardedManZeng();
                    rewardedmanzeng.setIbrId(manzeng.getIbrId());
                    rewardedmanzeng.setIbrName(manzeng.getIbrName());
                    rewardedmanzeng.setCount(manzeng.getCount());
                    rewardedManZengList.add(rewardedmanzeng);

                    rewardLogList.add(rewardLog);
                }

                record.setIsRewardManZeng(true);
                record.setRewardManZengList(rewardedManZengList);

            } catch (Exception e) {
                logger.error("发放满赠奖励失败: recordId={}, activityRewardRuleNo={}", record.getId(), inviteRewardRule.getInviteRewardRuleNo(), e);
                RewardLog errorLog = new RewardLog();
                errorLog.setCount(0);
                errorLog.setName("满赠机会");
                errorLog.setRewardType(RewardType.MANZENG.getCode());
                errorLog.setSuccess(false);
                errorLog.setErrorMsg("发放邀新人满赠奖励异常: " + e.getMessage());
                rewardLogList.add(errorLog);
            }

            return new RewardResult<>(true, RewardType.MANZENG.getCode(), rewardLogList);
        });
    }

    //endregion

    //region 发消息

    /**
     * 邀请人活动发送消息
     * @param rewardLog 奖励日志对象
     */
    public void inviteActivitySendMessage(InvitingRewardLog rewardLog) {

        // 查询被邀请人信息
        var userInfo = mcClientUserService.getUser(new GetUserRequest(
                rewardLog.getMallId(),
                "",
                rewardLog.getInviteUid()
        ));

        if (userInfo.getCode() == 1 && !CollectionUtils.isEmpty(rewardLog.getRewardLogList())) {
            var userName = StringUtils.isEmpty(userInfo.getData().getUserName()) ? userInfo.getData().getNickName() : userInfo.getData().getUserName();

            StringBuilder rewardNameBuilder = new StringBuilder();
            for (RewardLog item : rewardLog.getRewardLogList()) {
                Integer rewardType = item.getRewardType();
                String name = item.getName();
                Integer count = item.getCount();

                if (rewardType == RewardType.BONUS.getCode()) {
                    rewardNameBuilder.append(count).append(name).append("/");
                } else if (rewardType == RewardType.COUPON.getCode()) {
                    rewardNameBuilder.append(name).append(count).append("张/");
                } else if (rewardType == RewardType.GAME.getCode()) {
                    rewardNameBuilder.append(name).append("游戏机会").append(count).append("次/");
                } else if (rewardType == RewardType.TUAN.getCode()) {
                    rewardNameBuilder.append(name).append("团购机会").append(count).append("次/");
                } else if (rewardType == RewardType.MANZENG.getCode()) {
                    rewardNameBuilder.append(name).append("满赠机会").append(count).append("次/");
                }
            }

            String rewardName = rewardNameBuilder.toString();
            if (rewardName.endsWith("/")) {
                rewardName = rewardName.substring(0, rewardName.length() - 1);
            }

            try {
                // 查询授权申请ID
                InvitingAuthApplyID authApplyRes = authApplyIDRepository.queryOne(
                        Criteria.where("ActivityID").is(rewardLog.getActivityId())
                                .and("MallID").is(rewardLog.getMallId())
                                .and("InviteUID").is(rewardLog.getInviteUid())
                );
                String applyId = "";
                if (authApplyRes != null && authApplyRes.getAuthApplyId() != null && !authApplyRes.getAuthApplyId().isEmpty()) {
                    applyId = authApplyRes.getAuthApplyId();
                }

                // 异步发送消息
                String finalRewardName = rewardName;
                String finalApplyId = applyId;
                CompletableFuture.runAsync(() -> {
                    try {

                        Map<String, String> parameters = new HashMap<>();
                        parameters.put("UserName", userName);
                        parameters.put("InviteReward", finalRewardName);
                        // 格式化时间
                        parameters.put("RewardTime", DateTimeUtil.getLocalDateTimeToStr(rewardLog.getUpdateTime(), "yyyy-MM-dd HH:mm:ss"));

                        var sendRequest = new SendMessageRequest();
                        sendRequest.Parameters = parameters;
                        sendRequest.MallId = rewardLog.getMallId();
                        sendRequest.Module = "InviteActivity";
                        sendRequest.Event = "InviteActivityAward_LiteApp";

                        var orderRequest = new OrderCollection();
                        orderRequest.BusinessId = rewardLog.getId().toString();
                        orderRequest.AuthApplyId = finalApplyId;

                        var userAuth = new UserAuth();
                        userAuth.UserId = rewardLog.getInviteUid();
                        userAuth.UserType = 1;
                        sendRequest.UserAuth = userAuth;
                        sendRequest.Order = orderRequest;

                        // 调用消息服务发送消息
                        messageCenterClient.sendMessage(sendRequest);

                        logger.info("邀请人活动奖励消息发送成功: mallID={}, activityID={}, inviteUID={}",
                                rewardLog.getMallId(), rewardLog.getActivityId(), rewardLog.getInviteUid());

                    } catch (Exception e) {
                        logger.error("发送邀请人活动奖励消息失败", e);
                    }
                });

            } catch (Exception e) {
                logger.error("处理邀请人活动发送消息异常", e);
            }
        }

    }

    /**
     * 被邀请人活动发送消息
     * @param mallID 商场ID
     * @param activityID 活动ID
     * @param beInviteUID 被邀请人UID
     * @param rewardLogs 奖励日志列表
     * @param updateTime 更新时间
     */
    public void beInviteActivitySendMessage(long mallID, long activityID, long beInviteUID,
                                            List<RewardLog> rewardLogs, LocalDateTime updateTime) {

        // 查询被邀请人信息
        var beInviteUser = mcClientUserService.getUser(new GetUserRequest(
                mallID,
                "",
                beInviteUID
        ));
        if(beInviteUser.getCode() == 1 && !CollectionUtils.isEmpty(rewardLogs)){
            var userName = StringUtils.isEmpty(beInviteUser.getData().getUserName()) ? beInviteUser.getData().getNickName() : beInviteUser.getData().getUserName();

            StringBuilder rewardNameBuilder = new StringBuilder();
            for (RewardLog item : rewardLogs) {
                Integer rewardType = item.getRewardType();
                String name = item.getName();
                Integer count = item.getCount();

                if (rewardType == RewardType.BONUS.getCode()) {
                    rewardNameBuilder.append(count).append(name).append("/");
                } else if (rewardType == RewardType.COUPON.getCode()) {
                    rewardNameBuilder.append(name).append(count).append("张/");
                } else if (rewardType == RewardType.GAME.getCode()) {
                    rewardNameBuilder.append(name).append("游戏机会").append(count).append("次/");
                } else if (rewardType == RewardType.TUAN.getCode()) {
                    rewardNameBuilder.append(name).append("团购机会").append(count).append("次/");
                } else if (rewardType == RewardType.MANZENG.getCode()) {
                    rewardNameBuilder.append(name).append("满赠机会").append(count).append("次/");
                }
            }

            String rewardName = rewardNameBuilder.toString();
            if (rewardName.endsWith("/")) {
                rewardName = rewardName.substring(0, rewardName.length() - 1);
            }

            try {
                // 查询授权申请ID
                // 需要根据您的项目结构调用对应的repository
                InvitingAuthApplyID authApplyRes = authApplyIDRepository.queryOne(
                        Criteria.where("ActivityID").is(activityID)
                                .and("MallID").is(mallID)
                                .and("InviteUID").is(beInviteUID)
                );
                String applyId = "";
                 if (authApplyRes != null && authApplyRes.getAuthApplyId() != null && !authApplyRes.getAuthApplyId().isEmpty()) {
                     applyId = authApplyRes.getAuthApplyId();
                 }

                // 异步发送消息
                 String finalRewardName = rewardName;
                 String finalApplyId = applyId;
                CompletableFuture.runAsync(() -> {
                    try {

                        Map<String, String> parameters = new HashMap<>();
                        parameters.put("UserName", userName);
                        parameters.put("InviteReward", finalRewardName);
                        // 格式化时间
                        parameters.put("RewardTime", DateTimeUtil.getLocalDateTimeToStr(updateTime, "yyyy-MM-dd HH:mm:ss"));

                        var sendRequest = new SendMessageRequest();
                        sendRequest.Parameters = parameters;
                        sendRequest.MallId = mallID;
                        sendRequest.Module = "InviteActivity";
                        sendRequest.Event = "BeInviteActivityAward_LiteApp";

                        var orderRequest = new OrderCollection();
                        orderRequest.BusinessId = mallID + "_" + activityID + "_" + beInviteUID + "_friends";
                        orderRequest.AuthApplyId = finalApplyId;

                        var userAuth = new UserAuth();
                        userAuth.UserId = beInviteUID;
                        userAuth.UserType = 1;
                        sendRequest.UserAuth = userAuth;
                        sendRequest.Order = orderRequest;

                        // 调用消息服务发送消息
                         messageCenterClient.sendMessage(sendRequest);

                        logger.info("被邀请人活动奖励消息发送成功: mallID={}, activityID={}, beInviteUID={}",
                                mallID, activityID, beInviteUID);

                    } catch (Exception e) {
                        logger.error("发送被邀请人活动奖励消息失败", e);
                    }
                });

            } catch (Exception e) {
                logger.error("处理被邀请人活动发送消息异常", e);
            }
        }

    }
    //endregion


    //region MQ
    public void MQOpenOrBindingMallCard(String content){
        CompletableFuture.runAsync(() -> {
            InviteSuccessRequest openCardNotifyDto = JsonUtil.parseObject(content, InviteSuccessRequest.class);
            logger.info("Dto: ", openCardNotifyDto);
            inviteSuccess(openCardNotifyDto);
        });
    }
    //endregion

    /**
     * 邀请成功处理
     * @param request 邀请成功请求
     * @return 邀请成功结果
     */
    public ResponseModel<String> inviteSuccess(InviteSuccessRequest request) {
        try {
            logger.info("sbshgcInviteSuccess邀请成功, mallID={}, inviteUID={}, beInviteUID={}",
                request.getMallId(), request.getInvitedUid(), request.getUid());

            if(request.getInvitedUid() == null || request.getInvitedUid() <= 0){
                return ResponseModel.error("无邀请");
            }
            // 1. 前置验证
            if (request.getMallId() <= 0 || request.getUid() == null || request.getUid() <= 0) {
                logger.info("邀请成功参数验证失败: 参数不能为空");
                return ResponseModel.error("参数验证失败");
            }
            if(request.getMallId() != request.getSourceMallId()){
                logger.info("邀请成功参数验证失败: 用户初次开卡商场与当前商场不一致");
                return ResponseModel.error("用户初次开卡商场与当前商场不一致");
            }
            
            // 2. 查询邀新活动 - 查询在线状态且不是学生邀请类型的活动
            InvitingActivity activity = invitingActivityRepo.findByMallIdAndStatusAndActivityTypeNotAndTimeRange(
                    request.getMallId(), InviteStatus.ON_LINE.getCode(), InviteActivityType.STUDENT_INVITE.getCode(), LocalDateTime.now());

            if (activity == null) {
                logger.info("邀请成功活动不存在: mallID={}", request.getMallId());
                return ResponseModel.error("当前无有效的邀请活动");
            }
            
            // 3. 检查活动类型
            if (activity.getActivityType() == InviteActivityType.WX_INVITE.getCode()) { // 1表示活动进行中
                logger.info("邀请成功: 当前活动企微邀新活动");
                return ResponseModel.error("当前活动企微邀新活动");
            }
            
            // 4. 检查是否已经邀请过 // 检查是否存在非微信邀请和非学生邀请类型的记录
            List<Integer> excludeInviteTypes = Arrays.asList(
                    InviteRecordType.WX_INVITE.getCode(),
                    InviteRecordType.STUDENT_INVITE.getCode()
            );
            boolean inInvited = invitingRecordRepo.existsByMallIdAndBeInviteUIDAndInviteTypeNotIn(
                    request.getMallId(), request.getUid(), excludeInviteTypes);
            if (inInvited) {
                logger.info("邀请成功: 被邀请人已经邀请过: mallID={}, activityID={}, inviteUID={}, beInviteUID={}",
                    request.getMallId(), activity.getId(), request.getInvitedUid(), request.getUid());

                // 创建邀请日志对象
                InvitingLog log = new InvitingLog();
                log.setBeInviteUID(request.getUid());
                log.setBeInviteMobile(request.getMobile());
                log.setCreateTime(LocalDateTime.now());
                log.setInviteUID(request.getInvitedUid());
                log.setInviteTime(request.getApplyTime());
                log.setMallId(request.getMallId());
                log.setMsg("用户" + request.getUid() + "手机号" + request.getMobile() + "已存在邀请记录");
                // 插入日志记录
                invitingLogRepo.insert(log);

                return ResponseModel.error("用户:" + request.getUid() + "手机号:" + request.getMobile() + "已存在邀请记录");
            }


            // 5、查询邀请人卡信息
            var inviteCardRes = mcClientUserService.getMallCard(new GetMallCardRequest(
                    request.getMallId(),
                    request.getInvitedUid()
            ));

            // 6、查询邀请人信息
            var inviteUser = mcClientUserService.getUser(new GetUserRequest(
                    request.getMallId(),
                    "",
                    request.getInvitedUid()
            ));

            if (inviteCardRes.getCode() != 1 || inviteUser.getCode() != 1) {
                // 创建邀请日志记录
                InvitingLog log = new InvitingLog();
                log.setActivityId(activity.getId());
                log.setActivityName(activity.getName());
                log.setBeInviteUID(request.getUid());
                log.setCreateTime(LocalDateTime.now());
                log.setInviteUID(request.getInvitedUid());
                log.setInviteTime(request.getApplyTime());
                log.setMallId(request.getMallId());
                log.setMsg("邀请会员不存在," + inviteCardRes.getMessage());
                // 插入日志记录
                invitingLogRepo.insert(log);
                // 返回错误响应
                return ResponseModel.error("邀请会员不存在," + inviteCardRes.getMessage());
            }

            // 7、查询被邀请人信息
            var beInviteUser = mcClientUserService.getUser(new GetUserRequest(
                    request.getMallId(),
                    "",
                    request.getUid()
            ));

            if (beInviteUser.getCode() != 1) {
                // 创建邀请日志记录
                InvitingLog log = new InvitingLog();
                log.setActivityId(activity.getId());
                log.setActivityName(activity.getName());
                log.setBeInviteUID(request.getUid());
                log.setCreateTime(LocalDateTime.now());
                log.setInviteUID(request.getInvitedUid());
                log.setInviteTime(request.getApplyTime());
                log.setMallId(request.getMallId());
                log.setMsg("被邀请用户不存在," + inviteCardRes.getMessage());
                // 插入日志记录
                invitingLogRepo.insert(log);
                // 返回错误响应
                return ResponseModel.error("被邀请用户不存在," + inviteCardRes.getMessage());
            }

            // 8. 创建邀请记录
            InvitingRecord inviteRecord = new InvitingRecord();
            inviteRecord.setMallId(request.getMallId());
            inviteRecord.setActivityId(activity.getId());
            inviteRecord.setActivityNo(activity.getActivityNo());
            inviteRecord.setActivityName(activity.getName());
            inviteRecord.setInviteType(InviteRecordType.OPEN_CARD.getCode());

            inviteRecord.setBeInviteUID(request.getUid());
            inviteRecord.setBeInviteName(StringUtils.isNotBlank(beInviteUser.getData().getUserName()) ? beInviteUser.getData().getUserName() : beInviteUser.getData().getNickName());
            inviteRecord.setBeInviteMobile(beInviteUser.getData().getMobile());

            inviteRecord.setInviteUID(request.getInvitedUid());
            inviteRecord.setInviteName(StringUtils.isNotBlank(inviteUser.getData().getUserName()) ? inviteUser.getData().getUserName() : inviteUser.getData().getNickName());
            inviteRecord.setInviteMobile(inviteUser.getData().getMobile());
            inviteRecord.setInviteCardNo(inviteCardRes.getData().getCardNo());

            inviteRecord.setInviteTime(request.getApplyTime());
            inviteRecord.setCreateTime(LocalDateTime.now());

            inviteRecord.setRecordStatus(InvitingRecordStatus.INVITE_SUCCESS.getCode());
            inviteRecord.setRewardStatus(RewardStatus.NOT_REWARD.getCode());
            inviteRecord.setBeRewardStatus(RewardStatus.WAIT_REWARD.getCode());

            // 生成邀请编号
            String inviteNo = autoIncrementedRepo.getNextCode(request.getMallId().toString(), 0L, "InvitingRecord", "InviteNo", 10000001L, null);
            inviteRecord.setInviteNo(inviteNo);

            //【被邀请人】判断；邀请人多笔邀请，同时成功，处理
            String redisLock_InviteRewardSyncByMQNotify = "InviteReward_" + request.getMallId() + "_" + activity.getId() + "_" + request.getUid();

            try {
                // 1. 获取分布式锁
                Boolean lockValue = redisLockService.getLock(redisLock_InviteRewardSyncByMQNotify, "1", 5000L);
                if (!lockValue) {
                    return ResponseModel.error("用户" + request.getUid() + "已存在邀请记录");
                }

                // 2. 检查被邀请用户是否已存在邀请记录// 检查是否存在非微信邀请和非学生邀请类型的记录

                boolean existsInviteRecord = invitingRecordRepo.existsByMallIdAndBeInviteUIDAndInviteTypeNotIn(
                        request.getMallId(), request.getUid(), excludeInviteTypes);

                if (existsInviteRecord) {
                    return ResponseModel.error("用户" + request.getUid() + "已存在邀请记录");
                }

                // 9. 保存邀请记录
                inviteRecord = invitingRecordRepo.saveInsert(inviteRecord);


                // 被邀请人发放奖励
                if (activity.isHasRewardBonusFriends() || activity.isRewardCouponFriends()
                        || activity.isRewardGameFriends() || activity.isRewardTuanFriends()
                        || activity.isRewardManZengFriends()) {

                    // 被邀请人发放奖励
                    // 异步发奖励
                    InvitingRecord finalInviteRecord = inviteRecord;
                    CompletableFuture.runAsync(() -> {
                        try {
                            beInviteSendRewardAndSaveToRewardRecord(finalInviteRecord, activity);
                        } catch (Exception e) {
                            // 记录异步任务异常
                            logger.error("异步发放被邀请人奖励失败", e);
                        }
                    });
                }

                // 10. 处理奖励规则
                StudentInvitSuccessRequest inviteRequest = new StudentInvitSuccessRequest();
                inviteRequest.setMallId(request.getMallId());
                inviteRequest.setInvitedUID(request.getInvitedUid());
                inviteRequest.setUID(request.getUid());
                inviteRequest.setApplyTime(request.getApplyTime());

                var result = processRewardRules(inviteRequest, activity, inviteRecord);

                return result;

            } catch (Exception e) {
                logger.error("InviteSuccess：获取分布式锁失败", e);
                return ResponseModel.error("邀新处理失败：" + e.getMessage());

            } finally {
                // 释放分布式锁
                redisLockService.releaseLock(redisLock_InviteRewardSyncByMQNotify);
            }

            
        } catch (Exception e) {
            logger.error("邀请成功处理异常", e);
            return ResponseModel.error("系统异常：" + e.getMessage());
        }
    }

}
