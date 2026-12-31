package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.picks.PageTheme;
import org.springframework.stereotype.Repository;

/**
 * 页面主题 Repository
 * 对应 .NET: PageThemeRepo
 */
@Repository
public class PageThemeRepo extends SPMallBaseRepository<PageTheme, Long> {
    // 基础 CRUD 操作已继承自父类
}
