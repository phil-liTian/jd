package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.GradeRecordSimplePageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.GradeRecordSimpleDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.GradeRecordSimple;
import com.jd.mallcoo.crm.mp.domain.GradeRecordSimplePageQueryParam;
import com.jd.mallcoo.crm.mp.es.entity.ESGradeRecord;
import com.jd.mallcoo.crm.mp.export.GradeRecordGroupExport;
import com.jd.mallcoo.crm.mp.export.GradeRecordProjectExport;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-14
 */
@Mapper
public interface GradeRecordMapping {
    GradeRecordMapping INSTANCE = Mappers.getMapper(GradeRecordMapping.class);

    GradeRecordSimplePageQueryParam toParam(GradeRecordSimplePageQueryRequest request);

    Page<GradeRecordSimpleDTO> toPageDTO(Page<GradeRecordSimple> data);

    GradeRecordSimpleDTO toDTO(GradeRecordSimple simple);

    GradeRecordProjectExport toProject(GradeRecordGroupExport p);

    List<GradeRecordProjectExport> toProjectList(List<GradeRecordGroupExport> list);

    GradeRecordSimple toGradeRecordSimple(ESGradeRecord item);
}