package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.enums.PayStatusEnum;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ReduceFeeStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.*;
import com.jd.mallcoo.custom.contract.dto.jinguanghua.CardExpirationNoticeRequest;
import com.jd.mallcoo.custom.contract.dto.jinguanghua.JGHStoredValueCardModel;
import com.jd.mallcoo.custom.contract.dto.jinguanghua.MemberInfoModelRes;
import com.jd.mallcoo.custom.contract.dto.yidigang.CreateOrderResponse;
import com.jd.mallcoo.custom.contract.dto.yidigang.PayNotifyResponse;
import com.jd.mallcoo.custom.contract.request.jinguanghua.*;
import com.jd.mallcoo.custom.contract.response.jinguanghua.*;
import com.jd.mallcoo.custom.core.client.paycenter.ClientPay;
import com.jd.mallcoo.custom.core.client.paycenter.dto.OrderQueryRequest;
import com.jd.mallcoo.custom.core.client.paycenter.dto.PayOrderRequest;
import com.jd.mallcoo.custom.core.client.paycenter.dto.RefundRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.QueryMemberParam;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.BonusPostRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.jinguanghua.JGHStoredConfigRepository;
import com.jd.mallcoo.custom.core.repository.mongo.jinguanghua.JGHStoredOrderRepository;
import com.jd.mallcoo.custom.core.repository.mongo.jinguanghua.JGHStoredRefundOrderRepository;
import com.jd.mallcoo.custom.core.repository.mongo.jinguanghua.JGHStoredValueCardRepository;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfoV2;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredRefundOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredValueCard;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@Service
public class JGHService extends ServiceBase {
    @Autowired
    private ClientPay clientPay;
    @Autowired
    private ThirdApi trdApiClient;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private ClientUser clientUser;

    @Autowired
    private JGHStoredOrderRepository jghStoredOrderRepository;

    @Autowired
    private JGHStoredRefundOrderRepository jghStoredRefundOrderRepository;

    @Autowired
    private JGHStoredValueCardRepository jghStoredValueCardRepository;

    @Autowired
    private JGHStoredConfigRepository jghStoredConfigRepository;

    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    //region API 接口

    //region 购卡页面 接口
    /**
     * 获取购卡页面列表
     * @param request
     * @return
     */
    public GetStoredCardListResponse getStoredCardList(GetStoredCardListRequest request) {

        var result = new GetStoredCardListResponse();
        //查询 头图配置、分类配置
        var config = jghStoredConfigRepository.queryOneByMallId(request.getMallID());
        if(config == null){
            throw new BizException(0, "当前商场配置为空！");
        }
        result.setImageList(new ArrayList<>());
        if(!config.getImageList().isEmpty()){
            var imgList = ModelConverterUtil.toVos(config.getImageList(), com.jd.mallcoo.custom.contract.dto.jinguanghua.TopImageModel.class);
            result.setImageList(imgList);
        }
        result.setCategoryList(new ArrayList<>());
        if(!config.getCategoryList().isEmpty()){
            var cList = ModelConverterUtil.toVos(config.getCategoryList(), com.jd.mallcoo.custom.contract.dto.jinguanghua.CardCategoryModel.class);
            result.setCategoryList(cList);
        }
        //查询 储值卡活动
        Criteria where = Criteria.where("Status").is(1).and("MallID").is(request.getMallID());
        var cardList = jghStoredValueCardRepository.query(where, q -> q.with(Sort.by(Sort.Direction.DESC, "Rank")));
        if(cardList.isEmpty()){
            return result;
        }
        var cardInfo = getCrmMemberInfo(request);
        //根据分类信息 返回列表
        for (com.jd.mallcoo.custom.contract.dto.jinguanghua.CardCategoryModel cModel : result.getCategoryList()) {
            cModel.setStoredValueCardModels(new ArrayList<>());
            var cList = cardList.stream().filter(x -> x.getcID().equals(cModel.getCategoryID())).collect(Collectors.toList());
            if(!cList.isEmpty()){
                for (JGHStoredValueCard cardModel : cList) {
                    if(cardModel.isHasForVIP()){
                        //根据当前卡级，处理 salesAmount
                        var amountModel = cardModel.getCardLevelAmountList().stream().filter(x -> x.getCardCode().equals(cardInfo.getVipGrade())).findFirst().orElse(null);
                        if(amountModel != null){
                            cardModel.setSalesAmount(amountModel.getAmount());
                        }
                    }
                }
                var dList = ModelConverterUtil.toVos(cList, JGHStoredValueCardModel.class);
                cModel.getStoredValueCardModels().addAll(dList);
            }
        }
        return result;
    }

    /**
     * 获取储值卡详情
     * @param request
     * @return
     */
    public JGHStoredValueCardModel getStoredCardDetail(GetStoredCardListRequest request) {
        //查询 储值卡活动
        Criteria where = Criteria.where("Status").is(1).and("CardActivityNo").is(request.getCardActivityNo()).and("MallID").is(request.getMallID());
        var cardModel = jghStoredValueCardRepository.queryOne(where);
        if(cardModel != null){
            var cardInfo = getCrmMemberInfo(request);
            if(cardModel.isHasForVIP()){
                //根据当前卡级，处理 salesAmount
                var amountModel = cardModel.getCardLevelAmountList().stream().filter(x -> x.getCardCode().equals(cardInfo.getVipGrade())).findFirst().orElse(null);
                if(amountModel != null){
                    cardModel.setSalesAmount(amountModel.getAmount());
                }
            }
            //处理商户分类
            JGHStoredValueCardModel result = ModelConverterUtil.toVo(cardModel, JGHStoredValueCardModel.class);
            if(!CollectionUtils.isEmpty(cardModel.getShopInfoList())){
                result.setShopCategoryList(new ArrayList<>());
                List<Long> typeIDList = cardModel.getShopInfoList()
                        .stream().map(ShopInfoV2::getTypeID).distinct().collect(Collectors.toList());
                if(!CollectionUtils.isEmpty(typeIDList)){
                    for (Long typeId : typeIDList) {
                        List<ShopInfoV2> shops = cardModel.getShopInfoList().stream().filter(x -> x.getTypeID() == typeId.longValue()).collect(Collectors.toList());
                        if(!CollectionUtils.isEmpty(shops)){
                            ShopCategoryDto categoryDto = new ShopCategoryDto();
                            categoryDto.setId(typeId);
                            ShopInfoV2 shopInfoV2 = shops.stream().findFirst().orElse(null);
                            categoryDto.setName(shopInfoV2.getTypeName());
                            List<ShopInfoDto> shopInfoDtos = ModelConverterUtil.toVos(shops, ShopInfoDto.class);
                            categoryDto.setShopInfoList(shopInfoDtos);
                            result.getShopCategoryList().add(categoryDto);
                        }
                    }
                    return result;
                }
                ShopCategoryDto categoryDto = new ShopCategoryDto();
                categoryDto.setId(0);
                categoryDto.setName("");
                List<ShopInfoDto> shopInfoDtos = ModelConverterUtil.toVos(cardModel.getShopInfoList(), ShopInfoDto.class);
                categoryDto.setShopInfoList(shopInfoDtos);
                result.getShopCategoryList().add(categoryDto);
                return result;
            }
            return result;
        }
        throw new BizException(0, "未能查询到储值卡详情");
    }

    /**
     * 获取储值卡协议
     * @param request
     * @return
     */
    public String getStoredCardAgreement(GetStoredCardListRequest request) {
        //查询 头图配置、分类配置
        var config = jghStoredConfigRepository.queryOneByMallId(request.getMallID());
        if(config == null){
            throw new BizException(0, "当前商场配置为空！");
        }
        return config.getAgreement();
    }

