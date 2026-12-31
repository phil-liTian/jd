package com.jd.mallcoo.invitelease.api.core.service;

import com.jd.mallcoo.invitelease.api.contract.base.*;
import com.jd.mallcoo.invitelease.api.contract.base.invite.*;
import com.jd.mallcoo.invitelease.api.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.invitelease.api.core.client.coupon.dto.SendCouponRequest;
import com.jd.mallcoo.invitelease.api.core.client.coupon.dto.SendCouponUserInfo;
import com.jd.mallcoo.invitelease.api.core.client.enterprise.EnterpriseClient;
import com.jd.mallcoo.invitelease.api.core.client.enterprise.dto.*;
import com.jd.mallcoo.invitelease.api.core.client.game.ClientFun;
import com.jd.mallcoo.invitelease.api.core.client.game.ClientLottery;
import com.jd.mallcoo.invitelease.api.core.client.game.dto.AddUserChanceParam;
import com.jd.mallcoo.invitelease.api.core.client.game.dto.SendUserChance;
import com.jd.mallcoo.invitelease.api.core.client.game.dto.SendUserChanceItem;
import com.jd.mallcoo.invitelease.api.core.client.game.dto.UserAddChanceParam;
import com.jd.mallcoo.invitelease.api.core.client.mangzeng.ClientIncentive;
import com.jd.mallcoo.invitelease.api.core.client.mangzeng.dto.ChannelType;
import com.jd.mallcoo.invitelease.api.core.client.mangzeng.dto.SendChanceEntity;
import com.jd.mallcoo.invitelease.api.core.client.mangzeng.dto.SendChanceRequest;
import com.jd.mallcoo.invitelease.api.core.client.msg2.MessageCenterClient;
import com.jd.mallcoo.invitelease.api.core.client.msg2.dto.OrderCollection;
import com.jd.mallcoo.invitelease.api.core.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.invitelease.api.core.client.msg2.dto.UserAuth;
import com.jd.mallcoo.invitelease.api.core.client.tuan.ClientTuan;
import com.jd.mallcoo.invitelease.api.core.client.tuan.dto.AddUserBuyChanceRequest;
import com.jd.mallcoo.invitelease.api.core.client.user.ClientUser;
import com.jd.mallcoo.invitelease.api.core.client.user.dto.*;
import com.jd.mallcoo.invitelease.api.core.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.invitelease.common.enums.*;
import com.jd.mallcoo.invitelease.common.utils.DateTimeUtil;
import com.jd.mallcoo.invitelease.common.utils.RedisUtils;
import com.jd.mallcoo.invitelease.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.invitelease.pojo.mongo.invite.*;
import com.jd.mallcoo.invitelease.api.core.repository.mongo.invite.InvitingRecordRepository;
import com.jd.mallcoo.invitelease.api.core.repository.mongo.invite.InvitingActivityRepository;
import com.jd.mallcoo.invitelease.api.core.repository.mongo.invite.InvitingRewardRecordRepository;
import com.jd.mallcoo.invitelease.api.core.repository.mongo.invite.InvitingRewardLogRepository;
import com.jd.mallcoo.invitelease.api.core.repository.mongo.invite.InvitingLogRepository;
import com.jd.mallcoo.invitelease.api.core.repository.mongo.invite.InvitingAuthApplyIDRepository;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.PageRequest;
import org.springframework.data.domain.Pageable;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.atomic.AtomicLong;
import java.util.concurrent.atomic.AtomicReference;
import java.util.stream.Collectors;

/**
 * 邀请服务实现类
 */
@Service
public class InviteService extends ServiceBase {

    @Autowired
    private InvitingActivityRepository invitingActivityRepository;

    @Autowired
    private InvitingRecordRepository invitingRecordRepository;

    @Autowired
    private InvitingRewardRecordRepository invitingRewardRecordRepository;

    @Autowired
    private InvitingRewardLogRepository invitingRewardLogRepository;

    @Autowired
    private InvitingLogRepository invitingLogRepository;

    @Autowired
    private InvitingAuthApplyIDRepository invitingAuthApplyIDRepository;

    @Autowired
    private org.springframework.context.ApplicationContext applicationContext;

    @Autowired
    private ClientUser clientUser;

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
    private EnterpriseClient enterpriseClient;
    @Autowired
    private RedisUtils redisLockService;
    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;


    /**
     * 获取当前生效的邀请活动
     *
     * @param request 邀请活动请求
     * @return 邀请活动响应
     */
    public InvitingActivityResponse getInvitingActivity(InvitingActivityRequest request) {
        try {
            // 构建查询条件
            Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                    .and("Status").is(InviteStatus.ON_LINE.getCode())
                    .and("StartTime").lte(LocalDateTime.now())
                    .and("EndTime").gt(LocalDateTime.now());

            // 根据活动类型过滤
            if (request.getActivityType() != null && request.getActivityType().equals(InviteActivityType.STUDENT_INVITE.getCode())) {
                criteria.and("ActivityType").is(InviteActivityType.STUDENT_INVITE.getCode());
            } else {
                criteria.and("ActivityType").ne(InviteActivityType.STUDENT_INVITE.getCode());
            }

            InvitingActivity activity = invitingActivityRepository.queryOne(criteria);

            if (activity == null) {
                InvitingActivityResponse response = new InvitingActivityResponse();
                response.setCode(0);
                response.setMessage("当前无有效的邀请活动");
                return response;
            }

            // 检查邀请ID是否匹配
            if (request.getInviteID() != null && activity.getId() != request.getInviteID()) {
                InvitingActivityResponse response = new InvitingActivityResponse();
                response.setCode(0);
                response.setMessage("当前无有效的邀请活动");
                return response;
            }

            // 转换为响应模型
            InvitingActivityModel data = convertToActivityModel(activity);

            // 处理阶梯规则中奖励券的剩余量
            boolean isOver = true;
            if (data.getInviteRewardRuleList() != null) {
                for (InviteActivityRewardRuleModel ruleModel : data.getInviteRewardRuleList()) {
                    if (Boolean.TRUE.equals(ruleModel.getIsRewardCoupon()) && ruleModel.getCouponRuleList() != null
                            && ruleModel.getCouponRuleList().stream().anyMatch(couponRule -> couponRule.getRemainCount() != null && couponRule.getRemainCount() <= 0)) {
                        ruleModel.setIsOver(true);
                    }
                    if (!Boolean.TRUE.equals(ruleModel.getIsOver())) {
                        isOver = false;
                    }
                }
            }

            // 处理被邀请人奖励券剩余量
            if (activity.isRewardCouponFriends() && activity.getCouponRuleListFriends() != null
                    && activity.getCouponRuleListFriends().stream().anyMatch(couponRule -> couponRule.getRemainCount() != null && couponRule.getRemainCount() <= 0)) {
                isOver = true;
            }

            data.setIsOver(isOver);

            InvitingActivityResponse response = new InvitingActivityResponse();
            response.setCode(1);
            response.setData(data);
            return response;

        } catch (Exception e) {
            logger.error("获取邀请活动失败", e);
            InvitingActivityResponse response = new InvitingActivityResponse();
            response.setCode(0);
            response.setMessage("获取邀请活动失败：" + e.getMessage());
            return response;
        }
    }

    /**
     * 获取在线的邀请活动
     *
     * @param request 邀请活动请求
     * @return 邀请活动响应
     */
    public InvitingActivityResponse getInvitingActivityByOnLine(InvitingActivityRequest request) {
        try {
            // 构建查询条件
            Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                    .and("Status").is(InviteStatus.ON_LINE.getCode());

            // 根据活动类型过滤
            if (request.getActivityType() != null && request.getActivityType().equals(InviteActivityType.STUDENT_INVITE.getCode())) {
                criteria.and("ActivityType").is(InviteActivityType.STUDENT_INVITE.getCode());
            } else {
                criteria.and("ActivityType").ne(InviteActivityType.STUDENT_INVITE.getCode());
            }

            InvitingActivity activity = invitingActivityRepository.queryOne(criteria);

            if (activity == null) {
                InvitingActivityResponse response = new InvitingActivityResponse();
                response.setCode(0);
                response.setMessage("当前无有效的邀请活动");
                return response;
            }

            // 转换为响应模型
            InvitingActivityModel data = convertToActivityModel(activity);

            // 处理阶梯规则中奖励券的剩余量
            boolean isOver = true;
            if (data.getInviteRewardRuleList() != null) {
                for (InviteActivityRewardRuleModel ruleModel : data.getInviteRewardRuleList()) {
                    if (Boolean.TRUE.equals(ruleModel.getIsRewardCoupon()) && ruleModel.getCouponRuleList() != null
                            && ruleModel.getCouponRuleList().stream().anyMatch(couponRule -> couponRule.getRemainCount() != null && couponRule.getRemainCount() <= 0)) {
                        ruleModel.setIsOver(true);
                    }
                    if (!Boolean.TRUE.equals(ruleModel.getIsOver())) {
                        isOver = false;
                    }
                }
            }

            // 处理被邀请人奖励券剩余量
            if (activity.isRewardCouponFriends() && activity.getCouponRuleListFriends() != null
                    && activity.getCouponRuleListFriends().stream().anyMatch(couponRule -> couponRule.getRemainCount() != null && couponRule.getRemainCount() <= 0)) {
                isOver = true;
            }

            data.setIsOver(isOver);

            InvitingActivityResponse response = new InvitingActivityResponse();
            response.setCode(1);
            response.setData(data);
            return response;

        } catch (Exception e) {
            logger.error("获取在线邀请活动失败", e);
            InvitingActivityResponse response = new InvitingActivityResponse();
            response.setCode(0);
            response.setMessage("获取在线邀请活动失败：" + e.getMessage());
            return response;
        }
    }

