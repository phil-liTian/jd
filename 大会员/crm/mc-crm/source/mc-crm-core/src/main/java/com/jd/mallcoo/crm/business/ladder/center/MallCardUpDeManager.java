package com.jd.mallcoo.crm.business.ladder.center;

//region 包引入

import cn.hutool.core.collection.CollUtil;
import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.crm.business.ladder.center.degrade.MallCardDeSuper;
import com.jd.mallcoo.crm.business.ladder.center.upgrade.MallCardUpSuper;
import com.jd.mallcoo.crm.client.vo.GetUpgradeRulesDTO;
import com.jd.mallcoo.crm.common.utils.tuple.TupleUtil;
import com.jd.mallcoo.crm.common.utils.tuple.center.FiveTuple;
import com.jd.mallcoo.crm.common.utils.tuple.center.TwoTuple;
import com.jd.mallcoo.crm.contract.response.dto.MallCardUpDeDTO;
import com.jd.mallcoo.crm.domain.*;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.message.model.UpgradePreRemindMsg;
import com.jd.mallcoo.crm.objmapping.GradeChangeRuleDeEntityMapping;
import com.jd.mallcoo.crm.objmapping.GradeConditionMapping;
import com.jd.mallcoo.crm.objmapping.MemberMapping;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.pojo.json.MallCardPreDeDetail;
import com.jd.mallcoo.crm.pojo.json.MallCardPreRelegation;
import com.jd.mallcoo.crm.pojo.json.MallCardUpRemindRuleSetting;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.crm.repository.dao.GradeChangeRuleMapper;
import com.jd.mallcoo.crm.repository.dao.MemberCardConfigMapper;
import com.jd.mallcoo.crm.repository.dao.MemberPoolConfigMapper;
import com.jd.mallcoo.crm.repository.dao.MemberPreUpdeLockMapper;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.math.BigInteger;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.temporal.ChronoUnit;
import java.util.*;
import java.util.stream.Collectors;
//endregion

@Service
public class MallCardUpDeManager {
    private Logger logger = LoggerFactory.getLogger(getClass());

    //region 仓储
    @Resource
    private MemberPreUpdeLockMapper memberPreUpdeLockMapper;
    @Resource
    private MemberCardConfigMapper memberCardConfigMapper;
    @Resource
    private MemberPoolConfigMapper memberPoolConfigMapper;
    @Resource
    private MemberRepository memberRepository;
    @Resource
    private GradeChangeRuleMapper gradeChangeRuleMapper;
    @Resource
    private MemberPoolConfigRepository memberPoolConfigRepository;
    @Resource
    private MemberCardConfigRepository memberCardConfigRepository;
    @Resource
    private MallCardUpSuper mallCardUpSuper;
    @Resource
    private MemberUpdeRemindSettingRepository memberUpdeRemindSettingRepository;
    @Resource
    private MessageKeeperContext messageKeeperContext;
    @Resource
    private GradeRecordRepository gradeRecordRepository;
    @Resource
    private ConsBonusHistoryRepository consBonusHistoryRepository;
    @Resource
    private BonusHistoryUserRepository bonusHistoryUserRepository;
    @Resource
    private MallCardDeSuper mallCardDeSuper;
    @Resource
    private MemberPreDeRepository memberPreDeRepository;
    @Resource
    private GradeChangeRuleRepository gradeChangeRuleRepository;
    @Resource
    private MemberPreDeTaskRepository memberPreDeTaskRepository;
    @Resource
    private MemberPreUpdeLockRepository memberPreUpdeLockRepository;
    @Resource
    private GradeConditionShopRepository gradeConditionShopRepository;
    @Resource
    private GradeWhiteListRepository gradeWhiteListRepository;
    @Resource
    private BusinessPoolRepository businessPoolRepository;

    //endregion

    //region 会员升级作业

