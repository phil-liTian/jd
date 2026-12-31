package com.jd.mallcoo.cardvoucher.mp.repository.info;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.info.UserGetCouponRecord;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 用户领取券记录仓储
 * 对应 C#: UserGetCouponRecordRepositoryAsync (Mc.CardVoucher.MP.Repository.Info)
 */
@Repository
public class UserGetCouponRecordRepository extends ExtCardVoucherBaseRepository<UserGetCouponRecord, Long> {

    /**
     * 新增
     *
     * @param ugcr 用户领取券记录实体
     */
    public void add(UserGetCouponRecord ugcr) {
        insert(ugcr);
    }

    /**
     * 查询用户领取券的记录
     *
     * @param uid    用户ID
     * @param picmId 投放ID
     * @return 用户领取券记录
     */
    public UserGetCouponRecord get(long uid, long picmId) {
        QueryWrapper<UserGetCouponRecord> qw = new QueryWrapper<>();
        qw.eq("UID", uid).eq("PICMID", picmId);
        return get(qw);
    }

    /**
     * 更新用户领取数量
     *
     * @param uid                用户ID
     * @param picmId             投放ID
     * @param mallId             商场ID
     * @param maxCount           用户最多领取数量
     * @param isEpMaxGetInfinite 是否开启每人无限领取
     * @return 更新后的记录
     */
    public UserGetCouponRecord updateUserGetCount(long uid, long picmId, long mallId, int maxCount, boolean isEpMaxGetInfinite) {
        QueryWrapper<UserGetCouponRecord> qw = new QueryWrapper<>();
        qw.eq("UID", uid)
                .eq("PICMID", picmId)
                .eq("MallID", mallId);

        UserGetCouponRecord data = get(qw);
        if (data != null) {
            if (!isEpMaxGetInfinite && data.getCount() + 1 > maxCount) {
                return null;
            } else {
                qw.lt("`Count`", maxCount);
            }
            UpdateWrapper<UserGetCouponRecord> uw = new UpdateWrapper<>();
            uw.eq("UID", uid)
                    .eq("PICMID", picmId)
                    .eq("MallID", mallId)
                    .lt("`Count`", maxCount)
                    .setSql("`Count` = `Count` + 1");
            return findOneAndUpdate(qw, uw);
        } else {
            UserGetCouponRecord ugcr = new UserGetCouponRecord();
            ugcr.setUid(uid);
            ugcr.setPicmID(picmId);
            ugcr.setMallID(mallId);
            ugcr.setCount(1);
            insert(ugcr);
            return ugcr;
        }
    }

    /**
     * 重置每日统计数量(-1操作)
     *
     * @param picmId 投放ID
     * @param uid    用户ID
     * @param mallId 商场ID
     * @return 更新后的记录
     */
    public UserGetCouponRecord restoreCount(long picmId, long uid, long mallId) {
        QueryWrapper<UserGetCouponRecord> qw = new QueryWrapper<>();
        qw.eq("UID", uid).eq("PICMID", picmId).eq("MallID", mallId);

        UpdateWrapper<UserGetCouponRecord> uw = new UpdateWrapper<>();
        uw.eq("UID", uid).eq("PICMID", picmId).eq("MallID", mallId)
                .setSql("`Count` = `Count` - 1");
        return findOneAndUpdate(qw, uw);
    }

    /**
     * 更新用户领取数量[撤销]
     *
     * @param uid    用户ID
     * @param picmId 投放ID
     * @param mallId 商场ID
     * @return 更新后的记录
     */
    public UserGetCouponRecord updateUserGetCountCancel(long uid, long picmId, long mallId) {
        QueryWrapper<UserGetCouponRecord> qw = new QueryWrapper<>();
        qw.eq("UID", uid)
                .eq("PICMID", picmId)
                .eq("MallID", mallId)
                .ge("`Count`", 1);

        UpdateWrapper<UserGetCouponRecord> uw = new UpdateWrapper<>();
        uw.eq("UID", uid)
                .eq("PICMID", picmId)
                .eq("MallID", mallId)
                .ge("`Count`", 1)
                .setSql("`Count` = `Count` - 1");
        return findOneAndUpdate(qw, uw);
    }

    /**
     * 更新用户领取数量[撤销回滚]
     *
     * @param uid    用户ID
     * @param picmId 投放ID
     * @param mallId 商场ID
     * @return 更新后的记录
     */
    public UserGetCouponRecord updateUserGetCountRollback(long uid, long picmId, long mallId) {
        QueryWrapper<UserGetCouponRecord> qw = new QueryWrapper<>();
        qw.eq("UID", uid).eq("PICMID", picmId).eq("MallID", mallId);

        UpdateWrapper<UserGetCouponRecord> uw = new UpdateWrapper<>();
        uw.eq("UID", uid).eq("PICMID", picmId).eq("MallID", mallId)
                .setSql("`Count` = `Count` + 1");
        return findOneAndUpdate(qw, uw);
    }
}
