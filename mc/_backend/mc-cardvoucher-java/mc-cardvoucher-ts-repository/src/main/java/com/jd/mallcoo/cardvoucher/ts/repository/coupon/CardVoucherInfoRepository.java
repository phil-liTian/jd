package com.jd.mallcoo.cardvoucher.ts.repository.coupon;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.enums.Basic.ReceiveState;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券信息-异步仓储
 * 对应 C#: CardVoucherInfoRepositoryAsync
 */
@Repository
public class CardVoucherInfoRepository extends ExtCardVoucherBaseRepository<CardVoucherInfo, Long> {

    // ========== 新增券信息 ==========

    /**
     * 新增券信息
     *
     * @param cvi 卡券信息实体
     */
    public void add(CardVoucherInfo cvi) {
        insert(cvi);
    }

    // ========== 根据券码批量将券状态从"未领取"变更为"已领取" ==========

    /**
     * 根据券码批量将券状态从"未领取"变更为"已领取"
     *
     * @param mallID   商场ID
     * @param vCodeList 券码集合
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

    // ========== 修改领取状态 ==========

    /**
     * 修改领取状态
     *
     * @param idList       券ID集合
     * @param receiveState 领取状态
     */
    public void updateReceiveState(List<Long> idList, ReceiveState receiveState) {
        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.in("id", idList)
                .eq("ReceiveState", ReceiveState.NotReceive.getCode())
                .set("ReceiveState", receiveState.getCode())
                .set("ReceiveTime", LocalDateTime.now())
                .set("UpdateTime", LocalDateTime.now());
        updateMany(uw);
    }

    // ========== 设置券的VCode ==========

    /**
     * 设置券的VCode（UpdateOne）
     * 没必要用FindOneAndUpdate，会拖慢数据处理速度
     *
     * @param cviID      券ID
     * @param vcode      VCode
     * @param centerVCode 券中心券码
     */
    public void setVCode(long cviID, String vcode, String centerVCode) {
        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.eq("id", cviID)
                .set("VCode", vcode)
                .set("PlatformVCode", vcode)
                .set("CenterVCode", centerVCode)
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }

    // ========== 废弃券 ==========

