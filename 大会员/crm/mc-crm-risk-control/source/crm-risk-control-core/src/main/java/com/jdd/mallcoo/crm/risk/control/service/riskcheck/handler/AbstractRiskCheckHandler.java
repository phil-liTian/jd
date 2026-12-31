package com.jdd.mallcoo.crm.risk.control.service.riskcheck.handler;

import com.alibaba.fastjson.JSON;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBlacklistRule;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBlacklistRuleBusiness;
import com.jdd.mallcoo.crm.risk.control.entity.RiskSetting;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserRecord;
import com.jdd.mallcoo.crm.risk.control.enums.BonusActionEnum;
import com.jdd.mallcoo.crm.risk.control.enums.CommonEnum;
import com.jdd.mallcoo.crm.risk.control.enums.UserActionEnum;
import com.jdd.mallcoo.crm.risk.control.enums.UserRiskTypeEnum;
import com.jdd.mallcoo.crm.risk.control.repository.RiskBlacklistRuleBusinessRepository;
import com.jdd.mallcoo.crm.risk.control.repository.RiskBlacklistRuleRepository;
import com.jdd.mallcoo.crm.risk.control.repository.RiskSettingRepository;
import com.jdd.mallcoo.crm.risk.control.repository.RiskUserRecordRepository;
import com.jdd.mallcoo.crm.risk.control.service.riskcheck.RiskCheckParam;
import com.jdd.mallcoo.crm.risk.control.service.riskcheck.RiskCheckResult;
import org.apache.commons.lang3.BooleanUtils;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.CollectionUtils;

import javax.annotation.Nullable;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;
import java.util.stream.Stream;

/**
 * 风控检查 handler <br/>
 * 1. 超上限积分处理方式和异常积分处理方式不同时，按人工审核处理。 <br/>
 * 2. 规则优先级：（黑名单用户触发以下风控直接驳回 or 白名单用户不受以下规则限制） > 黑名单限制规则 > （超上限积分处理方式 or 异常积分处理方式）
 *
 * @author yuanchengman
 * @date 2020-12-11
 */
public abstract class AbstractRiskCheckHandler {

    private final static InheritableThreadLocal<RiskSetting> RISK_SETTING_THREAD_LOCAL = new InheritableThreadLocal<>();
    private final static InheritableThreadLocal<UserRiskTypeEnum> USER_RISK_TYPE_THREAD_LOCAL = new InheritableThreadLocal<>();

    private final static InheritableThreadLocal<RiskUserRecord> RISK_USER_RECORD_LOCAL = new InheritableThreadLocal<>();

    @Autowired
    private RiskSettingRepository riskSettingRepository;

    @Autowired
    private RiskUserRecordRepository riskUserRecordRepository;

    @Autowired
    protected RiskBlacklistRuleRepository riskBlacklistRuleRepository;
    @Autowired
    protected RiskBlacklistRuleBusinessRepository riskBlacklistRuleBusinessRepository;

    /**
     * 使用积分所有的积分类型
     */
    protected static final Map<Integer, String> USE_BONUS_ACTIVE = Map.ofEntries(
            Map.entry(2000, "其他"),
            Map.entry(1025, "积分抵线下消费"),
            Map.entry(1003, "积分游戏"),
            Map.entry(1022, "抽奖积分兑换"),
            Map.entry(1002, "活动扣积分"),
            Map.entry(1010, "积分抵团购"),
            Map.entry(1000, "礼品兑换"),
            Map.entry(1001, "电商"),
            Map.entry(1006, "积分换电影票"),
            Map.entry(1009, "积分抵停车费"),
            Map.entry(1034, "买单金额抵扣"),
            Map.entry(1035, "物品租借抵扣"),
            Map.entry(1024, "满赠扣除积分"),
            Map.entry(2028, "付费会员退款退权益"),
            Map.entry(1037, "云闪付多倍积分扣减"),
            Map.entry(100, "微信合并会员卡"),
            Map.entry(1033, "兑换金币"),
            Map.entry(1036, "会员礼品站抵扣"),
            Map.entry(2001, "线下积分"),
            Map.entry(1004, "积分换停车券"),
            Map.entry(1005, "积分换现金券"),
            Map.entry(1031, "预定车位"),
            Map.entry(1032, "延长预约车位"),
            Map.entry(1007, "畅销商品预定"),
            Map.entry(1008, "服务预定"),
            Map.entry(1028, "积分免密抵停车费")
    );

