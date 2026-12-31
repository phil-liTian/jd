package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.ClientUserBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.MemberTag;
import org.springframework.stereotype.Repository;

/**
 * 会员标签 Repository
 * 对应 .NET: MemberTagRepo
 * 注意：此类继承自 ClientUserBaseRepository，使用 SP_UserCenter 数据库
 */
@Repository
public class MemberTagRepo extends ClientUserBaseRepository<MemberTag, Long> {
    // 基础 CRUD 操作已继承自父类
}
