package com.jd.mallcoo.crm.service;

import cn.hutool.core.collection.ListUtil;
import com.google.common.primitives.Longs;
import com.jd.mallcoo.crm.business.BonusOrderLockBusiness;
import com.jd.mallcoo.crm.business.bonus.order.center.BonusOrderTacticContext;
import com.jd.mallcoo.crm.domain.BonusNotSumBonusEntity;
import com.jd.mallcoo.crm.domain.BonusOrderTaskUserEntity;
import com.jd.mallcoo.crm.enums.ActivityClearTimeTypeEnum;
import com.jd.mallcoo.crm.enums.BonusOrderTaskTypeEnum;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.pojo.json.BonusActivityRuleInfo;
import com.jd.mallcoo.crm.repository.*;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.Callable;
import java.util.concurrent.ExecutorService;
import java.util.stream.Collectors;

@Service
public class BonusOrderService {

    //region 仓储
    @Resource
    private BonusOrderTacticContext bonusOrderTacticContext;
    @Resource
    private BusinessPoolRepository businessPoolRepository;
    @Resource
    private BonusClearRuleRepository bonusClearRuleRepository;
    @Resource
    private BonusOrderMemberTaskRepository bonusOrderMemberTaskRepository;
    @Resource
    private BonusOrderTaskRepository bonusOrderTaskRepository;
    @Resource
    private BonusOrderLockBusiness bonusOrderLockBusiness;
    @Resource
    private BonusHistoryUserRepository bonusHistoryUserRepository;
    @Resource
    private BonusOrderUserBackrollRepository bonusOrderUserBackrollRepository;
    @Resource
    private BonusOrderRepository bonusOrderRepository;
    @Resource
    private ProjectBasicTotalBonusRepository projectBasicTotalBonusRepository;
    @Resource
    private ProjectExpireBonusRepository projectExpireBonusRepository;
    @Resource
    private BonusOrderErrorRepository bonusOrderErrorRepository;
    @Resource
    private ActiveProduceBonusRepository activeProduceBonusRepository;
    @Resource
    private MemberRepository memberRepository;
    @Resource
    private BonusRepository bonusRepository;
    @Resource
    private BonusOrderLockTaskRepository bonusOrderLockTaskRepository;

    //region 积分订单化线程池
//    @Resource(name = "bonusOrderThreadPool")
//    private ExecutorService bonusOrderThreadPool;

    private final Logger logger = LoggerFactory.getLogger(getClass());

    @Resource(name = "bonusOrderThreadPoolTwo")
    private ExecutorService bonusOrderThreadPoolTwo;

    @Resource(name = "bonusOrderThreadPoolTwo2")
    private ExecutorService bonusOrderThreadPoolTwo2;

    //endregion
//    @Resource(name = "bonusOrderUserBackrollThreadPool")
//    private ExecutorService bonusOrderUserBackrollThreadPool;

    @Resource(name = "bonusOrderUserBackrollThreadPoolTwo")
    private ExecutorService bonusOrderUserBackrollThreadPoolTwo;

    @Resource(name = "consumerProductBonusTaskTwo")
    private ExecutorService consumerProductBonusTaskTwo;


    //@Value("#{'${spring.quartz.job-store-type:jdbc}'.trim() == '' ? 'jdbc' : '${spring.quartz.job-store-type:jdbc}'.trim()}")
    @Value("${spring.quartz.job-store-type:jdbc}")
    private String quertzType;

    public static boolean isconsumerProductBonusTask = false;
    //endregion

    //region 基础积分生产，积分使用，活动积分生产

    //region consumerProductBonusTask-基础积分生产，积分使用，活动积分生产

    /**
     * consumerProductBonusTask-基础积分生产，积分使用，活动积分生产
     */
    public void consumerProductBonusTask() {
        //region 注释
//        if (!quertzType.trim().equals("memory")) {
//            if (!isconsumerProductBonusTask) {
//                isconsumerProductBonusTask = true;
//            } else {
//                return;
//            }
//        }
        //endregion

        try {
            consumeProuductBonusTaskRun(0L, 100L, 10, bonusOrderThreadPoolTwo);
        } catch (Exception ex) {
            logger.error("bonusOrderTaskAsync exception", ex);
        }
//        isconsumerProductBonusTask = false;
    }
    //endregion

    //region consumerProductBonusTask2-基础积分生产，积分使用，活动积分生产
    public void consumerProductBonusTask2() throws InterruptedException {
        //region 注释
//        if (!quertzType.trim().equals("memory")) {
//            Thread.sleep(500);
//            //总开关判断程序运行
////        List<BusinessPool> listGroup = businessPoolRepository.getBusinessPoolList();
////
////        if (!CollectionUtils.isEmpty(listGroup)) {
////            for (var subGroup : listGroup) {
////                var listMallCardTask = bonusOrderMemberTaskRepository.getList(subGroup.getId(), 100L, null);
////                consumerProductBonusTaskCall(listMallCardTask,bonusOrderThreadPoolTwo2);
////            }
////        }
//            if (!isconsumerProductBonusTask) {
//                isconsumerProductBonusTask = true;
//            } else {
//                return;
//            }
//        }
        //endregion

        try {
            consumeProuductBonusTaskRun(100L, null, 10, bonusOrderThreadPoolTwo2);
        } catch (Exception ex) {
            logger.error("bonusOrderTaskAsync exception", ex);
        }
//        isconsumerProductBonusTask = false;
    }
    //endregion

    //region consumeProuductBonusTaskRun
    private void consumeProuductBonusTaskRun(Long midTotaCount, Long maxTotalCount, int taskCount, ExecutorService myExecutorService) {
        //总开关判断程序运行
        List<BusinessPool> listGroup = businessPoolRepository.getBusinessPoolList();

        if (!CollectionUtils.isEmpty(listGroup)) {

            //region 注释
//            for (var subGroup : listGroup) {
//                var listMallCardTask = bonusOrderMemberTaskRepository.getList(subGroup.getId(),0L,100L);
//                consumerProductBonusTaskRun(listMallCardTask,bonusOrderThreadPoolTwo);
//            }
//            List<BusinessPool> listGroup = new ArrayList<>();
//            for (var bonusPoolItem : listGroup1) {
//                if (!bonusOrderLockBusiness.isUserBackrollLock(bonusPoolItem.getId())) {
//                    listGroup.add(bonusPoolItem);
//                }
//            }
//            if (!CollectionUtils.isEmpty(listGroup)) {
            //endregion

            for (var subGroup : listGroup) {
                long myHistoryMaxBonusHistoryUserId = bonusOrderLockBusiness.historyMaxBonusHistoryUserId(subGroup.getGroupId(), subGroup.getId());
                List<BonusClearRule> listbonusClearRule = bonusClearRuleRepository.getListAsync(subGroup.getId(), LocalDateTime.now());
                var listMallCardTask = bonusOrderMemberTaskRepository.getList(subGroup.getId(), midTotaCount, maxTotalCount);
                consumerProductBonusTaskCall(listMallCardTask, myExecutorService, taskCount, myHistoryMaxBonusHistoryUserId, listbonusClearRule);
            }

            //region 开启多线程

//            try {
//                List<List<BusinessPool>> split = ListUtil.split(listGroup, listGroup.size() / 2 + 1);
//                List<Callable<Object>> callables = new ArrayList<>();
//                for (List<BusinessPool> tasks : split) {
//                    Callable<Object> callable = () -> {
//                        for (BusinessPool subGroup : tasks) {
//                            var listMallCardTask = bonusOrderMemberTaskRepository.getList(subGroup.getId(), midTotaCount, maxTotalCount);
//                            consumerProductBonusTaskCall(listMallCardTask, bonusOrderThreadPoolTwo);
//                        }
//                        return true;
//                    };
//                    callables.add(callable);
//                }
//                // 等待所有任务执行完成
//                consumerProductBonusTaskTwo.invokeAll(callables);
//            } catch (Exception exception) {
//                logger.error("bonusOrderTaskAsync exception", exception);
//            }
//            }
            //endregion
        }
    }

    private void consumerProductBonusTaskCall(List<BonusOrderMemberTask> listMallCardTask, ExecutorService myExecutorService, int taskCount, long myHistoryMaxBonusHistoryUserId, List<BonusClearRule> listbonusClearRule) {
        if (!CollectionUtils.isEmpty(listMallCardTask)) {
            //region 注释
//                    for (var mc : listMallCardTask) {
//                        bonusOrderTaskAsync(mc);
//                    }


//                    List<List<BonusOrderMemberTask>> partition = Lists.partition(listMallCardTask, 10);
//                    for (List<BonusOrderMemberTask> sub : partition) {
//                        sub.stream().map(p -> CompletableFuture.supplyAsync(() -> bonusOrderTaskAsync(p), bonusOrderThreadPool))
//                                .map(CompletableFuture::join).collect(Collectors.toList());
//
//                    }
            //endregion

            try {
                List<List<BonusOrderMemberTask>> split = ListUtil.split(listMallCardTask, listMallCardTask.size() / taskCount + 1);
                List<Callable<Object>> callables = new ArrayList<>();
                for (List<BonusOrderMemberTask> tasks : split) {
                    Callable<Object> callable = () -> {
                        for (BonusOrderMemberTask task : tasks) {
                            bonusOrderTaskAsync(task, myHistoryMaxBonusHistoryUserId, listbonusClearRule);
                        }
                        return true;
                    };
                    callables.add(callable);
                }
                // 等待所有任务执行完成
                myExecutorService.invokeAll(callables);
            } catch (Exception exception) {
                logger.error("bonusOrderTaskAsync exception", exception);
            }
        }
    }
    //endregion

