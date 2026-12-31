package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.OpenConfig;
import org.apache.ibatis.annotations.Param;

public interface OpenConfigMapper extends BaseMapper<OpenConfig> {

    OpenConfig selectByGroupIdAndProjectId(@Param("groupId") Long groupId, @Param("projectId") Long projectId);

}