    /**
     * 根据商场ID和活动ID获取邀请活动
     *
     * @param mallId 商场ID
     * @param activityId 活动ID
     * @return 邀请活动
     */
    public InvitingActivity getInvitingActivity(Long mallId, Long activityId) {
        try {
            Criteria criteria = Criteria.where("MallID").is(mallId)
                    .and(DBConsts.ID).is(activityId)
                    .and("Status").is(InviteStatus.ON_LINE.getCode())
                    .and("StartTime").lte(LocalDateTime.now())
                    .and("EndTime").gt(LocalDateTime.now());

            return invitingActivityRepository.queryOne(criteria);
        } catch (Exception e) {
            logger.error("获取邀请活动失败: mallId={}, activityId={}", mallId, activityId, e);
            return null;
        }
    }

    /**
     * 获取邀请历史
     *
     * @param request 邀请历史请求
     * @return 邀请历史响应
     */
    public InvitedHistoryResponse getInvitedHistory(InvitedHistoryRequest request) {
        try {
            InvitedHistoryResponse response = new InvitedHistoryResponse();
            InvitedHistoryModel data = new InvitedHistoryModel();
            data.setList(new ArrayList<>());

            // 查询当前有效活动
            Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                    .and("Status").is(InviteStatus.ON_LINE.getCode())
                    .and("StartTime").lte(LocalDateTime.now())
                    .and("EndTime").gt(LocalDateTime.now());

            if (request.getActivityType() != null && request.getActivityType().equals(InviteActivityType.STUDENT_INVITE.getCode())) {
                criteria.and("ActivityType").is(InviteActivityType.STUDENT_INVITE.getCode());
            } else {
                criteria.and("ActivityType").ne(InviteActivityType.STUDENT_INVITE.getCode());
            }

            InvitingActivity activity = invitingActivityRepository.queryOne(criteria);

            if (activity == null) {
                response.setCode(1);
                response.setData(data);
                return response;
            }

            // 统计已奖励次数
            Criteria rewardCriteria = Criteria.where("MallID").is(request.getMallID())
                    .and("ActivityID").is(activity.getId())
                    .and("InviteUID").is(request.getUID())
                    .and("IsReward").is(true);
            long rewardCount = invitingRewardLogRepository.countPrimary(rewardCriteria);

            data.setRewardCount(rewardCount);
            data.setInviteCount(activity.getInvitingCount());
            data.setLimitCount(activity.getRewardUpperLimit());

            // 分页查询邀请记录
            Criteria recordCriteria = Criteria.where("MallID").is(request.getMallID())
                    .and("UID").is(request.getUID())
                    .and("ActivityID").is(activity.getId());

            Pageable pageable = PageRequest.of(
                    request.getPageIndex() > 0 ? request.getPageIndex() - 1 : 0,
                    request.getPageSize() > 0 ? request.getPageSize() : 10,
                    Sort.by(Sort.Direction.DESC, "InviteTime")
            );

            Query recordQuery = new Query(recordCriteria).with(pageable);
            List<InvitingRecord> records = invitingRecordRepository.getMongoTemplate().find(recordQuery, InvitingRecord.class);

            if (records != null) {
                List<InvitedHistoryItemModel> items = records.stream().map(record -> {
                    InvitedHistoryItemModel item = new InvitedHistoryItemModel();
                    item.setInviteNo(record.getInviteNo());
                    item.setName(record.getBeInviteName());
                    
                    // 手机号脱敏
                    String mobile = record.getBeInviteMobile();
                    if (mobile != null && mobile.length() >= 11) {
                        item.setMobile(mobile.substring(0, 3) + "****" + mobile.substring(7));
                    } else {
                        item.setMobile(mobile);
                    }
                    
                    // 时间格式化
                    if (record.getInviteTime() != null) {
                        item.setDateTime(DateTimeUtil.getLocalDateTimeToStr(record.getInviteTime(), "yyyy.MM.dd HH:mm:ss"));
                    }
                    
                    item.setRewardStatus(record.getRewardStatus());
                    item.setRecordStatus(record.getRecordStatus());
                    return item;
                }).collect(Collectors.toList());
                
                data.setList(items);
            }

            response.setCode(1);
            response.setData(data);
            return response;

        } catch (Exception e) {
            logger.error("获取邀请历史失败", e);
            InvitedHistoryResponse response = new InvitedHistoryResponse();
            response.setCode(0);
            response.setMessage("获取邀请历史失败：" + e.getMessage());
            return response;
        }
    }

    /**
     * 获取邀请奖励
     *
     * @param request 邀请记录请求
     * @return 邀请奖励响应
     */
    public InviteRewardResponse getInvitedReward(InvitingRecordRequest request) {
        InviteRewardResponse response = new InviteRewardResponse();

        try {

            // 查询邀请记录
            Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                    .and("UID").is(request.getUID())
                    .and("InviteNo").is(request.getInviteNo());
            
            Query query = new Query(criteria);
            InvitingRecord item = invitingRecordRepository.getMongoTemplate().findOne(query, InvitingRecord.class);
            
            if (item != null) {
                InviteRewardModel data = new InviteRewardModel();
                data.setHasRewardBonus(item.isHasRewardBonus());
                data.setIsRewardCoupon(item.getIsRewardCoupon());
                data.setIsRewardGame(item.getIsRewardGame());
                data.setRewardBonus(item.getRewardBonus());
                
                // 转换奖励券列表
                if (item.getRewardCouponList() != null) {
                    List<RewardedCouponModel> rewardCouponList = item.getRewardCouponList().stream().map(coupon -> {
                        RewardedCouponModel rewardedCoupon = new RewardedCouponModel();
                        rewardedCoupon.setName(coupon.getName());
                        rewardedCoupon.setCount(coupon.getCount());
                        
                        if (coupon.getCouponList() != null) {
                            List<CouponModel> couponList = coupon.getCouponList().stream().map(c -> {
                                CouponModel newCoupon = new CouponModel();
                                newCoupon.setId(c.getId());
                                newCoupon.setVCode(c.getvCode());
                                newCoupon.setEnableTime(DateTimeUtil.getLocalDateTimeToStr(c.getEnableTime(), "yyyy.MM.dd"));
                                newCoupon.setExpiredTime(DateTimeUtil.getLocalDateTimeToStr(c.getExpiredTime(), "yyyy.MM.dd"));
                                return newCoupon;
                            }).collect(Collectors.toList());
                            rewardedCoupon.setCouponList(couponList);
                        }
                        
                        return rewardedCoupon;
                    }).collect(Collectors.toList());
                    
                    data.setRewardCouponList(rewardCouponList);
                }
                
                // 转换奖励游戏列表
                if (item.getRewardGameList() != null) {
                    List<RewardedGameModel> rewardGameList = item.getRewardGameList().stream().map(game -> {
                        RewardedGameModel rewardedGame = new RewardedGameModel();
                        rewardedGame.setId(game.getId());
                        rewardedGame.setName(game.getName());
                        rewardedGame.setCount(game.getCount());
                        if (game.getEnableTime() != null) {
                            rewardedGame.setEnableTime(DateTimeUtil.getLocalDateTimeToStr(game.getEnableTime(), "yyyy.MM.dd"));
                        }
                        if (game.getExpiredTime() != null) {
                            rewardedGame.setExpiredTime(DateTimeUtil.getLocalDateTimeToStr(game.getExpiredTime(), "yyyy.MM.dd"));
                        }
                        return rewardedGame;
                    }).collect(Collectors.toList());
                    
                    data.setRewardGameList(rewardGameList);
                }
                
                response.setCode(1);
                response.setData(data);
            } else {
                response.setCode(1);
            }
            
            return response;
            
        } catch (Exception e) {
            logger.error("获取邀请奖励失败", e);
            response.setCode(0);
            response.setMessage("获取邀请奖励失败：" + e.getMessage());
            return response;
        }
    }

    /**
     * 获取邀请奖励记录
     *
     * @param request 邀请奖励记录请求
     * @return 邀请奖励记录响应
     */
    public InviteRewardRecordResponse getInviteRewardRecord(InviteRewardRecordRequest request) {
        try {
            // 查询邀请奖励记录（邀请人的奖励记录）
            Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                    .and("UID").is(request.getUID())
                    .and("IsBeInviteRecord").is(false);  // 只查询邀请人的奖励记录
            
            if (request.getType() != null) {
                criteria.and("Type").is(request.getType());
            }
            if (request.getActivityID() != null) {
                criteria.and("ActivityID").is(request.getActivityID());
            }
            // 分页
            Pageable pageable = PageRequest.of(
                    request.getPageIndex() > 0 ? request.getPageIndex() - 1 : 0,
                    request.getPageSize() > 0 ? request.getPageSize() : 10,
                    Sort.by(Sort.Direction.DESC, "RewardTime")
            );
            
            Query query = new Query(criteria).with(pageable);
            List<InvitingRewardRecord> records = invitingRewardRecordRepository.getMongoTemplate().find(query, InvitingRewardRecord.class);
            
            List<InviteRewardRecordModel> modelList = records.stream().map(record -> {
                InviteRewardRecordModel model = new InviteRewardRecordModel();
                model.setItemID(record.getItemId());
                model.setName(record.getName());
                model.setPutID(record.getPutId());
                model.setRuleID(record.getRuleId());
                model.setType(record.getType());
                model.setVCode(record.getvCode());
                model.setRewardBonus(record.getRewardBonus());
                model.setRewardTime(DateTimeUtil.getLocalDateTimeToStr(record.getRewardTime(), "yyyy-MM-dd HH:mm:ss"));
                model.setEnableTime(DateTimeUtil.getLocalDateTimeToStr(record.getEnableTime(), "yyyy-MM-dd HH:mm:ss"));
                model.setExpiredTime(DateTimeUtil.getLocalDateTimeToStr(record.getExpiredTime(), "yyyy-MM-dd HH:mm:ss"));
                model.setUrl(record.getUrl());
                return model;
            }).collect(Collectors.toList());
            
            InviteRewardRecordResponse response = new InviteRewardRecordResponse();
            response.setCode(1);
            response.setData(modelList);
            return response;

        } catch (Exception e) {
            logger.error("获取邀请奖励记录失败", e);
            InviteRewardRecordResponse response = new InviteRewardRecordResponse();
            response.setCode(0);
            response.setMessage("获取邀请奖励记录失败：" + e.getMessage());
            return response;
        }
    }

