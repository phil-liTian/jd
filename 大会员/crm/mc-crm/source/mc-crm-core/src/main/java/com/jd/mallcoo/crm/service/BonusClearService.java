package com.jd.mallcoo.crm.service;

import cn.hutool.core.collection.ListUtil;
import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.common.core.message.MessageBuilder;
import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.crm.business.BonusOrderLockBusiness;
import com.jd.mallcoo.crm.business.bonus.clear.center.BonusClearTacticContext;
import com.jd.mallcoo.crm.domain.UserProjectEntity;
import com.jd.mallcoo.crm.enums.BonusOrderTaskTypeEnum;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.repository.*;
import jodd.util.StringUtil;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.*;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.Callable;
import java.util.concurrent.ExecutorService;
import java.util.stream.Collectors;

@Service
public class BonusClearService {

    //region 仓储

    @Resource
    private BonusClearTacticContext bonusClearTacticContext;
    @Resource
    private BusinessPoolRepository businessPoolRepository;
    @Resource
    private BonusOrderLockBusiness bonusOrderLockBusiness;
    @Resource
    private MemberRepository memberRepository;
    @Resource
    private ProjectExpireBonusRepository projectExpireBonusRepository;
    @Resource
    private BonusOrderBasicClearTaskRepository bonusOrderBasicClearTaskRepository;
    @Resource
    private ActiveProduceBonusRepository activeProduceBonusRepository;
    @Resource
    private BonusClearRemindInformRepository bonusClearRemindInformRepository;
    @Resource
    private BonusClearRemindInformItemRepository bonusClearRemindInformItemRepository;
    @Resource
    private BonusClearRuleRepository bonusClearRuleRepository;
    @Resource
    private BonusClearRemindsendMessageTaskRepository bonusClearRemindSendMessageTaskRepository;
    @Resource
    private MessageKeeperContext messageKeeperContext;
    @Resource
    private UserRepository userRepository;
    @Resource
    private ProjectRepository projectRepository;
    @Resource
    private UserActiveRepository userActiveRepository;
    @Resource
    private BonusRepository bonusRepository;
    @Resource
    private BonusOrderLockTaskRepository bonusOrderLockTaskRepository;
    //endregion

    private final Logger logger = LoggerFactory.getLogger(getClass());

    //region 积分订单化清零线程池
//    @Resource(name = "bonusOrderClearRun")
//    private ExecutorService bonusOrderClearRun;


    @Resource(name = "bonusOrderClearRunTwo")
    private ExecutorService bonusOrderClearRunTwo;
    @Resource(name = "bonusOrderBasicBonusClearTaskThread")
    private ExecutorService bonusOrderBasicBonusClearTaskThread;

    //public static boolean isbonusOrderBasicBonusClearTaskAsync = false;

    @Value("${spring.quartz.job-store-type:jdbc}")
    private String quertzType;

    public static List<Long> bonusClearBonusPoolIds = new ArrayList<>();

    //region 基础积分清零

    //region basicBonusClear

    /**
     * 基础积分清零
     */
    public void basicBonusClear() {
        LocalDateTime currentTime = LocalDateTime.now();
        List<BusinessPool> listGroup = businessPoolRepository.getBusinessPoolList();
        if (!CollectionUtils.isEmpty(listGroup)) {
            for (var subGroup : listGroup) {

                boolean basicClear = isBasicClear(subGroup.getId(), currentTime);
                boolean activeProduce = isActiveProduce(subGroup.getId());
                //当活动积分或者基础积分有清零的时候，挂起清零任务
                if (basicClear || activeProduce) {
                    var myBonusClearSaveTaskIsLoad = bonusOrderLockBusiness.bonusClearSaveTaskIsLoad(subGroup.getGroupId(), subGroup.getId());
                    if (myBonusClearSaveTaskIsLoad == -1) {
                        bonusOrderLockBusiness.bonusClearSaveTaskAdd(subGroup.getGroupId(), subGroup.getId(), 1, "");
                    }
                }
            }
        }
    }

    //endregion
    private void bonusClearMemberProjectExpireBonus(long bonusPoolId, LocalDateTime currentTime) {
        boolean basicClear = isBasicClear(bonusPoolId, currentTime);
        if (!basicClear) {
            return;
        }

        long lastExecId = projectExpireBonusRepository.minId(bonusPoolId);
        if (lastExecId > 0) {
            lastExecId = lastExecId - 1;
        }
        long maxExecId = projectExpireBonusRepository.maxId(bonusPoolId);

        while (true) {
            var mallCardList = projectExpireBonusRepository.getProjectExpireBonusList(bonusPoolId, lastExecId, lastExecId + 1000, LocalDateTime.now());

            if (!CollectionUtils.isEmpty(mallCardList)) {
                List<Long> userIds = mallCardList.stream().map(m -> m.getUserId()).distinct().collect(Collectors.toList());
                List<BonusOrderBasicClearTask> bonusOrderBasicClearTaskList = bonusOrderBasicClearTaskRepository.getBonusOrderBasicClearTaskList(bonusPoolId, userIds, null);
                Map<Long, BonusOrderBasicClearTask> mapBonusOrderBasicClearTask = toBonusOrderBasicClearTask(bonusOrderBasicClearTaskList);
                Map<Long, BonusOrderBasicClearTask> insertBonusOrderBasicClearTask = new LinkedHashMap<>();

                for (var mc : mallCardList) {
                    ////var objBonusOrderBasicBonusClearTask = bonusOrderBasicClearTaskRepository.getBonusOrderBasicClearTask(mc.getBonusPoolId(), mc.getUserId(), mc.getMemberId());
                    //var objBonusOrderBasicBonusClearTask = bonusOrderBasicClearTaskRepository.getBonusOrderBasicClearTask(mc.getBonusPoolId(), mc.getUserId(), null);
                    //if (objBonusOrderBasicBonusClearTask == null) {
                    if (!mapBonusOrderBasicClearTask.containsKey(mc.getUserId()) && !insertBonusOrderBasicClearTask.containsKey(mc.getUserId())) {
                        BonusOrderBasicClearTask insertClearTask = new BonusOrderBasicClearTask();
                        insertClearTask.setCreateTime(mc.getExpireTime());
                        insertClearTask.setCalculateTime(LocalDateTime.now());
                        insertClearTask.setGroupId(mc.getGroupId());
                        insertClearTask.setBonusPoolId(bonusPoolId);
                        insertClearTask.setCardNo(mc.getCardNo());
                        insertClearTask.setUserId(mc.getUserId());
                        insertClearTask.setProjectId(mc.getProjectId());
                        insertClearTask.setMemberId(mc.getMemberId());
                        //insertClearTask.setMemberId(0L);
                        insertClearTask.setMobile(mc.getMobile());
                        insertClearTask.setBonusClearRuleId(mc.getBonusClearRuleId());
                        insertClearTask.setActiveBonusExpireTime(mc.getExpireTime());
                        insertClearTask.setClearType(1);

                        insertBonusOrderBasicClearTask.put(mc.getUserId(), insertClearTask);
                        //bonusOrderBasicClearTaskRepository.insert(insertClearTask);
                    }
                }
                if (!insertBonusOrderBasicClearTask.isEmpty()) {
                    List<BonusOrderBasicClearTask> insertlist = insertBonusOrderBasicClearTask.entrySet().stream().map(m -> m.getValue()).collect(Collectors.toList());
                    bonusOrderBasicClearTaskRepository.saveBatch(insertlist);
                }
            }
            lastExecId = lastExecId + 1000;
            if (lastExecId >= maxExecId) {
                break;
            }
        }
    }


