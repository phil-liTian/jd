package com.jd.mallcoo.common.core.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.common.core.repository.dao.UserInfoChangeHistoryMapper;
import com.jd.mallcoo.crm.pojo.UserInfoChangeHistory;
import org.springframework.stereotype.Repository;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;

/**
 * 会员积分变更历史
 */
@Repository("userInfoChangeHistoryRepositorySecond")
public class UserInfoChangeHistoryRepository extends ServiceImpl<UserInfoChangeHistoryMapper, UserInfoChangeHistory> {

    @Resource(name = "userInfoChangeHistoryMapperSecond")
    private UserInfoChangeHistoryMapper mapper;

    public boolean insert(UserInfoChangeHistory model) {
        return mapper.insert(model) == 1;
    }


}
