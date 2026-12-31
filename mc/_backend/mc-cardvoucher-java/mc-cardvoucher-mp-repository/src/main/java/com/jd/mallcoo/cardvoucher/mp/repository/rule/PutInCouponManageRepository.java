package com.jd.mallcoo.cardvoucher.mp.repository.rule;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.common.utils.BaseNumberUtil;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon.PutInCouponManageParam;
import com.jd.mallcoo.cardvoucher.contract.enums.MPLevelType;
import com.jd.mallcoo.cardvoucher.entity.log.OperatingLog;
import com.jd.mallcoo.cardvoucher.entity.rule.PutInCouponManage;
import com.jd.mallcoo.cardvoucher.enums.Basic.BlevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CreateLevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.LevelType;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.mp.repository.log.OperatingLogRepository;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 投放券管理仓储
 * 对应 C#: PutInCouponManageRepositoryAsync (Mc.CardVoucher.MP.Repository.Rule)
 */
@Repository
public class PutInCouponManageRepository extends CardVoucherBaseRepository<PutInCouponManage, Long> {

    private static final String TABLE_NAME = "PutInCouponManage";

    @Autowired
    private OperatingLogRepository operatingLogRepository;

    /**
     * 新增
     *
     * @param picm 投放券管理实体
     * @return 投放券ID
     */
    public long add(PutInCouponManage picm) {
        insert(picm);
        OperatingLog log = new OperatingLog();
        log.setContentAfter("picm");
        log.setMallID(picm.getMallID());
        log.setOperatingID(picm.getUpdateID());
        log.setOperatingName(picm.getUpdateName());
        log.setOperatingTime(picm.getUpdateTime());
        log.setTableName(TABLE_NAME);
        log.setType(LogType.Add.getCode());
        operatingLogRepository.insert(log);
        return picm.getId();
    }

    /**
     * 操作剩余库存
     *
     * @param picmID     投放券模板ID
     * @param mallID     商场ID
     * @param storeCount 库存【正数加，负数减】
     * @return 投放券管理
     */
    public PutInCouponManage operatingStoreOverGount(long picmID, long mallID, int storeCount) {
        QueryWrapper<PutInCouponManage> readQw = new QueryWrapper<>();
        readQw.eq("_id", picmID).eq("MallID", mallID).eq("State", State.Normal.getCode());

        UpdateWrapper<PutInCouponManage> uw = new UpdateWrapper<>();
        uw.eq("_id", picmID).eq("MallID", mallID).eq("State", State.Normal.getCode());
        if (BaseNumberUtil.ltZero(storeCount)) {
            uw.ge("StoreOverGount", Math.abs(storeCount));
        }
        uw.setSql("StoreOverGount = StoreOverGount + " + storeCount);
        return findOneAndUpdate(readQw, uw);
    }

