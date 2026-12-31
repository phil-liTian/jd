package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.SmsSenderConfig;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * @author zzc
 */
public interface SmsSenderConfigMapper extends BaseMapper<SmsSenderConfig> {

    List<SmsSenderConfig> getByGroupId(@Param("groupId") Long groupId);

    SmsSenderConfig getSmsSenderConfig(@Param("groupId") Long groupId, @Param("projectId") Long projectId);
}
