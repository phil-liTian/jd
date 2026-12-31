package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.base.mq.MQReturnBonusHistoryRequest;
import com.jd.mallcoo.custom.contract.dto.pj.PJBlockSaleConfig;
import com.jd.mallcoo.custom.contract.dto.pj.PJForPayOrderParam;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopInfoRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.ShopInfoModel;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 磐基-函云：消费/退货销售数据同步第三方
 *
 * @author liupeng
 */
@Service
public class PJService extends ServiceBase {

    /**
     * MallCard 侧非标接口方法名(磐基-函云 外部销售上报)
     */
    private static final String METHOD_UPLOAD_FOR_PAY_ORDER = "UploadForPayOrder";

    /**
     * 商场扩展配置：销售数据同步开关，值为1时开启
     */
    private static final String EXT_CONFIG_SALE_SYNC = "PJ_HY_SaleSync";

    /**
     * 商场扩展配置：街区ID -> 收款台/门店ID 的映射(JSON)
     */
    private static final String EXT_CONFIG_BLOCK_SALE = "PJ_HY_BlockSaleConfig";

    /**
     * 第三方要求的交易时间格式
     */
    private static final DateTimeFormatter PAY_TIME_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

    @Autowired
    private MallClient mallClient;

    /**
     * 消费积分事件：上报销售数据
     *
     * @param request 消费积分变更MQ
     * @return
     */
    public ResultVO<Boolean> MQConsumeBonus(MQConsumeBonus request) {
        if (request.MallID == null || request.MallID <= 0) {
            return ackResult("mallId不存在");
        }
        if (!isMallAvailable(request.MallID, request.MallList)) {
            return ackResult("当前商场不在可用商场范围内，无需上报");
        }
        if (!isSaleSyncOpen(request.MallID)) {
            return ackResult("未开通销售数据同步功能");
        }
        // 金额不做大小判断，0元及负数消费照常上报；仅拦空值，否则下方拆箱会NPE
        if (request.Amount == null) {
            return ackResult("消费金额为空，无需上报");
        }
        // 交易时间为空时 TimeTradeTime() 会NPE，必须前置拦掉
        if (StringUtils.isBlank(request.TradeTime)) {
            return ackResult("交易时间为空，无需上报");
        }
        var orderNo = StringUtils.defaultIfBlank(request.TradeSerialNo, request.TradeID);
        if (StringUtils.isBlank(orderNo)) {
            return ackResult("交易流水号与交易编号均为空，无需上报");
        }
        var shopInfo = getShopInfo(request.MallID, request.ShopID);
        var amount = BigDecimal.valueOf(request.Amount);
        var param = new PJForPayOrderParam();
        param.setOrderNo(orderNo);
        param.setInvoiceType(PJForPayOrderParam.INVOICE_TYPE_SALE);
        param.setCardNo(request.CardNo);
        param.setPayTime(request.TimeTradeTime().format(PAY_TIME_FORMATTER));
        param.setAmount(amount);
        param.setDiscountAmount(BigDecimal.ZERO);
        param.setGiveAmount(BigDecimal.ZERO);
        param.setBonusPayAmount(BigDecimal.ZERO);
        param.setShopCode(getShopCode(request.MallID, request.ShopID, shopInfo));
        fillBlockSaleConfig(request.MallID, shopInfo, param);

        return uploadForPayOrder(request.MallID, param);
    }

    /**
     * 退货退积分事件：上报退货数据
     *
     * @param request 退货退积分MQ
     * @return
     */
    public ResultVO<Boolean> MQReturnBonus(MQReturnBonusHistoryRequest request) {
        if (request.getMallId() <= 0) {
            return ackResult("mallId不存在");
        }
        if (!isMallAvailable(request.getMallId(), request.getMallList())) {
            return ackResult("当前商场不在可用商场范围内，无需上报");
        }
        if (!isSaleSyncOpen(request.getMallId())) {
            return ackResult("未开通销售数据同步功能");
        }
        // 退货金额为基本类型double，不存在空值，且不做大小判断，0元及负数退货照常上报
        // 退货时间为空时 TimeCreateTime() 会NPE，必须前置拦掉
        if (StringUtils.isBlank(request.getCreateTime())) {
            return ackResult("退货时间为空，无需上报");
        }
        // 原单号为被退的那笔销售上报单号，缺失时无法关联原单
        var originalOrderNo = StringUtils.defaultIfBlank(request.getTradeSerialNo(), request.getTradeId());
        if (StringUtils.isBlank(originalOrderNo)) {
            return ackResult("原交易流水号为空，无需上报");
        }
        var orderNo = StringUtils.defaultIfBlank(request.getReturnSerialNo(),
                request.getMallId() + "_" + request.getCurrentReturnId());
        var shopInfo = getShopInfo(request.getMallId(), request.getShopId());
        var amount = BigDecimal.valueOf(request.getReturnAmount());
        var param = new PJForPayOrderParam();
        param.setOrderNo(orderNo);
        param.setOriginalOrderNo(originalOrderNo);
        param.setInvoiceType(PJForPayOrderParam.INVOICE_TYPE_RETURN);
        param.setCardNo(request.getCardNo());
        param.setPayTime(request.TimeCreateTime().format(PAY_TIME_FORMATTER));
        param.setAmount(amount);
        param.setDiscountAmount(BigDecimal.ZERO);
        param.setGiveAmount(BigDecimal.ZERO);
        param.setBonusPayAmount(BigDecimal.ZERO);
        param.setShopCode(getShopCode(request.getMallId(), request.getShopId(), shopInfo));
        fillBlockSaleConfig(request.getMallId(), shopInfo, param);

        return uploadForPayOrder(request.getMallId(), param);
    }

