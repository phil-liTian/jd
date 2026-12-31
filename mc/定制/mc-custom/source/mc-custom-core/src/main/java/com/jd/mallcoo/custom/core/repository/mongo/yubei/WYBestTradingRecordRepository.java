package com.jd.mallcoo.custom.core.repository.mongo.yubei;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYBestTrading;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYBestTradingRecord;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2022-05-31
 */
@Repository
public class WYBestTradingRecordRepository extends BaseIDRepository<WYBestTradingRecord> {

}
