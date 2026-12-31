package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.repository.dao.UserSnsInfoMapper;
import com.jd.mallcoo.crm.pojo.UserSnsInfo;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-27
 */
@Repository
public class UserSnsInfoRepository extends ServiceImpl<UserSnsInfoMapper, UserSnsInfo> {

    @Resource
    private UserSnsInfoMapper mapper;

    public UserSnsInfo getByProjectIdAndOpenId(Long projectId, String openId, int snsType) {
        QueryWrapper<UserSnsInfo> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(UserSnsInfo::getProjectId, projectId)
                .eq(UserSnsInfo::getOpenId, openId)
                .eq(UserSnsInfo::getBizStatus, snsType)
                .eq(UserSnsInfo::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }
}
