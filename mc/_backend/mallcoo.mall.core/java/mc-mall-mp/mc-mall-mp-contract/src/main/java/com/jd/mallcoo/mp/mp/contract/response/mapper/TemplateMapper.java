package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.mp.contract.response.mall.TemplateDto;
import com.jd.mallcoo.mp.pojo.entity.other.Template;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * Template 实体转 DTO Mapper
 */
@Mapper
public interface TemplateMapper {

    TemplateMapper INSTANCE = Mappers.getMapper(TemplateMapper.class);

    /**
     * Template Entity 转 TemplateDto
     */
    @Mapping(source = "templateID", target = "templateId")
    @Mapping(source = "title", target = "name")
    @Mapping(source = "tempContent", target = "content")
    TemplateDto toDto(Template template);

    /**
     * 批量转换 Template 列表到 TemplateDto 列表
     */
    List<TemplateDto> toDtoList(List<Template> templateList);
}