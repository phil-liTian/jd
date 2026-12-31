package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.picks.UserCenterSettingDraft;
import org.springframework.stereotype.Repository;

/**
 * 个人中心设置草稿 Repository
 * 对应 .NET: UserCenterSettingDraftRepo
 */
@Repository
public class UserCenterSettingDraftRepo extends SPMallBaseRepository<UserCenterSettingDraft, Long> {
    // 基础 CRUD 操作已继承自父类
}
