package com.jd.mallcoo.open.core.mongo.open.mapper;

import com.jd.mallcoo.open.contract.mpapi.pojo.Param;
import com.jd.mallcoo.open.contract.openapi.pojo.ApiParamSim;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiParam;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface ApiParamMapper {

    ApiParamMapper INSTANCE = getMapper(ApiParamMapper.class);

    ApiParamSim toApiParamSim(ApiParam apiParam);

    List<ApiParamSim> toApiParamSimList(List<Param> apiParam);

}