    private void bonusClearMemberProjectExpireBonus2(long bonusPoolId, LocalDateTime currentTime) {
        boolean basicClear = isBasicClear(bonusPoolId, currentTime);
        if (!basicClear) {
            return;
        }

        long lastExecId = projectExpireBonusRepository.minId(bonusPoolId);
        if (lastExecId > 0) {
            lastExecId = lastExecId - 1;
        }
        long maxExecId = projectExpireBonusRepository.maxId(bonusPoolId);

        while (true) {
            var mallCardList = projectExpireBonusRepository.getProjectExpireBonusList(bonusPoolId, lastExecId, lastExecId + 1000, LocalDateTime.now());

            if (!CollectionUtils.isEmpty(mallCardList)) {
                List<Long> userIds = mallCardList.stream().map(m -> m.getUserId()).distinct().collect(Collectors.toList());
                List<BonusOrderBasicClearTask> bonusOrderBasicClearTaskList = bonusOrderBasicClearTaskRepository.getBonusOrderBasicClearTaskList(bonusPoolId, userIds, null);
                Map<Long, BonusOrderBasicClearTask> mapBonusOrderBasicClearTask = toBonusOrderBasicClearTask(bonusOrderBasicClearTaskList);
                Map<Long, BonusOrderBasicClearTask> insertBonusOrderBasicClearTask = new LinkedHashMap<>();

                for (var mc : mallCardList) {
                    ////var objBonusOrderBasicBonusClearTask = bonusOrderBasicClearTaskRepository.getBonusOrderBasicClearTask(mc.getBonusPoolId(), mc.getUserId(), mc.getMemberId());
                    //var objBonusOrderBasicBonusClearTask = bonusOrderBasicClearTaskRepository.getBonusOrderBasicClearTask(mc.getBonusPoolId(), mc.getUserId(), null);
                    //if (objBonusOrderBasicBonusClearTask == null) {
                    if (!mapBonusOrderBasicClearTask.containsKey(mc.getUserId()) && !insertBonusOrderBasicClearTask.containsKey(mc.getUserId())) {
                        BonusOrderBasicClearTask insertClearTask = new BonusOrderBasicClearTask();
                        insertClearTask.setCreateTime(mc.getExpireTime());
                        insertClearTask.setCalculateTime(LocalDateTime.now());
                        insertClearTask.setGroupId(mc.getGroupId());
                        insertClearTask.setBonusPoolId(bonusPoolId);
                        insertClearTask.setCardNo(mc.getCardNo());
                        insertClearTask.setUserId(mc.getUserId());
                        insertClearTask.setProjectId(mc.getProjectId());
                        insertClearTask.setMemberId(mc.getMemberId());
                        //insertClearTask.setMemberId(0L);
                        insertClearTask.setMobile(mc.getMobile());
                        insertClearTask.setBonusClearRuleId(mc.getBonusClearRuleId());
                        insertClearTask.setActiveBonusExpireTime(mc.getExpireTime());
                        insertClearTask.setClearType(1);

                        insertBonusOrderBasicClearTask.put(mc.getUserId(), insertClearTask);
                        //bonusOrderBasicClearTaskRepository.insert(insertClearTask);
                    }
                }
                if (!insertBonusOrderBasicClearTask.isEmpty()) {
                    List<BonusOrderBasicClearTask> insertlist = insertBonusOrderBasicClearTask.entrySet().stream().map(m -> m.getValue()).collect(Collectors.toList());
                    bonusOrderBasicClearTaskRepository.saveBatch(insertlist);
                }
            }
            lastExecId = lastExecId + 1000;
            if (lastExecId >= maxExecId) {
                break;
            }
        }
    }

    //region toBonusOrderBasicClearTask

    private Map<Long, BonusOrderBasicClearTask> toBonusOrderBasicClearTask(List<BonusOrderBasicClearTask> bonusOrderBasicClearTaskList) {
        Map<Long, BonusOrderBasicClearTask> m = new LinkedHashMap<>();
        if (!CollectionUtils.isEmpty(bonusOrderBasicClearTaskList)) {
            for (var item : bonusOrderBasicClearTaskList) {
                long key = item.getUserId();
                if (!m.containsKey(key)) {
                    m.put(key, item);
                }
            }
        }
        return m;

    }

    //endregion

    //region activityBonusMallCard

    private void activityBonusMallCard(long bonusPoolId) {

        boolean activeProduce = isActiveProduce(bonusPoolId);
        if (!activeProduce) {
            return;
        }

        long lastExecId = 0;
        long maxExecId = activeProduceBonusRepository.maxId(bonusPoolId);
        if (maxExecId == 0) {
            return;
        }
        while (true) {
            List<ActiveProduceBonus> mallCardList = activeProduceBonusRepository.getActiveProduceBonusList(bonusPoolId, lastExecId, (lastExecId + 1000), LocalDateTime.now());
            if (!CollectionUtils.isEmpty(mallCardList)) {
                List<Long> userIds = mallCardList.stream().map(m -> m.getUserId()).distinct().collect(Collectors.toList());
                List<BonusOrderBasicClearTask> bonusOrderBasicClearTaskList = bonusOrderBasicClearTaskRepository.getBonusOrderBasicClearTaskList(bonusPoolId, userIds, null);
                Map<Long, BonusOrderBasicClearTask> mapBonusOrderBasicClearTask = toBonusOrderBasicClearTask(bonusOrderBasicClearTaskList);
                Map<Long, BonusOrderBasicClearTask> insertBonusOrderBasicClearTask = new LinkedHashMap<>();

                for (var mc : mallCardList) {
//                    //var objBonusOrderBasicBonusClearTask = bonusOrderBasicClearTaskRepository.getBonusOrderBasicClearTask(mc.getBonusPoolId(), mc.getUserId(), mc.getMemberId());
//
//                    var objBonusOrderBasicBonusClearTask = bonusOrderBasicClearTaskRepository.getBonusOrderBasicClearTask(mc.getBonusPoolId(), mc.getUserId(), null);
//                    if (objBonusOrderBasicBonusClearTask == null) {
                    if (!mapBonusOrderBasicClearTask.containsKey(mc.getUserId()) && !insertBonusOrderBasicClearTask.containsKey(mc.getUserId())) {
                        BonusOrderBasicClearTask insertClearTask = new BonusOrderBasicClearTask();
                        insertClearTask.setCreateTime(mc.getExpireTime());
                        insertClearTask.setCalculateTime(LocalDateTime.now());
                        insertClearTask.setGroupId(mc.getGroupId());
                        insertClearTask.setBonusPoolId(bonusPoolId);
                        insertClearTask.setCardNo(mc.getCardNo());
                        insertClearTask.setUserId(mc.getUserId());
                        insertClearTask.setProjectId(mc.getProjectId());
                        insertClearTask.setMemberId(mc.getMemberId());
                        //insertClearTask.setMemberId(0L);
                        insertClearTask.setMobile(mc.getMobile());
                        insertClearTask.setBonusClearRuleId(0L);
                        insertClearTask.setActiveBonusExpireTime(mc.getExpireTime());
                        insertClearTask.setClearType(2);
//                        bonusOrderBasicClearTaskRepository.insert(insertClearTask);
                        insertBonusOrderBasicClearTask.put(mc.getUserId(), insertClearTask);
                    }
                }
                if (!insertBonusOrderBasicClearTask.isEmpty()) {
                    List<BonusOrderBasicClearTask> insertlist = insertBonusOrderBasicClearTask.entrySet().stream().map(m -> m.getValue()).collect(Collectors.toList());
                    bonusOrderBasicClearTaskRepository.saveBatch(insertlist);
                }
            }
            lastExecId = lastExecId + 1000;

            if (lastExecId >= maxExecId) {
                break;
            }
        }
    }
    //endregion

    //endregion

    //region 积分清零任务表清零

    public void bonusOrderBasicBonusClearTaskAsync() {
//        if (!quertzType.trim().equals("memory")) {
//            if (!isbonusOrderBasicBonusClearTaskAsync) {
//                isbonusOrderBasicBonusClearTaskAsync = true;
//            } else {
//                return;
//            }
//        }

        try {
            bonusOrderClearTaskRun();
        } catch (Exception ex) {
            logger.error("bonusOrderBasicBonusClearTaskAsync exception", ex);
        }
        //isbonusOrderBasicBonusClearTaskAsync = false;
    }

