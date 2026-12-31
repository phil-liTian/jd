package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.common.utils.BooleanIntegerMapper;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.BonusClearRuleDTO;
import com.jd.mallcoo.crm.mp.domain.BonusClearRuleWrapper;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * 积分清零规则表对象
 *
 * @author gelian
 * @date 2020/9/2 10:55
 */
@Mapper(uses = BooleanIntegerMapper.class)
public interface BonusClearRuleMapping {
    BonusClearRuleMapping INSTANCE = Mappers.getMapper(BonusClearRuleMapping.class);

    List<BonusClearRuleDTO> toSimpleDTOList(List<BonusClearRuleWrapper> list);
}
