package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.util.StrUtil;
import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONArray;
import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.enums.PayStatusEnum;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ReduceFeeStatusEnum;
import com.jd.mallcoo.custom.common.enums.dlsdgc.SendCouponStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.*;
import com.jd.mallcoo.custom.contract.dto.jinguanghua.MemberInfoModelRes;
import com.jd.mallcoo.custom.contract.dto.jinguanghua.TopImageModel;
import com.jd.mallcoo.custom.contract.dto.yidigang.PayNotifyResponse;
import com.jd.mallcoo.custom.contract.request.jinguanghua.CancelStoredCardOrderRequest;
import com.jd.mallcoo.custom.contract.request.jinguanghua.CheckShoppingCardPaymentsRequest;
import com.jd.mallcoo.custom.contract.request.jinguanghua.GetStoredCardOrderListRequest;
import com.jd.mallcoo.custom.contract.request.xingheCZK.*;
import com.jd.mallcoo.custom.contract.response.xingheCZK.*;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.*;
import com.jd.mallcoo.custom.core.client.custom.CustomClient;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallNameRequest;
import com.jd.mallcoo.custom.core.client.invoice.InvoiceClient;
import com.jd.mallcoo.custom.core.client.invoice.dto.BusinessOrderModel;
import com.jd.mallcoo.custom.core.client.invoice.dto.CreateInvoiceOrderRequest;
import com.jd.mallcoo.custom.core.client.invoice.dto.InvoiceProjectModel;
import com.jd.mallcoo.custom.core.client.invoice.dto.QueryInvoiceOrderRequest;
import com.jd.mallcoo.custom.core.client.msg2.MessageCenterClient;
import com.jd.mallcoo.custom.core.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.custom.core.client.msg2.dto.UserAuth;
import com.jd.mallcoo.custom.core.client.open.OpenServiceClient;
import com.jd.mallcoo.custom.core.client.paycenter.ClientPay;
import com.jd.mallcoo.custom.core.client.paycenter.PaymentBaseResponse;
import com.jd.mallcoo.custom.core.client.paycenter.dto.*;
import com.jd.mallcoo.custom.core.client.shopping.BaseResponse;
import com.jd.mallcoo.custom.core.client.shopping.ShoppingClient;
import com.jd.mallcoo.custom.core.client.shopping.dto.GetShopPayAmountByOrderRequest;
import com.jd.mallcoo.custom.core.client.shopping.dto.GetShopPayAmountModel;
import com.jd.mallcoo.custom.core.client.shopping.dto.GetShopRefundAmountByOrderRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.QueryMemberParam;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.xingheCZK.*;
import com.jd.mallcoo.custom.core.repository.mongo.yidigang.InvoicingConfigRepository;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfoV3;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.rewardcenter.RewardRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.mapping.Field;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.DigestUtils;
import org.springframework.web.bind.annotation.RequestBody;
import reactor.util.function.Tuple2;
import reactor.util.function.Tuple3;
import reactor.util.function.Tuples;

import javax.crypto.Cipher;
import javax.crypto.spec.SecretKeySpec;
import java.math.BigDecimal;
import java.math.RoundingMode;
import java.net.URLDecoder;
import java.text.DecimalFormat;
import java.time.*;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.concurrent.*;
import java.util.stream.Collectors;


@Service
public class XingHeCZKService extends ServiceBase {
    @Autowired
    private ClientPay clientPay;
    @Autowired
    private ThirdApi trdApiClient;
    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private ShoppingClient shoppingClient;
    @Autowired
    private OpenServiceClient openServiceClient;
    @Autowired
    private InvoiceClient invoiceclient;
    @Autowired
    private ClientCoupon clientCoupon;
    @Autowired
    private CustomClient customClient;
    @Autowired
    private InvoicingConfigRepository invoicingConfigRepository;
    @Autowired
    private MessageCenterClient messageCenterClient;

    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    @Autowired
    private XHStoredConfigRepository configRepository;
    @Autowired
    private XHStoredValueCardRepository valueCardRepository;
    @Autowired
    private XHStoredOrderRepository orderRepository;
    @Autowired
    private XHStoredRefundOrderRepository refundOrderRepository;
    @Autowired
    private XHStoredNameRegistrationRepository registrationRepository;
    @Autowired
    private XHStoredUserRepository userRepository;
    @Autowired
    private XHStoredPresentRepository presentRepository;
    @Autowired
    private XHDeductionRecordRepository deductionPointRepository;
    @Autowired
    private XHRewardRecordRepository rewardRecordRepository;
    @Autowired
    private XHPaymentOrderInfoRepository paymentOrderInfoRepository;
    @Autowired
    private XHRefundOrderInfoRepository refundPaymentOrderRepository;
    @Autowired
    private XHStoredOrderRewardInfoRepository orderRewardInfoRepository;
    @Autowired
    private XHOrderRewardSendTaskRepository rewardSendTaskRepository;
    @Autowired
    private ThreadPoolExecutor threadPoolExecutor;
    @Autowired
    private XHStoredPresentStatisticsRepository statisticsRepository;

    //region common

    public MemberInfoModelRes getCrmMemberInfo(BaseUserIdRequest request){
        var userCModel= getCurrUser(request);
//        var userCard = getMallcard(request);
        if(userCModel != null){
            var res = trdApiClient.QueryUser(new QueryMemberParam() {{
                setMallID(request.getMallID());
                setQueryType(0);
                setQuery(userCModel.getMobile());
            }});
            if(res.getCode()!=1){
                throw  new BizException(res.getCode(),res.getMessage());
            }
            //线下卡信息
            var memberInfo = res.getData();
            var info = new MemberInfoModelRes();
            info.setUid(userCModel.getID());
            info.setCardNo(memberInfo.CardNo);
            info.setDisplayCardNo(memberInfo.DisplayCardNo);
            info.setVipGrade(memberInfo.VipGrade);
            info.setVipGradeName(memberInfo.VipGradeName);
            info.setUserName(userCModel.getUserName());
            info.setMobile(userCModel.getMobile());
            info.setGender(userCModel.Gender_New);
            info.setBonus(memberInfo.Bonus);
//            if(userCard != null){
//                info.setCardLevel(userCard.getCardLevel());
//                info.setCardTypeID(userCard.getCardTypeID());
//            }
            return info;
        }
        throw  new BizException(0, "查询会员信息异常");

    }

    //endregion

    //region API

    //region 提货卡 信息

    /**
     * 查询我的提货卡信息
     */
    public GetMyStoredCardResponse getMyStoredCard(BaseUserIdRequest request) {
        GetMyStoredCardResponse response = new GetMyStoredCardResponse();

        var cardConfig = configRepository.queryOneByMallId(request.getMallID());
        if(cardConfig != null){
            response.setAgreementDescription(cardConfig.getAgreementDescription());
            if(!CollectionUtils.isEmpty(cardConfig.getOpenCardImageList())){
                response.setOpenCardImageList(ModelConverterUtil.toVos(cardConfig.getOpenCardImageList(), TopImageModel.class));
                if(!CollectionUtils.isEmpty(response.getOpenCardImageList())){
                    response.setOpenCardTopImage(response.getOpenCardImageList().stream().findFirst().orElse(null));
                    response.getOpenCardImageList().remove(0);
                }
            }
            if(!CollectionUtils.isEmpty(cardConfig.getRechargeAdImageList())){
                response.setRechargeAdImageList(ModelConverterUtil.toVos(cardConfig.getRechargeAdImageList(), TopImageModel.class));
            }
        }
        //没 用户 没开卡
        response.setActivate(false);

        if(request.getUserId() > 0){
            var userCModel= getCurrUser(request);
            if(userCModel != null){
                response.setUserName(userCModel.getUserName());
                response.setNickName(userCModel.getNickName());
                response.setAvatar(userCModel.getAvatar());

                //查 用户 开COCO卡记录
                var cocoUser = userRepository.queryOne(Criteria.where("UserID").is(request.getUserId()));
                if(cocoUser != null){
                    response.setActivate(true);
                    response.setShowBalance(cocoUser.getShowBalance());
                }

                //查 CRM COCO卡、查余额
                QryBindCardListPara qryBindCardListPara = new QryBindCardListPara(){{
                    setLoginId(userCModel.getMobile());
                    setLoginIdType("mobile");
                    setReChannel("WeChat");
                    setCpType("CARD");
                    setIsPager("N");
//                    setPageNo("1");
//                    setPageSize("10");
//                    setExpired("N");//针对红包，查卡 无效
                    setInvalidCard("N");
                }};

                var qryCardRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                    setMallID(request.getMallID());
                    setMethod("QryBindCardList");
                    setArgs(new ArrayList<>() {{
                        add(JSON.toJSONString(qryBindCardListPara));
                    }});
                }});

                if(qryCardRes.getCode() == 1 && qryCardRes.getData() != null){
                    var cardRes = qryCardRes.getFormatData(QryBindCardListRes.class);
                    if(cardRes != null){
                        if(cardRes.getTotalAmount() != null){
                            response.setTotalAmount(cardRes.getTotalAmount());
                        }
                        if(!CollectionUtils.isEmpty(cardRes.getCardExtInfo())){
                            var cardLevel = cardRes.getCardExtInfo().stream().filter(x-> x.getCardLever().equals("P")).findFirst().orElse(null);
                            if(cardLevel != null){
                                response.setActivate(true);
                                if(cocoUser == null){
                                    //绑定 User
                                    XHStoredUser entity = XHStoredUser.CreateEntity(XHStoredUser.class);
                                    copyProperties(request, entity);
                                    entity.setUserType(2);
                                    entity.setMallid(request.getMallID());
                                    entity.setUserID(request.getUserId());
                                    entity.setMobile(userCModel.getMobile());
                                    userRepository.saveEntity(entity);
                                }
                            }
                        }
                    }
                }
            }
        }
        return response;
    }

    /**
     *获取 提货卡列表
     */
    public GetStoredCardListResponse getStoredCardList(BasePageRequest request) {

        var result = new GetStoredCardListResponse();

        var cocoList = valueCardRepository.qryShoppingCardList(request, 1);
        var shoppingList = valueCardRepository.qryShoppingCardList(request, 2);

        result.setShoppingCardList(shoppingList.getData());
        result.setCocoList(cocoList.getData());

        return result;
    }

    /**
     *获取 提货卡列表
     */
    public List<GetShoppingCardModel> getStoredCardListV2(GetStoredCardListRequest request) {

        var cardModelList = valueCardRepository.qryShoppingCardListV2(request);
        return cardModelList;
    }

    /**
     * 开卡
     */
    public Boolean activateStoredValueCard(BaseUserIdRequest request) {
        var userCModel= getCurrUser(request, true);

        RegisterByLoginIdTypePara registerPara = new RegisterByLoginIdTypePara(){{
            setLoginId(userCModel.getMobile());
            setLoginIdType("mobile");
            setReChannel("WeChat");
            setDefaultCardType("P");
        }};
        var registerRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("RegisterByLoginIdType");
            setArgs(new ArrayList<>() {{
                add(JSON.toJSONString(registerPara));
            }});
        }});

        if (registerRes.getCode() != 1 || registerRes.getData() == null){

            throw new BizException(0, registerRes.getMessage());

        }
        var cocoUser = userRepository.queryOne(Criteria.where("UserID").is(request.getUserId()));
        if(cocoUser == null){
            XHStoredUser entity = XHStoredUser.CreateEntity(XHStoredUser.class);
            copyProperties(request, entity);
            entity.setUserType(1);
            entity.setMallid(request.getMallID());
            entity.setUserID(request.getUserId());
//            entity.setMobile(userCModel.getMobile());
            userRepository.saveEntity(entity);
        }
        return true;
    }


    //endregion 提货卡 信息

    //region 卡包 信息

    /**
     * 查询 待领取
     */
    public GetTopCarouselAndReceiveResponse getTopCarouselAndReceiveList(BaseUserIdRequest request) {

        var response = new GetTopCarouselAndReceiveResponse();
        var cardConfig = configRepository.queryOneByMallId(request.getMallID());
        if(cardConfig != null){
            response.setTopCarouselConfig(cardConfig.getTopCarouselConfig());
            response.setTransferValidity(cardConfig.getTransferValidity());
        }
        if(request.getUserId() > 0){
            var userCModel= getCurrUser(request);
            //查 待领取卡
            GetPresentTxnPara presentTxnPara = new GetPresentTxnPara(){{
                setLoginId(userCModel.getMobile());
                setLoginIdType("mobile");
                setReChannel("WeChat");
                setPresentType("2");
                setStatus("W");
            }};
            var presentTxnRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("GetPresentTxn");
                setArgs(new ArrayList<>() {{
                    add(JSON.toJSONString(presentTxnPara));
                }});
            }});

            if(presentTxnRes.getCode() == 1 && presentTxnRes.getData() != null){
                var cardRes = presentTxnRes.getFormatDataList(GetPresentTxnRes.class);
                if(!CollectionUtils.isEmpty(cardRes)){
                    var list = ModelConverterUtil.toVos(cardRes, GetTopCarouselAndReceiveResponse.PresentReceiveCardInfo.class);
                    response.setInfoList(list);
                }
            }

            if(!CollectionUtils.isEmpty(response.getInfoList())){
                List<String> cardIDList = response.getInfoList().stream().map(GetTopCarouselAndReceiveResponse.PresentReceiveCardInfo::getCardNo).collect(Collectors.toList());
                if(!CollectionUtils.isEmpty(cardIDList)){
//                    Criteria cardCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("RecMobile").is(userCModel.getMobile()).and("StoreCardNo").in(cardIDList).and("Status").is(0);
                    Criteria cardCriteria = Criteria.where("RecMobile").is(userCModel.getMobile()).and("StoreCardNo").in(cardIDList).and("Status").is(0);
                    var presentRecordList = presentRepository.query(cardCriteria);
                    if(!CollectionUtils.isEmpty(presentRecordList)){
                        for (var res : response.getInfoList()) {
                            var record = presentRecordList.stream().filter(x -> x.getStoreCardNo().equals(res.getCardNo())).findFirst().orElse(null);
                            if(record != null){
                                res.setCardName(record.getCardName());
                                res.setDisplayAmount(record.getDisplayAmount());
                                res.setOperName(record.getUserName());
                                res.setRecName(record.getRecUserName());
                                res.setTransferEndTime(record.getTransferEndTime());
                                res.setTransferValidity(record.getTransferValidity());
                                res.setRecordNo(record.getRecordNo());
                                res.setUpdateTime(record.getUpdateTime());
                                res.setPresentStatus(record.getStatus());
                            }
                        }
                    }
                }
            }

        }
        return response;
    }

    /**
     * 我的卡包
     */
    public GetMyCardBagResponse getMyCardBag(GetMyCardListRequest request) {

        var response = new GetMyCardBagResponse();
        request.setUserId(LoginUtil.getUserId());

        var userCModel= getCurrUser(new BaseUserIdRequest(){{
            setMallID(request.getMallID());
            setUserId(request.getUserId());
        }}, true);
        if(request.getCardStatus() != null){
            if(request.getCardStatus() == 1){
                //查 CRM COCO卡、查余额
                QryBindCardListPara qryBindCardListPara = new QryBindCardListPara(){{
                    setLoginId(userCModel.getMobile());
                    setLoginIdType("mobile");
                    setReChannel("WeChat");
                    setCpType("CARD");
                    setIsPager("N");
                    setInvalidCard("N");
                }};

                var qryCardRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                    setMallID(request.getMallID());
                    setMethod("QryBindCardList");
                    setArgs(new ArrayList<>() {{
                        add(JSON.toJSONString(qryBindCardListPara));
                    }});
                }});

                if (qryCardRes.getCode() != 1 || qryCardRes.getData() == null){
                    throw new BizException(0, qryCardRes.getMessage());
                }

                var cardRes = qryCardRes.getFormatData(QryBindCardListRes.class);
                if(cardRes != null ){
                    if(cardRes.getTotalAmount() != null){
                        response.setTotalAmount(cardRes.getTotalAmount());
                    }
                    response.setCardExtInfo(ModelConverterUtil.toVos(cardRes.getCardExtInfo(), GetMyCardBagResponse.StoredCardModel.class));
                }



            }else if(request.getCardStatus() == 2){
                //查 转赠中
                GetPresentTxnPara presentTxnPara = new GetPresentTxnPara(){{
                    setLoginId(userCModel.getMobile());
                    setLoginIdType("mobile");
                    setReChannel("WeChat");
                    setPresentType("1");
                    setStatus("W");
                }};
                var presentTxnRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                    setMallID(request.getMallID());
                    setMethod("GetPresentTxn");
                    setArgs(new ArrayList<>() {{
                        add(JSON.toJSONString(presentTxnPara));
                    }});
                }});

                if (presentTxnRes.getCode() != 1 || presentTxnRes.getData() == null){
                    throw new BizException(0, presentTxnRes.getMessage());
                }

                var cardRes = presentTxnRes.getFormatDataList(GetPresentTxnRes.class);

                if(!CollectionUtils.isEmpty(cardRes)){
                    response.setTotalAmount(null);
                    List<GetMyCardBagResponse.StoredCardModel> cardModelList = cardRes.stream()
                            .map(cardInfo -> {
                                GetMyCardBagResponse.StoredCardModel cardModel = new GetMyCardBagResponse.StoredCardModel();
                                cardModel.setCardNo(cardInfo.getCardNo());
                                cardModel.setCardName(cardInfo.getCardName());
                                cardModel.setTypeString("转赠中");
                                try{
                                    if(StringUtils.isNotEmpty(cardInfo.getOpeBalance())){
                                        double balanceYuan = Integer.parseInt(cardInfo.getOpeBalance()) / 100.0;
                                        DecimalFormat df = new DecimalFormat("#.##");//最多保留两位小数，如果没有小数则不保留
                                        String yuanStr = df.format(balanceYuan);
                                        cardModel.setCardBalance(yuanStr);
                                    }
                                }catch (Exception ex){

                                }
                                return cardModel;
                            })
                            .collect(Collectors.toList());

                    response.setCardExtInfo(cardModelList);
                }

            }else if(request.getCardStatus() == 3){

                response.setCardExtInfo(new ArrayList<>());

                //查 失效卡
                QryBindCardListPara qryBindCardListPara = new QryBindCardListPara(){{
                    setLoginId(userCModel.getMobile());
                    setLoginIdType("mobile");
                    setReChannel("WeChat");
                    setCpType("CARD");
                    setIsPager("N");
                    setInvalidCard("Y");
                }};

                var qryCardRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                    setMallID(request.getMallID());
                    setMethod("QryBindCardList");
                    setArgs(new ArrayList<>() {{
                        add(JSON.toJSONString(qryBindCardListPara));
                    }});
                }});

                if (qryCardRes.getCode() == 1 && qryCardRes.getData() != null){

                    var cardRes = qryCardRes.getFormatData(QryBindCardListRes.class);
                    if(cardRes != null ){
                        var cardList = ModelConverterUtil.toVos(cardRes.getCardExtInfo(), GetMyCardBagResponse.StoredCardModel.class);
                        if(!CollectionUtils.isEmpty(cardList)){
                            response.getCardExtInfo().addAll(cardList);
                        }
                    }
                }

                //查 转赠成功
                GetPresentTxnPara presentTxnPara = new GetPresentTxnPara(){{
                    setLoginId(userCModel.getMobile());
                    setLoginIdType("mobile");
                    setReChannel("WeChat");
                    setPresentType("1");
                    setStatus("Y");
                }};
                var presentTxnRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                    setMallID(request.getMallID());
                    setMethod("GetPresentTxn");
                    setArgs(new ArrayList<>() {{
                        add(JSON.toJSONString(presentTxnPara));
                    }});
                }});

                if(presentTxnRes.getCode() == 1 && presentTxnRes.getData() != null){
                    var cardRes = presentTxnRes.getFormatDataList(GetPresentTxnRes.class);
                    if(!CollectionUtils.isEmpty(cardRes)){
                        List<GetMyCardBagResponse.StoredCardModel> cardModelList = cardRes.stream()
                                .map(cardInfo -> {
                                    GetMyCardBagResponse.StoredCardModel cardModel = new GetMyCardBagResponse.StoredCardModel();
                                    cardModel.setCardNo(cardInfo.getCardNo());
                                    cardModel.setCardName(cardInfo.getCardName());
                                    cardModel.setTypeString("对方已领取");
                                    try{
                                        if(StringUtils.isNotEmpty(cardInfo.getOpeBalance())){
                                            double balanceYuan = Integer.parseInt(cardInfo.getOpeBalance()) / 100.0;
                                            DecimalFormat df = new DecimalFormat("#.##");
                                            String yuanStr = df.format(balanceYuan);
                                            cardModel.setCardBalance(yuanStr);
                                        }
                                    }catch (Exception ex){

                                    }
                                    return cardModel;
                                })
                                .collect(Collectors.toList());
                        if(!CollectionUtils.isEmpty(cardModelList)){
                            response.getCardExtInfo().addAll(cardModelList);
                        }
                    }
                }

            }
        }


        if(!CollectionUtils.isEmpty(response.getCardExtInfo())){
            List<String> binIDList = new ArrayList<>();
            for (var item : response.getCardExtInfo()) {
                if(StringUtils.isNotEmpty(item.getCardNo()) && (StringUtils.isEmpty(item.getCardLever()) || !item.getCardLever().equals("P"))){
                    if(item.getCardNo().length() > 11){
                        item.setHasPresent(true);//默认可转赠
                        var binID = item.getCardNo().substring(0, 11);
                        binIDList.add(binID);
                        item.setCardBin(binID);
                    }
                }
            }

            if(!CollectionUtils.isEmpty(binIDList)){
                Criteria cardCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ProductBinID").in(binIDList);
                var cardInfoList = valueCardRepository.query(cardCriteria);
                if(!CollectionUtils.isEmpty(cardInfoList)){
                    for (var res : response.getCardExtInfo()) {
                        var cardInfo = cardInfoList.stream().filter(x -> x.getProductBinID().equals(res.getCardBin())).findFirst().orElse(null);
                        if(cardInfo != null){
                            res.setCardName(cardInfo.getCardName());
                            res.setCardActivityID(cardInfo.getId());
                            res.setCardImage(cardInfo.getCardImage());
                            res.setCardDetailImage(cardInfo.getCardDetailImage());
                            res.setTagName(cardInfo.getTagName());
                            res.setStartingQuantity(cardInfo.getStartingQuantity());
                        }
                    }
                }
            }
        }

        return response;
    }

    /**
     * 我的卡
     */
    public GetMyCardResponse getMyCard(BaseUserIdRequest request) {

        var response = new GetMyCardResponse();
        var userCModel= getCurrUser(request, true);
        //查 CRM COCO卡、查余额
        QryBindCardListPara qryBindCardListPara = new QryBindCardListPara(){{
            setLoginId(userCModel.getMobile());
            setLoginIdType("mobile");
            setReChannel("WeChat");
            setCpType("CARD");
            setIsPager("N");
            setInvalidCard("N");
        }};
        var qryCardRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("QryBindCardList");
            setArgs(new ArrayList<>() {{
                add(JSON.toJSONString(qryBindCardListPara));
            }});
        }});
        var cardRes = qryCardRes.getFormatData(QryBindCardListRes.class);
        if(cardRes != null ){
            response.setActivate(false);
            if(cardRes.getTotalAmount() != null){
                response.setTotalAmount(cardRes.getTotalAmount());
            }
            if(!CollectionUtils.isEmpty(cardRes.getCardExtInfo())){
                response.setCount(cardRes.getCardExtInfo().stream().count());
                var cocoUser = userRepository.queryOne(Criteria.where("UserID").is(request.getUserId()));
                var cardLevel = cardRes.getCardExtInfo().stream().filter(x-> x.getCardLever().equals("P")).findFirst().orElse(null);
                if(cardLevel != null){
                    response.setActivate(true);
                    if(cocoUser == null){
                        XHStoredUser entity = XHStoredUser.CreateEntity(XHStoredUser.class);
                        copyProperties(request, entity);
                        entity.setUserType(2);
                        entity.setMallid(request.getMallID());
                        entity.setUserID(request.getUserId());
//                        entity.setMobile(userCModel.getMobile());
                        userRepository.saveEntity(entity);
                    }
                }
            }
            return response;
        }
        throw new BizException(0, "未查到数据");
    }

    /**
     * 查询转赠中接口
     */
    public List<GetTopCarouselAndReceiveResponse.PresentReceiveCardInfo> getPresentList(BaseUserIdRequest request) {

        var userCModel= getCurrUser(request);

        //查 转赠中
        GetPresentTxnPara presentTxnPara = new GetPresentTxnPara(){{
            setLoginId(userCModel.getMobile());
            setLoginIdType("mobile");
            setReChannel("WeChat");
            setPresentType("1");
            setStatus("W");
        }};
        var presentTxnRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetPresentTxn");
            setArgs(new ArrayList<>() {{
                add(JSON.toJSONString(presentTxnPara));
            }});
        }});

        if(presentTxnRes.getCode() == 1 && presentTxnRes.getData() != null){
            var cardRes = presentTxnRes.getFormatDataList(GetPresentTxnRes.class);
            if(!CollectionUtils.isEmpty(cardRes)){
                var presentList = ModelConverterUtil.toVos(cardRes, GetTopCarouselAndReceiveResponse.PresentReceiveCardInfo.class);
                return presentList;
            }
        }
        throw new BizException(0, "未查到数据");

    }

    /**
     * 查 储值卡 详情
     */
    public GetStoredCardDetailResponse getStoredCardDetail(GetStoredCardDetailRequest request) {
        var response = new GetStoredCardDetailResponse();
        if(request.getMallID() <= 0){
            throw new BizException(0, "参数错误");
        }

        if(StringUtils.isNotEmpty(request.getCardLever())){
            if(request.getCardLever().equals("P")){
                var userCModel= getCurrUser(new BaseUserIdRequest(){{
                    setMallID(request.getMallID());
                    setUserId(request.getUserId());
                }}, true);

                response.setTotalAmount(request.getCardBalance());
                response.setCardNo(request.getCardNo());

                //查 CRM COCO卡、查余额
                QryBindCardListPara qryBindCardListPara = new QryBindCardListPara(){{
                    setLoginId(userCModel.getMobile());
                    setLoginIdType("mobile");
                    setReChannel("WeChat");
                    setCpType("CARD");
                    setIsPager("N");
                    setInvalidCard("N");
                }};

                var qryCardRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                    setMallID(request.getMallID());
                    setMethod("QryBindCardList");
                    setArgs(new ArrayList<>() {{
                        add(JSON.toJSONString(qryBindCardListPara));
                    }});
                }});

                if (qryCardRes.getCode() == 1 && qryCardRes.getData() != null){

                    var cardRes = qryCardRes.getFormatData(QryBindCardListRes.class);
                    //给订单卡信息，补充 储值卡卡号
                    if(cardRes != null ){
                        var pCard = cardRes.getCardExtInfo().stream().filter(x -> x.getCardLever().equals("P")).findFirst().orElse(null);
                        if(pCard != null){
                            response.setTotalAmount(pCard.getCardBalance());
                            response.setCardNo(pCard.getCardNo());
                        }
                    }
                }

                XHStoredConfig dbConfig = configRepository.queryOneByMallId(request.getMallID());
                if(dbConfig != null){
                    if(!CollectionUtils.isEmpty(dbConfig.getShopInfoList())){
                        response.setShopInfoList(ModelConverterUtil.toVos(dbConfig.getShopInfoList(), ShopInfoV3Dto.class));
                    }
                    response.setCardName(request.getCardName());
                    response.setServiceTel(dbConfig.getServiceTel());
                    response.setUsageRules(dbConfig.getUsageRules());
                    response.setBottomTip(dbConfig.getBottomTip());
                    response.setCardType(0);//主卡
                    return response;
                }
            }else if(request.getCardLever().equals("S")){
                if(StringUtils.isNotEmpty(request.getCardNo())){
                    if(request.getCardNo().length() > 11){
                        var binID = request.getCardNo().substring(0, 11);
                        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ProductBinID").is(binID);
                        var cardInfo = valueCardRepository.queryOne(criteria);
                        if(cardInfo != null){
                            response = ModelConverterUtil.toVo(cardInfo, GetStoredCardDetailResponse.class);
                            response.setCardActivityID(String.valueOf(cardInfo.getId()));
                            response.setCardName(request.getCardName());
                            response.setTotalAmount(request.getCardBalance());
                            response.setCardNo(request.getCardNo());

                            if(cardInfo.getCardType() == 1){
                                response.setShopInfoList(new ArrayList<>());
                                XHStoredConfig dbConfig = configRepository.queryOneByMallId(request.getMallID());
                                if(dbConfig != null){
                                    if(!CollectionUtils.isEmpty(dbConfig.getShopInfoList())){
                                        response.setShopInfoList(ModelConverterUtil.toVos(dbConfig.getShopInfoList(), ShopInfoV3Dto.class));
                                    }
                                }
                            }

                            if(StringUtils.isNotEmpty(request.getCardBalance()) && cardInfo.getDisplayAmount() != null){
                                var balance = new BigDecimal(request.getCardBalance());
                                if(balance.compareTo(BigDecimal.ZERO) > 0 && balance.compareTo(cardInfo.getDisplayAmount()) == 0){
                                    response.setHasPresent(true);
                                }
                            }
                            return response;
                        }
                    }
                }
            }

        }else{
            //卡列表进详情
            if(request.getCardActivityID() > 0 ){
                Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getCardActivityID());
                XHStoredValueCard dbCard = valueCardRepository.queryOne(criteria);
                if(dbCard != null){
                    response = ModelConverterUtil.toVo(dbCard, GetStoredCardDetailResponse.class);
                    response.setCardActivityID(String.valueOf(dbCard.getId()));
                    response.setCount(0);
                    int salesCount = dbCard.getSalesCount() != null ? dbCard.getSalesCount().intValue() : 0;
                    int storeCount = dbCard.getStoreCount() != null ? dbCard.getStoreCount().intValue() : 0;
                    int startingQuantity = dbCard.getStartingQuantity() != null ? dbCard.getStartingQuantity().intValue() :0;
                    if(storeCount > salesCount){
                        response.setCount(storeCount - salesCount);
                    }
                    response.setSalesCount(salesCount + startingQuantity);
                    if(dbCard.getCardType() == 1){
                        response.setShopInfoList(new ArrayList<>());
                    }
                }

                XHStoredConfig dbConfig = configRepository.queryOneByMallId(request.getMallID());
                if(dbConfig != null){
                    response.setServiceTel(dbConfig.getServiceTel());
                    response.setBottomTip(dbConfig.getBottomTip());

                    if(dbCard != null && dbCard.getCardType() == 1){
                        if(!CollectionUtils.isEmpty(dbConfig.getShopInfoList())){
                            response.setShopInfoList(ModelConverterUtil.toVos(dbConfig.getShopInfoList(), ShopInfoV3Dto.class));
                        }
                    }
                }

                return response;
            }
        }

        throw new BizException(0, "未查到数据");
    }

    /**
     * 确认购卡-详情
     */
    public GetPurchaseCardDetailResponse getPurchaseCardDetail(GetPurchaseCardDetailRequest request) {

        if(request.getCardActivityID() > 0 ){

            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getCardActivityID()).and("Status").is(1);
            XHStoredValueCard dbCard = valueCardRepository.queryOne(criteria);
            if(dbCard != null){
                GetPurchaseCardDetailResponse response = ModelConverterUtil.toVo(dbCard, GetPurchaseCardDetailResponse.class);
                response.setCardActivityID(String.valueOf(dbCard.getId()));
                response.setCount(0);
                int salesCount = dbCard.getSalesCount() != null ? dbCard.getSalesCount().intValue() : 0;
                int storeCount = dbCard.getStoreCount() != null ? dbCard.getStoreCount().intValue() : 0;
                int startingQuantity = dbCard.getStartingQuantity() != null ? dbCard.getStartingQuantity().intValue() :0;
                if(storeCount > salesCount){
                    response.setCount(storeCount - salesCount);
                }
                response.setSalesCount(salesCount + startingQuantity);

                return response;
            }
        }
        throw new BizException(0, "未查到数据");
    }


    /**
     * 购卡-充值配置
     */
    public GetPurchaseCardDeductionResponse getPurchaseCardDeductionConfig(GetPurchaseCardDeductionRequest request) {

        if(request.getCardActivityID() > 0 && request.getNum() > 0){
            //region 查询用户 可用积分
            var userCModel= getMallcard(request, true);
            //endregion

            //region 查询用户，可用券
            var giftCoupons = clientCoupon.getMyCouponList(new GetMyCouponListParam() {{
                MallID = request.getMallID();
                UserID = request.getUserId();
                SearchType = 2;//查询类别
                CouponTypeList = new ArrayList<>() {{
                    add(1);//代金券//券类别集合
                }};
                MinID = 0L;
                PageSize = 200;
                PlatformTypeList = new ArrayList<>() {{
                    add(1);//商场券
                }};
            }});
            //endregion


            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getCardActivityID());
            XHStoredValueCard dbCard = valueCardRepository.queryOne(criteria);
            if(dbCard != null){
                GetPurchaseCardDeductionResponse response = ModelConverterUtil.toVo(dbCard, GetPurchaseCardDeductionResponse.class);
                if(dbCard.isHasPointDeduction()){
                    response.setHasPointDeduction(false);
                    if(userCModel.getBonus() > 0){
                        //根据最大抵扣额度，计算DeductionList
                        if(dbCard.getDeductionMaxAmount() != null && dbCard.getDeductionMaxAmount().doubleValue() > 0){
                            BigDecimal deductionMaxAmount = dbCard.getDeductionMaxAmount().multiply(new BigDecimal(request.getNum())).setScale(2, RoundingMode.FLOOR);//保留两位
                            if(dbCard.getDeductionMaxAmount().compareTo(dbCard.getSalesAmount()) > 0){
                                deductionMaxAmount = dbCard.getSalesAmount().multiply(new BigDecimal(request.getNum())).setScale(2, RoundingMode.FLOOR);//保留两位
                            }

                            double e = deductionMaxAmount.divide(dbCard.getDeductionAmount()).setScale(2, RoundingMode.FLOOR).doubleValue();// Math.floor(deductionMaxAmount.doubleValue() / dbCard.getDeductionAmount().doubleValue());
                            response.setPointDeductionModelList(new ArrayList<>());
                            for (int t = 0; t < e; t++) {
                                var pointDeduction = new PointDeductionModelDto();
                                pointDeduction.setBonus(dbCard.getDeductionBonus().intValue() * (t + 1));
                                pointDeduction.setAmount(dbCard.getDeductionAmount().multiply(new BigDecimal(t + 1)).setScale(2, RoundingMode.FLOOR));
                                response.getPointDeductionModelList().add(pointDeduction);
                            }

                            BigDecimal orderAmount = dbCard.getSalesAmount().multiply(new BigDecimal(request.getNum())).setScale(2, RoundingMode.FLOOR);//保留两位

                            List<PointDeductionModelDto> maxBonusPoint = response.getPointDeductionModelList().stream()
                                    .filter(point -> point.getBonus() != null && point.getAmount() != null && point.getBonus().intValue() <= userCModel.getBonus() && point.getAmount().compareTo(orderAmount) <= 0).collect(Collectors.toList());

                            PointDeductionModelDto maxPoint = response.getPointDeductionModelList().stream()
                                    .filter(point -> point.getBonus() != null && point.getAmount() != null && point.getBonus().intValue() <= userCModel.getBonus() && point.getAmount().compareTo(orderAmount) >= 0).findFirst().orElse(null);

                            response.setPointDeductionModelList(new ArrayList<>());
                            if(!CollectionUtils.isEmpty(maxBonusPoint)){
                                response.setHasPointDeduction(true);
                                response.getPointDeductionModelList().addAll(maxBonusPoint);
                            }
                            if(maxPoint != null){
                                var nPoint = response.getPointDeductionModelList().stream().filter(x -> x.getAmount().compareTo(maxPoint.getAmount()) == 0).collect(Collectors.toList());
                                if(CollectionUtils.isEmpty(nPoint)){
                                    response.setHasPointDeduction(true);
                                    response.getPointDeductionModelList().add(maxPoint);
                                }
                            }
                        }
                    }
                }
                if(dbCard.isHasCouponDeduction()){
                    //支持券抵扣
                    response.setHasCouponDeduction(false);
                    if (giftCoupons.getCode() == 1 && giftCoupons.getData() != null) {
                        List<UserCouponInformationModel> nDeductionCouponList = new ArrayList<>();

                        for(var deductionCoupon : response.getDeductionCouponInfoList()){
                            var giftCouponList = giftCoupons.getData().stream().filter(x -> deductionCoupon.getRuleNo().equals(x.RuleNo)).collect(Collectors.toList());
                            if(!CollectionUtils.isEmpty(giftCouponList)){
                                for (var giftCoupon : giftCouponList) {
                                    UserCouponInformationModel configCoupon = new UserCouponInformationModel();
                                    BeanUtils.copyProperties(deductionCoupon, configCoupon);
                                    configCoupon.setvCode(giftCoupon.VCode);
                                    configCoupon.setReduceMoney(giftCoupon.ReduceMoney);
                                    configCoupon.setDeductible(giftCoupon.Deductible);
                                    if(giftCoupon.Deductible != null && giftCoupon.Deductible > 0){
                                        if(dbCard.getSalesAmount().compareTo(new BigDecimal(giftCoupon.Deductible)) >= 0){
                                            nDeductionCouponList.add(configCoupon);
                                        }
                                    }else{
                                        nDeductionCouponList.add(configCoupon);
                                    }
                                }
                            }
                        }
                        response.setDeductionCouponInfoList(new ArrayList<>());
                        if(!CollectionUtils.isEmpty(nDeductionCouponList)){
                            response.setHasCouponDeduction(true);
                            response.setDeductionCouponInfoList(nDeductionCouponList);
                        }
                    }
                }

                if(!response.isHasCouponDeduction()){
                    response.setDeductionCouponInfoList(new ArrayList<>());
                }
                if(!response.isHasPointDeduction()){
                    response.setPointDeductionModelList(new ArrayList<>());
                }

                return response;
            }
        }
        throw new BizException(0, "未查到数据");
    }


    /**
     * 查询主卡充值配置
     */
    public GetCardRechargeConfigResponse getCardRechargeConfig(BaseUserIdRequest request) {
        //先查询 主卡信息
        var response = new GetCardRechargeConfigResponse();

        if(request.getMallID() <= 0){
            throw new BizException(0, "参数错误");
        }

        //region 查询用户 可用积分
        var userCModel= getMallcard(request, true);
        //endregion

        //region 查询用户，可用券
        var giftCoupons = clientCoupon.getMyCouponList(new GetMyCouponListParam() {{
            MallID = request.getMallID();
            UserID = request.getUserId();
            SearchType = 2;//查询类别
            CouponTypeList = new ArrayList<>() {{
                add(1);//代金券//券类别集合
            }};
            MinID = 0L;
            PageSize = 200;
            PlatformTypeList = new ArrayList<>() {{
                add(1);//商场券
            }};
        }});
        //endregion

        //查询主卡充值配置
        XHStoredConfig dbConfig = configRepository.queryOneByMallId(request.getMallID());
        if(dbConfig != null){
            if(!CollectionUtils.isEmpty(dbConfig.getRechargeAmountConfig())){
                response.setRechargeAmountConfig(ModelConverterUtil.toVos(dbConfig.getRechargeAmountConfig(), GetCardRechargeConfigResponse.RechargeAmountModelDto.class));
                for (GetCardRechargeConfigResponse.RechargeAmountModelDto rechargeConfig : response.getRechargeAmountConfig()) {
                    if(rechargeConfig.isHasPointDeduction()){
                        rechargeConfig.setHasPointDeduction(false);
                        if(userCModel.getBonus() > 0){
                            List<PointDeductionModelDto> bonusPointList = rechargeConfig.getPointDeductionModelList().stream()
                                    .filter(point -> point.getBonus() != null && point.getAmount() != null && point.getBonus().intValue() <= userCModel.getBonus() && point.getAmount().compareTo(rechargeConfig.getSalesAmount()) <= 0)
                                    .collect(Collectors.toList());

                            PointDeductionModelDto maxPoint = rechargeConfig.getPointDeductionModelList().stream()
                                    .filter(point -> point.getBonus() != null && point.getAmount() != null && point.getBonus().intValue() <= userCModel.getBonus() && point.getAmount().compareTo(rechargeConfig.getSalesAmount()) >= 0).findFirst().orElse(null);

                            rechargeConfig.setPointDeductionModelList(new ArrayList<>());
                            if(!CollectionUtils.isEmpty(bonusPointList)){
                                rechargeConfig.setHasPointDeduction(true);
                                rechargeConfig.getPointDeductionModelList().addAll(bonusPointList);
                            }
                            if(maxPoint != null){
                                var nPoint = rechargeConfig.getPointDeductionModelList().stream().filter(x -> x.getAmount().compareTo(maxPoint.getAmount()) == 0).collect(Collectors.toList());
                                if(CollectionUtils.isEmpty(nPoint)){
                                    rechargeConfig.setHasPointDeduction(true);
                                    rechargeConfig.getPointDeductionModelList().add(maxPoint);
                                }
                            }
                        }
                    }
                    if(rechargeConfig.isHasCouponDeduction()){
                        //支持券抵扣
                        rechargeConfig.setHasCouponDeduction(false);
                        if (giftCoupons.getCode() == 1 && giftCoupons.getData() != null) {
                            List<UserCouponInformationModel> nDeductionCouponList = new ArrayList<>();

                            for(var deductionCoupon : rechargeConfig.getDeductionCouponInfoList()){
                                var giftCouponList = giftCoupons.getData().stream().filter(x -> deductionCoupon.getRuleNo().equals(x.RuleNo)).collect(Collectors.toList());
                                if(!CollectionUtils.isEmpty(giftCouponList)){
                                    for (var giftCoupon : giftCouponList) {
                                        UserCouponInformationModel configCoupon = new UserCouponInformationModel();
                                        BeanUtils.copyProperties(deductionCoupon, configCoupon);
                                        configCoupon.setvCode(giftCoupon.VCode);
                                        configCoupon.setReduceMoney(giftCoupon.ReduceMoney);
                                        configCoupon.setDeductible(giftCoupon.Deductible);
                                        if(giftCoupon.Deductible != null && giftCoupon.Deductible > 0){
                                            if(rechargeConfig.getSalesAmount().compareTo(new BigDecimal(giftCoupon.Deductible)) >= 0){
                                                nDeductionCouponList.add(configCoupon);
                                            }
                                        }else{
                                            nDeductionCouponList.add(configCoupon);
                                        }
                                    }
                                }
                            }

                            if(!CollectionUtils.isEmpty(nDeductionCouponList)){
                                rechargeConfig.setHasCouponDeduction(true);
                                rechargeConfig.setDeductionCouponInfoList(nDeductionCouponList);
                            }
                        }
                    }


                    if(!rechargeConfig.isHasCouponDeduction()){
                        rechargeConfig.setDeductionCouponInfoList(new ArrayList<>());
                    }
                    if(!rechargeConfig.isHasPointDeduction()){
                        rechargeConfig.setPointDeductionModelList(new ArrayList<>());
                    }
                }
            }
            response.setRechargeType(dbConfig.getRechargeType());
        }

        //查 CRM COCO卡、查余额
        QryBindCardListPara qryBindCardListPara = new QryBindCardListPara(){{
            setLoginId(userCModel.getMobile());
            setLoginIdType("mobile");
            setReChannel("WeChat");
            setCpType("CARD");
            setIsPager("Y");
            setPageNo("1");
            setPageSize("5");
            setInvalidCard("N");
        }};

        var qryCardRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("QryBindCardList");
            setArgs(new ArrayList<>() {{
                add(JSON.toJSONString(qryBindCardListPara));
            }});
        }});

        if (qryCardRes.getCode() == 1 && qryCardRes.getData() != null){
            var cardRes = qryCardRes.getFormatData(QryBindCardListRes.class);
            if(cardRes != null ){
                var pCard = cardRes.getCardExtInfo().stream().filter(x -> x.getCardLever().equals("P")).findFirst().orElse(null);
                if(pCard != null){
                    response.setTotalAmount(pCard.getCardBalance());
                    response.setCardNo(pCard.getCardNo());
                    response.setCardName(pCard.getCardName());
                }
            }
        }

        return response;
    }

    //endregion 卡包信息

    //region 购卡 信息

    /**
     * 提货卡记名登记
     */
    public String cardNameRegistration(CardNameRegistrationRequest request) {
        //登记完成，返回记录编号
        XHStoredNameRegistration entity = XHStoredNameRegistration.CreateEntity(XHStoredNameRegistration.class);
        copyProperties(request, entity);
        var itemNo = autoIncrementedStringRepository.getNextCode("R"+request.getMallID(), request.getMallID(), XHStoredNameRegistration.class.getName(),
                "RegistrationNo", "00000");
        entity.setRegistrationNo(itemNo);
        entity.setMallid(request.getMallID());
        entity.setUserID(request.getUserId());
        entity.setStoreCardNo(request.getCardNo());

        registrationRepository.saveEntity(entity);
        return itemNo;
    }

    /**
     * COCO主卡充值
     */
    public CreatePayOrderResponse cardRecharge(CardRechargeRequest request) {
        //主卡充值
        if(request.getPayAmount() == null || request.getSalesAmount() == null || request.getDisplayAmount() == null){
            throw new BizException(0, "参数异常");
        }
        //查询主卡充值配置
        XHStoredConfig dbConfig = configRepository.queryOneByMallId(request.getMallID());
        if(dbConfig == null){
            throw new BizException(0, "未查询到相关配置");
        }

        if(!CollectionUtils.isEmpty(dbConfig.getRechargeAmountConfig())){
            //校验 充值金额，是否为配置金额
            var amountConfig = dbConfig.getRechargeAmountConfig().stream().filter(x -> x.getDisplayAmount().compareTo(request.getDisplayAmount())==0 && x.getSalesAmount().compareTo(request.getSalesAmount())==0).findFirst().orElse(null);
            if(amountConfig == null){
                throw new BizException(0, "入参异常");
            }

            String redisKey = String.format("CZK_CardRecharge:%d_%d_%s_%s", request.getMallID(), request.getUserId(), request.getCardNo(), request.getCardName());
            if(!redisTemplate.getLock(redisKey, request.getUserId(), 5000L)){
                throw new BizException(0, "操作频繁，稍后再试");
            }

            try {
                //查询用户信息
                var userCard = getMallcard(request, true);
                Double pointDeductionAmount = 0D;
                Double couponDeductionAmount = 0D;
                DeductionPointRequest deductionPointRequest = new DeductionPointRequest(request.getMallID(),request.getUserId());
                DeductionCouponRequest deductionCouponRequest = new DeductionCouponRequest(request.getMallID(),request.getUserId());
                deductionCouponRequest.setCouponModels(new ArrayList<>());
                //是否可用积分抵扣
                if(amountConfig.isHasPointDeduction() && request.getUseBonus() != null && request.getUseBonus() > 0){
                    //抵扣积分，计算积分值多少
                    if(request.getUseBonus().intValue() > userCard.getBonus()){
                        throw new BizException(0, "抵扣积分值异常");
                    }
                    var pointConfig = amountConfig.getPointDeductionModelList().stream().filter(x -> x.getBonus() != null && x.getBonus().equals(request.getUseBonus())).findFirst().orElse(null);
                    if(pointConfig == null){
                        throw new BizException(0, "抵扣积分值异常");
                    }
                    //积分抵扣金额
                    if(pointConfig.getAmount() != null){
                        pointDeductionAmount = pointConfig.getAmount().doubleValue();
                        deductionPointRequest.setUseBonus(request.getUseBonus());
                    }
                }

                //是否可用券抵扣
                if(amountConfig.isHasCouponDeduction() && !CollectionUtils.isEmpty(request.getvCodeList())){

                    //根据券码 查询券信息
                    var deductionCoupons = clientCoupon.getMyCouponList(new GetMyCouponListParam() {{
                        MallID = request.getMallID();
                        UserID = request.getUserId();
                        VCodeList = request.getvCodeList();
                        MinID = 0L;
                        PageSize = request.getvCodeList().size();
                        PlatformTypeList = new ArrayList<>() {{
                            add(1);
                        }};
                    }});
                    if (deductionCoupons.getCode() == 1 && deductionCoupons.getData() != null) {

                        for (var deductionCoupon : deductionCoupons.getData()) {

                            if(deductionCoupon.Type == null || deductionCoupon.UseState == null || deductionCoupon.Type != 1 || deductionCoupon.UseState != 3){
                                throw new BizException(0, "券信息异常");
                            }

                            if(deductionCoupon.Deductible != null && deductionCoupon.Deductible > 0){
                                if(amountConfig.getSalesAmount().compareTo(new BigDecimal(deductionCoupon.Deductible)) < 0){
                                    throw new BizException(0, "券信息条件不符");
                                }
                            }
                            //券抵扣金额
                            if(deductionCoupon.ReduceMoney != null){
                                DeductionCouponRequest.DeductionCouponModel couponModel = new DeductionCouponRequest.DeductionCouponModel();
                                couponDeductionAmount += deductionCoupon.ReduceMoney; //减免金额【代金券专用】
                                couponModel.setName(deductionCoupon.Name);
                                couponModel.setRuleID(deductionCoupon.CouponID);
                                couponModel.setvCode(deductionCoupon.VCode);
                                couponModel.setRuleNo(deductionCoupon.RuleNo);

                                deductionCouponRequest.getCouponModels().add(couponModel);
                            }
                        }
                    } else {
                        throw new BizException(0, "未查到券信息");
                    }
                }

                //region 创建订单
                XHStoredOrder order = XHStoredOrder.CreateEntity(XHStoredOrder.class);
                var orderNo = autoIncrementedStringRepository.getNextCode("CZ"+request.getMallID(), request.getMallID(), "XHStoredOrder", "OrderNo", 0L, "0000000000");
                List<ConciseOperateLog> logs = new ArrayList<>();
                logs.add(new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), "用户创建充值订单"));
                order.setMallid(request.getMallID());
                order.setOrderNo(orderNo);
                order.setCardType(0);//主卡 充值
                order.setRechargePromotion(amountConfig.getDisplayAmount().subtract(amountConfig.getSalesAmount()));
                if(dbConfig.getRechargeType() != null && dbConfig.getRechargeType().intValue() == 2){
                    order.setCardType(3); // 交易类型 膨胀金//赠金
                    order.setRechargePromotion(amountConfig.getExpansionAmount());
                }
                order.setRegistrationNo(request.getRegistrationNo());
                order.setCardActivityTitle(dbConfig.getActivityTitle());//新增活动名称
                order.setCardName(request.getCardName());
                order.setUserID(userCard.getUID());
                order.setCardNo(userCard.getCardNo());
                order.setMobile(userCard.getMobile());
                order.setCardTitle(userCard.getCardTitle());
                order.setCardTypeID(userCard.getCardTypeID());
                order.setCardLevel(userCard.getCardLevel());
                order.setDisplayAmount(amountConfig.getDisplayAmount());
                order.setSalesAmount(amountConfig.getSalesAmount());
                order.setExpansionAmount(amountConfig.getExpansionAmount());
                order.setPayAmount(request.getPayAmount().setScale(2, RoundingMode.FLOOR));//保留两位 //实付金额
                order.setOrderStatus(PayStatusEnum.PAY_UNPAID.getCode());
                order.setOrderAmount(request.getSalesAmount());

                //计算实付金额 售价 抵扣金额
                double payAmount = request.getSalesAmount().doubleValue();
                if(pointDeductionAmount > 0 || couponDeductionAmount > 0){
                    order.setDeductionStatus(0);//创建订单，待抵扣
                    BigDecimal dAmount = new BigDecimal(pointDeductionAmount + couponDeductionAmount).setScale(2, RoundingMode.FLOOR);
                    order.setDeductionAmount(dAmount);
                    if (pointDeductionAmount > 0) {
                        if (couponDeductionAmount > 0) {
                            order.setType(3);
                        } else {
                            order.setType(1);
                        }
                    } else if (couponDeductionAmount > 0) {
                        order.setType(2);
                    }
                    payAmount = request.getSalesAmount().subtract(dAmount).doubleValue();
                }
                if(payAmount <= 0){
                    payAmount = 0D;
                    order.setDeductionAmount(request.getSalesAmount());
                }
                if(request.getPayAmount().doubleValue() != payAmount){
                    throw new BizException(0, "实付金额异常");
                }

                var cardInfo = new XHStoredOrder.CardInfoModel();
                cardInfo.setStoreCardNo(request.getCardNo());
                order.setCardInfoList(new ArrayList<>(){{
                    add(cardInfo);
                }});
                //endregion

                //region 现金支付

                //region 创建支付单
                if (order.getPayAmount().compareTo(BigDecimal.ZERO) == 0) {
                    if(order.getDeductionStatus() != null && order.getDeductionStatus() == 0){
                        order.setOrderStatus(PayStatusEnum.PAY_SUCCESS.getCode());
                        order.setPayTime(LocalDateTime.now());

                        logs.add(new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), "支付总金额为0，无需创建支付单"));
                        order.setLogs(logs);
                        order = orderRepository.saveEntity(order);

                        deductionPointRequest.setOrderID(order.getId());
                        deductionPointRequest.setOrderNo(orderNo);
                        deductionCouponRequest.setOrderID(order.getId());
                        deductionCouponRequest.setOrderNo(orderNo);

                        if(request.getUseBonus() != null && request.getUseBonus().doubleValue() > 0 && pointDeductionAmount > 0){
                            deductionPointRequest.setAmount(new BigDecimal(pointDeductionAmount).setScale(2, RoundingMode.FLOOR));
                            var deductionBonusRes =  deductionPoint(deductionPointRequest);
                            if(deductionBonusRes){
                                orderRepository.changeOrderDeductionStatus(order.getId(), 1);
                            }
                        }
                        if(!CollectionUtils.isEmpty(deductionCouponRequest.getCouponModels()) && couponDeductionAmount > 0){
                            deductionCouponRequest.setAmount(new BigDecimal(couponDeductionAmount).setScale(2, RoundingMode.FLOOR));
                            var deductionCouponRes = deductionCoupon(deductionCouponRequest, "充值");
                            if(deductionCouponRes){
                                orderRepository.changeOrderDeductionStatus(order.getId(), 1);
                            }
                        }

                        CardIdpvWithJvPara rechargeRequest = new CardIdpvWithJvPara();
                        if(!CollectionUtils.isEmpty(order.getCardInfoList())){
                            var cardInfoModel = order.getCardInfoList().stream().findFirst().orElse(null);
                            if(cardInfoModel != null){
                                rechargeRequest.setCardNo(cardInfoModel.getStoreCardNo());
                                rechargeRequest.setMobilePhone(order.getMobile());
                                rechargeRequest.setBillNo(order.getOrderNo());
                                rechargeRequest.setAmount(order.getDisplayAmount().toString());//
                                rechargeRequest.setBuyChannel("WEIXIN");
                                rechargeRequest.setSource("WECHATAPPLET");
                                rechargeRequest.setLoginId(order.getMobile());
                                rechargeRequest.setLoginIdType("mobile");

                                XHStoredOrder finalOrder = order;
                                var rechargeRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                                    setMallID(finalOrder.getMallid());
                                    setMethod("CardIdpvWithJv");
                                    setArgs(new ArrayList<>() {{
                                        add(JSON.toJSONString(rechargeRequest));
                                    }});
                                }});

                                XHStoredOrder order2 = order.CreateEntity();
                                if (rechargeRes.getCode() != 1 || rechargeRes.getData() == null) {

                                    //region 记录订单状态，改为后台手动退款
                                    ConciseOperateLog log = new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，充值失败:%s", rechargeRes.getMessage()));
                                    //endregion
                                    orderRepository.changeOrderStatus(order.getId(), 4, log);

                                }else{
                                    ConciseOperateLog log = new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，充值成功"));
                                    orderRepository.changeOrderStatus(order.getId(), 3, log);
                                }
                            }
                        }

                        return new CreatePayOrderResponse(order.getId(), orderNo, PayStatusEnum.PAY_SUCCESS.getCode(), order.getPayOrderID(), order.getPayAmount());

                    }else{
                        throw new BizException(0, "订单异常");
                    }
                }else{
                    logs.add(new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), "创建支付单"));
                    order.setLogs(logs);
                    order = orderRepository.saveEntity(order);

                    deductionPointRequest.setOrderID(order.getId());
                    deductionPointRequest.setOrderNo(orderNo);
                    deductionCouponRequest.setOrderID(order.getId());
                    deductionCouponRequest.setOrderNo(orderNo);

                    if(request.getUseBonus() != null && request.getUseBonus().doubleValue() > 0 && pointDeductionAmount > 0){
                        deductionPointRequest.setAmount(new BigDecimal(pointDeductionAmount).setScale(2, RoundingMode.FLOOR));
                        var deductionBonusRes =  deductionPoint(deductionPointRequest);
                        if(deductionBonusRes){
                            orderRepository.changeOrderDeductionStatus(order.getId(), 1);
                        }
                    }
                    if(!CollectionUtils.isEmpty(request.getvCodeList()) && couponDeductionAmount > 0){
                        deductionCouponRequest.setAmount(new BigDecimal(couponDeductionAmount).setScale(2, RoundingMode.FLOOR));
                        var deductionCouponRes = deductionCoupon(deductionCouponRequest, "充值");
                        if(deductionCouponRes){
                            orderRepository.changeOrderDeductionStatus(order.getId(), 1);
                        }
                    }

                    var payResult = clientPay
                            .createOrder(new PayOrderRequest(orderNo,
                                    order.getPayAmount(), order.getMallid(),
                                    String.format("提货卡充值-%s", request.getCardName()).concat(orderNo),
                                    order.getUserID(),
                                    15,
                                    36, //支付类型 需要创建 星河提货卡
                                    request.getCallbackUrl() + orderNo));
                    if (payResult.getCode() == 1) {
                        XHStoredOrder orderEntity = order.CreateEntity();
                        orderEntity.setLogs(order.getLogs());
                        orderEntity.setOrderStatus(PayStatusEnum.PAY_UNPAID.getCode());
                        orderEntity.setPayOrderID(payResult.getData().PayOrderId);
                        orderEntity.setPaymentPlatformTradeNo(payResult.getData().TransactionId);
                        orderEntity.getLogs().add(new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), "用户创建支付订单成功"));

                        order = orderRepository.saveEntity(orderEntity);

                    } else {
                        XHStoredOrder orderEntity = order.CreateEntity();
                        orderEntity.setLogs(order.getLogs());
                        orderEntity.setOrderStatus(PayStatusEnum.PAY_FAIL.getCode());
                        orderEntity.getLogs().add(new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), String.format("用户创建支付订单失败：%s", payResult.getMessage())));
                        order = orderRepository.saveEntity(orderEntity);

                        //region 回滚积分
                        deductionPointRevoke(request.getMallID(), order.getId());
                        //endregion

                        //region 撤销 券
                        deductionCouponRevoke(request.getMallID(), order.getId());
                        //endregion

                        throw new BizException(0, payResult.getMessage());
                    }
                }
                //endregion

                //endregion

                return new CreatePayOrderResponse(order.getId(), orderNo, PayStatusEnum.PAY_UNPAID.getCode(), order.getPayOrderID(), order.getPayAmount());


            }finally {
                redisTemplate.remove(redisKey);
            }

        }else{
            throw new BizException(0, "充值配置异常");
        }
    }

    //region 制卡
    private boolean productSale(XHStoredOrder order, PayNotifyRequest request, PayOrderStatus payData){
        //购卡
        ProductSalePara.OrderDetail detail = new ProductSalePara.OrderDetail();
        detail.setProductId(order.getCardProductID());
        detail.setNum(order.getNum().toString());
        detail.setAmount(order.getDisplayAmount().toString());
        detail.setPayAmount(order.getSalesAmount().toString());
        List<ProductSalePara.OrderDetail> details = new ArrayList<>();
        details.add(detail);
        BigDecimal totalAmount = order.getDisplayAmount().multiply(new BigDecimal(order.getNum())).setScale(2, RoundingMode.FLOOR);
        BigDecimal discountAmount = totalAmount.subtract(order.getPayAmount());
        ProductSalePara param = new ProductSalePara() {{
            setTotalAmount(totalAmount.toString());//保留两位
            setTotalPayAmount(order.getPayAmount().toString());
            setDiscountAmount(discountAmount.toString());
            setBillNo(order.getOrderNo());
            setCardNum(order.getNum().toString());
            setLoginId(order.getMobile());
            setLoginIdType("mobile");
            setOrderDetails(details);
        }};
        int intVal = 1000;
        int result = order.getDisplayAmount().compareTo(BigDecimal.valueOf(intVal));
        if(result > 0){
            ProductSalePara.AuthInfo authInfo = new ProductSalePara.AuthInfo();
            //查询登记信息
            XHStoredNameRegistration nameRegistration = registrationRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(order.getMallid()).and("RegistrationNo").is(order.getRegistrationNo()));
            if(nameRegistration != null){
                authInfo.setRealName(nameRegistration.getRegisteredName());
                authInfo.setMobilePhone(nameRegistration.getRegisteredMobile());
                param.setAuthInfo(authInfo);
            }
        }

        XHStoredOrder order2 = order.CreateEntity(true);
        List<ConciseOperateLog> logs = order.getLogs();
        if(payData != null){
            order2.setPaymentPlatformTradeNo(payData.TransactionId);
        }
        order2.setOrderStatus(PayStatusEnum.PAY_SUCCESS.getCode());
        if(request != null){
            DateTimeFormatter df = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
            order2.setPayTime(LocalDateTime.parse(request.getPaymentTime().replace("T", " ").replace("+08:00", ""), df));
            order2.setPayChannel(request.getPayChannel());
        }else{
            order2.setPayTime(LocalDateTime.now());
        }

        try {
            var productSaleRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                setMallID(order.getMallid());
                setMethod("ProductSale");
                setArgs(new ArrayList<>() {{
                    add(JSON.toJSONString(param));
                }});
            }});

            if (productSaleRes.getCode() != 1 || productSaleRes.getData() == null) {

                if(productSaleRes.getMessage().contains("第三方接口超时")){
                    //region 记录订单状态，改为处理中，待重试
                    logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，售卡超时失败:%s；订单处理中，待重试", productSaleRes.getMessage())));
                    order2.setOrderStatus(7); // 支付成功 制卡失败，处理中，待重试
                    //endregion
                    order2.setLogs(logs);
                    orderRepository.saveEntity(order2);

                    return true;
                }

                //region 记录订单状态，自动退款
                logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，制卡失败:%s", productSaleRes.getMessage())));
                order2.setOrderStatus(4); // 支付成功 制卡失败
                //endregion

                //制卡失败，自动退款

                var hasRevoke = autoRefund(order2, logs, "制卡");
                if(hasRevoke){
                    //region 回滚积分
                    deductionPointRevoke(order.getMallid(), order.getId());
                    //endregion

                    //region 撤销 券
                    deductionCouponRevoke(order.getMallid(), order.getId());
                    //endregion

                    //购卡订单失败 发消息
                    sendMessage(order);
                }

                return true;

            }else{
                var cardRes = productSaleRes.getFormatData(ProductSaleRes.class);
                if(cardRes != null && !CollectionUtils.isEmpty(cardRes.getCardTransInfoArray())){
                    if(cardRes.getBillNo().equals(order.getOrderNo())){
                        order2.setCardInfoList(new ArrayList<>());
                        for (var storeCard : cardRes.getCardTransInfoArray()) {
                            var sc = new XHStoredOrder.CardInfoModel();
                            sc.setStoreCardNo(storeCard.getCardNo());
                            order2.getCardInfoList().add(sc);
                        }
                        logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，售卡成功，更新提货卡卡号")));
                    }
                }else{
                    logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，售卡成功，未能获取提货卡卡号")));
                }
            }

        }catch (Exception exception){

            //region 记录订单状态，改为处理中，待重试
            logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，售卡失败:%s；订单处理中，待重试", exception.getMessage())));
            order2.setOrderStatus(7); // 支付成功 制卡异常，处理中，待重试
            //endregion

            order2.setLogs(logs);
            orderRepository.saveEntity(order2);

            return true;
        }


        order2.setLogs(logs);
        order2 = orderRepository.saveEntity(order2);

        //region 购卡奖励发放
        purchaseCardReward(order2);
        //endregion

        return true;
    }


    /**
     * 购卡奖励发放
     * @param order
     * @return
     */
    public boolean purchaseCardReward(XHStoredOrder order){

        //region 购卡成功 增加统计值
        if(order != null && order.getCardActivityID() > 0){

            int currentYear = order.getCreateTime().getYear();
            int currentMonth = order.getCreateTime().getMonthValue();
            // 1. 更新用户统计
            statisticsRepository.incrementUserCountStatistics(order.getMallid(), order.getUserID(), order.getCardActivityID(), currentYear, currentMonth, order.getNum());

        }
        //endregion

        var dbOrder = orderRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(order.getMallid()).and(DBConsts.ID).is(order.getId()), true);
