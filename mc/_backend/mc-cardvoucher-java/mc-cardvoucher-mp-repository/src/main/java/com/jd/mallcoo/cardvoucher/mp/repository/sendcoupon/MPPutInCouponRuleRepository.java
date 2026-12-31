package com.jd.mallcoo.cardvoucher.mp.repository.sendcoupon;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.cardvoucher.common.utils.BaseNumberUtil;
import com.jd.mallcoo.cardvoucher.common.utils.TimeUtil;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.entity.log.OperatingLog;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInCouponRule;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInInfo;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.enums.SendCoupon.MPPutInState;
import com.jd.mallcoo.cardvoucher.enums.SendCoupon.MpPutInCouponType;
import com.jd.mallcoo.cardvoucher.mp.repository.log.OperatingLogRepository;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 后台发券模板表仓储
 * 对应 C#: MPPutInCouponRuleRepositoryAsync (Mc.CardVoucher.MP.Repository.SendCoupon)
 */
@Repository
public class MPPutInCouponRuleRepository extends CardVoucherBaseRepository<MPPutInCouponRule, Long> {

    private static final String TABLE_NAME = "MPPutInCouponRule";

    @Autowired
    private OperatingLogRepository operatingLogRepository;

    /**
     * 查询指定的后台发券模板
     *
     * @param id ID
     * @return 后台发券模板
     */
    public MPPutInCouponRule getByID(long id) {
        QueryWrapper<MPPutInCouponRule> qw = new QueryWrapper<>();
        qw.eq("id", id);
        return get(qw);
    }

    /**
     * @deprecated 使用 {@link #getByID(long)}
     */
    @Deprecated
    public MPPutInCouponRule getByID(long id, long mallID) {
        return getByID(id);
    }

    /**
     * 新增
     *
     * @param entity 后台发券模板
     */
    public void add(MPPutInCouponRule entity) {
        insert(entity);
        // TODO: Coupon_Ext.OperatingLog 表未建，暂注释
        // OperatingLog log = new OperatingLog();
        // log.setContentAfter(entity);
        // log.setMallID(entity.getMallID());
        // log.setOperatingID(entity.getCreateID());
        // log.setOperatingName(entity.getCreateName());
        // log.setOperatingTime(entity.getCreateTime());
        // log.setTableName(TABLE_NAME);
        // log.setType(LogType.Add.getCode());
        // operatingLogRepository.insert(log);
    }

    /**
     * 后台分页查询
     *
     * @param entity            后台发券模板实体
     * @param createTimeBegin   创建时间[开始]
     * @param createTimeEnd     创建时间[结束]
     * @param couponName        券名称
     * @param couponRuleNo      券编号
     * @param putInTimeEndBegin 投放结束时间[开始]
     * @param putInTimeEndEnd   投放结束时间[结束]
     * @param pageSize          数量
     * @param pageIndex         页数
     * @return Tuple(数据列表, 总数)
     */
    public Tuple getPageList(MPPutInCouponRule entity, LocalDateTime createTimeBegin, LocalDateTime createTimeEnd,
                             String couponName, String couponRuleNo, LocalDateTime putInTimeEndBegin,
                             LocalDateTime putInTimeEndEnd, int pageSize, int pageIndex) {
        QueryWrapper<MPPutInCouponRule> countQw = getSelectWhere(entity, createTimeBegin, createTimeEnd, couponName, couponRuleNo,
                putInTimeEndBegin, putInTimeEndEnd);
        long count = count(countQw);

        QueryWrapper<MPPutInCouponRule> qw = getSelectWhere(entity, createTimeBegin, createTimeEnd, couponName, couponRuleNo,
                putInTimeEndBegin, putInTimeEndEnd);
        int skip = (pageIndex - 1) * pageSize;
        qw.orderByDesc("UpdateTime");
        qw.last("LIMIT " + skip + ", " + pageSize);
        List<MPPutInCouponRule> dataList = getList(qw);
        return new Tuple(dataList, count);
    }