    /**
     * 获取被邀请人用户名
     *
     * @param request 被邀请人用户名请求
     * @return 响应
     */
    public ResponseModel<String> getInvitedUserName(InvitedUserNameRequest request) {
        try {
            ResponseModel<String> response = new ResponseModel<>();
            
            // 查询被邀请人信息
            GetUserRequest getUserRequest = new GetUserRequest(
                request.getMallID(),
                null,  // mobile
                request.getInvitedUID()
            );
            
            var inviteUserResponse =
                clientUser.getUser(getUserRequest);
            
            if (inviteUserResponse.getCode() == 1) {
                UserCModel user = inviteUserResponse.getData();
                if (user != null) {
                    String userName = user.getUserName();
                    if (userName == null || userName.isEmpty()) {
                        userName = user.getNickName();
                    }
                    response.setData(userName);
                    response.setCode(1);
                } else {
                    response.setCode(0);
                }
            } else {
                response.setCode(0);
            }
            
            return response;
            
        } catch (Exception e) {
            logger.error("获取被邀请人用户名失败", e);
            ResponseModel<String> response = new ResponseModel<>();
            response.setCode(0);
            response.setMessage("获取被邀请人用户名失败：" + e.getMessage());
            return response;
        }
    }


    /**
     * 将InvitingActivity转换为InvitingActivityModel
     *
     * @param activity 邀请活动实体
     * @return 邀请活动模型
     */
    private InvitingActivityModel convertToActivityModel(InvitingActivity activity) {
        try {
            InvitingActivityModel model = new InvitingActivityModel();
            model.setId(activity.getId());
            model.setActivityNo(activity.getActivityNo());
            model.setStatus(activity.getStatus());
            model.setMallID(activity.getMallId());
            model.setName(activity.getName());
            model.setInviteDetail(activity.getInviteDetail());
            model.setRewardRule(activity.getRewardRule());
            model.setRewardNote(activity.getRewardNote());
            
            // 分享内容
            if (activity.getShareContent() != null) {
                ShareContentModel shareContentModel = new ShareContentModel();
                shareContentModel.setTitle(activity.getShareContent().getTitle());
                shareContentModel.setDesc(activity.getShareContent().getDesc());
                shareContentModel.setPoster(activity.getShareContent().getPoster());
                model.setShareContent(shareContentModel);
            }
            
            // 时间
            if (activity.getStartTime() != null) {
                model.setStartTime(DateTimeUtil.getLocalDateTimeToStr(activity.getStartTime(), "yyyy-MM-dd HH:mm:ss"));
            }
            if (activity.getEndTime() != null) {
                model.setEndTime(DateTimeUtil.getLocalDateTimeToStr(activity.getEndTime(), "yyyy-MM-dd HH:mm:ss"));
            }
            
            // 微信分享内容
            if (activity.getUserShareContent() != null) {
                ShareContentModel userShareContentModel = new ShareContentModel();
                userShareContentModel.setTitle(activity.getUserShareContent().getTitle());
                userShareContentModel.setDesc(activity.getUserShareContent().getDesc());
                userShareContentModel.setPoster(activity.getUserShareContent().getPoster());
                model.setUserShareContent(userShareContentModel);
            }
            
            // 标准邀请新增字段
            model.setPhoto(activity.getPhoto());
            model.setActivityType(activity.getActivityType());
            model.setBusinessConfigId(activity.getBusinessConfigId());
            model.setBusinessCode(activity.getBusinessCode());
            model.setItSelf(activity.isItSelf());
            
            // 邀请阶梯奖励规则
            if (activity.getInviteRewardRuleList() != null) {
                List<InviteActivityRewardRuleModel> ruleModels = activity.getInviteRewardRuleList().stream().map(rule -> {
                    InviteActivityRewardRuleModel ruleModel = new InviteActivityRewardRuleModel();
                    ruleModel.setInviteRewardRuleNo(rule.getInviteRewardRuleNo());
                    ruleModel.setHasRewardBonus(rule.isHasRewardBonus());
                    ruleModel.setRewardBonus(rule.getRewardBonus());
                    ruleModel.setIsRewardCoupon(rule.isRewardCoupon());
                    ruleModel.setIsRewardGame(rule.isRewardGame());
                    ruleModel.setIsRewardTuan(rule.isRewardTuan());
                    ruleModel.setIsRewardManZeng(rule.isRewardManZeng());
                    ruleModel.setInvitingCount(rule.getInvitingCount());
                    ruleModel.setRewardUpperLimit(rule.getRewardUpperLimit());
                    
                    // 券规则列表
                    if (rule.getCouponRuleList() != null) {
                        List<PutInCouponModel> couponModels = rule.getCouponRuleList().stream().map(coupon -> {
                            PutInCouponModel couponModel = new PutInCouponModel();
                            couponModel.setName(coupon.getName());
                            couponModel.setRemainCount(coupon.getRemainCount());
                            couponModel.setRewardCount(coupon.getRewardCount());
                            couponModel.setYXQ(couponModel.getYXQ());
                            return couponModel;
                        }).collect(Collectors.toList());
                        ruleModel.setCouponRuleList(couponModels);
                    }
                    
                    // 游戏列表
                    if (rule.getRewardGameList() != null) {
                        List<RewardGameModel> gameModels = rule.getRewardGameList().stream().map(game -> {
                            RewardGameModel gameModel = new RewardGameModel();
                            gameModel.setId(game.getId());
                            gameModel.setTypeName(game.getTypeName());
                            gameModel.setName(game.getName());
                            gameModel.setEStartTime(DateTimeUtil.getLocalDateTimeToStr(game.geteStartTime(), "yyyy-MM-dd"));
                            gameModel.setEEndTime(DateTimeUtil.getLocalDateTimeToStr(game.geteEndTime(), "yyyy-MM-dd"));
                            gameModel.setRewardCount(game.getRewardCount());
                            gameModel.setStatus(game.getStatus());
                            gameModel.setUrl(game.getUrl());
                            return gameModel;
                        }).collect(Collectors.toList());
                        ruleModel.setRewardGameList(gameModels);
                    }
                    
                    // 团购列表
                    if (rule.getRewardTuanList() != null) {
                        List<TuanModel> tuanModels = rule.getRewardTuanList().stream().map(tuan -> {
                            TuanModel tuanModel = new TuanModel();
                            tuanModel.setId(tuan.getId());
                            tuanModel.setName(tuan.getName());
                            tuanModel.setMallId(tuan.getMallId());
                            tuanModel.setType(tuan.getType());
                            tuanModel.setTxtType(tuan.getTxtType());
                            tuanModel.setTagName(tuan.getTagName());
                            tuanModel.setGoodsNumber(tuan.getGoodsNumber());
                            tuanModel.setCount(tuan.getCount());
                            return tuanModel;
                        }).collect(Collectors.toList());
                        ruleModel.setRewardTuanList(tuanModels);
                    }
                    
                    // 满赠列表
                    if (rule.getRewardManZengList() != null) {
                        List<ManZengModel> manZengModels = rule.getRewardManZengList().stream().map(manzeng -> {
                            ManZengModel manZengModel = new ManZengModel();
                            manZengModel.setCount(manzeng.getCount());
                            manZengModel.setTxtEnableTime(manzeng.getTxtEnableTime());
                            manZengModel.setTxtShowTime(manzeng.getTxtShowTime());
                            manZengModel.setIBRID(manzeng.getIbrId());
                            manZengModel.setIBRName(manzeng.getIbrName());
                            manZengModel.setIsExtraChance(manzeng.getIsExtraChance());
                            manZengModel.setCalcuRuleDesc(manzeng.getCalcuRuleDesc());
                            manZengModel.setCalcuWayDesc(manzeng.getCalcuWayDesc());
                            manZengModel.setEnableBeginTime(manzeng.getEnableBeginTime());
                            manZengModel.setEnableEndTime(manzeng.getEnableEndTime());
                            manZengModel.setShowBeginTime(manzeng.getShowBeginTime());
                            manZengModel.setShowEndTime(manzeng.getShowEndTime());
                            manZengModel.setState(manzeng.getState());
                            return manZengModel;
                        }).collect(Collectors.toList());
                        ruleModel.setRewardManZengList(manZengModels);
                    }
                    
                    return ruleModel;
                }).collect(Collectors.toList());
                model.setInviteRewardRuleList(ruleModels);
            }
            
            return model;
            
        } catch (Exception e) {
            logger.error("转换邀请活动模型失败", e);
            return null;
        }
    }

