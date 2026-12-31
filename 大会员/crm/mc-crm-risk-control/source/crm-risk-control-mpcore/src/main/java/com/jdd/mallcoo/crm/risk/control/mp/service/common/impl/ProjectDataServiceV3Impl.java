package com.jdd.mallcoo.crm.risk.control.mp.service.common.impl;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.crm.risk.control.entity.Project;
import com.jdd.mallcoo.crm.risk.control.mp.client.CrmV3Api;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3.ProjectInfoVO;
import com.jdd.mallcoo.crm.risk.control.mp.client.vo.v3.ProjectVO;
import com.jdd.mallcoo.crm.risk.control.mp.domain.ProjectSimple;
import com.jdd.mallcoo.crm.risk.control.mp.objmapping.ProjectMapping;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.ProjectDataService;
import com.jdd.mallcoo.risk.control.common.utils.ResultVOUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-10
 */
public class ProjectDataServiceV3Impl implements ProjectDataService {

    @Autowired
    private CrmV3Api crmV3Api;

    @Override
    public List<ProjectSimple> getSimpleProjects(Long groupId) {
        ResultVO<BizResult<List<ProjectVO>>> resultVO = crmV3Api.getProjectsByGroupId(groupId);

        ResultVOUtil.checkResultVOT(resultVO);

        return ProjectMapping.INSTANCE.toProjectSimpleList(resultVO.data.data);
    }

    @Override
    public Project getById(Long projectId) {
        ResultVO<BizResult<ProjectInfoVO>> resultVO = crmV3Api.getProject(projectId);

        ResultVOUtil.checkResultVOT(resultVO);

        return ProjectMapping.INSTANCE.toProject(resultVO.data.data);
    }
}
