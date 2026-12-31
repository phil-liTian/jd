package com.jdd.mallcoo.crm.risk.control.mp.service.common;

import com.jdd.mallcoo.crm.risk.control.entity.Project;
import com.jdd.mallcoo.crm.risk.control.mp.domain.ProjectSimple;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-10
 */
public interface ProjectDataService {
    /**
     * 查询集团下的项目列表
     *
     * @param groupId 集团id
     * @return
     */
    List<ProjectSimple> getSimpleProjects(Long groupId);

    /**
     * 查询项目
     *
     * @param projectId 项目id
     * @return
     */
    Project getById(Long projectId);
}