    /**
     * 售卡
     * @param request
     * @return
     */
    public CreateOrderResponse createStoredSaleOrder(GetStoredCardListRequest request) {
        if(request.getNum() <= 0){
            throw new BizException(0, "参数异常");
        }
        if(request.getNum() > 50){
            throw new BizException(0, "单次最多购买50张卡");
        }
        //region 查询是否有待支付订单
        LocalDateTime now = LocalDateTime.of(LocalDateTime.now().toLocalDate(), LocalTime.of(0, 0, 0, 0));
        var orders = jghStoredOrderRepository.query(
                Criteria.where("MallID").is(request.getMallID())
                        .and("UserID").is(request.getUserId())
                        .and("CardActivityNo").is(request.getCardActivityNo())
                        .andOperator(Criteria.where("CreateTime").gte(now).andOperator(Criteria.where("CreateTime").lte(now.plusDays(1)))));
        if (orders.stream().filter(x -> x.getOrderStatus().equals(PayStatusEnum.PAY_UNPAID.getCode())).count() > 0) {
            throw new BizException(0, "有未支付完成的订单");
        }
        //endregion

        //region 查询 卡活动状态、有效期、库存
        Criteria where = Criteria.where("Status").is(1).and("CardActivityNo").is(request.getCardActivityNo()).and("MallID").is(request.getMallID());
        var cardModel = jghStoredValueCardRepository.queryOne(where);
        if(cardModel == null){
            throw new BizException(0, "当前储值卡状态不可购买");
        }
        var nowTime = LocalDateTime.now();
        if(cardModel.getStartTime().isAfter(nowTime)){
            throw new BizException(0, "活动未开始");
        }
        if(cardModel.getEndTime().isBefore(nowTime)){
            throw new BizException(0, "活动已结束");
        }
        if(cardModel.getSalesCount() != null && cardModel.getStoreCount() != null){
            if(cardModel.getStoreCount() == cardModel.getSalesCount()){
                throw new BizException(0, "购买失败，当前卡已售罄");
            }
            if(cardModel.getStoreCount() - cardModel.getSalesCount() < request.getNum()){
                throw new BizException(0, "购买失败，当前卡剩余库存不足");
            }
        }
        //endregion

        //region 判断卡购买限额 查询用户购买次数
        if(cardModel.getLimitCount() != null && cardModel.getLimitCount() > 0){
            Criteria whereOrder = Criteria.where("UserID").is(request.getUserId()).and("CardActivityNo").is(request.getCardActivityNo()).and("MallID").is(request.getMallID());
            var orderList = jghStoredOrderRepository.query(whereOrder);
            //待支付、成功、制卡中，都占用额度
            var orderCount = orderList.stream().filter(x -> (x.getOrderStatus().equals(PayStatusEnum.PAY_UNPAID.getCode())
                    || x.getOrderStatus().equals(PayStatusEnum.PAY_SUCCESS.getCode()) || x.getOrderStatus().equals(4))).mapToInt(JGHStoredOrder::getNum).sum();
            if(cardModel.getLimitCount() < request.getNum() + orderCount){
                throw new BizException(0, String.format("购买失败，每人最多购买 %d 张",cardModel.getLimitCount()));
            }
        }
        //endregion

        //region 创建订单
        //查询用户
//        var user = getCurrUser(request);
//        var userCard = getMallcard(request);
        var memberInfo = getCrmMemberInfo(request);
        JGHStoredOrder order = JGHStoredOrder.CreateEntity(JGHStoredOrder.class);
        var orderNo = autoIncrementedStringRepository.getNextCode("CZ"+request.getMallID(), request.getMallID(), "JGHStoredOrder", "OrderNo", 0L, "0000000000");
        List<OperateLog> logs = new ArrayList<>();
        logs.add(new OperateLog(memberInfo.getUid(), memberInfo.getMobile(), LocalDateTime.now(), "用户创建订单"));
        order.setMallid(request.getMallID());
        order.setOrderNo(orderNo);
        order.setCardActivityID(cardModel.getId());
        order.setCardActivityNo(cardModel.getCardActivityNo());
        order.setCardName(cardModel.getCardName());
        order.setUserID(memberInfo.getUid());
        order.setCardNo(memberInfo.getCardNo());
        order.setMobile(memberInfo.getMobile());

        //新增用户当前 卡级信息
        order.setCardTitle(memberInfo.getVipGradeName());
        order.setCardCode(memberInfo.getVipGrade());
//        order.setCardTypeID(memberInfo.getCardTypeID());
//        order.setCardLevel(memberInfo.getCardLevel());

        order.setDisplayAmount(cardModel.getDisplayAmount());
        order.setNum(request.getNum());
        order.setPayAmount(cardModel.getSalesAmount().multiply(new BigDecimal(request.getNum())).setScale(2, RoundingMode.FLOOR));//保留两位

        //新增 会员优惠价，处理当前卡级用户价格
        if(cardModel.isHasForVIP() && !CollectionUtils.isEmpty(cardModel.getCardLevelAmountList())){
            var cardAmountInfo = cardModel.getCardLevelAmountList().stream().filter(x -> x.getCardCode().equals(memberInfo.getVipGrade())).findFirst().orElse(null);
            if(cardAmountInfo != null){
                order.setPayAmount(cardAmountInfo.getAmount().multiply(new BigDecimal(request.getNum())).setScale(2, RoundingMode.FLOOR));//保留两位
            }
        }
        
        order.setUseStartTime(cardModel.getUseStartTime());
        order.setUseEndTime(cardModel.getUseEndTime());
        order.setOrderStatus(PayStatusEnum.PAY_UNPAID.getCode());
        order.setCardType(cardModel.getCardType()); //储值卡 类型
        if(!CollectionUtils.isEmpty(cardModel.getShopInfoList())){
            order.setShopInfoList(cardModel.getShopInfoList());
        }
        //endregion


        //扣减库存 原子性操作
        var cg_card = jghStoredValueCardRepository.changeSalesCount(cardModel.getId(),request.getNum());
        if(cg_card == null)
        {
            throw new BizException(0, "购买失败，当前卡已售罄");
        }
        if(cg_card.getSalesCount()>cg_card.getStoreCount()){
            // 还原
            jghStoredValueCardRepository.changeSalesCount(cardModel.getId(),-request.getNum());
            throw new BizException(0, "购买失败，当前卡已售罄");
        }
        //region 积分支付
        if(cardModel.getCardType() == 1){
            //扣减用户积分
            //region 扣减积分
            ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
            String reduceFeeMsg = "";

            BonusPostRequest bonusPost = new BonusPostRequest();
            bonusPost.setBonus(-order.getPayAmount().doubleValue());
            bonusPost.setBonusAction(2000);
            bonusPost.setBonusTime(LocalDateTime.now());
            bonusPost.setCreatorID(LoginUtil.getUserId());
            bonusPost.setCreator(memberInfo.getUserName());
            bonusPost.setMallID(request.getMallID());
            bonusPost.setReason("积分购卡");
            bonusPost.setUserID(LoginUtil.getUserId());
            bonusPost.setCost(0);
            bonusPost.setPwd("");
            bonusPost.setRefID(request.getMallID() + "_" + LoginUtil.getUserId() + "_" + cardModel.getCardActivityNo() + "_" + order.getOrderNo());
            try {
                var bonusResult = clientUser.ModifyVipBonus(bonusPost);
                if (bonusResult.getCode() != 1) {
                    reduceFeeStatus = ReduceFeeStatusEnum.Failed;
                    reduceFeeMsg = bonusResult.getMessage();
                }
            } catch (Exception ex) {
                reduceFeeStatus = ReduceFeeStatusEnum.Timeout;
                reduceFeeMsg = ex.getMessage();
            }

            if (reduceFeeStatus == ReduceFeeStatusEnum.Failed || reduceFeeStatus == ReduceFeeStatusEnum.Timeout) {
                //扣减积分异常 // 扣减积分超时
                //创建支付单失败，还原库存 // 还原
                jghStoredValueCardRepository.changeSalesCount(cardModel.getId(),-request.getNum());

                order.setOrderStatus(PayStatusEnum.PAY_FAIL.getCode());
                logs.add(new OperateLog(memberInfo.getUid(), memberInfo.getMobile(), LocalDateTime.now(), String.format("用户扣减积分失败：%s", reduceFeeMsg)));

                order.setLogs(logs);
                jghStoredOrderRepository.saveEntity(order);
                throw new BizException(0, "购卡失败，积分扣减失败");

            }else{
                //扣减积分成功
                order.setOrderStatus(PayStatusEnum.PAY_SUCCESS.getCode());
                order.setPayTime(LocalDateTime.now());
                logs.add(new OperateLog(memberInfo.getUid(), memberInfo.getMobile(), LocalDateTime.now(), String.format("用户扣减积分 %s 成功", order.getPayAmount())));

                //region 开始制卡
                //处理制卡，获得储值卡信息
                List<Map<String, Object>> parameterList = new ArrayList<>();

                try{
                    List<String> shopCodes = new ArrayList<>();
//                    if(order.getCardType() == 1 && !CollectionUtils.isEmpty(cardModel.getShopInfoList())){
//                        shopCodes = cardModel.getShopInfoList().stream().map(x -> x.getCode()).collect(Collectors.toList());
//                    }
                    if(!CollectionUtils.isEmpty(cardModel.getShopInfoList())){
                        shopCodes = cardModel.getShopInfoList().stream().map(x -> x.getCode()).collect(Collectors.toList());
                    }
                    for (int i = 1; i <= order.getNum(); i++) {
                        Map<String, Object> parameters = new HashMap<>();
                        parameters.put("cardorderno", String.format("%s_%d",order.getOrderNo(), i));
                        parameters.put("cardcode", String.valueOf(i));
                        parameters.put("tradetime", DateTimeUtil.getLocalDateTimeToStr(order.getCreateTime(), DateTimeUtil.DATETIME_LONG_FORMAT));
                        parameters.put("cardamount", order.getDisplayAmount());
                        parameters.put("saletype", order.getCardType()==1?"2":"1");
                        if(!CollectionUtils.isEmpty(shopCodes)){
                            parameters.put("merchants", shopCodes);
                        }
                        parameters.put("saleamount", order.getPayAmount().divide(new BigDecimal(order.getNum()))
                                .setScale(2, RoundingMode.FLOOR));
                        parameters.put("starttime", DateTimeUtil.getLocalDateTimeToStr(order.getUseStartTime(), DateTimeUtil.DATE_FORMAT));
                        parameters.put("endtime", DateTimeUtil.getLocalDateTimeToStr(order.getUseEndTime(), DateTimeUtil.DATE_FORMAT));
                        parameterList.add(parameters);
                    }

                    var trdResult = trdApiClient.AnyMallCard(new AnyRequest() {{
                        setMethod("StoreSale");//售卡
                        setMallID(request.getMallID());
                        setArgs(new ArrayList<>() {{
                            add(memberInfo.getCardNo());
                            add(orderNo);
                            add(JsonUtil.obj2String(parameterList));
                        }});
                    }});

                    if (trdResult.getCode() != 1 || trdResult.getData() == null) {

                        //region 记录订单状态，改为后台手动退款
                        logs.add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，制卡失败:%s", trdResult.getMessage())));
                        order.setOrderStatus(4); // 支付成功 制卡失败 //2023.2.7 - 作为制卡中处理
                        //endregion

                    }else{
                        var cardList = trdResult.getFormatData(StoreSaleResponse.class);
                        //给订单卡信息，补充 储值卡卡号
                        if(cardList != null && !cardList.getItems().isEmpty()){
                            order.setCardInfoList(new ArrayList<>());
                            for (var storeCard : cardList.getItems()) {
                                var sc = new JGHStoredOrder.CardInfoModel();
                                sc.setStoreCardNo(storeCard.getStorecardno());//活动储值卡号
                                sc.setStoreCardOrderNo(storeCard.getCardorderno());
                                order.getCardInfoList().add(sc);
                            }
                        }
                    }

                }catch (Exception ex){
                    logs.add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，制卡失败:%s", ex.getMessage())));
                    order.setOrderStatus(4); // 支付成功 制卡失败 //2023.2.7 - 作为制卡中处理
                }
                //endregion
            }
            //endregion 扣减积分

            order.setLogs(logs);
            order = jghStoredOrderRepository.saveEntity(order);

            return new CreateOrderResponse(order.getId(), orderNo, "", order.getPayAmount());

        }
        //endregion 积分支付

        //region 现金支付
        //region 创建支付单
        if (order.getPayAmount().compareTo(new BigDecimal("0")) == 0) {
            order.setOrderStatus(PayStatusEnum.PAY_SUCCESS.getCode());
            logs.add(new OperateLog(memberInfo.getUid(), memberInfo.getMobile(), LocalDateTime.now(), "支付总金额为0，无需支付"));
        }else{
            var payResult = clientPay
                    .createOrder(new PayOrderRequest(orderNo,
                            order.getPayAmount(), order.getMallid(),
                            String.format("储值卡-%s", cardModel.getCardName()).concat(orderNo),
                            order.getUserID(),
                            15,
                            32, //支付类型 需要创建 金光华储值卡
                            request.getCallbackUrl() + orderNo));
            if (payResult.getCode() == 1) {
                order.setOrderStatus(PayStatusEnum.PAY_UNPAID.getCode());
                order.setPayOrderID(payResult.getData().PayOrderId);
                order.setPaymentPlatformTradeNo(payResult.getData().TransactionId);
                logs.add(new OperateLog(memberInfo.getUid(), memberInfo.getMobile(), LocalDateTime.now(), "用户创建支付订单成功"));

            } else {
                //创建支付单失败，还原库存 // 还原
                jghStoredValueCardRepository.changeSalesCount(cardModel.getId(),-request.getNum());

                order.setOrderStatus(PayStatusEnum.PAY_FAIL.getCode());
                logs.add(new OperateLog(memberInfo.getUid(), memberInfo.getMobile(), LocalDateTime.now(), String.format("用户创建支付订单失败：%s", payResult.getMessage())));
            }
        }
        //endregion
//        if(order.getOrderStatus().equals(PayStatusEnum.PAY_SUCCESS.getCode()) || order.getOrderStatus().equals(PayStatusEnum.PAY_UNPAID.getCode())){
//            //扣减库存
//            JGHStoredValueCard tempEntity = cardModel.CreateEntity();
//            if(cardModel.getSalesCount() != null){
//                tempEntity.setSalesCount(cardModel.getSalesCount() + request.getNum());
//            }else{
//                tempEntity.setSalesCount(request.getNum());
//            }
//            jghStoredValueCardRepository.saveEntity(tempEntity);
//        }
        order.setLogs(logs);
        order = jghStoredOrderRepository.saveEntity(order);
        //endregion

        return new CreateOrderResponse(order.getId(), orderNo, order.getPayOrderID(), order.getPayAmount());

    }




