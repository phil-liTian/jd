package com.jd.mallcoo.custom.mpcore.service.custom;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.custom.common.enums.PayTypeEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskFormEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.dto.wushang.CouponChangeResponse;
import com.jd.mallcoo.custom.contract.dto.yidigang.PayNotifyResponse;
import com.jd.mallcoo.custom.contract.request.xingheCZK.IprfByOrderIdRequest;
import com.jd.mallcoo.custom.contract.request.xingheCZK.QueryIprfByOrderIdRequest;
import com.jd.mallcoo.custom.contract.response.xingheCZK.QueryIprfByOrderIdResponse;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.GetUserEnergyListRequest;
import com.jd.mallcoo.custom.mp.contract.request.jinguanghua.GetStoredCardRefundOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.request.jinguanghua.RefundByAdminRequest;
import com.jd.mallcoo.custom.mp.contract.request.xingheCZK.*;
import com.jd.mallcoo.custom.mp.contract.request.yidigang.QryInvoicingConfigReq;
import com.jd.mallcoo.custom.mp.contract.request.yidigang.SaveInvoicingConfigReq;
import com.jd.mallcoo.custom.mp.contract.request.yubei.UpdateDrawLotsStatusRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.UserEnergyResponse;
import com.jd.mallcoo.custom.mp.contract.response.huiju.CouponInformationModel;
import com.jd.mallcoo.custom.mp.contract.response.xingheCZK.*;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.QryInvoicingConfigRes;
import com.jd.mallcoo.custom.mpcore.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.CancelVerifiParam;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.GetRuleListByIDReponse;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.GetRuleListByIDRequest;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetShopListByIDsRequest;
import com.jd.mallcoo.custom.mpcore.client.paycenter.ClientPay;
import com.jd.mallcoo.custom.mpcore.client.paycenter.dto.RefundRequest;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.AnyRequest;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.ThirdApi;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.ModifyVipBonusRevokeRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xingheCZK.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.yidigang.InvoicingConfigRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.CommonUploadUtil;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJCarbonDetail;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.InvoicingConfig;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;

import javax.validation.Valid;
import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.Period;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;


@Service
public class XingHeCZKService extends ServiceBase {
    @Autowired
    private ClientPay clientPay;
    @Autowired
    private MallClient mallClient;
    @Autowired
    private MallClient mallServiceClient;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private ClientCoupon clientCoupon;
    @Autowired
    private ThirdApi trdApiClient;
    @Autowired
    private CommonUploadUtil commonUploadUtil;
    @Autowired
    private XHStoredConfigRepository configRepository;
    @Autowired
    private XHStoredValueCardRepository valueCardRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;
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
    private InvoicingConfigRepository invoicingConfigRepository;
    @Autowired
    private XHRewardRecordRepository rewardRecordRepository;
    @Autowired
    private  XHDeductionRecordRepository deductionRecordRepository;

    @Autowired
    private XHPaymentOrderInfoRepository paymentOrderInfoRepository;
    @Autowired
    private XHRefundOrderInfoRepository refundPaymentOrderRepository;
    @Autowired
    private XHStoredPresentStatisticsRepository statisticsRepository;


    @Autowired
    private XHStoredOrderRewardInfoRepository orderRewardInfoRepository;


    /**
     * 购卡奖励券投放渠道ID
     */
    private final int czkChannelID = 58;

    public GetStoredCardConfigResponse getStoredCardConfig( BaseMallIDRequest request){

        var config = configRepository.queryOneByMallId(request.getMallID());
        if (config != null) {
            var result = ModelConverterUtil.toVo(config, GetStoredCardConfigResponse.class);
            return result;
        }
        throw new BizException(0, "请先完成提货卡基础配置！");

    }

    public Boolean saveStoredCardConfig(SaveStoredCardConfigRequest request){

        //实体构建
        XHStoredConfig entity = ModelConverterUtil.toVo(request, XHStoredConfig.class);
        entity = entity.CreateEntity(true);
        entity.setId(request.getId());
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        if(entity.getRechargeType() == null){
            entity.setRechargeAmountConfig(null);
        }
        if(!CollectionUtils.isEmpty(entity.getRechargeAmountConfig())){
            BigDecimal max = new BigDecimal("9999");
            for (var rechargeConfig : entity.getRechargeAmountConfig()) {
                if(rechargeConfig != null && rechargeConfig.getDeductionMaxAmount() != null && rechargeConfig.getDeductionMaxAmount().compareTo(max) > 0){
                    rechargeConfig.setDeductionMaxAmount(max);
                }
            }
        }

        //查 商户，存logo
        if(!CollectionUtils.isEmpty(request.getShopInfoList())){
             var shopIDs = request.getShopInfoList().stream().map(x -> x.getId()).collect(Collectors.toList());
                var shopRes = mallClient.GetShopListByIDs(new GetShopListByIDsRequest(request.getMallID(), shopIDs));
                if(shopRes.getCode() == 1 && shopRes.getData() != null){
                    if (!CollectionUtils.isEmpty(shopRes.getData().ShopList)) {
                        entity.getShopInfoList().forEach(item -> {
                            var shop = shopRes.getData().ShopList.stream().filter(x -> x.ShopID == item.getId()).findFirst().orElse(null);
                            if (shop != null) {
                                item.setLogo(shop.Logo);
                                if(shop.FloorID == 0 && StringUtils.isEmpty(shop.FloorName)){
                                    item.setFloorName(null);
                                    item.setFloorID(null);
                                    item.setDoorNo(null);
                                }else{
                                    item.setFloorID(shop.FloorID);
                                    item.setFloorName(shop.FloorName);
                                    item.setDoorNo(shop.DoorNo);
                                }

                            }
                        });
                    }
                }
        }

        //修改或新增
        XHStoredConfig globalConfigSaveOrUpdate = configRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return true;
    }

    //region 列表页 接口

    /**
     * 获取提货卡列表
     */
    public Pager<ShoppingCardResponse> getStoredCardList(GetShoppingCardListRequest request) {
        Pager<ShoppingCardResponse> pageInfo = valueCardRepository.qryStoredCardListPage(request);
        if(!CollectionUtils.isEmpty(pageInfo.getData())){
            var configInfo = configRepository.queryOneByMallId(request.getMallID());
            for (var cardInfo : pageInfo.getData()) {
                if(cardInfo.getCardType() == 1){
                    cardInfo.setShopInfoList(new ArrayList<>());
                    if(configInfo != null && !CollectionUtils.isEmpty(configInfo.getShopInfoList())){
                        cardInfo.setShopInfoList(ModelConverterUtil.toVos(configInfo.getShopInfoList(), ShopInfoV3Dto.class));
                    }
                }
            }
        }
        return pageInfo;
    }

