package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.util.StrUtil;
import com.alibaba.fastjson.JSONArray;
import com.google.common.base.Joiner;
import com.jd.mallcoo.auto.repository.BaseRepository;
import com.jd.mallcoo.custom.common.enums.PayTypeEnum;
import com.jd.mallcoo.custom.common.enums.hj.ServiceOrderPayStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.ServiceOrderRefundStatusEnum;
import com.jd.mallcoo.custom.common.enums.hj.ServicePayTypeEnum;
import com.jd.mallcoo.custom.common.enums.hj.ServiceTypeEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.huiju.*;
import com.jd.mallcoo.custom.mp.contract.dto.xadyc.ImportXADYCMemberDiscountRequest;
import com.jd.mallcoo.custom.mp.contract.dto.yidigang.GetWhiteListRequest;
import com.jd.mallcoo.custom.mp.contract.dto.yidigang.GetWhiteListResponse;
import com.jd.mallcoo.custom.mp.contract.dto.yidigang.ImportWhiteUserRequest;
import com.jd.mallcoo.custom.mp.contract.dto.yidigang.SaveWhiteUserRequest;
import com.jd.mallcoo.custom.mp.contract.request.dlsdgc.ChangeGiftActivityRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.UpdateRankRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.*;
import com.jd.mallcoo.custom.mp.contract.response.huiju.*;
import com.jd.mallcoo.custom.mpcore.client.bi.BIClient;
import com.jd.mallcoo.custom.mpcore.client.bi.dto.ChangetagModel;
import com.jd.mallcoo.custom.mpcore.client.custom.CustomClient;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.GetLeaseItemRequest;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetShopInfoRequest;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.ShopInfoModel;
import com.jd.mallcoo.custom.mpcore.client.msg2.MessageCenterClient;
import com.jd.mallcoo.custom.mpcore.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.custom.mpcore.client.msg2.dto.UserAuth;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.hj.*;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.EasyExcelUtils;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.AggregationItemModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.MemberCardReceiveModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.LiteAppComment.AppCommentLabel;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.UnsubscribeUser.HJUnsubscribeUser;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.employeeCertification.HJEmployee;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.employeeCertification.HJOfficeConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.YDGMCWhiteList;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.io.InputStream;
import java.time.LocalDateTime;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.function.Consumer;
import java.util.function.Function;
import java.util.regex.Pattern;
import java.util.stream.Collectors;


@Service
public class HuiJuService extends ServiceBase {

    //region 聚合页 物品领取 礼品包装
    @Autowired
    private ServiceReceiveOrderRepository receiveOrderRepository;

    @Autowired
    private ServiceAggregationRepository aggregationRepository;

    @Autowired
    private ServiceReceiveItemInfoRepository itemInfoRepository;

    @Autowired
    private ServiceReceiveConfigRepository configRepository;

    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private CustomClient customClient;

    @Autowired
    private MessageCenterClient messageCenterClient;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private HJUnsubscribeUserRepository unsubscribeUserRepository;

    private static final String TAGGROUP_NAME = "不联系";
    private static final String TAGNAME_NAME = "短信";


    /* 分页 获取聚合配置列表*/
    public BizResult<Pager<ServiceAggregationResponse>> getAggregationList(GetReceiveAggregationRequest request) {
        Pager<ServiceAggregationResponse> pageInfo = aggregationRepository.qryServiceAggregationPage(request);
        for (ServiceAggregationResponse apply : pageInfo.getData()) {
            if (apply.getCreateTime() != null) {
                apply.setCreateTimeStr(DateTimeUtil.getLocalDateTimeToStr(apply.getCreateTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (apply.getUpdateTime() != null) {
                apply.setUpdateTimeStr(DateTimeUtil.getLocalDateTimeToStr(apply.getUpdateTime(), DateTimeUtil.DATETIME_FORMAT));
            }
        }
        return new BizResult<>(pageInfo);
    }

    /* 删除聚合信息 */
    public BizResult<Boolean> deleteAggregationInfo(IdRequest request) {
        HJServiceAggregation entity = HJServiceAggregation.CreateEntity(HJServiceAggregation.class);
        entity.setId(request.getId());
        return new BizResult<>(aggregationRepository.delById(entity));
    }

    /* 更新权重值 */
    public BizResult<Boolean> updateServiceRank(SaveServiceAggregationRequest request) {
        HJServiceAggregation entity = HJServiceAggregation.CreateEntity(HJServiceAggregation.class);
        entity.setId(request.getId());
        entity.setRank(request.getRank());
        defaualVal(entity);
        return new BizResult<>(aggregationRepository.updateById(entity));
    }

    /*获取 聚合服务功能 详情*/
    public BizResult<ServiceAggregationResponse> getAggregationDetail(IdRequest request) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getId()).and("MallID")
                .is(request.getMallID());
        var content = aggregationRepository.queryOne(criteria);
        if (content != null) {
            ServiceAggregationResponse result = ModelConverterUtil.toVo(content, ServiceAggregationResponse.class);
            return new BizResult<>(result);
        }
        throw new BizException(0, "未找到配置信息");
    }

    /* 保存 荟聚功能 */
    public BizResult<Boolean> saveServiceAggregation(SaveServiceAggregationRequest request) {
        //实体构建
        HJServiceAggregation entity = HJServiceAggregation.CreateEntity(HJServiceAggregation.class);
        BeanUtils.copyProperties(request, entity);
        entity.setCategoryList(new ArrayList<>());
        for (var img : request.getCategoryList()) {
            AggregationItemModel manager = new AggregationItemModel();
            BeanUtils.copyProperties(img, manager);
            entity.getCategoryList().add(manager);
        }
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        //修改或新增
        HJServiceAggregation globalConfigSaveOrUpdate = aggregationRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>(true);
    }


    /* 分页 查询各分类明细列表 1：物品领取 2：礼品保证 3:广播 4：失物招领 5：租借*/
    public BizResult<Pager<ReceiveServiceItemResponse>> getClassificationDetailListByType(GetReceiveServiceItemInfoRequest request) {
        if (request.getType() == null) {
            throw new BizException(0, "参数异常，请稍后重试！");
        }

        if (request.getType() == 1 || request.getType() == 2) {
            Pager<ReceiveServiceItemResponse> pageInfo = itemInfoRepository.qryReceiveItemInfoListPage(request);
            return new BizResult<>(pageInfo);

        } else if (request.getType() == 5) {
            var itemRes = customClient.GetLeaseItemList(new GetLeaseItemRequest(request.getMallID(), request.getPageIndex(), request.getPageSize()));
            if (itemRes.getCode() != 1) {
                throw new BizException(0, "接口异常，请稍后重试！");
            }
            if (itemRes.getData() == null && itemRes.getData().LeaseItems == null && itemRes.getData().LeaseItems.isEmpty()) {
                throw new BizException(0, "物品租借列表为空！");
            }
            List<ReceiveServiceItemResponse> itemResponses = new ArrayList<>();
            for (var itemModel : itemRes.getData().LeaseItems) {
                var itemModelRes = new ReceiveServiceItemResponse();
                itemModelRes.setId(itemModel.ID);
                itemModelRes.setName(itemModel.Name);
                itemModelRes.setPhoto(itemModel.Image);
                itemModelRes.setType(request.getType());
                itemResponses.add(itemModelRes);
            }
            var pageInfo = new com.jd.mallcoo.custom.mp.contract.base.Pager<>(request.getPageIndex(), request.getPageSize(), itemRes.getData().TotalCount, itemResponses);
            return new BizResult<>(pageInfo);

        }
        throw new BizException(0, "参数异常，请稍后重试！");

    }


    /**
     * 获取具体服务分类 整体配置
     *
     * @param request
     * @return
     */
    public BizResult<ReceiveServiceConfigResponse> getReceiveServiceConfigByType(GetReceiveServiceConfigRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and("Type")
                .is(request.getType());
        var content = configRepository.queryOne(criteria);
        if (content != null) {
            var result = ModelConverterUtil.toVo(content, ReceiveServiceConfigResponse.class);
            return new BizResult<>(result);
        }
        throw new BizException(0, "未找到配置信息");
    }

    /**
     * 保存具体服务分类 整体配置
     *
     * @param request
     * @return
     */
    public BizResult<Boolean> saveReceiveServiceConfig(SaveReceiveServiceConfigRequest request) {
        //实体构建
        HJServiceReceiveConfig entity = HJServiceReceiveConfig.CreateEntity(HJServiceReceiveConfig.class);
        BeanUtils.copyProperties(request, entity);
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        //修改或新增
        HJServiceReceiveConfig globalConfigSaveOrUpdate = configRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>(true);
    }


    /**
     * 获取具体服务分类 物品列表
     *
     * @param request
     * @return
     */
    public BizResult<Pager<ReceiveServiceItemResponse>> getReceiveServiceItemList(GetReceiveServiceItemInfoRequest request) {

        if (request.getType() != null && request.getType() > 0) {
            Pager<ReceiveServiceItemResponse> pageInfo = itemInfoRepository.qryReceiveItemInfoListPage(request);
            for (ReceiveServiceItemResponse activity : pageInfo.getData()) {
                if (activity.getUpdateTime() != null) {
                    activity.setUpdateTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getUpdateTime(), DateTimeUtil.DATETIME_FORMAT));
                }
                if (activity.getCreateTime() != null) {
                    activity.setCreateTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getCreateTime(), DateTimeUtil.DATETIME_FORMAT));
                }
                if (activity.getNoDetail() != null && activity.getNoDetail() == true) {
                    activity.setUrl("");
                }

