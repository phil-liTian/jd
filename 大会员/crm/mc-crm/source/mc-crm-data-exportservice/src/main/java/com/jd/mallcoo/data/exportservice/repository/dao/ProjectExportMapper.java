package com.jd.mallcoo.data.exportservice.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.contract.response.dto.GroupProjectDTO;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.pojo.Project;
import org.apache.ibatis.annotations.Param;

import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
public interface ProjectExportMapper extends BaseMapper<Project> {

    /**
     * 通过项目id集合查询项目名称
     *
     * @param projectIds 项目id集合
     * @return
     */
    List<ProjectBase> selectProjectNamesById(@Param("projectIds") List<Long> projectIds);

    List<Project> selectListByGroupId(@Param("groupId") Long groupId);
}