    /**
     * 获取提货卡详情
     */
    public ShoppingCardResponse getStoredCardDetail(BaseIdRequest request) {
        if(request.getId() > 0){
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
            var info = valueCardRepository.queryOne(criteria);
            if(info == null){
                throw new BizException(0, "提货卡详情不存在！");
            }
            //region 查询券中心剩余库存
            if(info.getRewardCouponInfo() != null) {
                List<CouponInfoModel> couponInfoList = new ArrayList<>(){{
                    add(info.getRewardCouponInfo());
                }};
                var couponList = RefreshCouponInfo(couponInfoList);
                var couponInfo = couponList.stream().findFirst().orElse(null);
                if(couponInfo != null){
                    var rewardCoupon = info.getRewardCouponInfo();
                    rewardCoupon.setStoreOverCount(couponInfo.getStoreOverCount());
                    rewardCoupon.setStoreCount(couponInfo.getStoreCount());
                    info.setRewardCouponInfo(rewardCoupon);
                }
            }
            if(!CollectionUtils.isEmpty(info.getRewardCouponInfoList())){
                var couponList = RefreshCouponInfo(info.getRewardCouponInfoList());
                if(!CollectionUtils.isEmpty(couponList)){
                    for(var couponInfo : info.getRewardCouponInfoList()){
                        var rewardCoupon = couponList.stream().filter(dbCoupon -> dbCoupon.getRuleID() == couponInfo.getRuleID()).findFirst().orElse(null);
                        if(rewardCoupon != null){
                            couponInfo.setStoreOverCount(rewardCoupon.getStoreOverCount());
                            couponInfo.setStoreCount(rewardCoupon.getStoreCount());
                        }
                    }
                }
            }else{
                if(info.getRewardCouponInfo() != null){
                    info.setRewardCouponInfoList(new ArrayList<>(){{
                        add(info.getRewardCouponInfo());
                    }});
                }
            }
            //endregion
            var result = ModelConverterUtil.toVo(info, ShoppingCardResponse.class);
            return result;
        }
        throw new BizException(0, "未查询到提货卡详情！");
    }


    /**
     * 更新权重值
     */
    public Boolean updateStoredCardRank(UpdateShoppingCardStatusRequest request) {
        XHStoredValueCard entity = XHStoredValueCard.CreateEntity(XHStoredValueCard.class);
        entity.setId(request.getId());

        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        XHStoredValueCard queryById = valueCardRepository.queryOne(criteria);
        if (queryById == null) {
            throw new BizException(0, "此提货卡信息不存在！");
        }
        entity.setRank(request.getRank());
        if(queryById.getVersion() != null){
            entity.setVersion(queryById.getVersion() + 1);
        }else{
            entity.setVersion(1);
        }
        defaualVal(entity);
        if(valueCardRepository.updateById(entity)){
            return true;
        }
        return false;
    }


    /**
     * 复制提货卡活动
     */
    public Long copyStoredCardByID(IdRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        XHStoredValueCard queryById = valueCardRepository.queryOne(criteria);
        if (queryById == null) {
            throw new BizException(0, "此活动信息不存在！");
        }

        XHStoredValueCard entity = queryById.CreateEntity(true);
        entity.setId(0);
        entity.setProductBinID("");
        entity.setCardProductID("");
        entity.setStatus(2);
        var itemNo = autoIncrementedStringRepository.getNextCode("CZK"+request.getMallID(), request.getMallID(), XHStoredValueCard.class.getName(),
                "CardActivityNo", "00000");
        entity.setCardActivityNo(itemNo);
        entity.setVersion(0);
        entity.setSalesCount(0);
        if(entity.getRewardCouponInfo() != null){
            entity.setRewardCouponInfo(null);
        }
        if(entity.getRewardCouponInfoList() != null){
            entity.setRewardCouponInfoList(null);
        }
        defaualVal(entity);

        XHStoredValueCard dbEntity = valueCardRepository.saveEntity(entity);

        return dbEntity.getId();

    }



    /**
     * 修改提货卡活动 状态
     */
    public Boolean changeStoredCardStatus(UpdateShoppingCardStatusRequest request) {
        XHStoredValueCard entity = XHStoredValueCard.CreateEntity(XHStoredValueCard.class);
        if (request.getStatus() != null) {
            if (request.getStatus() == 1) {
                //上架
                entity.setStatus(1);
            } else if (request.getStatus() == 2) {
                //下架
                entity.setStatus(2);
            } else if (request.getStatus() == -1) {
                //删除
                entity.setIsDel(true);
            }
            entity.setId(request.getId());
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
            XHStoredValueCard queryById = valueCardRepository.queryOne(criteria);
            if (queryById == null) {
                throw new BizException(0, "此活动信息不存在！");
            }
            if(request.getStatus() == 1){
                // 验证 商品ID（可为空） 、 卡BIN 不能相同
                if(StringUtils.isEmpty(queryById.getProductBinID())){
                    throw new BizException(0, "请先完善必填字段");
                }
                var binCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).ne(request.getId()).and("Status").is(1).and("ProductBinID").is(queryById.getProductBinID());
//                        .orOperator(Criteria.where("CardProductID").is(queryById.getCardProductID()),Criteria.where("ProductBinID").is(queryById.getProductBinID()));
                var binCardValue = valueCardRepository.query(binCriteria);
                if(!binCardValue.isEmpty()){
                    //当前商品ID 已存在
                    throw new BizException(0, "当前卡BIN已存在");
                }
            }

            defaualVal(entity);
            if(queryById.getVersion() != null){
                entity.setVersion(queryById.getVersion() + 1);
            }else{
                entity.setVersion(1);
            }
            if (valueCardRepository.updateById(entity)) {
                //todo 还原 已投放券
                if(!CollectionUtils.isEmpty(queryById.getRewardCouponInfoList()) && request.getStatus() == -1){
                    //释放已投放券渠道库存
                    List<CouponInformationModel> oldCouponInfo = new ArrayList<>();
                    List<CouponInformationModel> newCouponInfo = new ArrayList<>();
                    var oldCoupon = ModelConverterUtil.toVos(queryById.getRewardCouponInfoList(), CouponInformationModel.class);
                    oldCouponInfo.addAll(oldCoupon);
                    List<CouponInformationModel> couponList = ChangeCouponInfo(oldCouponInfo, newCouponInfo, request.getMallID(), queryById.getCardActivityNo(),  queryById.getCardTitle(), czkChannelID);
                }

                return true;
            }
            throw new BizException(0, "操作失败！");
        }
        throw new BizException(0, "此操作不存在！");
    }



    /**
     * 修改提货卡活动 状态
     */
    @Deprecated
    public Boolean changeStoredCardUsageRules(UpdateShoppingCardRequest request) {
        valueCardRepository.updateUsageRulesById(request.getId(), request.getUsageRules());
        return true;
    }


    /**
     * 更新状态
     * @param request
     * @return
     */
    public Boolean updateStoredCardListStatus(UpdateDrawLotsStatusRequest request){

        if(CollectionUtils.isEmpty(request.getIdList())){
            throw new BizException(0, "参数异常！");
        }
        var listRes = valueCardRepository.query(Criteria.where(DBConsts.ID).in(request.getIdList()).and(DBConsts.MAll_ID).is(request.getMallID()));
        if(listRes == null || listRes.size() != request.getIdList().size()){
            throw new BizException(0, "参数异常,导致未查询到所有提货卡");
        }

        if(request.getStatus() == 1 ){

            StringBuilder message = new StringBuilder();
            Map<String, List<Long>> binStrToIds = listRes.stream()
                    .collect(Collectors.groupingBy(XHStoredValueCard::getProductBinID,
                            Collectors.mapping(XHStoredValueCard::getId, Collectors.toList())));

            binStrToIds.forEach((binStr, ids) -> {
                if (ids.size() > 1) {
                    message.append("BinID: ").append(binStr).append(";重复的ID: ").append(ids.toString()).append(";");
                }
                if (StringUtils.isEmpty(binStr)) {
                    message.append("提货卡ID: ").append(ids.toString()).append("缺少BinID;");
                }
            });
            if(message.length() > 0){
                throw new BizException(0, "批量操作中存在异常的 BinID！" + message.toString());
            }

            var binList = listRes.stream().map(xhStoredValueCard -> xhStoredValueCard.getProductBinID()).collect(Collectors.toList());
            var binCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).nin(request.getIdList()).and("Status").is(1).and("ProductBinID").in(binList);
            var binCardValueList = valueCardRepository.query(binCriteria);

            if(!CollectionUtils.isEmpty(binCardValueList)){

                binCardValueList.addAll(listRes);
                Map<String, List<Long>> binCardList = binCardValueList.stream()
                        .collect(Collectors.groupingBy(XHStoredValueCard::getProductBinID,
                                Collectors.mapping(XHStoredValueCard::getId, Collectors.toList())));
                binCardList.forEach((binStr, ids) -> {
                    if (ids.size() > 1) {
                        message.append("BinID: ").append(binStr).append(";重复的ID: ").append(ids.toString()).append(";");
                    }
                });
                if(message.length() > 0){
                    throw new BizException(0, "批量上架中存在异常的BinID！" + message.toString());
                }
            }
        }

        var update = valueCardRepository.BatchUpdateStatus(listRes.stream().map(XHStoredValueCard::getId).collect(Collectors.toList()), request.getMallID(), request.getStatus());
        if(update){
            return true;
        }

        throw new BizException(0, "操作失败！");

    }

    /**
     * 保存提货卡详情
     */
    public Boolean updateStoredCard(UpdateShoppingCardRequest request) {
        if(request.getId() == null){
            request.setId(0L);
        }
        if(request.getStoreCount() == null || request.getStoreCount() < 0){
            throw new BizException(0, "当前商品库存异常");
        }

        // 验证 商品ID（可空） 、 卡BIN 不能相同
        var binCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).ne(request.getId()).and("ProductBinID").is(request.getProductBinID());
