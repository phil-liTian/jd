package com.jd.mallcoo.crm.business.bonus.order.center.tactics;

import com.jd.mallcoo.crm.business.bonus.order.center.AbstractBonusOrderTacticSuper;
import com.jd.mallcoo.crm.domain.MemberEntity;
import com.jd.mallcoo.crm.enums.ActivityClearTimeTypeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BonusOrderTaskTypeEnum;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.pojo.json.BonusActivityRuleInfo;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.temporal.ChronoUnit;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 积分订单化，积分使用
 */
@Service
public class BonusUseTac extends AbstractBonusOrderTacticSuper {
    @Resource
    private BonusUseTac bonusUseTac;

    //region handling 积分使用测量
    @Override
    public BizResult handling(BonusOrderTask obj, long myHistoryMaxBonusHistoryUserId, List<BonusClearRule> listbonusClearRule) {
        BizResult res = new BizResult();

        //region 参数判断

        if (obj.getBonusTime() == null || obj.getCalculateTime() == null) {
            res.setBizCode(-1);
            res.setMsg("参数错误，对应的类型错误");
            return res;
        }

        if (obj.getBonus().compareTo(new BigDecimal("0")) == 0) {
            res.setBizCode(0);
            res.setMsg("积分值为0");
            return res;
        }

//        var mallCard = memberRepository.getMemberId(obj.getMemberId(), obj.getBonusPoolId(), obj.getUserId(), obj.getCardNo()); //await _MallCardRepository.GetAsync(g => g.ID == obj.MallCardID);
//        if (mallCard == null) {
//            res.setBizCode(-20);
//            res.setMsg("会员未查到");
//            bonusOrderTaskRepository.deleteById(obj.getId());
//            return res;
//        }
        //endregion

        obj.setBonus(obj.getBonus().abs());
        LocalDateTime currentTime = LocalDateTime.now(); //当前时间
        //查询历史数据的最大ID
        //long myHistoryMaxBonusHistoryUserId = bonusOrderLockBusiness.historyMaxBonusHistoryUserId(obj.getGroupId(), obj.getBonusPoolId());

        if (BonusOrderTaskTypeEnum.getEnum(obj.getTaskType()) == BonusOrderTaskTypeEnum.BONUSUSE || obj.getBonusHistoryUserId() <= myHistoryMaxBonusHistoryUserId || obj.getIsUserBackroll() == 1) {
            basicBonusUse(obj, myHistoryMaxBonusHistoryUserId, currentTime, listbonusClearRule);
        } else if (BonusOrderTaskTypeEnum.getEnum(obj.getTaskType()) == BonusOrderTaskTypeEnum.BASICBONUSCLEAR) {
            bonusUseTac.basicBonusClear(obj, currentTime);
        } else if (BonusOrderTaskTypeEnum.getEnum(obj.getTaskType()) == BonusOrderTaskTypeEnum.ACTIVITYBONUSCLEAR) {
            bonusUseTac.activityBonusClear(obj, currentTime);
        }
        if (obj.getId() != null) {
            if (obj.getId() != 0) {
                bonusOrderTaskRepository.deleteById(obj.getId());
            }
        }

        return res;
    }
    //endregion

    //region 普通使用积分