    /**
     * 企微邀新成功
     *
     * @param request 企微邀新成功请求
     * @return 响应
     */
    public ResponseModel<String> weChatInviteSuccess(WeChatInvitSuccessRequest request) {
        try {
            // 前置条件验证
            if (request.getInvitedUID() == null || request.getInvitedUID() == 0) {
                ResponseModel<String> response = new ResponseModel<>();
                response.setCode(0);
                response.setMessage("无邀请");
                return response;
            }
            if (request.getUID() == null || request.getUID() == 0) {
                ResponseModel<String> response = new ResponseModel<>();
                response.setCode(0);
                response.setMessage("无用户信息");
                return response;
            }

            // 查询当前有效的企微邀请活动
            Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                    .and("ActivityType").is(InviteActivityType.WX_INVITE.getCode())
                    .and("Status").is(InviteStatus.ON_LINE.getCode())
                    .and("StartTime").lte(LocalDateTime.now())
                    .and("EndTime").gt(LocalDateTime.now());

            InvitingActivity invitingActivity = invitingActivityRepository.queryOne(criteria);

            if (invitingActivity == null) {
                // 记录日志
                InvitingLog log = new InvitingLog();
                log.setBeInviteUID(request.getUID());
                log.setBeInviteMobile("");
                log.setCreateTime(LocalDateTime.now());
                log.setInviteUID(request.getInvitedUID());
                log.setInviteTime(LocalDateTime.now());
                log.setMallId(request.getMallID());
                log.setMsg("当前无有效的企微邀请活动");
                invitingLogRepository.insert(log);

                ResponseModel<String> response = new ResponseModel<>();
                response.setCode(0);
                response.setMessage("当前无有效的企微邀请活动");
                return response;
            }

            // 检查企微二维码配置
            if (invitingActivity.getBusinessConfigId() == null || invitingActivity.getBusinessConfigId() == 0 ||
                invitingActivity.getQrCodeId() == null || invitingActivity.getQrCodeId() == 0) {
                ResponseModel<String> response = new ResponseModel<>();
                response.setCode(0);
                response.setMessage("当前无有效的企微二维码配置");
                return response;
            }

            // 检查是否允许自己邀请自己
            if (request.getInvitedUID().equals(request.getUID()) &&
                (!invitingActivity.isItSelf())) {
                ResponseModel<String> response = new ResponseModel<>();
                response.setCode(0);
                response.setMessage("当前邀新活动，邀请人关注企微不计算邀新名额");
                return response;
            }

            // 检查被邀请人是否已完成当前活动
            Criteria existsCriteria = Criteria.where("MallID").is(request.getMallID())
                    .and("ActivityID").is(invitingActivity.getId())
                    .and("BeInviteUID").is(request.getUID())
                    .and("InviteType").is(InviteRecordType.WX_INVITE.getCode());
            
            boolean inInvited = invitingRecordRepository.exists(existsCriteria);
            if (inInvited) {
                InvitingLog log = new InvitingLog();
                log.setBeInviteUID(request.getUID());
                log.setBeInviteMobile("");
                log.setCreateTime(LocalDateTime.now());
                log.setInviteUID(request.getInvitedUID());
                log.setInviteTime(LocalDateTime.now());
                log.setMallId(request.getMallID());
                log.setMsg("用户" + request.getUID() + "已完成当前邀新任务");
                invitingLogRepository.insert(log);

                ResponseModel<String> response = new ResponseModel<>();
                response.setCode(1);
                response.setMessage("用户" + request.getUID() + "已完成当前邀新任务");
                return response;
            }

            // 检查被邀请人是否已完成其他企微邀新活动（通过二维码Id）
            Criteria existsOldCriteria = Criteria.where("MallID").is(request.getMallID())
                    .and("QrCodeId").is(invitingActivity.getQrCodeId())
                    .and("BeInviteUID").is(request.getUID())
                    .and("InviteType").is(InviteRecordType.WX_INVITE.getCode());
            
            boolean inInvitedOld = invitingRecordRepository.exists(existsOldCriteria);
            if (inInvitedOld) {
                InvitingLog log = new InvitingLog();
                log.setBeInviteUID(request.getUID());
                log.setBeInviteMobile("");
                log.setCreateTime(LocalDateTime.now());
                log.setInviteUID(request.getInvitedUID());
                log.setInviteTime(LocalDateTime.now());
                log.setMallId(request.getMallID());
                log.setMsg("用户" + request.getUID() + "已完成其他邀新任务，企微配置" + invitingActivity.getBusinessConfigId());
                invitingLogRepository.insert(log);

                ResponseModel<String> response = new ResponseModel<>();
                response.setCode(999);
                response.setMessage("您已在其他活动中添加过企微，无法重复参与哦");
                return response;
            }

            // 查询被邀请人用户信息
            GetUserRequest beInviteUserRequest = new GetUserRequest(request.getMallID(), null, request.getUID());

            var beInviteUserResponse = clientUser.getUser(beInviteUserRequest);
            if (beInviteUserResponse.getCode() != 1 || beInviteUserResponse.getData() == null) {
                InvitingLog log = new InvitingLog();
                log.setActivityId(invitingActivity.getId());
                log.setActivityName(invitingActivity.getName());
                log.setBeInviteUID(request.getUID());
                log.setBeInviteMobile("");
                log.setCreateTime(LocalDateTime.now());
                log.setInviteUID(request.getInvitedUID());
                log.setInviteTime(LocalDateTime.now());
                log.setMallId(request.getMallID());
                log.setMsg("被邀请用户不存在," + beInviteUserResponse.getMessage());
                invitingLogRepository.insert(log);

                ResponseModel<String> response = new ResponseModel<>();
                response.setCode(0);
                response.setMessage("被邀请用户不存在," + beInviteUserResponse.getMessage());
                return response;
            }
            UserCModel beInviteUser = beInviteUserResponse.getData();

            // 验证被邀请人是否关注企微
            CheckMcUserIsFollowerRequest checkFollowerRequest = new CheckMcUserIsFollowerRequest();
            checkFollowerRequest.setBusinessConfigId(invitingActivity.getBusinessConfigId());
            checkFollowerRequest.setMcUserId(request.getUID());
            
            var checkFollowerResponse = enterpriseClient.checkMcUserIsFollower(checkFollowerRequest);
            if (checkFollowerResponse.getCode() != 1 || checkFollowerResponse.getData() == null || checkFollowerResponse.getData().getData() == null) {
                String msg = StringUtils.isNotBlank(checkFollowerResponse.getMessage()) ? checkFollowerResponse.getMessage() : "";
                if (checkFollowerResponse.getData() != null && StringUtils.isNotBlank(checkFollowerResponse.getData().getMsg())) {
                    msg += checkFollowerResponse.getData().getMsg();
                }
                
                InvitingLog log = new InvitingLog();
                log.setActivityId(invitingActivity.getId());
                log.setActivityName(invitingActivity.getName());
                log.setBeInviteUID(request.getUID());
                log.setBeInviteMobile(beInviteUser.getMobile());
                log.setCreateTime(LocalDateTime.now());
                log.setInviteUID(request.getInvitedUID());
                log.setInviteTime(LocalDateTime.now());
                log.setMallId(request.getMallID());
                log.setMsg("被邀请用户未查询到企微信息：" + msg);
                invitingLogRepository.insert(log);

                ResponseModel<String> response = new ResponseModel<>();
                response.setCode(0);
                response.setMessage("当前用户未查询到企微信息");
                return response;
            }

            // 查询邀请人会员卡信息
            GetMallCardRequest inviteCardRequest = new GetMallCardRequest();
            inviteCardRequest.setMallID(request.getMallID());
            inviteCardRequest.setUserID(request.getInvitedUID());
            
            var inviteCardResponse = clientUser.getMallCard(inviteCardRequest);

            // 查询邀请人用户信息
            GetUserRequest inviteUserRequest = new GetUserRequest(request.getMallID(), null, request.getInvitedUID());
            var inviteUserResponse = clientUser.getUser(inviteUserRequest);
            
            if (inviteCardResponse.getCode() != 1 || inviteUserResponse.getCode() != 1 ||
                inviteCardResponse.getData() == null || inviteUserResponse.getData() == null) {
                InvitingLog log = new InvitingLog();
                log.setActivityId(invitingActivity.getId());
                log.setActivityName(invitingActivity.getName());
                log.setBeInviteUID(request.getUID());
                log.setBeInviteMobile(beInviteUser.getMobile());
                log.setCreateTime(LocalDateTime.now());
                log.setInviteUID(request.getInvitedUID());
                log.setInviteTime(LocalDateTime.now());
                log.setMallId(request.getMallID());
                log.setMsg("邀请会员不存在," + inviteCardResponse.getMessage());
                invitingLogRepository.insert(log);

                ResponseModel<String> response = new ResponseModel<>();
                response.setCode(0);
                response.setMessage("邀请会员不存在," + inviteCardResponse.getMessage());
                return response;
            }
            GetMallCardResponse inviteCard = inviteCardResponse.getData();
            UserCModel inviteUser = inviteUserResponse.getData();

            // 创建或更新邀请记录
            InvitingRecord inviteRecord = new InvitingRecord();
            inviteRecord.setMallId(request.getMallID());
            inviteRecord.setActivityId(invitingActivity.getId());
            inviteRecord.setActivityNo(invitingActivity.getActivityNo());
            inviteRecord.setActivityName(invitingActivity.getName());
            inviteRecord.setActivityBusinessConfigId(invitingActivity.getBusinessConfigId());
            inviteRecord.setActivityBusinessCode(invitingActivity.getBusinessCode());
            inviteRecord.setQrCodeId(invitingActivity.getQrCodeId());
            inviteRecord.setBeInviteCardNo("");
            inviteRecord.setBeInviteMobile(beInviteUser.getMobile());
            inviteRecord.setBeInviteName(StringUtils.isNotBlank(beInviteUser.getUserName()) ? beInviteUser.getUserName() : beInviteUser.getNickName());
            inviteRecord.setBeInviteUID(request.getUID());
            inviteRecord.setInviteType(InviteRecordType.WX_INVITE.getCode());
            inviteRecord.setInviteCardNo(inviteCard.getCardNo());
            inviteRecord.setInviteMobile(inviteCard.getMobile());
            inviteRecord.setInviteName(inviteUser.getUserName());
            inviteRecord.setInviteTime(LocalDateTime.now());
            inviteRecord.setInviteUID(request.getInvitedUID());
            inviteRecord.setRewardStatus(RewardStatus.NOT_REWARD.getCode());
            inviteRecord.setBeRewardStatus(RewardStatus.WAIT_REWARD.getCode());
            inviteRecord.setInviteNo(String.valueOf(autoIncrementedRepository.getNextId(request.getMallID(), "InvitingRecord", "InviteNo")));

            // 使用分布式锁处理并发
            String lockKey = "InviteReward_" + request.getMallID() + "_" + invitingActivity.getId() + "_" + request.getInvitedUID();
            long totalInviteCount = 0;
            try {
                // 1. 获取分布式锁（自旋等待，直到获取到锁）
                // 超时200毫秒，自动中断（与C#保持一致）
                Boolean lockValue = false;
                while (!lockValue) {
                    lockValue = redisLockService.getLock(lockKey, "1", 200L);
                }
                
                // 2. 原子操作：创建或更新邀请记录
                // 对应C#: inviteRecord = await invitingRecordRepo.FindOneAndUpdateAsync(..., inviteRecord, true);
                inviteRecord = invitingRecordRepository.findAndUpdateOrCreate(inviteRecord);

                // 3. 查询当前总邀请数量
                Criteria totalCriteria = Criteria.where("MallID").is(request.getMallID())
                        .and("ActivityID").is(invitingActivity.getId())
                        .and("InviteUID").is(request.getInvitedUID());

                // 如果 为空 or 不允许 自己邀请自己，则去除邀请人本身
                if(!invitingActivity.isItSelf()){
                    totalCriteria.and("BeInviteUID").ne(request.getInvitedUID());
                }

                totalInviteCount = invitingRecordRepository.countPrimary(totalCriteria);

            } catch (Exception e) {
                logger.error("WeChatInviteSuccess：获取分布式锁失败", e);
                return ResponseModel.error("邀新处理失败：" + e.getMessage());

            } finally {
                // 释放分布式锁
                redisLockService.releaseLock(lockKey);
            }


            // 发放被邀请人奖励
            if (invitingActivity.isHasRewardBonusFriends() || invitingActivity.isRewardCouponFriends() ||
                    invitingActivity.isRewardGameFriends() || invitingActivity.isRewardTuanFriends() ||
                    invitingActivity.isRewardManZengFriends()) {
                // 异步发放被邀请人奖励
                InvitingRecord finalInviteRecord = inviteRecord;
                CompletableFuture.runAsync(() -> {
                    beInviteSendRewardAndSaveToRewardRecord(finalInviteRecord, invitingActivity);
                });
            }

            // 阶梯奖励验证及发放
            if (invitingActivity.getInviteRewardRuleList() != null && !invitingActivity.getInviteRewardRuleList().isEmpty()) {
                InviteRewardRule inviteRewardRule = null;
                AtomicReference<InvitingRewardLog> invitingRewardLog = null;
                AtomicLong rewardLogCount = new AtomicLong();

                // 循环阶梯奖励规则，找出最近可发放规则
                for (InviteRewardRule rewardRule : invitingActivity.getInviteRewardRuleList()) {
                    // 计算当前邀请次数，可执行奖励规则，有可能多次触发发放奖励
                    long invitingCount = totalInviteCount % rewardRule.getInvitingCount();

                    String ruleLockKey = "InviteRewardRule_" + request.getMallID() + "_" +
                            invitingActivity.getId() + "_" + request.getInvitedUID() + "_" +
                            rewardRule.getInviteRewardRuleNo();

                    // 超时200毫秒，自动中断（与C#保持一致）
                    InvitingRecord finalInviteRecord1 = inviteRecord;
                    try {
                        redisLockService.executeWithLock(ruleLockKey, 200L, () -> {
                            // 查询当前规则已奖励次数
                            Criteria rewardLogCriteria = Criteria.where("MallID").is(request.getMallID())
                                    .and("InviteUID").is(request.getInvitedUID())
                                    .and("ActivityID").is(invitingActivity.getId())
                                    .and("IsReward").is(true)
                                    .and("InviteRewardRuleNo").is(rewardRule.getInviteRewardRuleNo());

                            long count = invitingRewardLogRepository.countPrimary(rewardLogCriteria);
                            rewardLogCount.set(count);

                            // 当前规则，达到发放奖励标准，发放奖励
                            if (invitingCount == 0 && rewardLogCount.get() < rewardRule.getRewardUpperLimit()) {
                                // 原子操作：创建或更新奖励日志
                                invitingRewardLog.set(invitingRewardLogRepository.findOneAndUpdateOrCreate(
                                        request.getMallID(),
                                        request.getInvitedUID(),
                                        invitingActivity.getId(),
                                        invitingActivity.getName(),
                                        true,
                                        rewardRule.getInviteRewardRuleNo(),
                                        inviteCard.getMobile(),
                                        rewardRule.getInvitingCount(),
                                        finalInviteRecord1.getId()
                                ));
                            }
                        });
                    }catch (Exception ex){
                        logger.error("WeChatInviteSuccess_InviteRewardRule_：获取分布式锁失败", ex);
                    }

                    if (invitingCount == 0 && rewardLogCount.get() < rewardRule.getRewardUpperLimit()) {
                        inviteRewardRule = rewardRule;

                        inviteRecord.setInvitingRewardLogId(invitingRewardLog.get().getId());
                        inviteRecord.setInviteRewardRuleNo(rewardRule.getInviteRewardRuleNo());

                        // 同一邀请记录多次奖励不重复重置奖励状态
                        if (inviteRecord.getRewardStatus().equals(RewardStatus.NOT_REWARD.getCode())) {
                            inviteRecord.setRewardStatus(RewardStatus.WAIT_REWARD.getCode());
                        }

                        invitingRecordRepository.save(inviteRecord);

                        // 异步发放邀请人奖励
                        InviteRewardRule finalInviteRewardRule = inviteRewardRule;
                        InvitingRecord finalInviteRecord2 = inviteRecord;
                        CompletableFuture.runAsync(() -> {
                            inviteSendRewardAndSaveToRewardRecord(finalInviteRecord2, invitingActivity, invitingRewardLog.get(), finalInviteRewardRule);
                        });
                    }
                }

                if (inviteRewardRule == null) {
                    // 没有可用奖励规则
                    InvitingLog log = new InvitingLog();
                    log.setActivityId(invitingActivity.getId());
                    log.setActivityName(invitingActivity.getName());
                    log.setBeInviteUID(request.getUID());
                    log.setBeInviteMobile(beInviteUser.getMobile());
                    log.setCreateTime(LocalDateTime.now());
                    log.setInviteUID(request.getInvitedUID());
                    log.setInviteTime(LocalDateTime.now());
                    log.setMallId(request.getMallID());
                    log.setMsg("邀请人未符合活动《" + invitingActivity.getName() + "》要求的奖励规则");
                    invitingLogRepository.insert(log);

                    return ResponseModel.error("邀请人未符合活动《" + invitingActivity.getName() + "》要求的奖励规则");
                }

                return ResponseModel.success();
            }

            ResponseModel<String> response = new ResponseModel<>();
            response.setCode(0);
            response.setData("未配置阶梯奖励");
            return response;


        } catch (Exception e) {
            logger.error("企微邀新成功失败", e);
            ResponseModel<String> response = new ResponseModel<>();
            response.setCode(0);
            response.setMessage("企微邀新成功失败：" + e.getMessage());
            return response;
        }
    }

