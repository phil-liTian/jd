package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.open.common.utils.IDHelper;
import com.jd.mallcoo.open.repository.open.ext.MpOpenUserRepository;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.MpOpenUser;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

/**
 * 后台用户授权
 *
 * @author zhangzhiheng19
 */
@Service
public class MpOpenUserService {

    @Autowired
    private MpOpenUserRepository mpOpenUserRepository;

    /**
     * 查询用户信息
     *
     * @param userId    用户ID
     * @param projectId 集团ID（项目ID）SP_Mall.ProjectConfig.ID
     * @param devId     开发者ID
     * @return
     */
    public MpOpenUser getByUserIdAndDevIdAndProjectId(Long userId, Long projectId, Long devId) {

        return mpOpenUserRepository.getByUserIdAndDevIdAndProjectId(userId, devId, projectId);
    }

    /**
     * 查询用户信息
     *
     * @param openUserId 用户在当前【开发者账号+项目（集团）】下的唯一标识(相当于用户ID)
     * @return
     */
    public MpOpenUser getByOpenUserId(String openUserId) {

        return mpOpenUserRepository.getByOpenUserId(openUserId);
    }

    /**
     * 新增用户
     *
     * @param mpOpenUser
     * @return
     */
    public MpOpenUser addMpOpenUser(MpOpenUser mpOpenUser) {

        String id = mpOpenUser.getUserId().toString() + mpOpenUser.getType().toString() + mpOpenUser.getProjectId().toString()
                + mpOpenUser.getDevId().toString();

        if (StringUtils.hasLength(mpOpenUser.getThirdPartySysTypeId())) {
            id = id + mpOpenUser.getThirdPartySysTypeId();
        }

        mpOpenUser.setId(id);
        mpOpenUser.setOpenUserId(IDHelper.getBy16());
        return mpOpenUserRepository.addMpOpenUser(mpOpenUser);
    }

}