                //region 查询券中心剩余库存
                if (activity.getCouponInfoList() != null && !activity.getCouponInfoList().isEmpty()) {
                    List<CouponInfoModel> couponInfoList = ModelConverterUtil.toVos(activity.getCouponInfoList(), CouponInfoModel.class);
                    var couponList = RefreshCouponInfo(couponInfoList);
                    List<CouponInformationModel> newCouponInfoList = ModelConverterUtil.toVos(couponList, CouponInformationModel.class);
                    activity.setCouponInfoList(newCouponInfoList);
                    var couponInfo = newCouponInfoList.stream().findFirst().orElse(null);
                    if (couponInfo != null) {
                        activity.setInventoryCount(couponInfo.getPutInCount());
                        activity.setInventory(couponInfo.getRemainCount());
                    }
                }

                //endregion

            }
            return new BizResult<>(pageInfo);
        }
        throw new BizException(0, "未找到活动信息");
    }


    /*获取 聚合服务功能 物品 详情*/
    public BizResult<ReceiveServiceItemResponse> getReceiveServiceItemInfoDetail(IdRequest request) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getId()).and("MallID")
                .is(request.getMallID());
        var content = itemInfoRepository.queryOne(criteria);
        if (content != null) {
            //region 查询券中心剩余库存
            if (content.getCouponInfoList() != null && !content.getCouponInfoList().isEmpty()) {
                var couponList = RefreshCouponInfo(content.getCouponInfoList());
                content.setCouponInfoList(couponList);
                var couponInfo = couponList.stream().findFirst().orElse(null);
                if (couponInfo != null) {
                    content.setInventoryCount(couponInfo.getPutInCount());
                    content.setInventory(couponInfo.getRemainCount());
                }
            }
            //endregion

            ReceiveServiceItemResponse result = ModelConverterUtil.toVo(content, ReceiveServiceItemResponse.class);
            if (result.getNoDetail() != null && result.getNoDetail() == true) {
                result.setUrl("");
            }

            try {
                var cardData = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
                if (cardData.getCode() == 1) {
                    List<com.jd.mallcoo.custom.mp.contract.response.huiju.MemberCardReceiveModel> cardList = ModelConverterUtil.toVos(cardData.getData(), com.jd.mallcoo.custom.mp.contract.response.huiju.MemberCardReceiveModel.class);
                    for (var cardMode : cardList) {
                        var cardConfig = result.getMemberCardConfigList().stream().filter(item -> item.getCardLevel() == cardMode.getCardLevel()).findFirst().orElse(null);
                        if (cardConfig != null) {
                            cardMode.setAmount(cardConfig.getAmount());
                            cardMode.setBonus(cardConfig.getBonus());
                        }
                        if (cardMode.getAmount() == null) {
                            cardMode.setAmount(0d);
                        }
                        if (cardMode.getBonus() == null) {
                            cardMode.setBonus(0d);
                        }
                    }
                    result.setMemberCardConfigList(cardList);
                }
            } catch (Exception e) {

            }

            return new BizResult<>(result);
        }
        throw new BizException(0, "未找到配置信息");
    }

    /**
     * 获取 商场卡级配置
     *
     * @param request
     * @return
     */
    public BizResult<List<com.jd.mallcoo.custom.mp.contract.response.huiju.MemberCardReceiveModel>> getMemberCardConfig(BaseMallIDRequest request) {
        //region 获取用户信息
        var cardData = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
        if (cardData.getCode() != 1) {
            throw new BizException(cardData.getCode(), cardData.getMessage());
        }
        //endregion
        List<com.jd.mallcoo.custom.mp.contract.response.huiju.MemberCardReceiveModel> result = ModelConverterUtil.toVos(cardData.getData(), com.jd.mallcoo.custom.mp.contract.response.huiju.MemberCardReceiveModel.class);
        return new BizResult<>(result);
    }

    /* 保存 分类服务 商品功能 */
    public BizResult<Boolean> saveReceiveServiceItemInfo(SaveReceiveServiceItemInfoRequest request) {
        //实体构建
        HJServiceReceiveItemInfo entity = HJServiceReceiveItemInfo.CreateEntity(HJServiceReceiveItemInfo.class);
        BeanUtils.copyProperties(request, entity);
        entity.setMemberCardConfigList(new ArrayList<>());
        for (var config : request.getMemberCardConfigList()) {
            MemberCardReceiveModel manager = new MemberCardReceiveModel();
            BeanUtils.copyProperties(config, manager);
            manager.setCardTypeID(config.getId());
            if (manager.getAmount() == null) {
                manager.setAmount(0d);
            }
            if (manager.getBonus() == null) {
                manager.setBonus(0d);
            }
            entity.getMemberCardConfigList().add(manager);
        }
        entity.setCouponInfoList(new ArrayList<>());
        for (var couponInfo : request.getCouponInfoList()) {
            CouponInfoModel couponModel = new CouponInfoModel();
            BeanUtils.copyProperties(couponInfo, couponModel);
            couponModel.setStoreOverCount(couponInfo.getStoreOverCount() - request.getInventoryCount());
            couponModel.setPutInCount(request.getInventoryCount());
            couponModel.setRemainCount(request.getInventory());
            entity.getCouponInfoList().add(couponModel);
        }
        entity.setMallid(request.getMallID());
        entity.setInventory(request.getInventoryCount());//剩余量
        if (request.getId() <= 0) {
            var nameStr = "HJ";
            if (entity.getType() == 1) {
                nameStr = "HJLQ";
            } else if (entity.getType() == 2) {
                nameStr = "HJLP";
            }
            var itemNo = autoIncrementedRepository.getNextCode(nameStr, request.getMallID(), HJServiceReceiveItemInfo.class.getName(),
                    "ItemNo", "0000000000");
            entity.setItemNo(itemNo);

            //投放券  新增券可以投放
            try {
                List<CouponInformationModel> oldCouponInfo = new ArrayList<>();
                List<CouponInformationModel> newCouponInfo = new ArrayList<>();

                var couponInfoList = ModelConverterUtil.toVos(request.getCouponInfoList(), CouponInformationModel.class);

                for (var couponModel : couponInfoList) {
                    couponModel.setPutInCount(entity.getInventoryCount());
                    couponModel.setRemainCount(entity.getInventory());
                    if (couponModel.getPutID() > 0) {
                        oldCouponInfo.add(couponModel);
                    } else {
                        newCouponInfo.add(couponModel);
                    }
                }
                int putinChannle = 47;
                if (entity.getType() == 1) {
                    putinChannle = 47;
                } else if (entity.getType() == 2) {
                    putinChannle = 48;
                }

                List<CouponInformationModel> couponList = ChangeCouponInfo(oldCouponInfo, newCouponInfo, request.getMallID(), entity.getItemNo(), entity.getName(), putinChannle);
                if (!couponList.isEmpty()) {
                    for (CouponInformationModel coupon : couponList) {
                        CouponInfoModel nCoupon = entity.getCouponInfoList().stream().filter(item -> item.getRuleID() == coupon.getRuleID()).findFirst().orElse(null);
                        if (nCoupon != null) {
                            nCoupon.setPutID(coupon.getPutID());
                        }
                    }
                }
            } catch (Exception ex) {
//            throw new BizException(0, "券投放失败，请稍后重试！");
                throw new BizException(0, String.format("券投放失败：%s", ex.getMessage()));
            }

        }
        defaualVal(entity);


        //修改或新增
        HJServiceReceiveItemInfo itemInfoSaveOrUpdate = itemInfoRepository.saveEntity(entity);
        //修改操作
        if (itemInfoSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>(true);
    }


    /**
     * 更新礼品券投放数量
     */
    public BizResult<Boolean> updateReceiveItemPutInNum(SaveReceiveServiceItemInfoRequest request) {
        HJServiceReceiveItemInfo entity = HJServiceReceiveItemInfo.CreateEntity(HJServiceReceiveItemInfo.class);
        entity.setMallid(request.getMallID());
        entity.setId(request.getId());
        //
        var entityModel = itemInfoRepository.queryById(entity);
        if (entityModel == null) {
            throw new BizException(0, "未找到相关物品信息");
        }

        defaualVal(entity);

        if (entityModel.getCouponInfoList() == null || entityModel.getCouponInfoList().isEmpty()) {
            throw new BizException(0, "操作失败，未找到相关券！");
        }
        //region 查询券中心剩余库存
        var entityCouponList = RefreshCouponInfo(entityModel.getCouponInfoList());
        entityModel.setCouponInfoList(entityCouponList);
        //endregion
        for (var couponModel : entityModel.getCouponInfoList()) {
            couponModel.setPutInCount(request.getInventoryCount());
            couponModel.setRemainCount(request.getInventory());
            var couponNum = couponModel.getStoreOverCount() - request.getUpdatePutInCount();
            couponModel.setStoreOverCount(couponNum);
        }
        //投放券
        try {
//            List<CouponInformationModel> oldCouponInfo = new ArrayList<>();
            List<CouponInformationModel> newCouponInfo = new ArrayList<>();
            List<CouponInformationModel> oldCouponInfo = ModelConverterUtil.toVos(entityModel.getCouponInfoList(), CouponInformationModel.class);
            for (var oldCoupon : oldCouponInfo) {
                oldCoupon.setUpdatePutInCount(request.getUpdatePutInCount());
            }
            newCouponInfo = oldCouponInfo;
            int putinChannle = 47;
            if (entityModel.getType() == 1) {
                putinChannle = 47;
            } else if (entityModel.getType() == 2) {
                putinChannle = 48;
            }
            entity.setCouponInfoList(new ArrayList<>());
            var couponList = ChangeCouponInfo(oldCouponInfo, newCouponInfo, request.getMallID(), entityModel.getItemNo(), entityModel.getName(), putinChannle);
            if (!couponList.isEmpty()) {
                for (CouponInformationModel coupon : couponList) {
                    CouponInfoModel nCoupon = entityModel.getCouponInfoList().stream().filter(item -> item.getRuleID() == coupon.getRuleID()).findFirst().orElse(null);
                    if (nCoupon != null) {
//                        nCoupon.setPutID(coupon.getPutID());
                        entity.getCouponInfoList().add(nCoupon);
                    }
                }
                entity.setInventory(request.getInventory());
                entity.setInventoryCount(request.getInventoryCount());

            }
        } catch (Exception ex) {
            throw new BizException(0, String.format("券投放更新失败：%s", ex.getMessage()));
        }
        //修改
        HJServiceReceiveItemInfo newEntity = itemInfoRepository.saveEntity(entity);
        //修改操作
        if (newEntity == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>(true);
    }


    /**
     * 删除礼品券 状态
     */
    public BizResult<Boolean> deleteReceiveServiceItemInfo(ChangeGiftActivityRequest request) {

        HJServiceReceiveItemInfo entity = HJServiceReceiveItemInfo.CreateEntity(HJServiceReceiveItemInfo.class);
        if (request.getStatus() != null) {
            entity.setId(request.getId());
            HJServiceReceiveItemInfo queryById = itemInfoRepository.queryById(entity);
            if (queryById == null) {
                throw new BizException(0, "此物品信息不存在！");
            }
            if (request.getStatus() == -1) {//删除
                entity.setIsDel(true);
            }
            defaualVal(entity);

            //删除礼品 释放剩余投放券
            try {
                if (queryById.getCouponInfoList() != null && !queryById.getCouponInfoList().isEmpty()) {
                    List<CouponInformationModel> oldCouponInfo = new ArrayList<>();
                    List<CouponInformationModel> newCouponInfo = new ArrayList<>();

                    List<CouponInformationModel> couponInfoList = ModelConverterUtil.toVos(queryById.getCouponInfoList(), CouponInformationModel.class);

                    for (var couponModel : couponInfoList) {
                        if (couponModel.getPutID() > 0) {
                            oldCouponInfo.add(couponModel);
                        } else {
                            newCouponInfo.add(couponModel);
                        }
                    }
                    int putinChannle = 47;
                    if (queryById.getType() == 1) {
                        putinChannle = 47;
                    } else if (queryById.getType() == 2) {
                        putinChannle = 48;
                    }

                    var couponList = ChangeCouponInfo(oldCouponInfo, newCouponInfo, request.getMallID(), queryById.getItemNo(), queryById.getName(), putinChannle);

                }

                if (itemInfoRepository.updateById(entity)) {
                    return new BizResult<>(true);
                }
            } catch (Exception ex) {
                throw new BizException(0, String.format("投放券释放失败：%s", ex.getMessage()));
            }
        }

        throw new BizException(0, "此操作不存在！");

    }


    /**
     * 获取具体服务分类 物品订单列表
     *
     * @param request
     * @return
     */
    public BizResult<Pager<ReceiveServiceOrderResponse>> getReceiveServiceItemOrderList(GetReceiveServiceItemOrderRequest request) {

        if (request.getType() != null && request.getType() > 0) {
            Pager<ReceiveServiceOrderResponse> pageInfo = receiveOrderRepository.qryReceiveItemOrderListPage(request);
            for (ReceiveServiceOrderResponse activity : pageInfo.getData()) {
                if (activity.getUpdateTime() != null) {
                    activity.setUpdateTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getUpdateTime(), DateTimeUtil.DATETIME_FORMAT));
                }
                if (activity.getCreateTime() != null) {
                    activity.setCreateTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getCreateTime(), DateTimeUtil.DATETIME_FORMAT));
                }
                if (activity.getPayTime() != null) {
                    activity.setPayTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getPayTime(), DateTimeUtil.DATETIME_FORMAT));
                }
                if (activity.getPayType() != null) {
                    activity.setPayTypeStr(ServicePayTypeEnum.getDesc(activity.getPayType()));
                    if (activity.getPayType() == 1) {
                        activity.setPayStr(activity.getPayAmount());
                    }
                    if (activity.getPayType() == 2) {
                        activity.setPayStr(activity.getPayBonus());
                    }
                }
                if (activity.getOrderStatus() != null) {
                    if (activity.getOrderStatus() > 0) {
                        activity.setOrderStatusStr(ServiceOrderPayStatusEnum.getDesc(activity.getOrderStatus()));
                    }
                }
                if (activity.getOrderRefundStatus() != null) {
                    if (activity.getOrderRefundStatus() > 0) {
                        activity.setOrderRefundStatusStr(ServiceOrderRefundStatusEnum.getDesc(activity.getOrderRefundStatus()));
                    }
                }
                if (activity.getPayChannel() != null) {
                    if (activity.getPayChannel() > 0) {
                        activity.setPayChannelStr(PayTypeEnum.getDesc(activity.getPayChannel()));
                    }
                }
                if (activity.getMemberCardInfo() != null) {
                    activity.setMemberCardInfoStr(activity.getMemberCardInfo().getTitle());
                }
            }
            return new BizResult<>(pageInfo);
        }
        throw new BizException(0, "未找到活动信息");
    }


    /*获取 聚合服务功能 物品 详情*/
    public BizResult<ReceiveServiceOrderResponse> getReceiveServiceItemOrderDetail(IdRequest request) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getId()).and("MallID")
                .is(request.getMallID());
        var content = receiveOrderRepository.queryOne(criteria);
        if (content != null) {
            ReceiveServiceOrderResponse activity = ModelConverterUtil.toVo(content, ReceiveServiceOrderResponse.class);
            if (activity.getUpdateTime() != null) {
                activity.setUpdateTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getUpdateTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (activity.getCreateTime() != null) {
                activity.setCreateTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getCreateTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (activity.getPayTime() != null) {
                activity.setPayTimeStr(DateTimeUtil.getLocalDateTimeToStr(activity.getPayTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (activity.getPayType() != null) {
                activity.setPayTypeStr(ServicePayTypeEnum.getDesc(activity.getPayType()));
            }
            if (activity.getOrderStatus() != null) {
                activity.setOrderStatusStr(ServiceOrderPayStatusEnum.getDesc(activity.getOrderStatus()));
            }
            if (activity.getOrderRefundStatus() != null) {
                activity.setOrderRefundStatusStr(ServiceOrderRefundStatusEnum.getDesc(activity.getOrderRefundStatus()));
            }
            if (activity.getPayChannel() != null) {
                activity.setPayChannelStr(PayTypeEnum.getDesc(activity.getPayChannel()));
            }
            if (activity.getPayType() != null && activity.getPayType() != 1) {
                activity.setPayChannelStr("积分支付");
            }

            return new BizResult<>(activity);
        }
        throw new BizException(0, "未找到配置信息");
    }


    /**
     * 获取物品/礼品订单日志
     *
     * @param request
     * @return
     */
    public BizResult<List<OperateLogDto>> getReceiveServiceItemOrderLogs(IdRequest request) {
        var record = receiveOrderRepository.getServiceReceiveOrderByID(request.getId());
        if (record == null) {
            return new BizResult<>(0, "订单不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVos(record.getLogs(), OperateLogDto.class));
    }

    //endregion

    //region 广播服务   失物/捡拾

    @Autowired
    private ServiceRegisterConfigRepository serviceRegisterConfigRepository;

    @Autowired
    private BroadcastRegistrationRecordRepository broadcastRegistrationRecordRepository;

    @Autowired
    private LostArticleRegistrationRecordRepository lostArticleRegistrationRecordRepository;

    @Autowired
    private ExportRecordRepository exportRecordRepository;

    @Autowired
    private ServiceRegisterCategoryRepository serviceRegisterCategoryRepository;

    /**
     * 新增or编辑广播服务，失物/捡拾全局配置
     *
     * @param request
     * @return
     */
    public BizResult updateServiceRegisterConfig(UpdateServiceRegisterConfigRequest request) {
        //实体构建
        HJServiceRegisterConfig entity = ModelConverterUtil.toVo(request, HJServiceRegisterConfig.class);
        entity.setMallid(request.getMallID());
        defaualVal(entity);
        entity.setCategories(new ArrayList<>());
        //region 处理分类ID
        for (var category : request.getCategories()) {
            if (StringUtils.isEmpty(category.getId())) {
                category.setId(UUID.randomUUID().toString());
            }
            entity.getCategories().add(
                    ModelConverterUtil.toVo(category, HJServiceRegisterCategory.class));
        }
        //endregion
        if (request.getId() <= 0) {
            //修改或新增
            entity = serviceRegisterConfigRepository.saveEntity(entity);
            //修改操作
            if (entity == null) {
                return new BizResult<>(0, "操作失败，请稍后重试！");
            }
        } else {
            var config = serviceRegisterConfigRepository.getConfigByTypeAndMallID(request.getMallID(), request.getType());
            if (config == null || config.getId() != config.getId()) {
                return new BizResult<>(0, "参数异常，请刷新页面重试！");
            }
            entity.setId(config.getId());
            boolean isUpdate = serviceRegisterConfigRepository.updateConfig(entity);
            if (!isUpdate) {
                return new BizResult<>(0, "操作失败，请稍后重试！");
            }
        }
        return new BizResult<>();
    }

    /**
     * 根据类型和商场ID全局配置
     *
     * @param request
     * @return
     */
    public BizResult<ServiceRegisterConfigDto> getServiceRegisterConfig(GetServiceRegisterConfigRequest request) {
        var config = serviceRegisterConfigRepository.getConfigByTypeAndMallID(request.getMallID(), request.getType());
        if (config == null) {
            return new BizResult<>(null);
        }
        ServiceRegisterConfigDto dto = ModelConverterUtil.toVo(config, ServiceRegisterConfigDto.class);
        if (request.getType() == 4) {
            var categories = serviceRegisterCategoryRepository.getServiceRegisterCategoryList(config.getId());
            dto.setCategories(ModelConverterUtil.toVos(categories, ServiceRegisterCategoryDto.class));
        }
        return new BizResult<>(dto);
    }
    //region  广播服务订单

    /**
     * 获取广播服务订单
     *
     * @return
     */
    public BizResult<Pager<BroadcastRegistrationRecordDto>> getBroadcastRegistrationRecordPageList(BroadcastRegistrationRecordRequest request) {
        var result = broadcastRegistrationRecordRepository.getBroadcastRegistrationRecordPageList(request);
        return new BizResult<>(result);
    }

    /**
     * 更新广播服务订单的状态
     *
     * @param request
     * @return
     */
    public BizResult<Boolean> UpdateBroadcastRegistrationRecordStatus(UpdateBroadcastRegistrationRecordStatusRequest request) {
        var bool = broadcastRegistrationRecordRepository.UpdateBroadcastRegistrationRecordStatus(request);

        //region 发消息模板 推送消息
        try {
            if (bool) {
                var record = broadcastRegistrationRecordRepository.getRecordByIdAndMallID(request.getId(), request.getMallID());
                CompletableFuture.runAsync( () -> {
//                asyncService.asyncDo(() -> {
                    var sendRequest = new SendMessageRequest();
                    sendRequest.Module = "custombusiness";
                    Map<String, String> parameters = new HashMap<>();

                    if (request.getStatus() == 1) {//审核通过
                        sendRequest.Event = "HuiJu_RadioBroadcast_Approved";
                        parameters.put("ServiceName", String.format("%s,%s,审核通过", ServiceTypeEnum.getDesc(3), record.getCategoryName()));
                        parameters.put("AuditTime", DateTimeUtil.getLocalDateTimeToStr(record.getAuditTime(), ""));
                    } else if (request.getStatus() == 2) {//审核驳回
                        sendRequest.Event = "HuiJu_RadioBroadcast_AuditFailed";
                        parameters.put("ServiceName", String.format("%s,%s,审核驳回", ServiceTypeEnum.getDesc(3), record.getCategoryName()));
                        parameters.put("AuditTime", DateTimeUtil.getLocalDateTimeToStr(record.getAuditTime(), ""));
                    } else if (request.getStatus() == 4) {//广播
                        sendRequest.Event = "HuiJu_RadioBroadcast_Cancel";
                        parameters.put("ServiceName", String.format("%s,%s,取消下单", ServiceTypeEnum.getDesc(3), record.getCategoryName()));
                        parameters.put("CancelTime", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), ""));
                    }
                    parameters.put("OrderNo", record.getOrderNo());
                    sendRequest.Parameters = parameters;
                    sendRequest.MallId = request.getMallID();
                    var userAuth = new UserAuth();
                    userAuth.UserId = record.getUserId();
                    userAuth.UserType = 1;
                    sendRequest.UserAuth = userAuth;
                    messageCenterClient.sendMessage(sendRequest);
                });
            }
        } catch (Exception exception) {

        }
        //endregion


        return new BizResult<>(bool);
    }

    /**
     * 获取广播订单日志
     *
     * @param request
     * @return
     */
    public BizResult<List<OperateLogDto>> getBroadcastRegistrationRecordLogs(IdRequest request) {
        var record = broadcastRegistrationRecordRepository.getRecordByIdAndMallID(request.getId(), request.getMallID());
        if (record == null) {
            return new BizResult<>(0, "订单不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVos(record.getLogs(), OperateLogDto.class));
    }

    /**
     * 获取广播订单详情
     *
     * @param request
     * @return
     */
    public BizResult<BroadcastRegistrationRecordDto> getBroadcastRegistrationRecord(IdRequest request) {
        var record = broadcastRegistrationRecordRepository.getRecordByIdAndMallID(request.getId(), request.getMallID());
        if (record == null) {
            return new BizResult<>(0, "订单不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVo(record, BroadcastRegistrationRecordDto.class));
    }

    /**
     * 获取广播导出订单
     *
     * @param request
     * @return
     */
    public List<ExportBroadcastRegistrationRecordDto> getBroadcastRegistrationRecordExportList(BroadcastRegistrationRecordRequest request) {
        return broadcastRegistrationRecordRepository.getBroadcastRegistrationRecordExportList(request);
    }
    //endregion
    //region 失物、捡拾订单

    /**
     * 获取失物招领订单
     *
     * @return
     */
    public BizResult<Pager<LostArticleRegistrationRecordDto>> getLostArticleRegistrationRecordPageList(LostArticleRegistrationRecordRequest request) {
        var result = lostArticleRegistrationRecordRepository.getLostArticleRegistrationRecordPageList(request);
        return new BizResult<>(result);
    }

    /**
     * 拾捡登记
     *
     * @param request
     * @return
     */
    public BizResult lostAndFoundRegistration(LostAndFoundRegistrationRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var config = serviceRegisterConfigRepository.getConfigByTypeAndMallID(
                request.getMallID(), 4);
        if (config == null) {
            return new BizResult<>(0, "无可用的失物服务");
        }
        var categories = serviceRegisterCategoryRepository.getServiceRegisterCategoryList(config.getId());
        if (categories == null || categories.size() == 0) {
            return new BizResult<>(0, "无可用的失物类型");
        }
        var category = categories.stream().filter(item -> item.getId().equals(request.getCategoryId())).findFirst().orElse(null);
        if (category == null) {
            return new BizResult<>(0, "所选失物类型不存在");
        }
        HJLostArticleRegistrationRecord record = ModelConverterUtil.toVo(request, HJLostArticleRegistrationRecord.class);
        record.setId(request.getId());
        record.setMallid(request.getMallID());
        record.setCategoryName(category.getName());
        record.setRegistrant(currentUser.getName());
        record.setPhotos(request.getPhotos());
        record.setParameterCode(record.splitParameterCode());
        if (record.getId() > 0) {
            var oldRecord = lostArticleRegistrationRecordRepository.getRecordByIDAndMallID(request.getId(), request.getMallID());
            if (oldRecord == null) {
                return new BizResult<>(0, "订单不存在");
            }
        }
        var updateRes = lostArticleRegistrationRecordRepository.updateRecord(record, JSONArray.toJSON(request).toString());
        if (updateRes != null && updateRes.getId() > 0) {
            return new BizResult(updateRes.getId());
        } else {
            return new BizResult(0, "操作失败");
        }
    }

    /**
     * 验证是否是会员
     *
     * @param request
     * @return
     */
    public BizResult<CheckMemberDto> checkMember(CheckMemberRequest request) {
        var cardRes = clientUser.getMallCard(
                new GetMallCardRequest(request.getMallID(), 0, "", request.getMobile()));
        if (cardRes.getCode() == 1) {
            var result = new CheckMemberDto();
            result.setCardNo(cardRes.getData().getCardNo());
            result.setUserID(cardRes.getData().getUID());
            result.setMobile(cardRes.getData().getMobile());
            return new BizResult<>(result);
        } else {
            return new BizResult<>(cardRes.getCode(), cardRes.getMessage());
        }
    }

    /**
     * 根据MallID和ID获取详情
     *
     * @param request
     * @return
     */
    public BizResult<LostArticleRegistrationRecordDto> getLostArticleRegistrationRecord(IdRequest request) {
        var record = lostArticleRegistrationRecordRepository.getRecordByIDAndMallID(request.getId(), request.getMallID());
        if (record == null) {
            return new BizResult<>(0, "订单不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVo(record, LostArticleRegistrationRecordDto.class));
    }

    /**
     * 获取失物订单日志
     *
     * @param request
     * @return
     */
    public BizResult<List<OperateLogDto>> getLostArticleRegistrationRecordLogs(IdRequest request) {
        var record = lostArticleRegistrationRecordRepository.getRecordByIDAndMallID(request.getId(), request.getMallID());
        if (record == null) {
            return new BizResult<>(0, "订单不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVos(record.getLogs(), OperateLogDto.class));
    }

    /**
     * 变更招领状态
     *
     * @param request
     * @return
     */
    public BizResult updateLostArticleRegistrationStatus(UpdateLostArticleRegistrationStatusRequest request) {
        if (request.getId() == null && CollectionUtils.isEmpty(request.getIds())) {
            return new BizResult<>(0, "参数异常");
        }
        if (request.getId() != null && !CollectionUtils.isEmpty(request.getIds())) {
            return new BizResult<>(0, "参数异常");
        }
        var update = false;
        if (request.getId() != null) {
            var record = lostArticleRegistrationRecordRepository.getRecordByIDAndMallID(request.getId(), request.getMallID());
            if (record == null) {
                return new BizResult<>(0, "订单不存在");
            }
            update = lostArticleRegistrationRecordRepository.updateRegistrationStatus(record.getId(), record.getMallid(), request.getRecruitmentStatus());
        } else {
            var listRes = lostArticleRegistrationRecordRepository.query(Criteria.where(DBConsts.ID).in(request.getIds()).and(DBConsts.MAll_ID).is(request.getMallID()));
            if (listRes == null || listRes.size() != request.getIds().size()) {
                return new BizResult<>(0, "参数异常，导致未查询到所有订单");
            } else {
                update = lostArticleRegistrationRecordRepository.BatchUpdateRegistrationStatus(listRes.stream().map(HJLostArticleRegistrationRecord::getId).collect(Collectors.toList()), request.getMallID(), request.getRecruitmentStatus());
            }
        }
        if (update) {
            return new BizResult();
        } else {
            return new BizResult(0, "变更失败");
        }
    }

    /**
     * 更新失物状态
     *
     * @param request
     * @return
     */
    public BizResult updateLostArticleStatus(UpdateLostArticleStatusRequest request) {
        var record = lostArticleRegistrationRecordRepository.getRecordByIDAndMallID(request.getId(), request.getMallID());
        if (record == null) {
            return new BizResult<>(0, "订单不存在");
        }
        var update = lostArticleRegistrationRecordRepository.updateLostArticleStatus(record.getId(), record.getMallid(), request.getLostArticleStatus());
        if (update) {

            //region 发消息模板 推送消息
            try {
                if (request.getLostArticleStatus() == 1) {
                    var finalRecord = lostArticleRegistrationRecordRepository.getRecordByIDAndMallID(request.getId(), request.getMallID());
                    CompletableFuture.runAsync( () -> {
//                asyncService.asyncDo(() -> {
                        var sendRequest = new SendMessageRequest();
                        sendRequest.Module = "custombusiness";
                        sendRequest.Event = "HuiJu_LostAndFound_Done";
                        Map<String, String> parameters = new HashMap<>();
                        parameters.put("ServiceName", String.format("%s,%s,已找到", ServiceTypeEnum.getDesc(4), finalRecord.getCategoryName()));
                        parameters.put("Time", DateTimeUtil.getLocalDateTimeToStr(finalRecord.getUpdateTime(), ""));
                        parameters.put("Address", finalRecord.getAddress());
                        parameters.put("OrderNo", finalRecord.getOrderNo());
                        sendRequest.Parameters = parameters;
                        sendRequest.MallId = request.getMallID();
                        var userAuth = new UserAuth();
                        userAuth.UserId = finalRecord.getUserId();
                        userAuth.UserType = 1;
                        sendRequest.UserAuth = userAuth;
                        messageCenterClient.sendMessage(sendRequest);
                    });
                }
            } catch (Exception exception) {

            }
            //endregion

            return new BizResult();
        } else {
            return new BizResult(0, "变更失败");
        }
    }

    /**
     * 批量处理失物订单
     *
     * @param request
     * @return
     */
    public BizResult batchCancelLostArticle(BatchCancelLostArticleRequest request) {
        if (CollectionUtils.isEmpty(request.getIds())) {
            return new BizResult<>(0, "参数异常");
        }
        var listRes = lostArticleRegistrationRecordRepository.query(Criteria.where(DBConsts.ID).in(request.getIds()).and(DBConsts.MAll_ID).is(request.getMallID()));
        if (listRes == null || listRes.size() != request.getIds().size()) {
            return new BizResult<>(0, "参数异常，导致未查询到所有订单");
        } else {
            var update = lostArticleRegistrationRecordRepository.BatchCancel(listRes.stream().map(HJLostArticleRegistrationRecord::getId).collect(Collectors.toList()), request.getMallID());
            if (update) {
                //region 发消息模板 推送消息
                try {
                    CompletableFuture.runAsync( () -> {
//                asyncService.asyncDo(() -> {
                        for (HJLostArticleRegistrationRecord finalRecord : listRes) {
                            var sendRequest = new SendMessageRequest();
                            sendRequest.Module = "custombusiness";
                            sendRequest.Event = "HuiJu_LostAndFound_Cancel";
                            Map<String, String> parameters = new HashMap<>();
                            parameters.put("ServiceName", String.format("%s,%s,取消订单", ServiceTypeEnum.getDesc(4), finalRecord.getCategoryName()));
                            parameters.put("CancelTime", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), ""));
                            parameters.put("Address", finalRecord.getAddress());
                            parameters.put("OrderNo", finalRecord.getOrderNo());
                            sendRequest.Parameters = parameters;
                            var userAuth = new UserAuth();
                            userAuth.UserId = finalRecord.getUserId();
                            userAuth.UserType = 1;
                            sendRequest.UserAuth = userAuth;
                            sendRequest.MallId = request.getMallID();
                            messageCenterClient.sendMessage(sendRequest);
                        }
                    });
                } catch (Exception exception) {

                }
                //endregion
                return new BizResult();
            } else {
                return new BizResult(0, "变更失败");
            }
        }
    }

    /**
     * 获取失物招领订单
     *
     * @return
     */
    public List<HJLostArticleRegistrationRecord> getLostArticleRegistrationRecordExportList(LostArticleRegistrationRecordRequest request) {
        return lostArticleRegistrationRecordRepository.getLostArticleRegistrationRecordExportList(request);
    }

    /**
     * 匹配相关客服台订单或者失物订单
     *
     * @param request
     * @return
     */
    public BizResult<List<LostArticleRegistrationRecordDto>> getLostArticleRegistrationRecordByParameterCode(LostArticleRegistrationRecordByParameterCodeRequest request) {
        var record = lostArticleRegistrationRecordRepository.getRecordByIDAndMallID(request.getId(), request.getMallID());
        if (record == null) {
            return new BizResult<>(0, "订单不存在");
        }
        if (StringUtils.isEmpty(record.getParameterCode())) {
            return new BizResult<>(0, "无属性不支持匹配");
        }
        var records = lostArticleRegistrationRecordRepository.getLostArticleRegistrationRecordList(record, record.getParameterCode(), request.getProjectType());
        if (CollectionUtils.isEmpty(records)) {
            return new BizResult<>(0, "未匹配到数据");
        }
        records.add(0, record);
        return new BizResult<>(ModelConverterUtil.toVos(records, LostArticleRegistrationRecordDto.class));
    }

    /**
     * 查询导出日志
     *
     * @param request
     * @return
     */
    public BizResult<Pager<ExportRecordDto>> getExportRecordList(ExportRecordRequest request) {
        return new BizResult<>(exportRecordRepository.getExportRecordList(request));
    }

    /**
     * 保存导出记录
     *
     * @param type
     * @param mallId
     * @param data
     * @return
     */
    public ExportRecord saveExportRecord(ServiceTypeEnum type, long mallId, String data) {
        return exportRecordRepository.saveExportRecord(type, mallId, data, new ArrayList<>());
    }

    /**
     * 保存导出记录
     *
     * @param type
     * @param mallId
     * @param data
     * @return
     */
    public ExportRecord saveExportRecord(ServiceTypeEnum type, long mallId, String data, List<String> exportField) {
        return exportRecordRepository.saveExportRecord(type, mallId, data, exportField);
    }

    /**
     * 保存导出记录
     *
     * @param typeCode
     * @param mallId
     * @param data
     * @return
     */
    public ExportRecord saveExportRecord(int typeCode, long mallId, String data, List<String> exportField) {
        return exportRecordRepository.saveExportRecord(typeCode, mallId, data, exportField);
    }

    /**
     * 获取最后一次导出字段
     *
     * @return
     */
    public BizResult<List<String>> getExportFieldList(ExportFieldListRequest request) {
        var result = exportRecordRepository.getExportFieldList(request.getServiceType(), request.getMallID());
        return new BizResult<>(result);
    }

    /**
     * 获取分类列表
     *
     * @return
     */
    public BizResult<Pager<HJServiceRegisterCategoryDto>> getServiceRegisterCategoryList(ServiceRegisterCategoryListRequest request) {
        var config = serviceRegisterConfigRepository.getConfigByTypeAndMallID(request.getMallID(), request.getType());
        if (config == null) {
            return new BizResult<>(new Pager<>(request.getPageIndex(), request.getPageSize(), 0, new ArrayList<>()));
        }
        Criteria criteria = Criteria.where("MallId").is(request.getMallID()).and("ConfigId").is(config.getId());
        List<Criteria> criteriaList = new ArrayList<>();
        if (!StringUtils.isEmpty(request.getName())) {
            Pattern pattern = Pattern.compile("^.*" + request.getName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteriaList.add(Criteria.where("Name").regex(pattern));
        }
        if (!CollectionUtils.isEmpty(criteriaList)) {
            criteria = criteria.andOperator(criteriaList);
        }
        var sort = Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME);
        return new BizResult<>(serviceRegisterCategoryRepository.getPage(request.getPageIndex(), request.getPageSize(), criteria, sort, HJServiceRegisterCategoryDto.class));
    }

    /**
     * 获取分类详情
     *
     * @return
     */
    public BizResult<HJServiceRegisterCategoryDto> getServiceRegisterCategory(ServiceRegisterCategoryRequest request) {
        var category = serviceRegisterCategoryRepository.getCategory(request.getMallID(), request.getId());
        if (category == null) {//分类不存在
            return new BizResult<>(0, "分类不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVo(category, HJServiceRegisterCategoryDto.class));
    }

    /**
     * 更新分类
     *
     * @return
     */
    public BizResult updateServiceRegisterCategory(UpdateServiceRegisterCategoryRequest request) {
        var config = serviceRegisterConfigRepository.getConfigByTypeAndMallID(request.getMallId(), request.getType());
        if (config == null) {
            return new BizResult(0, "请先添加全局配置");
        }
        var newCategory = ModelConverterUtil.toVo(request, ServiceRegisterCategory.class);
        if (StringUtils.isEmpty(newCategory.getId()))//新增
        {
            newCategory.setConfigId(config.getId());
            newCategory.setMallId(request.getMallId());
            newCategory.setCreateTime(LocalDateTime.now());
            newCategory.setCreator(getCurrUser().getName());
            newCategory.setCreatorId(getCurrUser().getId());
            newCategory.setUpdateTime(LocalDateTime.now());
            newCategory.setUpdater(getCurrUser().getName());
            newCategory.setUpdaterId(getCurrUser().getId());
            newCategory.setId(UUID.randomUUID().toString());
            newCategory.setIsDel(false);
            newCategory = serviceRegisterCategoryRepository.save(newCategory);
            if (newCategory == null) {
                return new BizResult(0, "操作失败");
            }
        } else {
            var category = serviceRegisterCategoryRepository.getCategory(request.getMallId(), request.getId());
            if (category == null) {//分类不存在
                return new BizResult<>(0, "分类不存在");
            }
            category.setUpdateTime(LocalDateTime.now());
            category.setUpdater(getCurrUser().getName());
            category.setUpdaterId(getCurrUser().getId());
            category.setName(newCategory.getName());
            category.setParameters(newCategory.getParameters());
            if (serviceRegisterCategoryRepository.updateCategory(category) == null) {
                return new BizResult(0, "操作失败");
            }
        }
        return new BizResult();
    }

    /**
     * 变更分类状态
     *
     * @return
     */
    public BizResult updateServiceRegisterCategoryStatus(UpdateServiceCategoryStatusRequest request) {
        if (StringUtils.isEmpty(request.getId())) {
            return new BizResult(0, "参数异常");
        }
        var category = serviceRegisterCategoryRepository.getCategory(request.getMallID(), request.getId());
        if (category == null) {//分类不存在
            return new BizResult<>(0, "分类不存在");
        }
        if (serviceRegisterCategoryRepository.updateStatus(category.getMallId(), category.getId(), request.getStatus(), getCurrUser().getId(), getCurrUser().getName()) == null) {
            return new BizResult(0, "操作失败");
        }
        return new BizResult();
    }
    //endregion
    //endregion

    //region 小程序评分

    @Autowired
    private AppCommentLabelRepository appCommentLabelRepository;

    @Autowired
    private AppCommentRecordRepository appCommentRecordRepository;

    /**
     * 获取标签列表
     *
     * @return
     */
    public BizResult<Pager<AppCommentLabelDto>> getLabelPageList(LabelPageListRequest request) {
        var where = Criteria.where("MallID").is(request.getMallID());
        if (!StrUtil.isEmpty(request.getName())) {
            where = where.and("Name").regex(".*" + request.getName() + ".*");
        }
        if (request.getStatus() != null) {
            where = where.and("Status").is(request.getStatus());
        }
        return new BizResult<>(appCommentLabelRepository.getPage(request.getPageIndex(), request.getPageSize(), where, AppCommentLabelDto.class));
    }

    /**
     * 获取标签详情
     *
     * @return
     */
    public BizResult<AppCommentLabelDto> getLabel(IdRequest request) {
        var label = appCommentLabelRepository.getLabelById(request.getMallID(), request.getId());
        if (label == null) {
            return new BizResult<>(0, "标签不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVo(label, AppCommentLabelDto.class));
    }

    /**
     * 更新标签
     *
     * @param request
     * @return
     */
    public BizResult updateLabel(UpdateLabelRequest request) {
        //实体构建
        AppCommentLabel entity = ModelConverterUtil.toVo(request, AppCommentLabel.class);
        entity.setMallid(request.getMallID());
        entity.setStatus(1);
        defaualVal(entity);
        if (request.getId() <= 0) {
            if (appCommentLabelRepository.hasName(request.getName(), request.getMallID(), null)) {
                return new BizResult<>(0, "该标签已存在");
            }
            //修改或新增
            entity = appCommentLabelRepository.saveEntity(entity);
            //修改操作
            if (entity.getId() <= 0) {
                return new BizResult<>(0, "操作失败，请稍后重试！");
            }
        } else {
            if (appCommentLabelRepository.hasName(request.getName(), request.getMallID(), request.getId())) {
                return new BizResult<>(0, "该标签已存在");
            }
            boolean isUpdate = appCommentLabelRepository.updateLabel(entity);
            if (!isUpdate) {
                return new BizResult<>(0, "操作失败，请稍后重试！");
            }
        }
        return new BizResult<>();
    }

    /**
     * 编辑权重
     *
     * @return
     */
    public BizResult updateLabelRank(UpdateRankRequest request) {
        var label = appCommentLabelRepository.getLabelById(request.getMallID(), request.getId());
        if (label == null) {
            return new BizResult<>(0, "标签不存在");
        }
        boolean isUpdate = appCommentLabelRepository.updateRank(request.getId(), request.getRank());
        if (!isUpdate) {
            return new BizResult<>(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>();
    }

    /**
     * 变更标签状态
     *
     * @return
     */
    public BizResult updateLabelStatus(UpdateStatusRequest request) {
        if (request.getStatus() != 1 && request.getStatus() != 0 && request.getStatus() != -1) {
            return new BizResult(0, "参数异常");
        }
        var label = appCommentLabelRepository.getLabelById(request.getMallID(), request.getId());
        if (label == null) {
            return new BizResult<>(0, "标签不存在");
        }
        boolean isUpdate = appCommentLabelRepository.updateStatus(request.getId(), request.getStatus());
        if (!isUpdate) {
            return new BizResult<>(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>();
    }

    /**
     * 获取评论列表
     *
     * @return
     */
    public BizResult getAppCommentList(AppCommentListRequest request) {
        var where = Criteria.where("MallID").is(request.getMallID());
        if (request.getStarLevel() != null) {
            where.and("StarLevel").is(request.getStarLevel());
        }
        if (!StrUtil.isEmpty(request.getLabelName())) {
            where.and("LabelName").regex(".*" + request.getLabelName() + ".*");
        }
        Criteria cri = null;
        if (request.getTimeStart() != null) {
            cri = Criteria.where(DBConsts.CREATE_TIME).gte(request.getTimeStart());
        }
        if (request.getTimeEnd() != null) {
            if (cri == null) {
                cri = Criteria.where(DBConsts.CREATE_TIME).lt(request.getTimeEnd());
            } else {
                cri.lt(request.getTimeEnd());
            }
        }
        if (cri != null) {
            where.andOperator(cri);
        }
        return new BizResult<>(appCommentRecordRepository.getPage(request.getPageIndex(), request.getPageSize(), where, AppCommentRecordDto.class));
    }

    /**
     * 获取导出数据
     *
     * @param request
     * @return
     */
    public List<AppCommentRecordDto> getCommentRecordExportList(AppCommentListRequest request) {
        return appCommentRecordRepository.getRecordExportList(request);
    }
    //endregion

    //region 荟聚员工认证
    @Resource
    private BaseRepository<HJOfficeConfig> HJOfficeConfigRepository;
    @Resource
    private BaseRepository<HJEmployee> HJEmployeeRepository;
    @Resource
    private BIClient biClient;


    public com.jd.mallcoo.contract.Pager<HJEmployeeResponse> getHJEmployee(HJEmployeeRequest request) {
        var where = createMallIdCriteria(request);

        if (!StrUtil.isEmpty(request.getMobile())) {
            where.and("Mobile").is(request.getMobile());
        }
        if (!StrUtil.isEmpty(request.getUserName())) {
            contain(where, "UserName", request.getUserName());
        }
        if (!StrUtil.isEmpty(request.getEmail())) {
            where.and("Email").is(request.getEmail());
        }
        if (!StrUtil.isEmpty(request.getOffice())) {
            where = contain(where, "Office", request.getOffice());
        }
        if (!StrUtil.isEmpty(request.getCompany())) {
            contain(where, "Company", request.getCompany());
        }
        if (request.getStatus() != null) {
            where.and("Status").is(request.getStatus());
        }
        if(!request.isNeedPage()){
            request.setPageIndex(0);
        }

        Criteria endTime = new Criteria();
        if (request.getTimeStart() != null) { //展示结束时间大于等于搜索开始时间
            endTime = Criteria.where("ApprovalTime").gte(request.getTimeStart());
        }
        Criteria startTime = new Criteria();
        if (request.getTimeEnd() != null) { //展示开始时间 小于【等于】 搜索结束时间
            startTime = Criteria.where("ApprovalTime").lte(request.getTimeEnd());
        }
        where.andOperator(endTime, startTime);

        return HJEmployeeRepository.getPage(request.getPageIndex(), request.getPageSize(), where, HJEmployeeResponse.class);
    }

    public Boolean ApprovalHJEmployee(HJEmployeeStatusRequest request) {
        var hJEmployee = HJEmployeeRepository.queryOne(createMallIdCriteria(request).and("_id").is(request.getId()));
        if (hJEmployee == null) {
            throw new BizException(0, "未找到员工申请记录");
        }
        if (hJEmployee.getStatus() != 0) {
            throw new BizException(0, "该申请记录已被审核");
        }
        //todo 验证认证办公楼和 办公楼配置是否一致
        if (!StrUtil.isEmpty(hJEmployee.getOffice())) {
            var where = createMallIdCriteria(request);
            where.and("OfficeName").is(hJEmployee.getOffice());
            var officeConfig = HJOfficeConfigRepository.queryOne(where);
            if (officeConfig == null) {
                throw new BizException(0, "未找到相同办公楼配置");
            }
        }

        var hj_mallid = getExtConfig(request.getMallID(), "HJ_MallId");
        if (hj_mallid == null) {
            throw new BizException(0, "未配置购物中心商场id");
        }
        var mallid = Long.parseLong(hj_mallid);

        String msgEvent = "employeeCertificationError";
        if (request.getStatus() == 1) {
            msgEvent = "employeeCertificationSuccess";
            var cardTypeId = getExtConfig(request.getMallID(), "HJ_Employee_CardTypeId");
            if (cardTypeId == null) {
                throw new BizException(0, "请配置员工卡等级");
            }
            UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
            updateMallCardRequest.setMallId(request.getMallID());
            updateMallCardRequest.setuId(hJEmployee.getUserId());
            Map<String, String> map = new HashMap<>();
            map.put("MemberCardConfigID", cardTypeId);
            map.put("GraderecordRemark", "定制功能：员工-员工认证审核");
            updateMallCardRequest.setUpdateDic(map);
            var updateCardRes = clientuser.updateMallCard(updateMallCardRequest);
            if (updateCardRes.getCode() != 1) {
                throw new BizException(0, updateCardRes.getMessage());
            }
            var mallcard = clientuser.getMallCard(new GetMallCardRequest(mallid, 0, null, hJEmployee.getMobile()));
            if (mallcard.getCode() == 1) {
                biClient.UserTag_Import(new ArrayList<>() {{
                    // 总认证人群标签
                    add(new ChangetagModel() {{
                        setMallId(mallid);
                        setUserId(mallcard.getData().getUID());
                        setTagGroup("荟聚办公");
                        setTagName("办公认证用户");
                    }});

                    add(new ChangetagModel() {{
                        setMallId(mallid);
                        setUserId(mallcard.getData().getUID());
                        setTagGroup("荟聚办公");
                        setTagName(hJEmployee.getOffice());
                    }});
                }});
            }
        }

        HJEmployee dbhJEmployee = hJEmployee.CreateEntity();
        dbhJEmployee.setStatus(request.getStatus());
        if(StringUtils.isNotEmpty(request.getReviewComments())){
            dbhJEmployee.setReviewComments(request.getReviewComments());
        }else {
            dbhJEmployee.setReviewComments("");
        }
        dbhJEmployee.setApprovaler(getCurrUser().getName());
        dbhJEmployee.setApprovalerId(getCurrUser().getId());
        dbhJEmployee.setApprovalTime(LocalDateTime.now());
        defaualVal(dbhJEmployee);
        HJEmployeeRepository.saveEntity(dbhJEmployee);


        //region 发消息模板 推送消息
        try {
            String finalMsgEvent = msgEvent;
            CompletableFuture.runAsync( () -> {

                var sendRequest = new SendMessageRequest();
                sendRequest.Module = "custombusiness";
                sendRequest.Event = finalMsgEvent;
                Map<String, String> parameters = new HashMap<>();
                sendRequest.Parameters = parameters;
                var userAuth = new UserAuth();
                userAuth.UserId = hJEmployee.getUserId();
                userAuth.UserType = 1;
                sendRequest.UserAuth = userAuth;
                sendRequest.MallId = request.getMallID();
                messageCenterClient.sendMessage(sendRequest);

            });
        } catch (Exception exception) {

        }
        //endregion

        return true;
    }

    public Boolean revokeAuthentication(IdRequest request) {
        var entity = HJEmployeeRepository.queryById(request.getId());
        if (entity == null || !Objects.equals(entity.getMallid(), request.getMallID())) {
            throw new BizException(0, "数据错误");
        }
        if (entity.getStatus() != 1) {
            throw new BizException(0, "员工认证未审核通过");
        }
        var mallcardSetting = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
        if (mallcardSetting.getCode() != 1) {
            throw new BizException(mallcardSetting.getCode(), mallcardSetting.getMessage());
        }
        var cardSetting = mallcardSetting.getData().stream().filter(MemberCardConfigModel::isDefault).findAny();
        if (cardSetting.isEmpty()) {
            throw new BizException(0, "未配置默认卡等级");
        }

        //region 恢复卡等级
        UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
        updateMallCardRequest.setMallId(request.getMallID());
        updateMallCardRequest.setuId(entity.getUserId());
        Map<String, String> map = new HashMap<>();
        map.put("MemberCardConfigID", String.valueOf(cardSetting.get().getId()));
        map.put("GraderecordRemark", "定制功能：员工-员工解除认证");
        updateMallCardRequest.setUpdateDic(map);
        var updateCardRes = clientuser.updateMallCard(updateMallCardRequest);
        if (updateCardRes.getCode() != 1) {
            throw new BizException(0, updateCardRes.getMessage());
        }
        //endregion

        //region 删除BI标签
        var hj_mallid = getExtConfig(request.getMallID(), "HJ_MallId");
        if (hj_mallid == null) {
            throw new BizException(0, "未配置购物中心商场id");
        }
        var mallid = Long.parseLong(hj_mallid);
        var mallcard = clientuser.getMallCard(new GetMallCardRequest(mallid, 0, null, entity.getMobile()));
        if (mallcard.getCode() == 1) {
            biClient.UserTag_Delete(new ArrayList<>() {{
                add(new ChangetagModel() {{
                    setMallId(mallid);
                    setUserId(mallcard.getData().getUID());
                    setTagGroup("荟聚办公");
                    setTagName("办公注册用户");
                }});
                add(new ChangetagModel() {{
                    setMallId(mallid);
                    setUserId(mallcard.getData().getUID());
                    setTagGroup("荟聚办公");
                    setTagName("办公认证用户");
                }});
                add(new ChangetagModel() {{
                    setMallId(mallid);
                    setUserId(mallcard.getData().getUID());
                    setTagGroup("荟聚办公");
                    setTagName(entity.getOffice());
                }});
            }});
        }
        //endregion

        HJEmployee dbentity = entity.CreateEntity();
        dbentity.setStatus(-2);
        HJEmployeeRepository.saveEntity(dbentity);
        return true;
    }

    public com.jd.mallcoo.contract.Pager<HJOfficeConfigResponse> getHJOfficeConfig(getHJOfficeConfigRequest request) {
        var where = createMallIdCriteria(request);
        if (!StrUtil.isEmpty(request.getOfficeName())) {
            contain(where, "OfficeName", request.getOfficeName());
        }
        return HJOfficeConfigRepository.getPage(request.getPageModel(), where, HJOfficeConfigResponse.class);
    }

    public Boolean saveHJOfficeConfig(SimpleRequest<String> request) {
        var OfficeConfig = HJOfficeConfigRepository.queryOne(createMallIdCriteria(request).and("OfficeName").is(request.getValue()).and("_id").ne(request.getId()));
        if (OfficeConfig != null) {
            throw new BizException(0, String.format("已存在名为：%s的办公楼", request.getValue()));
        }
        HJOfficeConfig entity = HJOfficeConfig.CreateEntity(HJOfficeConfig.class);
        entity.setOfficeName(request.getValue());
        entity.setId(request.getId());
        defaualVal(entity,request);
        HJOfficeConfigRepository.saveEntity(entity);
        return true;
    }

    public Boolean delHJOfficeConfig(IdRequest request) {
        return HJOfficeConfigRepository.delById(request.getId());
    }

    //endregion


    //region 荟聚 集团 退订短信用户 打标签

    public Pager<GetUnsubscribeUserListResponse> getUnsubscribeUserList(GetWhiteListRequest request) {
        var where = createMallIdCriteria(request);
        if (!StrUtil.isEmpty(request.getMobile())) {
            contain(where, "Mobile", request.getMobile());
        }
        return unsubscribeUserRepository.getPage(request.getPageModel(), where, GetUnsubscribeUserListResponse.class);
    }


    public Boolean importUnsubscribeUser(InputStream inputStream, Long mallId) {
//        CompletableFuture.runAsync( () -> {
        try {
            EasyExcelUtils.handle2(inputStream, 0, 1, bathSaveWhiteUser(mallId), ImportUnsubscribeUserRequest.class);
        }catch (Exception exception){
            return false;
        }
//        });
        return true;
    }

    private Consumer<List<ImportUnsubscribeUserRequest>> bathSaveWhiteUser(Long mallId) {

        return list -> {
            var mobileList = list.stream().map(ImportUnsubscribeUserRequest::getMobile)
                    .filter(Objects::nonNull)
                    .distinct().collect(Collectors.toList());

            List<HJUnsubscribeUser> unsubscribeUserList = new ArrayList<>();

            //查询表中已打标签的用户
            var userMobileList = unsubscribeUserRepository.query(Criteria.where(DBConsts.MAll_ID).is(mallId).and("Mobile").in(mobileList)
                    .and("GroupName").is(TAGGROUP_NAME).and("TagName").is(TAGNAME_NAME));

            var newMobileList = mobileList;
            if(!CollectionUtils.isEmpty(userMobileList)){
                var dbMobileList = userMobileList.stream().map(HJUnsubscribeUser::getMobile)
                        .filter(Objects::nonNull)
                        .distinct().collect(Collectors.toList());
                newMobileList = mobileList.stream().filter(x -> !dbMobileList.contains(x)).collect(Collectors.toList());;
            }

            //去重后 手机号
            for (var item : newMobileList) {

                var userdata = clientuser.getUser(new GetUserRequest(mallId, item));
                if (userdata.getCode() == 1) {
                    var resp = biClient.UserTag_Import(new ArrayList<>() {{
                        add(new ChangetagModel() {{
                            setMallId(mallId);
                            setUserId(userdata.getData().getId());
                            setTagGroup(TAGGROUP_NAME);
                            setTagName(TAGNAME_NAME);
                        }});
                    }});
                    if(resp.getCode() == 1){
                        //存表
                        HJUnsubscribeUser entity = HJUnsubscribeUser.CreateEntity(HJUnsubscribeUser.class);
                        entity.setMallId(mallId);
                        entity.setMobile(item);
                        entity.setUserId(userdata.getData().getId());
                        entity.setGroupName(TAGGROUP_NAME);
                        entity.setTagName(TAGNAME_NAME);
                        entity.setCreateTime(LocalDateTime.now());
                        entity.setCreator(getCurrUser().getName());
                        entity.setCreatorId(getCurrUser().getId());
                        entity.setIsDel(false);

                        unsubscribeUserList.add(entity);
                    }
                }
            }
            if(!CollectionUtils.isEmpty(unsubscribeUserList)){
                //保存用户
                unsubscribeUserRepository.upsertUnsubscribeUser(unsubscribeUserList);
                try {
                    Thread.sleep(105);
                } catch (InterruptedException e) {
                    e.printStackTrace();
                }
            }
        };
    }

    //endregion


    public BizResult<BatchTagHJEmployeeResponse> batchTagHJEmployee(BatchTagHJEmployeeRequest request) {
        // 获取购物中心商场id
        var hj_mallid = getExtConfig(request.getMallID(), "HJ_MallId");
        if (hj_mallid == null) {
            throw new BizException(0, "未配置购物中心商场id");
        }
        var mallid = Long.parseLong(hj_mallid);

        // 构建查询条件
        var where = createMallIdCriteria(request);
        where.and("Status").is(1); // 已审核通过的用户

        String officeInfo;
        if (request.getAllUsers() == null || !request.getAllUsers()) {
            // 指定楼栋
            if (org.apache.commons.lang3.StringUtils.isEmpty(request.getOfficeName())) {
                throw new BizException(0, "请指定楼栋名称");
            }
            where.and("Office").is(request.getOfficeName());
            officeInfo = request.getOfficeName();
        } else {
            officeInfo = "所有已认证用户";
        }

        // 查询所有符合条件的已认证用户
        var employeeList = HJEmployeeRepository.query(where);
        if (CollectionUtils.isEmpty(employeeList)) {
            var response = new BatchTagHJEmployeeResponse();
            response.setSuccessCount(0);
            response.setFailCount(0);
            response.setMessage("没有找到需要打标签的用户");
            return new BizResult<>(response);
        }

        var requestMallID = request.getMallID(); // 保存到局部变量，避免异步访问request

        logger.info("开始批量为荟聚员工打标签，商场ID：{}，目标：{}，用户数：{}",
                requestMallID, officeInfo, employeeList.size());

        var response = new BatchTagHJEmployeeResponse();
        response.setSuccessCount(employeeList.size());
        response.setFailCount(0);
        response.setMessage("批量打标签任务已提交，正在后台处理中...");

        // 异步处理打标签
        CompletableFuture.runAsync(() -> {
            int successCount = 0;
            int failCount = 0;
            long startTime = System.currentTimeMillis();

            try {
                for (int i = 0; i < employeeList.size(); i++) {
                    HJEmployee employee = employeeList.get(i);
                    try {
                        logger.info("开始为用户打标签，进度：{}/{}, 用户ID：{}, 手机号：{}",
                                i + 1, employeeList.size(), employee.getUserId(), employee.getMobile());

                        var mallcard = clientuser.getMallCard(new GetMallCardRequest(mallid, 0, null, employee.getMobile()));
                        if (mallcard.getCode() == 1 && mallcard.getData() != null) {
                            var userId = mallcard.getData().getUID();

                            // 打两个标签
                            biClient.UserTag_Import(new ArrayList<>() {{
                                // 总认证人群标签
                                add(new ChangetagModel() {{
                                    setMallId(mallid);
                                    setUserId(userId);
                                    setTagGroup("荟聚办公");
                                    setTagName("办公认证用户");
                                }});
                                // 楼栋标签
                                add(new ChangetagModel() {{
                                    setMallId(mallid);
                                    setUserId(userId);
                                    setTagGroup("荟聚办公");
                                    setTagName(employee.getOffice());
                                }});
                            }});

                            logger.info("为用户打标签成功，用户ID：{}, 楼栋：{}",
                                    employee.getUserId(), employee.getOffice());
                            successCount++;
                        } else {
                            logger.warn("用户获取会员卡信息失败，手机号：{}, 错误：{}",
                                    employee.getMobile(), mallcard.getMessage());
                            failCount++;
                        }
                    } catch (Exception e) {
                        logger.error("为用户打标签失败，用户ID：{}, 手机号：{}, 错误：{}",
                                employee.getUserId(), employee.getMobile(), e.getMessage(), e);
                        failCount++;
                    }

                    // 每处理10个用户输出一次进度
                    if ((i + 1) % 10 == 0) {
                        logger.info("批量打标签进度：{}/{}, 成功：{}, 失败：{}",
                                i + 1, employeeList.size(), successCount, failCount);
                    }
                }

                long endTime = System.currentTimeMillis();
                long duration = (endTime - startTime) / 1000;

                logger.info("批量打标签任务完成，商场ID：{}, 目标：{}, 总数：{}, 成功：{}, 失败：{}, 耗时：{}秒",
                        requestMallID, officeInfo, employeeList.size(), successCount, failCount, duration);

            } catch (Exception e) {
                logger.error("批量打标签任务执行异常，商场ID：{}, 错误：{}",
                        requestMallID, e.getMessage(), e);
            }
        });

        return new BizResult<>(response);
    }

    //region 荟聚集团 商户图片管理

    @Autowired
    private HJMerchantImageRepository merchantImageRepository;

    @Autowired
    private MallClient mallClient;

    /**
     * 查询商户列表
     *
     * @param request 包含 MallID
     * @return 商户列表
     */
    public BizResult<List<HJMerchantSimpleResponse>> queryMerchantList(BaseMallIDRequest request) {
        var shopRequest = new GetShopInfoRequest();
        shopRequest.MallID = request.getMallID();
        shopRequest.IsIgoredStatus = false;
        shopRequest.ShelfOff = 2;
        var result = mallClient.GetShopList(shopRequest);
        if (result.getCode() != 1) {
            throw new BizException(0, "获取商户列表失败：" + result.getMessage());
        }
        var list = result.getData().stream()
                .map(shop -> new HJMerchantSimpleResponse((long) shop.ShopID, shop.ShopName))
                .collect(Collectors.toList());
        return new BizResult<>(list);
    }

    /**
     * 保存商户图片记录
     *
     * @param request 保存请求
     * @return 操作结果
     */
    public BizResult<Boolean> saveMerchantImage(HJMerchantImageSaveRequest request) {
        if (request.getShopID() == null || request.getShopID() <= 0) {
            throw new BizException(0, "商户ID不能为空");
        }
        if (StringUtils.isEmpty(request.getImageUrl())) {
            throw new BizException(0, "图片地址不能为空");
        }

        // 更新场景：传入了记录ID
        if (request.getId() != null && request.getId() > 0) {
            if (merchantImageRepository.existsActiveByShopID(request.getMallID(), request.getShopID(), request.getId())) {
                throw new BizException(0, "该商户已存在一条生效的配置，无法重复添加！");
            }
            boolean updated = merchantImageRepository.updateImage(
                    request.getId(), request.getMallID(),
                    request.getShopID(), request.getShopName(),
                    request.getImageUrl(), request.getRemark());
            if (!updated) {
                throw new BizException(0, "记录不存在或更新失败！");
            }
            return new BizResult<>(true);
        }

        // 新增场景
        if (merchantImageRepository.existsActiveByShopID(request.getMallID(), request.getShopID(), null)) {
            throw new BizException(0, "该商户已存在一条生效的配置，无法重复添加！");
        }
        HJMerchantImage entity = HJMerchantImage.CreateEntity(HJMerchantImage.class);
        entity.setMallid(request.getMallID());
        entity.setShopID(request.getShopID());
        entity.setShopName(request.getShopName());
        entity.setImageUrl(request.getImageUrl());
        entity.setRemark(request.getRemark());
        entity.setStatus(1); // 默认正常状态
        defaualVal(entity);

        HJMerchantImage saved = merchantImageRepository.saveEntity(entity);
        if (saved == null) {
            throw new BizException(0, "保存失败，请稍后重试！");
        }
        return new BizResult<>(true);
    }

    /**
     * 分页查询商户图片记录列表
     *
     * @param request 分页查询请求
     * @return 分页结果
     */
    public BizResult<Pager<HJMerchantImageResponse>> queryMerchantImagePageList(HJMerchantImagePageRequest request) {
        Pager<HJMerchantImageResponse> pageInfo = merchantImageRepository.queryMerchantImagePageList(request);
        return new BizResult<>(pageInfo);
    }

    /**
     * 更新商户图片记录状态（冻结/删除）
     *
     * @param request 状态变更请求
     * @return 操作结果
     */
    public BizResult<Boolean> updateMerchantImageStatus(HJMerchantImageStatusRequest request) {
        if (request.getId() == null || request.getId() <= 0) {
            throw new BizException(0, "记录ID不能为空");
        }
        if (request.getStatus() == null) {
            throw new BizException(0, "状态不能为空");
        }

        // 将状态改为生效（1）时，校验同一 ShopID 下不能已有其他生效配置
        if (request.getStatus() == 1) {
            HJMerchantImage current = merchantImageRepository.queryByIdAndMallId(request.getId(), request.getMallID());
            if (current != null && current.getShopID() != null && current.getShopID() > 0
                    && merchantImageRepository.existsActiveByShopID(request.getMallID(), current.getShopID(), request.getId())) {
                throw new BizException(0, "该商户已存在一条生效的配置，无法同时生效多条！");
            }
        }

        boolean success = merchantImageRepository.updateStatus(request.getId(), request.getMallID(), request.getStatus());
        if (!success) {
            throw new BizException(0, "记录不存在或更新失败");
        }
        return new BizResult<>(true);
    }

    //endregion

}
