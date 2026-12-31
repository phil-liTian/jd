package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.common.enums.maintenance.MaintenanceStatus;
import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.maintenance.Maintenance;
import com.jd.mallcoo.mp.pojo.entity.maintenance.MaintenanceHistory;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.AbstractMap;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;

@Repository
public class MaintenanceRepo extends SPMallBaseRepository<Maintenance, Long> {

    public Maintenance findByMallId(Long mallId) {
        Query query = new Query(Criteria.where("MallID").is(mallId));
        return getMongoTemplate().findOne(query, getEntityClass());
    }

    public List<Maintenance> findByMallIdIn(List<Long> mallIdList) {
        if (mallIdList == null || mallIdList.isEmpty()) {
            return new ArrayList<>();
        }
        Query query = new Query(Criteria.where("MallID").in(mallIdList));
        return getMongoTemplate().find(query, getEntityClass());
    }

    public List<Maintenance> findAll() {
        return getMongoTemplate().findAll(getEntityClass());
    }

    public Map.Entry<List<Maintenance>, Long> getList(String areaId, Long mallId, Boolean isEmergencyDelay, 
            com.jd.mallcoo.mp.common.enums.maintenance.MaintenanceStatus status, LocalDateTime stopStartTime, 
            LocalDateTime stopEndTime, Integer mallType, int pageIndex, int pageSize) {
        Query query = new Query();
        
        if (areaId != null && !areaId.isEmpty()) {
            query.addCriteria(Criteria.where("AreaID").is(Long.parseLong(areaId)));
        }
        if (mallId != null && mallId > 0) {
            query.addCriteria(Criteria.where("MallID").is(mallId));
        }
        if (isEmergencyDelay != null) {
            query.addCriteria(Criteria.where("IsEmergencyDelay").is(isEmergencyDelay));
        }
        if (status != null) {
            query.addCriteria(Criteria.where("Status").is(status.getCode()));
        }
        if (stopStartTime != null) {
            query.addCriteria(Criteria.where("CreateTime").gte(stopStartTime));
        }
        if (stopEndTime != null) {
            query.addCriteria(Criteria.where("EndTime").lte(stopEndTime));
        }
        if (mallType != null && mallType > 0) {
            query.addCriteria(Criteria.where("MallType").is(mallType));
        }
        
        long count = getMongoTemplate().count(query, getEntityClass());
        
        query.with(Sort.by(Sort.Order.desc("ID")));
        query.skip((long) (pageIndex - 1) * pageSize).limit(pageSize);
        
        List<Maintenance> list = getMongoTemplate().find(query, getEntityClass());
        return new AbstractMap.SimpleEntry<>(list, count);
    }

    public Maintenance maintenanceModify(Maintenance entity) {
        Query query = new Query(Criteria.where("_id").is(entity.getId()));
        Update update = new Update()
                .set("MallName", entity.getMallName())
                .set("AreaID", entity.getAreaId())
                .set("City", entity.getCity())
                .set("Address", entity.getAddress())
                .set("Period", entity.getPeriod())
                .set("LinkMan", entity.getLinkMan())
                .set("Mobile", entity.getMobile())
                .set("Email", entity.getEmail())
                .set("Grade", entity.getGrade())
                .set("Renewal", entity.getRenewal())
                .set("Amount", entity.getAmount())
                .set("Maintenancer", entity.getMaintenancer())
                .set("Operator", entity.getOperator())
                .set("UpdateTime", entity.getUpdateTime())
                .set("UpdatorID", entity.getUpdatorId())
                .set("Updator", entity.getUpdator());
        
        return getMongoTemplate().findAndModify(query, update, getEntityClass());
    }

    public void modifyByMallId(Long mallId, String name, String city, String address) {
        Query query = new Query(Criteria.where("MallID").is(mallId));
        Update update = new Update()
                .set("MallName", name)
                .set("City", city)
                .set("Address", address);
        getMongoTemplate().updateMulti(query, update, getEntityClass());
    }

    /**
     * 修改商场状态时同步修改维保的商场状态
     * 对应C#: ModifyMaintenanceMallStatus
     * @param mallId 商场ID
     * @param mallStatus 商场状态
     * @param updatorID 修改人ID
     * @param updator 修改人名称
     * @return 修改后的维保实体
     */
    public Maintenance modifyMaintenanceMallStatus(Long mallId, Integer mallStatus, Long updatorID, String updator) {
        Query query = new Query(Criteria.where("MallID").is(mallId));
        Update update = new Update()
                .set("MallStatus", mallStatus)
                .set("UpdatorID", updatorID)
                .set("Updator", updator)
                .set("UpdateTime", LocalDateTime.now());
        return getMongoTemplate().findAndModify(query, update, getEntityClass());
    }

    public MaintenanceHistory applyRenewal(MaintenanceHistory historyEn, Integer operationType, String desc, String contractNumber) {
        Maintenance maintenanceEn = findById(historyEn.getMaintenanceId());
        if (maintenanceEn == null) {
            return null;
        }

        LocalDateTime now = LocalDateTime.now();
        LocalDateTime startTime = maintenanceEn.getActualEndTime();
        LocalDateTime endTime = null;

        if (operationType == 1) {
            if (startTime == null || startTime.isBefore(now)) {
                return null;
            }
            int years = historyEn.getUnitCount() != null ? historyEn.getUnitCount() : 1;
            endTime = startTime.plusYears(years);
        } else if (operationType == 2) {
            int days = historyEn.getUnitCount() != null ? historyEn.getUnitCount() : 30;
            if (maintenanceEn.getEndTime() != null) {
                endTime = maintenanceEn.getEndTime().plusDays(days);
            }
        }

        if (endTime != null) {
            Query query = new Query(Criteria.where("_id").is(maintenanceEn.getId()));
            Update update = new Update()
                    .set("Status", operationType == 1 ? MaintenanceStatus.RENEWAL_AUDIT.getCode() : MaintenanceStatus.DELAY_AUDIT.getCode())
                    .set("NextActualStartTime", startTime)
                    .set("NextActualEndTime", endTime)
                    .set("UpdateTime", now);
            getMongoTemplate().updateFirst(query, update, getEntityClass());
        }

        return historyEn;
    }

