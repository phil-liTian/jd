package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.BonusRuleSettingMapper;
import com.jd.mallcoo.crm.pojo.BonusRuleSetting;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

/**
 * 消费积分全局配置仓储
 *
 * @author gelian
 * @date 2020/9/16 16:36
 */
@Repository
public class BonusRuleSettingRepository extends ServiceImpl<BonusRuleSettingMapper, BonusRuleSetting> {

    @Resource
    private BonusRuleSettingMapper mapper;

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(BonusRuleSetting bonusRuleSetting) {
        return super.save(bonusRuleSetting);
    }

    /**
     * 根据主键修改全局配置
     *
     * @param ruleSetting 全局配置实体
     * @return
     */
    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(BonusRuleSetting ruleSetting) {
        return super.updateById(ruleSetting);
    }

    public BonusRuleSetting selectByProject(Long groupId, Long projectId) {
        return mapper.selectByProject(groupId, projectId);
    }

    public boolean updateInfo(BonusRuleSetting ruleSetting) {
        return false;
    }
}