    //region BonusOrderTaskAsync

    private boolean bonusOrderTaskAsync(BonusOrderMemberTask bonusOrderMallCardTask, long myHistoryMaxBonusHistoryUserId, List<BonusClearRule> listbonusClearRule) {
        var mallcardInfo = bonusOrderMallCardTask.getId().split("_");
        long userId = Long.parseLong(mallcardInfo[1]);
        //long memberId = Long.parseLong(mallcardInfo[2]);
        long lastExecId = 0;
        while (true) {
            var listBonusOrderTask = bonusOrderTaskRepository.getList(lastExecId, bonusOrderMallCardTask.getBonusPoolId(), userId, null);
            if (listBonusOrderTask == null || listBonusOrderTask.size() == 0) {
                bonusOrderMemberTaskRepository.updateOne(bonusOrderMallCardTask.getId(), 0, null);
                break;
            }
            var bonusUserHistoryIds = listBonusOrderTask.stream().filter(f -> !f.getBonusHistoryUserId().equals(0L)).map(m -> m.getBonusHistoryUserId()).collect(Collectors.toList());
            Map<Long, BonusHistoryUser> dicBonusHistory = new LinkedHashMap<>();
            if (!CollectionUtils.isEmpty(bonusUserHistoryIds)) {
                //getBonuserOrderSaveTaskByIdList
                List<BonusHistoryUser> bonuserOrderSaveTaskByIdList = bonusHistoryUserRepository.getBonuserOrderSaveTaskByIdList(bonusUserHistoryIds);
                if (!CollectionUtils.isEmpty(bonuserOrderSaveTaskByIdList)) {
                    bonuserOrderSaveTaskByIdList.forEach(b -> dicBonusHistory.put(b.getId(), b));
                }
            }
            for (var bonusOrderTask : listBonusOrderTask) {
                if (bonusOrderLockBusiness.isOrderTaskStop()) {
                    break;
                }
                if (bonusOrderTask.getTaskType() == BonusOrderTaskTypeEnum.BONUSUSE.getCode() ||
                        bonusOrderTask.getTaskType() == BonusOrderTaskTypeEnum.BASICBONUSPRODUCT.getCode() ||
                        bonusOrderTask.getTaskType() == BonusOrderTaskTypeEnum.ACTIVITYBONUSPRODUCT.getCode()) {
                    if (bonusOrderTask.getBonusAction().intValue() != 0) {
                        var res = bonusOrderTacticContext.execBonusOrder(bonusOrderTask, myHistoryMaxBonusHistoryUserId, listbonusClearRule);
                        if (res.getBizCode() == 1 || res.getBizCode() == -20) {
                            bonusOrderMallCardTask.setTaskCount(bonusOrderMallCardTask.getTaskCount() - 1);
                            // bonusOrderMemberTaskRepository.updateOne(bonusOrderMallCardTask.getId(), -1, (long) 1);
                        }
                    } else {
                        //region 重新查询积分变更记录表进行积分订单化计算
                        var myBonusHistoryUser = dicBonusHistory.containsKey(bonusOrderTask.getBonusHistoryUserId()) ? dicBonusHistory.get(bonusOrderTask.getBonusHistoryUserId()) : null;
                        if (myBonusHistoryUser != null && myBonusHistoryUser.getBonus().compareTo(BigDecimal.ZERO) != 0) {
                            if (!CollectionUtils.isEmpty(myBonusHistoryUser.getBonusActivityRuleInfoList()) && myBonusHistoryUser.getBonus().compareTo(new BigDecimal("0")) == 1) {
                                //region 消费新规则数据进订单化Task表
                                for (BonusActivityRuleInfo mBonusActivityRule2Info : myBonusHistoryUser.getBonusActivityRuleInfoList()) {
                                    if (!(mBonusActivityRule2Info.getBonus().compareTo(BigDecimal.ZERO) == 0)) {
                                        var myTaskType = mBonusActivityRule2Info.getActivityClearTimeType() == ActivityClearTimeTypeEnum.NOALONECLEAR.getCode() ? BonusOrderTaskTypeEnum.BASICBONUSPRODUCT.getCode() : BonusOrderTaskTypeEnum.ACTIVITYBONUSPRODUCT.getCode();
                                        var taskItem = setBonusOrderTaskList(mBonusActivityRule2Info.getBonusClearTime(), myTaskType, myBonusHistoryUser, mBonusActivityRule2Info.getBonus(), 0);
                                        var res = bonusOrderTacticContext.execBonusOrder(taskItem, myHistoryMaxBonusHistoryUserId, listbonusClearRule);
                                        if (res.getBizCode() == 1 || res.getBizCode() == -20) {
                                            bonusOrderMallCardTask.setTaskCount(bonusOrderMallCardTask.getTaskCount() - 1);
                                            // bonusOrderMemberTaskRepository.updateOne(bonusOrderMallCardTask.getId(), -1, (long) 1);
                                        }
                                    }
                                }
                                //endregion
                            } else {
                                var myTaskType = myBonusHistoryUser.getBonus().compareTo(new BigDecimal("0")) == 1 ? BonusOrderTaskTypeEnum.BASICBONUSPRODUCT.getCode() : BonusOrderTaskTypeEnum.BONUSUSE.getCode();
                                var taskItem = setBonusOrderTaskList(null, myTaskType, myBonusHistoryUser, myBonusHistoryUser.getBonus(), 0);
                                var res = bonusOrderTacticContext.execBonusOrder(taskItem, myHistoryMaxBonusHistoryUserId, listbonusClearRule);
                                if (res.getBizCode() == 1 || res.getBizCode() == -20) {
                                    bonusOrderMallCardTask.setTaskCount(bonusOrderMallCardTask.getTaskCount() - 1);
                                    // bonusOrderMemberTaskRepository.updateOne(bonusOrderMallCardTask.getId(), -1, (long) 1);
                                }
                            }
                        }
                        //endregion
                        bonusOrderTaskRepository.deleteById(bonusOrderTask.getId());
                    }
                } else if (bonusOrderTask.getTaskType() == BonusOrderTaskTypeEnum.BASICBONUSCLEAR.getCode() ||
                        bonusOrderTask.getTaskType() == BonusOrderTaskTypeEnum.ACTIVITYBONUSCLEAR.getCode()) {
                    var res = bonusOrderTacticContext.execBonusOrder(bonusOrderTask, myHistoryMaxBonusHistoryUserId, listbonusClearRule);
                    if (res.getBizCode() == 1 || res.getBizCode() == -20) {
                        bonusOrderMallCardTask.setTaskCount(bonusOrderMallCardTask.getTaskCount() - 1);
                        // bonusOrderMemberTaskRepository.updateOne(bonusOrderMallCardTask.getId(), -1, (long) 1);
                    }
                }
            }
            //Long maxid = listBonusOrderTask.stream().map(BonusOrderTask::getId).reduce(Long::max).orElse(null);  // 使用Long的max方法比较
            lastExecId = listBonusOrderTask.get(listBonusOrderTask.size() - 1).getId();

        }
        return true;

    }

    //endregion


    //region setBonusOrderTaskList

    /**
     * setBonusOrderTaskList
     */
    private BonusOrderTask setBonusOrderTaskList(LocalDateTime bonusExpireTime, int taskType, BonusHistoryUser objBonus, BigDecimal bonus, Integer IsUserBackroll) {

        //region bonusOrderTaskObj赋值
        var bonusOrderTaskObj = new BonusOrderTask();
        bonusOrderTaskObj.setBonusPoolId(objBonus.getBonusPoolId());
        bonusOrderTaskObj.setProjectId(objBonus.getProjectId());
        bonusOrderTaskObj.setBonusTime(objBonus.getBonusTime());
        bonusOrderTaskObj.setBonus(bonus);
        bonusOrderTaskObj.setTaskType(taskType);
        bonusOrderTaskObj.setUserId(objBonus.getUserId());
        bonusOrderTaskObj.setBonusAction(objBonus.getBonusAction());
        bonusOrderTaskObj.setActionName("");
        bonusOrderTaskObj.setBonusHistoryUserId(objBonus.getId());
        bonusOrderTaskObj.setUsableBonus(objBonus.getUseableBonus());
        bonusOrderTaskObj.setMobile(objBonus.getMobile());
        bonusOrderTaskObj.setCardNo(objBonus.getCardNo());
        bonusOrderTaskObj.setBizDesc("");
        bonusOrderTaskObj.setGroupId(objBonus.getGroupId());
        bonusOrderTaskObj.setMemberId(objBonus.getMemberId());
        bonusOrderTaskObj.setCreateTime(objBonus.getCreateTime());
        bonusOrderTaskObj.setCalculateTime(objBonus.getCalculateTime());
        bonusOrderTaskObj.setUpdateTime(LocalDateTime.now());
        bonusOrderTaskObj.setBonusExpireTime(bonusExpireTime);
        bonusOrderTaskObj.setIsUserBackroll(IsUserBackroll);
        bonusOrderTaskObj.setReturnBonusHistoryUserId(objBonus.getReturnBonusHistoryUserId());
        bonusOrderTaskObj.setIsReturnAccomplish(objBonus.getIsReturnAccomplish());
        bonusOrderTaskObj.setIsReturnBonus(objBonus.getIsReturnBonus());
        //endregion

        return bonusOrderTaskObj;
    }
    //endregion


