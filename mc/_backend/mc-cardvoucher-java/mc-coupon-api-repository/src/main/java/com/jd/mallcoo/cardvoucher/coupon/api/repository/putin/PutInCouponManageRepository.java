package com.jd.mallcoo.cardvoucher.coupon.api.repository.putin;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.dto.v1.putin.entity.PutInCouponEntity;
import com.jd.mallcoo.cardvoucher.entity.rule.PutInCouponManage;
import com.jd.mallcoo.cardvoucher.enums.Basic.CreateLevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.LevelType;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.log.OperatingLogRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 投放券管理仓储
 * 对应 C#: PutInCouponManageRepositoryAsync (Mc.Coupon.API.Repository.PutIn)
 */
@Repository
public class PutInCouponManageRepository extends CardVoucherBaseRepository<PutInCouponManage, Long> {

   @Autowired
    private OperatingLogRepository operatingLogRepository;

    /**
     * 通过券投放ID集合查询券投放数据集合【发券接口专用】
     */
    public List<PutInCouponManage> getListForSend(List<Long> idList) {
        QueryWrapper<PutInCouponManage> qw = new QueryWrapper<>();
        qw.eq("State", State.Normal.getCode()).in("id", idList);
        return getList(qw);
    }

    /**
     * 操作剩余库存【发券接口使用】
     */
    public PutInCouponManage operatingStoreOverCount(long picmID, long mallID, long groupID, int storeCount) {
        UpdateWrapper<PutInCouponManage> uw = new UpdateWrapper<>();
        uw.eq("id", picmID).eq("State", State.Normal.getCode());

        if (groupID > 0) {
            uw.eq("GroupID", groupID)
                    .eq("LevelType", LevelType.Group.getCode())
                    .eq("CreateLevelType", CreateLevelType.OneSelf.getCode());
        } else {
            uw.eq("MallID", mallID);
        }

        if (storeCount < 0) {
            uw.ge("StoreOverGount", Math.abs(storeCount));
        }

        uw.setSql("StoreOverGount=StoreOverGount+" + storeCount);

        QueryWrapper<PutInCouponManage> readQw = new QueryWrapper<>();
        readQw.eq("id", picmID);

        return findOneAndUpdate(readQw, uw);
    }

    /**
     * 操作领取撤销库存
     */
    public void operatingCancelCount(long picmID, long mallID, int count) {
        UpdateWrapper<PutInCouponManage> uw = new UpdateWrapper<>();
        uw.eq("id", picmID).eq("MallID", mallID).eq("State", State.Normal.getCode());

        if (count < 0) {
            uw.ge("CancelCount", Math.abs(count));
        }

        uw.setSql("CancelCount=CancelCount+" + count);
        updateOne(uw);
    }

    /**
     * 修改券投放状态状态
     */
    public PutInCouponManage updatePutInCouponState(long id, long mallID, long userID, String userName, State currentState, State state) {
        QueryWrapper<PutInCouponManage> readQw = new QueryWrapper<>();
        readQw.eq("id", id);
        UpdateWrapper<PutInCouponManage> uw = new UpdateWrapper<>();
        uw.eq("id", id).eq("State", currentState.getCode())
                .set("State", state.getCode());

        PutInCouponManage data = findOneAndUpdate(readQw, uw);

        // 新增日志
        if (data != null) {
            operatingLogRepository.addLog(mallID, userID, userName, LogType.Delete,
                    "把ID为【" + id + "】的数据状态改为" + state.getDesc(), "", PutInCouponManage.class.getSimpleName());
        }

        return data;
    }

    /**
     * 修改卡券投放库存
     */
    public PutInCouponManage modifyPutInConponStock(long id, int storeCount, long mallID, long userID, String userName, State currentState) {
        QueryWrapper<PutInCouponManage> readQw = new QueryWrapper<>();
        readQw.eq("id", id);
        UpdateWrapper<PutInCouponManage> uw = new UpdateWrapper<>();
        uw.eq("id", id).eq("State", currentState.getCode())
                .setSql("StoreCount=StoreCount+" + storeCount)
                .setSql("StoreOverGount=StoreOverGount+" + storeCount);

        PutInCouponManage data = findOneAndUpdate(readQw, uw);

        // 新增日志
        if (data != null) {
            operatingLogRepository.addLog(mallID, userID, userName, LogType.UpdateStoreCount,
                    "对ID为【" + id + "】的数据【库存、剩余库存】进行操作，增加【" + storeCount + "】",
                    "", PutInCouponManage.class.getSimpleName());
        }

        return data;
    }

