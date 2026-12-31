package com.jd.mallcoo.mp.task.core.repository.mongo;

import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import com.jd.mallcoo.mp.pojo.entity.pqrttask.GeneratePDF;
import com.jd.mallcoo.mp.task.core.repository.mongo.base.MallSPBaseRepository;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Date;
import java.util.List;

@Repository
public class GeneratePDFRepository extends MallSPBaseRepository<GeneratePDF, Long> {

    public List<GeneratePDF> getDownLoadList() {
        Query query = new Query(
                Criteria.where("isDownLoad").is(false)
                        .and("status").is(ExportExcelStatus.QUEUE.getCode())
        );
        return getList(query);
    }

    public boolean modifyStatus(Long id, Integer status) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update().set("status", status);
        return findOneAndUpdate(query, update) != null;
    }

    public boolean modifyIsDownLoad(Long id, String downloadUrl, boolean isDownload, Integer status, String strErr) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("isDownLoad", isDownload)
                .set("downLoadUrl", downloadUrl)
                .set("downLoadTime", new Date())
                .set("downLoadDesc", strErr)
                .set("status", status);
        return findOneAndUpdate(query, update) != null;
    }

    public void insert(GeneratePDF entity) {
        insert(entity);
    }

    public List<GeneratePDF> getTupleList(Long mallID, Long uid, ExportExcelStatus status, 
                                          LocalDateTime startTime, LocalDateTime endTime, 
                                          Boolean isSuccess, int skip, int pageSize) {
        Query query = buildQuery(mallID, uid, status, startTime, endTime, isSuccess);
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        query.skip(skip);
        query.limit(pageSize);
        return getList(query);
    }

    public long getCount(Long mallID, Long uid, ExportExcelStatus status, 
                         LocalDateTime startTime, LocalDateTime endTime, 
                         Boolean isSuccess) {
        Query query = buildQuery(mallID, uid, status, startTime, endTime, isSuccess);
        return count(query);
    }

    private Query buildQuery(Long mallID, Long uid, ExportExcelStatus status, 
                             LocalDateTime startTime, LocalDateTime endTime, 
                             Boolean isSuccess) {
        Query query = new Query();
        List<Criteria> criteriaList = new ArrayList<>();

        if (mallID != null) {
            criteriaList.add(Criteria.where("mallID").is(mallID));
        }
        if (uid != null) {
            criteriaList.add(Criteria.where("uid").is(uid));
        }
        if (status != null) {
            criteriaList.add(Criteria.where("status").is(status.getCode()));
        }
        if (startTime != null) {
            criteriaList.add(Criteria.where("createTime").gte(startTime));
        }
        if (endTime != null) {
            criteriaList.add(Criteria.where("createTime").lte(endTime));
        }
        if (isSuccess != null && isSuccess) {
            criteriaList.add(Criteria.where("isDownLoad").is(true));
        }

        if (!criteriaList.isEmpty()) {
            query.addCriteria(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        }
        return query;
    }
}
