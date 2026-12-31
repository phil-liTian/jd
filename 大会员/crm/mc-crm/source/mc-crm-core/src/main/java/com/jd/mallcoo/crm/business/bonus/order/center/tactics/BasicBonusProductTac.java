package com.jd.mallcoo.crm.business.bonus.order.center.tactics;

import com.jd.mallcoo.crm.business.bonus.order.center.AbstractBonusOrderTacticSuper;
import com.jd.mallcoo.crm.domain.MemberEntity;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BonusOrderTaskTypeEnum;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.temporal.ChronoUnit;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class BasicBonusProductTac extends AbstractBonusOrderTacticSuper {
    @Resource
    private BasicBonusProductTac basicBonusProductTac;
    @Resource
    private BonusUseTac bonusUseTac;

    @Override
    public BizResult handling(BonusOrderTask obj, long myHistoryMaxBonusHistoryUserId, List<BonusClearRule> listbonusClearRule) {
        BizResult res = new BizResult();

        //查询历史数据的最大ID
        //long myHistoryMaxBonusHistoryUserId = bonusOrderLockBusiness.historyMaxBonusHistoryUserId(obj.getGroupId(), obj.getBonusPoolId());

        //region 参数判断
//        //todo bonusorder 不需要查询projectRepository.selectById 取 obj 的字段
//        var mallObj = projectRepository.selectById(obj.getProjectId()); // await _MallRepository.GetAsync(obj.mallID);
//        if (mallObj == null) {
//            res.setBizCode(-1);
//            res.setMsg("MallID不存在");
//            return res;
//        }
//
//        if (obj.getTaskType() != BonusOrderTaskTypeEnum.BASICBONUSPRODUCT.getCode() || obj.getBonusTime() == null || obj.getCalculateTime() == null) {
//            res.setBizCode(-1);
//            res.setMsg("参数错误，对应的类型错误");
//            return res;
//        }

        //if (obj.getBonus() < 0)
        if (obj.getBonus().compareTo(new BigDecimal("0")) == -1) {
            res.setBizCode(-1);
            res.setMsg("积分值为-1");
            return res;
        }

        if (obj.getBonus().compareTo(new BigDecimal("0")) == 0) {
            res.setBizCode(-1);
            res.setMsg("积分值为0");
            return res;
        }
//        //todo bonusorder 此处查询放到该用户的入口处，传进来。
//        var mallCard = memberRepository.getMemberId(obj.getMemberId(), obj.getBonusPoolId(), obj.getUserId(), obj.getCardNo()); //await _MallCardRepository.GetAsync(g => g.ID == obj.MallCardID);
//        if (mallCard == null) {
//            res.setBizCode(-20);
//            res.setMsg("会员未查到");
//            bonusOrderTaskRepository.deleteById(obj.getId());
//            return res;
//        }
        //endregion

        if (obj.getIsReturnBonus() == 1 && obj.getBonusHistoryUserId() > myHistoryMaxBonusHistoryUserId) {
            res = basicBonusProductTac.bonusReturunAsync(obj, myHistoryMaxBonusHistoryUserId, listbonusClearRule);
        } else {
            res = basicBonusProductTac.basicProductBonus(obj, listbonusClearRule);

        }
        return res;
    }

    //region 基础积分生产（BasicProductBonus）

    /**
     * 基础积分生产
     */
    public BizResult basicProductBonus(BonusOrderTask obj, List<BonusClearRule> listbonusClearRule) {
        BizResult res = new BizResult();

        //积分清零计划list
//        //todo bonusorder 放到最外出传进来，放在池的入口处
//        List<BonusClearRule> listbonusClearRule = bonusClearRuleRepository.getListAsync(obj.getBonusPoolId(), LocalDateTime.now());

        //记录用户商场基础积分清零表(记录)
        List<ProjectExpireBonus> mallExpireBonusList2 = new ArrayList<>();

        //region 记录用户商场基础积分清零表
        var isMallExpireBonusObj = bonusOrderBusiness.isMallExpireBonus(obj.getBonusPoolId(), obj.getUserId(), listbonusClearRule, null);
        List<ProjectExpireBonus> projectExpireBonusList1 = isMallExpireBonusObj.second;
        //是否清零计划更改（根据修改 version 判断）
        Boolean isUpdateBonusClearRule = isMallExpireBonusObj.first;
//        //todo bonusorder 此进行优化，代码实际可删除
//        if ((projectExpireBonusList1 == null || projectExpireBonusList1.size() == 0) && !isUpdateBonusClearRule) {
//            var malllist = projectRepository.getProjectList(obj.getBonusPoolId()); //await this.GetMallList(obj.SubGroupID);
////            List<MemberEntity> bonusPoolMembersList = memberRepository.getBonusPoolMembers(obj.getBonusPoolId(), obj.getUserId());
////            if (!CollectionUtils.isEmpty(bonusPoolMembersList)) {
////                for (MemberEntity memberEntity1 : bonusPoolMembersList) {
//            for (var mall : malllist) {
//                List<ProjectExpireBonus> projectExpireBonusList11 = new ArrayList<>();
//                if (mall.getId().equals(obj.getProjectId())) {
//                    projectExpireBonusList11 = projectExpireBonusList1;
//                } else {
//                    isMallExpireBonusObj = bonusOrderBusiness.isMallExpireBonus(obj.getBonusPoolId(), mall.getId(), obj.getUserId(), listbonusClearRule, null);
//                    projectExpireBonusList11 = isMallExpireBonusObj.second;
//                    isUpdateBonusClearRule = isMallExpireBonusObj.first;
//                    if (isUpdateBonusClearRule) {
//                        break;
//                    }
//
//                }
//                if (!CollectionUtils.isEmpty(projectExpireBonusList11) && projectExpireBonusList11.size() > 0) {
//                    mallExpireBonusList2.addAll(projectExpireBonusList11);
//                    continue;
//                }
//                //region 注释
////                Integer userMallBonusCount = bonusHistoryUserRepository.getCount(mall.getId(), obj.getUserId(), obj.getBonusHistoryUserId(), obj.getBonusHistoryUserId());
////                if (userMallBonusCount != null && userMallBonusCount > 0) {
////                    projectExpireBonusList1 = bonusOrderBusiness.recalculateMallExpireBonus(mall, mallCard, obj.getCreateTime(), listbonusClearRule, obj.getBonusHistoryUserId(), myHistoryMaxBonusHistoryUserId);
////                    if (!CollectionUtils.isEmpty(projectExpireBonusList1) && projectExpireBonusList1.size() > 0) {
////                        mallExpireBonusList2.addAll(projectExpireBonusList1);
////                    }
////                }
//            //endregion
//        }
////                    if (isUpdateBonusClearRule) {
////                        break;
////                    }
////                }
//
////            }
//
//        } else {
        mallExpireBonusList2 = projectExpireBonusList1;
//       }
        //是否清零计划更改（根据修改 version 判断）
        if (isUpdateBonusClearRule) {
            bonusUseTac.saveBonusOrderUserBackroll(obj);
            return res;
        }

        //endregion

        //记录用户商场基础积分清零表
        var mallExpireBonusList = mallExpireBonusList2;

        //是否是增加用户商场基础剩余积分表
        var isMallBasicSuplusTotalBonusAdd = false;

        //用户商场基础可用总积分
        var mallBasicSuplusTotalBonusObj = projectBasicTotalBonusRepository.getMember(obj.getProjectId(), obj.getUserId());//, obj.getMemberId());

        LocalDateTime currentTime = LocalDateTime.now(); //当前时间

        //region 如用户商场基础可用总积分不存在的时候赋值

        //如用户商场基础可用总积分不存在的时候赋值
        if (mallBasicSuplusTotalBonusObj == null) {
            isMallBasicSuplusTotalBonusAdd = true;

            //region mallBasicSuplusTotalBonusObj赋值
            mallBasicSuplusTotalBonusObj = new ProjectBasicTotalBonus();
            mallBasicSuplusTotalBonusObj.setBizStatus(BizStatusEnum.NORMAL.getCode());
            mallBasicSuplusTotalBonusObj.setCardNo(obj.getCardNo());
            mallBasicSuplusTotalBonusObj.setCreateTime(currentTime);
            mallBasicSuplusTotalBonusObj.setUpdateTime(currentTime);
            mallBasicSuplusTotalBonusObj.setUserId(obj.getUserId());
            mallBasicSuplusTotalBonusObj.setMemberId(obj.getMemberId());
            mallBasicSuplusTotalBonusObj.setProjectId(obj.getProjectId());
            mallBasicSuplusTotalBonusObj.setGroupId(obj.getGroupId());
            mallBasicSuplusTotalBonusObj.setMobile(obj.getMobile());
            mallBasicSuplusTotalBonusObj.setBusinessPoolId(obj.getBonusPoolId());
            mallBasicSuplusTotalBonusObj.setSurplusBonus(obj.getBonus());
            //endregion
        }

        //endregion

        //region 判断赋值

        //判断清零计划是否有
        if (listbonusClearRule != null && listbonusClearRule.size() > 0) {
            //查找当前积分匹配的哪条清零规则；
            var objBonusClearRule = listbonusClearRule.stream().filter(w -> w.getClearEndTime().isAfter(obj.getBonusTime().plus(-1, ChronoUnit.MILLIS)) && w.getClearTime().isAfter(obj.getBonusTime().plus(-1, ChronoUnit.MILLIS))).findFirst().orElse(null);

            Boolean isAdd = true;
            for (var w : mallExpireBonusList) {
                if (w.getExpireTime() != null && w.getProjectId().equals(obj.getProjectId()) && w.getExpireTime().equals(objBonusClearRule.getClearTime()) && w.getClearEndTime().equals(objBonusClearRule.getClearEndTime())) {
                    var mySurplusBonus = w.getSurplusBonus().add(obj.getBonus());
                    w.setSurplusBonus(mySurplusBonus);
                    w.setUpdateTime(currentTime);
                    isAdd = false;
                    break;
                }
            }

            if (isAdd) {
                var objMallExpireBonus = new ProjectExpireBonus();
                //region objMallExpireBonus赋值
                objMallExpireBonus.setCardNo(obj.getCardNo());
                objMallExpireBonus.setCreateTime(currentTime);
                objMallExpireBonus.setExpireTime(objBonusClearRule.getClearTime());
                objMallExpireBonus.setClearEndTime(objBonusClearRule.getClearEndTime());
                objMallExpireBonus.setMemberId(0L);
                objMallExpireBonus.setUserId(obj.getUserId());
                objMallExpireBonus.setProjectId(obj.getProjectId());
                objMallExpireBonus.setGroupId(obj.getGroupId());
                objMallExpireBonus.setMobile(obj.getMobile());
                objMallExpireBonus.setBizStatus(BizStatusEnum.NORMAL.getCode());
                objMallExpireBonus.setBonusPoolId(obj.getBonusPoolId());
                objMallExpireBonus.setUpdateTime(currentTime);
                objMallExpireBonus.setSurplusBonus(obj.getBonus());
                objMallExpireBonus.setBonusClearRuleId(objBonusClearRule.getId());
                objMallExpireBonus.setBonusClearRuleVersion(objBonusClearRule.getUpVersion());
                //endregion
                mallExpireBonusList.add(objMallExpireBonus);
            }
        } else {
            if (mallExpireBonusList.stream().anyMatch(w -> w.getExpireTime() == null && w.getProjectId().equals(obj.getProjectId()))) {
                var mySurplusBonus = mallExpireBonusList.get(0).getSurplusBonus().add(obj.getBonus());
                mallExpireBonusList.get(0).setSurplusBonus(mySurplusBonus);
                mallExpireBonusList.get(0).setUpdateTime(currentTime);
            } else {
                var objMallExpireBonus = new ProjectExpireBonus();
                //region objMallExpireBonus 赋值
                objMallExpireBonus.setCardNo(obj.getCardNo());
                objMallExpireBonus.setCreateTime(currentTime);
                objMallExpireBonus.setExpireTime(null);
                objMallExpireBonus.setClearEndTime(null);
                objMallExpireBonus.setMemberId(0L);
                objMallExpireBonus.setUserId(obj.getUserId());
                objMallExpireBonus.setProjectId(obj.getProjectId());
                objMallExpireBonus.setGroupId(obj.getGroupId());
                objMallExpireBonus.setMobile(obj.getMobile());
                objMallExpireBonus.setBizStatus(BizStatusEnum.NORMAL.getCode());
                objMallExpireBonus.setBonusPoolId(obj.getBonusPoolId());
                objMallExpireBonus.setUpdateTime(currentTime);
                objMallExpireBonus.setSurplusBonus(obj.getBonus());
                mallExpireBonusList.add(objMallExpireBonus);
                //endregion
            }
        }

        //endregion

        //插入数据库
        basicBonusProductTac.saveBasicProductBonus(obj, mallExpireBonusList, currentTime, isMallBasicSuplusTotalBonusAdd, mallBasicSuplusTotalBonusObj);

        return res;
    }

    //region 事物处理，插入数据库

    /**
     * 事物处理，插入数据库
     */
    //@Transactional(rollbackFor = Exception.class)
    public void saveBasicProductBonus(BonusOrderTask obj, List<ProjectExpireBonus> mallExpireBonusList, LocalDateTime currentTime, boolean isMallBasicSuplusTotalBonusAdd, ProjectBasicTotalBonus mallBasicSuplusTotalBonusObj) {
        //region 事物处理，插入数据库

        //region mallExpireBonuse 数据入库

        for (var mallExpireBonuse : mallExpireBonusList) {
            if (mallExpireBonuse.getId() == null || mallExpireBonuse.getId() == 0) {
                if (mallExpireBonuse.getSurplusBonus().compareTo(new BigDecimal("0")) == 1) {
                    projectExpireBonusRepository.updateByQuery(obj.getBonusPoolId(), mallExpireBonuse, currentTime, obj, mallExpireBonuse.getSurplusBonus());
                }
            } else {
                //if (mallExpireBonuse.SurplusBonus <= 0)
                if (mallExpireBonuse.getSurplusBonus().compareTo(new BigDecimal("0")) == -1 || mallExpireBonuse.getSurplusBonus().compareTo(new BigDecimal("0")) == 0) {
                    projectExpireBonusRepository.logDeleteOne(mallExpireBonuse.getId());
                } else {
                    if (mallExpireBonuse.getUpdateTime().equals(currentTime)) {
                        projectExpireBonusRepository.updateIncurplusBonusById(mallExpireBonuse.getId(), obj.getBonus(), currentTime);
                    }
                }
            }
        }

        //endregion

        //region MallBasicSuplusTotalBonus数据入库

        if (isMallBasicSuplusTotalBonusAdd) {
            projectBasicTotalBonusRepository.insert(mallBasicSuplusTotalBonusObj);
        } else {
            var mySuplusTotalBonus = mallBasicSuplusTotalBonusObj.getSurplusBonus().add(obj.getBonus());
            mallBasicSuplusTotalBonusObj.setSurplusBonus(mySuplusTotalBonus);
            mallBasicSuplusTotalBonusObj.setUpdateTime(currentTime);
            projectBasicTotalBonusRepository.updateone(mallBasicSuplusTotalBonusObj.getId(), obj.getBonus(), currentTime, (long) 1);
        }

        //endregion

        //清除任务表任务
        if (obj.getId() != null) {
            if (obj.getId() != 0) {
                bonusOrderTaskRepository.deleteById(obj.getId());
            }
        }
        //endregion

    }
    //endregion

    //endregion

    //region BonusReturun

    public BizResult bonusReturunAsync(BonusOrderTask obj, long myHistoryMaxBonusHistoryUserId, List<BonusClearRule> listbonusClearRule) {
        BizResult res = new BizResult();

        if (obj.getBonusHistoryUserId() == 0) {
            res = basicBonusProductTac.basicProductBonus(obj, listbonusClearRule);
            return res;
        }

        var parentBonusHistory = bonusHistoryUserRepository.getById(obj.getReturnBonusHistoryUserId());
        if (parentBonusHistory == null) {
            res = basicBonusProductTac.basicProductBonus(obj, listbonusClearRule);
            return res;
        }

        var bonusOrderList = bonusOrderRepository.getMemberIdReturnBonusList(obj.getBonusPoolId(), obj.getUserId(), obj.getMemberId(), parentBonusHistory.getId());
        //await _BonusOrderRepository.GetListAsync(g => g.SubGroupID == mallObj.SubGroupID && g.BonusHistoryUserID == parentBonusHistory.ID && g.UserID == obj.UserID && g.MallCardID == obj.MallCardID && g.Status == Status.Normal);
        if (bonusOrderList == null || bonusOrderList.size() == 0) {
            res = basicBonusProductTac.basicProductBonus(obj, listbonusClearRule);
            return res;
        }

        BigDecimal bonusOrderSumBonus = bonusOrderList.get(0).getConsumeBonus();  //(decimal) bonusOrderList[0].ConsumeBonus; //bonusOrderList.Sum(s => (decimal) s.ProduceBonus);

//        //积分清零计划list
//        var listbonusClearRule = bonusClearRuleRepository.getListAsync(obj.getBonusPoolId(), LocalDateTime.now());  //await _BonusClearRuleRepository.GetListAsync(obj.SubGroupID, DateTime.Now);

        //记录用户商场基础积分清零表(记录)
        List<ProjectExpireBonus> mallExpireBonusList2 = new ArrayList<>();

        //region 记录用户商场基础积分清零表
        var isMallExpireBonusObj = bonusOrderBusiness.isMallExpireBonus(obj.getBonusPoolId(), obj.getUserId(), listbonusClearRule, null);
        List<ProjectExpireBonus> projectExpireBonusList1 = isMallExpireBonusObj.second;
        //是否清零计划更改（根据修改 version 判断）
        Boolean isUpdateBonusClearRule = isMallExpireBonusObj.first;
//        //todo bonusorder 此进行优化，代码实际可删除
//        if ((projectExpireBonusList1 == null || projectExpireBonusList1.size() == 0) && !isUpdateBonusClearRule) {
//            var malllist = projectRepository.getProjectList(obj.getBonusPoolId()); //await this.GetMallList(obj.SubGroupID);
////            List<MemberEntity> bonusPoolMembersList = memberRepository.getBonusPoolMembers(obj.getBonusPoolId(), obj.getUserId());
////            if (!CollectionUtils.isEmpty(bonusPoolMembersList)) {
////                for (MemberEntity memberEntity1 : bonusPoolMembersList) {
//            for (var mall : malllist) {
//                List<ProjectExpireBonus> projectExpireBonusList11 = new ArrayList<>();
//                if (mall.getId().equals(obj.getProjectId())) {
//                    projectExpireBonusList11 = projectExpireBonusList1;
//                } else {
//                    isMallExpireBonusObj = bonusOrderBusiness.isMallExpireBonus(obj.getBonusPoolId(),  obj.getUserId(), listbonusClearRule, null);
//                    projectExpireBonusList11 = isMallExpireBonusObj.second;
//                    isUpdateBonusClearRule = isMallExpireBonusObj.first;
//                    if (isUpdateBonusClearRule) {
//                        break;
//                    }
//
//                }
//                if (!CollectionUtils.isEmpty(projectExpireBonusList11) && projectExpireBonusList11.size() > 0) {
//                    mallExpireBonusList2.addAll(projectExpireBonusList11);
//                    continue;
//                }
////                Integer userMallBonusCount = bonusHistoryUserRepository.getCount(mall.getId(), obj.getUserId(), obj.getBonusHistoryUserId(), obj.getBonusHistoryUserId());
////                if (userMallBonusCount != null && userMallBonusCount > 0) {
////                    projectExpireBonusList1 = bonusOrderBusiness.recalculateMallExpireBonus(mall, mallCard, obj.getCreateTime(), listbonusClearRule, obj.getBonusHistoryUserId(), myHistoryMaxBonusHistoryUserId);
////                    if (!CollectionUtils.isEmpty(projectExpireBonusList1) && projectExpireBonusList1.size() > 0) {
////                        mallExpireBonusList2.addAll(projectExpireBonusList1);
////                    }
////                }
//            }
////                    if (isUpdateBonusClearRule) {
////                        break;
////                    }
////                }
//
////            }
//
//        } else {
        mallExpireBonusList2 = projectExpireBonusList1;
//        }
        //是否清零计划更改（根据修改 version 判断）
        if (isUpdateBonusClearRule) {
            bonusUseTac.saveBonusOrderUserBackroll(obj);
            return res;
        }

        //endregion


        //添加或修改基础积分
        List<ProjectBasicTotalBonus> projectBasicSuplusTotalBonusListAddUpdate = new ArrayList<>();

        LocalDateTime currentTime = LocalDateTime.now();
        List<BonusOrder> saveActiveProduceBonus = new ArrayList<>();
        for (var bonusOrder : bonusOrderList) {
            if (bonusOrder.getProduceBonusType() == 1) {
                //region AddUpdteMallBasicSuplusTotalBonus

                var myMallBasicSuplusTotalBonusListAddUpdate = projectBasicSuplusTotalBonusListAddUpdate.stream().filter(f -> f.getProjectId().equals(bonusOrder.getProduceProjectId())).findFirst().orElse(null);

                if (myMallBasicSuplusTotalBonusListAddUpdate == null) {
                    var mallBasicSuplusTotalBonusObj = projectBasicTotalBonusRepository.getMember(bonusOrder.getProduceProjectId(), obj.getUserId());//, obj.getMemberId());

                    if (mallBasicSuplusTotalBonusObj == null) {
                        ProjectBasicTotalBonus addProjectBasicTotalBonus = new ProjectBasicTotalBonus();
                        addProjectBasicTotalBonus.setBizStatus(BizStatusEnum.NORMAL.getCode());
                        addProjectBasicTotalBonus.setCardNo(obj.getCardNo());
                        addProjectBasicTotalBonus.setCreateTime(currentTime);
                        addProjectBasicTotalBonus.setUpdateTime(currentTime);
                        addProjectBasicTotalBonus.setUserId(obj.getUserId());
                        addProjectBasicTotalBonus.setMemberId(obj.getMemberId());
                        addProjectBasicTotalBonus.setProjectId(bonusOrder.getProduceProjectId());
                        addProjectBasicTotalBonus.setGroupId(obj.getGroupId());
                        addProjectBasicTotalBonus.setMobile(obj.getMobile());
                        addProjectBasicTotalBonus.setBusinessPoolId(obj.getBonusPoolId());
                        addProjectBasicTotalBonus.setSurplusBonus(bonusOrder.getProduceBonus());

                        projectBasicSuplusTotalBonusListAddUpdate.add(addProjectBasicTotalBonus);
                    } else {
                        mallBasicSuplusTotalBonusObj.setSurplusBonus(mallBasicSuplusTotalBonusObj.getSurplusBonus().add(bonusOrder.getProduceBonus()));
                        projectBasicSuplusTotalBonusListAddUpdate.add(mallBasicSuplusTotalBonusObj);
                    }
                } else {
                    myMallBasicSuplusTotalBonusListAddUpdate.setSurplusBonus(myMallBasicSuplusTotalBonusListAddUpdate.getSurplusBonus().add(bonusOrder.getProduceBonus()));
                }


                //endregion

                if (listbonusClearRule != null && listbonusClearRule.size() > 0) {
                    LocalDateTime myExpireTime = bonusOrder.getExpireTime();
                    LocalDateTime myClearEndTime = bonusOrder.getClearEndTime();
                    Long myBonusClearRuleId = bonusOrder.getBonusClearRuleId();
                    Long myBonusClearRuleVersion = bonusOrder.getBonusClearRuleVersion();

                    //当查询回滚的积分的清零时间小于当前时间的时候，取符合规则的清零时间

                    //region 当查询回滚的积分的清零时间小于当前时间的时候，取符合规则的清零时间
                    if (myExpireTime != null) {
                        if (myExpireTime.isBefore(LocalDateTime.now())) {
                            //var objBonusClearRule = listbonusClearRule.FirstOrDefault(w => w.ClearEndTime >= obj.BonusTime && w.ClearTime >= obj.BonusTime); //listbonusClearRule[0];
                            var objBonusClearRule = listbonusClearRule.stream().filter(w -> w.getClearEndTime().isAfter(obj.getBonusTime().plus(-1, ChronoUnit.MILLIS)) && w.getClearTime().isAfter(obj.getBonusTime().plus(-1, ChronoUnit.MILLIS))).findFirst().orElse(null);
                            myExpireTime = objBonusClearRule.getClearTime();
                            myClearEndTime = objBonusClearRule.getClearEndTime();
                            myBonusClearRuleId = objBonusClearRule.getId();
                            myBonusClearRuleVersion = objBonusClearRule.getUpVersion();
                        }
                    }
                    //endregion

                    //region 当前清零规则发生变化的时候
                    if (!bonusOrder.getBonusClearRuleVersion().equals(listbonusClearRule.get(0).getUpVersion())) {
                        //查找当前积分匹配的哪条清零规则；
                        var objBonusClearRule = listbonusClearRule.stream().filter(w -> w.getClearEndTime().isAfter(obj.getBonusTime().plus(-1, ChronoUnit.MILLIS)) && w.getClearTime().isAfter(obj.getBonusTime().plus(-1, ChronoUnit.MILLIS))).findFirst().orElse(null);
                        myExpireTime = objBonusClearRule.getClearTime();
                        myClearEndTime = objBonusClearRule.getClearEndTime();
                        myBonusClearRuleId = objBonusClearRule.getId();
                        myBonusClearRuleVersion = objBonusClearRule.getUpVersion();
                    }
                    //endregion

                    Boolean isAdd = true;

                    for (var w : mallExpireBonusList2) {
                        if (w.getExpireTime() != null && w.getProjectId().equals(bonusOrder.getProduceProjectId()) && w.getExpireTime().equals(myExpireTime) && w.getClearEndTime().equals(myClearEndTime)) {
                            w.setSurplusBonus(w.getSurplusBonus().add(bonusOrder.getProduceBonus()));
                            w.setUpdateTime(currentTime);
                            isAdd = false;
                            break;
                        }
                    }

                    if (isAdd) {
                        //region mallExpireBonusList2.Add

                        ProjectExpireBonus objMallExpireBonus = new ProjectExpireBonus();
                        objMallExpireBonus.setCardNo(obj.getCardNo());
                        objMallExpireBonus.setCreateTime(currentTime);
                        objMallExpireBonus.setExpireTime(myExpireTime);
                        objMallExpireBonus.setClearEndTime(myClearEndTime);
                        objMallExpireBonus.setMemberId(obj.getMemberId());
                        objMallExpireBonus.setUserId(obj.getUserId());
                        objMallExpireBonus.setProjectId(bonusOrder.getProduceProjectId());
                        objMallExpireBonus.setGroupId(obj.getGroupId());
                        objMallExpireBonus.setMobile(obj.getMobile());
                        objMallExpireBonus.setBizStatus(BizStatusEnum.NORMAL.getCode());
                        objMallExpireBonus.setBonusPoolId(obj.getBonusPoolId());
                        objMallExpireBonus.setUpdateTime(currentTime);
                        objMallExpireBonus.setSurplusBonus(bonusOrder.getProduceBonus());
                        objMallExpireBonus.setBonusClearRuleId(myBonusClearRuleId);
                        objMallExpireBonus.setBonusClearRuleVersion(myBonusClearRuleVersion);
                        mallExpireBonusList2.add(objMallExpireBonus);

                        //endregion
                    }
                } else {
                    //region 当没有清零规则的时候
                    Boolean isAdd = true;

                    for (var mallExpireBonuse : mallExpireBonusList2) {
                        if (mallExpireBonuse.getProjectId().equals(bonusOrder.getProduceProjectId()) && mallExpireBonuse.getExpireTime() == null) {
                            mallExpireBonuse.setSurplusBonus(mallExpireBonuse.getSurplusBonus().add(bonusOrder.getProduceBonus()));
                            mallExpireBonuse.setUpdateTime(currentTime);
                            isAdd = false;
                            break;
                        }
                    }

                    if (isAdd) {
                        //region mallExpireBonusList2.Add
                        ProjectExpireBonus addProjectExpireBonus = new ProjectExpireBonus();
                        addProjectExpireBonus.setCardNo(obj.getCardNo());
                        addProjectExpireBonus.setCreateTime(currentTime);
                        addProjectExpireBonus.setExpireTime(null);
                        addProjectExpireBonus.setClearEndTime(null);
                        addProjectExpireBonus.setMemberId(obj.getMemberId());
                        addProjectExpireBonus.setUserId(obj.getUserId());
                        addProjectExpireBonus.setProjectId(bonusOrder.getProduceProjectId());
                        addProjectExpireBonus.setGroupId(obj.getGroupId());
                        addProjectExpireBonus.setMobile(obj.getMobile());
                        addProjectExpireBonus.setBizStatus(BizStatusEnum.NORMAL.getCode());
                        addProjectExpireBonus.setBonusPoolId(obj.getBonusPoolId());
                        addProjectExpireBonus.setUpdateTime(currentTime);
                        addProjectExpireBonus.setSurplusBonus(bonusOrder.getProduceBonus());
                        mallExpireBonusList2.add(addProjectExpireBonus);
                        //endregion
                    }
                    //endregion
                }
            } else {
                //region _ActiveProduceBonusRepository.InsertAsync
                saveActiveProduceBonus.add(bonusOrder);
                // activeProduceBonusRepository.insert(bonusOrder, obj, mallObj, mallCard, currentTime);
                //endregion
            }
        }
        //插入数据库
        basicBonusProductTac.saveBonusReturunAsync(obj, saveActiveProduceBonus, currentTime, mallExpireBonusList2, projectBasicSuplusTotalBonusListAddUpdate, bonusOrderList, bonusOrderSumBonus, parentBonusHistory, myHistoryMaxBonusHistoryUserId, listbonusClearRule);
        return res;
    }

    //region 事务开始 saveBonusReturunAsync
    //@Transactional(rollbackFor = Exception.class)
    public void saveBonusReturunAsync(BonusOrderTask obj, List<BonusOrder> saveActiveProduceBonus, LocalDateTime currentTime, List<ProjectExpireBonus> mallExpireBonusList2,
                                      List<ProjectBasicTotalBonus> projectBasicSuplusTotalBonusListAddUpdate, List<BonusOrder> bonusOrderList,
                                      BigDecimal bonusOrderSumBonus, BonusHistoryUser parentBonusHistory, long myHistoryMaxBonusHistoryUserId, List<BonusClearRule> listbonusClearRule) {

        //region 事务开始

        if (!CollectionUtils.isEmpty(saveActiveProduceBonus)) {
            for (var mysaveActiveProduceBonus : saveActiveProduceBonus) {
                activeProduceBonusRepository.insert(mysaveActiveProduceBonus, obj, currentTime);
            }
        }

        //region mallExpireBonuse 数据入库

        for (var mallExpireBonuse : mallExpireBonusList2) {
            if (mallExpireBonuse.getId() == null || mallExpireBonuse.getId() == 0) {
                if (mallExpireBonuse.getSurplusBonus().compareTo(new BigDecimal(0)) == 1) {

                    projectExpireBonusRepository.insertUpdate_r(mallExpireBonuse);
                }
            } else {
                if (mallExpireBonuse.getSurplusBonus().compareTo(new BigDecimal("0")) == -1 || mallExpireBonuse.getSurplusBonus().compareTo(new BigDecimal("0")) == -0)//SurplusBonus <= 0)
                {
                    projectExpireBonusRepository.logDeleteOne(mallExpireBonuse.getId());
                } else {
                    if (mallExpireBonuse.getUpdateTime().equals(currentTime)) {
                        projectExpireBonusRepository.updateById(mallExpireBonuse.getId(), mallExpireBonuse.getSurplusBonus(), currentTime);
                    }
                }
            }
        }


        //endregion

        //region projectBasicSuplusTotalBonusListAddUpdate

        for (var mallBasicSuplusTotalBonuse : projectBasicSuplusTotalBonusListAddUpdate) {
            if (mallBasicSuplusTotalBonuse == null || mallBasicSuplusTotalBonuse.getId() == 0) {
                //await _MallBasicSuplusTotalBonusRepository.InsertAsync(mallBasicSuplusTotalBonuse, writeConcern: WriteConcern.Acknowledged);
                projectBasicTotalBonusRepository.insert(mallBasicSuplusTotalBonuse);
            } else {
                projectBasicTotalBonusRepository.updateone(mallBasicSuplusTotalBonuse);
            }
        }

        //endregion

        var bonusOrderIds = bonusOrderList.stream().map(m -> m.getId()).distinct().collect(Collectors.toList());
        bonusOrderRepository.updateMany(bonusOrderIds, BizStatusEnum.FREEZED.getCode(), currentTime, "回滚置为无效，此条记录不能删除，要参与计算");
        //region 判断是否退完如果没有退完，增加一笔积分使用在BonusOrderTask中

        if (bonusOrderSumBonus.compareTo(obj.getBonus()) == 1) {
            callBonusUseTac(parentBonusHistory, bonusOrderSumBonus, obj.getBonus(), myHistoryMaxBonusHistoryUserId, listbonusClearRule);
        }

        //endregion

        //清除任务表任务
        if (obj.getId() != null) {
            if (obj.getId() != 0) {
                bonusOrderTaskRepository.deleteById(obj.getId());
            }
        }
        //endregion 事务结束
    }
    //endregion

    //endregion

    //region 调用积分使用

    /**
     * 调用积分使用
     */
    private void callBonusUseTac(BonusHistoryUser parentBonusHistory, BigDecimal bonusOrderSumBonus, BigDecimal myBonus, long myHistoryMaxBonusHistoryUserId, List<BonusClearRule> listbonusClearRule) {
        BigDecimal mybonusOrderSumBonus = bonusOrderSumBonus.subtract(myBonus);
        BonusOrderTask bonusOrderTaskObj = new BonusOrderTask();
        bonusOrderTaskObj.setId(0L);
        bonusOrderTaskObj.setBonusPoolId(parentBonusHistory.getBonusPoolId());
        bonusOrderTaskObj.setProjectId(parentBonusHistory.getProjectId());
        bonusOrderTaskObj.setBonusTime(parentBonusHistory.getBonusTime());
        bonusOrderTaskObj.setBonus(new BigDecimal("-" + mybonusOrderSumBonus.toString()));
        bonusOrderTaskObj.setTaskType(BonusOrderTaskTypeEnum.BONUSUSE.getCode());
        bonusOrderTaskObj.setUserId(parentBonusHistory.getUserId());
        bonusOrderTaskObj.setBonusAction(parentBonusHistory.getBonusAction());
        bonusOrderTaskObj.setActionName(parentBonusHistory.getActionName());
        bonusOrderTaskObj.setBonusHistoryUserId(parentBonusHistory.getId());
        bonusOrderTaskObj.setUsableBonus(parentBonusHistory.getUseableBonus());
        bonusOrderTaskObj.setMobile(parentBonusHistory.getMobile());
        bonusOrderTaskObj.setCardNo(parentBonusHistory.getCardNo());
        bonusOrderTaskObj.setBizDesc(parentBonusHistory.getBhuDesc());
        bonusOrderTaskObj.setGroupId(parentBonusHistory.getGroupId());
        bonusOrderTaskObj.setMemberId(parentBonusHistory.getMemberId());
        bonusOrderTaskObj.setCreateTime(parentBonusHistory.getCreateTime());
        bonusOrderTaskObj.setCalculateTime(parentBonusHistory.getCalculateTime());
        bonusOrderTaskObj.setUpdateTime(LocalDateTime.now());
        bonusOrderTaskObj.setReturnBonusHistoryUserId(parentBonusHistory.getReturnBonusHistoryUserId());
        bonusOrderTaskObj.setIsReturnAccomplish(parentBonusHistory.getIsReturnAccomplish());
        bonusOrderTaskObj.setIsReturnBonus(parentBonusHistory.getIsReturnBonus());
        bonusUseTac.handling(bonusOrderTaskObj, myHistoryMaxBonusHistoryUserId, listbonusClearRule);
    }
    //endregion
}
