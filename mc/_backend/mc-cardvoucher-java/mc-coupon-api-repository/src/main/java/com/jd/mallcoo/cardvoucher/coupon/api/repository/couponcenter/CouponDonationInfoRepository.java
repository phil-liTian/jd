package com.jd.mallcoo.cardvoucher.coupon.api.repository.couponcenter;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.common.utils.TimeUtil;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponDonationInfo;
import com.jd.mallcoo.cardvoucher.enums.Info.DonationState;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.UUID;

/**
 * 券转赠记录表仓储
 * 对应 C#: CouponDonationInfoRepositoryAsync (Mc.Coupon.API.Repository)
 */
@Repository
public class CouponDonationInfoRepository extends ExtCardVoucherBaseRepository<CouponDonationInfo, Long> {

    /**
     * 新增一条转赠记录【创建转赠接口专用】
     */
    public boolean add(CouponDonationInfo entity) {
        try {
            entity.setDonationNo(UUID.randomUUID().toString().replace("-", ""));
            entity.setDonationState(DonationState.UnReceive.getCode());
            LocalDateTime now = LocalDateTime.now();
            entity.setUpdateTime(now);
            entity.setCreateTime(now);
            entity.setState(State.Normal.getCode());

            insert(entity);
            return true;
        } catch (Exception e) {
            return false;
        }
    }

    /**
     * 获取要领取的转赠信息
     */
    public CouponDonationInfo getByDonationNo(long mallID, String donationNo) {
        QueryWrapper<CouponDonationInfo> qw = new QueryWrapper<>();
        qw.eq("DonationNo", donationNo)
          .eq("MallID", mallID)
          .eq("State", State.Normal.getCode());
        return get(qw);
    }

    /**
     * 按转赠号查询（不按 MallID 过滤，DonationNo 为全表唯一 GUID）
     * <p>
     * V2 版本：节点权限校验改为在 service 层通过 CardVoucherRuleOrg 内存匹配，
     * 此处仅按 DonationNo 定位转赠记录。
     *
     * @param donationNo 转赠标识号
     * @return 转赠记录，无匹配返回 null
     */
    public CouponDonationInfo getByDonationNo(String donationNo) {
        QueryWrapper<CouponDonationInfo> qw = new QueryWrapper<>();
        qw.eq("DonationNo", donationNo)
          .eq("State", State.Normal.getCode());
        return get(qw);
    }

    /**
     * 获取用户指定券的处于转赠中的记录
     */
    public CouponDonationInfo getProcessingByCouponID(long mallID, long userID, long couponID) {
        QueryWrapper<CouponDonationInfo> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID)
          .eq("BestowUserID", userID)
          .eq("CVIID", couponID)
          .eq("DonationState", DonationState.UnReceive.getCode())
          .eq("State", State.Normal.getCode());
        return get(qw);
    }

    /**
     * 获取用户指定券的已转赠的记录总数量
     */
    public long getReceiveCountByCouponID(long mallID, long userID, long couponID) {
        QueryWrapper<CouponDonationInfo> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID)
          .eq("BestowUserID", userID)
          .eq("CVIID", couponID)
          .eq("DonationState", DonationState.Receive.getCode())
          .eq("State", State.Normal.getCode());
        return count(qw);
    }

    /**
     * 领取转赠【领取转赠接口专用】
     */
    public CouponDonationInfo receive(long mallID, String donationNo, long acceptUserID) {
        LocalDateTime nowTime = LocalDateTime.now();

        QueryWrapper<CouponDonationInfo> qw = new QueryWrapper<>();
       qw.eq("DonationNo", donationNo)
          .eq("MallID", mallID)
          .eq("State", State.Normal.getCode())
          .eq("DonationState", DonationState.UnReceive.getCode());

        UpdateWrapper<CouponDonationInfo> uw = new UpdateWrapper<>();
        uw.eq("DonationNo", donationNo)
        .eq("MallID", mallID)
          .eq("State", State.Normal.getCode())
          .eq("DonationState", DonationState.UnReceive.getCode())
          .set("AcceptUserID", acceptUserID)
          .set("AcceptTime", nowTime)
          .set("DonationState", DonationState.Receive.getCode())
          .set("UpdateTime", nowTime);

        return findOneAndUpdate(qw, uw);
    }

    /**
     * 领取转赠（V2，不按 MallID 过滤，DonationNo 全表唯一）
     *
     * @param donationNo   转赠标识号
     * @param acceptUserID 领取人ID
     * @return 更新后的转赠记录，未匹配返回 null
     */
    public CouponDonationInfo receive(String donationNo, long acceptUserID) {
        LocalDateTime nowTime = LocalDateTime.now();

        QueryWrapper<CouponDonationInfo> qw = new QueryWrapper<>();
        qw.eq("DonationNo", donationNo)
          .eq("State", State.Normal.getCode())
          .eq("DonationState", DonationState.UnReceive.getCode());

        UpdateWrapper<CouponDonationInfo> uw = new UpdateWrapper<>();
        uw.eq("DonationNo", donationNo)
          .eq("State", State.Normal.getCode())
          .eq("DonationState", DonationState.UnReceive.getCode())
          .set("AcceptUserID", acceptUserID)
          .set("AcceptTime", nowTime)
          .set("DonationState", DonationState.Receive.getCode())
          .set("UpdateTime", nowTime);

        return findOneAndUpdate(qw, uw);
    }

    /**
     * 领取转赠回滚【内部使用】
     */
    public void receiveRollBack(Long id) {
        UpdateWrapper<CouponDonationInfo> uw = new UpdateWrapper<>();
        uw.eq("id", id)
          .set("AcceptUserID", 0)
          .set("AcceptName", null)
          .set("AcceptMobile", null)
          .set("AcceptTime", TimeUtil.getLocalDateTimeMin())
          .set("DonationState", DonationState.UnReceive.getCode())
          .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }
}