    /**
     * 调用 MallCard 磐基-函云适配器上报销售数据
     *
     * @param mallId
     * @param param
     * @return
     */
    private ResultVO<Boolean> uploadForPayOrder(long mallId, PJForPayOrderParam param) {
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(mallId);
            setMethod(METHOD_UPLOAD_FOR_PAY_ORDER);
            setArgs(new ArrayList<>(Arrays.asList(JsonUtil.obj2String(param))));
        }});
        if (resp.getCode() != 1) {
            logger.warn("磐基-函云销售数据上报失败, mallId={}, orderNo={}, message={}",
                    mallId, param.getOrderNo(), resp.getMessage());
            return failResult(resp.getMessage());
        }
        return ackResult("上报成功");
    }

    /**
     * 构造“无需重投”的响应：code=成功(1)
     * 上报成功或业务上无需上报（非可用商场、未开通、关键字段缺失等）时使用，
     * MQ 订阅平台据此 ACK，不再重复投递
     *
     * @param msg 具体原因，便于在订阅平台侧排查
     * @return
     */
    private ResultVO<Boolean> ackResult(String msg) {
        var result = new ResultVO<Boolean>(CodeEnum.SUCCESS.getCode(), msg);
        result.data = true;
        return result;
    }

    /**
     * 构造“需要重投”的响应：code=失败(2)
     * 仅用于第三方上报失败等可重试场景，由 MQ 订阅平台按失败重新投递
     *
     * @param msg 第三方返回的失败原因
     * @return
     */
    private ResultVO<Boolean> failResult(String msg) {
        var result = new ResultVO<Boolean>(CodeEnum.FAIL.getCode(), msg);
        result.data = false;
        return result;
    }

    /**
     * 是否开通销售数据同步
     *
     * @param mallId
     * @return
     */
    private boolean isSaleSyncOpen(Long mallId) {
        return getExtConfig(mallId, EXT_CONFIG_SALE_SYNC, x -> "1".equals(StringUtils.trimToEmpty(x)));
    }

    /**
     * 当前消息所属商场是否为可用商场
     * 可用商场由 MQ 订阅平台在消息体扩展字段 MallList（如 "[10228,11203]"）中配置，
     * 未配置时不做商场限制，交由商场扩展配置开关继续判定
     *
     * @param mallId   当前消息所属商场ID
     * @param mallList 消息体扩展字段：可用商场集合
     * @return true 为可用商场
     */
    private boolean isMallAvailable(long mallId, List<Long> mallList) {
        if (CollectionUtils.isEmpty(mallList)) {
            return true;
        }
        if (mallList.contains(mallId)) {
            return true;
        }
        logger.info("磐基-函云当前商场不在可用商场范围内，跳过上报, mallId={}, mallList={}", mallId, mallList);
        return false;
    }

    /**
     * 查询商户信息，用于取品牌代码(ShopCode)与所属街区
     *
     * @param mallId
     * @param shopId 商户ID
     * @return 查不到时返回null
     */
    private ShopInfoModel getShopInfo(long mallId, Long shopId) {
        if (shopId == null || shopId <= 0) {
            logger.warn("磐基-函云商户ID为空, mallId={}", mallId);
            return null;
        }
        return mallClient.GetShopInfo(new GetShopInfoRequest(mallId, shopId)).getValidateData();
    }

    /**
     * 商品明细用的品牌代码，取商户信息中的 ShopCode
     * 取不到时不做兜底，上报空字符串，由第三方校验暴露问题
     *
     * @param mallId
     * @param shopId   商户ID
     * @param shopInfo 商户信息
     * @return 品牌代码，取不到时为空字符串
     */
    private String getShopCode(long mallId, Long shopId, ShopInfoModel shopInfo) {
        var shopCode = shopInfo == null ? null : StringUtils.trimToNull(shopInfo.ShopCode);
        if (shopCode == null) {
            logger.warn("磐基-函云商户品牌代码不存在，品牌代码传空, mallId={}, shopId={}", mallId, shopId);
            return "";
        }
        return shopCode;
    }

    /**
     * 按商户所属街区ID从商场扩展配置填充收款台与门店ID
     * 街区示例：1 磐基中心、2 磐基莲花里、3 中心外部商户、4 莲花里外部商户
     * 商户无街区或街区ID匹配不到配置时不做兜底，收款台与门店ID保持为空照常上报，由第三方校验暴露问题
     *
     * @param mallId
     * @param shopInfo 商户信息
     * @param param    待填充的上报参数
     */
    private void fillBlockSaleConfig(long mallId, ShopInfoModel shopInfo, PJForPayOrderParam param) {
        var blockId = shopInfo == null ? 0 : shopInfo.BlockID;
        if (blockId <= 0) {
            logger.warn("磐基-函云商户无街区，收款台与门店ID传空, mallId={}, shopCode={}",
                    mallId, param.getShopCode());
            return;
        }
        Map<String, PJBlockSaleConfig> blockConfigs = getExtConfig(mallId, EXT_CONFIG_BLOCK_SALE,
                x -> StringUtils.isBlank(x)
                        ? new HashMap<>()
                        : JsonUtil.string2Obj(x, HashMap.class, String.class, PJBlockSaleConfig.class));
        var config = blockConfigs == null ? null : blockConfigs.get(String.valueOf(blockId));
        if (config == null) {
            logger.warn("磐基-函云街区未配置上报参数，收款台与门店ID传空, mallId={}, shopCode={}, blockId={}",
                    mallId, param.getShopCode(), blockId);
            return;
        }
        param.setCashDeskNo(StringUtils.trimToNull(config.getCashDeskNo()));
        param.setSaleChannel(StringUtils.trimToNull(config.getSaleChannel()));
    }

}
