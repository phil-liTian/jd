package com.jd.mallcoo.crm.business;

import com.jd.mallcoo.crm.common.utils.tuple.TupleUtil;
import com.jd.mallcoo.crm.common.utils.tuple.center.TwoTuple;
import com.jd.mallcoo.crm.domain.MemberEntity;
import com.jd.mallcoo.crm.enums.ActivityClearTimeTypeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.pojo.json.BonusActivityRuleInfo;
import com.jd.mallcoo.crm.repository.*;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.Objects;
import java.util.stream.Collectors;

@Service
public class BonusOrderBiz {

    @Resource
    private BonusClearRuleRepository bonusClearRuleRepository;
    @Resource
    private ProjectExpireBonusRepository projectExpireBonusRepository;
    @Resource
    private BonusHistoryUserRepository bonusHistoryUserRepository;
    @Resource
    private ActiveProduceBonusRepository activeProduceBonusRepository;
    @Resource
    private BonusOrderRepository bonusOrderRepository;
    @Resource
    private ProjectBasicTotalBonusRepository projectBasicTotalBonusRepository;

    //region 判断用户商场基础积分清零表是否存在(根据过期时间正序)

    /**
     * 判断用户商场基础积分清零表是否存在(根据过期时间正序)
     */
    public TwoTuple<Boolean, List<ProjectExpireBonus>> isMallExpireBonus(long bonusPoolId, long userId, List<BonusClearRule> listBonusClearRule, LocalDateTime createTime) {
        List<BonusClearRule> bonusClearRuleList;
//        if (listBonusClearRule == null) {
//            bonusClearRuleList = bonusClearRuleRepository.getListAsync(bonusPoolId, createTime);
//        } else {
        bonusClearRuleList = listBonusClearRule;
//        }

        List<ProjectExpireBonus> list = projectExpireBonusRepository.getBonusPoolIdMemberIdList(bonusPoolId, userId, null); //projectExpireBonusRepository.getProjectIdMemberIdList(projectId, userId);
        if (!CollectionUtils.isEmpty(bonusClearRuleList) && bonusClearRuleList.size() > 0) {
            if (!CollectionUtils.isEmpty(list) && list.size() > 0) {
                if (list.stream().anyMatch(f -> !Objects.equals(f.getBonusClearRuleVersion(), bonusClearRuleList.get(0).getUpVersion()))) {
                    projectExpireBonusRepository.logDeleteManyAsync(bonusPoolId, userId);
                    return TupleUtil.tuple(true, new ArrayList<>());
                    //return new ArrayList<>();
                }
                List<ProjectExpireBonus> list3 = list.stream().sorted(Comparator.comparing(ProjectExpireBonus::getExpireTime)).collect(Collectors.toList());
                return TupleUtil.tuple(false, list3);

//                List<ProjectExpireBonus> list2 = list.stream().filter(f -> f.getExpireTime() == null).sorted(Comparator.comparing(ProjectExpireBonus::getId)).collect(Collectors.toList());
//                List<ProjectExpireBonus> list3 = list.stream().filter(f -> f.getExpireTime() != null).sorted(Comparator.comparing(ProjectExpireBonus::getExpireTime)).collect(Collectors.toList());
//
//                for (ProjectExpireBonus list2Obj : list2) {
//                    list3.add(list2Obj);
//                }
//                return TupleUtil.tuple(false, list3);
                //return list3;
            } else {
                return TupleUtil.tuple(false, new ArrayList<>());
                //return new ArrayList<>();
            }
        } else {
            if (list.stream().anyMatch(a -> a.getExpireTime() != null)) {
                List<Long> listRemoveId = list.stream().map(m -> m.getId()).collect(Collectors.toList());
                projectExpireBonusRepository.logDeleteManyAsync(listRemoveId);
                return TupleUtil.tuple(true, new ArrayList<>());
                //return new ArrayList<>();
            }

            var list2 = list.stream().sorted(Comparator.comparing(ProjectExpireBonus::getId)).collect(Collectors.toList());
            return TupleUtil.tuple(false, list2);

//            var list2 = list.stream().filter(f -> f.getExpireTime() == null).sorted(Comparator.comparing(ProjectExpireBonus::getId)).collect(Collectors.toList());
//            var list3 = list.stream().filter(f -> f.getExpireTime() != null).sorted(Comparator.comparing(ProjectExpireBonus::getExpireTime)).collect(Collectors.toList());
//
//            for (ProjectExpireBonus list2Obj : list2) {
//                list3.add(list2Obj);
//            }
//            return TupleUtil.tuple(false, list3);
            //return list3;
        }
    }
    //endregion

