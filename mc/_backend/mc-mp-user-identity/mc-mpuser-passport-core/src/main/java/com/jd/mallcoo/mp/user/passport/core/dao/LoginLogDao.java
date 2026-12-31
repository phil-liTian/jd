package com.jd.mallcoo.mp.user.passport.core.dao;

import com.jd.mallcoo.mp.user.pojo.LoginLog;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.stereotype.Component;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/9 11:20
 */
@Component
public class LoginLogDao {
    @Autowired
    private MongoTemplate mongoTemplate;

    /**
     * 插入一笔日志
     *
     * @param log 日志实体
     */
    public void writeLog(LoginLog log) {
        mongoTemplate.insert(log);
    }
}