    /**
     * 废弃券
     *
     * @param cviIDList 券ID集合
     */
    public void abandoned(List<Long> cviIDList) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.in("id", cviIDList);
        delete(qw);
    }

    // ========== 核销 ==========

    /**
     * 核销
     *
     * @param param 券信息参数
     * @return 更新后的券信息
     */
    public CardVoucherInfo use(CardVoucherInfo param) {
        QueryWrapper<CardVoucherInfo> readQw = new QueryWrapper<>();
        readQw.eq("id", param.getId());

        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.eq("id", param.getId())
                .eq("State", State.Normal.getCode())
                .eq("ReceiveState", ReceiveState.Receive.getCode());
        applyUseStateFilter(uw, UseCouponState.Normal);

        uw.set("OperatorMallID", param.getOperatorMallID())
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

        return findOneAndUpdate(readQw, uw);
    }

    // ========== 撤销核销 ==========

    /**
     * 取消核销
     *
     * @param cviIDList 券ID集合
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

    // ========== 冻结/解冻 单张卡券 ==========

    /**
     * 冻结/解冻 单张卡券
     *
     * @param mallID   商场ID
     * @param couponID 券ID
     * @param isFreeze 是否冻结
     * @return 更新后的券信息
     */
    public CardVoucherInfo singleFreezeAndThaw(long mallID, long couponID, boolean isFreeze) {
        QueryWrapper<CardVoucherInfo> readQw = new QueryWrapper<>();
        readQw.eq("id", couponID);

        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.eq("id", couponID)
                .eq("MallID", mallID)
                .in("UseState", UseCouponState.Normal.getCode(), UseCouponState.Expire.getCode())
                .eq("State", isFreeze ? State.Normal.getCode() : State.Freezed.getCode())
                .set("State", isFreeze ? State.Freezed.getCode() : State.Normal.getCode())
                .set("UpdateTime", LocalDateTime.now());

        return findOneAndUpdate(readQw, uw);
    }

    // ========== 查询券详情集合 ==========

    /**
     * 查询券详情集合-根据券ID
     *
     * @param idList 券ID集合
     * @return 券信息列表
     */
    public List<CardVoucherInfo> getByIDList(List<Long> idList) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.in("id", idList);
        return getList(qw);
    }

    // ========== 券转赠 ==========

    /**
     * 券转赠
     *
     * @param couponID 券ID
     * @param userID   用户ID
     * @return 更新后的券信息
     */
    public CardVoucherInfo donation(long couponID, long userID) {
        QueryWrapper<CardVoucherInfo> readQw = new QueryWrapper<>();
        readQw.eq("id", couponID);

        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.eq("id", couponID)
                .eq("State", State.Normal.getCode())
                .eq("ReceiveState", ReceiveState.Receive.getCode());
        applyUseStateFilter(uw, UseCouponState.Normal);

        uw.set("UserID", userID)
                .set("UserName", null)
                .set("NickName", null)
                .set("Mobile", null)
                .set("CardNo", null)
                .set("UpdateTime", LocalDateTime.now());

        return findOneAndUpdate(readQw, uw);
    }

    // ========== 根据VCode获取券ID ==========

    /**
     * 根据VCode获取券ID
     *
     * @param mid   MallID
     * @param vCode 券码
     * @return 券ID
     */
    public long getIDByVCode(long mid, String vCode) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.eq("MallID", mid).eq("VCode", vCode);
        qw.select("id");
        CardVoucherInfo result = get(qw);
        return result != null ? result.getId() : 0;
    }

    // ========== 券表通用的使用状态查询条件拼接 ==========

    /**
     * 券表通用的使用状态查询条件拼接
     *
     * @param uw       更新条件包装器
     * @param useState 券使用状态
     */
    private void applyUseStateFilter(UpdateWrapper<CardVoucherInfo> uw, UseCouponState useState) {
        if (useState == null || useState == UseCouponState.None) {
            return;
        }

        switch (useState) {
            case Normal:
                uw.eq("UseState", UseCouponState.Normal.getCode())
                        .gt("OverdueTime", LocalDateTime.now());
                break;
            case Expire:
                uw.and(w -> w.eq("UseState", UseCouponState.Expire.getCode())
                        .or(n -> n.eq("UseState", UseCouponState.Normal.getCode())
                                .le("OverdueTime", LocalDateTime.now())));
                break;
            default:
                uw.eq("UseState", useState.getCode());
                break;
        }
    }

    // ========== 根据ID集合获取其对应的券信息数据集合【发券接口后续步骤补全接口专用】 ==========

    /**
     * 根据ID集合获取其对应的券信息数据集合【发券接口后续步骤补全接口专用】
     *
     * @param couponIdList 券ID集合
     * @return 券信息列表
     */
    public List<CardVoucherInfo> getListByFollowUp(List<Long> couponIdList) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.in("id", couponIdList);
        qw.select("id", "CouponCenterRuleID", "CVRID", "MallID", "MallName", "GroupID",
                "UserID", "SendShopID", "SendType", "CreateTime", "Verification",
                "OperatorMallID", "OperatorMallName", "OperatorShopID", "OverdueTime",
                "IsExpireMsg", "UseState", "PICID", "BussinessID", "TraceID");
        return getList(qw);
    }

    // ========== 用户信息补全 ==========

    /**
     * 用户信息补全
     *
     * @param id       券ID
     * @param nickName 用户昵称
     * @param mobile   用户手机号
     * @param cardNo   会员卡号
     */
    public void userInfoCompletion(long id, String nickName, String mobile, String cardNo) {
        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .set("NickName", nickName)
                .set("Mobile", mobile)
                .set("CardNo", cardNo)
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }

    // ========== 根据ID查询其对应券详情 ==========

    /**
     * 根据ID查询其对应券详情
     *
     * @param id 券ID
     * @return 券信息
     */
    public CardVoucherInfo getById(long id) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.eq("id", id);
        return get(qw);
    }

    // ========== 获取指定券模板对应的所有券ID ==========

    /**
     * 获取指定券模板对应的所有券ID
     *
     * @param cvrIdList 券模板ID集合
     * @return 券信息列表
     */
    public List<CardVoucherInfo> getIdsByCvrIds(List<Long> cvrIdList) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.in("CVRID", cvrIdList).eq("PlatformType", 1);
        qw.select("id");
        return getList(qw);
    }

    // ========== 变更指定券的适用商场数据 ==========

    /**
     * 变更指定券的适用商场数据
     *
     * @param ids            券ID集合
     * @param joinMallIdList 券适用商场ID集合
     */
    public void updateJoinMallIdList(List<Long> ids, List<Long> joinMallIdList) {
        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.in("id", ids)
                .set("JoinMallIDList", joinMallIdList)
                .set("UpdateTime", LocalDateTime.now());
        updateMany(uw);
    }

    // ========== 获取Vcode为Null的券 ==========

    /**
     * 获取Vcode为Null的券【Vcode服务使用】
     *
     * @return 券信息列表
     */
    public List<CardVoucherInfo> getVcodeIsNull() {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.isNull("VCode");
        return getList(qw, 50);
    }

    // ========== 设置券的VCode ==========

    /**
     * 设置券的VCode
     *
     * @param cviId      券ID
     * @param vcode      VCode
     * @param centerVCode 券中心券码
     * @param batchNo    批次编号
     * @return 更新后的券信息
     */
    public CardVoucherInfo setVCode(long cviId, String vcode, String centerVCode, String batchNo) {
        QueryWrapper<CardVoucherInfo> readQw = new QueryWrapper<>();
        readQw.eq("id", cviId);

        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.eq("id", cviId).isNull("VCode")
                .set("VCode", vcode)
                .set("PlatformVCode", vcode)
                .set("CenterVCode", centerVCode)
                .set("BatchNO", batchNo)
                .set("UpdateTime", LocalDateTime.now());

        return findOneAndUpdate(readQw, uw);
    }

    // ========== 查询券详情集合 ==========

    /**
     * 查询券详情集合-根据券ID
     *
     * @param idList 券ID集合
     * @return 券信息列表
     */
    public List<CardVoucherInfo> getByIdList(List<Long> idList) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.in("id", idList);
        return getList(qw);
    }

    /**
     * 根据ID集合获取对应的券集合【发券成功后通知用户任务专用】
     *
     * @param ids 券ID集合
     * @return 券信息列表
     */
    public List<CardVoucherInfo> getListByIdsSend(List<Long> ids) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.in("id", ids);
        qw.select("id", "VCode", "Name", "Type", "MallID", "OverdueTime", "EnableTime");
        return getList(qw);
    }

    /**
     * 根据ID集合获取对应的券集合【券定时过期任务专用】
     *
     * @param ids 券ID集合
     * @return 券信息列表
     */
    public List<CardVoucherInfo> getListByIdsExpire(List<Long> ids) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
        qw.in("id", ids);
        qw.select("UserID", "MallID", "id", "Mobile", "NickName", "CardNo",
                "OverdueTime", "UseState", "VCode", "Name");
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
    public List<CardVoucherInfo> getExpiredCouponByIds(List<Long> ids, LocalDateTime overdueTime) {
        QueryWrapper<CardVoucherInfo> qw = getFilterByExpired(ids, overdueTime);
        qw.select("id", "MallID", "UserID", "CVRID", "BussinessID", "PICID", "TraceID", "OverdueTime");
        return getList(qw);
    }

    /**
     * 创建过期券查询条件
     *
     * @param ids         券ID集合
     * @param overdueTime 过期时间
     * @return 查询条件
     */
    private QueryWrapper<CardVoucherInfo> getFilterByExpired(List<Long> ids, LocalDateTime overdueTime) {
        QueryWrapper<CardVoucherInfo> qw = new QueryWrapper<>();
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
        UpdateWrapper<CardVoucherInfo> uw = new UpdateWrapper<>();
        uw.in("id", ids)
                .eq("State", State.Normal.getCode())
                .eq("ReceiveState", ReceiveState.Receive.getCode())
                .eq("UseState", UseCouponState.Normal.getCode())
                .le("OverdueTime", overdueTime)
                .set("UseState", UseCouponState.Expire.getCode())
                .set("UpdateTime", LocalDateTime.now());
        updateMany(uw);
    }
}
