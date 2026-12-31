package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.ReturnBonusHistory;
import com.jd.mallcoo.crm.repository.dao.ReturnBonusHistoryMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @Author: zzc
 * @Date: 2020/9/16 21:29
 */
@Repository
public class ReturnBonusHistoryRepository extends ServiceImpl<ReturnBonusHistoryMapper, ReturnBonusHistory> {
    @Resource
    private ReturnBonusHistoryMapper mapper;

    public ReturnBonusHistory findReturnBonusHistory(Long projectId, Long userId, Long consBonusHistoryId, Long currentReturnId) {
        LambdaQueryWrapper<ReturnBonusHistory> queryWrapper = new QueryWrapper<ReturnBonusHistory>().lambda();
        queryWrapper.eq(ReturnBonusHistory::getProjectId, projectId)
                .eq(ReturnBonusHistory::getUserId, userId)
                .eq(ReturnBonusHistory::getConsBonusHistoryId, consBonusHistoryId)
                .eq(ReturnBonusHistory::getCurrentReturnId, currentReturnId)
                .last("limit 1");
        ReturnBonusHistory entity = mapper.selectOne(queryWrapper);
        return entity;
    }

    public int insert(ReturnBonusHistory entity) {
        return mapper.insert(entity);
    }

    public int update(ReturnBonusHistory entity) {
        LambdaQueryWrapper<ReturnBonusHistory> queryWrapper = new QueryWrapper<ReturnBonusHistory>().lambda();
        queryWrapper.eq(ReturnBonusHistory::getProjectId, entity.getProjectId())
                .eq(ReturnBonusHistory::getUserId, entity.getUserId())
                .eq(ReturnBonusHistory::getCurrentReturnId, entity.getCurrentReturnId());
        return mapper.update(entity, queryWrapper);
    }

    public List<ReturnBonusHistory> selectListByConsBonusHistoryId(Long groupId, Long consBonusHistoryId) {
        LambdaQueryWrapper<ReturnBonusHistory> queryWrapper = new QueryWrapper<ReturnBonusHistory>().lambda();
        queryWrapper.eq(ReturnBonusHistory::getGroupId, groupId)
                .eq(ReturnBonusHistory::getConsBonusHistoryId, consBonusHistoryId)
                .eq(ReturnBonusHistory::getBizStatus, BizStatusEnum.NORMAL.getCode());
        return mapper.selectList(queryWrapper);
    }
}