    /**
     * 获取查询条件
     *
     * @param entity            后台发券模板实体
     * @param createTimeBegin   创建时间[开始]
     * @param createTimeEnd     创建时间[结束]
     * @param couponName        券名称
     * @param couponRuleNo      券编号
     * @param putInTimeEndBegin 投放结束时间[开始]
     * @param putInTimeEndEnd   投放结束时间[结束]
     * @return 查询条件
     */
    private QueryWrapper<MPPutInCouponRule> getSelectWhere(MPPutInCouponRule entity, LocalDateTime createTimeBegin, LocalDateTime createTimeEnd,
                                                           String couponName, String couponRuleNo, LocalDateTime putInTimeEndBegin,
                                                           LocalDateTime putInTimeEndEnd) {
        QueryWrapper<MPPutInCouponRule> qw = new QueryWrapper<>();

        if (BaseNumberUtil.gtZero(entity.getId())) {
            qw.eq("id", entity.getId());
        }
        if (BaseNumberUtil.gtZero(entity.getCreateID())) {
            qw.eq("CreateID", entity.getCreateID());
        }
        if (entity.getTitle() != null && !entity.getTitle().isEmpty()) {
            qw.like("Title", entity.getTitle());
        }
        if (entity.getIsRightAway() != null) {
            qw.eq("IsRightAway", entity.getIsRightAway());
        }
        if (entity.getPutInState() != MPPutInState.None.getCode()) {
            if (entity.getPutInState() == MPPutInState.AllFail.getCode() ||
                    entity.getPutInState() == MPPutInState.PartSuccess.getCode() ||
                    entity.getPutInState() == MPPutInState.Success.getCode()) {
                qw.in("PutInState", MPPutInState.AllFail.getCode(), MPPutInState.PartSuccess.getCode(), MPPutInState.Success.getCode());
            } else {
                qw.eq("PutInState", entity.getPutInState());
            }
        }
        if (entity.getThirdType() != MpPutInCouponType.None.getCode()) {
            qw.eq("ThirdType", entity.getThirdType());
        }
        // PICMList 为 JSON 数组；兼容迁移数据 PascalCase 与 Fastjson 写入的 camelCase
        if (couponName != null && !couponName.isEmpty()) {
            qw.apply("JSON_SEARCH(PICMList, 'one', {0}, NULL, '$[*].CouponName', '$[*].couponName') IS NOT NULL",
                    "%" + couponName + "%");
        }
        if (couponRuleNo != null && !couponRuleNo.isEmpty()) {
            qw.apply("JSON_SEARCH(PICMList, 'one', {0}, NULL, '$[*].CouponRuleNo', '$[*].couponRuleNo') IS NOT NULL",
                    "%" + couponRuleNo + "%");
        }
        boolean hasCreateTimeBegin = createTimeBegin != null && createTimeBegin.isAfter(TimeUtil.getLocalDateTimeMin());
        boolean hasCreateTimeEnd = createTimeEnd != null && createTimeEnd.isAfter(TimeUtil.getLocalDateTimeMin());
        if (hasCreateTimeBegin && hasCreateTimeEnd && !createTimeEnd.isBefore(createTimeBegin)) {
            qw.ge("CreateTime", createTimeBegin).le("CreateTime", createTimeEnd);
        } else if (hasCreateTimeBegin) {
            qw.ge("CreateTime", createTimeBegin);
        } else if (hasCreateTimeEnd) {
            qw.le("CreateTime", createTimeEnd);
        }

        boolean hasPutInTimeEndBegin = putInTimeEndBegin != null && putInTimeEndBegin.isAfter(TimeUtil.getLocalDateTimeMin());
        boolean hasPutInTimeEndEnd = putInTimeEndEnd != null && putInTimeEndEnd.isAfter(TimeUtil.getLocalDateTimeMin());
        if (hasPutInTimeEndBegin && hasPutInTimeEndEnd && !putInTimeEndEnd.isBefore(putInTimeEndBegin)) {
            qw.ge("PutInTimeEnd", putInTimeEndBegin).le("PutInTimeEnd", putInTimeEndEnd);
        } else if (hasPutInTimeEndBegin) {
            qw.ge("PutInTimeEnd", putInTimeEndBegin);
        } else if (hasPutInTimeEndEnd) {
            qw.le("PutInTimeEnd", putInTimeEndEnd);
        }

        return qw;
    }

