package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.BonusConfig;
import com.jd.mallcoo.crm.repository.dao.BonusConfigMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

@Repository
public class BonusConfigRepository {
    @Resource
    private BonusConfigMapper bonusConfigMapper;

    public BonusConfig GetBonusConfig(long bonusPoolID) {
        LambdaQueryWrapper<BonusConfig> queryWrapper = new QueryWrapper<BonusConfig>().lambda();
        queryWrapper.eq(BonusConfig::getBonusPoolId, bonusPoolID)
                .eq(BonusConfig::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return bonusConfigMapper.selectOne(queryWrapper);
    }

    public List<BonusConfig> GetBonusConfigList(long bonusPoolID) {
        LambdaQueryWrapper<BonusConfig> queryWrapper = new QueryWrapper<BonusConfig>().lambda();
        queryWrapper.eq(BonusConfig::getBonusPoolId, bonusPoolID)
                .eq(BonusConfig::getBizStatus, BizStatusEnum.NORMAL.getCode());
        return bonusConfigMapper.selectList(queryWrapper);
    }
}