    private void bonusOrderClearTaskRun() {
        LocalDateTime currentTime = LocalDateTime.now();
        List<BusinessPool> listGroup = businessPoolRepository.getBusinessPoolList();
        if (!CollectionUtils.isEmpty(listGroup)) {
            //检查所有运行的积分池id是否处理运行状态，非运行状态需移除

            //region 检查所有运行的积分池id是否处理运行状态，非运行状态需移除
            if (!CollectionUtils.isEmpty(bonusClearBonusPoolIds)) {
                for (var bonusPoolRunId : bonusClearBonusPoolIds) {
                    long runStatus = bonusOrderLockBusiness.bonusClearSaveTaskIsLoad(0L, bonusPoolRunId);
                    if (runStatus != 2) {
                        bonusClearBonusPoolIds.remove(bonusPoolRunId);
                    }
                }
            }
            //endregion

            //获取当前pod运行积分清零的积分池数量；
            int bonusPoolClearRunMyTask = bonusClearBonusPoolIds.size();
            //获取设置运行每pod可运行的积分池数量
            int bonusPoolClearRunTask = bonusOrderLockBusiness.bonusClearBonusPoolTaskCount();
            //当当前pod运行积分清零的积分池数量大于等于设置每pod的数量时候直接返回
            if (bonusPoolClearRunMyTask >= bonusPoolClearRunTask) {
                return;
            }

//            List<BusinessPool> listBonusPoolRun = new ArrayList<>();
            for (var bonusPoolItem : listGroup) {
                //查询是否有清零
                var myBonusClearSaveTaskIsLoad = bonusOrderLockBusiness.bonusClearSaveTaskIsLoad(bonusPoolItem.getGroupId(), bonusPoolItem.getId());
                //if (myBonusClearSaveTaskIsLoad == 0 || myBonusClearSaveTaskIsLoad == -1) {
                if (myBonusClearSaveTaskIsLoad != 1) {
                    continue;
                }
                //防并发同时写入一个ID，如果写入成功者执行
                var isRun = bonusOrderLockBusiness.BonusClearRunLock(bonusPoolItem.getId(), currentTime);
                if (isRun) {
                    bonusClearBonusPoolIds.add(bonusPoolItem.getId());
                    bonusOrderBasicBonusClearTaskRunAsync2(bonusPoolItem, currentTime);
                    bonusOrderLockBusiness.BonusClearRunLock_Remove(bonusPoolItem.getId(), currentTime);
                }
                break;
                //region 注释
//                if (bonusPoolItem.getId() % 2 == 0) {
//                    if (isStraight) {
//                        listBonusPoolRun.add(bonusPoolItem);
//                    }
//
//                } else {
//                    if (!isStraight) {
//                        listBonusPoolRun.add(bonusPoolItem);
//                    }
//                }
                //endregion
            }

            //region 注释
//            if (!CollectionUtils.isEmpty(listBonusPoolRun)) {
////                for (var bonusPoolItem : listBonusPoolRun) {
////                    bonusOrderBasicBonusClearTaskRunAsync(bonusPoolItem, currentTime);
////                }
//
//                try {
//                    List<List<BusinessPool>> split = ListUtil.split(listBonusPoolRun, listBonusPoolRun.size() / 10 + 1);
//                    List<Callable<Object>> callables = new ArrayList<>();
//                    for (List<BusinessPool> tasks : split) {
//                        Callable<Object> callable = () -> {
//                            for (BusinessPool bonusPoolItem : tasks) {
//                                bonusOrderBasicBonusClearTaskRunAsync2(bonusPoolItem, currentTime);
//                            }
//                            return true;
//                        };
//                        callables.add(callable);
//                    }
//                    // 等待所有任务执行完成
//                    bonusOrderBasicBonusClearTaskThread.invokeAll(callables);
//                } catch (Exception exception) {
//                    isbonusOrderBasicBonusClearTaskAsync = false;
//                    logger.error("bonusOrderBasicBonusClearTaskAsync exception", exception);
//                }
//            }
            //endregion
        }
    }

    //region 注释
//    public void bonusOrderBasicBonusClearTaskAsync2() throws InterruptedException {
//        if (!quertzType.trim().equals("memory")) {
//            Thread.sleep(1000);
//            if (!isbonusOrderBasicBonusClearTaskAsync) {
//                isbonusOrderBasicBonusClearTaskAsync = true;
//            } else {
//                return;
//            }
//        }
//        try {
//            bonusOrderClearTaskRun(false);
//        } catch (Exception ex) {
//            logger.error("bonusOrderBasicBonusClearTaskAsync exception", ex);
//        }
//        isbonusOrderBasicBonusClearTaskAsync = false;
//    }
    //endregion

    //region bonusOrderBasicBonusClearTaskRunAsync-bonusClearSave-老方法

//    public void bonusOrderBasicBonusClearTaskRunAsync(BusinessPool bonusPoolItem, LocalDateTime currentTime) {
//        var myBonusClearSaveTaskIsLoad = bonusOrderLockBusiness.bonusClearSaveTaskIsLoad(bonusPoolItem.getGroupId(), bonusPoolItem.getId());
//        if (myBonusClearSaveTaskIsLoad == 0 || myBonusClearSaveTaskIsLoad == -1) {
//            return;
//        }
//
//        if (myBonusClearSaveTaskIsLoad == 1) {
//            bonusClearMemberProjectExpireBonus(bonusPoolItem.getId(), currentTime);
//            activityBonusMallCard(bonusPoolItem.getId());
//            bonusOrderLockBusiness.bonusClearSaveTaskAdd(bonusPoolItem.getGroupId(), bonusPoolItem.getId(), 2);
//        }
//
//        var bonusClearInform = bonusClearRemindInformRepository.getBonusClearRemindInform(bonusPoolItem.getId());
//
//        //断基础积分清理计划更改是否需要重算清零积分
//        var isBonusClearUpdateTas = bonusOrderLockBusiness.isBonusClearUpdateTas(bonusPoolItem.getId());
//        //if (isBonusClearUpdateTas) continue;
//
//        var isBasicBonusClearLockRun = bonusOrderLockBusiness.basicBonusClearLock_isRun(bonusPoolItem.getId());
//        if (!isBasicBonusClearLockRun) {
//            return;
//        }
//
//        bonusOrderLockBusiness.addBasicBonusClearLock(bonusPoolItem.getGroupId(), bonusPoolItem.getId());
//
//        long lastExecId = bonusOrderBasicClearTaskRepository.minId(bonusPoolItem.getId());
//        long maxId = bonusOrderBasicClearTaskRepository.maxId(bonusPoolItem.getId());
//        if (maxId == 0) {
//            bonusOrderLockBusiness.basicBonusClearLock_clear(bonusPoolItem.getGroupId(), bonusPoolItem.getId());
//            if (myBonusClearSaveTaskIsLoad == 2) {
//                bonusOrderLockBusiness.bonusClearSaveTaskAdd(bonusPoolItem.getGroupId(), bonusPoolItem.getId(), 0);
//            }
//            return;
//        }
//
//        while (true) {
//            var list = bonusOrderBasicClearTaskRepository.getBonusOrderBasicClearTaskList(bonusPoolItem.getId(), lastExecId, lastExecId + 1000);
//
//            if (isBonusClearUpdateTas || bonusOrderLockBusiness.isOrderClearTaskStop()) {
//                break;
//            }
//            //region 注释
////                    Parallel.ForEach(list, option, mc =>
////                            {
//
//
////                    for (var mc : list) {
////                        bonusClearSave(bonusClearInform, mc);
////                    }
//
//
////                    List<List<BonusOrderBasicClearTask>> partition = Lists.partition(list, 8);
////                    for (List<BonusOrderBasicClearTask> sub : partition) {
////                        sub.stream().map(p -> CompletableFuture.supplyAsync(() -> bonusClearSave(bonusClearInform, p), bonusOrderClearRun))
////                                .map(CompletableFuture::join).collect(Collectors.toList());
////
////                    }
//            //endregion
//            try {
//                List<List<BonusOrderBasicClearTask>> split = ListUtil.split(list, list.size() / 10 + 1);
//                List<Callable<Object>> callables = new ArrayList<>();
//                for (List<BonusOrderBasicClearTask> tasks : split) {
//                    Callable<Object> callable = () -> {
//                        for (BonusOrderBasicClearTask task : tasks) {
//                            //messageRunnerContext.run(task);
//                            bonusClearSave(bonusClearInform, task);
//                        }
//                        return true;
//                    };
//                    callables.add(callable);
//                }
//                // 等待所有任务执行完成
//                bonusOrderClearRunTwo.invokeAll(callables);
//            } catch (Exception exception) {
//                logger.error("bonusOrderBasicBonusClearTaskAsync exception", exception);
//            }
//
//
//            // });
//
//            lastExecId = lastExecId + 1000;
//            if (lastExecId >= maxId) {
//                bonusOrderLockBusiness.basicBonusClearLock_clear(bonusPoolItem.getGroupId(), bonusPoolItem.getId());
//                if (myBonusClearSaveTaskIsLoad == 2) {
//                    bonusOrderLockBusiness.bonusClearSaveTaskAdd(bonusPoolItem.getGroupId(), bonusPoolItem.getId(), 0);
//                }
//                break;
//            } else {
//                bonusOrderLockBusiness.addBasicBonusClearLock(bonusPoolItem.getGroupId(), bonusPoolItem.getId());
//            }
//        }
//    }
//
//    private boolean bonusClearSave(BonusClearRemindInform bonusClearInform, BonusOrderBasicClearTask mc) {
//        var myUserIsLock = bonusOrderLockBusiness.isUserBonusLock(mc.getBonusPoolId(), mc.getUserId(), mc.getId());
//        if (!myUserIsLock) {
//            BonusOrderTask objRequest = new BonusOrderTask();
//            objRequest.setCreateTime(mc.getCreateTime());
//            objRequest.setCalculateTime(mc.getCalculateTime());
//            objRequest.setGroupId(mc.getGroupId());
//            objRequest.setBonusPoolId(mc.getBonusPoolId());
//            objRequest.setCardNo(mc.getCardNo());
//            objRequest.setUserId(mc.getUserId());
//            objRequest.setProjectId(mc.getProjectId());
//            objRequest.setMemberId(mc.getMemberId());
//            objRequest.setMobile(mc.getMobile());
//            objRequest.setTaskType(BonusOrderTaskTypeEnum.BASICBONUSCLEAR.getCode());
//            objRequest.setBonusClearRuleId(mc.getBonusClearRuleId());
//            objRequest.setBonusExpireTime(mc.getActiveBonusExpireTime());
//            if (mc.getClearType() == 2) {
//                objRequest.setTaskType(BonusOrderTaskTypeEnum.ACTIVITYBONUSCLEAR.getCode());
//            }
//            bonusClearTacticContext.execBonusOrder(objRequest, bonusClearInform);
//            bonusOrderBasicClearTaskRepository.deleteById(mc.getId());
//        }
//        return true;
//    }
    //endregion