    /**
     * 普通使用积分
     *
     * @param obj
     * @param myHistoryMaxBonusHistoryUserId
     * @param currentTime
     */
    //private void basicBonusUse(BonusOrderTask obj, long myHistoryMaxBonusHistoryUserId, MemberEntity mallCard, LocalDateTime currentTime) {
    private void basicBonusUse(BonusOrderTask obj, long myHistoryMaxBonusHistoryUserId, LocalDateTime currentTime, List<BonusClearRule> listbonusClearRule) {
        //List<BonusClearRule> listbonusClearRule = bonusClearRuleRepository.getListAsync(obj.getBonusPoolId(), LocalDateTime.now());
        List<Project> malllist = projectRepository.getProjectList(obj.getBonusPoolId());

        //加载当前用户所有的基础清零积分
        List<ProjectExpireBonus> listSubGroupMallExpireBonus = new ArrayList<>();

        //是否清零计划更改（根据修改 version 判断）
        Boolean isUpdateBonusClearRule = false;

        //region 加载当前用户所有的基础清零积分
        var isBonusClearUpdateTas = bonusOrderLockBusiness.isBonusClearUpdateTas(obj.getBonusPoolId());
        if (isBonusClearUpdateTas) {
//            List<MemberEntity> bonusPoolMembersList = memberRepository.getBonusPoolMembers(obj.getBonusPoolId(), obj.getUserId());
//            if (!CollectionUtils.isEmpty(bonusPoolMembersList)) {
//                for (MemberEntity memberEntity1 : bonusPoolMembersList) {

            var isMallExpireBonusObj = bonusOrderBusiness.isMallExpireBonus(obj.getBonusPoolId(), obj.getUserId(), listbonusClearRule, null);
            isUpdateBonusClearRule = isMallExpireBonusObj.first;
            var mallExpireBonusClearList = isMallExpireBonusObj.second;

            for (ProjectExpireBonus mallExpireBonuse : mallExpireBonusClearList) {
                //if (mallExpireBonuse.SurplusBonus <= 0)
                if (mallExpireBonuse.getSurplusBonus().compareTo(new BigDecimal("0")) == -1 || mallExpireBonuse.getSurplusBonus().compareTo(new BigDecimal("0")) == 0) {
                    projectExpireBonusRepository.logDeleteOne(mallExpireBonuse.getId());
                } else {
                    listSubGroupMallExpireBonus.add(mallExpireBonuse);
                }
            }
//            for (var mall : malllist) {
//                var isMallExpireBonusObj = bonusOrderBusiness.isMallExpireBonus(mall.getBonusPoolId(),  obj.getUserId(), listbonusClearRule, null);
//                isUpdateBonusClearRule = isMallExpireBonusObj.first;
//                if (isUpdateBonusClearRule) {
//                    break;
//                }
//                var mallExpireBonusList = isMallExpireBonusObj.second;
////                if (mallExpireBonusList == null || mallExpireBonusList.size() == 0) {
////                    var userMallBonus = bonusHistoryUserRepository.getCount(mall.getId(), obj.getUserId(), obj.getBonusHistoryUserId(), myHistoryMaxBonusHistoryUserId);
////                    if (userMallBonus != null && userMallBonus > 0) {
////                        mallExpireBonusList = bonusOrderBusiness.recalculateMallExpireBonus(mall, mallCard, obj.getCreateTime(), listbonusClearRule, (obj.getBonusHistoryUserId() > myHistoryMaxBonusHistoryUserId ? obj.getBonusHistoryUserId() : myHistoryMaxBonusHistoryUserId), myHistoryMaxBonusHistoryUserId);
////                    } else {
////                        mallExpireBonusList = new ArrayList<>();
////                    }
////                }
//                for (var mallExpireBonuse : mallExpireBonusList) {
//                    if (mallExpireBonuse.getId() == null || mallExpireBonuse.getId() == 0) {
//                        //mallExpireBonuse.getSurplusBonus()>0
//                        if (mallExpireBonuse.getSurplusBonus().compareTo(new BigDecimal("0")) == 1) {
//                            projectExpireBonusRepository.insertUpdate(mallExpireBonuse);
//                            listSubGroupMallExpireBonus.add(mallExpireBonuse);
//                        }
//                    } else {
//                        //if (mallExpireBonuse.SurplusBonus <= 0)
//                        if (mallExpireBonuse.getSurplusBonus().compareTo(new BigDecimal("0")) == -1 || mallExpireBonuse.getSurplusBonus().compareTo(new BigDecimal("0")) == 0) {
//                            projectExpireBonusRepository.logDeleteOne(mallExpireBonuse.getId());
//                        } else {
//                            listSubGroupMallExpireBonus.add(mallExpireBonuse);
//                        }
//                    }
//                }
//            }
//                    if (isUpdateBonusClearRule) {
//                        break;
//                    }
//                }
//            }
        } else {
            var mallExpireBonusClearList = projectExpireBonusRepository.getBonusPoolIdMemberIdList(obj.getBonusPoolId(), obj.getUserId(), null);
            for (ProjectExpireBonus mallExpireBonuse : mallExpireBonusClearList) {
                //if (mallExpireBonuse.SurplusBonus <= 0)
                if (mallExpireBonuse.getSurplusBonus().compareTo(new BigDecimal("0")) == -1 || mallExpireBonuse.getSurplusBonus().compareTo(new BigDecimal("0")) == 0) {
                    projectExpireBonusRepository.logDeleteOne(mallExpireBonuse.getId());
                } else {
                    listSubGroupMallExpireBonus.add(mallExpireBonuse);
                }
            }
        }
        //endregion
        //是否清零计划更改（根据修改 version 判断）
        if (isUpdateBonusClearRule) {
            bonusUseTac.saveBonusOrderUserBackroll(obj);
            return;
        }

        //listSubGroupMallExpireBonus.stream().sorted(Comparator.comparing(l -> l.getExpireTime(),Comparator.nullsLast(), Comparator.nullsLast(Date::compareTo))).collect(Collectors.toList());

        List<ProjectExpireBonus> listOrderSubGroupMallExpireBonus = listSubGroupMallExpireBonus.stream().sorted(Comparator.comparing((ProjectExpireBonus p) -> p.getExpireTime(), Comparator.nullsLast(LocalDateTime::compareTo)).thenComparing(p -> p.getCreateTime())).collect(Collectors.toList());
        Map<Long, ActiveProduceBonus> dicActiveProduceBonus = new LinkedHashMap<>();
        //记录使用的积分清零表
        List<ProjectExpireBonus> updatedeletExpireBonusesList = new ArrayList<>();
        //计算所有能扣除的积分
        BigDecimal additiveTotal = new BigDecimal("0");

        //记录使用的基础积分
        List<ProjectExpireBonus> listProjectUserUse = new ArrayList<>();

        //记录订单表（活动积分）
        Map<Long, ActiveProduceBonus> dicActiveOrderOrder = new LinkedHashMap<>();
        Map<String, List<ProjectExpireBonus>> dicOrderSubGroupMallExpireBonus = toDicMallExpireBonus(listOrderSubGroupMallExpireBonus);
        BonusHistoryUser parentBonusHistory = null;

        Boolean isReturnBonus = false;

        //region 判断是积分回滚还是正常使用

        if (obj.getIsReturnBonus() == 1) {
            if (obj.getReturnBonusHistoryUserId() != 0) {
                parentBonusHistory = bonusHistoryUserRepository.getById(obj.getReturnBonusHistoryUserId()); //await _BonusHistoryUserRepository.GetAsync(g => g.ID == obj.ReturnBonusHistoryUserID && g.SubGroupID == obj.SubGroupID);
                if (parentBonusHistory != null) {
                    //parentBonusHistory.getBonus()>0
                    if (parentBonusHistory.getBonus().compareTo(new BigDecimal("0")) == 1) {
                        isReturnBonus = true;
                    }
                }
            }
        }


        //endregion

        if (isReturnBonus) {
            additiveTotal = basicBonusUseReturnDeductionAsync(obj, dicOrderSubGroupMallExpireBonus, dicActiveProduceBonus, dicActiveOrderOrder, listProjectUserUse, updatedeletExpireBonusesList, parentBonusHistory, listbonusClearRule);
        } else {
            additiveTotal = basicBonusUseDeductionAsync(obj, dicOrderSubGroupMallExpireBonus, dicActiveProduceBonus, dicActiveOrderOrder, listProjectUserUse, updatedeletExpireBonusesList);
        }

        //代表积分不够，积分历史变更记录有问题，加逻辑
        if (additiveTotal.compareTo(new BigDecimal("0")) == 0) {
            bonusUseTac.saveBasicBonusUseDeductionError(obj, 0L);
        } else {
            bonusUseTac.saveBasicBonusUseDeduction(listProjectUserUse, additiveTotal, obj, updatedeletExpireBonusesList, malllist, currentTime, dicActiveOrderOrder, dicActiveProduceBonus);
        }
    }
    //endregion

    //region 普通使用积分(积分返回)扣减

