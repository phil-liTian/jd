package com.jd.mallcoo.data.exportservice.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.domain.ProjectBase;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.data.exportservice.repository.dao.ProjectExportMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-08
 */
@Repository
public class ProjectExportRepository extends ServiceImpl<ProjectExportMapper, Project> {

    @Resource
    private ProjectExportMapper mapper;

    /**
     * 通过项目id集合查询项目名称
     *
     * @param projectIds 项目id集合
     * @return
     */
    public List<ProjectBase> selectProjectNamesById(List<Long> projectIds) {
        return mapper.selectProjectNamesById(projectIds);
    }

    public List<Project> selectListByGroupId(Long groupId) {
        return mapper.selectListByGroupId(groupId);
    }
}
