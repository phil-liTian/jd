package com.jd.mallcoo.crm.business.bonus.center.tactic;

import cn.hutool.core.collection.CollectionUtil;
import cn.hutool.core.lang.Tuple;
import com.jd.mallcoo.common.core.message.MessageBuilder;
import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.crm.business.BonusBiz;
import com.jd.mallcoo.crm.business.bonus.center.BonusTacticSuper;
import com.jd.mallcoo.crm.client.vo.RiskCheckResult;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.api.BonusBizCodeEnum;
import com.jd.mallcoo.crm.code.api.MemberCodeEnum;
import com.jd.mallcoo.crm.code.api.RiskCodeEnum;
import com.jd.mallcoo.crm.common.sequence.AutoIncrementBiz;
import com.jd.mallcoo.crm.common.utils.MessageFormatUtil;
import com.jd.mallcoo.crm.contract.request.consume.ConsumePayCModel;
import com.jd.mallcoo.crm.contract.response.dto.BonusActivityRuleInfoDTO;
import com.jd.mallcoo.crm.contract.response.dto.ModifyMemberBonusDTO;
import com.jd.mallcoo.crm.domain.*;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.message.model.BonusLimitEvent;
import com.jd.mallcoo.crm.openapi.contract.RiskCheckRequest;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.pojo.json.BonusActivityRuleInfo;
import com.jd.mallcoo.crm.pojo.json.RuleItem;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.BooleanUtils;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.annotation.Scope;
import org.springframework.stereotype.Component;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.DayOfWeek;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.atomic.AtomicBoolean;
import java.util.stream.Collectors;


@Component
@Scope("prototype")
public class ConsumeTac extends BonusTacticSuper {

    //region 仓储
    @Autowired
    private BonusRuleSettingRepository bonusRuleSettingRepository;
    @Autowired
    private BonusConfigRepository bonusConfigRepository;
    @Autowired
    private BonusHistoryUserRepository bonusHistoryUserRepository;
    @Autowired
    private ShopRepository shopRepository;
    @Autowired
    private CategoryRepository categoryRepository;
    @Autowired
    private ProjectRepository projectRepository;
    @Autowired
    private BonusClearRuleRepository bonusClearRuleRepository;
    @Autowired
    private MemberRepository memberRepository;
    @Autowired
    private UserInfoRepository userInfoRepository;
    @Autowired
    private BonusActivityRuleRepository bonusActivityRuleRepository;
    @Autowired
    private ConsumeUserActivityPeriodRepo consumeUserActivityPeriodRepo;
    @Autowired
    private BonusRuleRepository bonusRuleRepository;
    @Autowired
    private BonusRepository bonusRepository;
    @Autowired
    private BonusBiz bonusBiz;
    @Autowired
    private BonusActivityRuleHistoryRepository bonusActivityRuleHistoryRepository;
    @Autowired
    private BonusRuleHistoryRepository bonusRuleHistoryRepository;
    @Autowired
    private AutoIncrementBiz autoIncrementBiz;

    @Autowired
    private ExecutorService coreThreadPool;

    @Autowired
    private MessageKeeperContext messageKeeperContext;

    //endregion

    DateTimeFormatter fmt = DateTimeFormatter.ofPattern("yyyy-MM-dd 00:00:00");
    DateTimeFormatter fmt1 = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
    DateTimeFormatter date = DateTimeFormatter.ofPattern("yyyy-MM-dd");
    DateTimeFormatter dateOne = DateTimeFormatter.ofPattern("yyyy-MM-01");

