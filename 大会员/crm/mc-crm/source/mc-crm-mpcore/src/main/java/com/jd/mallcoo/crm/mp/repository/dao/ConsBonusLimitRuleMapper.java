package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ConsBonusLimitRulePageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ConsBonusLimitRuleWrapper;
import com.jd.mallcoo.crm.pojo.BonusRule;
import com.jd.mallcoo.crm.pojo.ConsBonusLimitRule;
import org.apache.ibatis.annotations.Param;

import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * <p>
 * 消费积分上限规则表 Mapper 接口
 * </p>
 *
 * @author zzp
 * @since 2024-05-09
 */
public interface ConsBonusLimitRuleMapper extends BaseMapper<ConsBonusLimitRule> {
    long selectWrapperCount(ConsBonusLimitRulePageQueryParam request);

    List<ConsBonusLimitRuleWrapper> selectWrapperList(ConsBonusLimitRulePageQueryParam request);


}
