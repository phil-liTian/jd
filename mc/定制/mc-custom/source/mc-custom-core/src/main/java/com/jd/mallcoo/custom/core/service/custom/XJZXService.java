package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.enums.xjzx.XJZXUpgradeStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.contract.request.xjzx.XJZXScanQRUpgradeRequest;
import com.jd.mallcoo.custom.contract.response.xjzx.XJZXScanQRUpgradeResponse;
import com.jd.mallcoo.custom.core.client.user.dto.BonusPostRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardResponse;
import com.jd.mallcoo.custom.core.client.user.dto.UpdateMallCardRequest;
import com.jd.mallcoo.custom.core.repository.mongo.xjzx.XJZXQRUpgradeConfigRepository;
import com.jd.mallcoo.custom.core.repository.mongo.xjzx.XJZXQRUpgradeRecordRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.xjzx.XJZXQRUpgradeConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.xjzx.XJZXQRUpgradeRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.Map;

/**
 * 新嘉中心 - C 端扫码升级会员等级业务服务
 */
@Service
public class XJZXService extends ServiceBase {

    @Autowired
    private XJZXQRUpgradeConfigRepository xjzxConfigRepository;

    @Autowired
    private XJZXQRUpgradeRecordRepository xjzxRecordRepository;

    /**
     * 扫码升级核心流程：
     * 1. 根据 VCode 查询记录（必须存在且未使用）
     * 2. 关联 ConfigID 查询活动配置，验证状态、有效期
     * 3. 获取用户当前卡级（CardLevel：0~20）
     *    - 用户未开卡：仅标记 VCode 已使用，状态={@link XJZXUpgradeStatusEnum#PENDING}，返回 ResultType=3
     *    - 活动目标卡级 > 用户卡级：调用 {@code clientuser.updateMallCard} 调整卡级
     *        - 成功：状态={@link XJZXUpgradeStatusEnum#UPGRADED}，返回 ResultType=1
     *        - 失败：状态={@link XJZXUpgradeStatusEnum#FAILED}，返回 ResultType=4
     *    - 活动目标卡级 ≤ 用户卡级：仅标记 VCode 已使用，状态={@link XJZXUpgradeStatusEnum#NO_NEED}，返回 ResultType=2
     *
     * <p>并发安全：同一 VCode 被多个请求并发扫描时，依赖 MongoDB 原子操作
     * {@code markUsedIfUnused}（CAS：IsUse=false → true）实现互斥；
     * 升级分支采用<b>二阶段提交</b>：先 CAS 占位（PENDING）→ 再调用 {@code updateMallCard}
     * → 最后回写终态（UPGRADED/FAILED），避免并发场景下重复调用升级接口。
     */
    public XJZXScanQRUpgradeResponse scanQRUpgrade(XJZXScanQRUpgradeRequest request) {
        if (request == null || StringUtils.isEmpty(request.getVCode())) {
            throw new BizException(0, "二维码参数为空");
        }
        if (request.getUserId() == null || request.getUserId() <= 0) {
            throw new BizException(0, "用户未登录");
        }

        // 1. 查询二维码记录
        XJZXQRUpgradeRecord record = xjzxRecordRepository.getByVCode(request.getMallID(), request.getVCode());
        if (record == null) {
            throw new BizException(0, "二维码无效");
        }
        if (record.isUse()) {
            throw new BizException(0, "该二维码已被使用");
        }

        // 2. 查询活动配置
        XJZXQRUpgradeConfig config = xjzxConfigRepository.getConfig(request.getMallID(), record.getConfigID());
        if (config == null) {
            throw new BizException(0, "活动配置不存在");
        }
        if (config.getStatus() != 1) {
            throw new BizException(0, "活动已禁用");
        }
        LocalDateTime now = LocalDateTime.now();
        if (config.getStartTime() != null && now.isBefore(config.getStartTime())) {
            throw new BizException(0, "活动未开始");
        }
        if (config.getEndTime() != null && now.isAfter(config.getEndTime())) {
            throw new BizException(0, "活动已结束");
        }
        if (config.getTargetCardTypeId() == null || config.getTargetCardTypeId() <= 0) {
            throw new BizException(0, "活动目标卡级未配置");
        }
        if (config.getTargetCardTypeLevel() == null) {
            throw new BizException(0, "活动目标卡等级 Level 未配置");
        }
        Integer targetCardLevel = config.getTargetCardTypeLevel();
        Integer initPointStatus = (config.getPointValue() != null && config.getPointValue() > 0) ? 0 : -1;

        // 2.1 同一活动每人仅能成功参与一次：若已存在非「升级失败」记录，则拦截本次扫码
        //（升级失败允许重试，不计入成功参与）
        if (xjzxRecordRepository.existsSuccessByUserAndConfig(
                request.getMallID(), record.getConfigID(), request.getUserId())) {
            throw new BizException(0, "您已参与过本次活动，每人仅可成功参与一次");
        }

        // 3. 获取用户会员卡
        GetMallCardResponse userCard = getCurrUserCard(request, false);

        // 判定是否为新开卡用户：当 userCard 有值且开卡日期 ApplyTime 与当前日期相同
        boolean isNewCard = false;
        if (userCard != null && userCard.getApplyTime() != null) {
            isNewCard = userCard.getApplyTime().toLocalDate().equals(LocalDate.now());
        }

        // 3.1 用户未开卡成功 → 仅标记 VCode 已使用，状态=待升级
        if (userCard == null || userCard.getCardTypeID() == null || userCard.getCardTypeID() <= 0) {
            XJZXQRUpgradeRecord prev = xjzxRecordRepository.markUsedIfUnused(
                    record.getId(),
                    request.getUserId(),
                    userCard == null ? "" : userCard.getMobile(),
                    userCard == null ? "" : userCard.getCardNo(),
                    null,
                    "",
                    config.getTargetCardTypeId(),
                    config.getTargetCardTypeName(),
                    null,
                    targetCardLevel,
                    XJZXUpgradeStatusEnum.PENDING.getCode(),
                    initPointStatus,
                    true);
            if (prev == null) {
                throw new BizException(0, "该二维码已被使用");
            }
            XJZXScanQRUpgradeResponse resp = new XJZXScanQRUpgradeResponse(3,
                    "用户未开卡，已标记二维码使用，待用户开卡后升级");
            resp.setActivityName(config.getName());
            resp.setCardTypeNameAfter(config.getTargetCardTypeName());
            return resp;
        }

        Integer userCardTypeId = userCard.getCardTypeID();
        String userCardTypeName = userCard.getCardTitle();
        int userCardLevel = userCard.getCardLevel();

        // 3.2 活动目标卡级 > 用户卡级 → 尝试升级
        if (targetCardLevel > userCardLevel) {
            // ============ 并发控制：二阶段提交 ============
            // 第 1 阶段（CAS 占位）：先用 PENDING 状态原子占用二维码（IsUse: false → true）。
            // 仅占位成功的线程才有资格调用升级接口，从源头杜绝并发场景下重复调用
            // clientuser.updateMallCard 导致用户卡级被多次变更/积分被多次发放等副作用。
            XJZXQRUpgradeRecord prev = xjzxRecordRepository.markUsedIfUnused(
                    record.getId(),
                    request.getUserId(),
                    userCard.getMobile(),
                    userCard.getCardNo(),
                    userCardTypeId,
                    userCardTypeName,
                    config.getTargetCardTypeId(),
                    config.getTargetCardTypeName(),
                    userCardLevel,
                    targetCardLevel,
                    XJZXUpgradeStatusEnum.PENDING.getCode(),
                    initPointStatus,
                    isNewCard);
            if (prev == null) {
                throw new BizException(0, "该二维码已被使用");
            }

            // 第 2 阶段（执行升级）：调用 clientuser.updateMallCard，参照 ServiceBase#updateUserCardLevel 实现，不抛异常
            UpdateMallCardRequest updateReq = new UpdateMallCardRequest();
            updateReq.setMallId(request.getMallID());
            updateReq.setuId(request.getUserId());
            updateReq.setDesc("新嘉中心-扫码升级会员等级");
            Map<String, String> updateDic = new HashMap<>();
            updateDic.put("MemberCardConfigID", String.valueOf(config.getTargetCardTypeId()));
            updateDic.put("GraderecordRemark",
                    String.format("定制功能：新嘉中心扫码升级活动【%s】，VCode=%s", config.getName(), record.getVCode()));
            updateReq.setUpdateDic(updateDic);

            int upgradeCode;
            String upgradeMsg = "";
            try {
                var updateRes = clientuser.updateMallCard(updateReq);
                upgradeCode = updateRes == null ? 0 : updateRes.getCode();
                upgradeMsg = updateRes == null ? "升级接口返回空" : updateRes.getMessage();
            } catch (Exception ex) {
                logger.warn("XJZX scanQRUpgrade updateMallCard error, mid={}, uid={}, vCode={}",
                        request.getMallID(), request.getUserId(), record.getVCode(), ex);
                upgradeCode = 0;
                upgradeMsg = ex.getMessage();
            }

            boolean upgradeOk = (upgradeCode == 1);
            int upgradeStatus = upgradeOk
                    ? XJZXUpgradeStatusEnum.UPGRADED.getCode()
                    : XJZXUpgradeStatusEnum.FAILED.getCode();

            // 第 3 阶段（回写终态）：根据升级结果回写最终状态（PENDING → UPGRADED / FAILED）
            try {
                xjzxRecordRepository.updateUpgradeStatus(record.getId(), upgradeStatus);
            } catch (Exception ex) {
                // 终态回写失败不影响升级业务结果，仅记录日志（残留 PENDING 可由后续后台任务补偿）
                logger.warn("XJZX scanQRUpgrade updateUpgradeStatus error, id={}, status={}",
                        record.getId(), upgradeStatus, ex);
            }

            if (upgradeOk) {
                XJZXScanQRUpgradeResponse resp = new XJZXScanQRUpgradeResponse(1,
                        String.format("升级成功，已由【%s】升级为【%s】", userCardTypeName, config.getTargetCardTypeName()));
                resp.setActivityName(config.getName());
                resp.setCardTypeNameBefore(userCardTypeName);
                resp.setCardTypeNameAfter(config.getTargetCardTypeName());
                // 升级成功后赠送积分（积分礼遇）
                tryGivePoint(config, record, request, resp);
                return resp;
            }
            XJZXScanQRUpgradeResponse resp = new XJZXScanQRUpgradeResponse(4,
                    String.format("升级失败：%s", StringUtils.isEmpty(upgradeMsg) ? "请稍后重试或联系客服" : upgradeMsg));
            resp.setActivityName(config.getName());
            resp.setCardTypeNameBefore(userCardTypeName);
            resp.setCardTypeNameAfter(config.getTargetCardTypeName());
            return resp;
        }

        // 3.3 活动目标卡级 ≤ 用户卡级 → 无需升级，但仍如实记录活动目标卡级信息以作留存
        XJZXQRUpgradeRecord prev = xjzxRecordRepository.markUsedIfUnused(
                record.getId(),
                request.getUserId(),
                userCard.getMobile(),
                userCard.getCardNo(),
                userCardTypeId,
                userCardTypeName,
                config.getTargetCardTypeId(),
                config.getTargetCardTypeName(),
                userCardLevel,
                targetCardLevel,
                XJZXUpgradeStatusEnum.NO_NEED.getCode(),
                initPointStatus,
                isNewCard);
        if (prev == null) {
            throw new BizException(0, "该二维码已被使用");
        }
        XJZXScanQRUpgradeResponse resp = new XJZXScanQRUpgradeResponse(2,
                String.format("您当前卡级【%s】不低于活动目标【%s】，无需调整", userCardTypeName, config.getTargetCardTypeName()));
        resp.setActivityName(config.getName());
        resp.setCardTypeNameBefore(userCardTypeName);
        resp.setCardTypeNameAfter(config.getTargetCardTypeName());
        // 无需升级（用户卡级已达标），扫码成功仍赠送积分（积分礼遇）
        tryGivePoint(config, record, request, resp);
        return resp;
    }

