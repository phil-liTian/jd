package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.response.dto.UserActiveWrapperDTO;
import com.jd.mallcoo.crm.mp.domain.UserActiveWrapper;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
@Mapper
public interface UserActiveMapping {

    UserActiveMapping INSTANCE = Mappers.getMapper(UserActiveMapping.class);

    UserActiveWrapperDTO toDTO(UserActiveWrapper wrapper);

    List<UserActiveWrapperDTO> toDTO(List<UserActiveWrapper> wrappers);
}
