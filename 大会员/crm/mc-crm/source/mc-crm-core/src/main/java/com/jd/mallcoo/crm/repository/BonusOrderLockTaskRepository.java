package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.pojo.BonusOrderError;
import com.jd.mallcoo.crm.pojo.BonusOrderLockTask;
import com.jd.mallcoo.crm.repository.dao.BonusOrderLockTaskMapper;
import jodd.util.StringUtil;
import org.apache.ibatis.annotations.Param;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.time.temporal.ChronoUnit;
import java.util.List;

@Service
public class BonusOrderLockTaskRepository {
    @Resource
    private BonusOrderLockTaskMapper bonusOrderLockTaskMapper;

    public BonusOrderLockTask getById(String id) {
        return bonusOrderLockTaskMapper.selectById(id);
    }

    public void insert(BonusOrderLockTask task) {
        bonusOrderLockTaskMapper.insert(task);
    }


    public int getCountByIds(List<String> ids, Long valueLong) {
        LocalDateTime myUpdateTime = LocalDateTime.now().plus(-20, ChronoUnit.MINUTES);
        LambdaQueryWrapper<BonusOrderLockTask> queryWrapper = new QueryWrapper<BonusOrderLockTask>().lambda();
        queryWrapper.in(BonusOrderLockTask::getId, ids)
                .gt(BonusOrderLockTask::getUpdateTime, myUpdateTime)
                .eq(BonusOrderLockTask::getValueLong, valueLong);
        Integer count = bonusOrderLockTaskMapper.selectCount(queryWrapper);
        if (count == null) {
            return 0;
        }
        return count.intValue();
    }

    public int insertUpdateBonusOrderLocakTask(String id, Long groupId, String valueStr, Long valueLong) {
        if (StringUtil.isNotBlank(valueStr)) {
            if (valueStr.length() > 32) {
                valueStr = valueStr.substring(0, 32);
            }
        }
        return bonusOrderLockTaskMapper.insertUpdateBonusOrderLocakTask(id, groupId, valueStr, valueLong, LocalDateTime.now());
    }


    @Transactional(rollbackFor = Exception.class)
    public void updateValueLongInc(Long groupId, String id, long myType) {
        BonusOrderLockTask bonusOrderLockTask = bonusOrderLockTaskMapper.selectById(id);
        if (bonusOrderLockTask != null) {
            bonusOrderLockTask.setValueLong(bonusOrderLockTask.getValueLong() + myType);
            bonusOrderLockTask.setUpdateTime(LocalDateTime.now());
            bonusOrderLockTaskMapper.updateById(bonusOrderLockTask);
        } else {
            bonusOrderLockTask = new BonusOrderLockTask();
            bonusOrderLockTask.setId(id);
            bonusOrderLockTask.setValueLong(myType);
            bonusOrderLockTask.setUpdateTime(LocalDateTime.now());
            if (groupId == null) {
                groupId = 0L;
            }
            bonusOrderLockTask.setGroupId(groupId);
            bonusOrderLockTaskMapper.insert(bonusOrderLockTask);
        }
    }

    @Transactional(rollbackFor = Exception.class)
    public void insertUpdate(Long groupId, String id, long valueLong, String strValue) {
        BonusOrderLockTask bonusOrderLockTask = bonusOrderLockTaskMapper.selectById(id);
        if (bonusOrderLockTask != null) {
            bonusOrderLockTask.setValueLong(valueLong);
            bonusOrderLockTask.setValueStr(strValue);
            bonusOrderLockTask.setUpdateTime(LocalDateTime.now());
            bonusOrderLockTaskMapper.updateById(bonusOrderLockTask);
        } else {
            bonusOrderLockTask = new BonusOrderLockTask();
            bonusOrderLockTask.setId(id);
            bonusOrderLockTask.setValueLong(valueLong);
            bonusOrderLockTask.setValueStr(strValue);
            bonusOrderLockTask.setUpdateTime(LocalDateTime.now());
            if (groupId == null) {
                groupId = 0L;
            }
            bonusOrderLockTask.setGroupId(groupId);
            bonusOrderLockTaskMapper.insert(bonusOrderLockTask);
        }
    }

    public void deleteById(String id) {
        bonusOrderLockTaskMapper.deleteById(id);
    }

    public void deleteListIds(List<String> ids) {
        if (CollectionUtils.isEmpty(ids)) {
            return;
        }
        LambdaQueryWrapper<BonusOrderLockTask> queryWrapper = new QueryWrapper<BonusOrderLockTask>().lambda();
        queryWrapper.in(BonusOrderLockTask::getId, ids);
        bonusOrderLockTaskMapper.delete(queryWrapper);
    }
}