    /**
     * 操作投放库存
     *
     * @param picmID             投放券ID
     * @param mallID             商场ID
     * @param storeCount         库存
     * @param userID             操作人ID[后台用户]
     * @param userName           操作人名称[后台用户]
     * @param eachPersonMaxGet   每人至多领取多少
     * @param everyDayMaxGet     每日至多领取多少
     * @param isEPMaxGetInfinite 是否开启每人无限领取
     * @param isEDMaxGetInfinite 是否开启每日无限领取
     * @return 投放券管理
     */
    public PutInCouponManage operatingStoreCount(long picmID, long mallID, int storeCount, long userID, String userName,
                                                 int eachPersonMaxGet, int everyDayMaxGet, boolean isEPMaxGetInfinite,
                                                 boolean isEDMaxGetInfinite) {
        LocalDateTime date = LocalDateTime.now();
        PutInCouponManage contentBefore = get(picmID);

        QueryWrapper<PutInCouponManage> readQw = new QueryWrapper<>();
        readQw.eq("_id", picmID).eq("MallID", mallID).eq("State", State.Normal.getCode());

        UpdateWrapper<PutInCouponManage> uw = new UpdateWrapper<>();
        uw.eq("_id", picmID).eq("MallID", mallID).eq("State", State.Normal.getCode());
        if (BaseNumberUtil.ltZero(storeCount)) {
            uw.ge("StoreCount", Math.abs(storeCount)).ge("StoreOverGount", Math.abs(storeCount));
        }
        uw.setSql("StoreCount = StoreCount + " + storeCount)
                .setSql("StoreOverGount = StoreOverGount + " + storeCount)
                .set("UpdateID", userID)
                .set("UpdateName", userName)
                .set("UpdateTime", date)
                .set("EPMaxGet", eachPersonMaxGet)
                .set("EDMaxGet", everyDayMaxGet)
                .set("IsEPMaxGetInfinite", isEPMaxGetInfinite)
                .set("IsEDMaxGetInfinite", isEDMaxGetInfinite);

        PutInCouponManage picm = findOneAndUpdate(readQw, uw);
        OperatingLog log = new OperatingLog();
        log.setContentAfter("picm");
        log.setContentBefore("contentBefore");
        log.setMallID(mallID);
        log.setOperatingID(userID);
        log.setOperatingName(userName);
        log.setOperatingTime(date);
        log.setTableName(TABLE_NAME);
        log.setType(LogType.UpdateStoreCount.getCode());
        operatingLogRepository.insert(log);

        return picm;
    }

    /**
     * 修改投放配置
     *
     * @param picmID                   投放券ID
     * @param mallID                   商场ID
     * @param userID                   操作人ID[后台用户]
     * @param userName                 操作人名称[后台用户]
     * @param eachPersonMaxGet         每人至多领取多少
     * @param everyDayMaxGet           每日至多领取多少
     * @param eachPersonEveryDayMaxGet 每人每日至多领取多少
     * @param isEPMaxGetInfinite       是否开启每人无限领取
     * @param isEDMaxGetInfinite       是否开启每日无限领取
     * @param isEPEDMaxGetInfinite     是否开启每人每日无限领取
     * @return 投放券管理
     */
    public PutInCouponManage updatePutInConfig(long picmID, long mallID, long userID, String userName,
                                               int eachPersonMaxGet, int everyDayMaxGet, int eachPersonEveryDayMaxGet,
                                               boolean isEPMaxGetInfinite, boolean isEDMaxGetInfinite,
                                               Boolean isEPEDMaxGetInfinite) {
        LocalDateTime date = LocalDateTime.now();
        PutInCouponManage contentBefore = get(picmID);

        QueryWrapper<PutInCouponManage> readQw = new QueryWrapper<>();
        readQw.eq("_id", picmID).eq("MallID", mallID).eq("State", State.Normal.getCode());

        UpdateWrapper<PutInCouponManage> uw = new UpdateWrapper<>();
        uw.eq("_id", picmID).eq("MallID", mallID).eq("State", State.Normal.getCode())
                .set("UpdateID", userID)
                .set("UpdateName", userName)
                .set("UpdateTime", date)
                .set("EPMaxGet", eachPersonMaxGet)
                .set("EDMaxGet", everyDayMaxGet)
                .set("EPEDMaxGet", eachPersonEveryDayMaxGet)
                .set("IsEPMaxGetInfinite", isEPMaxGetInfinite)
                .set("IsEDMaxGetInfinite", isEDMaxGetInfinite);
        if (isEPEDMaxGetInfinite != null) {
            uw.set("IsEPEDMaxGetInfinite", isEPEDMaxGetInfinite);
        }

        PutInCouponManage picm = findOneAndUpdate(readQw, uw);
        OperatingLog log = new OperatingLog();
        log.setContentAfter("picm");
        log.setContentBefore("contentBefore");
        log.setMallID(mallID);
        log.setOperatingID(userID);
        log.setOperatingName(userName);
        log.setOperatingTime(date);
        log.setTableName(TABLE_NAME);
        log.setType(LogType.UpdateStoreCount.getCode());
        operatingLogRepository.insert(log);

        return picm;
    }