    //endregion

    //region 基础积分清理计划更改

    /**
     * 基础积分清理计划更改
     */
    public void basicBonusClearUpdateAsync() {
        //总开关判断程序运行
        List<BusinessPool> listGroup = businessPoolRepository.getBusinessPoolList(); // _setting.Value.SubGroupList;
        if (!CollectionUtils.isEmpty(listGroup)) {
            for (var subGroup : listGroup) {
                var isBonusClearUpdateTas = bonusOrderLockBusiness.isBonusClearUpdateTas(subGroup.getId());
                if (isBonusClearUpdateTas) {
                    long myHistoryMaxBonusHistoryUserId = bonusOrderLockBusiness.historyMaxBonusHistoryUserId(subGroup.getGroupId(), subGroup.getId());
                    List<BonusClearRule> listbonusClearRule = bonusClearRuleRepository.getListAsync(subGroup.getId(), LocalDateTime.now());

                    BonusOrderTask objRequest = new BonusOrderTask();
                    objRequest.setCreateTime(LocalDateTime.now());
                    objRequest.setCalculateTime(LocalDateTime.now());
                    objRequest.setBonusPoolId(subGroup.getId());
                    objRequest.setBonusTime(LocalDateTime.now());
                    objRequest.setTaskType(BonusOrderTaskTypeEnum.BASICBONUSCLEARUPDATE.getCode());
                    bonusOrderTacticContext.execBonusOrder(objRequest, myHistoryMaxBonusHistoryUserId, listbonusClearRule);
                }
            }
        }
    }
    //endregion

    //region 积分变更记录数据导入到积分订单任务表中

    //region setBonusOrderTaskList

    /**
     * setBonusOrderTaskList
     */
    private void setBonusOrderTaskList(List<BonusOrderTask> addBonusOrderTaskList, LocalDateTime bonusExpireTime,
                                       int taskType,
                                       Long groupId, Long bonusPoolId, Long bonusHistoryUserId,
                                       Long userId, BigDecimal bonus, Integer IsUserBackroll) {

        //region bonusOrderTaskObj赋值
        var bonusOrderTaskObj = new BonusOrderTask();
        bonusOrderTaskObj.setBonusPoolId(bonusPoolId);
        bonusOrderTaskObj.setProjectId(0L);
        bonusOrderTaskObj.setBonusTime(LocalDateTime.now());
        bonusOrderTaskObj.setBonus(bonus);
        bonusOrderTaskObj.setTaskType(taskType);
        bonusOrderTaskObj.setUserId(userId);
        bonusOrderTaskObj.setBonusAction(0);
        bonusOrderTaskObj.setActionName("");
        bonusOrderTaskObj.setBonusHistoryUserId(bonusHistoryUserId);
        bonusOrderTaskObj.setUsableBonus(BigDecimal.ZERO);
        bonusOrderTaskObj.setMobile("");
        bonusOrderTaskObj.setCardNo("");
        bonusOrderTaskObj.setBizDesc("");
        bonusOrderTaskObj.setGroupId(groupId);
        bonusOrderTaskObj.setMemberId(0L);
        bonusOrderTaskObj.setCreateTime(LocalDateTime.now());
        bonusOrderTaskObj.setCalculateTime(LocalDateTime.now());
        bonusOrderTaskObj.setUpdateTime(LocalDateTime.now());
        bonusOrderTaskObj.setBonusExpireTime(bonusExpireTime);
        bonusOrderTaskObj.setIsUserBackroll(IsUserBackroll);
        bonusOrderTaskObj.setReturnBonusHistoryUserId(0L);
        bonusOrderTaskObj.setIsReturnAccomplish(0);
        bonusOrderTaskObj.setIsReturnBonus(0);
        //endregion

        addBonusOrderTaskList.add(bonusOrderTaskObj);
    }
    //endregion

    //region 积分变更记录数据导入到积分订单任务表中

    /**
     * 积分变更记录数据导入到积分订单任务表中
     */
    public void importBonusOrderAsync() {
        List<BusinessPool> listGroup = businessPoolRepository.getBusinessPoolList();

        if (!CollectionUtils.isEmpty(listGroup)) {
            for (var subGroup : listGroup) {
                if (bonusOrderLockBusiness.isUserBackrollLock(subGroup.getId())) {
                    continue;
                }
                var myBonusHistoryUserId = bonusOrderLockBusiness.historyMaxBonusHistoryUserId(subGroup.getGroupId(), subGroup.getId());

                var isImportHost = bonusOrderLockBusiness.isImportBonusHistoryUserHistoryDataDone(subGroup.getId());
                if (isImportHost) {
                    importBonusOrderTask(subGroup.getGroupId(), subGroup.getId(), myBonusHistoryUserId);
                    importBonusOrderAuditStatusTask(subGroup.getGroupId(), subGroup.getId(), myBonusHistoryUserId);
                } else {
                    importBonusOrderHistoryTask(subGroup.getGroupId(), subGroup.getId(), myBonusHistoryUserId, 0, 0, 0);
                }
            }
        }
    }
    //endregion

    //region 积分变更记录进入BonusOrderTask表中

    /**
     * 积分变更记录进入BonusOrderTask表中
     *
     * @param bonusPoolId
     * @param bonusHistoryUserId
     */
    private void importBonusOrderTask(long groupid, long bonusPoolId, long bonusHistoryUserId) {
        long maxId = bonusHistoryUserId;
        long lastExecId = bonusOrderLockBusiness.getImportBonusOrderAsync(bonusPoolId);
        if (lastExecId < maxId) {
            lastExecId = maxId;
        }

        var isBasicBonusClearLockRun = bonusOrderLockBusiness.basicBonusClearLock_IsLock(bonusPoolId);
        if (isBasicBonusClearLockRun) {
            return;
        }

//        Map<String, Long> dicUserLock = new LinkedHashMap<>();
        Map<String, Long> dicUserLock2 = new LinkedHashMap<>();

        long bonusHistoryUserMaxId = bonusHistoryUserRepository.getMaxId();

        List<BonusHistoryUser> listBonus = bonusHistoryUserRepository.getBonuserOrderSaveTaskList(lastExecId, bonusPoolId, null, null);

        if (!CollectionUtils.isEmpty(listBonus)) {
            List<BonusOrderTask> addBonusOrderTaskList = new ArrayList<>();


            for (var objBonus : listBonus) {
                //region 注释
//                if (!CollectionUtils.isEmpty(objBonus.getBonusActivityRuleInfoList()) && objBonus.getBonus().compareTo(new BigDecimal("0")) == 1) {
//                    //region 消费新规则数据进订单化Task表
//
//                    for (BonusActivityRuleInfo mBonusActivityRule2Info : objBonus.getBonusActivityRuleInfoList()) {
//                        if (!(mBonusActivityRule2Info.getBonus().compareTo(BigDecimal.ZERO) == 0)) {
//                            var myTaskType = mBonusActivityRule2Info.getActivityClearTimeType() == ActivityClearTimeTypeEnum.NOALONECLEAR.getCode() ? BonusOrderTaskTypeEnum.BASICBONUSPRODUCT.getCode() : BonusOrderTaskTypeEnum.ACTIVITYBONUSPRODUCT.getCode();
//                            setBonusOrderTaskList(addBonusOrderTaskList, mBonusActivityRule2Info.getBonusClearTime(), myTaskType, objBonus, mBonusActivityRule2Info.getBonus(), 0);
//
//                            var myKey2 = bonusPoolId + "_" + objBonus.getUserId() + "_0";// + objBonus.getMemberId();
//                            if (dicUserLock2.containsKey(myKey2)) {
//                                var myobj2 = dicUserLock2.get(myKey2) + 1;
//                                dicUserLock2.remove(myKey2);
//                                dicUserLock2.put(myKey2, myobj2);
//                            } else {
//                                dicUserLock2.put(myKey2, (long) 1);
//                            }
//                        }
//                    }
//
//                    //endregion
//                } else {
                //endregion
                var myTaskType = objBonus.getBonus().compareTo(new BigDecimal("0")) == 1 ? BonusOrderTaskTypeEnum.BASICBONUSPRODUCT.getCode() : BonusOrderTaskTypeEnum.BONUSUSE.getCode();
                //region 注释
//                if (objBonus.getBonus().compareTo(new BigDecimal("0")) == -1 && objBonus.getBonusAction() == BonusActionEnum.BONUS_CLEAR_REDU.getCode() && !objBonus.getProjectId().equals(0)) {
//                    myTaskType = BonusOrderTaskTypeEnum.BASICBONUSCLEAR.getCode();
//                }
                //endregion

                setBonusOrderTaskList(addBonusOrderTaskList, null, myTaskType, groupid, bonusPoolId, objBonus.getId(), objBonus.getUserId(), objBonus.getBonus(), 0);

//                setBonusOrderTaskList(addBonusOrderTaskList, null, myTaskType, objBonus, objBonus.getBonus(), 0);

                //region dicUserLock填充

//                    if (objBonus.getBonus().compareTo(new BigDecimal("0")) == -1) {
//                        var myKey = "BonsOrderLock_" + bonusPoolId + "_" + objBonus.getUserId() + "_0";// + objBonus.getMemberId();
//                        if (dicUserLock.containsKey(myKey)) {
//                            var myVal2 = dicUserLock.get(myKey) + 1;
//                            dicUserLock.remove(myKey);
//                            dicUserLock.put(myKey, myVal2);
//                        } else {
//                            dicUserLock.put(myKey, (long) 1);
//                        }
//                    }

                //endregion

                //region dicUserLock2 Loadding

                var myKey2 = bonusPoolId + "_" + objBonus.getUserId() + "_0";// + objBonus.getMemberId();
                if (dicUserLock2.containsKey(myKey2)) {
                    var myVal2 = dicUserLock2.get(myKey2) + 1;
                    dicUserLock2.remove(myKey2);
                    dicUserLock2.put(myKey2, myVal2);
                } else {
                    dicUserLock2.put(myKey2, (long) 1);
                }

                //endregion
            }
//            }

            lastExecId = listBonus.get(listBonus.size() - 1).getId();
            bonusOrderLockBusiness.setImportBonusOrderAsync(groupid, bonusPoolId, lastExecId);
            //region 注释
//            for (Map.Entry<String, Long> keyValuePair : dicUserLock.entrySet()) {
//                bonusOrderLockBusiness.addUserBonusLock(groupid, keyValuePair.getKey(), keyValuePair.getValue());
//            }
            //endregion
            bonusOrderTaskRepository.saveBatch(addBonusOrderTaskList);
            for (Map.Entry<String, Long> keyValuePair : dicUserLock2.entrySet()) {
                var mallcardInfo = keyValuePair.getKey().split("_");
                bonusOrderMemberTaskRepository.insertUpdateInc(Longs.tryParse(mallcardInfo[0]), Longs.tryParse(mallcardInfo[1]), Longs.tryParse(mallcardInfo[2]), keyValuePair.getValue());
            }
        } else {
            bonusOrderLockBusiness.setImportBonusOrderAsync(groupid, bonusPoolId, bonusHistoryUserMaxId);
        }
    }

