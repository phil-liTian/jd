package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.BonusLimitShop;
import com.jd.mallcoo.crm.repository.dao.BonusLimitShopMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class BonusLimitShopRepository {
    @Resource
    private BonusLimitShopMapper mapper;

    public BonusLimitShop getByMallID(long projectID) {
        LambdaQueryWrapper<BonusLimitShop> queryWrapper = new QueryWrapper<BonusLimitShop>().lambda();
        queryWrapper.eq(BonusLimitShop::getProjectId, projectID)
                .eq(BonusLimitShop::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }
}
