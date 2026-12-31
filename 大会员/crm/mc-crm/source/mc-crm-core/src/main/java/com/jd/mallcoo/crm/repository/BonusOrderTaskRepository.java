package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.pojo.BonusOrderTask;
import com.jd.mallcoo.crm.repository.dao.BonusOrderTaskMapper;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.util.List;

@Service
public class BonusOrderTaskRepository extends ServiceImpl<BonusOrderTaskMapper, BonusOrderTask> {
    @Resource
    private BonusOrderTaskMapper bonusOrderTaskMapper;

    public void deleteById(long id) {
        bonusOrderTaskMapper.deleteById(id);
    }

    public List<BonusOrderTask> getList(Long lastExecId, Long bonusPoolId, Long userId, Long memberId) {
        //Page<BonusOrderTask> page = new Page<>(1, 1000);
        LambdaQueryWrapper<BonusOrderTask> queryWrapper = new QueryWrapper<BonusOrderTask>().lambda();
        if (lastExecId != null) {
            queryWrapper.gt(BonusOrderTask::getId, lastExecId);
        }
        if (userId != null) {
            queryWrapper.eq(BonusOrderTask::getUserId, userId);
        }
        if (memberId != null) {
            queryWrapper.eq(BonusOrderTask::getMemberId, memberId);
        }
        if (bonusPoolId != null) {
            queryWrapper.eq(BonusOrderTask::getBonusPoolId, bonusPoolId);
        }
        queryWrapper.orderByAsc(BonusOrderTask::getId);
        queryWrapper.last("limit 1000");
        List<BonusOrderTask> BonusOrderTasks = bonusOrderTaskMapper.selectList(queryWrapper);
        return BonusOrderTasks;
//        queryWrapper.orderByAsc(BonusOrderTask::getId);
//        Page<BonusOrderTask> bonusOrderMemberTaskPage = bonusOrderTaskMapper.selectPage(page, queryWrapper);
//        return bonusOrderMemberTaskPage.getRecords();
    }

//    public void insertBatchAsync(List<BonusOrderTask> list) {
////        for (var obj : list) {
////            bonusOrderTaskMapper.insert(obj);
////        }
//        this.saveBatch(list);
//    }

    public void insert(BonusOrderTask obj) {
        bonusOrderTaskMapper.insert(obj);
    }

    public void deleteMany(long bonusPoolId, long userId) {
        LambdaQueryWrapper<BonusOrderTask> queryWrapper = new QueryWrapper<BonusOrderTask>().lambda();
        queryWrapper.eq(BonusOrderTask::getBonusPoolId, bonusPoolId)
                .eq(BonusOrderTask::getUserId, userId)
        //.eq(BonusOrderTask::getMemberId, memberId)
        ;
        bonusOrderTaskMapper.delete(queryWrapper);
    }

    public void deleteList(Long bonusPoolId, List<Long> userIds) {
        if (CollectionUtils.isEmpty(userIds)) {
            return;
        }
        LambdaQueryWrapper<BonusOrderTask> queryWrapper = new QueryWrapper<BonusOrderTask>().lambda();
        queryWrapper.eq(BonusOrderTask::getBonusPoolId, bonusPoolId)
                .in(BonusOrderTask::getUserId, userIds)
        //.eq(BonusOrderTask::getMemberId, memberId)
        ;
        bonusOrderTaskMapper.delete(queryWrapper);
    }
}
