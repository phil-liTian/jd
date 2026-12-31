package com.jd.mallcoo.crm.service;

import cn.hutool.core.collection.ListUtil;
import com.jd.mallcoo.common.core.message.MessageBuilder;
import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.crm.business.ladder.center.MallCardUpDeManager;
import com.jd.mallcoo.crm.business.ladder.center.degrade.MallCardDeSuper;
import com.jd.mallcoo.crm.domain.GradeChangeRuleDeEntity;
import com.jd.mallcoo.crm.domain.GradeChangeRuleEntity;
import com.jd.mallcoo.crm.domain.GradeChangeRuleUPEntity;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.GradeChangeTypeEnum;
import com.jd.mallcoo.crm.enums.GradeTypeEnum;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.objmapping.GradeChangeRuleDeEntityMapping;
import com.jd.mallcoo.crm.objmapping.MemberMapping;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.crm.repository.dao.GradeChangeRuleMapper;
import com.jd.mallcoo.crm.repository.dao.MemberMapper;
import com.jd.mallcoo.crm.repository.dao.MemberPreDeTaskMapper;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.time.temporal.ChronoUnit;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.Callable;
import java.util.concurrent.ExecutorService;
import java.util.stream.Collectors;

@Service
public class MallCardDeService {

    //region 仓储
    @Resource
    private MallCardUpDeManager mallCardUpDeManager;
    @Resource
    private MemberRepository memberRepository;
    @Resource
    private MemberPoolConfigRepository memberPoolConfigRepository;
    @Resource
    private MemberPreDeRepository memberPreDeRepository;
    @Resource
    private MemberPreDeTaskRepository memberPreDeTaskRepository;
    @Resource
    private MemberMapper memberMapper;
    @Resource
    private MemberPreDeTaskMapper memberPreDeTaskMapper;
    @Resource
    private MemberPreDeRetryTaskRepository memberPreDeRetryTaskRepository;
    @Resource
    private MemberCardConfigRepository memberCardConfigRepository;
    @Resource
    private MallCardDeSuper mallCardDeSuper;
    @Resource
    private MemberUpdeRemindSettingRepository memberUpdeRemindSettingRepository;
    @Resource
    private MessageKeeperContext messageKeeperContext;

    @Resource
    private GradeChangeRuleMapper gradeChangeRuleMapper;

    @Resource
    private GradeConditionShopRepository gradeConditionShopRepository;

    //endregion

    //region 根据Task表生产降级预计算
    @Resource(name = "gradeThreadPool")
    private ExecutorService gradeThreadPool;

    @Resource(name = "gradeThreadPoolTwo")
    private ExecutorService gradeThreadPoolTwo;

    private final Logger logger = LoggerFactory.getLogger(getClass());


    @Resource
    private GradeWhiteListRepository gradeWhiteListRepository;

