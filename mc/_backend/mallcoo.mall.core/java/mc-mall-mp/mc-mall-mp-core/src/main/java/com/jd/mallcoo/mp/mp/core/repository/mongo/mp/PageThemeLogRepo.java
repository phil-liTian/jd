package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.picks.PageThemeLog;
import org.springframework.stereotype.Repository;

/**
 * 页面主题日志 Repository
 * 对应 .NET: PageThemeLogRepo
 */
@Repository
public class PageThemeLogRepo extends SPMallBaseRepository<PageThemeLog, Long> {
    // 基础 CRUD 操作已继承自父类
}
