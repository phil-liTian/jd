package com.jd.mallcoo.task.repository;

import com.jd.mallcoo.task.repository.base.BaseRepository;
import com.jd.mallcoo.task.repository.entity.EvaluationOrderNoSequence;
import org.springframework.stereotype.Repository;

/** 评估模型调用订单号的分布式序列数据访问。 */
@Repository
public class EvaluationOrderNoSequenceRepository extends BaseRepository<EvaluationOrderNoSequence, Long> {

    public long nextSequence() {
        return super.createIncID();
    }
}