    /**
     * 修改卡券投放数据，包括库存
     */
    public PutInCouponManage modifyPutInCoupon(PutInCouponEntity entity, long mallID, long userID, String userName) {
        PutInCouponManage picm = new PutInCouponManage();
        LocalDateTime date = LocalDateTime.now();
        String errorMessage = "";
        PutInCouponManage contentAfter = null;

        try {
            QueryWrapper<PutInCouponManage> getQw = new QueryWrapper<>();
            getQw.eq("id", entity.getId()).eq("MallID", mallID).eq("State", State.Normal.getCode());
            contentAfter = get(getQw);

            UpdateWrapper<PutInCouponManage> uw = new UpdateWrapper<>();
            uw.eq("id", entity.getId()).eq("MallID", mallID).eq("State", State.Normal.getCode());

            if (entity.getStoreCount() < 0) {
                uw.ge("StoreCount", Math.abs(entity.getStoreCount()))
                       .ge("StoreOverGount", Math.abs(entity.getStoreCount()));
            }

            uw.setSql("StoreCount=StoreCount+" + entity.getStoreCount())
                    .setSql("StoreOverGount=StoreOverGount+" + entity.getStoreCount())
                    .set("UpdateID", userID)
                    .set("UpdateName", userName)
                    .set("UpdateTime", date)
                    .set("EPMaxGet", entity.getEPMaxGet())
                    .set("EDMaxGet", entity.getEDMaxGet())
                    .set("EPEDMaxGet", entity.getEPEDMaxGet())
                    .set("IsEPMaxGetInfinite", entity.getIsEPMaxGetInfinite())
                    .set("IsEDMaxGetInfinite", entity.getIsEDMaxGetInfinite())
                    .set("IsEPEDMaxGetInfinite", entity.getIsEPEDMaxGetInfinite());

            QueryWrapper<PutInCouponManage> readQw = new QueryWrapper<>();
            readQw.eq("id", entity.getId());
            picm = findOneAndUpdate(readQw, uw);
        } catch (Exception ex) {
            errorMessage = ex.getMessage();
            return null;
        } finally {
            // 新增日志
            operatingLogRepository.addLogWithContent(mallID, userID, userName, LogType.UpdateStoreCount,
                     "contentAfter", errorMessage, PutInCouponManage.class.getSimpleName());
        }

        return picm;
    }

    /**
     * 新增卡券投放
     */
    public long addPutInCoupon(PutInCouponManage picm) {
        insert(picm);

        // 新增日志
        operatingLogRepository.addLogWithContent(picm.getMallID(), picm.getUpdateID(), picm.getUpdateName(),
                LogType.Add, "picm", null, PutInCouponManage.class.getSimpleName());

        return picm.getId();
    }

    /**
     * 重置库存
     */
    public PutInCouponManage resettingStock(PutInCouponEntity entity, long mallID, long userID, String userName) {
        PutInCouponManage picm = updatePutInCouponState(entity.getId(), mallID, userID, userName, State.Normal, State.Deleted);

        if (picm == null) {
            return null;
        }

        if (picm.getStoreOverGount() < 1) {
            return picm;
        }

        int storeOverGount = picm.getStoreOverGount();

        PutInCouponManage data = modifyPutInConponStock(entity.getId(), -picm.getStoreOverGount(), mallID, userID, userName, State.Deleted);
        if (data != null) {
            data.setStoreOverGount(storeOverGount);
        }

        return data;
    }

    /**
     * 重置库存回滚
     */
    public void resettingStockRollBack(PutInCouponEntity entity, long mallID, long userID, String userName) {
        updatePutInCouponState(entity.getId(), mallID, userID, userName, State.Deleted, State.Normal);
        modifyPutInConponStock(entity.getId(), entity.getStoreCount(), mallID, userID, userName, State.Normal);
    }

    /**
     * 通过投放券模板ID集合获取券投放详情集合
     */
    public List<PutInCouponManage> getList(List<Long> idList) {
        QueryWrapper<PutInCouponManage> qw = new QueryWrapper<>();
        qw.in("id", idList);
        return getList(qw);
    }

    /**
     * 通过商场ID和投放券模板ID集合获取券投放详情集合
     */
    public List<PutInCouponManage> getList(long mallID, List<Long> idList) {
        QueryWrapper<PutInCouponManage> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID).in("id", idList);
        return getList(qw);
    }

    /**
     * 根据ID集合获取其对应的投放信息集合
     */
    public List<PutInCouponManage> getListByIDs(long mallID, List<Long> ids) {
        QueryWrapper<PutInCouponManage> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID).in("id", ids);
        return getList(qw);
    }

    /**
     * 根据ID集合获取其对应的投放信息集合
     */
    public List<PutInCouponManage> getListByIDs(List<Long> ids) {
        QueryWrapper<PutInCouponManage> qw = new QueryWrapper<>();
        qw.in("id", ids);
        return getList(qw);
    }

    /**
     * 通过投放券ID集合和商场ID查询投放券的剩余库存【投放规则编辑-删除投放专用】
     */
    public List<PutInCouponManage> getListForDeletePutIn(List<Long> deleteRuleIds, long mallID) {
        QueryWrapper<PutInCouponManage> qw = new QueryWrapper<>();
        qw.in("id", deleteRuleIds).eq("MallID", mallID);
        qw.select("id", "StoreOverGount");
        return getList(qw);
    }

    public List<PutInCouponManage> getListByMallIDAndChannelIDAndCVRID(long mallID, int channelID, long cvrID) {
        QueryWrapper<PutInCouponManage> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID).eq("PICID", channelID).eq("CVRID", cvrID);
        return getList(qw);
    }
}