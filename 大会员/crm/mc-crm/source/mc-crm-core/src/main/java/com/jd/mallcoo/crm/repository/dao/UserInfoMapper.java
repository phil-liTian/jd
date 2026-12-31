package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.UserInfo;
import org.apache.ibatis.annotations.Param;

import java.util.Map;

public interface UserInfoMapper extends BaseMapper<UserInfo> {

    /**
     * @param userId
     * @param groupId
     * @return
     */
    int deleteUserInfo(@Param("userId") long userId, @Param("groupId") Long groupId);

    /**
     * 动态更新
     *
     * @param map
     * @return
     */
    int updateByPrimaryKeySelective(Map<String, Object> map);

    int updateUserInfo(UserInfo entity);

}
