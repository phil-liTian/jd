package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.common.utils.BooleanIntegerMapper;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.BonusLimitDTO;
import com.jd.mallcoo.crm.pojo.BonusLimit;
import com.jd.mallcoo.crm.pojo.BonusLimitShop;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author gelian
 * @date 2020/9/7 11:26
 */
@Mapper(uses = BooleanIntegerMapper.class)
public interface BonusLimitMapping {
    BonusLimitMapping INSTANCE = Mappers.getMapper(BonusLimitMapping.class);

    List<BonusLimitDTO> toDTOs(List<BonusLimit> entitys);

    BonusLimitDTO toShopDTO(BonusLimitShop bonusLimitShopEntity);
}
