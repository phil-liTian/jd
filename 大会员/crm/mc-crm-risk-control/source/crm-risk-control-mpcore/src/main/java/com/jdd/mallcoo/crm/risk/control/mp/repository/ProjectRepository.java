package com.jdd.mallcoo.crm.risk.control.mp.repository;

import cn.hutool.core.collection.CollUtil;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jdd.mallcoo.crm.risk.control.entity.Project;
import com.jdd.mallcoo.crm.risk.control.mp.domain.ProjectSimple;
import com.jdd.mallcoo.crm.risk.control.mp.repository.dao.ProjectMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-08
 */
@Repository
public class ProjectRepository extends ServiceImpl<ProjectMapper, Project> {

    @Autowired
    private ProjectMapper mapper;

    public Long selectBonusPoolIdByProjectId(Long projectId) {
        return mapper.selectBonusPoolIdByProjectId(projectId);
    }

    public Project selectById(Long projectId) {
        return mapper.selectById(projectId);
    }

    /**
     * 通过项目id集合查询项目名称
     *
     * @param projectIds 项目id集合
     * @return
     */
    public List<ProjectSimple> selectProjectNamesById(List<Long> projectIds) {
        if (CollUtil.isEmpty(projectIds)) {
            return new ArrayList<>();
        }
        return mapper.selectProjectNamesById(projectIds);
    }
}
