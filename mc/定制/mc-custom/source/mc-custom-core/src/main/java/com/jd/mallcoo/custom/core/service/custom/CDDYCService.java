package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSONArray;
import com.jd.mallcoo.custom.common.enums.dlsdgc.SendCouponStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.cddyc.*;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.PostReturnSaleToMQTaskModel;
import com.jd.mallcoo.custom.contract.request.cddyc.ReceiveGiftPackageRequest;
import com.jd.mallcoo.custom.contract.response.cddyc.GetGiftPackageConfig;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponRequest;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponUserInfo;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopInfoRequest;
import com.jd.mallcoo.custom.core.client.shopping.ShoppingClient;
import com.jd.mallcoo.custom.core.client.shopping.dto.*;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.repository.mongo.IRepository;
import com.jd.mallcoo.custom.core.repository.mongo.cddyc.GiftPackageConfigRepository;
import com.jd.mallcoo.custom.core.repository.mongo.cddyc.OpenOrBindingMallCardRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.cddyc.MQOpenOrBindingMallCard;
import com.jd.mallcoo.custom.pojo.mongo.custom.cddyc.SalesDataSyncLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.convert.EntityWriter;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;
/**
 * @author liupeng
 * @date 2022/1/13, 0007 16:05
 */
@Service
public class CDDYCService extends ServiceBase {

    @Autowired
    private GiftPackageConfigRepository dycGiftConfigRepository;

    @Autowired
    private OpenOrBindingMallCardRepository dycOpenCardRepository;

    @Autowired
    private ClientCoupon clientCoupon;
    @Autowired
    private ThirdApi thirdApi;

    @Autowired
    private ShoppingClient shoppingClient;

    @Autowired
    private IRepository<SalesDataSyncLog> salesDataSyncLogIRepository;
    @Autowired
    private MallClient mallClient;
    /*新人礼配置*/
    public GetGiftPackageConfig getGiftPackageConfig(BaseMallIDRequest request){
        //查询 新人礼
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        var config = dycGiftConfigRepository.queryOne(criteria);
        if(config == null) {
            throw new BizException(0, "未获取到相关配置信息");
        }
        if(!config.isHasOpenPackage()){
            throw new BizException(0, "未开启新人礼活动");
        }
        LocalDateTime nowDate = LocalDateTime.now();
        if(nowDate.isBefore(config.getStartTime()) || nowDate.isAfter(config.getEndTime())){
            throw new BizException(0, "当前时间不在活动有效期");
        }
        var result = ModelConverterUtil.toVo(config, GetGiftPackageConfig.class);
        //查用户
        Criteria recordCriteria = Criteria.where("MallID").is(request.getMallID()).and("UID").is(LoginUtil.getUserId()).and("BizStatus").is(0).and("Status").is(1);
        Criteria cri = Criteria.where("CreateTime").gte(nowDate.minusMinutes(5)).lt(nowDate);//30天内开卡的用户 test 5分钟
        recordCriteria.andOperator(cri);
        var openCardRecord = dycOpenCardRepository.query(recordCriteria);
        if(openCardRecord.isEmpty()){
            result.setHasGift(false);
        }else {
            result.setHasGift(true);
        }
        return result;
    }