    //endregion

    //region 积分变更记录进入BonusOrderTask审核通过的

    /**
     * 积分变更记录进入BonusOrderTask审核通过的
     *
     * @param bonusPoolId
     * @param bonusHistoryUserId
     */
    private void importBonusOrderAuditStatusTask(long groupid, long bonusPoolId, long bonusHistoryUserId) {
        var maxId = bonusHistoryUserId;
        long maxAuditStatusIndex = bonusOrderLockBusiness.getImportBonusOrderAuditStatusAsync(bonusPoolId);
        var isBasicBonusClearLockRun = bonusOrderLockBusiness.basicBonusClearLock_IsLock(bonusPoolId);

        if (isBasicBonusClearLockRun) {
            return;
        }

//        Map<String, Long> dicUserLock = new LinkedHashMap<>();
        Map<String, Long> dicUserLock2 = new LinkedHashMap<>();
        List<BonusHistoryUser> listBonus = new ArrayList<>();

        listBonus = bonusHistoryUserRepository.getBonuserOrderAuditStatusSaveTaskList(bonusPoolId, bonusHistoryUserId, maxAuditStatusIndex);
        if (!CollectionUtils.isEmpty(listBonus)) {
            List<BonusOrderTask> addBonusOrderTaskList = new ArrayList<>();
            for (var objBonus : listBonus) {
                //region 注释
//                if (!CollectionUtils.isEmpty(objBonus.getBonusActivityRuleInfoList()) && objBonus.getBonus().compareTo(new BigDecimal("0")) == 1) {
//                    for (BonusActivityRuleInfo mBonusActivityRule2Info : objBonus.getBonusActivityRuleInfoList()) {
//                        if (!(mBonusActivityRule2Info.getBonus().compareTo(BigDecimal.ZERO) == 0)) {
//                            var myTaskType = mBonusActivityRule2Info.getActivityClearTimeType() == ActivityClearTimeTypeEnum.NOALONECLEAR.getCode() ? BonusOrderTaskTypeEnum.BASICBONUSPRODUCT.getCode() : BonusOrderTaskTypeEnum.ACTIVITYBONUSPRODUCT.getCode();
//                            setBonusOrderTaskList(addBonusOrderTaskList, mBonusActivityRule2Info.getBonusClearTime(), myTaskType, objBonus, mBonusActivityRule2Info.getBonus(), 0);
//                            var myKey2 = bonusPoolId + "_" + objBonus.getUserId() + "_0";// + objBonus.getMemberId();
//                            if (dicUserLock2.containsKey(myKey2)) {
//                                var myValue2 = dicUserLock2.get(myKey2) + 1;
//                                dicUserLock2.remove(myKey2);
//                                dicUserLock2.put(myKey2, myValue2);
//                            } else {
//                                dicUserLock2.put(myKey2, (long) 1);
//                            }
//                        }
//                    }
//                } else {
                //endregion
                var myTaskType = objBonus.getBonus().compareTo(new BigDecimal("0")) == 1 ? BonusOrderTaskTypeEnum.BASICBONUSPRODUCT.getCode() : BonusOrderTaskTypeEnum.BONUSUSE.getCode();
                //region 注释
//                if (objBonus.getBonus().compareTo(new BigDecimal("0")) == -1 && objBonus.getBonusAction() == BonusActionEnum.BONUS_CLEAR_REDU.getCode() && !objBonus.getProjectId().equals(0)) {
//                    myTaskType = BonusOrderTaskTypeEnum.BASICBONUSCLEAR.getCode();
//                }
//                setBonusOrderTaskList(addBonusOrderTaskList, null, myTaskType, objBonus, objBonus.getBonus(), 0);
                setBonusOrderTaskList(addBonusOrderTaskList, null, myTaskType, groupid, bonusPoolId, objBonus.getId(), objBonus.getUserId(), objBonus.getBonus(), 0);
//                if (objBonus.getBonus().compareTo(new BigDecimal("0")) == -1) {
//                    var myKey = "BonsOrderLock_" + bonusPoolId + "_" + objBonus.getUserId() + "_0";// + objBonus.getMemberId();
//                    if (dicUserLock.containsKey(myKey)) {
//                        var myval = dicUserLock.get(myKey) + 1;
//                        dicUserLock.remove(myKey);
//                        dicUserLock.put(myKey, myval);
//                    } else {
//                        dicUserLock.put(myKey, (long) 1);
//                    }
//                }
                //endregion
                var myKey2 = bonusPoolId + "_" + objBonus.getUserId() + "_0";// + objBonus.getMemberId();
                if (dicUserLock2.containsKey(myKey2)) {
                    var myval2 = dicUserLock2.get(myKey2) + 1;
                    dicUserLock2.remove(myKey2);
                    dicUserLock2.put(myKey2, myval2);

                } else {
                    dicUserLock2.put(myKey2, (long) 1);
                }
            }
//            }
            maxAuditStatusIndex = listBonus.get(listBonus.size() - 1).getAuditIndex();
            bonusOrderLockBusiness.setImportBonusOrderAuditStatusAsync(groupid, bonusPoolId, maxAuditStatusIndex);
//            for (var keyValuePair : dicUserLock.entrySet()) {
//                bonusOrderLockBusiness.addUserBonusLock(groupid, keyValuePair.getKey(), keyValuePair.getValue());
//            }
            bonusOrderTaskRepository.saveBatch(addBonusOrderTaskList);
            for (var keyValuePair : dicUserLock2.entrySet()) {
                var mallcardInfo = keyValuePair.getKey().split("_");
                bonusOrderMemberTaskRepository.insertUpdateInc(Longs.tryParse(mallcardInfo[0]), Longs.tryParse(mallcardInfo[1]), Longs.tryParse(mallcardInfo[2]), keyValuePair.getValue());
            }
        }
    }
    //endregion

    //region 导入历史数据到BonusTask表中

