package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.response.dto.RegionSimpleDTO;
import com.jd.mallcoo.crm.mp.domain.RegionSimple;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-03
 */
@Mapper
public interface RegionMapping {

    RegionMapping INSTANCE = Mappers.getMapper(RegionMapping.class);

    //RegionSimpleDTO toDTO(RegionSimple simple);
    List<RegionSimpleDTO> toDTO(List<RegionSimple> simples);
}
