package com.jdd.mallcoo.crm.risk.control.mp.objmapping;

import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3.UserSimpleVO;
import com.jdd.mallcoo.crm.risk.control.mp.domain.UserSimple;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.UserSimple2DTO;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-03
 */
@Mapper
public interface UserMapping {
    UserMapping INSTANCE = Mappers.getMapper(UserMapping.class);

    UserSimple toUserSimple(UserSimpleVO data);

    List<UserSimple> toUserSimpleList(List<UserSimpleVO> data);

    UserSimple2DTO toDTO(UserSimple userSimple);
}