    /**
     * 邀请付费会员成功
     *
     * @param request 邀请成功请求
     * @return 响应
     */
    public ResponseModel<String> inviteMemberPlueSuccess(InvitSuccessRequest request) {
        try {
            if (request.getInvitedUID() == null || request.getInvitedUID() == 0) {
                ResponseModel<String> response = new ResponseModel<>();
                response.setCode(0);
                response.setMessage("无邀请");
                return response;
            }

            // 查询当前有效的邀请活动
            Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                    .and("Status").is(InviteStatus.ON_LINE.getCode())
                    .and("ActivityType").ne(InviteActivityType.STUDENT_INVITE.getCode())
                    .and("StartTime").lte(LocalDateTime.now())
                    .and("EndTime").gt(LocalDateTime.now());

            InvitingActivity invitingActivity = invitingActivityRepository.queryOne(criteria);

            if (invitingActivity == null) {
                InvitingLog log = new InvitingLog();
                log.setBeInviteUID(request.getUID());
                log.setBeInviteMobile(request.getMobile());
                log.setCreateTime(LocalDateTime.now());
                log.setInviteUID(request.getInvitedUID());
                log.setInviteTime(LocalDateTime.now());
                log.setMallId(request.getMallID());
                log.setMsg("当前无有效的邀请活动");
                invitingLogRepository.insert(log);

                ResponseModel<String> response = new ResponseModel<>();
                response.setCode(0);
                response.setMessage("当前无有效的邀请活动");
                return response;
            }

            // 查询邀请人卡信息
            GetMallCardRequest getMallCardRequest = new GetMallCardRequest();
            getMallCardRequest.setMallID(request.getMallID());
            getMallCardRequest.setUserID(request.getInvitedUID());
            var inviteCardRes = clientUser.getMallCard(getMallCardRequest);
            
            // 查询邀请人用户信息
            GetUserRequest inviteUserRequest = new GetUserRequest(request.getMallID(), null, request.getInvitedUID());
            var inviteUserRes = clientUser.getUser(inviteUserRequest);
            
            if (inviteCardRes.getCode() != 1 || inviteUserRes.getCode() != 1) {
                InvitingLog log = new InvitingLog();
                log.setActivityId(invitingActivity.getId());
                log.setActivityName(invitingActivity.getName());
                log.setBeInviteUID(request.getUID());
                log.setBeInviteMobile(request.getMobile());
                log.setCreateTime(LocalDateTime.now());
                log.setInviteUID(request.getInvitedUID());
                log.setInviteTime(LocalDateTime.now());
                log.setMallId(request.getMallID());
                log.setMsg("邀请会员不存在," + inviteCardRes.getMessage());
                invitingLogRepository.insert(log);

                ResponseModel<String> response = new ResponseModel<>();
                response.setCode(0);
                response.setMessage("邀请会员不存在," + inviteCardRes.getMessage());
                return response;
            }

            // 查询被邀请人信息
            GetUserRequest beInviteUserRequest = new GetUserRequest(request.getMallID(), null, request.getUID());
            var beInviteUserRes = clientUser.getUser(beInviteUserRequest);
            
            if (beInviteUserRes.getCode() != 1) {
                InvitingLog log = new InvitingLog();
                log.setActivityId(invitingActivity.getId());
                log.setActivityName(invitingActivity.getName());
                log.setBeInviteUID(request.getUID());
                log.setBeInviteMobile(request.getMobile());
                log.setCreateTime(LocalDateTime.now());
                log.setInviteUID(request.getInvitedUID());
                log.setInviteTime(LocalDateTime.now());
                log.setMallId(request.getMallID());
                log.setMsg("被邀请用户不存在," + beInviteUserRes.getMessage());
                invitingLogRepository.insert(log);

                ResponseModel<String> response = new ResponseModel<>();
                response.setCode(0);
                response.setMessage("被邀请用户不存在," + beInviteUserRes.getMessage());
                return response;
            }

            // 检查该用户是否已被邀请
            Criteria existsCriteria = Criteria.where("MallID").is(request.getMallID())
                    .and("ActivityID").is(invitingActivity.getId())
                    .and("BeInviteUID").is(request.getUID())
                    .and("InviteType").is(InviteRecordType.MEMBER_PLUE.getCode());
            
            boolean inInvited = invitingRecordRepository.exists(existsCriteria);
            if (inInvited) {
                InvitingLog log = new InvitingLog();
                log.setBeInviteUID(request.getUID());
                log.setBeInviteMobile(request.getMobile());
                log.setCreateTime(LocalDateTime.now());
                log.setInviteUID(request.getInvitedUID());
                log.setInviteTime(LocalDateTime.now());
                log.setMallId(request.getMallID());
                log.setMsg("活动" + invitingActivity.getId() + "中用户" + request.getUID() + "手机号" + request.getMobile() + "已存在邀请记录");
                invitingLogRepository.insert(log);

                ResponseModel<String> response = new ResponseModel<>();
                response.setCode(1);
                response.setMessage("活动" + invitingActivity.getId() + "中用户" + request.getUID() + "手机号" + request.getMobile() + "已存在邀请记录");
                return response;
            }

            // 新增或更新邀请记录
            InvitingRecord inviteRecord = new InvitingRecord();
            inviteRecord.setMallId(request.getMallID());
            inviteRecord.setInviteType(InviteRecordType.MEMBER_PLUE.getCode());
            inviteRecord.setActivityId(invitingActivity.getId());
            inviteRecord.setActivityNo(invitingActivity.getActivityNo());
            inviteRecord.setActivityName(invitingActivity.getName());
            inviteRecord.setBeInviteMobile(beInviteUserRes.getData().getMobile());
            inviteRecord.setBeInviteName(beInviteUserRes.getData().getUserName());
            inviteRecord.setBeInviteUID(request.getUID());
            inviteRecord.setInviteCardNo(inviteCardRes.getData().getCardNo());
            inviteRecord.setInviteMobile(inviteCardRes.getData().getMobile());
            inviteRecord.setInviteName(inviteUserRes.getData().getUserName());
            inviteRecord.setInviteTime(LocalDateTime.now());
            inviteRecord.setInviteUID(request.getInvitedUID());
            inviteRecord.setRewardStatus(RewardStatus.NOT_REWARD.getCode());
            inviteRecord.setBeRewardStatus(RewardStatus.WAIT_REWARD.getCode());
            
            // 生成邀请编号
            // String inviteNo = autoIncrementedRepository.getNextCode(
            //     "",
            //     request.getMallID(),
            //     "InvitingRecord",
            //     "InviteNo",
            //     null
            // );
            // inviteRecord.setInviteNo(inviteNo);
            inviteRecord.setInviteNo(String.valueOf(autoIncrementedRepository.getNextId(request.getMallID(), "InvitingRecord", "InviteNo")));

            
            // 保存邀请记录
            invitingRecordRepository.save(inviteRecord);

            ResponseModel<String> response = new ResponseModel<>();
            response.setCode(1);
            response.setData("邀请付费会员成功");
            return response;

        } catch (Exception e) {
            logger.error("邀请付费会员成功失败", e);
            ResponseModel<String> response = new ResponseModel<>();
            response.setCode(0);
            response.setMessage("邀请付费会员成功失败：" + e.getMessage());
            return response;
        }
    }

