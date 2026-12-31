package com.jd.mallcoo.open.core.mp.mongo.open.mapper;

import com.jd.mallcoo.open.contract.mpapi.dto.ApiLogListDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiReactionLogListDTO;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiReactionLog;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.ApiLog;
import org.mapstruct.Mapper;

import static org.mapstruct.factory.Mappers.getMapper;

/**
 * @author zhangzhiheng19
 */
@Mapper
public interface ApiLogMapper {

    ApiLogMapper INSTANCE = getMapper(ApiLogMapper.class);

    Pager<ApiLogListDTO> toApiLogListDTO(Pager<ApiLog> pager);

    Pager<ApiReactionLogListDTO> toApiReactionLogListDTO(Pager<ApiReactionLog> pager);

    ApiReactionLogListDTO toApiReactionLogListDTO(ApiReactionLog apiReactionLog);
}
