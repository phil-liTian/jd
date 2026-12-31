package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusActionDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-21
 */
@Mapper
public interface EnumMapping {

    EnumMapping INSTANCE = Mappers.getMapper(EnumMapping.class);

    List<BonusActionDTO> toBonusActionDTO(List<BonusActionEnum> bonusActionEnums);
}
