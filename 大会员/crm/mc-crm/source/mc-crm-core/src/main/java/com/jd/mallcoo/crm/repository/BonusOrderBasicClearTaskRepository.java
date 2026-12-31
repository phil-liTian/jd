package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.BonusOrderBasicClearTask;
import com.jd.mallcoo.crm.pojo.BonusOrderTask;
import com.jd.mallcoo.crm.repository.dao.BonusOrderBasicClearTaskMapper;
import com.jd.mallcoo.crm.repository.dao.BonusOrderTaskMapper;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.util.List;

@Service
public class BonusOrderBasicClearTaskRepository extends ServiceImpl<BonusOrderBasicClearTaskMapper, BonusOrderBasicClearTask> {
    @Resource
    private BonusOrderBasicClearTaskMapper bonusOrderBasicClearTaskMapper;

    public BonusOrderBasicClearTask getBonusOrderBasicClearTask(long bonusPoolId, long userId, Long memberId) {
        LambdaQueryWrapper<BonusOrderBasicClearTask> queryWrapper = new QueryWrapper<BonusOrderBasicClearTask>().lambda();
        queryWrapper.eq(BonusOrderBasicClearTask::getBonusPoolId, bonusPoolId)
                .eq(BonusOrderBasicClearTask::getUserId, userId)
                .eq(BonusOrderBasicClearTask::getBizStatus, BizStatusEnum.NORMAL.getCode());
        if (memberId != null) {
            queryWrapper.eq(BonusOrderBasicClearTask::getMemberId, memberId);
        }
        queryWrapper.last("limit 1");

        BonusOrderBasicClearTask bonusOrderBasicClearTask = bonusOrderBasicClearTaskMapper.selectOne(queryWrapper);
        return bonusOrderBasicClearTask;
    }

    public List<BonusOrderBasicClearTask> getBonusOrderBasicClearTaskList(long bonusPoolId, List<Long> userIds, List<Long> memberIds) {
        LambdaQueryWrapper<BonusOrderBasicClearTask> queryWrapper = new QueryWrapper<BonusOrderBasicClearTask>().lambda();
        queryWrapper.eq(BonusOrderBasicClearTask::getBonusPoolId, bonusPoolId)
                .in(BonusOrderBasicClearTask::getUserId, userIds)
                .eq(BonusOrderBasicClearTask::getBizStatus, BizStatusEnum.NORMAL.getCode());
        if (!CollectionUtils.isEmpty(memberIds)) {
            queryWrapper.in(BonusOrderBasicClearTask::getMemberId, memberIds);
        }
        List<BonusOrderBasicClearTask> bonusOrderBasicClearTask = bonusOrderBasicClearTaskMapper.selectList(queryWrapper);
        return bonusOrderBasicClearTask;
    }

    public void insert(BonusOrderBasicClearTask insertObj) {
        bonusOrderBasicClearTaskMapper.insert(insertObj);
    }

    public Long minId(Long bonusPoolId) {
        LambdaQueryWrapper<BonusOrderBasicClearTask> queryWrapper = new QueryWrapper<BonusOrderBasicClearTask>().lambda();
        queryWrapper.gt(BonusOrderBasicClearTask::getId, 0);
        if (bonusPoolId != null) {
            queryWrapper.eq(BonusOrderBasicClearTask::getBonusPoolId, bonusPoolId);
        }
        queryWrapper.orderByAsc(BonusOrderBasicClearTask::getId);
//        Page<BonusOrderBasicClearTask> page = new Page<>(1, 1);
//        Page<BonusOrderBasicClearTask> memberPreDePage = bonusOrderBasicClearTaskMapper.selectPage(page, queryWrapper);
//        List<BonusOrderBasicClearTask> records = memberPreDePage.getRecords();
        queryWrapper.last("limit 1");
        List<BonusOrderBasicClearTask> records = bonusOrderBasicClearTaskMapper.selectList(queryWrapper);

        if (CollectionUtils.isEmpty(records)) {
            return Long.valueOf(0);
        }
        return records.get(0).getId() - 1;
    }

    public Long maxId(Long bonusPoolId) {
        LambdaQueryWrapper<BonusOrderBasicClearTask> queryWrapper = new QueryWrapper<BonusOrderBasicClearTask>().lambda();
        queryWrapper.gt(BonusOrderBasicClearTask::getId, 0);
        if (bonusPoolId != null) {
            queryWrapper.eq(BonusOrderBasicClearTask::getBonusPoolId, bonusPoolId);
        }
        queryWrapper.orderByDesc(BonusOrderBasicClearTask::getId);
//        Page<BonusOrderBasicClearTask> page = new Page<>(1, 1);
//        Page<BonusOrderBasicClearTask> memberPreDePage = bonusOrderBasicClearTaskMapper.selectPage(page, queryWrapper);
//        List<BonusOrderBasicClearTask> records = memberPreDePage.getRecords();
        queryWrapper.last("limit 1");
        List<BonusOrderBasicClearTask> records = bonusOrderBasicClearTaskMapper.selectList(queryWrapper);
        if (CollectionUtils.isEmpty(records)) {
            return Long.valueOf(0);
        }
        return records.get(0).getId();
    }



    public List<BonusOrderBasicClearTask> getBonusOrderBasicClearTaskList(long bonusPoolId, long minId, long maxId) {
        LambdaQueryWrapper<BonusOrderBasicClearTask> queryWrapper = new QueryWrapper<BonusOrderBasicClearTask>().lambda();
        queryWrapper.eq(BonusOrderBasicClearTask::getBonusPoolId, bonusPoolId)
                .gt(BonusOrderBasicClearTask::getId, minId)
                .le(BonusOrderBasicClearTask::getId, maxId)
                .eq(BonusOrderBasicClearTask::getBizStatus, BizStatusEnum.NORMAL.getCode());
        List<BonusOrderBasicClearTask> list = bonusOrderBasicClearTaskMapper.selectList(queryWrapper);
        return list;
    }

    public void deleteById(long id) {
        bonusOrderBasicClearTaskMapper.deleteById(id);
    }
}
