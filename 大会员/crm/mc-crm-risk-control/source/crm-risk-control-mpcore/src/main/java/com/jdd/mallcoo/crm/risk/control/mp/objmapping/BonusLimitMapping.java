package com.jdd.mallcoo.crm.risk.control.mp.objmapping;

import com.jdd.mallcoo.crm.risk.control.entity.BonusLimit;
import com.jdd.mallcoo.crm.risk.control.entity.BonusLimitShop;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.BonusLimitDTO;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-08
 */
@Mapper
public interface BonusLimitMapping {
    BonusLimitMapping INSTANCE = Mappers.getMapper(BonusLimitMapping.class);

    List<BonusLimitDTO> toBonusLimitDTOs(List<BonusLimit> bonusLimits);

    BonusLimitDTO toBonusLimitShopDTO(BonusLimitShop bonusLimitShop);
}