    //region 重新计算用户商场基础积分清零表(根据商场)


    /**
     * 重新计算用户商场基础积分清零表
     */
    public List<ProjectExpireBonus> recalculateMallExpireBonus(Project mallObj, MemberEntity mallCardObj, LocalDateTime createTime, List<BonusClearRule> listbonusClearRule, Long bonusHistoryUserId, long myHistoryMaxBonusHistoryUserId) {
        List<ProjectExpireBonus> response = new ArrayList<>();

        List<BonusClearRule> bonusClearRuleList;
//        if (listbonusClearRule == null) {
//            bonusClearRuleList = bonusClearRuleRepository.getListAsync(mallObj.getBonusPoolId(), createTime);
//        } else {
        bonusClearRuleList = listbonusClearRule;
//        }
        LocalDateTime currentTime = LocalDateTime.now();

        if (bonusClearRuleList != null && bonusClearRuleList.size() > 0) {
            BigDecimal bonusTotalCount = new BigDecimal("0");
            int myi = 0;
            //计算当前mall在每个清零计划中的金额；
            List<BonusClearRule> bonusClearRuleList_1 = bonusClearRuleList.stream().sorted(Comparator.comparing(BonusClearRule::getClearEndTime)).collect(Collectors.toList());
            for (BonusClearRule bonusClearRule : bonusClearRuleList_1) {

                LocalDateTime startClearEndTime = null;
                if (myi != 0) {
                    startClearEndTime = bonusClearRuleList_1.get(myi - 1).getClearEndTime();
                }
                //获得
                BigDecimal lastTotalBonus = userTotalBonusAsync(mallObj.getBonusPoolId(), mallObj.getId(), bonusClearRule.getClearEndTime(), mallCardObj.getUserId(), mallCardObj.getId(), createTime, bonusHistoryUserId, startClearEndTime, myHistoryMaxBonusHistoryUserId);
                //剩余
                BigDecimal syBonus = lastTotalBonus.subtract(bonusTotalCount);
                //if (syBonus > 0)
                if (syBonus.compareTo(new BigDecimal("0")) == 1) {
                    //region objMallExpireBonus赋值

                    ProjectExpireBonus objMallExpireBonus = new ProjectExpireBonus();
                    objMallExpireBonus.setCardNo(mallCardObj.getCardNo());
                    objMallExpireBonus.setCreateTime(currentTime);
                    objMallExpireBonus.setExpireTime(bonusClearRule.getClearTime());
                    objMallExpireBonus.setClearEndTime(bonusClearRule.getClearEndTime());
                    objMallExpireBonus.setUserId(mallCardObj.getUserId());
                    objMallExpireBonus.setProjectId(mallObj.getId());
                    //objMallExpireBonus.setMallName ( mallObj.getName());
                    objMallExpireBonus.setGroupId(mallObj.getGroupId());
                    objMallExpireBonus.setGroupName(mallObj.getPjName());
                    objMallExpireBonus.setMobile(mallCardObj.getMobile());
                    objMallExpireBonus.setBizStatus(BizStatusEnum.NORMAL.getCode());
                    objMallExpireBonus.setBonusPoolId(mallObj.getBonusPoolId());
                    //objMallExpireBonus.setBonusPoolName ( mallObj.getp());
                    objMallExpireBonus.setUpdateTime(currentTime);
                    objMallExpireBonus.setSurplusBonus(syBonus);
                    objMallExpireBonus.setMemberId(mallCardObj.getId());
                    objMallExpireBonus.setBonusClearRuleId(bonusClearRule.getId());
                    objMallExpireBonus.setBonusClearRuleVersion(bonusClearRule.getUpVersion());

                    //endregion
                    response.add(objMallExpireBonus);
                    bonusTotalCount = syBonus;
                }
                myi++;
            }

            if (response != null && response.size() > 0) {

                //使用
                BigDecimal usserTotalBonusUse = userTotalBonusUseAsync(mallObj.getBonusPoolId(), mallObj.getId(), LocalDateTime.now(), mallCardObj.getUserId(), mallCardObj.getId());

                for (ProjectExpireBonus mallExpireBonuse2 : response) {
                    //mallExpireBonuse2.getSurplusBonus()-usserTotalBonusUse;
                    BigDecimal mydqsy = mallExpireBonuse2.getSurplusBonus().subtract(usserTotalBonusUse);
                    //if (mydqsy < 0) {
                    if (mydqsy.compareTo(BigDecimal.ZERO) == -1) {
                        mallExpireBonuse2.setSurplusBonus(BigDecimal.ZERO);
                        usserTotalBonusUse = mydqsy.multiply(new BigDecimal(-1));
                    } else {
                        mallExpireBonuse2.setSurplusBonus(mydqsy);
                        break;
                    }
                }
            }
        } else {
            //查询当前商场的剩余可用积分
            var mallBasicSuplusTotalBonusObj = projectBasicTotalBonusRepository.getMember(mallObj.getId(), mallCardObj.getUserId());//, mallCardObj.getId());
            BigDecimal surplusBonus = mallBasicSuplusTotalBonusObj == null ? new BigDecimal("0") : mallBasicSuplusTotalBonusObj.getSurplusBonus();
            ProjectExpireBonus objMallExpireBonus = new ProjectExpireBonus();
            //region objMallExpireBonus赋值
            objMallExpireBonus.setCardNo(mallCardObj.getCardNo());
            objMallExpireBonus.setCreateTime(currentTime);
            objMallExpireBonus.setExpireTime(null);
            objMallExpireBonus.setClearEndTime(null);
            objMallExpireBonus.setMemberId(mallCardObj.getId());
            objMallExpireBonus.setUserId(mallCardObj.getUserId());
            objMallExpireBonus.setProjectId(mallObj.getId());
            //objMallExpireBonus.setMallName( mallObj.Name);
            objMallExpireBonus.setGroupId(mallObj.getGroupId());
            //objMallExpireBonus.setGroupName( mallObj.getgrGroupName);
            objMallExpireBonus.setMobile(mallCardObj.getMobile());
            objMallExpireBonus.setBizStatus(BizStatusEnum.NORMAL.getCode());
            objMallExpireBonus.setBonusPoolId(mallObj.getBonusPoolId());
            //objMallExpireBonus.setSubGroupName( mallObj.SubGroupName);
            objMallExpireBonus.setUpdateTime(currentTime);
            objMallExpireBonus.setSurplusBonus(surplusBonus);
            //endregion
            response.add(objMallExpireBonus);
        }

        var list2 = response.stream().filter(f -> f.getExpireTime() == null && f.getSurplusBonus().compareTo(new BigDecimal("0")) == 1).sorted(Comparator.comparing(ProjectExpireBonus::getId)).collect(Collectors.toList());
        //response.Where(w = > w.ExpireTime == null && w.SurplusBonus > 0).OrderBy(o = > o.ID).ToList();
        var list3 = response.stream().filter(f -> f.getExpireTime() != null && f.getSurplusBonus().compareTo(new BigDecimal("0")) == 1).sorted(Comparator.comparing(ProjectExpireBonus::getExpireTime)).collect(Collectors.toList());
        //response.Where(w = > w.ExpireTime != null && w.SurplusBonus > 0).OrderBy(o = > o.ExpireTime).ToList();

        for (var list2Obj : list2) {
            list3.add(list2Obj);
        }
        return list3;
    }

