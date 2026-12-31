package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.BonusClearRemindsendMessageTask;
import com.jd.mallcoo.crm.repository.dao.BonusClearRemindsendMessageTaskMapper;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.List;

@Service
public class BonusClearRemindsendMessageTaskRepository {
    @Resource
    private BonusClearRemindsendMessageTaskMapper bonusClearRemindsendMessageTaskMapper;

    public BonusClearRemindsendMessageTask getOne(long bonusPoolId, long userId, LocalDateTime jsTime) {
        LambdaQueryWrapper<BonusClearRemindsendMessageTask> queryWrapper = new QueryWrapper<BonusClearRemindsendMessageTask>().lambda();
        queryWrapper.eq(BonusClearRemindsendMessageTask::getBonusPoolId, bonusPoolId)
                .eq(BonusClearRemindsendMessageTask::getUserId, userId)
                .eq(BonusClearRemindsendMessageTask::getExpireTime, jsTime)
                //.eq(BonusClearRemindsendMessageTask::getMemberId, memberId)
                .last("limit 1");
        BonusClearRemindsendMessageTask bonusClearRemindsendMessageTask = bonusClearRemindsendMessageTaskMapper.selectOne(queryWrapper);
        return bonusClearRemindsendMessageTask;
    }

    public void insert(BonusClearRemindsendMessageTask obj) {
        bonusClearRemindsendMessageTaskMapper.insert(obj);
    }

    public void deleteById(long id) {
        bonusClearRemindsendMessageTaskMapper.deleteById(id);
    }

    public long minId(Long bonusPoolId) {
//        LambdaQueryWrapper<BonusClearRemindsendMessageTask> queryWrapper = new QueryWrapper<BonusClearRemindsendMessageTask>().lambda();
//        queryWrapper.gt(BonusClearRemindsendMessageTask::getId, 0);
//        if (bonusPoolId != null) {
//            queryWrapper.eq(BonusClearRemindsendMessageTask::getBonusPoolId, bonusPoolId);
//        }
//        queryWrapper.orderByAsc(BonusClearRemindsendMessageTask::getId);
////        Page<BonusClearRemindsendMessageTask> page = new Page<>(1, 1);
////        Page<BonusClearRemindsendMessageTask> memberPreDePage = bonusClearRemindsendMessageTaskMapper.selectPage(page, queryWrapper);
////        List<BonusClearRemindsendMessageTask> records = memberPreDePage.getRecords();
//        queryWrapper.last("limit 1");
//        List<BonusClearRemindsendMessageTask> records = bonusClearRemindsendMessageTaskMapper.selectList(queryWrapper);
//        if (CollectionUtils.isEmpty(records)) {
//            return Long.valueOf(0);
//        }
//        return records.get(0).getId();
        Long minId = bonusClearRemindsendMessageTaskMapper.selectMinId(bonusPoolId);
        if (minId == null) {
            return 0;
        }
        return minId;

    }

    public long maxId(Long bonusPoolId) {
//        LambdaQueryWrapper<BonusClearRemindsendMessageTask> queryWrapper = new QueryWrapper<BonusClearRemindsendMessageTask>().lambda();
//        queryWrapper.gt(BonusClearRemindsendMessageTask::getId, 0);
//        if (bonusPoolId != null) {
//            queryWrapper.eq(BonusClearRemindsendMessageTask::getBonusPoolId, bonusPoolId);
//        }
//        queryWrapper.orderByDesc(BonusClearRemindsendMessageTask::getId);
////        Page<BonusClearRemindsendMessageTask> page = new Page<>(1, 1);
////        Page<BonusClearRemindsendMessageTask> memberPreDePage = bonusClearRemindsendMessageTaskMapper.selectPage(page, queryWrapper);
////        List<BonusClearRemindsendMessageTask> records = memberPreDePage.getRecords();
//        queryWrapper.last("limit 1");
//        List<BonusClearRemindsendMessageTask> records = bonusClearRemindsendMessageTaskMapper.selectList(queryWrapper);
//        if (CollectionUtils.isEmpty(records)) {
//            return Long.valueOf(0);
//        }
//        return records.get(0).getId();
        Long maxid = bonusClearRemindsendMessageTaskMapper.selectMaxId(bonusPoolId);
        if (maxid == null) {
            return 0;
        }
        return maxid;
    }

    public List<BonusClearRemindsendMessageTask> getBonusClearRemindsendMessageTaskList(Long bonusPoolId, long minId, long maxId) {
        LambdaQueryWrapper<BonusClearRemindsendMessageTask> queryWrapper = new QueryWrapper<BonusClearRemindsendMessageTask>().lambda();
        queryWrapper.gt(BonusClearRemindsendMessageTask::getId, minId)
                .le(BonusClearRemindsendMessageTask::getId, maxId)
                .eq(BonusClearRemindsendMessageTask::getBizStatus, BizStatusEnum.NORMAL.getCode());
        if (bonusPoolId != null) {
            queryWrapper.eq(BonusClearRemindsendMessageTask::getBonusPoolId, bonusPoolId);
        }

        List<BonusClearRemindsendMessageTask> list = bonusClearRemindsendMessageTaskMapper.selectList(queryWrapper);
        return list;
    }


}
