package com.jd.mallcoo.crm.service;

import cn.hutool.core.collection.ListUtil;
import com.jd.mallcoo.crm.business.ladder.center.MallCardUpDeManager;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.api.MemberCodeEnum;
import com.jd.mallcoo.crm.contract.request.InsertMemberUpdeTaskRequest;
import com.jd.mallcoo.crm.contract.response.dto.MallCardUpDeDTO;
import com.jd.mallcoo.crm.domain.GradeChangeRuleDeEntity;
import com.jd.mallcoo.crm.domain.GradeChangeRuleEntity;
import com.jd.mallcoo.crm.domain.GradeChangeRuleUPEntity;
import com.jd.mallcoo.crm.domain.MemberEntity;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.objmapping.GradeChangeRuleDeEntityMapping;
import com.jd.mallcoo.crm.pojo.BonusHistoryUser;
import com.jd.mallcoo.crm.pojo.ConsBonusHistory;
import com.jd.mallcoo.crm.pojo.MemberUpdeTask;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.crm.repository.dao.ConsBonusHistoryMapper;
import com.jd.mallcoo.crm.repository.dao.GradeChangeRuleMapper;
import com.jd.mallcoo.crm.repository.dao.MemberUpdeTaskMapper;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.Callable;
import java.util.concurrent.ExecutorService;
import java.util.stream.Collectors;

@Service
public class MallCardUpService {

    private Logger logger = LoggerFactory.getLogger(getClass());

    //region 仓储

    @Resource
    private MemberUpdeTaskMapper memberUpdeTaskMapper;
    @Resource
    private MallCardUpDeManager mallCardUpDeManager;
    @Resource
    private MemberRepository memberRepository;
    @Resource
    private ConsBonusHistoryMapper consBonusHistoryMapper;
    @Resource
    private MemberUpDeTaskRepository memberUpdeTaskRepository;
    @Resource
    private MemberUpgradeDowngradeService memberUpgradeDowngradeService;
    @Resource
    private MemberPreDeTaskRepository memberPreDeTaskRepository;
    @Resource
    private BonusHistoryUserRepository bonusHistoryUserRepository;
    @Resource
    private GradeRecordRepository gradeRecordRepository;
    @Resource
    private ProjectRepository projectRepository;

    @Resource
    private GradeChangeRuleRepository gradeChangeRuleRepository;

    @Resource
    private GradeChangeRuleMapper gradeChangeRuleMapper;

    @Resource
    private GradeConditionShopRepository gradeConditionShopRepository;

    @Resource(name = "gradeUpThreadPoolTwo")
    private ExecutorService gradeUpThreadPoolTwo;

    //endregion

    //region 升级作业

