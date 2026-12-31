package com.jd.mallcoo.cardvoucher.coupon.api.repository.record;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.SendCoupon_UserInfo;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.CouponInfo_CancelVerifiParam;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.MergeParam;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.enums.Basic.ReceiveState;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 券信息仓储
 * 对应 C#: CardVoucherInfoRepositoryAsync (Mc.Coupon.API.Repository.Record)
 */
@Repository
public class CardVoucherInfoRepository extends ExtCardVoucherBaseRepository<CardVoucherInfo, Long> {

    /**
     * 新增券信息
     */
    public void add(CardVoucherInfo cvi) {
        insert(cvi);
    }

    /**
     * 根据券码批量将券状态从"未领取"变更为"已领取"
     */
    public void receiveByVCode(long mallID, List<String> vCodeList) {
        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.eq("MallID", mallID)
                .in("VCode", vCodeList)
                .eq("ReceiveState", ReceiveState.NotReceive.getCode())
                .set("ReceiveState", ReceiveState.Receive.getCode())
                .set("ReceiveTime", LocalDateTime.now())
                .set("UpdateTime", LocalDateTime.now());
        updateMany(uw);
    }

    /**
     * 修改领取状态
     */
    public void updateReceiveState(List<Long> idList, int receiveState) {
        int currentStateCode = (receiveState == ReceiveState.Receive.getCode())
                ? ReceiveState.NotReceive.getCode()
                : ReceiveState.NotReceive.getCode();

        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.in("id", idList)
                .eq("ReceiveState", currentStateCode)
                .set("ReceiveState", receiveState)
                .set("ReceiveTime", LocalDateTime.now())
                .set("UpdateTime", LocalDateTime.now());
        updateMany(uw);
    }

    /**
     * 批量检查是否已经发送过[发券接口专用]
     */
    public List<CardVoucherInfo> batchCheckSend(long mallID, List<SendCoupon_UserInfo> sendUserInfoList) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.and(w -> {
            for (int i = 0; i < sendUserInfoList.size(); i++) {
                SendCoupon_UserInfo info = sendUserInfoList.get(i);
                if (i == 0) {
                    w.and(inner -> inner.eq("UserID", info.getUserID())
                            .eq("TraceID", info.getTraceID())
                            .eq("MallID", mallID));
                } else {
                    w.or(inner -> inner.eq("UserID", info.getUserID())
                            .eq("TraceID", info.getTraceID())
                            .eq("MallID", mallID));
                }
            }
        });
        qw.select("id", "MallID", "UserID", "TraceID", "CVRID",
                "PICMID", "VCode", "EnableTime", "OverdueTime", "BussinessID");

