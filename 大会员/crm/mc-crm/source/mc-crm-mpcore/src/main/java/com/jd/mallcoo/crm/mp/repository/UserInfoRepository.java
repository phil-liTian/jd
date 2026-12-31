package com.jd.mallcoo.crm.mp.repository;

import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.UserInfoMapper;
import com.jd.mallcoo.crm.pojo.UserInfo;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-15
 */
@Repository
public class UserInfoRepository {
    @Resource
    private UserInfoMapper mapper;

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public int insert(UserInfo userInfo) {
        return mapper.insert(userInfo);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public int updateById(UserInfo userInfo) {
        return mapper.updateById(userInfo);
    }

    public UserInfo getUserInfoByUserId(Long userId) {
        return mapper.getUserInfoByUserId(userId);
    }

    public UserInfo selectByMobile(Long groupId, String mobile) {
        return mapper.selectByMobile(groupId, mobile);
    }
}
