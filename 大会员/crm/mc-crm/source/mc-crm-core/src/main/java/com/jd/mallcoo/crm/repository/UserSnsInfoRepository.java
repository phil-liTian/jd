package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.SNSTypeEnum;
import com.jd.mallcoo.crm.pojo.UserSnsInfo;
import com.jd.mallcoo.crm.repository.dao.UserSnsInfoMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class UserSnsInfoRepository {
    @Resource
    private UserSnsInfoMapper mapper;

    public UserSnsInfo getUserSnsInfo(Long projectId, Long userId, String openId, int snsType) {
        QueryWrapper<UserSnsInfo> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(UserSnsInfo::getProjectId, projectId)
                .eq(UserSnsInfo::getUserId, userId)
                .eq(UserSnsInfo::getOpenId, openId).eq(UserSnsInfo::getBizStatus, snsType)
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    public int insert(UserSnsInfo entity) {
        return mapper.insert(entity);
    }

    public int updateStatus(Long projectId, Long userId, Integer status) {
        return mapper.updateStatus(projectId, userId, status);
    }
}