    public MemberInfoModelRes getCrmMemberInfo(BaseUserIdRequest request){
        var userCModel= getCurrUser(request);
        var userCard = getMallcard(request);
        if(userCModel != null && userCard != null){
            var info = new MemberInfoModelRes();
            info.setUid(userCModel.getID());
            info.setCardNo(userCard.getCardNo());
            info.setDisplayCardNo(userCard.getCardNo());
            info.setVipGrade(String.valueOf(userCard.getCardLevel()));
            info.setVipGradeName(userCard.getCardTitle());
            info.setUserName(userCModel.getUserName());
            info.setMobile(userCModel.getMobile());
            info.setGender(userCModel.Gender_New);
            info.setBonus(userCard.getBonus());
            return info;

//            var res = trdApiClient.QueryUser(new QueryMemberParam() {{
//                setMallID(request.getMallID());
//                setQueryType(0);
//                setQuery(userCModel.getMobile());
//            }});
//            if(res.getCode()!=1){
//                throw  new BizException(res.getCode(),res.getMessage());
//            }
//            //线下卡信息
//            var memberInfo = res.getData();
//            var info = new MemberInfoModelRes();
//            info.setUid(userCModel.getID());
//            info.setCardNo(memberInfo.CardNo);
//            info.setDisplayCardNo(memberInfo.DisplayCardNo);
//            info.setVipGrade(memberInfo.VipGrade);
//            info.setVipGradeName(memberInfo.VipGradeName);
//            info.setUserName(userCModel.getUserName());
//            info.setMobile(userCModel.getMobile());
//            info.setGender(userCModel.Gender_New);
//            info.setBonus(memberInfo.Bonus);
////            if(userCard != null){
////                info.setCardLevel(userCard.getCardLevel());
////                info.setCardTypeID(userCard.getCardTypeID());
////            }
//            return info;
        }
        throw  new BizException(0, "查询会员信息异常");

    }
    //endregion

    //region 储值卡订单相关 接口
    /**
     * 我的订单 - 储值卡订单
     * @param request
     * @return
     */
    public Pager<GetStoredCardOrderResponse> getStoredCardOrderList(GetStoredCardOrderListRequest request) {
        request.setUserId(LoginUtil.getUserId());
        Pager<GetStoredCardOrderResponse> pageInfo = jghStoredOrderRepository.qryStoredCardOrderListPage(request);
        return pageInfo;
    }
//    /**
//     * 我的订单 - 去支付
//     * @param request
//     * @return
//     */
//    public CreateOrderResponse gotoPay(GetStoredCardListRequest request) {
//
//        //查 订单 最新状态
//
//        //拿到 支付信息
//
//        //调用支付中心
//
//        return null;
//    }

    /**
     * 我的订单 - 取消订单
     * @param request
     * @return
     */
    public Boolean cancelOrder(CancelStoredCardOrderRequest request) {
        //查 订单 最新状态
        var order = jghStoredOrderRepository.queryById(request.getOrderID());
        if(request.getUserId() == null || request.getUserId() != order.getUserID()){
            throw new BizException(0, String.format("非法访问数据"));
        }
        if (!order.getOrderStatus().equals(PayStatusEnum.PAY_UNPAID.getCode())) {
            throw new BizException(0, "订单状态错误");
        }
        var user = getCurrUser(request);
        JGHStoredOrder tempOrder = order.CreateEntity();
        if(order.getLogs() == null || order.getLogs().isEmpty()){
            order.setLogs(new ArrayList<>());
        }
        order.getLogs().add(new OperateLog(order.getUserID(), user.getMobile(), LocalDateTime.now(), "用户取消订单"));
        tempOrder.setLogs(order.getLogs());
        tempOrder.setOrderStatus(PayStatusEnum.PAY_CANCEL.getCode());
        jghStoredOrderRepository.saveEntity(tempOrder);
        //释放库存
        jghStoredValueCardRepository.changeSalesCount(order.getCardActivityID(), -order.getNum());

//        var entity = jghStoredValueCardRepository.queryById(order.getCardActivityID());
//        JGHStoredValueCard tempEntity = entity.CreateEntity();
//        tempEntity.setSalesCount(entity.getSalesCount() - order.getNum());
//        jghStoredValueCardRepository.saveEntity(tempEntity);
        return true;
    }

    /**
     * 查询制卡进度 - 储值卡查询
     */
    public Boolean storeSaleQuery(CancelStoredCardOrderRequest request){

        //1、查订单表，orderStatus == 4
        var order = jghStoredOrderRepository.queryById(request.getOrderID());
        if(request.getUserId() == null || request.getUserId() != order.getUserID()){
            throw new BizException(0, String.format("非法访问数据"));
        }
        if (!order.getOrderStatus().equals(4)) {
            throw new BizException(0, "订单状态错误");
        }

        JGHStoredOrder dbOrder = order.CreateEntity();
        dbOrder.setLogs(order.getLogs());

        //2、查龙腾 saleQuery

        try {

            var thirdData = trdApiClient.AnyMallCard(new AnyRequest(
                    "StoreSaleQuery",
                    new ArrayList<>() {
                        {
                            add(order.getOrderNo());
                        }
                    }, request.getMallID()));

            dbOrder.getLogs().add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("查询制卡进度，支付状态：制卡中")));

