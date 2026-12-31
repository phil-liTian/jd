package com.jd.mallcoo.crm.service;

import com.jd.mallcoo.bizlock.aop.annotation.BizLock;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.api.MemberCodeEnum;
import com.jd.mallcoo.crm.contract.request.AddUserActiveRequest;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.objmapping.UserActiveMapping;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.repository.BonusRepository;
import com.jd.mallcoo.crm.repository.MemberRepository;
import com.jd.mallcoo.crm.repository.ProjectRepository;
import com.jd.mallcoo.crm.repository.UserActiveRepository;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.util.Optional;

/**
 * @author zzc
 */
@Service
public class UserActiveService {
    @Autowired
    private UserActiveRepository userActiveRepo;
    @Autowired
    private ProjectRepository projectRepo;

    @Autowired
    private MemberRepository memberRepo;

    @Autowired
    private BonusRepository bonusRepo;


    @BizLock(nameTemplate = {"request.userId", "request.projectId"})
    public BizResult<Boolean> insert(AddUserActiveRequest request) {
        UserActive userActive = userActiveRepo.getByProjectIdAndUserId(request.projectId, request.userId);
        if (userActive != null) {
            return new BizResult<>(true);
        }

        BizResult<Boolean> result = new BizResult<>(false);
        UserActive entity = UserActiveMapping.INSTANCE.toEntity(request);
        Long projectId = entity.getProjectId();
        Project project = projectRepo.selectById(projectId);
        project = Optional.ofNullable(project).filter(p -> p != null).orElseThrow(() -> {
            throw new BizException(BizCodeEnum.PROJECT_NOT_EXIST);
        });
        entity.setGroupId(project.getGroupId());
        Member member = memberRepo.selectByMemberPoolIdAndUserId(project.getMemberPoolId(), request.userId);
        if (member != null && member.getBizStatus() == BizStatusEnum.NORMAL.getCode()) {
            int rows = userActiveRepo.insert(entity);
            result.data = rows > 0;
            if (result.data) {
                insertBonus(project, member.getUserId());
            }
        } else {
            throw new BizException(MemberCodeEnum.MEMBER_NOT_NORMAL);
        }
        return result;
    }

    //@StopDuplicateSubmitAop(prefix = "user_active_insert", keys = {"userId", "projectId"})
    @BizLock(nameTemplate = {"userId", "projectId"})
    public void addUserActive(Long userId, Long projectId) {
        Project project = projectRepo.selectById(projectId);
        if (project == null) {
            return;
        }
        if(project.getBonusPoolId()==null || project.getBonusPoolId()<=0)
        {
            //fix_20230625: 项目积分业务池未配置情况下，可激活会员，会员可用积分列表展示积分池id=0，出现异常数据问题
            return;
        }

        UserActive entity = userActiveRepo.getByProjectIdAndUserId(projectId, userId);
        if (entity != null) {
            return;
        }
        Member member = memberRepo.selectByMemberPoolIdAndUserId(project.getMemberPoolId(), userId);
        if (member != null) {
            User user = new User();
            user.setId(userId);
            user.setGroupId(project.getGroupId());
            user.setProjectId(projectId);
            addUserActiveCore(userId, project.getGroupId(), projectId);

            insertBonus(project, userId);
        }
    }

    private boolean insertBonus(Project project, long userId) {
        Bonus bonusEntity = bonusRepo.getBonus(project.getGroupId(), project.getBonusPoolId(), userId);
        if (bonusEntity == null) {
            bonusEntity = new Bonus();
            bonusEntity.setGroupId(project.getGroupId());
            bonusEntity.setBonusPoolId(project.getBonusPoolId());
            bonusEntity.setUserId(userId);
            bonusEntity.setBonus(BigDecimal.ZERO);
            bonusEntity.setTotalBonus(BigDecimal.ZERO);
            return bonusRepo.addOne(bonusEntity);
        }
        return false;
    }

    public boolean addUserActiveCore(Long userId, Long groupId, Long projectId) {
        UserActive userActive = new UserActive();
        userActive.setGroupId(groupId);
        userActive.setProjectId(projectId);
        userActive.setUserId(userId);
        int rows = userActiveRepo.insert(userActive);
        return rows > 0;
    }
}
