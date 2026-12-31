package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.UserSnsInfo;
import org.apache.ibatis.annotations.Param;

import java.util.Map;

public interface UserSnsInfoMapper extends BaseMapper<UserSnsInfo> {
    /**
     *
     * @param projectId
     * @param userId
     * @param status
     * @return
     */
    int updateStatus(@Param("projectId") Long projectId, @Param("userId") Long userId, @Param("status") Integer status);
}