    /*领取新人礼*/
    public String receiveGiftCoupon(ReceiveGiftPackageRequest request){

        Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and("RuleNo").is(request.getRuleNo());
        var config = dycGiftConfigRepository.queryOne(criteria);
        if(config == null) {
            throw new BizException(0, "未获取到相关配置信息");
        }
        if(!config.isHasOpenPackage()){
            throw new BizException(0, "未开启新人礼活动");
        }
        LocalDateTime nowDate = LocalDateTime.now();
        if(nowDate.isBefore(config.getStartTime()) || nowDate.isAfter(config.getEndTime())){
            throw new BizException(0, "当前时间不在活动有效期");
        }
        //查用户
        Criteria recordCriteria = Criteria.where("MallID").is(request.getMallID()).and("UID").is(LoginUtil.getUserId()).and("BizStatus").is(0).and("Status").is(1);
        Criteria cri = Criteria.where("CreateTime").gte(nowDate.minusMinutes(5)).lt(nowDate);//30天内开卡的用户 test 5分钟
        recordCriteria.andOperator(cri);
        var openCardRecord = dycOpenCardRepository.query(recordCriteria);
        if(openCardRecord.isEmpty()){
            throw new BizException(0, "当前用户没有待领取新人礼");
        }
        //领取，发券
        var userCouponList = new ArrayList<SendCouponUserInfo>();
        MQOpenOrBindingMallCard mallCardModel = openCardRecord.stream().findFirst().orElse(null);
        //region 扣减库存
        for (CouponInfoModel coupon : config.getCouponInfoList()) {
            var receiveCoupon = dycGiftConfigRepository.UpdateCouponRemainCount(config.getId(), coupon.getPutID(), 1);
            if(receiveCoupon){
                //库存扣减成功
                SendCouponUserInfo userCoupon = new SendCouponUserInfo();
                userCoupon.PICMID = coupon.getPutID();
                userCoupon.UserID = LoginUtil.getUserId();
                userCoupon.TraceID = config.getRuleNo() + "_" + mallCardModel.getId() + "_" + coupon.getPutID();
                userCoupon.BussinessID = config.getRuleNo() + "_" + mallCardModel.getId() + "_" + coupon.getPutID();
                userCouponList.add(userCoupon);
            }
        }
        if(userCouponList.isEmpty()){
            throw new BizException(0, "券已被领完");
        }
        //endregion
        //region 发券
        SendCouponStatusEnum sendCouponStatus = SendCouponStatusEnum.SENT_COUPON;
        String sendCouponMsg = "";

        SendCouponRequest sendCouponRequest =new SendCouponRequest();
        sendCouponRequest.MallID = request.getMallID();
        sendCouponRequest.ReceiveState = 1;
        sendCouponRequest.ChangeChannel = 69;
        sendCouponRequest.IsAllSuccess = true;
        sendCouponRequest.ChangePlatform = 11;
        sendCouponRequest.UserList = userCouponList;
        try {
            var sendCoupon = clientCoupon.SendCoupon(sendCouponRequest);
            if(sendCoupon.getCode() != 1) {
                //发券失败
                sendCouponStatus = SendCouponStatusEnum.SEND_COUPON_FAILED;
                sendCouponMsg = sendCoupon.getMessage();
            }else if(sendCoupon.getData() == null || sendCoupon.getData().size() != 1)
            {
                sendCouponStatus = SendCouponStatusEnum.SEND_COUPON_FAILED;
                sendCouponMsg = "券返回参数异常：".concat(JSONArray.toJSON(sendCoupon).toString());

            }
        }catch (Exception ex)
        {
            sendCouponStatus = SendCouponStatusEnum.SEND_COUPON_TIMEOUT;
            sendCouponMsg = ex.getMessage();
        }
        if(sendCouponStatus == SendCouponStatusEnum.SEND_COUPON_FAILED || sendCouponStatus == SendCouponStatusEnum.SEND_COUPON_TIMEOUT){
            //发券失败，还原库存
            for (SendCouponUserInfo coupon : userCouponList) {
                var receiveCoupon = dycGiftConfigRepository.UpdateCouponRemainCount(config.getId(), coupon.PICMID, -1);
                if(receiveCoupon){
                    //返还库存成功
                }
            }
            throw new BizException(0, sendCouponMsg);
        }

        for (MQOpenOrBindingMallCard mcRecord : openCardRecord) {
            dycOpenCardRepository.UpdateBizStatus(mcRecord.getId(), 1);
        }
        return "领取成功";
    }