    /**
     * 根据Task表生产降级预计算任务
     */
    public void mallCardPreDeTaskJob() throws InterruptedException {
        var isMallCardDeLock = mallCardUpDeManager.mallCardDeLockIsLock();
        if (isMallCardDeLock) {
            Thread.sleep(30000);
            return;
        }

        var list = memberPreDeTaskRepository.getMemberPreDeTaskList();
        if (CollectionUtils.isEmpty(list)) {
            return;
        }
        Map<Long, List<GradeChangeRuleEntity>> dic_gradeChangeRule = new LinkedHashMap<>();
        Map<Long, List<GradeChangeRuleDeEntity>> dic_gradeChangeRule_de = new LinkedHashMap<>();

        for (var item2 : list) {
            List<GradeChangeRuleEntity> gradeChangeRuleEntities = gradeChangeRuleMapper.selectByBusinessPoolId(item2.getMemberPoolId());
            if (CollectionUtils.isEmpty(gradeChangeRuleEntities)) {
                gradeChangeRuleEntities = new ArrayList<>();
            }
            dic_gradeChangeRule.put(item2.getMemberPoolId(), gradeChangeRuleEntities);

            var gradeChangeRuleEntities_de = gradeChangeRuleEntities.stream().filter(f -> f.getGradeType() == GradeTypeEnum.DEGRADE.getCode()).collect(Collectors.toList());
            List<GradeChangeRuleDeEntity> gradeChangeRuleDeList1 = GradeChangeRuleDeEntityMapping.toGradeChangeRuleDeEntity(gradeChangeRuleEntities_de, gradeConditionShopRepository);
            dic_gradeChangeRule_de.put(item2.getMemberPoolId(), gradeChangeRuleDeList1);

        }
        //region 测试现加到时候要去除
        //todo 测试现加到时候要去除
//        list = list.stream().filter(f -> f.getMemberPoolId() != 147L).collect(Collectors.toList());
        //endregion

//        for (var p : list) {
//            mallCardMallCardPreDeRun(p);
//        }

        //多线程

//        List<List<MemberPreDeTask>> partition = Lists.partition(list, 10);
//        for (List<MemberPreDeTask> sub : partition) {
//            sub.stream().map(p -> CompletableFuture.supplyAsync(() -> mallCardMallCardPreDeRun(p), gradeThreadPool))
//                    .map(CompletableFuture::join).collect(Collectors.toList());
//        }

        try {
            List<List<MemberPreDeTask>> split = ListUtil.split(list, list.size() / 25 + 1);
            List<Callable<Object>> callables = new ArrayList<>();
            for (List<MemberPreDeTask> tasks : split) {
                Callable<Object> callable = () -> {
                    for (MemberPreDeTask task : tasks) {
                        mallCardMallCardPreDeRun(task, dic_gradeChangeRule.get(task.getMemberPoolId()), dic_gradeChangeRule_de.get(task.getMemberPoolId()));
                    }
                    return true;
                };
                callables.add(callable);
            }
            // 等待所有任务执行完成
            gradeThreadPoolTwo.invokeAll(callables);
        } catch (Exception exception) {
            logger.error("mallCardMallCardPreDeRun exception", exception);
        }

    }


    /**
     * 根据Task表生产降级预计算
     *
     * @param mallCardPreDeTask
     */
    public boolean mallCardMallCardPreDeRun(MemberPreDeTask mallCardPreDeTask, List<GradeChangeRuleEntity> gradeChangeRuleEntityList, List<GradeChangeRuleDeEntity> gradeChangeRuleDeEntityList) {
        //mallCardPreDeTask
        var mallcard = memberRepository.getMemberEntityPoolIdAndUserIdNormal(mallCardPreDeTask.getMemberPoolId(), mallCardPreDeTask.getUserId(), 0);
        if (mallcard != null) {
            memberPreDeRepository.logDeleteMemberPreDe(mallcard.getUserId(), mallcard.getId());
            var loaddPd = mallCardUpDeManager.calculateMallCardPreDeLoadding(mallcard.getMemberPoolId(), gradeChangeRuleEntityList, gradeChangeRuleDeEntityList);
            if (loaddPd.first) {
                List<MemberCardConfig> memberCardConfigList = loaddPd.four;
                Map<Long, MemberCardConfig> mapMemberCardConfig = memberCardConfigList.stream().collect(Collectors.toMap(p -> p.getId(), p -> p, (p1, p2) -> p1));
                mallCardUpDeManager.mallCardMallCardPreDe(mallcard, loaddPd.third, mapMemberCardConfig, loaddPd.five, null, true, null);
            }
        } else {
            var mallcard2 = memberMapper.selectById(mallCardPreDeTask.getMemberId());
            if (mallcard2 != null) {
                memberPreDeRepository.logDeleteMemberPreDe(mallcard2.getUserId(), mallcard2.getId());
            }
        }
        memberPreDeTaskMapper.deleteById(mallCardPreDeTask.getId());
        return true;
    }
    //endregion

    //region 根据重算表重算预降级

