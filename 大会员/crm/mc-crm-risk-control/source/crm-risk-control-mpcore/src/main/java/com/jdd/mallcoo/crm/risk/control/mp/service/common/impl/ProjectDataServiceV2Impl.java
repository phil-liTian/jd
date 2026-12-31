package com.jdd.mallcoo.crm.risk.control.mp.service.common.impl;

import com.jdd.mallcoo.crm.risk.control.entity.Project;
import com.jdd.mallcoo.crm.risk.control.mp.client.CrmV2Api;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.ProjectExVO;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.ProjectInfo2Request;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.ProjectInfo2VO;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2.ProjectQueryRequest;
import com.jdd.mallcoo.crm.risk.control.mp.domain.ProjectSimple;
import com.jdd.mallcoo.crm.risk.control.mp.objmapping.ProjectMapping;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.ProjectDataService;
import com.jdd.mallcoo.risk.control.common.utils.CrmV2ResultUtil;
import com.jdd.mallcoo.risk.control.common.vo.CrmV2Result;
import org.springframework.beans.factory.annotation.Autowired;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-10
 */
public class ProjectDataServiceV2Impl implements ProjectDataService {

    @Autowired
    private CrmV2Api crmV2Api;

    @Override
    public List<ProjectSimple> getSimpleProjects(Long groupId) {
        ProjectInfo2Request request = new ProjectInfo2Request();
        request.setSubGroupId(groupId);

        CrmV2Result<List<ProjectInfo2VO>> resultVO = crmV2Api.getProjectList(request);

        CrmV2ResultUtil.checkResultVOT(resultVO);

        List<ProjectSimple> list = ProjectMapping.INSTANCE.toProjectSimpleList2(resultVO.getData());
        return list;
    }

    @Override
    public Project getById(Long projectId) {
        ProjectQueryRequest request = new ProjectQueryRequest();
        request.setProjectId(projectId);
        CrmV2Result<ProjectExVO> resultVO = crmV2Api.getProject(request);

        CrmV2ResultUtil.checkResultVOT(resultVO);
        ProjectExVO data = resultVO.getData();

        Project project = new Project();
        project.setId(data.getId());
        project.setGroupId(data.getGroupId());
        project.setPjName(data.getName());

        return project;
    }
}
