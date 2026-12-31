package com.jd.mallcoo.open.core.mongo.open.mapper;

import com.jd.mallcoo.open.contract.service.dto.OpenUserDTO;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.OpenUser;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface OAuthMapper {

    OAuthMapper INSTANCE = getMapper(OAuthMapper.class);

    OpenUserDTO toOpenUserDTO(OpenUser openUser);

    List<OpenUserDTO> toOpenUserDTO(List<OpenUser> openUser);
}