        return handleCouponList(getList(qw));
    }

    /**
     * 检查是否已经发送过[发券接口专用]
     */
    public CardVoucherInfo checkSend(long mallID, SendCoupon_UserInfo sendUserInfo) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.eq("UserID", sendUserInfo.getUserID())
                .eq("TraceID", sendUserInfo.getTraceID())
                .eq("MallID", mallID);
        qw.select("id", "MallID", "UserID", "TraceID", "CVRID",
                "PICMID", "VCode", "EnableTime", "OverdueTime", "BussinessID");

        return handleCoupon(get(qw));
    }

    /**
     * 设置券的VCode
     */
    public void setVCodeUpdateOne(long cviID, String vcode, String centerVCode) {
        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.eq("id", cviID)
                .set("VCode", vcode)
                .set("PlatformVCode", vcode)
                .set("CenterVCode", centerVCode)
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }

    /**
     * 废弃券
     */
    public void abandoned(List<Long> cviIDList) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.in("id", cviIDList);
        delete(qw);
    }

    /**
     * 核销
     */
    public CardVoucherInfo use(CardVoucherInfo param) {
        QueryWrapper<CardVoucherInfo> readQw = new QueryWrapper<>();
        readQw.eq("id", param.getId());

        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.eq("id", param.getId())
                .eq("State", State.Normal.getCode())
                .eq("ReceiveState", ReceiveState.Receive.getCode())
                .eq("UseState", UseCouponState.Normal.getCode())
                .gt("OverdueTime", LocalDateTime.now())
                .set("OperatorMallID", param.getOperatorMallID())
                .set("OperatorMallName", param.getOperatorMallName())
                .set("OperatorShopID", param.getOperatorShopID())
                .set("OperatorShopName", param.getOperatorShopName())
                .set("ShopCompenScale", param.getShopCompenScale())
                .set("OperatorID", param.getOperatorID())
                .set("OperatorName", param.getOperatorName())
                .set("OperatorTime", LocalDateTime.now())
                .set("VerificationSource", param.getVerificationSource())
                .set("POSID", param.getPosID())
                .set("TradeSerialNo", param.getTradeSerialNo())
                .set("OrderNo", param.getOrderNo())
                .set("ThirdOperator", param.getThirdOperator())
                .set("OrderAmount", param.getOrderAmount())
                .set("UseState", UseCouponState.Used.getCode())
                .set("UpdateTime", LocalDateTime.now());

        return handleCoupon(findOneAndUpdate(readQw, uw));
    }

    /**
     * 撤销核销
     */
    public void cancelUse(List<Long> cviIDList) {
        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.in("id", cviIDList)
                .eq("UseState", UseCouponState.Used.getCode())
                .eq("State", State.Normal.getCode())
                .eq("ReceiveState", ReceiveState.Receive.getCode())
                .set("UseState", UseCouponState.Normal.getCode())
                .set("UpdateTime", LocalDateTime.now());
        updateMany(uw);
    }

    /**
     * 冻结/解冻 单张卡券
     */
    public CardVoucherInfo singleFreezeAndThaw(long mallID, long couponID, boolean isFreeze) {
        List<Integer> ucsListForThaw = new ArrayList<>();
        ucsListForThaw.add(UseCouponState.Normal.getCode());
        ucsListForThaw.add(UseCouponState.Expire.getCode());

        int stateCode = isFreeze ? State.Normal.getCode() : State.Freezed.getCode();
        int targetStateCode = isFreeze ? State.Freezed.getCode() : State.Normal.getCode();

        QueryWrapper<CardVoucherInfo> readQw = new QueryWrapper<>();
        readQw.eq("id", couponID);

        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.eq("id", couponID)
                .eq("MallID", mallID)
                .in("UseState", ucsListForThaw)
                .eq("State", stateCode)
                .set("State", targetStateCode)
                .set("UpdateTime", LocalDateTime.now());

        return findOneAndUpdate(readQw, uw);
    }

    /**
     * 通过商场ID+券码集合查询票券【接口专用】
     */
    public List<CardVoucherInfo> getMallAnVCodeList(List<CouponInfo_CancelVerifiParam> param) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.and(w -> {
            for (int i = 0; i < param.size(); i++) {
                CouponInfo_CancelVerifiParam item = param.get(i);
                if (i == 0) {
                    w.and(inner -> inner.eq("VCode", item.getVCode())
                            .and(nested -> nested.eq("MallID", item.getMallID())
                                    .or(orNested -> orNested.in("JoinMallIDList", item.getMallID()))));
                } else {
                    w.or(inner -> inner.eq("VCode", item.getVCode())
                            .and(nested -> nested.eq("MallID", item.getMallID())
                                    .or(orNested -> orNested.in("JoinMallIDList", item.getMallID()))));
                }
            }
        });
        return handleCouponList(getList(qw));
    }

    /**
     * 查询券详情集合
     */
    public List<CardVoucherInfo> getByIDList(List<Long> idList) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.in("id", idList);
        return handleCouponList(getList(qw));
    }

    /**
     * 修改券使用状态[取消核销接口专用]
     */
    public CardVoucherInfo updateUseStateAPI(long cviID, UseCouponState useState) {
        QueryWrapper<CardVoucherInfo> readQw = new QueryWrapper<>();
        readQw.eq("id", cviID);

        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.eq("id", cviID)
                .eq("UseState", UseCouponState.Used.getCode())
                .eq("State", State.Normal.getCode())
                .set("UseState", useState.getCode())
                .set("UpdateTime", LocalDateTime.now());

        switch (useState) {
            case Normal:
                uw.gt("OverdueTime", LocalDateTime.now());
                break;
            case Expire:
                uw.lt("OverdueTime", LocalDateTime.now());
                break;
            default:
                return null;
        }

        return handleCoupon(findOneAndUpdate(readQw, uw));
    }

    /**
     * 修改撤销次数[券撤销核销接口专用]
     */
    public void updateCancelCount(long cviID) {
        QueryWrapper<CardVoucherInfo> readQw = new QueryWrapper<>();
        readQw.eq("id", cviID);
        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.eq("id", cviID)
                .setSql("CancelCount=CancelCount+1")
                .set("UpdateTime", LocalDateTime.now());
        findOneAndUpdate(readQw, uw);
    }

    /**
     * 卡券领取撤销接口,更新状态为领取撤销[券领取撤销接口专用]
     */
    public CardVoucherInfo couponGetCancelUpdateState(long id, State state) {
        QueryWrapper<CardVoucherInfo> readQw = new QueryWrapper<>();
        readQw.eq("id", id);

        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .eq("State", state.getCode())
                .notIn("UseState", List.of(UseCouponState.Used.getCode(), UseCouponState.Donation.getCode(), UseCouponState.GroupbuyCancel.getCode()))
                .set("UseState", UseCouponState.GroupbuyCancel.getCode())
                .set("UpdateTime", LocalDateTime.now());

        return handleCoupon(findOneAndUpdate(readQw, uw));
    }

    /**
     * 卡券领取撤销接口回滚
     */
    public void couponGetCancelRoolBack(long id, Integer useState) {
        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .set("State", State.Normal.getCode())
                .set("UseState", useState)
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }

    /**
     * 根据VCode获取券ID
     */
    public long getIDByVCode(long mid, String vCode) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.eq("MallID", mid).eq("VCode", vCode);
        qw.select("id");

        CardVoucherInfo result = get(qw);
        return result != null ? result.getId() : 0;
    }

    /**
     * 获取需要作废的券信息【券作废接口专用】
     */
    public List<CardVoucherInfo> getListForCancel(long mallID, long userID, List<String> businessIDs, List<String> vCodes) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID);

        if (userID > 0) {
            qw.eq("UserID", userID);
        }
        if (businessIDs != null && !businessIDs.isEmpty()) {
            qw.in("BussinessID", businessIDs);
        }
        if (vCodes != null && !vCodes.isEmpty()) {
            qw.in("VCode", vCodes);
        }

        qw.select("id", "CVRID", "State", "UseState",
                "PICMID", "BussinessID", "VCode", "UserID", "CreateTime", "Name", "Type");
        qw.last("LIMIT 999");
        return handleCouponList(getList(qw));
    }

    /**
     * 获取需要核销的券信息集合【核销接口专用】
     */
    public List<CardVoucherInfo> getListForUse(long mallID, List<String> vCodes) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.in("VCode", vCodes).in("JoinMallIDList", mallID);
        // 全量查询（MySQL中字段选择对性能影响较小）
        return handleCouponList(getList(qw));
    }

    /**
     * 券转赠
     */
    public CardVoucherInfo donation(long couponID, long userID) {
        QueryWrapper<CardVoucherInfo> readQw = new QueryWrapper<>();
        readQw.eq("id", couponID);

        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.eq("id", couponID)
                .eq("State", State.Normal.getCode())
                .eq("ReceiveState", ReceiveState.Receive.getCode())
                .eq("UseState", UseCouponState.Normal.getCode())
                .gt("OverdueTime", LocalDateTime.now())
                .set("UserID", userID)
                .set("UserName", null)
                .set("NickName", null)
                .set("Mobile", null)
                .set("CardNo", null)
                .set("UpdateTime", LocalDateTime.now());

        return handleCoupon(findOneAndUpdate(readQw, uw));
    }

    /**
     * 根据券ID或券码获取券基本信息【内部使用】
     * 注：MongoDB fields().exclude不支持，改为全量查询
     */
    public CardVoucherInfo getByUserAndIdOrVCode(long userID, long couponID, String vcode) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.eq("UserID", userID);

        if (couponID > 0) {
            qw.eq("id", couponID);
        } else {
            qw.eq("VCode", vcode);
        }

        return handleCoupon(get(qw));
    }

    /**
     * 根据传入券码获取对应券数据【CheckVCode接口专用】
     */
    public CardVoucherInfo getForCheckVCode(long mallID, String vcode) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.eq("VCode", vcode).in("JoinMallIDList", mallID);
        qw.select("id", "VCode", "CVRID", "UseState", "State",
                "UserID", "NickName", "Mobile", "EnableTime", "OverdueTime", "ReceiveState",
                "VerifiRuleVersionID", "IsCompensation", "IsCompenScale", "OperatorName");

        return handleCoupon(get(qw));
    }

    private CardVoucherInfo handleCoupon(CardVoucherInfo coupon) {
        if (coupon == null) {
            return null;
        }
        Integer useState = coupon.getUseState();
        LocalDateTime overdueTime = coupon.getOverdueTime();
        if (useState != null && useState == UseCouponState.Normal.getCode()
                && overdueTime != null && !overdueTime.isAfter(LocalDateTime.now())) {
            coupon.setUseState(UseCouponState.Expire.getCode());
        }
        return coupon;
    }

    private List<CardVoucherInfo> handleCouponList(List<CardVoucherInfo> couponList) {
        if (couponList == null || couponList.isEmpty()) {
            return couponList;
        }
        for (CardVoucherInfo coupon : couponList) {
            handleCoupon(coupon);
        }
        return couponList;
    }

    public List<CardVoucherInfo> getListForCheckVCode(long mallID, long userID, long cvrID, int platformType, int limit) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.eq("UserID", userID)
                .in("JoinMallIDList", mallID)
                .eq("CVRID", cvrID)
                .eq("PlatformType", platformType)
                .eq("State", State.Normal.getCode())
                .eq("ReceiveState", ReceiveState.Receive.getCode())
                .eq("UseState", UseCouponState.Normal.getCode())
                .gt("OverdueTime", LocalDateTime.now());
        qw.select("id", "VCode", "CVRID", "UseState", "State",
                "UserID", "NickName", "Mobile", "EnableTime", "OverdueTime", "ReceiveState",
                "VerifiRuleVersionID", "IsCompensation", "IsCompenScale", "OperatorName");
        qw.orderByAsc("OverdueTime");
        qw.last("LIMIT " + limit);
        return handleCouponList(getList(qw));
    }

    public List<CardVoucherInfo> getListByOldUserID(MergeParam request) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.eq("MallID", request.getMallID())
                .eq("UserID", request.getOldUserID())
                .select("id", "CVRID")
                .last("LIMIT 0, 9999");
        return getList(qw);
    }

    public void merge(MergeParam request, List<Long> couponIds) {
        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.eq("MallID", request.getMallID())
                .in("_id", couponIds)
                .set("UserID", request.getNewUserID())
                .set("OriginalUID", request.getOldUserID())
                .set("UpdateTime", LocalDateTime.now());
        if (request.getUserName() != null && !request.getUserName().isEmpty()) {
            uw.set("UserName", request.getUserName());
        }
        if (request.getNickName() != null && !request.getNickName().isEmpty()) {
            uw.set("NickName", request.getNickName());
        }
        if (request.getCardNo() != null && !request.getCardNo().isEmpty()) {
            uw.set("CardNo", request.getCardNo());
        }
        if (request.getMobile() != null && !request.getMobile().isEmpty()) {
            uw.set("Mobile", request.getMobile());
        }
        updateMany(uw);
    }

    public CardVoucherInfo findOneAndUpdateState(Long couponID, Long mallID, Long userID,
                                                  List<Integer> useStateList, State targetState) {
        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.eq("_id", couponID)
                .eq("MallID", mallID)
                .eq("UserID", userID)
                .in("UseState", useStateList)
                .set("State", targetState.getCode())
                .set("DelTime", LocalDateTime.now())
                .set("UpdateTime", LocalDateTime.now());
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<CardVoucherInfo>().eq("_id", couponID);
        return findOneAndUpdate(qw, uw);
    }

    public void insertBatchAsync(List<CardVoucherInfo> list) {
        insertBatch(list);
    }
}
