package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.GetGradeWhiteListPageRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.GradeWhiteExDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.GradeWhiteOpLogExDTO;
import com.jd.mallcoo.crm.mp.domain.GetGradeWhiteListPageParam;
import com.jd.mallcoo.crm.pojo.GradeWhiteList;
import com.jd.mallcoo.crm.pojo.GradeWhiteListOperationlog;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * @author yuanchengman
 * @date 2023-02-13
 */
@Mapper
public interface GradeWhiteMapping {
    GradeWhiteMapping INSTANCE = Mappers.getMapper(GradeWhiteMapping.class);

    GradeWhiteExDTO toExDTO(GradeWhiteList item);

    GradeWhiteOpLogExDTO toLogExDTO(GradeWhiteListOperationlog item);

    GetGradeWhiteListPageParam toPageParam(GetGradeWhiteListPageRequest request);
}