    /**
     * 导入历史数据到BonusTask表中
     */
    private long importBonusOrderHistoryTask(long groupId, long bonusPoolId, long bonusHistoryUserId,
                                             int isUserBackroll, long memberId, long userId) {
        //todo bonusorder 积分订单化记录bonus_order_task 只save 积分变更记录ID字段，减少对数据新增和删除 io操作
        //todo bonusorder 加积分和减积分合并成一次查询
        long maxID = bonusHistoryUserId;
//        Map<String, Long> dicUserLock = new LinkedHashMap<>();
        Map<String, Long> dicUserLock2 = new LinkedHashMap<>();
        if (isUserBackroll != 1) {
            //清除基础积分清理计划更改是否需要重算清零积分任务
            bonusOrderLockBusiness.removeBonusClearUpdateTas(bonusPoolId + "");
        }
        long myMemberTotalCount = 0;
        //region 加积分
        long lastExecId = 0;
        List<BonusOrderTaskUserEntity> addBonusOrderTaskListId_use = new ArrayList<>();
        List<BonusOrderTask> addBonusOrderTaskList_add = new ArrayList<>();
        while (true) {
            List<BonusHistoryUser> listBonus = new ArrayList<>();
            if (isUserBackroll == 1) {
                listBonus = bonusHistoryUserRepository.getBonuserOrderSaveHistoryTaskList(lastExecId, bonusPoolId, userId, null, maxID, null, null);
            } else {
                listBonus = bonusHistoryUserRepository.getBonuserOrderSaveHistoryTaskList(lastExecId, bonusPoolId, null, null, maxID, null, null);
            }
            if (listBonus == null || listBonus.size() == 0) {
                break;
            }
            for (var objBonus : listBonus) {
                //region 注释
//                if (!CollectionUtils.isEmpty(objBonus.getBonusActivityRuleInfoList()) && objBonus.getBonus().compareTo(new BigDecimal("0")) == 1) {
//                    for (BonusActivityRuleInfo mBonusActivityRule2Info : objBonus.getBonusActivityRuleInfoList()) {
//                        if (!(mBonusActivityRule2Info.getBonus().compareTo(BigDecimal.ZERO) == 0)) {
//                            int myTaskType = mBonusActivityRule2Info.getActivityClearTimeType() == ActivityClearTimeTypeEnum.NOALONECLEAR.getCode() ? BonusOrderTaskTypeEnum.BASICBONUSPRODUCT.getCode() : BonusOrderTaskTypeEnum.ACTIVITYBONUSPRODUCT.getCode();
//                            setBonusOrderTaskList(addBonusOrderTaskList, mBonusActivityRule2Info.getBonusClearTime(), myTaskType,groupId,bonusPoolId,, objBonus, mBonusActivityRule2Info.getBonus(), isUserBackroll);
//                            var myKey2 = bonusPoolId + "_" + objBonus.getUserId() + "_0";//+ objBonus.getMemberId();
//                            if (dicUserLock2.containsKey(myKey2)) {
//                                var myobj2 = dicUserLock2.get(myKey2) + 1;
//                                dicUserLock2.remove(myKey2);
//                                dicUserLock2.put(myKey2, myobj2);
//                            } else {
//                                dicUserLock2.put(myKey2, (long) 1);
//                            }
//                        }
//                    }
//                } else {
                //endregion
                int myTaskType = objBonus.getBonus().compareTo(new BigDecimal("0")) == 1 ? BonusOrderTaskTypeEnum.BASICBONUSPRODUCT.getCode() : BonusOrderTaskTypeEnum.BONUSUSE.getCode();
                //region 注释
//                    if (objBonus.getBonus().compareTo(new BigDecimal(0)) == -1 && objBonus.getBonusAction() == BonusActionEnum.BONUS_CLEAR_REDU.getCode() && !objBonus.getProjectId().equals(0)) {
//                        myTaskType = BonusOrderTaskTypeEnum.BASICBONUSCLEAR.getCode();
//                    }
                //endregion
                if (myTaskType == BonusOrderTaskTypeEnum.BASICBONUSPRODUCT.getCode()) {
                    setBonusOrderTaskList(addBonusOrderTaskList_add, null, myTaskType, groupId, bonusPoolId, objBonus.getId(), objBonus.getUserId(), objBonus.getBonus(), isUserBackroll);
                } else {
                    BonusOrderTaskUserEntity objUse = new BonusOrderTaskUserEntity();
                    objUse.setBonusHistoryUserId(objBonus.getId());
                    objUse.setUserId(objBonus.getUserId());
                    objUse.setBonus(objBonus.getBonus());
                    addBonusOrderTaskListId_use.add(objUse);
                }
                if (addBonusOrderTaskList_add.size() >= 1000) {
                    bonusOrderTaskRepository.saveBatch(addBonusOrderTaskList_add);
                    addBonusOrderTaskList_add.clear();
                }
                //region 注释
//                    if (objBonus.getBonus().compareTo(new BigDecimal("0")) == -1) {
//                        var myKey = "BonsOrderLock_" + bonusPoolId + "_" + objBonus.getUserId() + "_0";// + objBonus.getMemberId();
//
//                        if (dicUserLock.containsKey(myKey)) {
//                            var myobj = dicUserLock.get(myKey) + 1;
//                            dicUserLock.remove(myKey);
//                            dicUserLock.put(myKey, myobj);
//                        } else {
//                            dicUserLock.put(myKey, (long) 1);
//                        }
//                    }
                //endregion
                var myKey2 = bonusPoolId + "_" + objBonus.getUserId() + "_0";// + objBonus.getMemberId();
                if (dicUserLock2.containsKey(myKey2)) {
                    var myobj2 = dicUserLock2.get(myKey2) + 1;
                    dicUserLock2.remove(myKey2);
                    dicUserLock2.put(myKey2, myobj2);
                } else {
                    dicUserLock2.put(myKey2, (long) 1);
                }
//                }
            }
            lastExecId = listBonus.get(listBonus.size() - 1).getId();
        }

        //endregion

        if (addBonusOrderTaskList_add.size() >= 1) {
            bonusOrderTaskRepository.saveBatch(addBonusOrderTaskList_add);
            addBonusOrderTaskList_add.clear();
        }

        if (addBonusOrderTaskListId_use.size() > 0) {
            List<BonusOrderTask> addBonusOrderTaskListId_use_save = new ArrayList<>();
            for (var bonusUser : addBonusOrderTaskListId_use) {
                setBonusOrderTaskList(addBonusOrderTaskListId_use_save, null, BonusOrderTaskTypeEnum.BONUSUSE.getCode(), groupId, bonusPoolId, bonusUser.getBonusHistoryUserId(), bonusUser.getUserId(), bonusUser.getBonus(), isUserBackroll);
                if (addBonusOrderTaskListId_use_save.size() >= 1000) {
                    bonusOrderTaskRepository.saveBatch(addBonusOrderTaskListId_use_save);
                    addBonusOrderTaskListId_use_save.clear();
                }
            }
            if (addBonusOrderTaskListId_use_save.size() >= 1) {
                bonusOrderTaskRepository.saveBatch(addBonusOrderTaskListId_use_save);
                addBonusOrderTaskListId_use_save.clear();
            }
        }

        //region 减积分--注释
//        long lastExecId1 = 0;
//        while (true) {
//            List<BonusHistoryUser> listBonus2 = new ArrayList<>();
//            if (isUserBackroll == 1) {
//                listBonus2 = bonusHistoryUserRepository.getBonuserOrderSaveHistoryTaskList(lastExecId1, bonusPoolId, userId, null, maxID, null, (long) 0);
//            } else {
//                listBonus2 = bonusHistoryUserRepository.getBonuserOrderSaveHistoryTaskList(lastExecId1, bonusPoolId, null, null, maxID, null, (long) 0);
//            }
//
//            if (listBonus2 == null || listBonus2.size() == 0) {
//                break;
//            }
//
//            List<BonusOrderTask> addBonusOrderTaskList = new ArrayList<>();
//
//            for (var objBonus : listBonus2) {
//                var myTaskType2 = objBonus.getBonus().compareTo(new BigDecimal("0")) == 1 ? BonusOrderTaskTypeEnum.BASICBONUSPRODUCT.getCode() : BonusOrderTaskTypeEnum.BONUSUSE.getCode();
//
////                if (objBonus.getBonus().compareTo(new BigDecimal("0")) == -1 && objBonus.getBonusAction() == BonusActionEnum.BONUS_CLEAR_REDU.getCode() && !objBonus.getProjectId().equals(0)) {
////                    myTaskType2 = BonusOrderTaskTypeEnum.BASICBONUSCLEAR.getCode();
////                }
//                setBonusOrderTaskList(addBonusOrderTaskList, null, myTaskType2, objBonus, objBonus.getBonus(), isUserBackroll);
//
////                if (objBonus.getBonus().compareTo(new BigDecimal("0")) == -1) {
////                    var myKey = "BonsOrderLock_" + bonusPoolId + "_" + objBonus.getUserId() + "_0";// + objBonus.getMemberId();
////                    if (dicUserLock.containsKey(myKey)) {
////                        var myobj1 = dicUserLock.get(myKey) + 1;
////                        dicUserLock.remove(myKey);
////                        dicUserLock.put(myKey, myobj1);
////                    } else {
////                        dicUserLock.put(myKey, (long) 1);
////                    }
////                }
//
//                var myKey2 = bonusPoolId + "_" + objBonus.getUserId() + "_0";// + objBonus.getMemberId();
//
//                if (dicUserLock2.containsKey(myKey2)) {
//                    var myobj2 = dicUserLock2.get(myKey2) + 1;
//                    dicUserLock2.remove(myKey2);
//                    dicUserLock2.put(myKey2, myobj2);
//                } else {
//                    dicUserLock2.put(myKey2, (long) 1);
//                }
//            }
//
//            lastExecId1 = listBonus2.get(listBonus2.size() - 1).getId();
//            bonusOrderTaskRepository.saveBatch(addBonusOrderTaskList);
//        }
        //endregion


        //var mydicUserLockcount = dicUserLock.size();

        if (isUserBackroll != 1) {
            bonusOrderLockBusiness.insertImportBonusHistoryUserHistoryDataDone(groupId, bonusPoolId);
        }

//        for (Map.Entry<String, Long> keyValuePair : dicUserLock.entrySet()) {
//            bonusOrderLockBusiness.addUserBonusLock(groupId, keyValuePair.getKey(), keyValuePair.getValue());
//        }

        for (Map.Entry<String, Long> keyValuePair : dicUserLock2.entrySet()) {
            var mallcardInfo = keyValuePair.getKey().split("_");
            if (isUserBackroll == 1) {
                myMemberTotalCount = myMemberTotalCount + keyValuePair.getValue();
            } else {
                bonusOrderMemberTaskRepository.insertUpdateInc(Longs.tryParse(mallcardInfo[0]), Longs.tryParse(mallcardInfo[1]), Longs.tryParse(mallcardInfo[2]), keyValuePair.getValue());
            }

        }
        return myMemberTotalCount;
    }