    public boolean urgentExpired(Long id, LocalDateTime endTime) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("EndTime", endTime)
                .set("IsEmergencyDelay", true)
                .set("UpdateTime", LocalDateTime.now());
        Maintenance result = getMongoTemplate().findAndModify(query, update, getEntityClass());
        return result != null;
    }

    public Map.Entry<Boolean, String> maintenanceAudit(Maintenance entity, boolean auditResult) {
        Maintenance maintenanceEn = findById(entity.getId());
        if (maintenanceEn == null) {
            return new AbstractMap.SimpleEntry<>(false, "参数有误");
        }

        LocalDateTime now = LocalDateTime.now();
        Query query = new Query(Criteria.where("_id").is(entity.getId()));
        Update update = new Update()
                .set("UpdateTime", entity.getUpdateTime())
                .set("UpdatorID", entity.getUpdatorId())
                .set("Updator", entity.getUpdator());

        if (auditResult) {
            update.set("Status", MaintenanceStatus.NORMAL.getCode())
                  .set("ActualEndTime", maintenanceEn.getNextActualEndTime())
                  .set("EndTime", maintenanceEn.getNextActualEndTime())
                  .set("NextActualStartTime", null)
                  .set("NextActualEndTime", null);
        } else {
            update.set("Status", MaintenanceStatus.NORMAL.getCode())
                  .set("NextActualStartTime", null)
                  .set("NextActualEndTime", null);
        }

        getMongoTemplate().updateFirst(query, update, getEntityClass());
        return new AbstractMap.SimpleEntry<>(true, "");
    }

    public Map.Entry<Boolean, String> expiredAudit(Maintenance entity, boolean auditResult) {
        Maintenance maintenanceEn = findById(entity.getId());
        if (maintenanceEn == null) {
            return new AbstractMap.SimpleEntry<>(false, "参数有误");
        }

        Query query = new Query(Criteria.where("_id").is(entity.getId()));
        Update update = new Update()
                .set("UpdateTime", entity.getUpdateTime())
                .set("UpdatorID", entity.getUpdatorId())
                .set("Updator", entity.getUpdator());

        if (auditResult) {
            update.set("Status", MaintenanceStatus.NORMAL.getCode())
                  .set("EndTime", entity.getNextActualEndTime());
        } else {
            update.set("Status", MaintenanceStatus.NORMAL.getCode());
        }

        getMongoTemplate().updateFirst(query, update, getEntityClass());
        return new AbstractMap.SimpleEntry<>(true, "");
    }

    public boolean forcedDisuse(Long id) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("IsForcedDisuse", true)
                .set("Status", MaintenanceStatus.FORCED_DISUSE.getCode())
                .set("UpdateTime", LocalDateTime.now());
        Maintenance result = getMongoTemplate().findAndModify(query, update, getEntityClass());
        return result != null;
    }

    public boolean forcedOpening(Long id) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("IsForcedDisuse", false)
                .set("Status", MaintenanceStatus.NORMAL.getCode())
                .set("UpdateTime", LocalDateTime.now());
        Maintenance result = getMongoTemplate().findAndModify(query, update, getEntityClass());
        return result != null;
    }

    public boolean modifyRelationStartTime(Long mallId, boolean isRelationStartTime) {
        Query query = new Query(Criteria.where("MallID").is(mallId));
        Update update = new Update()
                .set("IsNotRelationStartTime", isRelationStartTime)
                .set("UpdateTime", LocalDateTime.now());
        Maintenance result = getMongoTemplate().findAndModify(query, update, getEntityClass());
        return result != null;
    }

    public boolean updateMallStatus(Long id, Integer mallStatus, Integer mallType, Long updatorId, String updator) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("MallStatus", mallStatus)
                .set("MallType", mallType)
                .set("UpdatorID", updatorId)
                .set("Updator", updator)
                .set("UpdateTime", LocalDateTime.now());
        Maintenance result = getMongoTemplate().findAndModify(query, update, getEntityClass());
        return result != null;
    }

    public Maintenance modifyMaintenance(Long id, LocalDateTime startTime, LocalDateTime endTime, 
            LocalDateTime onlineTime, Long updatorId, String updator) {
        Query query = new Query(Criteria.where("_id").is(id));
        Update update = new Update()
                .set("StartTime", startTime)
                .set("EndTime", endTime)
                .set("OnlineTime", onlineTime)
                .set("UpdatorID", updatorId)
                .set("Updator", updator)
                .set("UpdateTime", LocalDateTime.now());
        return getMongoTemplate().findAndModify(query, update, getEntityClass());
    }

    public void deleteByMallId(Long mid) {
            Query query= Query.query(Criteria.where("MallID").is(mid));
            Update update = Update.update("Status", MaintenanceStatus.DEACTIVATED.getCode())
                    .update("UpdateTime", LocalDateTime.now());
            updateOne(query,update);
    }
}