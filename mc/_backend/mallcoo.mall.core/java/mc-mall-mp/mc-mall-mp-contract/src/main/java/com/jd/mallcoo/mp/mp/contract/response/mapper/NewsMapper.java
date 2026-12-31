package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.mp.contract.response.mall.NewsDto;
import com.jd.mallcoo.mp.pojo.entity.index.News;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * News 实体转 DTO Mapper
 */
@Mapper
public interface NewsMapper {

    NewsMapper INSTANCE = Mappers.getMapper(NewsMapper.class);

    NewsDto toDto(News news);

    List<NewsDto> toDtoList(List<News> newsList);
}