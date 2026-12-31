package com.jdd.mallcoo.crm.risk.control.mp.service;

import com.jdd.mallcoo.crm.risk.control.mp.domain.ProjectSimple;
import com.jdd.mallcoo.crm.risk.control.mp.objmapping.ProjectMapping;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.ProjectDataService;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.ProjectSimpleDTO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-16
 */
@Service
public class ProjectService {

    @Autowired
    private ProjectDataService projectDataService;

    /**
     * 查询集团下的项目列表
     *
     * @param groupId 集团id
     * @return
     */
    public List<ProjectSimpleDTO> getSimpleProjects(Long groupId){
        List<ProjectSimple> projects = projectDataService.getSimpleProjects(groupId);
        return ProjectMapping.INSTANCE.toDTOList(projects);
    }
}