    /**
     * 加积分所有的积分类型
     */
    protected static final Map<Integer, String> ADD_BONUS_ACTIVE = Map.ofEntries(
            Map.entry(2000, "其他"),
            Map.entry(7, "签到发放积分"),
            Map.entry(10, "新用户奖励积分"),
            Map.entry(12, "完善个人资料"),
            Map.entry(13, "回答问卷"),
            Map.entry(5, "游戏发放积分"),
            Map.entry(6, "抽奖发放积分"),
            Map.entry(23, "促销奖励"),
            Map.entry(22, "满赠赠送积分"),
            Map.entry(102, "支付宝专用金奖励积分"),
            Map.entry(27, "兑换获得金币"),
            Map.entry(2001, "线下积分"),
            Map.entry(26, "第三方签到积分"),
            Map.entry(11, "手机验证奖励"),
            Map.entry(8, "参与活动发放积分"),
            Map.entry(9, "参与团购发放积分"),
            Map.entry(17, "发表评论"),
            Map.entry(18, "使用优惠券"),
            Map.entry(19, "使用团购券")
    );

    /**
     * 下一个handler
     */
    private AbstractRiskCheckHandler next;

    public final void setNext(AbstractRiskCheckHandler next) {
        this.next = next;
    }

    /**
     * 查询风控基础配置
     *
     * @param groupId 集团id
     * @return
     */
    protected final RiskSetting getRiskSetting(Long groupId, Long projectId) {
        if (projectId == null) {
            projectId = 0L;
        }
        if (projectId.equals(0) || projectId.equals(0L)) {
            //        RiskSetting riskSetting = RISK_SETTING_THREAD_LOCAL.get();
            //        if (riskSetting != null) {
            //            return riskSetting;
            //        }
            RiskSetting riskSetting = riskSettingRepository.getByGroupId(groupId, projectId);
            riskSetting = Optional.ofNullable(riskSetting).orElse(new RiskSetting());
            //RISK_SETTING_THREAD_LOCAL.set(riskSetting);
            return riskSetting;
        } else {
            RiskSetting riskSetting = riskSettingRepository.getByGroupId(groupId, projectId);
            return riskSetting;
        }

    }

    /**
     * 查询用户风险类型
     *
     * @param riskUserRecord
     * @return
     */
    protected final UserRiskTypeEnum getUserRiskType(RiskUserRecord riskUserRecord) {
        //UserRiskTypeEnum userRiskTypeEnum = UserRiskTypeEnum.NONE;
        Integer userRiskType = riskUserRecord == null ? 0 : riskUserRecord.getBlackWhite();
        UserRiskTypeEnum userRiskTypeEnum = CommonEnum.getEnum(userRiskType, UserRiskTypeEnum.class);
        LocalDateTime now = LocalDateTime.now();
        boolean isBLACK = false;//是否在当前期内
        if (riskUserRecord != null) {
            //判断是否在当前期内
            if (riskUserRecord.getStartTime() == null || riskUserRecord.getEndTime() == null) {
                isBLACK = true;
            } else {
                isBLACK = riskUserRecord.getStartTime().isBefore(now) && riskUserRecord.getEndTime().isAfter(now);
            }
        }
        if (isBLACK) {
            return userRiskTypeEnum;
        } else {
            return UserRiskTypeEnum.NONE;
        }

    }

//    protected final RiskUserRecord geRiskUserRecord(Long groupId, Long userId, String mobile) {
//        RiskUserRecord myRiskUserRecord = RISK_USER_RECORD_LOCAL.get();
//        if (myRiskUserRecord != null) {
//            return myRiskUserRecord;
//        }
//        if (userId == null) userId = 0L;
//        if (userId.longValue() == 0 && StringUtils.isBlank(mobile)) {
//            return null;
//        }
//        RiskUserRecord riskUserRecord = null;
//        if (userId.longValue() > 0) {
//            riskUserRecord = riskUserRecordRepository.getByUserId(groupId, userId);
//            if (riskUserRecord != null) {
//                if (myRiskUserRecord == null) {
//                    RISK_USER_RECORD_LOCAL.set(riskUserRecord);
//                }
//            }
//        }
//        if (riskUserRecord == null) {
//            riskUserRecord = riskUserRecordRepository.getByMobile(groupId, mobile);
//            if (riskUserRecord != null) {
//                if (myRiskUserRecord == null) {
//                    RISK_USER_RECORD_LOCAL.set(riskUserRecord);
//                }
//            }
//        }
//
//        return riskUserRecord;
//    }