            if(thirdData.getCode() == 1 && thirdData.getData() != null){
                var cardList = thirdData.getFormatData(StoreSaleResponse.class);
                //给订单卡信息，补充 储值卡卡号
                if(cardList != null && !cardList.getItems().isEmpty()){
                    dbOrder.setCardInfoList(new ArrayList<>());
                    for (var storeCard : cardList.getItems()) {
                        var sc = new JGHStoredOrder.CardInfoModel();
                        sc.setStoreCardNo(storeCard.getStorecardno());//活动储值卡号
                        sc.setStoreCardOrderNo(storeCard.getCardorderno());
                        dbOrder.getCardInfoList().add(sc);
                    }
                    dbOrder.setOrderStatus(PayStatusEnum.PAY_SUCCESS.getCode());
                    dbOrder.getLogs().add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("查询制卡进度成功，更新订单状态")));
                }
            }
            else{
                //查询失败
                dbOrder.getLogs().add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("查询制卡进度失败：%s", thirdData.getMessage())));
                //重新制卡 //处理制卡，获得储值卡信息
                List<Map<String, Object>> parameterList = new ArrayList<>();
                //查询 储值卡配置
                var cardModel = jghStoredValueCardRepository.queryById(order.getCardActivityID());
                List<String> shopCodes = new ArrayList<>();
                if(cardModel != null){
//                    if(order.getCardType() == 1 && !CollectionUtils.isEmpty(cardModel.getShopInfoList())){
//                        shopCodes = cardModel.getShopInfoList().stream().map(x -> x.getCode()).collect(Collectors.toList());
//                    }
                    if(!CollectionUtils.isEmpty(cardModel.getShopInfoList())){
                        shopCodes = cardModel.getShopInfoList().stream().map(x -> x.getCode()).collect(Collectors.toList());
                    }
                }
                for (int i = 1; i <= order.getNum(); i++) {
                    Map<String, Object> parameters = new HashMap<>();
                    parameters.put("cardorderno", String.format("%s_%d",order.getOrderNo(), i));
                    parameters.put("cardcode", String.valueOf(i));
                    parameters.put("tradetime", DateTimeUtil.getLocalDateTimeToStr(order.getCreateTime(), DateTimeUtil.DATETIME_LONG_FORMAT));
                    parameters.put("cardamount", order.getDisplayAmount());
                    parameters.put("saletype", order.getCardType()==1?"2":"1");
                    if(!CollectionUtils.isEmpty(shopCodes)){
                        parameters.put("merchants", shopCodes);
                    }
                    parameters.put("saleamount", order.getPayAmount().divide(new BigDecimal(order.getNum()))
                            .setScale(2, RoundingMode.FLOOR));
                    parameters.put("starttime", DateTimeUtil.getLocalDateTimeToStr(order.getUseStartTime(), DateTimeUtil.DATE_FORMAT));
                    parameters.put("endtime", DateTimeUtil.getLocalDateTimeToStr(order.getUseEndTime(), DateTimeUtil.DATE_FORMAT));
                    parameterList.add(parameters);
                }
                var trdResult = trdApiClient.AnyMallCard(new AnyRequest() {{
                    setMethod("StoreSale");//售卡
                    setMallID(order.getMallid());
                    setArgs(new ArrayList<>() {{
                        add(order.getCardNo());
                        add(order.getOrderNo());
                        add(JsonUtil.obj2String(parameterList));
                    }});
                }});

                if (trdResult.getCode() == 1 && trdResult.getData() != null) {
                    var cardList = trdResult.getFormatData(StoreSaleResponse.class);
                    //给订单卡信息，补充 储值卡卡号
                    if(cardList != null && !cardList.getItems().isEmpty()){
                        dbOrder.setCardInfoList(new ArrayList<>());
                        for (var storeCard : cardList.getItems()) {
                            var sc = new JGHStoredOrder.CardInfoModel();
                            sc.setStoreCardNo(storeCard.getStorecardno());//活动储值卡号
                            sc.setStoreCardOrderNo(storeCard.getCardorderno());
                            dbOrder.getCardInfoList().add(sc);
                        }
                        dbOrder.setOrderStatus(PayStatusEnum.PAY_SUCCESS.getCode());
                        dbOrder.getLogs().add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("重新制卡成功，更新订单状态")));
                    }

                }else{
                    dbOrder.getLogs().add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("重新制卡失败：%s", trdResult.getMessage())));
                }
            }

        } catch (Exception ex) {
            dbOrder.getLogs().add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("制卡查询，执行失败：%s", ex.getMessage())));
        }

        jghStoredOrderRepository.saveEntity(dbOrder);

        return true;
    }
    //endregion

    //region 我的卡包 接口
    /**
     * 我的卡包 - 列表
     * @param request
     * @return
     */
    public List<GetMyStoreCardListResponse> getMyStoredCardList(GetMyStoredCardListRequest request) {
        //查用户
        var userData = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), LoginUtil.getUserId(), null, null));
        if (userData.getCode() != 1) {
            throw new BizException(userData.getCode(), userData.getMessage());
        }
        var userCard = userData.getData().getCardNo();
        List<String> statusList = new ArrayList<>();//全部
        if(request.getStoreCardStatus() == 1){
            //可用
            statusList.add("2");
        }else if(request.getStoreCardStatus() == 2){
            //不可用
            statusList.add("3");
            statusList.add("4");
            statusList.add("5");
            statusList.add("6");
            statusList.add("7");
            statusList.add("8");
        }
        //第三方接口，获取储值卡列表
        var thirdData = trdApiClient.AnyMallCard(new AnyRequest(
                "StorePage",
                new ArrayList<>() {
                    {
                        add(userCard);
                        add(JsonUtil.obj2String(statusList));
                        add(String.valueOf(request.getPageIndex()));
                        add(String.valueOf(request.getPageSize()));
                    }
                }, request.getMallID()));

        if (thirdData.getCode() != 1 || StringUtils.isEmpty(thirdData.getData())) {
            throw new BizException(thirdData.getCode(), thirdData.getMessage());
        }
        var dataItems = thirdData.getFormatData(GetMyStoredCardItemsResponse.class);
        if(dataItems == null){
            throw new BizException(0, "暂无数据");
        }
        var modelItems = ModelConverterUtil.toVos(dataItems.getItems(), GetMyStoreCardListResponse.class);
        //查询卡信息
        var cardOrderNoList = modelItems.stream().map(x -> x.getCardorderno()).collect(Collectors.toList());
        if(CollectionUtils.isEmpty(cardOrderNoList)){
            throw new BizException(0, "订单号参数异常");
        }
        // 提取订单号（去掉"_张数"部分）
        var orderNoList = cardOrderNoList.stream()
                .map(cardOrderNo -> cardOrderNo.split("_")[0])  // 分割字符串并取第一部分
                .distinct()  // 去重，因为多张卡可能属于同一订单
                .collect(Collectors.toList());
        if(CollectionUtils.isEmpty(orderNoList)){
            throw new BizException(0, "订单号参数异常");
        }
        //根据订单号，查订单详情
        Criteria whereOrder = Criteria.where("MallID").is(request.getMallID())
                .and("OrderNo").in(orderNoList);