//        var dbOrder = orderRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(order.getMallid()).and(DBConsts.ID).is(order.getId())
//                .and("OrderStatus").is(3).and("RewardStatus").is(0), true);

        if(dbOrder != null && dbOrder.getRewardStatus().equals(0)){
            //待发放奖励， 则添加一条 XHOrderRewardSendTask（奖励发放任务表）
            XHOrderRewardSendTask rewardSendTask = XHOrderRewardSendTask.CreateEntity(XHOrderRewardSendTask.class);
            rewardSendTask.setMallid(dbOrder.getMallid());
            rewardSendTask.setUserId(dbOrder.getUserID());
            rewardSendTask.setOrderId(dbOrder.getId());
            rewardSendTask.setTaskStatus(1);
            rewardSendTaskRepository.saveEntity(rewardSendTask);
        }

        //region 奖励发放迁移

//        if (dbOrder == null) {
//            throw new BizException(0, "符合状态的订单为空");
////            return false;
//        }
//        //已完成 且 待发放奖励订单
//        var dbConfig = valueCardRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(dbOrder.getMallid()).and(DBConsts.ID).is(dbOrder.getCardActivityID()));
//        if(dbConfig == null){
//            throw new BizException(0, "提货卡配置为空");
////            return false;
//        }
//        //设置 奖励发放中 状态
//        boolean changeStatus = orderRepository.changeRewardStatus(dbOrder.getId(), 10);
//        if(!changeStatus){
//            throw new BizException(0, "订单状态修改异常");
////            return false;
//        }
//
//        List<XHRewardRecord> rewardRecordList = new ArrayList<>();
//        //region 发积分
//        if(dbConfig.isHasRewardPoint() && dbConfig.getRewardBonus() != null && dbConfig.getRewardBonus() > 0){
//            //创建奖励记录
//            XHRewardRecord bonusRecord = XHRewardRecord.CreateEntity(XHRewardRecord.class);
//            var recordNo = autoIncrementedStringRepository.getNextCode("RB"+dbOrder.getMallid(), dbOrder.getMallid(), "XHRewardRecord", "RecordNo", 0L, "0000000000");
//            List<ConciseOperateLog> logs = new ArrayList<>();
//            logs.add(new ConciseOperateLog(order.getUserID(), "", LocalDateTime.now(), "用户购卡-奖励积分"));
//            bonusRecord.setMallid(order.getMallid());
//            bonusRecord.setUserID(order.getUserID());
//            bonusRecord.setOrderNo(dbOrder.getOrderNo());
//            bonusRecord.setOrderID(dbOrder.getId());
//            bonusRecord.setType(1);//奖励积分
//            bonusRecord.setRecordNo(recordNo);
//            bonusRecord.setCount(dbOrder.getNum());
//            bonusRecord.setBonus((long) (dbConfig.getRewardBonus() * dbOrder.getNum()));
//            //endregion
//
//            //region 奖励积分
//            ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
//            String reduceFeeMsg = "";
//
//            BonusPostRequest bonusPost = new BonusPostRequest();
//            bonusPost.setBonus(bonusRecord.getBonus());
//            bonusPost.setBonusAction(2000);
//            bonusPost.setBonusTime(LocalDateTime.now());
//            bonusPost.setCreatorID(dbOrder.getUserID());
//            bonusPost.setMallID(dbOrder.getMallid());
//            bonusPost.setReason("提货卡-奖励积分");
//            bonusPost.setUserID(dbOrder.getUserID());
//            bonusPost.setCost(0);
//            bonusPost.setPwd("");
//            bonusPost.setRefID(dbOrder.getMallid() + "_" + dbOrder.getUserID() + "_" + recordNo);
//
//            bonusRecord.setRefID(bonusPost.getRefID());
//
//            try {
//                var bonusResult = clientUser.ModifyVipBonus(bonusPost);
//                if (bonusResult.getCode() != 1) {
//                    reduceFeeStatus = ReduceFeeStatusEnum.Failed;
//                    reduceFeeMsg = bonusResult.getMessage();
//                }
//            } catch (Exception ex) {
//                reduceFeeStatus = ReduceFeeStatusEnum.Timeout;
//                reduceFeeMsg = ex.getMessage();
//            }
//            if (reduceFeeStatus == ReduceFeeStatusEnum.Failed || reduceFeeStatus == ReduceFeeStatusEnum.Timeout) {
//                //奖励积分失败
//                bonusRecord.setStatus(-1);
//                ConciseOperateLog log = new ConciseOperateLog(dbOrder.getUserID(), "", LocalDateTime.now(), "积分奖励失败".concat(reduceFeeMsg));
//                logs.add(log);
//            }else{
//                bonusRecord.setStatus(1);
//                ConciseOperateLog successLog = new ConciseOperateLog(dbOrder.getUserID(), "", LocalDateTime.now(), "积分奖励成功");
//                logs.add(successLog);
//            }
//
//            bonusRecord.setLogs(logs);
//            bonusRecord = rewardRecordRepository.saveEntity(bonusRecord);
//            rewardRecordList.add(bonusRecord);
//        }
//        //endregion
//
//        //region 发券 新增支持 发放多种券
//        if(dbConfig.isHasRewardCoupon() && (dbConfig.getRewardCouponInfo() != null || !CollectionUtils.isEmpty(dbConfig.getRewardCouponInfoList()))){
//            if(CollectionUtils.isEmpty(dbConfig.getRewardCouponInfoList())){
//                dbConfig.setRewardCouponInfoList(new ArrayList<>(){{
//                    add(dbConfig.getRewardCouponInfo());
//                }});
//            }
//            //region 发券
//            SendCouponStatusEnum sendCouponStatus = SendCouponStatusEnum.SENT_COUPON;
//            String sendCouponMsg = "";
//            List<String> vCodeList = new ArrayList<>();
//
//            var userCouponList = new ArrayList<SendCouponUserInfo>();
//
//            List<XHRewardRecord> couponRewardRecord = new ArrayList<>();
//
//            //region 发券
//            if(dbOrder.getNum() != null){
//                for (CouponInfoModel couponInfo : dbConfig.getRewardCouponInfoList()) {
//                    Integer sendCount = 1 * dbOrder.getNum();
//                    if(couponInfo.getSendCount() != null){
//                        sendCount = couponInfo.getSendCount() * dbOrder.getNum();
//                    }
//                    for (int i = 0; i < sendCount ; i++) {
//                        SendCouponUserInfo userCoupon = new SendCouponUserInfo();
//                        userCoupon.CardNo = dbOrder.getCardNo();
//                        userCoupon.Mobile = dbOrder.getMobile();
//                        userCoupon.PICMID = couponInfo.getPutID(); //券 投放ID
//                        userCoupon.UserID = dbOrder.getUserID();
//                        userCoupon.TraceID = dbOrder.getMallid() + "_" + dbOrder.getCardActivityID() + "_" +
//                                dbOrder.getId() + "_" + dbOrder.getUserID() + "_" + couponInfo.getPutID() + "_" + i;
//                        userCoupon.BussinessID = dbOrder.getMallid() + "_" + dbOrder.getCardActivityID() + "_" +
//                                dbOrder.getId() + "_" + dbOrder.getUserID() + "_" + couponInfo.getPutID() + "_" + i;
//                        userCouponList.add(userCoupon);
//
//                        //奖励券记录
//                        XHRewardRecord couponRecord = XHRewardRecord.CreateEntity(XHRewardRecord.class);
//                        var recordNo = autoIncrementedStringRepository.getNextCode("RC"+dbOrder.getMallid(), dbOrder.getMallid(), "XHRewardRecord", "RecordNo", 0L, "0000000000");
//                        List<ConciseOperateLog> logs = new ArrayList<>();
//                        logs.add(new ConciseOperateLog(order.getUserID(), "", LocalDateTime.now(), "用户购卡-奖励券"));
//                        couponRecord.setMallid(order.getMallid());
//                        couponRecord.setUserID(order.getUserID());
//                        couponRecord.setOrderNo(dbOrder.getOrderNo());
//                        couponRecord.setOrderID(dbOrder.getId());
//                        couponRecord.setType(2);//奖励券
//                        couponRecord.setRecordNo(recordNo);
//                        couponRecord.setCount(1);
//                        couponRecord.setRuleID(couponInfo.getRuleID());
//                        couponRecord.setName(couponInfo.getCouponName());
//                        couponRecord.setPutID(couponInfo.getPutID());
//                        couponRecord.setLogs(logs);
//                        couponRewardRecord.add(couponRecord);
//                    }
//                }
//            }
//            //endregion
//
//            List<SendCouponModel> sendCouponModels = new ArrayList<>();
//            SendCouponRequest sendCouponRequest =new SendCouponRequest();
//            sendCouponRequest.MallID= dbOrder.getMallid();
//            sendCouponRequest.ReceiveState=1;
//            sendCouponRequest.ChangeChannel=74;//提货卡 发券
//            sendCouponRequest.IsAllSuccess=true;
//            sendCouponRequest.ChangePlatform=11;
//            sendCouponRequest.UserList=userCouponList;
//            try {
//                var sendCoupon=clientCoupon.SendCoupon(sendCouponRequest);
//                if(sendCoupon.getCode()!=1) {
//                    sendCouponMsg = sendCoupon.getMessage();
//                }else if(sendCoupon.getData() == null)
//                {
//                    sendCouponMsg = "券返回参数异常".concat(JSONArray.toJSON(sendCoupon).toString());
//                }else{
//                    sendCouponModels.addAll(sendCoupon.getData());
//                }
//            }catch (Exception ex)
//            {
//                sendCouponMsg = ex.getMessage();
//            }
//            if(!CollectionUtils.isEmpty(couponRewardRecord)){
//                for(XHRewardRecord couponRecord : couponRewardRecord){
//                    var datum = sendCouponModels.stream().filter(x -> x.TraceID.equals(couponRecord.getRefID())).findFirst().get();
//                    if(datum != null){
//                        couponRecord.setvCode(datum.VCode);
//                        couponRecord.setStatus(1);
//                        if (datum.Code != 1) {
//                            couponRecord.setStatus(-1);
//                            couponRecord.getLogs().add(new ConciseOperateLog(order.getUserID(), "", LocalDateTime.now(), "奖励券发放失败".concat(datum.CodeMsg)));
//                        }else{
//                            couponRecord.getLogs().add(new ConciseOperateLog(order.getUserID(), "", LocalDateTime.now(), "奖励券发放成功"));
//                        }
//                    }else{
//                        couponRecord.setStatus(-1);
//                        couponRecord.getLogs().add(new ConciseOperateLog(order.getUserID(), "", LocalDateTime.now(), "奖励券发放失败".concat(sendCouponMsg)));
//                    }
//                }
//
//                rewardRecordRepository.saveEntities(couponRewardRecord, couponRewardRecord.size());
//
//                rewardRecordList.addAll(couponRewardRecord);
//            }
//
//        }
//        //endregion
//
//        //region 发卡
//        if(dbConfig.isHasRewardStoredCard() && dbConfig.getRewardCardInfo() != null) {
//
//            XHStoredValueCard dbCard = valueCardRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(dbConfig.getMallid()).and(DBConsts.ID).is(dbConfig.getRewardCardInfo().getCardActID()));
//            if(dbCard != null){
//
//                List<ProductSaleRes.CardTransInfo> cardTransInfoList = new ArrayList<>();
//                String sendCouponMsg = "";
//
//                ProductSalePara.OrderDetail detail = new ProductSalePara.OrderDetail();
//                detail.setProductId(dbCard.getCardProductID());
//                detail.setNum(dbOrder.getNum().toString());
//                detail.setAmount(dbCard.getDisplayAmount().toString());
//                detail.setPayAmount("0");
//                List<ProductSalePara.OrderDetail> details = new ArrayList<>();
//                details.add(detail);
//                ProductSalePara param = new ProductSalePara() {{
//                    setTotalAmount(dbCard.getDisplayAmount().multiply(new BigDecimal(order.getNum())).setScale(2, RoundingMode.FLOOR).toString());//保留两位
//                    setTotalPayAmount("0");
//                    setBillNo(dbOrder.getOrderNo().concat("_Reward"));
//                    setCardNum(dbOrder.getNum().toString());
//                    setLoginId(dbOrder.getMobile());
//                    setLoginIdType("mobile");
//                    setOrderDetails(details);
//                }};
//                int intVal = 1000;
//                int result = dbCard.getDisplayAmount().compareTo(BigDecimal.valueOf(intVal));
//                if (result > 0) {
//                    ProductSalePara.AuthInfo authInfo = new ProductSalePara.AuthInfo();
//                    XHStoredNameRegistration nameRegistration = registrationRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(order.getMallid()).and("RegistrationNo").is(order.getRegistrationNo()));
//                    if (nameRegistration != null) {
//                        authInfo.setRealName(nameRegistration.getRegisteredName());
//                        authInfo.setMobilePhone(nameRegistration.getRegisteredMobile());
//                        param.setAuthInfo(authInfo);
//                    }
//
//                }
//                var productSaleRes = trdApiClient.AnyMallCard(new AnyRequest() {{
//                    setMallID(order.getMallid());
//                    setMethod("ProductSale");
//                    setArgs(new ArrayList<>() {{
//                        add(JSON.toJSONString(param));
//                    }});
//                }});
//
//                if (productSaleRes.getCode() != 1 || productSaleRes.getData() == null) {
//                    sendCouponMsg = productSaleRes.getMessage();
//                } else {
//                    var cardRes = productSaleRes.getFormatData(ProductSaleRes.class);
//                    if (cardRes != null && !CollectionUtils.isEmpty(cardRes.getCardTransInfoArray())) {
//                        if (cardRes.getBillNo().equals(dbOrder.getOrderNo().concat("_Reward"))) {
//                            cardTransInfoList = cardRes.getCardTransInfoArray();
//                        }
//                    } else {
//                        sendCouponMsg = "支付成功，售卡成功，未能获取提货卡卡号";
//                    }
//                }
//
//            for (var i=0; i < dbOrder.getNum(); i++) {
//                //创建奖励记录
//                XHRewardRecord cardRecord = XHRewardRecord.CreateEntity(XHRewardRecord.class);
//                var recordNo = autoIncrementedStringRepository.getNextCode("RS"+dbOrder.getMallid(), dbOrder.getMallid(), "XHRewardRecord", "RecordNo", 0L, "0000000000");
//                List<ConciseOperateLog> logs = new ArrayList<>();
//                logs.add(new ConciseOperateLog(dbOrder.getUserID(), "", LocalDateTime.now(), "用户购卡-奖励提货卡"));
//                cardRecord.setMallid(dbOrder.getMallid());
//                cardRecord.setUserID(order.getUserID());
//                cardRecord.setOrderNo(dbOrder.getOrderNo());
//                cardRecord.setOrderID(dbOrder.getId());
//                cardRecord.setType(3);//奖励卡
//                cardRecord.setRecordNo(recordNo);
//                cardRecord.setCount(1);
//                    cardRecord.setCardActID(dbConfig.getRewardCardInfo().getCardActID());
//                    cardRecord.setCardActNo(dbConfig.getRewardCardInfo().getCardActNo());
//                    cardRecord.setCardProductID(dbConfig.getRewardCardInfo().getCardProductID());
//                    cardRecord.setProductBinID(dbConfig.getRewardCardInfo().getProductBinID());
//                    //endregion
//                    if(!CollectionUtils.isEmpty(cardTransInfoList) && cardTransInfoList.size() == dbOrder.getNum()){
//                        ProductSaleRes.CardTransInfo cardTransInfo = cardTransInfoList.get(i);
//                        cardRecord.setStoreCardNo(cardTransInfo.getCardNo());
//                        cardRecord.setStatus(1);
//                        logs.add(new ConciseOperateLog(order.getUserID(), "", LocalDateTime.now(), "奖励提货卡发放成功"));
//                    }else{
//                        cardRecord.setStatus(-1);
//                        logs.add(new ConciseOperateLog(order.getUserID(), "", LocalDateTime.now(), "奖励提货卡发放失败".concat(sendCouponMsg)));
//                    }
//                    cardRecord.setLogs(logs);
//                    cardRecord = rewardRecordRepository.saveEntity(cardRecord);
//
//                    rewardRecordList.add(cardRecord);
//                }
//
//            }
//
//        }
//
//        if(!CollectionUtils.isEmpty(rewardRecordList)){
//            var count = rewardRecordList.stream().filter(x -> x.getStatus() == 1).collect(Collectors.toList()).size();
//            XHStoredOrder entityOrder = dbOrder.CreateEntity();
//            if(count == rewardRecordList.stream().count()){
//                entityOrder.setRewardStatus(1);
//            }else if(count == 0){
//                entityOrder.setRewardStatus(3);
//            }else{
//                entityOrder.setRewardStatus(2);
//            }
//            orderRepository.saveEntity(entityOrder);
//        }

        //endregion

        return true;
    }

    //endregion

    //region 抵扣
    private boolean deductionPoint(DeductionPointRequest request){
        //region 创建 抵扣记录
        XHDeductionRecord record = XHDeductionRecord.CreateEntity(XHDeductionRecord.class);
        var recordNo = autoIncrementedStringRepository.getNextCode(""+request.getMallID(), request.getMallID(), "XHDeductionRecord", "RecordNo", 0L, "0000000000");
        List<ConciseOperateLog> logs = new ArrayList<>();
        logs.add(new ConciseOperateLog(request.getUserID(), "", LocalDateTime.now(), "用户充值-积分抵扣"));
        record.setMallid(request.getMallID());
        record.setOrderNo(request.getOrderNo());
        record.setOrderID(request.getOrderID());
        record.setUserID(request.getUserID());
        record.setType(1);
        record.setRecordNo(recordNo);
        record.setCount(1);
        record.setBonus(request.getUseBonus());
        record.setDeductionAmount(request.getAmount());
        //endregion

        //region 扣减积分
        ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
        String reduceFeeMsg = "";

        BonusPostRequest bonusPost = new BonusPostRequest();
        bonusPost.setBonus(-request.getUseBonus());
        bonusPost.setBonusAction(2000);
        bonusPost.setBonusTime(LocalDateTime.now());
        bonusPost.setCreatorID(request.getUserID());
        bonusPost.setMallID(request.getMallID());
        bonusPost.setReason("提货卡-积分抵扣");
        bonusPost.setUserID(request.getUserID());
        bonusPost.setCost(0);
        bonusPost.setPwd("");
        bonusPost.setRefID(request.getMallID() + "_" + request.getUserID() + "_" + recordNo);

        record.setRefID(bonusPost.getRefID());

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
            record.setStatus(-1);
            ConciseOperateLog log = new ConciseOperateLog(request.getUserID(), "", LocalDateTime.now(), "积分抵扣失败".concat(reduceFeeMsg));
            logs.add(log);
            record.setLogs(logs);
            deductionPointRepository.saveEntity(record);
            orderRepository.changeOrderStatus(request.getOrderID(), 2, log);

            throw new BizException(0, "积分抵扣失败");

        }
        //endregion
        record.setStatus(1);
        ConciseOperateLog successLog = new ConciseOperateLog(request.getUserID(), "", LocalDateTime.now(), "积分抵扣成功");
        logs.add(successLog);
        record.setLogs(logs);
        deductionPointRepository.saveEntity(record);
        //处理 order 表
        orderRepository.changeOrderStatus(request.getOrderID(), null, successLog);

        return true;
    }

    private boolean deductionCoupon(DeductionCouponRequest request, String des){
        //region 创建 抵扣记录
        XHDeductionRecord record = XHDeductionRecord.CreateEntity(XHDeductionRecord.class);
        var recordNo = autoIncrementedStringRepository.getNextCode(""+request.getMallID(), request.getMallID(), "XHDeductionRecord", "RecordNo", 0L, "0000000000");
        List<ConciseOperateLog> logs = new ArrayList<>();
        logs.add(new ConciseOperateLog(request.getUserID(), "", LocalDateTime.now(), String.format("用户%s- 券抵扣", des)));
        record.setMallid(request.getMallID());
        record.setOrderNo(request.getOrderNo());
        record.setOrderID(request.getOrderID());
        record.setUserID(request.getUserID());
        record.setType(2);//券抵扣
        record.setRecordNo(recordNo);
        record.setCount(request.getCouponModels().size());
        record.setCouponModels(ModelConverterUtil.toVos(request.getCouponModels(), XHDeductionRecord.DeductionCouponModel.class));
        record.setDeductionAmount(request.getAmount());
        //endregion

        //region 核销券

        var mallNameRequest = new GetMallNameRequest();
        mallNameRequest.setMallID(request.getMallID());
        var mallName = customClient.GetMallName(mallNameRequest);
        if(mallName.getCode() != 1){
            record.setStatus(-1);
            ConciseOperateLog log = new ConciseOperateLog(request.getUserID(), "", LocalDateTime.now(), "获取商场名称，核销失败");
            logs.add(log);
            record.setLogs(logs);
            deductionPointRepository.saveEntity(record);
            //region 查询是否已使用积分，回滚积分
                deductionPointRevoke(request.getMallID(), request.getOrderID());
            //endregion
            orderRepository.changeStatus(request.getOrderID(), 2, 2, logs);
            throw new BizException(0, "获取商场名称，核销失败");
        }

        UseCouponRequest useCouponRequest = new UseCouponRequest();
        useCouponRequest.MallID = request.getMallID();
        useCouponRequest.MallName = mallName.getData();
        useCouponRequest.UseShopID = 0L;
        useCouponRequest.UseShopName = null;
        useCouponRequest.IsAllSuccess = true;
        useCouponRequest.ChangeChannel = 74;//提货卡 核销
        useCouponRequest.ChangePlatform = 2;
        List<UseCouponInputModel> useInfoList = new ArrayList<>();
        for (var couponInfo : request.getCouponModels()) {
            var useInfo = new UseCouponInputModel();
            useInfo.VCode = couponInfo.getvCode();
            useInfoList.add(useInfo);
        }
        useCouponRequest.UseInfoList = useInfoList;
        useCouponRequest.OperatorID = request.getUserID();
        useCouponRequest.OperatorName = "提货卡-".concat(des);
        useCouponRequest.OrderNo = recordNo;//抵扣记录编号

        var useRes= clientCoupon.UseCoupon(useCouponRequest);

        if (useRes.getCode() == 1)
        { //核销成功
            record.setStatus(1);
            ConciseOperateLog successLog = new ConciseOperateLog(request.getUserID(), "", LocalDateTime.now(), "券抵扣成功");
            logs.add(successLog);
            record.setLogs(logs);
            deductionPointRepository.saveEntity(record);
            //处理 order 表
            orderRepository.changeOrderStatus(request.getOrderID(), null, successLog);

        } else {
            record.setStatus(-1);
            ConciseOperateLog log = new ConciseOperateLog(request.getUserID(), "", LocalDateTime.now(), "券核销失败，".concat(useRes.getMessage()));
            logs.add(log);
            record.setLogs(logs);
            deductionPointRepository.saveEntity(record);
            //region 查询是否已使用积分，回滚积分
                deductionPointRevoke(request.getMallID(), request.getOrderID());
            //endregion
            orderRepository.changeStatus(request.getOrderID(), 2, 2, logs);
            throw new BizException(0, "券核销失败");
        }

        return true;
    }

    private boolean deductionPointRevoke(long mallID, long orderID){
        Criteria wherePoint = Criteria.where(DBConsts.MAll_ID).is(mallID).and("OrderID").is(orderID).and("Type").is(1).and("Status").is(1);
        var record = deductionPointRepository.queryOne(wherePoint);
        if(record == null){
            return false;
        }
        //region 回滚积分
        try {
            ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest=new ModifyVipBonusRevokeRequest();
            modifyVipBonusRevokeRequest.setMallID(record.getMallid());
            modifyVipBonusRevokeRequest.setUserID(record.getUserID());
            modifyVipBonusRevokeRequest.setBonusAction(2000);
            modifyVipBonusRevokeRequest.setBonus(record.getBonus());
            modifyVipBonusRevokeRequest.setRollBackRefID(record.getRefID()+"_Revoke");
            modifyVipBonusRevokeRequest.setRefID(record.getRefID());
            modifyVipBonusRevokeRequest.setReason("提货卡-积分抵扣回滚");
            var revokeResult=clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
            if(revokeResult.getCode() == 1){
                ConciseOperateLog log = new ConciseOperateLog(record.getUserID(), "", LocalDateTime.now(), "券核销失败，回滚积分成功");
                deductionPointRepository.changeRecordStatus(record.getId(), 2, log);
            }else{
                ConciseOperateLog log = new ConciseOperateLog(record.getUserID(), "", LocalDateTime.now(), "券核销失败，回滚积分失败-".concat(revokeResult.getMessage()));
                deductionPointRepository.changeRecordStatus(record.getId(), -2, log);
            }
        }catch (Exception ex){
            ConciseOperateLog log = new ConciseOperateLog(record.getUserID(), "", LocalDateTime.now(), "券核销失败，回滚积分失败-".concat(ex.getMessage()));
            deductionPointRepository.changeRecordStatus(record.getId(), -2, log);
        }
        //endregion
        return true;
    }

    private boolean deductionCouponRevoke(long mallID, long orderID){
        Criteria wherePoint = Criteria.where(DBConsts.MAll_ID).is(mallID).and("OrderID").is(orderID).and("Type").is(2).and("Status").is(1);
        var record = deductionPointRepository.queryOne(wherePoint);
        if(record == null){
            return false;
        }
        //region 券撤销核销
        try {

            List<CancelVerifiParam.CouponInfo_CancelVerifiParam> verifiParamList = new ArrayList<>();
            if(!CollectionUtils.isEmpty(record.getCouponModels())){
                for (var coupon : record.getCouponModels()) {
                    CancelVerifiParam.CouponInfo_CancelVerifiParam verifiParam = new CancelVerifiParam.CouponInfo_CancelVerifiParam();
                    verifiParam.MallID = mallID;
                    verifiParam.VCode = coupon.getvCode();
                    verifiParam.CancelDesc = "业务流程失败撤销";
                    verifiParamList.add(verifiParam);
                }
            }
            CancelVerifiParam param = new CancelVerifiParam();
            param.IsAllowCouponConfig = false;
            param.CouponInfoList = verifiParamList;
            param.ChangeChannel = 74;
            param.ChangePlatform = 2;
            param.ChangePeople = "提货卡";
            param.ChangePeopleID = record.getUserID();
            var cancelUse = clientCoupon.CancelVerifi(param);
            if(cancelUse.getCode() == 1){
                ConciseOperateLog log = new ConciseOperateLog(record.getUserID(), "", LocalDateTime.now(), "券撤销核销成功");
                deductionPointRepository.changeRecordStatus(record.getId(), 2, log);
            }else{
                ConciseOperateLog log = new ConciseOperateLog(record.getUserID(), "", LocalDateTime.now(), "券撤销核销失败-".concat(cancelUse.getMessage()));
                deductionPointRepository.changeRecordStatus(record.getId(), -2, log);
            }
        }catch (Exception ex){
            ConciseOperateLog log = new ConciseOperateLog(record.getUserID(), "", LocalDateTime.now(), "券撤销核销失败-".concat(ex.getMessage()));
            deductionPointRepository.changeRecordStatus(record.getId(), -2, log);
        }
        //endregion
        return true;
    }

    //endregion

    /**
     * 购卡
     */
    public CreatePayOrderResponse purchaseCard(PurchaseCardRequest request) {

        if(request.getMallID() <= 0 || request.getNum() <= 0 || request.getCardActivityID() <= 0){
            throw new BizException(-2, "参数异常");
        }

        String redisKey = String.format("CZK_PurchaseCard:%d_%d_%d_%d", request.getMallID(), request.getUserId(), request.getCardActivityID(), request.getNum());
        if(!redisTemplate.getLock(redisKey, request.getUserId(), 5000L)){
            throw new BizException(0, "操作频繁，稍后再试");
        }

        try {

            //region 查询是否有待支付订单
            LocalDateTime now = LocalDateTime.of(LocalDateTime.now().toLocalDate(), LocalTime.of(0, 0, 0, 0));
            var orders = orderRepository.query(
                    Criteria.where("MallID").is(request.getMallID())
                            .and("UserID").is(request.getUserId())
                            .and("CardActivityID").is(request.getCardActivityID())
                            .andOperator(Criteria.where("CreateTime").gte(now).andOperator(Criteria.where("CreateTime").lte(now.plusDays(1)))));
            if (orders.stream().filter(x -> x.getOrderStatus().equals(PayStatusEnum.PAY_UNPAID.getCode())).count() > 0) {
                throw new BizException(0, "有未支付完成的订单");
            }
            //endregion

            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getCardActivityID());
            var dbCard = valueCardRepository.queryOne(criteria, true);
            if(dbCard == null){
                throw new BizException(-2, "未查到相关提货卡");
            }
            //region 查询 卡活动状态、有效期、库存
            if(dbCard.getStatus() == null || dbCard.getStatus() != 1){
                throw new BizException(0, "当前储值卡状态不可购买");
            }
            var nowTime = LocalDateTime.now();
            if(dbCard.getStartTime().isAfter(nowTime)){
                throw new BizException(0, "活动未开始");
            }
            if(dbCard.getEndTime().isBefore(nowTime)){
                throw new BizException(0, "活动已结束");
            }
            if(dbCard.getSalesCount() != null && dbCard.getStoreCount() != null){
                if(dbCard.getStoreCount() == dbCard.getSalesCount()){
                    throw new BizException(0, "购买失败，当前卡已售罄");
                }
                if(dbCard.getStoreCount() - dbCard.getSalesCount() < request.getNum()){
                    throw new BizException(0, "购买失败，当前卡剩余库存不足");
                }
            }
            var totalAmount = dbCard.getDisplayAmount().multiply(new BigDecimal(request.getNum())).setScale(2, RoundingMode.FLOOR);//保留两位
            if(totalAmount != null && totalAmount.compareTo(BigDecimal.valueOf(10000L)) >= 0){
                throw new BizException(0, "购买失败，购买卡面值大于等于10000元");
            }
            //endregion

            //region 判断卡购买限额 查询用户购买次数
            if(dbCard.getLimitCount() != null && dbCard.getLimitCount() > 0){
                Criteria whereOrder = Criteria.where("UserID").is(request.getUserId()).and("CardActivityID").is(request.getCardActivityID()).and("MallID").is(request.getMallID())
                        .and("OrderStatus").in(0, 3, 4);
                var orderList = orderRepository.query(whereOrder, true);
                var orderCount = orderList.stream().mapToInt(XHStoredOrder::getNum).sum();
                if(dbCard.getLimitCount() < request.getNum() + orderCount){
                    throw new BizException(0, String.format("购买失败，每人最多购买 %d 张",dbCard.getLimitCount()));
                }
            }
            //endregion

            //region 判断卡购买限额 查询用户单月购买次数
            if(dbCard.getMonthLimitCount() != null && dbCard.getMonthLimitCount() > 0){
                int currentYear = nowTime.getYear();
                int currentMonth = nowTime.getMonthValue();
                int count = 0;
                var countStatistics = statisticsRepository.getUserCountStatistics(request.getMallID(), request.getCardActivityID(), request.getUserId(), currentYear, currentMonth);
                if(countStatistics != null){
                    count = countStatistics.getTimes();
                }
                if(dbCard.getMonthLimitCount() < request.getNum() + count){
                    throw new BizException(0, String.format("购买失败，每人每月最多购买 %d 张",dbCard.getMonthLimitCount()));
                }
            }
            //endregion


            //region 创建订单
            //查询用户信息
            var userCard = getMallcard(request, true);
            Double pointDeductionAmount = 0D;
            Double couponDeductionAmount = 0D;
            DeductionPointRequest deductionPointRequest = new DeductionPointRequest(request.getMallID(),request.getUserId());
            DeductionCouponRequest deductionCouponRequest = new DeductionCouponRequest(request.getMallID(),request.getUserId());
            deductionCouponRequest.setCouponModels(new ArrayList<>());
            //订单金额
            BigDecimal orderAmount = dbCard.getSalesAmount().multiply(new BigDecimal(request.getNum())).setScale(2, RoundingMode.FLOOR);//保留两位


            //是否可用积分抵扣
            if(dbCard.isHasPointDeduction() && request.getUseBonus() != null && request.getUseBonus() > 0){
                //抵扣积分，计算积分值多少
                if(request.getUseBonus().intValue() > userCard.getBonus()){
                    throw new BizException(0, "抵扣积分值异常");
                }

                if(dbCard.getDeductionMaxAmount() != null && dbCard.getDeductionMaxAmount().doubleValue() > 0){
                    BigDecimal deductionMaxAmount = dbCard.getDeductionMaxAmount().multiply(new BigDecimal(request.getNum())).setScale(2, RoundingMode.FLOOR);//保留两位
                    double e = deductionMaxAmount.divide(dbCard.getDeductionAmount()).setScale(2, RoundingMode.FLOOR).doubleValue();// Math.floor(deductionMaxAmount.doubleValue() / dbCard.getDeductionAmount().doubleValue());
                    List<PointDeductionModelDto> pointDeductionModelDtos = new ArrayList<>();
                    for (int t = 0; t < e; t++) {
                        var pointDeduction = new PointDeductionModelDto();
                        pointDeduction.setBonus(dbCard.getDeductionBonus().intValue() * (t + 1));
                        pointDeduction.setAmount(dbCard.getDeductionAmount().multiply(new BigDecimal(t + 1)).setScale(2, RoundingMode.FLOOR));
                        pointDeductionModelDtos.add(pointDeduction);
                    }

                    var pointConfig = pointDeductionModelDtos.stream().filter(x -> x.getBonus() != null && x.getBonus().equals(request.getUseBonus())).findFirst().orElse(null);
                    if(pointConfig == null){
                        throw new BizException(0, "抵扣积分值异常");
                    }
                    //积分抵扣金额
                    if(pointConfig.getAmount() != null){
                        pointDeductionAmount = pointConfig.getAmount().doubleValue();
                        deductionPointRequest.setUseBonus(request.getUseBonus());
                    }
                }
            }

            //是否可用券抵扣
            if(dbCard.isHasCouponDeduction() && !CollectionUtils.isEmpty(request.getvCodeList())){

                //根据券码 查询券信息
                var deductionCoupons = clientCoupon.getMyCouponList(new GetMyCouponListParam() {{
                    MallID = request.getMallID();
                    UserID = request.getUserId();
                    VCodeList = request.getvCodeList();
                    MinID = 0L;
                    PageSize = request.getvCodeList().size();
                    PlatformTypeList = new ArrayList<>() {{
                        add(1);
                    }};
                }});
                if (deductionCoupons.getCode() == 1 && deductionCoupons.getData() != null) {

                    for (var deductionCoupon : deductionCoupons.getData()) {
                        if(deductionCoupon.Type == null || deductionCoupon.UseState == null || deductionCoupon.Type != 1 || deductionCoupon.UseState != 3){
                            throw new BizException(0, "券信息异常");
                        }
                        if(deductionCoupon.Deductible != null && deductionCoupon.Deductible > 0){
                            if(orderAmount.compareTo(new BigDecimal(deductionCoupon.Deductible)) < 0){
                                throw new BizException(0, "券信息条件不符");
                            }
                        }
                        //券抵扣金额 代金券 减免金额
                        if(deductionCoupon.ReduceMoney != null){
                            DeductionCouponRequest.DeductionCouponModel couponModel = new DeductionCouponRequest.DeductionCouponModel();
                            couponDeductionAmount += deductionCoupon.ReduceMoney; //减免金额 累加
                            couponModel.setName(deductionCoupon.Name);
                            couponModel.setRuleID(deductionCoupon.CouponID);
                            couponModel.setvCode(deductionCoupon.VCode);
                            couponModel.setRuleNo(deductionCoupon.RuleNo);

                            deductionCouponRequest.getCouponModels().add(couponModel);
                        }
                    }
                } else {
                    throw new BizException(0, "未查到券信息");
                }
            }

            XHStoredOrder order = XHStoredOrder.CreateEntity(XHStoredOrder.class);
            var orderNo = autoIncrementedStringRepository.getNextCode("CZ"+request.getMallID(), request.getMallID(), "XHStoredOrder", "OrderNo", 0L, "0000000000");
            List<ConciseOperateLog> logs = new ArrayList<>();
            logs.add(new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), "用户创建购卡订单"));
            order.setMallid(request.getMallID());
            order.setOrderNo(orderNo);
            order.setCardActivityID(dbCard.getId());
            order.setCardActivityNo(dbCard.getCardActivityNo());
            order.setCardProductID(dbCard.getCardProductID());//记录购卡 商品ID
            order.setProductBinID(dbCard.getProductBinID());// 记录 购卡 卡 BIN
            order.setCardName(dbCard.getCardName());
            order.setCardActivityTitle(dbCard.getCardTitle());
            order.setUserID(userCard.getUID());
            order.setCardNo(userCard.getCardNo());
            order.setMobile(userCard.getMobile());

            //新增用户当前 卡级信息
            order.setCardTitle(userCard.getCardTitle());
            order.setCardTypeID(userCard.getCardTypeID());
            order.setCardLevel(userCard.getCardLevel());

            order.setDisplayAmount(dbCard.getDisplayAmount());
            order.setExpansionAmount(dbCard.getExpansionAmount());
            order.setSalesAmount(dbCard.getSalesAmount());
            order.setNum(request.getNum());
            order.setPayAmount(dbCard.getSalesAmount().multiply(new BigDecimal(request.getNum())).setScale(2, RoundingMode.FLOOR));//保留两位
            if(dbCard.getExpansionAmount() != null){
                //整单 购卡 优惠金额
                order.setPurchasePromotion(dbCard.getExpansionAmount().multiply(new BigDecimal(request.getNum())).setScale(2, RoundingMode.FLOOR));
            }
            order.setOrderStatus(PayStatusEnum.PAY_UNPAID.getCode());
            order.setOrderAmount(orderAmount);

            if(pointDeductionAmount > 0 || couponDeductionAmount > 0){
                order.setDeductionStatus(0);//创建订单，待抵扣
                order.setDeductionAmount(new BigDecimal(pointDeductionAmount + couponDeductionAmount).setScale(2, RoundingMode.FLOOR));
                if (pointDeductionAmount > 0) {
                    if (couponDeductionAmount > 0) {
                        order.setType(3);
                    } else {
                        order.setType(1);
                    }
                } else if (couponDeductionAmount > 0) {
                    order.setType(2);
                }
                //计算实付金额 售价 抵扣金额
                Double payAmount = orderAmount.subtract(order.getDeductionAmount()).doubleValue();
                if(payAmount <= 0){
                    payAmount = 0D;
                    order.setDeductionAmount(orderAmount);
                }
                order.setPayAmount(new BigDecimal(payAmount).setScale(2, RoundingMode.FLOOR));//保留两位 //实付金额
            }
            if(dbCard.isHasRewardPoint() || dbCard.isHasRewardCoupon() || dbCard.isHasRewardStoredCard()){
                order.setRewardStatus(0); //待发放奖励
            }else{
                order.setRewardStatus(-1); //无奖励配置
            }

            order.setOrderStatus(PayStatusEnum.PAY_UNPAID.getCode());
            order.setCardType(dbCard.getCardType()); //储值卡 类型: COCO、品类
            //endregion

            //扣减库存 原子性操作
            var cg_card = valueCardRepository.changeSalesCount(dbCard.getId(),request.getNum());
            if(cg_card == null)
            {
                throw new BizException(0, "购买失败，当前卡已售罄");
            }
            if(cg_card.getSalesCount()>cg_card.getStoreCount()){
                // 还原
                valueCardRepository.changeSalesCount(dbCard.getId(),-request.getNum());
                throw new BizException(0, "购买失败，当前卡已售罄");
            }


            //region 现金支付

            //region 创建支付单
            if (order.getPayAmount().compareTo(BigDecimal.ZERO) == 0) {
                // 0元单，支付成功
                if(order.getDeductionStatus() != null && order.getDeductionStatus() == 0){
                    order.setOrderStatus(PayStatusEnum.PAY_SUCCESS.getCode());
                    order.setPayTime(LocalDateTime.now());

                    logs.add(new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), "支付总金额为0，无需创建支付单"));
                    order.setLogs(logs);
                    order = orderRepository.saveEntity(order);

                    deductionPointRequest.setOrderID(order.getId());
                    deductionPointRequest.setOrderNo(order.getOrderNo());
                    deductionCouponRequest.setOrderID(order.getId());
                    deductionCouponRequest.setOrderNo(order.getOrderNo());

                    // 抵扣积分
                    if(request.getUseBonus() != null && request.getUseBonus().doubleValue() > 0 && pointDeductionAmount > 0){
                        deductionPointRequest.setAmount(new BigDecimal(pointDeductionAmount).setScale(2, RoundingMode.FLOOR));
                        var deductionBonusRes =  deductionPoint(deductionPointRequest);
                        if(deductionBonusRes){
                            orderRepository.changeOrderDeductionStatus(order.getId(), 1);
                        }
                    }
                    // 抵扣券
                    if(!CollectionUtils.isEmpty(deductionCouponRequest.getCouponModels()) && couponDeductionAmount > 0){
                        deductionCouponRequest.setAmount(new BigDecimal(couponDeductionAmount).setScale(2, RoundingMode.FLOOR));
                        var deductionCouponRes = deductionCoupon(deductionCouponRequest, "购卡");
                        if(deductionCouponRes){
                            orderRepository.changeOrderDeductionStatus(order.getId(), 1);
                        }
                    }

                    //region 制卡
                    productSale(order, null, null);
                    //endregion


                    return new CreatePayOrderResponse(order.getId(), orderNo, PayStatusEnum.PAY_SUCCESS.getCode(), order.getPayOrderID(), order.getPayAmount());

                }else{
                    // 没有抵扣的 0 元单
                    throw new BizException(0, "订单异常");
                }
            }else{

                logs.add(new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), "创建支付单"));
                order.setLogs(logs);
                order = orderRepository.saveEntity(order);

                deductionPointRequest.setOrderID(order.getId());
                deductionPointRequest.setOrderNo(order.getOrderNo());
                deductionCouponRequest.setOrderID(order.getId());
                deductionCouponRequest.setOrderNo(order.getOrderNo());

                // 抵扣积分
                if(request.getUseBonus() != null && request.getUseBonus().doubleValue() > 0 && pointDeductionAmount > 0){
                    deductionPointRequest.setAmount(new BigDecimal(pointDeductionAmount).setScale(2, RoundingMode.FLOOR));
                    var deductionBonusRes =  deductionPoint(deductionPointRequest);
                    if(deductionBonusRes){
                        orderRepository.changeOrderDeductionStatus(order.getId(), 1);
                    }
                }
                // 抵扣券
                if(!CollectionUtils.isEmpty(deductionCouponRequest.getCouponModels()) && couponDeductionAmount > 0){
                    deductionCouponRequest.setAmount(new BigDecimal(couponDeductionAmount).setScale(2, RoundingMode.FLOOR));
                    var deductionCouponRes = deductionCoupon(deductionCouponRequest, "购卡");
                    if(deductionCouponRes){
                        orderRepository.changeOrderDeductionStatus(order.getId(), 1);
                    }
                }

                var payResult = clientPay
                        .createOrder(new PayOrderRequest(orderNo,
                                order.getPayAmount(), order.getMallid(),
                                String.format("提货卡-%s", dbCard.getCardName()).concat(orderNo),
                                order.getUserID(),
                                15,
                                36, //支付类型
                                request.getCallbackUrl() + orderNo));
                if (payResult.getCode() == 1) {

                    XHStoredOrder orderEntity = order.CreateEntity();
                    orderEntity.setLogs(order.getLogs());
                    orderEntity.setOrderStatus(PayStatusEnum.PAY_UNPAID.getCode());
                    orderEntity.setPayOrderID(payResult.getData().PayOrderId);
                    orderEntity.setPaymentPlatformTradeNo(payResult.getData().TransactionId);
                    orderEntity.getLogs().add(new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), "用户创建提货卡支付订单成功"));

                    order = orderRepository.saveEntity(orderEntity);

                } else {
                    //创建支付单失败，还原库存 // 还原
                    valueCardRepository.changeSalesCount(dbCard.getId(),-request.getNum());
                    XHStoredOrder orderEntity = order.CreateEntity();
                    orderEntity.setLogs(order.getLogs());
                    orderEntity.setOrderStatus(PayStatusEnum.PAY_FAIL.getCode());
                    orderEntity.getLogs().add(new ConciseOperateLog(userCard.getUID(), userCard.getMobile(), LocalDateTime.now(), String.format("用户创建提货卡支付订单失败：%s", payResult.getMessage())));
                    order = orderRepository.saveEntity(orderEntity);

                    //region 回滚积分
                    deductionPointRevoke(request.getMallID(), order.getId());
                    //endregion

                    //region 撤销 券
                    deductionCouponRevoke(request.getMallID(), order.getId());
                    //endregion

                    throw new BizException(0, payResult.getMessage());
                }
            }
            //endregion

            //endregion
            return new CreatePayOrderResponse(order.getId(), orderNo, PayStatusEnum.PAY_UNPAID.getCode(), order.getPayOrderID(), order.getPayAmount());

        }finally {
            redisTemplate.remove(redisKey);
        }

    }

    //endregion 购卡信息

    /**
     * 查询订单状态
     */
    public GetOrderStatusResponse getOrderStatus(GetOrderStatusRequest request) {
        //查 order
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("OrderNo").is(request.getOrderNo());
        var dbOrder = orderRepository.queryOne(criteria);
        if(dbOrder != null){
            var response = new GetOrderStatusResponse();
            response.setStatus(dbOrder.getOrderStatus());
            response.setPayAmount(dbOrder.getPayAmount());
            //查 config
            var dbConfig = configRepository.queryOneByMallId(request.getMallID());
            if(dbConfig != null){
                if(!CollectionUtils.isEmpty(dbConfig.getSuccessAdImageList())){
                    response.setSuccessAdImageList(ModelConverterUtil.toVos(dbConfig.getSuccessAdImageList(), TopImageModel.class));
                }
            }
            return response;
        }

        throw new BizException(0, "未查到相关订单信息");
    }


    /**
     * 查询 使用商户
     */
    public List<GetShopListResponse> getShopList(GetShopListRequest request) {

        List<ShopInfoV3> shopList = new ArrayList<>();

        if(request.getCardActivityID() <= 0 && request.getMallID() > 0){
            //config
            var dbConfig = configRepository.queryOneByMallId(request.getMallID());
            if(dbConfig != null && !CollectionUtils.isEmpty(dbConfig.getShopInfoList())) {
                shopList = dbConfig.getShopInfoList();
            }
        }
        if(request.getCardActivityID() > 0 && request.getMallID() > 0){
            //value card
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getCardActivityID());
            var dbCard = valueCardRepository.queryOne(criteria);

            if(dbCard != null){
                if(dbCard.getCardType() == 1){
                    var dbConfig = configRepository.queryOneByMallId(request.getMallID());
                    if(dbConfig != null && !CollectionUtils.isEmpty(dbConfig.getShopInfoList())) {
                        shopList = dbConfig.getShopInfoList();
                    }
                }else if(!CollectionUtils.isEmpty(dbCard.getShopInfoList())){
                     shopList = dbCard.getShopInfoList();
                }
            }
        }

        // 根据 搜索信息，查询list
        if(request.getCategoryID() != null){
           var cList = shopList.stream().filter(x -> x.getTypeID() == request.getCategoryID().intValue()).collect(Collectors.toList());
           if(CollectionUtils.isEmpty(cList)){
               throw new BizException(0, "未查到商户信息");
           }
           shopList = cList;
        }

        if(request.getFloorID() != null){
            var fList = shopList.stream().filter(x -> x.getFloorID() != null && x.getFloorID().equals(request.getFloorID())).collect(Collectors.toList());
            if(CollectionUtils.isEmpty(fList)){
                throw new BizException(0, "未查到商户信息");
            }
            shopList = fList;
        }

        if(StringUtils.isNotEmpty(request.getKey())){
//            var kList = shopList.stream().filter(x -> x.getName() != null && x.getName().contains(request.getKey())).collect(Collectors.toList());
            var kList = shopList.stream()
                    .filter(x -> (x.getName() != null && x.getName().toLowerCase().contains(request.getKey().toLowerCase())) || (x.getPinYin() != null && x.getPinYin().toLowerCase().contains(request.getKey().toLowerCase())))
                    .collect(Collectors.toList());
            if(CollectionUtils.isEmpty(kList)){
                throw new BizException(0, "未查到商户信息");
            }
            shopList = kList;
        }

        List<GetShopListResponse> responseList = shopList.stream().map(shopInfo -> {
            GetShopListResponse res = new GetShopListResponse();
            res.setFloorID(shopInfo.getFloorID());
            res.setShopID(shopInfo.getId());
            res.setShopName(shopInfo.getName());
            res.setFloorName(shopInfo.getFloorName());
            res.setLogo(shopInfo.getLogo());
            return res;
        }).collect(Collectors.toList());

        if(CollectionUtils.isEmpty(responseList)){
            throw new BizException(0, "未查到商户信息");
        }
        return responseList;
    }


    /**
     * 查询 使用商户
     */
    public GetShopListV2Response getShopListV2(GetShopListV2Request request) {

        GetShopListV2Response response = new GetShopListV2Response();
        List<GetShopListV2Response.GroupShopModel> groupShopModels = new ArrayList<>();

        List<ShopInfoV3> shopList = new ArrayList<>();
        if(request.getCardActivityID() <= 0 && request.getMallID() > 0){
            //config
            var dbConfig = configRepository.queryOneByMallId(request.getMallID());
            if(dbConfig != null && !CollectionUtils.isEmpty(dbConfig.getShopInfoList())) {
                shopList = dbConfig.getShopInfoList();
            }
        }
        if(request.getCardActivityID() > 0 && request.getMallID() > 0){
            //value card
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getCardActivityID());
            var dbCard = valueCardRepository.queryOne(criteria);

            if(dbCard != null){
                if(dbCard.getCardType() == 1){
                    var dbConfig = configRepository.queryOneByMallId(request.getMallID());
                    if(dbConfig != null && !CollectionUtils.isEmpty(dbConfig.getShopInfoList())) {
                        shopList = dbConfig.getShopInfoList();
                    }
                }else if(!CollectionUtils.isEmpty(dbCard.getShopInfoList())){
                    shopList = dbCard.getShopInfoList();
                }
            }
        }

        // 根据 搜索信息，查询list
        if(request.getType() != null){
            if(request.getType() == 1){
                //楼层 分类
                Map<Integer, List<ShopInfoV3>> groupedByFloorId = shopList.stream()
                        .filter(shopInfo -> shopInfo.getFloorID() != null)
                        .collect(Collectors.groupingBy(ShopInfoV3::getFloorID));
//                        .collect(Collectors.groupingBy(shopInfo -> shopInfo.getFloorID() == null ? -99 : shopInfo.getFloorID()));

                for (Map.Entry<Integer, List<ShopInfoV3>> entry : groupedByFloorId.entrySet()) {
                    Integer floorID = entry.getKey();
                    String floorName = entry.getValue().get(0).getFloorName();
                    List<GetShopListResponse> shopInfoList = entry.getValue().stream()
                            .map(shopInfo -> new GetShopListResponse(shopInfo.getId(), shopInfo.getName(), shopInfo.getLogo(), floorID, floorName, shopInfo.getDoorNo()))
                            .collect(Collectors.toList());
                    var shopModel = new GetShopListV2Response.GroupShopModel();
                    shopModel.setFloorID(floorID);
                    shopModel.setFloorName(floorName);
                    shopModel.setShopList(shopInfoList);
                    groupShopModels.add(shopModel);
                }
                List<ShopInfoV3> nonFloor = shopList.stream()
                        .filter(shopInfo -> shopInfo.getFloorID() == null).collect(Collectors.toList());
                if(!CollectionUtils.isEmpty(nonFloor)){
                    List<GetShopListResponse> shopInfoList = nonFloor.stream()
                            .map(shopInfo -> new GetShopListResponse(shopInfo.getId(), shopInfo.getName(), shopInfo.getLogo()))
                            .collect(Collectors.toList());
                    var shopModel = new GetShopListV2Response.GroupShopModel();
                    shopModel.setFloorID(null);
                    shopModel.setFloorName("");
                    shopModel.setShopList(shopInfoList);
                    groupShopModels.add(shopModel);
                }
            }else {
                //业态 分类
                Map<Long, List<ShopInfoV3>> groupedByTypeID = shopList.stream()
                        .collect(Collectors.groupingBy(ShopInfoV3::getTypeID));

                for (Map.Entry<Long, List<ShopInfoV3>> entry : groupedByTypeID.entrySet()) {
                    Long typeID = entry.getKey();
                    String typeName = entry.getValue().get(0).getTypeName();
                    List<GetShopListResponse> shopInfoList = entry.getValue().stream()
                            .map(shopInfo -> new GetShopListResponse(shopInfo.getId(), shopInfo.getName(), shopInfo.getLogo(), shopInfo.getFloorID(),
                                    shopInfo.getFloorName(), shopInfo.getDoorNo()))
                            .collect(Collectors.toList());
                    var shopModel = new GetShopListV2Response.GroupShopModel();
                    shopModel.setTypeID(typeID);
                    shopModel.setTypeName(typeName);
                    shopModel.setShopList(shopInfoList);
                    groupShopModels.add(shopModel);
                }
            }
        }

        response.setShopModelList(groupShopModels);
        response.setTotalCount(shopList.size());

        return response;
    }


    /**
     * 查询消费记录
     */
    public List<QryMemberTransListResponse> qryMemberTransList(QryMemberTransListRequest request) {

        var userCModel= getCurrUser(request, true);

        if(request.getOrderType() != null){
            if(request.getOrderType() == 1 || request.getOrderType() == 2){
                //查 消费 和 购卡充值
                QryMemberTransListPara transListPara = new QryMemberTransListPara(){{
                    setLoginId(userCModel.getMobile());
                    setLoginIdType("mobile");
                    setReChannel("WeChat");
                    setOrderType("IDAD");
                    setIsPager(request.getIsPager());
                }};
                if(request.getOrderType() == 2){
                    transListPara.setOrderType("ISLV");
                }
                if(request.getPageIndex() != null && request.getPageIndex().intValue() > 0){
                    transListPara.setPageNo(String.valueOf(request.getPageIndex()));
                }
                if(request.getPageSize() != null && request.getPageSize().intValue() > 0){
                    transListPara.setPageSize(String.valueOf(request.getPageSize()));
                }
                if(request.getDateFrom() != null){
                    transListPara.setDateFrom(DateTimeUtil.getLocalDateTimeToStr(request.getDateFrom(), DateTimeUtil.YEAR_MONTH_DAY_FORMAT));
                }
                if(request.getDateTo() != null){
                    transListPara.setDateTo(DateTimeUtil.getLocalDateTimeToStr(request.getDateTo(), DateTimeUtil.YEAR_MONTH_DAY_FORMAT));
                }
                var transListRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                    setMallID(request.getMallID());
                    setMethod("QryMemberTransList");
                    setArgs(new ArrayList<>() {{
                        add(JSON.toJSONString(transListPara));
                    }});
                }});

                if(transListRes.getCode() == 1 && transListRes.getData() != null){
                    var transRes = transListRes.getFormatData(QryMemberTransListRes.class);
                    if(transRes != null && !CollectionUtils.isEmpty(transRes.getOrderDates())){

                        List<QryMemberTransListResponse> responseList = transRes.getOrderDates().stream().map(orderInfo -> {
                            QryMemberTransListResponse response = ModelConverterUtil.toVo(orderInfo, QryMemberTransListResponse.class);
                            response.setOrderType(request.getOrderType());
                            response.setType(orderInfo.getTradeType());
                            response.setTypeName(orderInfo.getTradeTypeName());
                            try{
                                long timestamp = Long.parseLong(orderInfo.getTranDate());
                                LocalDateTime dateTime = LocalDateTime.ofInstant(Instant.ofEpochMilli(timestamp), ZoneId.systemDefault());
                                response.setShowDate(dateTime);
                            }catch (Exception ex){

                            }
                            return response;
                        }).collect(Collectors.toList());

                        return responseList;
                    }
                }

            }else if(request.getOrderType() == 3){
                //查 转赠 和 领用
                GetPresentTxnPara presentTxnPara = new GetPresentTxnPara(){{
                    setLoginId(userCModel.getMobile());
                    setLoginIdType("mobile");
                    setReChannel("WeChat");
                    setPresentType("3");
                    setStatus("Y");
                }};
                if(request.getDateFrom() != null){
                    presentTxnPara.setDateFrom(DateTimeUtil.getLocalDateTimeToStr(request.getDateFrom(), DateTimeUtil.YEAR_MONTH_DAY_FORMAT));
                }
                if(request.getDateTo() != null){
                    presentTxnPara.setDateTo(DateTimeUtil.getLocalDateTimeToStr(request.getDateTo(), DateTimeUtil.YEAR_MONTH_DAY_FORMAT));
                }
                var presentTxnRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                    setMallID(request.getMallID());
                    setMethod("GetPresentTxn");
                    setArgs(new ArrayList<>() {{
                        add(JSON.toJSONString(presentTxnPara));
                    }});
                }});

                if(presentTxnRes.getCode() == 1 && presentTxnRes.getData() != null){
                    var presentRes = presentTxnRes.getFormatDataList(GetPresentTxnRes.class);
                    if(!CollectionUtils.isEmpty(presentRes)){

                        List<String> cardIDList = presentRes.stream().map(GetPresentTxnRes::getCardNo).collect(Collectors.toList());
                        List<String> recMobileList = presentRes.stream().map(GetPresentTxnRes::getRecMobile).collect(Collectors.toList());//受赠人 手机号
                        List<String> mobileList = presentRes.stream().map(GetPresentTxnRes::getOperMobile).collect(Collectors.toList());//转赠人 手机号

                        if(!CollectionUtils.isEmpty(cardIDList) && !CollectionUtils.isEmpty(recMobileList) && !CollectionUtils.isEmpty(mobileList)){
                            //增加 手机号 限制搜索
                            Criteria cardCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("StoreCardNo").in(cardIDList).and("RecMobile").in(recMobileList).and("Mobile").in(mobileList);
                            var presentRecordList = presentRepository.query(cardCriteria);
                            if(!CollectionUtils.isEmpty(presentRecordList)){
                                for (var res : presentRes) {
                                    var record = presentRecordList.stream().filter(x -> x.getStoreCardNo().equals(res.getCardNo()) && x.getMobile().equals(res.getOperMobile()) && x.getRecMobile().equals(res.getRecMobile())).findFirst().orElse(null);
                                    if(record != null){
                                        res.setCardName(record.getCardName());
                                        res.setOperName(record.getUserName());
                                        res.setRecName(record.getRecUserName());
                                    }
                                }
                            }
                        }

                        List<QryMemberTransListResponse> responseList = presentRes.stream().map(presentInfo -> {
                            QryMemberTransListResponse response = ModelConverterUtil.toVo(presentInfo, QryMemberTransListResponse.class);
                            response.setOrderType(request.getOrderType());
                            response.setTxnId(presentInfo.getOpeTxnId());
                            response.setType(presentInfo.getOpeType());
                            response.setTypeName(presentInfo.getOpeType().equals("PRESENT")?"转赠":"受赠");
                            response.setTranDate(presentInfo.getUpdateTimestamp());
                            response.setOperName(presentInfo.getOperName());
                            response.setRecName(presentInfo.getRecName());

                            try{
                                if(presentInfo.getRecMobile().equals(userCModel.getMobile())){
                                    response.setType("RECEIVE");
                                    response.setTypeName("受赠");
                                }
                                if(StringUtils.isNotEmpty(presentInfo.getOpeBalance())){
                                    double balanceYuan = Integer.parseInt(presentInfo.getOpeBalance()) / 100.0;
                                    DecimalFormat df = new DecimalFormat("#.##");//最多保留两位小数，如果没有小数则不保留
                                    String yuanStr = df.format(balanceYuan);
                                    response.setOpeBalance(yuanStr);
                                }
                                long timestamp = Long.parseLong(presentInfo.getUpdateTimestamp());
                                LocalDateTime dateTime = LocalDateTime.ofInstant(Instant.ofEpochMilli(timestamp), ZoneId.systemDefault());
                                response.setShowDate(dateTime);
                            }catch (Exception ex){

                            }

                            return response;
                        }).collect(Collectors.toList());

                        return responseList;
                    }

                }

            }else if(request.getOrderType() == 4){
                //查 退货
                QueryRefundTxnPara refundTxnPara = new QueryRefundTxnPara(){{
                    setLoginId(userCModel.getMobile());
                    setLoginIdType("mobile");
                    setReChannel("WeChat");
                    setStatus("Y");
                    setIsPager(request.getIsPager());
                }};
                if(request.getPageIndex() != null && request.getPageIndex().intValue() > 0){
                    refundTxnPara.setPageNo(String.valueOf(request.getPageIndex()));
                }
                if(request.getPageSize() != null && request.getPageSize().intValue() > 0){
                    refundTxnPara.setPageSize(String.valueOf(request.getPageSize()));
                }
                if(request.getDateFrom() != null){
                    refundTxnPara.setDateFrom(DateTimeUtil.getLocalDateTimeToStr(request.getDateFrom(), DateTimeUtil.YEAR_MONTH_DAY_FORMAT));
                }
                if(request.getDateTo() != null){
                    refundTxnPara.setDateTo(DateTimeUtil.getLocalDateTimeToStr(request.getDateTo(), DateTimeUtil.YEAR_MONTH_DAY_FORMAT));
                }
                var refundTxnRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                    setMallID(request.getMallID());
                    setMethod("QueryRefundTxn");
                    setArgs(new ArrayList<>() {{
                        add(JSON.toJSONString(refundTxnPara));
                    }});
                }});

                if(refundTxnRes.getCode() == 1 && refundTxnRes.getData() != null){
                    var refundRes = refundTxnRes.getFormatData(QueryRefundTxnRes.class);
                    if(refundRes !=null && !CollectionUtils.isEmpty(refundRes.getList())){
                        List<QryMemberTransListResponse> responseList = refundRes.getList().stream().map(refundInfo -> {
                            QryMemberTransListResponse response = ModelConverterUtil.toVo(refundInfo, QryMemberTransListResponse.class);
                            response.setOrderType(request.getOrderType());
                            response.setTxnId(refundInfo.getTxnId());
                            response.setTypeName(refundInfo.getTxnName());
                            response.setPayAmount(refundInfo.getTradeAmount());
                            response.setTranDate(refundInfo.getRefundDate());
                            try{
                                long timestamp = Long.parseLong(refundInfo.getRefundDate());
                                LocalDateTime dateTime = LocalDateTime.ofInstant(Instant.ofEpochMilli(timestamp), ZoneId.systemDefault());
                                response.setShowDate(dateTime);
                            }catch (Exception ex){

                            }
                            response.setMerId(refundInfo.getMerchantNo());
                            response.setMerName(refundInfo.getMerchantName());
                            return response;
                        }).collect(Collectors.toList());

                        return responseList;

                    }
                }
            }
        }


        throw new BizException(0, "未查到数据");
    }


    /**
     * 校验密码
     */
    public Boolean checkCardPwd(CheckCardPwdRequest request) {
        if(StringUtils.isEmpty(request.getCardPwd())){
            throw new BizException(-2, "密码为空");
        }
        Criteria where = Criteria.where("UserID").is(request.getUserId());
        var dbUser = userRepository.queryOne(where);
        if(dbUser == null){
            throw new BizException(0, "未查询到该用户");
        }
        if( StringUtils.isEmpty(dbUser.getCardPwd())){
            throw new BizException(1001, "未设置密码");
        }
        try {
            //加密，生成密文
            var inputPwd = AESEncryptDemo(request.getCardPwd(),AES_KEY);
            //校验原密码
            if(inputPwd.equals(dbUser.getCardPwd())){
                //密码输入正确
                return true;
            }
            throw new BizException(0, "支付密码输入错误");
        }catch (Exception ex){
            throw new BizException(0, "校验密码失败");
        }
    }


    /**
     * 生成付款码
     */
    public BarcodeCreationRes barcodeCreation(@RequestBody BarcodeCreationRequest request, Boolean hasMember) {

//        var userCModel = getCurrUser(request, true);
        //会员信息
        var userCModel = getMallcard(request, true);

        if(CollectionUtils.isEmpty(request.getCardNos())){
            //查 名下所有卡
            QryBindCardListPara qryBindCardListPara = new QryBindCardListPara(){{
                setLoginId(userCModel.getMobile());
                setLoginIdType("mobile");
                setReChannel("WeChat");
                setCpType("CARD");
                setIsPager("N");
//                setExpired("N");//针对红包，查卡 无效
                setInvalidCard("N");
            }};
            var qryCardRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("QryBindCardList");
                setArgs(new ArrayList<>() {{
                    add(JSON.toJSONString(qryBindCardListPara));
                }});
            }});

            if (qryCardRes.getCode() != 1 || qryCardRes.getData() == null){
                throw new BizException(0, qryCardRes.getMessage());
            }

            var cardRes = qryCardRes.getFormatData(QryBindCardListRes.class);
            //给订单卡信息，补充 储值卡卡号
            if(cardRes != null && !CollectionUtils.isEmpty(cardRes.getCardExtInfo())){
//                response.setCardExtInfo(ModelConverterUtil.toVos(cardRes.getCardExtInfo(), GetMyCardBagResponse.StoredCardModel.class));
                List<String> cardNoList = cardRes.getCardExtInfo().stream().map(QryBindCardListRes.CardExtInfo::getCardNo).collect(Collectors.toList());

                request.setCardNos(cardNoList);
            }
        }
        if(CollectionUtils.isEmpty(request.getCardNos())){
            throw new BizException(0, "当前用户没有可用卡");
        }
        //获取 支付码
        BarcodeCreationPara barcodeCreationPara = new BarcodeCreationPara(){{
            setLoginId(userCModel.getMobile());
            setLoginIdType("mobile");
            setReChannel("WeChat");
            setCardNos(request.getCardNos());
//            setIsNotify(request.getIsNotify());
//            setPayChannel("WeChat");
        }};

        var barcodeCreationRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("BarcodeCreation");
            setArgs(new ArrayList<>() {{
                add(JSON.toJSONString(barcodeCreationPara));
            }});
        }});

        if(barcodeCreationRes.getCode() == 1 && barcodeCreationRes.getData() != null){
            var cardRes = barcodeCreationRes.getFormatData(BarcodeCreationRes.class);
            //todo 付款码字符串 + 会员卡号
            if(hasMember){
                var cCode = cardRes.getQrCode().concat("=").concat(userCModel.getCardNo());
                cardRes.setQrCode(cCode);
            }
            return cardRes;
        }
        throw new BizException(0, "未查到数据");

    }

    /**
     * 提货卡基础配置
     */
    public String shoppingCardConfig(ShoppingCardConfigRequest request) {
        var config = configRepository.queryOneByMallId(request.getMallID());
        if(config != null && request.getType() != null){
            switch (request.getType()){
                case 1:
                    if(StringUtils.isNotEmpty(config.getAgreementDescription())){
                        return config.getAgreementDescription();
                    }
                    break;
                case 2:
                    if(StringUtils.isNotEmpty(config.getPaymentOrderDescription())){
                        return config.getPaymentOrderDescription();
                    }
                    break;
                case 3:
                    if(StringUtils.isNotEmpty(config.getPaymentDescription())){
                        return config.getPaymentDescription();
                    }
                    break;
                case 4:
                    if(StringUtils.isNotEmpty(config.getCardBindingGuide())){
                        return config.getCardBindingGuide();
                    }
                    break;
                case 5:
                    if(StringUtils.isNotEmpty(config.getBottomTip())){
                        return config.getBottomTip();
                    }
                    break;
                case 6:
                    if(StringUtils.isNotEmpty(config.getServiceTel())){
                        return config.getServiceTel();
                    }
                    break;
            }
        }
        throw new BizException(0, "未查到数据");
    }


    /**
     * 绑卡接口
     */
    public NewBindCardRes newBindCard(NewBindCardRequest request) {

        if(StringUtils.isEmpty(request.getCardNo()) || StringUtils.isEmpty(request.getCardPwd())){
            throw new BizException(0, "参数异常");
        }
        var userCModel= getCurrUser(request, true);
        //查 转赠中
        NewBindCardPara bindCardPara = new NewBindCardPara(){{
            setLoginId(userCModel.getMobile());
            setLoginIdType("mobile");
            setReChannel("WeChat");
            setCardNo(request.getCardNo());
            setCardPwd(request.getCardPwd());
            setBindType("CARD");
//            setRealName("");
        }};

        var bindCardRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("NewBindCard");
            setArgs(new ArrayList<>() {{
                add(JSON.toJSONString(bindCardPara));
            }});
        }});

        if(bindCardRes.getCode() == 1 && bindCardRes.getData() != null){
            var cardRes = bindCardRes.getFormatData(NewBindCardRes.class);
            return cardRes;
        }
        if(StringUtils.isNotEmpty(bindCardRes.getMessage())){
            if(bindCardRes.getMessage().contains("卡号不存在")){
                throw new BizException(1001, bindCardRes.getMessage());

            } else if (bindCardRes.getMessage().contains("该商户未开通权限")) {
                throw new BizException(1001, bindCardRes.getMessage());

            } else if (bindCardRes.getMessage().contains("密码输入错误次数过多")) {
                throw new BizException(1003, bindCardRes.getMessage());

            } else if (bindCardRes.getMessage().contains("校验密码失败")) {
                throw new BizException(1004, bindCardRes.getMessage());

            }  else if (bindCardRes.getMessage().contains("该卡已绑定用户")) {
                throw new BizException(1011, bindCardRes.getMessage());

            }
        }
        throw new BizException(0, "绑卡失败");

    }


    //region 密码 信息
    //秘钥(需要使用长度为16、24或32的字节数组作为AES算法的密钥，否则就会遇到java.security.InvalidKeyException异常)
    private static final String AES_KEY = "K0123456789XINGHEGOUWUKA";

    /**
     * 是否已设置密码
     */
    public BizResult<Boolean> hasPaymentPassword(BaseUserIdRequest request) {
        Criteria where = Criteria.where("UserID").is(request.getUserId());
        var dbUser = userRepository.queryOne(where);
        if(dbUser != null && StringUtils.isNotEmpty(dbUser.getCardPwd())){
            return new BizResult<>(1, "", Boolean.TRUE);
        }
        return new BizResult<>(0, "未设置密码！", Boolean.FALSE);
    }

    /**
     * 发短信验证码
     */
    public BizResult<Boolean> sendVCode(BaseUserIdRequest request) {
        //查 用户 手机号
        var user = getCurrUser(request, true);
        if(user != null){
            //发 验证码
            var res= clientUser.SendSMSCode(new SendSMSCodeRequest(){{
                setMallID(request.getMallID());
                setMobile(user.getMobile());
                setSmsType(4);
                setScene(2);
            }});
            if (res.getCode() == 1)
            {
                return new BizResult<>(1, "", Boolean.TRUE);
            }
        }
//        throw new BizException(0, "发送验证码失败");
        return new BizResult<>(0, "发送验证码失败！", Boolean.FALSE);

    }


    /**
     * 校验验证码
     */
    public BizResult<Boolean> checkVCode(UpdatePasswordRequest request) {
        if(request.getMallID() <=0 || request.getUserId() <= 0 || StringUtils.isEmpty(request.getvCode())){
//            throw new BizException(-2, "参数异常");
            return new BizResult<>(-2, "参数异常！", Boolean.FALSE);

        }
        var user = getCurrUser(request, true);

        if(user != null){
            //校验 验证码
            var res= clientUser.VerSMSCode(new VerSMSCodeRequest(){{
                setMallID(request.getMallID());
                setMobile(user.getMobile());
                setSmsType(4);
                setScene(2);
                setvCode(request.getvCode());
            }});
            if (res.getCode() == 1)
            {
//               return true;
                return new BizResult<>(1, "", Boolean.TRUE);
            }
        }
//        throw new BizException(1004, "短信验证码错误");
        return new BizResult<>(1004, "短信验证码错误！", Boolean.FALSE);

    }


    /**
     * 修改密码
     */
    public Boolean updatePassword(UpdatePasswordRequest request) {
        if(request.getChangeType() == null || request.getMallID() <=0 || request.getUserId() <= 0 || StringUtils.isEmpty(request.getNewPwd())){
            throw new BizException(-2, "参数异常");
        }
        Criteria where = Criteria.where("UserID").is(request.getUserId());
        var dbUser = userRepository.queryOne(where);
        if(dbUser == null){
            throw new BizException(0, "未查到当前用户");
        }
        //校验 原密码
        if(request.getChangeType() == 3){
            //原密码 修改 密码
            if(StringUtils.isEmpty(request.getOldPwd())){
                throw new BizException(1001, "旧密码参数异常");
            }
            if(request.getOldPwd().equals(request.getNewPwd())){
                throw new BizException(1005, "新密码不能与旧密码一致");
            }
            try {
                //加密，生成密文
                var inputPwd = AESEncryptDemo(request.getOldPwd(),AES_KEY);
                //校验原密码
                if(inputPwd.equals(dbUser.getCardPwd())){
                    //记录 新密码//新密码加密
                    XHStoredUser dbEntity = dbUser.CreateEntity();
                    dbEntity.setCardPwd(AESEncryptDemo(request.getNewPwd(),AES_KEY));
                    userRepository.saveEntity(dbEntity);
                    return true;
                }
            }catch (Exception ex){
                throw new BizException(0, "修改密码失败");
            }

            throw new BizException(1002, "旧密码错误");
        }
        //校验 验证码
        if(request.getChangeType() == 1 || request.getChangeType() == 2){
            if(StringUtils.isEmpty(request.getvCode())){
                throw new BizException(1003, "验证码为空");
            }

            var user = getCurrUser(request, true);

            //校验 验证码
            var res= clientUser.VerSMSCode(new VerSMSCodeRequest(){{
                setMallID(request.getMallID());
                setMobile(user.getMobile());
                setSmsType(4);
                setScene(2);
                setvCode(request.getvCode());
            }});
            if (res.getCode() == 1)
            {
                if(StringUtils.isNotEmpty(dbUser.getCardPwd())){
                    try {
                        //加密，生成密文
                        var inputPwd = AESEncryptDemo(request.getNewPwd(),AES_KEY);
                        //校验原密码
                        if(inputPwd.equals(dbUser.getCardPwd())){
                            throw new BizException(1005, "新密码不能与旧密码一致");
                        }
                    }catch (Exception ex){
                        var bizEx = (BizException)ex;
                        if(bizEx != null && bizEx.getCode() == 1005){
                            throw new BizException(bizEx.getCode(), bizEx.getMessage());
                        }
                        throw new BizException(0, "修改密码失败");
                    }
                }

                //记录 新密码
                XHStoredUser dbEntity = dbUser.CreateEntity();
                try {
                    //加密，生成密文
                    dbEntity.setCardPwd(AESEncryptDemo(request.getNewPwd(),AES_KEY));
                    userRepository.saveEntity(dbEntity);
                    return true;
                }catch (Exception ex){
                    throw new BizException(0, "修改密码失败");
                }
            }else {
                throw new BizException(1004, "短信验证码错误");
            }
        }
        throw new BizException(0, "修改密码失败");

    }

    //endregion 密码信息



    //region 储值卡订单相关 接口

    /**
     * 我的订单 - 储值卡订单
     */
    public Pager<GetShoppingCardOrderResponse> getStoredCardOrderList(GetStoredCardOrderListRequest request) {
        request.setUserId(LoginUtil.getUserId());
        Pager<GetShoppingCardOrderResponse> pageInfo = orderRepository.qryStoredCardOrderListPage(request);
        //查 提货卡 配置；获取 图片 和 副标题
        if(pageInfo != null && !CollectionUtils.isEmpty(pageInfo.getData())){
            var activityIDs = pageInfo.getData().stream().map(GetShoppingCardOrderResponse::getCardActivityID).collect(Collectors.toList());
            if(!CollectionUtils.isEmpty(activityIDs)){
                Criteria whereActivities = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).in(activityIDs);
                var activityList = valueCardRepository.query(whereActivities);
                if(!CollectionUtils.isEmpty(activityList)){
                   pageInfo.getData().forEach(item -> {
                       var activityModel = activityList.stream().filter(x -> x.getId() == item.getCardActivityID()).findFirst().orElse(null);
                       if(activityModel != null){
                           item.setCardImage(activityModel.getCardImage());
                           item.setCardDetailImage(activityModel.getCardDetailImage());
                           item.setCardActivitySubTitle(activityModel.getCardSubTitle());
                       }
                   });
                }
            }
        }
        return pageInfo;
    }

    /**
     * 我的订单 - 储值卡订单
     */
    public GetShoppingCardOrderResponse getStoredCardOrderDetail(IdRequest request) {
        //查 提货卡 配置；获取 图片 和 副标题
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        var order = orderRepository.queryOne(criteria);
        if(order != null){
            var response = ModelConverterUtil.toVo(order, GetShoppingCardOrderResponse.class);
            //查 提货卡 配置；获取 图片 和 副标题
            if(order.getCardType() != null && Arrays.asList(1, 2).contains(order.getCardType())){
                Criteria whereActivity = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(order.getCardActivityID());
                var activityModel = valueCardRepository.queryOne(whereActivity);
                if(activityModel != null){
                    response.setCardImage(activityModel.getCardImage());
                    response.setCardDetailImage(activityModel.getCardDetailImage());
                    response.setCardActivitySubTitle(activityModel.getCardSubTitle());
                    return response;
                }
            }else{
                //优惠价 充值，计算膨胀金//赠金
                var config = configRepository.queryOneByMallId(request.getMallID());
                if(config != null && config.getRechargeType() != null && config.getRechargeType().intValue() == 1){
                    try {
                        BigDecimal salesAmount = new BigDecimal(response.getSalesAmount());
                        BigDecimal displayAmount = new BigDecimal(response.getDisplayAmount());
                        BigDecimal expansionAmount = displayAmount.subtract(salesAmount);
                        String eAmount = expansionAmount.setScale(2, RoundingMode.HALF_UP).stripTrailingZeros().toPlainString();
                        response.setExpansionAmount(eAmount);
                    } catch (Exception e) {
                    }
                }
                return response;
            }
        }
        throw new BizException(0, "未查询到订单");
    }

    /**
     * 我的订单 - 取消订单
     */
    public Boolean cancelOrder(CancelStoredCardOrderRequest request) {
        //查 订单 最新状态
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getOrderID());
        var order = orderRepository.queryOne(criteria);

        if(request.getUserId() == null || request.getUserId() != order.getUserID()){
            throw new BizException(0, String.format("非法访问数据"));
        }
        if (!order.getOrderStatus().equals(PayStatusEnum.PAY_UNPAID.getCode())) {
            throw new BizException(0, "订单状态错误");
        }

        var user = getCurrUser(request);
        XHStoredOrder tempOrder = order.CreateEntity();
        if(order.getLogs() == null || order.getLogs().isEmpty()){
            order.setLogs(new ArrayList<>());
        }
        order.getLogs().add(new ConciseOperateLog(order.getUserID(), user.getMobile(), LocalDateTime.now(), "用户取消订单"));
        tempOrder.setLogs(order.getLogs());
        tempOrder.setOrderStatus(PayStatusEnum.PAY_CANCEL.getCode());
        orderRepository.saveEntity(tempOrder);
        if(order.getCardType() != null && Arrays.asList(1, 2).contains(order.getCardType())){
            //释放库存
            valueCardRepository.changeSalesCount(order.getCardActivityID(), -order.getNum());
        }
        //region 回滚积分
        deductionPointRevoke(order.getMallid(), order.getId());
        //endregion

        //region 撤销 券
        deductionCouponRevoke(order.getMallid(), order.getId());
        //endregion
        return true;
    }


    /**
     * 开票
     * @param request
     * @return
     */
    public InvoicingResponse invoicing(InvoicingRequest request) {
        if(CollectionUtils.isEmpty(request.getOrderIds()) && CollectionUtils.isEmpty(request.getOrderNos())){
            throw new BizException(0, "订单参数异常");
        }
        Criteria orderCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if(!CollectionUtils.isEmpty(request.getOrderNos())){
            orderCriteria.and("OrderNo").in(request.getOrderNos());
        }
        if(!CollectionUtils.isEmpty(request.getOrderIds())){
            orderCriteria.and(DBConsts.ID).in(request.getOrderIds());
        }
        var orderList = orderRepository.query(orderCriteria);
        if(!CollectionUtils.isEmpty(request.getOrderIds())){
            if (orderList.size() != request.getOrderIds().size()) {
                throw new BizException(0, "部分订单未找到");
            }
        }
        if(!CollectionUtils.isEmpty(request.getOrderNos())){
            if (orderList.size() != request.getOrderNos().size()) {
                throw new BizException(0, "部分订单未找到");
            }
        }
        if (orderList.stream().filter(x -> x.getOrderStatus().compareTo(3) != 0).count() > 0) {
            throw new BizException(0, "部分订单支付成功");
        }
        if (orderList.stream().filter(x -> x.getPayAmount().compareTo(BigDecimal.ZERO) <= 0).count() > 0) {
            throw new BizException(0, "实付零元订单不支持开票");
        }

        Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("BusinessType").is(1);
        var config = invoicingConfigRepository.queryOne(whereCriteria);
        if (config == null) {
            throw new BizException(0, "未找到开票配置");
        }
        if (!config.getSupport()) {
            throw new BizException(0, "不支持开票");
        }


        var businessOrderNo = autoIncrementedStringRepository.getNextCode("XHCZK", 1000000, XHStoredOrder.class.getName(), "XHBusinessOrderNo", "000000000000000");

        BigDecimal TotalAmount = BigDecimal.ZERO;
        List<BusinessOrderModel> orderModels = new ArrayList<>();
        for (var orderModel : orderList) {
            if (!StrUtil.isEmpty(orderModel.getInvoiceNo())) {
                var queryInvoiceResult = invoiceclient.queryInvoiceOrder(new QueryInvoiceOrderRequest(orderModel.getMallid(), orderModel.getInvoiceNo()));
                if (queryInvoiceResult.getCode() == 1) {
                    if (queryInvoiceResult.getData().InvoiceStatus == 1 || queryInvoiceResult.getData().InvoiceStatus == 2 || queryInvoiceResult.getData().InvoiceStatus == 3) {
                        CompletableFuture.runAsync(() -> {
                            var invoiceOrders = orderRepository.query(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("InvoiceNo").is(orderModel.getInvoiceNo()));
                            for (var orderInvoice : invoiceOrders) {
                                orderInvoice = orderInvoice.CreateEntity();
                                orderInvoice.setInvoiceStatus(queryInvoiceResult.getData().InvoiceStatus);
                                orderRepository.saveEntity(orderInvoice);
                            }
                        });
                        //以后申请单
                        businessOrderNo = queryInvoiceResult.getData().BusinessOrderNo;
//                        throw new BizException(0, String.format("订单:%s已申请开票", orderModel.getOrderNo()));
                    }
                } else {
//                    throw new BizException(0, String.format("订单：%s已申请开票", orderModel.getOrderNo()));
                }
            }
            TotalAmount = TotalAmount.add(orderModel.getPayAmount());
            orderModels.add(new BusinessOrderModel(orderModel.getOrderNo(), orderModel.getPayOrderID(), ""));
        }
        List<InvoiceProjectModel> invoiceConfigs = new ArrayList<>();
        invoiceConfigs
                .add(new InvoiceProjectModel(config.getGoodsName(), config.getGoodsCode(), config.getGoodsClassCode(),
                        1, TotalAmount.doubleValue(), TotalAmount.doubleValue() * 100,
                        (double) config.getRate() / 100));

        CreateInvoiceOrderRequest invoiceOrderRequest = new CreateInvoiceOrderRequest(request.getMallID(), orderList.get(0).getUserID(), 9, orderList.size(), (int) (TotalAmount.doubleValue() * 100), orderModels,
                invoiceConfigs, request.getReturnUrl(), businessOrderNo, 20, LocalDateTime.now());


        var invoiceOrder = invoiceclient.createInvoiceOrder(invoiceOrderRequest);
        if (invoiceOrder.getCode() != 1) {
            throw new BizException(invoiceOrder.getCode(), invoiceOrder.getMessage());
        } else {
            for (var order : orderList) {

                XHStoredOrder dbOrder = order.CreateEntity();
                dbOrder.setInvoiceNo(invoiceOrder.getData().InvoiceOrderNo);
                if(order.getInvoiceStatus() == null){
                    dbOrder.setLogs(order.getLogs());
                    dbOrder.setInvoiceStatus(1);
                    dbOrder.getLogs().add(new ConciseOperateLog(request.getUserId(), "", LocalDateTime.now(), "申请开票"));
                }
                orderRepository.saveEntity(dbOrder);

            }
        }
        return new InvoicingResponse(invoiceOrder.getData().InvoiceOrderNo, invoiceOrder.getData().BusinessOrderNo, invoiceOrder.getData().ReturnUrl);

    }



    //endregion 储值卡订单相关 接口

    //region 查询当前商户是否支持提货卡支付

    /**
     * 查询当前商户是否支持提货卡支付
     */
    public Boolean checkShoppingCardPayments(CheckShoppingCardPaymentsRequest request) {
        if(request.getShopID() <= 0 || request.getMallID() <= 0){
            throw new BizException(-2, "参数异常");
        }
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ShopInfoList").elemMatch(Criteria.where("Id").is(request.getShopID()));
        var config = configRepository.queryOne(criteria);
        if(config != null){
            return true;
        }

        return false;
    }
    //endregion

    //region 二期相关接口
    /**
     * 转赠 校验
     */
    public Boolean checkPresent(CheckPresentRequest request) {

        if(StringUtils.isEmpty(request.getCardNo()) || StringUtils.isEmpty(request.getReceiveMobile())) {
            throw new BizException(-2, "参数异常");
        }
        if(request.getCardNo().length() < 11){
            throw new BizException(-2, "卡号参数异常");
        }

        //查询 卡 实时余额
        InfoByAllPara infoByAllPara = new InfoByAllPara(){{
            setCardNo(request.getCardNo());
            setIsVerifyPassword("N");
        }};
        var infoByAllRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("InfoByAll");
            setArgs(new ArrayList<>() {{
                add(JSON.toJSONString(infoByAllPara));
            }});
        }});
        if(infoByAllRes.getCode() != 1){
            throw new BizException(infoByAllRes.getCode(), infoByAllRes.getMessage());
        }
        var infoRes = infoByAllRes.getFormatData(InfoByAllModel.class);
        if(infoRes == null || infoRes.getIbaData() == null || CollectionUtils.isEmpty(infoRes.getIbaData().getCards())){
            throw new BizException(0, "转增卡信息查询失败");
        }
        var presentCardInfo = infoRes.getIbaData().getCards().get(0);
        double balance =  convertYuanToCents(presentCardInfo.getBalance()).doubleValue();

        //region 转增 、  领取 限额
        var nowTime = LocalDateTime.now();
        int currentYear = nowTime.getYear();
        int currentMonth = nowTime.getMonthValue();
        //验证转增人 限额
        var presentStatistics = statisticsRepository.getUserAmountStatisticsByID(request.getMallID(), request.getUserId(), currentYear, currentMonth);
        if(presentStatistics != null && presentStatistics.getAmount() + balance > 10000 * 100){
            throw new BizException(10001, "转赠失败，本月转赠已达上限，请知悉。");
        }

        //验证领取人 限额
        var receiveStatistics = statisticsRepository.getUserAmountStatisticsByMobile(request.getMallID(), request.getReceiveMobile(), currentYear, currentMonth);
        if(receiveStatistics != null && receiveStatistics.getAmount() + balance > 10000 * 100){
            throw new BizException(10001, "转赠失败，本月对方接收赠卡已达上限，请悉知。");
        }
        //endregion

        return true;

    }

    /**
     * 将字符串表示的元转换为分（乘以100）
     * @param balanceStr 字符串形式的余额（元）
     * @return 以分为单位的金额
     */
    public BigDecimal convertYuanToCents(String balanceStr) {
        if (balanceStr == null || balanceStr.trim().isEmpty()) {
            return BigDecimal.ZERO;
        }

        try {
            // 清理输入字符串，移除非数字和小数点
            String cleanBalance = balanceStr.replaceAll("[^\\d.]", "");

            // 转换为BigDecimal
            BigDecimal yuanAmount = new BigDecimal(cleanBalance);

            // 乘以100转换为分，保留整数（因为分是最小单位）
            return yuanAmount.multiply(new BigDecimal("100")).setScale(0, RoundingMode.HALF_UP);
        } catch (NumberFormatException e) {
//            logger.warn("Failed to parse balance: " + balanceStr, e);
            return BigDecimal.ZERO; // 或抛出异常，取决于业务需求
        }
    }

    /**
     * 转赠
     */
    public CardNewPresentResponse cardNewPresent(CardNewPresentRequest request) {

        if(StringUtils.isEmpty(request.getCardNo()) ||
                StringUtils.isEmpty(request.getCardPwd()) ||
                StringUtils.isEmpty(request.getReceiveMobile())) {

            throw new BizException(-2, "参数异常");
        }
        if(request.getCardNo().length() < 11){
            throw new BizException(-2, "卡号参数异常");
        }
        // 校验密码
        Criteria where = Criteria.where("UserID").is(request.getUserId());
        var dbUser = userRepository.queryOne(where);
        if(dbUser == null){
            throw new BizException(0, "未查询到该用户");
        }
        if( StringUtils.isEmpty(dbUser.getCardPwd())){
            throw new BizException(1001, "未设置密码");
        }
        try {
            //加密，生成密文
            var inputPwd = AESEncryptDemo(request.getCardPwd(),AES_KEY);
            //校验原密码
            if(!inputPwd.equals(dbUser.getCardPwd())){
                //密码输入正确
                throw new BizException(0, "支付密码输入错误");
            }
        }catch (Exception ex){
            throw new BizException(0, "密码校验失败");
        }

        //查询 卡 实时余额
        InfoByAllPara infoByAllPara = new InfoByAllPara(){{
            setCardNo(request.getCardNo());
            setIsVerifyPassword("N");
        }};
        var infoByAllRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("InfoByAll");
            setArgs(new ArrayList<>() {{
                add(JSON.toJSONString(infoByAllPara));
            }});
        }});
        if(infoByAllRes.getCode() != 1){
            throw new BizException(infoByAllRes.getCode(), infoByAllRes.getMessage());
        }
        var infoRes = infoByAllRes.getFormatData(InfoByAllModel.class);
        if(infoRes == null || infoRes.getIbaData() == null || CollectionUtils.isEmpty(infoRes.getIbaData().getCards())){
            throw new BizException(0, "转增卡信息查询失败");
        }
        var presentCardInfo = infoRes.getIbaData().getCards().get(0);

        double balance =  convertYuanToCents(presentCardInfo.getBalance()).doubleValue();

        //region 转增 、  领取 限额
        var nowTime = LocalDateTime.now();
        int currentYear = nowTime.getYear();
        int currentMonth = nowTime.getMonthValue();
        //验证转增人 限额
        var presentStatistics = statisticsRepository.getUserAmountStatisticsByID(request.getMallID(), request.getUserId(), currentYear, currentMonth);
        if(presentStatistics != null && presentStatistics.getAmount() + balance > 10000 * 100){
            throw new BizException(10001, "转赠失败，本月转赠已达上限，请知悉。");
        }

        //验证领取人 限额
        var receiveStatistics = statisticsRepository.getUserAmountStatisticsByMobile(request.getMallID(), request.getReceiveMobile(), currentYear, currentMonth);
        if(receiveStatistics != null && receiveStatistics.getAmount() + balance > 10000 * 100){
            throw new BizException(10001, "转赠失败，本月对方接收赠卡已达上限，请悉知。");
        }
        //endregion


        //查用户
        var user = getCurrUser(request, true);

        //记录转赠表
        XHStoredCardPresentRecord presentRecord = XHStoredCardPresentRecord.CreateEntity(XHStoredCardPresentRecord.class);
        var recordNo = autoIncrementedStringRepository.getNextCode("CZ_P"+request.getMallID(), request.getMallID(), XHStoredCardPresentRecord.class.getName(), "RecordNo", "0000000000");
        presentRecord.setRecordNo(recordNo);
        presentRecord.setMallid(request.getMallID());
        presentRecord.setUserID(request.getUserId());
        presentRecord.setUserName(StringUtils.isNotEmpty(user.getUserName()) ? user.getUserName() : user.getNickName());
        presentRecord.setMobile(user.getMobile());
        presentRecord.setStoreCardNo(request.getCardNo());
        List<ConciseOperateLog> presentRecordLog = new ArrayList<>() {{
            add(new ConciseOperateLog(request.getUserId(), user.getMobile(), LocalDateTime.now(), "发起转赠"));
        }};
        presentRecord.setLogs(presentRecordLog);
        presentRecord.setRecMobile(request.getReceiveMobile());//记录受赠人手机号

        //region 转增邀新，不限制领取人
        //查 受领人
        var recUser = clientUser.getUser(new GetUserRequest(request.getMallID(), request.getReceiveMobile(), 0));
        if (recUser.getCode() == 1 && recUser.getData() != null) {
            var recUserData = recUser.getData();
            presentRecord.setRecUserID(recUserData.getID());
            presentRecord.setRecUserName(StringUtils.isNotEmpty(recUserData.getUserName()) ? recUserData.getUserName() : recUserData.getNickName());
        }
        //endregion


        //根据 储值卡卡号，配置信息，不影响赠送
        var binID = request.getCardNo().substring(0, 11);
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ProductBinID").is(binID);
        var cardInfo = valueCardRepository.queryOne(criteria);
        if(cardInfo != null){
            presentRecord.setCardType(cardInfo.getCardType());
            presentRecord.setCardName(cardInfo.getCardName());
            presentRecord.setCardActivityID(cardInfo.getId());
//            presentRecord.setDisplayAmount(cardInfo.getDisplayAmount());
        }
        //卡余额
        presentRecord.setDisplayAmount(new BigDecimal(presentCardInfo.getBalance()));

        //转赠接口
        CardNewPresentPara presentPara = new CardNewPresentPara(){{
            setLoginId(user.getMobile());
            setLoginIdType("mobile");
            setReChannel("WeChat");
            setCardNo(request.getCardNo());
            setMessage(request.getMessage());
            setRecLoginIdType("mobile");
            setRecLoginId(request.getReceiveMobile());
        }};

        var presentRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("CardNewPresent");
            setArgs(new ArrayList<>() {{
                add(JSON.toJSONString(presentPara));
            }});
        }});

        if(presentRes.getCode() != 1){
            throw new BizException(presentRes.getCode(), presentRes.getMessage());
        }
        var result = new CardNewPresentResponse();

        var config = configRepository.queryOneByMallId(request.getMallID());
        if(config != null){
            result.setTransferValidity(config.getTransferValidity());
            presentRecord.setTransferValidity(config.getTransferValidity());
        }
        if (presentRecord.getTransferValidity() > 0){
            presentRecord.setTransferEndTime(LocalDateTime.now().plusHours(presentRecord.getTransferValidity()));
        }
        presentRecord.setStatus(0);
        presentRecord = presentRepository.saveEntity(presentRecord);
        result.setPresentSuccess(true);
        result.setRecordNo(presentRecord.getRecordNo());


        //region 转增成功 增加统计值
        int presentYear = presentRecord.getCreateTime().getYear();
        int presentMonth = presentRecord.getCreateTime().getMonthValue();
        long amountInCents = (long)(presentRecord.getDisplayAmount().doubleValue() * 100); // 转换为分

        //转增人
        statisticsRepository.incrementUserAmountStatisticsById(presentRecord.getMallid(), presentRecord.getUserID(), presentYear, presentMonth, amountInCents);
        //被转增人
        statisticsRepository.incrementUserAmountStatisticsByMobile(presentRecord.getMallid(), presentRecord.getRecMobile(), presentYear, presentMonth, amountInCents);
        //endregion

        //region 发消息模板 推送消息
        try {
            XHStoredCardPresentRecord finalPresentRecord = presentRecord;
            CompletableFuture.runAsync(() -> {
                var sendRequest = new SendMessageRequest();
                sendRequest.Module = "custombusiness";
                sendRequest.Event = "XingHeCZK_PresentNotice";//转增通知
                var cardType = "";
                if(finalPresentRecord.getCardType() != null){
                    if(finalPresentRecord.getCardType().equals(1)){
                        cardType = "通用提货卡";
                    }else if(finalPresentRecord.getCardType().equals(2)){
                        cardType = "品类提货卡";
                    }
                }
                Map<String, String> parameters = new HashMap<>();
                parameters.put("Type", Objects.requireNonNullElse(cardType, ""));//提货卡类型
                parameters.put("Title", Objects.requireNonNullElse(finalPresentRecord.getCardName(), ""));//提货卡名称
                parameters.put("PresentUserName", Objects.requireNonNullElse(user.getUserName(), ""));//转增人
                parameters.put("PresentNickName", Objects.requireNonNullElse(user.getNickName(), ""));//转增人
                parameters.put("PresentMobile", Objects.requireNonNullElse(user.getMobile(), ""));//转增人
                sendRequest.Parameters = parameters;
                sendRequest.MallId = request.getMallID();
                var userAuth = new UserAuth();
                userAuth.UserId = finalPresentRecord.getRecUserID();
                userAuth.Mobile = finalPresentRecord.getRecMobile();
                userAuth.UserType = 1;
                sendRequest.UserAuth = userAuth;
                messageCenterClient.sendMessage(sendRequest);
            });
        } catch (Exception exception) {

        }
        //endregion

        return result;

    }

    public GetCardPresentRecordResponse getCardPresentRecord(CancelCardPresentRequest request) {
        if(StringUtils.isEmpty(request.getCardNo())) {
            throw new BizException(-2, "参数异常");
        }
        //查 转赠记录
//        Criteria presentCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("StoreCardNo").is(request.getCardNo()).and("Status").is(0);
        Criteria presentCriteria = Criteria.where("StoreCardNo").is(request.getCardNo()).and("Status").is(0);
        XHStoredCardPresentRecord dbRecord = presentRepository.queryOne(presentCriteria);
        if(dbRecord == null){
            throw new BizException(0, "当前卡转赠状态异常");
        }

        return ModelConverterUtil.toVo(dbRecord, GetCardPresentRecordResponse.class);
    }


    public GetCardPresentRecordResponse getPresentRecordByNo(GetPresentRecordByNoRequest request) {
        if(StringUtils.isEmpty(request.getRecordNo())) {
            throw new BizException(-2, "参数异常");
        }
        //查 转赠记录
//        Criteria presentCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("RecordNo").is(request.getRecordNo());
        Criteria presentCriteria = Criteria.where("RecordNo").is(request.getRecordNo());
        XHStoredCardPresentRecord dbRecord = presentRepository.queryOne(presentCriteria);
        if(dbRecord == null){
            throw new BizException(0, "当前转赠记录异常");
        }

        var result = ModelConverterUtil.toVo(dbRecord, GetCardPresentRecordResponse.class);

        if(dbRecord.getCardActivityID() > 0){
//            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(dbRecord.getCardActivityID());
            Criteria criteria = Criteria.where(DBConsts.ID).is(dbRecord.getCardActivityID());
            var cardInfo = valueCardRepository.queryOne(criteria);
            if(cardInfo != null){
                result.setCardImage(cardInfo.getCardImage());
                result.setCardDetailImage(cardInfo.getCardDetailImage());
            }
        }
        return result;
    }


    /**
     * 取消转赠 / 转赠人-主动取消
     */
    public Boolean cancelCardPresent(CancelCardPresentRequest request) {

        if(StringUtils.isEmpty(request.getCardNo())) {
            throw new BizException(-2, "参数异常");
        }
        //查用户
        var user = getCurrUser(request, true);

        //查 转赠记录
//        Criteria presentCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserID").is(request.getUserId()).and("StoreCardNo").is(request.getCardNo()).and("Status").is(0);
        Criteria presentCriteria = Criteria.where("UserID").is(request.getUserId()).and("StoreCardNo").is(request.getCardNo()).and("Status").is(0);
        XHStoredCardPresentRecord dbRecord = presentRepository.queryOne(presentCriteria);
        if(dbRecord == null){
            throw new BizException(0, "当前卡转赠状态异常");
        }

        //记录转赠表
        XHStoredCardPresentRecord presentRecord = dbRecord.CreateEntity();
        if(presentRecord.getLogs() == null || presentRecord.getLogs().isEmpty()){
            presentRecord.setLogs(new ArrayList<>());
        }
        presentRecord.getLogs().add(new ConciseOperateLog(request.getUserId(), user.getMobile(), LocalDateTime.now(), "转赠人取消转赠"));

        //取消转赠接口
        CancelPresentCardPara cancelPresentCardPara = new CancelPresentCardPara(){{
            setLoginId(user.getMobile());
            setLoginIdType("mobile");
            setReChannel("WeChat");
            setCardNo(request.getCardNo());
            setRecLoginIdType("mobile");
            setRecLoginId(dbRecord.getRecMobile());
        }};

        var cancelPresentRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("CancelPresentCard");
            setArgs(new ArrayList<>() {{
                add(JSON.toJSONString(cancelPresentCardPara));
            }});
        }});

        if(cancelPresentRes.getCode() != 1){
            throw new BizException(cancelPresentRes.getCode(), cancelPresentRes.getMessage());
        }
        presentRecord.setStatus(2);//转赠人 取消转赠
        presentRepository.saveEntity(presentRecord);

        //region 转增成功 增加统计值 / 转增取消，还原统计值

        int presentYear = dbRecord.getCreateTime().getYear();
        int presentMonth = dbRecord.getCreateTime().getMonthValue();
        long amountInCents = -(long)(dbRecord.getDisplayAmount().doubleValue() * 100); // 转换为分 还原

        //转增人
        statisticsRepository.incrementUserAmountStatisticsById(dbRecord.getMallid(), dbRecord.getUserID(), presentYear, presentMonth, amountInCents);
        //被转增人
        statisticsRepository.incrementUserAmountStatisticsByMobile(dbRecord.getMallid(), dbRecord.getRecMobile(), presentYear, presentMonth, amountInCents);
        //endregion

        return true;

    }

    /**
     * 领取/拒绝 转赠
     */
    public Boolean receiveCard(ReceivedCardRequest request) {

        if(StringUtils.isEmpty(request.getCardNo()) || request.getType() == null) {
            throw new BizException(-2, "参数异常");
        }
        //查用户
        var recUser = getCurrUser(request, true);

        //通过领取人 查 转赠记录 //变更为 领取人手机号，查询；
//        Criteria presentCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("RecMobile").is(recUser.getMobile()).and("StoreCardNo").is(request.getCardNo()).and("Status").is(0);
        Criteria presentCriteria = Criteria.where("RecMobile").is(recUser.getMobile()).and("StoreCardNo").is(request.getCardNo()).and("Status").is(0);
        XHStoredCardPresentRecord dbRecord = presentRepository.queryOne(presentCriteria);
        if(dbRecord == null){
            throw new BizException(0, "当前卡转赠状态异常");
        }

        //记录转赠表
        XHStoredCardPresentRecord presentRecord = dbRecord.CreateEntity();
        presentRecord.setRecUserID(recUser.getID());
        presentRecord.setRecUserName(StringUtils.isNotEmpty(recUser.getUserName()) ? recUser.getUserName() : recUser.getNickName());

        if(presentRecord.getLogs() == null || presentRecord.getLogs().isEmpty()){
            presentRecord.setLogs(new ArrayList<>());
        }

        //取消转赠接口
        ReceiveCardPara receiveCardPara = new ReceiveCardPara(){{
            setLoginId(recUser.getMobile());
            setLoginIdType("mobile");
            setReChannel("WeChat");
            setPreReChannel("WeChat");
            setCardNo(request.getCardNo());
            setPreLoginIdType("mobile");
            setPreLoginId(dbRecord.getMobile());
            setReceiveMobile(dbRecord.getRecMobile());
            setStatus("Y");
        }};

        if(request.getType().intValue() == 1){
            receiveCardPara.setStatus("Y");
            presentRecord.getLogs().add(new ConciseOperateLog(request.getUserId(), recUser.getMobile(), LocalDateTime.now(), "领取人领取转赠卡"));
            presentRecord.setStatus(1);//已领取，转赠成功
        }else {
            receiveCardPara.setStatus("N");
            presentRecord.getLogs().add(new ConciseOperateLog(request.getUserId(), recUser.getMobile(), LocalDateTime.now(), "领取人拒绝领取"));
            presentRecord.setStatus(3);//领取人 拒绝领用
        }

        var receiveCardResponse = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("ReceiveCard");
            setArgs(new ArrayList<>() {{
                add(JSON.toJSONString(receiveCardPara));
            }});
        }});

        if(receiveCardResponse.getCode() != 1){
            throw new BizException(receiveCardResponse.getCode(), receiveCardResponse.getMessage());
        }

        //region 转增成功 增加统计值 / 转增，还原统计值
        //领取人 拒绝转增
        if(presentRecord.getStatus() == 3){
            int presentYear = dbRecord.getCreateTime().getYear();
            int presentMonth = dbRecord.getCreateTime().getMonthValue();
            long amountInCents = -(long)(dbRecord.getDisplayAmount().doubleValue() * 100); // 转换为分 还原
            //转增人
            statisticsRepository.incrementUserAmountStatisticsById(dbRecord.getMallid(), dbRecord.getUserID(), presentYear, presentMonth, amountInCents);
            //被转增人
            statisticsRepository.incrementUserAmountStatisticsByMobile(dbRecord.getMallid(), dbRecord.getRecMobile(), presentYear, presentMonth, amountInCents);
        }
        //endregion

        presentRepository.saveEntity(presentRecord);
        return true;
    }

    //endregion


    //endregion api

    //region AES 加解密
    /**
     * AES算法解密
     * @Param:base64Encrypted密文
     * @Param:key密钥
     * */
    private String AESDecryptDemo(String base64Encrypted,String key)throws Exception{
        // 创建AES解密算法实例
        Cipher cipher = Cipher.getInstance("AES/ECB/PKCS5Padding");
        SecretKeySpec keySpec = new SecretKeySpec(getAesKey(key.getBytes()), "AES");

        // 初始化为解密模式，并将密钥注入到算法中
        cipher.init(Cipher.DECRYPT_MODE, keySpec);

        // 将Base64编码的密文解码
        byte[] encrypted = Base64.getDecoder().decode(base64Encrypted);

        // 解密
        byte[] decrypted = cipher.doFinal(encrypted);
        return new String(decrypted);
    }
    /**
     * AES算法加密
     * @Param:text原文
     * @Param:key密钥
     * */
    private String AESEncryptDemo(String text,String key) throws Exception {
        // 创建AES加密算法实例(根据传入指定的秘钥进行加密)
        Cipher cipher = Cipher.getInstance("AES/ECB/PKCS5Padding");
        SecretKeySpec keySpec = new SecretKeySpec(getAesKey(key.getBytes()), "AES");

        // 初始化为加密模式，并将密钥注入到算法中
        cipher.init(Cipher.ENCRYPT_MODE, keySpec);

        // 将传入的文本加密
        byte[] encrypted = cipher.doFinal(text.getBytes());

        //生成密文
        // 将密文进行Base64编码，方便传输
        return Base64.getEncoder().encodeToString(encrypted);
    }

    public static byte[] getAesKey(byte[] keyArray) {
        byte[] newArray = new byte[16]; // 创建一个长度为16的新字节数组

        if (keyArray.length < 16) { // 检查输入的密钥数组是否少于16个字节
            for (int i = 0; i < newArray.length; i++) {
                if (i >= keyArray.length) {
                    newArray[i] = 0;
                } else {
                    newArray[i] = keyArray[i];
                }
            }
        } else {
            newArray = keyArray;
        }

        return newArray;
    }
    //endregion aes 加解密


    //region Service

    //region 支付中心回调
    /**
     * 支付成功通知
     */
    public PayNotifyResponse payNotify(PayNotifyRequest request) {
        var order = orderRepository.queryOne(Criteria.where("OrderNo").is(request.getOrderNo()));
        if (order == null) {
            return new PayNotifyResponse(0, "支付订单不存在");
        }

        // 创建一个包含所需状态的集合
        if(order.getOrderStatus() != null && Arrays.asList(3,4,5,6,7).contains(order.getOrderStatus())){
            return new PayNotifyResponse(1);
        }
//        if (order.getOrderStatus().equals(PayStatusEnum.PAY_SUCCESS.getCode())) {
//            return new PayNotifyResponse(1);
//        }
//        if (order.getOrderStatus().equals(4) || order.getOrderStatus().equals(5) || order.getOrderStatus().equals(6) || order.getOrderStatus().equals(7)) { //支付成功，制卡失败
//            return new PayNotifyResponse(1);
//        }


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

            var refundOrderDB = refundOrderRepository.query(whereRefundOrder);
            if (!CollectionUtils.isEmpty(refundOrderDB)) {
                return new PayNotifyResponse(1, "订单已取消，已生成退款单");
            }

            // 发起 退款
            logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，支付状态%d；当前订单已取消，自动发起退款；", payState.getData().PayOrderState)));

            //region 订单已取消，自动退款，发起退款
            LocalDateTime refundTime = LocalDateTime.now();
            var refundNo = autoIncrementedStringRepository.getNextCode("CZ_R"+order.getMallid(), order.getMallid(), XHStoredRefundOrder.class.getName(), "RefundOrderNo", "0000000000");
            //创建退款单
            XHStoredRefundOrder refundOrder = XHStoredRefundOrder.CreateEntity(XHStoredRefundOrder.class);
            refundOrder.setCardType(order.getCardType());
            refundOrder.setMallid(order.getMallid());
            refundOrder.setOrderNo(order.getOrderNo());
            refundOrder.setRefundOrderNo(refundNo);
            refundOrder.setUserID(order.getUserID());
            refundOrder.setCardNo(order.getCardNo());
            refundOrder.setMobile(order.getMobile());
            refundOrder.setDisplayAmount(order.getDisplayAmount());
            refundOrder.setRefundTime(refundTime);
            List<ConciseOperateLog> refundOrderLog = new ArrayList<>() {{
                add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), "发起退款申请"));
            }};

            if(order.getPayAmount() == null || order.getPayAmount().doubleValue() <= 0){
                //处理 0 元订单，直接修改订单状态
                refundOrder.setRefundAmount(BigDecimal.ZERO);
                refundOrder.setRefundStatus(1);//退款成功 // 卡 退成功 才算成功
                logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), "实付金额为零，退款成功"));
                refundOrderLog.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), "实付金额为零，退款成功"));
            }else{
                //整单退款
                refundOrder.setRefundAmount(order.getPayAmount());
                var refResult = clientPay.createRefund(new RefundRequest(order.getPayAmount().doubleValue(), order.getUserID(), order.getOrderNo(), "定制储值卡，订单异常，自动发起退款操作", refundNo));
                if (refResult.getCode() == 1) {
                    refundOrder.setRefundStatus(2);
                    refundOrder.setRefundOrderID(refResult.getData().RefundId);
                    logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), "已受理退款，钱款将在1-7个工作日内返还您的账户"));
                    refundOrderLog.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), "已受理退款，钱款将在1-7个工作日内返还您的账户"));
                } else {
                    logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));
                    refundOrderLog.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));
                }
            }
            refundOrder.setLogs(refundOrderLog);
            refundOrderRepository.saveEntity(refundOrder);//退款单进表
            //endregion

            XHStoredOrder tempOrder = order.CreateEntity();
            tempOrder.setLogs(logs);
            orderRepository.saveEntity(tempOrder);
            return new PayNotifyResponse(1, "订单已取消，自动发起退款");
        }

        if (!order.getOrderStatus().equals(PayStatusEnum.PAY_UNPAID.getCode())) {
            return new PayNotifyResponse(0, "订单状态有误");
        }

        if (payState.getData().PayOrderState == 4 || payState.getData().PayOrderState == 6) {
            logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付失败，支付状态%d", payState.getData().PayOrderState)));
            XHStoredOrder tempOrder = order.CreateEntity();
            tempOrder.setLogs(logs);
            tempOrder.setOrderStatus(PayStatusEnum.PAY_FAIL.getCode());
            orderRepository.saveEntity(tempOrder);

            //支付失败 储值卡表 调整库存，调整订单状态
            if(order.getCardType() != null && Arrays.asList(1, 2).contains(order.getCardType())){
                valueCardRepository.changeSalesCount(order.getCardActivityID(), -order.getNum());
            }

            //region 回滚积分
            deductionPointRevoke(order.getMallid(), order.getId());
            //endregion

            //region 撤销 券
            deductionCouponRevoke(order.getMallid(), order.getId());
            //endregion

            return new PayNotifyResponse(0, String.format("支付单号:%s支付中心支付单未支付成功", request.getPayOrderId()));
        }

        if (payState.getData() == null || payState.getData().PayOrderState != 3) {
            return new PayNotifyResponse(0, String.format("支付单号:%s支付中心支付单未支付成功", request.getPayOrderId()));
        }
        logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，支付状态: %d", payState.getData().PayOrderState)));

        //区分 充值、还是 购卡
        if(order.getCardType() == 0){
            // 充值
            CardIdpvWithJvPara rechargeRequest = new CardIdpvWithJvPara();
            if(!CollectionUtils.isEmpty(order.getCardInfoList())){
                var cardInfoModel = order.getCardInfoList().stream().findFirst().orElse(null);
                if(cardInfoModel != null){
                    rechargeRequest.setCardNo(cardInfoModel.getStoreCardNo());
                    rechargeRequest.setMobilePhone(order.getMobile());
                    rechargeRequest.setBillNo(order.getOrderNo());
                    rechargeRequest.setAmount(order.getDisplayAmount().toString());//
                    rechargeRequest.setBuyChannel("WEIXIN");
                    rechargeRequest.setSource("WECHATAPPLET");
                    rechargeRequest.setLoginId(order.getMobile());
                    rechargeRequest.setLoginIdType("mobile");

                    //支付成功，储值卡订单表，调整订单状态
                    XHStoredOrder order2 = order.CreateEntity(true);
                    order2.setPaymentPlatformTradeNo(payState.getData().TransactionId);
                    order2.setOrderStatus(PayStatusEnum.PAY_SUCCESS.getCode());
                    DateTimeFormatter df = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
                    order2.setPayTime(LocalDateTime.parse(request.getPaymentTime().replace("T", " ").replace("+08:00", ""), df));
                    order2.setPayChannel(request.getPayChannel());

                    try{
                        var rechargeRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                            setMallID(order.getMallid());
                            setMethod("CardIdpvWithJv");
                            setArgs(new ArrayList<>() {{
                                add(JSON.toJSONString(rechargeRequest));
                            }});
                        }});

                        if (rechargeRes.getCode() != 1 || rechargeRes.getData() == null) {

                            if(rechargeRes.getMessage().contains("第三方接口超时")){
                                //region 记录订单状态，改为处理中，待重试查询
                                logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，充值超时失败:%s；订单处理中，待重试查询", rechargeRes.getMessage())));
                                order2.setOrderStatus(7); // 支付成功 充值超时，处理中，待重试
                                order2.setLogs(logs);
                                //endregion

                            }else{
                                //充值 失败 自动退款
                                //region 记录订单状态，自动退款
                                logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，充值失败:%s", rechargeRes.getMessage())));
                                order2.setOrderStatus(4); // 支付成功 充值失败
                                //endregion

                                var hasRevoke = autoRefund(order2, logs, "充值");
                                if(hasRevoke){
                                    //region 回滚积分
                                    deductionPointRevoke(order.getMallid(), order.getId());
                                    //endregion

                                    //region 撤销 券
                                    deductionCouponRevoke(order.getMallid(), order.getId());
                                    //endregion

                                    //充值、购卡订单失败 发消息
                                    sendMessage(order);
                                }

                                return new PayNotifyResponse(1);
                            }
                        }else{
                            order2.setOrderStatus(PayStatusEnum.PAY_SUCCESS.getCode());
                            logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，充值成功")));
                            order2.setLogs(logs);
                        }
                    }catch (Exception exception){
                        logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，充值失败:%s；订单处理中，待重试查询", exception.getMessage())));
                        order2.setOrderStatus(7); // 支付成功 充值异常，处理中，待重试查询
                        order2.setLogs(logs);
                    }

                    orderRepository.saveEntity(order2);
                    return new PayNotifyResponse(1);
                }
            }

            return new PayNotifyResponse(1, "充值订单异常");
        }