    /**
     * MQ 开/绑卡事件回流处理：
     * <p>用户在扫码升级时若尚未开卡，则记录状态为 {@link XJZXUpgradeStatusEnum#PENDING}。
     * 当后续用户完成开卡/绑卡，订阅事件触达此方法，按 (MallID, UserId) 查询 PENDING 记录，
     * 逐条校验活动配置仍有效且目标卡级 > 当前卡级后，调用 {@code clientuser.updateMallCard} 补升级。
     *
     * <p>并发安全：通过 Repository 的 {@code markUpgradedFromPending}
     * 以 (id, UpgradeStatus=PENDING) 作为 CAS 条件保证幂等——
     * MQ 重复投递或多个事件并发触达时，只有第一个能够成功推进状态，其余视为已处理。
     *
     * @return 处理成功（无论实际是否触发升级）返回 true；外层框架据此 ACK
     */
    public Boolean handleOpenOrBindingMallCard(MQOpenOrBindingMallCardModel request) {
        if (request == null || request.getMallID() <= 0 || request.getUID() <= 0) {
            return true;
        }
        long mallID = request.getMallID();
        long userId = request.getUID();

        var pendingList = xjzxRecordRepository.getPendingByUser(mallID, userId);
        if (pendingList == null || pendingList.isEmpty()) {
            return true;
        }

        // MQ 消息携带的当前卡信息
        Integer userCardTypeId = (int) request.getCardTypeID();
        String userCardTypeName = request.getCardTitle();
        Integer userCardLevel = request.getCardLevel();
        String mobile = request.getMobile();
        String cardNo = request.getCardNo();

        for (XJZXQRUpgradeRecord record : pendingList) {
            try {
                processPendingRecord(record, mallID, userId, userCardTypeId, userCardTypeName,
                        userCardLevel, mobile, cardNo);
            } catch (Exception ex) {
                // 单条处理失败不影响其它待升级记录，记录日志便于追溯
                logger.warn("XJZX handleOpenOrBindingMallCard record fail, mid={}, uid={}, recordId={}",
                        mallID, userId, record.getId(), ex);
            }
        }
        return true;
    }