    public void mallCardPreDeBackrollAsync() {
        var mallCardPreDeBackrollTaskList = memberPreDeRetryTaskRepository.getMemberPreDeRetryTaskList();
        if (!CollectionUtils.isEmpty(mallCardPreDeBackrollTaskList)) {

            Map<String, MemberUpdeTask> dic = new LinkedHashMap<>();

            Map<Long, List<GradeChangeRuleEntity>> dic_gradeChangeRule = new LinkedHashMap<>();
            Map<Long, List<GradeChangeRuleDeEntity>> dic_gradeChangeRule_de = new LinkedHashMap<>();


            //region 测试现加到时候要去除
            //todo 测试现加到时候要去除
//            mallCardPreDeBackrollTaskList = mallCardPreDeBackrollTaskList.stream().filter(f -> f.getMemberPoolId() != 147L).collect(Collectors.toList());
            //endregion

            for (var mallCardPreDeBackrollTask : mallCardPreDeBackrollTaskList) {
                if (!dic_gradeChangeRule.containsKey(mallCardPreDeBackrollTask.getMemberPoolId())) {
                    List<GradeChangeRuleEntity> gradeChangeRuleEntities = gradeChangeRuleMapper.selectByBusinessPoolId(mallCardPreDeBackrollTask.getMemberPoolId());
                    if (CollectionUtils.isEmpty(gradeChangeRuleEntities)) {
                        gradeChangeRuleEntities = new ArrayList<>();
                    }
                    dic_gradeChangeRule.put(mallCardPreDeBackrollTask.getMemberPoolId(), gradeChangeRuleEntities);

                    var gradeChangeRuleEntities_de = gradeChangeRuleEntities.stream().filter(f -> f.getGradeType() == GradeTypeEnum.DEGRADE.getCode()).collect(Collectors.toList());
                    List<GradeChangeRuleDeEntity> gradeChangeRuleDeList1 = GradeChangeRuleDeEntityMapping.toGradeChangeRuleDeEntity(gradeChangeRuleEntities_de, gradeConditionShopRepository);
                    dic_gradeChangeRule_de.put(mallCardPreDeBackrollTask.getMemberPoolId(), gradeChangeRuleDeList1);

                }

                memberPreDeRetryTaskRepository.updateOne(mallCardPreDeBackrollTask.getId(), 2);

                mallCardUpDeManager.calculateMallCardPreDe(mallCardPreDeBackrollTask.getMemberPoolId(), dic_gradeChangeRule.get(mallCardPreDeBackrollTask.getMemberPoolId()), dic_gradeChangeRule_de.get(mallCardPreDeBackrollTask.getMemberPoolId()));

                memberPreDeRetryTaskRepository.deleteOne(mallCardPreDeBackrollTask.getId());
            }
        }
    }

    //endregion

    //region 根据预降级表进行降级

