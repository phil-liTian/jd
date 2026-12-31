package com.jd.mallcoo.cardvoucher.coupon.api.repository.record;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.SendCoupon_UserInfo;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.ReceiveState;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Arrays;
import java.util.List;

/**
 * 券明细V2仓储（忽略MallID）
 * <p>
 * 对应 V1 {@code CardVoucherInfoRepository}，数据源：coupon_ext
 */
@Repository
public class CardVoucherInfoV2Repository extends ExtCardVoucherBaseRepository<CardVoucherInfoV2, Long> {

    /**
     * 可冻结/解冻的券使用状态白名单：仅 Normal / Expire 的券允许冻结或解冻。
     * 既用于 service 层预筛（HasExecpCoupon 提示），也用于仓储层原子更新的 CAS 条件。
     */
    public static final List<Integer> FREEZE_THAW_USE_STATES = Arrays.asList(
            UseCouponState.Normal.getCode(), UseCouponState.Expire.getCode());

    /**
     * 根据券ID或券码获取券基本信息【内部使用】
     * <p>
     * 对齐 V1 {@code CardVoucherInfoRepository.getByUserAndIdOrVCode}：
     * couponID &gt; 0 按 id 查询，否则按 VCode 查询，均带 UserID 过滤；
     * 查询后做惰性过期处理（handleCoupon）。
     *
     * @param userID   用户ID
     * @param couponID 券ID（&gt;0 时按此查询）
     * @param vcode    券码（couponID&lt;=0 时按此查询）
     * @return 券明细V2
     */
    public CardVoucherInfoV2 getByUserAndIdOrVCode(long userID, long couponID, String vcode) {
        QueryWrapper<CardVoucherInfoV2> qw = new QueryWrapper<>();
        qw.eq("UserID", userID);

        if (couponID > 0) {
            qw.eq("id", couponID);
        } else {
            qw.eq("VCode", vcode);
        }

        return handleCoupon(get(qw));
    }

    /**
     * 根据券码获取券ID
     * <p>
     * 对齐 V1 {@code CardVoucherInfoRepository.getIDByVCode}，
     * V2 无 MallID，仅按 VCode 查询（VCode 全局唯一）
     *
     * @param vCode 券码
     * @return 券ID，未找到返回 0
     */
    public long getIDByVCode(String vCode) {
        QueryWrapper<CardVoucherInfoV2> qw = new QueryWrapper<>();
        qw.eq("VCode", vCode);
        qw.select("id");

        CardVoucherInfoV2 result = get(qw);
        return result != null ? result.getId() : 0;
    }