    /**
     * 普通使用积分(积分返回)扣减
     */
    private BigDecimal basicBonusUseReturnDeductionAsync(BonusOrderTask obj, Map<String, List<ProjectExpireBonus>> dicOrderSubGroupMallExpireBonus,
                                                         Map<Long, ActiveProduceBonus> dicActiveProduceBonus, Map<Long, ActiveProduceBonus> dic_ActiveOrderOrder,
                                                         List<ProjectExpireBonus> listProjectUserUse2, List<ProjectExpireBonus> updatedeletExpireBonusesList,
                                                         BonusHistoryUser prarentHistoryUser, List<BonusClearRule> listbonusClearRule) {
        BigDecimal additiveTotal = new BigDecimal("0");

        //region 先使用商场的当前过期时间的积分

        BigDecimal additiveTotalActiveProductProject = getActiveProduceBonus(dicActiveProduceBonus, dic_ActiveOrderOrder, obj, obj.getBonus().subtract(additiveTotal), null, null, obj.getReturnBonusHistoryUserId(), true, false, 0);
        additiveTotal = additiveTotal.add(additiveTotalActiveProductProject);
        //if (additiveTotal >= (decimal) obj.Bonus)
        if (additiveTotal.compareTo(obj.getBonus()) == 1 || additiveTotal.compareTo(obj.getBonus()) == 0) {
            return additiveTotal;
        }

        //endregion


        //region 得到基础清零积分


        BigDecimal baseBonus = new BigDecimal("0");
        if (!CollectionUtils.isEmpty(prarentHistoryUser.getBonusActivityRuleInfoList())) {
            List<BonusActivityRuleInfo> listBaseBonus = listBaseBonus = prarentHistoryUser.getBonusActivityRuleInfoList().stream().filter(f -> f.getActivityClearTimeType().equals(ActivityClearTimeTypeEnum.NOALONECLEAR.getCode())).collect(Collectors.toList());
            if (!CollectionUtils.isEmpty(listBaseBonus)) {
                baseBonus = listBaseBonus.stream().map(BonusActivityRuleInfo::getBonus).reduce(BigDecimal::add).get();
            }
        } else {
            baseBonus = prarentHistoryUser.getBonus();
        }

        if (baseBonus.compareTo(BigDecimal.ZERO) == 1) {
            BigDecimal surplusBonus = obj.getBonus().subtract(additiveTotal); //((decimal)obj.Bonus - additiveTotal);
            //if (baseBonus > surplusBonus)
            if (baseBonus.compareTo(surplusBonus) == 1) {
                baseBonus = surplusBonus;
            }
        }

        //endregion


        //region 使用本商场的基础积分（当前时间）

        LocalDateTime myExpireTime = null;
        LocalDateTime myClearEndTime = null;

        //积分清零计划list
        //var listbonusClearRule = bonusClearRuleRepository.getListAsync(obj.getBonusPoolId(), prarentHistoryUser.getCreateTime());
        if (!CollectionUtils.isEmpty(listbonusClearRule) && listbonusClearRule.size() > 0) {
            //查找当前积分匹配的哪条清零规则；
            BonusClearRule objBonusClearRule = listbonusClearRule.stream().filter(f -> f.getClearEndTime().isAfter(prarentHistoryUser.getBonusTime().plus(-1, ChronoUnit.MILLIS)) && f.getClearTime().isAfter(prarentHistoryUser.getBonusTime().plus(-1, ChronoUnit.MILLIS))).findFirst().orElse(null);
            myExpireTime = objBonusClearRule.getClearTime();
            myClearEndTime = objBonusClearRule.getClearEndTime();
        }

//        //region 当基础积分没有清零时间的时候,先使用活动积分
//        if (myExpireTime == null) {
//            BigDecimal additiveTotalActiveProductProject2 = getActiveProduceBonus(dicActiveProduceBonus, dic_ActiveOrderOrder, obj, obj.getBonus().subtract(additiveTotal), null, null, prarentHistoryUser.getId(), false,false,0);
//            additiveTotal = additiveTotal.add(additiveTotalActiveProductProject2);
//            if (additiveTotal.compareTo(obj.getBonus()) == 1 || additiveTotal.compareTo(obj.getBonus()) == 0) {
//                return additiveTotal;
//            }
//        }
        //endregion

        if (baseBonus.compareTo(BigDecimal.ZERO) == 1) {
            BigDecimal additiveTotalBase = BigDecimal.ZERO;
            LocalDateTime stratExpireTime2 = null;
            for (var dicMallExpireBonus : dicOrderSubGroupMallExpireBonus.entrySet()) {
                var firstMallExpireBonus2 = dicMallExpireBonus.getValue().get(0);
//                if (myExpireTime != null && prarentHistoryUser.getProjectId() > 0) {
//                    BigDecimal additiveTotalActive = getActiveProduceBonus(dicActiveProduceBonus, dic_ActiveOrderOrder, obj, obj.getBonus().subtract(additiveTotal), firstMallExpireBonus2.getExpireTime(), stratExpireTime2, prarentHistoryUser.getId(), false, true, prarentHistoryUser.getProjectId());
//                    additiveTotal = additiveTotal.add(additiveTotalActive);
//                }
//                //if (additiveTotal >= (decimal) obj.Bonus)
//                if (additiveTotal.compareTo(obj.getBonus()) == 1 || additiveTotal.compareTo(obj.getBonus()) == 0) {
//                    break;
//                }
                boolean isBreak = false;
                for (var objBonssCom : dicMallExpireBonus.getValue()) {
                    if ((Objects.equals(objBonssCom.getExpireTime(), myExpireTime) && Objects.equals(objBonssCom.getClearEndTime(), myClearEndTime) && Objects.equals(objBonssCom.getProjectId(), prarentHistoryUser.getProjectId()))) {
                        additiveTotalBase = additiveTotalBase.add(objBonssCom.getSurplusBonus()); //+= (decimal)objBonssCom.SurplusBonus;
                        //if (additiveTotal >= (decimal)obj.Bonus)
                        if (additiveTotalBase.compareTo(baseBonus) == 1 || additiveTotalBase.compareTo(baseBonus) == 0) {
                            //算出最后一条的剩余积分
                            BigDecimal ce = additiveTotalBase.subtract(baseBonus); //(additiveTotal - (decimal)obj.Bonus);
                            //记录需要改变商场可用积分 ((double)((decimal)objBonssCom.SurplusBonus - ce))
                            ProjectExpireBonus projectExpireBonus1 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus().subtract(ce));
                            listProjectUserUse2.add(projectExpireBonus1);

                            objBonssCom.setSurplusBonus(ce);
                            additiveTotalBase = baseBonus;
                            ProjectExpireBonus projectExpireBonus2 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                            updatedeletExpireBonusesList.add(projectExpireBonus2);
                            isBreak = true;
                            break;
                        } else {
                            //记录需要改变商场可用积分
                            ProjectExpireBonus projectExpireBonus1 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                            listProjectUserUse2.add(projectExpireBonus1);

                            objBonssCom.setSurplusBonus(new BigDecimal("0"));
                            ProjectExpireBonus projectExpireBonus2 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                            updatedeletExpireBonusesList.add(projectExpireBonus2);
                        }
                    }
                }
                stratExpireTime2 = firstMallExpireBonus2.getExpireTime();
                if (isBreak) {
                    break;
                }
            }
            additiveTotal = additiveTotal.add(additiveTotalBase);
        }


        //if (additiveTotal >= (decimal)obj.Bonus)
        if (additiveTotal.compareTo(obj.getBonus()) == 1 || additiveTotal.compareTo(obj.getBonus()) == 0) {
            return additiveTotal;
        }


        //endregion

        if (myExpireTime == null) {
            BigDecimal additiveTotalActiveProductProject2 = getActiveProduceBonus(dicActiveProduceBonus, dic_ActiveOrderOrder, obj, obj.getBonus().subtract(additiveTotal), null, null, prarentHistoryUser.getId(), false, false, 0);
            additiveTotal = additiveTotal.add(additiveTotalActiveProductProject2);
            if (additiveTotal.compareTo(obj.getBonus()) == 1 || additiveTotal.compareTo(obj.getBonus()) == 0) {
                return additiveTotal;
            }
        }

