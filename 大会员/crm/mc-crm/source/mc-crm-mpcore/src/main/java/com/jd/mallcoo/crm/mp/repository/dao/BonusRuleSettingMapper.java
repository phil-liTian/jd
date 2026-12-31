package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.BonusRuleSetting;
import org.apache.ibatis.annotations.Param;
import org.springframework.stereotype.Repository;

/**
 * @author gelian
 * @date 2020/9/16 16:19
 */
public interface BonusRuleSettingMapper extends BaseMapper<BonusRuleSetting> {

    BonusRuleSetting selectByProject(@Param("groupId") Long groupId,@Param("projectId") Long projectId);
}
