package com.jd.mallcoo.custom.core.repository.mongo.xjzx;

import com.jd.mallcoo.custom.common.enums.xjzx.XJZXUpgradeStatusEnum;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xjzx.XJZXQRUpgradeRecord;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 新嘉中心 - 扫码升级二维码记录数据访问（C 端用）
 */
@Repository
public class XJZXQRUpgradeRecordRepository extends BaseRepository<XJZXQRUpgradeRecord> {

    /**
     * 根据 VCode 查询记录
     */
    public XJZXQRUpgradeRecord getByVCode(long mallID, String vCode) {
        Criteria criteria = Criteria.where("MallID").is(mallID).and("VCode").is(vCode);
        return mongoTemplate.findOne(new Query(criteria), XJZXQRUpgradeRecord.class);
    }

    /**
     * 原子标记二维码已使用（CAS：仅当 IsUse=false 时更新成功）。
     * 返回更新前的文档；为 null 表示已被他人占用或不存在。
     *
     * @param cardLevelBefore  升级前用户卡等级 Level（0~20，未开卡传 null）
     * @param targetCardLevel  目标卡等级 Level（来自活动配置）
     * @param upgradeStatus    升级状态：1=待升级，2=已升级，3=无需升级
     */
    public XJZXQRUpgradeRecord markUsedIfUnused(long id,
                                                long userId,
                                                String mobile,
                                                String cardNo,
                                                Integer cardTypeIdBefore,
                                                String cardTypeNameBefore,
                                                Long cardTypeIdAfter,
                                                String cardTypeNameAfter,
                                                Integer cardLevelBefore,
                                                Integer targetCardLevel,
                                                Integer upgradeStatus,
                                                Integer pointStatus,
                                                boolean isNewCard) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and("IsUse").is(false);
        Update update = new Update()
                .set("IsUse", true)
                .set("UserId", userId)
                .set("Mobile", mobile == null ? "" : mobile)
                .set("CardNo", cardNo == null ? "" : cardNo)
                .set("RewardTime", LocalDateTime.now())
                .set("CardTypeIdBefore", cardTypeIdBefore)
                .set("CardTypeNameBefore", cardTypeNameBefore == null ? "" : cardTypeNameBefore)
                .set("CardTypeIdAfter", cardTypeIdAfter)
                .set("CardTypeNameAfter", cardTypeNameAfter == null ? "" : cardTypeNameAfter)
                .set("CardLevelBefore", cardLevelBefore)
                .set("TargetCardLevel", targetCardLevel)
                .set("UpgradeStatus", upgradeStatus)
                .set("PointStatus", pointStatus)
                .set("IsNewCard", isNewCard)
                .set("UpdateTime", LocalDateTime.now());
        return mongoTemplate.findAndModify(new Query(criteria), update, XJZXQRUpgradeRecord.class);
    }

    /**
     * 仅更新升级状态（用于二阶段提交：CAS 占位后，根据 updateMallCard 调用结果回写最终状态）。
     *
     * @param id            记录主键
     * @param upgradeStatus 最终升级状态：{@link com.jd.mallcoo.custom.common.enums.xjzx.XJZXUpgradeStatusEnum}
     */
    public void updateUpgradeStatus(long id, Integer upgradeStatus) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update()
                .set("UpgradeStatus", upgradeStatus)
                .set("UpdateTime", LocalDateTime.now());
        mongoTemplate.updateFirst(new Query(criteria), update, XJZXQRUpgradeRecord.class);
    }

    /**
     * 判断用户在指定活动（ConfigID）下是否已「成功参与」过。
     * <p>业务规则：同一活动内每人只能成功参与一次。此处「成功参与」界定为存在任一
     * 非「升级失败」状态的记录（即 待升级/已升级/无需升级，UpgradeStatus != {@link XJZXUpgradeStatusEnum#FAILED}）；
     * 升级失败允许用户重试，故不计入。
     *
     * @return true=已成功参与过（应拦截本次扫码）；false=尚未成功参与
     */
    public boolean existsSuccessByUserAndConfig(long mallID, long configID, long userId) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("ConfigID").is(configID)
                .and("UserId").is(userId)
                .and("UpgradeStatus").ne(XJZXUpgradeStatusEnum.FAILED.getCode());
        return mongoTemplate.exists(new Query(criteria), XJZXQRUpgradeRecord.class);
    }

    /**
     * 查询用户在指定商场下处于「待升级」状态的记录列表（按使用时间倒序，便于定位最近一次扫码）。
     * 用于开/绑卡 MQ 事件触达后回流补升级。
     */
    public List<XJZXQRUpgradeRecord> getPendingByUser(long mallID, long userId) {
        Criteria criteria = Criteria.where("MallID").is(mallID)
                .and("UserId").is(userId)
                .and("UpgradeStatus").is(XJZXUpgradeStatusEnum.PENDING.getCode());
        Query query = new Query(criteria).with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        return mongoTemplate.find(query, XJZXQRUpgradeRecord.class);
    }

    /**
     * 原子地把「待升级」记录推进到最终状态（CAS：仅当 UpgradeStatus=PENDING 时更新成功）。
     * 同步补全 MQ 事件中携带的卡前信息，便于运营核对。
     * 返回是否更新成功（true=本次抢到此记录；false=已被并发任务处理）。
     */
    public boolean markUpgradedFromPending(long id,
                                           Integer cardTypeIdBefore,
                                           String cardTypeNameBefore,
                                           Integer cardLevelBefore,
                                           String mobile,
                                           String cardNo,
                                           Integer upgradeStatus) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id)
                .and("UpgradeStatus").is(XJZXUpgradeStatusEnum.PENDING.getCode());
        Update update = new Update()
                .set("CardTypeIdBefore", cardTypeIdBefore)
                .set("CardTypeNameBefore", cardTypeNameBefore == null ? "" : cardTypeNameBefore)
                .set("CardLevelBefore", cardLevelBefore)
                .set("Mobile", mobile == null ? "" : mobile)
                .set("CardNo", cardNo == null ? "" : cardNo)
                .set("UpgradeStatus", upgradeStatus)
                .set("UpdateTime", LocalDateTime.now());
        var res = mongoTemplate.updateFirst(new Query(criteria), update, XJZXQRUpgradeRecord.class);
        return res != null && res.getModifiedCount() > 0;
    }

    /**
     * 加积分幂等占位：仅当 PointStatus 为 0（待加积分）时，写入 PointOperateNo（外部唯一值）与 PointValue。
     * 用于「先占位再调用三方加积分接口」的二阶段提交，避免重复发放。
     *
     * @return true=占位成功（本次抢到执行权）；false=已被其它线程/重试占位或已成功，跳过
     */
    public boolean reservePointGive(long id, String pointOperateNo, Integer pointValue) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id)
                .and("PointStatus").is(0);
        Update update = new Update()
                .set("PointOperateNo", pointOperateNo)
                .set("PointValue", pointValue)
                .set("PointStatus", 0)
                .set("UpdateTime", LocalDateTime.now());
        var res = mongoTemplate.updateFirst(new Query(criteria), update, XJZXQRUpgradeRecord.class);
        return res != null && res.getModifiedCount() > 0;
    }

    /**
     * 加积分结果回写（仅推进 PointStatus，幂等：要求当前 PointOperateNo 等于占位时写入的值）。
     *
     * @param pointStatus 1=已加积分，2=加积分失败
     */
    public void updatePointStatus(long id, String pointOperateNo, Integer pointStatus) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update()
                .set("PointStatus", pointStatus)
                .set("UpdateTime", LocalDateTime.now());
        mongoTemplate.updateFirst(new Query(criteria), update, XJZXQRUpgradeRecord.class);
    }
}
