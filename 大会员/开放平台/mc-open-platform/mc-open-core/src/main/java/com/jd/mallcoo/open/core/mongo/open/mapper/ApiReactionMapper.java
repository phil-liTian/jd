package com.jd.mallcoo.open.core.mongo.open.mapper;

import com.jd.mallcoo.open.contract.openapi.res.entity.ApiReactionDTO;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiReaction;
import org.mapstruct.Mapper;

import static org.mapstruct.factory.Mappers.getMapper;

/**
 * @author zhangzhiheng19
 */
@Mapper
public interface ApiReactionMapper {

    ApiReactionMapper INSTANCE = getMapper(ApiReactionMapper.class);

    ApiReactionDTO toApiReactionDTO(ApiReaction apiReaction);
}
