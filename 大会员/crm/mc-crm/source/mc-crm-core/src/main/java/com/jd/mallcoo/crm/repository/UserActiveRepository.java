package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.UserActive;
import com.jd.mallcoo.crm.repository.dao.UserActiveMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;

/**
 * @author zzc
 * 用户激活记录
 */
@Repository
public class UserActiveRepository  extends ServiceImpl<UserActiveMapper, UserActive> {
    @Resource
    private UserActiveMapper mapper;

    public int insert(UserActive userActive) {
        return mapper.insert(userActive);
    }

    public UserActive getByProjectIdAndUserId(Long projectId, Long userId) {
        LambdaQueryWrapper<UserActive> queryWrapper = new QueryWrapper<UserActive>().lambda();
        queryWrapper.eq(UserActive::getProjectId, projectId);
        queryWrapper.eq(UserActive::getUserId, userId)
                .eq(UserActive::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }


    public List<UserActive> getByProjectIdAndUserIds(Long projectId, List<Long> userIds) {
        if (userIds.isEmpty()) {
            return new ArrayList<>();
        }
        LambdaQueryWrapper<UserActive> queryWrapper = new QueryWrapper<UserActive>().lambda();
        queryWrapper.eq(UserActive::getProjectId, projectId);
        queryWrapper.in(UserActive::getUserId, userIds)
                .eq(UserActive::getBizStatus, BizStatusEnum.NORMAL.getCode());
        queryWrapper.select(UserActive::getUserId,
                UserActive::getProjectId,
                UserActive::getGroupId,
                UserActive::getId);
        List<UserActive> userActives = mapper.selectList(queryWrapper);
        return userActives;
    }


    public UserActive getByProjectIdsAndUserId(List<Long> projectIds, long userId) {
        LambdaQueryWrapper<UserActive> queryWrapper = new QueryWrapper<UserActive>().lambda();
        queryWrapper.in(UserActive::getProjectId, projectIds);
        queryWrapper.eq(UserActive::getUserId, userId)
                .eq(UserActive::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }
}