    public static String strPodId = "";

    public void bonusOrderBasicBonusClearTaskRunAsync2(BusinessPool bonusPoolItem, LocalDateTime currentTime) {
        var myBonusClearSaveTaskIsLoad = bonusOrderLockBusiness.bonusClearSaveTaskIsLoad(bonusPoolItem.getGroupId(), bonusPoolItem.getId());
        //if (myBonusClearSaveTaskIsLoad == 0 || myBonusClearSaveTaskIsLoad == -1 ) {
        if (myBonusClearSaveTaskIsLoad != 1) {
            return;
        }


        var isBasicBonusClearLockRun = bonusOrderLockBusiness.basicBonusClearLock_isRun(bonusPoolItem.getId());
        if (!isBasicBonusClearLockRun) {
            return;
        }

        if (StringUtil.isBlank(strPodId)) {
            strPodId = UUID.randomUUID().toString().replace("-", "");
        }
        bonusOrderLockTaskRepository.insertUpdateBonusOrderLocakTask(strPodId, 0L, JSON.toJSONString(bonusClearBonusPoolIds), 0L);

//        try {
//            bonusOrderLockBusiness.basicBonusClearLock_Add(bonusPoolItem.getGroupId(), bonusPoolItem.getId());
//            bonusOrderLockBusiness.bonusClearSaveTaskAdd(bonusPoolItem.getGroupId(), bonusPoolItem.getId(), 2, strPodId);
//            Thread.sleep(1000 * 60 * 6);
//        } catch (Exception ex) {
//
//        }


        //断基础积分清理计划更改是否需要重算清零积分
        boolean isBonusClearUpdateTas = bonusOrderLockBusiness.isBonusClearUpdateTas(bonusPoolItem.getId());
        boolean basicClear = isBasicClear(bonusPoolItem.getId(), currentTime);
        Integer myBonusOrderTaskType = BonusOrderTaskTypeEnum.BASICBONUSCLEAR.getCode();
        if (!basicClear) {
            myBonusOrderTaskType = BonusOrderTaskTypeEnum.ACTIVITYBONUSCLEAR.getCode();
        }
        var bonusClearInform = bonusClearRemindInformRepository.getBonusClearRemindInform(bonusPoolItem.getId());
        long lastExecId = bonusRepository.minId(bonusPoolItem.getId());
        if (lastExecId > 0) {
            lastExecId = lastExecId - 1;
        }
        long maxId = bonusRepository.maxId(bonusPoolItem.getId());
        if (maxId == 0) {
            //解除所有的锁
            bonusOrderLockBusiness.basicBonusClearLock_clear(bonusPoolItem.getGroupId(), bonusPoolItem.getId());
            bonusOrderLockBusiness.bonusClearSaveTaskAdd(bonusPoolItem.getGroupId(), bonusPoolItem.getId(), 0, strPodId);
            if (bonusClearBonusPoolIds.contains(bonusPoolItem.getId())) {
                bonusClearBonusPoolIds.remove(bonusPoolItem.getId());
            }
            return;
        }
        bonusOrderLockBusiness.basicBonusClearLock_Add(bonusPoolItem.getGroupId(), bonusPoolItem.getId());
        bonusOrderLockBusiness.bonusClearSaveTaskAdd(bonusPoolItem.getGroupId(), bonusPoolItem.getId(), 2, strPodId);
        int i = 0;
        while (true) {
            var list = bonusRepository.selectBonusClearList(bonusPoolItem.getId(), lastExecId, lastExecId + 1500, currentTime);
            if (isBonusClearUpdateTas || bonusOrderLockBusiness.isOrderClearTaskStop()) {
                //if (bonusOrderLockBusiness.isOrderClearTaskStop()) {
                break;
            }
            try {
                if (!CollectionUtils.isEmpty(list)) {
                    int taskCount = bonusOrderLockBusiness.bonusClearTaskCount();
                    List<List<Bonus>> split = ListUtil.split(list, list.size() / taskCount + 1);
                    List<Callable<Object>> callables = new ArrayList<>();
                    Integer _myBonusOrderTaskType = myBonusOrderTaskType;
                    for (List<Bonus> tasks : split) {
                        Callable<Object> callable = () -> {
                            for (Bonus task : tasks) {
                                bonusClearSave2(bonusClearInform, task, currentTime.toLocalDate().atTime(0, 0, 0), _myBonusOrderTaskType);
                            }
                            return true;
                        };
                        callables.add(callable);
                    }
                    // 等待所有任务执行完成
                    bonusOrderClearRunTwo.invokeAll(callables);
                }
            } catch (Exception exception) {
                bonusOrderLockBusiness.BonusClearRunLock_Remove(bonusPoolItem.getId(), currentTime);
                logger.error("bonusOrderBasicBonusClearTaskAsync exception", exception);
            }
            i++;
            if (i % 5 == 0) {
                //锁更新updatetime
                bonusOrderLockBusiness.basicBonusClearLock_Add(bonusPoolItem.getGroupId(), bonusPoolItem.getId());
                bonusOrderLockBusiness.bonusClearSaveTaskAdd(bonusPoolItem.getGroupId(), bonusPoolItem.getId(), 2, strPodId);
            }
            lastExecId = lastExecId + 1500;
            if (lastExecId >= maxId) {
                break;
            }
        }


        //解除所有的锁

        bonusOrderLockBusiness.basicBonusClearLock_clear(bonusPoolItem.getGroupId(), bonusPoolItem.getId());
        bonusOrderLockBusiness.bonusClearSaveTaskAdd(bonusPoolItem.getGroupId(), bonusPoolItem.getId(), 0, strPodId);
        if (bonusClearBonusPoolIds.contains(bonusPoolItem.getId())) {
            bonusClearBonusPoolIds.remove(bonusPoolItem.getId());
        }
        bonusOrderLockTaskRepository.insertUpdateBonusOrderLocakTask(strPodId, 0L, JSON.toJSONString(bonusClearBonusPoolIds), 0L);
    }

