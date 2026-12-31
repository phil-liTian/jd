package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.BonusConfigMapper;
import com.jd.mallcoo.crm.pojo.BonusConfig;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-28
 */
@Repository
public class BonusConfigRepository extends ServiceImpl<BonusConfigMapper, BonusConfig> {

    @Resource
    private BonusConfigMapper mapper;

    @AutoFill
    public boolean insert(BonusConfig bonusConfig) {
        return super.save(bonusConfig);
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(BonusConfig bonusConfig){
        return super.updateById(bonusConfig);
    }

    public BonusConfig selectByPoolOrProject(Long groupId, Long projectId, Long bonusPoolId) {
        return mapper.selectByPoolOrProject(groupId, projectId, bonusPoolId);
    }
}
