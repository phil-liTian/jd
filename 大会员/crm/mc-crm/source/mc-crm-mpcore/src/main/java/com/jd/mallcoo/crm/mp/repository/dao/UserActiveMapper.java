package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.UserActiveWrapper;
import com.jd.mallcoo.crm.pojo.UserActive;
import org.apache.ibatis.annotations.Param;

import javax.validation.constraints.NotNull;
import java.util.List;

public interface UserActiveMapper extends BaseMapper<UserActive> {
    /**
     * 查询用户激活项目列表
     *
     * @param userId 用户id
     * @return
     */
    List<UserActiveWrapper> selectWrapperByUserId(@NotNull @Param("userId") Long userId);

    /**
     * 查询用户的项目激活记录
     *
     * @param userId    用户id
     * @param groupId   集团id
     * @param projectId 项目id
     * @return
     */
    UserActive selectOneByUserGroupProject(@Param("userId") Long userId, @Param("groupId") Long groupId, @Param("projectId") Long projectId);
}