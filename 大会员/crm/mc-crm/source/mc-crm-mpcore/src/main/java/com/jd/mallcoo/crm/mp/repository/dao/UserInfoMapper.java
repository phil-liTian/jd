package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.UserInfo;
import org.apache.ibatis.annotations.Param;

import javax.validation.constraints.NotNull;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
public interface UserInfoMapper extends BaseMapper<UserInfo> {

    /**
     * 查询用户信息
     *
     * @param userId 用户id
     * @return
     */
    UserInfo getUserInfoByUserId(@Param("userId") @NotNull Long userId);

    /**
     * 通过集团id和手机号查询用户资料
     *
     * @param groupId 集团id
     * @param mobile  手机号
     * @return
     */
    UserInfo selectByMobile(@Param("groupId") Long groupId, @Param("mobile") String mobile);
}
