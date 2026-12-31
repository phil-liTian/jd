package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.common.utils.BooleanIntegerMapper;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool.BonusClearRemindDTO;
import com.jd.mallcoo.crm.pojo.BonusClearRemindInform;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * 积分清零提醒通知Mapping
 *
 * @author gelian
 * @date 2020/9/4 15:58
 */
@Mapper(uses = BooleanIntegerMapper.class)
public interface BonusClearRemindInformMapping {
    BonusClearRemindInformMapping INSTANCE = Mappers.getMapper(BonusClearRemindInformMapping.class);

    BonusClearRemindDTO toDTO(BonusClearRemindInform entity);
}