    //region importBonusOrderHistoryTask_old
//    private long importBonusOrderHistoryTask_old(long groupId, long bonusPoolId, long bonusHistoryUserId, int isUserBackroll, long memberId, long userId) {
//        long maxID = bonusHistoryUserId;
//        Map<String, Long> dicUserLock = new LinkedHashMap<>();
//        Map<String, Long> dicUserLock2 = new LinkedHashMap<>();
//        if (isUserBackroll != 1) {
//            //清除基础积分清理计划更改是否需要重算清零积分任务
//            bonusOrderLockBusiness.removeBonusClearUpdateTas(bonusPoolId + "");
//        }
//        long myMemberTotalCount = 0;
//        //region 加积分
//        long lastExecId = 0;
//        while (true) {
//            List<BonusHistoryUser> listBonus = new ArrayList<>();
//            if (isUserBackroll == 1) {
//                listBonus = bonusHistoryUserRepository.getBonuserOrderSaveHistoryTaskList(lastExecId, bonusPoolId, userId, null, maxID, (long) 0, null);
//            } else {
//                listBonus = bonusHistoryUserRepository.getBonuserOrderSaveHistoryTaskList(lastExecId, bonusPoolId, null, null, maxID, (long) 0, null);
//            }
//            if (listBonus == null || listBonus.size() == 0) {
//                break;
//            }
//            List<BonusOrderTask> addBonusOrderTaskList = new ArrayList<>();
//
//            for (var objBonus : listBonus) {
//                if (!CollectionUtils.isEmpty(objBonus.getBonusActivityRuleInfoList()) && objBonus.getBonus().compareTo(new BigDecimal("0")) == 1) {
//                    for (BonusActivityRuleInfo mBonusActivityRule2Info : objBonus.getBonusActivityRuleInfoList()) {
//                        if (!(mBonusActivityRule2Info.getBonus().compareTo(BigDecimal.ZERO) == 0)) {
//                            int myTaskType = mBonusActivityRule2Info.getActivityClearTimeType() == ActivityClearTimeTypeEnum.NOALONECLEAR.getCode() ? BonusOrderTaskTypeEnum.BASICBONUSPRODUCT.getCode() : BonusOrderTaskTypeEnum.ACTIVITYBONUSPRODUCT.getCode();
//                            setBonusOrderTaskList(addBonusOrderTaskList, mBonusActivityRule2Info.getBonusClearTime(), myTaskType, objBonus, mBonusActivityRule2Info.getBonus(), isUserBackroll);
//                            var myKey2 = bonusPoolId + "_" + objBonus.getUserId() + "_0";//+ objBonus.getMemberId();
//                            if (dicUserLock2.containsKey(myKey2)) {
//                                var myobj2 = dicUserLock2.get(myKey2) + 1;
//                                dicUserLock2.remove(myKey2);
//                                dicUserLock2.put(myKey2, myobj2);
//                            } else {
//                                dicUserLock2.put(myKey2, (long) 1);
//                            }
//                        }
//                    }
//                } else {
//                    int myTaskType = objBonus.getBonus().compareTo(new BigDecimal("0")) == 1 ? BonusOrderTaskTypeEnum.BASICBONUSPRODUCT.getCode() : BonusOrderTaskTypeEnum.BONUSUSE.getCode();
//
//                    if (objBonus.getBonus().compareTo(new BigDecimal(0)) == -1 && objBonus.getBonusAction() == BonusActionEnum.BONUS_CLEAR_REDU.getCode() && !objBonus.getProjectId().equals(0)) {
//                        myTaskType = BonusOrderTaskTypeEnum.BASICBONUSCLEAR.getCode();
//                    }
//                    setBonusOrderTaskList(addBonusOrderTaskList, null, myTaskType, objBonus, objBonus.getBonus(), isUserBackroll);
//                    if (objBonus.getBonus().compareTo(new BigDecimal("0")) == -1) {
//                        var myKey = "BonsOrderLock_" + bonusPoolId + "_" + objBonus.getUserId() + "_0";// + objBonus.getMemberId();
//
//                        if (dicUserLock.containsKey(myKey)) {
//                            var myobj = dicUserLock.get(myKey) + 1;
//                            dicUserLock.remove(myKey);
//                            dicUserLock.put(myKey, myobj);
//                        } else {
//                            dicUserLock.put(myKey, (long) 1);
//                        }
//                    }
//                    var myKey2 = bonusPoolId + "_" + objBonus.getUserId() + "_0";// + objBonus.getMemberId();
//                    if (dicUserLock2.containsKey(myKey2)) {
//                        var myobj2 = dicUserLock2.get(myKey2) + 1;
//                        dicUserLock2.remove(myKey2);
//                        dicUserLock2.put(myKey2, myobj2);
//                    } else {
//                        dicUserLock2.put(myKey2, (long) 1);
//                    }
//                }
//            }
//
//            lastExecId = listBonus.get(listBonus.size() - 1).getId();
//            bonusOrderTaskRepository.saveBatch(addBonusOrderTaskList);
//        }
//        //endregion
//
//        //region 减积分
//        long lastExecId1 = 0;
//        while (true) {
//            List<BonusHistoryUser> listBonus2 = new ArrayList<>();
//            if (isUserBackroll == 1) {
//                listBonus2 = bonusHistoryUserRepository.getBonuserOrderSaveHistoryTaskList(lastExecId1, bonusPoolId, userId, null, maxID, null, (long) 0);
//            } else {
//                listBonus2 = bonusHistoryUserRepository.getBonuserOrderSaveHistoryTaskList(lastExecId1, bonusPoolId, null, null, maxID, null, (long) 0);
//            }
//
//            if (listBonus2 == null || listBonus2.size() == 0) {
//                break;
//            }
//
//            List<BonusOrderTask> addBonusOrderTaskList = new ArrayList<>();
//
//            for (var objBonus : listBonus2) {
//                var myTaskType2 = objBonus.getBonus().compareTo(new BigDecimal("0")) == 1 ? BonusOrderTaskTypeEnum.BASICBONUSPRODUCT.getCode() : BonusOrderTaskTypeEnum.BONUSUSE.getCode();
//
//
//                if (objBonus.getBonus().compareTo(new BigDecimal("0")) == -1 && objBonus.getBonusAction() == BonusActionEnum.BONUS_CLEAR_REDU.getCode() && !objBonus.getProjectId().equals(0)) {
//                    myTaskType2 = BonusOrderTaskTypeEnum.BASICBONUSCLEAR.getCode();
//                }
//                setBonusOrderTaskList(addBonusOrderTaskList, null, myTaskType2, objBonus, objBonus.getBonus(), isUserBackroll);
//
//                if (objBonus.getBonus().compareTo(new BigDecimal("0")) == -1) {
//                    var myKey = "BonsOrderLock_" + bonusPoolId + "_" + objBonus.getUserId() + "_0";// + objBonus.getMemberId();
//                    if (dicUserLock.containsKey(myKey)) {
//                        var myobj1 = dicUserLock.get(myKey) + 1;
//                        dicUserLock.remove(myKey);
//                        dicUserLock.put(myKey, myobj1);
//                    } else {
//                        dicUserLock.put(myKey, (long) 1);
//                    }
//                }
//
//                var myKey2 = bonusPoolId + "_" + objBonus.getUserId() + "_0";// + objBonus.getMemberId();
//
//                if (dicUserLock2.containsKey(myKey2)) {
//                    var myobj2 = dicUserLock2.get(myKey2) + 1;
//                    dicUserLock2.remove(myKey2);
//                    dicUserLock2.put(myKey2, myobj2);
//                } else {
//                    dicUserLock2.put(myKey2, (long) 1);
//                }
//            }
//
//            lastExecId1 = listBonus2.get(listBonus2.size() - 1).getId();
//            bonusOrderTaskRepository.saveBatch(addBonusOrderTaskList);
//        }
//        var mydicUserLockcount = dicUserLock.size();
//
//        if (isUserBackroll != 1) {
//            bonusOrderLockBusiness.insertImportBonusHistoryUserHistoryDataDone(groupId, bonusPoolId);
//        }
//
//        for (Map.Entry<String, Long> keyValuePair : dicUserLock.entrySet()) {
//            bonusOrderLockBusiness.addUserBonusLock(groupId, keyValuePair.getKey(), keyValuePair.getValue());
//        }
//
//        for (Map.Entry<String, Long> keyValuePair : dicUserLock2.entrySet()) {
//            var mallcardInfo = keyValuePair.getKey().split("_");
//            if (isUserBackroll == 1) {
//                myMemberTotalCount = myMemberTotalCount + keyValuePair.getValue();
//            } else {
//                bonusOrderMemberTaskRepository.insertUpdateInc(Longs.tryParse(mallcardInfo[0]), Longs.tryParse(mallcardInfo[1]), Longs.tryParse(mallcardInfo[2]), keyValuePair.getValue());
//            }
//
//        }
//        return myMemberTotalCount;
//        //endregion
//    }
    //endregion

    //endregion

    //endregion

    //region 用户积分重算

    //region userBackrollAsync-用户积分重算