    private String getPayMethod(Integer type) {
        switch (type) {
            case 2:
            case 10:
            case 88:
            case 89:
            case 20:
            case 21:
            case 50:
                return "ZF";
            case 5:
            case 11:
            case 12:
            case 19:
            case 30:
            case 52:
                return "CU";
            case 8:
            case 9:
            case 23:
            case 25:
            case 47:
            case 49:
                return "WX";
            case 104:
                return "ZR";
            case 18:
            case 32:
            case 34:
            case 38:
                return "FP";
            case 22:
            case 42:
                return "H2";
            case 26:
            case 31:
            case 48:
            case 55:
                return "BC";
            case 35:
                return "LZ";
            case 43:
                return "H1";
            case 60:
                return "BP";
            default:
                return "OH";
        }
    }
    private String getPayMethod(Integer type,Integer preferentialType) {
        switch (preferentialType) {
            case 2:
            case 3:
                return "ZR";
            case 20:
            case 21:
                return "YH";
            default:
                return getPayMethod(type);
        }
    }
    public Boolean onlineRetailersBy(CDDYCPostSaleToMQTaskModel request) {
        var shopData = mallClient.GetShopInfo(new GetShopInfoRequest(request.MallID, request.ShopID));
        if (shopData.getCode() != 1) {
            throw new BizException(0, "商户不存在");
        }
        var shopOrderData = shoppingClient.GetOrderInfoBatch(new GetOrderInfoBatchRequest() {{
            setMallID(request.MallID);
            setOrderIds(new ArrayList<>() {{
                add(request.OrderID);
            }});
        }});
        if (shopOrderData.getCode() == 1 && shopOrderData.getData() != null && shopOrderData.getData().OrderCount > 0) {
            var order = shopOrderData.getData().OrderSModels.get(0);

            if (order.OrderDetailItems.stream().mapToDouble(x -> x.Quantity - x.BackQuantity).sum() >= 0) {
                if (order.OrderItem.ShopID == 0) {
                    AddSalesOrderSyncLog(order.OrderItem, "订单商户ID不存在", false);
                    return false;
                }
                if (order.OrderDetailItems.isEmpty()) {
                    AddSalesOrderSyncLog(order.OrderItem, "订单未包含购买产品", false);
                }

                var PointsDeductionPrice = order.OrderDetailItems.stream().mapToDouble(x -> x.PointsDeductionPrice).sum();
                CollectRequest collectRequest = new CollectRequest() {{
                    setCashierId("01");
                    setItemList(new ArrayList<>());
                    setOrderId(String.format("07-%s%s", request.getMallCode(), order.OrderItem.OrderNo));
                    setMall(request.getMallCode());
                    setPayList(new ArrayList<>());
                    setStore(shopData.getData().ShopCode);
                    setTillId("01");
                    setTradeDate(DateTimeUtil.getLocalDateTimeToStr(order.OrderItem.getPayTime(), "yyyy-MM-dd"));
                    setTradeTime(DateTimeUtil.getLocalDateTimeToStr(order.OrderItem.getPayTime(), "HHmmss"));
                    setTotalAmt(order.OrderItem.TotalPrice + order.OrderItem.TotalDiscountPrice+PointsDeductionPrice);
                    setSource("07");
                }};
                List<Product> productList = order.OrderDetailItems.stream().map(x -> new Product() {{
                    setItemCode(x.ProductSpecCode);
//                    setItemCode("HT202101150001001");
                    setPrice(x.Price);
                    setQuantity(x.Quantity - x.BackQuantity);

                }}).collect(Collectors.toList());
                collectRequest.setItemList(productList);

                for (OrderPromotionDetailItem orderPromotionDetailItem : order.OrderPromotionDetailItems) {
                    List<Pay> pays = orderPromotionDetailItem.PromotionItems.stream().map(x -> new Pay() {{
                        setPaymentMethod(getPayMethod(order.OrderItem.PayType, x.Type));
//                        setPayAmt(order.OrderItem.TotalPrice);
                        setPayAmt(x.PromotionPrice);
//                        setDiscountAmt(x.PromotionPrice);
                        setDiscountAmt(0D);
//                        setValue(order.OrderItem.TotalPrice+PointsDeductionPrice + order.OrderItem.TotalDiscountPrice);
                        setValue(x.PromotionPrice);
                        setTime(DateTimeUtil.getLocalDateTimeToStr(order.OrderItem.getPayTime(), "yyyyMMddhhmmss"));
                    }}).collect(Collectors.toList());
                    collectRequest.getPayList().addAll(pays);
                }
                if (order.OrderItem.TotalPrice + PointsDeductionPrice > 0) {
                    collectRequest.getPayList().add(new Pay() {{
                        setPaymentMethod(getPayMethod(order.OrderItem.PayType));
                        setPayAmt(order.OrderItem.TotalPrice + PointsDeductionPrice);
//                        setDiscountAmt(PointsDeductionPrice);
                        setDiscountAmt(0D);
                        setValue(order.OrderItem.TotalPrice + PointsDeductionPrice );
                        setTime(DateTimeUtil.getLocalDateTimeToStr(order.OrderItem.getPayTime(), "yyyyMMddhhmmss"));
                    }});
                }
                return CollectRequest(request.MallID, collectRequest, order.OrderItem);
            }
        }
        return false;
    }
    public Boolean onlineRetailersRet(CDDYCPostReturnSaleToMQTaskModel request) {
        var shopData = mallClient.GetShopInfo(new GetShopInfoRequest(request.MallID, request.ShopID));
        if (shopData.getCode() != 1) {
            throw new BizException(0, "商户不存在");
        }
        var shopOrderData = shoppingClient.GetReturnOrderBatch(new GetReturnOrderBatchRequest() {{
            setMallID(request.MallID);
            setReturnOrderIds(new ArrayList<>() {{
                add(request.ReturnOrderID);
            }});
        }});
        if (shopOrderData.getCode() == 1 && shopOrderData.getData() != null && shopOrderData.getData().ReturnOrderCount > 0) {
            var order = shopOrderData.getData().ReturnOrderSModels.get(0);
            var orderLog = new OrderItem() {{
                ID = order.ReturnOrderItem.ID;
                OrderNo = order.ReturnOrderItem.RefundNo;
                MallID = order.ReturnOrderItem.MallID;
                ShopID = order.ReturnOrderItem.ShopID;
                ReceiptTime = order.ReturnOrderItem.ReturnedTime;
            }};
            if (order.ReturnOrderDetailList == null || order.ReturnOrderDetailList.isEmpty()) {
                AddSalesOrderSyncLog(orderLog, "订单未包含购买产品", false);
                return false;
            }
            if (order.ReturnOrderDetailList.stream().mapToInt(x -> x.BackQuantity).sum() > 0) {
                if (order.ReturnOrderItem.ShopID == 0) {
                    AddSalesOrderSyncLog(orderLog, "订单商户ID不存在", false);
                }
                var PromotionAmount= order.OrderPromotionDetailItems.stream().mapToDouble(x->x.PromotionItems.stream().mapToDouble(k->k.BackPromotionPrice).sum()).sum();
                var PointsDeductionPrice = order.ReturnOrderDetailList.stream().mapToDouble(x -> x.PointsDeductionPrice).sum();
                CollectRequest collectRequest = new CollectRequest() {{
                    setCashierId("01");
                    setItemList(new ArrayList<>());
                    setOrderId(String.format("07-%s%s", request.getMallCode(), order.ReturnOrderItem.RefundNo));
                    setMall(request.getMallCode());
                    setPayList(new ArrayList<>());
                    setStore(shopData.getData().ShopCode);
                    setTillId("01");
                    setTradeDate(DateTimeUtil.getLocalDateTimeToStr(order.ReturnOrderItem.getReturnedTime(), "yyyy-MM-dd"));
                    setTradeTime(DateTimeUtil.getLocalDateTimeToStr(order.ReturnOrderItem.getReturnedTime(), "HHmmss"));
                    setTotalAmt(-(order.ReturnOrderItem.ReturnAmount+PromotionAmount+PointsDeductionPrice));
                    setSource("07");
                }};
                List<Product> productList = order.ReturnOrderDetailList.stream().map(x -> new Product() {{
                    setItemCode(x.ProductSpecCode);
//                    setItemCode("HT202101150001001");
                    setPrice(-x.Price);
                    setQuantity(x.BackQuantity);

                }}).collect(Collectors.toList());
                collectRequest.setItemList(productList);
                for (ReturnOrderPromotionDetailItem orderPromotionDetailItem : order.OrderPromotionDetailItems) {
                    var pays = orderPromotionDetailItem.PromotionItems.stream().map(x -> new Pay() {{
                        setPaymentMethod(getPayMethod(order.ReturnOrderItem.PayType, x.Type));
//                        setPayAmt(-(order.ReturnOrderItem.ReturnAmount + PointsDeductionPrice));
                        setPayAmt(-x.BackPromotionPrice);
//                        setDiscountAmt(-x.BackPromotionPrice);
                        setDiscountAmt(0D);
//                        setValue(-(order.ReturnOrderItem.ReturnAmount + PointsDeductionPrice + PromotionAmount));
                        setValue(-x.BackPromotionPrice);
                        setTime(DateTimeUtil.getLocalDateTimeToStr(order.ReturnOrderItem.getReturnedTime(), "yyyyMMddhhmmss"));
                    }}).collect(Collectors.toList());
                    collectRequest.getPayList().addAll(pays);
                }

                if (order.ReturnOrderItem.ReturnAmount + PointsDeductionPrice > 0) {
                    collectRequest.getPayList().add(new Pay() {{
                        setPaymentMethod(getPayMethod(order.ReturnOrderItem.PayType));
                        setPayAmt(-(order.ReturnOrderItem.ReturnAmount + PointsDeductionPrice));
//                        setDiscountAmt(-PointsDeductionPrice);
                        setDiscountAmt(0D);
                        setValue(-(order.ReturnOrderItem.ReturnAmount + PointsDeductionPrice ));
                        setTime(DateTimeUtil.getLocalDateTimeToStr(order.ReturnOrderItem.getReturnedTime(), "yyyyMMddhhmmss"));
                    }});
                }
                return CollectRequest(request.MallID, collectRequest, orderLog);
            }
        }
        return false;
    }
    private Boolean CollectRequest(Long mallid,CollectRequest request,OrderItem order) {
        var count=0;
        while (count<=2){
            count+=1;
            var respData = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(mallid);
                setMethod("SalesTransaction");
                setArgs(new ArrayList<>() {{
                    add(JsonUtil.obj2String(request));
                }});
            }});
            if(respData.getCode() == 1){
                AddSalesOrderSyncLog(order,"同步成功",true);
            }else {
                AddSalesOrderSyncLog(order,"同步失败："+respData.getMessage(),false);
                continue;
            }
            return respData.getCode() == 1;
        }
        return false;
    }
    private void AddSalesOrderSyncLog(OrderItem order, String message, Boolean issuccess) {
        SalesDataSyncLog entity = SalesDataSyncLog.CreateEntity(SalesDataSyncLog.class);
        entity.setErrLog(message);
        entity.setMallid(order.MallID);
        entity.setOrderID(order.ID);
        entity.setOrderNo(order.OrderNo);
        entity.setShopID(order.ShopID);
        entity.setSyncResult(issuccess);
        entity.setSyncTime(LocalDateTime.now());
        entity.setTradeTime(order.ReceiptTime);
        salesDataSyncLogIRepository.saveEntity(entity);
    }
}
