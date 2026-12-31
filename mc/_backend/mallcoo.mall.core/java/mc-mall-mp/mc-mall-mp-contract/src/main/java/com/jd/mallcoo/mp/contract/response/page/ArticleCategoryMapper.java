package com.jd.mallcoo.mp.contract.response.page;

import com.jd.mallcoo.mp.mp.contract.dto.page.ArticleCategoryDTO;
import com.jd.mallcoo.mp.pojo.entity.content.ArticleCategory;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * ArticleCategory 实体转 ArticleCategoryDto Mapper
 */
@Mapper
public interface ArticleCategoryMapper {

    ArticleCategoryMapper INSTANCE = Mappers.getMapper(ArticleCategoryMapper.class);

    ArticleCategoryDTO toDto(ArticleCategory category);

    List<ArticleCategoryDTO> toDtoList(List<ArticleCategory> categories);
}
