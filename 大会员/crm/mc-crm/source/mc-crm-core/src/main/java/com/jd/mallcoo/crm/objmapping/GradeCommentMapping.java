package com.jd.mallcoo.crm.objmapping;

import com.jd.mallcoo.crm.common.utils.BooleanIntegerMapper;
import com.jd.mallcoo.crm.contract.response.dto.GradeCommentConfigItemDTO;
import com.jd.mallcoo.crm.pojo.GradeCommentConfig;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;
import java.util.List;

/**
 * @author zzc
 * 升降级记录对象转换
 */
@Mapper(uses = BooleanIntegerMapper.class)
public interface GradeCommentMapping {

    GradeCommentMapping INSTANCE = Mappers.getMapper(GradeCommentMapping.class);

    List<GradeCommentConfigItemDTO> toDTOList(List<GradeCommentConfig> list);

    GradeCommentConfigItemDTO toDTO(GradeCommentConfig gradeRecord);
}