    /**
     * 用户积分重算
     */
    public void userBackrollAsync() throws InterruptedException {


        List<BusinessPool> listGroup = businessPoolRepository.getBusinessPoolList();
        if (!CollectionUtils.isEmpty(listGroup)) {
            for (var subGroup : listGroup) {
                int i = 0;
                var myBonusHistoryUserId = bonusOrderLockBusiness.historyMaxBonusHistoryUserId(subGroup.getGroupId(), subGroup.getId());

                while (true) {
                    //var listUserBackroll = bonusOrderUserBackrollRepository.getList(null);
                    var listUserBackroll = bonusOrderUserBackrollRepository.getList(subGroup.getId());

                    if (listUserBackroll == null || listUserBackroll.size() == 0 || bonusOrderLockBusiness.isOrderTaskStop()) {
                        bonusOrderLockBusiness.clearUserBackrollLock(subGroup.getGroupId(), subGroup.getId());
                        break;
                    }

                    bonusOrderLockBusiness.addUserBackrollLock(subGroup.getGroupId(), subGroup.getId());

                    if (i == 0) {
                        Thread.sleep(10000);
                    }

//                    List<List<BonusOrderUserBackroll>> partition = Lists.partition(listUserBackroll, 10);
//                    for (List<BonusOrderUserBackroll> sub : partition) {
//                        sub.stream().map(p -> CompletableFuture.supplyAsync(() -> mallCardBackroolAsync(subGroup, myBonusHistoryUserId, p), bonusOrderUserBackrollThreadPool))
//                                .map(CompletableFuture::join).collect(Collectors.toList());
//
//                    }
                    var userIds = listUserBackroll.stream().map(BonusOrderUserBackroll::getUserId).distinct().collect(Collectors.toList());
                    userBackroolRemove(subGroup.getId(), userIds);
                    try {
                        List<List<BonusOrderUserBackroll>> split = ListUtil.split(listUserBackroll, listUserBackroll.size() / 6 + 1);
                        List<Callable<Object>> callables = new ArrayList<>();
                        for (List<BonusOrderUserBackroll> tasks : split) {
                            Callable<Object> callable = () -> {
                                for (BonusOrderUserBackroll task : tasks) {
                                    mallCardBackroolAsync(subGroup, myBonusHistoryUserId, task);
                                }
                                return true;
                            };
                            callables.add(callable);
                        }
                        // 等待所有任务执行完成
                        bonusOrderUserBackrollThreadPoolTwo.invokeAll(callables);
                    } catch (Exception exception) {
                        logger.error("mallCardBackroolAsync exception", exception);
                    }


//                    for (var bonusOrderUserBackroll : listUserBackroll) {
//                        mallCardBackroolAsync(subGroup, myBonusHistoryUserId, bonusOrderUserBackroll);
//                    }

                    i++;
                }
            }
        }
    }
    //endregion

    //region mallCardBackroolAsync
    private boolean mallCardBackroolAsync(BusinessPool subGroup, long myBonusHistoryUserId, BonusOrderUserBackroll
            bonusOrderUserBackroll) {
//        //todo bonusorder 逻辑删除的是，批量删除优化
//        bonusOrderMemberTaskRepository.deleteAsync(subGroup.getId(), bonusOrderUserBackroll.getUserId());
//        bonusOrderRepository.logDeleteManyAsync(subGroup.getId(), bonusOrderUserBackroll.getUserId());
//        projectBasicTotalBonusRepository.deleteManyAsync(subGroup.getId(), bonusOrderUserBackroll.getUserId());
//        projectExpireBonusRepository.logDeleteManyAsync(subGroup.getId(), bonusOrderUserBackroll.getUserId());
//        bonusOrderTaskRepository.deleteMany(subGroup.getId(), bonusOrderUserBackroll.getUserId());
//        bonusOrderErrorRepository.deleteManyAsync(subGroup.getId(), bonusOrderUserBackroll.getUserId());
//        activeProduceBonusRepository.logDeleteManyAsync(subGroup.getId(), bonusOrderUserBackroll.getUserId());
//        bonusOrderLockBusiness.clearUserBonusLock2(subGroup.getGroupId(), subGroup.getId(), bonusOrderUserBackroll.getUserId());

//        bonusOrderRepository.userOrderRemove(subGroup.getId(), bonusOrderUserBackroll.getUserId());
        long membertask = importBonusOrderHistoryTask(subGroup.getGroupId(), subGroup.getId(), myBonusHistoryUserId, 1, 0L, bonusOrderUserBackroll.getUserId());
        importUserBonusOrderTask(subGroup.getGroupId(), subGroup.getId(), myBonusHistoryUserId, 0L, bonusOrderUserBackroll.getUserId(), membertask);
        bonusOrderUserBackrollRepository.deleteById(bonusOrderUserBackroll.getId());
        return true;
    }

    private void userBackroolRemove(Long bonusPoolId, List<Long> userIds2) {
        List<List<Long>> split2 = ListUtil.split(userIds2, userIds2.size() / 4 + 1);
        for (var userIds : split2) {
            bonusOrderMemberTaskRepository.deleteListAsync(bonusPoolId, userIds);//deleteAsync(subGroup.getId(), bonusOrderUserBackroll.getUserId());
            bonusOrderRepository.logDeleteListAsync(bonusPoolId, userIds);//logDeleteManyAsync(subGroup.getId(), bonusOrderUserBackroll.getUserId());
            projectBasicTotalBonusRepository.deleteListAsync(bonusPoolId, userIds);//deleteManyAsync(subGroup.getId(), bonusOrderUserBackroll.getUserId());
            projectExpireBonusRepository.logDeleteListAsync(bonusPoolId, userIds);//logDeleteManyAsync(subGroup.getId(), bonusOrderUserBackroll.getUserId());
            bonusOrderTaskRepository.deleteList(bonusPoolId, userIds);//deleteMany(subGroup.getId(), bonusOrderUserBackroll.getUserId());
            bonusOrderErrorRepository.deleteListAsync(bonusPoolId, userIds);//deleteManyAsync(subGroup.getId(), bonusOrderUserBackroll.getUserId());
            activeProduceBonusRepository.logDeleteListAsync(bonusPoolId, userIds);//logDeleteManyAsync(subGroup.getId(), bonusOrderUserBackroll.getUserId());
            bonusOrderLockBusiness.clearUserBonusLockList2(bonusPoolId, userIds);//clearUserBonusLock2(subGroup.getGroupId(), subGroup.getId(), bonusOrderUserBackroll.getUserId());
        }

    }
    //endregion

    //region 用户重算进入 BonusOrderTask