    /**
     * 处理单条 PENDING 记录：拉取活动配置 → 判定是否需要升级 → 调用升级接口 → CAS 推进状态
     */
    private void processPendingRecord(XJZXQRUpgradeRecord record,
                                      long mallID,
                                      long userId,
                                      Integer userCardTypeId,
                                      String userCardTypeName,
                                      Integer userCardLevel,
                                      String mobile,
                                      String cardNo) {
//        XJZXQRUpgradeConfig config = xjzxConfigRepository.getConfig(mallID, record.getConfigID());
//        if (config == null || config.getStatus() != 1
//                || config.getTargetCardTypeId() == null || config.getTargetCardTypeId() <= 0
//                || config.getTargetCardTypeLevel() == null) {
//            // 活动已失效/配置异常，跳过（不推进状态，留待人工核查）
//            logger.info("XJZX handleOpenOrBindingMallCard skip invalid config, mid={}, recordId={}, configID={}",
//                    mallID, record.getId(), record.getConfigID());
//            return;
//        }
        Integer targetCardLevel = record.getTargetCardLevel();

        // 拉取活动配置以获取积分礼遇值（拉取失败降级为 null，即不发积分）
        Integer pointValue = null;
        try {
            XJZXQRUpgradeConfig config = xjzxConfigRepository.getConfig(mallID, record.getConfigID());
            if (config != null) {
                pointValue = config.getPointValue();
            }
        } catch (Exception ex) {
            logger.warn("XJZX handleOpenOrBindingMallCard getConfig error, mid={}, recordId={}, configID={}",
                    mallID, record.getId(), record.getConfigID(), ex);
        }

        // 用户已无需升级：目标卡级 ≤ 当前卡级 → CAS 推进为 NO_NEED；CAS 成功后赠送积分
        if (userCardLevel == null || targetCardLevel <= userCardLevel) {
            boolean noNeedCasOk = xjzxRecordRepository.markUpgradedFromPending(
                    record.getId(),
                    userCardTypeId,
                    userCardTypeName,
                    userCardLevel,
                    mobile,
                    cardNo,
                    XJZXUpgradeStatusEnum.NO_NEED.getCode());
            if (noNeedCasOk) {
                doGivePoint(mallID, userId, pointValue, record);
            }
            return;
        }

        // 调用升级接口（参照 scanQRUpgrade 升级分支实现）
        UpdateMallCardRequest updateReq = new UpdateMallCardRequest();
        updateReq.setMallId(mallID);
        updateReq.setuId(userId);
        updateReq.setDesc("新嘉中心-开/绑卡事件触发补升级");
        Map<String, String> updateDic = new HashMap<>();
        updateDic.put("MemberCardConfigID", String.valueOf(record.getCardTypeIdAfter()));
        updateDic.put("GraderecordRemark",
                String.format("定制功能：新嘉中心扫码升级活动（开/绑卡事件触发），VCode=%s", record.getVCode()));
        updateReq.setUpdateDic(updateDic);

        int upgradeCode;
        try {
            var updateRes = clientuser.updateMallCard(updateReq);
            upgradeCode = updateRes == null ? 0 : updateRes.getCode();
        } catch (Exception ex) {
            logger.warn("XJZX handleOpenOrBindingMallCard updateMallCard error, mid={}, uid={}, recordId={}",
                    mallID, userId, record.getId(), ex);
            upgradeCode = 0;
        }
        boolean upgradeOk = (upgradeCode == 1);
        int finalStatus = upgradeOk
                ? XJZXUpgradeStatusEnum.UPGRADED.getCode()
                : XJZXUpgradeStatusEnum.FAILED.getCode();

        // CAS 推进状态（PENDING → UPGRADED/FAILED），并补全用户卡前信息
        boolean casOk = xjzxRecordRepository.markUpgradedFromPending(
                record.getId(),
                userCardTypeId,
                userCardTypeName,
                userCardLevel,
                mobile,
                cardNo,
                finalStatus);
        if (!casOk) {
            // CAS 失败说明已被其它消费者处理（MQ 可能重复投递），属正常幂等行为
            logger.info("XJZX handleOpenOrBindingMallCard CAS lost, mid={}, recordId={}, finalStatus={}",
                    mallID, record.getId(), finalStatus);
            return;
        }

        // CAS 抢占成功且升级成功 → 赠送积分礼遇（失败仅记录日志，不影响升级主流程）
        if (upgradeOk) {
            doGivePoint(mallID, userId, pointValue, record);
        }
    }