    /**
     * 获取被邀请奖励记录
     *
     * @param request 邀请奖励记录请求
     * @return 邀请奖励记录响应
     */
    public InviteRewardRecordResponse getBeInviteRewardRecord(InviteRewardRecordRequest request) {
        try {
            // 查询被邀请奖励记录
            Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                    .and("UID").is(request.getUID())
                    .and("IsBeInviteRecord").is(true);  // 只查询被邀请人的奖励记录
            
            if (request.getType() != null) {
                criteria.and("Type").is(request.getType());
            }
            if (request.getActivityID()!= null) {
                criteria.and("ActivityID").is(request.getActivityID());
            }
            // 分页
            Pageable pageable = PageRequest.of(
                    request.getPageIndex() > 0 ? request.getPageIndex() - 1 : 0,
                    request.getPageSize() > 0 ? request.getPageSize() : 10,
                    Sort.by(Sort.Direction.DESC, "RewardTime")
            );
            
            Query query = new Query(criteria).with(pageable);
            List<InvitingRewardRecord> records = invitingRewardRecordRepository.getMongoTemplate().find(query, InvitingRewardRecord.class);
            
            List<InviteRewardRecordModel> modelList = records.stream().map(record -> {
                InviteRewardRecordModel model = new InviteRewardRecordModel();
                model.setItemID(record.getItemId());
                model.setName(record.getName());
                model.setPutID(record.getPutId());
                model.setRuleID(record.getRuleId());
                model.setType(record.getType());
                model.setVCode(record.getvCode());
                model.setRewardBonus(record.getRewardBonus());
                model.setRewardTime(DateTimeUtil.getLocalDateTimeToStr(record.getRewardTime(), "yyyy-MM-dd HH:mm:ss"));
                model.setEnableTime(DateTimeUtil.getLocalDateTimeToStr(record.getEnableTime(), "yyyy-MM-dd HH:mm:ss"));
                model.setExpiredTime(DateTimeUtil.getLocalDateTimeToStr(record.getExpiredTime(), "yyyy-MM-dd HH:mm:ss"));
                model.setUrl(record.getUrl());
                return model;
            }).collect(Collectors.toList());
            
            InviteRewardRecordResponse response = new InviteRewardRecordResponse();
            response.setCode(1);
            response.setData(modelList);
            return response;

        } catch (Exception e) {
            logger.error("获取被邀请奖励记录失败", e);
            InviteRewardRecordResponse response = new InviteRewardRecordResponse();
            response.setCode(0);
            response.setMessage("获取被邀请奖励记录失败：" + e.getMessage());
            return response;
        }
    }

    /**
     * 写入订阅授权ID
     *
     * @param request 授权申请请求
     * @return 响应
     */
    public ResponseModel<Boolean> authApply(AuthApplyRequest request) {
        try {
            if (request.getActivityID() == null || request.getActivityID() <= 0) {
                ResponseModel<Boolean> response = new ResponseModel<>();
                response.setCode(0);
                response.setMessage("参数异常");
                return response;
            }

            // 创建或更新授权ID记录
            Criteria criteria = Criteria.where("ActivityID").is(request.getActivityID())
                    .and("MallID").is(request.getMallID())
                    .and("InviteUID").is(request.getUID());

            InvitingAuthApplyID inviteAuth = new InvitingAuthApplyID();
            inviteAuth.setMallId(request.getMallID());
            inviteAuth.setActivityId(request.getActivityID());
            inviteAuth.setAuthApplyId(request.getAuthApplyId());
            inviteAuth.setInviteUid(request.getUID());
            inviteAuth.setUpdateTime(LocalDateTime.now());

            // 查找并更新，如果不存在则插入
            Query query = new Query(criteria);
            InvitingAuthApplyID existing = invitingAuthApplyIDRepository.getMongoTemplate().findOne(query, InvitingAuthApplyID.class);
            
            if (existing != null) {
                inviteAuth.setId(existing.getId());
                invitingAuthApplyIDRepository.save(inviteAuth);
            } else {
                invitingAuthApplyIDRepository.insert(inviteAuth);
            }

            ResponseModel<Boolean> response = new ResponseModel<>();
            response.setCode(1);
            response.setData(true);
            return response;

        } catch (Exception e) {
            logger.error("写入订阅授权ID失败", e);
            ResponseModel<Boolean> response = new ResponseModel<>();
            response.setCode(0);
            response.setMessage("写入订阅授权ID失败：" + e.getMessage());
            return response;
        }
    }

