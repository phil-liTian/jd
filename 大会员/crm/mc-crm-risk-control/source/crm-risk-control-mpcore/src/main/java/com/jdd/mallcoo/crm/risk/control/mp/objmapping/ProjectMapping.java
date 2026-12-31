package com.jdd.mallcoo.crm.risk.control.mp.objmapping;

import com.jdd.mallcoo.crm.risk.control.entity.Project;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.ProjectInfo2VO;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3.ProjectInfoVO;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3.ProjectVO;
import com.jdd.mallcoo.crm.risk.control.mp.domain.ProjectSimple;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.ProjectSimpleDTO;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-10
 */
@Mapper
public interface ProjectMapping {

    ProjectMapping INSTANCE = Mappers.getMapper(ProjectMapping.class);

    default ProjectSimple toProjectSimple(ProjectVO data) {
        if (data == null) {
            return null;
        }

        ProjectSimple result = new ProjectSimple();
        result.setId(data.getProjectId());
        result.setProjectName(data.getPjName());

        return result;
    }

    List<ProjectSimpleDTO> toDTOList(List<ProjectSimple> projects);

    List<ProjectSimple> toProjectSimpleList(List<ProjectVO> data);

    Project toProject(ProjectInfoVO data);

    default ProjectSimple toProjectSimple2(ProjectInfo2VO data) {
        if (data == null) {
            return null;
        }

        ProjectSimple result = new ProjectSimple();
        result.setId(data.getId());
        result.setProjectName(data.getName());
        return result;
    }

    List<ProjectSimple> toProjectSimpleList2(List<ProjectInfo2VO> data);
}