    protected final RiskCheckResult handleNext(@NotNull RiskCheckResult result, @NotNull RiskCheckParam param, RiskUserRecord riskUserRecord, List<RiskBlacklistRule> userRiskBlacklistRuleList) {
        if (next == null) {
            return result;
        }

        return next.handle(result, param, riskUserRecord, userRiskBlacklistRuleList);
    }

    protected final RiskCheckResult handleNext(@NotNull RiskCheckResult result, @NotNull RiskCheckParam param, @Nullable Boolean finished, RiskUserRecord riskUserRecord, List<RiskBlacklistRule> userRiskBlacklistRuleList) {
        if (BooleanUtils.isTrue(finished)) {
            return result;
        }

        return handleNext(result, param, riskUserRecord, userRiskBlacklistRuleList);
    }

    protected final void setRiskRuleMsg(RiskCheckResult result, List<String> exMsgList) {
        List<String> oldExMsgList = result.getRiskRuleMsg();
        if (CollectionUtils.isEmpty(oldExMsgList)) {
            oldExMsgList = new ArrayList<>();
        }
        result.setRiskRuleMsg(Stream.of(oldExMsgList, exMsgList).flatMap(t -> t.stream()).collect(Collectors.toList()));
    }

    /**
     * 清理线程内存，避免内存泄漏；或线程被重用时读取到垃圾数据。
     */
    public void clearThreadLocal() {
        RISK_SETTING_THREAD_LOCAL.remove();
        USER_RISK_TYPE_THREAD_LOCAL.remove();
    }

    /**
     * 风控检查 handler 具体处理方法
     *
     * @param result 风控检查结果
     * @param param  风控检查参数
     * @return
     */
    public abstract RiskCheckResult handle(@NotNull RiskCheckResult result, @NotNull RiskCheckParam param, RiskUserRecord riskUserRecord, List<RiskBlacklistRule> userRiskBlacklistRuleList);


    //region 积分需要审核
    public boolean checkBonus_audit(RiskUserRecord riskUserRecord, RiskCheckParam param, List<RiskBlacklistRule> userRiskBlacklistRuleList) {
        if (param.getBonus().compareTo(BigDecimal.ZERO) <= 0 || riskUserRecord == null) {
            return true;
        }
        //if (StringUtils.isNotBlank(riskUserRecord.getRuleIds())) {
        if (!CollectionUtils.isEmpty(userRiskBlacklistRuleList)) {
//            List<Long> ruleIds = JSON.parseArray(riskUserRecord.getRuleIds(), Long.class);
//            if (CollectionUtils.isEmpty(ruleIds)) {
//                return true;
//            }
            List<RiskBlacklistRule> riskBlacklistRuleByIdsList = userRiskBlacklistRuleList.stream().filter(f -> f.getBlackRuleList() == 5).collect(Collectors.toList());
            //riskBlacklistRuleRepository.getRiskBlacklistRuleByIdsList(riskUserRecord.getGroupId(), param.getProjectId(), ruleIds, 5);
            if (!CollectionUtils.isEmpty(riskBlacklistRuleByIdsList)) {
                for (var item : riskBlacklistRuleByIdsList) {
                    if (item.getRuleType() == 1) {
                        RiskBlacklistRuleBusiness riskBlacklistRuleBusiness = riskBlacklistRuleBusinessRepository.getRiskBlacklistRuleBusiness(param.getGroupId(), param.getProjectId(), item.getId(), 1);
                        if (riskBlacklistRuleBusiness != null) {
                            return false;
                        }
                    } else {
                        if (StringUtils.isNotBlank(item.getBonusSource())) {
                            List<Integer> myBonusSource = JSON.parseArray(item.getBonusSource(), Integer.class);
                            if (!CollectionUtils.isEmpty(myBonusSource)) {
                                if (param.getBonusAction() == BonusActionEnum.COST.getCode()) {
                                    if (myBonusSource.contains(1)) {
                                        return false;
                                    }
                                } else {
                                    if (myBonusSource.contains(2)) {
                                        return false;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        return true;
    }

    //endregion

}