    /**
     * 补发券
     *
     * @param request 授权申请请求
     * @return 响应
     */
    public ResponseModel<Boolean> reissueCoupon(AuthApplyRequest request) {
        try {
            // 查询邀请活动
            Criteria activityCriteria = Criteria.where("MallID").is(request.getMallID())
                    .and(DBConsts.ID).is(request.getActivityID());
            InvitingActivity invitingActivity = invitingActivityRepository.queryOne(activityCriteria);

            if (invitingActivity == null) {
                ResponseModel<Boolean> response = new ResponseModel<>();
                response.setCode(0);
                response.setMessage("活动不存在");
                return response;
            }

            // 条件：指定商场、活动、用户，且奖励状态为失败或部分成功，且需要奖励券
            Criteria recordCriteria = Criteria.where("MallID").is(request.getMallID())
                    .and("ActivityID").is(request.getActivityID())
                    .and("RewardStatus").in(RewardStatus.NOT_REWARD.getCode(), RewardStatus.WAIT_REWARD.getCode());
            List<InvitingRecord> needReissueRecords = invitingRecordRepository.query(recordCriteria, true);
            if (needReissueRecords == null || needReissueRecords.isEmpty()) {
                ResponseModel<Boolean> response = new ResponseModel<>();
                response.setCode(1);
                response.setData(true);
                response.setMessage("没有需要补发券的记录");
                return response;
            }

            // 遍历需要补发奖励的记录
            for (InvitingRecord record : needReissueRecords) {
                // 判断是否需要发放被邀请人奖励
                if (invitingActivity.isHasRewardBonusFriends()
                        || invitingActivity.isRewardCouponFriends()
                        || invitingActivity.isRewardGameFriends()) {
                    // 被邀请人发放奖励
                    beInviteSendRewardAndSaveToRewardRecord(record, invitingActivity);
                }

                // 阶梯奖励 验证及发放奖励
                // 判断是阶梯奖励邀请活动
                if (invitingActivity.getInviteRewardRuleList() != null
                        && !invitingActivity.getInviteRewardRuleList().isEmpty()) {
                    // 查询当前总共邀请数量
                    long totalInviteCount = invitingRecordRepository.countByMallIdAndActivityIdAndInviteUID(
                            request.getMallID(),
                            invitingActivity.getId(),
                            record.getInviteUID()
                    );

                    InviteRewardRule inviteRewardRule = null;

                    // 循环阶梯奖励规则，找出最近可发放规则
                    for (InviteRewardRule rewardRule : invitingActivity.getInviteRewardRuleList()) {
                        // 查询当前规则已奖励次数
                        long rewardLogCount = invitingRewardLogRepository.countByMallIdAndInviteUidAndActivityIdAndIsRewardAndInviteRewardRuleNo(
                                request.getMallID(),
                                record.getInviteUID(),
                                invitingActivity.getId(),
                                true,
                                rewardRule.getInviteRewardRuleNo()
                        );

                        // 计算当前邀请次数，可执行奖励规则
                        int invitingCount = (int)(totalInviteCount / rewardRule.getInvitingCount());
                        
                        if (invitingCount >= 1 && rewardLogCount < rewardRule.getRewardUpperLimit()) {
                            // 当前规则，达到发放奖励标准，发放奖励
                            inviteRewardRule = rewardRule;

                            // 当前阶梯奖励规则中，当前未奖励记录
                            InvitingRewardLog invitingRewardLog = invitingRewardLogRepository.findOneAndUpdateOrCreate(
                                    request.getMallID(),
                                    record.getInviteUID(),
                                    invitingActivity.getId(),
                                    invitingActivity.getName(),
                                    false,
                                    rewardRule.getInviteRewardRuleNo(),
                                    record.getInviteMobile(),
                                    rewardRule.getInvitingCount(),
                                    record.getId()
                            );

                            record.setInvitingRewardLogId(invitingRewardLog.getId());
                            record.setInviteRewardRuleNo(rewardRule.getInviteRewardRuleNo());

                            // 同一邀请记录多次奖励不重复重置奖励状态
                            if (record.getRewardStatus() == RewardStatus.NOT_REWARD.getCode()) {
                                record.setRewardStatus(RewardStatus.WAIT_REWARD.getCode());
                            }

                            invitingRecordRepository.findOneAndUpdateOrCreate(record);

                            // 邀请人发放奖励
                            inviteSendRewardAndSaveToRewardRecord(record, invitingActivity, invitingRewardLog, inviteRewardRule);
                        }
                    }

                    if (inviteRewardRule == null) {
                        // 没有可用奖励规则
                        InvitingLog invitingLog = new InvitingLog();
                        invitingLog.setActivityId(invitingActivity.getId());
                        invitingLog.setActivityName(invitingActivity.getName());
                        invitingLog.setBeInviteUID(record.getBeInviteUID());
                        invitingLog.setBeInviteMobile(record.getBeInviteMobile());
                        invitingLog.setCreateTime(LocalDateTime.now());
                        invitingLog.setInviteUID(record.getInviteUID());
                        invitingLog.setInviteTime(record.getInviteTime());
                        invitingLog.setMallId(request.getMallID());
                        invitingLog.setMsg("已超过当前活动" + invitingActivity.getName() + "所有阶梯奖励次数");
                        
                        invitingLogRepository.insert(invitingLog);
                        
                        ResponseModel<Boolean> response = new ResponseModel<>();
                        response.setCode(0);
                        response.setMessage("已超过当前活动" + invitingActivity.getName() + "所有阶梯奖励次数");
                        return response;
                    }

                    ResponseModel<Boolean> response = new ResponseModel<>();
                    response.setCode(1);
                    return response;
                }
            }

            ResponseModel<Boolean> response = new ResponseModel<>();
            response.setCode(1);
            response.setData(true);
            return response;

        } catch (Exception e) {
            logger.error("补发券失败", e);
            ResponseModel<Boolean> response = new ResponseModel<>();
            response.setCode(0);
            response.setMessage("补发券失败：" + e.getMessage());
            return response;
        }
    }

    /**
     * 获取用户信息及卡数据
     *
     * @param request 通用请求
     * @return 用户信息及卡数据响应
     */
    public GetUserAndMallCardResponse getUserAndMallCard(CommonRequest request) {
        try {
            GetUserAndMallCardModel data = new GetUserAndMallCardModel();
            GetUserAndMallCardResponse response = new GetUserAndMallCardResponse();

            // 参数校验
            if (request.getMallID() == null || request.getMallID() == 0) {
                response.setCode(0);
                response.setMessage("商场ID不能为空");
                return response;
            }

            if (request.getUID() == null || request.getUID() == 0) {
                response.setCode(0);
                response.setMessage("用户ID不能为空");
                return response;
            }

            // 1. 调用用户服务获取用户信息
            GetUserRequest userRequest = new GetUserRequest(
                    request.getMallID(),
                    null,  // mobile
                    request.getUID()
            );

            var userResponse = clientUser.getUser(userRequest);

            // 检查用户信息返回
            if (userResponse == null || userResponse.getCode() != 1) {
                response.setCode(userResponse != null ? userResponse.getCode() : 0);
                response.setMessage(userResponse != null ? userResponse.getMessage() : "获取用户信息失败");
                return response;
            }

            // 用户信息数据转换
            UserCModel userData = userResponse.getData();
            if (userData != null) {
                data.setAvatar(userData.getAvatar());
                // 使用 DateTimeUtil 转换 LocalDateTime 为字符串，处理 null 值
                if (userData.getBirthday() != null) {
                    data.setBirthday(DateTimeUtil.getLocalDateTimeToStr(userData.getBirthday(), "yyyy-MM-dd HH:mm:ss"));
                }
                data.setMobile(userData.getMobile());
                data.setUserName(userData.getUserName());
                data.setNickName(userData.getNickName());
                data.setGender(userData.getGenderNew());
                data.setEmail(userData.getEmail());
                // 使用 DateTimeUtil 转换 LocalDateTime 为字符串，处理 null 值
                if (userData.getCreateTime() != null) {
                    data.setRegisterTime(DateTimeUtil.getLocalDateTimeToStr(userData.getCreateTime(), "yyyy-MM-dd HH:mm:ss"));
                }
                data.setIDNum(userData.getIdNum());
            }

            // 2. 调用用户服务获取会员卡信息
            GetMallCardRequest mallCardRequest = new GetMallCardRequest();
            mallCardRequest.setMallID(request.getMallID());
            mallCardRequest.setUserID(request.getUID());
            mallCardRequest.setiSRealBonus(request.getIsRealBonus() != null ? request.getIsRealBonus() : false);

            var mallCardResponse = clientUser.getMallCard(mallCardRequest);

            // 检查会员卡信息返回（注意：即使获取卡信息失败，只要用户信息成功，也返回用户信息）
            if (mallCardResponse != null && mallCardResponse.getCode() == 1) {
                GetMallCardResponse mallCardData = mallCardResponse.getData();
                if (mallCardData != null) {
                    data.setCardLevel(mallCardData.getCardLevel());
                    data.setCardNo(mallCardData.getCardNo());
                    data.setCardPhoto(mallCardData.getCardPhoto());
                    data.setCardTitle(mallCardData.getCardTitle());
                    data.setCardTitleUP(mallCardData.getCardTitleUP());
                    data.setCardTypeID((long)mallCardData.getCardTypeID());
                    data.setCardDegreedeBonus(mallCardData.getCardDegreedeBonus());
                    data.setTotalBonus(mallCardData.getTotalBonus());
                    data.setTotalConsume(mallCardData.getTotalConsume());
                    data.setUpdateBonus(mallCardData.getUpdateBonus());
                    data.setBonus(mallCardData.getBonus());
                    data.setQrCode(mallCardData.getQrCode());
                    data.setRefID(mallCardData.getRefID());
                }
            }

            response.setCode(1);
            response.setData(data);
            return response;

        } catch (Exception e) {
            logger.error("获取用户信息及卡数据失败: mallId={}, uid={}", 
                    request.getMallID(), request.getUID(), e);
            GetUserAndMallCardResponse response = new GetUserAndMallCardResponse();
            response.setCode(0);
            response.setMessage("获取用户信息及卡数据失败：" + e.getMessage());
            return response;
        }
    }

