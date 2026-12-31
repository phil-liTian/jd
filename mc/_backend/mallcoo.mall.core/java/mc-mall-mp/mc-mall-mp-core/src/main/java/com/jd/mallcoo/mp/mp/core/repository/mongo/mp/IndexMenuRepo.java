package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.indexmenu.IndexMenu;
import org.springframework.stereotype.Repository;

/**
 * 首页菜单 Repository
 * 对应 .NET: IndexMenuRepo
 */
@Repository
public class IndexMenuRepo extends BaseETRepo<IndexMenu, Long> {
}