    private boolean bonusClearSave2(BonusClearRemindInform bonusClearInform, Bonus mc, LocalDateTime myExpireTime, Integer myBonusOrderTaskType) {
//        var myUserIsLock = bonusOrderLockBusiness.isUserBonusLock(mc.getBonusPoolId(), mc.getUserId(), mc.getId());
//        if (!myUserIsLock) {
        BonusOrderTask objRequest = new BonusOrderTask();
        objRequest.setCreateTime(mc.getCreateTime());
        objRequest.setCalculateTime(LocalDateTime.now());
        objRequest.setGroupId(mc.getGroupId());
        objRequest.setBonusPoolId(mc.getBonusPoolId());
        objRequest.setCardNo("");
        objRequest.setUserId(mc.getUserId());
        objRequest.setProjectId(0L);
        objRequest.setMemberId(0L);
        objRequest.setMobile("");
        objRequest.setTaskType(myBonusOrderTaskType);
        objRequest.setBonusClearRuleId(0L);
        objRequest.setBonusExpireTime(myExpireTime);
        bonusClearTacticContext.execBonusOrder(objRequest, bonusClearInform);
        //bonusOrderBasicClearTaskRepository.deleteById(mc.getId());
//        }
        return true;
    }


    //endregion

    //region 发送消息提醒任务-addTaskBonusOrderClearRemindAsync

    public void addTaskBonusOrderClearRemindAsync() {
        List<BusinessPool> listGroup = businessPoolRepository.getBusinessPoolList();
        if (!CollectionUtils.isEmpty(listGroup)) {
            for (var subGroup : listGroup) {
                var isBonusClearRemindSendMessage = bonusOrderLockBusiness.isBonusClearRemindSendMessage(subGroup.getId());
                if (isBonusClearRemindSendMessage == 0) {
                    continue;
                }
                BonusClearRemindInform oneBonusClearRemindInform = bonusClearRemindInformRepository.getOneBonusClearRemindInform(subGroup.getId(), 0);
                if (oneBonusClearRemindInform != null) {
                    if (isBonusClearRemindSendMessage == -1) {
                        bonusOrderLockBusiness.addBonusClearRemindSendMessage(subGroup.getGroupId(), subGroup.getId(), 1);
                    }
                }
            }
        }
    }

    //endregion

    //region 发送消息提醒消息

    //region bonusOrderClearRemindAsync（发送消息提醒消息）

