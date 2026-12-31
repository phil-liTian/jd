package com.jd.mallcoo.mp.mp.core.repository.mongo.mall;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import com.jd.mallcoo.mp.pojo.entity.pqrttask.GenerateQRCode;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class GenerateQRCodeRepository extends SPMallBaseRepository<GenerateQRCode, Long> {

    public List<GenerateQRCode> getExportInList() {
        Query query = new Query(
                Criteria.where("IsComplate").is(false)
                        .and("Status").is(ExportExcelStatus.EXPORT_IN.getCode())
        );
        query.with(Sort.by(Sort.Direction.ASC, "_id"));
        query.limit(10);
        return getList(query);
    }



    public boolean modifyStateErr(Long id, String desc, int errCount, int differCount) {
        Query query = new Query(
                Criteria.where("_id").is(id)
                        .and("ErrCount").gt(errCount)
        );
        GenerateQRCode findEntity = get(query);
        if (findEntity != null) {
            Update update = new Update()
                    .set("IsComplate", true)
                    .set("Desc", desc)
                    .set("IsBackGroudOpe", true)
                    .set("ErrCount", 1);
            return findOneAndUpdate(query, update) != null;
        } else {
            Query query1 = new Query(Criteria.where("_id").is(id));
            if (differCount < 2) {
                Update update = new Update()
                        .set("IsComplate", true)
                        .set("Desc", desc)
                        .set("IsBackGroudOpe", true)
                        .set("ErrCount", 1);
                findOneAndUpdate(query1, update);
                return true;
            } else {
                Update update = new Update()
                        .set("Desc", desc)
                        .inc("ErrCount", 1);
                findOneAndUpdate(query1, update);
                return false;
            }
        }
    }



    public boolean searchByTimeSlot(Long ticketID, Long pointID) {
        // 对齐 C# GenerateQRCodeRepository.SearchByTimeSlot：仅按 ticketID + pointID 查询是否存在记录，不限制 IsComplate
        Query query = new Query(
                Criteria.where("STQCID").is(ticketID)
                        .and("DPID").is(pointID)
        );
        return count(query) > 0;
    }

    public void insert(GenerateQRCode entity) {
        super.insert(entity);
    }

    public boolean continueGenerate(Long ticketID, Long pointID) {
        // 对齐 C#：后台任务结束后仍可继续生成，并重置任务的执行状态。
        Query query = new Query(
                Criteria.where("STQCID").is(ticketID)
                        .and("DPID").is(pointID)
        );
        Update update = new Update()
                .set("IsComplate", false)
                .set("Status", ExportExcelStatus.QUEUE.getCode())
                .set("IsBackGroudOpe", false)
                .set("ErrCount", 0)
                .set("Desc", "");
        return findOneAndUpdate(query, update) != null;
    }

    public List<GenerateQRCode> getByTicketID(Long ticketID) {
        Query query = new Query(Criteria.where("STQCID").is(ticketID));
        query.with(Sort.by(Sort.Direction.DESC, "_id"));
        return getList(query);
    }

    /**
     * 把未完成的数据并且状态为生成中的更改为排队中（异步）
     */
    public void modifyStatusByIdAndIsCom(Long id, Integer status) {
        Query query = new Query(
                Criteria.where("_id").is(id)
                        .and("Status").is(ExportExcelStatus.EXPORT_IN.getCode())
                        .and("IsComplate").is(false)
        );
        Update update = new Update()
                .set("Status", status)
                .set("ErrCount", 0)
                .set("Desc", "");
        findOneAndUpdate(query, update);
    }

    /**
     * 修改执行状态（异步）
     */
    public void modifyStatus(Long id, ExportExcelStatus status, String desc, boolean isComplate) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update;
        if (isComplate) {
            update = new Update()
                    .set("Status", status.getCode())
                    .set("Desc", desc)
                    .set("IsComplate", isComplate);
        } else {
            update = new Update()
                    .set("Status", status.getCode())
                    .set("Desc", desc);
        }
        findOneAndUpdate(query, update);
    }

    // ========== 同步方法 ==========

    /**
     * 查询生存码的数据（同步）
     */
    public List<GenerateQRCode> getListSync() {
        Query query = new Query(
                Criteria.where("IsComplate").is(false)
                        .and("Status").is(ExportExcelStatus.QUEUE.getCode())
        );
        return getList(query);
    }

    /**
     * 把排队中更改为导出中（同步）
     */
    public boolean modifyStatusQueue(Long id, ExportExcelStatus status) {
        Query query = new Query(
                Criteria.where("_id").is(id)
                        .and("Status").is(ExportExcelStatus.QUEUE.getCode())
        );
        Update update = new Update().set("Status", status.getCode());
        return findOneAndUpdate(query, update) != null;
    }

    /**
     * 修改状态（同步）
     */
    public boolean modifyState(Long id, String desc, boolean isComplate) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("IsComplate", isComplate)
                .set("Desc", desc);
        return findOneAndUpdate(query, update) != null;
    }

    /**
     * 修改执行状态（同步）
     */
    public boolean modifyStatusSync(Long id, String desc, ExportExcelStatus status, boolean isComplate) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update;
        if (isComplate) {
            update = new Update()
                    .set("Status", status.getCode())
                    .set("Desc", desc)
                    .set("IsComplate", true)
                    .set("IsBackGroudOpe", false);
        } else {
            update = new Update()
                    .set("Status", status.getCode())
                    .set("Desc", desc);
        }
        return findOneAndUpdate(query, update) != null;
    }
}
