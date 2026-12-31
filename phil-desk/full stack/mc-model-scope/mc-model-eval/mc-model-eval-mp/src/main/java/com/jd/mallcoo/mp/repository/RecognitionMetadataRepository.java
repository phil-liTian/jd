package com.jd.mallcoo.mp.repository;

import com.jd.mallcoo.common.enums.RecognitionSourceTypeEnum;
import com.jd.mallcoo.mp.repository.base.BaseRepository;
import com.jd.mallcoo.pojo.mongo.model.MRecognitionMetadata;
import com.mongodb.ReadPreference;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/** Engine 识别主记录只读仓储。 */
@Repository
public class RecognitionMetadataRepository extends BaseRepository<MRecognitionMetadata, Long> {

    /** 按时间、项目和 ID 游标批量读取小票系统识别记录。 */
    public List<MRecognitionMetadata> getBatch(LocalDateTime createTimeStart,
                                                LocalDateTime createTimeEnd,
                                                List<Long> mallIdList,
                                                Long lastId,
                                                int limit) {
        var query = generateNormalQuery();
        query.addCriteria(Criteria.where("source_type")
                .is(RecognitionSourceTypeEnum.PHOTOBONUS.getCode()));
        query.addCriteria(Criteria.where("create_time").gte(createTimeStart).lte(createTimeEnd));
        if (mallIdList != null && !mallIdList.isEmpty()) {
            query.addCriteria(Criteria.where("mall_id").in(mallIdList));
        }
        if (lastId != null) {
            query.addCriteria(Criteria.where("_id").lt(lastId));
        }
        query.with(Sort.by(Sort.Direction.DESC, "_id")).limit(limit);
        return super.getList(query, ReadPreference.primaryPreferred());
    }
}
