package com.jd.mallcoo.crm.repository;


import com.jd.mallcoo.crm.pojo.UserLogoutHistory;
import com.jd.mallcoo.crm.repository.dao.UserLogoutHistoryMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class UserLogoutHistoryRepository {
    @Resource
    private UserLogoutHistoryMapper mapper;

    public int insert(UserLogoutHistory entity) {
        return mapper.insert(entity);
    }
}
