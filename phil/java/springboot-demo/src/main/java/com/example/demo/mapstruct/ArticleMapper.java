package com.example.demo.mapstruct;

import com.example.demo.dto.ArticleDTO;
import com.example.demo.entity.Article;
import com.example.demo.vo.ArticleVO;
import org.mapstruct.Mapper;

import java.util.List;

@Mapper(componentModel = "spring")
public interface ArticleMapper {

    ArticleVO toVO(Article article);

    Article toEntity(ArticleDTO dto);

    List<ArticleVO> toVOList(List<Article> articles);
}
