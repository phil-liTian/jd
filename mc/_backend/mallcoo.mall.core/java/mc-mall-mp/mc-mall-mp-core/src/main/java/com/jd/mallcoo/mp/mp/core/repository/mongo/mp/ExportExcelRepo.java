package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import com.jd.mallcoo.mp.common.enums.ExportExcelType;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.ExportExcel;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * Excel导出记录 Repository (MP 管理后台)
 * 原 C#: ExportExcelRepo
 * 继承: MallBase_OPLog_Repository_Mongo<ExportExcel, long>
 * 数据库: SP_Mall (标准版)
 * 
 * 注意：数据库字段名使用 @Field 注解值（PascalCase）
 * UID, UserName, MallID, GroupID, ExportType, FilterExp, DownloadUrl, ExportExcelStatus, Desc, CreateTime, ExportInTime
 */
@Repository
public class ExportExcelRepo extends SPMallBaseRepository<ExportExcel, Long> {

    /**
     * 根据ID获取
     */
    public ExportExcel get(Long id) {
        Query query = new Query(Criteria.where("_id").is(id));
        return get(query);
    }

    /**
     * 获取列表
     */
    public List<ExportExcel> getList(Long uid, Long mallId, Integer exportExcelType, LocalDateTime exportInTimeStart,
                                    LocalDateTime exportInTimeEnd, ExportExcelStatus exportExcelStatus, Long groupId,
                                    int pageIndex, int pageSize) {
        Query query = buildQuery(uid, mallId, exportExcelType, exportInTimeStart, exportInTimeEnd, exportExcelStatus, groupId);
        query.with(Sort.by(Sort.Direction.DESC, "CreateTime"));
        query.limit(pageSize);
        query.skip((long) (pageIndex - 1) * pageSize);
        return getList(query);
    }

    /**
     * 获取数量
     */
    public long getCount(Long uid, Long mallId, Integer exportExcelType, LocalDateTime exportInTimeStart,
                        LocalDateTime exportInTimeEnd, ExportExcelStatus exportExcelStatus, Long groupId) {
        Query query = buildQuery(uid, mallId, exportExcelType, exportInTimeStart, exportInTimeEnd, exportExcelStatus, groupId);
        return count(query);
    }

    /**
     * 构建查询条件
     */
    private Query buildQuery(Long uid, Long mallId, Integer exportExcelType, LocalDateTime exportInTimeStart,
                            LocalDateTime exportInTimeEnd, ExportExcelStatus exportExcelStatus, Long groupId) {
        Query query = new Query();
        List<Criteria> criteriaList = new ArrayList<>();

        criteriaList.add(Criteria.where("UID").is(uid));

        if (mallId != null) {
            criteriaList.add(Criteria.where("MallID").is(mallId));
        }

        if (groupId != null) {
            criteriaList.add(Criteria.where("GroupID").is(groupId));
        }

        if (exportExcelType != null) {
            criteriaList.add(Criteria.where("ExportType").is(exportExcelType));
        }

        if (exportInTimeStart != null) {
            criteriaList.add(Criteria.where("ExportInTime").gt(exportInTimeStart));
        }

        if (exportInTimeEnd != null) {
            LocalDateTime endTime = exportInTimeEnd.plusDays(1).minusSeconds(1);
            criteriaList.add(Criteria.where("ExportInTime").lt(endTime));
        }

        if (exportExcelStatus != null) {
            criteriaList.add(Criteria.where("ExportExcelStatus").is(exportExcelStatus.getCode()));
        }

        if (!criteriaList.isEmpty()) {
            query.addCriteria(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        }

        return query;
    }

    /**
     * 判断用户在限定时间内条件是否再次使用
     */
    public boolean searchByTimeSlot(Long userId, String queryString, int minute, ExportExcelType exportExcelType) {
        Query query = new Query();
        query.addCriteria(Criteria.where("UID").is(userId));
        query.addCriteria(Criteria.where("ExportType").is(exportExcelType.getCode()));
        query.addCriteria(Criteria.where("FilterExp").is(queryString));
        query.addCriteria(Criteria.where("CreateTime").gte(LocalDateTime.now().minusMinutes(minute)));
        query.addCriteria(Criteria.where("ExportExcelStatus").nin(
                ExportExcelStatus.FAILURE.getCode(),
                ExportExcelStatus.EXPIRED.getCode()));

        return count(query) > 0;
    }

    /**
     * 判断用户在限定时间内条件是否再次使用 V2
     */
    public boolean searchByTimeSlotV2(Long userId, String queryString, int minute, ExportExcelType exportExcelType) {
        Query query = new Query();
        query.addCriteria(Criteria.where("UID").is(userId));
        query.addCriteria(Criteria.where("ExportType").is(exportExcelType.getCode()));
        query.addCriteria(Criteria.where("FilterExp").is(queryString));
        query.addCriteria(Criteria.where("CreateTime").gte(LocalDateTime.now().minusMinutes(minute)));
        query.addCriteria(Criteria.where("ExportExcelStatus").nin(
                ExportExcelStatus.FAILURE.getCode(),
                ExportExcelStatus.EXPIRED.getCode()));
        
        return count(query) > 0;
    }

    /**
     * 更新导出状态
     *
     * @param id               记录ID
     * @param status           状态码 (1=导出中, 2=导出成功, 3=导出失败, 4=已过期)
     * @param desc             描述/失败原因
     * @param downloadUrl      下载地址
     */
    public void updateStatus(Long id, int status, String desc, String downloadUrl) {
        org.springframework.data.mongodb.core.query.Query query = new org.springframework.data.mongodb.core.query.Query();
        query.addCriteria(Criteria.where("_id").is(id));

        org.springframework.data.mongodb.core.query.Update update = new org.springframework.data.mongodb.core.query.Update();
        update.set("ExportExcelStatus", status);
        if (desc != null) {
            update.set("Desc", desc);
        }
        if (downloadUrl != null) {
            update.set("DownloadUrl", downloadUrl);
        }
        update.set("UpdateTime", LocalDateTime.now());

        getMongoTemplate().updateFirst(query, update, ExportExcel.class);
    }

    /**
     * 更新导出记录
     */
    public void update(ExportExcel exportExcel) {
        save(exportExcel);
    }
}
