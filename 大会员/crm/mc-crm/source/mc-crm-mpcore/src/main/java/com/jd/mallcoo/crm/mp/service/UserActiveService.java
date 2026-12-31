package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.domain.UserActiveWrapper;
import com.jd.mallcoo.crm.mp.repository.BonusRepository;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.crm.mp.repository.UserActiveRepository;
import com.jd.mallcoo.crm.pojo.Bonus;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.pojo.UserActive;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 用户激活项目服务
 *
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
@Service
public class UserActiveService {

    @Resource
    private UserActiveRepository userActiveRepository;

    @Resource
    private BonusRepository bonusRepository;

    @Resource
    private ProjectRepository projectRepository;

    /**
     * 查询用户激活项目列表
     *
     * @param userId 用户id
     * @return
     */
    public List<UserActiveWrapper> getUserActiveWrapper(@NotNull Long userId) {
        return userActiveRepository.selectWrapperByUserId(userId);
    }

    /**
     * 新增用户激活项目记录
     *
     * @param userId    用户id
     * @param groupId   集团id
     * @param projectId 项目id
     * @return
     */
    @Transactional(rollbackFor = RuntimeException.class)
    public boolean insert(Long userId, Long groupId, Long projectId) {
        Project project = projectRepository.selectById(projectId);
        if (project == null) {
            throw new BizException(MpBizCodeEnum.PROJECT_NOT_EXISTS);
        }

        UserActive userActive = userActiveRepository.selectOneByUserGroupProject(userId, groupId, projectId);
        if (userActive != null) {
            return true;
        }

        userActive = new UserActive();
        userActive.setUserId(userId);
        userActive.setGroupId(groupId);
        userActive.setProjectId(projectId);

        userActiveRepository.insert(userActive);

        Bonus bonus = bonusRepository.selectBonusByUserIdBonusPoolId(groupId, project.getBonusPoolId(), userId);
        if(bonus == null){
            bonus = new Bonus();
            bonus.setGroupId(groupId);
            bonus.setBonusPoolId(project.getBonusPoolId());
            bonus.setUserId(userId);

            bonusRepository.insert(bonus);
        }

        return true;
    }
}