    /**
     * 会员升级作业
     *
     * @param memberPoolId       会员池ID
     * @param mallId
     * @param mallName
     * @param userId
     * @param orderTime
     * @param calculateTime
     * @param cardTypeId
     * @param cardTitle
     * @param isRecalculate      是否重算升级
     * @param islast             是否是最后一笔消费
     * @param consumeCreateTime  消费记录创建时间
     * @param consumeBonusId     消费记录表ID
     * @param mallcard
     * @param isUpDeBackroll     是否降级重算
     * @param isExceedUpperLimit 是否超上限记录
     * @param bac                积分动作
     * @param gradeRecoreList    升降级记录
     * @return
     */
    public BizResult<MallCardUpDeDTO> mallCardUp(long memberPoolId, long mallId, String mallName,
                                                 long userId, LocalDateTime orderTime,
                                                 LocalDateTime calculateTime, Long cardTypeId, String cardTitle,
                                                 boolean isRecalculate, boolean islast, LocalDateTime consumeCreateTime,
                                                 Long consumeBonusId, MemberEntity mallcard, boolean isUpDeBackroll,
                                                 boolean isExceedUpperLimit, Integer bac, List<GradeRecord> gradeRecoreList,
                                                 long triggerMallID, long upgradeMemberCardId, String strRefId, int businessType, String businessName,
                                                 List<GradeChangeRuleUPEntity> gradeRuleUpList) {
        BizResult<MallCardUpDeDTO> res = new BizResult<MallCardUpDeDTO>(new MallCardUpDeDTO());
        MallCardUpDeDTO model = new MallCardUpDeDTO();

        //region 加载会员卡
        //加载会员卡
        Map<Long, Integer> memberCardConfigDegree = new LinkedHashMap<>();

        Map<Long, String> memberCardConfigDegree2 = new LinkedHashMap<>();
        if (CollectionUtils.isEmpty(memberCardConfigDegree)) {
            var list = memberCardConfigRepository.getMemberCardConfigList(memberPoolId);
            if (!CollectionUtils.isEmpty(list)) {
                memberCardConfigDegree = list.stream().collect(Collectors.toMap(p -> p.getId(), p -> p.getCardLevel(), (p1, p2) -> p1));
                memberCardConfigDegree2 = list.stream().collect(Collectors.toMap(p -> p.getId(), p -> p.getTitle(), (p1, p2) -> p1));
            }
        }
        //endregion

        //region 判断是否开启了升降级
        //判断是否开启了升降级
        var mallcardsetting = memberPoolConfigRepository.selectByMemberPoolId(memberPoolId);
        if (mallcardsetting == null || mallcardsetting.getBizStatus() != BizStatusEnum.NORMAL.getCode() || mallcardsetting.getIsAutoUpgrade() != 1) {
            res.bizCode = CodeEnum.Fail.getCode();
            res.msg = "没有开启会员卡自动升级";
            return res;
        }
        //endregion

        if (mallcard == null) {
            mallcard = memberRepository.getMemberEntityPoolIdAndUserIdNormal(memberPoolId, userId, 0);
        }
        if (mallcard != null) {
            if (cardTypeId != null) {
                mallcard.setMemberCardConfigId(cardTypeId);
                mallcard.setTitle(cardTitle);
            }
            Member finalMallcard = mallcard;

            //region 加载升级规则

            //读取升级规则
//            List<GradeChangeRuleEntity> gradechangerulelist = gradeChangeRuleMapper.selectByBusinessPoolId(memberPoolId);
//            gradechangerulelist = gradechangerulelist.stream().filter(f -> f.getGradeType() == GradeTypeEnum.UPGRADE.getCode() && (f.getCurrentMccId().equals(finalMallcard.getMemberCardConfigId()) || f.getCurrentMccId() == -1)).collect(Collectors.toList());
//
//            List<GradeChangeRuleUPEntity> sortList = new ArrayList<>();
            var sortList = gradeRuleUpList.stream().filter(f -> (f.getCurrentMccId().equals(finalMallcard.getMemberCardConfigId()) || f.getCurrentMccId() == -1)).collect(Collectors.toList());

            if (!CollectionUtils.isEmpty(sortList)) {
                for (var gr : sortList) {
                    int currentcardlevel = memberCardConfigDegree.getOrDefault(gr.getCurrentMccId(), 0);
                    int positioncardlevel = memberCardConfigDegree.getOrDefault(gr.getPositionMccId(), 0);
                    gr.setCurrentCardLevel(currentcardlevel);
                    gr.setPositionCardLevel(positioncardlevel);
                }
            }


            //region sortList(赋值)
//            if (!CollectionUtils.isEmpty(gradechangerulelist)) {
//                for (var gr : gradechangerulelist) {
//                    int currentcardlevel = memberCardConfigDegree.getOrDefault(gr.getCurrentMccId(), 0);
//                    int positioncardlevel = memberCardConfigDegree.getOrDefault(gr.getPositionMccId(), 0);
//                    if (!CollectionUtils.isEmpty(gr.getGradeConditions())) {
//
//                        if (gr.getConditionType() == 2 && gr.getGradeConditions().size() > 1) {
//                            List<GradeConditionUPEntity> gradeConditions = new ArrayList<>();
//                            GradeChangeRuleUPEntity sortItem = new GradeChangeRuleUPEntity();
//                            for (var gc : gr.getGradeConditions()) {
//                                List<GradeConditionShop> gradeConditionShops = gradeConditionShopRepository.GetGradeConditionShopList(gc.getId());
//                                sortItem.setRuleId(gr.getId());
//                                sortItem.setCurrentMccId(gr.getCurrentMccId());
//                                sortItem.setPositionMccId(gr.getPositionMccId());
//                                sortItem.setCurrentCardLevel(currentcardlevel);
//                                sortItem.setPositionCardLevel(positioncardlevel);
//                                //sortItem.setGradeConditions(gc);
//                                List<Long> shopIds = new ArrayList<>();
//                                if (!CollectionUtils.isEmpty(gradeConditionShops)) {
//                                    shopIds = gradeConditionShops.stream().map(m -> m.getShopId()).distinct().collect(Collectors.toList());
//                                }
//                                var myGc = GradeConditionMapping.INSTANCE.toGradeConditionUPEntity(gc);
//                                myGc.setShopIds(shopIds);
//                                gradeConditions.add(myGc);
//                            }
//                            sortItem.setGradeConditions(gradeConditions);
//                            sortList.add(sortItem);
//                        } else {
//                            for (var gc : gr.getGradeConditions()) {
//                                List<GradeConditionUPEntity> gradeConditions = new ArrayList<>();
//                                GradeChangeRuleUPEntity sortItem = new GradeChangeRuleUPEntity();
//                                List<GradeConditionShop> gradeConditionShops = gradeConditionShopRepository.GetGradeConditionShopList(gc.getId());
//                                sortItem.setRuleId(gr.getId());
//                                sortItem.setCurrentMccId(gr.getCurrentMccId());
//                                sortItem.setPositionMccId(gr.getPositionMccId());
//                                sortItem.setCurrentCardLevel(currentcardlevel);
//                                sortItem.setPositionCardLevel(positioncardlevel);
//                                //sortItem.setGradeConditions(gc);
//                                List<Long> shopIds = new ArrayList<>();
//                                if (!CollectionUtils.isEmpty(gradeConditionShops)) {
//                                    shopIds = gradeConditionShops.stream().map(m -> m.getShopId()).distinct().collect(Collectors.toList());
//                                }
//                                var myGc = GradeConditionMapping.INSTANCE.toGradeConditionUPEntity(gc);
//                                myGc.setShopIds(shopIds);
//                                gradeConditions.add(myGc);
//                                sortItem.setGradeConditions(gradeConditions);
//                                sortList.add(sortItem);
//                            }
//                        }
//
//
//                    }
//                }
//            }
            //endregion

            //优先计算目标等级高的规则
            sortList = sortList.stream().sorted(Comparator.comparing(GradeChangeRuleUPEntity::getPositionCardLevel).reversed()).collect(Collectors.toList());

            List<GradeChangeRuleUPEntity> sortListRun = new ArrayList<>();
            //region 加载会员匹配的升级规则
            for (var s : sortList) {
                if (!memberCardConfigDegree.containsKey(mallcard.getMemberCardConfigId())) {
                    continue;
                }
                if (memberCardConfigDegree.getOrDefault(mallcard.getMemberCardConfigId(), 0) >= s.getPositionCardLevel()) {
                    continue;
                }


                sortListRun.add(s);
            }
            //endregion

            //endregion

            //region 判断升级规则
            if (CollectionUtils.isEmpty(sortListRun)) {
                if (!isRecalculate) {
                    MallCardUpDeDTO upgradeRulesChange = getUpgradeRulesChange(mallName, calculateTime, mallcard, triggerMallID, null, isRecalculate, strRefId, businessType, businessName);
                    if (upgradeRulesChange == null) {
                        res.bizCode = CodeEnum.Fail.getCode();
                        res.msg = "没有匹配当前用户等级的会员升降级规则";
                        return res;
                    } else {
                        res.setData(upgradeRulesChange);
                        res.msg = "没有匹配当前用户等级的会员升降级规则，匹配到定制升级规则";
                        return res;
                    }
                } else {
                    res.bizCode = CodeEnum.Fail.getCode();
                    res.msg = "没有匹配当前用户等级的会员升降级规则";
                    return res;
                }
            }
            //endregion

            var index = 1;
            //是否最后一条升降级规则
            var islastRule = false;
            List<UpgradePreRemindMsg> upPreRemindMsgList = new ArrayList<>();
            for (var s : sortListRun) {
                if (index == sortListRun.size()) {
                    islastRule = true;
                }

                //调用升级方法
                // mallCardUpByBonus
                model = mallCardUpSuper.mallCardUpByBonus(memberPoolId, mallId, mallName, userId, s.getCurrentMccId(), s.getPositionMccId(), s.getRuleId(),
//                        UpGradeTimeConditionEnum.getEnum(s.getGradeConditions().getUpgradeTimeCondition()),
//                        GradeYearConditionEnum.getEnum(s.getGradeConditions().getGradetimeYearCondition()),
//                        UpGradeConditionEnum.getEnum(s.getGradeConditions().getUpgradeCondition()),
//                        s.getGradeConditions().getConditionValue(),
                        s.getGradeConditions(),
                        true, mallcard, orderTime, calculateTime, isRecalculate, islast, islastRule, consumeCreateTime,
                        consumeBonusId, gradeRecoreList, triggerMallID, upgradeMemberCardId, strRefId, businessType, businessName
                        //, s.getShopIds()
                );
                //发生升级操作&&属于退货退积分重算&&不是最后一次消费
                if (model.isUp() && isRecalculate == true && islast == false) {
                    break;
                }

                if (model.isUp() && isRecalculate == true && islast == true && model.getCardTypeBefore().equals(model.getCardTypeAfter())) {
                    break;
                }

                if (model.isUp()) {
                    break;
                }

                //region 添加预升级提醒判断

                ConsBonusHistory consBonusHistory2 = null;
                if (StringUtils.isNotBlank(strRefId) && bac == BonusActionEnum.COST.getCode()) {
                    consBonusHistory2 = consBonusHistoryRepository.getByProjectIdUserIdTradeId(mallId, userId, strRefId);
                }


                //添加预升级提醒判断----model.getTotalNumber().compareTo(BigDecimal.valueOf(0))==1 意思是 model.getTotalNumber()>0
                //if (!model.isUp() && bac != null && !isRecalculate && !isUpDeBackroll && model.getTotalNumber().compareTo(BigDecimal.valueOf(0)) == 1 && !isExceedUpperLimit) {
                if (!model.isUp() && bac != null && !isRecalculate && !isUpDeBackroll && !isExceedUpperLimit) {
                    MemberUpdeRemindSetting mallCardUpDeRemindSetting = memberUpdeRemindSettingRepository.getMemberUpdeRemindSetting(memberPoolId);
                    if (mallCardUpDeRemindSetting != null && mallCardUpDeRemindSetting.getUpRemindSwitch() == 1) {
                        List<MallCardUpRemindRuleSetting> mallCardUpRemindRuleSettingList = mallCardUpDeRemindSetting.getUpRemindRuleList();
                        List<Boolean> isHitMeassageList = new ArrayList<>();

                        if (!CollectionUtils.isEmpty(mallCardUpRemindRuleSettingList)) {
                            if (s.getGradeConditions().size() > 1) {
                                StringBuffer sbCurvalueDesc = new StringBuffer();
                                StringBuffer sbUpRemark = new StringBuffer();
                                UpgradePreRemindMsg addMqMallCardUpPreRemind = null;
                                for (var gc : s.getGradeConditions()) {
                                    MallCardUpRemindRuleSetting mymallCardUpDeRemindSettingUp = mallCardUpRemindRuleSettingList.stream().filter(f -> f.getRuleId() == s.getRuleId() && f.getPreRemindValue() != null && f.getConditionValue().compareTo(gc.getConditionValue()) == 0 && f.getGradeTimeYearCondition() == gc.getGradetimeYearCondition() && f.getUpGradeCondition() == gc.getUpgradeCondition() && f.getUpGradeTimeCondition() == gc.getUpgradeTimeCondition()).findFirst().orElse(null);
                                    if (mymallCardUpDeRemindSettingUp != null) {
                                        boolean isRemind = true;
                                        if (mymallCardUpDeRemindSettingUp.getUpGradeCondition() == UpGradeConditionEnum.MONEYGREATER.getCode() || mymallCardUpDeRemindSettingUp.getUpGradeCondition() == UpGradeConditionEnum.CONSUMEBONUSGREATER.getCode()) {
                                            if (bac != BonusActionEnum.COST.getCode()) {
                                                isRemind = false;
                                            }
                                        }
                                        if (isRemind && gc.getMemberTotalValue().compareTo(mymallCardUpDeRemindSettingUp.getPreRemindValue()) > -1) {


                                            boolean isHitMeassage = false;

                                            //region 判断当前消费是否发送消息提醒
                                            if (consBonusHistory2 != null) {
                                                if (!CollectionUtils.isEmpty(gc.getProjectIds()) || !CollectionUtils.isEmpty(gc.getShopIds())) {
                                                    if (!CollectionUtils.isEmpty(gc.getProjectIds())) {
                                                        if (gc.getProjectIds().contains(consBonusHistory2.getProjectId())) {
                                                            isHitMeassage = true;
                                                        }
                                                    }
                                                    if (!CollectionUtils.isEmpty(gc.getShopIds())) {
                                                        if (gc.getShopIds().contains(consBonusHistory2.getShopId())) {
                                                            isHitMeassage = true;
                                                        }
                                                    }
                                                } else {
                                                    isHitMeassage = true;
                                                }
                                                if (!CollectionUtils.isEmpty(gc.getNotProjectIds())) {
                                                    if (gc.getNotProjectIds().contains(consBonusHistory2.getProjectId())) {
                                                        isHitMeassage = false;
                                                    }
                                                }

                                                if (!CollectionUtils.isEmpty(gc.getNotShopIds())) {
                                                    if (gc.getNotShopIds().contains(consBonusHistory2.getShopId())) {
                                                        isHitMeassage = false;
                                                    }
                                                }
                                            } else {
                                                isHitMeassage = true;
                                            }
                                            //endregion

                                            isHitMeassageList.add(isHitMeassage);

                                            String myCurvalueDesc = getCurvalueDesc(gc, gc.getMemberTotalValue());
                                            if (sbCurvalueDesc.toString().isEmpty()) {
                                                sbCurvalueDesc.append(myCurvalueDesc);
                                            } else {
                                                sbCurvalueDesc.append("、" + myCurvalueDesc);
                                            }

                                            //region addMQMallCardUpPreRemind 赋值
                                            addMqMallCardUpPreRemind = new UpgradePreRemindMsg();
                                            addMqMallCardUpPreRemind.setMobile(mallcard.getMobile());
                                            //addMqMallCardUpPreRemind.setMallCardNo(mallcard.getCardNo());
                                            //addMqMallCardUpPreRemind.setMemberPoolId(mallcard.getMemberPoolId());
                                            addMqMallCardUpPreRemind.setUserId(mallcard.getUserId());
                                            addMqMallCardUpPreRemind.setGroupId(mallcard.getGroupId());
                                            addMqMallCardUpPreRemind.setProjectId(mallcard.getProjectId());
                                            addMqMallCardUpPreRemind.setSendTime(null);
                                            //addMqMallCardUpPreRemind.setConditionValue(String.valueOf(s.getGradeConditions().getConditionValue()));
                                            addMqMallCardUpPreRemind.setConditionValue(String.valueOf(gc.getConditionValue()));
                                            //addMqMallCardUpPreRemind.setCurrentValue(String.valueOf(model.getTotalNumber()));
                                            addMqMallCardUpPreRemind.setCurrentValue(String.valueOf(gc.getMemberTotalValue()));
                                            addMqMallCardUpPreRemind.setTargetCardTitle(memberCardConfigDegree2.getOrDefault(s.getPositionMccId(), "不限"));
                                            addMqMallCardUpPreRemind.setCurrentCardTitle(memberCardConfigDegree2.getOrDefault(mallcard.getMemberCardConfigId(), "不限"));
                                            addMqMallCardUpPreRemind.setCurvalueDesc("");
                                            //addMqMallCardUpPreRemind.setRemark(model.getDesc());
                                            addMqMallCardUpPreRemind.setRemark(gc.getUpRemark());
                                            //endregion
                                        }
                                    }

                                    String myUpRemark = getUpRemark(gc);
                                    if (sbUpRemark.toString().isEmpty()) {
                                        sbUpRemark.append(myUpRemark);
                                    } else {
                                        sbUpRemark.append("、且" + myUpRemark);
                                    }
                                }
                                if (addMqMallCardUpPreRemind != null) {
                                    if (isHitMeassageList.contains(true)) {
                                        addMqMallCardUpPreRemind.setRemark(sbUpRemark.toString() + "可升级为" + addMqMallCardUpPreRemind.getTargetCardTitle());
                                        addMqMallCardUpPreRemind.setCurvalueDesc(sbCurvalueDesc.toString());
                                        upPreRemindMsgList.add(addMqMallCardUpPreRemind);
                                    }
                                }
                            } else {
                                for (var gc : s.getGradeConditions()) {
                                    //MallCardUpRemindRuleSetting mymallCardUpDeRemindSettingUp = mallCardUpRemindRuleSettingList.stream().filter(f -> f.getRuleId() == s.getRuleId() && f.getPreRemindValue() != null && f.getConditionValue().compareTo(s.getGradeConditions().getConditionValue()) == 0 && f.getGradeTimeYearCondition() == s.getGradeConditions().getGradetimeYearCondition() && f.getUpGradeCondition() == s.getGradeConditions().getUpgradeCondition() && f.getUpGradeTimeCondition() == s.getGradeConditions().getUpgradeTimeCondition()).findFirst().orElse(null);
                                    MallCardUpRemindRuleSetting mymallCardUpDeRemindSettingUp = mallCardUpRemindRuleSettingList.stream().filter(f -> f.getRuleId() == s.getRuleId() && f.getPreRemindValue() != null && f.getConditionValue().compareTo(gc.getConditionValue()) == 0 && f.getGradeTimeYearCondition() == gc.getGradetimeYearCondition() && f.getUpGradeCondition() == gc.getUpgradeCondition() && f.getUpGradeTimeCondition() == gc.getUpgradeTimeCondition()).findFirst().orElse(null);
                                    if (mymallCardUpDeRemindSettingUp != null) {
                                        boolean isRemind = true;
                                        if (mymallCardUpDeRemindSettingUp.getUpGradeCondition() == UpGradeConditionEnum.MONEYGREATER.getCode() || mymallCardUpDeRemindSettingUp.getUpGradeCondition() == UpGradeConditionEnum.CONSUMEBONUSGREATER.getCode()) {
                                            if (bac != BonusActionEnum.COST.getCode()) {
                                                isRemind = false;
                                            }
                                        }
                                        //if (isRemind && model.getTotalNumber().compareTo(mymallCardUpDeRemindSettingUp.getPreRemindValue()) > -1) {
                                        if (isRemind && gc.getMemberTotalValue().compareTo(mymallCardUpDeRemindSettingUp.getPreRemindValue()) > -1) {
                                            boolean isHitMeassage = false;

                                            //region 判断当前消费是否发送消息提醒
                                            if (consBonusHistory2 != null) {
                                                if (!CollectionUtils.isEmpty(gc.getProjectIds()) || !CollectionUtils.isEmpty(gc.getShopIds())) {
                                                    if (!CollectionUtils.isEmpty(gc.getProjectIds())) {
                                                        if (gc.getProjectIds().contains(consBonusHistory2.getProjectId())) {
                                                            isHitMeassage = true;
                                                        }
                                                    }
                                                    if (!CollectionUtils.isEmpty(gc.getShopIds())) {
                                                        if (gc.getShopIds().contains(consBonusHistory2.getShopId())) {
                                                            isHitMeassage = true;
                                                        }
                                                    }
                                                } else {
                                                    isHitMeassage = true;
                                                }
                                                if (!CollectionUtils.isEmpty(gc.getNotProjectIds())) {
                                                    if (gc.getNotProjectIds().contains(consBonusHistory2.getProjectId())) {
                                                        isHitMeassage = false;
                                                    }
                                                }

                                                if (!CollectionUtils.isEmpty(gc.getNotShopIds())) {
                                                    if (gc.getNotShopIds().contains(consBonusHistory2.getShopId())) {
                                                        isHitMeassage = false;
                                                    }
                                                }
                                            } else {
                                                isHitMeassage = true;
                                            }
                                            //endregion

                                            if (isHitMeassage) {
                                                //region addMQMallCardUpPreRemind 赋值
                                                UpgradePreRemindMsg addMqMallCardUpPreRemind = new UpgradePreRemindMsg();
                                                addMqMallCardUpPreRemind.setMobile(mallcard.getMobile());
                                                //addMqMallCardUpPreRemind.setMallCardNo(mallcard.getCardNo());
                                                //addMqMallCardUpPreRemind.setMemberPoolId(mallcard.getMemberPoolId());
                                                addMqMallCardUpPreRemind.setUserId(mallcard.getUserId());
                                                addMqMallCardUpPreRemind.setGroupId(mallcard.getGroupId());
                                                addMqMallCardUpPreRemind.setProjectId(mallcard.getProjectId());
                                                addMqMallCardUpPreRemind.setSendTime(null);
                                                //addMqMallCardUpPreRemind.setConditionValue(String.valueOf(s.getGradeConditions().getConditionValue()));
                                                addMqMallCardUpPreRemind.setConditionValue(String.valueOf(gc.getConditionValue()));
                                                //addMqMallCardUpPreRemind.setCurrentValue(String.valueOf(model.getTotalNumber()));
                                                addMqMallCardUpPreRemind.setCurrentValue(String.valueOf(gc.getMemberTotalValue()));
                                                addMqMallCardUpPreRemind.setTargetCardTitle(memberCardConfigDegree2.getOrDefault(s.getPositionMccId(), "不限"));
                                                addMqMallCardUpPreRemind.setCurrentCardTitle(memberCardConfigDegree2.getOrDefault(mallcard.getMemberCardConfigId(), "不限"));
                                                //addMqMallCardUpPreRemind.setRemark(model.getDesc());
                                                //addMqMallCardUpPreRemind.setRemark(gc.getUpRemark());
                                                //endregion

                                                String myCurvalueDesc = getCurvalueDesc(gc, gc.getMemberTotalValue());
                                                //String myUpRemark = getUpRemark(gc, gc.getMemberTotalValue());
                                                addMqMallCardUpPreRemind.setRemark(gc.getUpRemark() + "可升级为" + addMqMallCardUpPreRemind.getTargetCardTitle());

                                                addMqMallCardUpPreRemind.setCurvalueDesc(myCurvalueDesc);
                                                upPreRemindMsgList.add(addMqMallCardUpPreRemind);

                                            }

                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                //endregion

                index++;
            }

            if (!model.isUp()) {
                getUpgradeRulesChange(mallName, calculateTime, mallcard, triggerMallID, model, isRecalculate, strRefId, businessType, businessName);
            }

            //region 添加预升级提醒
            if (!model.isUp() && upPreRemindMsgList.size() > 0) {
                logger.info("memberUpJob fired 5.0.14");
                UpgradePreRemindMsg msg = CollUtil.getLast(upPreRemindMsgList);
                messageKeeperContext.getKeeper(MessageTypeEnum.MEMBER_UPGRADE_REMIND_BIZ_MSG)
                        .save(msg);

                //region 注释
                //Long conditionValue = upRemindRequestObj.getConditionValue().longValue();
                //Long currentValue = upRemindRequestObj.getCurrentValue().longValue();
                ////region mallCardUpPreRemindRequest赋值
                //MallCardUpPreRemindRequest mallCardUpPreRemindRequest = new MallCardUpPreRemindRequest();
                //mallCardUpPreRemindRequest.mobile = upRemindRequestObj.getMobile();
                //mallCardUpPreRemindRequest.conditionValue = conditionValue.toString();
                //mallCardUpPreRemindRequest.currentValue = currentValue.toString();
                //mallCardUpPreRemindRequest.mallCardNo = upRemindRequestObj.getMallCardNo();
                //mallCardUpPreRemindRequest.targetGrade = UrlUtil.urlEncode(upRemindRequestObj.getTargetGrade());
                //mallCardUpPreRemindRequest.desc = UrlUtil.urlEncode(upRemindRequestObj.getDesc());
                //mallCardUpPreRemindRequest.sendTime = null;
                //mallCardUpPreRemindRequest.currentGrade = UrlUtil.urlEncode(upRemindRequestObj.getCurrentGrade());
                ////endregion

                //apiInvokeTaskBiz.insertTask(mallcard.getGroupId(), mallcard.getProjectId(), MessageTypeEnum.MEMBER_UPGRADE_REMIND_BIZ_MSG, mallCardUpPreRemindRequest);
                //endregion
            }
            //endregion
        }
        res.setData(model);
        return res;
    }

    //region getCurvalueDesc
    private String getCurvalueDesc(GradeConditionUPEntity gradeConditionUPEntity, BigDecimal myConditionValue) {
        UpGradeTimeConditionEnum upGradeTimeCondition = UpGradeTimeConditionEnum.getEnum(gradeConditionUPEntity.getUpgradeTimeCondition());
        GradeYearConditionEnum gradeYearCondition = GradeYearConditionEnum.getEnum(gradeConditionUPEntity.getGradetimeYearCondition());
        UpGradeConditionEnum upGradeCondition = UpGradeConditionEnum.getEnum(gradeConditionUPEntity.getUpgradeCondition());
        StringBuffer remark = new StringBuffer();
        //region 时间判断
        switch (upGradeTimeCondition) {
            case ALLTIME: {
                remark.append("无时间条件范围");
                break;
            }
            case CURRENTDAY: {
                remark.append("当天");
                break;
            }
            case CURRENTMONTH: {
                remark.append("当月");
                break;
            }
            case CURRENTTOTALYEAR: {
                remark.append("变为当前等级之日起");
                remark.append(gradeYearCondition.getDesc() + "内");
                break;
            }
            case FISCALYEAR: {
                remark.append("本财年");
                break;
            }
            case FORTHREEMONTH: {
                remark.append("连续三个月");
                break;
            }
            case RECENTLYONENINETYDAYS: {
                remark.append("最近90天");
                break;
            }
            case RECENTLYONE180DAYS: {
                remark.append("最近180天");
                break;
            }
            case RECENTLYONETHIRTYDAYS: {
                remark.append("最近30天");
                break;
            }
            case RECENTLYONEYEAR: {
                remark.append("最近一年");
                break;
            }
            case TOTALYEAR: {
                remark.append("办卡之日起");
                remark.append(gradeYearCondition.getDesc() + "内");
                break;
            }
            default:
                break;
        }
        //endregion

        BigDecimal bonusTotal = new BigDecimal("0");

        if (upGradeCondition == UpGradeConditionEnum.BONUSGREATER) {
            //region 获得积分值大于等于
            remark.append("已获得" + myConditionValue + "积分");
            //endregion
        } else if (upGradeCondition == UpGradeConditionEnum.CONSUMEBONUSGREATER) {
            //region 消费积分大于等于
            remark.append("已获得" + myConditionValue + "消费积分");
            //endregion
        } else if (upGradeCondition == UpGradeConditionEnum.MONEYGREATER) {
            //region 消费金额大于等于
            remark.append("已消费" + myConditionValue + "元");

            //endregion
        }
        return remark.toString();
    }
    //endregion

    private String getUpRemark(GradeConditionUPEntity gradeConditionUPEntity) {
        UpGradeTimeConditionEnum upGradeTimeCondition = UpGradeTimeConditionEnum.getEnum(gradeConditionUPEntity.getUpgradeTimeCondition());
        GradeYearConditionEnum gradeYearCondition = GradeYearConditionEnum.getEnum(gradeConditionUPEntity.getGradetimeYearCondition());
        UpGradeConditionEnum upGradeCondition = UpGradeConditionEnum.getEnum(gradeConditionUPEntity.getUpgradeCondition());
        BigDecimal conditionValue = gradeConditionUPEntity.getConditionValue();
        StringBuffer remark = new StringBuffer();
        //region 时间判断
        switch (upGradeTimeCondition) {
            case ALLTIME: {
                remark.append("无时间条件范围");
                break;
            }
            case CURRENTDAY: {
                remark.append("当天");
                break;
            }
            case CURRENTMONTH: {
                remark.append("当月");
                break;
            }
            case CURRENTTOTALYEAR: {
                remark.append("变为当前等级之日起");
                remark.append(gradeYearCondition.getDesc() + "内");
                break;
            }
            case FISCALYEAR: {
                remark.append("本财年");
                break;
            }
            case FORTHREEMONTH: {
                remark.append("连续三个月");
                break;
            }
            case RECENTLYONENINETYDAYS: {
                remark.append("最近90天");
                break;
            }
            case RECENTLYONE180DAYS: {
                remark.append("最近180天");
                break;
            }
            case RECENTLYONETHIRTYDAYS: {
                remark.append("最近30天");
                break;
            }
            case RECENTLYONEYEAR: {
                remark.append("最近一年");
                break;
            }
            case TOTALYEAR: {
                remark.append("办卡之日起");
                remark.append(gradeYearCondition.getDesc() + "内");
                break;
            }
            default:
                break;
        }
        //endregion

        BigDecimal bonusTotal = new BigDecimal("0");

        if (upGradeCondition == UpGradeConditionEnum.BONUSGREATER) {
            //region 获得积分值大于等于
            remark.append("获得积分值大于等于" + conditionValue);
            //endregion
        } else if (upGradeCondition == UpGradeConditionEnum.CONSUMEBONUSGREATER) {
            //region 消费积分大于等于

            remark.append("消费积分大于等于" + conditionValue);
            //endregion
        } else if (upGradeCondition == UpGradeConditionEnum.MONEYGREATER) {
            //region 消费金额大于等于
            remark.append("消费金额大于等于" + conditionValue);

            //endregion
        }
        return remark.toString();
    }

    //region getUpgradeRulesChange
    private MallCardUpDeDTO getUpgradeRulesChange(String mallName, LocalDateTime calculateTime, MemberEntity mallcard, long triggerMallID, MallCardUpDeDTO model, boolean isRecalculate, String strRefId, int businessType, String businessName) {
        long projectId = triggerMallID > 0 ? triggerMallID : mallcard.getProjectId();
        MemberCardConfig upgradeMemberCardConfig = new MemberCardConfig();
        GetUpgradeRulesDTO upgradeRules = mallCardUpSuper.getUpgradeRules(mallcard.getMemberPoolId(), mallcard.getUserId(), projectId, calculateTime, mallcard.getMemberCardConfigId(), upgradeMemberCardConfig, isRecalculate);
        //调用第三方规则，当第三方升级规则存在的时候
        if (upgradeRules != null) {
            //当第三方规则的权重高的时候
            if (upgradeRules.getWeight() >= 0) {

                MemberCardConfig memberConfigItem = null;//memberCardConfigRepository.getById(mallcard.getMemberCardConfigId());
                if (isRecalculate) {
                    var member2 = memberRepository.getById(mallcard.getId());
                    if (member2 == null) {
                        return null;
                    }
                    memberConfigItem = memberCardConfigRepository.getById(member2.getMemberCardConfigId());
                } else {
                    memberConfigItem = memberCardConfigRepository.getById(mallcard.getMemberCardConfigId());
                }
                if (memberConfigItem == null || memberConfigItem.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
                    return null;
                }


                if (upgradeMemberCardConfig.getCardLevel() > memberConfigItem.getCardLevel()) {
                    var graderecord = mallCardUpSuper.addUpGradeRecord(projectId, mallName, 0, upgradeRules.getRemark(), mallcard, upgradeMemberCardConfig, false, null, null, triggerMallID, null, false, "", strRefId, businessType, businessName);
                    if (model == null) {
                        model = new MallCardUpDeDTO();
                    }
                    model.setIsCallUpgradeRules(true);
                    model.setCardTypeAfter(graderecord.getTitleAfter());
                    model.setCardTypeBefore(graderecord.getTitleBefore());
                    model.setDesc(graderecord.getRemark());
                    model.setCurrentMemberCardConfigID(mallcard.getMemberCardConfigId());
                    model.setUp(true);
                    model.setTotalNumber(new BigDecimal(BigInteger.ZERO));
                }
            }
        }
        return model;
    }
    //endregion

    //endregion

    //region 判断是否在降级

    /**
     * 判断是否在降级
     **/
    public boolean mallCardDeLockIsLock() {

        String key = "MallCardDeLock_CRM";
        var res = memberPreUpdeLockMapper.selectById(key);
        if (res == null) {
            return false;
        } else {
            return true;
        }
    }
    //endregion

    //region 降级解锁

    /**
     * 降级解锁
     */
    public void mallCardDeLockDelete() {
        String key = "MallCardDeLock_CRM";
        memberPreUpdeLockMapper.deleteById(key);
    }
    //endregion

    //region 降级加锁

    /**
     * 降级加锁
     */
    public void mallCardDeLockAdd() {
        String key = "MallCardDeLock_CRM";
        memberPreUpdeLockRepository.insert(key, (long) 1, "", 0L);
    }
    //endregion

    //region 会员生成预降级记录-mallCardMallCardPreDe

    /**
     * 会员生成预降级记录
     */
    public MemberPreDe mallCardMallCardPreDe(MemberEntity mallcard, MemberPoolConfig mallCardSetting, Map<Long, MemberCardConfig> dicMemberCardConfig, List<GradeChangeRuleDeEntity> listGradeChangeRule, LocalDateTime orderTime1, boolean isAddMallCardPreDe, GradeRecord gradeRecord) {
        var mallCardCalculate = calculatePeriod(mallcard, mallCardSetting, dicMemberCardConfig, listGradeChangeRule, orderTime1, gradeRecord);

        List<MallCardPreDeDetail> listMallCardPreDeDetail1 = mallCardCalculate.first;
        if (CollectionUtils.isEmpty(listMallCardPreDeDetail1)) {
            return null;
        }

        for (var mallCardPreDeDetail : listMallCardPreDeDetail1) {
            mallCardDeSuper.mallCardDeByPreAsync(mallcard.getMemberPoolId(), mallcard.getBonusPoolId(), mallcard.getUserId(), mallCardPreDeDetail.getConditionValue(), mallCardPreDeDetail);
        }

        List<Long> gradeChangeRuleIds = listMallCardPreDeDetail1.stream().map(m -> m.getGradeChangeRuleId()).distinct().collect(Collectors.toList());

        //判断且和或处理，当为且的时候，只要满足一条不降即可
        List<MallCardPreDeDetail> listMallCardPreDeDetail = new ArrayList<>();
        for (var ruleId : gradeChangeRuleIds) {
            var gradeChangeRuleItem = listGradeChangeRule.stream().filter(f -> f.getId().equals(ruleId)).findFirst().orElse(null);
            if (gradeChangeRuleItem == null) {
                continue;
            }
            //当为且的时候
            if (gradeChangeRuleItem.getConditionType() == 2) {
                MallCardPreDeDetail notDe = listMallCardPreDeDetail1.stream().filter(f -> f.getGradeChangeRuleId() == ruleId.longValue() && f.isDe() == false).findFirst().orElse(null);
                if (notDe != null) {
                    listMallCardPreDeDetail.add(notDe);
                } else {
                    List<MallCardPreDeDetail> conditionType2 = listMallCardPreDeDetail1.stream().filter(f -> f.getGradeChangeRuleId() == ruleId.longValue()).collect(Collectors.toList());
                    listMallCardPreDeDetail.addAll(conditionType2);
                }
            } else {
                List<MallCardPreDeDetail> conditionType1 = listMallCardPreDeDetail1.stream().filter(f -> f.getGradeChangeRuleId() == ruleId.longValue()).collect(Collectors.toList());
                listMallCardPreDeDetail.addAll(conditionType1);
            }
        }

        //ToDo 插入数据增加预计算结果
        List<MallCardPreDeDetail> listInsert = new ArrayList<>();

        var isdelist = listMallCardPreDeDetail.stream().filter(f -> f.isDe() == true).collect(Collectors.toList());

        if (!CollectionUtils.isEmpty(isdelist)) {
            listInsert = isdelist.stream().sorted(Comparator.comparing((MallCardPreDeDetail p) -> p.getEndTime()).thenComparing(p -> p.getCardTypeAfterLevel())).collect(Collectors.toList());
        } else {

            var listadd = listMallCardPreDeDetail.stream().sorted(Comparator.comparing(MallCardPreDeDetail::getEndTime).reversed()).findFirst().orElse(null);

            listInsert.add(listadd);
        }

        if (listInsert.get(0).getCardTypeBeforeLevel() <= listInsert.get(0).getCardTypeAfterLevel()) {
            return null;
        }
        //region objInsert

        MemberPreDe objInsert = new MemberPreDe();
        //region objInsert赋值
        objInsert.setCardTypeAfterId(listInsert.get(0).getCardTypeAfterId());
        objInsert.setCardTypeBeforeId(listInsert.get(0).getCardTypeBeforeId());
        objInsert.setCardTypeAfterLevel(listInsert.get(0).getCardTypeAfterLevel());
        objInsert.setGradeChangeRuleId(listInsert.get(0).getGradeChangeRuleId());
        objInsert.setCardTypeBeforeLevel(listInsert.get(0).getCardTypeBeforeLevel());
        objInsert.setCreateTime(LocalDateTime.now());
        objInsert.setIsDe((listInsert.get(0).isDe() ? 1 : 0));
        objInsert.setRunTime(listInsert.get(0).getRunTime());
        objInsert.setStartTime(listInsert.get(0).getStartTime());
        objInsert.setEndTime(listInsert.get(0).getEndTime());
        objInsert.setTitleBefore(listInsert.get(0).getTitleBefore());
        objInsert.setIsRelegation((CollectionUtils.isEmpty(mallCardCalculate.second) ? 0 : 1));
        objInsert.setPreDeDetailList(listInsert);
        objInsert.setPreRelegationList(mallCardCalculate.second);
        objInsert.setUserId(mallcard.getUserId());
        objInsert.setMemberId(mallcard.getId());
        objInsert.setGroupId(mallcard.getGroupId());
        objInsert.setProjectId(mallcard.getProjectId());
        objInsert.setMobile(mallcard.getMobile());
        objInsert.setCardNo(mallcard.getCardNo());
        objInsert.setMemberPoolId(mallcard.getMemberPoolId());
        objInsert.setBizRemark(listInsert.get(0).getRemark());
        objInsert.setUpdateTime(LocalDateTime.now());
        objInsert.setBizStatus(BizStatusEnum.NORMAL.getCode());
        objInsert.setTitleAfter(listInsert.get(0).getTitleAfter());
        objInsert.setCurrentConditionValue(listInsert.get(0).getCurrentConditionValue());
        objInsert.setDeGradeCondition(listInsert.get(0).getDeGradeCondition());
        objInsert.setConditionValue(listInsert.get(0).getConditionValue());
        //endregion

        //添加预降级记录
        if (isAddMallCardPreDe) {
            //todo 插入预降级记录
            memberPreDeRepository.insert(objInsert);
        }
        //endregion

        return objInsert;
    }


    //endregion

    //region 计算周期

    /**
     * 计算周期
     *
     * @param mallcard
     * @param mallCardSetting
     * @param dicMemberCardConfig
     * @param listGradeChangeRule
     * @param current1
     * @param gradeRecord
     * @return
     */
    public TwoTuple<List<MallCardPreDeDetail>, List<MallCardPreRelegation>> calculatePeriod(MemberEntity mallcard, MemberPoolConfig mallCardSetting, Map<Long, MemberCardConfig> dicMemberCardConfig, List<GradeChangeRuleDeEntity> listGradeChangeRule, LocalDateTime current1, GradeRecord gradeRecord) {
        LocalDateTime current = LocalDateTime.now();
        if (current1 != null) {
            current = current1;
        }
        LocalDateTime gradeRecordTime = mallcard.getCreateTime();

        //生成周期
        List<MallCardPreDeDetail> listMallCardPreDeDetail = new ArrayList<>();

        //生成保级记录
        List<MallCardPreRelegation> listMallCardPreRelegation = new ArrayList<>();
        if (gradeRecord == null) {
            gradeRecord = gradeRecordRepository.getGradeRecord(mallcard.getMemberPoolId(), mallcard.getUserId(), mallcard.getMemberCardConfigId(), current.plus(1, ChronoUnit.MILLIS));
        }

        if (gradeRecord != null) {
            gradeRecordTime = gradeRecord.getEndTime() == null ? gradeRecord.getCreateTime() : gradeRecord.getEndTime();
        }

        var gradeChangeRuleList = listGradeChangeRule.stream().filter(f -> f.getCurrentMccId().equals(mallcard.getMemberCardConfigId())).collect(Collectors.toList());//await gradeChangeRuleRepo.GetListAsync(t => t.GradeType == GradeType.Degrade&&t.CurrentMemberCardConfigID==mallcard.CardTypeID && t.Status == Status.Normal && t.SubGroupID == mallcard.SubGroupID);
        if (!CollectionUtils.isEmpty(gradeChangeRuleList)) {
            //计算周期
            for (GradeChangeRuleDeEntity gradeChangeRule : gradeChangeRuleList) {
                //region 计算周期

                for (GradeConditionDeEntity gradeCondition : gradeChangeRule.getGradeConditions()) {
                    MemberCardConfig cardTypeAfterObj = dicMemberCardConfig.getOrDefault(gradeChangeRule.getPositionMccId(), null);
                    MemberCardConfig cardTypeBeforeObj = dicMemberCardConfig.getOrDefault(gradeChangeRule.getCurrentMccId(), null);

                    if (cardTypeAfterObj == null || cardTypeBeforeObj == null) {
                        continue;
                    }

                    switch (DeGradeTimeConditionEnum.getEnum(gradeCondition.getDegradeTimeCondition())) {
                        case FISCALYEAR: {

                            //region 本财年

                            LocalDateTime currentTime = current.toLocalDate().atTime(0, 0, 0).plusDays(1 - current.getDayOfMonth());  //current.Date.AddDays(1 - current.Day);
                            //计算结束时间
                            var endTime = currentTime.plusMonths(mallCardSetting.getFiscalStartMonth() - currentTime.getMonth().getValue()).plus(-1, ChronoUnit.MILLIS);
                            //计算开始时间
                            var startTime = endTime.plusYears(-1).plus(1, ChronoUnit.MILLIS);

                            //region 生成周期
                            MallCardPreDeDetail addMallCardPreDeDetail = new MallCardPreDeDetail();
                            addMallCardPreDeDetail.setGradeChangeRuleId(gradeChangeRule.getId());
                            addMallCardPreDeDetail.setConditionType(gradeChangeRule.getConditionType());
                            addMallCardPreDeDetail.setEndTime(endTime);
                            addMallCardPreDeDetail.setStartTime(startTime);
                            addMallCardPreDeDetail.setConditionValue(gradeCondition.getConditionValue());
                            addMallCardPreDeDetail.setDeGradeCondition(gradeCondition.getDegradeCondition());
                            addMallCardPreDeDetail.setDeGradeTimeCondition(gradeCondition.getDegradeTimeCondition());
                            addMallCardPreDeDetail.setCardTypeAfterId(gradeChangeRule.getPositionMccId());
                            addMallCardPreDeDetail.setCardTypeAfterLevel(cardTypeAfterObj.getCardLevel());
                            addMallCardPreDeDetail.setTitleAfter(cardTypeAfterObj.getTitle());
                            addMallCardPreDeDetail.setCardTypeBeforeId(gradeChangeRule.getCurrentMccId());
                            addMallCardPreDeDetail.setCardTypeBeforeLevel(cardTypeBeforeObj.getCardLevel());
                            addMallCardPreDeDetail.setTitleBefore(cardTypeBeforeObj.getTitle());
                            addMallCardPreDeDetail.setRunTime(endTime.plus(1, ChronoUnit.MILLIS));
                            addMallCardPreDeDetail.setRemark("本财年");
                            addMallCardPreDeDetail.setGradeTimeYearCondition(gradeCondition.getGradetimeYearCondition());
                            addMallCardPreDeDetail.setDe(false);
                            addMallCardPreDeDetail.setCustomNumber(gradeCondition.getCustomNumber());
                            addMallCardPreDeDetail.setShopIds(gradeCondition.getShopIds());
                            addMallCardPreDeDetail.setNotShopIds(gradeCondition.getNotShopIds());
                            addMallCardPreDeDetail.setProjectIds(gradeCondition.getProjectIds());
                            addMallCardPreDeDetail.setNotProjectIds(gradeCondition.getNotProjectIds());
                            listMallCardPreDeDetail.add(addMallCardPreDeDetail);
                            //endregion

                            //endregion

                            break;
                        }
                        case CURRENTTOTALYEAR: {
                            //region 变为当前等级之日起n年内或者n月内
                            var gradeYearCondition = gradeCondition.getGradetimeYearCondition();
                            if (gradeYearCondition == GradeYearConditionEnum.CUSTOM_DAY.getCode()) {
                                var startTime = gradeRecordTime;
                                LocalDateTime endTime = startTime;
                                if (gradeCondition.getCustomNumber() <= 0) {
                                    break;
                                }
                                int montyNumber = gradeCondition.getCustomNumber();
                                endTime = endTime.plusDays(montyNumber).toLocalDate().atTime(0, 0, 0).plusDays(1).plus(-1, ChronoUnit.MILLIS);
                                //region 生成周期
                                MallCardPreDeDetail addMallCardPreDeDetail = new MallCardPreDeDetail();
                                addMallCardPreDeDetail.setGradeChangeRuleId(gradeChangeRule.getId());
                                addMallCardPreDeDetail.setConditionType(gradeChangeRule.getConditionType());
                                addMallCardPreDeDetail.setEndTime(endTime);
                                addMallCardPreDeDetail.setStartTime(startTime);
                                addMallCardPreDeDetail.setConditionValue(gradeCondition.getConditionValue());
                                addMallCardPreDeDetail.setDeGradeCondition(gradeCondition.getDegradeCondition());
                                addMallCardPreDeDetail.setDeGradeTimeCondition(gradeCondition.getDegradeTimeCondition());
                                addMallCardPreDeDetail.setCardTypeAfterId(gradeChangeRule.getPositionMccId());
                                addMallCardPreDeDetail.setCardTypeAfterLevel(cardTypeAfterObj.getCardLevel());
                                addMallCardPreDeDetail.setTitleAfter(cardTypeAfterObj.getTitle());
                                addMallCardPreDeDetail.setCardTypeBeforeId(gradeChangeRule.getCurrentMccId());
                                addMallCardPreDeDetail.setCardTypeBeforeLevel((int) cardTypeBeforeObj.getCardLevel());
                                addMallCardPreDeDetail.setTitleBefore(cardTypeBeforeObj.getTitle());
                                addMallCardPreDeDetail.setRunTime(endTime.plus(1, ChronoUnit.MILLIS));
                                //addMallCardPreDeDetail.setRemark("变为当前等级之日起" + GradeYearConditionEnum.getEnum(gradeYearCondition).getDesc() + "内");
                                addMallCardPreDeDetail.setRemark(DeRemark(GradeYearConditionEnum.getEnum(gradeYearCondition), gradeCondition.getCustomNumber()));
                                addMallCardPreDeDetail.setGradeTimeYearCondition(gradeCondition.getGradetimeYearCondition());
                                addMallCardPreDeDetail.setDe(false);
                                addMallCardPreDeDetail.setCustomNumber(gradeCondition.getCustomNumber());
                                addMallCardPreDeDetail.setShopIds(gradeCondition.getShopIds());
                                addMallCardPreDeDetail.setNotShopIds(gradeCondition.getNotShopIds());
                                addMallCardPreDeDetail.setProjectIds(gradeCondition.getProjectIds());
                                addMallCardPreDeDetail.setNotProjectIds(gradeCondition.getNotProjectIds());
                                listMallCardPreDeDetail.add(addMallCardPreDeDetail);

                                //endregion
                            } else {
                                var startTime = gradeRecordTime;
                                LocalDateTime endTime = startTime;

                                if (gradeYearCondition == GradeYearConditionEnum.THREE_MONTH.getCode() || gradeYearCondition == GradeYearConditionEnum.SIX_MONTH.getCode() || gradeYearCondition == GradeYearConditionEnum.NINE_MONTH.getCode()) {
                                    //得出月份
                                    int montyNumber = gradeYearCondition == GradeYearConditionEnum.THREE_MONTH.getCode() ? 3 : (gradeYearCondition == GradeYearConditionEnum.SIX_MONTH.getCode() ? 6 : 9);
                                    endTime = endTime.plusMonths(montyNumber).toLocalDate().atTime(0, 0, 0).plusDays(1).plus(-1, ChronoUnit.MILLIS);
                                } else if (gradeYearCondition == GradeYearConditionEnum.CUSTOM_MONTH.getCode()) {
                                    if (gradeCondition.getCustomNumber() <= 0) {
                                        break;
                                    }
                                    int montyNumber = gradeCondition.getCustomNumber().intValue();
                                    endTime = endTime.plusMonths(montyNumber).toLocalDate().atTime(0, 0, 0).plusDays(1).plus(-1, ChronoUnit.MILLIS);
                                } else if (gradeYearCondition == GradeYearConditionEnum.CUSTOM_YEAR.getCode()) {
                                    if (gradeCondition.getCustomNumber() <= 0) {
                                        break;
                                    }
                                    int montyNumber = gradeCondition.getCustomNumber().intValue() * 12;
                                    endTime = endTime.plusMonths(montyNumber).toLocalDate().atTime(0, 0, 0).plusDays(1).plus(-1, ChronoUnit.MILLIS);
                                } else {
                                    //得出月份
                                    int montyNumber = (int) gradeYearCondition * 12;
                                    endTime = endTime.plusMonths(montyNumber).toLocalDate().atTime(0, 0, 0).plusDays(1).plus(-1, ChronoUnit.MILLIS);
                                }

                                //region 生成周期
                                MallCardPreDeDetail addMallCardPreDeDetail = new MallCardPreDeDetail();
                                addMallCardPreDeDetail.setGradeChangeRuleId(gradeChangeRule.getId());
                                addMallCardPreDeDetail.setConditionType(gradeChangeRule.getConditionType());
                                addMallCardPreDeDetail.setEndTime(endTime);
                                addMallCardPreDeDetail.setStartTime(startTime);
                                addMallCardPreDeDetail.setConditionValue(gradeCondition.getConditionValue());
                                addMallCardPreDeDetail.setDeGradeCondition(gradeCondition.getDegradeCondition());
                                addMallCardPreDeDetail.setDeGradeTimeCondition(gradeCondition.getDegradeTimeCondition());
                                addMallCardPreDeDetail.setCardTypeAfterId(gradeChangeRule.getPositionMccId());
                                addMallCardPreDeDetail.setCardTypeAfterLevel(cardTypeAfterObj.getCardLevel());
                                addMallCardPreDeDetail.setTitleAfter(cardTypeAfterObj.getTitle());
                                addMallCardPreDeDetail.setCardTypeBeforeId(gradeChangeRule.getCurrentMccId());
                                addMallCardPreDeDetail.setCardTypeBeforeLevel((int) cardTypeBeforeObj.getCardLevel());
                                addMallCardPreDeDetail.setTitleBefore(cardTypeBeforeObj.getTitle());
                                addMallCardPreDeDetail.setRunTime(endTime.plus(1, ChronoUnit.MILLIS));
                                //addMallCardPreDeDetail.setRemark("变为当前等级之日起" + GradeYearConditionEnum.getEnum(gradeYearCondition).getDesc() + "内");
                                addMallCardPreDeDetail.setRemark(DeRemark(GradeYearConditionEnum.getEnum(gradeYearCondition), gradeCondition.getCustomNumber()));

                                addMallCardPreDeDetail.setGradeTimeYearCondition(gradeCondition.getGradetimeYearCondition());
                                addMallCardPreDeDetail.setDe(false);
                                addMallCardPreDeDetail.setCustomNumber(gradeCondition.getCustomNumber());
                                addMallCardPreDeDetail.setShopIds(gradeCondition.getShopIds());
                                addMallCardPreDeDetail.setNotShopIds(gradeCondition.getNotShopIds());
                                addMallCardPreDeDetail.setProjectIds(gradeCondition.getProjectIds());
                                addMallCardPreDeDetail.setNotProjectIds(gradeCondition.getNotProjectIds());
                                listMallCardPreDeDetail.add(addMallCardPreDeDetail);

                                //endregion
                            }

                            //endregion

                            break;
                        }
                        default:
                            break;
                    }
                }

                //endregion
            }
            //生成周期和生成保级记录
            if (listMallCardPreDeDetail.size() > 0) {
                var defaultMallCardPreDeDetail = listMallCardPreDeDetail.get(0);

                if (defaultMallCardPreDeDetail.getDeGradeTimeCondition() == DeGradeTimeConditionEnum.FISCALYEAR.getCode()) {
                    //region 本财年

                    if (defaultMallCardPreDeDetail.getEndTime().toLocalDate().atTime(0, 0, 0).isBefore(current.toLocalDate().atTime(0, 0, 0))) {
                        //生成保级记录

                        if (defaultMallCardPreDeDetail.getEndTime().isAfter(gradeRecordTime)) {
                            MallCardPreRelegation addmallCardPreRelegation = new MallCardPreRelegation();
                            addmallCardPreRelegation.setStartTime(defaultMallCardPreDeDetail.getStartTime());
                            addmallCardPreRelegation.setEndTime(defaultMallCardPreDeDetail.getEndTime());
                            addmallCardPreRelegation.setCardTypeAfterId(mallcard.getMemberCardConfigId());
                            addmallCardPreRelegation.setCardTypeBeforeId(mallcard.getMemberCardConfigId());
                            addmallCardPreRelegation.setTitleAfter(mallcard.getTitle());
                            addmallCardPreRelegation.setTitleBefore(mallcard.getTitle());
                            listMallCardPreRelegation.add(addmallCardPreRelegation);
                        }

                        for (var mallCardPreDeDetail : listMallCardPreDeDetail) {
                            mallCardPreDeDetail.setEndTime(mallCardPreDeDetail.getEndTime().plusYears(1));
                            mallCardPreDeDetail.setStartTime(mallCardPreDeDetail.getStartTime().plusYears(1));
                            mallCardPreDeDetail.setRunTime(mallCardPreDeDetail.getRunTime().plusYears(1));
                        }
                    } else {
                        var endTimeBj = defaultMallCardPreDeDetail.getEndTime().plusYears(-1);
                        var startTimeBj = defaultMallCardPreDeDetail.getStartTime().plusYears(-1);
                        //生成保级记录

                        if (endTimeBj.isAfter(gradeRecordTime)) {
                            MallCardPreRelegation addMallCardPreRelegation = new MallCardPreRelegation();
                            addMallCardPreRelegation.setStartTime(startTimeBj);
                            addMallCardPreRelegation.setEndTime(endTimeBj);
                            addMallCardPreRelegation.setCardTypeAfterId(mallcard.getMemberCardConfigId());
                            addMallCardPreRelegation.setCardTypeBeforeId(mallcard.getMemberCardConfigId());
                            addMallCardPreRelegation.setTitleAfter(mallcard.getTitle());
                            addMallCardPreRelegation.setTitleBefore(mallcard.getTitle());
                            listMallCardPreRelegation.add(addMallCardPreRelegation);
                        }
                    }


                    //endregion
                } else if (defaultMallCardPreDeDetail.getDeGradeTimeCondition() == DeGradeTimeConditionEnum.CURRENTTOTALYEAR.getCode()) {

                    //region 变更当前等级之日起

                    var gradeYearCondition = defaultMallCardPreDeDetail.getGradeTimeYearCondition();
                    if (gradeYearCondition == GradeYearConditionEnum.CUSTOM_DAY.getCode()) {
                        //得到最大值的周期
                        defaultMallCardPreDeDetail = listMallCardPreDeDetail.stream().sorted(Comparator.comparing(MallCardPreDeDetail::getEndTime).reversed()).findFirst().orElse(null);
                        int montyNum = defaultMallCardPreDeDetail.getCustomNumber();

                        //当周期已过期，需要生成保级记录
                        if (defaultMallCardPreDeDetail.getEndTime().toLocalDate().atTime(0, 0, 0).isBefore(current.toLocalDate().atTime(0, 0, 0))) {
                            var myEndTime = defaultMallCardPreDeDetail.getEndTime().toLocalDate().atTime(0, 0, 0);
                            int bsNum = 1;
                            while (true) {
                                myEndTime = myEndTime.plusDays(montyNum);
                                if (myEndTime.isAfter(current.toLocalDate().atTime(0, 0, 0).plus(-1, ChronoUnit.MILLIS))) {
                                    break;
                                }

                                bsNum++;
                            }

                            for (var mallCardPreDeDetail : listMallCardPreDeDetail) {
                                var montyNumBs = bsNum * montyNum;
                                mallCardPreDeDetail.setEndTime(mallCardPreDeDetail.getEndTime().plusDays(montyNumBs));
                                mallCardPreDeDetail.setStartTime(mallCardPreDeDetail.getStartTime().plusDays(montyNumBs));
                                mallCardPreDeDetail.setRunTime(mallCardPreDeDetail.getRunTime().plusDays(montyNumBs));
                            }

                            //得到最大值的周期
                            defaultMallCardPreDeDetail = listMallCardPreDeDetail.stream().sorted(Comparator.comparing((MallCardPreDeDetail p) -> p.getEndTime()).reversed().thenComparing(p -> p.getCardTypeAfterLevel())).findFirst().orElse(null);

                            LocalDateTime myBjStartTime = defaultMallCardPreDeDetail.getStartTime().plusDays(-montyNum);
                            LocalDateTime myBjEndTime = defaultMallCardPreDeDetail.getStartTime();

                            //生成保级记录
                            if (myBjStartTime.isAfter(gradeRecordTime.plus(-1, ChronoUnit.MILLIS)) && myBjEndTime.isBefore(defaultMallCardPreDeDetail.getEndTime()) && myBjEndTime.isBefore(LocalDateTime.now())) {
                                MallCardPreRelegation addMallCardPreRelegation = new MallCardPreRelegation();
                                addMallCardPreRelegation.setStartTime(myBjStartTime);
                                addMallCardPreRelegation.setEndTime(myBjEndTime);
                                addMallCardPreRelegation.setCardTypeAfterId(mallcard.getMemberCardConfigId());
                                addMallCardPreRelegation.setCardTypeBeforeId(mallcard.getMemberCardConfigId());
                                addMallCardPreRelegation.setTitleAfter(mallcard.getTitle());
                                addMallCardPreRelegation.setTitleBefore(mallcard.getTitle());
                                listMallCardPreRelegation.add(addMallCardPreRelegation);
                            }
                        } else {
                            var startTimeBj = defaultMallCardPreDeDetail.getStartTime().plusDays(-montyNum);
                            var endTimeBj = defaultMallCardPreDeDetail.getStartTime();

                            //生成保级记录
                            if (startTimeBj.isAfter(gradeRecordTime.plus(-1, ChronoUnit.MILLIS)) && endTimeBj.isBefore(defaultMallCardPreDeDetail.getEndTime()) && endTimeBj.isBefore(LocalDateTime.now())) {
                                MallCardPreRelegation addMallCardPreRelegation = new MallCardPreRelegation();
                                addMallCardPreRelegation.setStartTime(startTimeBj);
                                addMallCardPreRelegation.setEndTime(endTimeBj);
                                addMallCardPreRelegation.setCardTypeAfterId(mallcard.getMemberCardConfigId());
                                addMallCardPreRelegation.setCardTypeBeforeId(mallcard.getMemberCardConfigId());
                                addMallCardPreRelegation.setTitleAfter(mallcard.getTitle());
                                addMallCardPreRelegation.setTitleBefore(mallcard.getTitle());
                                listMallCardPreRelegation.add(addMallCardPreRelegation);
                            }
                        }

                        LocalDateTime finalCurrent = current;
                        listMallCardPreDeDetail = listMallCardPreDeDetail.stream().filter(f -> f.getEndTime().toLocalDate().atTime(0, 0, 0).isAfter(finalCurrent.toLocalDate().atTime(0, 0, 0).plus(-1, ChronoUnit.MILLIS))).collect(Collectors.toList());

                    } else {
                        //得到最大值的周期
                        defaultMallCardPreDeDetail = listMallCardPreDeDetail.stream().sorted(Comparator.comparing(MallCardPreDeDetail::getEndTime).reversed()).findFirst().orElse(null);
                        int montyNum = 0;

                        if (gradeYearCondition == GradeYearConditionEnum.THREE_MONTH.getCode() || gradeYearCondition == GradeYearConditionEnum.SIX_MONTH.getCode() || gradeYearCondition == GradeYearConditionEnum.NINE_MONTH.getCode()) {
                            montyNum = gradeYearCondition == GradeYearConditionEnum.THREE_MONTH.getCode() ? 3 : (gradeYearCondition == GradeYearConditionEnum.SIX_MONTH.getCode() ? 6 : 9);
                        } else if (gradeYearCondition == GradeYearConditionEnum.CUSTOM_MONTH.getCode()) {
                            montyNum = defaultMallCardPreDeDetail.getCustomNumber();
                        } else if (gradeYearCondition == GradeYearConditionEnum.CUSTOM_YEAR.getCode()) {
                            montyNum = defaultMallCardPreDeDetail.getCustomNumber() * 12;
                        } else {
                            montyNum = (int) gradeYearCondition * 12;
                        }
                        //当周期已过期，需要生成保级记录
                        if (defaultMallCardPreDeDetail.getEndTime().toLocalDate().atTime(0, 0, 0).isBefore(current.toLocalDate().atTime(0, 0, 0))) {
                            var myEndTime = defaultMallCardPreDeDetail.getEndTime().toLocalDate().atTime(0, 0, 0);
                            int bsNum = 1;
                            while (true) {
                                myEndTime = myEndTime.plusMonths(montyNum);
                                if (myEndTime.isAfter(current.toLocalDate().atTime(0, 0, 0).plus(-1, ChronoUnit.MILLIS))) {
                                    break;
                                }

                                bsNum++;
                            }

                            for (var mallCardPreDeDetail : listMallCardPreDeDetail) {
                                var montyNumBs = bsNum * montyNum;
                                mallCardPreDeDetail.setEndTime(mallCardPreDeDetail.getEndTime().plusMonths(montyNumBs));
                                mallCardPreDeDetail.setStartTime(mallCardPreDeDetail.getStartTime().plusMonths(montyNumBs));
                                mallCardPreDeDetail.setRunTime(mallCardPreDeDetail.getRunTime().plusMonths(montyNumBs));
                            }

                            //得到最大值的周期
                            defaultMallCardPreDeDetail = listMallCardPreDeDetail.stream().sorted(Comparator.comparing((MallCardPreDeDetail p) -> p.getEndTime()).reversed().thenComparing(p -> p.getCardTypeAfterLevel())).findFirst().orElse(null);

                            LocalDateTime myBjStartTime = defaultMallCardPreDeDetail.getStartTime().plusMonths(-montyNum);
                            LocalDateTime myBjEndTime = defaultMallCardPreDeDetail.getStartTime();

                            //生成保级记录
                            if (myBjStartTime.isAfter(gradeRecordTime.plus(-1, ChronoUnit.MILLIS)) && myBjEndTime.isBefore(defaultMallCardPreDeDetail.getEndTime()) && myBjEndTime.isBefore(LocalDateTime.now())) {
                                MallCardPreRelegation addMallCardPreRelegation = new MallCardPreRelegation();
                                addMallCardPreRelegation.setStartTime(myBjStartTime);
                                addMallCardPreRelegation.setEndTime(myBjEndTime);
                                addMallCardPreRelegation.setCardTypeAfterId(mallcard.getMemberCardConfigId());
                                addMallCardPreRelegation.setCardTypeBeforeId(mallcard.getMemberCardConfigId());
                                addMallCardPreRelegation.setTitleAfter(mallcard.getTitle());
                                addMallCardPreRelegation.setTitleBefore(mallcard.getTitle());
                                listMallCardPreRelegation.add(addMallCardPreRelegation);
                            }
                        } else {
                            var startTimeBj = defaultMallCardPreDeDetail.getStartTime().plusMonths(-montyNum);
                            var endTimeBj = defaultMallCardPreDeDetail.getStartTime();

                            //生成保级记录
                            if (startTimeBj.isAfter(gradeRecordTime.plus(-1, ChronoUnit.MILLIS)) && endTimeBj.isBefore(defaultMallCardPreDeDetail.getEndTime()) && endTimeBj.isBefore(LocalDateTime.now())) {
                                MallCardPreRelegation addMallCardPreRelegation = new MallCardPreRelegation();
                                addMallCardPreRelegation.setStartTime(startTimeBj);
                                addMallCardPreRelegation.setEndTime(endTimeBj);
                                addMallCardPreRelegation.setCardTypeAfterId(mallcard.getMemberCardConfigId());
                                addMallCardPreRelegation.setCardTypeBeforeId(mallcard.getMemberCardConfigId());
                                addMallCardPreRelegation.setTitleAfter(mallcard.getTitle());
                                addMallCardPreRelegation.setTitleBefore(mallcard.getTitle());
                                listMallCardPreRelegation.add(addMallCardPreRelegation);
                            }
                        }

                        LocalDateTime finalCurrent1 = current;
                        listMallCardPreDeDetail = listMallCardPreDeDetail.stream().filter(f -> f.getEndTime().toLocalDate().atTime(0, 0, 0).isAfter(finalCurrent1.toLocalDate().atTime(0, 0, 0).plus(-1, ChronoUnit.MILLIS))).collect(Collectors.toList());

                    }
                    //endregion
                }
            }
        }
        if (!CollectionUtils.isEmpty(listMallCardPreRelegation)) {
            listMallCardPreRelegation = listMallCardPreRelegation.stream().sorted(Comparator.comparing(MallCardPreRelegation::getEndTime).reversed()).collect(Collectors.toList());
        }
        return TupleUtil.tuple(listMallCardPreDeDetail, listMallCardPreRelegation);
    }

    //endregion

    private static String DeRemark(GradeYearConditionEnum gradeYearCondition, Integer CustomNumber) {
        if (gradeYearCondition == GradeYearConditionEnum.CUSTOM_DAY) {
            return "变为当前等级之日起" + CustomNumber + "日内";
        } else if (gradeYearCondition == GradeYearConditionEnum.CUSTOM_MONTH) {
            return "变为当前等级之日起" + CustomNumber + "个月内";
        } else if (gradeYearCondition == GradeYearConditionEnum.CUSTOM_YEAR) {
            return "变为当前等级之日起" + CustomNumber + "年内";
        } else {
            return "变为当前等级之日起" + gradeYearCondition.getDesc() + "内";
        }
    }

    //region 预降级计算加载判断


    /**
     * 预降级计算加载判断
     *
     * @param memberPoolId 会员池ID
     * @return
     */
    public FiveTuple<Boolean, String, MemberPoolConfig, List<MemberCardConfig>, List<GradeChangeRuleDeEntity>> calculateMallCardPreDeLoadding(long memberPoolId, List<GradeChangeRuleEntity> gradeChangeRuleEntityList, List<GradeChangeRuleDeEntity> gradeChangeRuleDeEntityList) {
        List<MemberCardConfig> listMemberCardConfig = new ArrayList<>();
        List<GradeChangeRuleDeEntity> gradeChangeRuleDeList1 = new ArrayList<>();

        MemberPoolConfig mallcardsetting = memberPoolConfigRepository.selectByMemberPoolId(memberPoolId);
        if (mallcardsetting == null || mallcardsetting.getBizStatus() != BizStatusEnum.NORMAL.getCode() || mallcardsetting.getIsDegradeCalculate() != 1) {
            return TupleUtil.tuple(false, "自动降级开关未开启", null, listMemberCardConfig, gradeChangeRuleDeList1);
        }

        //List<GradeChangeRuleEntity> gradeChangeRuleDeList = gradeChangeRuleMapper.selectByBusinessPoolId(memberPoolId);
        //var gradeChangeRuleDeList = gradeChangeRuleEntityList.stream().filter(f -> f.getGradeType() == GradeTypeEnum.DEGRADE.getCode()).collect(Collectors.toList());
        gradeChangeRuleDeList1 = gradeChangeRuleDeEntityList; //GradeChangeRuleDeEntityMapping.toGradeChangeRuleDeEntity(gradeChangeRuleDeList, gradeConditionShopRepository);
        if (CollectionUtils.isEmpty(gradeChangeRuleDeList1)) {
            return TupleUtil.tuple(false, "未找到降级规则", mallcardsetting, listMemberCardConfig, gradeChangeRuleDeList1);
        }

        List<Integer> listDeType = new ArrayList<>();
        for (var gradeChangeRule : gradeChangeRuleDeList1) {
            if (!CollectionUtils.isEmpty(gradeChangeRule.getGradeConditions())) {
                for (var myRule : gradeChangeRule.getGradeConditions()) {
                    //listDeType.addAll(gradeChangeRule.getGradeConditions().stream().map(p -> p.getGradetimeYearCondition()).collect(Collectors.toList()));
                    listDeType.add(myRule.getDegradeTimeCondition());
                }
            }
        }
        listDeType = listDeType.stream().distinct().collect(Collectors.toList());

        //降级规则设置有问题：降级时间条件设置了两个
        if (listDeType.size() >= 2) {
            return TupleUtil.tuple(false, "降级规则设置有问题，降级时间条件设置了两个", mallcardsetting, listMemberCardConfig, gradeChangeRuleDeList1);
        }

        listMemberCardConfig = memberCardConfigRepository.selectByMemberPoolId(memberPoolId);
        listMemberCardConfig = listMemberCardConfig.stream().filter(f -> f.getBizStatus() == BizStatusEnum.NORMAL.getCode()).collect(Collectors.toList());
        //会员卡不存在,或者只存在一张会员卡，不需要降级
        if (CollectionUtils.isEmpty(listMemberCardConfig)) {
            return TupleUtil.tuple(false, "会员卡类型为空或者只有一张会员卡", mallcardsetting, listMemberCardConfig, gradeChangeRuleDeList1);
        }
        return TupleUtil.tuple(true, "自动降级开关未开启", mallcardsetting, listMemberCardConfig, gradeChangeRuleDeList1);
    }
    //endregion

    //region 会员池重新计算，预降级记录

    /**
     * 会员池重新计算，预降级记录
     *
     * @param memberPoolId
     */
    public void calculateMallCardPreDe(long memberPoolId, List<GradeChangeRuleEntity> gradeChangeRuleEntityList, List<GradeChangeRuleDeEntity> gradeChangeRuleDeEntityList) {
        //移除所有的预降级记录
        deleteMallCardPreDe(memberPoolId);
        var loaddPd = calculateMallCardPreDeLoadding(memberPoolId, gradeChangeRuleEntityList, gradeChangeRuleDeEntityList);

        //接口加载判断
        if (!loaddPd.first) {
            return;
        }

        BusinessPool businessPoolItem = businessPoolRepository.SelectOne(memberPoolId);
        if (businessPoolItem == null) {
            return;
        }

        long maxId = memberRepository.maxId(businessPoolItem.getGroupId(), memberPoolId);
        if (maxId <= 0) {
            return;
        }

        long minId = memberRepository.minId(businessPoolItem.getGroupId(), memberPoolId);
        if (minId > 0) {
            minId = minId - 1;
        }
        List<Long> currentMccIdList = gradeChangeRuleDeEntityList.stream().map(m -> m.getCurrentMccId()).collect(Collectors.toList());

        while (true) {
            var list = memberRepository.getMemberList(memberPoolId, minId, (minId + 500), BizStatusEnum.NORMAL.getCode());
            if (!CollectionUtils.isEmpty(list)) {
                for (var mallcard : list) {
                    if (currentMccIdList.contains(mallcard.getMemberCardConfigId())) {
                        MemberEntity member1 = MemberMapping.INSTANCE.toMemberEntity(mallcard);
                        memberPreDeTaskRepository.insertMallCardPreDeTask(mallcard.getMemberPoolId(), member1, LocalDateTime.now(), LocalDateTime.now());
                    }
                }
            }

            minId = minId + 500;
            if (minId > (maxId + 1000)) {
                break;
            }
        }
    }

    //region 根据会员池ID删除预计算表

    /**
     * 根据会员池ID删除预计算表
     *
     * @param memberPoolId
     */
    public void deleteMallCardPreDe(Long memberPoolId) {
        long maxId = memberPreDeRepository.maxId(null);
        if (maxId <= 0) {
            return;
        }

        long minId = memberPreDeRepository.minId(null);
        if (minId > 0) {
            minId = minId - 1;
        }


        while (true) {
            var list = memberPreDeRepository.getMemberPreDeList(memberPoolId, minId, (minId + 3000), BizStatusEnum.NORMAL.getCode());

            if (!CollectionUtils.isEmpty(list)) {
                var ids = list.stream().map(m -> m.getId()).collect(Collectors.toList());
                memberPreDeRepository.logDeleteBatchIds(ids);
            }

            minId = minId + 3000;
            if (minId > (maxId + 3000)) {
                break;
            }
        }
    }

    //endregion

    //endregion

    //region 降级重算（当录入的积分值为的积分时间为当前时间之前的）

    /**
     * 降级重算（当录入的积分值为的积分时间为当前时间之前的）
     */
    public boolean mallCardDeBackrollAsync(long projectId, String mallName, MemberEntity mallCard,
                                           boolean isRecalculate, LocalDateTime orderTime, LocalDateTime calculateTime, long triggerMallID,
                                           boolean isReturnBonus, String strRefId, int businessType, String businessName,
                                           List<GradeChangeRuleEntity> gradeChangeRuleEntityList, List<GradeChangeRuleUPEntity> gradeChangeRuleUPEntityList, List<GradeChangeRuleDeEntity> gradeChangeRuleDeEntityList) {

        List<GradeRecord> gradeRecordlist = new ArrayList<>();
//        if (!isReturnBonus) {
//            gradeRecordlist = gradeRecordRepository.getUserDeRecord(mallCard.getMemberPoolId(), mallCard.getUserId(), mallCard.getId());
//            if (CollectionUtils.isEmpty(gradeRecordlist)) {
//                return false;
//            }
//            gradeRecordlist = gradeRecordlist.stream().filter(w -> (w.getEndTime() != null && w.getEndTime().isAfter(calculateTime.plus(-1, ChronoUnit.MILLIS))) || (w.getEndTime() == null && w.getCreateTime().isAfter(calculateTime))).sorted((Comparator.comparing(GradeRecord::getCreateTime))).collect(Collectors.toList());
//            if (CollectionUtils.isEmpty(gradeRecordlist) || gradeRecordlist.size() == 0) {
//                return false;
//            }
//        }
        //if (isReturnBonus) {
        //todo 需要改
        GradeRecord manualGradeRecord = gradeRecordRepository.getGradeRecord(mallCard.getMemberPoolId(), mallCard.getUserId(), calculateTime);
        if (manualGradeRecord != null) {
            return false;
        }
        //}

//        //region 重算31天以内的升降级
//
//        //重算31天以内的升降级
//        LocalDateTime dtEndTime = LocalDateTime.now().plusDays(-31).toLocalDate().atTime(0, 0, 0);
//        if (calculateTime.isAfter(dtEndTime)) {
//            calculateTime = dtEndTime;
//            orderTime = dtEndTime;
//
//        }
//
//        //endregion


        //如果30内存在手动调整，计算时间取手动调整之后开始计算；
        var manualGradeRecord2 = gradeRecordRepository.getGradeRecord(mallCard.getMemberPoolId(), mallCard.getUserId(), calculateTime);
        if (manualGradeRecord2 != null) {
            calculateTime = manualGradeRecord2.getCreateTime();
            orderTime = manualGradeRecord2.getCreateTime();
        }


        //region 找到发生消费或者积分前后的等级变更记录
        GradeRecord gradeRecord = null;
        //mallCard.getCreateTime()>=calculateTime
        if (!mallCard.getCreateTime().isBefore(calculateTime)) {
            gradeRecord = gradeRecordRepository.getGradeRecordCreateCard(mallCard.getMemberPoolId(), mallCard.getUserId());
            if (gradeRecord == null) {
                gradeRecord = gradeRecordRepository.getGradeRecord_One(mallCard.getMemberPoolId(), mallCard.getUserId());
                if (gradeRecord != null) {
                    gradeRecord.setCreateTime(mallCard.getCreateTime());
                    gradeRecord.setEndTime(mallCard.getCreateTime());
                    gradeRecord.setCardTypeAfterId(gradeRecord.getCardTypeBeforeId());
                    gradeRecord.setTitleAfter(gradeRecord.getTitleBefore());
                }
            }

            BonusHistoryUser userMemberIdOne = bonusHistoryUserRepository.getUserMemberIdOne(mallCard.getMemberPoolId(), mallCard.getUserId());
            if (userMemberIdOne != null) {
                if (userMemberIdOne.getCalculateTime().isBefore(calculateTime)) {
                    calculateTime = userMemberIdOne.getCalculateTime();
                    orderTime = userMemberIdOne.getCalculateTime();
                }
            }
        }
        if (gradeRecord == null) {

            //todo 需要改
            //gradeRecord = gradeRecordRepository.getGradeRecord(mallCard.getMemberPoolId(), mallCard.getUserId(), null, calculateTime.plus(1, ChronoUnit.MILLIS));
            gradeRecord = gradeRecordRepository.gradeRecord_Begin(mallCard.getMemberPoolId(), mallCard.getUserId(), calculateTime.plus(1, ChronoUnit.MILLIS));
        }

        if (gradeRecord == null) {
            gradeRecord = gradeRecordRepository.getGradeRecord_One(mallCard.getMemberPoolId(), mallCard.getUserId());
            if (gradeRecord != null) {
                gradeRecord.setCreateTime(mallCard.getCreateTime());
                gradeRecord.setEndTime(mallCard.getCreateTime());
                gradeRecord.setCardTypeAfterId(gradeRecord.getCardTypeBeforeId());
                gradeRecord.setTitleAfter(gradeRecord.getTitleBefore());
            }
        }
        //region 开卡卡记录
        if (gradeRecord == null) {
            gradeRecord = new GradeRecord();
            //gradeRecord.setId(0L);
            gradeRecord.setGroupId(mallCard.getGroupId());
            gradeRecord.setProjectId(mallCard.getProjectId());
            gradeRecord.setMemberPoolId(mallCard.getMemberPoolId());
            gradeRecord.setGradeType(GradeTypeEnum.UPGRADE.getCode());
            gradeRecord.setCardNo(mallCard.getCardNo());
            gradeRecord.setUserId(mallCard.getUserId());
            gradeRecord.setMemberId(mallCard.getId());
            gradeRecord.setConsumeBonusId(0L);
            gradeRecord.setMobile(mallCard.getMobile());
            gradeRecord.setIsCreateCard(1);
            gradeRecord.setTitleAfter(mallCard.getCardTitle());
            gradeRecord.setCardTypeAfterId(mallCard.getMemberCardConfigId());
            gradeRecord.setTitleBefore(mallCard.getCardTitle());
            gradeRecord.setCardTypeBeforeId(mallCard.getMemberCardConfigId());
            gradeRecord.setIsHandAdjustment(0);
            gradeRecord.setBonus(BigDecimal.ZERO);
            gradeRecord.setIsRecalculateCreate(0);
            gradeRecord.setIsInvalid(0);
            gradeRecord.setRemark("");
            gradeRecord.setGradeChangeRuleId(0L);
            gradeRecord.setGradeChangeType(1);
            gradeRecord.setStartTime(null);
            gradeRecord.setEndTime(mallCard.getCreateTime());
            gradeRecord.setCreaterId(0L);
            gradeRecord.setCreater("");
            gradeRecord.setCreateTime(mallCard.getCreateTime());
            gradeRecord.setUpdaterId(0L);
            gradeRecord.setUpdater("");
            gradeRecord.setUpdateTime(LocalDateTime.now());
            gradeRecord.setBizStatus(BizStatusEnum.NORMAL.getCode());
            gradeRecord.setIsDelete(0);
            gradeRecord.setTriggerProjectId(mallCard.getProjectId());

        }
        //endregion

//        GradeRecord gradeRecord_after = gradeRecordRepository.getGradeRecord2(mallCard.getMemberPoolId(), mallCard.getUserId(), calculateTime.plus(1, ChronoUnit.MILLIS));
        FiveTuple<Boolean, String, MemberPoolConfig, List<MemberCardConfig>, List<GradeChangeRuleDeEntity>> loaddPd = calculateMallCardPreDeLoadding(mallCard.getMemberPoolId(), gradeChangeRuleEntityList, gradeChangeRuleDeEntityList);
//        if (!loaddPd.first) {
//            return false;
//        }
        //endregion

        LocalDateTime startTime = calculateTime.toLocalDate().atTime(0, 0, 0);
        int i = 1;
        StringBuffer sb = new StringBuffer();
        StringBuffer sb_bi = new StringBuffer();
        GradeRecord gradeRecord2 = null;
        int sb_i = 0;
        while (true) {
            List<BonusHistoryUser> bonusHistoryUserList = new ArrayList<>();

            //region 加载会员当前内所有的消费积分

            if (i == 1) {
                bonusHistoryUserList = bonusHistoryUserRepository.getDeBackrollBonusHistoryList_MemberPoolId(mallCard.getMemberPoolId(), mallCard.getUserId(), calculateTime, startTime.plusDays(1));
            } else {
                bonusHistoryUserList = bonusHistoryUserRepository.getDeBackrollBonusHistoryList_MemberPoolId(mallCard.getMemberPoolId(), mallCard.getUserId(), startTime, startTime.plusDays(1));

            }

            //endregion

            //region 当存在消费记录的时候

            if (!CollectionUtils.isEmpty(bonusHistoryUserList)) {
                bonusHistoryUserList = bonusHistoryUserList.stream().sorted(Comparator.comparing(BonusHistoryUser::getCalculateTime)).collect(Collectors.toList());
                for (BonusHistoryUser bonusHistoryUser : bonusHistoryUserList) {
                    long myCardTypeAfterId = 0;
                    if (gradeRecord2 != null) {
                        myCardTypeAfterId = gradeRecord2.getCardTypeAfterId();
                    } else if (gradeRecord != null) {
                        myCardTypeAfterId = gradeRecord.getCardTypeAfterId();
                    } else {
                        myCardTypeAfterId = mallCard.getMemberCardConfigId();
                    }
//                    if (myCardTypeAfterId == 0 && gradeRecord_after != null) {
//                        if (gradeRecord_after.getCardTypeBeforeId() != null && gradeRecord_after.getCardTypeBeforeId() != 0) {
//                            myCardTypeAfterId = gradeRecord_after.getCardTypeBeforeId();
//                        } else if (gradeRecord_after.getCardTypeAfterId() != null && gradeRecord_after.getCardTypeAfterId() != 0) {
//                            myCardTypeAfterId = gradeRecord_after.getCardTypeAfterId();
//                        }
//                    }
//                    if (myCardTypeAfterId == 0 && !CollectionUtils.isEmpty(gradeRecordlist)) {
//                        myCardTypeAfterId = gradeRecordlist.get(0).getCardTypeBeforeId();
//                    }
                    //加载所有升级规则
                    //var sortList12 = mallCardUpRule(mallCard.getMemberPoolId(), myCardTypeAfterId);

                    var sortList12 = mallCardUpRule2(mallCard.getMemberPoolId(), myCardTypeAfterId, gradeChangeRuleUPEntityList);


                    GradeRecord gradeRecord3 = null;
                    boolean isUpJs = false;
                    //第三计算时间
                    LocalDateTime thJsTiime = LocalDateTime.now();
                    for (var f : sortList12) {
                        //UpGradeConditionEnum upGradeCondition = UpGradeConditionEnum.getEnum(gradeConditionUPEntity.getUpgradeCondition());
                        List<Integer> myUpgradeConditionList = f.getGradeConditions().stream().map(m -> m.getUpgradeCondition()).distinct().collect(Collectors.toList());
                        //判断升级规则是否只是真的消费
                        if (myUpgradeConditionList.size() == 2 &&
                                myUpgradeConditionList.contains(UpGradeConditionEnum.MONEYGREATER.getCode()) &&
                                myUpgradeConditionList.contains(UpGradeConditionEnum.CONSUMEBONUSGREATER.getCode())) {
                            if (bonusHistoryUser.getBonusAction() == BonusActionEnum.COST.getCode()) {
                                gradeRecord3 = mallCardUpSuper.recalculateMallCardUpBy((gradeRecord2 == null ? gradeRecord : gradeRecord2),
                                        mallCard.getMemberPoolId(), projectId, "", mallCard.getUserId(), f.getCurrentMccId(), f.getPositionMccId(),
                                        f.getRuleId(),
//                                UpGradeTimeConditionEnum.getEnum(f.getGradeConditions().getUpgradeTimeCondition()),
//                                GradeYearConditionEnum.getEnum(f.getGradeConditions().getGradetimeYearCondition()),
//                                UpGradeConditionEnum.getEnum(f.getGradeConditions().getUpgradeCondition()),
//                                f.getGradeConditions().getConditionValue(),
                                        f.getGradeConditions(),
                                        mallCard, bonusHistoryUser.getCalculateTime(), bonusHistoryUser.getCalculateTime());
                                isUpJs = true;
                                thJsTiime = bonusHistoryUser.getCalculateTime();
                                if (gradeRecord3 != null) {
                                    //gradeRecord2 = gradeRecord3;
                                    break;
                                }
                            }
                        } else {
                            gradeRecord3 = mallCardUpSuper.recalculateMallCardUpBy((gradeRecord2 == null ? gradeRecord : gradeRecord2),
                                    mallCard.getMemberPoolId(), projectId, "", mallCard.getUserId(), f.getCurrentMccId(), f.getPositionMccId(),
                                    f.getRuleId(),
//                                UpGradeTimeConditionEnum.getEnum(f.getGradeConditions().getUpgradeTimeCondition()),
//                                GradeYearConditionEnum.getEnum(f.getGradeConditions().getGradetimeYearCondition()),
//                                UpGradeConditionEnum.getEnum(f.getGradeConditions().getUpgradeCondition()),
//                                f.getGradeConditions().getConditionValue(),
                                    f.getGradeConditions(),
                                    mallCard, bonusHistoryUser.getCalculateTime(), bonusHistoryUser.getCalculateTime());
                            isUpJs = true;
                            thJsTiime = bonusHistoryUser.getCalculateTime();
                            if (gradeRecord3 != null) {
                                //gradeRecord2 = gradeRecord3;
                                break;
                            }
                        }
                    }

                    if (isUpJs) {
                        MemberCardConfig upgradeMemberCardConfig = new MemberCardConfig();
                        GetUpgradeRulesDTO upgradeRules = mallCardUpSuper.getUpgradeRules(mallCard.getMemberPoolId(), mallCard.getUserId(), projectId, thJsTiime, myCardTypeAfterId, upgradeMemberCardConfig, isRecalculate);
                        //调用第三方规则，当第三方升级规则存在的时候·    `````````````````````````````````````````````````````
                        if (upgradeRules != null) {
                            //region 调用第三方规则，当第三方升级规则存在的时候
                            //当第三方规则的权重高的时候
                            if (upgradeRules.getWeight() > 0) {
                                //region 当第三方规则的权重高的时候
                                GradeRecord upgradeGradeRecord = mallCardUpSuper.recalculateAddUpGradeRecord(projectId, mallName, 0, upgradeRules.getRemark(), mallCard, upgradeMemberCardConfig, false, null, null, bonusHistoryUser.getCalculateTime());
                                gradeRecord2 = upgradeGradeRecord;
                                gradeRecord2.setRemark("R1:" + gradeRecord2.getRemark());
                                if (gradeRecord2 != null) {

                                    LocalDateTime myCreateTime = gradeRecord2.getCreateTime();
                                    if (gradeRecord2.getEndTime() != null) {
                                        myCreateTime = gradeRecord2.getEndTime();
                                    }

                                    if (!gradeRecord2.getCardTypeAfterId().equals(myCardTypeAfterId)) {
                                        sb_i++;
                                        MemberCardConfig myCardTypeAfterConfig = memberCardConfigMapper.selectById(myCardTypeAfterId);
                                        //sb.append("" + sb_i + ":" + gradeRecord2.getRemark() + "，调整至【" + gradeRecord2.getTitleAfter() + "】，计算时间-" + myCreateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + ";\r\n");
                                        sb.append("" + sb_i + "、动作：升级；规则：" + gradeRecord2.getRemark() + "；结果：" + myCardTypeAfterConfig.getTitle() + "调整至" + gradeRecord2.getTitleAfter() + "；时间：" + myCreateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + "。\r\n");
                                        sb_bi.append("" + sb_i + "、" + gradeRecord2.getRemark() + ";\r\n");
                                    }
                                }
                                //endregion
                            }
                            //当第三方权重和当前规则相同的时候
                            else if (upgradeRules.getWeight() == 0) {
                                //region 当第三方权重和当前规则相同的时候
                                GradeRecord upgradeGradeRecord = mallCardUpSuper.recalculateAddUpGradeRecord(projectId, mallName, 0, upgradeRules.getRemark(), mallCard, upgradeMemberCardConfig, false, null, null, bonusHistoryUser.getCalculateTime());
                                gradeRecord2 = upgradeGradeRecord;
                                gradeRecord2.setRemark("R1:" + gradeRecord2.getRemark());

                                //一天内升级重计算
                                //var gradeRecord3 = mallCardUpSuper.recalculateMallCardUpBy((gradeRecord2 == null ? gradeRecord : gradeRecord2), mallCard.getMemberPoolId(), projectId, "", mallCard.getUserId(), f.getCurrentMccId(), f.getPositionMccId(), f.getRuleId(), UpGradeTimeConditionEnum.getEnum(f.getGradeConditions().getUpgradeTimeCondition()), GradeYearConditionEnum.getEnum(f.getGradeConditions().getGradetimeYearCondition()), UpGradeConditionEnum.getEnum(f.getGradeConditions().getUpgradeCondition()), f.getGradeConditions().getConditionValue(), mallCard, bonusHistoryUser.getBonusTime(), bonusHistoryUser.getCalculateTime());
                                if (gradeRecord3 != null) {
                                    var g3CardTypeId = memberCardConfigMapper.selectById(gradeRecord3.getCardTypeAfterId());
                                    if (g3CardTypeId != null) {
                                        if (g3CardTypeId.getCardLevel() > upgradeMemberCardConfig.getCardLevel()) {
                                            gradeRecord2 = gradeRecord3;
                                        }
                                    }
                                }
                                if (gradeRecord2 != null) {
                                    LocalDateTime myCreateTime = gradeRecord2.getCreateTime();
                                    if (gradeRecord2.getEndTime() != null) {
                                        myCreateTime = gradeRecord2.getEndTime();
                                    }
                                    if (!gradeRecord2.getCardTypeAfterId().equals(myCardTypeAfterId)) {
                                        sb_i++;
                                        MemberCardConfig myCardTypeAfterConfig = memberCardConfigMapper.selectById(myCardTypeAfterId);
                                        //sb.append("" + sb_i + ":" + gradeRecord2.getRemark() + "，调整至【" + gradeRecord2.getTitleAfter() + "】，计算时间-" + myCreateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + ";\r\n");
                                        sb.append("" + sb_i + "、动作：升级；规则：" + gradeRecord2.getRemark() + "；结果：" + myCardTypeAfterConfig.getTitle() + "调整至" + gradeRecord2.getTitleAfter() + "；时间：" + myCreateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + "。\r\n");
                                        sb_bi.append("" + sb_i + "、" + gradeRecord2.getRemark() + ";\r\n");
                                    }
                                }
                                //endregion
                            }
                            //当第三方权重比当前规则权重低的时候
                            else {
                                //region 当第三方权重比当前规则权重低的时候
                                //一天内升级重计算
                                //var gradeRecord3 = mallCardUpSuper.recalculateMallCardUpBy((gradeRecord2 == null ? gradeRecord : gradeRecord2), mallCard.getMemberPoolId(), projectId, "", mallCard.getUserId(), f.getCurrentMccId(), f.getPositionMccId(), f.getRuleId(), UpGradeTimeConditionEnum.getEnum(f.getGradeConditions().getUpgradeTimeCondition()), GradeYearConditionEnum.getEnum(f.getGradeConditions().getGradetimeYearCondition()), UpGradeConditionEnum.getEnum(f.getGradeConditions().getUpgradeCondition()), f.getGradeConditions().getConditionValue(), mallCard, bonusHistoryUser.getBonusTime(), bonusHistoryUser.getCalculateTime());
                                if (gradeRecord3 != null) {
                                    gradeRecord2 = gradeRecord3;
                                    sb_i++;
                                    LocalDateTime myCreateTime = gradeRecord2.getCreateTime();
                                    if (gradeRecord2.getEndTime() != null) {
                                        myCreateTime = gradeRecord2.getEndTime();
                                    }
                                    MemberCardConfig myCardTypeAfterConfig = memberCardConfigMapper.selectById(myCardTypeAfterId);
                                    //sb.append("" + sb_i + ":" + gradeRecord2.getRemark() + "，调整至【" + gradeRecord2.getTitleAfter() + "】，计算时间-" + myCreateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + ";\r\n");
                                    sb.append("" + sb_i + "、动作：升级；规则：" + gradeRecord2.getRemark() + "；结果：" + myCardTypeAfterConfig.getTitle() + "调整至" + gradeRecord2.getTitleAfter() + "；时间：" + myCreateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + "。\r\n");
                                    sb_bi.append("" + sb_i + "、" + gradeRecord2.getRemark() + ";\r\n");
                                }
                                //endregion
                            }
                            //endregion
                        } else {
                            if (gradeRecord3 != null) {
                                gradeRecord2 = gradeRecord3;
                                sb_i++;
                                LocalDateTime myCreateTime = gradeRecord2.getCreateTime();
                                if (gradeRecord2.getEndTime() != null) {
                                    myCreateTime = gradeRecord2.getEndTime();
                                }
                                MemberCardConfig myCardTypeAfterConfig = memberCardConfigMapper.selectById(myCardTypeAfterId);
                                //sb.append("" + sb_i + ":" + gradeRecord2.getRemark() + "，调整至【" + gradeRecord2.getTitleAfter() + "】，计算时间-" + myCreateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + ";\r\n");
                                sb.append("" + sb_i + "、动作：升级；规则：" + gradeRecord2.getRemark() + "；结果：" + myCardTypeAfterConfig.getTitle() + "调整至" + gradeRecord2.getTitleAfter() + "；时间：" + myCreateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + "。\r\n");
                                sb_bi.append("" + sb_i + "、" + gradeRecord2.getRemark() + ";\r\n");
                            }
                        }

                    } else {
                        if (gradeRecord3 != null) {
                            gradeRecord2 = gradeRecord3;
                            sb_i++;
                            LocalDateTime myCreateTime = gradeRecord2.getCreateTime();
                            if (gradeRecord2.getEndTime() != null) {
                                myCreateTime = gradeRecord2.getEndTime();
                            }
                            MemberCardConfig myCardTypeAfterConfig = memberCardConfigMapper.selectById(myCardTypeAfterId);
                            //sb.append("" + sb_i + ":" + gradeRecord2.getRemark() + "，调整至【" + gradeRecord2.getTitleAfter() + "】，计算时间-" + myCreateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + ";\r\n");
                            sb.append("" + sb_i + "、动作：升级；规则：" + gradeRecord2.getRemark() + "；结果：" + myCardTypeAfterConfig.getTitle() + "调整至" + gradeRecord2.getTitleAfter() + "；时间：" + myCreateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + "。\r\n");
                            sb_bi.append("" + sb_i + "、" + gradeRecord2.getRemark() + ";\r\n");
                        }
                    }
                }
            }

            //endregion

            if (gradeRecord2 != null) {
                mallCard.setMemberCardConfigId(gradeRecord2.getCardTypeAfterId());
                mallCard.setCardTitle(gradeRecord2.getTitleAfter());
            } else {
                if (gradeRecord != null) {
                    mallCard.setMemberCardConfigId(gradeRecord.getCardTypeAfterId());
                    mallCard.setCardTitle(gradeRecord.getTitleAfter());
                }
//                else if (gradeRecord_after != null) {
//                    if (gradeRecord_after.getCardTypeBeforeId() != null && gradeRecord_after.getCardTypeBeforeId() != 0) {
//                        mallCard.setMemberCardConfigId(gradeRecord_after.getCardTypeBeforeId());
//                        mallCard.setCardTitle(gradeRecord_after.getTitleBefore());
//                    } else if (gradeRecord_after.getCardTypeAfterId() != null && gradeRecord_after.getCardTypeAfterId() != 0) {
//                        mallCard.setMemberCardConfigId(gradeRecord_after.getCardTypeAfterId());
//                        mallCard.setCardTitle(gradeRecord_after.getTitleAfter());
//                    }
//
//                }
//                else {
//                    mallCard.setMemberCardConfigId(gradeRecordlist.get(0).getCardTypeBeforeId());
//                    mallCard.setCardTitle(gradeRecordlist.get(0).getTitleAfter());
//                }
            }
            if (loaddPd.first && loaddPd.third != null && loaddPd.third.getIsAutoUpgrade() == 1) {

                //降级预计算
                var preDe = mallCardMallCardPreDe(mallCard, loaddPd.third, loaddPd.four.stream().collect(Collectors.toMap(p -> p.getId(), p -> p, (p1, p2) -> p1)), loaddPd.five, startTime, false, (gradeRecord2 == null ? gradeRecord : gradeRecord2));

                if (preDe != null) {
                    if (preDe.getRunTime().isBefore(LocalDateTime.now()) && !preDe.getRunTime().isAfter(startTime.plusDays(1))) {

                        //region gradeRecord2赋值

                        gradeRecord2 = new GradeRecord();
                        gradeRecord2.setMemberPoolId(preDe.getMemberPoolId());
                        gradeRecord2.setUserId(preDe.getUserId());
                        gradeRecord2.setEndTime(preDe.getEndTime());
                        gradeRecord2.setCardNo(mallCard.getCardNo());
                        gradeRecord2.setCardTypeAfterId((preDe.getIsDe() == 1 ? preDe.getCardTypeAfterId() : preDe.getCardTypeBeforeId()));
                        gradeRecord2.setCardTypeBeforeId(preDe.getCardTypeBeforeId());
                        gradeRecord2.setTitleAfter(preDe.getIsDe() == 1 ? preDe.getTitleAfter() : preDe.getTitleBefore());
                        gradeRecord2.setBonus(BigDecimal.valueOf(0));
                        gradeRecord2.setConsumeBonusId((long) 0);
                        gradeRecord2.setTitleBefore(preDe.getTitleBefore());
                        gradeRecord2.setBizStatus(BizStatusEnum.NORMAL.getCode());
                        gradeRecord2.setGradeChangeType(GradeChangeTypeEnum.AUTO_GRADE.getCode());
                        gradeRecord2.setGradeChangeRuleId(preDe.getGradeChangeRuleId());
                        gradeRecord2.setCreateTime(preDe.getRunTime());
                        gradeRecord2.setGradeType(preDe.getIsDe() == 1 ? GradeTypeEnum.DEGRADE.getCode() : GradeTypeEnum.GRADING.getCode());
                        gradeRecord2.setIsCreateCard(0);
                        gradeRecord2.setGroupId(preDe.getGroupId());
                        gradeRecord2.setIsHandAdjustment(0);
                        gradeRecord2.setIsInvalid(0);
                        gradeRecord2.setIsRecalculateCreate(0);
                        gradeRecord2.setMemberId(mallCard.getId());
                        gradeRecord2.setProjectId(preDe.getProjectId());
                        gradeRecord2.setMobile(preDe.getMobile());
                        gradeRecord2.setStartTime(preDe.getStartTime());
                        //gradeRecord2.setRemark(preDe.getIsDe() == 1 ? preDe.getBizRemark() : "保级");
                        gradeRecord2.setRemark(preDe.getBizRemark());
                        gradeRecord2.setUpdateTime(LocalDateTime.now());


                        //endregion

                        if (preDe.getIsDe() == 1 && loaddPd.third.getIsGradeWhiteList() == 1) {
                            var memberGradeWhiteLisst = gradeWhiteListRepository.getOneGradeWhiteList(mallCard.getMemberPoolId(), mallCard.getUserId());
                            if (memberGradeWhiteLisst != null) {
                                gradeRecord2.setRemark("降级白名单保级");
                                gradeRecord2.setGradeType(GradeTypeEnum.GRADING.getCode());
                                gradeRecord2.setCardTypeAfterId(preDe.getCardTypeBeforeId());
                                gradeRecord2.setTitleAfter(preDe.getTitleBefore());
                            }
                        }

                        sb_i++;
                        LocalDateTime myCreateTime = gradeRecord2.getCreateTime();
                        if (gradeRecord2.getEndTime() != null) {
                            myCreateTime = gradeRecord2.getEndTime();
                        }
                        //sb.append("" + sb_i + ":" + gradeRecord2.getRemark() + "，调整至【" + gradeRecord2.getTitleAfter() + "】， 计算时间-" + myCreateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + ";\r\n");
                        sb.append("" + sb_i + "、动作：" + (preDe.getIsDe().equals(1) ? "降级" : "保级") + "；规则：" + gradeRecord2.getRemark() + "；结果：" + gradeRecord2.getTitleBefore() + "调整至" + gradeRecord2.getTitleAfter() + "；时间：" + myCreateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + "。\r\n");
                        sb_bi.append("" + sb_i + "、" + gradeRecord2.getRemark() + ";\r\n");
                    }
                }
            }
            i++;

            startTime = startTime.plusDays(1);
            if (startTime.isAfter(LocalDateTime.now().toLocalDate().atTime(0, 0, 0))) {
                break;
            }
        }

        if (gradeRecord2 != null) {
            var mallCard2 = memberRepository.getById(mallCard.getId());
            var memberConfig2 = memberCardConfigRepository.getById(mallCard2.getMemberCardConfigId());
            MemberCardConfig memberConfigAfter = memberCardConfigRepository.getById(gradeRecord2.getCardTypeAfterId());
            if (memberConfig2 != null && memberConfigAfter != null) {
                if (isReturnBonus) {
                    gradeRecord2.setCardTypeBeforeId(memberConfig2.getId());
                    gradeRecord2.setTitleBefore(memberConfig2.getTitle());
                    gradeRecord2.setRemark("退货退积分重算，\r\n" + sb.toString());
                    gradeRecord2.setGradeType(GradeTypeEnum.UPGRADE.getCode());
                    if (memberConfig2.getCardLevel() < memberConfigAfter.getCardLevel()) {
                        gradeRecord2.setGradeType(GradeTypeEnum.UPGRADE.getCode());
                        gradeRecordRepository.updateMallCardIsInvalid(mallCard2.getMemberPoolId(), mallCard2.getUserId(), calculateTime.plus(1, ChronoUnit.MILLIS));
                        mallCardUpSuper.addUpGradeRecord(projectId, "", (gradeRecord2.getGradeChangeRuleId() == null ? 0 : gradeRecord2.getGradeChangeRuleId()), gradeRecord2.getRemark(), MemberMapping.INSTANCE.toMemberEntity(mallCard2), memberConfigAfter, false, null, null, triggerMallID, gradeRecord2.getEndTime(), true, "退货退积分重算;\r\n" + sb_bi.toString(), strRefId, businessType, businessName);

                    } else if (memberConfig2.getCardLevel() > memberConfigAfter.getCardLevel()) {
                        gradeRecord2.setGradeType(GradeTypeEnum.DEGRADE.getCode());
                        gradeRecordRepository.updateMallCardIsInvalid(mallCard2.getMemberPoolId(), mallCard2.getUserId(), calculateTime.plus(1, ChronoUnit.MILLIS));
                        mallCardDeSuper.addDeGradeRecord(0L, gradeRecord2.getRemark(), MemberMapping.INSTANCE.toMemberEntity(mallCard2), memberConfigAfter, projectId, "", null, gradeRecord2.getEndTime(), triggerMallID, true, "退货退积分重算;\r\n" + sb_bi.toString(), businessType, businessName);

                    } else {
                        gradeRecordRepository.updateMallCardIsInvalid(mallCard2.getMemberPoolId(), mallCard2.getUserId(), calculateTime.plus(1, ChronoUnit.MILLIS));
                        //当不升不降级的时候需要更改最后一条的计算时间
                        if (gradeRecord2.getGradeType() == GradeTypeEnum.DEGRADE.getCode() || gradeRecord2.getGradeType() == GradeTypeEnum.GRADING.getCode()) {
                            gradeRecord2.setEndTime(gradeRecord2.getEndTime().plus(1, ChronoUnit.MILLIS));
                            gradeRecordRepository.updateGradeRecordEndTime_DGRADING(gradeRecord2.getMemberPoolId(), gradeRecord2.getUserId(), gradeRecord2.getEndTime());
                        } else {
                            gradeRecordRepository.updateGradeRecordEndTime(gradeRecord2.getMemberPoolId(), gradeRecord2.getUserId(), gradeRecord2.getEndTime());
                        }
                    }
                } else {
                    if (memberConfig2.getCardLevel() < memberConfigAfter.getCardLevel()) {
                        gradeRecord2.setCardTypeBeforeId(memberConfig2.getId());
                        gradeRecord2.setTitleBefore(memberConfig2.getTitle());
                        gradeRecord2.setRemark("补录重算，\r\n" + sb.toString());
                        gradeRecord2.setGradeType(GradeTypeEnum.UPGRADE.getCode());
                        gradeRecord2.setGradeChangeType(GradeChangeTypeEnum.AUTO_GRADE.getCode());

                        //await mallCardRepo.FindOneAndUpdateAsync(f => f.ID == mallCard.ID, MallCardRepo.Update.Set(s => s.CardTypeID , memberConfigAfter.ID)
                        //    .Set(s => s.CardTitle, memberConfigAfter.Title).Set(s => s.UpdateTime, DateTime.Now));
                        //await gradeRecordRepo.InsertAsync(gradeRecord2);
                        gradeRecordRepository.updateMallCardIsInvalid(mallCard2.getMemberPoolId(), mallCard2.getUserId(), calculateTime.plus(1, ChronoUnit.MILLIS));
                        mallCardUpSuper.addUpGradeRecord(projectId, "", (gradeRecord2.getGradeChangeRuleId() == null ? 0 : gradeRecord2.getGradeChangeRuleId()), gradeRecord2.getRemark(), MemberMapping.INSTANCE.toMemberEntity(mallCard2), memberConfigAfter, false, null, null, triggerMallID, gradeRecord2.getEndTime(), true, "升降级重算;\r\n" + sb_bi.toString(), strRefId, businessType, businessName);
                    } else if (memberConfig2.getCardLevel() > memberConfigAfter.getCardLevel()) {

                    } else {
                        gradeRecordRepository.updateMallCardIsInvalid(mallCard2.getMemberPoolId(), mallCard2.getUserId(), calculateTime.plus(1, ChronoUnit.MILLIS));
                        //当不升不降级的时候需要更改最后一条的计算时间
                        if (gradeRecord2.getGradeType() == GradeTypeEnum.DEGRADE.getCode() || gradeRecord2.getGradeType() == GradeTypeEnum.GRADING.getCode()) {
                            gradeRecord2.setEndTime(gradeRecord2.getEndTime().plus(1, ChronoUnit.MILLIS));
                            gradeRecordRepository.updateGradeRecordEndTime_DGRADING(gradeRecord2.getMemberPoolId(), gradeRecord2.getUserId(), gradeRecord2.getEndTime());
                        } else {
                            gradeRecordRepository.updateGradeRecordEndTime(gradeRecord2.getMemberPoolId(), gradeRecord2.getUserId(), gradeRecord2.getEndTime());
                        }
                    }
                }

            }
        } else {
            if (isReturnBonus) {
                var mallCard2 = memberRepository.getById(mallCard.getId());
                var memberConfig2 = memberCardConfigRepository.getById(mallCard2.getMemberCardConfigId());
                LocalDateTime myEndTime = null;
                MemberCardConfig memberConfigAfter = null;
                if (gradeRecord != null) {
                    memberConfigAfter = memberCardConfigRepository.getById(gradeRecord.getCardTypeAfterId()); //await memberCardConfigRepo.GetAsync(g => g.ID == gradeRecord.CardTypeAfterID);
                    myEndTime = gradeRecord.getEndTime() == null ? gradeRecord.getCreateTime() : gradeRecord.getEndTime(); //(gradeRecord.EndTime ?? gradeRecord.CreateTime);
                }
//                else {
//                    var gradeRecordAfter = gradeRecordRepository.getGradeRecord2(mallCard.getMemberPoolId(), mallCard.getUserId(), calculateTime.plus(1, ChronoUnit.MILLIS));
//                    if (gradeRecordAfter != null) {
//                        if (gradeRecordAfter.getCardTypeBeforeId() != null && gradeRecordAfter.getCardTypeBeforeId() != 0) {
//                            memberConfigAfter = memberCardConfigRepository.getById(gradeRecordAfter.getCardTypeBeforeId()); // await memberCardConfigRepo.GetAsync(g => g.ID == gradeRecordAfter.CardTypeBeforeID);
//                            if (gradeRecordAfter.getStartTime() != null) {
//                                myEndTime = gradeRecordAfter.getStartTime();
//                            } else {
//                                myEndTime = mallCard2.getCreateTime();
//
//                            }
//                        } else if (gradeRecordAfter.getCardTypeAfterId() != null && gradeRecordAfter.getCardTypeAfterId() != 0) {
//                            memberConfigAfter = memberCardConfigRepository.getById(gradeRecordAfter.getCardTypeAfterId()); // await memberCardConfigRepo.GetAsync(g => g.ID == gradeRecordAfter.CardTypeBeforeID);
//                            if (gradeRecordAfter.getStartTime() != null) {
//                                myEndTime = gradeRecordAfter.getStartTime();
//                            } else {
//                                myEndTime = mallCard2.getCreateTime();
//
//                            }
//                        }
//
//                    }
//                }

                if (memberConfig2 != null && memberConfigAfter != null) {
                    if (memberConfig2.getCardLevel() < memberConfigAfter.getCardLevel()) {
                        gradeRecordRepository.updateMallCardIsInvalid(mallCard2.getMemberPoolId(), mallCard2.getUserId(), calculateTime.plus(1, ChronoUnit.MILLIS));
                        mallCardUpSuper.addUpGradeRecord(projectId, "", 0, "退货退积分重算，\r\n" + sb.toString(), MemberMapping.INSTANCE.toMemberEntity(mallCard2), memberConfigAfter, false, null, null, triggerMallID, myEndTime, true, "退货退积分重算;\r\n" + sb_bi.toString(), strRefId, businessType, businessName);
                    } else if (memberConfig2.getCardLevel() > memberConfigAfter.getCardLevel()) {
                        gradeRecordRepository.updateMallCardIsInvalid(mallCard2.getMemberPoolId(), mallCard2.getUserId(), calculateTime.plus(1, ChronoUnit.MILLIS));
                        mallCardDeSuper.addDeGradeRecord(0, "退货退积分重算，\r\n" + sb.toString(), MemberMapping.INSTANCE.toMemberEntity(mallCard2), memberConfigAfter, projectId, "", null, myEndTime, triggerMallID, true, "退货退积分重算;\r\n" + sb_bi.toString(), businessType, businessName);
                    }
                }
            }
        }

        return true;
    }

    //endregion

    //region 查询所有的升级规则

    public List<GradeChangeRuleUPEntity> mallCardUpRule2(long memberPoolId, long cardTypeId, List<GradeChangeRuleUPEntity> up) {
        List<GradeChangeRuleUPEntity> sortList = new ArrayList<>();
        Map<Long, Integer> memberCardConfigDegree = new LinkedHashMap<>();
        if (CollectionUtils.isEmpty(memberCardConfigDegree)) {
            var list = memberCardConfigRepository.getMemberCardConfigList(memberPoolId);
            if (!CollectionUtils.isEmpty(list)) {
                memberCardConfigDegree = list.stream().collect(Collectors.toMap(p -> p.getId(), p -> p.getCardLevel(), (p1, p2) -> p1));
            }
        }
        var mallcardsetting = memberPoolConfigRepository.selectByMemberPoolId(memberPoolId);
        if (mallcardsetting == null || mallcardsetting.getBizStatus() != BizStatusEnum.NORMAL.getCode() || mallcardsetting.getIsAutoUpgrade() != 1) {
            return new ArrayList<>();
        }
        sortList = up.stream().filter(f -> (f.getCurrentMccId().equals(cardTypeId) || f.getCurrentMccId() == -1)).collect(Collectors.toList());
        if (!CollectionUtils.isEmpty(sortList)) {
            for (var gr : sortList) {
                int currentcardlevel = memberCardConfigDegree.getOrDefault(gr.getCurrentMccId(), 0);
                int positioncardlevel = memberCardConfigDegree.getOrDefault(gr.getPositionMccId(), 0);
                gr.setCurrentCardLevel(currentcardlevel);
                gr.setPositionCardLevel(positioncardlevel);
            }
        }
        //优先计算目标等级高的规则
        sortList = sortList.stream().sorted(Comparator.comparing(GradeChangeRuleUPEntity::getPositionCardLevel).reversed()).collect(Collectors.toList());

        List<GradeChangeRuleUPEntity> sortListRun = new ArrayList<>();

        //region 加载会员匹配的升级规则
        for (var s : sortList) {
            if (!memberCardConfigDegree.containsKey(cardTypeId)) {
                continue;
            }
            if (memberCardConfigDegree.getOrDefault(cardTypeId, 0) >= s.getPositionCardLevel()) {
                continue;
            }
            sortListRun.add(s);
        }
        //endregion
        return sortListRun;
    }

    /**
     * 查询所有的升级规则
     *
     * @param memberPoolId
     * @param cardTypeId
     * @return
     */
    public List<GradeChangeRuleUPEntity> mallCardUpRule(long memberPoolId, long cardTypeId) {
        List<GradeChangeRuleUPEntity> sortList = new ArrayList<>();
        Map<Long, Integer> memberCardConfigDegree = new LinkedHashMap<>();
        if (CollectionUtils.isEmpty(memberCardConfigDegree)) {
            var list = memberCardConfigRepository.getMemberCardConfigList(memberPoolId);
            if (!CollectionUtils.isEmpty(list)) {
                memberCardConfigDegree = list.stream().collect(Collectors.toMap(p -> p.getId(), p -> p.getCardLevel(), (p1, p2) -> p1));
            }
        }

        //region 判断是否开启了升降级
        //判断是否开启了升降级

        var mallcardsetting = memberPoolConfigRepository.selectByMemberPoolId(memberPoolId);
        if (mallcardsetting == null || mallcardsetting.getBizStatus() != BizStatusEnum.NORMAL.getCode() || mallcardsetting.getIsAutoUpgrade() != 1) {
            return new ArrayList<>();
        }
        //endregion


        //读取升级规则
        List<GradeChangeRuleEntity> gradechangerulelist = gradeChangeRuleMapper.selectByBusinessPoolId(memberPoolId);
        gradechangerulelist = gradechangerulelist.stream().filter(f -> f.getGradeType() == GradeTypeEnum.UPGRADE.getCode() && (f.getCurrentMccId().equals(cardTypeId) || f.getCurrentMccId() == -1)).collect(Collectors.toList());


        //region sortList(赋值)
        if (!CollectionUtils.isEmpty(gradechangerulelist)) {
            for (var gr : gradechangerulelist) {
                int currentcardlevel = memberCardConfigDegree.getOrDefault(gr.getCurrentMccId(), 0);
                int positioncardlevel = memberCardConfigDegree.getOrDefault(gr.getPositionMccId(), 0);
                if (!CollectionUtils.isEmpty(gr.getGradeConditions())) {

                    if (gr.getConditionType() == 2 && gr.getGradeConditions().size() > 1) {
                        List<GradeConditionUPEntity> gradeConditions = new ArrayList<>();
                        GradeChangeRuleUPEntity sortItem = new GradeChangeRuleUPEntity();

                        for (var gc : gr.getGradeConditions()) {
                            List<GradeConditionShop> gradeConditionShops = gradeConditionShopRepository.GetGradeConditionShopList(gc.getId());
                            sortItem.setRuleId(gr.getId());
                            sortItem.setCurrentMccId(gr.getCurrentMccId());
                            sortItem.setPositionMccId(gr.getPositionMccId());
                            sortItem.setCurrentCardLevel(currentcardlevel);
                            sortItem.setPositionCardLevel(positioncardlevel);
                            //sortItem.setGradeConditions(gc);
                            List<Long> shopIds = new ArrayList<>();
                            List<Long> noshopIds = new ArrayList<>();
                            List<Long> projectIds = new ArrayList<>();
                            List<Long> notProjectIds = new ArrayList<>();
                            if (!CollectionUtils.isEmpty(gradeConditionShops)) {
                                shopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                                noshopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                                projectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
                                notProjectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
                            }
                            //sortItem.setShopIds(shopIds);
                            var myGc = GradeConditionMapping.INSTANCE.toGradeConditionUPEntity(gc);
                            myGc.setShopIds(shopIds);
                            myGc.setNotShopIds(noshopIds);
                            myGc.setProjectIds(projectIds);
                            myGc.setNotProjectIds(notProjectIds);
                            gradeConditions.add(myGc);
                        }
                        sortItem.setGradeConditions(gradeConditions);
                        sortList.add(sortItem);
                    } else {
                        for (var gc : gr.getGradeConditions()) {
                            List<GradeConditionUPEntity> gradeConditions = new ArrayList<>();
                            GradeChangeRuleUPEntity sortItem = new GradeChangeRuleUPEntity();
                            List<GradeConditionShop> gradeConditionShops = gradeConditionShopRepository.GetGradeConditionShopList(gc.getId());
                            sortItem.setRuleId(gr.getId());
                            sortItem.setCurrentMccId(gr.getCurrentMccId());
                            sortItem.setPositionMccId(gr.getPositionMccId());
                            sortItem.setCurrentCardLevel(currentcardlevel);
                            sortItem.setPositionCardLevel(positioncardlevel);
                            //sortItem.setGradeConditions(gc);
                            List<Long> shopIds = new ArrayList<>();
                            List<Long> noshopIds = new ArrayList<>();
                            List<Long> projectIds = new ArrayList<>();
                            List<Long> notProjectIds = new ArrayList<>();
                            if (!CollectionUtils.isEmpty(gradeConditionShops)) {
                                shopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                                noshopIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() > 0 && f.getProjectId().longValue() == 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getShopId()).distinct().collect(Collectors.toList());
                                projectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 1).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
                                notProjectIds = gradeConditionShops.stream().filter(f -> f.getShopId().longValue() == 0 && f.getProjectId().longValue() > 0 && f.getStatisticsType().intValue() == 2).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
                            }
                            //sortItem.setShopIds(shopIds);
                            var myGc = GradeConditionMapping.INSTANCE.toGradeConditionUPEntity(gc);
                            myGc.setShopIds(shopIds);
                            myGc.setNotShopIds(noshopIds);
                            myGc.setProjectIds(projectIds);
                            myGc.setNotProjectIds(notProjectIds);
                            gradeConditions.add(myGc);
                            sortItem.setGradeConditions(gradeConditions);
                            sortList.add(sortItem);
                        }
                    }


                }
            }
        }
        //endregion

        //优先计算目标等级高的规则
        sortList = sortList.stream().sorted(Comparator.comparing(GradeChangeRuleUPEntity::getPositionCardLevel).reversed()).collect(Collectors.toList());

        List<GradeChangeRuleUPEntity> sortListRun = new ArrayList<>();

        //region 加载会员匹配的升级规则
        for (var s : sortList) {
            if (!memberCardConfigDegree.containsKey(cardTypeId)) {
                continue;
            }
            if (memberCardConfigDegree.getOrDefault(cardTypeId, 0) >= s.getPositionCardLevel()) {
                continue;
            }
            sortListRun.add(s);
        }
        //endregion
        return sortListRun;
    }
    //endregion
}