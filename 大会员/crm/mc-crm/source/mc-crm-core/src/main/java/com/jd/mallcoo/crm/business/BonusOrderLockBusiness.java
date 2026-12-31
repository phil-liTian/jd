package com.jd.mallcoo.crm.business;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.pojo.BonusOrderLockTask;
import com.jd.mallcoo.crm.pojo.BonusOrderMemberTask;
import com.jd.mallcoo.crm.repository.BonusHistoryUserRepository;
import com.jd.mallcoo.crm.repository.BonusOrderLockTaskRepository;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import javax.swing.text.DateFormatter;
import java.text.DateFormat;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.temporal.ChronoUnit;
import java.util.ArrayList;
import java.util.List;

@Service
public class BonusOrderLockBusiness {
    @Resource
    private BonusOrderLockTaskRepository bonusOrderLockTaskRepository;

    @Resource
    private BonusHistoryUserRepository bonusHistoryUserRepository;

    //region 查询历史数据的最大ID

    /**
     * 查询历史数据的最大ID
     *
     * @param bonusPoolId
     * @return
     */
    //@Transactional(rollbackFor = Exception.class)
    public long historyMaxBonusHistoryUserId(Long groupId, long bonusPoolId) {
        String myId = "HistoryMaxBonusHistoryUserId_" + bonusPoolId;
        var obj = bonusOrderLockTaskRepository.getById(myId);
        if (obj != null) {
            return obj.getValueLong();
        } else {
            long maxId = bonusHistoryUserRepository.getMaxId();
            bonusOrderLockTaskRepository.insertUpdate(groupId, myId, maxId, "");
            return maxId;
        }
    }

    //endregion

    //region 判断基础积分清理计划更改是否需要重算清零积分

    /**
     * 判断基础积分清理计划更改是否需要重算清零积分
     *
     * @return
     */
    public boolean isBonusClearUpdateTas(long bonusPoolId) {
        String myId = "BasicBonusClearUpdate_" + bonusPoolId;
        var myObj = bonusOrderLockTaskRepository.getById(myId);
        if (myObj != null) {
            return true;
        }

        return false;
    }
    //endregion

    //region 清除基础积分清理计划更改是否需要重算清零积分任务

    /**
     * 清除基础积分清理计划更改是否需要重算清零积分任务
     */
    public void removeBonusClearUpdateTas(String bonusPoolId) {
        var myId = "BasicBonusClearUpdate_" + bonusPoolId;
        bonusOrderLockTaskRepository.deleteById(myId);
    }

    //endregion

    //region 积分解锁


    /**
     * 积分解锁
     */
    public void clearUserBonusLock(Long groupId, long bonusPoolId, long userId, long memberId) {
        var myId = "BonsOrderLock_" + bonusPoolId + "_" + userId + "_0";
        bonusOrderLockTaskRepository.updateValueLongInc(groupId, myId, -1);

    }

    //region 积分解锁2


    /**
     * 积分解锁2
     */
    public void clearUserBonusLock2(Long groupId, long bonusPoolId, long userId) {
        var myId = "BonsOrderLock_" + bonusPoolId + "_" + userId + "_0";

        bonusOrderLockTaskRepository.insertUpdate(groupId, myId, 0, "");
    }

    public void clearUserBonusLockList2(long bonusPoolId, List<Long> userIds) {
        if (CollectionUtils.isEmpty(userIds)) {
            return;
        }
        //var myID = bonusPoolId + "_" + userId + "_" + memberId;
        List<String> ids = new ArrayList<>(); //userIds.stream().map(userId -> bonusPoolId + "_" + userId).collect(Collectors.toList());
        for (var userId : userIds) {
            var myId = "BonsOrderLock_" + bonusPoolId + "_" + userId + "_0";
            ids.add(myId);
        }
        bonusOrderLockTaskRepository.deleteListIds(ids);
    }
    //endregion


    /**
     * 积分加锁
     */
    public void addUserBonusLock(Long groupId, String key, long lockCount) {
        bonusOrderLockTaskRepository.insertUpdate(groupId, key, lockCount, "");
    }


    /**
     * 积分加锁
     *
     * @param bonusPoolId
     * @param userId
     * @param memberId
     * @param lockCount   默认值：1
     */
    public void addUserBonusLock(Long groupId, long bonusPoolId, long userId, long memberId, long lockCount) {
        var myId = "BonsOrderLock_" + bonusPoolId + "_" + userId + "_0";
        bonusOrderLockTaskRepository.updateValueLongInc(groupId, myId, lockCount);
    }

