package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.mp.contract.response.mall.MallLabelDto;
import com.jd.mallcoo.mp.pojo.entity.MallLable;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * MallLable 实体转 DTO Mapper
 */
@Mapper
public interface MallLableMapper {

    MallLableMapper INSTANCE = Mappers.getMapper(MallLableMapper.class);

    MallLabelDto toDto(MallLable mallLable);

    List<MallLabelDto> toDtoList(List<MallLable> mallLableList);
}