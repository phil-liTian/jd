package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.UserDataWrapper;
import com.jd.mallcoo.crm.mp.domain.UserWrapperPageParam;
import com.jd.mallcoo.crm.pojo.User;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-28
 */
public interface UserMapper extends BaseMapper<User> {
    /**
     * 查询用户列表
     *
     * @param param 查询参数
     * @return
     */
    List<UserDataWrapper> selectWrapperUsers(UserWrapperPageParam param);

    /**
     * 查询用户数量
     *
     * @param param 查询参数
     * @return
     */
    long countWrapperUsers(UserWrapperPageParam param);

    /**
     * 通过手机号查询用户
     *
     * @param mobile 手机号
     * @return
     */
    User selectUserByMobile(@Param("mobile") String mobile);

    /**
     * 查询集团下手机号对应的用户
     *
     * @param groupId 集团id
     * @param mobile  手机号
     * @return
     */
    User selectByGroupIdMobile(@Param("groupId") Long groupId, @Param("mobile") String mobile);
}