    //region 查询用户所有某商场的获得

    /**
     * 查询用户所有某商场的获得
     */
    private BigDecimal userTotalBonusAsync(long bonusPoolId, long projectId, LocalDateTime clearEndTime, long userId, long mallCardId, LocalDateTime createTime, Long bonusHistoryUserId, LocalDateTime startClearEndTime, long myHistoryMaxBonusHistoryUserId) {
        BigDecimal totalBonus = new BigDecimal("0");
        long lastExecId = 0;
        while (true) {
            List<BonusHistoryUser> clearRearBonusHistoryList = new ArrayList<>();
            clearRearBonusHistoryList = bonusHistoryUserRepository.getBonusOrderMemberList(lastExecId, bonusPoolId, projectId, userId, mallCardId, clearEndTime, createTime, bonusHistoryUserId, startClearEndTime);

            if (clearRearBonusHistoryList == null || clearRearBonusHistoryList.size() == 0) {
                break;
            }
            BigDecimal sumBonus = new BigDecimal("0");
            for (BonusHistoryUser bonusHistoryUser : clearRearBonusHistoryList) {
                if (!CollectionUtils.isEmpty(bonusHistoryUser.getBonusActivityRuleInfoList())) {
                    for (BonusActivityRuleInfo mBonusActivityRuleInfo : bonusHistoryUser.getBonusActivityRuleInfoList()) {
                        if (mBonusActivityRuleInfo.getActivityClearTimeType() == ActivityClearTimeTypeEnum.NOALONECLEAR.getCode()) {
                            if (bonusHistoryUser.getIsReturnBonus() != 1) {
                                sumBonus = sumBonus.add(mBonusActivityRuleInfo.getBonus());
                            } else if (bonusHistoryUser.getIsReturnBonus() == 1 && bonusHistoryUser.getReturnBonusHistoryUserId() == 0) {
                                sumBonus = sumBonus.add(mBonusActivityRuleInfo.getBonus());
                            } else {
                                if (bonusHistoryUser.getId() < myHistoryMaxBonusHistoryUserId) {
                                    sumBonus = sumBonus.add(mBonusActivityRuleInfo.getBonus());
                                }
                            }
                        }
                    }
                } else {
                    if (bonusHistoryUser.getIsReturnBonus() != 1) {
                        sumBonus = sumBonus.add(bonusHistoryUser.getBonus());
                    } else {
                        if (bonusHistoryUser.getId() < myHistoryMaxBonusHistoryUserId) {
                            sumBonus = sumBonus.add(bonusHistoryUser.getBonus());
                        }
                    }

                }
            }
            totalBonus = totalBonus.add(sumBonus);
            lastExecId = clearRearBonusHistoryList.get(clearRearBonusHistoryList.size() - 1).getId();
        }

        return totalBonus;
    }
    //endregion

