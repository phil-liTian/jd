package com.jd.mallcoo.service.core.repository.rule;

import com.jd.mallcoo.enums.State;
import com.jd.mallcoo.enums.basic.CreateLevelType;
import com.jd.mallcoo.enums.basic.LevelType;
import com.jd.mallcoo.enums.logz.LogType;
import com.jd.mallcoo.pojo.logz.OperatingLog;
import com.jd.mallcoo.pojo.rule.PutInCouponManage;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetAllPutByPageParam;
import com.jd.mallcoo.service.contract.dto.v1.putin.entity.PutInCouponEntity;
import com.jd.mallcoo.service.core.repository.base.CouponBaseRepository;
import com.jd.mallcoo.service.core.repository.logz.OperatingLogRepository;
import com.mongodb.WriteConcern;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Date;
import java.util.List;

/**
 * 投放表 - 仓储
 */
@Repository
public class PutInCouponManageRepository extends CouponBaseRepository<PutInCouponManage, Long> {

    /**
     * 数据操作日志仓储
     */
    private final OperatingLogRepository operatingRepo;

    /**
     * 构造函数
     *
     * @param operatingLogRepository 数据操作日志仓储
     */
    public PutInCouponManageRepository(OperatingLogRepository operatingLogRepository) {
        this.operatingRepo = operatingLogRepository;
    }

    /**
     * 根据ID集合获取对应的投放信息集合【发券接口专用】
     *
     * @param mallID  商场ID
     * @param groupID 集团ID
     * @param ids     投放ID集合
     * @return
     */
    public List<PutInCouponManage> getListByIDsForSend(long mallID, long groupID, List<Long> ids) {
        Query query = new Query(Criteria.where("_id").in(ids));
        // 注：发券接口一定有MallID，但可能发的是集团券，所以需要优先获取集团券数据
        if (groupID > 0) {
            query.addCriteria(Criteria.where("GroupID").is(groupID)
                    .and("LevelType").is(LevelType.Group.getCode())
                    .and("CreateLevelType").is(CreateLevelType.OneSelf.getCode()));
        } else {
            query.addCriteria(Criteria.where("MallID").is(mallID));
        }
        query.fields().exclude("PutInChannelNo").exclude("PutInChannelName")
                .exclude("CreateID").exclude("CreateName").exclude("CreateTime")
                .exclude("UpdateID").exclude("UpdateName").exclude("UpdateTime");

        return super.getList(query);
    }

    /**
     * 根据ID集合获取对应的投放信息集合
     *
     * @param mallID  商场ID
     * @param groupID 集团ID
     * @param ids     投放ID集合
     * @return
     */
    public List<PutInCouponManage> getListByIDs(long mallID, long groupID, List<Long> ids) {
        Query query = new Query(Criteria.where("_id").in(ids));
        if (mallID > 0) {
            query.addCriteria(Criteria.where("MallID").is(mallID));
        } else {
            query.addCriteria(Criteria.where("GroupID").is(groupID)
                    .and("LevelType").is(LevelType.Group.getCode())
                    .and("CreateLevelType").is(CreateLevelType.OneSelf.getCode()));
        }
        query.fields().exclude("PutInChannelNo").exclude("PutInChannelName")
                .exclude("CreateID").exclude("CreateName").exclude("CreateTime")
                .exclude("UpdateID").exclude("UpdateName").exclude("UpdateTime");

        return super.getList(query);
    }

    /**
     * 根据ID集合获取对应的投放信息集合
     *
     * @param ids 投放ID集合
     * @return
     */
    public List<PutInCouponManage> getListByIDs(List<Long> ids) {
        Query query = new Query(Criteria.where("_id").in(ids));
        query.fields().exclude("PutInChannelNo").exclude("PutInChannelName")
                .exclude("CreateID").exclude("CreateName").exclude("CreateTime")
                .exclude("UpdateID").exclude("UpdateName").exclude("UpdateTime");

        return super.getList(query);
    }

    /**
     * 根据ID获取对应的投放信息
     *
     * @param mallID  商场ID
     * @param groupID 集团ID
     * @param id      投放ID（主键ID）
     * @return
     */
    public PutInCouponManage getByID(long mallID, long groupID, long id) {
        Query query = new Query(Criteria.where("_id").is(id));
        if (mallID > 0) {
            query.addCriteria(Criteria.where("MallID").is(mallID));
        } else {
            query.addCriteria(Criteria.where("GroupID").is(groupID)
                    .and("LevelType").is(LevelType.Group.getCode())
                    .and("CreateLevelType").is(CreateLevelType.OneSelf.getCode()));
        }
        query.fields().exclude("PutInChannelNo").exclude("PutInChannelName")
                .exclude("CreateID").exclude("CreateName").exclude("CreateTime")
                .exclude("UpdateID").exclude("UpdateName").exclude("UpdateTime");

        return super.get(query);
    }

