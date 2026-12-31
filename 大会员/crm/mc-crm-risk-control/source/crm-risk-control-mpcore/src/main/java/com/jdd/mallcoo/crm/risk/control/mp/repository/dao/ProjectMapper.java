package com.jdd.mallcoo.crm.risk.control.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jdd.mallcoo.crm.risk.control.entity.Project;
import com.jdd.mallcoo.crm.risk.control.mp.domain.ProjectSimple;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
public interface ProjectMapper extends BaseMapper<Project> {
    Long selectBonusPoolIdByProjectId(@Param("id") Long id);

    /**
     * 通过项目id集合查询项目名称
     *
     * @param projectIds 项目id集合
     * @return
     */
    List<ProjectSimple> selectProjectNamesById(@Param("projectIds") List<Long> projectIds);
}