    @Override
    public BizResult<ModifyMemberBonusDTO> Handling(BonusCenterEntity entity) {
        BizResult<ModifyMemberBonusDTO> res = new BizResult<>();
        res.data = new ModifyMemberBonusDTO();
        res.data.cardTypeId = entity.getCardTypeId();
        var bonusConfig = bonusConfigRepository.GetBonusConfig(entity.getBonusPoolID());

        var mallcard1 = memberRepository.getNormalMember(entity.getGroupID(), entity.getMemberPoolID(), entity.getUserID());

        if (mallcard1 == null) {
            return new BizResult(MemberCodeEnum.MEMBER_NOT_EXIST.getCode(), MemberCodeEnum.MEMBER_NOT_EXIST.getDesc());
        }

        LocalDateTime currentTime = LocalDateTime.now();
        //消费积分规则匹配
        BonusRuleSelectedEntity firstBonus = getRuleBonus(entity.getGroupID(), entity.getProjectID(), entity.getMemberPoolID(), entity.getShopID(), entity.getCost(), entity.getUserID(), entity.getBonusTime(), entity.getBonusPoolID(), mallcard1);
        res.data.setBasicConsumeBonus(firstBonus.getBonus());

        //判断操作是否重复提交
        var bonushistory = bonusHistoryUserRepository.getByBonusActionAndRefID(entity.getProjectID(), entity.getBonusAction(), entity.getRefId());
        if (bonushistory != null) {
            return new BizResult(BizCodeEnum.REPEAT_SUBMIT.getCode(), BizCodeEnum.REPEAT_SUBMIT.getDesc());
        }

        StringBuilder sDesc = new StringBuilder();
        if (firstBonus.getmBonusRuleID() != null && firstBonus.getmBonusRuleID() != 0) {
            sDesc.append(MessageFormatUtil.Format("消费积分规则id：{0}，{1}元积{2}分，{3}倍，基础积分应得{4};  ", firstBonus.getmBonusRuleID(), firstBonus.getUnit(), firstBonus.getUnitBouns(), firstBonus.getMultiple(), firstBonus.getBonus()));
        } else {
            sDesc.append("消费积分规则id：无匹配规则，基础积分得0分;  ");
        }


        //判断积分上限
        //StringBuilder aboveLimitMsg = new StringBuilder();
        entity.setBonus(firstBonus.getBonus());

        var shop = shopRepository.getOne(entity.getProjectID(), entity.getShopID());
        if (shop == null) {
            return new BizResult(BizCodeEnum.SHOP_NOT_NORMAL.getCode(), BizCodeEnum.SHOP_NOT_NORMAL.getDesc());
        }
        var category = categoryRepository.getOne(entity.getProjectID(), shop.getCommercialTypeId(), 1);
        var project = projectRepository.selectById(entity.getProjectID());
        //查询积分清零规则
        var bonusClearRuleList = bonusClearRuleRepository.getListAsync(entity.getBonusPoolID(), currentTime);
        bonusClearRuleList = bonusClearRuleList.stream().filter(t -> t.getClearEndTime().isAfter(currentTime)).sorted(Comparator.comparing(BonusClearRule::getClearEndTime)).collect(Collectors.toList());
        //积分活动判断
        var desc = StringUtils.isEmpty(entity.getReason()) ? entity.getBonusAction().getDesc() : entity.getReason();

        BonusRuleSetting mallBonusActivityRuleSetting = bonusRuleSettingRepository.GetByProjectID(entity.getProjectID());

        //消费活动积分值
        List<BonusActivityRuleInfo> bonusActivityRUleSelectedList = new ArrayList<>();

        //region GetActivityRuleBonus
        if (firstBonus.getmBonusRuleID() != null && firstBonus.getmBonusRuleID() != 0) {
            if (mallBonusActivityRuleSetting == null) {
                bonusActivityRUleSelectedList = GetActivityRuleBonus(entity.getGroupID(), entity.getProjectID(), entity.getMemberPoolID(), entity.getShopID(), firstBonus.getBonus(), entity.getUserID(), entity.getBonusTime(), entity.getBonusPoolID(), category, bonusClearRuleList, sDesc, entity.getDicExternalSystemType(), entity.isOnlyCheck(), mallBonusActivityRuleSetting, firstBonus.getComputingMode(), entity.getConsumePay());
            } else if (mallBonusActivityRuleSetting.getActivityRulesVersion() == 2) {
                bonusActivityRUleSelectedList = GetActivityRuleBonus2(entity.getGroupID(), entity.getProjectID(), entity.getMemberPoolID(), entity.getShopID(), firstBonus.getBonus(), entity.getUserID(), entity.getBonusTime(), entity.getBonusPoolID(), category, bonusClearRuleList, sDesc, entity.getDicExternalSystemType(), entity.isOnlyCheck(), mallBonusActivityRuleSetting, firstBonus.getComputingMode(), entity.getConsumePay());
            } else {
                bonusActivityRUleSelectedList = GetActivityRuleBonus(entity.getGroupID(), entity.getProjectID(), entity.getMemberPoolID(), entity.getShopID(), firstBonus.getBonus(), entity.getUserID(), entity.getBonusTime(), entity.getBonusPoolID(), category, bonusClearRuleList, sDesc, entity.getDicExternalSystemType(), entity.isOnlyCheck(), mallBonusActivityRuleSetting, firstBonus.getComputingMode(), entity.getConsumePay());
            }
        }
        //endregion

        if (bonusActivityRUleSelectedList.size() > 0) {
            //region 存在活动积分的时候
            //Member mallcard1 = null;
            var secondBonus = bonusActivityRUleSelectedList.stream().map(BonusActivityRuleInfo::getBonus).reduce(BigDecimal.ZERO, BigDecimal::add);

            var currentBonus = (res.bizCode == BonusBizCodeEnum.ABOVE_LIMIT.getCode() ? BigDecimal.ZERO : secondBonus);
            //判断积分上限
            entity.setBonus(secondBonus);
            StringBuilder sAboveLimitMsg2 = new StringBuilder();
            //var historylimit1 = BonusHistoryLimitCheck(entity, sAboveLimitMsg2, null);

            StringBuilder sAboveLimitMsg_ConsBonus = new StringBuilder();
            List<BonusLimitEvent> bonusLimitEvent = new ArrayList<>();
            //var historyLimit_ConsBonus = ConsBonusLimitCheck(entity, mallcard1.getMemberCardConfigId(), shop, mallcard1, sAboveLimitMsg_ConsBonus, bonusLimitEvent);
            List<BigDecimal> listBonusType = new ArrayList<>();
            List<BigDecimal> listConsBonusType = new ArrayList<>();
            CompletableFuture<Boolean> historylimitFuture = CompletableFuture.supplyAsync(() -> {
                return BonusHistoryLimitCheck(entity, sAboveLimitMsg2, listBonusType);
            }, coreThreadPool);
            CompletableFuture<Tuple> historyLimit_ConsBonusFuture_tuple = CompletableFuture.supplyAsync(() -> {
                return ConsBonusLimitCheck(entity, mallcard1.getMemberCardConfigId(), shop, sAboveLimitMsg_ConsBonus, bonusLimitEvent, listConsBonusType);
            }, coreThreadPool);
            CompletableFuture.allOf(historylimitFuture, historyLimit_ConsBonusFuture_tuple).join();

            var historylimit1 = historylimitFuture.join();
            Boolean historyLimit_ConsBonus = historyLimit_ConsBonusFuture_tuple.join().get(0);
            if (historylimit1) {
                if (!historyLimit_ConsBonus && !CollectionUtils.isEmpty(bonusLimitEvent)) {
                    messageKeeperContext.getKeeper(MessageTypeEnum.BONUS_LIMIT_EVENT)
                            .save(bonusLimitEvent.get(0));
                }
            }

            //#region 判断积分上限

//            if (!historylimit1) {
//                res.bizCode = BonusBizCodeEnum.ABOVE_LIMIT.getCode();
//                res.msg = BonusBizCodeEnum.ABOVE_LIMIT.getDesc();
//                //return res;
//            }

            //region 风控规则处理
            BigDecimal riskBonus = entity.getBonus();
            BigDecimal updateBonus = entity.getBonus();
            RiskCheckResult riskRes = new RiskCheckResult();
            riskRes.setUserActionPassed(true);
            riskRes.setRiskBonusHandleType(RiskBonusHandleTypeEnum.NONE.getCode());

            boolean isLimitRealBonus = false;
            if (entity.isOnlyCheck() == false) {

                RiskCheckRequest riskcheckRequest = new RiskCheckRequest();
                riskcheckRequest.setActionTime(entity.getBonusTime());
                riskcheckRequest.setAmount(entity.getCost());
                riskcheckRequest.setBonus(entity.getBonus());
                riskcheckRequest.setGroupId(entity.getGroupID());
                if (!historylimit1 || !historyLimit_ConsBonus) {
                    riskcheckRequest.setBonusLimit(true);
                    if (historylimit1) {
                        Integer myBonusRiskSetting = historyLimit_ConsBonusFuture_tuple.join().get(1);
                        Integer myConsBonusLimitSetting = historyLimit_ConsBonusFuture_tuple.join().get(2);
                        riskcheckRequest.setLimitBonusRiskSetting(myBonusRiskSetting);
                        riskcheckRequest.setConsBonusLimitSetting(myConsBonusLimitSetting);
                    }
                } else {
                    riskcheckRequest.setBonusLimit(false);
                }

                riskcheckRequest.setProjectId(entity.getProjectID());
                riskcheckRequest.setShopId(entity.getShopID());
                riskcheckRequest.setUserAction(RiskUserActionTypeEnum.CONSUME_BONUS.getCode());
                riskcheckRequest.setUserId(entity.getUserID());
                riskcheckRequest.setConsBonusOrigin(entity.getConsBonusOrigin());
                riskcheckRequest.setBonusAction(entity.getBonusAction().getCode());
                riskcheckRequest.setCategoryId(shop.getCommercialTypeId());
                riskcheckRequest.setMobile(mallcard1.getMobile());
                riskRes = super.BasicRiskCheck(riskcheckRequest);
                //是否超上限，并根据实际积分计算积分；


                if (riskRes == null) {
                    res.bizCode = BizCodeEnum.FAIL.getCode();
                    res.msg = "风控接口异常";
                    return res;
                } else if (!riskRes.getUserActionPassed()) {
                    res.bizCode = RiskCodeEnum.RISK_ERROR.getCode();
                    res.msg = riskRes.getDesc();
//                res.msg = RiskCodeEnum.RISK_USER_NOT_CONSUME.getDesc();
//                if (!CollectionUtils.isEmpty(riskRes.getRiskRuleMsg())) {
//                    String join = StringUtils.join(riskRes.getRiskRuleMsg(), ";");
//                    res.msg += ":" + join;
//                }
                    return res;
                } else if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.REJECT.getCode()) {
                    res.bizCode = RiskCodeEnum.RISK_ERROR.getCode();
                    res.msg = "失败原因：" + riskRes.getDesc();
//                res.msg = RiskCodeEnum.RISK_REJECT.getDesc();
//                if (!CollectionUtils.isEmpty(riskRes.getRiskRuleMsg())) {
//                    String join = StringUtils.join(riskRes.getRiskRuleMsg(), ";");
//                    res.msg += ":" + join;
//                }
                    return res;
                } else if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.BLACK_AUDITED.getCode()) {
                    updateBonus = BigDecimal.ZERO;
                    riskBonus = entity.getBonus();
                    res.bizCode = RiskCodeEnum.RISK_REVIEW.getCode();
                    res.msg = "风控异常需要审核";//RiskCodeEnum.RISK_ERROR.getDesc();
                } else if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.TO_AUDIT.getCode()) {
                    if (riskRes.getConsBonusLimitSetting() == null) {
                        riskRes.setConsBonusLimitSetting(0);
                    }
                    if (!BooleanUtils.isTrue(riskRes.getTriggerRiskRule()) && BooleanUtils.isTrue(riskcheckRequest.getBonusLimit()) && riskRes.getConsBonusLimitSetting() == 1) {
                        if (!historylimit1) {
                            if (!listBonusType.isEmpty() && listBonusType.get(0).compareTo(new BigDecimal(1L)) == 0) {
                                riskBonus = listBonusType.get(1);
                                updateBonus = listBonusType.get(1);
                                riskRes.setRiskBonusHandleType(RiskBonusHandleTypeEnum.AUDITED.getCode());
                                isLimitRealBonus = true;
                                bindBonusActivityRuleInfo(bonusActivityRUleSelectedList, secondBonus, riskBonus);
                                bonusActivityRUleSelectedList = bonusActivityRUleSelectedList.stream().filter(f -> f.getBonus().compareTo(BigDecimal.ZERO) == 1).collect(Collectors.toList());
                            } else {
                                updateBonus = BigDecimal.ZERO;
                                riskBonus = entity.getBonus();
                                res.bizCode = RiskCodeEnum.RISK_REVIEW.getCode();
                                res.msg = "风控异常需要审核";//RiskCodeEnum.RISK_ERROR.getDesc();
                            }
                        } else {
                            if (!listConsBonusType.isEmpty() && listConsBonusType.get(0).compareTo(new BigDecimal(1L)) == 0) {
                                riskBonus = listConsBonusType.get(1);
                                updateBonus = listConsBonusType.get(1);
                                riskRes.setRiskBonusHandleType(RiskBonusHandleTypeEnum.AUDITED.getCode());
                                isLimitRealBonus = true;
                                bindBonusActivityRuleInfo(bonusActivityRUleSelectedList, secondBonus, riskBonus);
                                bonusActivityRUleSelectedList = bonusActivityRUleSelectedList.stream().filter(f -> f.getBonus().compareTo(BigDecimal.ZERO) == 1).collect(Collectors.toList());
                            } else {
                                updateBonus = BigDecimal.ZERO;
                                riskBonus = entity.getBonus();
                                res.bizCode = RiskCodeEnum.RISK_REVIEW.getCode();
                                res.msg = "风控异常需要审核";//RiskCodeEnum.RISK_ERROR.getDesc();
                            }
                        }
                    } else {
                        updateBonus = BigDecimal.ZERO;
                        riskBonus = entity.getBonus();
                        res.bizCode = RiskCodeEnum.RISK_REVIEW.getCode();
                        res.msg = "风控异常需要审核";//RiskCodeEnum.RISK_ERROR.getDesc();
                    }

                } else if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.ZERO.getCode()) {
                    if (riskRes.getConsBonusLimitSetting() == null) {
                        riskRes.setConsBonusLimitSetting(0);
                    }
                    if (!BooleanUtils.isTrue(riskRes.getTriggerRiskRule()) && BooleanUtils.isTrue(riskcheckRequest.getBonusLimit()) && riskRes.getConsBonusLimitSetting() == 1) {
                        if (!historylimit1) {
                            if (!listBonusType.isEmpty() && listBonusType.get(0).compareTo(new BigDecimal(1L)) == 0) {
                                riskBonus = listBonusType.get(1);
                                updateBonus = listBonusType.get(1);
                                riskRes.setRiskBonusHandleType(RiskBonusHandleTypeEnum.AUDITED.getCode());
                                isLimitRealBonus = true;
                                bindBonusActivityRuleInfo(bonusActivityRUleSelectedList, secondBonus, riskBonus);
                                bonusActivityRUleSelectedList = bonusActivityRUleSelectedList.stream().filter(f -> f.getBonus().compareTo(BigDecimal.ZERO) == 1).collect(Collectors.toList());
                            } else {
                                updateBonus = BigDecimal.ZERO;
                                riskBonus = BigDecimal.ZERO;
                                bindBonusActivityRuleInfo(bonusActivityRUleSelectedList, secondBonus, riskBonus);
                                bonusActivityRUleSelectedList = bonusActivityRUleSelectedList.stream().filter(f -> f.getBonus().compareTo(BigDecimal.ZERO) == 1).collect(Collectors.toList());
                            }
                        } else {
                            if (!listConsBonusType.isEmpty() && listConsBonusType.get(0).compareTo(new BigDecimal(1L)) == 0) {
                                riskBonus = listConsBonusType.get(1);
                                updateBonus = listConsBonusType.get(1);
                                riskRes.setRiskBonusHandleType(RiskBonusHandleTypeEnum.AUDITED.getCode());
                                isLimitRealBonus = true;
                                bindBonusActivityRuleInfo(bonusActivityRUleSelectedList, secondBonus, riskBonus);
                                bonusActivityRUleSelectedList = bonusActivityRUleSelectedList.stream().filter(f -> f.getBonus().compareTo(BigDecimal.ZERO) == 1).collect(Collectors.toList());
                            } else {
                                updateBonus = BigDecimal.ZERO;
                                riskBonus = BigDecimal.ZERO;
                                bindBonusActivityRuleInfo(bonusActivityRUleSelectedList, secondBonus, riskBonus);
                                bonusActivityRUleSelectedList = bonusActivityRUleSelectedList.stream().filter(f -> f.getBonus().compareTo(BigDecimal.ZERO) == 1).collect(Collectors.toList());
                            }
                        }
                    } else {
                        updateBonus = BigDecimal.ZERO;
                        riskBonus = BigDecimal.ZERO;
                        bindBonusActivityRuleInfo(bonusActivityRUleSelectedList, secondBonus, riskBonus);
                        bonusActivityRUleSelectedList = bonusActivityRUleSelectedList.stream().filter(f -> f.getBonus().compareTo(BigDecimal.ZERO) == 1).collect(Collectors.toList());
                    }
                }
            }
            //endregion

            //#endregion

            //#region sbDesc 填充

            if (!historylimit1 || !historyLimit_ConsBonus) {
                if (isLimitRealBonus) {
                    sDesc.append(MessageFormatUtil.Format("触发积分上限规则（{0}）;  ", !historylimit1 ? sAboveLimitMsg2.toString() : sAboveLimitMsg_ConsBonus.toString()));
                    sDesc.append(MessageFormatUtil.Format("根据上限规则计算最终实得{0}积分;  ", riskBonus));
                } else {
                    sDesc.append(MessageFormatUtil.Format("触发积分上限规则（{0}）;  ", !historylimit1 ? sAboveLimitMsg2.toString() : sAboveLimitMsg_ConsBonus.toString()));
//
//                if (bonusConfig != null && bonusConfig.getBonusLimitSetting() == 2) {
//                    sDesc.append(MessageFormatUtil.Format("最终实得{0}积分;  ", secondBonus));
//                } else {
//                    sDesc.append("最终实得0积分;  ");
//                }
                    if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.TO_AUDIT.getCode() || riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.BLACK_AUDITED.getCode()) {
                        //sDesc.append(MessageFormatUtil.Format("最终实得{0}积分;  ", secondBonus));
                    } else if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.AUDITED.getCode()) {
                        sDesc.append(riskRes.getDesc() + "; ");
                        sDesc.append(MessageFormatUtil.Format("最终实得{0}积分;  ", secondBonus));
                    } else {
                        sDesc.append("最终实得0积分;  ");
                    }
                }


            } else {
                sDesc.append("未触发积分上限规则;  ");
                sDesc.append(MessageFormatUtil.Format("最终实得{0}积分;  ", secondBonus));
            }

            //#endregion

            if (entity.isOnlyCheck()) {
                //region isOnlyCheck true
                //mallcard1 = memberRepository.getNormalMember(entity.getGroupID(), entity.getMemberPoolID(), entity.getUserID());
                res.data.setCardNO(mallcard1.getCardNo());
                res.data.setMobile(mallcard1.getMobile());
                if (bonusConfig != null && bonusConfig.getBonusLimitSetting() == 2) {
                    res.data.setGetBonus(secondBonus);
                } else {
                    res.data.setGetBonus(riskBonus);//res.data.setGetBonus(currentBonus);
                }
                Bonus bonus = bonusRepository.getBonus(entity.getProjectID(), entity.getBonusPoolID(), entity.getUserID());
                if (bonus != null) {
                    res.data.setBonus(bonus.getBonus());
                    res.data.setTotalBonus(bonus.getTotalBonus());
                } else {
                    res.data.setBonus(BigDecimal.ZERO);
                    res.data.setTotalBonus(BigDecimal.ZERO);
                }
                //endregion
            } else {
                //region isOnlyCheck false
                //mallcard1 = memberRepository.getNormalMember(entity.getGroupID(), entity.getMemberPoolID(), entity.getUserID());
//                var result = bonusBiz.UpdateBonus(entity.getUserID(), entity.getProjectID(), (currentBonus),
//                        desc, entity.getRefId(), entity.getCost(), entity.getOther(), (shop != null ? shop.getName() : ""), false);
                var result = bonusBiz.UpdateBonus(entity.getUserID(), entity.getProjectID(), updateBonus,
                        desc, entity.getRefId(), entity.getCost(), entity.getOther(), (shop != null ? shop.getName() : ""), false, entity.getBusinessSourceID(), entity.getBusinessSourceData(), entity.getCardTypeId(), entity.getBonusAction().getCode());
                if (result.getdStatus() == 1) {
                    res.data.cardNO = result.getCardNo();
                    res.data.mobile = result.getMobile();
                    res.data.setGetBonus(riskBonus);//res.data.setGetBonus(currentBonus);
//                    if (bonusConfig != null && bonusConfig.getBonusLimitSetting() == 2) {
//                        if (res.bizCode == BonusBizCodeEnum.ABOVE_LIMIT.getCode()) {
//                            res.data.setGetBonus(secondBonus);
//                        }
//                    }
                    res.data.setBonus(result.getBonus());
                    res.data.setTotalBonus(result.getTotalBonus());

                    //#region 赋值mBonusActivityRuleHistory

                    //消费活动积分规则匹配log
                    var mBonusActivityRuleHistory = new BonusActivityRuleHistory();
                    mBonusActivityRuleHistory.setGroupId(entity.getGroupID());
                    mBonusActivityRuleHistory.setProjectId(entity.getProjectID());
                    mBonusActivityRuleHistory.setBonusPoolId(entity.getBonusPoolID());
                    mBonusActivityRuleHistory.setUserId(entity.getUserID());
                    mBonusActivityRuleHistory.setRefId(entity.getRefId());
                    //mBonusActivityRuleHistory.setBonus(currentBonus);
                    mBonusActivityRuleHistory.setBonus(riskBonus);
                    mBonusActivityRuleHistory.setBonusActivityRuleInfoList(bonusActivityRUleSelectedList);

//                    if (bonusConfig != null && bonusConfig.getBonusLimitSetting() == 2) {
//                        if (res.bizCode == BonusBizCodeEnum.ABOVE_LIMIT.getCode()) {
//                            mBonusActivityRuleHistory.setBonus(secondBonus);
//                        }
//                    }

                    //#endregion  赋值mBonusActivityRuleHistory
                    bonusActivityRuleHistoryRepository.insert(mBonusActivityRuleHistory);
                    //会员积分历史
                    var model = new BonusHistoryUser();

                    //#region 赋值model
                    model.setMemberPoolId(mallcard1.getMemberPoolId());
                    model.setProjectId(entity.getProjectID());
                    model.setBonusPoolId(entity.getBonusPoolID());
                    model.setPjName(project.getPjName());
                    model.setMemberId(project.getMemberPoolId());
                    model.setGroupId(entity.getGroupID());
                    model.setUserId(entity.getUserID());
                    model.setRefid(entity.getRefId());
                    model.setBonusAction(entity.getBonusAction().getCode());
                    model.setActionName(entity.getBonusAction().getDesc());
                    //model.setBonus(currentBonus);
                    model.setBonus(riskBonus);
                    model.setUseableBonus(result.getBonus());
                    model.setBhuDesc(desc);
                    model.setOther(entity.getOther());
                    //model.setRealBonus(currentBonus);
                    model.setRealBonus(riskBonus);
                    model.setMemberId(result.getMemberID());
                    model.setCardNo(result.getCardNo());
                    //model.OpenCardNo = result.MallCard.RefID;
                    model.setMobile(result.getMobile());
                    //model.BonusTime = BonusTime.HasValue ? BonusTime.Value : DateTime.Now;
                    model.setBonusTime(LocalDateTime.now());
                    model.setUpdateTime(LocalDateTime.now());
                    model.setCreaterId(entity.getCreatorID());
                    model.setCreater(entity.getCreator());
                    model.setUpdaterId(entity.getCreatorID());
                    model.setUpdater(entity.getCreator());
                    model.setCalculateTime(entity.getBonusTime());
                    model.setChannel1(entity.getChannel1());
                    model.setChannel2(entity.getChannel2());
                    model.setChannel3(entity.getChannel3());
                    model.setBusinessSourceId(entity.getBusinessSourceID());
                    model.setBusinessSourceData(entity.getBusinessSourceData());
                    model.setCardTypeId(entity.getCardTypeId());

                    //region 风控规则处理
                    if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.TO_AUDIT.getCode() || riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.BLACK_AUDITED.getCode()) {
                        model.setAuditStatus(AuditStatusEnum.UNAUDIT.getCode());
                        String riskReason = !historylimit1 ? sAboveLimitMsg2.toString() : sAboveLimitMsg_ConsBonus.toString();
                        if (!CollectionUtils.isEmpty(riskRes.getRiskRuleMsg())) {
                            String join = StringUtils.join(riskRes.getRiskRuleMsg(), ";");
                            riskReason = join;
                        }
                        model.setExceedLimitReason(riskReason);
                    } else if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.AUDITED.getCode()) {
                        var autoInc = autoIncrementBiz.getBonusHistoryAuditIndex(model.getBonusPoolId());
                        model.setAuditIndex(autoInc);
                        model.setAuditStatus(AuditStatusEnum.VERIFIED.getCode());
                        model.setAuditRemark(riskRes.getDesc());
                    }
                    //endregion
                    model.setBonusActivityRuleInfoList(bonusActivityRUleSelectedList);

                    List<BonusActivityRuleInfoDTO> bonusActivityRuleInfoDTOList = new ArrayList<>();

                    //region 填充bonusActivityRuleInfoDTOList
                    if (!CollectionUtils.isEmpty(bonusActivityRUleSelectedList)) {
                        for (var bcr : bonusActivityRUleSelectedList) {
                            BonusActivityRuleInfoDTO bonusActivityRuleInfoDTO = new BonusActivityRuleInfoDTO();
                            bonusActivityRuleInfoDTO.setMultiple(bcr.getMultiple());
                            bonusActivityRuleInfoDTO.setBonus(bcr.getBonus());
                            bonusActivityRuleInfoDTO.setmBonusActivityRuleId(bcr.getmBonusActivityRuleId());
                            bonusActivityRuleInfoDTO.setRuleName(bcr.getRuleName());
                            bonusActivityRuleInfoDTO.setEnjoyAlone(bcr.getEnjoyAlone());
                            bonusActivityRuleInfoDTO.setActivityClearTimeType(bcr.getActivityClearTimeType());
                            bonusActivityRuleInfoDTO.setBonusClearTime(bcr.getBonusClearTime());
                            bonusActivityRuleInfoDTO.setAdditionalGiveBonusMax(bcr.getAdditionalGiveBonusMax());
                            bonusActivityRuleInfoDTO.setBasicsBonus(bcr.getBasicsBonus());
                            bonusActivityRuleInfoDTO.setAdditionalBonus(bcr.getAdditionalBonus());
                            bonusActivityRuleInfoDTO.setBonusType(bcr.getBonusType());
                            bonusActivityRuleInfoDTOList.add(bonusActivityRuleInfoDTO);
                        }
                    }
                    //endregion

                    res.data.setBonusActivityRuleInfoList(bonusActivityRuleInfoDTOList);

                    //#endregion 赋值model
                    model.setDesiredBonus(model.getBonus());
                    bonusHistoryUserRepository.insert(model);

                    //积分上限历史
                    //updateBonusHistoryLimit(entity.getBonusPoolID(), entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getBonusAction(), currentBonus, entity.getBonusTime(), entity.getShopID());


                    RiskCheckResult finalRiskRes = riskRes;
                    BigDecimal finalRiskBonus = riskBonus;
                    CompletableFuture<Boolean> myupdateBonusHistory1 = CompletableFuture.supplyAsync(() -> {
                        return updateBonusHistoryLimit(entity.getBonusPoolID(), entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getBonusAction(), (finalRiskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.TO_AUDIT.getCode() || finalRiskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.BLACK_AUDITED.getCode()) ? BigDecimal.ZERO : finalRiskBonus, entity.getBonusTime(), entity.getShopID(), false, false);
                    }, coreThreadPool);


                    CompletableFuture<Boolean> myUpdateConsBonusLimit1 = CompletableFuture.supplyAsync(() -> {
                        return updateConsBonusLimit(entity.getGroupID(), entity.getBonusPoolID(), entity.getProjectID(), entity.getUserID(), entity.getBonusTime(), (finalRiskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.TO_AUDIT.getCode() || finalRiskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.BLACK_AUDITED.getCode()) ? BigDecimal.ZERO : finalRiskBonus, (finalRiskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.TO_AUDIT.getCode() || finalRiskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.BLACK_AUDITED.getCode()) ? BigDecimal.ZERO : entity.getCost(), shop);
                    }, coreThreadPool);
                    CompletableFuture.allOf(myupdateBonusHistory1, myUpdateConsBonusLimit1).join();

                    var myupdateBonusHistoryLimit = myupdateBonusHistory1.join();
                    var myUpdateConsBonusLimit = myUpdateConsBonusLimit1.join();


                    //#region 赋值mBonusRuleHistory

                    //消费积分规则匹配log
                    var bonusRuleHistory = new BonusRuleHistory();
                    bonusRuleHistory.setGroupId(entity.getGroupID());
                    bonusRuleHistory.setBonusPoolId(entity.getBonusPoolID());
                    bonusRuleHistory.setUserId(entity.getUserID());
                    bonusRuleHistory.setBonus(firstBonus.getBonus());
                    bonusRuleHistory.setProjectId(entity.getProjectID());
                    bonusRuleHistory.setRefId(entity.getRefId() + "_" + mBonusActivityRuleHistory.getId());
                    bonusRuleHistory.setRuleName(firstBonus.getRuleName());

                    //#endregion 赋值mBonusRuleHistory
                    bonusRuleHistoryRepository.insert(bonusRuleHistory);
                }
                //endregion
            }
            //endregion
        } else {
            //region 不存在活动积分的时候
            StringBuilder sAboveLimitMsg = new StringBuilder();
            //var historyLimit = BonusHistoryLimitCheck(entity, sAboveLimitMsg, null);

            StringBuilder sAboveLimitMsg_ConsBonus = new StringBuilder();
            List<BonusLimitEvent> bonusLimitEvent = new ArrayList<>();
            //var historyLimit_ConsBonus = ConsBonusLimitCheck(entity, mallcard1.getMemberCardConfigId(), shop, mallcard1, sAboveLimitMsg_ConsBonus, bonusLimitEvent);
            List<BigDecimal> listBonusType = new ArrayList<>();
            List<BigDecimal> listConsBonusType = new ArrayList<>();
            CompletableFuture<Boolean> historylimitFuture = CompletableFuture.supplyAsync(() -> {
                return BonusHistoryLimitCheck(entity, sAboveLimitMsg, listBonusType);
            }, coreThreadPool);

            CompletableFuture<Tuple> historyLimit_ConsBonusFuture_tuple = CompletableFuture.supplyAsync(() -> {
                return ConsBonusLimitCheck(entity, mallcard1.getMemberCardConfigId(), shop, sAboveLimitMsg_ConsBonus, bonusLimitEvent, listConsBonusType);
            }, coreThreadPool);
            CompletableFuture.allOf(historylimitFuture, historyLimit_ConsBonusFuture_tuple).join();

            var historyLimit = historylimitFuture.join();
            Boolean historyLimit_ConsBonus = historyLimit_ConsBonusFuture_tuple.join().get(0);
            if (historyLimit) {
                if (!historyLimit_ConsBonus && !CollectionUtils.isEmpty(bonusLimitEvent)) {
                    messageKeeperContext.getKeeper(MessageTypeEnum.BONUS_LIMIT_EVENT)
                            .save(bonusLimitEvent.get(0));
                }
            }

//        if (!historyLimit) {
//            res.bizCode = BonusBizCodeEnum.ABOVE_LIMIT.getCode();
//            res.msg = BonusBizCodeEnum.ABOVE_LIMIT.getDesc();
//        }

            //region 风控规则处理
            BigDecimal riskBonus = firstBonus.getBonus();
            BigDecimal updateBonus = firstBonus.getBonus();

            RiskCheckResult riskRes = new RiskCheckResult();
            riskRes.setUserActionPassed(true);
            riskRes.setRiskBonusHandleType(RiskBonusHandleTypeEnum.NONE.getCode());

            boolean isLimitRealBonus = false;

            if (entity.isOnlyCheck() == false) {

                RiskCheckRequest riskcheckRequest = new RiskCheckRequest();
                riskcheckRequest.setActionTime(entity.getBonusTime());
                riskcheckRequest.setAmount(entity.getCost());
                riskcheckRequest.setBonus(firstBonus.getBonus());
                riskcheckRequest.setGroupId(entity.getGroupID());
                //riskcheckRequest.setBonusLimit(res.getBizCode() == BonusBizCodeEnum.ABOVE_LIMIT.getCode());
                if (!historyLimit || !historyLimit_ConsBonus) {
                    riskcheckRequest.setBonusLimit(true);
                    if (historyLimit) {
                        Integer myBonusRiskSetting = historyLimit_ConsBonusFuture_tuple.join().get(1);
                        Integer myConsBonusLimitSetting = historyLimit_ConsBonusFuture_tuple.join().get(2);
                        riskcheckRequest.setLimitBonusRiskSetting(myBonusRiskSetting);
                        riskcheckRequest.setConsBonusLimitSetting(myConsBonusLimitSetting);
                    }
                } else {
                    riskcheckRequest.setBonusLimit(false);
                }

                riskcheckRequest.setProjectId(entity.getProjectID());
                riskcheckRequest.setShopId(entity.getShopID());
                riskcheckRequest.setUserAction(RiskUserActionTypeEnum.CONSUME_BONUS.getCode());
                riskcheckRequest.setUserId(entity.getUserID());
                riskcheckRequest.setConsBonusOrigin(entity.getConsBonusOrigin());
                riskcheckRequest.setBonusAction(entity.getBonusAction().getCode());
                riskcheckRequest.setCategoryId(shop.getCommercialTypeId());
                riskcheckRequest.setMobile(mallcard1.getMobile());
                riskRes = super.BasicRiskCheck(riskcheckRequest);
                if (riskRes == null) {
                    res.bizCode = BizCodeEnum.FAIL.getCode();
                    res.msg = "风控接口异常";
                    return res;
                } else if (!riskRes.getUserActionPassed()) {
                    res.bizCode = RiskCodeEnum.RISK_ERROR.getCode();
                    res.msg = riskRes.getDesc();
//                res.msg = RiskCodeEnum.RISK_USER_NOT_CONSUME.getDesc();
//                if (!CollectionUtils.isEmpty(riskRes.getRiskRuleMsg())) {
//                    String join = StringUtils.join(riskRes.getRiskRuleMsg(), ";");
//                    res.msg += ":" + join;
//                }
                    return res;
                } else if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.REJECT.getCode()) {
                    res.bizCode = RiskCodeEnum.RISK_ERROR.getCode();
                    res.msg = "失败原因：" + riskRes.getDesc();
//                res.msg = RiskCodeEnum.RISK_REJECT.getDesc();
//                if (!CollectionUtils.isEmpty(riskRes.getRiskRuleMsg())) {
//                    String join = StringUtils.join(riskRes.getRiskRuleMsg(), ";");
//                    res.msg += ":" + join;
//                }
                    return res;
                } else if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.BLACK_AUDITED.getCode()) {
                    updateBonus = BigDecimal.ZERO;
                    riskBonus = entity.getBonus();
                    res.bizCode = RiskCodeEnum.RISK_REVIEW.getCode();
                    res.msg = "风控异常需要审核";//RiskCodeEnum.RISK_ERROR.getDesc();
                } else if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.TO_AUDIT.getCode()) {
                    if (riskRes.getConsBonusLimitSetting() == null) {
                        riskRes.setConsBonusLimitSetting(0);
                    }

                    if (!BooleanUtils.isTrue(riskRes.getTriggerRiskRule()) && BooleanUtils.isTrue(riskcheckRequest.getBonusLimit()) && riskRes.getConsBonusLimitSetting() == 1) {
                        if (!historyLimit) {
                            if (!listBonusType.isEmpty() && listBonusType.get(0).compareTo(new BigDecimal(1L)) == 0) {
                                riskBonus = listBonusType.get(1);
                                updateBonus = listBonusType.get(1);
                                riskRes.setRiskBonusHandleType(RiskBonusHandleTypeEnum.AUDITED.getCode());
                                isLimitRealBonus = true;
                            } else {
                                updateBonus = BigDecimal.ZERO;
                                riskBonus = firstBonus.getBonus();
                                res.bizCode = RiskCodeEnum.RISK_REVIEW.getCode();
                                res.msg = "风控异常需要审核"; //RiskCodeEnum.RISK_WAIT_VERIFY_LIST.getDesc();
                            }
                        } else {
                            if (!listConsBonusType.isEmpty() && listConsBonusType.get(0).compareTo(new BigDecimal(1L)) == 0) {
                                riskBonus = listConsBonusType.get(1);
                                updateBonus = listConsBonusType.get(1);
                                riskRes.setRiskBonusHandleType(RiskBonusHandleTypeEnum.AUDITED.getCode());
                                isLimitRealBonus = true;
                            } else {
                                updateBonus = BigDecimal.ZERO;
                                riskBonus = firstBonus.getBonus();
                                res.bizCode = RiskCodeEnum.RISK_REVIEW.getCode();
                                res.msg = "风控异常需要审核"; //RiskCodeEnum.RISK_WAIT_VERIFY_LIST.getDesc();
                            }
                        }
                    } else {
                        updateBonus = BigDecimal.ZERO;
                        riskBonus = firstBonus.getBonus();
                        res.bizCode = RiskCodeEnum.RISK_REVIEW.getCode();
                        res.msg = "风控异常需要审核"; //RiskCodeEnum.RISK_WAIT_VERIFY_LIST.getDesc();
                    }


                } else if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.ZERO.getCode()) {
                    if (riskRes.getConsBonusLimitSetting() == null) {
                        riskRes.setConsBonusLimitSetting(0);
                    }
                    if (!BooleanUtils.isTrue(riskRes.getTriggerRiskRule()) && BooleanUtils.isTrue(riskcheckRequest.getBonusLimit()) && riskRes.getConsBonusLimitSetting() == 1) {
                        if (!historyLimit) {
                            if (!listBonusType.isEmpty() && listBonusType.get(0).compareTo(new BigDecimal(1L)) == 0) {
                                riskBonus = listBonusType.get(1);
                                updateBonus = listBonusType.get(1);
                                riskRes.setRiskBonusHandleType(RiskBonusHandleTypeEnum.AUDITED.getCode());
                                isLimitRealBonus = true;
                            } else {
                                updateBonus = BigDecimal.ZERO;
                                riskBonus = BigDecimal.ZERO;
                            }
                        } else {
                            if (!listConsBonusType.isEmpty() && listConsBonusType.get(0).compareTo(new BigDecimal(1L)) == 0) {
                                riskBonus = listConsBonusType.get(1);
                                updateBonus = listConsBonusType.get(1);
                                riskRes.setRiskBonusHandleType(RiskBonusHandleTypeEnum.AUDITED.getCode());
                                isLimitRealBonus = true;
                            } else {
                                updateBonus = BigDecimal.ZERO;
                                riskBonus = BigDecimal.ZERO;
                            }
                        }
                    } else {
                        updateBonus = BigDecimal.ZERO;
                        riskBonus = BigDecimal.ZERO;
                    }
//                    updateBonus = BigDecimal.ZERO;
//                    riskBonus = BigDecimal.ZERO;
                }
            }
            //endregion

            //#region 没有消费积分活动规则的时候

            //#region sbDesc 填充
            if (!sDesc.toString().contains("消费积分活动规则id：")) {
                sDesc.append("消费积分活动规则id：无匹配规则，活动倍数X1;  ");
                sDesc.append(MessageFormatUtil.Format("应得{0}积分;  ", firstBonus.getBonus()));
            }

            //if (res.bizCode == BonusBizCodeEnum.ABOVE_LIMIT.getCode()) {
            if (!historyLimit || !historyLimit_ConsBonus) {
//                sDesc.append(MessageFormatUtil.Format("触发积分上限规则（{0}）;  ", sAboveLimitMsg.toString()));
//                //sbDesc.Append($"实得0积分;");
//                if (bonusConfig != null && bonusConfig.getBonusLimitSetting() == 2) {
//                    sDesc.append(MessageFormatUtil.Format("最终实得{0}积分;  ", firstBonus.getBonus()));
//                } else {
//                    sDesc.append("最终实得0积分;");
//                }
                if (isLimitRealBonus) {
                    sDesc.append(MessageFormatUtil.Format("触发积分上限规则（{0}）;  ", !historyLimit ? sAboveLimitMsg.toString() : sAboveLimitMsg_ConsBonus.toString()));
                    sDesc.append(MessageFormatUtil.Format("根据上限规则计算最终实得{0}积分;  ", riskBonus));
                } else {
                    sDesc.append(MessageFormatUtil.Format("触发积分上限规则（{0}）;  ", !historyLimit ? sAboveLimitMsg.toString() : sAboveLimitMsg_ConsBonus.toString()));
                    if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.TO_AUDIT.getCode() || riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.BLACK_AUDITED.getCode()) {
                        //sDesc.append(MessageFormatUtil.Format("最终实得{0}积分;  ", firstBonus.getBonus()));
                    } else if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.AUDITED.getCode()) {
                        sDesc.append(riskRes.getDesc() + "; ");
                        sDesc.append(MessageFormatUtil.Format("最终实得{0}积分;  ", firstBonus.getBonus()));
                    } else {
                        sDesc.append("最终实得0积分;  ");
                    }
                }


            } else {
                sDesc.append("未触发积分上限规则;  ");
                sDesc.append(MessageFormatUtil.Format("最终实得{0}积分;  ", firstBonus.getBonus()));
            }

            //#endregion

            res.data.setGetBonus(res.bizCode == BonusBizCodeEnum.ABOVE_LIMIT.getCode() ? BigDecimal.ZERO : firstBonus.getBonus());
            if (bonusConfig != null && bonusConfig.getBonusLimitSetting() == 2) {
                if (res.bizCode == BonusBizCodeEnum.ABOVE_LIMIT.getCode()) {
                    res.data.setGetBonus(firstBonus.getBonus());
                }
            }

            res.data.setGetBonus(riskBonus);

            //#region 当只为计算的时候，不写入数据库
            //Member member = memberRepository.getNormalMember(entity.getGroupID(), entity.getMemberPoolID(), entity.getUserID());
            if (entity.isOnlyCheck()) {
                //   .GetAsync(t => t.UserID == userID && t.SubGroupID == subGroupID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                res.data.setCardNO(mallcard1.getCardNo());
                res.data.setMobile(mallcard1.getMobile());
                return res;
            }

            //#endregion

            //更改积分
            // var userhelper = ThirdPartContext.GetUserHelper(mallID);

            var result = bonusBiz.UpdateBonus(entity.getUserID(), entity.getProjectID(), updateBonus,
                    desc, entity.getRefId(), entity.getCost(), entity.getOther(), (shop != null ? shop.getName() : ""), false, entity.getBusinessSourceID(), entity.getBusinessSourceData(), entity.getCardTypeId(), entity.getBonusAction().getCode());
            if (result.getdStatus() == 1) {
                res.data.cardNO = result.getCardNo();
                res.data.mobile = result.getMobile();
                res.data.setBonus(result.getBonus());
                res.data.setTotalBonus(result.getTotalBonus());
                //会员积分历史
                var model = new BonusHistoryUser();

                //#region model赋值
                model.setMemberPoolId(mallcard1.getMemberPoolId());
                model.setProjectId(entity.getProjectID());
                model.setBonusPoolId(entity.getBonusPoolID());
                model.setPjName(project.getPjName());
                model.setMemberId(project.getMemberPoolId());
                model.setGroupId(entity.getGroupID());
                model.setUserId(entity.getUserID());
                model.setRefid(entity.getRefId());
                model.setBonusAction(entity.getBonusAction().getCode());
                model.setActionName(entity.getBonusAction().getDesc());
                //model.setBonus(res.bizCode == BonusBizCodeEnum.ABOVE_LIMIT.getCode() ? BigDecimal.ZERO : firstBonus.getBonus());
                model.setBonus(riskBonus);
                model.setUseableBonus(result.getBonus());
                //model.setDesiredBonus(model.getBonus());
                model.setBhuDesc(desc);
                model.setOther(entity.getOther());
                //model.setRealBonus(res.bizCode == BonusBizCodeEnum.ABOVE_LIMIT.getCode() ? BigDecimal.ZERO : firstBonus.getBonus());
                model.setRealBonus(riskBonus);
                model.setMemberId(result.getMemberID());
                model.setCardNo(result.getCardNo());
                model.setMobile(result.getMobile());
                model.setBonusTime(LocalDateTime.now());
                model.setUpdateTime(LocalDateTime.now());
                model.setCreaterId(entity.getCreatorID());
                model.setCreater(entity.getCreator());
                model.setUpdaterId(entity.getCreatorID());
                model.setUpdater(entity.getCreator());
                model.setCalculateTime(entity.getBonusTime());
                model.setChannel1(entity.getChannel1());
                model.setChannel2(entity.getChannel2());
                model.setChannel3(entity.getChannel3());
                model.setBusinessSourceId(entity.getBusinessSourceID());
                model.setBusinessSourceData(entity.getBusinessSourceData());
                model.setCardTypeId(entity.getCardTypeId());

                //region 风控规则处理
                if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.TO_AUDIT.getCode() || riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.BLACK_AUDITED.getCode()) {
                    model.setAuditStatus(AuditStatusEnum.UNAUDIT.getCode());
                    String riskReason = !historyLimit ? sAboveLimitMsg.toString() : sAboveLimitMsg_ConsBonus.toString();
                    if (!CollectionUtils.isEmpty(riskRes.getRiskRuleMsg())) {
                        String join = StringUtils.join(riskRes.getRiskRuleMsg(), ";");
                        riskReason = join;
                    }
                    model.setExceedLimitReason(riskReason);
                } else if (riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.AUDITED.getCode()) {
                    var autoInc = autoIncrementBiz.getBonusHistoryAuditIndex(model.getBonusPoolId());
                    model.setAuditIndex(autoInc);
                    model.setAuditStatus(AuditStatusEnum.VERIFIED.getCode());
                    model.setAuditRemark(riskRes.getDesc());
                }
                //endregion

                model.setBonusActivityRuleInfoList(bonusActivityRUleSelectedList);

                //#endregion 赋值model
                model.setDesiredBonus(model.getBonus());
                bonusHistoryUserRepository.insert(model);

                //积分上限历史
