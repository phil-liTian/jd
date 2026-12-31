package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.BonusClearRuleWrapper;
import com.jd.mallcoo.crm.mp.domain.UpdateBonusClearUpVersionParam;
import com.jd.mallcoo.crm.mp.repository.dao.BonusClearRuleMapper;
import com.jd.mallcoo.crm.pojo.BonusClearRule;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-28
 */
@Repository
public class BonusClearRuleRepository extends ServiceImpl<BonusClearRuleMapper, BonusClearRule> {

    @Resource
    private BonusClearRuleMapper mapper;

    @AutoFill
    public boolean insert(BonusClearRule bonusClearRule) {
        return super.save(bonusClearRule);
    }


    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateUpVersion(UpdateBonusClearUpVersionParam updateParam) {
        return mapper.updateUpVersion(updateParam) == 1;
    }

    public List<BonusClearRuleWrapper> selectListBybusinessPoolId(Long groupId, Long projectId, Long bonusPoolId) {
        return mapper.selectListBybusinessPoolId(groupId, projectId, bonusPoolId);
    }

    public BonusClearRule selectById(Long id) {
        return mapper.selectById(id);
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(BonusClearRule entity) {
        return super.updateById(entity);
    }
}