//        //购卡
//        ProductSalePara.OrderDetail detail = new ProductSalePara.OrderDetail();
//        detail.setProductId(order.getCardProductID());
//        detail.setNum(order.getNum().toString());
//        detail.setAmount(order.getDisplayAmount().toString());
//        detail.setPayAmount(order.getSalesAmount().toString());
//        List<ProductSalePara.OrderDetail> details = new ArrayList<>();
//        details.add(detail);
//        ProductSalePara param = new ProductSalePara() {{
////            setTotalAmount(order.getDisplayAmount().toString());//总金额
//            setTotalAmount(order.getDisplayAmount().multiply(new BigDecimal(order.getNum())).setScale(2, RoundingMode.FLOOR).toString());//保留两位
//            setTotalPayAmount(order.getPayAmount().toString());
//            setBillNo(order.getOrderNo());
//            setCardNum(order.getNum().toString());
//            setLoginId(order.getMobile());
//            setLoginIdType("mobile");
//            setOrderDetails(details);
//        }};
//        int intVal = 1000;
//        int result = order.getDisplayAmount().compareTo(BigDecimal.valueOf(intVal));
//        if(result > 0){
//            //单张卡 购卡金额 大于 1000元；需要登记姓名
//            ProductSalePara.AuthInfo authInfo = new ProductSalePara.AuthInfo();
//            //查询登记信息
//            XHStoredNameRegistration nameRegistration = registrationRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(order.getMallid()).and("RegistrationNo").is(order.getRegistrationNo()));
//            if(nameRegistration != null){
//                authInfo.setRealName(nameRegistration.getRegisteredName());
//                authInfo.setMobilePhone(nameRegistration.getRegisteredMobile());
//                param.setAuthInfo(authInfo);
//            }
//        }
//
//        var productSaleRes = trdApiClient.AnyMallCard(new AnyRequest() {{
//            setMallID(order.getMallid());
//            setMethod("ProductSale");
//            setArgs(new ArrayList<>() {{
//                add(JSON.toJSONString(param));
//            }});
//        }});
//
//        //支付成功，储值卡订单表，调整订单状态
//        XHStoredOrder order2 = order.CreateEntity(true);
//        order2.setPaymentPlatformTradeNo(payState.getData().TransactionId);
//        order2.setOrderStatus(PayStatusEnum.PAY_SUCCESS.getCode());
//        DateTimeFormatter df = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
//        order2.setPayTime(LocalDateTime.parse(request.getPaymentTime().replace("T", " ").replace("+08:00", ""), df));
//        order2.setPayChannel(request.getPayChannel());
//
//        if (productSaleRes.getCode() != 1 || productSaleRes.getData() == null) {
//
//            //region 记录订单状态，改为后台手动退款
//            logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，售卡失败:%s", productSaleRes.getMessage())));
//            order2.setOrderStatus(4); // 支付成功 制卡失败
//            //endregion
//
//        }else{
//            var cardRes = productSaleRes.getFormatData(ProductSaleRes.class);
//            //给订单卡信息，补充 储值卡卡号
//            if(cardRes != null && !CollectionUtils.isEmpty(cardRes.getCardTransInfoArray())){
//                if(cardRes.getBillNo().equals(order.getOrderNo())){
//                    //同一笔订单
//                    order2.setCardInfoList(new ArrayList<>());
//                    for (var storeCard : cardRes.getCardTransInfoArray()) {
//                        var sc = new XHStoredOrder.CardInfoModel();
//                        sc.setStoreCardNo(storeCard.getCardNo());//活动储值卡号
//                        order2.getCardInfoList().add(sc);
//                    }
//                }
//            }else{
//                logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，售卡成功，未能获取提货卡卡号")));
//            }
//        }
//
//        order2.setLogs(logs);
//        orderRepository.saveEntity(order2);

        //region 制卡
        productSale(order, request, payState.getData());
        //endregion

        return new PayNotifyResponse(1);

    }

    /**
     * 自动退款
     */
    private boolean autoRefund(XHStoredOrder order, List<ConciseOperateLog> logs, String type){
        //查询是否已有退款单，已完成退款
        Criteria whereRefundOrder = Criteria.where("MallID").is(order.getMallid()).and("OrderNo").is(order.getOrderNo());
        var refundOrderDB = refundOrderRepository.query(whereRefundOrder, true);
        if (!CollectionUtils.isEmpty(refundOrderDB)) {
//            throw new BizException(0, "订单已生成退款单");
            logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，%s失败，订单已生成退款单；", type)));
            order.setLogs(logs);
            orderRepository.saveEntity(order);
            return false;
        }

        // 发起 退款
        logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("支付成功，%s失败，自动发起退款；", type)));

        //region 订单已取消，自动退款，发起退款
        LocalDateTime refundTime = LocalDateTime.now();
        var refundNo = autoIncrementedStringRepository.getNextCode("CZ_R"+order.getMallid(), order.getMallid(), XHStoredRefundOrder.class.getName(), "RefundOrderNo", "0000000000");
        //创建退款单
        XHStoredRefundOrder refundOrder = XHStoredRefundOrder.CreateEntity(XHStoredRefundOrder.class);
        refundOrder.setCardType(order.getCardType());
        refundOrder.setMallid(order.getMallid());
        refundOrder.setOrderNo(order.getOrderNo());
        refundOrder.setRefundOrderNo(refundNo);
        refundOrder.setUserID(order.getUserID());
        refundOrder.setCardNo(order.getCardNo());
        refundOrder.setMobile(order.getMobile());
        refundOrder.setDisplayAmount(order.getDisplayAmount());
        refundOrder.setRefundTime(refundTime);
        List<ConciseOperateLog> refundOrderLog = new ArrayList<>() {{
            add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), "发起退款申请"));
        }};

        if(order.getPayAmount() == null || order.getPayAmount().doubleValue() <= 0){
            //处理 0 元订单，直接修改订单状态
            refundOrder.setRefundAmount(new BigDecimal("0"));
            refundOrder.setRefundStatus(1);//退款成功 // 卡 退成功 才算成功
            logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), "实付金额为零，退款成功"));
            refundOrderLog.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), "实付金额为零，退款成功"));
        }else{
            //整单退款
            refundOrder.setRefundAmount(order.getPayAmount());
            var refResult = clientPay.createRefund(new RefundRequest(order.getPayAmount().doubleValue(), order.getUserID(), order.getOrderNo(), "定制储值卡，订单异常，自动发起退款操作", refundNo));
            if (refResult.getCode() == 1) {
                refundOrder.setRefundStatus(2);
                refundOrder.setRefundOrderID(refResult.getData().RefundId);
                logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), "已受理退款，钱款将在1-7个工作日内返还您的账户"));
                refundOrderLog.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), "已受理退款，钱款将在1-7个工作日内返还您的账户"));
            } else {
                logs.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));
                refundOrderLog.add(new ConciseOperateLog(order.getUserID(), order.getMobile(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));
            }
        }
        refundOrder.setLogs(refundOrderLog);
        refundOrderRepository.saveEntity(refundOrder);//退款单进表
        //endregion

        order.setLogs(logs);
        orderRepository.saveEntity(order);
        return true;
    }

    /**
     * 退款通知
     *
     */
    public PayNotifyResponse refundNotify(RefundNotifyDto request) {
        //只处理 退款中订单
        var refundOrder = refundOrderRepository.queryOne(Criteria.where("RefundStatus").is(2).and("RefundOrderNo").is(request.getRefundNo()));
        if (refundOrder == null) {
            throw new BizException(0, String.format("退款单号为:%s的退款订单未找到", request.getRefundNo()));
        }
        var order = orderRepository.queryOne(Criteria.where("MallID").is(refundOrder.getMallid()).and("OrderNo").is(refundOrder.getOrderNo()));
        if (order == null) {
            throw new BizException(0, String.format("退款单号为:%s的订单未找到", request.getRefundNo()));
        }

        XHStoredRefundOrder dbRefundOrder = refundOrder.CreateEntity();
        dbRefundOrder.setLogs(refundOrder.getLogs());

        XHStoredOrder dbOrder = order.CreateEntity();
        dbOrder.setCardInfoList(order.getCardInfoList());
        dbOrder.setLogs(order.getLogs());

        if(request.getSuccess()){
            //退款成功
            if(dbOrder.getCardInfoList() != null && !dbOrder.getCardInfoList().isEmpty()){
                dbRefundOrder.setRefundStatus(1);
                dbOrder.setOrderStatus(5);//付款成功 已退款

                if(StringUtils.isNotEmpty(refundOrder.getStoreCardNo())){
                    var dbStoredCard = dbOrder.getCardInfoList().stream().filter(x -> x.getStoreCardNo().equals(refundOrder.getStoreCardNo())).findFirst().orElse(null);
                    if(dbStoredCard != null){
                        dbStoredCard.setRefundStatus(1);//退款成功
                    }
                    dbOrder.getLogs().add(new ConciseOperateLog(refundOrder.getUserID(), refundOrder.getMobile(), LocalDateTime.now(), String.format("储值卡：%s,退款成功", refundOrder.getStoreCardNo())));
                    dbRefundOrder.getLogs().add(new ConciseOperateLog(refundOrder.getUserID(), refundOrder.getMobile(), LocalDateTime.now(), String.format("储值卡：%s,退款成功", refundOrder.getStoreCardNo())));
                }else{
                    dbOrder.getLogs().add(new ConciseOperateLog(refundOrder.getUserID(), refundOrder.getMobile(), LocalDateTime.now(), String.format("订单,退款成功")));
                    dbRefundOrder.getLogs().add(new ConciseOperateLog(refundOrder.getUserID(), refundOrder.getMobile(), LocalDateTime.now(), String.format("订单,退款成功")));
                }

            }else{
                //无卡，更新订单状态
                dbRefundOrder.setRefundStatus(1);//退款成功
                dbRefundOrder.getLogs().add(new ConciseOperateLog(refundOrder.getUserID(), refundOrder.getMobile(), LocalDateTime.now(), String.format("订单,退款成功")));

                dbOrder.setOrderStatus(5); //付款成功 已退款
                dbOrder.getLogs().add(new ConciseOperateLog(refundOrder.getUserID(), refundOrder.getMobile(), LocalDateTime.now(), String.format("订单,退款成功")));
            }

        }else{
            //退款失败 ，更新订单状态
            if(dbOrder.getCardInfoList() != null && !dbOrder.getCardInfoList().isEmpty()){
                dbOrder.setOrderStatus(6); //自动退款 退款失败
                if(StringUtils.isNotEmpty(refundOrder.getStoreCardNo())){
                    var dbStoredCard = dbOrder.getCardInfoList().stream().filter(x -> x.getStoreCardNo().equals(refundOrder.getStoreCardNo())).findFirst().orElse(null);
                    if(dbStoredCard != null){
                        dbStoredCard.setRefundStatus(3);//退款失败
                    }
                    dbOrder.getLogs().add(new ConciseOperateLog(refundOrder.getUserID(), refundOrder.getMobile(), LocalDateTime.now(), String.format("储值卡：%s,退款失败：%s", refundOrder.getStoreCardNo(), request.getErrMsg())));
                }else{
                    dbOrder.getLogs().add(new ConciseOperateLog(refundOrder.getUserID(), refundOrder.getMobile(), LocalDateTime.now(), String.format("订单,退款失败：%s", request.getErrMsg())));
                }

            }else{
                //无卡 退款失败
                dbOrder.setOrderStatus(6); //自动退款 退款失败
                dbOrder.getLogs().add(new ConciseOperateLog(refundOrder.getUserID(), refundOrder.getMobile(), LocalDateTime.now(), String.format("订单,退款失败：%s", request.getErrMsg())));
            }
            dbRefundOrder.setRefundStatus(3);//退款失败
            dbRefundOrder.getLogs().add(new ConciseOperateLog(refundOrder.getUserID(), refundOrder.getMobile(), LocalDateTime.now(), String.format("储值卡,退款失败：%s", request.getErrMsg())));
        }
        orderRepository.saveEntity(dbOrder);
        refundOrderRepository.saveEntity(dbRefundOrder);

        return new PayNotifyResponse(1);

    }


    //endregion

    //region

    /**
     * 发票 状态变更
     */
    public Boolean invoiceCenterNotify(InvoiceCenterNotifyRequest request) {

        var order = orderRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("InvoiceNo").is(request.getOrderNo()));
        if (order == null) {
            throw new BizException(0, String.format("单号为:%s的订单未找到", request.getOrderNo()));
        }

        if(order.getInvoiceStatus() != null && request.getInvoiceStatus() != null && order.getInvoiceStatus().intValue() == request.getInvoiceStatus().intValue()){
            return true;
        }
        XHStoredOrder dbOrder = order.CreateEntity();
        dbOrder.setLogs(order.getLogs());
        dbOrder.setInvoiceNo(request.getOrderNo());
        dbOrder.setInvoiceStatus(request.getInvoiceStatus());
        dbOrder.getLogs().add(new ConciseOperateLog(order.getUserID(), "发票中心订阅通知", LocalDateTime.now(), "开票状态变更为：".concat(request.getInvoiceStatusStr())));
        orderRepository.saveEntity(dbOrder);

        return true;

    }

    //endregion

    //region 支付超时 取消订单
    public Boolean orderExpire() {
        CompletableFuture.runAsync( () -> {
            var orders = orderRepository.query(Criteria.where("OrderStatus").is(PayStatusEnum.PAY_UNPAID.getCode()));
            orders = orders.stream().filter(x -> x.getCreateTime().isBefore(LocalDateTime.now().plusMinutes(-15))).collect(Collectors.toList());
            for (var order : orders) {
                if(order.getLogs() == null || order.getLogs().isEmpty()){
                    order.setLogs(new ArrayList<>());
                }
                order.getLogs().add(new ConciseOperateLog(0, "储值卡支付", LocalDateTime.now(), "订单超时未支付，取消订单"));
                XHStoredOrder dbOrder = order.CreateEntity();
                dbOrder.setOrderStatus(PayStatusEnum.PAY_CANCEL.getCode());
                dbOrder.setLogs(order.getLogs());
                orderRepository.saveEntity(dbOrder);

                //释放库存
                if(order.getCardType() != null && Arrays.asList(1, 2).contains(order.getCardType())){
                    valueCardRepository.changeSalesCount(order.getCardActivityID(), -order.getNum());
                }
                //region 回滚积分
                deductionPointRevoke(order.getMallid(), order.getId());
                //endregion

                //region 撤销 券
                deductionCouponRevoke(order.getMallid(), order.getId());
                //endregion
            }

        });

        return true;
    }
    //endregion

    //region 转赠超时 取消转赠
    public Boolean recordExpire() {
        CompletableFuture.runAsync( () -> {
            var records = presentRepository.query(Criteria.where("Status").is(0));
//            var newRecords = records.stream().filter(x -> x.getCreateTime().isBefore(LocalDateTime.now().plusHours(-x.getTransferValidity().intValue()))).collect(Collectors.toList());
            var newRecords = records.stream()
                    .filter(x -> x.getCreateTime()
                            .plusHours(x.getTransferValidity().intValue())
                            .isBefore(LocalDateTime.now()))
                    .collect(Collectors.toList());

            for (var record : newRecords) {
                if(record.getLogs() == null || record.getLogs().isEmpty()){
                    record.setLogs(new ArrayList<>());
                }
                record.getLogs().add(new ConciseOperateLog(0, "提货卡转赠", LocalDateTime.now(), "转赠超时未领取，取消转赠"));
                //取消转赠
                CancelPresentCardPara cancelPresentCardPara = new CancelPresentCardPara(){{
                    setLoginId(record.getMobile());
                    setLoginIdType("mobile");
                    setReChannel("WeChat");
                    setCardNo(record.getStoreCardNo());
                    setRecLoginIdType("mobile");
                    setRecLoginId(record.getRecMobile());
                }};

                var cancelPresentRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                    setMallID(record.getMallid());
                    setMethod("CancelPresentCard");
                    setArgs(new ArrayList<>() {{
                        add(JSON.toJSONString(cancelPresentCardPara));
                    }});
                }});

                if(cancelPresentRes.getCode() == 1){
                    XHStoredCardPresentRecord dbRecord = record.CreateEntity();
                    dbRecord.setStatus(4);
                    dbRecord.setLogs(record.getLogs());
                    presentRepository.saveEntity(dbRecord);

                    //region 转增成功 增加统计值 / 转增取消，还原统计值

                    int presentYear = record.getCreateTime().getYear();
                    int presentMonth = record.getCreateTime().getMonthValue();
                    long amountInCents = -(long)(record.getDisplayAmount().doubleValue() * 100); // 转换为分 还原

                    //转增人
                    statisticsRepository.incrementUserAmountStatisticsById(record.getMallid(), record.getUserID(), presentYear, presentMonth, amountInCents);
                    //被转增人
                    statisticsRepository.incrementUserAmountStatisticsByMobile(record.getMallid(), record.getRecMobile(), presentYear, presentMonth, amountInCents);
                    //endregion

                }

            }

        });
        return true;
    }
    //endregion

    //region 支付 中间页接口
    /**
     * 支付订单信息查询
     * @param request
     * @return
     */
    //region 支付单信息查询 - 获取可扣款通用卡信息
    public BizResult<GetPayOrderInfoResponse> getPayOrderInfo(GetPayOrderInfoRequest request) {
        var response = new GetPayOrderInfoResponse();
        List<CardExtInfoModel>  cardExtInfoList = new ArrayList<>();

        //通过UID，查用户手机号
        var userCModel= getCurrUser(new BaseUserIdRequest(){{
            setMallID(request.getMallID());
            setUserId(request.getUserID());
        }}, true);

        //通过手机号，查卡
        QryBindCardListPara qryBindCardListPara = new QryBindCardListPara(){{
            setLoginId(userCModel.getMobile());
            setLoginIdType("mobile");
            setReChannel("WeChat");
            setCpType("CARD");
            setIsPager("N");
            setInvalidCard("N");
        }};
        var qryCardRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("QryBindCardList");
            setArgs(new ArrayList<>() {{
                add(JSON.toJSONString(qryBindCardListPara));
            }});
        }});
        if (qryCardRes.getCode() != 1 || qryCardRes.getData() == null){
            if(StringUtils.isNotEmpty(qryCardRes.getMessage()) && qryCardRes.getMessage().equals("持卡人不存在")){
                return new BizResult<>(1011, "持卡人不存在");
            }
            return new BizResult<>(0, qryCardRes.getMessage());

        }
        var cardRes = qryCardRes.getFormatData(QryBindCardListRes.class);
        if(cardRes == null || CollectionUtils.isEmpty(cardRes.getCardExtInfo())){
            return new BizResult<>(1011, "未查询到可用储值卡");

        }
        cardExtInfoList = ModelConverterUtil.toVos(cardRes.getCardExtInfo(), CardExtInfoModel.class);
        if(CollectionUtils.isEmpty(cardExtInfoList)){
            return new BizResult<>(1011, "未查询到可用储值卡");
        }

        //过滤卡 type
        List<String> binList = new ArrayList<>();
        for (var item : cardExtInfoList) {
            if(StringUtils.isNotEmpty(item.getCardLever()) && StringUtils.isNotEmpty(item.getCardNo())){
                if(item.getCardLever().equals("P")){
                    item.setCardType(0);
                }else{
                    if(item.getCardNo().length() > 11){
                        var binID = item.getCardNo().substring(0, 11);
                        binList.add(binID);
                        item.setCardBin(binID);
                    }
                }
            }
        }
        if(!CollectionUtils.isEmpty(binList)){
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ProductBinID").in(binList);//.and("ShopInfoList").elemMatch(Criteria.where("Id").is(shoppingInfo.ShopID));
            var cardInfoList = valueCardRepository.query(criteria);
            if(!CollectionUtils.isEmpty(cardInfoList)){
                for (var res : cardExtInfoList) {
                    var cardInfo = cardInfoList.stream().filter(x -> x.getProductBinID().equals(res.getCardBin())).findFirst().orElse(null);
                    if(cardInfo != null){
                        res.setCardType(cardInfo.getCardType());
                    }
                }
            }
        }
        var cardExtList = cardExtInfoList.stream().filter(x -> x.getCardType() != null && x.getCardType().intValue() != 2)
                .filter(x -> {
                    String cardBalance = x.getCardBalance();
                    if (StringUtils.isEmpty(cardBalance)) {
                        return false;
                    }
                    try {
                        return Double.parseDouble(cardBalance) > 0;
                    } catch (NumberFormatException e) {
                        return false;
                    }
                }).collect(Collectors.toList());
        if(CollectionUtils.isEmpty(cardExtList)){
            return new BizResult<>(0, "未查询到可用储值卡");
        }

        response.setCardExtInfo(cardExtList);
        BigDecimal totalAmount = BigDecimal.ZERO;
        for (var cardItem : cardExtList) {
            BigDecimal balance = new BigDecimal(cardItem.getCardBalance());
            totalAmount = totalAmount.add(balance);
        }
        String tAmount = totalAmount.setScale(2, RoundingMode.HALF_UP).toString();
        response.setTotalAmount(tAmount);

        //通过order no查支付单详情，拿到金额，过期时间
        PayOrderInfoRequest payOrderRequest = new PayOrderInfoRequest();
        payOrderRequest.setMallId(request.getMallID());
        payOrderRequest.setUserId(request.getUserID());
        payOrderRequest.setOrderId(request.getOrderNo());
        PaymentBaseResponse<CombineOrderInfoResponse> payResponse = clientPay.GetOrderInfo(payOrderRequest);
        //检查response
        if (payResponse == null) {
            return new BizResult<>(0, payResponse.getMessage());

        }
        if (payResponse.getCode() != 1) {
            return new BizResult<>(payResponse.getCode(), payResponse.getMessage());

        }
        if (payResponse.getData() == null) {
            return new BizResult<>(0, "未知异常");

        }
        var payResponseData = payResponse.getData();
        if(payResponseData.getState() == null || (payResponseData.getState() != 1 && payResponseData.getState() != 2)){
            return new BizResult<>(0, "当前订单状态异常");

        }
        if(payResponseData.getUserId() != request.getUserID()){
            return new BizResult<>(0, "用户下单身份变更");
        }

        response.setPayOrderId(payResponseData.getPayOrderId());
        response.setOrderNo(payResponseData.getOrderNo());
        response.setAmount(payResponseData.getAmount());
        response.setState(payResponseData.getState());
        response.setOrderType(payResponseData.getOrderType());
        response.setOrderTitle(payResponseData.getOrderTitle());
        response.setTransactionId(payResponseData.getTransactionId());
        response.setPayChannel(payResponseData.getPayChannel());
        response.setExpireSeconds(payResponseData.getExpireSeconds());
        DateTimeFormatter df = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        response.setPaymentTime(LocalDateTime.parse(payResponseData.getPaymentTime().replace("T", " "), df));
        response.setReturnUrl(payResponseData.getReturnUrl());
        response.setUserId(payResponseData.getUserId());
        response.setServiceTime(LocalDateTime.parse(payResponseData.getServiceTime().replace("T", " "), df));
        response.setExpireTime(LocalDateTime.parse(payResponseData.getExpireTime().replace("T", " "), df));

        return new BizResult<>(1, "", response);
    }

    //endregion

    //region 多渠道扣款接口（V1）仅支持通用卡扣款
    /**
     * 支付订单 扣款接口
     */
    public Boolean payOrderCardConsume(PayOrderCardConsumeRequest request) {

        if(StringUtils.isEmpty(request.getOrderNo()) || StringUtils.isEmpty(request.getOrderTime()) || StringUtils.isEmpty(request.getOrderPwd())){
            throw new BizException(-2, "参数异常");
        }
        if(CollectionUtils.isEmpty(request.getCardNoList()) || request.getUserID() <= 0){
            throw new BizException(-2, "参数异常");
        }
        //通过UID，查用户手机号
        var userCModel= getCurrUser(new BaseUserIdRequest(){{
            setMallID(request.getMallID());
            setUserId(request.getUserID());
        }}, true);

        //校验密码
        Criteria where = Criteria.where("UserID").is(request.getUserID());
        var dbUser = userRepository.queryOne(where);
        if(dbUser == null){
            throw new BizException(0, "未查询到该用户储值卡");
        }
        if( StringUtils.isEmpty(dbUser.getCardPwd())){
            throw new BizException(1001, "未设置支付密码");
        }

        try {
            //入参密码 解密
            var dbPwd = AESDecryptDemo(dbUser.getCardPwd(), AES_KEY);
            var md5Str = String.format("%s_%s_%s",request.getOrderNo(), dbPwd, String.join("", request.getCardNoList()));
            var md5Pwd = DigestUtils.md5DigestAsHex(md5Str.getBytes());
            //校验输入密码
            if(!md5Pwd.equals(request.getOrderPwd())){
                throw new BizException(0, "支付密码输入错误");
            }
//            //加密，生成密文
//            var inputPwd = AESEncryptDemo(request.getOrderPwd(),AES_KEY);

        }catch (Exception ex){
            throw new BizException(0, "支付密码校验失败");
        }

        //通过order no查支付单详情，拿到金额，过期时间
        PayOrderInfoRequest payOrderRequest = new PayOrderInfoRequest();
        payOrderRequest.setMallId(request.getMallID());
        payOrderRequest.setUserId(request.getUserID());
        payOrderRequest.setOrderId(request.getOrderNo());
        PaymentBaseResponse<CombineOrderInfoResponse> payResponse = clientPay.GetOrderInfo(payOrderRequest);
        //检查response
        if (payResponse == null) {
            throw new BizException(0, payResponse.getMessage());
        }
        if (payResponse.getCode() != 1) {
            throw new BizException(payResponse.getCode(), payResponse.getMessage());
        }
        if (payResponse.getData() == null) {
            throw new BizException(0, "未知异常");
        }
        var payResponseData = payResponse.getData();
        if(payResponseData.getState() == null || (payResponseData.getState() != 1 && payResponseData.getState() != 2)){
            throw new BizException(0, "当前订单状态异常");
        }
        if(payResponseData.getUserId() != request.getUserID()){
            throw new BizException(0, "用户下单身份变更");
        }

//        DateTimeFormatter df = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
//        LocalDateTime payTime = LocalDateTime.now();
//        try {
//            String orderTimeStr = URLDecoder.decode(request.getOrderTime(), "UTF-8");
//            payTime = LocalDateTime.parse(orderTimeStr.replace("T", " "), df);
//        }catch (Exception exception){   }

        //扣款
        LocalDateTime finalPayTime = LocalDateTime.now();
        MultiChannelCardConsumePara consumePara = new MultiChannelCardConsumePara(){{
            setLoginId(userCModel.getMobile());
            setLoginIdType("mobile");
            setReChannel("WeChat");
            setBillNo(request.getOrderNo());
            setBuyChannel("WEIXIN");
            setSource("WECHATAPPLET");
//            setMerId("");
            setTxnTime(DateTimeUtil.getLocalDateTimeToStr(finalPayTime, "HHmmss"));
            setTxnDate(DateTimeUtil.getLocalDateTimeToStr(finalPayTime, DateTimeUtil.YEAR_MONTH_DAY_FORMAT));
            setTotalAmount(payResponseData.getAmount().toString());
            setCardNos(String.join("-", request.getCardNoList()));
        }};

//        //通过支付单ID，查商户ID
//        GetShopPayAmountByOrderRequest orderRequest = new GetShopPayAmountByOrderRequest();
//        var shopInfoRes = shoppingClient.GetShopPayAmountByOrder(orderRequest);
//        if (shopInfoRes.getCode()!=1) {
//            throw new BizException(shopInfoRes.getCode(), "订单商户信息异常");
//        }
//        if (CollectionUtils.isEmpty(shopInfoRes.getData())) {
//            throw new BizException(0, "订单商户信息异常");
//        }
//        //通过商户ID，查 第三方 Code
//        var shoppingInfo = shopInfoRes.getData().stream().findFirst().orElse(null);
//        if(shoppingInfo != null){
//            GetThirdCodeByShopIDParam shopIDParam = new GetThirdCodeByShopIDParam();
//            shopIDParam.MallID = request.getMallID();
//            shopIDParam.ThirdType = 2;
//            shopIDParam.TPSTID = "";
//            shopIDParam.ShopID = shoppingInfo.ShopID;
//            var shopCodeRes = openServiceClient.GetThirdCodeByShopID(shopIDParam);
//            if (shopCodeRes.getCode()!=1) {
//                throw new BizException(shopCodeRes.getCode(), "未查到订单商户Code");
//            }
//            if (CollectionUtils.isEmpty(shopCodeRes.getData())) {
//                throw new BizException(0, "未查到订单商户Code");
//            }
//            var shopCodeInfo = shopCodeRes.getData().stream().findFirst().orElse(null);
//            if(shopCodeInfo != null){
//                consumePara.setMerId(shopCodeInfo.ShopCode);
//            }
//        }
//        if(StringUtils.isEmpty(consumePara.getMerId())){
//            throw new BizException(0, "未查到订单商户Code");
//        }

        var consumeRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("MultiChannelCardConsume");
            setArgs(new ArrayList<>() {{
                add(JSON.toJSONString(consumePara));
            }});
        }});
        if (consumeRes.getCode() != 1 || consumeRes.getData() == null){
            throw new BizException(0, consumeRes.getMessage());
        }
        var cardRes = consumeRes.getFormatData(MultiChannelCardConsumeRes.class);
        if(cardRes == null || !cardRes.getCode().equals("00") || cardRes.getMultiCardAutoConsumeData() == null){
            throw new BizException(0, "扣款失败，支付失败");
        }

        //通过order no查支付单详情，拿到金额，过期时间
        PayCallbackCommonRequest commonRequest = new PayCallbackCommonRequest();
        commonRequest.setChannel("63");
        String notifyStr = String.format("%s##%s##{}##%s", request.getOrderNo(), request.getVersion(), consumeRes.getData());
        commonRequest.setNotifyStr(notifyStr);
        PaymentBaseResponse<PayCallbackCommonResponse> callbackCommonResponse = clientPay.PayCallbackCommon(commonRequest);
