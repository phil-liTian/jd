package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.repository.dao.UserPreClearBonusCollectMapper;
import com.jd.mallcoo.crm.pojo.UserPreClearBonusCollect;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;

@Repository
public class UserPreClearBonusCollectRepository {
    @Resource
    private UserPreClearBonusCollectMapper userPreClearBonusCollectMapper;

    public long getMaxId(Long reportId) {
        LambdaQueryWrapper<UserPreClearBonusCollect> queryWrapper = new QueryWrapper<UserPreClearBonusCollect>().lambda();
        queryWrapper.eq(UserPreClearBonusCollect::getReportId, reportId);
        queryWrapper.orderByDesc(UserPreClearBonusCollect::getId);
        queryWrapper.select(UserPreClearBonusCollect::getId);
//        Page<UserPreClearBonusCollect> page = new Page<>(1, 1);
//        Page<UserPreClearBonusCollect> page1 = userPreClearBonusCollectMapper.selectPage(page, queryWrapper);
        queryWrapper.last("limit 1");
        List<UserPreClearBonusCollect> list = userPreClearBonusCollectMapper.selectList(queryWrapper);
        if (!CollectionUtils.isEmpty(list)) {
            return list.get(0).getId();
        }
        return (long) 0;
    }

    public long getMinid(Long reportId) {
        LambdaQueryWrapper<UserPreClearBonusCollect> queryWrapper = new QueryWrapper<UserPreClearBonusCollect>().lambda();
        queryWrapper.eq(UserPreClearBonusCollect::getReportId, reportId);
        queryWrapper.orderByAsc(UserPreClearBonusCollect::getId);
        queryWrapper.select(UserPreClearBonusCollect::getId);
//        Page<UserPreClearBonusCollect> page = new Page<>(1, 1);
//        Page<UserPreClearBonusCollect> page1 = userPreClearBonusCollectMapper.selectPage(page, queryWrapper);
        queryWrapper.last("limit 1");
        List<UserPreClearBonusCollect> list = userPreClearBonusCollectMapper.selectList(queryWrapper);

        if (!CollectionUtils.isEmpty(list)) {
            return list.get(0).getId();
        }
        return (long) 0;
    }

    public List<UserPreClearBonusCollect> getUserPreClearBonusCollectList(long reportId, long minId, long maxId) {
        LambdaQueryWrapper<UserPreClearBonusCollect> queryWrapper = new QueryWrapper<UserPreClearBonusCollect>().lambda();
        queryWrapper.eq(UserPreClearBonusCollect::getReportId, reportId)
                .gt(UserPreClearBonusCollect::getId, minId)
                .le(UserPreClearBonusCollect::getId, maxId)
                .eq(UserPreClearBonusCollect::getBizStatus, BizStatusEnum.NORMAL.getCode());

        List<UserPreClearBonusCollect> list = userPreClearBonusCollectMapper.selectList(queryWrapper);
        if (CollectionUtils.isEmpty(list)) {
            return new ArrayList<>();
        }
        return list;
    }
}