    /**
     * 发送消息提醒消息
     */
    public void bonusOrderClearRemindAsync() {
        List<BusinessPool> listGroup = businessPoolRepository.getBusinessPoolList();
        if (!CollectionUtils.isEmpty(listGroup)) {
            for (var subGroup : listGroup) {
                var isBonusClearRemindSendMessage = bonusOrderLockBusiness.isBonusClearRemindSendMessage(subGroup.getId());
                if (isBonusClearRemindSendMessage == 0 || isBonusClearRemindSendMessage == -1 || bonusOrderLockBusiness.isBonusClearUpdateTas(subGroup.getId())) {
                    continue;
                }
                List<Project> bonusPoolProjectList = projectRepository.getProjectNORMALList(subGroup.getId());
                if (CollectionUtils.isEmpty(bonusPoolProjectList)) {
                    continue;
                }
                List<Long> bonusPoolIdProjectIds = bonusPoolProjectList.stream().map(f -> f.getId()).collect(Collectors.toList());

                List<BonusClearRemindInform> bonusClearRemindInformList = bonusClearRemindInformRepository.getOneBonusClearRemindInform(subGroup.getId());

                if (!CollectionUtils.isEmpty(bonusClearRemindInformList)) {
                    List<BonusClearRemindInform> bonusClearNotRemindInformList = bonusClearRemindInformRepository.getNotBonusClearRemindInformProjects(subGroup.getId());
                    List<Long> bonusClearNotRemindProjects = new ArrayList<>();
                    if (!CollectionUtils.isEmpty(bonusClearNotRemindInformList)) {
                        bonusClearNotRemindProjects = bonusClearNotRemindInformList.stream().filter(f -> f.getProjectId() > 0).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());
                    }

                    List<Long> remindRuleProjectIds = bonusClearRemindInformList.stream().filter(f -> f.getProjectId() > 0).map(m -> m.getProjectId()).distinct().collect(Collectors.toList());

                    var bonusClearList = bonusClearRuleRepository.getListAsync(subGroup.getId(), LocalDate.now().atTime(0, 0, 0));
                    for (var itemRemindInform : bonusClearRemindInformList) {
                        if (isBonusClearRemindSendMessage == 1) {

                            List<BonusClearRemindInformItem> bonusClearRemindInformItemList = bonusClearRemindInformItemRepository.getBonusClearRemindInformItem(itemRemindInform.getId());
                            if (CollectionUtils.isEmpty(bonusClearRemindInformItemList)) {
                                bonusClearRemindInformItemList = new ArrayList<>();
                                BonusClearRemindInformItem itemBonusClearRemindInformSave = new BonusClearRemindInformItem();
                                itemBonusClearRemindInformSave.setBonusClearDay(itemRemindInform.getBonusClearDay());
                                itemBonusClearRemindInformSave.setSendMsgTime(itemRemindInform.getSendMsgTime());
                            }
                            for (var itemInform : bonusClearRemindInformItemList) {
                                LocalDateTime jsTime = LocalDate.now().plusDays(itemInform.getBonusClearDay()).atTime(0, 0, 0);

                                if (itemInform.getSendMsgTime() == null) {
                                    itemInform.setSendMsgTime(LocalDateTime.now());
                                }
                                LocalDateTime sendDataTime = LocalDate.now().atTime(itemInform.getSendMsgTime().getHour(), itemInform.getSendMsgTime().getMinute(), itemInform.getSendMsgTime().getSecond());
                                boolean isBonusOrderClearRemindAddActive = true;

                                if (!CollectionUtils.isEmpty(bonusClearList)) {
                                    var bonusClearList1 = bonusClearList.stream().filter(f -> f.getClearTime().equals(jsTime)).collect(Collectors.toList());
                                    if (bonusClearList1.size() > 0) {
                                        //bonusOrderClearRemindAddBasic(subGroup.getId(), bonusPoolIdProjectIds, remindRuleProjectIds, bonusClearNotRemindProjects, itemRemindInform.getProjectId(), jsTime, sendDataTime);
                                        bonusOrderClearRemindAddBasic_user(subGroup.getGroupId(), subGroup.getId(), bonusPoolIdProjectIds, remindRuleProjectIds, bonusClearNotRemindProjects, itemRemindInform.getProjectId(), jsTime, sendDataTime);
                                        isBonusOrderClearRemindAddActive = false;
                                    }
                                }
                                if (isBonusOrderClearRemindAddActive) {
                                    bonusOrderClearRemindAddActive(subGroup.getId(), bonusPoolIdProjectIds, remindRuleProjectIds, bonusClearNotRemindProjects, itemRemindInform.getProjectId(), jsTime, sendDataTime);
                                }
                            }
                        }
                        bonusOrderLockBusiness.addBonusClearRemindSendMessage(subGroup.getGroupId(), subGroup.getId(), 2);
                    }
                    bonusOrderClearRemindSendMessageAsync(subGroup.getId());
                }

                if (isBonusClearRemindSendMessage == 2) {
                    bonusOrderLockBusiness.addBonusClearRemindSendMessage(subGroup.getGroupId(), subGroup.getId(), 0);
                }
            }
        }
    }

    //endregion

    //region bonusOrderClearRemindAddBasic

    private void bonusOrderClearRemindAddBasic(long bonusPoolId, List<Long> bonusPoolProjectIdList, List<Long> remindInformProjectId, List<Long> bonusClearNotRemindProjects, long projectId, LocalDateTime jsTime, LocalDateTime sendTime) {
        long lastExecId = projectExpireBonusRepository.minId();
        if (lastExecId > 0) {
            lastExecId = lastExecId - 1;
        }
        long maxExecId = projectExpireBonusRepository.maxId(null);
//        var projectIds = bonusPoolProjectIdList.stream().filter(f -> !remindInformProjectId.contains(f)).collect(Collectors.toList());
//        projectIds = projectIds.stream().filter(f -> !bonusClearNotRemindProjects.contains(f)).collect(Collectors.toList());
        while (true) {

            List<ProjectExpireBonus> mallCardList = projectExpireBonusRepository.getProjectExpireBonusClearRemindList(bonusPoolId, lastExecId, (lastExecId + 1000), jsTime);

            if (!CollectionUtils.isEmpty(mallCardList)) {
                for (var mc : mallCardList) {

//                    long sendMessageMallID = 0;
//                    if (projectId > 0) {
//                        sendMessageMallID = projectId;
//                    } else {
//                        //bonusPoolProjectIdList.removeAll(remindInformProjectId);
//                        if (CollectionUtils.isEmpty(projectIds)) {
//                            continue;
//                        }
//                        if (projectIds.size() == 0) {
//                            continue;
//                        }
//                        var userActive = userActiveRepository.getByProjectIdsAndUserId(projectIds, mc.getUserId());
//                        if (userActive == null) {
//                            continue;
//                        }
//                        sendMessageMallID = userActive.getProjectId();
//                    }

                    var myObjBonusClearRemindSendMessageTask = bonusClearRemindSendMessageTaskRepository.getOne(bonusPoolId, mc.getUserId(), jsTime);
                    if (myObjBonusClearRemindSendMessageTask == null) {
                        var curExpireScoreBasic = projectExpireBonusRepository.curExpireScoreBasic(bonusPoolId, mc.getUserId(), null, jsTime, true);
                        var curExpireScoreActive = activeProduceBonusRepository.curExpireScoreActive(bonusPoolId, mc.getUserId(), null, jsTime, true);
                        BigDecimal curExpireScore = curExpireScoreBasic.first.add(curExpireScoreActive.first);


                        if (curExpireScore.compareTo(new BigDecimal("0")) == 1) {
                            List<Long> sendMessageMallIDs = new ArrayList<>();

                            //region 判断发送消息的项目
                            List<Long> projectIds_ExpireScore = new ArrayList<>();
                            if (!CollectionUtils.isEmpty(curExpireScoreBasic.second)) {
                                projectIds_ExpireScore.addAll(curExpireScoreBasic.second);
                            }
                            if (!CollectionUtils.isEmpty(curExpireScoreActive.second)) {
                                projectIds_ExpireScore.addAll(curExpireScoreActive.second);
                            }
                            projectIds_ExpireScore = projectIds_ExpireScore.stream().distinct().collect(Collectors.toList());
                            if (projectId > 0) {
                                if (!projectIds_ExpireScore.contains(projectId)) {
                                    continue;
                                }
                                sendMessageMallIDs.add(projectId);
                            } else {
                                for (var projectid2 : projectIds_ExpireScore) {
                                    if (!bonusClearNotRemindProjects.contains(projectid2) && !remindInformProjectId.contains(projectid2)) {
                                        sendMessageMallIDs.add(projectid2);
                                    }
                                }
                            }
                            if (CollectionUtils.isEmpty(sendMessageMallIDs)) {
                                continue;
                            }
                            //endregion

                            var totalCurExpireScoreBasic = projectExpireBonusRepository.curExpireScoreBasic(bonusPoolId, mc.getUserId(), null, jsTime, false);
                            var totalCurExpireScoreActive = activeProduceBonusRepository.curExpireScoreActive(bonusPoolId, mc.getUserId(), null, jsTime, false);
                            BigDecimal totalExpireScore = totalCurExpireScoreBasic.first.add(totalCurExpireScoreActive.first);
                            //var mallCard = memberRepository.getMemberId(mc.getMemberId());
                            var userObj = userRepository.getUserById(mc.getUserId());
                            if (userObj != null) {
                                try {
                                    for (var sendMessageMallID : sendMessageMallIDs) {
                                        BonusClearRemindsendMessageTask bonusClearRemindsendMessageTask = new BonusClearRemindsendMessageTask();
                                        bonusClearRemindsendMessageTask.setMemberPoolId(0L);
                                        bonusClearRemindsendMessageTask.setBonusPoolId(mc.getBonusPoolId());
                                        //bonusClearRemindsendMessageTask.setCardNo(mallCard.getCardNo());
                                        bonusClearRemindsendMessageTask.setCardNo("");
                                        bonusClearRemindsendMessageTask.setCreateTime(LocalDateTime.now());
                                        bonusClearRemindsendMessageTask.setCurExpireScore(curExpireScore.longValue());
                                        bonusClearRemindsendMessageTask.setGroupId(mc.getGroupId());
                                        //bonusClearRemindsendMessageTask.setMemberId(mallCard.getId());
                                        bonusClearRemindsendMessageTask.setMemberId(0L);
                                        bonusClearRemindsendMessageTask.setProjectId(sendMessageMallID);
                                        bonusClearRemindsendMessageTask.setMobile(userObj.getMobile());
                                        bonusClearRemindsendMessageTask.setTotalExpireScore(totalExpireScore.longValue());
                                        bonusClearRemindsendMessageTask.setUserId(mc.getUserId());
                                        bonusClearRemindsendMessageTask.setSendTime(sendTime);
                                        bonusClearRemindsendMessageTask.setExpireTime(jsTime);
                                        bonusClearRemindSendMessageTaskRepository.insert(bonusClearRemindsendMessageTask);
                                    }


                                } catch (Exception ex) {
                                }
                            }
                        }
                    }
                }
            }

            lastExecId = lastExecId + 1000;

            if (lastExecId >= maxExecId) {
                break;
            }
        }
    }

    //endregion

    //region bonusOrderClearRemindAddBasic_user
    private void bonusOrderClearRemindAddBasic_user(long groupId, long bonusPoolId, List<Long> bonusPoolProjectIdList, List<Long> remindInformProjectId, List<Long> bonusClearNotRemindProjects, long projectId, LocalDateTime jsTime, LocalDateTime sendTime) {

        long lastExecId = userRepository.minId(groupId);
        if (lastExecId > 0) {
            lastExecId = lastExecId - 1;
        }
        long maxExecId = userRepository.maxId(groupId);
        while (true) {
            List<UserProjectEntity> listMallCard = userRepository.getUserProjectJoinBonusgt0(lastExecId, (lastExecId + 1000), bonusPoolId);
            if (!CollectionUtils.isEmpty(listMallCard)) {
                for (var mallcard : listMallCard) {
                    sendMessageSave(bonusPoolId, remindInformProjectId, bonusClearNotRemindProjects, projectId, jsTime, sendTime, mallcard);
                }
            }
            lastExecId = lastExecId + 1000;
            if (lastExecId >= maxExecId + 3000) {
                break;
            }
        }

    }
    //endregion

    //region sendMessageSave
    private void sendMessageSave(long bonusPoolId, List<Long> remindInformProjectId, List<Long> bonusClearNotRemindProjects, long projectId, LocalDateTime jsTime, LocalDateTime sendTime, UserProjectEntity mallcard) {
        var curExpireScoreBasic = projectExpireBonusRepository.curExpireScoreBasic(bonusPoolId, mallcard.getId(), null, jsTime, true);
        var curExpireScoreActive = activeProduceBonusRepository.curExpireScoreActive(bonusPoolId, mallcard.getId(), null, jsTime, true);
        BigDecimal curExpireScore = curExpireScoreBasic.first.add(curExpireScoreActive.first);
        if (curExpireScore.compareTo(new BigDecimal("0")) == 1) {
            List<Long> sendMessageMallIDs = new ArrayList<>();

            //region 判断发送消息的项目
            List<Long> projectIds_ExpireScore = new ArrayList<>();
            if (!CollectionUtils.isEmpty(curExpireScoreBasic.second)) {
                projectIds_ExpireScore.addAll(curExpireScoreBasic.second);
            }
            if (!CollectionUtils.isEmpty(curExpireScoreActive.second)) {
                projectIds_ExpireScore.addAll(curExpireScoreActive.second);
            }
            projectIds_ExpireScore = projectIds_ExpireScore.stream().distinct().collect(Collectors.toList());
            if (projectId > 0) {
                if (!projectIds_ExpireScore.contains(projectId)) {
                    return;
                }
                sendMessageMallIDs.add(projectId);
            } else {
                for (var projectid2 : projectIds_ExpireScore) {
                    if (!bonusClearNotRemindProjects.contains(projectid2) && !remindInformProjectId.contains(projectid2)) {
                        sendMessageMallIDs.add(projectid2);
                    }
                }
            }
            if (CollectionUtils.isEmpty(sendMessageMallIDs)) {
                return;
            }
            //endregion

            var totalCurExpireScoreBasic = projectExpireBonusRepository.curExpireScoreBasic(bonusPoolId, mallcard.getId(), null, jsTime, false);
            var totalCurExpireScoreActive = activeProduceBonusRepository.curExpireScoreActive(bonusPoolId, mallcard.getId(), null, jsTime, false);
            BigDecimal totalExpireScore = totalCurExpireScoreBasic.first.add(totalCurExpireScoreActive.first);
            try {
                for (var sendMessageMallID : sendMessageMallIDs) {
                    BonusClearRemindsendMessageTask bonusClearRemindsendMessageTask = new BonusClearRemindsendMessageTask();
                    bonusClearRemindsendMessageTask.setMemberPoolId(0L);
                    bonusClearRemindsendMessageTask.setBonusPoolId(bonusPoolId);
                    //bonusClearRemindsendMessageTask.setCardNo(mallCard.getCardNo());
                    bonusClearRemindsendMessageTask.setCardNo("");
                    bonusClearRemindsendMessageTask.setCreateTime(LocalDateTime.now());
                    bonusClearRemindsendMessageTask.setCurExpireScore(curExpireScore.longValue());
                    bonusClearRemindsendMessageTask.setGroupId(mallcard.getGroupId());
                    //bonusClearRemindsendMessageTask.setMemberId(mallCard.getId());
                    bonusClearRemindsendMessageTask.setMemberId(0L);
                    bonusClearRemindsendMessageTask.setProjectId(sendMessageMallID);
                    bonusClearRemindsendMessageTask.setMobile(mallcard.getMobile());
                    bonusClearRemindsendMessageTask.setTotalExpireScore(totalExpireScore.longValue());
                    bonusClearRemindsendMessageTask.setUserId(mallcard.getId());
                    bonusClearRemindsendMessageTask.setSendTime(sendTime);
                    bonusClearRemindsendMessageTask.setExpireTime(jsTime);
                    bonusClearRemindSendMessageTaskRepository.insert(bonusClearRemindsendMessageTask);
                }
            } catch (Exception ex) {
            }
        }
    }
    //endregion

    //region  bonusOrderClearRemindAddActive

    private void bonusOrderClearRemindAddActive(long subGroupID, List<Long> bonusPoolProjectIdList, List<Long> remindInformProjectId, List<Long> bonusClearNotRemindProjects, long projectId, LocalDateTime jsTime, LocalDateTime sendTime) {
        long lastExecId = 0;
        long maxExecId = activeProduceBonusRepository.maxId(null);
        //var projectIds = bonusPoolProjectIdList.stream().filter(f -> !remindInformProjectId.contains(f)).collect(Collectors.toList());
        //projectIds = projectIds.stream().filter(f -> !bonusClearNotRemindProjects.contains(f)).collect(Collectors.toList());
        while (true) {
            List<ActiveProduceBonus> mallCardList = activeProduceBonusRepository.getActiveProduceBonusClearRemindList(subGroupID, lastExecId, (lastExecId + 1000), jsTime);
            if (!CollectionUtils.isEmpty(mallCardList)) {
                for (var mc : mallCardList) {

//                    long sendMessageMallID = 0;
//                    if (projectId > 0) {
//                        sendMessageMallID = projectId;
//                    } else {
//                        //bonusPoolProjectIdList.removeAll(remindInformProjectId);
//                        if (CollectionUtils.isEmpty(projectIds)) {
//                            continue;
//                        }
//                        if (projectIds.size() == 0) {
//                            continue;
//                        }
//                        var userActive = userActiveRepository.getByProjectIdsAndUserId(projectIds, mc.getUserId());
//                        if (userActive == null) {
//                            continue;
//                        }
//                        sendMessageMallID = userActive.getProjectId();
//                    }

                    var myObjBonusClearRemindSendMessageTask = bonusClearRemindSendMessageTaskRepository.getOne(subGroupID, mc.getUserId(), jsTime);
                    if (myObjBonusClearRemindSendMessageTask == null) {
                        //BigDecimal curExpireScore = activeProduceBonusRepository.curExpireScoreActive(subGroupID, mc.getUserId(), mc.getMemberId(), jsTime, true);
                        var curExpireScoreActive = activeProduceBonusRepository.curExpireScoreActive(subGroupID, mc.getUserId(), null, jsTime, true);
                        //var curExpireScoreBasic = projectExpireBonusRepository.curExpireScoreBasic(subGroupID, mc.getUserId(), null, jsTime, true);
                        //BigDecimal curExpireScore = curExpireScoreBasic.first.add(curExpireScoreActive.first);
                        BigDecimal curExpireScore = curExpireScoreActive.first;
                        if (curExpireScore.compareTo(new BigDecimal("0")) == 1) {

                            List<Long> sendMessageMallIDs = new ArrayList<>();

                            //region 判断发送消息的项目
                            List<Long> projectIds_ExpireScore = new ArrayList<>();
//                            if (!CollectionUtils.isEmpty(curExpireScoreBasic.second)) {
//                                projectIds_ExpireScore.addAll(curExpireScoreBasic.second);
//                            }
                            if (!CollectionUtils.isEmpty(curExpireScoreActive.second)) {
                                projectIds_ExpireScore.addAll(curExpireScoreActive.second);
                            }
                            projectIds_ExpireScore = projectIds_ExpireScore.stream().distinct().collect(Collectors.toList());
                            if (projectId > 0) {
                                if (!projectIds_ExpireScore.contains(projectId)) {
                                    continue;
                                }
                                sendMessageMallIDs.add(projectId);
                            } else {
                                for (var projectid2 : projectIds_ExpireScore) {
                                    if (!bonusClearNotRemindProjects.contains(projectid2) && !remindInformProjectId.contains(projectid2)) {
                                        sendMessageMallIDs.add(projectid2);
                                    }
                                }
                            }
                            if (CollectionUtils.isEmpty(sendMessageMallIDs)) {
                                continue;
                            }
                            //endregion


                            //var totalExpireScore = activeProduceBonusRepository.curExpireScoreActive(subGroupID, mc.getUserId(), mc.getMemberId(), jsTime, false);
                            var totalCurExpireScoreActive = activeProduceBonusRepository.curExpireScoreActive(subGroupID, mc.getUserId(), null, jsTime, false);
                            var totalCurExpireScoreBasic = projectExpireBonusRepository.curExpireScoreBasic(subGroupID, mc.getUserId(), null, jsTime, false);
                            BigDecimal totalExpireScore = totalCurExpireScoreBasic.first.add(totalCurExpireScoreActive.first);
                            //var mallCard = memberRepository.getMemberId(mc.getMemberId());
                            var userObj = userRepository.getUserById(mc.getUserId());
                            if (userObj != null) {
                                try {
                                    for (var sendMessageMallID : sendMessageMallIDs) {
                                        BonusClearRemindsendMessageTask bonusClearRemindsendMessageTask = new BonusClearRemindsendMessageTask();
                                        bonusClearRemindsendMessageTask.setMemberPoolId(0L);
                                        bonusClearRemindsendMessageTask.setBonusPoolId(mc.getBonusPoolId());
                                        //bonusClearRemindsendMessageTask.setCardNo(mallCard.getCardNo());
                                        bonusClearRemindsendMessageTask.setCardNo("");
                                        bonusClearRemindsendMessageTask.setCreateTime(LocalDateTime.now());
                                        bonusClearRemindsendMessageTask.setCurExpireScore(curExpireScore.longValue());
                                        bonusClearRemindsendMessageTask.setGroupId(mc.getGroupId());
                                        //bonusClearRemindsendMessageTask.setMemberId(mallCard.getId());
                                        bonusClearRemindsendMessageTask.setMemberId(0L);
                                        bonusClearRemindsendMessageTask.setProjectId(sendMessageMallID);
                                        bonusClearRemindsendMessageTask.setMobile(userObj.getMobile());
                                        bonusClearRemindsendMessageTask.setTotalExpireScore(totalExpireScore.longValue());
                                        bonusClearRemindsendMessageTask.setUserId(mc.getUserId());
                                        bonusClearRemindsendMessageTask.setSendTime(sendTime);
                                        bonusClearRemindsendMessageTask.setExpireTime(jsTime);
                                        bonusClearRemindSendMessageTaskRepository.insert(bonusClearRemindsendMessageTask);
                                    }

                                } catch (Exception ex) {

                                }
                            }
                        }
                    }
                }
            }

            lastExecId = lastExecId + 1000;

            if (lastExecId >= maxExecId) {
                break;
            }
        }
    }

    //endregion

    //region bonusOrderClearRemindSendMessageAsync

    private void bonusOrderClearRemindSendMessageAsync(long subGroupID) {
        long lastExecId = bonusClearRemindSendMessageTaskRepository.minId(null);
        if (lastExecId > 0) {
            lastExecId = lastExecId - 1;
        }
        long maxExecId = bonusClearRemindSendMessageTaskRepository.maxId(null);
        while (true) {
            var bonusClearRemindSendMessageTaskList = bonusClearRemindSendMessageTaskRepository.getBonusClearRemindsendMessageTaskList(subGroupID, lastExecId, (lastExecId + 1000));
            if (!CollectionUtils.isEmpty(bonusClearRemindSendMessageTaskList)) {
                for (var item : bonusClearRemindSendMessageTaskList) {
                    if (bonusOrderLockBusiness.isOrderClearTaskStop()) {
                        break;
                    }

                    //BonusClearRemindMsg bonusClearRemindMsg = BonusClearRemindMsg.build(item.getMobile(),
                    //        item.getCurExpireScore().intValue(), item.getTotalExpireScore().intValue(), item.getExpireTime());
                    //apiInvokeTaskBiz.insertTask(item.getGroupId(), item.getProjectId(), MessageTypeEnum.BONUS_CLEAR_REMIND_BIZ_MSG, bonusClearRemindMsg);
                    Bonus bonus = bonusRepository.selectBonusByUserIdBonusPoolId(item.getGroupId(), item.getBonusPoolId(), item.getUserId());
                    messageKeeperContext.getKeeper(MessageTypeEnum.BONUS_CLEAR_REMIND_BIZ_MSG)
                            .save(MessageBuilder.buildBonusClearRemindMsg(item, bonus));
                    bonusClearRemindSendMessageTaskRepository.deleteById(item.getId());
                }
            }
            lastExecId = lastExecId + 1000;
            if (lastExecId >= maxExecId) {
                break;
            }
        }
    }

    //endregion

    //endregion

    //region 判断基础积分是否有清零

    /* *
     * 判断基础积分是否有清零
     */
    private boolean isBasicClear(long bonusPoolId, LocalDateTime currentTime) {
        var isBonusClearUpdateTas = bonusOrderLockBusiness.isBonusClearUpdateTas(bonusPoolId);
        if (isBonusClearUpdateTas) {
            return false;
        }

        //region 判断当天有没有积分清零规则
        LocalDateTime dts = currentTime.toLocalDate().atTime(0, 0, 0);
        LocalDateTime dts_end = dts.toLocalDate().atTime(23, 59, 59, 999);
        var bonusClearRuleList = bonusClearRuleRepository.getListAsync(bonusPoolId, dts);
        boolean isBonusClear = false;
        for (var bonusClear : bonusClearRuleList) {
            if ((bonusClear.getClearTime().isAfter(dts) || bonusClear.getClearTime().equals(dts)) && (bonusClear.getClearTime().isBefore(dts_end))) {
                isBonusClear = true;
                break;
            }
        }
        if (!isBonusClear) {
            return false;
        }
        //endregion

        List<Project> projectList = projectRepository.getProjectListNormal(bonusPoolId);
        if (CollectionUtils.isEmpty(projectList)) {
            return false;
        }
        List<Long> projectIds = projectList.stream().map(m -> m.getId()).collect(Collectors.toList());

        List<ProjectExpireBonus> listBasicClearOne = projectExpireBonusRepository.getListBasicClearOne(bonusPoolId, projectIds, LocalDateTime.now());
        if (CollectionUtils.isEmpty(listBasicClearOne)) {
            return false;
        }
        return true;
    }
    //endregion

    //region 判断活动积分是否有清零

    /* *
     * 判断活动积分是否有清零
     */
    private boolean isActiveProduce(long bonusPoolId) {
        List<Project> projectList = projectRepository.getProjectListNormal(bonusPoolId);
        if (CollectionUtils.isEmpty(projectList)) {
            return false;
        }
        List<Long> projectIds = projectList.stream().map(m -> m.getId()).collect(Collectors.toList());
        List<ActiveProduceBonus> listActiveProduceOne = activeProduceBonusRepository.getListActiveProduceOne(bonusPoolId, projectIds, LocalDateTime.now());
        if (CollectionUtils.isEmpty(listActiveProduceOne)) {
            return false;
        }
        return true;
    }
    //endregion

    //region 物理删除一个月以前的预清零逻辑删除数据
    public void reomoveProjectExpireBonus() {
        long lastExecId = projectExpireBonusRepository.minId();

        if (lastExecId > 0) {
            lastExecId = lastExecId - 1;
        }
        long maxExecId = projectExpireBonusRepository.maxId();
        if (maxExecId == 0) {
            return;
        }
        while (true) {
            var mallExpireBonusList = projectExpireBonusRepository.getProjectExpireBonusRemoveListIds(lastExecId, lastExecId + 500);
            if (!CollectionUtils.isEmpty(mallExpireBonusList)) {
                List<Long> ids = mallExpireBonusList.stream().map(m -> m.getId()).collect(Collectors.toList());
                projectExpireBonusRepository.deleteManyAsync(ids);
            }
            lastExecId = lastExecId + 500;
            if (lastExecId >= maxExecId) {
                break;
            }
        }
    }

    public void reomoveActiveProduceBonus() {
        long lastExecId = activeProduceBonusRepository.minId();
        if (lastExecId > 0) {
            lastExecId = lastExecId - 1;
        }
        long maxExecId = activeProduceBonusRepository.maxId();
        if (maxExecId == 0) {
            return;
        }
        while (true) {
            List<ActiveProduceBonus> activeProduceBonusRepositoryList = activeProduceBonusRepository.getActiveProduceBonusRemoveListIds(lastExecId, lastExecId + 500);
            if (!CollectionUtils.isEmpty(activeProduceBonusRepositoryList)) {
                List<Long> ids = activeProduceBonusRepositoryList.stream().map(m -> m.getId()).collect(Collectors.toList());
                activeProduceBonusRepository.deleteManyAsync(ids);
            }
            lastExecId = lastExecId + 500;
            if (lastExecId >= maxExecId) break;
        }
    }
    //endregion
}