//                updateBonusHistoryLimit(entity.getBonusPoolID(), entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getBonusAction(), riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.TO_AUDIT.getCode() ? BigDecimal.ZERO : riskBonus, entity.getBonusTime(), entity.getShopID(), false, false);
//                updateConsBonusLimit(entity.getGroupID(), entity.getBonusPoolID(), entity.getProjectID(), entity.getUserID(), entity.getBonusTime(), riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.TO_AUDIT.getCode() ? BigDecimal.ZERO : riskBonus, riskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.TO_AUDIT.getCode() ? BigDecimal.ZERO : entity.getCost(), shop);
                RiskCheckResult finalRiskRes = riskRes;
                BigDecimal finalRiskBonus = riskBonus;
                CompletableFuture<Boolean> myupdateBonusHistory1 = CompletableFuture.supplyAsync(() -> {
                    return updateBonusHistoryLimit(entity.getBonusPoolID(), entity.getGroupID(), entity.getProjectID(), entity.getUserID(), entity.getBonusAction(), (finalRiskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.TO_AUDIT.getCode() || finalRiskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.BLACK_AUDITED.getCode()) ? BigDecimal.ZERO : finalRiskBonus, entity.getBonusTime(), entity.getShopID(), false, false);
                }, coreThreadPool);


                CompletableFuture<Boolean> myUpdateConsBonusLimit1 = CompletableFuture.supplyAsync(() -> {
                    return updateConsBonusLimit(entity.getGroupID(), entity.getBonusPoolID(), entity.getProjectID(), entity.getUserID(), entity.getBonusTime(), (finalRiskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.TO_AUDIT.getCode() || finalRiskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.BLACK_AUDITED.getCode()) ? BigDecimal.ZERO : finalRiskBonus, (finalRiskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.TO_AUDIT.getCode() || finalRiskRes.getRiskBonusHandleType() == RiskBonusHandleTypeEnum.BLACK_AUDITED.getCode()) ? BigDecimal.ZERO : entity.getCost(), shop);
                }, coreThreadPool);
                CompletableFuture.allOf(myupdateBonusHistory1, myUpdateConsBonusLimit1).join();

                var myupdateBonusHistoryLimit = myupdateBonusHistory1.join();
                var myUpdateConsBonusLimit = myUpdateConsBonusLimit1.join();

                //#region 赋值mBonusRuleHistory

                //
                var bonusRuleHistory = new BonusRuleHistory();
                bonusRuleHistory.setGroupId(entity.getGroupID());
                bonusRuleHistory.setBonusPoolId(entity.getBonusPoolID());
                bonusRuleHistory.setUserId(entity.getUserID());
                bonusRuleHistory.setBonus(firstBonus.getBonus());
                bonusRuleHistory.setProjectId(entity.getProjectID());
                bonusRuleHistory.setRefId(entity.getRefId() + "_" + firstBonus.getmBonusRuleID());
                bonusRuleHistory.setRuleName(firstBonus.getRuleName());

                //#endregion 赋值mBonusRuleHistory
                bonusRuleHistoryRepository.insert(bonusRuleHistory);
            } else {
                res.bizCode = result.getdStatus();
                res.msg = result.getMessage();
            }
            //#endregion

            //endregion
        }

        res.data.bonusCalculateDetail = sDesc.toString();
        return res;
    }

    //region GetActivityRuleBonus
    private List<BonusActivityRuleInfo> GetActivityRuleBonus(long groupID, long projectID, long memberPoolID, long shopID, BigDecimal bonus, long userID, LocalDateTime tradeTime, long bonusPoolID, Category category, List<BonusClearRule> bonusClearRuleList, StringBuilder sbDesc, Map<Integer, List<String>> dicExternalSystemType, Boolean isOnlyCheck, BonusRuleSetting mallBonusActivityRuleSetting, Integer computingMode, List<ConsumePayCModel> payTypeList) {
        if (computingMode == null) {
            computingMode = 0;
        }
        BonusComputingModelEnum bonusComputingModelEnum = BonusComputingModelEnum.getEnum(computingMode);
        List<BonusActivityRuleInfo> mBonusActivityRuleSelectedlist = new ArrayList<>();
        if (bonus.compareTo(BigDecimal.ZERO) < 1) {
            return mBonusActivityRuleSelectedlist;
        }
        var member = memberRepository.getNormalMember(groupID, memberPoolID, userID);
        //找不到用户的会员卡
        if (member == null || member.getMemberCardConfigId() == 0) {
            return mBonusActivityRuleSelectedlist;
        }
        //生日判断
        var userinfo = userInfoRepository.getByUserId(userID);
        var bounsActivityRuleList = bonusActivityRuleRepository.getListByCardTypeID(projectID, tradeTime);
        if (CollectionUtils.isEmpty(bounsActivityRuleList)) {
            return mBonusActivityRuleSelectedlist;
        }
        for (var bonusActivityRule : bounsActivityRuleList) {
            //region 规则匹配
            //会员等级判断
            if (bonusActivityRule.getMccIdList() == null || !bonusActivityRule.getMccIdList().contains(member.getMemberCardConfigId())) {
                continue;
            }

            //参与时间判断
            var isBonusActivityJoinTIme = isBonusActivityJoinTime(bonusActivityRule, tradeTime);
            if (!isBonusActivityJoinTIme) {
                continue;
            }

            //会员属性判断
            var isMemberAttribute = isMemberAttribute(bonusActivityRule, tradeTime, userinfo);
            if (!isMemberAttribute) continue;

            //外部条件判断
            var isExternalSystem = isExternalSystem(bonusActivityRule, dicExternalSystemType);
            if (!isExternalSystem) continue;

            //限制次数判断
            var isConsumeUserActivityLimit = isConsumeUserActivityLimit(bonusActivityRule, projectID, userID, tradeTime);
            if (!isConsumeUserActivityLimit) continue;

            //支付方式判断
            var checkPayTypeRes = checkPayType(bonusActivityRule, payTypeList);
            if (!checkPayTypeRes) continue;

            //region selectRule赋值
            BonusActivityRuleInfo selectRule = new BonusActivityRuleInfo();
            selectRule.activityClearTimeType = bonusActivityRule.getActivityClearTimeType();// ActivityClearTimeTypeEnum.getEnum(bonusActivityRule.getActivityClearTimeType());
            selectRule.bonusClearTime = bonusActivityRule.getActivityClearTime();
            selectRule.enjoyAlone = bonusActivityRule.getEnjoyAlone().equals(1);
            selectRule.mBonusActivityRuleId = bonusActivityRule.getId();
            selectRule.ruleName = bonusActivityRule.getRuleName();
            selectRule.additionalGiveBonusMax = bonusActivityRule.getAdditionalGiveBonusMax();
            selectRule.basicsBonus = bonus;

//            DateTimeFormatter fmt = DateTimeFormatter.ofPattern("yyyy-MM-dd 00:00:00");
//            DateTimeFormatter fmt1 = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

            if (bonusActivityRule.getActivityClearTimeType() == ActivityClearTimeTypeEnum.NOALONECLEAR.getCode()) {
                if (bonusClearRuleList.size() > 0) {
                    selectRule.bonusClearTime = bonusClearRuleList.get(0).getClearTime();
                } else {
                    selectRule.bonusClearTime = LocalDateTime.parse(LocalDateTime.now().plusYears(100).format(fmt), fmt1);
                }
            } else if (bonusActivityRule.getActivityClearTimeType() == ActivityClearTimeTypeEnum.CERTAINLYDURATIONCLEAR.getCode()) {
                if (bonusActivityRule.getClearDelayDays() != null) {
                    selectRule.bonusClearTime = LocalDateTime.parse(tradeTime.plusDays((bonusActivityRule.getClearDelayDays() + 1)).format(fmt), fmt1);
                } else {
                    selectRule.bonusClearTime = LocalDateTime.parse(LocalDateTime.now().plusYears(100).format(fmt), fmt1);
                }
            }
            //endregion

            //region 商户判断，业态，商场判断
            var isShop = isShop(bonusActivityRule, shopID);
            if (isShop.contains()) {
                selectRule.multiple = isShop.getMultiple();
                selectRule.bonus = getBigDecimal(bonusComputingModelEnum, (isShop.getMultiple().multiply(bonus)));
                mBonusActivityRuleSelectedlist.add(selectRule);
                continue;
            }
            var isMallCategory = isCategory(bonusActivityRule, category);
            if (isMallCategory.contains()) {
                selectRule.multiple = isMallCategory.getMultiple();
                selectRule.bonus = getBigDecimal(bonusComputingModelEnum, (isMallCategory.getMultiple().multiply(bonus)));
                mBonusActivityRuleSelectedlist.add(selectRule);
                continue;
            }
            if (bonusActivityRule.getMultiple() != null && bonusActivityRule.getMultiple().compareTo(BigDecimal.ZERO) > 0) {
                selectRule.multiple = bonusActivityRule.getMultiple();
                selectRule.bonus = getBigDecimal(bonusComputingModelEnum, (selectRule.multiple.multiply(bonus)));
                mBonusActivityRuleSelectedlist.add(selectRule);
                continue;
            }

            //endregion
            //endregion
        }
        //region 判断规则是否叠加
        if (mBonusActivityRuleSelectedlist.size() > 1) {
            var mRuleEnjoyAlone = mBonusActivityRuleSelectedlist.stream().filter(w -> w.enjoyAlone == true).collect(Collectors.toList());
            var mRuleNoEnjoyAloneItem = mBonusActivityRuleSelectedlist.stream().filter(w -> w.enjoyAlone == false).sorted(Comparator.comparing(BonusActivityRuleInfo::getMultiple).reversed().thenComparing(p -> p.bonusClearTime, Comparator.nullsLast(LocalDateTime::compareTo).reversed())).findFirst().orElse(null);
            if (mRuleEnjoyAlone.size() > 0 && mRuleNoEnjoyAloneItem != null) {
                var sumMultiple = mRuleEnjoyAlone.stream().map(BonusActivityRuleInfo::getMultiple).reduce(BigDecimal.ZERO, BigDecimal::add);
                if (mRuleNoEnjoyAloneItem.multiple.compareTo(sumMultiple) > -1) {
                    mBonusActivityRuleSelectedlist = new ArrayList<>();
                    mBonusActivityRuleSelectedlist.add(mRuleNoEnjoyAloneItem);
                } else {
                    mBonusActivityRuleSelectedlist = mRuleEnjoyAlone;
                }
            } else if (mRuleEnjoyAlone.size() > 0) {
                mBonusActivityRuleSelectedlist = mRuleEnjoyAlone;
            } else {
                mBonusActivityRuleSelectedlist = new ArrayList<>();
                mBonusActivityRuleSelectedlist.add(mRuleNoEnjoyAloneItem);
            }
        }
        //endregion

        if (mBonusActivityRuleSelectedlist.size() > 0) {
            var mBonusActivityRuleIDs = String.join(",", mBonusActivityRuleSelectedlist.stream().map(t -> String.valueOf(t.getmBonusActivityRuleId())).collect(Collectors.toList()));
            var mysumMultiple = mBonusActivityRuleSelectedlist.stream().map(t -> t.getMultiple()).reduce(BigDecimal.ZERO, BigDecimal::add);
            var mysecondBonus = mBonusActivityRuleSelectedlist.stream().map(t -> t.getBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
            sbDesc.append(MessageFormatUtil.Format("消费积分活动规则id：{0}，活动倍数{1}倍;  ", mBonusActivityRuleIDs, mysumMultiple));
            sbDesc.append(MessageFormatUtil.Format("应得{0}积分;  \r\n", mysecondBonus));

            //region 判断每人活动额外得到积分

            //for (var m : mBonusActivityRuleSelectedlist) {
            //    //计算每倍积分
            //    BigDecimal beiBonus = bonus; //totalBonus / sumMultiple;
            //
            //    if (m.getAdditionalGiveBonusMax() != null) {
            //        if (m.getAdditionalGiveBonusMax().compareTo(BigDecimal.ZERO) == 1) {
            //            //计算额外赠送积分
            //            BigDecimal ewaiBonus = m.getBonus().subtract(beiBonus); //m.Bonus - beiBonus; //
            //            //活动用户累计赠送的额外积分
            //            BigDecimal userAdditionalBonus = UserAdditionalBonus(projectID, userID, m.mBonusActivityRuleId);
            //            //已经超出范围
            //            //if (userAdditionalBonus > (decimal)m.AdditionalGiveBonusMax.Value)
            //            if (userAdditionalBonus.compareTo(m.getAdditionalGiveBonusMax()) == 1) {
            //                sbDesc.append("其中活动id" + m.getmBonusActivityRuleId() + "：已经超出每人额外赠送积分的最大值，所以此活动获得额外送积分：0 \r\n");
            //                m.setBonus(bonus);
            //            }
            //            //加上本次超出范围
            //            else if ((userAdditionalBonus.add(ewaiBonus)).compareTo(m.getAdditionalGiveBonusMax()) == 1) {
            //                //本次额外积分
            //                var myEwBonus = (m.getAdditionalGiveBonusMax().subtract(userAdditionalBonus));
            //                sbDesc.append("其中活动id" + m.getmBonusActivityRuleId() + "：已经超出每人额外赠送积分的最大值，所以此活动获得额外送积分：" + myEwBonus + "\r\n");
            //                m.setBonus((myEwBonus.add(bonus)));
            //            }
            //        }
            //    }
            //    m.additionalBonus = m.getBonus().subtract(beiBonus);
            //}
            //endregion

            //var mallBonusActivityRuleSetting = bonusRuleSettingRepository.GetByProjectID(projectID);
            if ((mallBonusActivityRuleSetting != null)) {
                //#region 判断倍率是否超过上限倍率
                if (mallBonusActivityRuleSetting.getMaxMultple() != null && !mallBonusActivityRuleSetting.getMaxMultple().equals(Integer.valueOf(0))) {
                    boolean isChaoLimit = false;
                    if (mallBonusActivityRuleSetting.getMaxMultple().compareTo(0) > -1) {
                        if (mBonusActivityRuleSelectedlist.size() == 1) {
                            if (mBonusActivityRuleSelectedlist.get(0).multiple.compareTo(new BigDecimal(mallBonusActivityRuleSetting.getMaxMultple())) > -1) {
                                isChaoLimit = true;
                                mBonusActivityRuleSelectedlist.get(0).multiple = new BigDecimal(mallBonusActivityRuleSetting.getMaxMultple());
                                mBonusActivityRuleSelectedlist.get(0).bonus = getBigDecimal(bonusComputingModelEnum, (new BigDecimal(mallBonusActivityRuleSetting.getMaxMultple()).multiply(bonus)));
                            }
                        } else {
                            var sumMultiple = mBonusActivityRuleSelectedlist.stream().map(t -> t.getMultiple()).reduce(BigDecimal.ZERO, BigDecimal::add);
                            if (sumMultiple.compareTo(new BigDecimal(mallBonusActivityRuleSetting.getMaxMultple())) > -1) {
                                isChaoLimit = true;
                                var no_Multiple = sumMultiple.subtract(new BigDecimal(mallBonusActivityRuleSetting.getMaxMultple()));
                                mBonusActivityRuleSelectedlist = mBonusActivityRuleSelectedlist.stream().sorted(Comparator.comparing(BonusActivityRuleInfo::getBonusClearTime)).collect(Collectors.toList());
                                for (var selected2 : mBonusActivityRuleSelectedlist) {
                                    if (no_Multiple.compareTo(selected2.getMultiple()) == 1) {
                                        no_Multiple = no_Multiple.subtract(selected2.getMultiple());
                                        selected2.setMultiple(BigDecimal.ZERO);
                                        selected2.setBonus(BigDecimal.ZERO);
                                        selected2.setAdditionalBonus(BigDecimal.ZERO);
                                    } else {
                                        selected2.setMultiple(selected2.getMultiple().subtract(no_Multiple));
                                        selected2.setBonus(getBigDecimal(bonusComputingModelEnum, (selected2.getMultiple().multiply(bonus))));

                                        BigDecimal awBonus = selected2.getBonus().subtract(selected2.getBasicsBonus());
                                        //awBonus>0
                                        if (awBonus.compareTo(new BigDecimal("0.00")) == 1) {
                                            selected2.setAdditionalBonus(awBonus);
                                        } else {
                                            selected2.setAdditionalBonus(BigDecimal.ZERO);
                                        }
                                        break;
                                    }
                                }
                                mBonusActivityRuleSelectedlist = mBonusActivityRuleSelectedlist.stream().filter(w -> w.getMultiple().compareTo(BigDecimal.ZERO) > -1).collect(Collectors.toList());
                            }
                        }
                    }
                    if (isChaoLimit) {
                        mBonusActivityRuleIDs = String.join(",", mBonusActivityRuleSelectedlist.stream().map(s -> String.valueOf(s.getmBonusActivityRuleId())).collect(Collectors.toList()));
                        mysumMultiple = mBonusActivityRuleSelectedlist.stream().map(t -> t.getMultiple()).reduce(BigDecimal.ZERO, BigDecimal::add);
                        mysecondBonus = mBonusActivityRuleSelectedlist.stream().map(t -> t.getBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
                        sbDesc.append(MessageFormatUtil.Format("已超出单笔最大倍数上限，最大倍数为:{0}倍;\r\n", mallBonusActivityRuleSetting.getMaxMultple()));
                        //sbDesc.append(MessageFormatUtil.Format("消费积分活动规则id：{0}，活动倍数{1}倍;  ", mBonusActivityRuleIDs, mysumMultiple));
                        //sbDesc.append(MessageFormatUtil.Format("应得{0}积分;  ", mysecondBonus));
                    }

                }
                //#endregion

                //#region 判断积分是否超过上限积分

                if (mallBonusActivityRuleSetting.getExtraMaxBonus() != null && !mallBonusActivityRuleSetting.getExtraMaxBonus().equals(Integer.valueOf(0))) {
                    if (mallBonusActivityRuleSetting.getExtraMaxBonus().compareTo(BigDecimal.ZERO) == 1) {
                        //计算总积分
                        BigDecimal totalBonus = mBonusActivityRuleSelectedlist.stream().map(t -> t.getBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
                        var sumMultiple = mBonusActivityRuleSelectedlist.stream().map(t -> t.getMultiple()).reduce(BigDecimal.ZERO, BigDecimal::add);
                        //计算每倍积分
                        BigDecimal beiBonus = totalBonus.divide(sumMultiple, 2, BigDecimal.ROUND_HALF_UP);
                        //计算额外赠送积分
                        BigDecimal ewaiBonus = totalBonus.subtract(beiBonus);

                        if (ewaiBonus.compareTo(mallBonusActivityRuleSetting.getExtraMaxBonus()) == 1) {
                            //算出需要扣除的积分
                            BigDecimal no_Bonus = totalBonus.subtract(mallBonusActivityRuleSetting.getExtraMaxBonus().add(beiBonus));
                            mBonusActivityRuleSelectedlist = mBonusActivityRuleSelectedlist.stream().sorted(Comparator.comparing(BonusActivityRuleInfo::getBonusClearTime)).collect(Collectors.toList());
                            for (var selected2 : mBonusActivityRuleSelectedlist) {
                                if (no_Bonus.compareTo(selected2.getBonus()) > -1) {
                                    no_Bonus = no_Bonus.subtract(selected2.getBonus());
                                    selected2.setBonus(BigDecimal.ZERO);
                                    selected2.setAdditionalBonus(BigDecimal.ZERO);
                                } else {
                                    selected2.setBonus(selected2.getBonus().subtract(no_Bonus));
                                    BigDecimal awBonus = selected2.getBonus().subtract(selected2.getBasicsBonus());
                                    //awBonus>0
                                    if (awBonus.compareTo(new BigDecimal("0.00")) == 1) {
                                        selected2.setAdditionalBonus(awBonus);
                                    } else {
                                        selected2.setAdditionalBonus(BigDecimal.ZERO);
                                    }
                                    break;
                                }
                            }
                            mBonusActivityRuleIDs = String.join(",", mBonusActivityRuleSelectedlist.stream().map(s -> String.valueOf(s.getmBonusActivityRuleId())).collect(Collectors.toList()));
                            mysumMultiple = mBonusActivityRuleSelectedlist.stream().map(t -> t.getMultiple()).reduce(BigDecimal.ZERO, BigDecimal::add);
                            mysecondBonus = mBonusActivityRuleSelectedlist.stream().map(t -> t.getBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
                            sbDesc.append(MessageFormatUtil.Format("已超出单笔额外赠送积分最大值，所以该笔消费可获得额外赠送积分: {0}积分;\r\n", mallBonusActivityRuleSetting.getExtraMaxBonus()));
                            //sbDesc.append(MessageFormatUtil.Format("消费积分活动规则id：{0}，活动倍数{1}倍; \r\n ", mBonusActivityRuleIDs, mysumMultiple));
                        }
                    }
                }

                //#endregion
            }
        }
        if (!isOnlyCheck) {
            //region 加上限制次数
            if (mBonusActivityRuleSelectedlist.size() > 0) {
                for (var mBonusActivityRule2Info : mBonusActivityRuleSelectedlist) {
                    BigDecimal beiBonus = bonus; //totalBonus / sumMultiple;
                    BigDecimal ewaiBonus = mBonusActivityRule2Info.getBonus().subtract(beiBonus);
                    ConsumeUserActivityLimitAdd(groupID, bonusPoolID, projectID, userID, mBonusActivityRule2Info.getmBonusActivityRuleId(), mBonusActivityRule2Info.getBonus(), tradeTime, ewaiBonus);
                }
            }
            //endregion
        }

        return mBonusActivityRuleSelectedlist;
    }
    //endregion

    //region GetActivityRuleBonus2
    private List<BonusActivityRuleInfo> GetActivityRuleBonus2(long groupID, long projectID, long memberPoolID, long shopID, BigDecimal bonus, long userID, LocalDateTime tradeTime, long bonusPoolID, Category category, List<BonusClearRule> bonusClearRuleList, StringBuilder sbDesc, Map<Integer, List<String>> dicExternalSystemType, Boolean isOnlyCheck, BonusRuleSetting mallBonusActivityRuleSetting, Integer computingMode, List<ConsumePayCModel> payTypeList) {
        if (computingMode == null) {
            computingMode = 0;
        }
        BonusComputingModelEnum bonusComputingModelEnum = BonusComputingModelEnum.getEnum(computingMode);
        List<BonusActivityRuleInfo> mBonusActivityRuleSelectedlist = new ArrayList<>();
        if (bonus.compareTo(BigDecimal.ZERO) < 1) {
            return mBonusActivityRuleSelectedlist;
        }
        var member = memberRepository.getNormalMember(groupID, memberPoolID, userID);
        //找不到用户的会员卡
        if (member == null || member.getMemberCardConfigId() == 0) {
            return mBonusActivityRuleSelectedlist;
        }
        //生日判断
        var userinfo = userInfoRepository.getByUserId(userID);
        var bounsActivityRuleList = bonusActivityRuleRepository.getListByCardTypeID(projectID, tradeTime);
        if (CollectionUtils.isEmpty(bounsActivityRuleList)) {
            return mBonusActivityRuleSelectedlist;
        }
        for (var bonusActivityRule : bounsActivityRuleList) {
            //region 规则匹配
            //会员等级判断
            if (bonusActivityRule.getMccIdList() == null || !bonusActivityRule.getMccIdList().contains(member.getMemberCardConfigId())) {
                continue;
            }

            //参与时间判断
            var isBonusActivityJoinTIme = isBonusActivityJoinTime(bonusActivityRule, tradeTime);
            if (!isBonusActivityJoinTIme) {
                continue;
            }

            //会员属性判断
            var isMemberAttribute = isMemberAttribute(bonusActivityRule, tradeTime, userinfo);
            if (!isMemberAttribute) continue;

            //外部条件判断
            var isExternalSystem = isExternalSystem(bonusActivityRule, dicExternalSystemType);
            if (!isExternalSystem) continue;

            //限制次数判断
            var isConsumeUserActivityLimit = isConsumeUserActivityLimit(bonusActivityRule, projectID, userID, tradeTime);
            if (!isConsumeUserActivityLimit) continue;

            //支付方式判断
            var checkPayTypeRes = checkPayType(bonusActivityRule, payTypeList);
            if (!checkPayTypeRes) continue;

            //region selectRule赋值
            BonusActivityRuleInfo selectRule = new BonusActivityRuleInfo();
            selectRule.activityClearTimeType = bonusActivityRule.getActivityClearTimeType();// ActivityClearTimeTypeEnum.getEnum(bonusActivityRule.getActivityClearTimeType());
            selectRule.bonusClearTime = bonusActivityRule.getActivityClearTime();
            selectRule.enjoyAlone = bonusActivityRule.getEnjoyAlone().equals(1);
            selectRule.mBonusActivityRuleId = bonusActivityRule.getId();
            selectRule.ruleName = bonusActivityRule.getRuleName();
            selectRule.additionalGiveBonusMax = bonusActivityRule.getAdditionalGiveBonusMax();
            selectRule.basicsBonus = BigDecimal.ZERO;
            selectRule.bonusType = 2;
//            DateTimeFormatter fmt = DateTimeFormatter.ofPattern("yyyy-MM-dd 00:00:00");
//            DateTimeFormatter fmt1 = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

            if (bonusActivityRule.getActivityClearTimeType() == ActivityClearTimeTypeEnum.NOALONECLEAR.getCode()) {
                if (bonusClearRuleList.size() > 0) {
                    selectRule.bonusClearTime = bonusClearRuleList.get(0).getClearTime();
                } else {
                    selectRule.bonusClearTime = LocalDateTime.parse(LocalDateTime.now().plusYears(100).format(fmt), fmt1);
                }
            } else if (bonusActivityRule.getActivityClearTimeType() == ActivityClearTimeTypeEnum.CERTAINLYDURATIONCLEAR.getCode()) {
                if (bonusActivityRule.getClearDelayDays() != null) {
                    selectRule.bonusClearTime = LocalDateTime.parse(tradeTime.plusDays((bonusActivityRule.getClearDelayDays() + 1)).format(fmt), fmt1);
                } else {
                    selectRule.bonusClearTime = LocalDateTime.parse(LocalDateTime.now().plusYears(100).format(fmt), fmt1);
                }
            }
            //endregion

            //region 商户判断，业态，商场判断
            var isShop = isShop(bonusActivityRule, shopID);
            if (isShop.contains()) {
                selectRule.multiple = isShop.getMultiple();
                selectRule.bonus = getBigDecimal(bonusComputingModelEnum, (isShop.getMultiple().multiply(bonus)));
                mBonusActivityRuleSelectedlist.add(selectRule);
                continue;
            }
            var isMallCategory = isCategory(bonusActivityRule, category);
            if (isMallCategory.contains()) {
                selectRule.multiple = isMallCategory.getMultiple();
                selectRule.bonus = getBigDecimal(bonusComputingModelEnum, (isMallCategory.getMultiple().multiply(bonus)));
                mBonusActivityRuleSelectedlist.add(selectRule);
                continue;
            }
            if (bonusActivityRule.getMultiple() != null && bonusActivityRule.getMultiple().compareTo(BigDecimal.ZERO) > 0) {
                selectRule.multiple = bonusActivityRule.getMultiple();
                selectRule.bonus = getBigDecimal(bonusComputingModelEnum, (selectRule.multiple.multiply(bonus)));
                mBonusActivityRuleSelectedlist.add(selectRule);
                continue;
            }

            //endregion
            //endregion
        }
        //region 判断规则是否叠加
        if (mBonusActivityRuleSelectedlist.size() > 1) {
            var mRuleEnjoyAlone = mBonusActivityRuleSelectedlist.stream().filter(w -> w.enjoyAlone == true).collect(Collectors.toList());
            var mRuleNoEnjoyAloneItem = mBonusActivityRuleSelectedlist.stream().filter(w -> w.enjoyAlone == false).sorted(Comparator.comparing(BonusActivityRuleInfo::getMultiple).reversed().thenComparing(p -> p.bonusClearTime, Comparator.nullsLast(LocalDateTime::compareTo).reversed())).findFirst().orElse(null);
            if (mRuleEnjoyAlone.size() > 0 && mRuleNoEnjoyAloneItem != null) {
                var sumMultiple = mRuleEnjoyAlone.stream().map(BonusActivityRuleInfo::getMultiple).reduce(BigDecimal.ZERO, BigDecimal::add);
                if (mRuleNoEnjoyAloneItem.multiple.compareTo(sumMultiple) > -1) {
                    mBonusActivityRuleSelectedlist = new ArrayList<>();
                    mBonusActivityRuleSelectedlist.add(mRuleNoEnjoyAloneItem);
                } else {
                    mBonusActivityRuleSelectedlist = mRuleEnjoyAlone;
                }
            } else if (mRuleEnjoyAlone.size() > 0) {
                mBonusActivityRuleSelectedlist = mRuleEnjoyAlone;
            } else {
                mBonusActivityRuleSelectedlist = new ArrayList<>();
                mBonusActivityRuleSelectedlist.add(mRuleNoEnjoyAloneItem);
            }
        }
        //endregion

        if (mBonusActivityRuleSelectedlist.size() > 0) {
            var mBonusActivityRuleIDs = String.join(",", mBonusActivityRuleSelectedlist.stream().map(t -> String.valueOf(t.getmBonusActivityRuleId())).collect(Collectors.toList()));
            var mysumMultiple = mBonusActivityRuleSelectedlist.stream().map(t -> t.getMultiple()).reduce(BigDecimal.ZERO, BigDecimal::add);
            var mysecondBonus = mBonusActivityRuleSelectedlist.stream().map(t -> t.getBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
            sbDesc.append(MessageFormatUtil.Format("\r\n消费积分活动规则id：{0}，活动倍数{1}倍; \r\n ", mBonusActivityRuleIDs, mysumMultiple));
            sbDesc.append(MessageFormatUtil.Format("应得活动积分{0}积分;  \r\n", mysecondBonus));

            //region 判断每人活动额外得到积分
            boolean isGiveBonusMax = false;
            for (var m : mBonusActivityRuleSelectedlist) {
                //计算每倍积分
                //BigDecimal beiBonus = bonus; //totalBonus / sumMultiple;

                if (m.getAdditionalGiveBonusMax() != null) {
                    if (m.getAdditionalGiveBonusMax().compareTo(BigDecimal.ZERO) == 1) {
                        isGiveBonusMax = true;
                        //计算额外赠送积分
                        BigDecimal ewaiBonus = m.getBonus();//.subtract(beiBonus); //m.Bonus - beiBonus; //
                        //活动用户累计赠送的额外积分
                        BigDecimal userAdditionalBonus = UserAdditionalBonus(projectID, userID, m.mBonusActivityRuleId);
                        //已经超出范围
                        //if (userAdditionalBonus > (decimal)m.AdditionalGiveBonusMax.Value)
                        if (userAdditionalBonus.compareTo(m.getAdditionalGiveBonusMax()) == 1) {
                            sbDesc.append("其中活动id" + m.getmBonusActivityRuleId() + "：已超出每人额外赠送积分的最大值，所以此活动获得额外送积分：0 \r\n");
                            //m.setBonus(bonus);
                            m.setBonus(BigDecimal.ZERO);
                        }
                        //加上本次超出范围
                        else if ((userAdditionalBonus.add(ewaiBonus)).compareTo(m.getAdditionalGiveBonusMax()) == 1) {
                            //本次额外积分
                            var myEwBonus = (m.getAdditionalGiveBonusMax().subtract(userAdditionalBonus));
                            sbDesc.append("其中活动id" + m.getmBonusActivityRuleId() + "：已超出每人额外赠送积分的最大值，所以此活动获得额外送积分：" + myEwBonus + "\r\n");
                            //m.setBonus((myEwBonus.add(bonus)));
                            m.setBonus(myEwBonus);
                        }
                    }
                }
                m.additionalBonus = m.getBonus();
            }

            if (isGiveBonusMax) {
                mBonusActivityRuleSelectedlist = mBonusActivityRuleSelectedlist.stream().filter(f -> f.getBonus().compareTo(BigDecimal.ZERO) == 1).collect(Collectors.toList());//.Where(w => w.Bonus > 0).ToList();
            }
            //endregion

            //#region 判断倍率是否超过上限倍率
            if (mallBonusActivityRuleSetting.getMaxMultple() != null && !mallBonusActivityRuleSetting.getMaxMultple().equals(Integer.valueOf(0))) {
                boolean isChaoLimit = false;
                if (mallBonusActivityRuleSetting.getMaxMultple().compareTo(0) > -1) {
                    BigDecimal myExtraMaxBonus = getBigDecimal(bonusComputingModelEnum, (new BigDecimal(mallBonusActivityRuleSetting.getMaxMultple()).multiply(bonus)));
                    //计算总积分
                    BigDecimal totalBonus = mBonusActivityRuleSelectedlist.stream().map(t -> t.getBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
                    //var sumMultiple = mBonusActivityRuleSelectedlist.stream().map(t -> t.getMultiple()).reduce(BigDecimal.ZERO, BigDecimal::add);
                    //计算每倍积分
                    //BigDecimal beiBonus = bonus; //totalBonus.divide(sumMultiple, 2, BigDecimal.ROUND_HALF_UP);
                    //计算额外赠送积分
                    //BigDecimal ewaiBonus = totalBonus; //totalBonus.subtract(beiBonus);

                    if (totalBonus.compareTo(myExtraMaxBonus) == 1) {
                        isChaoLimit = true;
                        //算出需要扣除的积分
                        BigDecimal no_Bonus = totalBonus.subtract(myExtraMaxBonus);
                        mBonusActivityRuleSelectedlist = mBonusActivityRuleSelectedlist.stream().sorted(Comparator.comparing(BonusActivityRuleInfo::getBonusClearTime)).collect(Collectors.toList());
                        for (var selected2 : mBonusActivityRuleSelectedlist) {
                            if (no_Bonus.compareTo(selected2.getBonus()) > -1) {
                                no_Bonus = no_Bonus.subtract(selected2.getBonus());
                                selected2.setBonus(BigDecimal.ZERO);
                                selected2.setAdditionalBonus(BigDecimal.ZERO);
                            } else {
                                selected2.setBonus(selected2.getBonus().subtract(no_Bonus));
                                BigDecimal awBonus = selected2.getBonus(); //selected2.getBonus().subtract(selected2.getBasicsBonus());
                                //awBonus>0
                                if (awBonus.compareTo(new BigDecimal("0.00")) == 1) {
                                    selected2.setAdditionalBonus(awBonus);
                                } else {
                                    selected2.setAdditionalBonus(BigDecimal.ZERO);
                                }
                                break;
                            }
                        }
                        //mBonusActivityRuleIDs = String.join(",", mBonusActivityRuleSelectedlist.stream().map(s -> String.valueOf(s.getmBonusActivityRuleId())).collect(Collectors.toList()));
                        //mysumMultiple = mBonusActivityRuleSelectedlist.stream().map(t -> t.getMultiple()).reduce(BigDecimal.ZERO, BigDecimal::add);
                        //mysecondBonus = mBonusActivityRuleSelectedlist.stream().map(t -> t.getBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
                        //sbDesc.append(MessageFormatUtil.Format("已超出单笔额外赠送积分最大值，所以该笔消费可获得额外赠送积分: {0}积分;\r\n", mallBonusActivityRuleSetting.getExtraMaxBonus()));
                        //sbDesc.append(MessageFormatUtil.Format("消费积分活动规则id：{0}，活动倍数{1}倍; \r\n ", mBonusActivityRuleIDs, mysumMultiple));
                        mBonusActivityRuleSelectedlist = mBonusActivityRuleSelectedlist.stream().filter(f -> f.getBonus().compareTo(BigDecimal.ZERO) == 1).collect(Collectors.toList());//.Where(w => w.Bonus > 0).ToList();
                    }

                    //region 老倍率计算
//                    if (mBonusActivityRuleSelectedlist.size() == 1) {
//                        if (mBonusActivityRuleSelectedlist.get(0).multiple.compareTo(new BigDecimal(mallBonusActivityRuleSetting.getMaxMultple())) > -1) {
//                            isChaoLimit = true;
//                            mBonusActivityRuleSelectedlist.get(0).multiple = new BigDecimal(mallBonusActivityRuleSetting.getMaxMultple());
//                            mBonusActivityRuleSelectedlist.get(0).bonus = new BigDecimal(mallBonusActivityRuleSetting.getMaxMultple()).multiply(bonus);
//                        }
//                    }
//                    else {
//                        var sumMultiple = mBonusActivityRuleSelectedlist.stream().map(t -> t.getMultiple()).reduce(BigDecimal.ZERO, BigDecimal::add);
//                        if (sumMultiple.compareTo(new BigDecimal(mallBonusActivityRuleSetting.getMaxMultple())) > -1) {
//                            isChaoLimit = true;
//                            var no_Multiple = sumMultiple.subtract(new BigDecimal(mallBonusActivityRuleSetting.getMaxMultple()));
//                            mBonusActivityRuleSelectedlist = mBonusActivityRuleSelectedlist.stream().sorted(Comparator.comparing(BonusActivityRuleInfo::getBonusClearTime)).collect(Collectors.toList());
//                            for (var selected2 : mBonusActivityRuleSelectedlist) {
//                                if (no_Multiple.compareTo(selected2.getMultiple()) == 1) {
//                                    no_Multiple = no_Multiple.subtract(selected2.getMultiple());
//                                    selected2.setMultiple(BigDecimal.ZERO);
//                                    selected2.setBonus(BigDecimal.ZERO);
//                                    selected2.setAdditionalBonus(BigDecimal.ZERO);
//                                } else {
//                                    selected2.setMultiple(selected2.getMultiple().subtract(no_Multiple));
//                                    selected2.setBonus((selected2.getMultiple().multiply(bonus)));
//
//                                    BigDecimal awBonus = selected2.getBonus().subtract(selected2.getBasicsBonus());
//                                    //awBonus>0
//                                    if (awBonus.compareTo(new BigDecimal("0.00")) == 1) {
//                                        selected2.setAdditionalBonus(awBonus);
//                                    } else {
//                                        selected2.setAdditionalBonus(BigDecimal.ZERO);
//                                    }
//                                    break;
//                                }
//                            }
//                            mBonusActivityRuleSelectedlist = mBonusActivityRuleSelectedlist.stream().filter(w -> w.getMultiple().compareTo(BigDecimal.ZERO) > -1).collect(Collectors.toList());
//                        }
//                    }
                    //endregion

                }
                if (isChaoLimit) {
                    //mBonusActivityRuleIDs = String.join(",", mBonusActivityRuleSelectedlist.stream().map(s -> String.valueOf(s.getmBonusActivityRuleId())).collect(Collectors.toList()));
                    //mysumMultiple = mBonusActivityRuleSelectedlist.stream().map(t -> t.getMultiple()).reduce(BigDecimal.ZERO, BigDecimal::add);
                    //mysecondBonus = mBonusActivityRuleSelectedlist.stream().map(t -> t.getBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
                    sbDesc.append(MessageFormatUtil.Format("已超出单笔最大倍数上限，最大倍数为:{0}倍;\r\n", mallBonusActivityRuleSetting.getMaxMultple()));
                    //sbDesc.append(MessageFormatUtil.Format("消费积分活动规则id：{0}，活动倍数{1}倍;  ", mBonusActivityRuleIDs, mysumMultiple));
                    //sbDesc.append(MessageFormatUtil.Format("应得{0}积分;  ", mysecondBonus));
                }

            }
            //#endregion

            //var mallBonusActivityRuleSetting = bonusRuleSettingRepository.GetByProjectID(projectID);
            //if ((mallBonusActivityRuleSetting != null)) {

            //#region 判断积分是否超过上限积分

            if (mallBonusActivityRuleSetting.getExtraMaxBonus() != null && !mallBonusActivityRuleSetting.getExtraMaxBonus().equals(Integer.valueOf(0))) {
                if (mallBonusActivityRuleSetting.getExtraMaxBonus().compareTo(BigDecimal.ZERO) == 1) {
                    //计算总积分
                    BigDecimal totalBonus = mBonusActivityRuleSelectedlist.stream().map(t -> t.getBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
                    //var sumMultiple = mBonusActivityRuleSelectedlist.stream().map(t -> t.getMultiple()).reduce(BigDecimal.ZERO, BigDecimal::add);
                    //计算每倍积分
                    //BigDecimal beiBonus = bonus; //totalBonus.divide(sumMultiple, 2, BigDecimal.ROUND_HALF_UP);
                    //计算额外赠送积分
                    //BigDecimal ewaiBonus = totalBonus; //totalBonus.subtract(beiBonus);

                    if (totalBonus.compareTo(mallBonusActivityRuleSetting.getExtraMaxBonus()) == 1) {
                        //算出需要扣除的积分
                        BigDecimal no_Bonus = totalBonus.subtract(mallBonusActivityRuleSetting.getExtraMaxBonus());
                        mBonusActivityRuleSelectedlist = mBonusActivityRuleSelectedlist.stream().sorted(Comparator.comparing(BonusActivityRuleInfo::getBonusClearTime)).collect(Collectors.toList());
                        for (var selected2 : mBonusActivityRuleSelectedlist) {
                            if (no_Bonus.compareTo(selected2.getBonus()) > -1) {
                                no_Bonus = no_Bonus.subtract(selected2.getBonus());
                                selected2.setBonus(BigDecimal.ZERO);
                                selected2.setAdditionalBonus(BigDecimal.ZERO);
                            } else {
                                selected2.setBonus(selected2.getBonus().subtract(no_Bonus));
                                BigDecimal awBonus = selected2.getBonus(); //selected2.getBonus().subtract(selected2.getBasicsBonus());
                                //awBonus>0
                                if (awBonus.compareTo(new BigDecimal("0.00")) == 1) {
                                    selected2.setAdditionalBonus(awBonus);
                                } else {
                                    selected2.setAdditionalBonus(BigDecimal.ZERO);
                                }
                                break;
                            }
                        }
                        //mBonusActivityRuleIDs = String.join(",", mBonusActivityRuleSelectedlist.stream().map(s -> String.valueOf(s.getmBonusActivityRuleId())).collect(Collectors.toList()));
                        //mysumMultiple = mBonusActivityRuleSelectedlist.stream().map(t -> t.getMultiple()).reduce(BigDecimal.ZERO, BigDecimal::add);
                        //mysecondBonus = mBonusActivityRuleSelectedlist.stream().map(t -> t.getBonus()).reduce(BigDecimal.ZERO, BigDecimal::add);
                        sbDesc.append(MessageFormatUtil.Format("已超出单笔额外赠送积分最大值，所以该笔消费可获得额外赠送积分: {0}积分;\r\n", mallBonusActivityRuleSetting.getExtraMaxBonus()));
                        //sbDesc.append(MessageFormatUtil.Format("消费积分活动规则id：{0}，活动倍数{1}倍; \r\n ", mBonusActivityRuleIDs, mysumMultiple));
                        mBonusActivityRuleSelectedlist = mBonusActivityRuleSelectedlist.stream().filter(f -> f.getBonus().compareTo(BigDecimal.ZERO) == 1).collect(Collectors.toList());//.Where(w => w.Bonus > 0).ToList();
                    }
                }
            }

            //#endregion
            //}
        }
        if (mBonusActivityRuleSelectedlist.size() > 0) {
            //region 加上限制次数
            if (!isOnlyCheck) {
                for (var mBonusActivityRule2Info : mBonusActivityRuleSelectedlist) {
//                    BigDecimal beiBonus = bonus; //totalBonus / sumMultiple;
//                    BigDecimal ewaiBonus = mBonusActivityRule2Info.getBonus().subtract(beiBonus);
                    ConsumeUserActivityLimitAdd(groupID, bonusPoolID, projectID, userID, mBonusActivityRule2Info.getmBonusActivityRuleId(), mBonusActivityRule2Info.getBonus(), tradeTime, mBonusActivityRule2Info.getAdditionalBonus());
                }
            }
            //endregion

            //region 加上基础积分
            BonusActivityRuleInfo selectRule2 = new BonusActivityRuleInfo();
            selectRule2.activityClearTimeType = ActivityClearTimeTypeEnum.NOALONECLEAR.getCode(); //bonusActivityRule.getActivityClearTimeType();// ActivityClearTimeTypeEnum.getEnum(bonusActivityRule.getActivityClearTimeType());
            selectRule2.bonusClearTime = bonusClearRuleList.size() > 0 ? bonusClearRuleList.get(0).getClearTime() : LocalDateTime.parse(LocalDateTime.now().plusYears(100).format(fmt), fmt1);
            selectRule2.enjoyAlone = true;
            selectRule2.mBonusActivityRuleId = 0L;
            selectRule2.ruleName = "基础积分";
            selectRule2.additionalGiveBonusMax = BigDecimal.ZERO;
            selectRule2.basicsBonus = BigDecimal.ZERO;
            selectRule2.bonus = bonus;
            selectRule2.multiple = new BigDecimal("1.00");
            selectRule2.additionalBonus = BigDecimal.ZERO;
            selectRule2.bonusType = 1;
            mBonusActivityRuleSelectedlist.add(selectRule2);
            //endregion
        }

        return mBonusActivityRuleSelectedlist;
    }
    //endregion


    //region ConsumeUserActivityLimitAdd
    private void ConsumeUserActivityLimitAdd(long groupID, long bonusPoolId, long projectID, long userID, long mBonusActivityRuleID, BigDecimal bonus, LocalDateTime tradeTime, BigDecimal myUserAdditionalBonus) {
        //region 获取期间每人
        var cuap = consumeUserActivityPeriodRepo.GetOneByLimitType(projectID, null, LimitNumTypeEnum.ACTIVITY_PERIOD.getCode(), userID, mBonusActivityRuleID);
        if (cuap == null) {
            ConsumeUserActivityPeriod model = new ConsumeUserActivityPeriod();
            model.setProjectId(projectID);
            model.setStatBonus(bonus);
            model.setStatCount(Integer.valueOf(1));
            model.setBizStatus(BizStatusEnum.NORMAL.getCode());
            model.setBonusActivityRuleId(mBonusActivityRuleID);
            model.setBonusPoolId(bonusPoolId);
            model.setGroupId(groupID);
            model.setUserAdditionalBonus(myUserAdditionalBonus);
            model.setLimiteType(LimitNumTypeEnum.ACTIVITY_PERIOD.getCode());
            model.setUserId(userID);
            consumeUserActivityPeriodRepo.insert(model);
        } else {
            consumeUserActivityPeriodRepo.updateBonusAndIncLimitCount2(cuap.getId(), bonus, myUserAdditionalBonus);
        }
        //endregion
        if (tradeTime != null) {
            //region每人每天
            var cuapday = consumeUserActivityPeriodRepo.GetOneByLimitType(projectID, tradeTime.toLocalDate(), LimitNumTypeEnum.ACTIVITY_PERIOD_DAY.getCode(), userID, mBonusActivityRuleID);
            if (cuapday == null) {
                ConsumeUserActivityPeriod model = new ConsumeUserActivityPeriod();
                model.setProjectId(projectID);
                model.setStatBonus(bonus);
                model.setStatCount(Integer.valueOf(1));
                model.setBizStatus(BizStatusEnum.NORMAL.getCode());
                model.setBonusActivityRuleId(mBonusActivityRuleID);
                model.setBonusPoolId(bonusPoolId);
                model.setGroupId(groupID);
                model.setLimiteType(LimitNumTypeEnum.ACTIVITY_PERIOD_DAY.getCode());
                model.setUserId(userID);
                model.setStatDate(tradeTime.toLocalDate());
                consumeUserActivityPeriodRepo.insert(model);
            } else {
                consumeUserActivityPeriodRepo.updateBonusAndIncLimitCount(cuapday.getId(), bonus);
            }
            //endregion

            //region每人每月
            LocalDate myDataMonth = LocalDate.parse(tradeTime.toLocalDate().format(dateOne));
            var cuapmonth = consumeUserActivityPeriodRepo.GetOneByLimitType(projectID, myDataMonth, LimitNumTypeEnum.ACTIVITY_PERIOD_MONTH.getCode(), userID, mBonusActivityRuleID);
            if (cuapmonth == null) {
                ConsumeUserActivityPeriod model = new ConsumeUserActivityPeriod();
                model.setProjectId(projectID);
                model.setStatBonus(bonus);
                model.setStatCount(Integer.valueOf(1));
                model.setBizStatus(BizStatusEnum.NORMAL.getCode());
                model.setBonusActivityRuleId(mBonusActivityRuleID);
                model.setBonusPoolId(bonusPoolId);
                model.setGroupId(groupID);
                model.setLimiteType(LimitNumTypeEnum.ACTIVITY_PERIOD_MONTH.getCode());
                model.setUserId(userID);
                model.setStatDate(myDataMonth);
                consumeUserActivityPeriodRepo.insert(model);
            } else {
                consumeUserActivityPeriodRepo.updateBonusAndIncLimitCount(cuapmonth.getId(), bonus);
            }
            //endregion

            //region每人每周

            LocalDate myDataWeek = DayOfWeekBeginTimeEndTime(tradeTime.toLocalDate()).get(0);
            var cuapweek = consumeUserActivityPeriodRepo.GetOneByLimitType(projectID, myDataWeek, LimitNumTypeEnum.ACTIVITY_PERIOD_WEEK.getCode(), userID, mBonusActivityRuleID);
            if (cuapweek == null) {
                ConsumeUserActivityPeriod model = new ConsumeUserActivityPeriod();
                model.setProjectId(projectID);
                model.setStatBonus(bonus);
                model.setStatCount(Integer.valueOf(1));
                model.setBizStatus(BizStatusEnum.NORMAL.getCode());
                model.setBonusActivityRuleId(mBonusActivityRuleID);
                model.setBonusPoolId(bonusPoolId);
                model.setGroupId(groupID);
                model.setLimiteType(LimitNumTypeEnum.ACTIVITY_PERIOD_WEEK.getCode());
                model.setUserId(userID);
                model.setStatDate(myDataWeek);
                consumeUserActivityPeriodRepo.insert(model);
            } else {
                consumeUserActivityPeriodRepo.updateBonusAndIncLimitCount(cuapweek.getId(), bonus);
            }
            //endregion


        }
    }
    //endregion

    //region isCategory
    public IsCatogryEntity isCategory(BonusActivityRule bonusActivityRule, Category category) {
        var IsCatogryEntity = new IsCatogryEntity();
        if (bonusActivityRule.getCategoryList() == null) {
            bonusActivityRule.setCategoryList(new ArrayList<>());
        }
        if (bonusActivityRule.getCategoryList().size() > 0) {
            for (var cate : bonusActivityRule.getCategoryList()) {
                if (category != null) {
                    if (cate.getiDList().contains(category.getId())) {
                        IsCatogryEntity.setContains(true);
                        IsCatogryEntity.setMultiple(cate.getMultiple());
                        return IsCatogryEntity;
                    }
                }
            }

        }
        IsCatogryEntity.setContains(false);
        IsCatogryEntity.setMultiple(new BigDecimal(1));
        return IsCatogryEntity;
    }
    //endregion

    //region isShop
    public IsShopEntity isShop(BonusActivityRule bonusActivityRule, long shopID) {
        var isShopEntity = new IsShopEntity();
        if (bonusActivityRule.getShopList() == null) {
            bonusActivityRule.setShopList(new ArrayList<>());
        }
        if (bonusActivityRule.getShopList().size() > 0) {
            for (var shops : bonusActivityRule.getShopList()) {
                if (shops.getiDList().contains(shopID)) {
                    isShopEntity.setContains(true);
                    isShopEntity.setMultiple(shops.getMultiple());
                    return isShopEntity;
                }
            }
        }
        isShopEntity.setContains(false);
        isShopEntity.setMultiple(new BigDecimal(1));
        return isShopEntity;
    }
    //endregion

    //region isConsumeUserActivityLimit
    public boolean isConsumeUserActivityLimit(BonusActivityRule bonusActivityRule, long projectID, long userID, LocalDateTime tradeTime) {
        if (bonusActivityRule.getIsLimiteNum() == 0) return true;
        switch (bonusActivityRule.getLimiteNum()) {
            case 0:
                return true;
        }
        if (bonusActivityRule.getLimiteType() == LimitNumTypeEnum.NONE.getCode()) {
            return true;
        }
        long myConsumeUserActivityLimitCheck = ConsumeUserActivityLimitCheck(projectID, userID, bonusActivityRule.getId(), bonusActivityRule.getLimiteType(), tradeTime);

        if ((myConsumeUserActivityLimitCheck + 1) > bonusActivityRule.getLimiteNum()) {
            return false;
        }

        return true;
    }

    //endregion

    //region 支付方式校验
    public boolean checkPayType(BonusActivityRule bonusActivityRule, List<ConsumePayCModel> consumePay) {

        //全选
        if (bonusActivityRule.getAllPayType() != null && bonusActivityRule.getAllPayType() == 1) {
            return true;
        } else {
            if (bonusActivityRule.getPayTypeList() == null || bonusActivityRule.getPayTypeList().size() == 0) {
                //非全选时，如果未配置支付方式，则默认永远不会匹配
                return false;
            }
            if (consumePay == null || consumePay.size() == 0) {
                //非全选时，则必须校验入参支付方式
                return false;
            }

            // 只有【规则配置的支付方式】全包含【消费时传入的支付方式】时，才会成功匹配到该规则
            var list_input = consumePay.stream().map(x -> x.getPayType()).collect(Collectors.toList());
            var list_config = bonusActivityRule.getPayTypeList();
            AtomicBoolean allContains = new AtomicBoolean(true);
            try {
                list_input.forEach(x -> {
                    if (list_config.contains(x) == false) {
                        allContains.set(false);
                        throw new RuntimeException("foreach退出循环");

                    }
                });
            } catch (Exception e) {
            }

            return allContains.get();
        }
    }

    //endregion

    //region 消费活动规则-参与次数限制判断

    /**
     * 获取用户获得此消费活动积分的额外积分
     *
     * @param projectID
     * @param userID
     * @param activityRuleID
     * @return
     */
    public BigDecimal UserAdditionalBonus(long projectID, long userID, Long activityRuleID) {
        var objItem = consumeUserActivityPeriodRepo.GetOneByLimitType(projectID, null, LimitNumTypeEnum.ACTIVITY_PERIOD.getCode(), userID, activityRuleID);
        if (objItem != null) {
            if (objItem.getUserAdditionalBonus().compareTo(new BigDecimal("0.00")) == -1) {
                return new BigDecimal("0.00");
            }
            return objItem.getUserAdditionalBonus();
        }
        return new BigDecimal("0.00");
    }

    /**
     * 消费活动规则-参与次数限制判断
     *
     * @param projectID
     * @param userID
     * @param activityRuleID
     * @param limiteType
     * @param tradeTime
     * @return
     */
    private long ConsumeUserActivityLimitCheck(long projectID, long userID, Long activityRuleID, Integer limiteType, LocalDateTime tradeTime) {
        if (limiteType == LimitNumTypeEnum.ACTIVITY_PERIOD.getCode()) {
            var objItem = consumeUserActivityPeriodRepo.GetOneByLimitType(projectID, null, LimitNumTypeEnum.ACTIVITY_PERIOD.getCode(), userID, activityRuleID);
            if (objItem != null) {
                return objItem.getStatCount();
            }
        } else if (limiteType == LimitNumTypeEnum.ACTIVITY_PERIOD_DAY.getCode()) {
            if (tradeTime != null) {
                var objItem = consumeUserActivityPeriodRepo.GetOneByLimitType(projectID, tradeTime.toLocalDate(), LimitNumTypeEnum.ACTIVITY_PERIOD_DAY.getCode(), userID, activityRuleID);
                if (objItem != null) {
                    return objItem.getStatCount();
                }
            }
        } else if (limiteType == LimitNumTypeEnum.ACTIVITY_PERIOD_MONTH.getCode()) {
            if (tradeTime != null) {
                LocalDate myDataMoth = LocalDate.parse(tradeTime.toLocalDate().format(dateOne));//   MessageFormatUtil.Format("{0}-{1}-01", tradeTime.getYear(), tradeTime.getMonthValue()));
                var objItem = consumeUserActivityPeriodRepo.GetOneByLimitType(projectID, myDataMoth, LimitNumTypeEnum.ACTIVITY_PERIOD_MONTH.getCode(), userID, activityRuleID);
                if (objItem != null) {
                    return objItem.getStatCount();
                }
            }
        } else if (limiteType == LimitNumTypeEnum.ACTIVITY_PERIOD_WEEK.getCode()) {
            if (tradeTime != null) {
                LocalDate myDataWeek = DayOfWeekBeginTimeEndTime(tradeTime.toLocalDate()).get(0);
                var objItem = consumeUserActivityPeriodRepo.GetOneByLimitType(projectID, myDataWeek, LimitNumTypeEnum.ACTIVITY_PERIOD_WEEK.getCode(), userID, activityRuleID);
                if (objItem != null) {
                    return objItem.getStatCount();
                }
            }
        }
        return 0;
    }
    //endregion

    //region isExternalSystem
    private boolean isExternalSystem(BonusActivityRule bonusActivityRule, Map<Integer, List<String>> dicExternalSystemType) {
        if (CollectionUtils.isEmpty(bonusActivityRule.getExternalSystemList())) {
            return true;
        }
        if (dicExternalSystemType != null) {
            boolean isBh = false;
            for (Map.Entry<Integer, List<String>> entry : dicExternalSystemType.entrySet())
            //for (var dic : dicExternalSystemType)
            {
                //System.out.println("Keys in Dictionary : " + k.nextElement());
                var list = bonusActivityRule.getExternalSystemList().stream().filter(t -> t.getExternalSystemType() == entry.getKey()).collect(Collectors.toList());
                if (!CollectionUtils.isEmpty(list)) {
                    for (var externalSystem : list) {
                        for (var strTag : entry.getValue()) {
                            if (!CollectionUtils.isEmpty(externalSystem.getExternalTag())) {
                                if (externalSystem.getExternalTag().contains(strTag)) {
                                    isBh = true;
                                    break;
                                }
                            }
                        }
                        if (isBh) {
                            break;
                        }
                    }
                    if (isBh) {
                        break;
                    }
                }
            }
            if (isBh) {
                return true;
            }

        }
        return false;
    }
    //endregion

    //region isMemberAttribute
    public boolean isMemberAttribute(BonusActivityRule bonusActivityRule, LocalDateTime tradeTime, UserInfo userinfo) {
        if (bonusActivityRule.getIsBirthday().equals(0) && bonusActivityRule.getIsFilialBirthday().equals(0))
            return true;

        if (userinfo == null) {
            return false;
        }
        if (userinfo.getBirthday() == null && userinfo.getChildBirthday1() == null && userinfo.getChildBirthday2() == null && userinfo.getChildBirthday3() == null) {
            return false;
        }
        //本人生日
        if (bonusActivityRule.getIsBirthday().equals(1)) {
            if (bonusActivityRule.getBirthdayType() != null) {
                if (userinfo.getBirthday() != null) {
                    if (isMemberAttributeLoad(bonusActivityRule.getBirthdayType(), userinfo.getBirthday(), tradeTime))
                        return true;
                }
            }
        }
        //子女生日
        if (bonusActivityRule.getIsFilialBirthday().equals(1)) {
            if (bonusActivityRule.getFilialBirthdayType() != null) {
                if (userinfo.getChildBirthday1() != null) {
                    if (isMemberAttributeLoad(bonusActivityRule.getFilialBirthdayType(), userinfo.getChildBirthday1(), tradeTime))
                        return true;
                }
                if (userinfo.getChildBirthday2() != null) {
                    if (isMemberAttributeLoad(bonusActivityRule.getFilialBirthdayType(), userinfo.getChildBirthday2(), tradeTime))
                        return true;
                }
                if (userinfo.getChildBirthday3() != null) {
                    if (isMemberAttributeLoad(bonusActivityRule.getFilialBirthdayType(), userinfo.getChildBirthday3(), tradeTime))
                        return true;
                }
            }
        }


        return false;
    }
    //endregion

    //region isMemberAttributeLoad
    private boolean isMemberAttributeLoad(Integer birthdayType, LocalDate birthday, LocalDateTime tradeTime) {
        //生日当天
        if (birthdayType.equals(BirthDayTypeEnum.BirthDayIntraday.getCode())) {
            if (birthday.getMonthValue() == tradeTime.getMonthValue() && birthday.getDayOfMonth() == tradeTime.getDayOfMonth()) {
                return true;
            }
        }
        //生日当月
        else if (birthdayType.equals(BirthDayTypeEnum.BirthDayTheMonth.getCode())) {
            if (birthday.getMonthValue() == tradeTime.getMonthValue()) {
                return true;
            }
        }
        //生日当周
        else if (birthdayType.equals(BirthDayTypeEnum.BirthDayTheWeek.getCode())) {
            LocalDate myBirthday = birthday;
            try {
//                myBirthday = LocalDate.parse(MessageFormatUtil.Format("{0}-{1}-{2}", tradeTime.getYear(), birthday.getMonthValue(), birthday.getDayOfMonth()), date);// Convert.ToDateTime($"{tradetime.Year}-{birthday.Month}-{birthday.Day}");
                myBirthday = LocalDate.of(tradeTime.getYear(), birthday.getMonthValue(), birthday.getDayOfMonth());

            } catch (Exception e) {
//                myBirthday = LocalDate.parse(MessageFormatUtil.Format("{0}-{1}-{2}", tradeTime.getYear(), birthday.getMonthValue(), birthday.getDayOfMonth() - 1), date);//  Convert.ToDateTime($"{tradetime.Year}-{birthday.Month}-{birthday.Day - 1}");
                myBirthday = LocalDate.of(tradeTime.getYear(), birthday.getMonthValue(), birthday.getDayOfMonth() - 1);//  Convert.ToDateTime($"{tradetime.Year}-{birthday.Month}-{birthday.Day - 1}");
            }

            //var birthdayDayOfWeekInt = (int)birthday.DayOfWeek;

            var listTime = DayOfWeekBeginTimeEndTime(myBirthday);
            LocalDateTime beginTimeBirthday = LocalDateTime.parse(listTime.get(0).format(fmt), fmt1);
            LocalDateTime endTimeBirthday = LocalDateTime.parse(listTime.get(1).format(fmt), fmt1);
            if ((beginTimeBirthday.equals(tradeTime) || beginTimeBirthday.isBefore(tradeTime)) && (tradeTime.isBefore(endTimeBirthday))) {
                return true;
            }
        }

        return false;
    }
    //endregion

    //region DayOfWeekBeginTimeEndTime
    private List<LocalDate> DayOfWeekBeginTimeEndTime(LocalDate birthday) {
        List<LocalDate> list = new ArrayList<>();
        LocalDate begTime = birthday;
        LocalDate endTime = birthday;
        var myDayOfWeek = birthday.getDayOfWeek();
        if (myDayOfWeek == DayOfWeek.SUNDAY) {
            begTime = birthday.plusDays(-6);
            endTime = birthday.plusDays(1);
        } else if (myDayOfWeek == DayOfWeek.SATURDAY) {
            begTime = birthday.plusDays(-5);
            endTime = birthday.plusDays(2);
        } else if (myDayOfWeek == DayOfWeek.FRIDAY) {
            begTime = birthday.plusDays(-4);
            endTime = birthday.plusDays(3);
        } else if (myDayOfWeek == DayOfWeek.THURSDAY) {
            begTime = birthday.plusDays(-3);
            endTime = birthday.plusDays(4);
        } else if (myDayOfWeek == DayOfWeek.WEDNESDAY) {
            begTime = birthday.plusDays(-2);
            endTime = birthday.plusDays(5);
        } else if (myDayOfWeek == DayOfWeek.TUESDAY) {
            begTime = birthday.plusDays(-1);
            endTime = birthday.plusDays(6);
        } else if (myDayOfWeek == DayOfWeek.MONDAY) {
            begTime = birthday;
            endTime = birthday.plusDays(7);
        }

        list.add(begTime);
        list.add(endTime);
        return list;
    }
    //endregion

    //region isBonusActivityJoinTime
    public boolean isBonusActivityJoinTime(BonusActivityRule bonusActivityRule, LocalDateTime tradeTime) {
        BonusActivityJoinTimeEnum type = BonusActivityJoinTimeEnum.getEnum(bonusActivityRule.getJoinTimeType().intValue());
        switch (type) {
            case ALL:
                return true;
            case WEEKLY: {
                int dayOfWeekInt = tradeTime.getDayOfWeek().getValue();
                if (!CollectionUtils.isEmpty(bonusActivityRule.getJoinTimeDetail()) && bonusActivityRule.getJoinTimeDetail().contains(dayOfWeekInt)) {
                    return true;
                }
                break;
            }
            case THE_MONTH: {
                int dayInt = tradeTime.getDayOfMonth();
                if (!CollectionUtils.isEmpty(bonusActivityRule.getJoinTimeDetail()) && bonusActivityRule.getJoinTimeDetail().contains(dayInt)) {
                    return true;
                }

                break;

            }
            default:
                return false;
        }
        return false;
    }
    //endregion

    //region 消费积分值

    /**
     * 消费积分值
     *
     * @param projectID
     * @param shopID
     * @param total
     * @param userID
     * @param tradeTime
     * @param bonusPoolID
     * @return
     */
    public BonusRuleSelectedEntity getRuleBonus(long groupID, long projectID, long memberPoolID, long shopID, BigDecimal total, long userID, LocalDateTime tradeTime, long bonusPoolID, Member mallCard) {
        BonusRuleSelectedEntity mBonusRuleSelected = new BonusRuleSelectedEntity();
        //按积分规则匹配规则，计算积分，匹配不到返回0
        //var mallCard = memberRepository.getNormalMember(groupID, memberPoolID, userID);
        if (mallCard == null)//找不到用户的会员卡
        {
            mBonusRuleSelected.setBonus(BigDecimal.ZERO);
            return mBonusRuleSelected;
        }

        var mBonusRuleList = bonusRuleRepository.GetListByEffectTime(projectID, tradeTime);
        var rulesShopList = mBonusRuleList.stream().filter(x -> x.getRuleLevel() == BonusRuleLevelEnum.SHOP.getCode()).collect(Collectors.toList());
        var rulesCommercialList = mBonusRuleList.stream().filter(x -> x.getRuleLevel() == BonusRuleLevelEnum.COMMERICIAL.getCode()).collect(Collectors.toList());
        var rulesMallList = mBonusRuleList.stream().filter(x -> x.getRuleLevel() == BonusRuleLevelEnum.MALL.getCode()).collect(Collectors.toList());

        if (rulesShopList.size() > 0)//商户层，优先
        {
            for (var item : rulesShopList) {
                var memberCardMBonusRule = item.getMccRuleList().stream().filter(t -> t.getMccId().equals(mallCard.getMemberCardConfigId())).findFirst().orElse(null);

                if (item.getShopList().contains(shopID) && memberCardMBonusRule != null) {

                    //计算公式
                    mBonusRuleSelected.setBonus(BounsCompute(total, item.getComputingMode(), item.getRuleItemList(), memberCardMBonusRule.getMultiple(), mBonusRuleSelected));
                    mBonusRuleSelected.setmBonusRuleID(item.getId());
                    mBonusRuleSelected.setRuleName(item.getRuleName());
                    mBonusRuleSelected.setComputingMode(item.getComputingMode());
                    return mBonusRuleSelected;
                } else {
                    continue;
                }
            }
        }
        if (rulesCommercialList.size() > 0)//业态层
        {
            var mall = projectRepository.selectById(projectID);
            if (mall == null) {
                mBonusRuleSelected.setBonus(BigDecimal.ZERO);
                return mBonusRuleSelected;
            }

            long commercialTypeID = 0;//业态ID
            var shop = shopRepository.getOne(projectID, shopID);
            if (shop == null) {
                mBonusRuleSelected.setBonus(BigDecimal.ZERO);
                return mBonusRuleSelected;
            }
            //shop 上的业态存储的业态表上的Code
            //积分规则上的业态存储的业态的主键，这里要做下关联查询
            var mallcate = categoryRepository.getOne(projectID, shop.getCommercialTypeId(), 1);
            if (mallcate != null) {
                commercialTypeID = mallcate.getId();

                Category subCategory = categoryRepository.getOne(projectID, shop.getSubCommercialTypeId(), 2);
                if (subCategory != null) {
                    Long subCategoryId = subCategory.getId();

                    for (var item : rulesCommercialList) {
                        var memberCardMBonusRule = item.getMccRuleList().stream().filter(t -> t.getMccId().equals(mallCard.getMemberCardConfigId())).findFirst().orElse(null);
                        long finalCommercialTypeID = commercialTypeID;
                        if (memberCardMBonusRule != null &&
                                (item.getCategoryList().contains(commercialTypeID)
                                        || subCategoryId > 0L && item.getCategoryDoubleList().stream()
                                        .anyMatch(t -> t.getCategoryId().equals(finalCommercialTypeID) &&
                                                (CollectionUtil.isEmpty(t.getSubCategoryId()) || t.getSubCategoryId().contains(subCategoryId))))
                        ) {
                            //计算公式
                            mBonusRuleSelected.setBonus(BounsCompute(total, item.getComputingMode(), item.getRuleItemList(), memberCardMBonusRule.getMultiple(), mBonusRuleSelected));
                            mBonusRuleSelected.setmBonusRuleID(item.getId());
                            mBonusRuleSelected.setRuleName(item.getRuleName());
                            mBonusRuleSelected.setComputingMode(item.getComputingMode());
                            return mBonusRuleSelected;
                        }
                    }
                }
            }
        }
        if (rulesMallList.size() > 0)//全局层
        {
            for (var item : rulesMallList) {
                var memberCardMBonusRule = item.getMccRuleList().stream().filter(t -> t.getMccId().equals(mallCard.getMemberCardConfigId())).findFirst().orElse(null);
                if (memberCardMBonusRule != null) {
                    //计算公式

                    mBonusRuleSelected.setBonus(BounsCompute(total, item.getComputingMode(), item.getRuleItemList(), memberCardMBonusRule.getMultiple(), mBonusRuleSelected));
                    mBonusRuleSelected.setmBonusRuleID(item.getId());
                    mBonusRuleSelected.setRuleName(item.getRuleName());
                    mBonusRuleSelected.setComputingMode(item.getComputingMode());
                    return mBonusRuleSelected;
                } else {
                    continue;
                }
            }
        } else {
            mBonusRuleSelected.setBonus(BigDecimal.ZERO);
            return mBonusRuleSelected;
        }
        mBonusRuleSelected.setBonus(BigDecimal.ZERO);
        return mBonusRuleSelected;
    }
    //endregion

    private void bindBonusActivityRuleInfo(List<BonusActivityRuleInfo> newRuleInfos, BigDecimal myBonus, BigDecimal updatedBonus) {
        newRuleInfos = newRuleInfos.stream().sorted(Comparator.comparing(BonusActivityRuleInfo::getBonusClearTime)).collect(Collectors.toList());
        BigDecimal noBonus = myBonus.subtract(updatedBonus);

        for (BonusActivityRuleInfo newRuleInfo : newRuleInfos) {
            // 大于
            if (noBonus.compareTo(newRuleInfo.getBonus()) == 1) {
                noBonus = noBonus.subtract(newRuleInfo.getBonus());
                newRuleInfo.setBonus(BigDecimal.ZERO);
                newRuleInfo.setAdditionalBonus(BigDecimal.ZERO);
            } else {
                newRuleInfo.setBonus(newRuleInfo.getBonus().subtract(noBonus));
                BigDecimal myAdditionalBonus = newRuleInfo.getBonus().subtract(newRuleInfo.getBasicsBonus()); //(decimal)selected2.Bonus - (decimal)selected2.BasicsBonus;
                //myAdditionalBonus>0
                if (myAdditionalBonus.compareTo(new BigDecimal("0.00")) == 1) {
                    //查看扣减了多少
                    BigDecimal myKj = newRuleInfo.getAdditionalBonus().subtract(myAdditionalBonus); //((decimal)selected2.AdditionalBonus) - myAdditionalBonus;
                    newRuleInfo.setAdditionalBonus(myAdditionalBonus);
                } else {
                    BigDecimal myKj = (newRuleInfo.getBonus().add(noBonus)).subtract(newRuleInfo.getBonus());
                    newRuleInfo.setAdditionalBonus(BigDecimal.ZERO);
                }
                break;
            }
        }
        //newRuleInfos = newRuleInfos.stream().filter(f -> f.getBonus().compareTo(BigDecimal.ZERO) == 1).collect(Collectors.toList());
    }

    //region BounsCompute
    private BigDecimal BounsCompute(BigDecimal total, Integer computingMode, List<RuleItem> ruleItemList, BigDecimal multiple, BonusRuleSelectedEntity mBonusRuleSelected) {
        BonusComputingModelEnum bonusComputingModelEnum = BonusComputingModelEnum.getEnum(computingMode);
        for (var item : ruleItemList) {
            if (item.getBeginTotalAmount() != null && item.getEndTotalAmount() != null && total.compareTo(item.getBeginTotalAmount()) > -1 && total.compareTo(item.getEndTotalAmount()) < 1) {
                //BigDecimal temp = (item.getBonus().divide(item.getUnit(), 2, BigDecimal.ROUND_HALF_UP)).multiply(total).multiply(multiple);

                BigDecimal temp = item.getBonus().multiply(total).multiply(multiple).divide(item.getUnit(), 2, RoundingMode.HALF_UP);

                mBonusRuleSelected.setUnit(item.getUnit());
                mBonusRuleSelected.setMultiple(multiple);
                mBonusRuleSelected.setUnitBouns(item.getBonus());
                //decimal temp = Convert.ToDecimal(total) / Convert.ToDecimal(item.Unit);
                BigDecimal result = BigDecimal.ZERO;
                result = getBigDecimal(bonusComputingModelEnum, temp);

                //result = result * Convert.ToDecimal(item.Bonus);
                return result;
            } else
                continue;
        }
        return BigDecimal.ZERO;
    }

    private BigDecimal getBigDecimal(BonusComputingModelEnum bonusComputingModelEnum, BigDecimal temp) {
        BigDecimal result = BigDecimal.ZERO;
        switch (bonusComputingModelEnum) {
            case Rounding:
                result = temp.setScale(0, RoundingMode.HALF_UP);//Math.round(temp, 0, MidpointRounding.AwayFromZero);
                break;
            case CarryOn:
                result = temp.setScale(0, RoundingMode.UP);//Math.Floor(temp);

                break;
            case LostSmallNum:
                result = temp.setScale(0, RoundingMode.DOWN);// Math.Floor(temp);
                break;
            case KeepSmallNum:
                result = temp.setScale(3, RoundingMode.DOWN);// Math.Round(temp, 3, MidpointRounding.AwayFromZero);
                break;
            default:
                break;
        }
        return result;
    }
    //endregion


}