//        //检查response
//        if (callbackCommonResponse == null) {
//            throw new BizException(0, callbackCommonResponse.getMessage());
//        }
//        if (callbackCommonResponse.getCode() != 1) {
//            throw new BizException(callbackCommonResponse.getCode(), callbackCommonResponse.getMessage());
//        }
//        if (callbackCommonResponse.getData() == null) {
//            throw new BizException(0, "未知异常");
//        }
        return true;
    }

    //endregion


    /**
     * 查询卡类型
     */
    public List<GetCardTypeByBinNoResponse> getCardTypeByBinNo(GetCardTypeByBinNoRequest request) {

        List<GetCardTypeByBinNoResponse> result = new ArrayList<>();
        List<String> binList = new ArrayList<>();
        if(!CollectionUtils.isEmpty(request.getCardList())){
            for (var item : request.getCardList()) {
                if(StringUtils.isNotEmpty(item.getCardLever()) && StringUtils.isNotEmpty(item.getCardNo())){
                    GetCardTypeByBinNoResponse response = new GetCardTypeByBinNoResponse();
                    response.setCardNo(item.getCardNo());
                    if(item.getCardLever().equals("P")){
                        response.setCardType(0);
                    }else{
                        if(item.getCardNo().length() > 11){
                            var binID = item.getCardNo().substring(0, 11);
                            binList.add(binID);
                            response.setCardBin(binID);
                        }
                    }
                    result.add(response);
                }
            }
            if(!CollectionUtils.isEmpty(binList)){
                Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ProductBinID").in(binList);
                var cardInfoList = valueCardRepository.query(criteria);
                if(!CollectionUtils.isEmpty(cardInfoList)){
                    for (var res : result) {
                        var cardInfo = cardInfoList.stream().filter(x -> x.getProductBinID().equals(res.getCardBin())).findFirst().orElse(null);
                        if(cardInfo != null){
                            res.setCardType(cardInfo.getCardType());
                        }
                    }
                }
            }
        }

        return result;
    }

    //endregion 支付中间页


    //region 订单奖励明细扩展
    public Boolean orderRewardJob() {
        CompletableFuture.runAsync(()->{

            LocalDateTime now = LocalDateTime.now(); // DateTimeUtil.getLocalDateTimeFromStr("2024-01-10 16:23:55","yyyy-MM-dd HH:mm:ss");//
            LocalDateTime yesterday = now.minusDays(1);
            LocalDateTime startTime = LocalDateTime.of(yesterday.toLocalDate(), LocalTime.of(0,0,0));
            LocalDateTime endTime = LocalDateTime.of(yesterday.toLocalDate(), LocalTime.of(23,59,59));
            Criteria orderCriteria = Criteria.where(DBConsts.CREATE_TIME).gte(startTime).lte(endTime).and("RewardStatus").in(1,2);
            long orderCount = orderRepository.count(orderCriteria);
            if(orderCount > 0){
                int pageSize = 1000;
                int pageNumber = (int) (orderCount / pageSize);
                if(orderCount % pageSize != 0){
                    pageNumber ++;
                }
                for (int pageIndex = 1; pageIndex <= pageNumber; pageIndex++) {
                    Query orderQuery = new Query(orderCriteria);
                    orderQuery.skip((pageIndex - 1) * pageSize);
                    orderQuery.limit(pageSize);
                    orderQuery.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

                    List<XHStoredOrder> orderList = orderRepository.query(orderQuery);
                    if(!CollectionUtils.isEmpty(orderList)){
                        // 使用Stream API提取不重复的orderNo
                        List<String> uniqueOrderNos = orderList.stream()
                                .map(XHStoredOrder::getOrderNo) // 将record转换为orderNo
                                .distinct() // 去除重复项
                                .collect(Collectors.toList()); // 收集最终结果

                        //查询相关奖励订单
                        List<XHRewardRecord> rewardRecordList = rewardRecordRepository.getRewardListByOrderNoList(uniqueOrderNos);

                        // 使用Stream API提取不重复的ruleID
                        List<Long> uniqueRuleIDs = rewardRecordList.stream().filter(xhRewardRecord -> xhRewardRecord.getType().equals(2))
                                .map(XHRewardRecord::getRuleID)
                                .distinct() // 去除重复项
                                .collect(Collectors.toList()); // 收集最终结果

                        //查询相关 券
                        List<GetRuleListByIDReponse> couponList = new ArrayList<>();
                        if(!CollectionUtils.isEmpty(uniqueRuleIDs)){
                            var couponDetail = clientCoupon.GetRuleListByIDs(
                                    new GetRuleListByIDRequest() {{
                                        RuleIDs = uniqueRuleIDs;
                                    }}
                            );
                            if (couponDetail.getCode() == 1 && couponDetail.getData() != null && !couponDetail.getData().isEmpty()){
                                couponList.addAll(couponDetail.getData());
                            }
                        }

                        // 使用Stream API提取不重复的cardID
                        List<Long> uniqueCardIDs = rewardRecordList.stream().filter(xhRewardRecord -> xhRewardRecord.getType().equals(3))
                                .map(XHRewardRecord::getCardActID)
                                .distinct() // 去除重复项
                                .collect(Collectors.toList()); // 收集最终结果
                        List<XHStoredValueCard> cardList = new ArrayList<>();
                        if(!CollectionUtils.isEmpty(uniqueCardIDs)){
                            //查询相关 卡
                            Criteria cardCriteria = Criteria.where(DBConsts.ID).in(uniqueCardIDs);
                            List<XHStoredValueCard> valueCards = valueCardRepository.query(cardCriteria);
                            if(!CollectionUtils.isEmpty(valueCards)){
                                cardList.addAll(valueCards);
                            }
                        }

                        if(!CollectionUtils.isEmpty(orderList)){
                            orderRewardInfoRepository.upsertOrderReward(orderList, rewardRecordList, couponList, cardList);
                        }
                    }
                }

            }

        });


        return true;
    }
    //endregion

    //region 支付中心调用

    /**
     * 支付订单信息查询
     * @param request
     * @return
     */
    //region 支付单信息查询 - 可用扣款提货卡信息查询（通用卡+品类卡）

    public BizResult<GetPayOrderInfoResponse> getPayOrderInfoV2(GetPayOrderInfoRequest request) {
        var response = new GetPayOrderInfoResponse();
        List<CardExtInfoModel>  cardExtInfoList = new ArrayList<>();

        //通过UID，查用户手机号
        var userCModel= getCurrUser(new BaseUserIdRequest(){{
            setMallID(request.getMallID());
            setUserId(request.getUserID());
        }}, true);

        //通过支付单ID，查商户ID
        GetShopPayAmountByOrderRequest orderRequest = new GetShopPayAmountByOrderRequest();
        orderRequest.setPayOrderID(request.getOrderNo());
        orderRequest.setMallID(request.getMallID());
        var shopInfoRes = shoppingClient.GetShopPayAmountByOrder(orderRequest);
        if (shopInfoRes.getCode()!=1) {
            throw new BizException(shopInfoRes.getCode(), "订单商户信息异常");
        }
        if (CollectionUtils.isEmpty(shopInfoRes.getData())) {
            throw new BizException(0, "订单商户信息异常");
        }
        List<Integer> shopIDList = shopInfoRes.getData().stream().map(x -> x.ShopID).collect(Collectors.toList());
        if(CollectionUtils.isEmpty(shopIDList)){
            throw new BizException(0, "订单商户信息异常");
        }

        //通过手机号，查卡
        QryBindCardListPara qryBindCardListPara = new QryBindCardListPara(){{
            setLoginId(userCModel.getMobile());
            setLoginIdType("mobile");
            setReChannel("WeChat");
            setCpType("CARD");
            setIsPager("N");
            setInvalidCard("N");
        }};
        var qryCardRes = trdApiClient.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("QryBindCardList");
            setArgs(new ArrayList<>() {{
                add(JSON.toJSONString(qryBindCardListPara));
            }});
        }});
        if (qryCardRes.getCode() != 1 || qryCardRes.getData() == null){
            if(StringUtils.isNotEmpty(qryCardRes.getMessage()) && qryCardRes.getMessage().equals("持卡人不存在")){
                return new BizResult<>(1011, "持卡人不存在");
            }
            return new BizResult<>(0, qryCardRes.getMessage());
        }
        var cardRes = qryCardRes.getFormatData(QryBindCardListRes.class);
        if(cardRes == null || CollectionUtils.isEmpty(cardRes.getCardExtInfo())){
            return new BizResult<>(1011, "未查询到可用储值卡");

        }
        cardExtInfoList = ModelConverterUtil.toVos(cardRes.getCardExtInfo(), CardExtInfoModel.class);
        if(CollectionUtils.isEmpty(cardExtInfoList)){
            return new BizResult<>(1011, "未查询到可用储值卡");
        }

        //过滤卡 type
        List<String> binList = new ArrayList<>();
        for (var item : cardExtInfoList) {
            if(StringUtils.isNotEmpty(item.getCardLever()) && StringUtils.isNotEmpty(item.getCardNo())){
                if(item.getCardLever().equals("P")){
                    item.setCardType(0);
                }else{
                    if(item.getCardNo().length() > 11){
                        var binID = item.getCardNo().substring(0, 11);
                        binList.add(binID);
                        item.setCardBin(binID);
                    }
                }
            }
        }
        if(!CollectionUtils.isEmpty(binList)){
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ProductBinID").in(binList).orOperator(
                    Criteria.where("CardType").in(0,1), Criteria.where("CardType").is(2).and("ShopInfoList").elemMatch(Criteria.where("Id").in(shopIDList))
            );
            var cardInfoList = valueCardRepository.query(criteria);
            if(!CollectionUtils.isEmpty(cardInfoList)){
                for (var res : cardExtInfoList) {
                    var cardInfo = cardInfoList.stream().filter(x -> x.getProductBinID().equals(res.getCardBin())).findFirst().orElse(null);
                    if(cardInfo != null){
                        res.setCardType(cardInfo.getCardType());
                    }
                }
            }
        }
        var cardExtList = cardExtInfoList.stream().filter(x -> x.getCardType() != null).collect(Collectors.toList());
        if(CollectionUtils.isEmpty(cardExtList)){
            return new BizResult<>(0, "未查询到可用储值卡");

        }

        response.setCardExtInfo(cardExtList);
        BigDecimal totalAmount = BigDecimal.ZERO;
        for (var cardItem : cardExtList) {
            BigDecimal balance = new BigDecimal(cardItem.getCardBalance());
            totalAmount = totalAmount.add(balance);
        }
        String tAmount = totalAmount.setScale(2, RoundingMode.HALF_UP).toString();
        response.setTotalAmount(tAmount);

        //通过order no查支付单详情，拿到金额，过期时间
        PayOrderInfoRequest payOrderRequest = new PayOrderInfoRequest();
        payOrderRequest.setMallId(request.getMallID());
        payOrderRequest.setUserId(request.getUserID());
        payOrderRequest.setOrderId(request.getOrderNo());
        PaymentBaseResponse<CombineOrderInfoResponse> payResponse = clientPay.GetOrderInfo(payOrderRequest);
        //检查response
        if (payResponse == null) {
            return new BizResult<>(0, payResponse.getMessage());

        }
        if (payResponse.getCode() != 1) {
            return new BizResult<>(payResponse.getCode(), payResponse.getMessage());

        }
        if (payResponse.getData() == null) {
            return new BizResult<>(0, "未知异常");

        }
        var payResponseData = payResponse.getData();
        if(payResponseData.getState() == null || (payResponseData.getState() != 1 && payResponseData.getState() != 2)){
            return new BizResult<>(0, "当前订单状态异常");

        }
        if(payResponseData.getUserId() != request.getUserID()){
            return new BizResult<>(0, "用户下单身份变更");
        }

        response.setPayOrderId(payResponseData.getPayOrderId());
        response.setOrderNo(payResponseData.getOrderNo());
        response.setAmount(payResponseData.getAmount());
        response.setState(payResponseData.getState());
        response.setOrderType(payResponseData.getOrderType());
        response.setOrderTitle(payResponseData.getOrderTitle());
        response.setTransactionId(payResponseData.getTransactionId());
        response.setPayChannel(payResponseData.getPayChannel());
        response.setExpireSeconds(payResponseData.getExpireSeconds());
        DateTimeFormatter df = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        response.setPaymentTime(LocalDateTime.parse(payResponseData.getPaymentTime().replace("T", " "), df));
        response.setReturnUrl(payResponseData.getReturnUrl());
        response.setUserId(payResponseData.getUserId());
        response.setServiceTime(LocalDateTime.parse(payResponseData.getServiceTime().replace("T", " "), df));
        response.setExpireTime(LocalDateTime.parse(payResponseData.getExpireTime().replace("T", " "), df));

        return new BizResult<>(1, "", response);
    }

    //endregion

    /**
     * 支付订单 扣款接口 V2（支持 品类卡）
     */
    //region 多渠道扣款接口（V2）同时支持品类卡扣款
    public Boolean payOrderCardConsumeV2(PayOrderCardConsumeRequest request) {

        if(StringUtils.isEmpty(request.getOrderNo()) || StringUtils.isEmpty(request.getOrderTime()) || StringUtils.isEmpty(request.getOrderPwd())){
            throw new BizException(-2, "参数异常");
        }
        if(CollectionUtils.isEmpty(request.getCardNoList()) || request.getUserID() <= 0){
            throw new BizException(-2, "参数异常");
        }

        //通过UID，查用户手机号
        var userCModel= getCurrUser(new BaseUserIdRequest(){{
            setMallID(request.getMallID());
            setUserId(request.getUserID());
        }}, true);

        //校验密码
        Criteria where = Criteria.where("UserID").is(request.getUserID());
        var dbUser = userRepository.queryOne(where);
        if(dbUser == null){
            throw new BizException(0, "未查询到该用户储值卡");
        }
        if( StringUtils.isEmpty(dbUser.getCardPwd())){
            throw new BizException(1001, "未设置支付密码");
        }

        try {
            //入参密码 解密
            var dbPwd = AESDecryptDemo(dbUser.getCardPwd(), AES_KEY);
            var md5Str = String.format("%s_%s_%s",request.getOrderNo(), dbPwd, String.join("", request.getCardNoList()));
            var md5Pwd = DigestUtils.md5DigestAsHex(md5Str.getBytes());
            //校验输入密码
            if(!md5Pwd.equals(request.getOrderPwd())){
                throw new BizException(0, "支付密码输入错误");
            }
        }catch (Exception ex){
            throw new BizException(0, "支付密码校验失败");
        }

//        ThreadPoolExecutor threadPoolExecutor = new ThreadPoolExecutor(3, 3, 5L, TimeUnit.SECONDS, new LinkedBlockingDeque<>());

        //通过支付单ID，查商户ID //通过订单查商户信息
        Future<BaseResponse<List<GetShopPayAmountModel>>> shopInfoFuture = threadPoolExecutor.submit(new Callable() {
            @Override
            public BaseResponse<List<GetShopPayAmountModel>> call() throws Exception {
                GetShopPayAmountByOrderRequest orderRequest = new GetShopPayAmountByOrderRequest();
                orderRequest.setPayOrderID(request.getOrderNo());
                orderRequest.setMallID(request.getMallID());
                var shopInfoRes = shoppingClient.GetShopPayAmountByOrder(orderRequest);
                return shopInfoRes;
            }
        });
        //通过卡号，查卡类型及余额   //通过手机号，查卡
        Future<List<CardExtShopInfoModel>> cardExtInfoListFuture = threadPoolExecutor.submit(new Callable() {
            @Override
            public List<CardExtShopInfoModel> call() throws Exception {
                QryBindCardListPara qryBindCardListPara = new QryBindCardListPara(){{
                    setLoginId(userCModel.getMobile());
                    setLoginIdType("mobile");
                    setReChannel("WeChat");
                    setCpType("CARD");
                    setIsPager("N");
                    setInvalidCard("N");
                }};
                var qryCardRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                    setMallID(request.getMallID());
                    setMethod("QryBindCardList");
                    setArgs(new ArrayList<>() {{
                        add(JSON.toJSONString(qryBindCardListPara));
                    }});
                }});
                if (qryCardRes.getCode() != 1 || qryCardRes.getData() == null){
                    return null;
                }
                var cardRes = qryCardRes.getFormatData(QryBindCardListRes.class);
                if(cardRes == null || CollectionUtils.isEmpty(cardRes.getCardExtInfo())){
                    return null;
                }
                List<CardExtShopInfoModel> cardExtInfoList = ModelConverterUtil.toVos(cardRes.getCardExtInfo(), CardExtShopInfoModel.class);
                if(CollectionUtils.isEmpty(cardExtInfoList)){
                    return null;
                }
                return cardExtInfoList;
            }
        });

        //通过支付单ID，支付单详情，拿到金额，过期时间
        Future<PaymentBaseResponse<CombineOrderInfoResponse>> payOrderFuture = threadPoolExecutor.submit(new Callable() {
            @Override
            public PaymentBaseResponse<CombineOrderInfoResponse> call() throws Exception {
                PayOrderInfoRequest payOrderRequest = new PayOrderInfoRequest();
                payOrderRequest.setMallId(request.getMallID());
                payOrderRequest.setUserId(request.getUserID());
                payOrderRequest.setOrderId(request.getOrderNo());
                PaymentBaseResponse<CombineOrderInfoResponse> payResponse = clientPay.GetOrderInfo(payOrderRequest);
                return payResponse;
            }
        });

        try {

            //校验 shop info
            var shopInfoRes = shopInfoFuture.get();
            if (shopInfoRes.getCode()!=1) {
                throw new BizException(shopInfoRes.getCode(), "订单商户信息异常");
            }
            if (CollectionUtils.isEmpty(shopInfoRes.getData())) {
                throw new BizException(0, "订单商户信息异常");
            }
            List<Integer> shopIDList = shopInfoRes.getData().stream().map(x -> x.ShopID).collect(Collectors.toList());
            if(CollectionUtils.isEmpty(shopIDList)){
                throw new BizException(0, "订单商户信息异常");
            }
            //
            List<GetShopPayAmountModel> merchants = shopInfoRes.getData();
            // 使用Collections.sort和自定义比较器进行排序
            // 店铺待支付金额排序
            Collections.sort(merchants, new Comparator<GetShopPayAmountModel>() {
                @Override
                public int compare(GetShopPayAmountModel o1, GetShopPayAmountModel o2) {
                    // 比较amount字段
                    return o1.PayAmount.compareTo(o2.PayAmount);
                }
            });

            //检查 card ext into
            var cardExtInfoList = cardExtInfoListFuture.get();
            if(CollectionUtils.isEmpty(cardExtInfoList)){
                throw new BizException(1011, "未查询到可用储值卡");
            }
            //过滤卡 type
            List<String> binList = new ArrayList<>();
            for (var item : cardExtInfoList) {
                if(StringUtils.isNotEmpty(item.getCardLever()) && StringUtils.isNotEmpty(item.getCardNo())){
                    item.setCardBalanceDecimal(new BigDecimal(item.getCardBalance()));
                    if(item.getCardLever().equals("P")){
                        item.setCardType(0);
                    }else{
                        if(item.getCardNo().length() > 11){
                            var binID = item.getCardNo().substring(0, 11);
                            binList.add(binID);
                            item.setCardBin(binID);
                        }
                    }
                }
            }
            if(!CollectionUtils.isEmpty(binList)){
                Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ProductBinID").in(binList).orOperator(
                        Criteria.where("CardType").in(0,1), Criteria.where("CardType").is(2).and("ShopInfoList").elemMatch(Criteria.where("Id").in(shopIDList))
                );
                var cardInfoList = valueCardRepository.query(criteria);
                if(!CollectionUtils.isEmpty(cardInfoList)){
                    for (var res : cardExtInfoList) {
                        var cardInfo = cardInfoList.stream().filter(x -> x.getProductBinID().equals(res.getCardBin())).findFirst().orElse(null);
                        if(cardInfo != null && cardInfo.getCardType() != null){
                            res.setCardType(cardInfo.getCardType());
                            if(!CollectionUtils.isEmpty(cardInfo.getShopInfoList()) && cardInfo.getCardType().equals(2)){
                                //品类卡- 添加 商户信息
                                res.setShopInfoList(cardInfo.getShopInfoList().stream().map(x -> new ShopInfoV2Dto() {{
                                    setCode(x.getCode());
                                    setId(x.getId());
                                    setName(x.getName());
                                }}).collect(Collectors.toList()));
                            }
                        }
                    }
                }
            }
            var cardExtList = cardExtInfoList.stream().filter(x -> x.getCardType() != null).collect(Collectors.toList());
            if(CollectionUtils.isEmpty(cardExtList)){
                throw new BizException(0, "未查询到可用储值卡");
            }
            //过滤
            var cardBalances = cardExtList.stream().filter(cardExtInfoModel -> StringUtils.isNotEmpty(cardExtInfoModel.getCardNo()) && request.getCardNoList().contains(cardExtInfoModel.getCardNo())).collect(Collectors.toList());
            //品类卡
            List<CardExtShopInfoModel> nonNullShopList = cardBalances.stream()
                    .filter(model -> !CollectionUtils.isEmpty(model.getShopInfoList())  && model.getCardType() != null && model.getCardType().equals(2))
                    .sorted(Comparator.comparingInt(model -> model.getShopInfoList().size()))
                    .collect(Collectors.toList());
            //通用卡+主卡
            List<CardExtShopInfoModel> nullShopList = cardBalances.stream()
                    .filter(model -> model.getCardType() != null && Arrays.asList(0, 1).contains(model.getCardType()))
                    .sorted(Comparator.comparing(model -> model.getCardBalance()))
                    .collect(Collectors.toList());
            //可用扣款提货卡
            List<CardExtShopInfoModel> sortedCardBalances = new ArrayList<>(nonNullShopList);
            sortedCardBalances.addAll(nullShopList);

            //检查pay order
            var payResponse = payOrderFuture.get();
            if (payResponse == null) {
                throw new BizException(0, payResponse.getMessage());
            }
            if (payResponse.getCode() != 1) {
                throw new BizException(payResponse.getCode(), payResponse.getMessage());
            }
            if (payResponse.getData() == null) {
                throw new BizException(0, "未知异常");
            }
            var payResponseData = payResponse.getData();
            if(payResponseData.getState() == null || (payResponseData.getState() != 1 && payResponseData.getState() != 2)){
                throw new BizException(0, "当前订单状态异常");
            }
            if(payResponseData.getUserId() != request.getUserID()){
                throw new BizException(0, "用户下单身份变更");
            }