//                .and("cardInfoList").elemMatch(Criteria.where("StoreCardOrderNo").in(cardOrderNoList));
        var orderModelList = jghStoredOrderRepository.query(whereOrder);
        if(orderModelList == null || orderModelList.isEmpty()){
            throw new BizException(0, "订单号参数异常");
        }
        //查卡
        var activityNoList = orderModelList.stream().map(x -> x.getCardActivityNo()).collect(Collectors.toList());
        Criteria whereCard = Criteria.where("MallID").is(request.getMallID()).and("CardActivityNo").in(activityNoList);
        var cardModelList = jghStoredValueCardRepository.query(whereCard);
        if(cardModelList == null || cardModelList.isEmpty()){
            throw new BizException(0, "参数异常");
        }

        for (GetMyStoreCardListResponse myCardModel : modelItems) {
            var orderNo = getOrderNoByTradeNo(myCardModel.getCardorderno());
            var orderModel = orderModelList.stream().filter(x -> x.getOrderNo().equals(orderNo)).findFirst().orElse(null);
            if(orderModel != null){
                var cardModel = cardModelList.stream().filter(x -> x.getCardActivityNo().equals(orderModel.getCardActivityNo())).findFirst().orElse(null);
                if(cardModel != null){
                    myCardModel.setCardImage(cardModel.getCardImage());
                    myCardModel.setCardName(cardModel.getCardName());
                    myCardModel.setCardActivityNo(orderModel.getCardActivityNo());
                    myCardModel.setCardType(orderModel.getCardType());
                }
                var storeCardModel = orderModel.getCardInfoList().stream().filter(x -> x.getStoreCardNo()
                        .equals(myCardModel.getStorecardno())).findFirst().orElse(null);
                myCardModel.setRefundStatus(0);
                if(storeCardModel != null)
                {
                    myCardModel.setRefundStatus(storeCardModel.getRefundStatus());
                }
            }

        }
        return modelItems;
    }

    private void processShopInfoList(List<ShopInfoV2> shopInfoList, JGHStoredValueCardModel result) {
        if (!CollectionUtils.isEmpty(shopInfoList)) {

            List<Long> typeIDList = shopInfoList.stream()
                    .map(ShopInfoV2::getTypeID)
                    .distinct()
                    .collect(Collectors.toList());

            if (!CollectionUtils.isEmpty(typeIDList)) {
                for (Long typeId : typeIDList) {
                    List<ShopInfoV2> shops = shopInfoList.stream()
                            .filter(x -> x.getTypeID() == typeId.longValue())
                            .collect(Collectors.toList());

                    if (!CollectionUtils.isEmpty(shops)) {
                        ShopCategoryDto categoryDto = new ShopCategoryDto();
                        categoryDto.setId(typeId);
                        ShopInfoV2 shopInfoV2 = shops.stream().findFirst().orElse(null);
                        categoryDto.setName(shopInfoV2.getTypeName());
                        List<ShopInfoDto> shopInfoDtos = ModelConverterUtil.toVos(shops, ShopInfoDto.class);
                        categoryDto.setShopInfoList(shopInfoDtos);
                        result.getShopCategoryList().add(categoryDto);
                    }
                }
            } else {
                ShopCategoryDto categoryDto = new ShopCategoryDto();
                categoryDto.setId(0);
                categoryDto.setName("");
                List<ShopInfoDto> shopInfoDtos = ModelConverterUtil.toVos(shopInfoList, ShopInfoDto.class);
                categoryDto.setShopInfoList(shopInfoDtos);
                result.getShopCategoryList().add(categoryDto);
            }
        }
    }

    /**
     * 我的卡包 - 储值卡详情
     * @param request
     * @return
     */
    public JGHStoredValueCardModel getMyStoredCardUseRules(GetStoreCardDetailRequest request) {
        //根据储值卡ID，查询 储值卡活动
        Criteria whereCard = Criteria.where("MallID").is(request.getMallID()).and("CardActivityNo").is(request.getCardActivityNo());
        var cardModel = jghStoredValueCardRepository.queryOne(whereCard);
        //查询 储值卡活动
        if(cardModel != null){
            //处理商户分类
            JGHStoredValueCardModel result = ModelConverterUtil.toVo(cardModel, JGHStoredValueCardModel.class);
            result.setShopCategoryList(new ArrayList<>());

            if(StringUtils.isNotEmpty(request.getCardOrderNo())){
                //根据订单号，查订单
                var orderNo = getOrderNoByTradeNo(request.getCardOrderNo());
                Criteria whereOrder = Criteria.where("MallID").is(request.getMallID()).and("OrderNo").is(orderNo);
                var orderModel = jghStoredOrderRepository.queryOne(whereOrder);
                //新订单读取，订单记录商户
                if (orderModel != null && orderModel.getShopInfoList() != null) {
                    processShopInfoList(orderModel.getShopInfoList(), result);
                    return result;
                }
            }
            //历史订单，读取卡配置商户
            processShopInfoList(cardModel.getShopInfoList(), result);
            return result;
        }
        throw new BizException(0, "未能查询到储值卡详情");
    }

    /**
     * 我的卡包 - 退卡
     * @param request
//     * @param refundType  1：退款申请-后台审核 2:直接退款
     * @return
     */
    public Boolean storedCardRefund(StoredCardRefundRequest request) {
        //region 处理 猫酷方唯一订单编号，获取订单表订单号
        String orderNo = getOrderNoByTradeNo(request.getTradeNo());
        if(StringUtils.isEmpty(orderNo)){
            throw new BizException(0, "参数异常");
        }
        //endregion

        //region 查 订单 状态
        Criteria whereOrder = Criteria.where("MallID").is(request.getMallID()).and("OrderNo").is(orderNo);
        var orderModel = jghStoredOrderRepository.queryOne(whereOrder, true);
        if(orderModel == null){
            throw new BizException(0, "未找到订单");
        }
        if(!orderModel.getOrderStatus().equals(PayStatusEnum.PAY_SUCCESS.getCode())){
            throw new BizException(0, "订单状态异常，不可退卡");
        }
        if(orderModel.getCardType() == 1){
            throw new BizException(0, "积分购买订单，不可退卡");
        }
        //非同一用户操作
        if(request.getUserId() == null || request.getUserId() <= 0){
            if (orderModel.getUserID() != LoginUtil.getUserId()) {
                throw new BizException(0, String.format("非法访问数据"));
            }
        }else{
            if (orderModel.getUserID() != request.getUserId()) {
                throw new BizException(0, String.format("非法访问数据"));
            }
        }

        //根据卡号，查询订单中卡状态
        var storedCard = orderModel.getCardInfoList().stream().filter(x -> x.getStoreCardOrderNo().equals(request.getTradeNo())).findFirst().orElse(null);
        if(storedCard == null){
            throw new BizException(0, "储值卡卡号异常");
        }
        if(storedCard.getRefundStatus() == 2){
            //当前卡：退款中
            throw new BizException(0, "退卡中");
        }
        if(storedCard.getRefundStatus() == 1){
            //当前卡：退款成功
            throw new BizException(0, "已退款");
        }
        //通过 唯一单号 验证当前卡有没有退款单，
        Criteria whereRefund = Criteria.where("MallID").is(request.getMallID()).and("StoreCardNo").is(storedCard.getStoreCardNo());
        var oldRefundOrder = jghStoredRefundOrderRepository.queryOne(whereRefund, true);
        if(oldRefundOrder != null){
            if(oldRefundOrder.getRefundStatus() != 3){
                throw new BizException(0, "当前储值卡已创建退款单");
            }
        }
        //endregion

        LocalDateTime refundTime = LocalDateTime.now();
        JGHStoredOrder dbOrder = orderModel.CreateEntity();
        dbOrder.setCardInfoList(orderModel.getCardInfoList());

        var refundNo = autoIncrementedStringRepository.getNextCode("CZ_R"+request.getMallID(), request.getMallID(), JGHStoredRefundOrder.class.getName(),
                "RefundOrderNo", "0000000000");


        if(request.getRefundType() == 1){
            orderModel.getLogs().add(new OperateLog(orderModel.getUserID(), orderModel.getMobile(), refundTime, "发起审核退款操作"));

            var dbStoredCard = dbOrder.getCardInfoList().stream().filter(x -> x.getStoreCardNo().equals(request.getStoreCardNo())).findFirst().orElse(null);
            dbStoredCard.setRefundOrderNo(refundNo);
            dbStoredCard.setRefundStatus(2);//退款中

            JGHStoredRefundOrder refundOrder = JGHStoredRefundOrder.CreateEntity(JGHStoredRefundOrder.class);
            refundOrder.setRefundStatus(2);
            refundOrder.setDel(false);
            refundOrder.setCreateTime(refundTime);
            refundOrder.setUpdateTime(refundTime);
            refundOrder.setIsDel(false);
            refundOrder.setMallid(orderModel.getMallid());
            refundOrder.setOrderNo(orderModel.getOrderNo());
            refundOrder.setRefundOrderNo(refundNo);
            refundOrder.setStoreCardNo(request.getStoreCardNo());
            refundOrder.setUserID(orderModel.getUserID());
            refundOrder.setCardNo(orderModel.getCardNo());
            refundOrder.setMobile(orderModel.getMobile());
            refundOrder.setDisplayAmount(orderModel.getDisplayAmount());
            refundOrder.setRefundTime(refundTime);
            refundOrder.setRefundAuditStatus(0);
            List<OperateLog> refundOrderLog = new ArrayList<>() {{
                add(new OperateLog(orderModel.getUserID(), orderModel.getMobile(), LocalDateTime.now(), "发起审核退款申请"));
            }};

            if(orderModel.getPayAmount() == null || orderModel.getPayAmount().doubleValue() <= 0){
                refundOrder.setRefundAmount(new BigDecimal("0"));
            }else {
                var refundPrice = orderModel.getPayAmount().divide(new BigDecimal(orderModel.getNum()));
                refundOrder.setRefundAmount(refundPrice);
            }
            refundOrder.setLogs(refundOrderLog);
            jghStoredRefundOrderRepository.saveEntity(refundOrder);//退款单进表

            // 更新订单
            dbOrder.setLogs(orderModel.getLogs());
            jghStoredOrderRepository.saveEntity(dbOrder);//更新 订单日志及退款信息
        }
        else{
            // 直接退款
            orderModel.getLogs().add(new OperateLog(orderModel.getUserID(), orderModel.getMobile(), refundTime, "发起直接退款操作"));

            //region 发起退款（先退卡再退款）
            //region 退卡
            var thirdData = trdApiClient.AnyMallCard(new AnyRequest(
                    "StoreFall",
                    new ArrayList<>() {
                        {
                            add(request.getStoreCardNo());
                            add(refundNo);
                        }
                    }, request.getMallID()));

            String remarks = "";
            if (thirdData.getCode() != 1) {
                //退卡失败
                throw new BizException(0, "当前储值卡退卡失败");
            }
            //endregion

            //退卡 成功 直接 储值卡表 处理库存 调整库存，调整订单状态
            jghStoredValueCardRepository.changeSalesCount(orderModel.getCardActivityID(), -1);
//            Criteria whereCard = Criteria.where("MallID").is(request.getMallID()).and("CardActivityNo").is(orderModel.getCardActivityNo());
//            var cardModel = jghStoredValueCardRepository.queryOne(whereCard);
//            JGHStoredValueCard dbCardModel = cardModel.CreateEntity();
//            dbCardModel.setSalesCount(cardModel.getSalesCount() - 1);//手动退卡，一次一张
//            jghStoredValueCardRepository.saveEntity(dbCardModel);

            //创建退款单
            JGHStoredRefundOrder refundOrder = JGHStoredRefundOrder.CreateEntity(JGHStoredRefundOrder.class);
            refundOrder.setMallid(orderModel.getMallid());
            refundOrder.setOrderNo(orderModel.getOrderNo());
            refundOrder.setRefundOrderNo(refundNo);
            refundOrder.setStoreCardNo(request.getStoreCardNo());
            refundOrder.setUserID(orderModel.getUserID());
            refundOrder.setCardNo(orderModel.getCardNo());
            refundOrder.setMobile(orderModel.getMobile());
            refundOrder.setDisplayAmount(orderModel.getDisplayAmount());
            refundOrder.setRefundTime(refundTime);
            List<OperateLog> refundOrderLog = new ArrayList<>() {{
                add(new OperateLog(orderModel.getUserID(), orderModel.getMobile(), LocalDateTime.now(), "发起直接退款申请"));
            }};

            orderModel.getLogs().add(new OperateLog(orderModel.getUserID(), orderModel.getMobile(), refundTime, String.format("储值卡：%s,退卡成功", request.getStoreCardNo())));
            refundOrderLog.add(new OperateLog(orderModel.getUserID(), orderModel.getMobile(), LocalDateTime.now(), String.format("储值卡：%s,退卡成功", request.getStoreCardNo())));
            var dbStoredCard = dbOrder.getCardInfoList().stream().filter(x -> x.getStoreCardNo().equals(request.getStoreCardNo())).findFirst().orElse(null);
            dbStoredCard.setRefundOrderNo(refundNo);
            dbStoredCard.setRefundStatus(4);//退卡成功

            //计算 单张卡 实付金额
            if(orderModel.getPayAmount() == null || orderModel.getPayAmount().doubleValue() <= 0){
                //处理 0 元订单，直接修改订单状态，退卡
                refundOrder.setRefundAmount(new BigDecimal("0"));
                refundOrder.setRefundStatus(1);//退款成功
                dbStoredCard.setRefundOrderID(refundNo);
                dbStoredCard.setRefundStatus(1);//退款成功
                orderModel.getLogs().add(new OperateLog(orderModel.getUserID(), orderModel.getMobile(), LocalDateTime.now(), "实付金额为零，退款成功"));
                refundOrderLog.add(new OperateLog(orderModel.getUserID(), orderModel.getMobile(), LocalDateTime.now(), "实付金额为零，退款成功"));
            }else{
                var refundPrice = orderModel.getPayAmount().divide(new BigDecimal(orderModel.getNum()));
                refundOrder.setRefundAmount(refundPrice);
                var refResult = clientPay.createRefund(new RefundRequest(refundPrice.doubleValue(), orderModel.getUserID(), orderModel.getOrderNo(), "定制储值卡，发起直接退款操作", refundNo));
                if (refResult.getCode() == 1) {
                    dbStoredCard.setRefundStatus(2);//退款中 订单表 卡状态
                    dbStoredCard.setRefundOrderID(refResult.getData().RefundId);
                    orderModel.getLogs().add(new OperateLog(orderModel.getUserID(), orderModel.getMobile(), LocalDateTime.now(), "已受理退款，钱款将在1-7个工作日内返还您的账户"));

                    refundOrder.setRefundStatus(2);//退款中  退款单表，退款状态
                    refundOrder.setRefundOrderID(refResult.getData().RefundId);
                    refundOrderLog.add(new OperateLog(orderModel.getUserID(), orderModel.getMobile(), LocalDateTime.now(), "已受理退款，钱款将在1-7个工作日内返还您的账户"));
                } else {
                    //退卡成功，后续失败（后台处理，重新创建退款单）
                    orderModel.getLogs().add(new OperateLog(orderModel.getUserID(), orderModel.getMobile(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));
                    refundOrderLog.add(new OperateLog(orderModel.getUserID(), orderModel.getMobile(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));
                }
            }
            refundOrder.setLogs(refundOrderLog);
            jghStoredRefundOrderRepository.saveEntity(refundOrder);//退款单进表

            dbOrder.setLogs(orderModel.getLogs());
            jghStoredOrderRepository.saveEntity(dbOrder);//更新 订单日志及退款信息
            //endregion
        }
        return true;
    }

    /**
     * 我的卡包 - 支付二维码
     * @param request
     * @return
     */
    public GetStoredCardBarCodeResponse getStorePayBarCode(StoredCardRefundRequest request) {
        //region 处理 猫酷方唯一订单编号，获取订单表订单号
        String orderNo = getOrderNoByTradeNo(request.getTradeNo());
        if(StringUtils.isEmpty(orderNo)){
            throw new BizException(0, "参数异常");
        }
        //endregion
        //region 查 订单 及 储值卡 状态
        Criteria whereOrder = Criteria.where("MallID").is(request.getMallID()).and("OrderNo").is(orderNo);
        var orderModel = jghStoredOrderRepository.queryOne(whereOrder);
        if(orderModel == null){
            throw new BizException(0, "未找到订单");
        }
        if(!orderModel.getOrderStatus().equals(PayStatusEnum.PAY_SUCCESS.getCode())){
            throw new BizException(0, "订单状态异常");
        }
        //非同一用户操作
        if (orderModel.getUserID() != LoginUtil.getUserId()) {
            throw new BizException(0, String.format("非法访问数据"));
        }
        //根据卡号，查询订单中卡状态
        var storedCard = orderModel.getCardInfoList().stream().filter(x -> x.getStoreCardNo().equals(request.getStoreCardNo())).findFirst().orElse(null);
        if(storedCard == null){
            throw new BizException(0, "储值卡卡号异常");
        }
        if(storedCard.getRefundStatus() == 2){
            //当前卡：退款中
            throw new BizException(0, "退款中,不可用");
        }
        if(storedCard.getRefundStatus() == 1){
            //当前卡：退款成功
            throw new BizException(0, "已退款,不可用");
        }
        //endregion

        //查 储值卡余额
        var thirdData = trdApiClient.AnyMallCard(new AnyRequest(
                "GetStoreInfo",
                new ArrayList<>() {
                    {
                        add(request.getStoreCardNo());
                    }
                }, request.getMallID()));

        if (thirdData.getCode() != 1) {
            throw new BizException(thirdData.getCode(), thirdData.getMessage());
        }
        var cardInfo = thirdData.getFormatData(GetStoredCardBarCodeResponse.class);
        cardInfo.setCardActivityID(orderModel.getCardActivityID());
        cardInfo.setCardActivityNo(orderModel.getCardActivityNo());
        cardInfo.setCardName(orderModel.getCardName());

        //查 支付二维码
        var thirdCodeData = trdApiClient.AnyMallCard(new AnyRequest(
                "StorePayBarCode",
                new ArrayList<>() {
                    {
                        add(request.getStoreCardNo());
                    }
                }, request.getMallID()));

        if (thirdCodeData.getCode() != 1) {
            return cardInfo;
        }
        var codeInfo = thirdCodeData.getFormatData(GetStorePayBarCodeResponse.class);
        cardInfo.setPayBarCode(codeInfo.getPaybarcode());
        return cardInfo;
    }


    /**
     * 我的卡包 - 储值卡信息
     * @param request
     * @return
     */
    public GetMyStoredCardResponse getStoreCardInfo(StoredCardRefundRequest request) {
        //查 储值卡余额
        var thirdData = trdApiClient.AnyMallCard(new AnyRequest(
                "GetStoreInfo",
                new ArrayList<>() {
                    {
                        add(request.getStoreCardNo());
                    }
                }, request.getMallID()));

        if (thirdData.getCode() != 1) {
            throw new BizException(thirdData.getCode(), thirdData.getMessage());
        }
        var cardInfo = thirdData.getFormatData(GetMyStoredCardResponse.class);
        return cardInfo;
    }

    /**
     * 获取消费明细
     * @param request
     * @return
     */
    public StoreConsumesResponse getStoreConsumes(GetStoredConsumesListRequest request) {

        //第三方接口，获取储值卡列表
        var thirdListData = trdApiClient.AnyMallCard(new AnyRequest(
                "ConsumesByStoreCardNo",
                new ArrayList<>() {
                    {
                        add(request.getStoreCardNo());
                        add(String.valueOf(request.getPageIndex()));
                        add(String.valueOf(request.getPageSize()));
                    }
                }, request.getMallID()));

        if (thirdListData.getCode() != 1) {
            throw new BizException(thirdListData.getCode(), thirdListData.getMessage());
        }
        var consumes = thirdListData.getFormatData(StoreConsumesResponse.class);

        return consumes;
    }
    //endregion

    //region 公用
    /**
     * 处理 猫酷方唯一订单编号，获取订单表订单号
     * @param tradeNo
     * @return
     */
    public String getOrderNoByTradeNo(String tradeNo){
        if(StringUtils.isEmpty(tradeNo)){
            return null;
        }
        var orders = tradeNo.split("_");
        var orderNo = "";
        if (orders.length == 2) {
            orderNo = orders[0];
        }else{
            return null;
        }
        return orderNo;
    }
    //endregion

    //endregion

    //region 支付中心回调
    /**
     * 支付成功通知
     *
     * @param request
     * @return
     */
    public PayNotifyResponse payNotify(PayNotifyRequest request) {
        var order = jghStoredOrderRepository.queryOne(Criteria.where("OrderNo").is(request.getOrderNo()));
        if (order == null) {
            return new PayNotifyResponse(0, "支付订单不存在");
        }
        if (order.getOrderStatus().equals(PayStatusEnum.PAY_SUCCESS.getCode())) {
            return new PayNotifyResponse(1);
        }
        if (order.getOrderStatus().equals(4)) { //支付成功，制卡失败
            return new PayNotifyResponse(1);
        }
        var payState = clientPay.orderStateQuery(new OrderQueryRequest(order.getMallid(), order.getOrderNo()));

        if (payState.getCode() != 1) {
            return new PayNotifyResponse(0, String.format("支付单号:%s支付中心支付单不存在", request.getPayOrderId()));
        }

        if(order.getLogs() == null || order.getLogs().isEmpty()){
            order.setLogs(new ArrayList<>());
        }
        var logs = order.getLogs();

        if(order.getOrderStatus().equals(PayStatusEnum.PAY_CANCEL.getCode()) && payState.getData() != null && payState.getData().PayOrderState == 3){
            //订单已取消
            //查询是否已有退款单，已完成退款
            Criteria whereRefundOrder = Criteria.where("MallID").is(order.getMallid()).and("OrderNo").is(request.getOrderNo());

            var refundOrderDB = jghStoredRefundOrderRepository.query(whereRefundOrder);
            if (!CollectionUtils.isEmpty(refundOrderDB)) {
                return new PayNotifyResponse(1, "订单已取消，已生成退款单");
            }

            // 发起 退款
            logs.add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，支付状态%d；当前订单已取消，自动发起退款；", payState.getData().PayOrderState)));

            //region 订单已取消，自动退款，发起退款
            LocalDateTime refundTime = LocalDateTime.now();
            var refundNo = autoIncrementedStringRepository.getNextCode("CZ_R"+order.getMallid(), order.getMallid(), JGHStoredRefundOrder.class.getName(), "RefundOrderNo", "0000000000");
            //创建退款单
            JGHStoredRefundOrder refundOrder = JGHStoredRefundOrder.CreateEntity(JGHStoredRefundOrder.class);
            refundOrder.setMallid(order.getMallid());
            refundOrder.setOrderNo(order.getOrderNo());
            refundOrder.setRefundOrderNo(refundNo);
            refundOrder.setUserID(order.getUserID());
            refundOrder.setCardNo(order.getCardNo());
            refundOrder.setMobile(order.getMobile());
            refundOrder.setDisplayAmount(order.getDisplayAmount());
            refundOrder.setRefundTime(refundTime);
            List<OperateLog> refundOrderLog = new ArrayList<>() {{
                add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), "发起退款申请"));
            }};

            if(order.getPayAmount() == null || order.getPayAmount().doubleValue() <= 0){
                //处理 0 元订单，直接修改订单状态
                refundOrder.setRefundAmount(new BigDecimal("0"));
                refundOrder.setRefundStatus(1);//退款成功 // 卡 退成功 才算成功
                logs.add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), "实付金额为零，退款成功"));
                refundOrderLog.add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), "实付金额为零，退款成功"));
            }else{
                //整单退款
                refundOrder.setRefundAmount(order.getPayAmount());
                var refResult = clientPay.createRefund(new RefundRequest(order.getPayAmount().doubleValue(), order.getUserID(), order.getOrderNo(), "定制储值卡，订单异常，自动发起退款操作", refundNo));
                if (refResult.getCode() == 1) {
                    refundOrder.setRefundStatus(2);
                    refundOrder.setRefundOrderID(refResult.getData().RefundId);
                    logs.add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), "已受理退款，钱款将在1-7个工作日内返还您的账户"));
                    refundOrderLog.add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), "已受理退款，钱款将在1-7个工作日内返还您的账户"));
                } else {
                    logs.add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));
                    refundOrderLog.add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));
                }
            }
            refundOrder.setLogs(refundOrderLog);
            jghStoredRefundOrderRepository.saveEntity(refundOrder);//退款单进表
            //endregion

            JGHStoredOrder tempOrder = order.CreateEntity();
            tempOrder.setLogs(logs);
            jghStoredOrderRepository.saveEntity(tempOrder);
            return new PayNotifyResponse(1, "订单已取消，自动发起退款");
        }

        if (!order.getOrderStatus().equals(PayStatusEnum.PAY_UNPAID.getCode())) {
            return new PayNotifyResponse(0, "订单状态有误");
        }



        var entity = jghStoredValueCardRepository.queryById(order.getCardActivityID());
        if (entity == null) {
            return new PayNotifyResponse(0, String.format("未找到储值卡数据"));
        }

        if (payState.getData().PayOrderState == 4 || payState.getData().PayOrderState == 6) {
            //支付失败 储值卡表 调整库存，调整订单状态
            jghStoredValueCardRepository.changeSalesCount(order.getCardActivityID(), -order.getNum());
//            JGHStoredValueCard tempEntity = entity.CreateEntity();
//            tempEntity.setSalesCount(entity.getSalesCount() - order.getNum());//支付失败，库存调整
//            jghStoredValueCardRepository.saveEntity(tempEntity);

            logs.add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付失败，支付状态%d", payState.getData().PayOrderState)));
            JGHStoredOrder tempOrder = order.CreateEntity();
            tempOrder.setLogs(logs);
            tempOrder.setOrderStatus(PayStatusEnum.PAY_FAIL.getCode());
            jghStoredOrderRepository.saveEntity(tempOrder);
            return new PayNotifyResponse(0, String.format("支付单号:%s支付中心支付单未支付成功", request.getPayOrderId()));
        }

        if (payState.getData() == null || payState.getData().PayOrderState != 3) {
            return new PayNotifyResponse(0, String.format("支付单号:%s支付中心支付单未支付成功", request.getPayOrderId()));
        }
        //处理制卡，获得储值卡信息
        List<Map<String, Object>> parameterList = new ArrayList<>();

        //查询 储值卡配置
        var cardModel = jghStoredValueCardRepository.queryById(order.getCardActivityID());
        List<String> shopCodes = new ArrayList<>();
        if(cardModel != null){
//            if(order.getCardType() == 1 && !CollectionUtils.isEmpty(cardModel.getShopInfoList())){
//                shopCodes = cardModel.getShopInfoList().stream().map(x -> x.getCode()).collect(Collectors.toList());
//            }
            if(!CollectionUtils.isEmpty(cardModel.getShopInfoList())){
                shopCodes = cardModel.getShopInfoList().stream().map(x -> x.getCode()).collect(Collectors.toList());
            }
        }

        for (int i = 1; i <= order.getNum(); i++) {
            Map<String, Object> parameters = new HashMap<>();
            parameters.put("cardorderno", String.format("%s_%d",order.getOrderNo(), i));
            parameters.put("cardcode", String.valueOf(i));
            parameters.put("tradetime", DateTimeUtil.getLocalDateTimeToStr(order.getCreateTime(), DateTimeUtil.DATETIME_LONG_FORMAT));
            parameters.put("cardamount", order.getDisplayAmount());
            parameters.put("saletype", order.getCardType()==1?"2":"1");
            if(!CollectionUtils.isEmpty(shopCodes)){
                parameters.put("merchants", shopCodes);
            }
            parameters.put("saleamount", order.getPayAmount().divide(new BigDecimal(order.getNum()))
                    .setScale(2, RoundingMode.FLOOR));
            parameters.put("starttime", DateTimeUtil.getLocalDateTimeToStr(order.getUseStartTime(), DateTimeUtil.DATE_FORMAT));
            parameters.put("endtime", DateTimeUtil.getLocalDateTimeToStr(order.getUseEndTime(), DateTimeUtil.DATE_FORMAT));
            parameterList.add(parameters);
        }

        //支付成功，储值卡订单表，调整订单状态
        JGHStoredOrder order2 = order.CreateEntity(true);
        order2.setPaymentPlatformTradeNo(payState.getData().TransactionId);
        order2.setOrderStatus(PayStatusEnum.PAY_SUCCESS.getCode());
        DateTimeFormatter df = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        //处理东八区 ？？？
        order2.setPayTime(LocalDateTime.parse(request.getPaymentTime().replace("T", " ").replace("+08:00", ""), df));
        order2.setPayChannel(request.getPayChannel());

        var trdResult = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMethod("StoreSale");//售卡
            setMallID(order.getMallid());
            setArgs(new ArrayList<>() {{
                add(order.getCardNo());
                add(order.getOrderNo());
                add(JsonUtil.obj2String(parameterList));
            }});
        }});

        logs.add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，支付状态: %d", payState.getData().PayOrderState)));

        if (trdResult.getCode() != 1 || trdResult.getData() == null) {

            //region 记录订单状态，改为后台手动退款
            logs.add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，制卡失败:%s", trdResult.getMessage())));
            order2.setOrderStatus(4); // 支付成功 制卡失败 //2023.2.7 - 作为制卡中处理
            //endregion

            //region 制卡失败，自动退款，发起退款
//            LocalDateTime refundTime = LocalDateTime.now();
//            var refundNo = autoIncrementedStringRepository.getNextCode("CZ_R"+order2.getMallid(), order2.getMallid(), JGHStoredRefundOrder.class.getName(), "RefundOrderNo", "0000000000");
//            logs.add(new OperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("自动发起退款操作%s", trdResult.getMessage())));
//            //创建退款单
//            JGHStoredRefundOrder refundOrder = JGHStoredRefundOrder.CreateEntity(JGHStoredRefundOrder.class);
//            refundOrder.setMallid(order2.getMallid());
//            refundOrder.setOrderNo(order2.getOrderNo());
//            refundOrder.setRefundOrderNo(refundNo);
//            refundOrder.setUserID(order2.getUserID());
//            refundOrder.setCardNo(order2.getCardNo());
//            refundOrder.setMobile(order2.getMobile());
//            refundOrder.setDisplayAmount(order2.getDisplayAmount());
//            refundOrder.setRefundTime(refundTime);
//            List<OperateLog> refundOrderLog = new ArrayList<>() {{
//                add(new OperateLog(order2.getUserID(), order2.getMobile(), LocalDateTime.now(), "发起退款申请"));
//            }};
//
//            //计算 单张卡 实付金额
//            if(order2.getPayAmount() == null || order2.getPayAmount().doubleValue() <= 0){
//                //处理 0 元订单，直接修改订单状态
//                refundOrder.setRefundAmount(new BigDecimal("0"));
//                refundOrder.setRefundStatus(1);//退款成功 // 卡 退成功 才算成功
//                logs.add(new OperateLog(order2.getUserID(), order2.getMobile(), LocalDateTime.now(), "实付金额为零，退款成功"));
//                refundOrderLog.add(new OperateLog(order2.getUserID(), order2.getMobile(), LocalDateTime.now(), "实付金额为零，退款成功"));
//            }else{
//                var refundPrice = order2.getPayAmount().divide(new BigDecimal(order2.getNum()));
//                refundOrder.setRefundAmount(refundPrice);
//                var refResult = clientPay.createRefund(new RefundRequest(refundPrice.doubleValue(), order2.getUserID(), order2.getOrderNo(), "定制储值卡，自动发起退款操作", refundNo));
//                if (refResult.getCode() == 1) {
//                    refundOrder.setRefundStatus(2);
//                    refundOrder.setRefundOrderID(refResult.getData().RefundId);
//                    logs.add(new OperateLog(order2.getUserID(), order2.getMobile(), LocalDateTime.now(), "已受理退款，钱款将在1-7个工作日内返还您的账户"));
//                    refundOrderLog.add(new OperateLog(order2.getUserID(), order2.getMobile(), LocalDateTime.now(), "已受理退款，钱款将在1-7个工作日内返还您的账户"));
//                } else {
//                    logs.add(new OperateLog(order2.getUserID(), order2.getMobile(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));
//                    refundOrderLog.add(new OperateLog(order2.getUserID(), order2.getMobile(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));
//                }
//            }
//            refundOrder.setLogs(refundOrderLog);
//            jghStoredRefundOrderRepository.saveEntity(refundOrder);//退款单进表
            //endregion

        }else{
            var cardList = trdResult.getFormatData(StoreSaleResponse.class);
            //给订单卡信息，补充 储值卡卡号
            if(cardList != null && !cardList.getItems().isEmpty()){
                order2.setCardInfoList(new ArrayList<>());
                for (var storeCard : cardList.getItems()) {
                    var sc = new JGHStoredOrder.CardInfoModel();
                    sc.setStoreCardNo(storeCard.getStorecardno());//活动储值卡号
                    sc.setStoreCardOrderNo(storeCard.getCardorderno());
                    order2.getCardInfoList().add(sc);
                }
            }
        }

        order2.setLogs(logs);
        jghStoredOrderRepository.saveEntity(order2);
        return new PayNotifyResponse(1);

    }

    /**
     * 退款通知
     *
     * @param request
     * @return
     */
    public PayNotifyResponse refundNotify(RefundNotifyDto request) {
        //只处理 退款中订单
        var refundOrder = jghStoredRefundOrderRepository.queryOne(Criteria.where("RefundStatus").is(2).and("RefundOrderNo").is(request.getRefundNo()));
        if (refundOrder == null) {
            throw new BizException(0, String.format("退款单号为:%s的退款订单未找到", request.getRefundNo()));
        }
        var order = jghStoredOrderRepository.queryOne(Criteria.where("MallID").is(refundOrder.getMallid()).and("OrderNo").is(refundOrder.getOrderNo()));
        if (order == null) {
            throw new BizException(0, String.format("退款单号为:%s的订单未找到", request.getRefundNo()));
        }

        JGHStoredRefundOrder dbRefundOrder = refundOrder.CreateEntity();
        dbRefundOrder.setLogs(refundOrder.getLogs());
        JGHStoredOrder dbOrder = order.CreateEntity();
        dbOrder.setCardInfoList(order.getCardInfoList());
        dbOrder.setLogs(order.getLogs());

        if(request.getSuccess()){
            //退款成功
            if(dbOrder.getCardInfoList() != null && !dbOrder.getCardInfoList().isEmpty()){
                var dbStoredCard = dbOrder.getCardInfoList().stream().filter(x -> x.getStoreCardNo().equals(refundOrder.getStoreCardNo())).findFirst().orElse(null);
//                dbStoredCard.setRefundOrderNo(refundOrder.getRefundOrderNo());
//                dbStoredCard.setRefundOrderID(refundOrder.getRefundOrderID());
                dbStoredCard.setRefundStatus(1);//退款成功
                dbRefundOrder.setRefundStatus(1);
                dbOrder.getLogs().add(new OperateLog(refundOrder.getUserID(), refundOrder.getMobile(), LocalDateTime.now(), String.format("储值卡：%s,退款成功", refundOrder.getStoreCardNo())));
                dbRefundOrder.getLogs().add(new OperateLog(refundOrder.getUserID(), refundOrder.getMobile(), LocalDateTime.now(), String.format("储值卡：%s,退款成功", refundOrder.getStoreCardNo())));
            }else{
                //无卡，更新订单状态
                dbRefundOrder.setRefundStatus(1);//退款成功
                dbRefundOrder.getLogs().add(new OperateLog(refundOrder.getUserID(), refundOrder.getMobile(), LocalDateTime.now(), String.format("订单,退款成功")));

                dbOrder.setOrderStatus(5); //付款成功 已退款
                dbOrder.getLogs().add(new OperateLog(refundOrder.getUserID(), refundOrder.getMobile(), LocalDateTime.now(), String.format("订单,退款成功")));
            }

        }else{
            //退款失败 ，更新订单状态
            if(dbOrder.getCardInfoList() != null && !dbOrder.getCardInfoList().isEmpty()){
                var dbStoredCard = dbOrder.getCardInfoList().stream().filter(x -> x.getStoreCardNo().equals(refundOrder.getStoreCardNo())).findFirst().orElse(null);
//                dbStoredCard.setRefundOrderNo(refundOrder.getRefundOrderNo());
//                dbStoredCard.setRefundOrderID(refundOrder.getRefundOrderID());
                dbStoredCard.setRefundStatus(3);//退款失败
                dbOrder.getLogs().add(new OperateLog(refundOrder.getUserID(), refundOrder.getMobile(), LocalDateTime.now(), String.format("储值卡：%s,退款失败：%s", refundOrder.getStoreCardNo(), request.getErrMsg())));
            }else{
                //无卡 退款失败
                dbOrder.setOrderStatus(6); //自动退款 退款失败
                dbOrder.getLogs().add(new OperateLog(refundOrder.getUserID(), refundOrder.getMobile(), LocalDateTime.now(), String.format("订单,退款失败：%s", request.getErrMsg())));
            }
            dbRefundOrder.setRefundStatus(3);//退款失败
            dbRefundOrder.getLogs().add(new OperateLog(refundOrder.getUserID(), refundOrder.getMobile(), LocalDateTime.now(), String.format("储值卡,退款失败：%s", request.getErrMsg())));
        }
        jghStoredOrderRepository.saveEntity(dbOrder);
        jghStoredRefundOrderRepository.saveEntity(dbRefundOrder);

        return new PayNotifyResponse(1);

    }


    //endregion

    //region 过期自动退
    public Boolean cardExpirationNotice(CardExpirationNoticeRequest request) {

        asyncService.asyncDo(() -> {
            for (var tradeModel : request.getTradeList()) {
                try {
                    var orderNo = tradeModel.getTradeNo().split("_")[0];
                    var orderInfo = jghStoredOrderRepository.queryOne(
                            Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                                    .and("CardNo").is(tradeModel.getMemberCardNo())
                                    .and("CardType").ne(1)
                                    .and("OrderNo").is(orderNo)
//                                    .and("cardInfoList").elemMatch(Criteria.where("StoreCardOrderNo").is(tradeModel.getTradeNo()))
                    , true);
                    //订单信息存在
                    if(orderInfo != null){
                        //验证储值卡 是否已退款 （）
                        var cardInfo = orderInfo.getCardInfoList().stream().filter(x -> x.getStoreCardOrderNo().equals(tradeModel.getTradeNo()) && x.getRefundStatus() == 0).findFirst().orElse(null);
                        if (cardInfo != null) {
                            var refundRequest = new StoredCardRefundRequest();
                            refundRequest.setMallID(orderInfo.getMallid());
                            refundRequest.setStoreCardNo(cardInfo.getStoreCardNo());
                            refundRequest.setTradeNo(cardInfo.getStoreCardOrderNo());
                            refundRequest.setUserId(orderInfo.getUserID());
                            refundRequest.setRefundType(2);
                            var refund = storedCardRefund(refundRequest);
                            //加延迟
                            try {
                                Thread.sleep(300);
                            } catch (InterruptedException ie) {
//                                Thread.currentThread().interrupt();
                            }
                        }
                    }
                }catch (Exception ex){

                }
            }
        });

        return true;
    }
    //endregion

    //region 支付超时 取消订单
    public Boolean orderExpire() {
        asyncService.asyncDo( () -> {
            var orders = jghStoredOrderRepository.query(Criteria.where("OrderStatus").is(PayStatusEnum.PAY_UNPAID.getCode()));
            orders = orders.stream().filter(x -> x.getCreateTime().isBefore(LocalDateTime.now().plusMinutes(-15))).collect(Collectors.toList());
            for (var order : orders) {
                order.getLogs().add(new OperateLog(0, "储值卡支付", LocalDateTime.now(), "订单超时未支付，取消订单"));
                JGHStoredOrder dbOrder = order.CreateEntity();
                dbOrder.setOrderStatus(PayStatusEnum.PAY_CANCEL.getCode());
                dbOrder.setLogs(order.getLogs());
                jghStoredOrderRepository.saveEntity(dbOrder);

                //释放库存
                jghStoredValueCardRepository.changeSalesCount(order.getCardActivityID(), -order.getNum());
//                var entity = jghStoredValueCardRepository.queryById(order.getCardActivityID());
//                JGHStoredValueCard tempEntity = entity.CreateEntity();
//                tempEntity.setSalesCount(entity.getSalesCount() - order.getNum());
//                jghStoredValueCardRepository.saveEntity(tempEntity);
                
            }

        });

        return true;
    }
    //endregion
}
