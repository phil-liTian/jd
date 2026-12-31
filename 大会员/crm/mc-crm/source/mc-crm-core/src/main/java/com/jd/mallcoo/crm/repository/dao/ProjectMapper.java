package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.contract.response.dto.GroupProjectDTO;
import com.jd.mallcoo.crm.domain.GetMallListByQueryParam;
import com.jd.mallcoo.crm.pojo.Project;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
public interface ProjectMapper extends BaseMapper<Project> {
    /**
     * 有两个项目的集团
     *
     * @return
     */
    List<Long> getGroupIds();


    List<Project> getSingleProjectList();

    List<GroupProjectDTO> getMallListByQuery(GetMallListByQueryParam request);

    Long getMallCountByQuery(GetMallListByQueryParam request);
}