    /**
     * 根据预降级表进行降级
     */
    public void mallCardDeTaskJobs() throws InterruptedException {
        //加锁（降级期间不能升级）
        mallCardUpDeManager.mallCardDeLockAdd();

        Thread.sleep(10000);

        //开关是否开启
        boolean deRunSwitchOn = false;
        //降级白名单开关
        boolean isGradeWhiteList = false;

        var memberCardConfigList = memberCardConfigRepository.getNormalList();
        if (CollectionUtils.isEmpty(memberCardConfigList)) {
            //解锁（降级完成解锁）
            mallCardUpDeManager.mallCardDeLockDelete();
            return;
        }
        Map<Long, MemberCardConfig> dicmemberCardConfig = memberCardConfigList.stream().collect(Collectors.toMap(p -> p.getId(), p -> p, (p1, p2) -> p1));

        long maxId = memberPreDeRepository.maxId(null);
        if (maxId == 0) {
            //解锁（降级完成解锁）
            mallCardUpDeManager.mallCardDeLockDelete();
            return;
        }

        long minId = memberPreDeRepository.minId(null);
        if (minId > 0) {
            minId = minId - 1;
        }

        while (true) {
            List<MemberPreDe> list = memberPreDeRepository.getDemotionList(minId, (minId + 3000));

            if (!CollectionUtils.isEmpty(list)) {
                List<MemberPreDeTask> listMallCardPreDeTaskInsert = new ArrayList<>();

                List<Long> listBonusPoolIds = list.stream().map(m -> m.getMemberPoolId()).distinct().collect(Collectors.toList());
                List<MemberPoolConfig> myMallCardSettingList = memberPoolConfigRepository.selectByMemberPoolId(listBonusPoolIds);

                for (MemberPreDe mallCardPreDe : list) {
                    deRunSwitchOn = false;
                    isGradeWhiteList = false;
                    var myMallCardSetting = myMallCardSettingList.stream().filter(f -> f.getMemberPoolId().equals(mallCardPreDe.getMemberPoolId())).findFirst().orElse(null);
                    if (myMallCardSetting != null) {
                        if (myMallCardSetting.getIsAutoDegrade() == 1) {
                            deRunSwitchOn = true;
                        }
                        if (myMallCardSetting.getIsGradeWhiteList() == 1) {
                            isGradeWhiteList = true;
                        }
                    }

                    if (deRunSwitchOn) {
                        var mallcard = memberRepository.getById(mallCardPreDe.getMemberId(), BizStatusEnum.NORMAL.getCode());
                        if (mallcard != null) {
                            var mallcardMemberConfig = dicmemberCardConfig.getOrDefault(mallcard.getMemberCardConfigId(), null);
                            if (mallcardMemberConfig != null) {
                                //if (mallCardPreDe.getRunTime() <= LocalDateTime.now())
                                if (mallCardPreDe.getRunTime().isBefore(LocalDateTime.now().plus(1, ChronoUnit.MILLIS))) {
                                    if (mallCardPreDe.getIsDe() == 1) {
                                        //查询是否需要保级
//                                        if (mallCardPreDe.getIsRelegation() == 1 && !CollectionUtils.isEmpty(mallCardPreDe.getPreRelegationList())) {
//                                            if (mallcardMemberConfig.getId() == mallCardPreDe.getPreRelegationList().get(0).getCardTypeAfterId()) {
//                                                mallCardDeSuper.addGradingGradeRecord(mallCardPreDe.getPreRelegationList().get(0).getStartTime(), mallCardPreDe.getPreRelegationList().get(0).getEndTime(), mallcardMemberConfig, mallcard);
//                                            }
//                                        }

                                        var cardTypeAfterObj = dicmemberCardConfig.getOrDefault(mallCardPreDe.getCardTypeAfterId(), null);
                                        if (cardTypeAfterObj != null) {
                                            if (cardTypeAfterObj.getCardLevel() < mallcardMemberConfig.getCardLevel()) {
                                                //当开启了降级白名单的时候
                                                if (isGradeWhiteList) {
                                                    var memberGradeWhiteLisst = gradeWhiteListRepository.getOneGradeWhiteList(mallcard.getMemberPoolId(), mallcard.getUserId());
                                                    //属于降级白名单，需要保级
                                                    if (memberGradeWhiteLisst != null) {
                                                        mallCardDeSuper.addGradingGradeRecord(mallCardPreDe.getStartTime(), mallCardPreDe.getEndTime(), mallcardMemberConfig, mallcard, "降级白名单保级", true, 1, "", GradeChangeTypeEnum.AUTO_GRADE);
                                                    } else {
                                                        mallCardDeSuper.addDeGradeRecord(mallCardPreDe.getGradeChangeRuleId(), mallCardPreDe.getBizRemark(), MemberMapping.INSTANCE.toMemberEntity(mallcard), cardTypeAfterObj, mallcard.getProjectId(), "", mallCardPreDe.getStartTime(), mallCardPreDe.getEndTime(), 0, false, mallCardPreDe.getBizRemark(), 1, "");
                                                    }
                                                } else {
                                                    mallCardDeSuper.addDeGradeRecord(mallCardPreDe.getGradeChangeRuleId(), mallCardPreDe.getBizRemark(), MemberMapping.INSTANCE.toMemberEntity(mallcard), cardTypeAfterObj, mallcard.getProjectId(), "", mallCardPreDe.getStartTime(), mallCardPreDe.getEndTime(), 0, false, mallCardPreDe.getBizRemark(), 1, "");
                                                }

                                            }
                                        }
                                    } else {
                                        //判断是否为最后一个周期，如果mallCardPreDe.MallCardPreDeDetailList.Count==1 则为最后一个周期，需要生成保级记录
                                        if (!CollectionUtils.isEmpty(mallCardPreDe.getPreDeDetailList()) && mallCardPreDe.getPreDeDetailList().size() == 1) {
                                            mallCardDeSuper.addGradingGradeRecord(mallCardPreDe.getStartTime(), mallCardPreDe.getEndTime(), mallcardMemberConfig, mallcard, "保级", false, 1, "", GradeChangeTypeEnum.AUTO_GRADE);
                                        }
                                    }
                                } else {
                                    // 生成降级记录
                                    //查询是否需要保级
                                    if (mallCardPreDe.getIsRelegation() == 1 && !CollectionUtils.isEmpty(mallCardPreDe.getPreRelegationList())) {
                                        if (mallcardMemberConfig.getId() == mallCardPreDe.getPreRelegationList().get(0).getCardTypeAfterId()) {
                                            mallCardDeSuper.addGradingGradeRecord(mallCardPreDe.getPreRelegationList().get(0).getStartTime(), mallCardPreDe.getPreRelegationList().get(0).getEndTime(), mallcardMemberConfig, mallcard, "保级", true, 1, "", GradeChangeTypeEnum.MANUAL_ADJUST);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    MemberPreDeTask objInsert = new MemberPreDeTask();
                    objInsert.setMemberPoolId(mallCardPreDe.getMemberPoolId());
                    objInsert.setMemberId(mallCardPreDe.getMemberId());
                    objInsert.setBizStatus(BizStatusEnum.NORMAL.getCode());
                    objInsert.setMobile(mallCardPreDe.getMobile());
                    objInsert.setOrderTime(LocalDateTime.now());
                    objInsert.setCalculateTime(LocalDateTime.now());
                    objInsert.setUserId(mallCardPreDe.getUserId());
                    objInsert.setUpdateTime(LocalDateTime.now());
                    objInsert.setCreateTime(LocalDateTime.now());
                    objInsert.setGroupId(mallCardPreDe.getGroupId());

                    memberPreDeTaskRepository.insert(objInsert);
                }
                var ids = list.stream().map(s -> s.getId()).collect(Collectors.toList());
                memberPreDeRepository.logDeleteBatchIds(ids);
            }

            minId = minId + 3000;
            if (minId > (maxId + 3000)) {
                break;
            }
        }

        //解锁（降级完成解锁）
        mallCardUpDeManager.mallCardDeLockDelete();
    }

    //endregion

    //region 预降级提醒

    /**
     * 预降级提醒
     */
    public void mallCardDeRemindJob() {
        LocalDateTime currenTime = LocalDateTime.now().toLocalDate().atTime(0, 0, 0);
        List<MemberUpdeRemindSetting> mallCardUpDeRemindSettingList = memberUpdeRemindSettingRepository.getMemberDeRemindSettingList();

        //region 测试现加到时候要去除
        //todo 测试现加到时候要去除
//       mallCardUpDeRemindSettingList = mallCardUpDeRemindSettingList.stream().filter(f -> f.getMemberPoolId() != 147L).collect(Collectors.toList());
        //endregion
        //开关是否开启
        boolean deRunSwitchOn = false;
        //降级白名单开关
        boolean isGradeWhiteList = false;

        if (!CollectionUtils.isEmpty(mallCardUpDeRemindSettingList)) {

            //list.stream().collect(Collectors.toMap(p -> p.getId(), p -> p.getCardLevel(), (p1, p2) -> p1));
            var dicMallCardUpDeRemindSetting = mallCardUpDeRemindSettingList.stream().collect(Collectors.toMap(p -> p.getMemberPoolId(), p -> p, (p1, p2) -> p1));
            long minId = memberPreDeRepository.minId(null);
            if (minId > 0) {
                minId = minId - 1;
            }


            long maxId = memberPreDeRepository.maxId(null);
            while (true) {
                List<MemberPreDe> list = memberPreDeRepository.getMallCardDeRemindList(minId, (minId + 3000));
                if (!CollectionUtils.isEmpty(list)) {
                    List<Long> listBonusPoolIds = list.stream().map(m -> m.getMemberPoolId()).distinct().collect(Collectors.toList());
                    List<MemberPoolConfig> myMallCardSettingList = memberPoolConfigRepository.selectByMemberPoolId(listBonusPoolIds);

                    for (MemberPreDe mallCardPreDe : list) {
                        if (mallCardPreDe.getIsDe().equals(1)) {
                            var myMallCardUpDeRemindSetting = dicMallCardUpDeRemindSetting.getOrDefault(mallCardPreDe.getMemberPoolId(), null);
                            if (myMallCardUpDeRemindSetting != null) {
                                if (!CollectionUtils.isEmpty(myMallCardUpDeRemindSetting.getDeRemindRuleList())) {
                                    isGradeWhiteList = false;
                                    var myMallCardSetting = myMallCardSettingList.stream().filter(f -> f.getMemberPoolId().equals(mallCardPreDe.getMemberPoolId())).findFirst().orElse(null);
                                    if (myMallCardSetting != null) {
                                        if (myMallCardSetting.getIsAutoDegrade() == 1) {
                                            deRunSwitchOn = true;
                                        }
                                        if (myMallCardSetting.getIsGradeWhiteList() == 1) {
                                            isGradeWhiteList = true;
                                        }
                                    }

                                    if (isGradeWhiteList) {
                                        var memberGradeWhiteLisst = gradeWhiteListRepository.getOneGradeWhiteList(mallCardPreDe.getMemberPoolId(), mallCardPreDe.getUserId());
                                        if (memberGradeWhiteLisst != null) {
                                            continue;
                                        }
                                    }


                                    for (var mallCardDeRemindRuleSetting : myMallCardUpDeRemindSetting.getDeRemindRuleList()) {
                                        LocalDateTime myTime = mallCardPreDe.getRunTime().plusDays(-mallCardDeRemindRuleSetting.getDayNum()).toLocalDate().atTime(0, 0, 0);
                                        if (currenTime.equals(myTime)) {
                                            LocalDateTime dtSendTime = LocalDateTime.now().toLocalDate().atTime(mallCardDeRemindRuleSetting.getTimes().getHour(), mallCardDeRemindRuleSetting.getTimes().getMinute(), mallCardDeRemindRuleSetting.getTimes().getSecond());
                                            if (dtSendTime.isBefore(LocalDateTime.now().plus(1, ChronoUnit.MILLIS))) {
                                                dtSendTime = null;
                                            }

                                            //region 插入调用OpenapiTask表中
                                            Long conditionValue = mallCardPreDe.getConditionValue().longValue();
                                            Long currentValue = mallCardPreDe.getCurrentConditionValue().longValue();

                                            //var objInserCallOpenApiTask = new MqMallCardDePreRemind();
                                            //objInserCallOpenApiTask.mobile = mallCardPreDe.getMobile();
                                            //objInserCallOpenApiTask.conditionValue = conditionValue.toString();
                                            //objInserCallOpenApiTask.desc = UrlUtil.urlEncode(mallCardPreDe.getBizRemark());
                                            //objInserCallOpenApiTask.sendTime = (dtSendTime == null ? null : dtSendTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                                            //objInserCallOpenApiTask.currentGrade = UrlUtil.urlEncode((mallCardPreDe.getTitleBefore()));
                                            //objInserCallOpenApiTask.currentValue = currentValue.toString();
                                            //objInserCallOpenApiTask.gradeDownTime = mallCardPreDe.getRunTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
                                            //objInserCallOpenApiTask.mallCardNo = mallCardPreDe.getCardNo();
                                            //objInserCallOpenApiTask.targetGrade = UrlUtil.urlEncode(mallCardPreDe.getTitleAfter());
                                            //apiInvokeTaskBiz.insertTask(mallCardPreDe.getGroupId(), mallCardPreDe.getProjectId(), MessageTypeEnum.MEMBER_DEGRADE_REMIND_BIZ_MSG, objInserCallOpenApiTask);
                                            messageKeeperContext.getKeeper(MessageTypeEnum.MEMBER_DEGRADE_REMIND_BIZ_MSG)
                                                    .save(MessageBuilder.buildDegradeRemindMsg(mallCardPreDe.getGroupId(), mallCardPreDe.getProjectId(),
                                                            mallCardPreDe.getUserId(), mallCardPreDe.getMobile(), mallCardPreDe.getTitleBefore(),
                                                            mallCardPreDe.getTitleAfter(), mallCardPreDe.getRunTime(), mallCardPreDe.getBizRemark(),
                                                            conditionValue, currentValue, dtSendTime));
                                            //sendregion
                                        }
                                    }
                                }

                            }
                        }
                    }
                }

                minId = minId + 3000;
                if (minId > (maxId + 3000)) {
                    break;
                }
            }
        }
        //endregion
    }
    //endregion

    //region 物理删除一个月以前的预降级逻辑删除数据
    public void reomoveMemberPreDe() {
        long lastExecId = memberPreDeRepository.minId();

        if (lastExecId > 0) {
            lastExecId = lastExecId - 1;
        }
        long maxExecId = memberPreDeRepository.maxId();
        if (maxExecId == 0) {
            return;
        }
        while (true) {
            List<MemberPreDe> memberPreDeList = memberPreDeRepository.getMemberPreDeRemoveListIds(lastExecId, lastExecId + 500);
            if (!CollectionUtils.isEmpty(memberPreDeList)) {
                List<Long> ids = memberPreDeList.stream().map(m -> m.getId()).collect(Collectors.toList());
                memberPreDeRepository.deleteBatchIds(ids);
            }
            lastExecId = lastExecId + 500;
            if (lastExecId >= maxExecId) {
                break;
            }
        }
    }
    //endregion
}
