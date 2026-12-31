package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.picks.PageThemeDraft;
import org.springframework.stereotype.Repository;

/**
 * 页面主题草稿 Repository
 * 对应 .NET: PageThemeDraftRepo
 */
@Repository
public class PageThemeDraftRepo extends SPMallBaseRepository<PageThemeDraft, Long> {
    // 基础 CRUD 操作已继承自父类
}