    /**
     * 升级作业
     */
    public void memberUpJob() throws InterruptedException {
        //判断是否在降级
        var isMallCardDeLock = mallCardUpDeManager.mallCardDeLockIsLock();
        if (isMallCardDeLock) {
            Thread.sleep(30000);
            return;
        }

        LocalDateTime myLocalDate = LocalDateTime.now().plusSeconds(-1);
        //查询升级task
        var list = memberUpdeTaskMapper.getMemberUpdeTaskList(myLocalDate);
        //region 测试现加到时候要去除
        //todo 测试现加到时候要去除
//        list = list.stream().filter(f -> f.getMemberPoolId() != 147L).collect(Collectors.toList());
        //endregion
        if (list == null || list.size() == 0) {
            return;
        }

        Map<String, MemberUpdeTask> dic = new LinkedHashMap<>();

        Map<Long, List<GradeChangeRuleEntity>> dic_gradeChangeRule = new LinkedHashMap<>();
        Map<Long, List<GradeChangeRuleDeEntity>> dic_gradeChangeRule_de = new LinkedHashMap<>();

        Map<Long, List<GradeChangeRuleUPEntity>> dic_gradeChangeRule_Up = new LinkedHashMap<>();

        for (var item2 : list) {
            var key = "" + item2.getMemberPoolId().toString() + "_" + item2.getUserId().toString();
            if (!dic.containsKey(key)) {
                dic.put(key, item2);
            }

            if (!dic_gradeChangeRule.containsKey(item2.getMemberPoolId())) {
                List<GradeChangeRuleEntity> gradeChangeRuleEntities = gradeChangeRuleMapper.selectByBusinessPoolId(item2.getMemberPoolId());
                if (CollectionUtils.isEmpty(gradeChangeRuleEntities)) {
                    gradeChangeRuleEntities = new ArrayList<>();
                }
                dic_gradeChangeRule.put(item2.getMemberPoolId(), gradeChangeRuleEntities);
                var gradeChangeRuleEntities_de = gradeChangeRuleEntities.stream().filter(f -> f.getGradeType() == GradeTypeEnum.DEGRADE.getCode()).collect(Collectors.toList());
                List<GradeChangeRuleDeEntity> gradeChangeRuleDeList1 = GradeChangeRuleDeEntityMapping.toGradeChangeRuleDeEntity(gradeChangeRuleEntities_de, gradeConditionShopRepository);
                dic_gradeChangeRule_de.put(item2.getMemberPoolId(), gradeChangeRuleDeList1);

                var gradechangerulelist_up = gradeChangeRuleEntities.stream().filter(f -> f.getGradeType() == GradeTypeEnum.UPGRADE.getCode()).collect(Collectors.toList());
                List<GradeChangeRuleUPEntity> GradeChangeRuleUPList = GradeChangeRuleDeEntityMapping.ToGradeChangeRuleUPEntity(gradechangerulelist_up, gradeConditionShopRepository);
                dic_gradeChangeRule_Up.put(item2.getMemberPoolId(), GradeChangeRuleUPList);
            }


        }
        List<MemberUpdeTask> list2 = new ArrayList<>(dic.values());

        //获取当前时间
        LocalDateTime myDate = LocalDateTime.now();
//        for (var item : list) {
//            memberUpRun(item, myDate);
//        }

        //region 升级开启多线程
        try {
            List<List<MemberUpdeTask>> split = ListUtil.split(list2, list2.size() / 25 + 1);
            List<Callable<Object>> callables = new ArrayList<>();
            for (List<MemberUpdeTask> tasks : split) {
                Callable<Object> callable = () -> {
                    for (MemberUpdeTask task : tasks) {
                        memberUpRun(task, myDate, dic_gradeChangeRule.get(task.getMemberPoolId()), dic_gradeChangeRule_Up.get(task.getMemberPoolId()), dic_gradeChangeRule_de.get(task.getMemberPoolId()));
                    }
                    return true;
                };
                callables.add(callable);
            }
            // 等待所有任务执行完成
            gradeUpThreadPoolTwo.invokeAll(callables);
        } catch (Exception exception) {
            logger.error("memberUpRun exception", exception);
        }
        //endregion
    }

