package com.jd.mallcoo.cardvoucher.mp.repository.info;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.common.utils.BaseNumberUtil;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.enums.Basic.ReceiveState;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.mp.repository.util.HandleCouponHelper;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 卡券信息仓储
 * 对应 C#: CardVoucherInfoRepositoryAsync (Mc.CardVoucher.MP.Repository.Info)
 */
@Repository
@Deprecated
public class CardVoucherInfoRepository extends ExtCardVoucherBaseRepository<CardVoucherInfo, Long> {

    /**
     * 获取即将过期的券【券过期服务使用】
     *
     * @param ids 券ID集合
     * @param overdueTime 券过期时间
     * @return 卡券信息列表
     */
    public List<CardVoucherInfo> getExpiredCouponByIDs(List<Long> ids, LocalDateTime overdueTime) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.in("_id", ids)
                .eq("State", State.Normal.getCode())
                .eq("ReceiveState", ReceiveState.Receive.getCode())
                .eq("UseState", UseCouponState.Normal.getCode())
                .le("OverdueTime", overdueTime)
                .select("_id", "MallID", "UserID", "CVRID", "BussinessID",
                        "PICID", "TraceID", "OverdueTime");
        return getList(qw);
    }

    /**
     * 把券状态改为已过期【券过期服务使用】
     *
     * @param ids 券ID集合
     * @param overdueTime 券过期时间
     */
    public void expiredCoupon(List<Long> ids, LocalDateTime overdueTime) {
        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.in("_id", ids)
                .eq("State", State.Normal.getCode())
                .eq("ReceiveState", ReceiveState.Receive.getCode())
                .eq("UseState", UseCouponState.Normal.getCode())
                .le("OverdueTime", overdueTime)
                .set("UseState", UseCouponState.Expire.getCode())
                .set("UpdateTime", LocalDateTime.now());
        updateMany(uw);
    }

    /**
     * 查询券详情集合-根据券ID
     *
     * @param idList 券ID集合
     * @return 卡券信息列表
     */
    public List<CardVoucherInfo> getByIDList(List<Long> idList) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.in("_id", idList);
        return HandleCouponHelper.handleCouponList(getList(qw));
    }

    /**
     * 根据商场ID与VCode查询卡券ID
     *
     * @param mallId 商场ID
     * @param vcode 券码
     * @return 卡券信息
     */
    public CardVoucherInfo getCVIIDByVCode(long mallId, String vcode) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.and(w -> w.eq("MallID", mallId).or(nested -> nested.in("JoinMallIDList", mallId)))
                .eq("VCode", vcode);
        return HandleCouponHelper.handleCoupon(get(qw));
    }

    /**
     * 根据ID集合获取对应的券集合
     *
     * @param ids 券ID集合
     * @return 卡券信息列表
     */
    public List<CardVoucherInfo> getListByIDs(List<Long> ids) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.in("_id", ids)
                .select("UserID", "MallID", "_id", "Mobile", "NickName", "CardNo",
                        "OverdueTime", "UseState", "VCode", "Name");
        return HandleCouponHelper.handleCouponList(getList(qw));
    }

    /**
     * 根据ID集合获取对应的券集合 发券成功后通知用户任务专用
     *
     * @param ids 券ID集合
     * @return 卡券信息列表
     */
    public List<CardVoucherInfo> getListByIDsSend(List<Long> ids) {
        List<Long> idList = new java.util.ArrayList<>();
        ids.forEach(idList::add);
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.in("_id", idList)
                .select("_id", "VCode", "Name", "Type", "MallID", "OverdueTime", "EnableTime");
        return HandleCouponHelper.handleCouponList(getList(qw));
    }

    /**
     * 根据券码获取对应券ID【内部功能使用】
     *
     * @param vcode 券码
     * @return 券ID
     */
    public long getIDByVCode(String vcode) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.eq("VCode", vcode).select("_id");
        CardVoucherInfo coupon = get(qw);
        return coupon != null ? coupon.getId() : 0;
    }

    /**
     * 直接作废一批指定的券【手动作废券功能专用】
     *
     * @param mallID 商场ID
     * @param vcodeList 券码集合
     */
    public void updateByCouponInvalid(long mallID, List<String> vcodeList) {
        List<String> codes = new java.util.ArrayList<>();
        vcodeList.forEach(codes::add);
        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.in("VCode", codes).eq("MallID", mallID)
                .set("UseState", UseCouponState.GroupbuyCancel.getCode())
                .set("UpdateTime", LocalDateTime.now());
        updateMany(uw);
    }

    /**
     * 根据一大批券码获取其对应的券基础ID【手动作废券功能专用】
     *
     * @param mallID 商场ID
     * @param vcodeList 券码集合
     * @return 卡券信息列表
     */
    public List<CardVoucherInfo> getInvalidIdsByVCodes(long mallID, List<String> vcodeList) {
        List<String> codes = new java.util.ArrayList<>();
        vcodeList.forEach(codes::add);
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.in("VCode", codes).eq("MallID", mallID)
                .select("_id", "MallID", "CouponCenterRuleID", "UserID");
        return getList(qw);
    }

    /**
     * 获取指定的一批券模板发出去的券总数量【猫酷券】
     *
     * @param cvrIDs 券模板ID集合
     * @return 数量
     */
    public long getCountByCVRID(List<Long> cvrIDs) {
        List<Long> ids = new java.util.ArrayList<>();
        cvrIDs.forEach(ids::add);
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.in("CVRID", ids).eq("PlatformType", 1);
        return count(qw);
    }

    /**
     * 获取指定券模板对应的所有券ID
     *
     * @param cvrIDList 券模板ID集合
     * @return 卡券信息列表
     */
    public List<CardVoucherInfo> getIDsByCVRIDs(List<Long> cvrIDList) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.in("CVRID", cvrIDList).eq("PlatformType", 1).select("_id");
        return getList(qw);
    }

    /**
     * 变更指定券的适用商场数据
     *
     * @param ids 券ID集合
     * @param joinMallIDList 券适用商场ID集合
     */
    public void updateJoinMallIDList(List<Long> ids, List<Long> joinMallIDList) {
        List<Long> idList = new java.util.ArrayList<>();
        ids.forEach(idList::add);
        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.in("_id", idList)
                .set("JoinMallIDList", joinMallIDList)
                .set("UpdateTime", LocalDateTime.now());
        updateMany(uw);
    }

    /**
     * 根据券ID获取起对应的券明细信息
     *
     * @param groupID 集团ID
     * @param mallID 商场ID
     * @param shopID 商户ID
     * @param couponID 券ID
     * @return 卡券信息
     */
    public CardVoucherInfo getDetailByID(long groupID, long mallID, long shopID, long couponID) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.eq("_id", couponID);
        if (BaseNumberUtil.gtZero(groupID)) {
            qw.eq("GroupID", groupID);
        }
        if (BaseNumberUtil.gtZero(mallID)) {
            qw.eq("MallID", mallID);
        }
        if (BaseNumberUtil.gtZero(shopID)) {
            qw.eq("ShopID", shopID);
        }
        return HandleCouponHelper.handleCoupon(get(qw));
    }

    /**
     * 查询券详情集合-根据券码【后台券核销查询专用】
     * 注：因为后台券核销会在核销后立刻查询，所以此处改为查主库
     *
     * @param vcodeList 券码集合
     * @return 卡券信息列表
     */
    public List<CardVoucherInfo> getListByVCodeListForMpUse(List<String> vcodeList) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.in("VCode", vcodeList);
        return HandleCouponHelper.handleCouponList(getList(qw));
    }

    /**
     * 使用券【临时为刷数据工具提供服务】
     *
     * @param mallID 商场ID
     * @param mallName 商场名称
     * @param vcode 券码
     * @return 卡券信息
     */
    public CardVoucherInfo useByConsole(long mallID, String mallName, String vcode) {
        QueryWrapper<CardVoucherInfo> readQw = new QueryWrapper<>();
        readQw.eq("MallID", mallID).eq("VCode", vcode).eq("PlatformType", 6);

        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.eq("MallID", mallID).eq("VCode", vcode).eq("PlatformType", 6)
                .set("OperatorMallID", mallID)
                .set("OperatorMallName", mallName)
                .set("OperatorID", 1)
                .set("OperatorName", "云闪付")
                .set("OperatorTime", LocalDateTime.now())
                .set("VerificationSource", 56)
                .set("UseState", UseCouponState.Used.getCode())
                .set("UpdateTime", LocalDateTime.now());
        return findOneAndUpdate(readQw, uw);
    }
}
