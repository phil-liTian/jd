package com.jd.mallcoo.custom.core.service.custom;

import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.enums.mall.PayType;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQShoppingPostSaleRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQShoppingPostSaleReturnRequest;
import com.jd.mallcoo.custom.contract.dto.xsjc.CouponByIDOrVCodeDto;
import com.jd.mallcoo.custom.contract.request.xsjc.ModifyPasswordRequest;
import com.jd.mallcoo.custom.contract.request.xsjc.QueryCardBalanceRequest;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.CouponByIDOrVCodeParam;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopInfoByIDModel;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopInfoByIDRequest;
import com.jd.mallcoo.custom.core.client.shopping.ShoppingClient;
import com.jd.mallcoo.custom.core.client.shopping.dto.GetOrderInfoBatchRequest;
import com.jd.mallcoo.custom.core.client.shopping.dto.GetReturnOrderBatchRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.HashMap;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2025-03-18
 */
@Service
public class XSJCService extends ServiceBase {

    @Autowired
    private ClientCoupon clientCoupon;

    @Autowired
    private ClientUser clientUser;


    @Autowired
    private ShoppingClient shoppingClient;

    @Autowired
    private ThirdApi thirdApi;

    @Autowired
    private MallClient mallClient;

    /**
     * 通过券码，查询券信息
     *
     * @param request
     * @return
     */
    public BizResult<CouponByIDOrVCodeDto> GetCouponByVCode(CouponByIDOrVCodeParam request) {
        var res = clientCoupon.CouponByIDOrVCode_OP(request);
        if (res.getCode() != 1) {
            return new BizResult(res.getCode(), res.getMessage());
        }
        var model = res.getData();
        CouponByIDOrVCodeDto dto = new CouponByIDOrVCodeDto();
        // 基本字段赋值
        dto.CouponID = model.CouponID;
        dto.CouponRuleNo = model.CouponRuleNo;
        dto.Name = model.Name;
        dto.Subtitle = model.Subtitle;
        dto.Type = model.Type;
        dto.UseState = model.UseState;
        dto.VCode = model.VCode;
        dto.Desc = model.Desc;
        dto.ReduceMoney = model.ReduceMoney;
        dto.Deductible = model.Deductible;
        dto.DiscountAmount = model.DiscountAmount;
        dto.InsteadMoney = model.InsteadMoney;
        dto.InsteadTime = model.InsteadTime;
        dto.ExchangeInfo = model.ExchangeInfo;
        dto.YouHuiInfo = model.YouHuiInfo;
        dto.EnableTime = model.EnableTime;
        dto.OverdueTime = model.OverdueTime;
        dto.PartTimeList = model.PartTimeList;
        dto.DPTList = CollectionUtils.isEmpty(model.DPTList) ? new ArrayList<>() : model.DPTList.stream().map(item -> {
            CouponByIDOrVCodeDto.DailyPartTimeDTO itemDto = new CouponByIDOrVCodeDto.DailyPartTimeDTO();
            itemDto.Week = item.Week;
            itemDto.TimeBegin = item.TimeBegin;
            itemDto.TimeEnd = item.TimeEnd;
            return itemDto;
        }).collect(Collectors.toList());
        dto.Verification = model.Verification;
        if (dto.UseState == 1) {
            dto.OperatorTime = model.OperatorTime;
        }
        dto.JoinShopList = CollectionUtils.isEmpty(model.JoinShopList) ? new ArrayList<>() : model.JoinShopList.stream().map(item -> {
            CouponByIDOrVCodeDto.JoinShop itemDto = new CouponByIDOrVCodeDto.JoinShop();
            itemDto.ID = item.ID;
            itemDto.Name = item.Name;
            itemDto.Logo = item.Logo;
            return itemDto;
        }).collect(Collectors.toList());
        dto.ConsumerHotline = model.ConsumerHotline;
        dto.IsPwdForVerify = model.IsPwdForVerify;
        dto.ShowType = model.ShowType;
        dto.OperationTips = model.OperationTips;
        dto.UseDesc = model.UseDesc;
        dto.Subsidy = model.Subsidy;
        dto.SingleCosts = model.SingleCosts;
        dto.UserID = model.UserID;
        dto.OrderNo = model.OrderNo;
        try {
            var userRes = clientUser.getMallCard(new GetMallCardRequest(request.getMallId(), model.UserID));
            if (userRes.getCode() == 1 && userRes.getData() != null) {
                dto.CardNo = userRes.getData().getCardNo();
            }
        } catch (Exception ex) {

        }
        return new BizResult<>(dto);
    }

