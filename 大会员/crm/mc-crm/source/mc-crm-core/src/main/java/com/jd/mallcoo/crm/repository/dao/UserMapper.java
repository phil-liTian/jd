package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.domain.UserProjectEntity;
import com.jd.mallcoo.crm.pojo.User;
import org.apache.ibatis.annotations.Param;

import java.util.List;

public interface UserMapper extends BaseMapper<User> {
    /**
     * selectByIdAndGroupId
     *
     * @param id
     * @param groupId
     * @return
     */
    User selectByIdAndGroupId(@Param("id") long id, @Param("groupId") Long groupId);

    /**
     * 逻辑删除
     *
     * @param userId
     * @return
     */
    int deleteUser(@Param("userId") long userId);

    /**
     * deleteUserAndClearMobile
     *
     * @param userId
     * @return
     */
    int deleteUserAndClearMobile(@Param("userId") long userId);

    int deleteUserAndMd5Mobile(@Param("userId") long userId, @Param("md5Mobile") String md5Mobile);

    /**
     * updateMobile
     *
     * @param userId
     * @param mobile
     * @return
     */
    int updateMobile(@Param("userId") long userId, @Param("mobile") String mobile);

    /**
     * 用户表和项目表联查，查出会员对应的会员池ID和积分池ID
     *
     * @param lastExecId
     * @param bonusPoolId
     * @return
     */
    List<UserProjectEntity> getUserProjectJoin(@Param("lastExecId") long lastExecId, @Param("maxId") long maxId, @Param("bonusPoolId") long bonusPoolId);
    /**
     * 用户表和项目表联查，查出会员对应的会员池ID和积分池ID(积分值大于0)
     * @param lastExecId
     * @param bonusPoolId
     * @return
     */
    List<UserProjectEntity>  getUserProjectJoinBonusgt0(@Param("lastExecId") long lastExecId, @Param("maxId") long maxId, @Param("bonusPoolId") long bonusPoolId);

    Long selectGroupIdMinId(@Param("groupId") Long groupId);

    Long selectGroupIdMaxId(@Param("groupId") Long groupId);
    Long selectMinId();
    Long selectMaxId();

}
