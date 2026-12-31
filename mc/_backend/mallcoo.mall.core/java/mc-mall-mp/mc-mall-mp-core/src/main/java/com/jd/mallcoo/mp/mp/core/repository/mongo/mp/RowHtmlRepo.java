package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.RowHtml;
import org.springframework.stereotype.Repository;

/**
 * 行HTML Repository
 * 对应 .NET: RowHtmlRepo
 */
@Repository
public class RowHtmlRepo extends SPMallBaseRepository<RowHtml, Long> {
    // 基础 CRUD 操作已继承自父类
}