    /**
     * 通过投放券模板ID获取券投放详情
     *
     * @param picmID 投放券模板ID
     * @return 投放券管理
     */
    public PutInCouponManage get(long picmID) {
        QueryWrapper<PutInCouponManage> qw = new QueryWrapper<>();
        qw.eq("_id", picmID).eq("State", State.Normal.getCode());
        return get(qw);
    }

    /**
     * 通过投放券模板ID集合获取券投放详情集合
     *
     * @param idList 投放券模板ID集合
     * @return 投放券管理列表
     */
    public List<PutInCouponManage> getList(List<Long> idList) {
        QueryWrapper<PutInCouponManage> qw = new QueryWrapper<>();
        qw.in("_id", idList);
        return getList(qw);
    }

    /**
     * 修改状态
     *
     * @param id       投放ID
     * @param mallID   商场ID
     * @param userID   操作人ID
     * @param userName 操作人姓名
     * @return 投放券管理
     */
    public PutInCouponManage updateState(long id, long mallID, long userID, String userName) {
        QueryWrapper<PutInCouponManage> readQw = new QueryWrapper<>();
        readQw.eq("_id", id).eq("State", State.Normal.getCode());

        UpdateWrapper<PutInCouponManage> uw = new UpdateWrapper<>();
        uw.eq("_id", id).eq("State", State.Normal.getCode())
                .set("State", State.Deleted.getCode());
        PutInCouponManage data = findOneAndUpdate(readQw, uw);
        OperatingLog log = new OperatingLog();
        log.setContentAfter("把ID为【" + id + "】的数据状态改为逻辑删除");
        log.setMallID(mallID);
        log.setOperatingID(userID);
        log.setOperatingName(userName);
        log.setOperatingTime(LocalDateTime.now());
        log.setTableName(TABLE_NAME);
        log.setType(LogType.UpdateState.getCode());
        operatingLogRepository.insert(log);
        return data;
    }

    /**
     * 重置库存
     *
     * @param id         投放ID
     * @param storeCount 库存
     * @param mallID     商场ID
     * @param userID     操作人ID
     * @param userName   操作人姓名
     * @return 投放券管理
     */
    public PutInCouponManage resettingStock(long id, int storeCount, long mallID, long userID, String userName) {
        QueryWrapper<PutInCouponManage> readQw = new QueryWrapper<>();
        readQw.eq("_id", id).eq("State", State.Deleted.getCode());

        UpdateWrapper<PutInCouponManage> uw = new UpdateWrapper<>();
        uw.eq("_id", id).eq("State", State.Deleted.getCode())
                .setSql("StoreCount = StoreCount + " + storeCount)
                .setSql("StoreOverGount = StoreOverGount + " + storeCount);
        PutInCouponManage data = findOneAndUpdate(readQw, uw);
        OperatingLog log = new OperatingLog();

        log.setContentAfter("对ID为【" + id + "】的数据库存进行减少操作，减少【" + storeCount + "】");
        log.setMallID(mallID);
        log.setOperatingID(userID);
        log.setOperatingName(userName);
        log.setOperatingTime(LocalDateTime.now());
        log.setTableName(TABLE_NAME);
        log.setType(LogType.UpdateStoreCount.getCode());

        operatingLogRepository.insert(log);
        return data;
    }

