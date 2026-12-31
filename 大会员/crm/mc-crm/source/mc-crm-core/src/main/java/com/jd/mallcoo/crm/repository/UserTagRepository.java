package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.pojo.UserTag;
import com.jd.mallcoo.crm.repository.dao.UserTagMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class UserTagRepository {
    @Resource
    private UserTagMapper userTagMapper;

    public UserTag getProjectIdAndUserId(Long projectId, Long userId) {
        QueryWrapper<UserTag> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(UserTag::getProjectId, projectId)
                .eq(UserTag::getUserId, userId)
                .last("limit 1");
        UserTag userTag = userTagMapper.selectOne(queryWrapper);
        return userTag;
    }

    public int insert(UserTag userTag) {
        return userTagMapper.insert(userTag);
    }


    public int update(UserTag userTag) {
        return userTagMapper.updateById(userTag);
    }


}