    /**
     * 下单事件
     *
     * @param request
     * @return
     */
    public BizResult MQShoppingPostSale(MQShoppingPostSaleRequest request) throws ParseException {
        var cardConfig = getExtConfig(request.getMallId(), "XSJC_ShoppingPush");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(0, "未开通此功能");
        }
        GetOrderInfoBatchRequest getOrderInfoBatchRequest = new GetOrderInfoBatchRequest();
        getOrderInfoBatchRequest.setMallID(request.getMallId());
        getOrderInfoBatchRequest.setOrderIds(Arrays.asList(request.getOrderId()));
        var orderInfoBatchRes = shoppingClient.GetOrderInfoBatch(getOrderInfoBatchRequest);
        if (orderInfoBatchRes.getCode() != 1) {
            return new BizResult(orderInfoBatchRes.getCode(), orderInfoBatchRes.getMessage());
        }
        var orderInfoList = orderInfoBatchRes.getData();
        // 定义原始日期格式
        SimpleDateFormat originalFormat = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");

        // 定义目标日期格式
        SimpleDateFormat targetFormat = new SimpleDateFormat("yyyy/MM/dd HH:mm:ss");
        List<GetShopInfoByIDModel> shopList = new ArrayList<>();
        if (!CollectionUtils.isEmpty(orderInfoList.OrderSModels)) {
            var shoppingInfo = orderInfoList.OrderSModels.get(0);
            PayType payType = CommonEnum.getEnumNoThrow(shoppingInfo.OrderItem.PayType, PayType.class);
            for (var item : shoppingInfo.OrderDetailItems) {
                var shopInfo = shopList.stream().filter(x -> x.getMallId() == request.getMallId() && x.getShopId() == item.ShopID).findFirst().orElse(null);
                if (shopInfo == null) {
                    try {
                        GetShopInfoByIDRequest shopInfoByIDRequest = new GetShopInfoByIDRequest();
                        shopInfoByIDRequest.setShopId(item.ShopID);
                        var shopRes = mallClient.getShopInfoByID(shopInfoByIDRequest);
                        if (shopRes.getCode() == 1 && shopRes.getData() != null) {
                            shopList.add(shopRes.getData());
                        }
                    } catch (Exception ex) {

                    }
                    shopInfo = shopList.stream().filter(x -> x.getMallId() == request.getMallId() && x.getShopId() == item.ShopID).findFirst().orElse(null);
                }
                if (shopInfo == null) {
                    continue;
                }
                GetShopInfoByIDModel finalShopInfo = shopInfo;
                var promotion=shoppingInfo.OrderPromotionDetailItems.stream().filter(x->x.OrderDetailId.equals(item.ID)).findFirst().orElse(null);
                thirdApi.AnyMallCard(new AnyRequest() {{
                    setMethod("SaveOrder");
                    setMallID(request.getMallId());
                    setArgs(Arrays.asList(JsonUtil.obj2String(new HashMap<String, String>() {{
                        put("orderNo", item.OrderNo);
                        put("serial", item.ID.toString());
                        put("paymentNo", shoppingInfo.OrderItem.OrderTradeNo);
                        put("orderTime", targetFormat.format(originalFormat.parse(shoppingInfo.OrderItem.CreateTime))); // 下单时间
                        put("mallId", String.valueOf(item.MallID)); // 商场ID
                        put("shopId", String.valueOf(finalShopInfo.getShopId())); // 商户ID
                        put("shopName", finalShopInfo.getShopName()); // 商户名称
                        put("shopOrderNo", finalShopInfo.getShopCode()); // 商户自定义编号
                        put("goodsName", item.ProductName); // 商品名称
                        put("goodsId", item.ProductCode); // 商品编码
                        put("specName", item.PropertyValueNames); // 规格名称
                        put("specId", item.PropertyValueIds); // 规格编码
                        put("originalPrice", String.format("%.2f", item.OrlSalePrice)); // 商品原价(划线价)
                        put("costPrice", String.format("%.2f", item.CostPrice == null ? 0 : item.CostPrice)); // 成本价(元)
                        put("salesPrice", String.format("%.2f", item.SalePrice)); // 销售价(元)
                        put("amount", String.format("%.2f", item.Price)); // 销售金额
                        put("points", String.format("%.2f", item.Points)); // 销售积分
                        put("quantity", String.format("%d", item.Quantity)); // 下单数量
                        put("subtotalAmount", String.format("%.2f", item.SubTotalPrice)); // 小计金额
                        put("subtotalPoints", String.format("%.2f", item.SubTotalPoints)); // 小计积分
                        put("totalDiscount", "0"); // 优惠总计
                        put("shippingFee", String.format("%.2f", shoppingInfo.OrderItem.PostFee)); // 运费
                        put("status", "1"); // 订单状态：1 已支付，2 交易关闭
                        put("shipmentStatus", "0"); // 发货状态：0 未发货，1 已发货
                        put("paymentType", payType == null ? "" : payType.getDesc()); // 支付方式：微信小程序支付、微信电商收付通、会员积分、微信小程序支付+会员积分？
                        put("order_placer", shoppingInfo.OrderItem.UserName); // 下单人
                        put("phoneNumber", shoppingInfo.OrderItem.Mobile); // 下单人手机
                        put("consignee", shoppingInfo.OrderItem.Receiver); // 收货人
                        put("consigneePhoneNo", shoppingInfo.OrderItem.ReceiverPhone); // 收货人手机
                        put("shippingAddress", shoppingInfo.OrderItem.ReceiveAddress == null ? "" : shoppingInfo.OrderItem.ReceiveAddress); // 收货地址
                        put("deliveryType", String.valueOf(shoppingInfo.OrderItem.DeliverType == null ? 0 : shoppingInfo.OrderItem.DeliverType)); // 配送方式：1 自提，2 物流
                        BigDecimal totalDiscount=BigDecimal.ZERO;
                        if(promotion!=null){

                            for (var promotionItem: promotion.PromotionItems) {
                                switch (promotionItem.Type){
                                    case 2:
                                    case 3://优惠券
                                        if(promotionItem.PromotionPrice!=null) {
                                            put("discountCoupon", String.format("%.2f", promotionItem.PromotionPrice));
                                            totalDiscount = totalDiscount.add(BigDecimal.valueOf(promotionItem.PromotionPrice));
                                        }
                                        break;
                                    case 4://秒杀
                                        if(promotionItem.PromotionPrice!=null) {
                                            put("discountSeckilling", String.format("%.2f", promotionItem.PromotionPrice));
                                            totalDiscount = totalDiscount.add(BigDecimal.valueOf(promotionItem.PromotionPrice));
                                        }
                                        break;
                                    case 20:
                                    case 21://满减优惠
                                        if(promotionItem.PromotionPrice!=null) {
                                            put("discountSpendtoget", String.format("%.2f", promotionItem.PromotionPrice));
                                            totalDiscount = totalDiscount.add(BigDecimal.valueOf(promotionItem.PromotionPrice));
                                        }
                                        break;
                                    case 30://拼团
                                        if(promotionItem.PromotionPrice!=null) {
                                            put("discountGroup", String.format("%.2f", promotionItem.PromotionPrice));
                                            totalDiscount = totalDiscount.add(BigDecimal.valueOf(promotionItem.PromotionPrice));
                                        }
                                        break;
                                    case 40://勋章
                                        if(promotionItem.PromotionPrice!=null) {
                                            put("discountMedal", String.format("%.2f", promotionItem.PromotionPrice));
                                            totalDiscount = totalDiscount.add(BigDecimal.valueOf(promotionItem.PromotionPrice));
                                        }
                                        break;
                                    case 80://抖音活动优惠
                                        if(promotionItem.PromotionPrice!=null) {
                                            put("discountTiktok", String.format("%.2f", promotionItem.PromotionPrice));
                                            totalDiscount = totalDiscount.add(BigDecimal.valueOf(promotionItem.PromotionPrice));
                                        }
                                        break;
                                    case 90://积分抵现
                                        if(promotionItem.PromotionPrice!=null) {
                                            put("discountPtsoffcash", String.format("%.2f", promotionItem.PromotionPrice));
                                            totalDiscount = totalDiscount.add(BigDecimal.valueOf(promotionItem.PromotionPrice));
                                        }
                                        if(promotionItem.PromotionPoints!=null){
                                            put("usePoints", String.format("%.2f", promotionItem.PromotionPoints));
                                        }
                                        break;
                                    case 1:
                                    case 100://会员等级优惠
                                        if(promotionItem.PromotionPrice!=null){
                                            put("discountAmount", String.format("%.2f", promotionItem.PromotionPrice));
                                            totalDiscount = totalDiscount.add(BigDecimal.valueOf(promotionItem.PromotionPrice));
                                        }
                                        if(promotionItem.PromotionPoints!=null){
                                            put("discountPoints", String.format("%.2f", promotionItem.PromotionPoints));
                                        }
                                        break;

                                }

                            }
                        }
                        put("totalDiscount", String.format("%.2f", totalDiscount));
                    }})));
                }});
            }
        }
        return new BizResult();
    }

    /**
     * 退款事件
     *
     * @param request
     * @return
     * @throws ParseException
     */
    public BizResult MQShoppingPostSaleReturn(MQShoppingPostSaleReturnRequest request) throws ParseException {
        var cardConfig = getExtConfig(request.getMallId(), "XSJC_ShoppingPush");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(0, "未开通此功能");
        }
        GetReturnOrderBatchRequest getOrderInfoBatchRequest = new GetReturnOrderBatchRequest();
        getOrderInfoBatchRequest.setMallID(request.getMallId());
        getOrderInfoBatchRequest.setReturnOrderIds(Arrays.asList(request.getReturnOrderID()));
        var returnOrderBatchRes = shoppingClient.GetReturnOrderBatch(getOrderInfoBatchRequest);
        if (returnOrderBatchRes.getCode() != 1) {
            return new BizResult(returnOrderBatchRes.getCode(), returnOrderBatchRes.getMessage());
        }
        var orderInfoList = returnOrderBatchRes.getData();
        // 定义原始日期格式
        SimpleDateFormat originalFormat = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");

        // 定义目标日期格式
        SimpleDateFormat targetFormat = new SimpleDateFormat("yyyy/MM/dd HH:mm:ss");
        List<GetShopInfoByIDModel> shopList = new ArrayList<>();
        if (!CollectionUtils.isEmpty(orderInfoList.ReturnOrderSModels)) {
            var shoppingInfo = orderInfoList.ReturnOrderSModels.get(0);
            PayType payType = CommonEnum.getEnumNoThrow(shoppingInfo.ReturnOrderItem.PayType, PayType.class);
            for (var item : shoppingInfo.ReturnOrderDetailList) {
                var shopInfo = shopList.stream().filter(x -> x.getMallId() == request.getMallId() && x.getShopId() == item.ShopID).findFirst().orElse(null);
                if (shopInfo == null) {
                    try {
                        GetShopInfoByIDRequest shopInfoByIDRequest = new GetShopInfoByIDRequest();
                        shopInfoByIDRequest.setShopId(item.ShopID);
                        var shopRes = mallClient.getShopInfoByID(shopInfoByIDRequest);
                        if (shopRes.getCode() == 1 && shopRes.getData() != null) {
                            shopList.add(shopRes.getData());
                        }
                    } catch (Exception ex) {

                    }
                    shopInfo = shopList.stream().filter(x -> x.getMallId() == request.getMallId() && x.getShopId() == item.ShopID).findFirst().orElse(null);
                }
                if (shopInfo == null) {
                    continue;
                }
                GetShopInfoByIDModel finalShopInfo = shopInfo;
                thirdApi.AnyMallCard(new AnyRequest() {{
                    setMethod("SaveRefund");
                    setMallID(request.getMallId());
                    setArgs(Arrays.asList(JsonUtil.obj2String(new HashMap<String, String>() {{
                        put("refundNo", shoppingInfo.ReturnOrderItem.RefundNo); // 退单号
                        put("orderNo", shoppingInfo.ReturnOrderItem.OrderNo); // 订单编号
                        //put("shopId", String.valueOf(finalShopInfo.getShopId())); // 商户ID
                        put("shopName", finalShopInfo.getShopName()); // 商户名称
                        put("shopOrderNo", finalShopInfo.getShopCode()); // 商户自定义编号
                        put("paymentType", payType == null ? "" : payType.getDesc()); // 支付方式
                        put("refundAmount", String.format("%.2f", item.BackPrice)); // 退款金额(元)
                        put("refundPoints", String.format("%.2f", item.BackPoints)); // 退款积分
                        put("refundReason", shoppingInfo.ReturnOrderItem.ReturnReason); // 退款原因
                        put("refundRemark", shoppingInfo.ReturnOrderItem.ReturnNote); // 退款说明
                        put("applicationTime", targetFormat.format(originalFormat.parse(shoppingInfo.ReturnOrderItem.ApplyReturnTime))); // 申请时间
                        put("approveTime", targetFormat.format(originalFormat.parse(shoppingInfo.ReturnOrderItem.CheckReturnTime))); // 审核时间
                        put("completionTime", targetFormat.format(originalFormat.parse(shoppingInfo.ReturnOrderItem.ReturnedTime))); // 完成时间
                    }})));
                }});
            }
        }
        return new BizResult();
    }

    /**
     * 修改密码
     *
     * @return
     */
    public BizResult modifyPassword(ModifyPasswordRequest request) {
        if (StringUtils.isEmpty(request.getNewPassword())) {
            return new BizResult(0, "新密码必须填写");
        }
        if (StringUtils.isEmpty(request.getOldPassword())) {
            return new BizResult(0, "旧密码必须填写");
        }
        //region 获取会员
        var card=getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        //endregion
        var thirdRes=thirdApi.AnyMallCard(new AnyRequest() {{
            setMethod("ModifyPassword");
            setMallID(request.getMallID());
            setArgs(Arrays.asList(card.getCardNo(),request.getNewPassword(),request.getOldPassword()));
        }});
        if(thirdRes.getCode()!=1){
            return new BizResult(0,thirdRes.getMessage());
        }
        return new BizResult();
    }

    /**
     * 获取动态二维码
     * @return
     */
    public BizResult queryRand(BaseMallIDRequest request) throws JsonProcessingException {
        //region 获取会员
        var card=getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        //endregion
        var thirdRes=thirdApi.AnyMallCard(new AnyRequest() {{
            setMethod("QueryRand");
            setMallID(request.getMallID());
            setArgs(Arrays.asList(card.getCardNo()));
        }});
        if(thirdRes.getCode()!=1){
            return new BizResult(0,thirdRes.getMessage());
        }
        ObjectMapper objectMapper = new ObjectMapper();
        JsonNode rootNode = objectMapper.readTree(thirdRes.getData());
        return new BizResult(rootNode.get("randCode"));
    }

    /**
     * 储值卡查询
     * @return
     */
    public BizResult  queryCardBalance(QueryCardBalanceRequest request) throws JsonProcessingException {
        //region 获取会员
        var card=getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        //endregion
        var thirdRes=thirdApi.AnyMallCard(new AnyRequest() {{
            setMethod("QueryCardBalance");
            setMallID(request.getMallID());
            setArgs(Arrays.asList(request.getCardCode()));
        }});
        if(thirdRes.getCode()!=1){
            return new BizResult(0,thirdRes.getMessage());
        }
        ObjectMapper objectMapper = new ObjectMapper();
        JsonNode rootNode = objectMapper.readTree(thirdRes.getData());
        return new BizResult(rootNode.get("balance"));
    }
}