        //region 循环遍历使用积分对应的商场和活动上
        // dicOrderSubGroupMallExpireBonus?.Count > 0)
        if (dicOrderSubGroupMallExpireBonus != null && dicOrderSubGroupMallExpireBonus.size() > 0) {
            LocalDateTime stratExpireTime = null;
            for (var dicMallExpireBonus : dicOrderSubGroupMallExpireBonus.entrySet()) {
                var firstMallExpireBonus = dicMallExpireBonus.getValue().get(0);
                if (myExpireTime != null) {
                    BigDecimal additiveTotalActive = getActiveProduceBonus(dicActiveProduceBonus, dic_ActiveOrderOrder, obj, obj.getBonus().subtract(additiveTotal), firstMallExpireBonus.getExpireTime(), stratExpireTime, prarentHistoryUser.getId(), false, false, 0);
                    additiveTotal = additiveTotal.add(additiveTotalActive);
                }

                //if (additiveTotal >= (decimal) obj.Bonus)
                if (additiveTotal.compareTo(obj.getBonus()) == 1 || additiveTotal.compareTo(obj.getBonus()) == 0) {
                    break;
                }

                Boolean isBreak = false;
                if (obj.getProjectId() == 0) {
                    //region 当消费商场为0的时候

                    for (var objBonssCom : dicMallExpireBonus.getValue()) {
//                        if (Objects.equals(objBonssCom.getExpireTime(), myExpireTime) && Objects.equals(objBonssCom.getClearEndTime(), myClearEndTime) && Objects.equals(objBonssCom.getProjectId(), prarentHistoryUser.getProjectId())) {
//                            continue;
//                        }

                        additiveTotal = additiveTotal.add(objBonssCom.getSurplusBonus());// += (decimal) objBonssCom.SurplusBonus;
                        //if (additiveTotal >= (decimal) obj.Bonus)
                        if (additiveTotal.compareTo(obj.getBonus()) == 1 || additiveTotal.compareTo(obj.getBonus()) == 0) {
                            //算出最后一条的剩余积分
                            BigDecimal ce = additiveTotal.subtract(obj.getBonus()); // (additiveTotal - (decimal) obj.Bonus);
                            //记录需要改变商场可用积分 ((double) ((decimal) objBonssCom.SurplusBonus - ce))
                            ProjectExpireBonus projectExpireBonus1 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus().subtract(ce));
                            listProjectUserUse2.add(projectExpireBonus1);
                            objBonssCom.setSurplusBonus(ce);
                            additiveTotal = obj.getBonus();
                            ProjectExpireBonus projectExpireBonus2 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                            updatedeletExpireBonusesList.add(projectExpireBonus2);
                            isBreak = true;
                            break;
                        } else {
                            //记录需要改变商场可用积分
                            ProjectExpireBonus projectExpireBonus1 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                            listProjectUserUse2.add(projectExpireBonus1);//.Add(new MallExpireBonus {MallCardID = obj.MallCardID, ExpireTime = objBonssCom.ExpireTime, ClearEndTime = objBonssCom.ClearEndTime, BonusClearRuleID = objBonssCom.BonusClearRuleID, BonusClearRuleVersion = objBonssCom.BonusClearRuleVersion, UserID = obj.UserID, mallID = objBonssCom.mallID, SurplusBonus = objBonssCom.SurplusBonus});
                            objBonssCom.setSurplusBonus(new BigDecimal("0"));
                            ProjectExpireBonus projectExpireBonus2 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                            updatedeletExpireBonusesList.add(projectExpireBonus2);
                        }
                    }

                    //endregion
                } else {
                    //region 累加本商场积分

                    //  dicMallExpireBonus.Value.Where(w => w.mallID == obj.mallID)
                    List<ProjectExpireBonus> listMyProjectIdProjectExpireBonus = dicMallExpireBonus.getValue().stream().filter(f -> f.getProjectId() == obj.getProjectId()).collect(Collectors.toList());
                    for (var objBonssCom : listMyProjectIdProjectExpireBonus) {
//                        if (Objects.equals(objBonssCom.getExpireTime(), myExpireTime) && Objects.equals(objBonssCom.getClearEndTime(), myClearEndTime) && Objects.equals(objBonssCom.getProjectId(), prarentHistoryUser.getProjectId())) {
//                            continue;
//                        }
                        additiveTotal = additiveTotal.add(objBonssCom.getSurplusBonus()); //+= (decimal) objBonssCom.SurplusBonus;
                        //if (additiveTotal >= (decimal) obj.Bonus)
                        if (additiveTotal.compareTo(obj.getBonus()) == 1 || additiveTotal.compareTo(obj.getBonus()) == 0) {
                            //算出最后一条的剩余积分
                            BigDecimal ce = additiveTotal.subtract(obj.getBonus()); //(additiveTotal - (decimal) obj.Bonus);
                            //记录需要改变商场可用积分 ((double) ((decimal) objBonssCom.SurplusBonus - ce))
                            ProjectExpireBonus projectExpireBonus1 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus().subtract(ce));
                            listProjectUserUse2.add(projectExpireBonus1);
                            objBonssCom.setSurplusBonus(ce);
                            additiveTotal = obj.getBonus();
                            ProjectExpireBonus projectExpireBonus2 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                            updatedeletExpireBonusesList.add(projectExpireBonus2);
                            isBreak = true;
                            break;
                        } else {
                            //记录需要改变商场可用积分
                            ProjectExpireBonus projectExpireBonus1 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                            listProjectUserUse2.add(projectExpireBonus1);//.Add(new MallExpireBonus {MallCardID = obj.MallCardID, ExpireTime = objBonssCom.ExpireTime, ClearEndTime = objBonssCom.ClearEndTime, BonusClearRuleID = objBonssCom.BonusClearRuleID, BonusClearRuleVersion = objBonssCom.BonusClearRuleVersion, UserID = obj.UserID, mallID = objBonssCom.mallID, SurplusBonus = objBonssCom.SurplusBonus});
                            objBonssCom.setSurplusBonus(new BigDecimal("0"));
                            ProjectExpireBonus projectExpireBonus2 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                            updatedeletExpireBonusesList.add(projectExpireBonus2);
                        }
                    }

                    //endregion

                    if (!isBreak) {
                        //region 累加不是本商场的积分

                        List<ProjectExpireBonus> listNotProjectIdProjectExpireBonus = dicMallExpireBonus.getValue().stream().filter(f -> f.getProjectId() != obj.getProjectId()).collect(Collectors.toList());
                        for (var objBonssCom : listNotProjectIdProjectExpireBonus) {
//                            if (Objects.equals(objBonssCom.getExpireTime(), myExpireTime) && Objects.equals(objBonssCom.getClearEndTime(), myClearEndTime) && Objects.equals(objBonssCom.getProjectId(), prarentHistoryUser.getProjectId())) {
//                                continue;
//                            }

                            additiveTotal = additiveTotal.add(objBonssCom.getSurplusBonus());//+= (decimal) objBonssCom.SurplusBonus;
                            //if (additiveTotal >= (decimal) obj.Bonus)
                            if (additiveTotal.compareTo(obj.getBonus()) == 1 || additiveTotal.compareTo(obj.getBonus()) == 0) {
                                //算出最后一条的剩余积分
                                BigDecimal ce = additiveTotal.subtract(obj.getBonus());//(additiveTotal - (decimal) obj.Bonus);
                                //记录需要改变商场可用积分 ((double) ((decimal) objBonssCom.SurplusBonus - ce))
                                ProjectExpireBonus projectExpireBonus1 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus().subtract(ce));
                                listProjectUserUse2.add(projectExpireBonus1);
                                objBonssCom.setSurplusBonus(ce);
                                additiveTotal = obj.getBonus();

                                ProjectExpireBonus projectExpireBonus2 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                                updatedeletExpireBonusesList.add(projectExpireBonus2);

                                isBreak = true;
                                break;
                            } else {
                                //记录需要改变商场可用积分
                                ProjectExpireBonus projectExpireBonus1 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                                listProjectUserUse2.add(projectExpireBonus1);

                                objBonssCom.setSurplusBonus(new BigDecimal("0"));
                                ProjectExpireBonus projectExpireBonus2 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                                updatedeletExpireBonusesList.add(projectExpireBonus2);
                            }
                        }

                        //endregion
                    }
                }

                stratExpireTime = firstMallExpireBonus.getExpireTime();

                if (isBreak) {
                    break;
                }
            }

            //if (additiveTotal < (decimal)obj.Bonus)
            if (additiveTotal.compareTo(obj.getBonus()) == -1 && myExpireTime != null) {
                BigDecimal additiveTotalActive2 = getActiveProduceBonus(dicActiveProduceBonus, dic_ActiveOrderOrder, obj, obj.getBonus().subtract(additiveTotal), null, stratExpireTime, prarentHistoryUser.getId(), false, false, 0);
                additiveTotal = additiveTotal.add(additiveTotalActive2);
            }
        } else {
            if (myExpireTime != null) {
                BigDecimal additiveTotalActive3 = getActiveProduceBonus(dicActiveProduceBonus, dic_ActiveOrderOrder, obj, obj.getBonus().subtract(additiveTotal), null, null, prarentHistoryUser.getId(), false, false, 0);
                additiveTotal = additiveTotal.add(additiveTotalActive3);
            }
        }

        //endregion

        return additiveTotal;
    }
    //endregion

    //region 普通积分使用-扣减

    /**
     * 普通积分使用-扣减
     *
     * @param obj
     * @param dicOrderSubGroupMallExpireBonus
     * @param dicActiveProduceBonus
     * @param dicActiveOrderOrder0
     * @param listProjuectUserUse0
     * @param updatedeletExpireBonusesList
     * @return
     */
    private BigDecimal basicBonusUseDeductionAsync(BonusOrderTask obj, Map<String, List<ProjectExpireBonus>> dicOrderSubGroupMallExpireBonus, Map<Long, ActiveProduceBonus> dicActiveProduceBonus, Map<Long, ActiveProduceBonus> dicActiveOrderOrder0, List<ProjectExpireBonus> listProjuectUserUse0, List<ProjectExpireBonus> updatedeletExpireBonusesList) {
        BigDecimal additiveTotal = new BigDecimal("0");

        //region 循环遍历使用积分对应的商场和活动上

        LocalDateTime stratExpireTime = null;
        if (dicOrderSubGroupMallExpireBonus != null && dicOrderSubGroupMallExpireBonus.size() > 0) {

            for (Map.Entry<String, List<ProjectExpireBonus>> dicMallExpireBonus : dicOrderSubGroupMallExpireBonus.entrySet()) {
                ProjectExpireBonus firstMallExpireBonus = dicMallExpireBonus.getValue().get(0);

                BigDecimal additiveTotalActive1 = getActiveProduceBonus(dicActiveProduceBonus, dicActiveOrderOrder0, obj, obj.getBonus().subtract(additiveTotal), firstMallExpireBonus.getExpireTime(), stratExpireTime, 0, true, false, 0);
                additiveTotal = additiveTotal.add(additiveTotalActive1);
                //if (additiveTotal >= (decimal)obj.Bonus)
                if (additiveTotal.compareTo(obj.getBonus()) == 1 || additiveTotal.compareTo(obj.getBonus()) == 0) {
                    break;
                }

                Boolean isBreak = false;
                if (obj.getProjectId() == 0) {

                    //region 当消费商场为0的时候

                    for (var objBonssCom : dicMallExpireBonus.getValue()) {
                        additiveTotal = additiveTotal.add(objBonssCom.getSurplusBonus());
                        //if (additiveTotal >= (decimal)obj.Bonus)
                        if (additiveTotal.compareTo(obj.getBonus()) == 1 || additiveTotal.compareTo(obj.getBonus()) == 0) {
                            //算出最后一条的剩余积分
                            BigDecimal ce = additiveTotal.subtract(obj.getBonus()); //(additiveTotal - (decimal)obj.Bonus);
                            //记录需要改变商场可用积分
                            //((double)((decimal)objBonssCom.SurplusBonus - ce))
                            ProjectExpireBonus projectExpireBonus1 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus().subtract(ce));
                            listProjuectUserUse0.add(projectExpireBonus1);

                            objBonssCom.setSurplusBonus(ce);
                            additiveTotal = obj.getBonus();

                            ProjectExpireBonus projectExpireBonus2 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                            updatedeletExpireBonusesList.add(projectExpireBonus2);

                            isBreak = true;
                            break;
                        } else {
                            //记录需要改变商场可用积分
                            ProjectExpireBonus projectExpireBonus1 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                            listProjuectUserUse0.add(projectExpireBonus1);

                            objBonssCom.setSurplusBonus(new BigDecimal("0"));
                            ProjectExpireBonus projectExpireBonus2 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                            updatedeletExpireBonusesList.add(projectExpireBonus2);
                        }
                    }

                    //endregion
                } else {
                    //region 累加本商场积分
                    //dicMallExpireBonus.Value.Where(w => w.mallID == obj.mallID)
                    List<ProjectExpireBonus> listMyProjectExpireBonus = dicMallExpireBonus.getValue().stream().filter(f -> f.getProjectId().equals(obj.getProjectId())).collect(Collectors.toList());
                    for (var objBonssCom : listMyProjectExpireBonus) {
                        additiveTotal = additiveTotal.add(objBonssCom.getSurplusBonus());// += (decimal)objBonssCom.SurplusBonus;
                        //if (additiveTotal >= (decimal)obj.Bonus)
                        if (additiveTotal.compareTo(obj.getBonus()) == 1 || additiveTotal.compareTo(obj.getBonus()) == 0) {
                            //算出最后一条的剩余积分
                            BigDecimal ce = additiveTotal.subtract(obj.getBonus()); //(additiveTotal - (decimal)obj.Bonus);
                            //记录需要改变商场可用积分  ((double)((decimal)objBonssCom.SurplusBonus - ce))
                            ProjectExpireBonus projectExpireBonus1 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus().subtract(ce));
                            listProjuectUserUse0.add(projectExpireBonus1);

                            objBonssCom.setSurplusBonus(ce);
                            additiveTotal = obj.getBonus();

                            ProjectExpireBonus projectExpireBonus2 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                            updatedeletExpireBonusesList.add(projectExpireBonus2);
                            //updatedeletExpireBonusesList.Add(new MallExpireBonus { ID = objBonssCom.ID, UserID = objBonssCom.UserID, CardNo = objBonssCom.CardNo, Mobile = objBonssCom.Mobile, mallID = objBonssCom.mallID, MallName = objBonssCom.MallName, GroupID = objBonssCom.GroupID, GroupName = objBonssCom.GroupName, SubGroupID = objBonssCom.SubGroupID, SubGroupName = objBonssCom.SubGroupName, Status = objBonssCom.Status, ExpireTime = objBonssCom.ExpireTime, ClearEndTime = objBonssCom.ClearEndTime, SurplusBonus = objBonssCom.SurplusBonus, CreateTime = objBonssCom.CreateTime, UpdateTime = objBonssCom.UpdateTime, MallCardID = objBonssCom.MallCardID, BonusClearRuleID = objBonssCom.BonusClearRuleID, BonusClearRuleVersion = objBonssCom.BonusClearRuleVersion, });
                            isBreak = true;
                            break;
                        } else {
                            //记录需要改变商场可用积分
                            ProjectExpireBonus projectExpireBonus1 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                            listProjuectUserUse0.add(projectExpireBonus1);
                            objBonssCom.setSurplusBonus(new BigDecimal("0"));

                            ProjectExpireBonus projectExpireBonus2 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                            updatedeletExpireBonusesList.add(projectExpireBonus2);
                        }
                    }

                    //endregion

                    if (!isBreak) {
                        //region 累加不是本商场的积分
                        List<ProjectExpireBonus> listNotProjectExpireBonus = dicMallExpireBonus.getValue().stream().filter(f -> !f.getProjectId().equals(obj.getProjectId())).collect(Collectors.toList());
                        for (var objBonssCom : listNotProjectExpireBonus) {
                            additiveTotal = additiveTotal.add(objBonssCom.getSurplusBonus()); //+= (decimal)objBonssCom.SurplusBonus;
                            //if (additiveTotal >= (decimal)obj.Bonus)
                            if (additiveTotal.compareTo(obj.getBonus()) == 1 || additiveTotal.compareTo(obj.getBonus()) == 0) {
                                //算出最后一条的剩余积分
                                BigDecimal ce = additiveTotal.subtract(obj.getBonus()); //(additiveTotal - (decimal)obj.Bonus);
                                //记录需要改变商场可用积分 ((double)((decimal)objBonssCom.SurplusBonus - ce))
                                ProjectExpireBonus projectExpireBonus1 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus().subtract(ce));
                                listProjuectUserUse0.add(projectExpireBonus1);

                                objBonssCom.setSurplusBonus(ce);
                                additiveTotal = obj.getBonus();
                                ProjectExpireBonus projectExpireBonus2 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                                updatedeletExpireBonusesList.add(projectExpireBonus2);
                                isBreak = true;
                                break;
                            } else {
                                //记录需要改变商场可用积分
                                ProjectExpireBonus projectExpireBonus1 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                                listProjuectUserUse0.add(projectExpireBonus1);//.Add(new MallExpireBonus { MallCardID = obj.MallCardID, ExpireTime = objBonssCom.ExpireTime, ClearEndTime = objBonssCom.ClearEndTime, BonusClearRuleID = objBonssCom.BonusClearRuleID, BonusClearRuleVersion = objBonssCom.BonusClearRuleVersion, UserID = obj.UserID, mallID = objBonssCom.mallID, SurplusBonus = objBonssCom.SurplusBonus });
                                objBonssCom.setSurplusBonus(new BigDecimal("0"));

                                ProjectExpireBonus projectExpireBonus2 = setProjectExpireBonus(obj, objBonssCom, objBonssCom.getSurplusBonus());
                                updatedeletExpireBonusesList.add(projectExpireBonus2);
                            }
                        }
                        //endregion
                    }
                }
                stratExpireTime = firstMallExpireBonus.getExpireTime();
                if (isBreak) {
                    break;
                }
            }
            //if (additiveTotal < (decimal)obj.Bonus)
            if (additiveTotal.compareTo(obj.getBonus()) == -1) {
                BigDecimal additiveTotalActive2 = getActiveProduceBonus(dicActiveProduceBonus, dicActiveOrderOrder0, obj, obj.getBonus().subtract(additiveTotal), null, stratExpireTime, 0, true, false, 0);
                additiveTotal = additiveTotal.add(additiveTotalActive2);
            }
        } else {
            BigDecimal additiveTotalActive3 = getActiveProduceBonus(dicActiveProduceBonus, dicActiveOrderOrder0, obj, obj.getBonus().subtract(additiveTotal), null, null, 0, true, false, 0);
            additiveTotal = additiveTotal.add(additiveTotalActive3);
        }

        //endregion

        return additiveTotal;
    }
    //endregion

    //region 查询活动积分


    /**
     * 查询活动积分
     */
    private BigDecimal getActiveProduceBonus(Map<Long, ActiveProduceBonus> dictionary, Map<Long, ActiveProduceBonus> dicOrder0, BonusOrderTask obj, BigDecimal deductionBonus, LocalDateTime endExpireTime, LocalDateTime startExpireTime, long bonusHistoryId, boolean isEq
            , boolean isEqProjectId, long projectid) {
        BigDecimal additiveTotal = new BigDecimal("0");
        int pageIndex = 1;
        while (true) {
            List<ActiveProduceBonus> ativeProduceBonuslist = activeProduceBonusRepository.getMemberPageList(pageIndex, 1000, obj.getBonusPoolId(), obj.getUserId(), startExpireTime, endExpireTime, isEq, bonusHistoryId, isEqProjectId, projectid);

            if (ativeProduceBonuslist == null || ativeProduceBonuslist.size() == 0) {
                break;
            }

            Boolean isbreak = false;
            for (var mc : ativeProduceBonuslist) {
                additiveTotal = additiveTotal.add(mc.getSurplusBonus()); //500
                //500,300
                //if (additiveTotal >= deductionBonus)
                if (additiveTotal.compareTo(deductionBonus) == 1 || additiveTotal.compareTo(deductionBonus) == 0) {
                    //计算还剩余多少积分
                    BigDecimal ce = additiveTotal.subtract(deductionBonus); // (additiveTotal - deductionBonus);
                    //计算使用了多少积分
                    //mc.SurplusBonus = (double)(mc.SurplusBonus - ce);
                    ActiveProduceBonus activeProduceBonus = setActiveProduceBonus(mc, (mc.getSurplusBonus().subtract(ce)));
                    dicOrder0.put(mc.getId(), activeProduceBonus);
                    //还剩余多少积分
                    mc.setSurplusBonus(ce);
                    ActiveProduceBonus activeProduceBonus2 = setActiveProduceBonus(mc, ce);
                    dictionary.put(mc.getId(), activeProduceBonus2);
                    additiveTotal = deductionBonus;
                    isbreak = true;
                    break;
                } else {
                    ActiveProduceBonus activeProduceBonus1 = setActiveProduceBonus(mc, mc.getSurplusBonus());
                    dicOrder0.put(mc.getId(), activeProduceBonus1);

                    mc.setSurplusBonus(new BigDecimal("0"));
                    ActiveProduceBonus activeProduceBonus2 = setActiveProduceBonus(mc, new BigDecimal("0"));
                    dictionary.put(mc.getId(), activeProduceBonus2);
                }
            }
            pageIndex++;

            if (isbreak) {
                break;
            }
        }

        return additiveTotal;
    }

    //endregion

    //region setActiveProduceBonus 赋值

    /**
     * setActiveProduceBonus
     *
     * @param mc
     * @param surplusBonus
     * @return
     */
    private ActiveProduceBonus setActiveProduceBonus(ActiveProduceBonus mc, BigDecimal surplusBonus) {
        ActiveProduceBonus activeProduceBonus = new ActiveProduceBonus();
        activeProduceBonus.setId(mc.getId());
        activeProduceBonus.setBonusHistoryUserId(mc.getBonusHistoryUserId());
        activeProduceBonus.setUserId(mc.getUserId());
        activeProduceBonus.setCardNo(mc.getCardNo());
        activeProduceBonus.setMobile(mc.getMobile());
        activeProduceBonus.setBonusAction(mc.getBonusAction());
        activeProduceBonus.setBonusTime(mc.getBonusTime());
        activeProduceBonus.setActionName(mc.getActionName());
        activeProduceBonus.setBonus(mc.getBonus());
        activeProduceBonus.setSurplusBonus(surplusBonus);
        activeProduceBonus.setExpireTime(mc.getExpireTime());
        activeProduceBonus.setBizDesc(mc.getBizDesc());
        activeProduceBonus.setProjectId(mc.getProjectId());
        activeProduceBonus.setGroupId(mc.getGroupId());
        activeProduceBonus.setGroupName(mc.getGroupName());
        activeProduceBonus.setBonusPoolId(mc.getBonusPoolId());
        activeProduceBonus.setBonusPoolName(mc.getBonusPoolName());
        activeProduceBonus.setBizStatus(mc.getBizStatus());
        activeProduceBonus.setCreateTime(mc.getCreateTime());
        activeProduceBonus.setUpdateTime(mc.getUpdateTime());
        activeProduceBonus.setMemberId(mc.getMemberId());
        return activeProduceBonus;
    }
    //endregion

    //region setProjectExpireBonus 赋值

    /**
     * setProjectExpireBonus
     *
     * @param obj
     * @param objBonssCom
     * @param surplusBonus
     * @return
     */
    private ProjectExpireBonus setProjectExpireBonus(BonusOrderTask obj, ProjectExpireBonus objBonssCom, BigDecimal surplusBonus) {
        ProjectExpireBonus projectExpireBonus = new ProjectExpireBonus();
        projectExpireBonus.setId(objBonssCom.getId());
        projectExpireBonus.setMemberId(obj.getMemberId());
        projectExpireBonus.setMobile(objBonssCom.getMobile());
        projectExpireBonus.setCardNo(objBonssCom.getCardNo());
        projectExpireBonus.setBonusPoolId(objBonssCom.getBonusPoolId());
        projectExpireBonus.setExpireTime(objBonssCom.getExpireTime());
        projectExpireBonus.setClearEndTime(objBonssCom.getClearEndTime());
        projectExpireBonus.setBonusClearRuleId(objBonssCom.getBonusClearRuleId());
        projectExpireBonus.setBonusClearRuleVersion(objBonssCom.getBonusClearRuleVersion());
        projectExpireBonus.setUserId(obj.getUserId());
        projectExpireBonus.setProjectId(objBonssCom.getProjectId());
        projectExpireBonus.setProjectName(objBonssCom.getProjectName());
        projectExpireBonus.setSurplusBonus(surplusBonus);
        projectExpireBonus.setGroupId(objBonssCom.getGroupId());
        projectExpireBonus.setGroupName(objBonssCom.getGroupName());
        projectExpireBonus.setBizStatus(objBonssCom.getBizStatus());
        projectExpireBonus.setCreateTime(objBonssCom.getCreateTime());
        projectExpireBonus.setBonusPoolName(objBonssCom.getBonusPoolName());
        projectExpireBonus.setUpdateTime(LocalDateTime.now());
        return projectExpireBonus;
    }
    //endregion

    //region toDicMallExpireBonus

    /**
     * toDicMallExpireBonus
     *
     * @param listMallExpireBonus
     * @return
     */
    private Map<String, List<ProjectExpireBonus>> toDicMallExpireBonus(List<ProjectExpireBonus> listMallExpireBonus) {
        Map<String, List<ProjectExpireBonus>> dicMallExpireBonuses = new LinkedHashMap<>();
        if (!CollectionUtils.isEmpty(listMallExpireBonus)) {
            for (ProjectExpireBonus meb : listMallExpireBonus) {
                var key = meb.getExpireTime() == null ? "NULL" : meb.getExpireTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
                if (dicMallExpireBonuses.containsKey(key)) {
                    List<ProjectExpireBonus> list = new ArrayList<>();

                    list.addAll(dicMallExpireBonuses.get(key));
                    ProjectExpireBonus projectExpireBonus = new ProjectExpireBonus();
                    projectExpireBonus.setId(meb.getId());
                    projectExpireBonus.setUserId(meb.getUserId());
                    projectExpireBonus.setCardNo(meb.getCardNo());
                    projectExpireBonus.setMobile(meb.getMobile());
                    projectExpireBonus.setProjectId(meb.getProjectId());
                    // projectExpireBonus.setMallName (meb.getMallName());
                    projectExpireBonus.setGroupId(meb.getGroupId());
                    projectExpireBonus.setGroupName(meb.getGroupName());
                    projectExpireBonus.setBonusPoolId(meb.getBonusPoolId());
                    //projectExpireBonus.setSubGroupName (meb.getSubGroupName());
                    projectExpireBonus.setBizStatus(meb.getBizStatus());
                    projectExpireBonus.setExpireTime(meb.getExpireTime());
                    projectExpireBonus.setClearEndTime(meb.getClearEndTime());
                    projectExpireBonus.setSurplusBonus(meb.getSurplusBonus());
                    projectExpireBonus.setCreateTime(meb.getCreateTime());
                    projectExpireBonus.setUpdateTime(meb.getUpdateTime());
                    projectExpireBonus.setMemberId(meb.getMemberId());
                    projectExpireBonus.setBonusClearRuleId(meb.getBonusClearRuleId());
                    projectExpireBonus.setBonusClearRuleVersion(meb.getBonusClearRuleVersion());
                    list.add(projectExpireBonus);
                    dicMallExpireBonuses.remove(key);
                    dicMallExpireBonuses.put(key, list);
                    //dicMallExpireBonuses.
                } else {
                    List<ProjectExpireBonus> list = new ArrayList<>();
                    ProjectExpireBonus projectExpireBonus = new ProjectExpireBonus();
                    projectExpireBonus.setId(meb.getId());
                    projectExpireBonus.setUserId(meb.getUserId());
                    projectExpireBonus.setCardNo(meb.getCardNo());
                    projectExpireBonus.setMobile(meb.getMobile());
                    projectExpireBonus.setProjectId(meb.getProjectId());
                    // projectExpireBonus.setMallName (meb.getMallName());
                    projectExpireBonus.setGroupId(meb.getGroupId());
                    projectExpireBonus.setGroupName(meb.getGroupName());
                    projectExpireBonus.setBonusPoolId(meb.getBonusPoolId());
                    //projectExpireBonus.setSubGroupName (meb.getSubGroupName());
                    projectExpireBonus.setBizStatus(meb.getBizStatus());
                    projectExpireBonus.setExpireTime(meb.getExpireTime());
                    projectExpireBonus.setClearEndTime(meb.getClearEndTime());
                    projectExpireBonus.setSurplusBonus(meb.getSurplusBonus());
                    projectExpireBonus.setCreateTime(meb.getCreateTime());
                    projectExpireBonus.setUpdateTime(meb.getUpdateTime());
                    projectExpireBonus.setMemberId(meb.getMemberId());
                    projectExpireBonus.setBonusClearRuleId(meb.getBonusClearRuleId());
                    projectExpireBonus.setBonusClearRuleVersion(meb.getBonusClearRuleVersion());
                    list.add(projectExpireBonus);
                    dicMallExpireBonuses.put(key, list);
                }
            }
        }
        return dicMallExpireBonuses;


    }
    //endregion

    @Transactional(rollbackFor = Exception.class)
    public void saveBonusOrderUserBackroll(BonusOrderTask obj) {
        BonusOrderUserBackroll bonusOrderUserBackroll = new BonusOrderUserBackroll();
        bonusOrderUserBackroll.setProjectId(obj.getProjectId());
        bonusOrderUserBackroll.setGroupId(obj.getGroupId());
        bonusOrderUserBackroll.setBonusPoolId(obj.getBonusPoolId());
        bonusOrderUserBackroll.setUserId(obj.getUserId());
        bonusOrderUserBackroll.setMemberId(0L);
        bonusOrderUserBackroll.setMemberPoolId(0L);
        bonusOrderUserBackroll.setPjName("");
        bonusOrderUserBackroll.setBizStatus(BizStatusEnum.NORMAL.getCode());
        bonusOrderUserBackrollRepository.insert(bonusOrderUserBackroll);
//        bonusOrderLockBusiness.clearUserBonusLock(obj.getGroupId(), obj.getBonusPoolId(), obj.getUserId(), obj.getMemberId());
    }

    //region 代表积分不够，积分历史变更记录有问题
    @Transactional(rollbackFor = Exception.class)
    public void saveBasicBonusUseDeductionError(BonusOrderTask obj, long memberPoolId) {
        bonusOrderErrorRepository.insert(obj, "积分值为0", memberPoolId);
//        bonusOrderLockBusiness.clearUserBonusLock(obj.getGroupId(), obj.getBonusPoolId(), obj.getUserId(), obj.getMemberId());
    }
    //endregion

    //region 记录积分订单化

    /**
     * 记录积分订单化
     */
    //@Transactional(rollbackFor = Exception.class)
    public void saveBasicBonusUseDeduction(List<ProjectExpireBonus> listProjectUserUse0, BigDecimal additiveTotal, BonusOrderTask obj, List<ProjectExpireBonus> updatedeletExpireBonusesList, List<Project> malllist, LocalDateTime currentTime, Map<Long, ActiveProduceBonus> dicActiveOrderOrder0, Map<Long, ActiveProduceBonus> dicActiveProduceBonus) {
        //region 事物开始

        var listProjectUserUseOrder1 = listProjectUserUse0;
        //积分不够扣
        //if (!additiveTotal.equals(obj.getBonus()))
        if (additiveTotal.compareTo(obj.getBonus()) != 0) {
            //region 积分不够扣
            projectBasicTotalBonusRepository.updateMany(obj.getBonusPoolId(), null, obj.getUserId(), null, new BigDecimal("0"), currentTime, null);
            bonusOrderErrorRepository.insert(obj, "积分值不够扣", 0L);
            //endregion
        } else {
            //修改MallBasicSuplusTotalBonus
            //region 修改MallBasicSuplusTotalBonus

            for (ProjectExpireBonus bonuse : listProjectUserUseOrder1) {

                projectBasicTotalBonusRepository.updateMany(obj.getBonusPoolId(), bonuse.getProjectId(), bonuse.getUserId(), bonuse.getMemberId(), new BigDecimal("-" + bonuse.getSurplusBonus().toString()), currentTime, (long) 1);

                //记录订单表，基础积分
                var myMall = malllist.stream().filter(f -> f.getId().equals(bonuse.getProjectId())).findFirst().orElse(null); //.FirstOrDefault(f => f.ID == bonuse.mallID);

                //region BonusOrderInsert

                bonusOrderRepository.insert(obj, currentTime, bonuse, myMall == null ? 0 : myMall.getId());

                //endregion
            }

            //endregion
        }

        //修改MallExpireBonus
        //region 修改MallExpireBonus

        for (ProjectExpireBonus expireBonus : updatedeletExpireBonusesList) {
            //if (expireBonus.SurplusBonus > 0)
            if (expireBonus.getSurplusBonus().compareTo(new BigDecimal("0")) == 1) {
                if (expireBonus.getId() != 0) {
                    projectExpireBonusRepository.updateById(expireBonus.getId(), expireBonus.getSurplusBonus(), currentTime);
                } else {
                    projectExpireBonusRepository.updateByQuery(obj.getBonusPoolId(), expireBonus, currentTime, obj, expireBonus.getSurplusBonus());
                }


            } else {
                if (expireBonus.getId() != 0) {
                    projectExpireBonusRepository.logDeleteOne(expireBonus.getId());
                } else {
                    projectExpireBonusRepository.logDeleteManyAsync(expireBonus.getClearEndTime(), expireBonus.getExpireTime(), expireBonus.getProjectId(), expireBonus.getUserId());
                }
            }
        }


        //endregion

        //记录订单表（活动积分）
        //region 记录订单表（活动积分）


        for (var valuePair : dicActiveOrderOrder0.entrySet()) {
            Project myMall = malllist.stream().filter(f -> f.getId().equals(valuePair.getValue().getProjectId())).findFirst().orElse(null); //.FirstOrDefault(f => f.ID == valuePair.Value.mallID);
            bonusOrderRepository.insert(obj, currentTime, valuePair.getValue(), myMall == null ? 0 : myMall.getId());
        }

        //endregion

        //修改ActiveProduceBonusd
        //region 修改ActiveProduceBonus

        List<ActiveProduceBonus> deleteActiveProduceBonus = new ArrayList<>();
        for (var itemObj : dicActiveProduceBonus.entrySet()) {
            //if (itemObj.getValue().getSurplusBonus() > 0)
            if (itemObj.getValue().getSurplusBonus().compareTo(new BigDecimal("0")) == 1) {
                activeProduceBonusRepository.updateById(itemObj.getKey(), itemObj.getValue().getSurplusBonus(), currentTime);
            } else {
                deleteActiveProduceBonus.add(itemObj.getValue());
            }

            if (!CollectionUtils.isEmpty(deleteActiveProduceBonus) && deleteActiveProduceBonus.size() % 1000 == 0) {
                List<Long> listidDelete = deleteActiveProduceBonus.stream().map(m -> m.getId()).distinct().collect(Collectors.toList());
                activeProduceBonusRepository.logDeleteManyAsync(listidDelete);
                deleteActiveProduceBonus = new ArrayList<>();
            }
        }

        if (deleteActiveProduceBonus.size() > 0) {
            List<Long> listidDelete2 = deleteActiveProduceBonus.stream().map(m -> m.getId()).distinct().collect(Collectors.toList());//.Select(s => s.ID).ToList();
            activeProduceBonusRepository.logDeleteManyAsync(listidDelete2);
            deleteActiveProduceBonus = new ArrayList<>();

        }

        //endregion

//        bonusOrderLockBusiness.clearUserBonusLock(obj.getGroupId(), obj.getBonusPoolId(), obj.getUserId(), obj.getMemberId());

        //endregion 事物结束
    }
    //endregion

    //region 基础积分清零

    /**
     * 基础积分清零
     */
    @Transactional(rollbackFor = Exception.class)
    public void basicBonusClear(BonusOrderTask obj, LocalDateTime currentTime) {
        //region 基础积分清零
        var mallBasicSuplusTotalBonusObj = projectBasicTotalBonusRepository.getMember(obj.getProjectId(), obj.getUserId());//, obj.getMemberId());
        if (mallBasicSuplusTotalBonusObj == null || mallBasicSuplusTotalBonusObj.getSurplusBonus().compareTo(obj.getBonus()) == -1) {
            bonusOrderErrorRepository.insert(obj, "基础积分清零，商场可用积分不够扣", 0L);
        } else {
            var mallExpireBonusObj = projectExpireBonusRepository.getBonusPoolIdMemberIdOne(obj.getBonusPoolId(), obj.getProjectId(), obj.getUserId(), obj.getMemberId(), obj.getBonusExpireTime(), obj.getBonus());

            if (mallExpireBonusObj == null) {
                bonusOrderErrorRepository.insert(obj, "基础积分清零，商场清零可用积分不够扣", 0L);
            } else {

                projectBasicTotalBonusRepository.updateone(mallBasicSuplusTotalBonusObj.getId(), mallBasicSuplusTotalBonusObj.getSurplusBonus().subtract(obj.getBonus()), currentTime, null);

                projectExpireBonusRepository.logDeleteOne(mallExpireBonusObj.getId());

                bonusOrderRepository.insertBonusClear(obj, currentTime, 1);

            }
//            bonusOrderLockBusiness.clearUserBonusLock(obj.getGroupId(), obj.getBonusPoolId(), obj.getUserId(), obj.getMemberId());
        }
        //endregion
    }
    //endregion

    //region 活动积分清零

    /**
     * 活动积分清零
     */
    @Transactional(rollbackFor = Exception.class)
    public void activityBonusClear(BonusOrderTask obj, LocalDateTime currentTime) {

        //region 活动积分清零

        ActiveProduceBonus activeProduceBonusObj = activeProduceBonusRepository.getMemberIdOne(obj.getBonusPoolId(), obj.getProjectId(), obj.getUserId(), obj.getBonusExpireTime(), obj.getBonus());

        if (activeProduceBonusObj != null) {
            bonusOrderRepository.insertBonusClear(obj, currentTime, 2);

            activeProduceBonusRepository.logDeleteById(activeProduceBonusObj.getId());
        } else {
            bonusOrderErrorRepository.insert(obj, "活动积分清零，积分不够扣或者有问题", 0L);
        }
//        bonusOrderLockBusiness.clearUserBonusLock(obj.getGroupId(), obj.getBonusPoolId(), obj.getUserId(), obj.getMemberId());
        //endregion
    }
    //endregion
}
