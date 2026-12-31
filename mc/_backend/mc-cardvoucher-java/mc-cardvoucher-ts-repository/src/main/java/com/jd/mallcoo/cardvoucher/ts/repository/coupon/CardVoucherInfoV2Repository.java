package com.jd.mallcoo.cardvoucher.ts.repository.coupon;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.ReceiveState;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券信息V2-异步仓储
 * <p>
 * 对应 V1 {@code CardVoucherInfoRepository}，数据源：coupon_ext，忽略 MallID
 */
@Repository
public class CardVoucherInfoV2Repository extends ExtCardVoucherBaseRepository<CardVoucherInfoV2, Long> {

    // ========== 根据ID集合获取其对应的券信息数据集合【核销接口后续步骤补全接口专用】 ==========

    /**
     * 根据ID集合获取其对应的券信息数据集合【核销接口后续步骤补全接口专用】
     *
     * @param couponIdList 券ID集合
     * @return 券信息列表
     */
    public List<CardVoucherInfoV2> getListByFollowUp(List<Long> couponIdList) {
        QueryWrapper<CardVoucherInfoV2> qw = new QueryWrapper<>();
        qw.in("id", couponIdList);
        qw.select("id", "CVRID", "UserID", "UseNodeType", "UseNodeID", "UseNodeName",
                "CardNo", "Mobile", "NickName");
        return getList(qw);
    }

    // ========== 查询券详情集合 ==========

    /**
     * 查询券详情集合-根据券ID【券状态变更通知任务专用】
     *
     * @param idList 券ID集合
     * @return 券信息列表
     */
    public List<CardVoucherInfoV2> getByIDList(List<Long> idList) {
        QueryWrapper<CardVoucherInfoV2> qw = new QueryWrapper<>();
        qw.in("id", idList);
        return getList(qw);
    }

    // ========== 券过期服务使用 ==========

    /**
     * 获取即将过期的券【券过期服务使用】
     *
     * @param ids         券ID集合
     * @param overdueTime 券过期时间
     * @return 券信息列表
     */
    public List<CardVoucherInfoV2> getExpiredCouponByIds(List<Long> ids, LocalDateTime overdueTime) {
        QueryWrapper<CardVoucherInfoV2> qw = getFilterByExpired(ids, overdueTime);
        qw.select("id", "UserID", "CVRID", "BussinessID", "PICID", "TraceID", "OverdueTime",
                "SendNodeType", "SendNodeID", "SendNodeName");
        return getList(qw);
    }

    /**
     * 创建过期券查询条件
     *
     * @param ids         券ID集合
     * @param overdueTime 过期时间
     * @return 查询条件
     */
    private QueryWrapper<CardVoucherInfoV2> getFilterByExpired(List<Long> ids, LocalDateTime overdueTime) {
        QueryWrapper<CardVoucherInfoV2> qw = new QueryWrapper<>();
        qw.in("id", ids)
                .eq("State", State.Normal.getCode())
                .eq("ReceiveState", ReceiveState.Receive.getCode())
                .eq("UseState", UseCouponState.Normal.getCode())
                .le("OverdueTime", overdueTime);
        return qw;
    }

    /**
     * 把券状态改为已过期【券过期服务使用】
     *
     * @param ids         券ID集合
     * @param overdueTime 券过期时间
     */
    public void expiredCoupon(List<Long> ids, LocalDateTime overdueTime) {
        UpdateWrapper<CardVoucherInfoV2> uw = new UpdateWrapper<>();
        uw.in("id", ids)
                .eq("State", State.Normal.getCode())
                .eq("ReceiveState", ReceiveState.Receive.getCode())
                .eq("UseState", UseCouponState.Normal.getCode())
                .le("OverdueTime", overdueTime)
                .set("UseState", UseCouponState.Expire.getCode())
                .set("UpdateTime", LocalDateTime.now());
        updateMany(uw);
    }

    /**
     * 根据ID集合获取对应的券集合【券定时过期任务专用】
     *
     * @param ids 券ID集合
     * @return 券信息列表
     */
    public List<CardVoucherInfoV2> getListByIdsExpire(List<Long> ids) {
        QueryWrapper<CardVoucherInfoV2> qw = new QueryWrapper<>();
        qw.in("id", ids);
        qw.select("id", "UserID", "Mobile", "NickName", "CardNo",
                "OverdueTime", "UseState", "VCode", "Name",
                "CVRID", "PICID", "BussinessID", "TraceID",
                "SendNodeType", "SendNodeID", "SendNodeName");
        return getList(qw);
    }

    // ========== 转赠后续任务专用 ==========

    /**
     * 根据券ID获取券信息【转赠后续任务专用】
     *
     * @param id 券ID
     * @return 券信息
     */
    public CardVoucherInfoV2 getById(long id) {
        QueryWrapper<CardVoucherInfoV2> qw = new QueryWrapper<>();
        qw.eq("id", id);
        qw.select("id", "CVRID", "UserID", "NickName", "Mobile", "CardNo",
                "SendNodeType", "SendNodeID", "SendNodeName");
        return get(qw);
    }

    /**
     * 券上的用户信息补全
     *
     * @param id       券ID
     * @param nickName 昵称
     * @param mobile   手机号
     * @param cardNo   会员卡号
     */
    public void userInfoCompletion(long id, String nickName, String mobile, String cardNo) {
        UpdateWrapper<CardVoucherInfoV2> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .set("NickName", nickName)
                .set("Mobile", mobile)
                .set("CardNo", cardNo)
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }
}
