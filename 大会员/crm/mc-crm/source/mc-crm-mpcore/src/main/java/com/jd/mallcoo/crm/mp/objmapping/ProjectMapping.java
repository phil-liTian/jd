package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.mp.contract.request.GetMallListByQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.ProjectInsertRequest;
import com.jd.mallcoo.crm.mp.contract.request.ProjectPageQueryRequest;
import com.jd.mallcoo.crm.mp.contract.request.ProjectUpdateRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.ProjectBaseDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.ProjectSimpleDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.ProjectWrapperDTO;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.pojo.Project;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-26
 */
@Mapper
public interface ProjectMapping {

    ProjectMapping INSTANCE = Mappers.getMapper(ProjectMapping.class);

    ProjectBaseDTO toDTO(ProjectBase projectBase);

    List<ProjectBaseDTO> toDTO(List<ProjectBase> list);

    ProjectInsertParam toInsertParam(ProjectInsertRequest request);

    ProjectSimplePageParam toPageParam(ProjectPageQueryRequest request);

    Page<ProjectSimpleDTO> toPageResponse(Page<ProjectSimple> data);

    ProjectWrapper toWrapper(Project project);

    ProjectWrapperDTO toWrapperResponse(ProjectWrapper projectWrapper);

    ProjectUpdateParam toParam(ProjectUpdateRequest request);

    Project toProject(ProjectUpdateParam param);

    Project toProject(ProjectInsertParam param);

    GetMallListByQueryParam toListQueryParam(GetMallListByQueryRequest request);
}