    /**
     * 获取投放ID
     *
     * @param mallID           商场ID
     * @param type             卡券类型
     * @param picID            投放渠道ID
     * @param thirdPartyID     第三方ID
     * @param thirdPartyItemID 第三方ID子项ID
     * @return 投放券管理
     */
    public PutInCouponManage getPICMID(long mallID, CardVoucherType type, long picID, String thirdPartyID, String thirdPartyItemID) {
        QueryWrapper<PutInCouponManage> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID)
                .eq("Type", type.getCode())
                .eq("PICID", picID)
                .eq("ThirdPartyID", thirdPartyID)
                .eq("TPIID", thirdPartyItemID);
        return get(qw);
    }

    /**
     * 获取指定券模板的投放结果聚合
     *
     * @param groupID 集团ID
     * @param mallID  商场ID
     * @param cvrIDs  券模板ID集合
     * @return 聚合结果列表
     */
    public List<AggregatePutInManageEntity> getPutInAggregate(long groupID, long mallID, List<Long> cvrIDs) {
        // TODO(mongo-to-mysql): MongoDB Aggregation Pipeline 无 MyBatis-Plus Wrapper 等价，需用自定义 Mapper XML + SQL GROUP BY 重写
        // 原逻辑：Aggregation.match(criteria).group("CouponCenterRuleID").count().as("count").project("count").and("_id").as("couponCenterRuleID")
        return new java.util.ArrayList<>();
    }

    /**
     * 获取指定券模板是否进行过投放
     *
     * @param groupID 集团ID
     * @param mallID  商场ID
     * @param cvrID   券模板ID
     * @return true：有投放，false：没投放
     */
    public boolean isPutIn(long groupID, long mallID, long cvrID) {
        List<AggregatePutInManageEntity> groupResult = getPutInAggregate(groupID, mallID, java.util.Collections.singletonList(cvrID));
        return groupResult != null && !groupResult.isEmpty() && BaseNumberUtil.gtZero(groupResult.get(0).getCount());
    }

    /**
     * 根据商场ID、渠道ID和券模板ID获取投放列表
     *
     * @param mallID    商场ID
     * @param channelID 渠道ID
     * @param cvrID     券模板ID
     * @return 投放列表
     */
    public List<PutInCouponManage> getListByMallIDAndChannelIDAndCVRID(long mallID, int channelID, long cvrID) {
        QueryWrapper<PutInCouponManage> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID)
                .eq("PICID", channelID)
                .eq("CardVoucherRuleID", cvrID);
        return getList(qw);
    }

    /**
     * 分页查询
     *
     * @param param 查询参数
     * @return 投放券管理列表
     */
    public List<PutInCouponManage> getPage(PutInCouponManageParam param) {
        QueryWrapper<PutInCouponManage> qw = getSearchWhere(param);
        qw.select("MallID", "MallName", "GroupID", "ShopID", "CardVoucherRuleID",
                "CouponCenterRuleID", "ThirdPartyID", "ThirdPartyName", "StoreCount",
                "StoreOverGount", "PutInChannelID", "PlatformType", "LevelType",
                "PutInLevelType", "CreateName", "UpdateName", "UpdateTime");
        int skipCount = ((param.getPageIndex() - 1) * param.getPageSize());
        qw.orderByDesc("_id");
        qw.last("LIMIT " + skipCount + ", " + param.getPageSize());
        return getList(qw);
    }

    /**
     * 获取对应的所有投放列表 查询条件
     *
     * @param param 查询参数
     * @return 查询条件
     */
    private QueryWrapper<PutInCouponManage> getSearchWhere(PutInCouponManageParam param) {
        QueryWrapper<PutInCouponManage> qw = new QueryWrapper<>();

        if (BaseNumberUtil.eq(param.getMpLevelType(), MPLevelType.Mall.getCode())) {
            qw.eq("MallID", param.getMallID());
            qw.and(w -> w.ne("LevelType", LevelType.Shop.getCode())
                    .or(nested -> nested.ne("CreateLevelType", CreateLevelType.OneSelf.getCode())));
        } else if (BaseNumberUtil.eq(param.getMpLevelType(), MPLevelType.Group.getCode())) {
            qw.eq("GroupID", param.getGroupID());
            qw.eq("LevelType", LevelType.Group.getCode());
        } else {
            qw.eq("MallID", param.getMallID());
            if (BaseNumberUtil.gtZero(param.getShopID())) {
                qw.eq("ShopID", param.getShopID());
            }
            qw.eq("LevelType", LevelType.Shop.getCode());
        }

        if (BaseNumberUtil.gtZero(param.getRuleID())) {
            qw.eq("CardVoucherRuleID", param.getRuleID());
        }

        if (BaseNumberUtil.gtZero(param.getCcRuleID()) || BaseNumberUtil.eq(param.getCcRuleID(), -1)) {
            qw.eq("CouponCenterRuleID", param.getCcRuleID());
        }

        if (BaseNumberUtil.gtZero(param.getGroupRuleID()) || BaseNumberUtil.eq(param.getGroupRuleID(), -1)) {
            qw.eq("GroupRuleID", param.getGroupRuleID());
        }

        if (!BaseNumberUtil.isZero(param.getPutInChannelID())) {
            qw.eq("PutInChannelID", param.getPutInChannelID());
        }

        if (param.getThirdPartyName() != null && !param.getThirdPartyName().isEmpty()) {
            qw.eq("ThirdPartyName", param.getThirdPartyName());
        }

        if (BaseNumberUtil.gtZero(param.getPutInLevelType())) {
            qw.eq("PutInLevelType", param.getPutInLevelType());
        }

        if (param.getBlevelType() != 0) {
            BlevelType blevelType = CommonEnum.getEnum(param.getBlevelType(), BlevelType.class);
            switch (blevelType) {
                case Group:
                    qw.eq("LevelType", LevelType.Group.getCode()).eq("CreateLevelType", CreateLevelType.OneSelf.getCode());
                    break;
                case Mall:
                    qw.eq("LevelType", LevelType.Mall.getCode()).eq("CreateLevelType", CreateLevelType.OneSelf.getCode());
                    break;
                case GroupToMall:
                    qw.eq("LevelType", LevelType.Group.getCode()).eq("CreateLevelType", CreateLevelType.Distribution.getCode());
                    break;
                case Shop:
                    qw.eq("LevelType", LevelType.Shop.getCode()).eq("CreateLevelType", CreateLevelType.OneSelf.getCode());
                    break;
                case ShopToMall:
                    qw.eq("LevelType", LevelType.Shop.getCode()).eq("CreateLevelType", CreateLevelType.Distribution.getCode());
                    break;
                default:
                    break;
            }
        }

        if (param.getPicmMallIDList() != null && !param.getPicmMallIDList().isEmpty()) {
            qw.in("MallID", param.getPicmMallIDList());
        }

        if (BaseNumberUtil.gtZero(param.getPlatformType())) {
            qw.eq("PlatformType", param.getPlatformType());
        }

        if (BaseNumberUtil.gtZero(param.getType())) {
            qw.eq("Type", param.getType());
        }

        return qw;
    }

    public long getTotalCount(PutInCouponManageParam param) {
        QueryWrapper<PutInCouponManage> qw = getSearchWhere(param);
        return count(qw);
    }

    public List<PutInCouponManage> getListByMallIDAndRuleID(long mallID, long cvrID) {
        QueryWrapper<PutInCouponManage> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID)
                .eq("PlatformType", 1)
                .eq("State", State.Normal.getCode())
                .eq("CardVoucherRuleID", cvrID);
        return getList(qw);
    }

    /**
     * 聚合结果实体
     */
    public static class AggregatePutInManageEntity {
        private long couponCenterRuleID;
        private long count;

        public long getCouponCenterRuleID() {
            return couponCenterRuleID;
        }

        public void setCouponCenterRuleID(long couponCenterRuleID) {
            this.couponCenterRuleID = couponCenterRuleID;
        }

        public long getCount() {
            return count;
        }

        public void setCount(long count) {
            this.count = count;
        }
    }
}