    //region memberUpRun
    private void memberUpRun(MemberUpdeTask item, LocalDateTime myDate, List<GradeChangeRuleEntity> gradeChangeRuleEntityList, List<GradeChangeRuleUPEntity> gradeChangeRuleUPEntityList, List<GradeChangeRuleDeEntity> gradeChangeRuleDeEntityList) {
        try {
            if (myDate.getHour() == 0 && myDate.getMinute() >= 0 && myDate.getMinute() <= 1) {
                //判断是否在降级
                var myIsMallCardDeLock = mallCardUpDeManager.mallCardDeLockIsLock();
                if (myIsMallCardDeLock) {
                    //break;
                    return;
                }
            }

            int mybusinessType = 1;
            String mybusinessName = "其他";
            if (!StringUtils.isEmpty(item.getRefid())) {
                if (item.getBonusAction().equals(BonusActionEnum.COST.getCode())) {
                    mybusinessName = "消费";
                } else {
                    mybusinessName = "积分";
                }
            }

            BizResult<MallCardUpDeDTO> result = null;

            MemberEntity mallCard = memberRepository.getMemberEntityPoolIdAndUserIdNormal(item.getMemberPoolId(), item.getUserId(), 0);
            //region 判断当前的计算任务非消费积分情况下，如果规则配置的只是计算消费相关情况下，直接返回，不要再进行计算了
            if (!item.getBonusAction().equals(BonusActionEnum.COST.getCode()) && !item.getBonusAction().equals(BonusActionEnum.COST_RETURN.getCode())) {
                boolean isBonusJs = false;
                for (var gradeRule : gradeChangeRuleEntityList) {
                    if (gradeRule.getGradeType().equals(GradeTypeEnum.UPGRADE.getCode())) {
                        for (var gradeCondition : gradeRule.getGradeConditions()) {
                            if (gradeCondition.getUpgradeCondition().equals(UpGradeConditionEnum.BONUSGREATER.getCode())) {
                                isBonusJs = true;
                                continue;
                            }
                        }
                        if (isBonusJs) {
                            continue;
                        }
                    }
                }
                if (!isBonusJs) {

                    //添加降级Task
                    if (mallCard != null) {
                        memberPreDeTaskRepository.insertMallCardPreDeTask(item.getMemberPoolId(), mallCard, item.getOrderTime(), item.getCalculateTime());
                    }

                    memberUpdeTaskRepository.update(item.getId(), (item.getRunNumber() + 1), "没有命中规则，规则只设置了相关消费的计算", SyncStateEnum.FAIL.getCode());
                    return;
                }
            }
            //endregion

            if (mallCard != null) {
                //region 正常升级
                if (item.getUpdeTaskType() == UpDeTaskTypeEnum.NORMAL.getCode()) {

                    BonusHistoryUser bonusHistoryUserListone = bonusHistoryUserRepository.getDeBackrollBonusHistoryOne(mallCard.getMemberPoolId(), mallCard.getUserId(), item.getCalculateTime());

                    var gradeRecordOne = gradeRecordRepository.getOneGradeRecord(mallCard.getMemberPoolId(), mallCard.getUserId(), mallCard.getId(), item.getCalculateTime());
                    //region 降级重算
                    //if ((item.getCalculateTime().isBefore(LocalDateTime.now().toLocalDate().atTime(0, 0, 0)) || bonusHistoryUserListone != null) && !item.getIsUpdeRetry()) {
                    //if ((item.getCalculateTime().isBefore(LocalDateTime.now().toLocalDate().atTime(0, 0, 0)) || bonusHistoryUserListone != null || gradeRecordOne != null)) {
                    if ((bonusHistoryUserListone != null || gradeRecordOne != null)) {
                        //降级计算
                        boolean respre = mallCardUpDeManager.mallCardDeBackrollAsync(item.getProjectId(), "", mallCard, false, item.getOrderTime(), item.getCalculateTime(), item.getProjectId(), false, item.getRefid(), mybusinessType, mybusinessName, gradeChangeRuleEntityList, gradeChangeRuleUPEntityList, gradeChangeRuleDeEntityList);
                        //region 注释
//                            if (!respre) {
//                                //如果发生降级计算的时候，查看当前的时间之后是否有消费记录，如果有再
//                                List<BonusHistoryUser> bonusHistoryUserList = bonusHistoryUserRepository.getDeBackrollBonusHistoryList(mallCard.getBonusPoolId(), mallCard.getUserId(), item.getCalculateTime(), null);
//
//                                //var bonusHistoryUserList = await bonusHistoryUserRepo.GetListAsync(t => t.UserID == mallCard.UserID && t.SubGroupID == mallCard.SubGroupID && t.CalculateTime >= item.CalculateTime && t.Bonus != 0, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
//                                if (!CollectionUtils.isEmpty(bonusHistoryUserList)) {
//                                    for (BonusHistoryUser bonusHistoryUser : bonusHistoryUserList) {
//                                        MemberUpdeTask memberUpdeTaskInsert = new MemberUpdeTask();
//                                        memberUpdeTaskInsert.setGroupId(mallCard.getGroupId());
//                                        memberUpdeTaskInsert.setMemberPoolId(mallCard.getMemberPoolId());
//                                        memberUpdeTaskInsert.setProjectId(bonusHistoryUser.getProjectId());
//                                        memberUpdeTaskInsert.setUserId(mallCard.getUserId());
//                                        memberUpdeTaskInsert.setUpdeTaskType(UpDeTaskTypeEnum.NORMAL.getCode());
//                                        memberUpdeTaskInsert.setOrderTime(LocalDateTime.now());
//                                        memberUpdeTaskInsert.setCalculateTime(bonusHistoryUser.getCalculateTime());
//                                        memberUpdeTaskInsert.setIsUpdeRetry(true);
//                                        memberUpdeTaskInsert.setIsUpLimit(false);
//                                        memberUpdeTaskInsert.setBonusAction(bonusHistoryUser.getBonusAction());
//                                        memberUpdeTaskInsert.setCreateTime(LocalDateTime.now());
//                                        memberUpdeTaskInsert.setUpdateTime(LocalDateTime.now());
//                                        memberUpdeTaskInsert.setBizStatus(BizStatusEnum.NORMAL.getCode());
//                                        memberUpdeTaskMapper.insert(memberUpdeTaskInsert);
//                                    }
//                                }
//                            }
                        //endregion
                        result = new BizResult<>();
                        result.setBizCode(1);
                        result.setMsg("升降级重算");
                    } else {
                        result = mallCardUpDeManager.mallCardUp(item.getMemberPoolId(), item.getProjectId(), "", item.getUserId(), item.getOrderTime(), item.getCalculateTime(), null, null, false, false, null, null, mallCard, item.getIsUpdeRetry(), item.getIsUpLimit(), item.getBonusAction(), null, item.getProjectId(), mallCard.getMemberCardConfigId(), item.getRefid(), mybusinessType, mybusinessName, gradeChangeRuleUPEntityList);
                    }
                    //endregion
                }
                //退货退积分重算
                else if (item.getUpdeTaskType() == UpDeTaskTypeEnum.RECALCULATE.getCode()) {

                    mybusinessName = "消费";
                    //region 退货退积分重算
                    ConsBonusHistory consumeBonus = consBonusHistoryMapper.selectById(item.getConsumeBonusId());
                    if (consumeBonus == null) {
                        memberUpdeTaskRepository.update(item.getId(), (item.getRunNumber() + 1), "用户消费积分信息不存在", SyncStateEnum.FAIL.getCode());
                        return;
                    }

                    //region request 赋值-注释
//                        MallCardUpDeRequest request = new MallCardUpDeRequest();
//                        request.setMemberPoolId(item.getMemberPoolId());
//                        request.setUserId(item.getUserId());
//                        request.setChangeDateTime(consumeBonus.getCreateTime());
//                        request.setProjectId(item.getProjectId());
//                        request.setProjectName("");
//                        request.setBonusPoolId(consumeBonus.getBonusPoolId());
//                        result = memberUpgradeDowngradeService.mallCardUpDeGradeRecalculate(request);

                    //endregion
                    boolean respre = mallCardUpDeManager.mallCardDeBackrollAsync(item.getProjectId(), "", mallCard, false, consumeBonus.getCreateTime(), consumeBonus.getTradeTime(), item.getProjectId(), true, item.getRefid(), mybusinessType, mybusinessName, gradeChangeRuleEntityList, gradeChangeRuleUPEntityList, gradeChangeRuleDeEntityList);
                    result = new BizResult<>();
                    result.setBizCode(1);
                    result.setMsg("退货退积分重算");
                    //endregion
                }
                //添加降级Task
                memberPreDeTaskRepository.insertMallCardPreDeTask(item.getMemberPoolId(), mallCard, item.getOrderTime(), item.getCalculateTime());
                //endregion
            } else {
                memberUpdeTaskRepository.update(item.getId(), (item.getRunNumber() + 1), "Member不存在，UserID：" + item.getUserId() + "MemberPoolId" + item.getMemberPoolId(), SyncStateEnum.FAIL.getCode());
                return;
                //continue;
            }

            if (result == null) {
                //todo 记入错误日志
                memberUpdeTaskRepository.update(item.getId(), (item.getRunNumber() + 1), "result == null 调用降级作业错误" + item.getMemberPoolId(), SyncStateEnum.FAIL.getCode());
                //continue;
                return;
            }

            //当为成功的时候
            if (result.getBizCode() == 1) {
                //删除本条记录
                memberUpdeTaskMapper.deleteById(item.getId());
                //memberUpdeTaskRepository.update(item.getId(), (item.getRunNumber() + 1), result.msg, SyncStateEnum.SUCCESS.getCode());
            } else {
                memberUpdeTaskRepository.update(item.getId(), (item.getRunNumber() + 1), result.msg, SyncStateEnum.FAIL.getCode());
            }


        } catch (Exception ex) {
            //JsonUtil.serialize(ex)
            memberUpdeTaskRepository.update(item.getId(), (item.getRunNumber() + 1), JsonUtil.serialize(ex), SyncStateEnum.FAIL.getCode());
        }
    }
    //endregion

