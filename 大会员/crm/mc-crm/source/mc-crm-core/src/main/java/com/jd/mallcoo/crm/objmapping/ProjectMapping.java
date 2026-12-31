package com.jd.mallcoo.crm.objmapping;

import com.jd.mallcoo.crm.contract.request.GetMallListByQueryRequest;
import com.jd.mallcoo.crm.contract.response.dto.ProjectDTO;
import com.jd.mallcoo.crm.contract.response.dto.ResProjectDTO;
import com.jd.mallcoo.crm.domain.GetMallListByQueryParam;
import com.jd.mallcoo.crm.pojo.Project;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author zzc
 * 项目对象转换
 */
@Mapper
public interface ProjectMapping {
    ProjectMapping INSTANCE = Mappers.getMapper(ProjectMapping.class);

    @Mapping(target = "projectId", source = "id")
    ProjectDTO toDTO(Project entity);


    List<ProjectDTO> toDTO(List<Project> list);

    @Mapping(target = "projectId", source = "id")
    ResProjectDTO toResDTO(Project entity);


    List<ResProjectDTO> toResDTO(List<Project> list);

    GetMallListByQueryParam toListQueryParam(GetMallListByQueryRequest request);
}