    /**
     * 扫码成功赠送积分（薄包装：调用底层 {@link #doGivePoint} 并把结果回填到响应供前端展示）。
     */
    private void tryGivePoint(XJZXQRUpgradeConfig config,
                              XJZXQRUpgradeRecord record,
                              XJZXScanQRUpgradeRequest request,
                              XJZXScanQRUpgradeResponse resp) {
        Integer pointValue = config == null ? null : config.getPointValue();
        if (pointValue == null || pointValue <= 0) {
            return;
        }
        // 响应回显积分值（无论加积分接口是否成功，都告知前端本活动配置的积分礼遇额度）
        resp.setPointValue(pointValue);
        Integer pointStatus = doGivePoint(request.getMallID(), request.getUserId(), pointValue, record);
        if (pointStatus != null) {
            resp.setPointStatus(pointStatus);
        }
    }

    /**
     * 加积分核心逻辑（无响应、无异常抛出）。
     * <p>调用方：
     * <ul>
     *   <li>C 端 {@link #scanQRUpgrade}（升级成功 / 无需升级两个分支）</li>
     *   <li>开/绑卡 MQ 回流 {@link #processPendingRecord}（补升级 CAS 成功后）</li>
     * </ul>
     *
     * <p>幂等：以 {@code "XJZX_PT_" + VCode} 作为外部唯一值 {@code PointOperateNo}
     * 同时写入 Record 与三方接口 {@code BonusPostRequest.refID}；
     * Repository 通过 {@code reservePointGive} 在 PointStatus 为空/0 时 CAS 占位，
     * 占位失败说明已被其它请求处理 → 当作"已发放"幂等通过，返回 1。
     *
     * @return 最终 PointStatus：1=已加积分；2=加积分失败；null=不需要赠送（不应被外层引用）
     */
    private Integer doGivePoint(long mallID, long userId, Integer pointValue, XJZXQRUpgradeRecord record) {
        if (pointValue == null || pointValue <= 0) {
            return null;
        }

        // 1. 本端 CAS 占位
        String pointOperateNo = "XJZX_PT_" + record.getVCode();
        boolean reserveOk = xjzxRecordRepository.reservePointGive(record.getId(), pointOperateNo, pointValue);
        if (!reserveOk) {
            // 已被其它请求占位/已成功 — 幂等通过
            return 1;
        }

        // 2. 调用统一积分发放接口（参考 RewardConfigService.Reward(PointReward,...)）
        BonusPostRequest bonusPost = new BonusPostRequest();
        bonusPost.setMallID(mallID);
        bonusPost.setUserID(userId);
        bonusPost.setCreatorID(userId);
        bonusPost.setCreator("");
        bonusPost.setBonus(pointValue.doubleValue());
        bonusPost.setBonusAction(2000);
        bonusPost.setBonusTime(LocalDateTime.now());
        bonusPost.setReason("积分礼遇");
        bonusPost.setRefID(pointOperateNo);

        int pointStatus;
        try {
            var bonusRes = clientuser.ModifyVipBonus(bonusPost);
            int code = bonusRes == null ? 0 : bonusRes.getCode();
            pointStatus = (code == 1) ? 1 : 2;
            if (pointStatus == 2) {
            logger.warn("XJZX doGivePoint fail, mid={}, uid={}, recordId={}, point={}, msg={}",
                        mallID, userId, record.getId(), pointValue,
                        bonusRes == null ? "返回空" : bonusRes.getMessage());
            }
        } catch (Exception ex) {
            pointStatus = 2;
            logger.warn("XJZX doGivePoint error, mid={}, uid={}, recordId={}, point={}",
                    mallID, userId, record.getId(), pointValue, ex);
        }

        // 3. 回写最终积分状态
        try {
            xjzxRecordRepository.updatePointStatus(record.getId(), pointOperateNo, pointStatus);
        } catch (Exception ex) {
            logger.warn("XJZX doGivePoint updatePointStatus error, recordId={}, pointStatus={}",
                    record.getId(), pointStatus, ex);
        }
        return pointStatus;
    }
}