    //endregion

    //region 插入升级计算任务表-insertMemberUpdeTask

    /**
     * 插入升级计算任务表
     */
    public BizResult insertMemberUpdeTask(InsertMemberUpdeTaskRequest request) {
        BizResult result = new BizResult<>();

        Project projectItem = projectRepository.getMallById(request.getProjectId());
        if (projectItem == null || !projectItem.getBizStatus().equals(BizStatusEnum.NORMAL.getCode())) {
            result.setBizCode(BizCodeEnum.PROJECT_NOT_NORMAL.getCode());
            result.setMsg(BizCodeEnum.PROJECT_NOT_NORMAL.getDesc());
            return result;
        }

        MemberEntity mallCard = memberRepository.getMemberEntityPoolIdAndUserIdNormal(projectItem.getMemberPoolId(), request.getUserId(), 0);
        if (mallCard == null) {
            result.setBizCode(MemberCodeEnum.MEMBER_NOT_NORMAL.getCode());
            result.setMsg(MemberCodeEnum.MEMBER_NOT_NORMAL.getDesc());
            return result;
        }
        LocalDateTime currentTime = LocalDateTime.now();

        MemberUpdeTask memberUpdeTaskInsert = new MemberUpdeTask();
        memberUpdeTaskInsert.setGroupId(mallCard.getGroupId());
        memberUpdeTaskInsert.setMemberPoolId(mallCard.getMemberPoolId());
        memberUpdeTaskInsert.setProjectId(projectItem.getId());
        memberUpdeTaskInsert.setUserId(mallCard.getUserId());
        memberUpdeTaskInsert.setUpdeTaskType(UpDeTaskTypeEnum.NORMAL.getCode());
        memberUpdeTaskInsert.setOrderTime(LocalDateTime.now());
        memberUpdeTaskInsert.setCalculateTime(currentTime);
        memberUpdeTaskInsert.setIsUpdeRetry(false);
        memberUpdeTaskInsert.setIsUpLimit(false);
        memberUpdeTaskInsert.setBonusAction(BonusActionEnum.COST.getCode());
        memberUpdeTaskInsert.setCreateTime(LocalDateTime.now());
        memberUpdeTaskInsert.setUpdateTime(LocalDateTime.now());
        memberUpdeTaskInsert.setBizStatus(BizStatusEnum.NORMAL.getCode());
        memberUpdeTaskInsert.setRefid("");
        memberUpdeTaskMapper.insert(memberUpdeTaskInsert);
        return result;
    }
    //endregion

}