    /**
     * 获取指定投放数据集合【投放删除库存专用】
     *
     * @param mallID  商场ID
     * @param groupID 集团ID
     * @param ids     投放ID集合
     * @return
     */
    public List<PutInCouponManage> getListByPutInDelete(long mallID, long groupID, List<Long> ids) {
        Query query = new Query(Criteria.where("_id").in(ids));
        if (mallID > 0) {
            query.addCriteria(Criteria.where("MallID").is(mallID));
        } else {
            query.addCriteria(Criteria.where("GroupID").is(groupID));
        }
        // 设置投影，排除不必要字段
        query.fields().exclude("PutInChannelNo").exclude("PutInChannelName")
                .exclude("CreateID").exclude("CreateName").exclude("CreateTime")
                .exclude("UpdateID").exclude("UpdateName").exclude("UpdateTime");

        return super.getList(query);
    }

    /**
     * 修改券投放状态状态
     *
     * @param id           投放ID
     * @param mallID       商场ID
     * @param groupID      集团ID
     * @param userID       操作人ID
     * @param userName     操作人姓名
     * @param currentState 当前状态
     * @param state        目标状态
     * @return
     */
    public PutInCouponManage updatePutInCouponState(long id, long mallID, long groupID, long userID,
                                                    String userName, State currentState, State state) {
        Query query = new Query(Criteria.where("_id").is(id).and("State").is(currentState.getCode()));
        Update update = new Update().set("State", state.getCode())
                .set("UpdateID", userID)
                .set("UpdateName", userName)
                .set("UpdateTime", LocalDateTime.now());
        PutInCouponManage data = super.findOneAndUpdate(query, update);

        // 新增日志
        operatingRepo.add(new OperatingLog(
                "把ID为【" + id + "】的数据状态改为" + state.getDesc(),
                groupID,
                mallID,
                userID,
                userName,
                LocalDateTime.now(),
                "PutInCouponManage",
                LogType.Delete.getCode()
        ));
        return data;
    }

    /**
     * 修改卡券投放库存
     *
     * @param id           投放ID
     * @param storeCount   此处的库存数据是从修改投放状态的时候返回的
     * @param mallID       商场ID
     * @param groupID      集团ID
     * @param userID       操作人ID
     * @param userName     操作人姓名
     * @param currentState 当前状态
     * @return
     */
    public PutInCouponManage modifyPutInConponStock(long id, int storeCount, long mallID, long groupID,
                                                    long userID, String userName, State currentState) {
        Query query = new Query(Criteria.where("_id").is(id).and("State").is(currentState.getCode()));
        Update update = new Update().inc("StoreCount", storeCount).inc("StoreOverGount", storeCount);
        PutInCouponManage data = super.get(query);

        // 新增日志
        operatingRepo.add(new OperatingLog(
                "对ID为【" + id + "】的数据【库存、剩余库存】进行操作，增加【" + storeCount + "】",
                groupID,
                mallID,
                userID,
                userName,
                LocalDateTime.now(),
                "PutInCouponManage",
                LogType.UpdateStoreCount.getCode()
        ));
        return data;
    }

    /**
     * 修改卡券投放数据，包括库存
     *
     * @param entity   修改投放入参实体
     * @param mallID   商场ID
     * @param groupID  集团ID
     * @param userID   操作人ID[后台用户]
     * @param userName 操作人名称[后台用户]
     * @return
     */
    public PutInCouponManage modifyPutInCoupon(PutInCouponEntity entity, long mallID, long groupID,
                                               long userID, String userName) {
        PutInCouponManage picm = new PutInCouponManage();
        LocalDateTime date = LocalDateTime.now();
        String errorMessage = "";
        PutInCouponManage contentAfter = new PutInCouponManage();
        try {
            Query query = new Query(Criteria.where("_id").is(entity.getID()).and("State").is(State.Normal.getCode()));
            if (mallID > 0) {
                query.addCriteria(Criteria.where("MallID").is(mallID));
            } else {
                query.addCriteria(Criteria.where("GroupID").is(groupID)
                        .and("LevelType").is(LevelType.Group.getCode())
                        .and("CreateLevelType").is(CreateLevelType.OneSelf.getCode()));
            }

            contentAfter = super.get(query);

            if (entity.getStoreCount() < 0) {
                query.addCriteria(Criteria.where("StoreCount").gte(Math.abs(entity.getStoreCount()))
                        .and("StoreOverGount").gte(Math.abs(entity.getStoreCount())));
            }
            Update update = new Update()
                    .inc("StoreCount", entity.getStoreCount())
                    .inc("StoreOverGount", entity.getStoreCount())
                    .set("UpdateID", userID)
                    .set("UpdateName", userName)
                    .set("UpdateTime", date)
                    .set("EPMaxGet", entity.getEPMaxGet())
                    .set("EDMaxGet", entity.getEDMaxGet())
                    .set("EPEDMaxGet", entity.getEPEDMaxGet())
                    .set("IsEPMaxGetInfinite", entity.getIsEPMaxGetInfinite())
                    .set("IsEDMaxGetInfinite", entity.getIsEDMaxGetInfinite())
                    .set("IsEPEDMaxGetInfinite", entity.getIsEPEDMaxGetInfinite());

            // 第三方投放ID相关字段更新
            if (entity.getThirdPartyID() != null && !entity.getThirdPartyID().toString().isEmpty()) {
                update.set("ThirdPartyID", entity.getThirdPartyID());
            }
            if (entity.getThirdPartyName() != null && !entity.getThirdPartyName().isEmpty()) {
                update.set("ThirdPartyName", entity.getThirdPartyName());
            }
            if (entity.getThirdPartyItemID() != null && !entity.getThirdPartyItemID().toString().isEmpty()) {
                update.set("ThirdPartyItemID", entity.getThirdPartyItemID());
            }

            picm = super.findOneAndUpdate(query, update);
        } catch (Exception ex) {
            errorMessage = ex.getMessage();
            return null;
        } finally {
            // 新增日志
            operatingRepo.add(new OperatingLog(
                    picm,
                    contentAfter,
                    errorMessage,
                    groupID,
                    mallID,
                    userID,
                    userName,
                    date,
                    "PutInCouponManage",
                    LogType.UpdateStoreCount.getCode()
            ));
        }
        return picm;
    }