    /**
     * 判断用户是否锁定
     *
     * @param bonusPoolId
     * @param userId
     * @param memberId
     * @return
     */
    public boolean isUserBonusLock(long bonusPoolId, long userId, long memberId) {
        var myId = "BonsOrderLock_" + bonusPoolId + "_" + userId + "_0";
        var myObj = bonusOrderLockTaskRepository.getById(myId);
        if (myObj != null) {
            if (myObj.getValueLong() >= 1 && myObj.getUpdateTime().plusMinutes(20).isAfter(LocalDateTime.now())) {
                return true;
            } else {
                bonusOrderLockTaskRepository.deleteById(myId);
            }
        }

        return false;
    }

    //endregion

    //region 判断订单任务是否需要停止

    /**
     * 判断订单任务是否需要停止
     */
    public boolean isOrderTaskStop() {
        var myId = "BonsOrderIsStop";
        var myObj = bonusOrderLockTaskRepository.getById(myId);
        if (myObj != null) {
            if (myObj.getValueLong() == 1) {
                return true;
            }
        }

        return false;
    }
    //endregion

    //region 添加历史数据是否导完

    /**
     * 添加历史数据是否导完
     */
    public void insertImportBonusHistoryUserHistoryDataDone(Long groupId, long bonusPoolId) {
        var myId = "ImportBonusHistoryUser_HistoryDataDone_" + bonusPoolId;
        bonusOrderLockTaskRepository.insertUpdate(groupId, myId, 1, "");
    }
    //endregion

    //region 判断历史数据是否导完

    public Boolean isImportBonusHistoryUserHistoryDataDone(long bonusPoolId) {
        var myId = "ImportBonusHistoryUser_HistoryDataDone_" + bonusPoolId;
        var myObj = bonusOrderLockTaskRepository.getById(myId);
        if (myObj != null) {
            return true;
        }

        return false;
    }
    //endregion


    //region 记录导数据后的最后ID

    /**
     * 获取记录导数据后的最后ID
     */
    public long getImportBonusOrderAsync(long bonusPoolId) {
        var myId = "BonsOrderImport_" + bonusPoolId;
        var myObj = bonusOrderLockTaskRepository.getById(myId);
        if (myObj != null) {
            return myObj.getValueLong();
        }
        return 0;
    }


    /**
     * 记录导数据后的最后ID
     */
    public void setImportBonusOrderAsync(Long groupId, long bonusPoolId, long bonusId) {
        var myId = "BonsOrderImport_" + bonusPoolId;
        bonusOrderLockTaskRepository.insertUpdate(groupId, myId, bonusId, "");
    }
    //endregion

    //region 基础积分清零锁

    //region 基础积分清零加锁

    /**
     * 基础积分清零加锁
     *
     * @param bonusPoolId
     */
    public void basicBonusClearLock_Add(Long groupId, long bonusPoolId) {
        var myId = "BasicBonusClearLock_" + bonusPoolId;
        bonusOrderLockTaskRepository.insertUpdate(groupId, myId, 1, "");
    }

    //endregion

    //region 判断基础积分清零加锁

    /**
     * 判断基础积分清零加锁
     *
     * @param bonusPoolId
     * @return
     */
    public boolean basicBonusClearLock_IsLock(long bonusPoolId) {
        var myId = "BasicBonusClearLock_" + bonusPoolId;
        var myObj = bonusOrderLockTaskRepository.getById(myId);
        if (myObj != null) {
            if (myObj.getValueLong() >= 1) {
                return true;
            }
        }
        return false;
    }
    //endregion

    //region 判断基础积分清零任务是否需要执行


    /**
     * 判断基础积分清零任务是否需要执行
     *
     * @param bonusPoolId
     * @return
     */
    public boolean basicBonusClearLock_isRun(long bonusPoolId) {
        var myId = "BasicBonusClearLock_" + bonusPoolId;
        var myObj = bonusOrderLockTaskRepository.getById(myId);
        if (myObj != null) {
            if (myObj.getValueLong() >= 1 && myObj.getUpdateTime().plusMinutes(12).isAfter(LocalDateTime.now())) {
                basicBonusClearLock_clear(0L, bonusPoolId);
                return false;
            } else {
                return true;
            }
        }
        return true;
    }

    //endregion

    //region 基础积分清零解锁

    /**
     * 基础积分清零解锁
     *
     * @param bonusPoolId
     */
    public void basicBonusClearLock_clear(Long groupId, long bonusPoolId) {
        var myId = "BasicBonusClearLock_" + bonusPoolId;

        bonusOrderLockTaskRepository.insertUpdate(groupId, myId, 0, "");
    }
    //endregion

    //endregion

    //region 记录导数据后的最后AuditStatusID


    /**
     * 获取记录导数据后的最后AuditStatusID
     *
     * @param bonusPoolId
     * @return
     */
    public long getImportBonusOrderAuditStatusAsync(long bonusPoolId) {
        var myId = "BonsOrderImportAuditStatus_" + bonusPoolId;
        var myObj = bonusOrderLockTaskRepository.getById(myId);
        if (myObj != null) {
            return myObj.getValueLong();
        }

        return 0;
    }