//            DateTimeFormatter df = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
//            LocalDateTime payTime = LocalDateTime.now();
//            try {
//                String orderTimeStr = URLDecoder.decode(request.getOrderTime(), "UTF-8");
//                payTime = LocalDateTime.parse(orderTimeStr.replace("T", " "), df);
//            }catch (Exception exception){   }

            // 支付订单 ， 支付信息入表， 返回银商支付结果 // 0 支付异常，查询支付结果，1 支付成功， 2 支付失败
            List<Callable<Tuple3<String, Integer, MultiChannelCardConsumeRes>>> remainingTask = payOrder(userCModel, payResponseData, merchants, sortedCardBalances);

            if(CollectionUtils.isEmpty(remainingTask)){
                throw new BizException(0, "支付失败，卡余额不足");
            }

            //创建 线程池，用户 批量 扣款操作
            try {
                // 创建一个线程池
//                ThreadPoolExecutor executor = (ThreadPoolExecutor) Executors.newFixedThreadPool(remainingTask.size());
                try {
                    // 并发执行任务
                    List<Future<Tuple3<String, Integer, MultiChannelCardConsumeRes>>> futureResults = threadPoolExecutor.invokeAll(remainingTask);
                    List<String> orderSuccessList = new ArrayList<>();
                    // 处理任务结果
                    for (Future<Tuple3<String, Integer, MultiChannelCardConsumeRes>> futureResult : futureResults) {
                        try {
                            Tuple3<String, Integer, MultiChannelCardConsumeRes> data = futureResult.get();
                            if(data.getT2() == 0) {
                                //其中一个任务支付异常，查
                                //region 查询 3rd QueryOrderTxn
                                QueryOrderTxnRequest orderTxnRequest = new QueryOrderTxnRequest(){{
                                    setOrderId(data.getT1());
                                    setLoginId(userCModel.getMobile());
                                }};
                                var orderTxnRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                                    setMallID(request.getMallID());
                                    setMethod("QueryOrderTxn");
                                    setArgs(new ArrayList<>() {{
                                        add(JSON.toJSONString(orderTxnRequest));
                                    }});
                                }});
                                if(orderTxnRes.getCode() == 1 && orderTxnRes.getData() != null){
                                    //支付成功
                                    ConciseOperateLog log =  new ConciseOperateLog(userCModel.getID(), userCModel.getNickName(), LocalDateTime.now(), "异常订单查询，支付成功");
                                    paymentOrderInfoRepository.changePayStatus(request.getMallID(), data.getT1(), 3, log);
                                    orderSuccessList.add(data.getT1());
                                }
                            }
                            else if (data.getT2() == 1) {
                                orderSuccessList.add(data.getT1());
                            }else if(data.getT2() == 2){
                                //支付失败
                            }
                        } catch (ExecutionException e) {
                            e.printStackTrace();
                            break;
                        }
                    }

                    //执行退款
                    if(orderSuccessList.size() != futureResults.size()){
                        //orderSuccess 中的订单，退款
                        if(!CollectionUtils.isEmpty(orderSuccessList)){

                            CompletableFuture.runAsync(() -> {

                                for (var orderNo : orderSuccessList) {
                                    var paymentOrder = paymentOrderInfoRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("OrderNo").is(orderNo).and("Status").in(0,3));
                                    if(paymentOrder != null){
                                        //创建退款单
                                        var refundOrderInfo = createRefundOrder(paymentOrder, paymentOrder.getPayAmount().doubleValue(), "", 2);

                                        IprfByOrderIdRequest refundByOrderIdRequest = new IprfByOrderIdRequest();
                                        refundByOrderIdRequest.setOrderId(paymentOrder.getOrderNo());
                                        refundByOrderIdRequest.setRequestNo(refundOrderInfo.getRefundOrderNo());
                                        refundByOrderIdRequest.setAmount(paymentOrder.getPayAmount().toString());

                                        var refundRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                                            setMallID(request.getMallID());
                                            setMethod("IprfByOrderId");
                                            setArgs(new ArrayList<>() {{
                                                add(JSON.toJSONString(refundByOrderIdRequest));
                                            }});
                                        }});
                                        if(refundRes.getCode() == 1 && refundRes.getData() != null){
                                            var cardRes = refundRes.getFormatDataList(IprfByOrderIdResponse.class);
                                            if(!CollectionUtils.isEmpty(cardRes)){
                                                ConciseOperateLog log =  new ConciseOperateLog(userCModel.getID(), userCModel.getNickName(), LocalDateTime.now(), "整单支付扣款失败，自动退款成功");
                                                refundPaymentOrderRepository.changeRefundStatus(refundOrderInfo.getId(), 1, log);
                                                paymentOrderInfoRepository.changePaymentOrder(paymentOrder.getId(), paymentOrder.getRefundableAmountLong(), false, log);
                                                continue;
                                            }
                                        }
                                        ConciseOperateLog log =  new ConciseOperateLog(refundOrderInfo.getUserID(), "", LocalDateTime.now(), "自动退款失败");
                                        refundPaymentOrderRepository.changeRefundStatus(refundOrderInfo.getId(), 3, log);
                                        paymentOrderInfoRepository.changePayStatus(paymentOrder.getId(), paymentOrder.getOrderNo(), null, log);
                                    }
                                }
                            });
                        }

                        throw new BizException(0, "扣款失败，支付失败");
                    }

                    //执行成功
                    //通过order no查支付单详情，拿到金额，过期时间
                    PayCallbackCommonRequest commonRequest = new PayCallbackCommonRequest();
                    commonRequest.setChannel("63");
                    String notifyStr = String.format("%s##%s##{}##%s", request.getOrderNo(), request.getVersion(), "");
                    commonRequest.setNotifyStr(notifyStr);
                    PaymentBaseResponse<PayCallbackCommonResponse> callbackCommonResponse = clientPay.PayCallbackCommon(commonRequest);

                } catch (Exception ex) {
                    throw new BizException(0, ex.getMessage());

                } finally {
                    // 关闭线程池
//                    executor.shutdown();
                }

            } catch (Exception ex) {
                throw new BizException(0, ex.getMessage());

            }


        } catch (Exception ex) {
            throw new BizException(0, ex.getMessage());

        }finally {
            //关闭线程
//            threadPoolExecutor.shutdown();
        }

        return true;
    }

    public List<Callable<Tuple3<String, Integer, MultiChannelCardConsumeRes>>> payOrder(UserCModel userCModel, CombineOrderInfoResponse payOrderInfo, List<GetShopPayAmountModel> merchants, List<CardExtShopInfoModel> cardBalances) {
        BigDecimal remainingTotal = payOrderInfo.getAmount();
        List<Callable<Tuple3<String, Integer, MultiChannelCardConsumeRes>>> tasks = new ArrayList<>();

        for(GetShopPayAmountModel merchant : merchants){
            if(merchant.PayAmount != null && merchant.PayAmount > 0 ){
                for(CardExtShopInfoModel cardBalance : cardBalances){
                    if (CollectionUtils.isEmpty(cardBalance.getShopInfoList()) || cardBalance.getShopInfoList().stream().anyMatch(x -> x.getId() == merchant.ShopID.intValue())) {
                        if (merchant.PayAmount > 0 && cardBalance.getCardBalanceDecimal().compareTo(BigDecimal.ZERO) > 0) {

                            BigDecimal amountToPay = getMinimumAmountToPay(cardBalance.getCardBalanceDecimal(), BigDecimal.valueOf(merchant.PayAmount));
                            BigDecimal cardBalanceRemaining = cardBalance.getCardBalanceDecimal().subtract(amountToPay);
                            // 使用 BigDecimal 来进行准确的数值计算
                            BigDecimal merchantBalanceRemaining = BigDecimal.valueOf(merchant.PayAmount).subtract(amountToPay);

                            cardBalance.setCardBalanceDecimal(cardBalanceRemaining);
                            merchant.PayAmount = merchantBalanceRemaining.doubleValue();
                            remainingTotal = remainingTotal.subtract(amountToPay);


                            //创建 扣款 任务
                            tasks.add(new Callable() {
                                @Override
                                public Tuple3<String, Integer, MultiChannelCardConsumeRes> call() {

                                    LocalDateTime finalPayTime = LocalDateTime.now();
                                    var t3Data = new MultiChannelCardConsumeRes();
                                    var orderNo = autoIncrementedStringRepository.getNextCode("POC"+DateTimeUtil.getLocalDateTimeToStr(finalPayTime, DateTimeUtil.yyyyMMddHHmmssSSS), 100000, XHPaymentOrderInfo.class.getName(), "OrderNo", "00000000");
                                    try {
                                        //创建 支付单信息表记录
                                        XHPaymentOrderInfo orderInfo = XHPaymentOrderInfo.CreateEntity(XHPaymentOrderInfo.class);
                                        orderInfo.setOrderNo(orderNo);
                                        orderInfo.setMallid(userCModel.getMallID());
                                        orderInfo.setPayOrderID(payOrderInfo.getPayOrderId());
                                        orderInfo.setPayAmount(amountToPay);
                                        orderInfo.setPayTime(finalPayTime);
                                        orderInfo.setCardType(cardBalance.getCardType());
                                        orderInfo.setRefundableAmountLong(amountToPay.multiply(BigDecimal.valueOf(100)).longValue());
                                        orderInfo.setShopID(merchant.ShopID);
                                        if(!CollectionUtils.isEmpty(cardBalance.getShopInfoList())){
                                            var cardShop = cardBalance.getShopInfoList().stream().filter(x -> x.getId() == merchant.ShopID).findFirst().orElse(null);
                                            if(cardShop != null){
                                                orderInfo.setShopCode(cardShop.getCode());
                                                orderInfo.setShopName(cardShop.getName());
                                            }
                                        }
                                        orderInfo.setStatus(0);
                                        orderInfo.setStoreCardNo(cardBalance.getCardNo());
                                        orderInfo.setUserID(userCModel.getID());
                                        orderInfo.setMobile(userCModel.getMobile());
                                        List<ConciseOperateLog> logs = new ArrayList<>();
                                        logs.add( new ConciseOperateLog(userCModel.getID(), userCModel.getNickName(), finalPayTime, "用户发起支付扣款"));
                                        orderInfo.setLogs(logs);
                                        orderInfo = paymentOrderInfoRepository.saveEntity(orderInfo);

                                        MultiChannelCardConsumePara consumePara = new MultiChannelCardConsumePara(){{
                                            setLoginId(userCModel.getMobile());
                                            setLoginIdType("mobile");
                                            setReChannel("WeChat");
                                            setBillNo(orderNo);
                                            setBuyChannel("WEIXIN");
                                            setSource("WECHATAPPLET");
                                            setTxnTime(DateTimeUtil.getLocalDateTimeToStr(finalPayTime, "HHmmss"));
                                            setTxnDate(DateTimeUtil.getLocalDateTimeToStr(finalPayTime, DateTimeUtil.YEAR_MONTH_DAY_FORMAT));
                                            setTotalAmount(amountToPay.toString());
                                            setCardNos(cardBalance.getCardNo());
                                        }};

                                        var consumeRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                                            setMallID(userCModel.getMallID());
                                            setMethod("MultiCardSplitOrderConsume");
                                            setArgs(new ArrayList<>() {{
                                                add(JSON.toJSONString(consumePara));
                                            }});
                                        }});

                                        if (consumeRes.getCode() != 1 || consumeRes.getData() == null){
//                                            throw new BizException(0, consumeRes.getMessage());
                                            XHPaymentOrderInfo orderEntity = orderInfo.CreateEntity();
                                            orderEntity.setStatus(2);
                                            logs.add( new ConciseOperateLog(userCModel.getID(), userCModel.getNickName(), LocalDateTime.now(), "用户支付扣款失败：".concat(consumeRes.getMessage())));
                                            orderEntity.setLogs(logs);
                                            paymentOrderInfoRepository.saveEntity(orderEntity);

                                            return Tuples.of(orderNo, 0, t3Data);

                                        }
                                        var cardRes = consumeRes.getFormatData(MultiChannelCardConsumeRes.class);
                                        if(cardRes == null || !cardRes.getCode().equals("00") || cardRes.getMultiCardAutoConsumeData() == null){
//                                            throw new BizException(0, "扣款失败，支付失败");
                                            XHPaymentOrderInfo orderEntity = orderInfo.CreateEntity();
                                            orderEntity.setStatus(2);
                                            logs.add( new ConciseOperateLog(userCModel.getID(), userCModel.getNickName(), LocalDateTime.now(), "用户支付扣款失败：".concat(cardRes.getMsg())));
                                            orderEntity.setLogs(logs);
                                            paymentOrderInfoRepository.saveEntity(orderEntity);

                                            return Tuples.of(orderNo, 2, t3Data);
                                        }

                                        XHPaymentOrderInfo orderEntity = orderInfo.CreateEntity();
                                        orderEntity.setStatus(3);
                                        logs.add( new ConciseOperateLog(userCModel.getID(), userCModel.getNickName(), LocalDateTime.now(), "用户支付扣款成功"));
                                        orderEntity.setLogs(logs);
                                        paymentOrderInfoRepository.saveEntity(orderEntity);

                                        return Tuples.of(orderNo, 1, cardRes);
                                    } catch (Exception ex) {
                                        return Tuples.of(orderNo, 0, t3Data);
                                    }
                                }
                            });

                            if(cardBalance.getCardBalanceDecimal().compareTo(BigDecimal.ZERO) <= 0){
                                continue;
                            }
                            if (remainingTotal.compareTo(BigDecimal.ZERO) <= 0) {
                                break;
                            }
                        }
                    }
                }
                // 还有剩余金额，整单支付失败
                if(merchant.PayAmount > 0){
//                    System.out.println("商户： " + merchant.ShopID + " 剩余: " + merchant.PayAmount);
                    return null;
                }
            }

        }

        return tasks;
    }

    public BigDecimal getMinimumAmountToPay(BigDecimal balance, BigDecimal minPayment) {
        // 如果余额大于等于最小支付金额，则支付最小金额
        // 如果余额小于最小支付金额，则支付余额
        return balance.compareTo(minPayment) >= 0 ? minPayment : balance;
    }

    //endregion

    /**
     * 退款
     * @param request
     * @return
     */
    public BaseUpCardResponse<List<IprfByOrderIdResponse>> IprfByOrderId(IprfByOrderIdRequest request) {
        BaseUpCardResponse<List<IprfByOrderIdResponse>> response = new BaseUpCardResponse<>();

        if(request.getMallId() == null || request.getMallId() <= 0 || StringUtils.isEmpty(request.getOrderId()) || StringUtils.isEmpty(request.getRequestNo())){
            response.setCode("02");
            response.setMsg("参数异常");
            return response;
        }
        //查询支付单表
        var orderInfoList = paymentOrderInfoRepository.getPayOrderInfo(request.getMallId(), request.getOrderId());
        if(CollectionUtils.isEmpty(orderInfoList)){
            //未查到支付单 使用CRM 退款
            //region 3rd IprfByOrderId
            IprfByOrderIdRequest iprfByOrderIdRequest = new IprfByOrderIdRequest(){{
                setOrderId(request.getOrderId());
                setRequestNo(request.getRequestNo());
                setAmount(request.getAmount());
            }};
            var iprfByOrderIdRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallId());
                setMethod("IprfByOrderId");
                setArgs(new ArrayList<>() {{
                    add(JSON.toJSONString(iprfByOrderIdRequest));
                }});
            }});

            if (iprfByOrderIdRes.getCode() != 1 || iprfByOrderIdRes.getData() == null){
                response.setCode("01");
                response.setMsg(iprfByOrderIdRes.getMessage());
                return response;
            }
            var cardRes = iprfByOrderIdRes.getFormatDataList(IprfByOrderIdResponse.class);
            if(!CollectionUtils.isEmpty(cardRes)){
                response.setCode("02");
                response.setMsg("查询失败");
                return response;
            }
            response.setInfo(cardRes);
            //endregion
            //实际支付中心只用到了 code msg
            response.setCode("00");
            response.setMsg("查询成功");
            return response;
        }
        //查询 是否已退款
        var refundOrderInfoList = refundPaymentOrderRepository.getRefundOrderInfo(request.getMallId(), request.getOrderId(), request.getRequestNo(), null);
        if(!CollectionUtils.isEmpty(refundOrderInfoList)){
            // 使用流API过滤出status为3的对象
            List<XHRefundOrderInfo> filteredList = refundOrderInfoList.stream()
                    .filter(a -> a.getRefundStatus() == 1)
                    .collect(Collectors.toList());
//            BigDecimal totalRefundAmount = filteredList.stream()
//                    .map(XHRefundOrderInfo::getRefundAmount) // 将XHRefundOrderInfo映射为其refundAmount
//                    .reduce(BigDecimal.ZERO, BigDecimal::add); // 使用BigDecimal的add方法来累加所有refundAmount
            if(!CollectionUtils.isEmpty(filteredList) && filteredList.size() == refundOrderInfoList.size()) {
                //退款成功
                response.setCode("00");
                response.setMsg("查询成功");
                return response;
            }
            response.setCode("03");
            response.setMsg("当前订单退款中");
            return response;
        }

        //查询 退款商户金额
        //通过退款单ID，查商户 金额
        GetShopRefundAmountByOrderRequest orderRequest = new GetShopRefundAmountByOrderRequest();
        orderRequest.setRefundOrderID(request.getRequestNo());
        orderRequest.setMallID(request.getMallId());
        var shopInfoRes = shoppingClient.GetShopRefundAmountByOrder(orderRequest);
        if (shopInfoRes.getCode() != 1 || shopInfoRes.getData() == null) {
            response.setCode("04");
            response.setMsg("退款商户信息异常");
            return response;
        }
        Integer shopId = shopInfoRes.getData().ShopID;
        Double shopAmount = shopInfoRes.getData().RefundAmount;
        if(shopAmount == null || shopAmount <= 0){
            response.setCode("04");
            response.setMsg("商户退款金额异常");
            return response;
        }
        //根据 退款商户ID，查询支付订单表，找到支付金额及付款卡信息
        var shopOrderList = orderInfoList.stream()
                .filter(x -> x.getShopID() == shopId.intValue())
                .filter(x -> x.getRefundableAmountLong() != null && x.getRefundableAmountLong() > 0) // 过滤RefundableAmount大于0的元素
                .sorted(Comparator.comparingLong(XHPaymentOrderInfo::getRefundableAmountLong))
                .collect(Collectors.toList());
        if(CollectionUtils.isEmpty(shopOrderList)){
            response.setCode("04");
            response.setMsg("退款商户信息异常");
            return response;
        }

        //查询 金额 相等 大于
        double finalShopAmount = shopAmount.doubleValue() * 100;
        var equalAmountList = shopOrderList.stream()
                .filter(x -> x.getRefundableAmountLong()!=null && x.getRefundableAmountLong() >= finalShopAmount)
                .sorted(Comparator.comparingLong(XHPaymentOrderInfo::getRefundableAmountLong))
                .collect(Collectors.toList());
        if(!CollectionUtils.isEmpty(equalAmountList)){
            //直接发起退款
            var paymentOrder = equalAmountList.get(0);

            //创建退款单
            var refundOrder = createRefundOrder(paymentOrder, shopAmount, request.getRequestNo(), 1);

            IprfByOrderIdRequest refundByOrderIdRequest = new IprfByOrderIdRequest();
            refundByOrderIdRequest.setOrderId(paymentOrder.getOrderNo());
            refundByOrderIdRequest.setRequestNo(refundOrder.getRefundOrderNo());//业务退款单编号
            refundByOrderIdRequest.setAmount(shopAmount.toString());//退 指定金额
            var refundRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallId());
                setMethod("IprfByOrderId");
                setArgs(new ArrayList<>() {{
                    add(JSON.toJSONString(refundByOrderIdRequest));
                }});
            }});
            if(refundRes.getCode() == 1 && refundRes.getData() != null){
                var cardRes = refundRes.getFormatDataList(IprfByOrderIdResponse.class);
                if(cardRes != null){
                }
                //退款成功，更新 订单可退金额
                ConciseOperateLog log =  new ConciseOperateLog(paymentOrder.getUserID(), "", LocalDateTime.now(), "用户退款成功");
                refundPaymentOrderRepository.changeRefundStatus(refundOrder.getId(), 1, log);
                if(paymentOrder.getRefundableAmountLong() == (long)finalShopAmount ){
                    //当前单，可退金额为 0
                    paymentOrderInfoRepository.changePaymentOrder(paymentOrder.getId(), (long)finalShopAmount, false, log);
                }else {
                    paymentOrderInfoRepository.changePaymentOrder(paymentOrder.getId(), (long)finalShopAmount, null, log);
                }
                response.setCode("00");
                response.setMsg("退款成功");
                return response;
            }
            ConciseOperateLog log =  new ConciseOperateLog(paymentOrder.getUserID(), "", LocalDateTime.now(), "用户退款失败");
            refundPaymentOrderRepository.changeRefundStatus(refundOrder.getId(), 3, log);
            paymentOrderInfoRepository.changePayStatus(paymentOrder.getMallid(), paymentOrder.getOrderNo(), null, log);
            //退款失败
            response.setCode("04");
            response.setMsg("退款失败");
            return response;
        }

        //没有符合条件的订单，组合退款  // 进行扣减
        List<Callable<Tuple2<String, Boolean>>> refundTasks = new ArrayList<>();

        for (XHPaymentOrderInfo orderInfo : shopOrderList) {
            if (shopAmount == null || shopAmount <= 0) {
                break; // 如果oAmount已经为0或变为负数，停止扣减
            }
            if (orderInfo.getRefundableAmountLong() == null || orderInfo.getRefundableAmountLong() <= 0) {
                continue; // 如果RefundableAmount已经为0或变为负数，更换 订单
            }
            double refundAmount = orderInfo.getRefundableAmountLong().doubleValue() / 100.0;
            //创建 扣款 任务
            refundTasks.add(new Callable() {
                @Override
                public Tuple2<String, Boolean> call() {
                    //创建退款单
                    var refundOrder = createRefundOrder(orderInfo, refundAmount, request.getRequestNo(), 1);

                    IprfByOrderIdRequest refundByOrderIdRequest = new IprfByOrderIdRequest();
                    refundByOrderIdRequest.setOrderId(orderInfo.getOrderNo());
                    refundByOrderIdRequest.setRequestNo(refundOrder.getRefundOrderNo());//业务退款单编号
                    refundByOrderIdRequest.setAmount(Double.toString(refundAmount));//退 指定金额
                    var refundRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                        setMallID(request.getMallId());
                        setMethod("IprfByOrderId");
                        setArgs(new ArrayList<>() {{
                            add(JSON.toJSONString(refundByOrderIdRequest));
                        }});
                    }});

                    if(refundRes.getCode() == 1 && refundRes.getData() != null){
                        var cardRes = refundRes.getFormatDataList(IprfByOrderIdResponse.class);
                        if(cardRes != null){
                        }
                        //退款成功，更新 订单可退金额
                        ConciseOperateLog log =  new ConciseOperateLog(orderInfo.getUserID(), "", LocalDateTime.now(), "用户部分退款成功");
                        refundPaymentOrderRepository.changeRefundStatus(refundOrder.getId(), 1, log);
                        paymentOrderInfoRepository.changePaymentOrder(orderInfo.getId(), orderInfo.getRefundableAmountLong(), false, log);
                        return Tuples.of(refundOrder.getRefundOrderNo(), true);
                    }
                    ConciseOperateLog log =  new ConciseOperateLog(orderInfo.getUserID(), "", LocalDateTime.now(), "用户退款失败");
                    refundPaymentOrderRepository.changeRefundStatus(refundOrder.getId(), 3, log);
                    paymentOrderInfoRepository.changePayStatus(orderInfo.getMallid(),orderInfo.getOrderNo(), null, log);
                    return Tuples.of(refundOrder.getRefundOrderNo(), false);
                }
            });
            // 使用 BigDecimal 将 Double 类型转换为精确的数值
            BigDecimal shopAmountBigDecimal = BigDecimal.valueOf(shopAmount);
            BigDecimal refundableAmountBigDecimal = BigDecimal.valueOf(refundAmount);
            // 从 shopAmount 中减去 refundableAmount
            shopAmountBigDecimal = shopAmountBigDecimal.subtract(refundableAmountBigDecimal);
            shopAmount = shopAmountBigDecimal.doubleValue();
        }
        List<String> orderSuccessList = new ArrayList<>();

        //创建 线程池，用户 批量 扣款操作
        try {
            // 创建一个线程池
            ThreadPoolExecutor executor = (ThreadPoolExecutor) Executors.newFixedThreadPool(refundTasks.size());
            try {
                // 并发执行任务
                List<Future<Tuple2<String, Boolean>>> futureResults = executor.invokeAll(refundTasks);
                // 处理任务结果
                for (Future<Tuple2<String, Boolean>> futureResult : futureResults) {
                    try {
                        Tuple2<String, Boolean> data = futureResult.get();
                        if(data.getT2() == true) {
                            orderSuccessList.add(data.getT1());
                        }
                    } catch (ExecutionException e) {
                        e.printStackTrace();
                        break;
                    }
                }
            } catch (Exception ex) {
                throw new BizException(0, ex.getMessage());
            } finally {
                // 关闭线程池
                executor.shutdown();
            }
        } catch (Exception ex) {
//            response.setCode("05");
//            response.setMsg(ex.getMessage());
//            return response;
        }
        if(orderSuccessList.size() != refundTasks.size()) {
//            response.setCode("02");
//            response.setMsg("退款失败");
//            return response;
        }

        response.setCode("00");
        response.setMsg("退款成功");
        return response;
    }

    public XHRefundOrderInfo createRefundOrder(XHPaymentOrderInfo paymentOrder, Double refundAmount, String refundOrderID, Integer refundType){
        //创建退款单
        LocalDateTime refundTime = LocalDateTime.now();
        XHRefundOrderInfo refundOrderInfo = XHRefundOrderInfo.CreateEntity(XHRefundOrderInfo.class);
        var refundOrderNo = autoIncrementedStringRepository.getNextCode("POC_R"+DateTimeUtil.getLocalDateTimeToStr(refundTime, DateTimeUtil.yyyyMMddHHmmssSSS), 100000, XHRefundOrderInfo.class.getName(), "RefundOrderNo", "000000");
        refundOrderInfo.setRefundOrderNo(refundOrderNo);
        refundOrderInfo.setOrderNo(paymentOrder.getOrderNo());
        refundOrderInfo.setMallid(paymentOrder.getMallid());
        refundOrderInfo.setPayOrderID(paymentOrder.getPayOrderID());
        refundOrderInfo.setRefundOrderID(refundOrderID);//支付中心退单ID
        refundOrderInfo.setCardType(paymentOrder.getCardType());
        refundOrderInfo.setStoreCardNo(paymentOrder.getStoreCardNo());
        refundOrderInfo.setShopID(paymentOrder.getShopID());
        refundOrderInfo.setShopCode(paymentOrder.getShopCode());
        refundOrderInfo.setShopName(paymentOrder.getShopName());
        refundOrderInfo.setRefundStatus(2);//退款中
        refundOrderInfo.setRefundAmount(new BigDecimal(refundAmount).setScale(2, RoundingMode.FLOOR));
        refundOrderInfo.setRefundTime(refundTime);
        refundOrderInfo.setUserID(paymentOrder.getUserID());
        List<ConciseOperateLog> logs = new ArrayList<>();

        if(refundType == 2){
            refundOrderInfo.setRefundType(2);//支付失败，自动退款
            logs.add( new ConciseOperateLog(paymentOrder.getUserID(), "", refundTime, "整单支付扣款失败，自动退款"));
        }else if(refundType == 1){
            refundOrderInfo.setRefundType(1);//退款
            logs.add( new ConciseOperateLog(paymentOrder.getUserID(), "", refundTime, "用户发起退款"));
        }

        refundOrderInfo.setLogs(logs);
        refundOrderInfo = refundPaymentOrderRepository.saveEntity(refundOrderInfo);

       return refundOrderInfo;
    }

    /**
     * 退款查询
     * @param request
     * @return
     */
    public BaseUpCardResponse<QueryIprfByOrderIdResponse> QueryIprfByOrderId(QueryIprfByOrderIdRequest request) {
        BaseUpCardResponse<QueryIprfByOrderIdResponse> response = new BaseUpCardResponse<>();
        if(request.getMallId() == null || StringUtils.isEmpty(request.getOrderId()) || StringUtils.isEmpty(request.getRequestNo())){
            response.setCode("02");
            response.setMsg("参数异常");
            return response;
        }
        //查询支付单表
        var orderInfoList = paymentOrderInfoRepository.getPayOrderInfo(request.getMallId(), request.getOrderId());
        //未查到支付单 使用CRM
        if(CollectionUtils.isEmpty(orderInfoList)){
            //无数据 则请求 3rd接口，直接查询
            //region 查询 3rd QueryOrderTxn
            QueryIprfByOrderIdRequest rfOrderTxnRequest = new QueryIprfByOrderIdRequest(){{
                setOrderId(request.getOrderId());
                setRequestNo(request.getRequestNo());
            }};
            var rfOrderTxnRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallId());
                setMethod("QueryIprfByOrderId");
                setArgs(new ArrayList<>() {{
                    add(JSON.toJSONString(rfOrderTxnRequest));
                }});
            }});

            if (rfOrderTxnRes.getCode() != 1 || rfOrderTxnRes.getData() == null){
                response.setCode("01");
                response.setMsg(rfOrderTxnRes.getMessage());
                return response;
            }
            var cardRes = rfOrderTxnRes.getFormatData(QueryIprfByOrderIdResponse.IprfData.class);
            if(cardRes == null ){
                response.setCode("02");
                response.setMsg("查询失败");
                return response;
            }
            var orderResponse = new QueryIprfByOrderIdResponse();
            orderResponse.setIprfData(cardRes);
            response.setInfo(orderResponse);
            //endregion
            //实际支付中心只用到了 code msg
            response.setCode("00");
            response.setMsg("查询成功");
            return response;

        }
        var refundOrderInfoList = refundPaymentOrderRepository.getRefundOrderInfo(request.getMallId(), request.getOrderId(), request.getRequestNo(), null);
        if(CollectionUtils.isEmpty(refundOrderInfoList)){
            response.setCode("04");
            response.setMsg("未查询到退款信息");
            return response;
        }
        // 使用流API过滤出status为3的对象
        List<XHRefundOrderInfo> filteredList = refundOrderInfoList.stream()
                .filter(a -> a.getRefundStatus() == 1)
                .collect(Collectors.toList());
        if(!CollectionUtils.isEmpty(filteredList) && filteredList.size() == refundOrderInfoList.size()) {
            //退款成功
            response.setCode("00");
            response.setMsg("查询成功");
            return response;
        }

        response.setCode("03");
        response.setMsg("退款失败");
        return response;
    }

    /**
     * 支付单查询
     * @param request
     * @return
     */
    public BaseUpCardResponse<QueryOrderTxnResponse> QueryOrderTxn(QueryOrderTxnRequest request) {

        BaseUpCardResponse<QueryOrderTxnResponse> response = new BaseUpCardResponse<>();
        if(request.getMallId() == null || StringUtils.isEmpty(request.getOrderId())){
            response.setCode("02");
            response.setMsg("参数异常");
            return response;
        }
        //查询 提货卡支付单表 - 有单，直接查询状态 - 无单，银商接口查询状态
        //查询支付单表
        var orderInfoList = paymentOrderInfoRepository.getPayOrderInfo(request.getMallId(), request.getOrderId());
        if(CollectionUtils.isEmpty(orderInfoList)){
            //未查到支付单 使用CRM
            //region 查询 3rd QueryOrderTxn
            //无数据 则请求 3rd接口，直接查询
            QueryOrderTxnRequest orderTxnRequest = new QueryOrderTxnRequest(){{
                setOrderId(request.getOrderId());
                setLoginId(request.getUid());
            }};
            var orderTxnRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallId());
                setMethod("QueryOrderTxn");
                setArgs(new ArrayList<>() {{
                    add(JSON.toJSONString(orderTxnRequest));
                }});
            }});

            if (orderTxnRes.getCode() != 1 || orderTxnRes.getData() == null){
                response.setCode("01");
                response.setMsg(orderTxnRes.getMessage());
                return response;
            }
            var cardRes = orderTxnRes.getFormatData(QueryOrderTxnResponse.class);
            if(cardRes == null ){
                response.setCode("02");
                response.setMsg("查询失败");
                return response;
            }
            response.setInfo(cardRes);
            //endregion
            response.setCode("00");
            response.setMsg("查询成功");
            return response;

        }
        //支付单列表有值
        // 使用流API过滤出status为3的对象
        List<XHPaymentOrderInfo> filteredList = orderInfoList.stream()
                .filter(a -> a.getStatus() == 3)
                .collect(Collectors.toList());
        if(!CollectionUtils.isEmpty(filteredList) && filteredList.size() == orderInfoList.size()){
            //订单金额
            // 使用流API计算amount的总和
            BigDecimal totalAmount = filteredList.stream()
                    .map(XHPaymentOrderInfo::getPayAmount) // 将ObjectA映射到它的amount字段
                    .reduce(BigDecimal.ZERO, BigDecimal::add); // 使用BigDecimal的add方法累加

            var info = new QueryOrderTxnResponse();
            var orderTxn = new QueryOrderTxnResponse.OrderTxn();

            var orderInfo = filteredList.get(0);
            orderTxn.setMotTxnId(orderInfo.getOrderNo());

            ZonedDateTime zonedDateTime = orderInfo.getPayTime().atZone(ZoneId.systemDefault());
            // 从ZonedDateTime获取时间戳
            long timestamp = zonedDateTime.toInstant().toEpochMilli();
            orderTxn.setUpdateTimestamp(String.valueOf(timestamp));

            // 将总金额乘以100
            BigDecimal totalAmountMultiplied = totalAmount.multiply(new BigDecimal("100"));
            // 将BigDecimal转换为Integer
            // 注意：这里假设totalAmountMultiplied的值没有超过Integer的范围
            try {
                Integer totalAmountInteger = totalAmountMultiplied.intValueExact(); // intValueExact会在数值超出范围时抛出异常
                orderTxn.setMotTotalAmount(totalAmountInteger);
            }catch (Exception exception){
            }
            orderTxn.setMotStatus("Y");
            orderTxn.setMotBuyerMobile(orderInfo.getMobile());
            orderTxn.setMotOrderId(request.getOrderId());
            info.setOrderTxn(orderTxn);
            response.setInfo(info);
            response.setCode("00");
            response.setMsg("查询成功");
            return response;
        }

        response.setCode("01");
        response.setMsg("支付失败");
        return response;
    }

    //endregion

    /**
     * 充值购卡订单-处理中状态 定时任务
     * @return
     */
    public Boolean productSaleOrderJob() {
        CompletableFuture.runAsync(() -> {

            //处理中订单
//            .orOperator(
//                    Criteria.where("RetryNum").exists(false),
//                    Criteria.where("RetryNum").is(null),
//                    Criteria.where("RetryNum").lte(3)
//            )
            var orderList = orderRepository.query(Criteria.where("OrderStatus").is(7));

            if(!CollectionUtils.isEmpty(orderList)){

                for (XHStoredOrder order : orderList) {
                    //首次 查询 + 30s 后 查询 + 60s 后查询
                    if(order.getRetryNum() == null){
                        orderRepository.initRetryNum(order.getId());
                    }
                    if(order.getRetryNum() != null && order.getRetryNum().intValue() >= 3){
                        orderRepository.changeOrderStatus(order.getId(), 4, null);
                        //充值、购卡订单失败 发消息
                        sendMessage(order);
                        continue;
                    }

                    if(order.getRetryTime() != null){
                        LocalDateTime nowDate = LocalDateTime.now();
                        // 计算两个时间点之间的差异
                        Duration duration = Duration.between(order.getRetryTime(), nowDate);
                        // 检查差异是否为 30 秒
                        if (duration.getSeconds() < 30) {
                            continue;
                        }
                    }

                    String redisKey = String.format("CZK_RetryOrder:%d_%s", order.getMallid(), order.getOrderNo());
                    if(!redisTemplate.getLock(redisKey, order.getId(), 5000L)){
                        //处理中订单 暂不进行 后续操作
                        continue;
                    }

                    //优先更新 retry time
                    orderRepository.changeRetryTime(order.getId());

                    try{
                        //region 查询 3rd QueryOrderTxn
                        QueryOrderTxnRequest orderTxnRequest = new QueryOrderTxnRequest(){{
                            setOrderId(order.getOrderNo());
                            setLoginId(order.getMobile());
                        }};
                        var orderTxnRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                            setMallID(order.getMallid());
                            setMethod("QueryOrderTxn");
                            setArgs(new ArrayList<>() {{
                                add(JSON.toJSONString(orderTxnRequest));
                            }});
                        }});
                        if(orderTxnRes.getCode() == 1 && orderTxnRes.getData() != null){
                            //订单 查询 成功
                            ConciseOperateLog log =  new ConciseOperateLog(order.getUserID(), "补偿机制", LocalDateTime.now(), "异常订单查询，查询成功");
                            orderRepository.changeRetryOrderStatus(order.getId(), 3, log);
                            //发奖励
                            if(order.getCardType().equals(1) || order.getCardType().equals(2)){
                                //region 购卡奖励发放
                                purchaseCardReward(order);
                                //endregion
                            }

                            continue;
                        }
                        //endregion
                        if(orderTxnRes.getMessage().contains("第三方接口超时")){
                            //region 记录订单状态，改为处理中，待重试查询
                            ConciseOperateLog log =  new ConciseOperateLog(order.getUserID(), "补偿机制", LocalDateTime.now(), "异常订单查询，查询超时");
                            orderRepository.changeRetryOrderStatus(order.getId(), null, log);
                            continue;
                            //endregion
                        }else{

                            //region 记录订单状态，自动退款
                            XHStoredOrder order2 = order.CreateEntity();
                            List<ConciseOperateLog> logs = order.getLogs();
                            order2.setOrderStatus(4);
                            ConciseOperateLog log =  new ConciseOperateLog(order.getUserID(), "补偿机制", LocalDateTime.now(), String.format("异常订单查询，查询失败:%s", orderTxnRes.getMessage()));
                            logs.add(log);
                            //endregion
                            boolean hasRevoke = false;
                            if(order.getCardType().equals(1) || order.getCardType().equals(2)){

                                hasRevoke = autoRefund(order2, logs, "制卡");
                            }else{
                                hasRevoke = autoRefund(order2, logs, "充值");
                            }
                            if(hasRevoke){
                                //region 回滚积分
                                deductionPointRevoke(order.getMallid(), order.getId());
                                //endregion

                                //region 撤销 券
                                deductionCouponRevoke(order.getMallid(), order.getId());
                                //endregion

                                //充值、购卡订单失败 发消息
                                sendMessage(order);
                            }

                            continue;
                        }

                    }catch (Exception exception){

                        ConciseOperateLog log =  new ConciseOperateLog(order.getUserID(), "补偿机制", LocalDateTime.now(), String.format("异常订单查询，查询异常:%s；", exception.getMessage()));
                        orderRepository.changeRetryOrderStatus(order.getId(), null, log);
                        continue;
                    }finally {
                        redisTemplate.remove(redisKey);
                    }


                }

            }

        });

        return true;
    }


    /**
     * 退款 定时任务
     * @return
     */
    public Boolean refundOrderJob() {
        CompletableFuture.runAsync(() -> {

            var refundOrderInfoList = refundPaymentOrderRepository.getRefundOrderFail();
            if(!CollectionUtils.isEmpty(refundOrderInfoList)){

                for (var order : refundOrderInfoList) {

                    var payOrder = paymentOrderInfoRepository.getPayOrderInfoByOrderNo(order.getMallid(), order.getOrderNo());

                    QueryIprfByOrderIdRequest rfOrderTxnRequest = new QueryIprfByOrderIdRequest(){{
                        setOrderId(order.getOrderNo());
                        setRequestNo(order.getRefundOrderNo());
                    }};
                    var rfOrderTxnRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                        setMallID(order.getMallid());
                        setMethod("QueryIprfByOrderId");
                        setArgs(new ArrayList<>() {{
                            add(JSON.toJSONString(rfOrderTxnRequest));
                        }});
                    }});
                    if(rfOrderTxnRes.getCode() == 1 && rfOrderTxnRes.getData() != null){
                        var cardRes = rfOrderTxnRes.getFormatData(QueryIprfByOrderIdResponse.IprfData.class);
                        if(cardRes != null  && !CollectionUtils.isEmpty(cardRes.getRefundDatas())){
                            //退款成功 更新 退款表，更新订单表
                            //退款成功，更新 订单可退金额
                            ConciseOperateLog log =  new ConciseOperateLog(order.getUserID(), "", LocalDateTime.now(), "定时查询-退款成功");
                            refundPaymentOrderRepository.changeRefundStatus(order.getId(), 1, log);

                            long refundAmount = order.getRefundAmount().multiply(BigDecimal.valueOf(100)).longValue();
                            if(payOrder.getRefundableAmountLong() == refundAmount){
                                //当前单，可退金额为 0
                                paymentOrderInfoRepository.changePaymentOrder(payOrder.getId(), refundAmount, false, log);
                            }else {
                                paymentOrderInfoRepository.changePaymentOrder(payOrder.getId(), refundAmount, null, log);
                            }
                            continue;
                        }
                    }

                    //重新发起退款
                    IprfByOrderIdRequest refundByOrderIdRequest = new IprfByOrderIdRequest();
                    refundByOrderIdRequest.setOrderId(order.getOrderNo());
                    refundByOrderIdRequest.setRequestNo(order.getRefundOrderNo());//业务退款单编号
                    refundByOrderIdRequest.setAmount(order.getRefundAmount().toString());//退 指定金额
                    var refundRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                        setMallID(order.getMallid());
                        setMethod("IprfByOrderId");
                        setArgs(new ArrayList<>() {{
                            add(JSON.toJSONString(refundByOrderIdRequest));
                        }});
                    }});
                    if(refundRes.getCode() == 1 && refundRes.getData() != null){
                        //退款成功，更新 订单可退金额
                        ConciseOperateLog log =  new ConciseOperateLog(order.getUserID(), "", LocalDateTime.now(), "重试-退款成功");
                        refundPaymentOrderRepository.changeRefundStatus(order.getId(), 1, log);

                        long refundAmount = order.getRefundAmount().multiply(BigDecimal.valueOf(100)).longValue();
                        if(payOrder.getRefundableAmountLong() == refundAmount){
                            //当前单，可退金额为 0
                            paymentOrderInfoRepository.changePaymentOrder(payOrder.getId(), refundAmount, false, log);
                        }else {
                            paymentOrderInfoRepository.changePaymentOrder(payOrder.getId(), refundAmount, null, log);
                        }
                        continue;
                    }
                    ConciseOperateLog log =  new ConciseOperateLog(order.getUserID(), "", LocalDateTime.now(), "重试-退款失败".concat(refundRes.getMessage()));
                    refundPaymentOrderRepository.changeRefundStatus(order.getId(), null, 1, log);
                    paymentOrderInfoRepository.changePayStatus(payOrder.getMallid(), payOrder.getOrderNo(), null, log);
                }

            }

        });

        return true;
    }


    public Boolean refundOrderTask(BaseMallIDRequest request) {
        CompletableFuture.runAsync(() -> {

            var refundOrderInfoList = refundPaymentOrderRepository.getRefundOrderFailByMallID(request);
            if(!CollectionUtils.isEmpty(refundOrderInfoList)){

                for (var order : refundOrderInfoList) {

                    var payOrder = paymentOrderInfoRepository.getPayOrderInfoByOrderNo(order.getMallid(), order.getOrderNo());

                    QueryIprfByOrderIdRequest rfOrderTxnRequest = new QueryIprfByOrderIdRequest(){{
                        setOrderId(order.getOrderNo());
                        setRequestNo(order.getRefundOrderNo());
                    }};
                    var rfOrderTxnRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                        setMallID(order.getMallid());
                        setMethod("QueryIprfByOrderId");
                        setArgs(new ArrayList<>() {{
                            add(JSON.toJSONString(rfOrderTxnRequest));
                        }});
                    }});
                    if(rfOrderTxnRes.getCode() == 1 && rfOrderTxnRes.getData() != null){
                        var cardRes = rfOrderTxnRes.getFormatData(QueryIprfByOrderIdResponse.IprfData.class);
                        if(cardRes != null && !CollectionUtils.isEmpty(cardRes.getRefundDatas())){
                            //退款成功 更新 退款表，更新订单表
                            //退款成功，更新 订单可退金额
                            ConciseOperateLog log =  new ConciseOperateLog(order.getUserID(), "", LocalDateTime.now(), "Task查询-退款成功");
                            refundPaymentOrderRepository.changeRefundStatus(order.getId(), 1, log);

                            long refundAmount = order.getRefundAmount().multiply(BigDecimal.valueOf(100)).longValue();
                            if(payOrder.getRefundableAmountLong() == refundAmount){
                                //当前单，可退金额为 0
                                paymentOrderInfoRepository.changePaymentOrder(payOrder.getId(), refundAmount, false, log);
                            }else {
                                paymentOrderInfoRepository.changePaymentOrder(payOrder.getId(), refundAmount, null, log);
                            }
                            continue;
                        }
                    }

                    //重新发起退款
                    IprfByOrderIdRequest refundByOrderIdRequest = new IprfByOrderIdRequest();
                    refundByOrderIdRequest.setOrderId(order.getOrderNo());
                    refundByOrderIdRequest.setRequestNo(order.getRefundOrderNo());//业务退款单编号
                    refundByOrderIdRequest.setAmount(order.getRefundAmount().toString());//退 指定金额
                    var refundRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                        setMallID(order.getMallid());
                        setMethod("IprfByOrderId");
                        setArgs(new ArrayList<>() {{
                            add(JSON.toJSONString(refundByOrderIdRequest));
                        }});
                    }});
                    if(refundRes.getCode() == 1 && refundRes.getData() != null){
                        //退款成功，更新 订单可退金额
                        ConciseOperateLog log =  new ConciseOperateLog(order.getUserID(), "", LocalDateTime.now(), "Task重试-退款成功");
                        refundPaymentOrderRepository.changeRefundStatus(order.getId(), 1, log);

                        long refundAmount = order.getRefundAmount().multiply(BigDecimal.valueOf(100)).longValue();
                        if(payOrder.getRefundableAmountLong() == refundAmount){
                            //当前单，可退金额为 0
                            paymentOrderInfoRepository.changePaymentOrder(payOrder.getId(), refundAmount, false, log);
                        }else {
                            paymentOrderInfoRepository.changePaymentOrder(payOrder.getId(), refundAmount, null, log);
                        }
                        continue;
                    }
                    ConciseOperateLog log =  new ConciseOperateLog(order.getUserID(), "", LocalDateTime.now(), "Task重试-退款失败".concat(refundRes.getMessage()));
                    refundPaymentOrderRepository.changeRefundStatus(order.getId(), null, 1, log);
                    paymentOrderInfoRepository.changePayStatus(payOrder.getMallid(), payOrder.getOrderNo(), null, log);

                }

            }

        });

        return true;
    }

    /**
     * 奖励发放定时任务
     */
    public ResultVO<Boolean> orderRewardSendJob()
    {
        var response = new ResultVO<Boolean>();

        //获取一条任务数据
        var task = rewardSendTaskRepository.dequeue(3);
        //var task= payBonusTaskRep.getByID(23);
        if(task==null)
        {
            return response;
        }
        //获取 订单明细
        var dbOrder = orderRepository.queryById(task.getOrderId());
        if(dbOrder ==null)
        {
            rewardSendTaskRepository.failTask(task.getId(),"未找到对应订单表",task.getCount(),true);
            response.code = CodeEnum.FAIL.getCode();
            response.msg = "未找到对应订单表";
            return response;
        }
        if(!dbOrder.getOrderStatus().equals(3)){
            rewardSendTaskRepository.failTask(task.getId(),"订单未完成，不发放奖励",task.getCount(),false);
            response.code = CodeEnum.FAIL.getCode();
            response.msg = "订单未完成";
            return response;
        }
        if(!dbOrder.getRewardStatus().equals(0)){
            rewardSendTaskRepository.failTask(task.getId(),"奖励发放状态异常",task.getCount(),false);
            response.code = CodeEnum.FAIL.getCode();
            response.msg = "奖励发放状态异常";
            return response;
        }

        //已完成 且 待发放奖励订单
        var dbConfig = valueCardRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(dbOrder.getMallid()).and(DBConsts.ID).is(dbOrder.getCardActivityID()));
        if(dbConfig == null){
//            return false;
            rewardSendTaskRepository.failTask(task.getId(),"提货卡配置为空",task.getCount(),false);
            response.code = CodeEnum.FAIL.getCode();
            response.msg = "提货卡配置为空";
            return response;
        }
        //设置 奖励发放中 状态
        boolean changeStatus = orderRepository.changeRewardStatus(dbOrder.getId(), 10);
        if(!changeStatus){
//            return false;
            rewardSendTaskRepository.failTask(task.getId(),"订单状态修改异常",task.getCount(),false);
            response.code = CodeEnum.FAIL.getCode();
            response.msg = "订单状态修改异常";
            return response;
        }

        List<XHRewardRecord> rewardRecordList = new ArrayList<>();
        //region 发积分
        if(dbConfig.isHasRewardPoint() && dbConfig.getRewardBonus() != null && dbConfig.getRewardBonus() > 0){
            //region 创建奖励记录
            XHRewardRecord bonusRecord = XHRewardRecord.CreateEntity(XHRewardRecord.class);
            var recordNo = autoIncrementedStringRepository.getNextCode("RB"+dbOrder.getMallid(), dbOrder.getMallid(), "XHRewardRecord", "RecordNo", 0L, "0000000000");
            List<ConciseOperateLog> logs = new ArrayList<>();
            logs.add(new ConciseOperateLog(dbOrder.getUserID(), "", LocalDateTime.now(), "用户购卡-奖励积分"));
            bonusRecord.setMallid(dbOrder.getMallid());
            bonusRecord.setUserID(dbOrder.getUserID());
            bonusRecord.setOrderNo(dbOrder.getOrderNo());
            bonusRecord.setOrderID(dbOrder.getId());
            bonusRecord.setType(1);//奖励积分
            bonusRecord.setRecordNo(recordNo);
            bonusRecord.setCount(dbOrder.getNum());
            bonusRecord.setBonus((long) (dbConfig.getRewardBonus() * dbOrder.getNum()));
            //endregion

            //region 奖励积分
            ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
            String reduceFeeMsg = "";

            BonusPostRequest bonusPost = new BonusPostRequest();
            bonusPost.setBonus(bonusRecord.getBonus());
            bonusPost.setBonusAction(2000);
            bonusPost.setBonusTime(LocalDateTime.now());
            bonusPost.setCreatorID(dbOrder.getUserID());
            bonusPost.setMallID(dbOrder.getMallid());
            bonusPost.setReason("提货卡-奖励积分");
            bonusPost.setUserID(dbOrder.getUserID());
            bonusPost.setCost(0);
            bonusPost.setPwd("");
            bonusPost.setRefID(dbOrder.getMallid() + "_" + dbOrder.getUserID() + "_" + recordNo);

            bonusRecord.setRefID(bonusPost.getRefID());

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
                //奖励积分失败
                bonusRecord.setStatus(-1);
                ConciseOperateLog log = new ConciseOperateLog(dbOrder.getUserID(), "", LocalDateTime.now(), "积分奖励失败".concat(reduceFeeMsg));
                logs.add(log);
            }else{
                bonusRecord.setStatus(1);
                ConciseOperateLog successLog = new ConciseOperateLog(dbOrder.getUserID(), "", LocalDateTime.now(), "积分奖励成功");
                logs.add(successLog);
            }

            bonusRecord.setLogs(logs);
            bonusRecord = rewardRecordRepository.saveEntity(bonusRecord);
            rewardRecordList.add(bonusRecord);
            //endregion ji fen
        }
        //endregion

        //region 发券 新增支持 发放多种券
        if(dbConfig.isHasRewardCoupon() && (dbConfig.getRewardCouponInfo() != null || !CollectionUtils.isEmpty(dbConfig.getRewardCouponInfoList()))){
            if(CollectionUtils.isEmpty(dbConfig.getRewardCouponInfoList())){
                dbConfig.setRewardCouponInfoList(new ArrayList<>(){{
                    add(dbConfig.getRewardCouponInfo());
                }});
            }
            //region 发券
            SendCouponStatusEnum sendCouponStatus = SendCouponStatusEnum.SENT_COUPON;
            String sendCouponMsg = "";
            List<String> vCodeList = new ArrayList<>();

            var userCouponList = new ArrayList<SendCouponUserInfo>();

            List<XHRewardRecord> couponRewardRecord = new ArrayList<>();

            //region 发券 记录
            if(dbOrder.getNum() != null){
                for (CouponInfoModel couponInfo : dbConfig.getRewardCouponInfoList()) {
                    Integer sendCount = 1 * dbOrder.getNum();
                    if(couponInfo.getSendCount() != null){
                        sendCount = couponInfo.getSendCount() * dbOrder.getNum();
                    }
                    for (int i = 0; i < sendCount ; i++) {
                        SendCouponUserInfo userCoupon = new SendCouponUserInfo();
                        userCoupon.CardNo = dbOrder.getCardNo();
                        userCoupon.Mobile = dbOrder.getMobile();
                        userCoupon.PICMID = couponInfo.getPutID(); //券 投放ID
                        userCoupon.UserID = dbOrder.getUserID();
                        userCoupon.TraceID = dbOrder.getMallid() + "_" + dbOrder.getCardActivityID() + "_" +
                                dbOrder.getId() + "_" + dbOrder.getUserID() + "_" + couponInfo.getPutID() + "_" + i;
                        userCoupon.BussinessID = dbOrder.getMallid() + "_" + dbOrder.getCardActivityID() + "_" +
                                dbOrder.getId() + "_" + dbOrder.getUserID() + "_" + couponInfo.getPutID() + "_" + i;
                        userCouponList.add(userCoupon);

                        //奖励券记录
                        XHRewardRecord couponRecord = XHRewardRecord.CreateEntity(XHRewardRecord.class);
                        var recordNo = autoIncrementedStringRepository.getNextCode("RC"+dbOrder.getMallid(), dbOrder.getMallid(), "XHRewardRecord", "RecordNo", 0L, "0000000000");
                        List<ConciseOperateLog> logs = new ArrayList<>();
                        logs.add(new ConciseOperateLog(dbOrder.getUserID(), "", LocalDateTime.now(), "用户购卡-奖励券"));
                        couponRecord.setMallid(dbOrder.getMallid());
                        couponRecord.setUserID(dbOrder.getUserID());
                        couponRecord.setOrderNo(dbOrder.getOrderNo());
                        couponRecord.setOrderID(dbOrder.getId());
                        couponRecord.setType(2);//奖励券
                        couponRecord.setRecordNo(recordNo);
                        couponRecord.setCount(1);
                        couponRecord.setRuleID(couponInfo.getRuleID());
                        couponRecord.setName(couponInfo.getCouponName());
                        couponRecord.setPutID(couponInfo.getPutID());
                        couponRecord.setLogs(logs);
                        couponRecord.setRefID(userCoupon.TraceID);
                        couponRewardRecord.add(couponRecord);
                    }
                }
            }
            //endregion 发券记录

            List<SendCouponModel> sendCouponModels = new ArrayList<>();
            SendCouponRequest sendCouponRequest =new SendCouponRequest();
            sendCouponRequest.MallID = dbOrder.getMallid();
            sendCouponRequest.ReceiveState=1;
            sendCouponRequest.ChangeChannel=74;//提货卡 发券
            sendCouponRequest.IsAllSuccess=true;
            sendCouponRequest.ChangePlatform=11;
            sendCouponRequest.UserList=userCouponList;
            try {
                var sendCoupon=clientCoupon.SendCoupon(sendCouponRequest);
                if(sendCoupon.getCode()!=1) {
                    sendCouponMsg = sendCoupon.getMessage();
                }else if(sendCoupon.getData() == null)
                {
                    sendCouponMsg = "券返回参数异常".concat(JSONArray.toJSON(sendCoupon).toString());
                }else{
                    sendCouponModels.addAll(sendCoupon.getData());
                }
            }catch (Exception ex)
            {
                sendCouponMsg = ex.getMessage();
            }
            if(!CollectionUtils.isEmpty(couponRewardRecord) && !CollectionUtils.isEmpty(sendCouponModels)){
                for(XHRewardRecord couponRecord : couponRewardRecord){
                    var datum = sendCouponModels.stream().filter(x -> x.TraceID.equals(couponRecord.getRefID())).findFirst().get();
                    if(datum != null){
                        couponRecord.setvCode(datum.VCode);
                        couponRecord.setStatus(1);
                        if (datum.Code != 1) {
                            couponRecord.setStatus(-1);
                            couponRecord.getLogs().add(new ConciseOperateLog(dbOrder.getUserID(), "", LocalDateTime.now(), "奖励券发放失败".concat(datum.CodeMsg)));
                        }else{
                            couponRecord.getLogs().add(new ConciseOperateLog(dbOrder.getUserID(), "", LocalDateTime.now(), "奖励券发放成功"));
                        }
                    }else{
                        couponRecord.setStatus(-1);
                        couponRecord.getLogs().add(new ConciseOperateLog(dbOrder.getUserID(), "", LocalDateTime.now(), "奖励券发放失败".concat(sendCouponMsg)));
                    }
                }

                rewardRecordRepository.saveEntities(couponRewardRecord, couponRewardRecord.size());

                rewardRecordList.addAll(couponRewardRecord);
            }
            //endregion 发券

        }
        //endregion

        //region 发卡
        if(dbConfig.isHasRewardStoredCard() && dbConfig.getRewardCardInfo() != null) {

            XHStoredValueCard dbCard = valueCardRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(dbConfig.getMallid()).and(DBConsts.ID).is(dbConfig.getRewardCardInfo().getCardActID()));
            if(dbCard != null){

                List<ProductSaleRes.CardTransInfo> cardTransInfoList = new ArrayList<>();
                String sendCouponMsg = "";

                ProductSalePara.OrderDetail detail = new ProductSalePara.OrderDetail();
                detail.setProductId(dbCard.getCardProductID());
                detail.setNum(dbOrder.getNum().toString());
                detail.setAmount(dbCard.getDisplayAmount().toString());
                detail.setPayAmount("0");
                List<ProductSalePara.OrderDetail> details = new ArrayList<>();
                details.add(detail);
                ProductSalePara param = new ProductSalePara() {{
                    setTotalAmount(dbCard.getDisplayAmount().multiply(new BigDecimal(dbOrder.getNum())).setScale(2, RoundingMode.FLOOR).toString());//保留两位
                    setTotalPayAmount("0");
                    setBillNo(dbOrder.getOrderNo().concat("_Reward"));
                    setCardNum(dbOrder.getNum().toString());
                    setLoginId(dbOrder.getMobile());
                    setLoginIdType("mobile");
                    setOrderDetails(details);
                }};
                int intVal = 1000;
                int result = dbCard.getDisplayAmount().compareTo(BigDecimal.valueOf(intVal));
                if (result > 0) {
                    ProductSalePara.AuthInfo authInfo = new ProductSalePara.AuthInfo();
                    XHStoredNameRegistration nameRegistration = registrationRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(dbOrder.getMallid()).and("RegistrationNo").is(dbOrder.getRegistrationNo()));
                    if (nameRegistration != null) {
                        authInfo.setRealName(nameRegistration.getRegisteredName());
                        authInfo.setMobilePhone(nameRegistration.getRegisteredMobile());
                        param.setAuthInfo(authInfo);
                    }

                }
                var productSaleRes = trdApiClient.AnyMallCard(new AnyRequest() {{
                    setMallID(dbOrder.getMallid());
                    setMethod("ProductSale");
                    setArgs(new ArrayList<>() {{
                        add(JSON.toJSONString(param));
                    }});
                }});

                if (productSaleRes.getCode() != 1 || productSaleRes.getData() == null) {
                    sendCouponMsg = productSaleRes.getMessage();
                } else {
                    var cardRes = productSaleRes.getFormatData(ProductSaleRes.class);
                    if (cardRes != null && !CollectionUtils.isEmpty(cardRes.getCardTransInfoArray())) {
                        if (cardRes.getBillNo().equals(dbOrder.getOrderNo().concat("_Reward"))) {
                            cardTransInfoList = cardRes.getCardTransInfoArray();
                        }
                    } else {
                        sendCouponMsg = "支付成功，售卡成功，未能获取提货卡卡号";
                    }
                }

                for (var i=0; i < dbOrder.getNum(); i++) {
                    //创建奖励记录
                    XHRewardRecord cardRecord = XHRewardRecord.CreateEntity(XHRewardRecord.class);
                    var recordNo = autoIncrementedStringRepository.getNextCode("RS"+dbOrder.getMallid(), dbOrder.getMallid(), "XHRewardRecord", "RecordNo", 0L, "0000000000");
                    List<ConciseOperateLog> logs = new ArrayList<>();
                    logs.add(new ConciseOperateLog(dbOrder.getUserID(), "", LocalDateTime.now(), "用户购卡-奖励提货卡"));
                    cardRecord.setMallid(dbOrder.getMallid());
                    cardRecord.setUserID(dbOrder.getUserID());
                    cardRecord.setOrderNo(dbOrder.getOrderNo());
                    cardRecord.setOrderID(dbOrder.getId());
                    cardRecord.setType(3);//奖励卡
                    cardRecord.setRecordNo(recordNo);
                    cardRecord.setCount(1);
                    cardRecord.setCardActID(dbConfig.getRewardCardInfo().getCardActID());
                    cardRecord.setCardActNo(dbConfig.getRewardCardInfo().getCardActNo());
                    cardRecord.setCardProductID(dbConfig.getRewardCardInfo().getCardProductID());
                    cardRecord.setProductBinID(dbConfig.getRewardCardInfo().getProductBinID());
                    //endregion
                    if(!CollectionUtils.isEmpty(cardTransInfoList) && cardTransInfoList.size() == dbOrder.getNum()){
                        ProductSaleRes.CardTransInfo cardTransInfo = cardTransInfoList.get(i);
                        cardRecord.setStoreCardNo(cardTransInfo.getCardNo());
                        cardRecord.setStatus(1);
                        logs.add(new ConciseOperateLog(dbOrder.getUserID(), "", LocalDateTime.now(), "奖励提货卡发放成功"));
                    }else{
                        cardRecord.setStatus(-1);
                        logs.add(new ConciseOperateLog(dbOrder.getUserID(), "", LocalDateTime.now(), "奖励提货卡发放失败".concat(sendCouponMsg)));
                    }
                    cardRecord.setLogs(logs);
                    cardRecord = rewardRecordRepository.saveEntity(cardRecord);

                    rewardRecordList.add(cardRecord);
                }

            }

        }
        //endregion

        if(!CollectionUtils.isEmpty(rewardRecordList)){
            var count = rewardRecordList.stream().filter(x -> x.getStatus() == 1).collect(Collectors.toList()).size();
            XHStoredOrder entityOrder = dbOrder.CreateEntity();
            if(count == rewardRecordList.stream().count()){
                entityOrder.setRewardStatus(1);
                //全部发放成功后，更新order表的pay_bonus_send_status为发放成功
                rewardSendTaskRepository.successTask(task.getId());
            }else if(count == 0){
                entityOrder.setRewardStatus(3);
            }else{
                entityOrder.setRewardStatus(2);
            }
            orderRepository.saveEntity(entityOrder);
        }

        response.code = CodeEnum.SUCCESS.getCode();
        response.data = true;
        return response;

    }


    //endregion service


    //region 发消息
    private void sendMessage(XHStoredOrder order){
        //region 发消息模板 推送消息
        try {
            CompletableFuture.runAsync(() -> {
                var sendRequest = new SendMessageRequest();
                sendRequest.Module = "custombusiness";
                sendRequest.Event = "XingHeCZK_OrderNotice";//订单通知
                String cardType = "";
                String orderType = "";
                if(order.getCardType() != null){
                    if(order.getCardType().equals(1)){
                        cardType = "通用提货卡";
                        orderType = "购卡";
                    }else if(order.getCardType().equals(2)){
                        cardType = "品类提货卡";
                        orderType= "购卡";
                    }else{
                        orderType = "充值";
                    }
                }
                Map<String, String> parameters = new HashMap<>();
                parameters.put("CardType", Objects.requireNonNullElse(cardType, ""));//提货卡类型
                parameters.put("OrderType", Objects.requireNonNullElse(orderType, ""));//订单类型
                parameters.put("CardTitle", Objects.requireNonNullElse(order.getCardName(), ""));//提货卡名称
                parameters.put("ActivityTitle", Objects.requireNonNullElse(order.getCardActivityTitle(), ""));//提货卡活动名称
                parameters.put("OrderNo", Objects.requireNonNullElse(order.getOrderNo(), ""));//订单编号
                sendRequest.Parameters = parameters;
                sendRequest.MallId = order.getMallid();
                var userAuth = new UserAuth();
                userAuth.UserId = order.getUserID();
                userAuth.Mobile = order.getMobile();
                userAuth.UserType = 1;
                sendRequest.UserAuth = userAuth;
                messageCenterClient.sendMessage(sendRequest);
            });
        } catch (Exception exception) {

        }
        //endregion
    }
    //endregion
}
