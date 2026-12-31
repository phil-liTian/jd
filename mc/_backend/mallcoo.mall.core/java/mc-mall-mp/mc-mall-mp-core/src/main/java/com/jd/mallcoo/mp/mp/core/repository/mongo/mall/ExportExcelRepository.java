package com.jd.mallcoo.mp.mp.core.repository.mongo.mall;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.ExportExcel;
import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import com.jd.mallcoo.mp.common.enums.ExportExcelType;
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
 * 字段名对齐实体类 @Field 注解（PascalCase）
 */
@Repository
public class ExportExcelRepository extends SPMallBaseRepository<ExportExcel, Long> {

    /**
     * 通用更新：按主键查找并更新
     * 对齐 mc-mall-mp-task-core 的 findOneAndUpdate(Long, Update)
     */
    public void findOneAndUpdate(Long id, Update update) {
        Query query = new Query(Criteria.where("_id").is(id));
        getMongoTemplate().updateFirst(query, update, ExportExcel.class);
    }

    /**
     * 查询需要导出的数据
     */
    public List<ExportExcel> getList(ExportExcelType exportExcelType, int pageIndex, int pageSize) {
        Query query = new Query(
                Criteria.where("ExportType").is(exportExcelType.getCode())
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
    public void modifyResult(Long id, ExportExcelStatus exportExcelStatus, String desc, String downloadUrl) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("ExportExcelStatus", exportExcelStatus.getCode())
                .set("DownloadUrl", downloadUrl)
                .set("Desc", desc);
        findOneAndUpdate(query, update);
    }

    /**
     * 判断是否已经执行过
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
     * 查询待处理的带参二维码导出任务
     */
    public List<ExportExcel> getWaitPqrExportExcelList() {
        Query query = new Query(
                Criteria.where("ExportExcelStatus").is(ExportExcelStatus.EXPORT_IN.getCode())
                        .and("ExportType").is(905)
        );
        query.with(Sort.by(Sort.Direction.ASC, "_id"));
        return getList(query);
    }

    /**
     * 更新任务状态为运行中
     */
    public void updateRunning(ExportExcel exportExcel) {
        Query query = new Query(Criteria.where("_id").is(exportExcel.getId()));
        Update update = new Update()
                .set("ExportExcelStatus", ExportExcelStatus.EXPORT_IN.getCode())
                .set("ExportInTime", new Date());
        findOneAndUpdate(query, update);
    }
}
