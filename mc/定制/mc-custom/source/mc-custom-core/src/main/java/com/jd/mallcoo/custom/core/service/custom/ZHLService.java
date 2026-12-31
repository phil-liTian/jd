package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.mq.*;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardResponse;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.Arrays;
import java.util.HashMap;
import java.util.Map;

/**
 * 中旅集团业务服务
 *
 * @author liuxiaoqing45
 * @date 2026-07-27
 */
@Service
public class ZHLService extends ServiceBase {

    @Autowired
    private MallClient mallClient;

    /**
     * 积分变更事件
     *
     * @param request
     * @return
     */
    public BizResult MQBonusChange(MQBonusChangeModel request) {
        var cardConfig = getExtConfig(request.MallID, "ZHL_MemberPush");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(0, "未开通此功能");
        }
        var thirdRes = thirdApi.AnyMallCard(new AnyRequest() {{
            setMethod("ReceiveAssetMallCard");
            setMallID(request.MallID);
            setArgs(Arrays.asList(JsonUtil.obj2String(buildMemberArgs(null, request.MallID, request.UserID))));
        }});
        return new BizResult(thirdRes.getCode(), thirdRes.getMessage());
    }

    /**
     * 消费积分推送
     *
     * @param request
     * @return
     */
    public BizResult MQConsumeBonus(MQConsumeBonusRequest request) {
        var cardConfig = getExtConfig(request.getMallId(), "ZHL_MemberPush");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(0, "未开通此功能");
        }
        String projName = getMallName(request.getMallId());
        Map<String, Object> data = new HashMap<>();
        String tradeId = request.getTradeId();
        String tradeIdSuffix = tradeId != null && tradeId.contains("_") ? tradeId.substring(tradeId.indexOf("_") + 1) : tradeId;
        data.put("ID", request.getMallId() + tradeIdSuffix);
        data.put("UserID", request.getUserId());
        data.put("MallID", request.getMallId());
        data.put("ShopID", request.getShopId());
        data.put("ShopCode", request.getShopCode());
        data.put("Amount", request.getAmount());
        data.put("TotalAmount", request.getAmount());
        data.put("PromotionAmount", null);
        data.put("TradeID", request.getTradeId());
        data.put("TradeNO", request.getTradeNo());
        data.put("TradeSerialNo", request.getTradeSerialNo());
        data.put("TradeTime", request.TimeTradeTime());
        data.put("PayType", request.getPayType());
        data.put("ConsBonusOrigin", request.getConsBonusOrigin());
        data.put("AppChannelID", null);
        data.put("AppChannelName", null);
        data.put("BusinessSourceID", null);
        data.put("BusinessSourceData", null);
        data.put("Channel", null);
        data.put("DeviceID", null);
        data.put("RefID", null);
        data.put("Desc", request.getDesc());
        data.put("ProjName", projName);
        data.put("UniqueIdentify", null);
        data.put("IsComplate", null);
        data.put("IsMQ", null);
        data.put("MQErr", null);
        data.put("Other", null);
        data.put("Creator", request.getCreator());
        data.put("CreatorID", request.getCreatorId());
        data.put("CreateTime", DateTimeUtil.getLocalDateTimeToStr(request.TimeTradeTime(), "yyyy-MM-dd HH:mm:ss"));
        data.put("Updator", request.getUpdator());
        data.put("UpdatorID", request.getUpdatorId());
        data.put("UpdateTime", null);
        data.put("BizFormat", "商业");
        Map<String, Object> args = new HashMap<>();
        args.put("operation", null);
        args.put("data", Arrays.asList(data));
        var thirdRes = thirdApi.AnyMallCard(new AnyRequest() {{
            setMethod("ReceiveAssetMallConsumption");
            setMallID(request.getMallId());
            setArgs(Arrays.asList(JsonUtil.obj2String(args)));
        }});
        return new BizResult(thirdRes.getCode(), thirdRes.getMessage());
    }

    /**
     * 退货退积分
     *
     * @param request
     * @return
     */
    public BizResult MQReturnBonus(MQReturnBonusHistoryRequest request) {
        var cardConfig = getExtConfig(request.getMallId(), "ZHL_MemberPush");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(0, "未开通此功能");
        }
        String projName = getMallName(request.getMallId());
        Map<String, Object> data = new HashMap<>();
        data.put("ID", String.valueOf(request.getMallId()) + request.getCurrentReturnId());
        data.put("UserID", request.getUid());
        data.put("MallID", request.getMallId());
        data.put("ShopID", request.getShopId());
        data.put("ShopCode", request.getShopCode());
        data.put("Amount", -request.getReturnAmount());
        data.put("TotalAmount", -request.getReturnAmount());
        data.put("PromotionAmount", null);
        data.put("TradeID", request.getCurrentReturnId());
        data.put("TradeNO", null);
        data.put("TradeSerialNo", request.getReturnSerialNo());
        data.put("TradeTime", request.getCreateTime());
        data.put("PayType", null);
        data.put("ConsBonusOrigin", null);
        data.put("AppChannelID", null);
        data.put("AppChannelName", null);
        data.put("BusinessSourceID", null);
        data.put("BusinessSourceData", null);
        data.put("Channel", request.getChannel());
        data.put("DeviceID", null);
        data.put("RefID", null);
        data.put("Desc", null);
        data.put("ProjName", projName);
        data.put("UniqueIdentify", null);
        data.put("IsComplate", null);
        data.put("IsMQ", null);
        data.put("MQErr", null);
        data.put("Other", null);
        data.put("Creator", null);
        data.put("CreatorID", null);
        data.put("CreateTime", request.getCreateTime());
        data.put("Updator", null);
        data.put("UpdatorID", null);
        data.put("UpdateTime", null);
        data.put("BizFormat", "商业");
        Map<String, Object> args = new HashMap<>();
        args.put("operation", null);
        args.put("data", Arrays.asList(data));
        var thirdRes = thirdApi.AnyMallCard(new AnyRequest() {{
            setMethod("ReceiveAssetMallConsumption");
            setMallID(request.getMallId());
            setArgs(Arrays.asList(JsonUtil.obj2String(args)));
        }});
        return new BizResult(thirdRes.getCode(), thirdRes.getMessage());
    }

    /**
     * 开绑卡事件
     *
     * @param request
     * @return
     */
    public BizResult MQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request) {
        var cardConfig = getExtConfig(request.getMallId(), "ZHL_MemberPush");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(0, "未开通此功能");
        }
        var thirdRes = thirdApi.AnyMallCard(new AnyRequest() {{
            setMethod("ReceiveAssetMallCard");
            setMallID(request.getMallId());
            setArgs(Arrays.asList(JsonUtil.obj2String(buildMemberArgs(null, request.getMallId(), request.getUserId()))));
        }});
        return new BizResult(thirdRes.getCode(), thirdRes.getMessage());
    }

    /**
     * 等级变更事件
     *
     * @param request
     * @return
     */
    public BizResult MQGradeChange(MQGradeChangeRequest request) {
        var cardConfig = getExtConfig(request.getMallId(), "ZHL_MemberPush");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(0, "未开通此功能");
        }
        var thirdRes = thirdApi.AnyMallCard(new AnyRequest() {{
            setMethod("ReceiveAssetMallCard");
            setMallID(request.getMallId());
            setArgs(Arrays.asList(JsonUtil.obj2String(buildMemberArgs(null, request.getMallId(), request.getUserId()))));
        }});
        return new BizResult(thirdRes.getCode(), thirdRes.getMessage());
    }

    /**
     * 状态变更
     * 冻结时只传 ID、UID、MallID、Status；解冻时传完整字段
     *
     * @param request
     * @return
     */
    public BizResult MQMallCardChangeStatus(MQMallCardChangeStatusRequest request) {
        var cardConfig = getExtConfig(request.getMallId(), "ZHL_MemberPush");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(0, "未开通此功能");
        }
        // updateStatus: 1=解冻/正常，其他=冻结
        boolean isFrozen = !Integer.valueOf(1).equals(request.getUpdateStatus());
        Map<String, Object> args;
        if (isFrozen) {
            String projName = getMallName(request.getMallId());
            Map<String, Object> data = new HashMap<>();
            data.put("ID", request.getUserId());
            data.put("UID", request.getUserId());
            data.put("MallID", request.getMallId());
            data.put("Status", request.getUpdateStatus());
            data.put("ProjName", projName);
            args = new HashMap<>();
            args.put("operation", null);
            args.put("data", Arrays.asList(data));
        } else {
            args = buildMemberArgs(null, request.getMallId(), request.getUserId());
        }
        var finalArgs = args;
        var thirdRes = thirdApi.AnyMallCard(new AnyRequest() {{
            setMethod("ReceiveAssetMallCard");
            setMallID(request.getMallId());
            setArgs(Arrays.asList(JsonUtil.obj2String(finalArgs)));
        }});
        return new BizResult(thirdRes.getCode(), thirdRes.getMessage());
    }

    /**
     * 会员注销
     *
     * @param request
     * @return
     */
    public BizResult MQMallCardLogOff(MQMallCardLogOffRequest request) {
        var cardConfig = getExtConfig(request.getMallId(), "ZHL_MemberPush");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(0, "未开通此功能");
        }
        String projName = getMallName(request.getMallId());
        Map<String, Object> data = new HashMap<>();
        data.put("ID", request.getUserId());
        data.put("UID", request.getUserId());
        data.put("MallID", request.getMallId());
        data.put("ProjName", projName);
        Map<String, Object> args = new HashMap<>();
        args.put("operation", "delete");
        args.put("data", Arrays.asList(data));
        var thirdRes = thirdApi.AnyMallCard(new AnyRequest() {{
            setMethod("ReceiveAssetMallCard");
            setMallID(request.getMallId());
            setArgs(Arrays.asList(JsonUtil.obj2String(args)));
        }});
        return new BizResult(thirdRes.getCode(), thirdRes.getMessage());
    }

    /**
     * 获取商场名称
     *
     * @param mallId 商场ID
     * @return 商场名称，获取失败返回 null
     */
    private String getMallName(long mallId) {
        var mallInfo = mallClient.GetMallInfo(new GetMallInfoRequest(mallId));
        return mallInfo != null && mallInfo.getCode() == 1 && mallInfo.getData() != null ? mallInfo.getData().MallName : null;
    }

    /**
     * 组装会员信息字段（ReceiveAssetMallCard 接口格式）
     *
     * @param operation null=新增/修改，"delete"=删除
     * @param mallId    商场ID
     * @param userId    用户ID
     */
    private Map<String, Object> buildMemberArgs(String operation, long mallId, long userId) {
        var mallCard = getMallcard(new BaseUserIdRequest(userId, mallId));
        String projName = getMallName(mallId);
        Map<String, Object> data = new HashMap<>();
        data.put("ID", mallCard.getID());
        data.put("UID", mallCard.getUID());
        data.put("MallID", mallCard.getMallID());
        data.put("CardNo", mallCard.getCardNo());
        data.put("CardTitle", mallCard.getCardTitle());
        data.put("CardTypeID", mallCard.getCardTypeID());
        data.put("CardLevel", mallCard.getCardLevel());
        data.put("Bonus", mallCard.getBonus());
        data.put("CacheBonus", mallCard.getCacheBonus());
        data.put("TotalBonus", mallCard.getTotalBonus());
        data.put("TotalConsume", mallCard.getTotalConsume());
        data.put("Status", mallCard.getStatus());
        data.put("ApplyTime", mallCard.getApplyTime() != null ? DateTimeUtil.getLocalDateTimeToStr(mallCard.getApplyTime(), "yyyy-MM-dd HH:mm:ss") : null);
        data.put("BISyncTime", null);
        data.put("SyncTime", null);
        data.put("DataSource", mallCard.getDataSource());
        data.put("RefID", mallCard.getRefID());
        data.put("IsActive", null);
        data.put("IsBindCard", mallCard.isIsBindCard() ? 1 : 0);
        data.put("IsBindUser", null);
        data.put("IsFromThird", null);
        data.put("InvitedUID", null);
        data.put("ProjectType", null);
        data.put("ProjName", projName);
        data.put("Creator", null);
        data.put("CreatorID", null);
        data.put("CreateTime", mallCard.getCreateTime() != null ? DateTimeUtil.getLocalDateTimeToStr(mallCard.getCreateTime(), "yyyy-MM-dd HH:mm:ss") : null);
        data.put("UpdateTime", null);
        data.put("Updator", null);
        data.put("UpdatorID", null);
        data.put("BizFormat", "商业");
        data.put("XingYUNCardNO", null);
        Map<String, Object> args = new HashMap<>();
        args.put("operation", operation);
        args.put("data", Arrays.asList(data));
        return args;
    }

}