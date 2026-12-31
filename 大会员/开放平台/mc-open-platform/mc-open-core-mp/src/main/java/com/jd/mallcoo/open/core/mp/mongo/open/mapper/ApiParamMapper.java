package com.jd.mallcoo.open.core.mp.mongo.open.mapper;

import com.jd.mallcoo.open.contract.mpapi.pojo.Param;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiParam;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface ApiParamMapper {

    ApiParamMapper INSTANCE = getMapper(ApiParamMapper.class);

    ApiParam toApiParam(Param param);

    List<Param> toParamList(List<ApiParam> apiParamList);

    Param toParam(ApiParam param);
}
