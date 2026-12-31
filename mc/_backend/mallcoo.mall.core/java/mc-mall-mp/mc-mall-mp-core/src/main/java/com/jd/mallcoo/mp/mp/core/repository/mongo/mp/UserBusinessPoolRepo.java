package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.UserBusinessPool;
import org.springframework.stereotype.Repository;

/**
 * 用户业务池 Repository
 * 对应 .NET: UserBusinessPoolRepo
 */
@Repository
public class UserBusinessPoolRepo extends SPMallBaseRepository<UserBusinessPool, Long> {
    // 基础 CRUD 操作已继承自父类
}
