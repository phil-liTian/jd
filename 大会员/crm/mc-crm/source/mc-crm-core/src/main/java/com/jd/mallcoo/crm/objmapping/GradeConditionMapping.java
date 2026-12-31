package com.jd.mallcoo.crm.objmapping;

import com.jd.mallcoo.crm.domain.GradeConditionDeEntity;
import com.jd.mallcoo.crm.domain.GradeConditionUPEntity;
import com.jd.mallcoo.crm.pojo.GradeCondition;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * 升降级规则条件对象转换
 */
@Mapper
public interface GradeConditionMapping {

    GradeConditionMapping INSTANCE = Mappers.getMapper(GradeConditionMapping.class);

    ///**
    // * 转换为dto对象
    // * @param source
    // * @return
    // */
    //GradeConditionDTO toDTO(GradeCondition source);
    //
    ///**
    // * 转换为dto对象List
    // * @param sourceList
    // * @return
    // */
    //List<GradeConditionDTO> toDTO(List<GradeCondition> sourceList);

    GradeConditionUPEntity toGradeConditionUPEntity (GradeCondition source);

    GradeConditionDeEntity toGradeConditionDeEntity(GradeCondition source);

}