//                .orOperator(Criteria.where("CardProductID").is(request.getCardProductID()),Criteria.where("ProductBinID").is(request.getProductBinID()));
        var binCardValue = valueCardRepository.query(binCriteria);
        if(!binCardValue.isEmpty()){
            //当前商品ID 已存在
            throw new BizException(0, "当前卡BIN已存在");
        }

        //实体构建
        XHStoredValueCard entity = ModelConverterUtil.toVo(request, XHStoredValueCard.class);
        entity = entity.CreateEntity(true);
        entity.setId(request.getId());
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        //面值不允许输入，计算得出
        if(request.getExpansionAmount() != null){
            entity.setDisplayAmount(entity.getSalesAmount().add(entity.getExpansionAmount()));
        }else{
            entity.setDisplayAmount(entity.getSalesAmount());
        }
        BigDecimal max = new BigDecimal("9999");
        if(entity.getDeductionMaxAmount() != null && entity.getDeductionMaxAmount().compareTo(max) > 0){
            entity.setDeductionMaxAmount(max);
        }

        if (entity.getStartTime().compareTo(entity.getEndTime()) == 0) {
            throw new BizException(0, "操作失败，提货卡活动有效期异常！");
        }

        if (request.getId() <= 0) {
            var itemNo = autoIncrementedStringRepository.getNextCode("CZK"+request.getMallID(), request.getMallID(), XHStoredValueCard.class.getName(),
                    "CardActivityNo", "00000");
            entity.setCardActivityNo(itemNo);
            entity.setSalesCount(0);//已售数量赋初值；
            entity.setVersion(0);
        }
        if(entity.getSalesCount() <= 0){
            entity.setSalesCount(0);
        }else{
            entity.delChange("SalesCount");
        }

        List<CouponInformationModel> oldCouponInfo = new ArrayList<>();
        List<CouponInformationModel> newCouponInfo = new ArrayList<>();
        //无奖励券，去除券配置
        if(!request.isHasRewardCoupon()){
            request.setRewardCouponInfo(null);
            request.setRewardCouponInfoList(null);
            //奖励多券
            entity.setRewardCouponInfo(null);
            entity.setRewardCouponInfoList(null);
        }else {
            if(CollectionUtils.isEmpty(request.getRewardCouponInfoList())){
                if(request.getRewardCouponInfo() != null){
                    CouponInformationModel requestCouponModel = ModelConverterUtil.toVo(request.getRewardCouponInfo(), CouponInformationModel.class);
                    requestCouponModel.setSendCount(1);
                    request.setRewardCouponInfoList(new ArrayList<>(){{
                        add(requestCouponModel);
                    }});
                    entity.setRewardCouponInfoList(new ArrayList<>(){{
                        add(ModelConverterUtil.toVo(requestCouponModel, CouponInfoModel.class));
                    }});
                }
            }else {
                request.setRewardCouponInfo(null);
                entity.setRewardCouponInfo(null);
            }
        }

        if(!request.isHasRewardStoredCard()){
            request.setRewardCardInfo(null);
            entity.setRewardCardInfo(null);
        }

        if(request.getRewardCouponInfo() != null){
            request.getRewardCouponInfo().setPutInCount(request.getStoreCount());
        }

        //计算 多券，投放量
        if(!CollectionUtils.isEmpty(request.getRewardCouponInfoList())){
            for (CouponInformationModel couponModel : request.getRewardCouponInfoList()) {
                if(couponModel.getSendCount() != null && couponModel.getSendCount() > 0){
                    couponModel.setPutInCount(couponModel.getSendCount() * request.getStoreCount());
                }
            }
        }

        if(request.getId() > 0){
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
            XHStoredValueCard dbCard = valueCardRepository.queryOne(criteria, true);
            if(dbCard.getVersion() != null){
                entity.setVersion(dbCard.getVersion() + 1);
            }else{
                entity.setVersion(1);
            }

            if(CollectionUtils.isEmpty(dbCard.getRewardCouponInfoList()) && dbCard.getRewardCouponInfo() != null){
                CouponInfoModel requestCouponModel = ModelConverterUtil.toVo(dbCard.getRewardCouponInfo(), CouponInfoModel.class);
                requestCouponModel.setSendCount(1);
                dbCard.setRewardCouponInfoList(new ArrayList<>(){{
                    add(requestCouponModel);
                }});
            }

            if(!CollectionUtils.isEmpty(dbCard.getRewardCouponInfoList())){
                Set<Long> requestRuleIDs = new HashSet<>();
                if(!CollectionUtils.isEmpty(request.getRewardCouponInfoList())){
                    requestRuleIDs = request.getRewardCouponInfoList().stream()
                            .map(CouponInformationModel::getRuleID)
                            .collect(Collectors.toSet());
                }
                Set<Long> finalRequestRuleIDs = requestRuleIDs;
                List<CouponInfoModel> oldCouponInfoList = dbCard.getRewardCouponInfoList().stream()
                        .filter(couponModel -> couponModel!= null && couponModel.getPutID() > 0)
                        .filter(couponModel ->!finalRequestRuleIDs.contains(couponModel.getRuleID()))
                        .collect(Collectors.toList());

                oldCouponInfo = ModelConverterUtil.toVos(oldCouponInfoList, CouponInformationModel.class);
            }

            if (request.getRewardCouponInfo() != null && request.getStoreCount() != dbCard.getStoreCount()) {
                request.getRewardCouponInfo().setUpdatePutInCount(request.getStoreCount() - dbCard.getStoreCount());
            }

            if(!CollectionUtils.isEmpty(request.getRewardCouponInfoList()) && !CollectionUtils.isEmpty(dbCard.getRewardCouponInfoList())){
                for (CouponInformationModel couponModel : request.getRewardCouponInfoList()) {
                    var oldCoupon = dbCard.getRewardCouponInfoList().stream()
                            .filter(dbCoupon -> dbCoupon != null && dbCoupon.getPutID() > 0)
                            .filter(dbCoupon -> dbCoupon.getRuleID() == couponModel.getRuleID()).findFirst().orElse(null);
                    if(oldCoupon != null){
                        couponModel.setUpdatePutInCount(request.getStoreCount() * couponModel.getSendCount() - dbCard.getStoreCount() * oldCoupon.getSendCount() );
                    }
                }
            }

        }

        //查 商户，存logo
        if(!CollectionUtils.isEmpty(request.getShopInfoList())){
            var shopIDs = request.getShopInfoList().stream().map(x -> x.getId()).collect(Collectors.toList());
            var shopRes = mallClient.GetShopListByIDs(new GetShopListByIDsRequest(request.getMallID(), shopIDs));
            if(shopRes.getCode() == 1 && shopRes.getData() != null){
                if (!CollectionUtils.isEmpty(shopRes.getData().ShopList)) {
                    entity.getShopInfoList().forEach(item -> {
                        var shop = shopRes.getData().ShopList.stream().filter(x -> x.ShopID == item.getId()).findFirst().orElse(null);
                        if (shop != null) {
                            item.setLogo(shop.Logo);
                            item.setPinYin(shop.PinYin);
                            if(shop.FloorID == 0 && StringUtils.isEmpty(shop.FloorName)){
                                item.setFloorName(null);
                                item.setFloorID(null);
                                item.setDoorNo(null);
                            }else{
                                item.setFloorID(shop.FloorID);
                                item.setFloorName(shop.FloorName);
                                item.setDoorNo(shop.DoorNo);
                            }

                        }
                    });
                }
            }
        }

        //投放券  新增券可以投放
        try {
            if(request.getRewardCouponInfo() != null){
                var couponInfo = request.getRewardCouponInfo();//ModelConverterUtil.toVo(request.getRewardCouponInfo(), CouponInformationModel.class);
                newCouponInfo.add(couponInfo);
                if(couponInfo.getPutID() > 0){
                    oldCouponInfo.add(couponInfo);
                }
            }

            if(!CollectionUtils.isEmpty(request.getRewardCouponInfoList())){
                newCouponInfo = ModelConverterUtil.toVos(request.getRewardCouponInfoList(), CouponInformationModel.class);
                List<CouponInformationModel> hasPutIDList = newCouponInfo.stream().filter(cModel -> cModel!= null && cModel.getPutID() > 0).collect(Collectors.toList());
                if(!CollectionUtils.isEmpty(hasPutIDList)){
                    oldCouponInfo.addAll(hasPutIDList);
                }
            }

            List<CouponInformationModel> couponList = ChangeCouponInfo(oldCouponInfo, newCouponInfo, request.getMallID(), entity.getCardActivityNo(),  entity.getCardTitle(), czkChannelID);
            if(!couponList.isEmpty()){
                if(entity.getRewardCouponInfo() !=null){
                    for (CouponInformationModel coupon : couponList) {
                        if(coupon.getRuleID() == entity.getRewardCouponInfo().getRuleID()){
                            entity.getRewardCouponInfo().setPutID(coupon.getPutID());
                        }
                    }
                }
                for(CouponInfoModel coupon : entity.getRewardCouponInfoList()){
                    var rewardCoupon = couponList.stream().filter(cModel -> cModel.getRuleID() == coupon.getRuleID()).findFirst().orElse(null);
                    if(rewardCoupon != null){
                        coupon.setPutID(rewardCoupon.getPutID());
                    }
                }
            }
        }catch (Exception ex){
            throw new BizException(0, String.format("券投放失败：%s", ex.getMessage()));
        }

        //修改或新增
        XHStoredValueCard globalConfigSaveOrUpdate = valueCardRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }

        return true;
    }


    //endregion

    //region 订单接口
    /**
     * 获取提货卡订单列表
     */
    public Pager<ShoppingCardOrderResponse> getStoredCardOrderList(GetShoppingCardOrderListRequest request) {

        //校验购买时间
        if(request.getTimeStart() == null || request.getTimeEnd() == null){
            throw new BizException(0, "仅支持查询最近一年的订单");
        }
        Period period = Period.between(request.getTimeStart().toLocalDate(), request.getTimeEnd().toLocalDate());
        if(period.getYears() >= 1){
            throw new BizException(0, "仅支持查询最近一年内的订单");
        }

        Pager<ShoppingCardOrderResponse> pageInfo = orderRepository.qryStoredCardOrderListPage(request, false);

        var mallRequest = new GetMallInfoRequest();
        mallRequest.setMallid(request.getMallID());
        var mallInfo = mallServiceClient.GetMallInfo(mallRequest);

        if(pageInfo != null && pageInfo.getData() != null){

            List<XHDeductionRecord> recordList = new ArrayList<>();
            //查询订单，对应折扣信息
            List<Integer> typeList = new ArrayList() {{
                add(1);
                add(2);
                add(3);
            }};
            List<Long> orderIDList = pageInfo.getData().stream().filter(x -> x.getType() != null && typeList.contains(x.getType())).map(ShoppingCardOrderResponse::getId).collect(Collectors.toList());
            if(!CollectionUtils.isEmpty(orderIDList)){
                recordList = deductionRecordRepository.getRecordByID(orderIDList);
            }

            for (ShoppingCardOrderResponse orderDto : pageInfo.getData()) {
                List<XHDeductionRecord> records = recordList.stream().filter(x -> Objects.equals(x.getOrderID(), orderDto.getId())).collect(Collectors.toList());
                if(!CollectionUtils.isEmpty(records)){
                    for (XHDeductionRecord record : records) {
                        if(record != null && record.getStatus() == 1){
                            if(record.getType() == 1){
                                orderDto.setBonus(record.getBonus());
                            }else if(record.getType() == 2 && !CollectionUtils.isEmpty(record.getCouponModels())){
                                orderDto.setCount(record.getCount());
                                StringBuilder name = new StringBuilder();
                                StringBuilder ruleID = new StringBuilder();
                                StringBuilder ruleNo = new StringBuilder();
                                for (XHDeductionRecord.DeductionCouponModel model : record.getCouponModels()) {
                                    name.append(model.getName()).append(",");
                                    ruleID.append(model.getRuleID()).append(",");
                                    if(StringUtils.isNotEmpty(model.getRuleNo())){
                                        ruleNo.append(model.getRuleNo()).append(",");
                                    }
                                }
                                String names = name.toString();
                                if (!names.isEmpty()) {
                                    orderDto.setName(names.substring(0, names.length() - 1));
                                }
                                String ruleIDs = ruleID.toString();
                                if (!ruleIDs.isEmpty()) {
                                    orderDto.setRuleID(ruleIDs.substring(0, ruleIDs.length() - 1));
                                }
                                String ruleNos = ruleNo.toString();
                                if (!ruleNos.isEmpty()) {
                                    orderDto.setRuleNo(ruleNos.substring(0, ruleNos.length() - 1));
                                }
                            }
                        }
                    }
                }
//                XHDeductionRecord record = recordList.stream().filter(x -> Objects.equals(x.getOrderID(), orderDto.getId())).findFirst().orElse(null);

                if(orderDto.getCardType() != null){
                    if(orderDto.getCardType() == 0 || orderDto.getCardType() == 3){
                        orderDto.setNum(1);
                        if(orderDto.getExpansionAmount() != null && orderDto.getExpansionAmount().compareTo(BigDecimal.ZERO) > 0){
                            orderDto.setRechargePromotion(orderDto.getExpansionAmount());
                        }else{
                            if(orderDto.getDisplayAmount() != null){
                                orderDto.setRechargePromotion(orderDto.getDisplayAmount().subtract(orderDto.getSalesAmount()));
                            }
                        }
                    }else{
                        if(orderDto.getExpansionAmount() != null){
                            orderDto.setPurchasePromotion(orderDto.getExpansionAmount().multiply(new BigDecimal(orderDto.getNum())).setScale(2, RoundingMode.FLOOR));
                        }
                    }
                }
                if(orderDto.getPayChannel() != null){
                    if(orderDto.getPayChannel() > 0){
                        orderDto.setPayChannelStr(PayTypeEnum.getDesc(orderDto.getPayChannel()));
                    }
                }
                if(mallInfo.getCode() == 1 && mallInfo.getData() != null){
                    orderDto.setMallName(mallInfo.getData().MallName);
                }
            }
        }

        return pageInfo;
    }


    public BizResult<String> exportStoredCardOrderListV2(GetShoppingCardOrderListRequest request){
        // 全量查询
        request.setPageIndex(0);
        Pager<ShoppingCardOrderResponse> data = orderRepository.qryStoredCardOrderListPage(request, true);
        if (data == null || data.getData() == null) {
            throw new BizException(0, "导出数据为空");
        }

        long totalDataCount = data.getTotalCount();
        int pageSize = 100;

        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(getCurrUser().getId());
        addExportRequest.setUserName(getCurrUser().getName());
        addExportRequest.setMallID(request.getMallID());
        addExportRequest.setExportType(20088);//提货卡订单列表 导出
        addExportRequest.setFilterExp("");
        addExportRequest.setGroupID(0L);

        String fileName = "提货卡订单列表-" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS")) + ".xlsx";

        // 使用通用方法写入数据
        commonUploadUtil.exportBigDataExcel(fileName, totalDataCount, pageSize, addExportRequest, ShoppingCardOrderResponse.class, (pageNumber, pageSizeParam) -> {
            request.setPageIndex(pageNumber);
            request.setPageSize(pageSizeParam);
            return getStoredCardOrderList(request).getData();
        });

        return new BizResult<>("");

    }


    /**
     * 管理员 操作 - 退款（订单退款、退款单退款）
     */
    public Boolean refundByAdmin(RefundByAdminRequest request) {

        //region 查询订单状态
        Criteria whereOrder = Criteria.where("MallID").is(request.getMallID()).and("OrderNo").is(request.getOrderNo());
        var orderModel = orderRepository.queryOne(whereOrder);
        if (orderModel == null) {
            throw new BizException(0, "未找到订单");
        }
        //endregion
        //订单退款
        if (request.getType() != null && request.getType() == 1) {
            if (!orderModel.getOrderStatus().equals(4)) {
                //支付成功，制卡失败，才可以管理员退款
                throw new BizException(0, "订单状态异常，不可退卡");
            }
            //查询是否已有退款单，已完成退款
            Criteria whereRefundOrder = Criteria.where("MallID").is(orderModel.getMallid()).and("OrderNo").is(request.getOrderNo());
            var refundOrderDB = refundOrderRepository.query(whereRefundOrder);
            if (!CollectionUtils.isEmpty(refundOrderDB)) {
                throw new BizException(0, "订单已生成退款单");
            }

//            if(orderModel.getCardType() == 0){
//                throw new BizException(0, "充值订单不支持退款");
//            }
            //制卡失败，整单退款
            XHStoredOrder dbOrder = orderModel.CreateEntity();
            dbOrder.setLogs(orderModel.getLogs());
            //region 制卡失败，管理员，发起退款
            LocalDateTime refundTime = LocalDateTime.now();
            var refundNo = autoIncrementedStringRepository.getNextCode("CZ_R"+orderModel.getMallid(), orderModel.getMallid(), XHStoredRefundOrder.class.getName(), "RefundOrderNo", "00000000");
            dbOrder.getLogs().add(new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("管理员发起手动退款")));
            //创建退款单
            XHStoredRefundOrder refundOrder = XHStoredRefundOrder.CreateEntity(XHStoredRefundOrder.class);
            refundOrder.setCardType(orderModel.getCardType());
            refundOrder.setMallid(orderModel.getMallid());
            refundOrder.setOrderNo(orderModel.getOrderNo());
            refundOrder.setRefundOrderNo(refundNo);
            refundOrder.setUserID(orderModel.getUserID());
            refundOrder.setCardNo(orderModel.getCardNo());
            refundOrder.setMobile(orderModel.getMobile());
            refundOrder.setDisplayAmount(orderModel.getDisplayAmount());
            refundOrder.setRefundTime(refundTime);
            if(!CollectionUtils.isEmpty(orderModel.getCardInfoList())){
                var storeCardNo = orderModel.getCardInfoList().stream().findFirst().orElse(null);
                if(storeCardNo != null){
                    refundOrder.setStoreCardNo(storeCardNo.getStoreCardNo());
                }
            }
            List<ConciseOperateLog> refundOrderLog = new ArrayList<>() {{
                add(new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "管理员发起退款申请"));
            }};

            //计算 单张卡 实付金额
            if (orderModel.getPayAmount() == null || orderModel.getPayAmount().doubleValue() <= 0) {
                //处理 0 元订单，直接修改订单状态
                refundOrder.setRefundAmount(BigDecimal.ZERO);
                refundOrder.setRefundStatus(1);//退款成功
                dbOrder.setOrderStatus(5);
                dbOrder.getLogs().add(new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "实付金额为零，退款成功"));
                refundOrderLog.add(new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "实付金额为零，退款成功"));

            } else {
                //整单退
                refundOrder.setRefundAmount(orderModel.getPayAmount());
                var refResult = clientPay.createRefund(new RefundRequest(orderModel.getPayAmount().doubleValue(), orderModel.getUserID(), orderModel.getOrderNo(), "定制提货卡，管理员发起退款操作", refundNo));
                if (refResult.getCode() == 1) {
                    refundOrder.setRefundStatus(2);//退款中
                    refundOrder.setRefundOrderID(refResult.getData().RefundId);
                    dbOrder.getLogs().add(new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "已受理退款，钱款将在1-7个工作日内返还您的账户"));
                    refundOrderLog.add(new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "已受理退款，钱款将在1-7个工作日内返还您的账户"));

                } else {
                    dbOrder.getLogs().add(new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));
                    refundOrderLog.add(new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));

                    refundOrder.setLogs(refundOrderLog);