    //region 查询用户所有某商场的获得

    /**
     * 查询用户所有某商场的获得
     *
     * @param bonusPoolId
     * @param projectId
     * @param userId
     * @param mallCardId
     * @return
     */
    private BigDecimal userTotalActivityBonus(long bonusPoolId, long projectId, long userId, long mallCardId) {
        BigDecimal totalBonus = new BigDecimal("0");
        long lastExecId = 0;
        while (true) {
            var activityBonusList = activeProduceBonusRepository.getMemberIdList(lastExecId, bonusPoolId, projectId, userId, mallCardId);

            if (activityBonusList == null || activityBonusList.size() == 0) {
                break;
            }

            BigDecimal sumBonus = activityBonusList.stream().map(ActiveProduceBonus::getBonus).reduce(BigDecimal::add).get(); //activityBonusList.Sum(s => (decimal) s.Bonus);
            totalBonus = totalBonus.add(sumBonus);

            lastExecId = activityBonusList.get(activityBonusList.size() - 1).getId();
        }

        return totalBonus;
    }
    //endregion

    //region 查询用户所有某商场的使用

    /**
     * 查询用户所有某商场的使用
     */
    private BigDecimal userTotalBonusUseAsync(long bonusPoolId, long projectId, LocalDateTime clearEndTime, long userId, long memberId) {
        BigDecimal totalBonus = new BigDecimal("0");
        long lastExecId = 0;
        while (true) {
            var orderBonusList = bonusOrderRepository.getMemberIdList(lastExecId, bonusPoolId, projectId, userId, memberId, clearEndTime, 1);
            if (orderBonusList == null || orderBonusList.size() == 0) {
                break;
            }
            BigDecimal sumBonus = orderBonusList.stream().map(BonusOrder::getProduceBonus).reduce(BigDecimal::add).get();
            totalBonus = totalBonus.add(sumBonus);
            lastExecId = orderBonusList.get(orderBonusList.size() - 1).getId();
        }

        return totalBonus;
    }
    //endregion

    //endregion
}
