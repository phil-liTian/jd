package com.jdd.mallcoo.crm.risk.control.mp.objmapping;

import com.jdd.mallcoo.crm.risk.control.mp.domain.Menu;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.MenuDTO;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * @author yuanchengman
 * @date 2020-12-22
 */
@Mapper
public interface MenuMapping {
    MenuMapping INSTANCE = Mappers.getMapper(MenuMapping.class);

    MenuDTO toMenuDTOList(Menu menu);
}