    /**
     * 更新券模板投放数据
     *
     * @param mppicrID    后台发券模板ID
     * @param mpPutInInfo 投放ID集合
     * @param title       后台发券模板标题
     * @param desc        后台发券备注
     * @param updateID    最后修改人ID
     * @param updateName  最后修改人姓名
     */
    public void updateCouponPutIn(long mppicrID, MPPutInInfo mpPutInInfo, String title, String desc,
                                  long updateID, String updateName) {
        MPPutInCouponRule rule = getByID(mppicrID);
        if (rule == null) {
            return;
        }
        List<MPPutInInfo> picmList = rule.getPicmList() == null ? new ArrayList<>() : new ArrayList<>(rule.getPicmList());
        picmList.add(mpPutInInfo);

        QueryWrapper<MPPutInCouponRule> readQw = new QueryWrapper<>();
        readQw.eq("id", mppicrID);

        UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
        uw.eq("id", mppicrID)
                .set("Title", title)
                .set("`Desc`", desc)
                .set("PICMList", JSON.toJSONString(picmList))
                .set("UpdateID", updateID)
                .set("UpdateName", updateName)
                .set("UpdateTime", LocalDateTime.now());
        findOneAndUpdate(readQw, uw);
    }

    public void updatePICMList(long mppicrID, List<MPPutInInfo> mpPutInInfoList,
                               long updateID, String updateName) {
        QueryWrapper<MPPutInCouponRule> readQw = new QueryWrapper<>();
        readQw.eq("id", mppicrID);

        UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
        uw.eq("id", mppicrID)
                .set("PICMList", mpPutInInfoList, "jdbcType=VARCHAR,typeHandler=com.jd.mallcoo.cardvoucher.entity.typehandler.MPPutInInfoListTypeHandler")
                .set("UpdateID", updateID)
                .set("UpdateName", updateName)
                .set("UpdateTime", LocalDateTime.now());
        findOneAndUpdate(readQw, uw);
    }

    /**
     * 查找并更新状态
     *
     * @param mallIDList 商场ID列表
     * @return 后台发券模板
     */
    public MPPutInCouponRule findAndUpdate(List<Long> mallIDList) {
        QueryWrapper<MPPutInCouponRule> readQw = new QueryWrapper<>();
        readQw.in("MallID", mallIDList).eq("PutInState", MPPutInState.Queue.getCode());

        UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
        uw.in("MallID", mallIDList).eq("PutInState", MPPutInState.Queue.getCode())
                .set("PutInState", MPPutInState.HaveInHand.getCode());
        return findOneAndUpdate(readQw, uw);
    }

