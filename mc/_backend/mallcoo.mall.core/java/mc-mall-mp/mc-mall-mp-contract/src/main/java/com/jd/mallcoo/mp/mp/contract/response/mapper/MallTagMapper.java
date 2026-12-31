package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.mp.contract.response.mall.MallTagDto;
import com.jd.mallcoo.mp.pojo.entity.MallTag;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * 商场标签Mapper
 *
 * @author mallcoo
 */
@Mapper
public interface MallTagMapper {
    MallTagMapper INSTANCE = Mappers.getMapper(MallTagMapper.class);
    
    MallTagDto toDto(MallTag entity);
    
    List<MallTagDto> toDtoList(List<MallTag> entityList);
}