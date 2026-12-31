package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.picks.UserCenterSettingLog;
import org.springframework.stereotype.Repository;

/**
 * 个人中心设置日志 Repository
 * 对应 .NET: UserCenterSettingLogRepo
 */
@Repository
public class UserCenterSettingLogRepo extends SPMallBaseRepository<UserCenterSettingLog, Long> {
    // 基础 CRUD 操作已继承自父类
}