    /**
     * 记录导数据后的最后AuditStatusID
     *
     * @param bonusPoolId
     * @param bonusId
     */
    public void setImportBonusOrderAuditStatusAsync(Long groupId, long bonusPoolId, long bonusId) {
        var myId = "BonsOrderImportAuditStatus_" + bonusPoolId;
        bonusOrderLockTaskRepository.insertUpdate(groupId, myId, bonusId, "");
    }

    //endregion

    //region 是否加载完清零数据到清零Task表中

    /**
     * 是否加载完清零数据到清零Task表中 add
     *
     * @param bonusPoolId
     * @param value       默认值为1
     */
    public void bonusClearSaveTaskAdd(Long groupId, long bonusPoolId, long value, String valueStr) {
        var myId = "BonusClearSaveTask_" + bonusPoolId;
        //bonusOrderLockTaskRepository.insertUpdate(groupId, myId, value, "");
        bonusOrderLockTaskRepository.insertUpdateBonusOrderLocakTask(myId, groupId, valueStr, value);
    }

    /**
     * 是否加载完清零数据到清零Task表中 return
     *
     * @param bonusPoolId
     * @return
     */
    public long bonusClearSaveTaskIsLoad(Long groupId, long bonusPoolId) {
        var myId = "BonusClearSaveTask_" + bonusPoolId;
        var myObj = bonusOrderLockTaskRepository.getById(myId);
        if (myObj != null) {
            if (myObj.getValueLong() == 1) {
                return myObj.getValueLong();
            }
            if (myObj.getValueLong() == 2) {
                if (myObj.getUpdateTime().plus(12, ChronoUnit.MINUTES).isAfter(LocalDateTime.now())) {
                    return 2;
                } else {
                    bonusClearSaveTaskAdd(groupId, bonusPoolId, 1, "");
                    return 1;
                }
            }

            if (myObj.getValueLong() == 0 && myObj.getUpdateTime().toLocalDate().equals(LocalDate.now())) {
                return 0;
            }
        }
        return -1;
    }

    /**
     * 查询当前运行清零的积分池个数
     *
     * @param bonusPoolIds
     * @return
     */
    public int bonusClearSaveRunCount(List<Long> bonusPoolIds) {
        List<String> ids = new ArrayList<>();
        for (var bonusPoolId : bonusPoolIds) {
            var myId = "BonusClearSaveTask_" + bonusPoolId;
            ids.add(myId);
        }
        int total = bonusOrderLockTaskRepository.getCountByIds(ids, 2L);
        return total;
    }


    //endregion

    //region 用户重算加锁

    //region 用户重算加锁加锁

    /**
     * 用户重算加锁加锁
     *
     * @param bonusPoolId
     */
    public void addUserBackrollLock(Long groupId, long bonusPoolId) {
        var myId = "UserBackrollLock_" + bonusPoolId;
        bonusOrderLockTaskRepository.insertUpdate(groupId, myId, 1, "");
    }

    //endregion

    //region 判断用户重算加锁加锁


    /**
     * 判断用户重算加锁加锁
     *
     * @param bonusPoolId
     * @return
     */
    public boolean isUserBackrollLock(long bonusPoolId) {
        var myId = "UserBackrollLock_" + bonusPoolId;
        var myObj = bonusOrderLockTaskRepository.getById(myId);
        if (myObj != null) {
            if (myObj.getValueLong() >= 1 && myObj.getUpdateTime().plusDays(1).isAfter(LocalDateTime.now())) {
                return true;
            }
        }
        return false;
    }

    //endregion

    //region 用户重算加锁解锁


    /**
     * 用户重算加锁解锁
     *
     * @param bonusPoolId
     */
    public void clearUserBackrollLock(Long groupId, long bonusPoolId) {
        var myId = "UserBackrollLock_" + bonusPoolId;

        bonusOrderLockTaskRepository.insertUpdate(groupId, myId, 0, "");
    }

    //endregion

    //endregion

    //region 判断订单任务是否需要停止

    public boolean isOrderClearTaskStop() {
        var myId = "BonsOrderClearIsStop";
        var myObj = bonusOrderLockTaskRepository.getById(myId);
        if (myObj != null) {
            if (myObj.getValueLong() == 1) {
                return true;
            }
        }

        return false;
    }

    public void orderClearTaskStartAsync(Long groupId) {
        var myId = "BonsOrderClearIsStop";
        bonusOrderLockTaskRepository.insertUpdate(groupId, myId, 0, "");
    }

    public void orderClearTaskStopAsync(Long groupId) {
        var myId = "BonsOrderClearIsStop";
        bonusOrderLockTaskRepository.insertUpdate(groupId, myId, 1, "");
    }

