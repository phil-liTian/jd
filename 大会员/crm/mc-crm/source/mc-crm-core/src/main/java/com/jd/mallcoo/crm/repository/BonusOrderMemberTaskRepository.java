package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.jd.mallcoo.crm.pojo.BonusOrderMemberTask;
import com.jd.mallcoo.crm.pojo.ProjectExpireBonus;
import com.jd.mallcoo.crm.repository.dao.BonusOrderMemberTaskMapper;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Service
public class BonusOrderMemberTaskRepository {
    @Resource
    private BonusOrderMemberTaskMapper bonusOrderMemberTaskMapper;

    public List<BonusOrderMemberTask> getList(Long bonusPoolId, Long midTotaCount, Long maxTotalCount) {
        //Page<BonusOrderMemberTask> page = new Page<>(1, 1000);
        LambdaQueryWrapper<BonusOrderMemberTask> queryWrapper = new QueryWrapper<BonusOrderMemberTask>().lambda();
        queryWrapper.gt(BonusOrderMemberTask::getTaskCount, midTotaCount);
        if (maxTotalCount != null) {
            queryWrapper.le(BonusOrderMemberTask::getTaskCount, maxTotalCount);
        }

        if (bonusPoolId != null) {
            queryWrapper.eq(BonusOrderMemberTask::getBonusPoolId, bonusPoolId);
        }
        //queryWrapper.orderByAsc(BonusOrderMemberTask::getId);
        //Page<BonusOrderMemberTask> bonusOrderMemberTaskPage = bonusOrderMemberTaskMapper.selectPage(page, queryWrapper);
        // return bonusOrderMemberTaskPage.getRecords();
        queryWrapper.last("limit 1500");

        List<BonusOrderMemberTask> bonusOrderMemberTasks = bonusOrderMemberTaskMapper.selectList(queryWrapper);
        return bonusOrderMemberTasks;

    }

    public void updateOne(String id, long taskCount, Long isInc) {
        bonusOrderMemberTaskMapper.updateOne(id, taskCount, LocalDateTime.now(), isInc);
    }

    @Transactional(rollbackFor = Exception.class)
    public void insertUpdateInc(long bonusPoolId, long userId, long memberId, long taskCount) {
        //var myId = bonusPoolId + "_" + userId + "_" + memberId;
        var myId = bonusPoolId + "_" + userId;
        BonusOrderMemberTask bonusOrderLockTask = bonusOrderMemberTaskMapper.selectById(myId);
        if (bonusOrderLockTask != null) {
            bonusOrderLockTask.setTaskCount(bonusOrderLockTask.getTaskCount() + taskCount);
            bonusOrderLockTask.setUpdateTime(LocalDateTime.now());
            bonusOrderLockTask.setBonusPoolId(bonusPoolId);
            bonusOrderMemberTaskMapper.updateById(bonusOrderLockTask);
        } else {
            bonusOrderLockTask = new BonusOrderMemberTask();
            bonusOrderLockTask.setId(myId);
            bonusOrderLockTask.setTaskCount(taskCount);
            bonusOrderLockTask.setBonusPoolId(bonusPoolId);
            bonusOrderLockTask.setUpdateTime(LocalDateTime.now());
            bonusOrderMemberTaskMapper.insert(bonusOrderLockTask);
        }
    }

    public void deleteById(String id) {
        bonusOrderMemberTaskMapper.deleteById(id);
    }

    public void deleteAsync(long bonusPoolId, long userId) {
        //var myID = bonusPoolId + "_" + userId + "_" + memberId;
        var myID = bonusPoolId + "_" + userId;
        bonusOrderMemberTaskMapper.deleteById(myID);
    }

    public void deleteListAsync(Long bonusPoolId, List<Long> userIds) {
        if (CollectionUtils.isEmpty(userIds)) {
            return;
        }
        //var myID = bonusPoolId + "_" + userId + "_" + memberId;
        List<String> ids = new ArrayList<>(); //userIds.stream().map(userId -> bonusPoolId + "_" + userId).collect(Collectors.toList());
        for (var userId : userIds) {
            var myID = bonusPoolId + "_" + userId;
            ids.add(myID);
        }
        LambdaQueryWrapper<BonusOrderMemberTask> queryWrapper = new QueryWrapper<BonusOrderMemberTask>().lambda();
        queryWrapper.in(BonusOrderMemberTask::getId, ids);
        bonusOrderMemberTaskMapper.delete(queryWrapper);
    }
}
