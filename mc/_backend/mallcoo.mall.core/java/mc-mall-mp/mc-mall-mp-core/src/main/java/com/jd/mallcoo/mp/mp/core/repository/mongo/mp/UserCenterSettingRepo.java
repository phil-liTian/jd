package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.picks.UserCenterSetting;
import org.springframework.stereotype.Repository;

/**
 * 个人中心设置 Repository
 * 对应 .NET: UserCenterSettingRepo
 */
@Repository
public class UserCenterSettingRepo extends SPMallBaseRepository<UserCenterSetting, Long> {
    // 基础 CRUD 操作已继承自父类
}
