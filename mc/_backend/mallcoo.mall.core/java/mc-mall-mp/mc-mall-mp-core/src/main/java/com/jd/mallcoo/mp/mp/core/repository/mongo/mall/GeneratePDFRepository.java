package com.jd.mallcoo.mp.mp.core.repository.mongo.mall;

import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import com.jd.mallcoo.mp.pojo.entity.pqrttask.GeneratePDF;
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
public class GeneratePDFRepository extends SPMallBaseRepository<GeneratePDF, Long> {

    private static final String ID = "_id";
    private static final String MALL_ID = "MallID";
    private static final String UID = "UID";
    private static final String STATUS = "Status";
    private static final String IS_DOWN_LOAD = "IsDownLoad";
    private static final String CREATE_TIME = "CreateTime";
    private static final String DOWN_LOAD_URL = "DownLoadUrl";
    private static final String DOWN_LOAD_TIME = "DownLoadTime";
    private static final String DOWN_LOAD_DESC = "DownLoadDesc";

    public List<GeneratePDF> findListByIsDownLoadAndStatus() {
        Query query = new Query(
                Criteria.where(IS_DOWN_LOAD).is(false)
                        .and(STATUS).is(ExportExcelStatus.QUEUE.getCode())
        );
        return getList(query);
    }

    public boolean updateStatus(Long id, ExportExcelStatus status) {
        Query query = new Query(Criteria.where(ID).is(id));
        Update update = new Update().set(STATUS, status.getCode());
        return findOneAndUpdate(query, update) != null;
    }

    public boolean updateDownloadStatus(Long id, String downloadUrl, boolean isDownload, ExportExcelStatus status, String errorDesc) {
        Query query = new Query(Criteria.where(ID).is(id));
        Update update = new Update()
                .set(IS_DOWN_LOAD, isDownload)
                .set(DOWN_LOAD_URL, downloadUrl)
                .set(DOWN_LOAD_TIME, new Date())
                .set(DOWN_LOAD_DESC, errorDesc)
                .set(STATUS, status.getCode());
        return findOneAndUpdate(query, update) != null;
    }

    public List<GeneratePDF> findListByConditions(Long mallId, Long uid, ExportExcelStatus status,
                                                  LocalDateTime startTime, LocalDateTime endTime,
                                                  Boolean isSuccess, int skip, int pageSize) {
        Query query = buildQuery(mallId, uid, status, startTime, endTime, isSuccess);
        query.with(Sort.by(Sort.Direction.DESC, ID));
        query.skip(skip);
        query.limit(pageSize);
        return getList(query);
    }

    public long countByConditions(Long mallId, Long uid, ExportExcelStatus status,
                                  LocalDateTime startTime, LocalDateTime endTime,
                                  Boolean isSuccess) {
        Query query = buildQuery(mallId, uid, status, startTime, endTime, isSuccess);
        return count(query);
    }

    /**
     * 分页查询 PDF 生成任务列表
     * 使用基类 {@link SPMallBaseRepository#getPageList} 统一处理分页逻辑
     *
     * @param mallId    商场ID
     * @param uid       用户ID
     * @param status    导出状态
     * @param startTime 开始时间
     * @param endTime   结束时间
     * @param isSuccess 是否成功
     * @param pageIndex 页码（从1开始）
     * @param pageSize  每页记录数
     * @return 分页结果
     */
    public Pager<GeneratePDF> getPageList(Long mallId, Long uid, ExportExcelStatus status,
                                           LocalDateTime startTime, LocalDateTime endTime,
                                           Boolean isSuccess, int pageIndex, int pageSize) {
        Query query = buildQuery(mallId, uid, status, startTime, endTime, isSuccess);
        return getPageList(query, pageIndex, pageSize, Sort.by(Sort.Direction.DESC, ID));
    }

    private Query buildQuery(Long mallId, Long uid, ExportExcelStatus status,
                             LocalDateTime startTime, LocalDateTime endTime,
                             Boolean isSuccess) {
        Query query = new Query();
        List<Criteria> criteriaList = new ArrayList<>();

        if (mallId != null) {
            criteriaList.add(Criteria.where(MALL_ID).is(mallId));
        }
        if (uid != null) {
            criteriaList.add(Criteria.where(UID).is(uid));
        }
        // 0 表示不筛选，其他状态按所选导出状态精确查询。
        if (status != null && status.getCode() > 0) {
            criteriaList.add(Criteria.where(STATUS).is(status.getCode()));
        }
        if (startTime != null) {
            criteriaList.add(Criteria.where(DOWN_LOAD_TIME).gte(startTime));
        }
        if (endTime != null) {
            criteriaList.add(Criteria.where(DOWN_LOAD_TIME).lt(endTime.plusDays(1)));
        }
        if (isSuccess != null) {
            criteriaList.add(Criteria.where(IS_DOWN_LOAD).is(isSuccess));
        }

        if (!criteriaList.isEmpty()) {
            query.addCriteria(new Criteria().andOperator(criteriaList.toArray(new Criteria[0])));
        }
        return query;
    }

    /**
     * 获取待下载的PDF列表
     */
    public List<GeneratePDF> getDownLoadList() {
        Query query = new Query(
                Criteria.where(IS_DOWN_LOAD).is(false)
                        .and(STATUS).is(ExportExcelStatus.QUEUE.getCode())
        );
        return getList(query);
    }

    /**
     * 修改状态
     */
    public boolean modifyStatus(Long id, Integer status) {
        Query query = new Query(Criteria.where(ID).is(id));
        Update update = new Update().set(STATUS, status);
        return findOneAndUpdate(query, update) != null;
    }

    /**
     * 更改下载状态
     */
    public boolean modifyIsDownLoad(Long id, String downloadUrl, boolean isDownLoad,
                                    Integer status, String strErr) {
        Query query = new Query(Criteria.where(ID).is(id));
        Update update = new Update()
                .set(IS_DOWN_LOAD, isDownLoad)
                .set(DOWN_LOAD_URL, downloadUrl)
                .set(DOWN_LOAD_TIME, new Date())
                .set(DOWN_LOAD_DESC, strErr)
                .set(STATUS, status);
        return findOneAndUpdate(query, update) != null;
    }
}