    /**
     * 修改后台发券状态
     *
     * @param mppicrID   后台发券模板ID
     * @param putInState 后台发券状态
     * @param updateID   最后修改人ID
     * @param updateName 最后修改人姓名
     * @param mallID     商场ID
     * @return 后台发券模板
     */
    public MPPutInCouponRule updatePutInState(long mppicrID, MPPutInState putInState, long updateID,
                                              String updateName, long mallID) {
        UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
        uw.eq("id", mppicrID)
                .set("PutInState", putInState.getCode())
                .set("UpdateID", updateID)
                .set("UpdateName", updateName)
                .set("UpdateTime", LocalDateTime.now());

        switch (putInState) {
            case HaveInHand:
                uw.set("PutInTimeBegin", LocalDateTime.now());
                uw.eq("PutInState", MPPutInState.Queue.getCode());
                break;
            case Queue:
                uw.eq("PutInState", MPPutInState.Ready.getCode());
                break;
            case Lock:
                uw.eq("PutInState", MPPutInState.Ready.getCode());
                break;
            case Ready:
                uw.in("PutInState", MPPutInState.Lock.getCode(), MPPutInState.ThirdMPLoading.getCode());
                break;
            case AllFail:
            case PartSuccess:
            case Success:
                uw.eq("PutInState", MPPutInState.HaveInHand.getCode());
                break;
            case ThirdMPWaitLoad:
                uw.eq("PutInState", MPPutInState.Lock.getCode());
                break;
            case ThirdMPLoading:
                uw.eq("PutInState", MPPutInState.ThirdMPWaitLoad.getCode());
                break;
            case ThirdMPFail:
                uw.eq("PutInState", MPPutInState.ThirdMPLoading.getCode());
                break;
        }

        QueryWrapper<MPPutInCouponRule> readQw = new QueryWrapper<>();
        readQw.eq("id", mppicrID);

        MPPutInCouponRule result = findOneAndUpdate(readQw, uw);

        // TODO: Coupon_Ext.OperatingLog 表未建，暂注释
        // String contentAfter = String.format("后台发券模板ID为【%d】的数据，把投放状态更新为【%d(%s)】",
        //         mppicrID, putInState.getCode(), putInState.getDesc());
        // if (result == null || result.getPutInState() != putInState.getCode()) {
        //     OperatingLog log = new OperatingLog();
        //     log.setContentAfter(contentAfter + "失败");
        //     log.setMallID(mallID);
        //     log.setOperatingID(updateID);
        //     log.setOperatingName(updateName);
        //     log.setOperatingTime(LocalDateTime.now());
        //     log.setTableName(TABLE_NAME);
        //     log.setType(LogType.UpdateState.getCode());
        //     operatingLogRepository.insert(log);
        // } else {
        //     OperatingLog log = new OperatingLog();
        //     log.setContentAfter(contentAfter + "成功");
        //     log.setMallID(result.getMallID());
        //     log.setOperatingID(updateID);
        //     log.setOperatingName(updateName);
        //     log.setOperatingTime(LocalDateTime.now());
        //     log.setTableName(TABLE_NAME);
        //     log.setType(LogType.UpdateState.getCode());
        //     operatingLogRepository.insert(log);
        // }
        return result;
    }

    /**
     * 修改标题、备注及发放方
     *
     * @param mppicrID     后台发券模板ID
     * @param title        后台发券模板标题
     * @param desc         描述
     * @param sendNodeType 发放方节点类型
     * @param sendNodeId   发放方节点ID
     * @param sendNodeName 发放方节点名
     * @param updateID     最后修改人ID
     * @param updateName   最后修改人姓名
     */
    public void updateTitle(long mppicrID, String title, String desc,
                            int sendNodeType, long sendNodeId, String sendNodeName,
                            long updateID, String updateName) {
        UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
        uw.eq("id", mppicrID)
                .set("Title", title)
                .set("`Desc`", desc)
                .set("SendNodeType", sendNodeType)
                .set("SendNodeID", sendNodeId)
                .set("SendNodeName", sendNodeName)
                .set("UpdateID", updateID)
                .set("UpdateName", updateName)
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }

    /**
     * 修改标题、备注
     */
    public void updateTitle(long mppicrID, String title, String desc, long updateID, String updateName) {
        UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
        uw.eq("id", mppicrID)
                .set("Title", title)
                .set("`Desc`", desc)
                .set("UpdateID", updateID)
                .set("UpdateName", updateName)
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }

    /**
     * 删除单个券模板投放数据
     *
     * @param mppicrID   后台发券模板ID
     * @param picmID     投放ID
     * @param updateID   最后修改人ID
     * @param updateName 最后修改人姓名
     * @return 后台发券模板
     */
    public MPPutInCouponRule deleteCouponPutIn(long mppicrID, long picmID, long updateID, String updateName) {
        MPPutInCouponRule rule = getByID(mppicrID);
        if (rule == null) {
            return null;
        }
        List<MPPutInInfo> picmList = rule.getPicmList() == null ? new ArrayList<>() : new ArrayList<>(rule.getPicmList());
        for (MPPutInInfo info : picmList) {
            if (info.getPutInCouponManageID() == picmID) {
                info.setState(State.Deleted.getCode());
            }
        }

        QueryWrapper<MPPutInCouponRule> readQw = new QueryWrapper<>();
        readQw.eq("id", mppicrID);

        UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
        uw.eq("id", mppicrID)
                .set("PICMList", JSON.toJSONString(picmList))
                .set("PutInState", MPPutInState.Lock.getCode())
                .set("UpdateID", updateID)
                .set("UpdateName", updateName)
                .set("UpdateTime", LocalDateTime.now());
        return findOneAndUpdate(readQw, uw);
    }