//                    refundOrderRepository.saveEntity(refundOrder);//退款单进表 //20231122 创建退款单失败，就不进表了
                    orderRepository.saveEntity(dbOrder);//更新 订单日志及退款信息
                    //退款单失败 ，不调库存
                    throw new BizException(0, String.format("创建退款订单失败:%s", refResult.getMessage()));
                }
            }
            if(orderModel.getCardType() != null && Arrays.asList(1, 2).contains(orderModel.getCardType())){
                //提货卡 订单
                //处理库存 提货卡表 处理库存 调整库存，调整订单状态
                valueCardRepository.changeSalesCount(orderModel.getCardActivityID(), -orderModel.getNum());
            }
            refundOrder.setLogs(refundOrderLog);
            refundOrderRepository.saveEntity(refundOrder);//退款单进表
            orderRepository.saveEntity(dbOrder);//更新 订单日志及退款信息


            //region 回滚积分
            deductionPointRevoke(request.getMallID(), orderModel.getId());
            //endregion

            //region 撤销 券
            deductionCouponRevoke(request.getMallID(), orderModel.getId());
            //endregion

            //endregion

        } else {
            //退款单，重新发起退款 （PS：库存已处理）
            //region 查 退款单 状态
            var refundOrderModel = refundOrderRepository.queryById(request.getId());
            if (refundOrderModel == null) {
                throw new BizException(0, "未找到订单");
            }
            if (refundOrderModel.getRefundStatus() != 4) { //退卡成功
                throw new BizException(0, "订单状态异常，不可手动退款");
            }

            XHStoredOrder dbOrder = orderModel.CreateEntity();
            dbOrder.setCardInfoList(orderModel.getCardInfoList());
            var dbStoredCard = dbOrder.getCardInfoList().stream().filter(x -> x.getStoreCardNo().equals(refundOrderModel.getStoreCardNo())).findFirst().orElse(null);
            if (dbStoredCard == null) {
                throw new BizException(0, "提货卡卡号异常");
            }
            dbOrder.setLogs(orderModel.getLogs());

            XHStoredRefundOrder dbRefundOrder = refundOrderModel.CreateEntity();
            dbRefundOrder.setLogs(refundOrderModel.getLogs());
            LocalDateTime refundTime = LocalDateTime.now();
            dbRefundOrder.getLogs().add(new ConciseOperateLog(getCurrUser().getId(), getCurrUser().getName(), refundTime, "管理员发起手动退款"));

            var refResult = clientPay.createRefund(new RefundRequest(refundOrderModel.getRefundAmount().doubleValue(), refundOrderModel.getUserID(), refundOrderModel.getOrderNo(), "定制提货卡，管理员发起退款操作", refundOrderModel.getRefundOrderNo()));
            if (refResult.getCode() == 1) {
                dbStoredCard.setRefundStatus(2);//退款中 订单表 卡状态
                dbStoredCard.setRefundOrderID(refResult.getData().RefundId);
                dbOrder.getLogs().add(new ConciseOperateLog(refundOrderModel.getUserID(), refundOrderModel.getMobile(), LocalDateTime.now(), "已受理退款，钱款将在1-7个工作日内返还您的账户"));

                dbRefundOrder.setRefundStatus(2);//退款中  退款单表，退款状态
                dbRefundOrder.setRefundOrderID(refResult.getData().RefundId);
                dbRefundOrder.getLogs().add(new ConciseOperateLog(refundOrderModel.getUserID(), refundOrderModel.getMobile(), LocalDateTime.now(), "已受理退款，钱款将在1-7个工作日内返还您的账户"));
            } else {
                //已经退卡成功，二次管理员退款，后续失败（后台处理，重新创建退款单）
                dbOrder.getLogs().add(new ConciseOperateLog(refundOrderModel.getUserID(), refundOrderModel.getMobile(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));
                dbRefundOrder.getLogs().add(new ConciseOperateLog(refundOrderModel.getUserID(), refundOrderModel.getMobile(), LocalDateTime.now(), String.format("创建退款订单失败:%s", refResult.getMessage())));
            }
            refundOrderRepository.saveEntity(dbRefundOrder);//退款单更新
            orderRepository.saveEntity(dbOrder);//更新 订单日志及退款信息
            //endregion
        }

        return true;
    }

    //region 抵扣 回滚

    private boolean deductionPointRevoke(long mallID, long orderID){
        Criteria wherePoint = Criteria.where(DBConsts.MAll_ID).is(mallID).and("OrderID").is(orderID).and("Type").is(1).and("Status").is(1);
        var record = deductionRecordRepository.queryOne(wherePoint);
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
            var revokeResult=  clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
            if(revokeResult.getCode() == 1){
                 ConciseOperateLog log =  new ConciseOperateLog(record.getUserID(), "", LocalDateTime.now(), "管理员退款，回滚积分成功");
                deductionRecordRepository.changeRecordStatus(record.getId(), 2, log);
                orderRepository.changeOrderStatus(orderID, null, log);
            }else{
                 ConciseOperateLog log =  new ConciseOperateLog(record.getUserID(), "", LocalDateTime.now(), "管理员退款，回滚积分失败-".concat(revokeResult.getMessage()));
                deductionRecordRepository.changeRecordStatus(record.getId(), -2, log);
                orderRepository.changeOrderStatus(orderID, null, log);
            }
        }catch (Exception ex){
             ConciseOperateLog log =  new ConciseOperateLog(record.getUserID(), "", LocalDateTime.now(), "管理员退款，回滚积分失败-".concat(ex.getMessage()));
            deductionRecordRepository.changeRecordStatus(record.getId(), -2, log);
            orderRepository.changeOrderStatus(orderID, null, log);
        }
        //endregion
        return true;
    }

    private boolean deductionCouponRevoke(long mallID, long orderID){
        Criteria wherePoint = Criteria.where(DBConsts.MAll_ID).is(mallID).and("OrderID").is(orderID).and("Type").is(2).and("Status").is(1);
        var record = deductionRecordRepository.queryOne(wherePoint);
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
                 ConciseOperateLog log =  new ConciseOperateLog(record.getUserID(), "", LocalDateTime.now(), "券撤销核销成功");
                deductionRecordRepository.changeRecordStatus(record.getId(), 2, log);
                orderRepository.changeOrderStatus(orderID, null, log);
            }else{
                 ConciseOperateLog log =  new ConciseOperateLog(record.getUserID(), "", LocalDateTime.now(), "券撤销核销失败-".concat(cancelUse.getMessage()));
                deductionRecordRepository.changeRecordStatus(record.getId(), -2, log);
                orderRepository.changeOrderStatus(orderID, null, log);
            }
        }catch (Exception ex){
             ConciseOperateLog log =  new ConciseOperateLog(record.getUserID(), "", LocalDateTime.now(), "券撤销核销失败-".concat(ex.getMessage()));
            deductionRecordRepository.changeRecordStatus(record.getId(), -2, log);
            orderRepository.changeOrderStatus(orderID, null, log);
        }
        //endregion
        return true;
    }

    //endregion

    
    
    /**
     * 获取订单日志
     */
    public List<OperateLogDto> getStoredCardOrderLogs(IdRequest request) {
        var record = orderRepository.getStoredCardOrderByID(request.getId());
        if (record == null) {
            throw new BizException(0, "订单不存在");
        }
        return ModelConverterUtil.toVos(record.getLogs(), OperateLogDto.class);
    }

    /**
     * 获取订单抵扣日志
     */
    public List<DeductionRecordDTO> getOrderDeductionLogs(IdRequest request) {
        var records = deductionRecordRepository.query(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("OrderID").is(request.getId()));
        if (CollectionUtils.isEmpty(records)) {
            throw new BizException(0, "订单抵扣不存在");
        }
        return ModelConverterUtil.toVos(records, DeductionRecordDTO.class);
    }

    /**
     * 获取订单奖励日志
     */
    public List<RewardRecordDTO> getOrderRewardLogs(IdRequest request) {
        var records = rewardRecordRepository.query(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("OrderID").is(request.getId()));
        if (records == null) {
            throw new BizException(0, "订单奖励不存在");
        }
        return ModelConverterUtil.toVos(records, RewardRecordDTO.class);
    }


    /**
     * 获取提货卡订单列表
     */
    public Pager<ShoppingCardRefundOrderResponse> getStoredCardRefundOrderList(GetStoredCardRefundOrderListRequest request) {
        //校验购买时间
        if(request.getTimeStart() == null || request.getTimeEnd() == null){
            throw new BizException(0, "仅支持查询最近一年的订单");
        }
        Period period = Period.between(request.getTimeStart().toLocalDate(), request.getTimeEnd().toLocalDate());
        if(period.getYears() >= 1){
            throw new BizException(0, "仅支持查询最近一年内的订单");
        }

        Pager<ShoppingCardRefundOrderResponse> pageInfo = refundOrderRepository.qryStoredCardRefundOrderListPage(request);
        return pageInfo;
    }


    /**
     * 获取订单日志
     */
    public List<OperateLogDto> getStoredCardRefundOrderLogs(IdRequest request) {
        var record = refundOrderRepository.getStoredCardRefundOrderByID(request.getId());
        if (record == null) {
            throw new BizException(0, "订单不存在");
        }
        return ModelConverterUtil.toVos(record.getLogs(), OperateLogDto.class);
    }


    public BizResult<QryInvoicingConfigRes> qryInvoicingConfig(QryInvoicingConfigReq request) {
        QryInvoicingConfigRes qryInvoicingConfigRes = new QryInvoicingConfigRes();

        InvoicingConfig config = invoicingConfigRepository.qryInvoicingConfigByType(request.getMallID(), 1);
        if (config == null) {
            return new BizResult<>(qryInvoicingConfigRes);
        }
        BeanUtils.copyProperties(config, qryInvoicingConfigRes);
        return new BizResult<>(qryInvoicingConfigRes);
    }

    public BizResult<Boolean> saveInvoicingConfig(SaveInvoicingConfigReq request) {
        InvoicingConfig invoicingConfig = InvoicingConfig.CreateEntity(InvoicingConfig.class);
        BeanUtils.copyProperties(request, invoicingConfig);
        invoicingConfig.setMallid(request.getMallID());
        invoicingConfig.setBusinessType(1);//业务类型
        //判断是否是修改
        InvoicingConfig config = invoicingConfigRepository.qryInvoicingConfigByType(request.getMallID(), 1);
        if (config != null) {
            invoicingConfig.setId(config.getId());
        }
        defaualVal(invoicingConfig);
        //修改或新增
        invoicingConfigRepository.saveEntity(invoicingConfig);
        return new BizResult<>(true);
    }


    //endregion


    //region 退款数据手动处理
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

    //endregion


    //region 奖励数据明细
    public Pager<GetStoredOrderRewardListResponse> getStoredOrderRewardList(GetStoredOrderRewardListRequest request){

        //校验购买时间
        if(request.getTimeStart() == null || request.getTimeEnd() == null){
            throw new BizException(0, "仅支持查询最近一年的订单");
        }
        Period period = Period.between(request.getTimeStart().toLocalDate(), request.getTimeEnd().toLocalDate());
        if(period.getYears() >= 1){
            throw new BizException(0, "仅支持查询最近一年内的订单");
        }

        Pager<GetStoredOrderRewardListResponse> pageInfo = orderRewardInfoRepository.qryStoredOrderRewardListPage(request);

        if(pageInfo != null && pageInfo.getData() != null){
            for (GetStoredOrderRewardListResponse orderDto : pageInfo.getData()) {
                if(!CollectionUtils.isEmpty(orderDto.getCouponList())){

                    Map<Long, List<GetStoredOrderRewardListResponse.RewardCouponModel>> groupedCoupons = orderDto.getCouponList().stream()
                            .collect(Collectors.groupingBy(GetStoredOrderRewardListResponse.RewardCouponModel::getRuleID));

                    StringBuilder resultBuilder = new StringBuilder();
                    double totalReduceMoney = 0;
                    double totalSingleCosts = 0;
                    for (Map.Entry<Long, List<GetStoredOrderRewardListResponse.RewardCouponModel>> entry : groupedCoupons.entrySet()) {
                        List<GetStoredOrderRewardListResponse.RewardCouponModel> coupons = entry.getValue();
                        int count = coupons.size();
                        double reduceMoneyTotal = coupons.stream()
                                .filter(coupon -> coupon.getReduceMoney() != null)
                                .mapToDouble(GetStoredOrderRewardListResponse.RewardCouponModel::getReduceMoney)
                                .sum();
                        double singleCostsTotal = coupons.stream()
                                .mapToDouble(GetStoredOrderRewardListResponse.RewardCouponModel::getSingleCosts)
                                .sum();
                        String couponName = coupons.get(0).getCouponName();
                        resultBuilder.append(couponName)
                                .append("*")
                                .append(count)
                                .append(" | ");
//                        resultBuilder.append(reduceMoneyTotal)
//                                .append("*")
//                                .append(count)
//                                .append(" | ")
//                                .append(singleCostsTotal)
//                                .append("*")
//                                .append(count)
//                                .append(" ; ");
                        totalReduceMoney += reduceMoneyTotal;
                        totalSingleCosts += singleCostsTotal;
                    }
//                    resultBuilder.toString().trim();//[代金券0.67成本测试*2 | 2.0*2 | 1.34*2 ; ]面额，价值已经汇总
                    String nameString = resultBuilder.toString().trim().replaceAll("\\s*\\|$", "");
                    GetStoredOrderRewardListResponse.RewardCouponModel couponModel = orderDto.getCouponList().get(0);
                    orderDto.setRewardCouponName(nameString);//(couponModel.getCouponName());
                    orderDto.setRewardCouponNum(orderDto.getCouponList().stream().count());
                    orderDto.setRewardCouponAmount(totalReduceMoney);//(couponModel.getSingleCosts()); //改为面额
                    orderDto.setCouponAmount(totalSingleCosts);//增加 成本，总价值
                }


                if(!CollectionUtils.isEmpty(orderDto.getStoredCardList())){
                    String cardNosString = orderDto.getStoredCardList().stream()
                            .map(GetStoredOrderRewardListResponse.RewardStoredCardModel::getStoreCardNo)
                            .filter(Objects::nonNull) // 排除null值
                            .distinct() // 去除重复项
                            .collect(Collectors.joining(",")); // 使用逗号连接成一个String
                    GetStoredOrderRewardListResponse.RewardStoredCardModel cardModel = orderDto.getStoredCardList().get(0);
                    orderDto.setRewardCardTypeStr(cardModel.getCardTypeStr());
                    orderDto.setRewardCardDisplayAmount(cardModel.getDisplayAmount());
                    orderDto.setRewardCardNum(orderDto.getStoredCardList().stream().count());
                    orderDto.setRewardCardNoStr(cardNosString);
                }
            }
        }

        return pageInfo;

    }


    public Boolean updateStoreOrderRewardInfo(GetShoppingCardListRequest request){

        CompletableFuture.runAsync(()->{

            Criteria orderCriteria = Criteria.where("RewardStatus").in(1,2);
            if(request.getTimeStart() != null && request.getTimeEnd() != null){
                LocalDateTime startTime = LocalDateTime.of(request.getTimeStart().toLocalDate(), LocalTime.of(0,0,0));
                LocalDateTime endTime = LocalDateTime.of(request.getTimeEnd().toLocalDate(), LocalTime.of(23,59,59));
                orderCriteria.and(DBConsts.CREATE_TIME).gte(startTime).lte(endTime);
            }
            if(request.getMallID() != null){
                orderCriteria.and(DBConsts.MAll_ID).is(request.getMallID());
            }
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






    //region 提货卡 统计数据 初始化

    public BizResult<Boolean> updateUserStatisticsData(IdRequest request){

        CompletableFuture.runAsync( () -> {

            Criteria queryCriteria = Criteria.where("OrderStatus").is(3);
            //test start time
            var startTime = LocalDateTime.of(2026,3,1,0,0,0);
            var endTime= LocalDateTime.of(2026,3,31,23,59,59);

            Criteria endTimeWhere = Criteria.where("CreateTime").gte(startTime);
            Criteria startTimeWhere = Criteria.where("CreateTime").lte(endTime);
            queryCriteria.andOperator(startTimeWhere, endTimeWhere);
            long totalCount = orderRepository.count(queryCriteria);

            if(totalCount > 0){
                var orderList = orderRepository.query(queryCriteria);
                if(!CollectionUtils.isEmpty(orderList)){
                    for (var orderInfo : orderList) {

                        int currentYear = orderInfo.getCreateTime().getYear();
                        int currentMonth = orderInfo.getCreateTime().getMonthValue();
                        // 1. 更新用户统计
                        statisticsRepository.incrementUserCountStatistics(orderInfo.getMallid(), orderInfo.getUserID(), orderInfo.getCardActivityID(), currentYear, currentMonth, orderInfo.getNum());

                    }

                }

            }

        });


        return BizResultUtil.success();
    }
    public BizResult<Boolean> updatePresentStatisticsData(IdRequest request){

        CompletableFuture.runAsync( () -> {

            Criteria queryCriteria = Criteria.where("Status").in(0, 1);
            //test start time
            var startTime = LocalDateTime.of(2026,3,1,0,0,0);
            var endTime= LocalDateTime.of(2026,3,31,23,59,59);

            Criteria endTimeWhere = Criteria.where("CreateTime").gte(startTime);
            Criteria startTimeWhere = Criteria.where("CreateTime").lte(endTime);
            queryCriteria.andOperator(startTimeWhere, endTimeWhere);
            long totalCount = presentRepository.count(queryCriteria);

            if(totalCount > 0){
                var presentList = presentRepository.query(queryCriteria);
                if(!CollectionUtils.isEmpty(presentList)){
                    for (var presentRecord : presentList) {

                        int currentYear = presentRecord.getCreateTime().getYear();
                        int currentMonth = presentRecord.getCreateTime().getMonthValue();
                        // 1. 更新用户统计

                        long amountInCents = (long)(presentRecord.getDisplayAmount().doubleValue() * 100); // 转换为分

                        //转增人
                        statisticsRepository.incrementUserAmountStatisticsById(presentRecord.getMallid(), presentRecord.getUserID(), currentYear, currentMonth, amountInCents);
                        //被转增人
                        statisticsRepository.incrementUserAmountStatisticsByMobile(presentRecord.getMallid(), presentRecord.getRecMobile(), currentYear, currentMonth, amountInCents);

                    }

                }

            }

        });

        return BizResultUtil.success();
    }
    //endregion


}
