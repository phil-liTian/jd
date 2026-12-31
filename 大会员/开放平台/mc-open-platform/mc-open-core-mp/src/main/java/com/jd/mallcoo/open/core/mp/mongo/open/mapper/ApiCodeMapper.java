package com.jd.mallcoo.open.core.mp.mongo.open.mapper;

import com.jd.mallcoo.open.contract.mpapi.pojo.ReturnCode;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiCode;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface ApiCodeMapper {

    ApiCodeMapper INSTANCE = getMapper(ApiCodeMapper.class);

    List<ApiCode> toApiCodeList(List<ReturnCode> returnCodeList);

    List<ReturnCode> toReturnCodeList(List<ApiCode> apiCodeList);
}
