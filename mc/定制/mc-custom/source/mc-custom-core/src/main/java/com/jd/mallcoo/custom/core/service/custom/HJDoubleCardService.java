package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.contract.dto.hj.YJHJDoubleCardConfig;
import com.jd.mallcoo.custom.core.client.user.dto.UpdateMallCardRequest;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import org.apache.commons.lang3.StringUtils;
import org.apache.commons.lang3.math.NumberUtils;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 荟聚 - 联名双卡业务服务。
 *
 * <p>当前承载：支付宝碰一碰（NFC）开卡后自动升级联名会员。
 */
@Service
public class HJDoubleCardService extends ServiceBase {

    /**
     * 商场扩展配置（研发配置）Key：荟聚联名双卡配置
     */
    private static final String EXT_CONFIG_KEY_DOUBLE_CARD = "YJHJDoubleCard";

    /**
     * 开卡来源：支付宝NFC（碰一碰开卡），
     * 取值口径见 {@link MQOpenOrBindingMallCardModel#DataSource}
     */
    private static final int DATA_SOURCE_ALIPAY_NFC = 27;

    /**
     * 开/绑卡事件 MQ 推送：支付宝碰一碰开卡 → 升级联名会员。
     *
     * <p>处理流程：
     * <ol>
     *   <li>消息体扩展字段 {@code MallList} 配置了可用商场，但当前商场不在其中 → 直接返回 true（ACK，不重试）</li>
     *   <li>开卡来源不是【支付宝NFC(27)】→ 非本定制场景，直接返回 true（ACK，不重试）</li>
     *   <li>商场未配置扩展配置 {@code YJHJDoubleCard}（或 bind 为空）→ 未开通此功能，直接返回 true</li>
     *   <li>消息体中的 {@code CardTypeID} 已等于配置的 {@code bind} → 已是联名会员，无需重复升级，直接返回 true</li>
     *   <li>取配置中的 {@code bind} 作为 {@code MemberCardConfigID}，调用
     *       {@code clientUser.updateMallCard} 将用户升级为联名会员</li>
     * </ol>
     *
     * <p>幂等/并发：MQ 为至少一次投递，按 (MallID, UID) 加 Redis 短锁，
     * 避免重复投递或并发消费时重复调用升级接口；锁在 finally 中释放，不阻塞后续重试。
     *
     * <p>升级接口调用失败时抛出 {@link BizException}，由框架返回非成功码触发 MQ 重投。
     *
     * @param request MQ 消息内容（开/绑卡事件模型）
     * @return true 表示处理完成，框架据此 ACK
     */
    public Boolean openOrBindingMallCard(MQOpenOrBindingMallCardModel request) {
        if (request == null || request.getMallID() <= 0 || request.getUID() <= 0) {
            return Boolean.TRUE;
        }
        long mallID = request.getMallID();
        long userId = request.getUID();

        // 1. 可用商场校验：MQ 消息体扩展字段 MallList（如 [10228]）限定生效商场，未配置则不限制
        List<Long> mallList = request.getMallList();
        if (!CollectionUtils.isEmpty(mallList) && !mallList.contains(mallID)) {
            logger.info("荟聚集团 支付宝碰一碰(NFC)开卡 openOrBindingMallCard skip, mall not in MallList, mid={}, uid={}, mallList={}",
                    mallID, userId, mallList);
            return Boolean.TRUE;
        }

        // 2. 开卡来源校验：仅处理支付宝碰一碰(NFC)开卡
        Integer dataSource = request.getDataSource();
        if (dataSource == null || dataSource != DATA_SOURCE_ALIPAY_NFC) {
            return Boolean.TRUE;
        }

        // 3. 研发配置校验：扩展配置不存在/未配置 bind → 该商场未开通此功能
        YJHJDoubleCardConfig config = getExtConfig(mallID, EXT_CONFIG_KEY_DOUBLE_CARD,
                x -> JsonUtil.string2Obj(x, YJHJDoubleCardConfig.class));
        if (config == null || StringUtils.isBlank(config.getBind())) {
            logger.info("荟聚集团 支付宝碰一碰(NFC)开卡 openOrBindingMallCard skip, no ext config, mid={}, uid={}, key={}",
                    mallID, userId, EXT_CONFIG_KEY_DOUBLE_CARD);
            return Boolean.TRUE;
        }

        // 4. 卡级比对：消息体中的当前卡等级配置ID 已等于目标 bind → 已是联名会员，无需重复升级
        long targetCardTypeID = NumberUtils.toLong(StringUtils.trim(config.getBind()), 0L);
        if (targetCardTypeID > 0 && request.getCardTypeID() == targetCardTypeID) {
            logger.info("荟聚集团 支付宝碰一碰(NFC)开卡 openOrBindingMallCard skip, already double card, mid={}, uid={}, cardTypeID={}",
                    mallID, userId, request.getCardTypeID());
            return Boolean.TRUE;
        }

        // 5. 升级联名会员
        String lockKey = String.format("HJ_DoubleCard_OpenOrBinding:%d_%d", mallID, userId);
        if (!Boolean.TRUE.equals(redisUtils.getLock(lockKey, userId, 5000L))) {
            logger.info("荟聚集团 支付宝碰一碰(NFC)开卡 openOrBindingMallCard skip, lock not acquired, mid={}, uid={}", mallID, userId);
            return Boolean.TRUE;
        }
        try {
            upgradeDoubleCard(mallID, userId, config.getBind());
        } finally {
            redisUtils.releaseLock(lockKey);
        }
        return Boolean.TRUE;
    }

    /**
     * 调用会员卡升级接口，把用户卡级调整为联名会员。
     *
     * @param memberCardConfigID 目标会员卡等级配置 ID（取自扩展配置 bind）
     */
    private void upgradeDoubleCard(long mallID, long userId, String memberCardConfigID) {
        UpdateMallCardRequest updateReq = new UpdateMallCardRequest();
        updateReq.setMallId(mallID);
        updateReq.setuId(userId);
        updateReq.setDesc("荟聚-支付宝碰一碰开卡升级联名会员");
        Map<String, String> updateDic = new HashMap<>();
        updateDic.put("MemberCardConfigID", memberCardConfigID);
        updateDic.put("GraderecordRemark", "定制功能：荟聚支付宝碰一碰开卡，升级联名会员");
        updateReq.setUpdateDic(updateDic);

        int code;
        String message;
        try {
            var updateRes = clientuser.updateMallCard(updateReq);
            code = updateRes == null ? 0 : updateRes.getCode();
            message = updateRes == null ? "升级接口返回空" : updateRes.getMessage();
        } catch (Exception ex) {
            logger.warn("荟聚集团 支付宝碰一碰(NFC)开卡 updateMallCard error, mid={}, uid={}, memberCardConfigID={}",
                    mallID, userId, memberCardConfigID, ex);
            throw new BizException(0, "升级联名会员失败：" + ex.getMessage());
        }
        if (code != 1) {
            logger.warn("荟聚集团 支付宝碰一碰(NFC)开卡 updateMallCard fail, mid={}, uid={}, memberCardConfigID={}, code={}, msg={}",
                    mallID, userId, memberCardConfigID, code, message);
            throw new BizException(code, message);
        }
        logger.info("荟聚集团 支付宝碰一碰(NFC)开卡 updateMallCard success, mid={}, uid={}, memberCardConfigID={}",
                mallID, userId, memberCardConfigID);
    }
}