    /**
     * 券转赠：原子更新券持有人
     * <p>
     * 对齐 V1 {@code CardVoucherInfoRepository.donation}
     *
     * @param couponID 券ID
     * @param userID   新持有人ID
     * @return 更新后的券明细V2，未匹配返回 null
     */
    public CardVoucherInfoV2 donation(long couponID, long userID) {
        QueryWrapper<CardVoucherInfoV2> readQw = new QueryWrapper<>();
        readQw.eq("id", couponID);

        UpdateWrapper<CardVoucherInfoV2> uw = new UpdateWrapper<>();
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
     * 惰性过期处理：UseState=Normal 但已过 OverdueTime 则置为 Expire
     * <p>
     * 对齐 V1 {@code CardVoucherInfoRepository.handleCoupon}
     *
     * @param coupon 券明细V2
     * @return 处理后的券明细V2
     */
    private CardVoucherInfoV2 handleCoupon(CardVoucherInfoV2 coupon) {
        if (coupon == null) {
            return null;
        }
        int useState = coupon.getUseState();
        LocalDateTime overdueTime = coupon.getOverdueTime();
        if (useState == UseCouponState.Normal.getCode()
                && overdueTime != null && !overdueTime.isAfter(LocalDateTime.now())) {
            coupon.setUseState(UseCouponState.Expire.getCode());
        }
        return coupon;
    }

    /**
     * 新增券信息
     *
     * @param cvi 券明细V2
     */
    public void add(CardVoucherInfoV2 cvi) {
        insert(cvi);
    }

    /**
     * 批量检查是否已经发送过[发券接口专用]
     * <p>
     * 按 (UserID, TraceID) 批量 OR 查询，V2 无 MallID 字段。
     *
     * @param sendUserInfoList 发券用户信息集合
     * @return 已发放过的券集合
     */
    public List<CardVoucherInfoV2> batchCheckSend(List<SendCoupon_UserInfo> sendUserInfoList) {
        QueryWrapper<CardVoucherInfoV2> qw = new QueryWrapper<>();
        qw.and(w -> {
            for (int i = 0; i < sendUserInfoList.size(); i++) {
                SendCoupon_UserInfo info = sendUserInfoList.get(i);
                // 免 UserID 渠道可不传 UserID，券落库 UserID=0，去重也按 0 匹配（避免 eq(null) 生成 IS NULL 漏判）
                long userID = info.getUserID() == null ? 0L : info.getUserID();
                if (i == 0) {
                    w.and(inner -> inner.eq("UserID", userID)
                            .eq("TraceID", info.getTraceID()));
                } else {
                    w.or(inner -> inner.eq("UserID", userID)
                            .eq("TraceID", info.getTraceID()));
                }
            }
        });
        qw.select("id", "UserID", "TraceID", "CVRID",
                "VCode", "EnableTime", "OverdueTime", "BussinessID");
        return getList(qw);
    }

    /**
     * 检查是否已经发送过[发券接口专用]
     *
     * @param item 发券用户信息
     * @return 已发放过的券，未找到返回 null
     */
    public CardVoucherInfoV2 checkSend(SendCoupon_UserInfo item) {
        QueryWrapper<CardVoucherInfoV2> qw = new QueryWrapper<>();
        qw.eq("UserID", item.getUserID())
                .eq("TraceID", item.getTraceID())
                .last("LIMIT 1");
        return get(qw);
    }

    /**
     * 批量作废券[退券专用]
     *
     * @param cviIDList 券ID集合
     */
    public void abandoned(List<Long> cviIDList) {
        UpdateWrapper<CardVoucherInfoV2> uw = new UpdateWrapper<>();
        uw.in("id", cviIDList)
                .set("State", State.Deleted.getCode())
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }

    /**
     * 修改领取状态
     *
     * @param idList       券ID集合
     * @param receiveState 目标领取状态
     */
    public void updateReceiveState(List<Long> idList, int receiveState) {
        UpdateWrapper<CardVoucherInfoV2> uw = new UpdateWrapper<>();
        uw.in("id", idList)
                .set("ReceiveState", receiveState)
                .set("ReceiveTime", LocalDateTime.now())
                .set("UpdateTime", LocalDateTime.now());
        updateMany(uw);
    }

    /**
     * 获取需要核销的券信息集合【核销接口专用】
     * <p>
     * V2 无 MallID/JoinMallIDList，仅按 VCode 查询（VCode 全局唯一）；
     * 核销方权限由 service 层通过 CardVoucherRuleOrg 校验。
     *
     * @param vCodes 券码集合
     * @return 券明细V2集合（含惰性过期处理）
     */
    public List<CardVoucherInfoV2> getListForUse(List<String> vCodes) {
        QueryWrapper<CardVoucherInfoV2> qw = new QueryWrapper<>();
        qw.in("VCode", vCodes);
        return handleCouponList(getList(qw));
    }

    /**
     * 通过券码集合查询券【撤销核销/撤销核销Check接口专用】
     * <p>
     * 对齐 V1 {@code CardVoucherInfoRepository.getMallAnVCodeList}，V2 无 MallID/JoinMallIDList，
     * 仅按 VCode 查询（VCode 全局唯一），核销方权限由 service 层通过 UseNodeID 校验。
     *
     * @param vCodes 券码集合
     * @return 券明细V2集合（含惰性过期处理）
     */
    public List<CardVoucherInfoV2> getListForCancelVerifi(List<String> vCodes) {
        QueryWrapper<CardVoucherInfoV2> qw = new QueryWrapper<>();
        qw.in("VCode", vCodes);
        return handleCouponList(getList(qw));
    }

    /**
     * 查询券详情集合【第三方券码补全专用】
     * <p>
     * 对齐 V1 {@code CardVoucherInfoRepository.getByIDList}。
     *
     * @param idList 券ID集合
     * @return 券明细V2集合（含惰性过期处理）
     */
    public List<CardVoucherInfoV2> getByIDList(List<Long> idList) {
        QueryWrapper<CardVoucherInfoV2> qw = new QueryWrapper<>();
        qw.in("id", idList);
        return handleCouponList(getList(qw));
    }

    /**
     * 修改券使用状态【撤销核销接口专用】
     * <p>
     * 对齐 V1 {@code CardVoucherInfoRepository.updateUseStateAPI}：仅对 UseState=Used &amp; State=Normal 的券，
     * 依据目标状态（Normal/Expire）附加过期时间条件后原子更新；
     * 同时回滚 {@link #use} 核销时写入的核销人/核销渠道来源/核销方节点/核销渠道ID 等字段。
     *
     * @param cviID    券ID
     * @param useState 目标使用状态（Normal/Expire）
     * @return 更新后的券明细V2，未匹配返回 null
     */
    public CardVoucherInfoV2 updateUseStateAPI(long cviID, UseCouponState useState) {
        QueryWrapper<CardVoucherInfoV2> readQw = new QueryWrapper<>();
        readQw.eq("id", cviID);

        UpdateWrapper<CardVoucherInfoV2> uw = new UpdateWrapper<>();
        uw.eq("id", cviID)
                .eq("UseState", UseCouponState.Used.getCode())
                .eq("State", State.Normal.getCode())
                .set("UseState", useState.getCode())
                // 回滚 use() 核销时写入的核销人/核销渠道来源/核销方节点/核销渠道ID 等字段
                .set("OperatorID", 0)
                .set("OperatorName", null)
                .set("OperatorTime", LocalDateTime.of(1, 1, 1, 0, 0, 0))
                .set("VerificationSource", 0)
                .set("UseNodeType", 0)
                .set("UseNodeID", 0)
                .set("UseNodeName", null)
                .set("UseChannelID1", null)
                .set("UseChannelID2", null)
                .set("UseChannelID3", null)
                .set("UseChannelID4", null)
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
     * 核销
     * <p>
     * 对齐 V1 {@code CardVoucherInfoRepository.use}，V2 无 OperatorMallID/OperatorShopID/ShopCompenScale/
     * POSID/TradeSerialNo/OrderNo/ThirdOperator/OrderAmount 等列，核销方信息以 UseNodeType/UseNodeID/UseNodeName
     * 落库；核销渠道以 UseChannelID1-4 落库。
     *
     * @param param 已填充核销信息的券明细V2
     * @return 更新后的券明细V2，未匹配返回 null
     */
    public CardVoucherInfoV2 use(CardVoucherInfoV2 param) {
        QueryWrapper<CardVoucherInfoV2> readQw = new QueryWrapper<>();
        readQw.eq("id", param.getId());

        UpdateWrapper<CardVoucherInfoV2> uw = new UpdateWrapper<>();
        uw.eq("id", param.getId())
                .eq("State", State.Normal.getCode())
                .eq("ReceiveState", ReceiveState.Receive.getCode())
                .eq("UseState", UseCouponState.Normal.getCode())
                .gt("OverdueTime", LocalDateTime.now())
                .set("OperatorID", param.getOperatorID())
                .set("OperatorName", param.getOperatorName())
                .set("OperatorTime", LocalDateTime.now())
                .set("VerificationSource", param.getVerificationSource())
                .set("UseNodeType", param.getUseNodeType())
                .set("UseNodeID", param.getUseNodeId())
                .set("UseNodeName", param.getUseNodeName())
                .set("UseChannelID1", param.getUseChannelID1())
                .set("UseChannelID2", param.getUseChannelID2())
                .set("UseChannelID3", param.getUseChannelID3())
                .set("UseChannelID4", param.getUseChannelID4())
                .set("UseState", UseCouponState.Used.getCode())
                .set("UpdateTime", LocalDateTime.now());

        return handleCoupon(findOneAndUpdate(readQw, uw));
    }

    /**
     * 撤销核销【AllSuccess 回滚专用】
     * <p>
     * 对齐 V1 {@code CardVoucherInfoRepository.cancelUse}，并把核销方节点信息一并清空。
     *
     * @param cviIDList 券ID集合
     */
    public void cancelUse(List<Long> cviIDList) {
        if (cviIDList == null || cviIDList.isEmpty()) {
            return;
        }
        UpdateWrapper<CardVoucherInfoV2> uw = new UpdateWrapper<>();
        uw.in("id", cviIDList)
                .eq("UseState", UseCouponState.Used.getCode())
                .eq("State", State.Normal.getCode())
                .eq("ReceiveState", ReceiveState.Receive.getCode())
                .set("UseState", UseCouponState.Normal.getCode())
                .set("UseNodeType", 0)
                .set("UseNodeID", 0)
                .set("UseNodeName", null)
                .set("UpdateTime", LocalDateTime.now());
        updateMany(uw);
    }

    /**
     * 根据券码获取对应券数据【CheckVCode接口专用】
     * <p>
     * 对齐 V1 {@code CardVoucherInfoRepository.getForCheckVCode}，V2 无 MallID/JoinMallIDList，
     * 仅按 VCode 查询（VCode 全局唯一），核销方权限由 service 层通过 CardVoucherRuleOrg 校验。
     *
     * @param vcode 券码
     * @return 券明细V2（含惰性过期处理），未找到返回 null
     */
    public CardVoucherInfoV2 getForCheckVCode(String vcode) {
        QueryWrapper<CardVoucherInfoV2> qw = new QueryWrapper<>();
        qw.eq("VCode", vcode);
        qw.select("id", "VCode", "CVRID", "UseState", "State","RuleNo",
                "UserID", "NickName", "Mobile", "EnableTime", "OverdueTime", "ReceiveState",
                "VerifiRuleVersionID", "OperatorName", "Type", "PlatformType");
        return handleCoupon(get(qw));
    }

    /**
     * 获取相关的可用券列表【CheckVCode接口专用】
     * <p>
     * 对齐 V1 {@code CardVoucherInfoRepository.getListForCheckVCode}，V2 无 MallID/JoinMallIDList；
     * 增加 VerifiRuleVersionID 过滤条件，确保返回的这批券与入参 VCode 对应券共享同一批可核销方。
     *
     * @param userID              用户ID
     * @param cvrID               卡券模板ID（CVRID）
     * @param verifiRuleVersionID 核销规则版本ID（= 入参 VCode 对应券的 VerifiRuleVersionID）
     * @param platformType        平台类型
     * @param limit               返回条数上限
     * @return 券明细V2集合（含惰性过期处理）
     */
    public List<CardVoucherInfoV2> getListForCheckVCode(long userID, long cvrID, long verifiRuleVersionID,
                                                        int platformType, int limit) {
        QueryWrapper<CardVoucherInfoV2> qw = new QueryWrapper<>();
        qw.eq("UserID", userID)
                .eq("CVRID", cvrID)
                .eq("VerifiRuleVersionID", verifiRuleVersionID)
                .eq("PlatformType", platformType)
                .eq("State", State.Normal.getCode())
                .eq("ReceiveState", ReceiveState.Receive.getCode())
                .eq("UseState", UseCouponState.Normal.getCode())
                .gt("OverdueTime", LocalDateTime.now());
        qw.select("id", "VCode", "CVRID", "UseState", "State",
                "UserID", "NickName", "Mobile", "EnableTime", "OverdueTime", "ReceiveState",
                "VerifiRuleVersionID", "OperatorName", "Type", "PlatformType");
        qw.orderByAsc("OverdueTime");
        qw.last("LIMIT " + limit);
        return handleCouponList(getList(qw));
    }

    /**
     * 获取需要冻结/解冻的券集合【冻结解冻接口专用】
     * <p>
     * V2 无 MallID，改为按券上 {@code SendNodeID} 匹配操作方节点；剔除已删除/无效状态的券。
     * couponID &gt; 0 时按 id 精确查（优先级最高），否则按 BussinessID（三级渠道ID）查该事务下全部券；
     * userID &gt; 0 时附加用户过滤。
     *
     * @param nodeID     操作方节点ID（= 券上 SendNodeID）
     * @param userID     用户ID（&gt;0 时过滤）
     * @param businessID 三级渠道ID（couponID&lt;=0 时按此查询）
     * @param couponID   券ID（&gt;0 时按此查询）
     * @return 券明细V2集合
     */
    public List<CardVoucherInfoV2> getListForFreezeAndThaw(long nodeID, Long userID, String businessID, Long couponID) {
        QueryWrapper<CardVoucherInfoV2> qw = new QueryWrapper<CardVoucherInfoV2>()
                .eq("SendNodeID", nodeID)
                .notIn("State", State.Deleted.getCode(), State.None.getCode());

        if (userID != null && userID > 0) {
            qw.eq("UserID", userID);
        }

        if (couponID != null && couponID > 0) {
            qw.eq("id", couponID);
        } else {
            qw.eq("BussinessID", businessID);
        }

        return getList(qw);
    }

    /**
     * 冻结/解冻 单张卡券【冻结解冻接口专用】
     * <p>
     * 对齐 V1 {@code CardVoucherInfoRepository.singleFreezeAndThaw}，V2 无 MallID，
     * 改为按券上 {@code SendNodeID} 匹配操作方节点；仅对 UseState in [Normal,Expire] 且 State=源态的券原子更新为目标态。
     *
     * @param nodeID   操作方节点ID（= 券上 SendNodeID）
     * @param couponID 券ID
     * @param isFreeze true：冻结（Normal→Freezed）false：解冻（Freezed→Normal）
     * @return 更新后的券明细V2，未匹配返回 null
     */
    public CardVoucherInfoV2 singleFreezeAndThaw(long nodeID, long couponID, boolean isFreeze) {
        int stateCode = isFreeze ? State.Normal.getCode() : State.Freezed.getCode();
        int targetStateCode = isFreeze ? State.Freezed.getCode() : State.Normal.getCode();

        QueryWrapper<CardVoucherInfoV2> readQw = new QueryWrapper<>();
        readQw.eq("id", couponID);

        UpdateWrapper<CardVoucherInfoV2> uw = new UpdateWrapper<>();
        uw.eq("id", couponID)
                .eq("SendNodeID", nodeID)
                .in("UseState", FREEZE_THAW_USE_STATES)
                .eq("State", stateCode)
                .set("State", targetStateCode)
                .set("UpdateTime", LocalDateTime.now());

        return findOneAndUpdate(readQw, uw);
    }

    /**
     * 获取需要作废的券信息【券作废接口专用】
     * <p>
     * 对齐 V1 {@code CardVoucherInfoRepository.getListForCancel}，V2 无 MallID，
     * 改为按券上 {@code SendNodeID} 匹配操作方节点；BusinessID/VCode 二选一过滤，
     * userID &gt; 0 时附加用户过滤；剔除已删除状态的券。
     *
     * @param nodeID      操作方节点ID（= 券上 SendNodeID）
     * @param userID      用户ID（&gt;0 时过滤）
     * @param businessIDs 三级渠道ID集合（非空时按此过滤）
     * @param vCodes      券码集合（非空时按此过滤）
     * @return 券明细V2集合（含惰性过期处理）
     */
    public List<CardVoucherInfoV2> getListForCancel(long nodeID, long userID,
                                                    List<String> businessIDs, List<String> vCodes) {
        QueryWrapper<CardVoucherInfoV2> qw = new QueryWrapper<>();
        qw.eq("SendNodeID", nodeID)
                .ne("State", State.Deleted.getCode());

        if (userID > 0) {
            qw.eq("UserID", userID);
        }
        if (businessIDs != null && !businessIDs.isEmpty()) {
            qw.in("BussinessID", businessIDs);
        }
        if (vCodes != null && !vCodes.isEmpty()) {
            qw.in("VCode", vCodes);
        }

        qw.last("LIMIT 999");
        return handleCouponList(getList(qw));
    }

    /**
     * 卡券领取撤销：更新状态为领取撤销【券作废接口专用】
     * <p>
     * 对齐 V1 {@code CardVoucherInfoRepository.couponGetCancelUpdateState}：仅对 State=源态
     * 且 UseState 不在 [Used, Donation, GroupbuyCancel] 的券，原子置为 GroupbuyCancel。
     *
     * @param id    券ID
     * @param state 期望的当前状态（CAS 条件）
     * @return 更新后的券明细V2，未匹配返回 null
     */
    public CardVoucherInfoV2 couponGetCancelUpdateState(long id, State state) {
        QueryWrapper<CardVoucherInfoV2> readQw = new QueryWrapper<>();
        readQw.eq("id", id);

        UpdateWrapper<CardVoucherInfoV2> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .eq("State", state.getCode())
                .notIn("UseState", Arrays.asList(
                        UseCouponState.Used.getCode(),
                        UseCouponState.Donation.getCode(),
                        UseCouponState.GroupbuyCancel.getCode()))
                .set("UseState", UseCouponState.GroupbuyCancel.getCode())
                .set("UpdateTime", LocalDateTime.now());

        return handleCoupon(findOneAndUpdate(readQw, uw));
    }

    /**
     * 卡券领取撤销回滚【券作废接口 AllSuccess 回滚专用】
     * <p>
     * 对齐 V1 {@code CardVoucherInfoRepository.couponGetCancelRoolBack}。
     *
     * @param id       券ID
     * @param useState 回滚目标使用状态（撤销前的原值）
     */
    public void couponGetCancelRoolBack(long id, int useState) {
        UpdateWrapper<CardVoucherInfoV2> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .set("State", State.Normal.getCode())
                .set("UseState", useState)
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }

    /**
     * 导出券码绑定用户：原子将 UserID 绑定到未使用、未过期、未绑定用户的券上
     * <p>
     * CAS 条件与 service 层预校验一致（UseState=Normal、OverdueTime&gt;now、UserID&lt;=0），
     * 防止并发下重复绑定。
     *
     * @param couponID 券ID
     * @param userID   要绑定的用户ID
     * @return 更新后的券明细V2，未匹配（已被使用/过期/已绑定）返回 null
     */
    public CardVoucherInfoV2 bindUser(long couponID, long userID) {
        QueryWrapper<CardVoucherInfoV2> readQw = new QueryWrapper<>();
        readQw.eq("id", couponID);

        UpdateWrapper<CardVoucherInfoV2> uw = new UpdateWrapper<>();
        uw.eq("id", couponID)
                .eq("UseState", UseCouponState.Normal.getCode())
                .gt("OverdueTime", LocalDateTime.now())
                .le("UserID", 0)
                .set("UserID", userID)
                .set("UpdateTime", LocalDateTime.now());

        return findOneAndUpdate(readQw, uw);
    }

    private List<CardVoucherInfoV2> handleCouponList(List<CardVoucherInfoV2> couponList) {
        if (couponList == null || couponList.isEmpty()) {
            return couponList;
        }
        for (CardVoucherInfoV2 coupon : couponList) {
            handleCoupon(coupon);
        }
        return couponList;
    }
}
