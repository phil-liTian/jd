package com.jd.mallcoo.cardvoucher.repository.mongo;

import com.jd.mallcoo.mongo.MongoSequence;
import com.jd.mallcoo.mongo.repository.MongoRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.MongoTemplate;

/**
 * 猫酷主库仓储基类
 * 对应 C#: MallBaseRepository_Mongo / MallBaseRepositoryAsync_Mongo
 * 数据库: SP_Mall
 *
 * @param <TEntity> 实体类型
 * @param <TKey> 主键类型
 */
public class MallBaseRepository<TEntity, TKey> extends MongoRepository<TEntity, TKey> {

    public static final String LongID = "_id";
    public static final String DB_NAME = "SP_Mall";

    @Autowired
    public void initRepo(@Qualifier("spMallMongoTemplate") MongoTemplate mongoTemplate,
                        @Qualifier("spMallMongoSequence") MongoSequence sequence) {
        super.initRepository(mongoTemplate, sequence);
    }
}
