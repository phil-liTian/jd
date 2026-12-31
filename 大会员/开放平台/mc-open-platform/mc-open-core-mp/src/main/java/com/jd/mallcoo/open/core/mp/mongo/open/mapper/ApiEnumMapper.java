package com.jd.mallcoo.open.core.mp.mongo.open.mapper;

import com.jd.mallcoo.open.contract.mpapi.pojo.EnumData;
import com.jd.mallcoo.open.model.mongo.open.entity.ApiEnum;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface ApiEnumMapper {

    ApiEnumMapper INSTANCE = getMapper(ApiEnumMapper.class);

    List<ApiEnum> toApiEnumList(List<EnumData> enumDataList);

    List<EnumData> toEnumList(List<ApiEnum> apiEnumList);

}
