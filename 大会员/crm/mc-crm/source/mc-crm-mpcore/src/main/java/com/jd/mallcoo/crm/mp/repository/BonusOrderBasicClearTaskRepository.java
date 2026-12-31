package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.repository.dao.BonusOrderBasicClearTaskMapper;
import com.jd.mallcoo.crm.pojo.BonusOrderBasicClearTask;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class BonusOrderBasicClearTaskRepository extends ServiceImpl<BonusOrderBasicClearTaskMapper, BonusOrderBasicClearTask> {
    @Resource
    private BonusOrderBasicClearTaskMapper mapper;

    public long getCount(Long bonusPoolId) {
        if (bonusPoolId == null) {
            return 0L;
        }
        LambdaQueryWrapper<BonusOrderBasicClearTask> queryWrapper = new QueryWrapper<BonusOrderBasicClearTask>().lambda();
        queryWrapper.eq(BonusOrderBasicClearTask::getBonusPoolId, bonusPoolId);
        Integer total = mapper.selectCount(queryWrapper);
        return total;
    }
}