    /**
     * 新增卡券投放
     *
     * @param picm 投放券管理实体
     * @return
     */
    public long addPutInCoupon(PutInCouponManage picm) {
        insert(picm, WriteConcern.ACKNOWLEDGED);
        // 新增日志
        operatingRepo.add(new OperatingLog(
                picm,
                picm.getGroupID(),
                picm.getMallID(),
                picm.getUpdateID(),
                picm.getUpdateName(),
                picm.getUpdateTime(),
                "PutInCouponManage",
                LogType.Add.getCode()
        ));
        return picm.getId();
    }

    /**
     * 重置库存
     *
     * @param entity   投放券模板实体
     * @param mallID   商场ID
     * @param groupID  集团ID
     * @param userID   操作人ID
     * @param userName 操作人姓名
     * @return
     */
    public PutInCouponManage resettingStock(PutInCouponEntity entity, long mallID, long groupID,
                                            long userID, String userName) {
        // 修改库存状态
        PutInCouponManage picm = updatePutInCouponState(entity.getID(), mallID, groupID, userID, userName, State.Normal, State.Deleted);
        // 判断是否修改成功
        if (picm == null) {
            return null;
        }

        // 判断是否还需要重置
        if (picm.getStoreOverGount() < 1) {
            return picm;
        }
        int storeOverGount = picm.getStoreOverGount();
        // 重置库存
        PutInCouponManage data = modifyPutInConponStock(entity.getID(), -picm.getStoreOverGount(), mallID, groupID, userID, userName, State.Deleted);
        data.setStoreOverGount(storeOverGount);
        return data;
    }

    /**
     * 重置库存回滚
     *
     * @param entity   投放券模板实体
     * @param mallID   商场ID
     * @param groupID  集团ID
     * @param userID   操作人ID
     * @param userName 操作人姓名
     * @return
     */
    public PutInCouponManage resettingStockRollBack(PutInCouponEntity entity, long mallID, long groupID,
                                                    long userID, String userName) {
        // 修改库存状态
        PutInCouponManage picm = updatePutInCouponState(entity.getID(), mallID, groupID, userID, userName, State.Deleted, State.Normal);

        // 重置库存回滚
        modifyPutInConponStock(entity.getID(), entity.getStoreCount(), mallID, groupID, userID, userName, State.Normal);

        return picm;
    }

    /**
     * 获取指定券模板下所有正常的投放数据
     *
     * @param mallID 商场ID
     * @param ruleID 券模板ID
     * @return
     */
    public List<PutInCouponManage> getAllByRule(long mallID, long ruleID) {
        Query query = new Query(Criteria.where("MallID").is(mallID)
                .and("CouponCenterRuleID").is(ruleID)
                .and("State").ne(State.Deleted.getCode()));
        query.fields().exclude("PutInChannelNo").exclude("PutInChannelName")
                .exclude("CreateID").exclude("CreateName")
                .exclude("UpdateID").exclude("UpdateName").exclude("UpdateTime");

        return super.getList(query);
    }

    /**
     * 分页获取指定商场下所有正常的投放数据
     *
     * @param request 请求参数
     * @return
     */
    public List<PutInCouponManage> getAllByPage(GetAllPutByPageParam request) {
        Query query = new Query(Criteria.where("MallID").is(request.getMallID())
                .and("State").ne(State.Deleted.getCode()));
        query.fields().exclude("PutInChannelNo").exclude("PutInChannelName")
                .exclude("CreateID").exclude("CreateName")
                .exclude("UpdateID").exclude("UpdateName").exclude("UpdateTime");
        int skipCount = (request.getPageIndex() - 1) * request.getPageSize();
        query.skip(skipCount).limit(request.getPageSize());

        return super.getList(query);
    }

    
}