    /**
     * 批量删除券模板投放数据
     *
     * @param mppicrID   后台发券模板ID
     * @param picmIDs    投放ID列表
     * @param updateID   最后修改人ID
     * @param updateName 最后修改人姓名
     */
    public void deleteCouponPutInBatch(long mppicrID, List<Long> picmIDs, long updateID, String updateName) {
        for (Long picmID : picmIDs) {
            deleteCouponPutIn(mppicrID, picmID, updateID, updateName);
        }
    }

    /**
     * 更新投放失败的数量
     *
     * @param mppicrID   后台发券模板ID
     * @param errorCount 失败数量
     * @return 后台发券模板
     */
    public MPPutInCouponRule updateFailCount(long mppicrID, int errorCount) {
        QueryWrapper<MPPutInCouponRule> readQw = new QueryWrapper<>();
        readQw.eq("id", mppicrID);

        UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
        uw.eq("id", mppicrID)
                .setSql("FailCount = FailCount + " + errorCount);
        return findOneAndUpdate(readQw, uw);
    }

    /**
     * 记录总的需要发放的券数量
     *
     * @param mppicrID     后台发券模板ID
     * @param sumSendCount 总的需要发放的券数量
     */
    public void recordSumSendCount(long mppicrID, int sumSendCount) {
        UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
        uw.eq("id", mppicrID).set("SumSendCount", sumSendCount);
        updateOne(uw);
    }

    /**
     * 更新投放异常数据数量
     *
     * @param mppicrID 后台发券模板ID
     * @param count    异常数据数量
     * @return 后台发券模板
     */
    public MPPutInCouponRule updateExceptionCount(long mppicrID, int count) {
        QueryWrapper<MPPutInCouponRule> readQw = new QueryWrapper<>();
        readQw.eq("id", mppicrID);

        UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
        uw.eq("id", mppicrID)
                .setSql("ExceptionCount = ExceptionCount + " + count);
        return findOneAndUpdate(readQw, uw);
    }

    /**
     * 更新投放结束时间与状态
     *
     * @param mppicrID   后台发券模板ID
     * @param putInState 投放状态
     * @return 后台发券模板
     */
    public MPPutInCouponRule updatePutInStopInfo(long mppicrID, MPPutInState putInState) {
        QueryWrapper<MPPutInCouponRule> readQw = new QueryWrapper<>();
        readQw.eq("id", mppicrID).eq("PutInState", MPPutInState.HaveInHand.getCode());

        UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
        uw.eq("id", mppicrID).eq("PutInState", MPPutInState.HaveInHand.getCode())
                .set("PutInTimeEnd", LocalDateTime.now())
                .set("PutInState", putInState.getCode());
        return findOneAndUpdate(readQw, uw);
    }

    /**
     * 更新券模板投放数据中的券ID
     *
     * @param mppicrID      后台发券模板ID
     * @param picmID        投放ID
     * @param cardVoucherID 卡券ID
     */
    public void updatePICMRuleID(long mppicrID, long picmID, long cardVoucherID) {
        MPPutInCouponRule rule = getByID(mppicrID);
        if (rule == null || rule.getPicmList() == null) {
            return;
        }
        List<MPPutInInfo> picmList = new ArrayList<>(rule.getPicmList());
        for (MPPutInInfo info : picmList) {
            if (info.getPutInCouponManageID() == picmID) {
                info.setCardVoucherID(cardVoucherID);
            }
        }
        UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
        uw.eq("id", mppicrID)
                .set("PICMList", JSON.toJSONString(picmList));
        updateOne(uw);
    }

    /**
     * 简单Tuple实现
     */
    public static class Tuple {
        private final List<MPPutInCouponRule> list;
        private final long count;

        public Tuple(List<MPPutInCouponRule> list, long count) {
            this.list = list;
            this.count = count;
        }

        public List<MPPutInCouponRule> getList() {
            return list;
        }

        public long getCount() {
            return count;
        }
    }
}