    //endregion

    //region 子集团清零提醒运行

    public void addBonusClearRemindSendMessage(Long groupId, long bonusPoolId, long value) {
        var myId = "BonusClearRemindSendMessage_" + bonusPoolId;
        bonusOrderLockTaskRepository.insertUpdate(groupId, myId, value, "");
    }

    /**
     * 是否需要清零提醒,1：代表发送消息到TAsk表中进行中，2代代表发送消息到TAsk表中完成，0代表完成
     *
     * @param bonusPoolId
     * @return
     */
    public long isBonusClearRemindSendMessage(long bonusPoolId) {
        var myId = "BonusClearRemindSendMessage_" + bonusPoolId;
        var myObj = bonusOrderLockTaskRepository.getById(myId);
        if (myObj != null) {
            if (myObj.getValueLong() == 1 || myObj.getValueLong() == 2) {
                return myObj.getValueLong();
            }

            if (myObj.getValueLong() == 0 && myObj.getUpdateTime().toLocalDate().equals(LocalDate.now())) {
                return 0;
            }

        }
        return -1;
    }

    //endregion

    //region 预清零记录自动化检测

    //region 预清零记录自动化检测


    /**
     * 预清零记录自动化检测
     *
     * @param subGroupID
     * @return
     */
    public boolean BonusInspect_Load(long subGroupID) {
        var myID = "BonusInspect_" + subGroupID;
        var myObj = bonusOrderLockTaskRepository.getById(myID);
        //var myObj = await _BonusOrderLockAsTaskRepository.GetAsync(f => f.ID == myID, readPreference: ReadPreference.PrimaryPreferred);
        if (myObj != null) {
            return true;
        }

        return false;
    }

    //endregion

    //region 预清零记录自动化检测

    public void BonusInspect_Remove(long subGroupID) {
        var myID = "BonusInspect_" + subGroupID;
        bonusOrderLockTaskRepository.deleteById(myID);
        //await _BonusOrderLockAsTaskRepository.DeleteOneAsync(f => f.ID == myID, writeConcern: WriteConcern.Acknowledged);
    }

    //endregion

    //endregion

    //region 积分清零针对每个积分池执行的并发数

    /**
     * 积分清零针对每个积分池执行的并发数
     *
     * @return
     */
    public int bonusClearTaskCount() {
        try {
            String myID = "BonusClearTaskCount_CRM3";
            var myObj = bonusOrderLockTaskRepository.getById(myID);
            if (myObj != null) {

                if (myObj.getValueLong().longValue() <= 0) {
                    return 10;
                }
                if (myObj.getValueLong().longValue() > 300) {
                    return 300;
                }
                return myObj.getValueLong().intValue();
            }
        } catch (Exception ex) {
        }
        return 10;
    }
    //endregion


    //region 积分清零积分池执行的并发数(每pod)

    /**
     * 积分清零积分池执行的并发数(每pod)
     *
     * @return
     */
    public int bonusClearBonusPoolTaskCount() {
        try {
            String myID = "BonusClearBonusPoolTaskCount_CRM3";
            var myObj = bonusOrderLockTaskRepository.getById(myID);
            if (myObj != null) {

                if (myObj.getValueLong().longValue() <= 0) {
                    return 1;
                }
                if (myObj.getValueLong().longValue() > 100) {
                    return 100;
                }
                return myObj.getValueLong().intValue();
            }
        } catch (Exception ex) {
        }
        return 1;
    }
    //endregion

    public boolean BonusClearRunLock(long bonusPoolId,LocalDateTime crTime) {
        try {
            DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyyMMdd");
            String customStr = crTime.toLocalDate().format(formatter);
            var strKey = "BonusClearRunLock_" + bonusPoolId + "_" + customStr;
            BonusOrderLockTask task = new BonusOrderLockTask();
            task.setId(strKey);
            task.setGroupId(0L);
            task.setValueStr("");
            task.setValueLong(0L);
            task.setCreaterId(0L);
            task.setCreater("");
            task.setCreateTime(LocalDateTime.now());
            task.setUpdaterId(0L);
            task.setUpdater("");
            task.setUpdateTime(LocalDateTime.now());
            task.setBizStatus(1);
            task.setIsDelete(0);
            bonusOrderLockTaskRepository.insert(task);
            return true;
        } catch (Exception ex) {
            return false;
        }
    }

    public boolean BonusClearRunLock_Remove(long bonusPoolId,LocalDateTime crTime) {
        try {
            DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyyMMdd");
            String customStr = crTime.toLocalDate().format(formatter);
            var strKey = "BonusClearRunLock_" + bonusPoolId + "_" + customStr;
            bonusOrderLockTaskRepository.deleteById(strKey);
            return true;
        } catch (Exception ex) {
            return false;
        }
    }

}
