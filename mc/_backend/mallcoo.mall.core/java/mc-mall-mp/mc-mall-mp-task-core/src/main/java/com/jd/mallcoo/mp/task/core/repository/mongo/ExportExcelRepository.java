package com.jd.mallcoo.mp.task.core.repository.mongo;

import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import com.jd.mallcoo.mp.common.enums.ExportExcelType;
import com.jd.mallcoo.mp.pojo.entity.ExportExcel;
import com.jd.mallcoo.mp.task.core.repository.mongo.base.MallSPBaseRepository;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.Date;
import java.util.List;

/**
 * 导出Excel Repository
 * 原 C#: ExportExcelRepository
 */
@Repository
public class ExportExcelRepository extends MallSPBaseRepository<ExportExcel, Long> {

    /**
     * 查询需要导出的数据
     */
    public List<ExportExcel> getList(Integer exportExcelType, int pageIndex, int pageSize) {
        Query query = new Query(
                Criteria.where("ExportType").is(exportExcelType)
                        .and("ExportExcelStatus").is(ExportExcelStatus.QUEUE.getCode())
        );
        int skip = (pageIndex - 1) * pageSize;
        query.with(Sort.by(Sort.Direction.ASC, "_id"));
        query.skip(skip);
        query.limit(pageSize);
        return getList(query);
    }

    /**
     * 修改记录
     */
    public void modifyResult(Long id, Integer exportExcelStatus, String desc, String downloadUrl) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("ExportExcelStatus", exportExcelStatus)
                .set("DownloadUrl", downloadUrl)
                .set("Desc", desc);
        findOneAndUpdate(query, update);
    }

    /**
     * 判断是否已经执行过（CAS 原子操作：QUEUE -> EXPORT_IN）
     */
    public boolean checkExportIn(Long id) {
        Query query = new Query(
                Criteria.where("_id").is(id)
                        .and("ExportExcelStatus").is(ExportExcelStatus.QUEUE.getCode())
        );
        Update update = new Update()
                .set("ExportExcelStatus", ExportExcelStatus.EXPORT_IN.getCode())
                .set("ExportInTime", new Date());
        return findOneAndUpdate(query, update) != null;
    }

    /**
     * 按 ID 更新
     */
    public void findOneAndUpdate(Long id, Update update) {
        findOneAndUpdate(new Query(Criteria.where("_id").is(id)), update);
    }
}