    /**
     * 用户重算进入 BonusOrderTask
     *
     * @param bonusPoolId
     * @param bonusHistoryUserId
     * @param memberId
     * @param userId
     */
    private void importUserBonusOrderTask(long groupid, long bonusPoolId, long bonusHistoryUserId, long memberId,
                                          long userId, long memberTaskTotal) {
        long maxId = bonusHistoryUserId;
        long lastExecId = bonusHistoryUserId;
        long importMaxID = bonusOrderLockBusiness.getImportBonusOrderAsync(bonusPoolId);
        if (importMaxID < maxId) {
            importMaxID = maxId;
        }

        var isBasicBonusClearLockRun = bonusOrderLockBusiness.basicBonusClearLock_IsLock(bonusPoolId);

        if (isBasicBonusClearLockRun) {
            return;
        }

//        Map<String, Long> dicUserLock = new LinkedHashMap<>();
        Map<String, Long> dicUserLock2 = new LinkedHashMap<>();

        long maxAuditStatusIndex = bonusOrderLockBusiness.getImportBonusOrderAuditStatusAsync(bonusPoolId);


        List<BonusOrderTask> addBonusOrderTaskList_add = new ArrayList<>();
//        List<BonusOrderTaskUserEntity> addBonusOrderTaskListId_use = new ArrayList<>();
        while (true) {
            List<BonusHistoryUser> listBonus = bonusHistoryUserRepository.getBonuserOrderUserBackrollList(lastExecId, bonusPoolId, userId, 0L, importMaxID, maxAuditStatusIndex);
            if (listBonus == null || listBonus.size() == 0) {
                break;
            }
            for (var objBonus : listBonus) {
                //region 注释
//                if (!CollectionUtils.isEmpty(objBonus.getBonusActivityRuleInfoList()) && objBonus.getBonus().compareTo(new BigDecimal("0")) == 1) {
//                    //region 消费新规则数据进订单化Task表
//
//                    for (var mBonusActivityRule2Info : objBonus.getBonusActivityRuleInfoList()) {
//                        var myTaskType = mBonusActivityRule2Info.getActivityClearTimeType() == ActivityClearTimeTypeEnum.NOALONECLEAR.getCode() ? BonusOrderTaskTypeEnum.BASICBONUSPRODUCT.getCode() : BonusOrderTaskTypeEnum.ACTIVITYBONUSPRODUCT.getCode();
//
//
//                        setBonusOrderTaskList(addBonusOrderTaskList, mBonusActivityRule2Info.getBonusClearTime(), myTaskType, objBonus, mBonusActivityRule2Info.getBonus(), 1);
//
//
//                        var myKey2 = bonusPoolId + "_" + objBonus.getUserId() + "_0"; //+ objBonus.getMemberId();
//                        if (dicUserLock2.containsKey(myKey2)) {
//
//                            var myVal2 = dicUserLock2.get(myKey2) + 1;
//                            dicUserLock2.remove(myKey2);
//                            dicUserLock2.put(myKey2, myVal2);
//                        } else {
//                            dicUserLock2.put(myKey2, (long) 1);
//                        }
//                    }
//
//                    //endregion
//                } else {
                //endregion
                var myTaskType = objBonus.getBonus().compareTo(new BigDecimal("0")) == 1 ? BonusOrderTaskTypeEnum.BASICBONUSPRODUCT.getCode() : BonusOrderTaskTypeEnum.BONUSUSE.getCode();
                //region 注释
//                if (objBonus.getBonus().compareTo(new BigDecimal("0")) == -1 && objBonus.getBonusAction() == BonusActionEnum.BONUS_CLEAR_REDU.getCode() && !objBonus.getProjectId().equals(0)) {
//                    myTaskType = BonusOrderTaskTypeEnum.BASICBONUSCLEAR.getCode();
//                }
                //endregion
//                if (myTaskType == BonusOrderTaskTypeEnum.BASICBONUSPRODUCT.getCode()) {
                setBonusOrderTaskList(addBonusOrderTaskList_add, null, myTaskType, groupid, bonusPoolId, objBonus.getId(), objBonus.getUserId(), objBonus.getBonus(), 1);
//                } else {
//                    BonusOrderTaskUserEntity objUse = new BonusOrderTaskUserEntity();
//                    objUse.setBonusHistoryUserId(objBonus.getId());
//                    objUse.setUserId(objBonus.getUserId());
//                    objUse.setBonus(objBonus.getBonus());
//                    addBonusOrderTaskListId_use.add(objUse);
//                }
                if (addBonusOrderTaskList_add.size() >= 1000) {
                    bonusOrderTaskRepository.saveBatch(addBonusOrderTaskList_add);
                    addBonusOrderTaskList_add.clear();
                }
                //region 注释
//                    //region dicUserLock填充
//
//                    if (objBonus.getBonus().compareTo(new BigDecimal("0")) == -1) {
//                        var myKey = "BonsOrderLock_" + bonusPoolId + "_" + objBonus.getUserId() + "_0";// + objBonus.getMemberId();
//                        if (dicUserLock.containsKey(myKey)) {
//                            var myVal = dicUserLock.get(myKey) + 1;
//                            dicUserLock.remove(myKey);
//                            dicUserLock.put(myKey, myVal);
//                        } else {
//                            dicUserLock.put(myKey, (long) 1);
//                        }
//                    }
//
//                    //endregion
                //endregion

                //region dicUserLock2 Loadding

                var myKey2 = bonusPoolId + "_" + objBonus.getUserId() + "_0";// + objBonus.getMemberId();
                if (dicUserLock2.containsKey(myKey2)) {
                    var myVal2 = dicUserLock2.get(myKey2) + 1;
                    dicUserLock2.remove(myKey2);
                    dicUserLock2.put(myKey2, myVal2);

                } else {
                    dicUserLock2.put(myKey2, (long) 1);
                }
                //endregion

//                }
            }

            lastExecId = listBonus.get(listBonus.size() - 1).getId();

            //region 注释
//            for (var keyValuePair : dicUserLock.entrySet()) {
//                bonusOrderLockBusiness.addUserBonusLock(groupid, keyValuePair.getKey(), keyValuePair.getValue());
//            }
//            dicUserLock = new LinkedHashMap<>();
            //endregion
        }
        if (addBonusOrderTaskList_add.size() >= 1) {
            bonusOrderTaskRepository.saveBatch(addBonusOrderTaskList_add);
            addBonusOrderTaskList_add.clear();
        }
//        if (addBonusOrderTaskListId_use.size() > 0) {
//            List<BonusOrderTask> addBonusOrderTaskListId_use_save = new ArrayList<>();
//            for (var bonusUser : addBonusOrderTaskListId_use) {
//                setBonusOrderTaskList(addBonusOrderTaskListId_use_save, null, BonusOrderTaskTypeEnum.BONUSUSE.getCode(), groupid, bonusPoolId, bonusUser.getBonusHistoryUserId(), bonusUser.getUserId(), bonusUser.getBonus(), 1);
//                if (addBonusOrderTaskListId_use_save.size() >= 1000) {
//                    bonusOrderTaskRepository.saveBatch(addBonusOrderTaskListId_use_save);
//                    addBonusOrderTaskListId_use_save.clear();
//                }
//            }
//            if (addBonusOrderTaskListId_use_save.size() >= 1) {
//                bonusOrderTaskRepository.saveBatch(addBonusOrderTaskListId_use_save);
//                addBonusOrderTaskListId_use_save.clear();
//            }
//        }

        long myMemberTotalCount2 = 0;
        for (Map.Entry<String, Long> keyValuePair : dicUserLock2.entrySet()) {
//            var mallcardInfo = keyValuePair.getKey().split("_");
            myMemberTotalCount2 = myMemberTotalCount2 + keyValuePair.getValue();
        }
        //dicUserLock2 = new LinkedHashMap<>();

        long memberTaskTotal2 = memberTaskTotal + myMemberTotalCount2;
        bonusOrderMemberTaskRepository.insertUpdateInc(bonusPoolId, userId, 0, memberTaskTotal2);
    }
    //endregion

    //endregion

    //region 预清零记录自动化检测

    public void BonusOrderInspectRun() {
        List<BusinessPool> listGroup = businessPoolRepository.getBusinessPoolList();
        if (!CollectionUtils.isEmpty(listGroup)) {
            var myload_0 = bonusOrderLockBusiness.BonusInspect_Load(0);
            for (var subGroup : listGroup) {
                var myload = bonusOrderLockBusiness.BonusInspect_Load(subGroup.getId());
                if (myload || myload_0) {
                    try {
                        MalllCardBonusOrderInspect(subGroup.getId());
                    } catch (Exception ex) {

                    }

                    if (myload) bonusOrderLockBusiness.BonusInspect_Remove(subGroup.getId());
                }
            }
            if (myload_0) {
                bonusOrderLockBusiness.BonusInspect_Remove(0);
            }
        }
    }

    private void MalllCardBonusOrderInspect(long bonusPoolId) {

        var bonusPoolItem = businessPoolRepository.SelectOne(bonusPoolId);
        if (bonusPoolItem == null) {
            return;
        }
        long groupId = bonusPoolItem.getGroupId();

        UpdateLockAsync(groupId, bonusPoolId);

        //查询最后执行的ID
        long lastExecId = bonusRepository.minId();//MinID(bonusPoolId, groupId);
        if (lastExecId > 0) {
            lastExecId = lastExecId - 1;
        }
        long maxId = bonusRepository.maxId();
        if (maxId == 0) {
            return;
        }
        List<BonusOrderUserBackroll> listAdd = new ArrayList<>();

        while (true) {
            //List<UserBonusView> bonusList = BonusData.GetUserBonusTotalNotBonus(bonusPoolId, lastExecId, lastExecId + 20000); //BonusData.GetBonusList(bonusPoolObj.id, lastExecId, lastExecId + 500);
            List<BonusNotSumBonusEntity> bonusList = bonusRepository.selectBonusNotSumBonus(lastExecId, (lastExecId + 10000), bonusPoolId);
            if (!CollectionUtils.isEmpty(bonusList)) {
                for (var item : bonusList) {
                    BonusOrderUserBackroll bonusOrderUserBackroll = new BonusOrderUserBackroll();
                    //bonusOrderUserBackroll.setId(0L);
                    bonusOrderUserBackroll.setGroupId(groupId);
                    bonusOrderUserBackroll.setMemberPoolId(0L);
                    bonusOrderUserBackroll.setBonusPoolId(bonusPoolId);
                    bonusOrderUserBackroll.setProjectId(0L);
                    bonusOrderUserBackroll.setPjName("");
                    bonusOrderUserBackroll.setUserId(item.getUserId());
                    bonusOrderUserBackroll.setMemberId(0L);
                    bonusOrderUserBackroll.setCreaterId(0L);
                    bonusOrderUserBackroll.setCreater("");
                    bonusOrderUserBackroll.setCreateTime(LocalDateTime.now());
                    bonusOrderUserBackroll.setUpdaterId(0L);
                    bonusOrderUserBackroll.setUpdater("");
                    bonusOrderUserBackroll.setUpdateTime(LocalDateTime.now());
                    bonusOrderUserBackroll.setBizStatus(1);
                    bonusOrderUserBackroll.setIsDelete(0);

                    listAdd.add(bonusOrderUserBackroll);

                    if (listAdd.size() >= 1000) {
                        bonusOrderUserBackrollRepository.saveBatch(listAdd);
                        listAdd.clear();
                    }
                }
            }

            lastExecId = lastExecId + 10000;
            if (lastExecId > maxId + 500) {
                break;
            }
        }

        if (listAdd.size() > 0) {
            bonusOrderUserBackrollRepository.saveBatch(listAdd);
            listAdd.clear();
        }
    }

    private void UpdateLockAsync(long groupId, long bonusPoolId) {
        var myImportBonusHistoryUser_HistoryDataDoneID = "ImportBonusHistoryUser_HistoryDataDone_" + bonusPoolId;
        var myBonsOrderImportID = "BonsOrderImport_" + bonusPoolId;
        var myHistoryMaxBonusHistoryUserIdID = "HistoryMaxBonusHistoryUserId_" + bonusPoolId;
        var myImportBonusHistoryUser_HistoryDataDoneItem = bonusOrderLockTaskRepository.getById(myImportBonusHistoryUser_HistoryDataDoneID);

        if (myImportBonusHistoryUser_HistoryDataDoneItem != null) {
            if (myImportBonusHistoryUser_HistoryDataDoneItem.getValueLong() == 1) {
                var myBonsOrderImportItem = bonusOrderLockTaskRepository.getById(myBonsOrderImportID);
                if (myBonsOrderImportItem == null) {
                    return;
                }

                var myHistoryMaxBonusHistoryUserIdItem = bonusOrderLockTaskRepository.getById(myHistoryMaxBonusHistoryUserIdID);
                if (myHistoryMaxBonusHistoryUserIdItem == null) {
                    return;
                }

                bonusOrderLockTaskRepository.insertUpdate(groupId, myHistoryMaxBonusHistoryUserIdID, myBonsOrderImportItem.getValueLong(), "");

            }
        }
    }

    //endregion
}
