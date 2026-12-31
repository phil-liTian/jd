package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.BaseETRepo;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.row.Row;
import org.springframework.stereotype.Repository;

/**
 * 页面构建行 Repository
 * 对应 .NET: RowRepo
 */
@Repository
public class RowRepo extends BaseETRepo<Row, Long> {
}
