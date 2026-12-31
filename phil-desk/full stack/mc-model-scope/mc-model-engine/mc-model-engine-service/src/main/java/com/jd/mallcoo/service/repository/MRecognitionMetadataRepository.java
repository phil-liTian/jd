package com.jd.mallcoo.service.repository;

import com.jd.mallcoo.pojo.mongo.model.CapabilitySnapshot;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadata;
import com.jd.mallcoo.service.repository.base.BaseRepository;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 识别记录主表仓储
 *
 * @author mallcoo
 */
@Repository
public class MRecognitionMetadataRepository extends BaseRepository<MRecognitionMetadata, Long> {

    /**
     * 按订单号和业务类型查询主表（写后读跨线程，须读主节点）。
     */
    public MRecognitionMetadata getByOrderNoAndSourceType(String orderNo, Integer sourceType) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("order_no").is(orderNo));
        query.addCriteria(Criteria.where("source_type").is(sourceType));
        return super.get(query, ReadPreference.primaryPreferred());
    }

    /**
     * 原子追加能力域快照（$addToSet 天然去重，重试同配置不产生重复快照）。
     */
    public void appendSnapshot(Long metadataId, CapabilitySnapshot snapshot) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(metadataId));
        Update update = new Update();
        update.addToSet("capability_snapshots", snapshot);
        update.set("update_time", LocalDateTime.now());
        super.updateOne(query, update);
    }

    /**
     * 更新主表整笔状态与代表性错误码（重算后落回，最终一致）。
     */
    public void updateStatusAndErrorCode(Long metadataId, Integer status, String errorCode) {
        Query query = generateNormalQuery();
        query.addCriteria(Criteria.where("_id").is(metadataId));
        Update update = new Update();
        update.set("status", status);
        update.set("error_code", errorCode);
        update.set("update_time", LocalDateTime.now());
        super.updateOne(query, update);
    }
}
