package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.response.dto.OrganizeProjectSettingDTO;
import com.jd.mallcoo.crm.mp.domain.OrganizeProjectSetting;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-08
 */
@Mapper
public interface SettingMapping {
    SettingMapping INSTANCE = Mappers.getMapper(SettingMapping.class);

    OrganizeProjectSettingDTO toDTO(OrganizeProjectSetting setting);
}