    /**
     * 获取邀请人信息（完整实现）
     *
     * @param request 被邀请用户请求
     * @return 被邀请用户响应
     */
    public InvitedUserResponse getInvitedUser(InvitedUserRequest request) {
        try {
            InvitedUserResponse response = new InvitedUserResponse();

            // 查询邀请人用户信息
            GetUserRequest getUserRequest = new GetUserRequest(
                request.getMallID(),
                null,  // mobile
                request.getInvitedUID()
            );

            var inviteUserResponse = clientUser.getUser(getUserRequest);

            if (inviteUserResponse == null || inviteUserResponse.getCode() != 1) {
                response.setCode(inviteUserResponse != null ? inviteUserResponse.getCode() : 0);
                response.setMessage(inviteUserResponse != null ? inviteUserResponse.getMessage() : "获取用户信息失败");
                return response;
            }

            UserCModel userData = inviteUserResponse.getData();
            if (userData == null) {
                response.setCode(0);
                response.setMessage("用户信息不存在");
                return response;
            }

            InvitedUserModel data = new InvitedUserModel();
            data.setID(userData.getId());
            data.setUserName(userData.getUserName());
            data.setAvatar(userData.getAvatar());
            data.setNickName(userData.getNickName());

            response.setCode(1);
            response.setData(data);
            return response;

        } catch (Exception e) {
            logger.error("获取邀请人信息失败", e);
            InvitedUserResponse response = new InvitedUserResponse();
            response.setCode(0);
            response.setMessage("获取邀请人信息失败：" + e.getMessage());
            return response;
        }
    }

    /**
     * 获取活动和邀请人信息（完整实现）
     * 对应 Net 版本：source/Mc.Invite.Service/Mc.Invite.ClientApp.Service/InviteService.cs GetActivityAndInvitedUser 方法
     *
     * @param request 被邀请用户请求
     * @return 活动和邀请人响应
     */
    public ActivityInvitedUserResponse getActivityAndInvitedUser(InvitedUserRequest request) {
        try {
            ActivityInvitedUserResponse response = new ActivityInvitedUserResponse();

            // 1. 查询邀请人卡信息 - Net 版本先查询卡信息
            GetMallCardRequest getMallCardRequest = new GetMallCardRequest();
            getMallCardRequest.setMallID(request.getMallID());
            getMallCardRequest.setUserID(request.getInvitedUID());
            getMallCardRequest.setiSRealBonus(false);

            var inviteCardResponse = clientUser.getMallCard(getMallCardRequest);

            if (inviteCardResponse == null || inviteCardResponse.getCode() != 1) {
                response.setCode(inviteCardResponse != null ? inviteCardResponse.getCode() : 0);
                response.setMessage(inviteCardResponse != null ? inviteCardResponse.getMessage() : "获取邀请人卡信息失败");
                return response;
            }

            // 2. 查询邀请人用户信息
            GetUserRequest getUserRequest = new GetUserRequest(
                request.getMallID(),
                null,  // mobile
                request.getInvitedUID()
            );

            var inviteUserResponse = clientUser.getUser(getUserRequest);

            if (inviteUserResponse == null || inviteUserResponse.getCode() != 1) {
                response.setCode(inviteUserResponse != null ? inviteUserResponse.getCode() : 0);
                response.setMessage(inviteUserResponse != null ? inviteUserResponse.getMessage() : "获取邀请人信息失败");
                return response;
            }

            UserCModel userData = inviteUserResponse.getData();
            if (userData == null) {
                response.setCode(0);
                response.setMessage("邀请人信息不存在");
                return response;
            }

            // 3. 查询当前有效活动
            Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                    .and("Status").is(InviteStatus.ON_LINE.getCode())
                    .and("StartTime").lte(LocalDateTime.now())
                    .and("EndTime").gt(LocalDateTime.now());

            if (request.getActivityType() != null && request.getActivityType().equals(InviteActivityType.STUDENT_INVITE.getCode())) {
                criteria.and("ActivityType").is(InviteActivityType.STUDENT_INVITE.getCode());
            } else {
                criteria.and("ActivityType").ne(InviteActivityType.STUDENT_INVITE.getCode());
            }

            InvitingActivity activity = invitingActivityRepository.queryOne(criteria);

            if (activity == null) {
                response.setCode(0);
                response.setMessage("当前无有效的邀请活动");
                return response;
            }

            // 4. 转换活动模型
            InvitingActivityModel activityModel = convertToActivityModel(activity);

            // 5. 处理阶梯规则中奖励券的剩余量
            boolean isOver = true;
            if (activityModel.getInviteRewardRuleList() != null) {
                for (InviteActivityRewardRuleModel ruleModel : activityModel.getInviteRewardRuleList()) {
                    if (Boolean.TRUE.equals(ruleModel.getIsRewardCoupon()) && ruleModel.getCouponRuleList() != null
                            && ruleModel.getCouponRuleList().stream().anyMatch(couponRule -> couponRule.getRemainCount() != null && couponRule.getRemainCount() <= 0)) {
                        ruleModel.setIsOver(true);
                    }
                    if (!Boolean.TRUE.equals(ruleModel.getIsOver())) {
                        isOver = false;
                    }
                }
            }

            // 6. 处理被邀请人奖励券剩余量
            if (activity.isRewardCouponFriends() && activity.getCouponRuleListFriends() != null
                    && activity.getCouponRuleListFriends().stream().anyMatch(couponRule -> couponRule.getRemainCount() != null && couponRule.getRemainCount() <= 0)) {
                isOver = true;
            }

            // 7. 获取企微二维码（如果是企微邀请活动）
            // Net 版本通过 EnterpriseAPIClient.GetInstance.GetBusinessConfig 获取
            String wxCode = "";
            if (activity.getActivityType() == InviteActivityType.WX_INVITE.getCode()
                && activity.getBusinessConfigId() != null
                && activity.getBusinessConfigId() > 0) {
                
                try {
                    // 调用企微客户端获取配置信息
                    GetBusinessConfigRequest businessConfigRequest = new GetBusinessConfigRequest();
                    businessConfigRequest.setBusinessConfigId(activity.getBusinessConfigId());
                    
                    var businessConfigResponse = enterpriseClient.getBusinessConfig(businessConfigRequest);
                    
                    if (businessConfigResponse != null && businessConfigResponse.getCode() == 1
                        && businessConfigResponse.getData() != null) {
                        GetBusinessConfigModel businessModel = businessConfigResponse.getData().getData();
                        if (businessModel != null) {
                            wxCode = businessModel.getWeiXinQrCode();
                            logger.info("成功获取企微二维码，BusinessConfigId: {}, QrCode: {}",
                                    activity.getBusinessConfigId(), wxCode);
                        }
                    }
                } catch (Exception e) {
                    logger.error("获取企微二维码失败，BusinessConfigId: {}",
                            activity.getBusinessConfigId(), e);
                }
            }

            // 8. 组装返回数据
            ActivityInvitedUserModel data = new ActivityInvitedUserModel();
            data.setID(userData.getId());
            data.setUserName(userData.getUserName());
            data.setAvatar(userData.getAvatar());
            data.setNickName(userData.getNickName());
            data.setBusinessConfigId(activity.getBusinessConfigId() != null ? activity.getBusinessConfigId() : 0);
            data.setWeiXinQrCode(wxCode);
            data.setItSelf(activity.isItSelf());
            data.setIsOver(isOver);

            response.setCode(1);
            response.setData(data);
            return response;

        } catch (Exception e) {
            logger.error("获取活动和邀请人信息失败: mallId={}, invitedUID={}",
                    request.getMallID(), request.getInvitedUID(), e);
            ActivityInvitedUserResponse response = new ActivityInvitedUserResponse();
            response.setCode(0);
            response.setMessage("获取活动和邀请人信息失败：" + e.getMessage());
            return response;
        }
    }

    //region 被邀请奖励发放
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
            invitingRecordRepository.updateBeInviteRewardFields(record);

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

                var modifyRes = clientUser.ModifyVipBonus(bonusRequest);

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
                        invitingActivityRepository.reduceCouponRuleRemainCount(activity.getId(), ruleIndex, couponRule.getRewardCount());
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
    //endregion end 被邀请奖励发放

    //region 邀请人奖励发放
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
                    irewardLog = invitingRewardLogRepository.findByMallIdAndInviteUidAndActivityIdAndIsRewardAndInviteCountLessThan(
                            record.getMallId(),
                            record.getInviteUID(),
                            activity.getId(),
                            false,
                            activity.getInvitingCount());
                } else {
                    irewardLog = invitingRewardLogRepository.findByMallIdAndInviteUidAndActivityIdAndIsRewardAndInviteCountLessThanAndRuleNo(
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
//                invitingRewardLogRepository.updateRewardStatus(irewardLog.getId(), irewardLog.getRewardStatus());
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
            invitingRecordRepository.updateInviteRewardFields(record);

            invitingRewardLogRepository.updateRewardLogFields(irewardLog);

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

                var modifyRes = clientUser.ModifyVipBonus(bonusRequest);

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
                        invitingActivityRepository.reduceCouponRuleRemainCount(activity.getId(), rewardRuleIndex, ruleIndex, couponRule.getRewardCount());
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

    //endregion end 邀请人奖励发放

    //region 发消息

    /**
     * 邀请人活动发送消息
     * @param rewardLog 奖励日志对象
     */
    public void inviteActivitySendMessage(InvitingRewardLog rewardLog) {

        // 查询被邀请人信息
        var userInfo = clientUser.getUser(new GetUserRequest(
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
                InvitingAuthApplyID authApplyRes = invitingAuthApplyIDRepository.queryOne(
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
        var beInviteUser = clientUser.getUser(new GetUserRequest(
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
                InvitingAuthApplyID authApplyRes = invitingAuthApplyIDRepository.queryOne(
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

}