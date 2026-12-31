package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.ClientUserBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.bonus.ReturnBonusRule;
import org.springframework.stereotype.Repository;

/**
 * 积分返还规则 Repository
 * 对应 .NET: ReturnBonusRuleRepo
 * 注意：此类继承自 ClientUserBaseRepository，使用 SP_UserCenter 数据库
 */
@Repository
public class ReturnBonusRuleRepo extends ClientUserBaseRepository<ReturnBonusRule, Long> {
    // 基础 CRUD 操作已继承自父类
}
