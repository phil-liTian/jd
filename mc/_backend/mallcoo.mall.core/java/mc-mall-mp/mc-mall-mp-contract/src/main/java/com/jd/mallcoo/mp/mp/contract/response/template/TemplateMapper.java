package com.jd.mallcoo.mp.mp.contract.response.template;

import com.jd.mallcoo.mp.mp.contract.response.template.TemplateDto;
import com.jd.mallcoo.mp.pojo.entity.other.Template;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Named;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * Template 实体转 TemplateDto Mapper
 * 使用 MapStruct 进行对象映射
 */
@Mapper
public interface TemplateMapper {

    TemplateMapper INSTANCE = Mappers.getMapper(TemplateMapper.class);

    /**
     * Template Entity 转 TemplateDto
     */
    @Mapping(target = "statusName", source = "status", qualifiedByName = "statusToName")
    TemplateDto toDto(Template template);

    /**
     * 批量转换 Template 列表到 TemplateDto 列表
     */
    List<TemplateDto> toDtoList(List<Template> templateList);

    // ==================== 转换方法 ====================

    @Named("statusToName")
    default String statusToName(Integer status) {
        if (status == null) {
            return "未知";
        }
        switch (status) {
            case 1:
                return "启用";
            case 2:
                return "禁用";
            default:
                return "未知";
        }
    }
}
