package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.UserActiveWrapper;
import com.jd.mallcoo.crm.mp.repository.dao.UserActiveMapper;
import com.jd.mallcoo.crm.pojo.UserActive;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-27
 */
@Repository
public class UserActiveRepository extends ServiceImpl<UserActiveMapper, UserActive> {

    @Resource
    private UserActiveMapper mapper;

    public UserActive selectOneByUserGroupProject(Long userId, Long groupId, Long projectId) {
        return mapper.selectOneByUserGroupProject(userId, groupId, projectId);
    }

    public List<UserActiveWrapper> selectWrapperByUserId(Long userId) {
        return mapper.selectWrapperByUserId(userId);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(UserActive userActive) {
        return mapper.insert(userActive) == 1;
    }

    public List<UserActive> getListByUserId(Long groupId, Long userId) {
        LambdaQueryWrapper<UserActive> queryWrapper = new LambdaQueryWrapper<UserActive>()
                .eq(UserActive::getGroupId, groupId)
                .eq(UserActive::getUserId, userId)
                .eq(UserActive::getBizStatus, BizStatusEnum.NORMAL.getCode());
        return super.list(queryWrapper);
    }

    public List<UserActive> getListByUserIds(Long groupId, List<Long> userIds) {
        LambdaQueryWrapper<UserActive> queryWrapper = new LambdaQueryWrapper<UserActive>()
                .eq(UserActive::getGroupId, groupId)
                .in(UserActive::getUserId, userIds)
                .eq(UserActive::getBizStatus, BizStatusEnum.NORMAL.getCode());
        return super.list(queryWrapper);
    }
}
