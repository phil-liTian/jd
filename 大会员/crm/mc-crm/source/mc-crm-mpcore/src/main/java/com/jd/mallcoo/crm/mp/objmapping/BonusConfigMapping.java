package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.common.utils.BooleanIntegerMapper;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.BonusConfigDTO;
import com.jd.mallcoo.crm.pojo.BonusConfig;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * 消费积分规则配置
 *
 * @author gelian
 * @date 2020/9/4 10:21
 */
@Mapper(uses = BooleanIntegerMapper.class)
public interface BonusConfigMapping {
    BonusConfigMapping INSTANCE = Mappers.getMapper(BonusConfigMapping.class);

    BonusConfigDTO toDTO(BonusConfig entity);
}
