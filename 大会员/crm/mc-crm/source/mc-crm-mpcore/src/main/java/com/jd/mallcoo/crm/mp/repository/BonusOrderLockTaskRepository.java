package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.BonusOrderLockTaskMapper;
import com.jd.mallcoo.crm.pojo.BonusOrderLockTask;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class BonusOrderLockTaskRepository extends ServiceImpl<BonusOrderLockTaskMapper, BonusOrderLockTask> {

    @Resource
    private BonusOrderLockTaskMapper mapper;

    public BonusOrderLockTask selectById(String id) {
        BonusOrderLockTask bonusOrderLockTask = mapper.selectById(id);
        return bonusOrderLockTask;
    }

    @AutoFill
    public boolean insert(BonusOrderLockTask bonusOrderLockTask) {
        return super.save(bonusOrderLockTask);
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(BonusOrderLockTask bonusOrderLockTask) {
        return super.updateById(bonusOrderLockTask);
    }
}
