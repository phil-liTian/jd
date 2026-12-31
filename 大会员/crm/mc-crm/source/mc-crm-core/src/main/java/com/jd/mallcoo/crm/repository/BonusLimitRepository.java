package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.pojo.BonusLimit;
import com.jd.mallcoo.crm.repository.dao.BonusLimitMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class BonusLimitRepository {
    @Resource
    private BonusLimitMapper mapper;

    public BonusLimit getBonusLimitByBonusAction(long projectID, BonusActionEnum bonusAction) {
        LambdaQueryWrapper<BonusLimit> queryWrapper = new QueryWrapper<BonusLimit>().lambda();
        queryWrapper.eq(BonusLimit::getProjectId, projectID)
                .eq(BonusLimit::getBonusAction, bonusAction.getCode())
                .eq(BonusLimit::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    public BonusLimit getByMallID(long projectID) {
        LambdaQueryWrapper<BonusLimit> queryWrapper = new QueryWrapper<BonusLimit>().lambda();
        queryWrapper.eq(BonusLimit::getProjectId, projectID)
                .eq(BonusLimit::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }
}
