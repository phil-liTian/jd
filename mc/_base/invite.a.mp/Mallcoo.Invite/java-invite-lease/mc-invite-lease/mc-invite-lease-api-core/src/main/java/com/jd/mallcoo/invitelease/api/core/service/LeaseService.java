package com.jd.mallcoo.invitelease.api.core.service;

import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.invitelease.api.contract.base.ResponseModel;
import com.jd.mallcoo.invitelease.api.contract.base.lease.*;
import com.jd.mallcoo.invitelease.api.contract.base.lease.MemberCardConfigModel;
import com.jd.mallcoo.invitelease.api.core.client.mall.MallClient;
import com.jd.mallcoo.invitelease.api.core.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.invitelease.api.core.client.mall.dto.MallInfoModel;
import com.jd.mallcoo.invitelease.api.core.client.msg2.MessageCenterClient;
import com.jd.mallcoo.invitelease.api.core.client.paycenter.ClientPay;
import com.jd.mallcoo.invitelease.api.core.client.paycenter.dto.*;
import com.jd.mallcoo.invitelease.api.core.client.user.ClientUser;
import com.jd.mallcoo.invitelease.api.core.client.user.dto.*;
import com.jd.mallcoo.invitelease.api.core.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.invitelease.api.core.repository.mongo.lease.BookStatisticsRepository;
import com.jd.mallcoo.invitelease.api.core.repository.mongo.lease.LeaseConfigRepository;
import com.jd.mallcoo.invitelease.api.core.repository.mongo.lease.LeaseItemInfoRepository;
import com.jd.mallcoo.invitelease.api.core.repository.mongo.lease.LeaseOrderRepository;
import com.jd.mallcoo.invitelease.common.enums.CodeEnum;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseDateLimit;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseDateLimitType;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseItemModelStatus;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseItemStatus;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseOrderStatus;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseRemindType;
import com.jd.mallcoo.invitelease.common.utils.ModelConverterUtil;
import com.jd.mallcoo.invitelease.common.utils.TimeSpanUtil;
import com.jd.mallcoo.invitelease.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.invitelease.pojo.mongo.lease.*;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.PageRequest;
import org.springframework.data.domain.Pageable;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.time.Duration;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.format.DateTimeFormatter;
import java.util.*;

/**
 * 物品租借服务
 */
@Service
public class LeaseService extends ServiceBase{

    private static final String SERVICE_UPDATOR = "定制站点服务";
    private static final long SERVICE_UPDATOR_ID = 0L;
    private static final DateTimeFormatter DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
    private static final Random random = new Random();

    @Autowired
    private LeaseConfigRepository leaseConfigRepository;

    @Autowired
    private LeaseItemInfoRepository leaseItemInfoRepository;

    @Autowired
    private LeaseOrderRepository leaseOrderRepository;

    @Autowired
    private BookStatisticsRepository bookStatisticsRepository;

    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private ClientPay clientPay;

    @Autowired
    private MallClient mallClient;

    @Autowired
    private MessageCenterClient messageCenterClient;

    @Autowired
    private ObjectMapper objectMapper;

    /**
     * 获取租借配置
     *
     * @param request 请求参数
     * @return 配置响应
     */
    public LeaseConfigResponse getLeaseConfig(LeaseConfigRequest request) {
        LeaseConfigResponse response = new LeaseConfigResponse();

        LeaseConfig config = leaseConfigRepository.GetAsync(request.getMallID());
        if (config == null) {
            response.setCode(0);
            response.setMessage("物品租借配置不存在");
            return response;
        }

        LeaseConfigModel configModel = convertToConfigModel(config);
        if (config.isOpenProtocol()) {
            configModel.setLeaseProtocol(config.getLeaseProtocol());
        } else {
            configModel.setLeaseProtocol(null);
        }

        // 查询服务电话
        try {
            GetMallInfoRequest mallInfoRequest = new GetMallInfoRequest();
            mallInfoRequest.setMallid(request.getMallID());
            var mallRes = mallClient.GetMallInfo(mallInfoRequest);
            if (mallRes.getCode() == 1 && mallRes.getData() != null) {
                configModel.setServiceTel(mallRes.getData().Telphone);
            }
        } catch (Exception e) {
            logger.error("查询商场信息失败", e);
        }

        response.setData(configModel);
        return response;
    }


    /**
     * 获取租借物品信息（C端）
     *
     * @param request 请求参数
     * @param uid     用户ID
     * @return 响应
     */
    public LeaseItemsResponse getLeaseItems(LeaseItemsRequest request, long uid) {
        LeaseItemsResponse response = new LeaseItemsResponse();

        // 查用户信息（会员验证）
        GetMallCardRequest cardReq = new GetMallCardRequest();
        cardReq.setMallID(request.getMallID());
        cardReq.setUserID(uid);
        var cardResult = clientUser.getMallCard(cardReq);
        if (cardResult.getCode() != 1) {
            response.setCode(cardResult.getCode());
            response.setMessage(cardResult.getMessage());
            return response;
        }

        long userCardTypeID = cardResult.getData().getCardTypeID() != null
                ? cardResult.getData().getCardTypeID().longValue() : 0L;

        // 查租借配置（用于积分兑换比例填充）
        LeaseConfig config = leaseConfigRepository.GetAsync(request.getMallID());

        // 查询租借物品列表
        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and("Status").is(LeaseItemStatus.OnShelves.getValue())
                .and("IsShow").is(true);

        List<LeaseItemInfo> items;
        // PageIndex为0时查询全量，否则分页查询
        int pageIndex = request.getPageIndex() != null ? request.getPageIndex() : 1;
        if (pageIndex == 0) {
            // 查询全量
            items = leaseItemInfoRepository.GetListAsync(criteria);
        } else {
            // 分页查询
            Pageable pageable = PageRequest.of(
                    request.getPageIndex() > 0 ? request.getPageIndex() - 1 : 0,
                    request.getPageSize() > 0 ? request.getPageSize() : 10,
                    Sort.by(Sort.Order.asc("Rank"), Sort.Order.desc(DBConsts.ID))
            );
            Query query = new Query(criteria).with(pageable);
            items = leaseItemInfoRepository.getMongoTemplate().find(query, LeaseItemInfo.class);
        }

        List<LeaseItemModel> models = new ArrayList<>();
        LocalDateTime now = LocalDateTime.now();

        for (LeaseItemInfo item : items) {
            // 查询已租借数量
            long count = bookStatisticsRepository.getBoookCount(request.getMallID(), uid, item.getId());

            // 计算库存（汇总各地址库存）
            int inventory = item.getInventory();
            if (item.getStockAddressList() != null && !item.getStockAddressList().isEmpty()) {
                inventory = item.getStockAddressList().stream()
                        .mapToInt(StockAddress::getCount)
                        .sum();
            }

            // 转换为模型（基础字段）
            LeaseItemModel model = convertToLeaseItemModel(item);
            // 填充需要用户上下文的字段（cardTypeID / isForVIP / cardLevelCostList / bonusExchange）
            enrichLeaseItemModel(model, item, userCardTypeID, config);

            model.setCount((int) count);
            model.setInventory(inventory);

            // 计算NearTime（最近时间，单位分钟）
            if (item.getLeaseTimeLimitNear() > 0) {
                model.setNearTime(String.valueOf(item.getLeaseTimeLimitNear()));
            }

            // 应用当前用户卡级对应的押金和使用费到顶层字段
            if (model.getCardLevelCostList() != null) {
                model.getCardLevelCostList().stream()
                        .filter(c -> c.getCardID() != null && c.getCardID() == userCardTypeID)
                        .findFirst()
                        .ifPresent(c -> {
                            model.setAmount(c.getAmount());
                            if (model.getServiceCharge() != null) {
                                model.getServiceCharge().setMoney(c.getMoney());
                            }
                        });
            }

            // 状态判断：当天归还类型需额外判断时间窗口
            if (item.getLeaseDateLimit() == 0) {
                Duration leaseTimeLimitDuration = TimeSpanUtil.parse(item.getLeaseTimeLimit());
                if (leaseTimeLimitDuration != null) {
                    int leaseTimeLimitMinutes = (int) leaseTimeLimitDuration.toMinutes();
                    int leaseTimeLimitNearMinutes = item.getLeaseTimeLimitNear();
                    int currentMinutes = now.getHour() * 60 + now.getMinute();

                    if (currentMinutes >= leaseTimeLimitMinutes) {
                        model.setStatus(LeaseItemModelStatus.OutLeaseTimeLimit.getValue());
                        models.add(model);
                        continue;
                    }

                    if (currentMinutes + leaseTimeLimitNearMinutes >= leaseTimeLimitMinutes) {
                        model.setStatus(LeaseItemModelStatus.NearLeaseTimeLimit.getValue());
                        models.add(model);
                        continue;
                    }
                }
            }

            // 判断库存是否为0
            if (inventory <= 0) {
                model.setStatus(LeaseItemModelStatus.NoInventory.getValue());
                models.add(model);
                continue;
            }

            // 判断是否达到租借限制
            if (count >= item.getLeaseLimit()) {
                model.setStatus(LeaseItemModelStatus.ReachLeaseLimit.getValue());
                models.add(model);
                continue;
            }

            // 正常可租借状态
            model.setStatus(LeaseItemModelStatus.Normal.getValue());
            models.add(model);
        }

        response.setData(models);
        return response;
    }
    

    /**
     * 后端获取租借物品信息
     *
     * @param request 请求参数
     * @return 响应
     */
    public LeaseTotalItemsResponse getLeaseItemList(LeaseItemsRequest request) {
        LeaseTotalItemsResponse response = new LeaseTotalItemsResponse();

        int pageIndex = request.getPageIndex() != null && request.getPageIndex() > 0 ? request.getPageIndex() : 1;
        int pageSize = request.getPageSize() != null && request.getPageSize() > 0 ? request.getPageSize() : 20;

        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and("IsShow").is(true)
                .and("Status").is(LeaseItemStatus.OnShelves.getValue());
        
        List<LeaseItemInfo> items = leaseItemInfoRepository.GetListAsync(criteria, pageIndex, pageSize);
        long totalCount = leaseItemInfoRepository.CountAsync(criteria);

        List<LeaseItemModel> models = new ArrayList<>();
        LocalDateTime now = LocalDateTime.now();
        
        for (LeaseItemInfo item : items) {
            LeaseItemModel model = convertToLeaseItemModel(item);
            
            // 设置 NearTime 字段（分钟转小时字符串）
            if (item.getLeaseTimeLimitNear() > 0) {
                model.setNearTime(String.valueOf((double) item.getLeaseTimeLimitNear() / 60));
            }
            
            models.add(model);
            
            // 当天归还的需额外判断
            if (item.getLeaseDateLimit() == 0) {
                // 判断是否超过租借期限
                Duration leaseTimeLimitDuration = TimeSpanUtil.parse(item.getLeaseTimeLimit());
                if (leaseTimeLimitDuration != null) {
                    LocalTime nowTime = now.toLocalTime();
                    LocalTime leaseTimeLimitTime = LocalTime.ofNanoOfDay(leaseTimeLimitDuration.toNanos());
                    
                    if (nowTime.isAfter(leaseTimeLimitTime) || nowTime.equals(leaseTimeLimitTime)) {
                        model.setStatus(LeaseItemModelStatus.OutLeaseTimeLimit.getValue());
                        continue;
                    }
                    
                    // 判断是否临近租借期限
                    LocalDateTime nearTime = now.plusMinutes(item.getLeaseTimeLimitNear());
                    LocalTime nearTimeTime = nearTime.toLocalTime();
                    if (nearTimeTime.isAfter(leaseTimeLimitTime) || nearTimeTime.equals(leaseTimeLimitTime)) {
                        model.setStatus(LeaseItemModelStatus.NearLeaseTimeLimit.getValue());
                        continue;
                    }
                }
            }
            
            // 判断库存不足
            if (item.getInventory() <= 0) {
                model.setStatus(LeaseItemModelStatus.NoInventory.getValue());
            }
        }

        LeaseTotalItemModel model = new LeaseTotalItemModel();
        model.setTotalCount(totalCount);
        model.setLeaseItems(models);

        response.setData(model);
        return response;
    }


    /**
     * 预约租借
     *
     * @param request 请求参数
     * @param uid     用户ID
     * @return 响应
     */
    public ResponseModel<BookLeaseModel> bookLease(BookLeaseRequest request, long uid) {
        ResponseModel<BookLeaseModel> res = new ResponseModel<>();
        LeaseConfig config = leaseConfigRepository.GetAsync(request.getMallID());

        if (config == null) {
            res.setCode(0);
            res.setMessage("物品租借配置不存在");
            return res;
        }

        try {
            // 会员验证
            GetMallCardRequest cardReq = new GetMallCardRequest();
            cardReq.setMallID(request.getMallID());
            cardReq.setUserID(uid);
            var cardRes = clientUser.getMallCard(cardReq);
            if (cardRes.getCode() != 1) {
                res.setCode(cardRes.getCode());
                res.setMessage(cardRes.getMessage());
                return res;
            }

            // 租借校验卡级
            LeaseItemInfo item = leaseItemInfoRepository.GetAsync(
                    Criteria.where("MallID").is(request.getMallID())
                            .and(DBConsts.ID).is(request.getLID())
            );
            if (item == null) {
                res.setCode(0);
                res.setMessage("租借物品不存在");
                return res;
            }

            if (item.isOpenMemberCardConfig() && item.getMemberCardConfigList() != null) {
                boolean IsForVIP = item.getMemberCardConfigList().stream()
                        .anyMatch(d -> d.getId() == cardRes.getData().getCardTypeID());
                if (!IsForVIP) {
                    res.setCode(0);
                    res.setMessage("会员专享当前卡级不符");
                    return res;
                }
            }

            // 库存扣减及校验
            LeaseItemInfo leaseItem = leaseItemInfoRepository.DecInventory(request.getLID(), request.getCount(), request.getAddressId());
            if (leaseItem == null) {
                res.setCode(0);
                res.setMessage("库存不足");
                return res;
            }

            // 时间校验
            if (leaseItem.getLeaseDateLimit() == LeaseDateLimit.Today.getValue()
                    && leaseItem.getDateLimitType() == LeaseDateLimitType.FixedTimeInterval.getValue()) {
                LocalTime currentTime = LocalTime.now();
                // 检查当前时间加上LeaseTimeLimitNear是否超过了LeaseTimeLimit
                // .NET版本：DateTime.Now.AddMinutes(leaseItem.LeaseTimeLimitNear).TimeOfDay > leaseItem.LeaseTimeLimit
                Duration leaseTimeLimitDuration = TimeSpanUtil.parse(leaseItem.getLeaseTimeLimit());
                if (leaseTimeLimitDuration != null) {
                    int currentMinutes = currentTime.getHour() * 60 + currentTime.getMinute();
                    int leaseLimitMinutes = (int) leaseTimeLimitDuration.toMinutes();
                    if (currentMinutes + leaseItem.getLeaseTimeLimitNear() > leaseLimitMinutes) {
                        // 库存归还
                        leaseItemInfoRepository.IncInventory(request.getLID(), request.getCount(), request.getAddressId());
                        res.setCode(0);
                        res.setMessage("租借到期前" + ((double) leaseItem.getLeaseTimeLimitNear() / 60) + "小时内不再出借");
                        return res;
                    }
                }
            }

            // 记录是否更新租借总数
            boolean IsUpdateBookCount = false;
            if (config.getLeaseCountLimit() > 0) {
                if (request.getCount() > config.getLeaseCountLimit()) {
                    // 库存归还
                    leaseItemInfoRepository.IncInventory(request.getLID(), request.getCount(), request.getAddressId());
                    res.setCode(0);
                    res.setMessage("租借数量已超过单人可租借数" + config.getLeaseCountLimit() + "个");
                    return res;
                }
                BookStatistics bookStatistics = bookStatisticsRepository.UpdateAllBookCount(request.getMallID(), uid, request.getCount(), config.getLeaseCountLimit());
                if (bookStatistics == null) {
                    // 库存归还
                    leaseItemInfoRepository.IncInventory(request.getLID(), request.getCount(), request.getAddressId());
                    res.setCode(0);
                    res.setMessage("已超过单人可租借物品总数：" + leaseItem.getLeaseLimit() + "个");
                    return res;
                }
                IsUpdateBookCount = true;
            }

            // 租借数量限制
            if (leaseItem.getLeaseLimit() > 0) {
                if (request.getCount() > leaseItem.getLeaseLimit()) {
                    // 库存归还
                    leaseItemInfoRepository.IncInventory(request.getLID(), request.getCount(), request.getAddressId());
                    if (IsUpdateBookCount) {
                        bookStatisticsRepository.UpdateAllBookCount(request.getMallID(), uid, -request.getCount());
                    }
                    res.setCode(0);
                    res.setMessage("租借数量已超过单人租借数" + leaseItem.getLeaseLimit() + "个");
                    return res;
                }
                BookStatistics bookStatistics = bookStatisticsRepository.UpdateBookCount(request.getMallID(), request.getLID(), uid, request.getCount(), leaseItem.getLeaseLimit());
                if (bookStatistics == null) {
                    // 库存归还
                    leaseItemInfoRepository.IncInventory(request.getLID(), request.getCount(), request.getAddressId());
                    if (IsUpdateBookCount) {
                        bookStatisticsRepository.UpdateAllBookCount(request.getMallID(), uid, -request.getCount());
                    }
                    res.setCode(0);
                    res.setMessage("已超过单人重复租借数" + leaseItem.getLeaseLimit() + "个");
                    return res;
                }
            }

            // 根据卡级获取对应的押金及使用费信息
            double levelAmount = leaseItem.getAmount();
            if (leaseItem.getCardLevelAmountList() != null && !leaseItem.getCardLevelAmountList().isEmpty()) {
                for (var amountInfo : leaseItem.getCardLevelAmountList()) {
                    if (amountInfo.getCardID() == cardRes.getData().getCardTypeID()) {
                        levelAmount = amountInfo.getMoney();
                    }
                }
            }

            // 根据卡级获取对应的押金及使用费信息
            ServiceCharge levelServiceCharge = null;
            if (leaseItem.getServiceCharge() != null) {
                // 创建新的ServiceCharge对象，避免修改原对象
                levelServiceCharge = new ServiceCharge();
                levelServiceCharge.setMoney(leaseItem.getServiceCharge().getMoney());
                levelServiceCharge.setCardLevelMoneyList(new ArrayList<>());
                
                if (leaseItem.getServiceCharge().getCardLevelMoneyList() != null
                        && !leaseItem.getServiceCharge().getCardLevelMoneyList().isEmpty()) {
                    for (var moneyInfo : leaseItem.getServiceCharge().getCardLevelMoneyList()) {
                        CardLevelMoney newMoneyInfo = new CardLevelMoney();
                        newMoneyInfo.setCardID(moneyInfo.getCardID());
                        newMoneyInfo.setMoney(moneyInfo.getMoney());
                        levelServiceCharge.getCardLevelMoneyList().add(newMoneyInfo);
                    }
                    // 设置当前卡级的金额
                    for (var moneyInfo : levelServiceCharge.getCardLevelMoneyList()) {
                        if (moneyInfo.getCardID() == cardRes.getData().getCardTypeID()) {
                            levelServiceCharge.setMoney(BigDecimal.valueOf(moneyInfo.getMoney()));
                        }
                    }
                }
            }

            // 生成订单号
            long orderNo = autoIncrementedRepository.getNextId(request.getMallID(), "LeaseOrder", "OrderNo");

            // 生成订单
            LeaseOrder leaseOrder = new LeaseOrder();
            leaseOrder.setAmount(levelAmount);
            leaseOrder.setCardNo(cardRes.getData().getCardNo());
            leaseOrder.setCreateTime(LocalDateTime.now());
            leaseOrder.setLid(request.getLID());
            leaseOrder.setlName(leaseItem.getName());
            leaseOrder.setMallId(request.getMallID());
            leaseOrder.setMobile(cardRes.getData().getMobile());
            leaseOrder.setNum(request.getCount());
            leaseOrder.setOrderNo("ZJ" + orderNo);
            leaseOrder.setUid(uid);
            leaseOrder.setReservationTime(LocalDateTime.now());
            leaseOrder.setLeaseTimeLimit(leaseItem.getLeaseTimeLimit());
            leaseOrder.setLeaseTimeLimitNear(leaseItem.getLeaseTimeLimitNear());
            leaseOrder.setDateLimitType(leaseItem.getDateLimitType());
            leaseOrder.setUpdateTime(LocalDateTime.now());
            leaseOrder.setOpenBonusExchange(leaseItem.isOpenBonusExchange());
            leaseOrder.setServiceCharge(levelServiceCharge);
            leaseOrder.setOverTimeMoney(leaseItem.getOverTimeMoney() != null ? leaseItem.getOverTimeMoney().doubleValue() : 0);

            // 获取领取地址
            StockAddress receivekAddress = null;
            if (leaseItem.getStockAddressList() != null && !leaseItem.getStockAddressList().isEmpty()) {
                receivekAddress = leaseItem.getStockAddressList().stream()
                        .filter(d -> d.getAddressId().equals(request.getAddressId()))
                        .findFirst()
                        .orElse(null);
            }
            leaseOrder.setReceivekAddress(receivekAddress);

            // 设置订单状态
            if (leaseOrder.getAmount() == 0 && !config.isOnlyReservation()) {
                leaseOrder.setStatus(LeaseOrderStatus.Reservation.getValue());
            } else {
                leaseOrder.setStatus(config.isOnlyReservation() ? LeaseOrderStatus.Reservation.getValue() : LeaseOrderStatus.WaitPay.getValue());
            }

            // 计算限制归还时间
            java.time.Duration leaseTimeLimitDuration = TimeSpanUtil.parse(leaseOrder.getLeaseTimeLimit());
            if (config.isOnlyReservation()) {
                if (leaseItem.getDateLimitType() == LeaseDateLimitType.FixedTimeInterval.getValue()) {
                    if (leaseTimeLimitDuration != null) {
                        leaseOrder.setRemandLimitTime(leaseOrder.getReservationTime().toLocalDate().atStartOfDay()
                                .plusSeconds(leaseTimeLimitDuration.getSeconds()));
                    }
                } else if (leaseItem.getDateLimitType() == LeaseDateLimitType.EffectiveTime.getValue()) {
                    if (leaseTimeLimitDuration != null) {
                        leaseOrder.setRemandLimitTime(leaseOrder.getReservationTime()
                                .plusSeconds(leaseTimeLimitDuration.getSeconds()));
                    }
                }
            }

            leaseOrder = leaseOrderRepository.InsertAsync(leaseOrder);

            // 创建初始日志
            List<LeaseOrderRecordLog> logs = new ArrayList<>();
            logs.add(new LeaseOrderRecordLog(
                    "业务系统 ---> 用户预约成功，成功创建物品租借订单",
                    LocalDateTime.now(),
                    cardRes.getData().getUserName(),
                    uid
            ));
            leaseOrder.setLogs(logs);

            // 创建支付订单
            if (!config.isOnlyReservation() && leaseOrder.getAmount() != 0) {
                PayOrderRequest payOrder = new PayOrderRequest();
                payOrder.setOrderNo(leaseOrder.getOrderNo());
                payOrder.setAmount(java.math.BigDecimal.valueOf(leaseOrder.getAmount()));
                payOrder.setMallId(request.getMallID());
                payOrder.setOrderDes("物品租借-" + leaseItem.getName());
                payOrder.setUserId(uid);
                payOrder.setExpireMintues(20);
                payOrder.setPayTarget(11);
                payOrder.setReturnUrl(request.getCallbackUrl() + leaseOrder.getOrderNo());
                payOrder.setCreateTime(LocalDateTime.now());
                payOrder.setExtendStr("{\"物品\":\"" + leaseItem.getName() + "\",\"数量\":\"" + leaseOrder.getNum() + "\",\"押金\":\"" + leaseOrder.getAmount() + "\"}");

                var createPayOrder = clientPay.createOrder(payOrder);
                if (createPayOrder.getCode() != 1) {
                    logs.add(new LeaseOrderRecordLog(
                            "业务系统 ---> 创建支付中心支付单失败，" + createPayOrder.getMessage() + ",订单状态变更为:订单关闭",
                            LocalDateTime.now(),
                            cardRes.getData().getUserName(),
                            uid
                    ));
                    leaseOrder.setStatus(LeaseOrderStatus.Close.getValue());
                    revertStock(config, leaseOrder, request.getAddressId());
                    leaseOrder.setLogs(logs);

                    res.setCode(createPayOrder.getCode());
                    res.setMessage(createPayOrder.getMessage());
                    return res;
                } else {
                    logs.add(new LeaseOrderRecordLog(
                            "业务系统 ---> 创建支付订单成功，订单状态变更为:待支付",
                            LocalDateTime.now(),
                            cardRes.getData().getUserName(),
                            uid
                    ));
                    leaseOrder.setPayOrderId(createPayOrder.getData().PayOrderId);
                    leaseOrder.setStatus(LeaseOrderStatus.WaitPay.getValue());
                }
            }

            // 更新订单
            Criteria criteria = Criteria.where(DBConsts.ID).is(leaseOrder.getId());
            Update update = new Update()
                    .set("PayOrderID", leaseOrder.getPayOrderId())
                    .set("Status", leaseOrder.getStatus())
                    .set("Logs", logs);
            LeaseOrder dbLeaseOrder = leaseOrderRepository.FindOneAndUpdateAsync(criteria, update);

            BookLeaseModel model = new BookLeaseModel();
            model.setOrderID(leaseOrder.getId());
            model.setPayOrderID(leaseOrder.getPayOrderId());
            model.setAddress((leaseOrder.getReceivekAddress() != null && leaseOrder.getReceivekAddress().getAddress() != null && !leaseOrder.getReceivekAddress().getAddress().isEmpty())
                    ? leaseOrder.getReceivekAddress().getAddress() : config.getAddress());
            model.setOrderNo(leaseOrder.getOrderNo());

            if (config.isOnlyReservation() || leaseOrder.getAmount() == 0) {
                // 预约成功，发消息
                sendMessage(config, dbLeaseOrder, LeaseRemindType.WaitLend);
            }

            res.setData(model);
            return res;
        } catch (Exception e) {
            logger.error("预约租借失败", e);
            res.setCode(0);
            res.setMessage("预约租借失败: " + e.getMessage());
            return res;
        }
    }


    /**
     * 支付使用费
     *
     * @param request 请求参数
     * @param uid     用户ID
     * @return 响应
     */
    public ResponseModel<BookLeaseModel> payUseFee(PayUseFeeRequest request, long uid) {
        ResponseModel<BookLeaseModel> res = new ResponseModel<>();

        if (request.getOrderNo() == null || request.getOrderNo().isEmpty()
                || request.getAddressId() == null || request.getAddressId().isEmpty()
                || request.getLID() == null || request.getLID() <= 0) {
            res.setCode(-2);
            res.setMessage("参数异常");
            return res;
        }

        LeaseOrder leaseOrder = leaseOrderRepository.GetAsync(
                Criteria.where("OrderNo").is(request.getOrderNo())
        );

        if (leaseOrder == null) {
            res.setCode(0);
            res.setMessage("物品租借订单不存在");
            return res;
        }

        LeaseConfig config = leaseConfigRepository.GetAsync(request.getMallID());
        if (config == null) {
            res.setCode(0);
            res.setMessage("物品租借配置不存在");
            return res;
        }

        try {
            // 会员验证
            GetMallCardRequest cardReq = new GetMallCardRequest();
            cardReq.setMallID(request.getMallID());
            cardReq.setUserID(uid);
            var cardRes = clientUser.getMallCard(cardReq);
            if (cardRes.getCode() != 1) {
                res.setCode(cardRes.getCode());
                res.setMessage(cardRes.getMessage());
                return res;
            }

            // 归库
            StockAddress addressInfo = config.getAddressList() != null ?
                    config.getAddressList().stream()
                            .filter(d -> d.getAddressId().equals(request.getAddressId()))
                            .findFirst()
                            .orElse(null) : null;

            LeaseItemInfo leaseItem = leaseItemInfoRepository.GetAsync(
                    Criteria.where("_id").is(request.getLID())
            );
            if (leaseItem == null) {
                res.setCode(0);
                res.setMessage("归库失败");
                return res;
            }

            if (leaseItem.getStockAddressList() != null && !leaseItem.getStockAddressList().isEmpty()) {
                addressInfo = leaseItem.getStockAddressList().stream()
                        .filter(d -> d.getAddressId().equals(request.getAddressId()))
                        .findFirst()
                        .orElse(addressInfo);
            }

            if (addressInfo == null) {
                res.setCode(0);
                res.setMessage("归还点异常，归库失败");
                return res;
            }

            // 验证该笔订单是否有支付中订单
            if (leaseOrder.getUfPayOrderId() != null && !leaseOrder.getUfPayOrderId().isEmpty()
                    && leaseOrder.getUfAmount() > 0) {
                OrderQueryRequest ufOrderReq = new OrderQueryRequest(
                        leaseOrder.getMallId(),
                        leaseOrder.getUfOrderNo()
                );
                var ufOrderResult =
                        clientPay.orderStateQuery(ufOrderReq);

                if (ufOrderResult.getCode() == 1 && ufOrderResult.getData() != null
                        && (ufOrderResult.getData().PayOrderState == 2  // Paying
                        || ufOrderResult.getData().PayOrderState == 1)) {  // Waiting
                    BookLeaseModel model = new BookLeaseModel();
                    model.setOrderID(leaseOrder.getId());
                    model.setPayOrderID(leaseOrder.getUfPayOrderId());
                    model.setAddress(addressInfo.getAddress());
                    model.setOrderNo(leaseOrder.getUfOrderNo());
                    model.setPaySuccess(leaseOrder.getUfAmount() == 0 ? 1 : 0);
                    res.setData(model);
                    res.setMessage("该笔订单已有未完成支付");
                    return res;
                }

                if (ufOrderResult.getCode() == 1 && ufOrderResult.getData() != null
                        && ufOrderResult.getData().PayOrderState == 3) {  // Closed
                    leaseOrder.setUfOrderNo(leaseOrder.getUfOrderNo() + create4Code());
                }
            }

            String ufOrderNo = "ZJU" + request.getOrderNo().substring(2) + create4Code();
            if (leaseOrder.getUfPayOrderId() != null && !leaseOrder.getUfPayOrderId().isEmpty()
                    && leaseOrder.getUfAmount() > 0) {
                ufOrderNo = leaseOrder.getUfOrderNo();
            }

            double bonus2Money = 0;
            if (leaseItem.isOpenBonusExchange() && config.getBonusExchange() > 0
                    && request.getUseBonus() != null && request.getUseBonus() > 0) {
                bonus2Money = request.getUseBonus() / config.getBonusExchange();

                BonusPostRequest bonusReq = new BonusPostRequest();
                bonusReq.setUserID(uid);
                bonusReq.setMallID(request.getMallID());
                bonusReq.setRefID(ufOrderNo);
                bonusReq.setBonusAction(1035);
                bonusReq.setBonus(-request.getUseBonus());
                bonusReq.setBonusTime(LocalDateTime.now());
                bonusReq.setCost(bonus2Money);
                bonusReq.setReason("租借积分抵扣");

                var bonusResult = clientUser.ModifyVipBonus(bonusReq);
                if (bonusResult.getCode() != 1 && bonusResult.getCode() != 3) {
                    res.setCode(bonusResult.getCode());
                    res.setMessage(bonusResult.getMessage());
                    return res;
                }
            }

            // 创建使用费订单
            leaseOrder.setRemandAddress(addressInfo);
            double useMoney = request.getUseMoney() != null ? request.getUseMoney() : 0;
            double overMoney = request.getOverMoney() != null ? request.getOverMoney() : 0;
            leaseOrder.setUfAmount(Math.round(useMoney + overMoney - bonus2Money));
            leaseOrder.setCardNo(cardRes.getData().getCardNo());
            leaseOrder.setUfOrderNo(ufOrderNo);
            leaseOrder.setUfStatus(leaseOrder.getUfAmount() <= 0 ? LeaseOrderStatus.Success.getValue() : LeaseOrderStatus.WaitPay.getValue());
            leaseOrder.setOpenBonusExchange(leaseItem.isOpenBonusExchange());
            leaseOrder.setBonusExchange(config.getBonusExchange());
            leaseOrder.setUfUseBonus(request.getUseBonus() != null ? request.getUseBonus() : 0);

            List<LeaseOrderRecordLog> logs = leaseOrder.getLogs() != null ? leaseOrder.getLogs() : new ArrayList<>();
            LeaseOrderRecordLog log = new LeaseOrderRecordLog();
            log.setOperation("业务系统 ---> 使用费订单创建成功");
            log.setUpdateTime(LocalDateTime.now());
            log.setUpdator(cardRes.getData().getUserName());
            log.setUpdatorId(uid);
            logs.add(log);
            leaseOrder.setLogs(logs);

            // 创建支付订单
            if (leaseOrder.getUfAmount() > 0) {
                PayOrderRequest payOrder = new PayOrderRequest();
                payOrder.setOrderNo(leaseOrder.getUfOrderNo());
                payOrder.setAmount(java.math.BigDecimal.valueOf(leaseOrder.getUfAmount()));
                payOrder.setMallId(request.getMallID());
                payOrder.setOrderDes("物品租借-" + leaseItem.getName());
                payOrder.setUserId(uid);
                payOrder.setExpireMintues(20);
                payOrder.setPayTarget(23);
                payOrder.setReturnUrl(request.getCallbackUrl() + leaseOrder.getUfOrderNo());
                payOrder.setCreateTime(LocalDateTime.now());
                payOrder.setExtendStr("{\"物品\":\"" + leaseItem.getName() + "\",\"数量\":\"" + leaseOrder.getNum() + "\",\"使用费\":\"" + leaseOrder.getUfAmount() + "\"}");

                var createPayOrder = clientPay.createOrder(payOrder);
                if (createPayOrder.getCode() != 1) {
                    // 添加第一条日志：创建支付单失败
                    leaseOrder.getLogs().add(new LeaseOrderRecordLog(
                            "业务系统 ---> 创建使用费支付单失败，" + createPayOrder.getMessage() + ",订单状态变更为:订单关闭",
                            LocalDateTime.now(),
                            cardRes.getData().getUserName(),
                            uid
                    ));
                    leaseOrder.setUfStatus(LeaseOrderStatus.Close.getValue());

                    // 退 - 抵扣积分
                    if (leaseOrder.isOpenBonusExchange() && leaseOrder.getUfUseBonus() != null && leaseOrder.getUfUseBonus() > 0) {
                        // 添加第二条日志：退还抵扣积分
                        leaseOrder.getLogs().add(new LeaseOrderRecordLog(
                                "业务系统 ---> 创建使用费支付单失败，退还抵扣积分",
                                LocalDateTime.now(),
                                cardRes.getData().getUserName(),
                                uid
                        ));
                        
                        try {
                            ModifyVipBonusRevokeRequest bonusRevokeReq = new ModifyVipBonusRevokeRequest();
                            bonusRevokeReq.setUserID(uid);
                            bonusRevokeReq.setMallID(request.getMallID());
                            bonusRevokeReq.setRefID(leaseOrder.getUfOrderNo());
                            bonusRevokeReq.setBonusAction(1035); // BonusAction.GoodsLease_Redu
                            bonusRevokeReq.setBonus(leaseOrder.getUfUseBonus());
                            bonusRevokeReq.setRollBackRefID(leaseOrder.getUfOrderNo() + "_Revoke");

                            var bonusRevokeResult = clientUser.ModifyVipBonusRevoke(bonusRevokeReq);
                            if (bonusRevokeResult.getCode() == 1) {
                                // 添加第三条日志：积分回滚成功
                                leaseOrder.getLogs().add(new LeaseOrderRecordLog(
                                        "业务系统 ---> 创建使用费支付单失败，已抵扣积分回滚成功",
                                        LocalDateTime.now(),
                                        cardRes.getData().getUserName(),
                                        uid
                                ));
                            } else {
                                // 添加第三条日志：积分回滚失败
                                leaseOrder.getLogs().add(new LeaseOrderRecordLog(
                                        "业务系统 ---> 创建使用费支付单失败，积分回滚失败",
                                        LocalDateTime.now(),
                                        cardRes.getData().getUserName(),
                                        uid
                                ));
                            }
                        } catch (Exception e) {
                            logger.error("创建使用费支付单失败，积分回滚异常", e);
                            // 添加第三条日志：积分回滚异常
                            leaseOrder.getLogs().add(new LeaseOrderRecordLog(
                                    "业务系统 ---> 创建使用费支付单失败，积分回滚异常",
                                    LocalDateTime.now(),
                                    cardRes.getData().getUserName(),
                                    uid
                            ));
                        }
                    }

                    res.setCode(createPayOrder.getCode());
                    res.setMessage(createPayOrder.getMessage());
                } else {
                    leaseOrder.getLogs().add(new LeaseOrderRecordLog(
                            "业务系统 ---> 创建使用费支付订单成功，订单状态变更为:待支付",
                            LocalDateTime.now(),
                            cardRes.getData().getUserName(),
                            uid
                    ));
                    leaseOrder.setUfPayOrderId(createPayOrder.getData().PayOrderId);
                    leaseOrder.setUfStatus(LeaseOrderStatus.WaitPay.getValue());
                    leaseOrder.setUfCreateTime(LocalDateTime.now());
                }
            }

            // UFAmount <= 0 时恢复库存并归还物品
            if (leaseOrder.getUfAmount() <= 0) {
                leaseOrder.setStatus(LeaseOrderStatus.Success.getValue());
                revertStock(config, leaseOrder, addressInfo.getAddressId());
            }

            // 使用 FindOneAndUpdateAsync 进行字段级更新，对应 C# 的 FindOneAndUpdateAsync
            Criteria criteria = Criteria.where(DBConsts.ID).is(leaseOrder.getId());
            Update update = new Update()
                    .set("UFPayOrderID", leaseOrder.getUfPayOrderId())
                    .set("UFOrderNo", leaseOrder.getUfOrderNo())
                    .set("UFAmount", leaseOrder.getUfAmount())
                    .set("UFStatus", leaseOrder.getUfStatus())
                    .set("UFUseBonus", leaseOrder.getUfUseBonus())
                    .set("BonusExchange", leaseOrder.getBonusExchange())
                    .set("IsOpenBonusExchange", leaseOrder.isOpenBonusExchange())
                    .set("UFCreateTime", leaseOrder.getUfCreateTime())
                    .set("RemandAddress", leaseOrder.getRemandAddress())
                    .set("Status", leaseOrder.getStatus())
                    .set("Logs", leaseOrder.getLogs());
            leaseOrderRepository.FindOneAndUpdateAsync(criteria, update);

            BookLeaseModel model = new BookLeaseModel();
            model.setOrderID(leaseOrder.getId());
            model.setPayOrderID(leaseOrder.getUfPayOrderId());
            model.setAddress(addressInfo.getAddress());
            model.setOrderNo(leaseOrder.getUfOrderNo());
            model.setPaySuccess(leaseOrder.getUfAmount() <= 0 ? 1 : 0);

            res.setData(model);

            // UFAmount <= 0 时调用归还物品
            if (leaseOrder.getUfAmount() <= 0) {
                remandItem(leaseOrder);
            }
            return res;
        } catch (Exception e) {
            logger.error("支付使用费失败", e);
            res.setCode(0);
            res.setMessage("支付使用费失败: " + e.getMessage());
            return res;
        }
    }


    /**
     * 获取支付租借物品信息
     *
     * @param request 请求参数
     * @param uid     用户ID
     * @return 响应
     */
    public PayLeaseItemInfoResponse getPayLeaseItemInfo(GetPayLeaseInfoRequest request, long uid) {
        PayLeaseItemInfoResponse response = new PayLeaseItemInfoResponse();

        LeaseOrder orderInfo = leaseOrderRepository.GetAsync(
                Criteria.where("OrderNo").is(request.getOrderNo())
        );

        if (orderInfo == null) {
            response.setCode(-2);
            response.setMessage("当前订单状态异常");
            return response;
        }

        if (orderInfo.getStatus() != LeaseOrderStatus.WaitRemand.getValue()
                && orderInfo.getStatus() != LeaseOrderStatus.TimeOutWaitRemand.getValue()
                && orderInfo.getStatus() != LeaseOrderStatus.WaitUFPay.getValue()) {
            response.setCode(-2);
            response.setMessage("当前订单状态异常");
            return response;
        }

        // 验证该笔订单是否有支付中订单
        if (orderInfo.getUfOrderNo() != null && !orderInfo.getUfOrderNo().isEmpty()
                && orderInfo.getUfAmount() > 0 && orderInfo.getUfStatus() == LeaseOrderStatus.WaitPay.getValue()) {
            try {
                OrderQueryRequest ufOrderReq = new OrderQueryRequest(
                        orderInfo.getMallId(),
                        orderInfo.getUfOrderNo()
                );
                var ufOrderResult = clientPay.orderStateQuery(ufOrderReq);

                if (ufOrderResult.getCode() == 1 && ufOrderResult.getData() != null
                        && (ufOrderResult.getData().PayOrderState == 2  // Paying
                        || ufOrderResult.getData().PayOrderState == 1)) {  // Watting
                    PayLeaseItemInfoModel model = new PayLeaseItemInfoModel();
                    model.setUFStatus(LeaseOrderStatus.WaitPay.getValue());
                    model.setPayOrderID(orderInfo.getUfPayOrderId());
                    response.setCode(1);
                    response.setData(model);
                    response.setMessage("当前订单有未完成支付单");
                    return response;
                }
            } catch (Exception e) {
                logger.error("查询使用费支付单状态失败", e);
            }
        }

        LeaseItemInfo leaseItemInfo = leaseItemInfoRepository.GetAsync(
                Criteria.where(DBConsts.ID).is(orderInfo.getLid())
        );
        LeaseConfig globalConfig = leaseConfigRepository.GetAsync(request.getMallID());

        BonusCModel userBonus = null;
        try {
            BonusGetRequest bonusReq = new BonusGetRequest();
            bonusReq.setMallID(request.getMallID());
            bonusReq.setUserID(uid);
            var bonusRes = clientUser.GetBonus(bonusReq);
            if (bonusRes.getCode() == 1 && bonusRes.getData() != null) {
                userBonus = bonusRes.getData();
            }
        } catch (Exception e) {
            logger.error("查询用户积分失败", e);
        }

        PayLeaseItemInfoModel model = new PayLeaseItemInfoModel();

        if (userBonus != null) {
            model.setTotleBonus(userBonus.getTotleBonus());
        }

        // 转换 ServiceCharge
//        ServiceChargeModel serviceCharge = null;
//        if (orderInfo.getServiceCharge() != null) {
//            serviceCharge = new ServiceChargeModel();
//            serviceCharge.setServiceType(orderInfo.getServiceCharge().getServiceType());
//            serviceCharge.setMoney(orderInfo.getServiceCharge().getMoney().doubleValue());
//            if (orderInfo.getServiceCharge().getCardLevelMoneyList() != null) {
//                List<CardLevelMoneyModel> cardLevelMoneyList = new ArrayList<>();
//                for (var cardMoney : orderInfo.getServiceCharge().getCardLevelMoneyList()) {
//                    CardLevelMoneyModel money =
//                            new CardLevelMoneyModel();
//                    money.setCardID(cardMoney.getCardID());
//                    money.setMoney(cardMoney.getMoney());
//                    cardLevelMoneyList.add(money);
//                }
//                serviceCharge.setCardLevelMoneyList(cardLevelMoneyList);
//            }
//        }
        model.setServiceCharge(ModelConverterUtil.toVo(orderInfo.getServiceCharge(), ServiceChargeModel.class));

        model.setBonusExchange(globalConfig.getBonusExchange());
        model.setLID(leaseItemInfo.getId());
        model.setUseEndTime(LocalDateTime.now().format(DATE_FORMATTER));
        model.setUseStartTime(orderInfo.getLeaseTime() != null ? orderInfo.getLeaseTime().format(DATE_FORMATTER) : null);
        double useHours = orderInfo.getLeaseTime() != null ? Duration.between(orderInfo.getLeaseTime(), LocalDateTime.now()).toMinutes() / 60.0 : 0;
        model.setUseTime(Math.round(useHours * 100.0) / 100.0);
        model.setOpenBonusExchange(leaseItemInfo.isOpenBonusExchange());
        model.setAmount(orderInfo.getAmount());
        model.setNum(orderInfo.getNum());
        model.setStatus(orderInfo.getStatus());
        model.setLName(leaseItemInfo.getName());
        model.setLImage(leaseItemInfo.getImage());
        model.setOrderNo(orderInfo.getOrderNo());
        model.setReceivekAddress(ModelConverterUtil.toVo(orderInfo.getReceivekAddress(), StockAddressModel.class));
        model.setRemandLimitTime(formatDateTime(orderInfo.getRemandLimitTime()));
        model.setItemRemark(leaseItemInfo.getItemRemark());

        LocalDateTime remandLimitTime = null;
        java.time.Duration leaseItemTimeLimit = TimeSpanUtil.parse(leaseItemInfo.getLeaseTimeLimit());
        if (leaseItemInfo.getDateLimitType() == LeaseDateLimitType.FixedTimeInterval.getValue()) {
            if (leaseItemTimeLimit != null) {
                remandLimitTime = orderInfo.getLeaseTime().toLocalDate().atStartOfDay()
                        .plusSeconds(leaseItemTimeLimit.getSeconds());
            }
        } else if (leaseItemInfo.getDateLimitType() == LeaseDateLimitType.EffectiveTime.getValue()) {
            if (leaseItemTimeLimit != null) {
                remandLimitTime = orderInfo.getLeaseTime()
                        .plusSeconds(leaseItemTimeLimit.getSeconds());
            }
        }
        if (remandLimitTime != null) {
            model.setRemandLimitTime(remandLimitTime.format(DATE_FORMATTER));
        }

        model.setLeaseTime(formatDateTime(orderInfo.getLeaseTime()));
        model.setCreateTime(formatDateTime(orderInfo.getCreateTime()));
        model.setPayTime(formatDateTime(orderInfo.getPayTime()));

        // 计算使用费
        model.setUseMoney(0D);
        if (model.getServiceCharge() != null && model.getServiceCharge().getServiceType() == 1) { // Time
            if (orderInfo.getLeaseTime() != null) {
                double usetime = Duration.between(orderInfo.getLeaseTime(), LocalDateTime.now()).toMinutes() / 30.0;
                double scMoneyVal = model.getServiceCharge().getMoney() != null ? model.getServiceCharge().getMoney() : 0;
                double useMoney = Math.round(usetime * scMoneyVal * 100.0) / 100.0;
                model.setUseMoney(useMoney);
            }
        } else {
            if (model.getServiceCharge() != null && model.getServiceCharge().getMoney() != null) {
                double useMoney = Math.round(model.getServiceCharge().getMoney() * 100.0) / 100.0;
                model.setUseMoney(useMoney);
            }
        }

        // 判断超时
        model.setOverMoney(0D);
        if (model.getRemandLimitTime() != null && model.getUseEndTime() != null) {
            LocalDateTime useEndTime = parseDateTime(model.getUseEndTime());
            LocalDateTime modelRemandLimitTime = parseDateTime(model.getRemandLimitTime());
            if (useEndTime != null && useEndTime.isAfter(modelRemandLimitTime)) {
                double b = Duration.between(modelRemandLimitTime, useEndTime).toMinutes() / 30.0;
                double overTime;
                if (b <= 1.0) {
                    overTime = Math.floor(b);
                } else {
                    overTime = Math.ceil(b);
                }
                model.setOverTime(overTime);
                double overMoney = Math.round(overTime * (leaseItemInfo.getOverTimeMoney() != null ? leaseItemInfo.getOverTimeMoney().doubleValue() : 0) * 100.0) / 100.0;
                model.setOverMoney(overMoney);
                double overTimeHours = Duration.between(modelRemandLimitTime, useEndTime).toMinutes() / 60.0;
                model.setOverTime(Math.round(overTimeHours * 100.0) / 100.0);
            }
        }
        model.setOverTimeMoney(leaseItemInfo.getOverTimeMoney() != null ? leaseItemInfo.getOverTimeMoney().doubleValue() : 0);//增加 超时费单价

        // 计算积分抵扣
        double totalMoney = model.getUseMoney() + (model.getOverMoney() != null ? model.getOverMoney() : 0);
        if (model.getBonusExchange() != null && model.getBonusExchange() > 0 && leaseItemInfo.isOpenBonusExchange()) {
            if (totalMoney * model.getBonusExchange() > model.getTotleBonus()) {
                double availableBonus = Math.floor(model.getTotleBonus() / model.getBonusExchange()) * model.getBonusExchange();
                model.setAvailableBonus(availableBonus);
            } else {
                double availableBonus = Math.floor(totalMoney * model.getBonusExchange());
                model.setAvailableBonus(availableBonus);
            }

            // 计算实际使用积分和金额
            if (totalMoney * model.getBonusExchange() > model.getTotleBonus()) {
                double totalUseBonus = Math.floor(model.getTotleBonus() / model.getBonusExchange()) * model.getBonusExchange();
                model.setTotalUseBonus(totalUseBonus);
                double totalUseMoney = totalMoney - (totalUseBonus / model.getBonusExchange());
                model.setTotalUseMoney(totalUseMoney);
            } else {
                double totalUseBonus = Math.floor(totalMoney * model.getBonusExchange());
                model.setTotalUseBonus(totalUseBonus);
                model.setTotalUseMoney(0.0);
            }
        }

        model.setTotalMoney(totalMoney);
        response.setData(model);
        return response;
    }


    /**
     * 获取租借列表页配置
     * 对应 C# 代码：GetLeaseItemsConfig
     *
     * @param request 请求参数
     * @param uid     用户ID
     * @return 响应
     */
    public LeaseItemsConfigResponse getLeaseItemsConfig(LeaseItemsConfigRequest request, long uid) {
        LeaseItemsConfigModel model = new LeaseItemsConfigModel();
        
        LeaseConfig config = leaseConfigRepository.GetAsync(request.getMallID());
        if (config == null) {
            model.setLeaseCountLimit(0);
            model.setOnlyReservation(true);
        } else {
            model.setLeaseCountLimit(config.getLeaseCountLimit());
            model.setOnlyReservation(config.isOnlyReservation());
        }
        
        model.setBookStatisticsCount(bookStatisticsRepository.GetAllBookCount(request.getMallID(), uid));
        
        LeaseItemsConfigResponse response = new LeaseItemsConfigResponse();
        response.setData(model);
        return response;
    }


    /**
     * 查询订单列表
     * 对应 C# 代码：GetLeaseOrders
     *
     * @param request 请求参数
     * @param uid     用户ID
     * @return 响应
     */
    public LeaseOrdersResponse getLeaseOrders(LeaseOrdersRequest request, long uid) {
        // 构建查询条件
        Criteria filter = Criteria.where("MallID").is(request.getMallID()).and("UID").is(uid);
        
        if (request.getStatus() != null) {
            switch (request.getStatus()) {
                case 7:// LeaseOrderStatus.WaitLend:
                    filter = filter.andOperator(
                        Criteria.where("Status").in(
                            LeaseOrderStatus.WaitLend.getValue(),
                            LeaseOrderStatus.Reservation.getValue()
                        )
                    );
                    break;
                case 8:// LeaseOrderStatus.WaitRemand:
                    filter = filter.andOperator(
                        Criteria.where("Status").in(
                            LeaseOrderStatus.WaitRemand.getValue(),
                            LeaseOrderStatus.TimeOutWaitRemand.getValue(),
                            LeaseOrderStatus.WaitUFPay.getValue()
                        )
                    );
                    break;
                default:
                    filter = filter.and("Status").is(request.getStatus());
                    break;
            }
        }

        // 查询租借配置
        LeaseConfig config = leaseConfigRepository.GetAsync(request.getMallID());
        
        // 查询匹配的订单（按更新时间降序）
        int pageIndex = request.getPageIndex() != null && request.getPageIndex() > 0 ? request.getPageIndex() : 1;
        int pageSize = request.getPageSize() != null && request.getPageSize() > 0 ? request.getPageSize() : 10;
        
        List<LeaseOrder> orders = leaseOrderRepository.GetListAsync(filter, pageIndex, pageSize);
        if (orders == null || orders.isEmpty()) {
            LeaseOrdersResponse response = new LeaseOrdersResponse();
            response.setData(new ArrayList<>());
            return response;
        }
        
        // 查询订单集合包含的所有商品
        List<Long> lidList = new ArrayList<>();
        for (LeaseOrder order : orders) {
            lidList.add(order.getLid());
        }
        
        List<LeaseItemInfo> items = leaseItemInfoRepository.GetListAsync(
            Criteria.where("_id").in(lidList)
        );
        
        if (items == null || items.isEmpty()) {
            LeaseOrdersResponse response = new LeaseOrdersResponse();
            response.setData(new ArrayList<>());
            return response;
        }
        
        // 构建商品字典
        Map<Long, LeaseItemInfo> itemDic = new HashMap<>();
        for (LeaseItemInfo item : items) {
            itemDic.put(item.getId(), item);
        }
        
        List<LeaseOrdersModel> leaseOrders = new ArrayList<>();

        // 处理订单的各节点时间
        for (LeaseOrder orderInfo : orders) {
            LeaseOrdersModel _order = convertToLeaseOrdersModel(orderInfo);
            LeaseItemInfo leaseItemInfo = itemDic.get(_order.getLID());
            
            _order.setOverdueInfo(config.getOverdueInfo());
            _order.setLImage(leaseItemInfo.getImage());
            
            switch (orderInfo.getStatus()) {
                case 6:// Reservation:
                    // 预约状态：租借时间 = 创建时间 + 配置的交付截止时间
                    LocalDateTime createTime = orderInfo.getCreateTime();
                    if (createTime != null) {
                        _order.setLeaseTime(formatDateTime(createTime.plusMinutes((long)(config.getDeliveryDeadline() * 60))));
                    }
                    break;
                    
                case 7:// WaitLend:
                    // 待出借状态
                    if (orderInfo.getPayTime() != null) {
                        // 如果有支付时间，租借时间 = 创建时间 + 配置的交付截止时间
                        _order.setLeaseTime(formatDateTime(
                            orderInfo.getCreateTime().plusMinutes((long)(config.getDeliveryDeadline() * 60))
                        ));
                        // 然后租借时间 = 支付时间 + 配置的交付截止时间（覆盖上面的值）
                        _order.setLeaseTime(formatDateTime(
                            orderInfo.getPayTime().plusMinutes((long)(config.getDeliveryDeadline() * 60))
                        ));
                    }
                    break;
                    
                case 1:// Success:
                    // 已完成状态
                    if (orderInfo.getRemandTime() != null && orderInfo.getLeaseTime() != null) {
                        // 计算使用时长（小时）
                        double totalHours = Duration.between(
                            orderInfo.getLeaseTime(),
                            orderInfo.getRemandTime()
                        ).toMinutes() / 60.0;
                        _order.setUseTime(Math.round(totalHours * 100.0) / 100.0);
                        
                        if (orderInfo.getServiceCharge() != null) {
                            // ServiceType: 0=按次, 1=按时长
                            if (orderInfo.getServiceCharge().getServiceType() == 1) {
                                // 按时长计费：每30分钟计费一次
                                double useTimeInMinutes = Duration.between(
                                    orderInfo.getLeaseTime(),
                                    orderInfo.getRemandTime()
                                ).toMinutes() / 30.0;
                                double scMoney = orderInfo.getServiceCharge().getMoney() != null ? orderInfo.getServiceCharge().getMoney().doubleValue() : 0;
                                double useMoney = Math.round(useTimeInMinutes * scMoney * 100.0) / 100.0;
                                _order.setUseMoney(useMoney);
                            } else {
                                // 固定费用
                                double scMoney = orderInfo.getServiceCharge().getMoney() != null ? orderInfo.getServiceCharge().getMoney().doubleValue() : 0;
                                _order.setUseMoney(Math.round(scMoney * 100.0) / 100.0);
                            }
                        }
                        
                        // 判断超时
                        if (orderInfo.getRemandLimitTime() != null
                            && orderInfo.getRemandTime().isAfter(orderInfo.getRemandLimitTime())) {
                            
                            // 计算超时时间段（每30分钟一个单位）
                            double overTimeMinutes = Duration.between(
                                orderInfo.getRemandLimitTime(),
                                orderInfo.getRemandTime()
                            ).toMinutes() / 30.0;
                            
                            if (overTimeMinutes <= 1.0) {
                                _order.setOverTime(Math.floor(overTimeMinutes));
                            } else {
                                _order.setOverTime(Math.ceil(overTimeMinutes));
                            }
                            
                            double otMoney1 = leaseItemInfo.getOverTimeMoney() != null ? leaseItemInfo.getOverTimeMoney().doubleValue() : 0;
                            _order.setOverMoney(Math.round(_order.getOverTime() * otMoney1 * 100.0) / 100.0);
                            
                            // 超时时长（小时）
                            double overTimeHours = Duration.between(
                                orderInfo.getRemandLimitTime(),
                                orderInfo.getRemandTime()
                            ).toMinutes() / 60.0;
                            _order.setOverTime(Math.round(overTimeHours * 100.0) / 100.0);
                        }
                    }
                    break;
                    
                case 8:// WaitRemand:
                case 9:// TimeOutWaitRemand:
                case 11:// WaitUFPay:
                    // 待归还、超时待归还、待支付使用费状态
                    java.time.Duration leaseItemTimeLimit2 = TimeSpanUtil.parse(leaseItemInfo.getLeaseTimeLimit());
                    if (leaseItemInfo.getDateLimitType() == LeaseDateLimitType.FixedTimeInterval.getValue()) {
                        // 固定时间段
                        if (orderInfo.getLeaseTime() != null && leaseItemTimeLimit2 != null) {
                            LocalDateTime leaseDate = orderInfo.getLeaseTime().toLocalDate().atStartOfDay();
                            _order.setRemandTime(formatDateTime(leaseDate.plus(leaseItemTimeLimit2)));
                            _order.setRemandLimitTime(formatDateTime(leaseDate.plus(leaseItemTimeLimit2)));
                        }
                    } else if (leaseItemInfo.getDateLimitType() == LeaseDateLimitType.EffectiveTime.getValue()) {
                        // 有效时间
                        if (orderInfo.getLeaseTime() != null && leaseItemTimeLimit2 != null) {
                            _order.setRemandTime(formatDateTime(orderInfo.getLeaseTime().plus(leaseItemTimeLimit2)));
                            _order.setRemandLimitTime(formatDateTime(orderInfo.getLeaseTime().plus(leaseItemTimeLimit2)));
                        }
                    }
                    
                    // 计算当前使用时长和费用
                    if (orderInfo.getLeaseTime() != null) {
                        LocalDateTime useEndTime = LocalDateTime.now();
                        double totalHours = Duration.between(
                            orderInfo.getLeaseTime(),
                            useEndTime
                        ).toMinutes() / 60.0;
                        _order.setUseTime(Math.round(totalHours * 100.0) / 100.0);
                        
                        if (orderInfo.getServiceCharge() != null) {
                            // ServiceType: 0=按次, 1=按时长
                            if (orderInfo.getServiceCharge().getServiceType() == 1) {
                                double useTimeInMinutes = Duration.between(
                                    orderInfo.getLeaseTime(),
                                    useEndTime
                                ).toMinutes() / 30.0;
                                double scMoney2 = orderInfo.getServiceCharge().getMoney() != null ? orderInfo.getServiceCharge().getMoney().doubleValue() : 0;
                                double useMoney = Math.round(useTimeInMinutes * scMoney2 * 100.0) / 100.0;
                                _order.setUseMoney(useMoney);
                            } else {
                                double scMoney2 = orderInfo.getServiceCharge().getMoney() != null ? orderInfo.getServiceCharge().getMoney().doubleValue() : 0;
                                _order.setUseMoney(Math.round(scMoney2 * 100.0) / 100.0);
                            }
                        }
                        
                        // 判断超时
                        if (orderInfo.getRemandLimitTime() != null
                            && LocalDateTime.now().isAfter(orderInfo.getRemandLimitTime())) {
                            
                            double overTimeMinutes = Duration.between(
                                orderInfo.getRemandLimitTime(),
                                useEndTime
                            ).toMinutes() / 30.0;
                            
                            if (overTimeMinutes <= 1.0) {
                                _order.setOverTime(Math.floor(overTimeMinutes));
                            } else {
                                _order.setOverTime(Math.ceil(overTimeMinutes));
                            }
                            
                            double otMoney2 = leaseItemInfo.getOverTimeMoney() != null ? leaseItemInfo.getOverTimeMoney().doubleValue() : 0;
                            _order.setOverMoney(Math.round(_order.getOverTime() * otMoney2 * 100.0) / 100.0);
                            
                            double overTimeHours = Duration.between(
                                orderInfo.getRemandLimitTime(),
                                useEndTime
                            ).toMinutes() / 60.0;
                            _order.setOverTime(Math.round(overTimeHours * 100.0) / 100.0);
                        }
                    }
                    
                    // 计算总费用
                    double totalMoney = 0.0;
                    if (_order.getUseMoney() != null) {
                        totalMoney += _order.getUseMoney();
                    }
                    if (_order.getOverMoney() != null) {
                        totalMoney += _order.getOverMoney();
                    }
                    _order.setTotalMoney(totalMoney);
                    break;
            }
            
            // 特殊处理退款失败状态
            if (_order.getStatus() == LeaseOrderStatus.RefundFailed.getValue()) {
                _order.setStatus(LeaseOrderStatus.Refunding.getValue());
            }
            
            leaseOrders.add(_order);
        }
        
        // 返回结果
        LeaseOrdersResponse response = new LeaseOrdersResponse();
        response.setData(leaseOrders);

        return response;
    }



    /**
     * 获取订单结果信息
     *   Test AI Coding
     * @param request 请求参数
     * @param uid     用户ID
     * @return 响应
     */
    public ResponseModel<LeaseResultModel> getLeaseResult(LeaseResultRequest request, long uid) {
        ResponseModel<LeaseResultModel> response = new ResponseModel<>();

        // 查询配置
        LeaseConfig config = leaseConfigRepository.GetAsync(
                Criteria.where("MallID").is(request.getMallID())
        );
        if (config == null) {
            response.setCode(0);
            response.setMessage("物品租借配置不存在");
            return response;
        }

        // 查询订单
        LeaseOrder order = leaseOrderRepository.GetAsync(
                Criteria.where("OrderNo").is(request.getOrderNo())
                        .and("MallID").is(request.getMallID())
                        .and("UID").is(uid)
        );

        if (order == null) {
            response.setCode(0);
            response.setMessage("订单不存在");
            return response;
        }

        // 设置地址：优先使用订单的领取地址，否则使用配置地址
        String address = config.getAddress();
        if (order.getReceivekAddress() != null && order.getReceivekAddress().getAddress() != null
                && !order.getReceivekAddress().getAddress().isEmpty()) {
            address = order.getReceivekAddress().getAddress();
        }

        // 计算提货时间：订单创建时间 + 配置的提货期限（小时转分钟）
        LocalDateTime takeTime = order.getCreateTime().plusMinutes((long)(config.getDeliveryDeadline() * 60));

        // 构建返回模型
        LeaseResultModel model = new LeaseResultModel();
        model.setOrderID(order.getId());
        model.setPayOrderID(order.getPayOrderId());
        model.setOrderNo(order.getOrderNo());
        model.setAddress(address);
        model.setTakeTime(formatDateTime(takeTime));
        model.setStatus(order.getStatus());

        // 待支付订单，查询支付中心
        if (order.getStatus() == LeaseOrderStatus.WaitPay.getValue()) {
            try {
                OrderQueryRequest queryRequest = new OrderQueryRequest(request.getMallID(), order.getPayOrderId());

                var queryRes = clientPay.orderStateQuery(queryRequest);

                if (queryRes != null && queryRes.getCode() == 1 && queryRes.getData() != null
                        && queryRes.getData().PayOrderState == 3) { //PayState.Success
                    // 支付成功，更新状态为待借出
                    model.setStatus(LeaseOrderStatus.WaitLend.getValue());
                }
            } catch (Exception e) {
                logger.error("查询支付状态失败", e);
            }
        }

        // 查询商场信息获取服务电话
        try {
            GetMallInfoRequest mallRequest = new GetMallInfoRequest();
            mallRequest.setMallid(request.getMallID());
            var mallRes = mallClient.GetMallInfo(mallRequest);
            if (mallRes.getCode() == 1 && mallRes.getData() != null) {
                model.setServiceTel(mallRes.getData().Telphone);
            }
        } catch (Exception e) {
            logger.error("查询商场信息失败", e);
        }

        response.setData(model);
        return response;
    }


    /**
     * 获取ZJU订单结果信息
     *
     * @param request 请求参数
     * @param uid     用户ID
     * @return 响应
     */
    public ResponseModel<LeaseResultModel> getZJULeaseResult(LeaseResultRequest request, long uid) {
        ResponseModel<LeaseResultModel> response = new ResponseModel<>();

        // 查config
        LeaseConfig config = leaseConfigRepository.GetAsync(
                Criteria.where("MallID").is(request.getMallID())
        );
        if (config == null) {
            response.setCode(0);
            response.setMessage("物品租借配置不存在");
            return response;
        }

        // 查订单
        LeaseOrder order = leaseOrderRepository.GetAsync(
                Criteria.where("UFOrderNo").is(request.getOrderNo())
                        .and("MallID").is(request.getMallID())
                        .and("UID").is(uid)
        );

        if (order == null) {
            response.setCode(0);
            response.setMessage("订单不存在");
            return response;
        }

        // 设置地址
        String address = config.getAddress();
        if (order.getReceivekAddress() != null && order.getReceivekAddress().getAddress() != null
                && !order.getReceivekAddress().getAddress().isEmpty()) {
            address = order.getReceivekAddress().getAddress();
        }

        // 构建返回模型
        LeaseResultModel model = new LeaseResultModel();
        model.setOrderID(order.getId());
        model.setPayOrderID(order.getUfPayOrderId());
        // 计算领取时间：订单创建时间 + 提货期限（小时）
        LocalDateTime takeTime = order.getCreateTime().plusHours((long) config.getDeliveryDeadline());
        model.setTakeTime(takeTime.format(DATE_FORMATTER));
        model.setOrderNo(order.getOrderNo());
        model.setStatus(order.getUfStatus());
        model.setAddress(address);

        // 待支付订单 查支付中心
        if (order.getUfStatus() == LeaseOrderStatus.WaitPay.getValue()) {
            OrderQueryRequest orderQueryRequest = new OrderQueryRequest(request.getMallID(), order.getOrderNo());

            var queryRes = clientPay.orderStateQuery(orderQueryRequest);
            
            // 3:支付完成
            if (queryRes.getCode() == 1 && queryRes.getData() != null
                    && queryRes.getData().PayOrderState == 3) {
                model.setStatus(LeaseOrderStatus.Success.getValue());
            }
        }

        // 查询服务电话
        GetMallInfoRequest mallInfoRequest = new GetMallInfoRequest();
        mallInfoRequest.setMallid(request.getMallID());
        
        var mallRes = mallClient.GetMallInfo(mallInfoRequest);
        if (mallRes.getCode() == 1 && mallRes.getData() != null) {
            model.setServiceTel(mallRes.getData().Telphone);
        }

        response.setData(model);
        return response;
    }


    /**
     * 取消订单
     *
     * @param request 请求参数
     * @param uid     用户ID
     * @return 响应
     */
    public ResponseModel<LeaseOrdersModel> cancelOrder(CancelOrderRequest request, long uid) {
        ResponseModel<LeaseOrdersModel> response = new ResponseModel<>();

        // 查订单
        LeaseOrder order = leaseOrderRepository.GetAsync(
                Criteria.where("OrderNo").is(request.getOrderNo())
                        .and("MallID").is(request.getMallID())
                        .and("UID").is(uid)
        );

        if (order == null) {
            response.setCode(0);
            response.setMessage("订单不存在");
            return response;
        }

        // 查会员信息
        var userRes = clientUser.getUser(
                new GetUserRequest(request.getMallID(), null, uid)
        );
        if (userRes.getCode() != 1) {
            response.setCode(userRes.getCode());
            response.setMessage(userRes.getMessage());
            return response;
        }

        // 查配置
        LeaseConfig config = leaseConfigRepository.GetAsync(request.getMallID());

        // 已预约或者待支付
        if (order.getStatus() == LeaseOrderStatus.Reservation.getValue()
                || order.getStatus() == LeaseOrderStatus.WaitPay.getValue()) {
            order.setStatus(LeaseOrderStatus.Close.getValue());
            order.setUpdateTime(LocalDateTime.now());
            logOperation(order, "C端", "业务系统 ---> 用户取消订单成功", uid, userRes.getData().getUserName());
            leaseOrderRepository.UpdateAsync(order);

            // 恢复库存
            revertStock(config, order, order.getReceivekAddress() != null ? order.getReceivekAddress().getAddressId() : null);

            return response;
        }
        // 已支付，待出借
        else if (order.getStatus() == LeaseOrderStatus.WaitLend.getValue()) {
            return Refund(order, userRes.getData(), config);
        }
        else {
            response.setCode(0);
            response.setMessage("该订单不能取消");
            return response;
        }
    }


    /**
     * 退款处理
     *
     * @param order   订单信息
     * @param userInfo 用户信息
     * @param config  配置信息
     * @return 响应
     */
    private ResponseModel<LeaseOrdersModel> Refund(LeaseOrder order, UserCModel userInfo, LeaseConfig config) {
        ResponseModel<LeaseOrdersModel> response = new ResponseModel<>();

        String refundOrderID = "ZJ_refund_" + order.getOrderNo();

        // 创建退款单
        RefundRequest refundRequest = new RefundRequest();
        refundRequest.Amount = order.getAmount();
        refundRequest.OrderNo = order.getPayOrderId();
        refundRequest.RefundNo = refundOrderID;
        refundRequest.RefundDes = "取消订单";
        refundRequest.OperatorName = userInfo.getUserName();
        refundRequest.OperatorUserId = userInfo.getId();

        var refundRes = clientPay.createRefund(refundRequest);

        if (refundRes.getCode() == 1) {
            order.setStatus(LeaseOrderStatus.Refunding.getValue());
            order.setUpdateTime(LocalDateTime.now());
            order.setRefundOrderId(refundOrderID);
            logOperation(order, "C端", "业务系统 ---> 用户创建退款单成功", userInfo.getId(), userInfo.getUserName());
            leaseOrderRepository.UpdateAsync(order);

            // 更新库存
            revertStock(config, order, order.getReceivekAddress() != null ? order.getReceivekAddress().getAddressId() : null);

            response.setCode(1);
            response.setMessage("退款单创建成功");
            response.setData(convertToLeaseOrdersModel(order));
            return response;
        } else {
            logOperation(order, "C端","业务系统--->用户创建退款单失败," + refundRes.getMessage(), userInfo.getId(), userInfo.getUserName());
            leaseOrderRepository.UpdateAsync(order);
            response.setCode(0);
            response.setMessage("退款单创建失败-" + refundRes.getMessage());
            return response;
        }
    }


    /**
     * 取消使用费支付单
     *
     * @param request 请求参数
     * @param uid     用户ID
     * @return 响应
     */
    public ResponseModel<LeaseOrdersModel> cancelUFOrder(CancelOrderRequest request, long uid) {
        ResponseModel<LeaseOrdersModel> response = new ResponseModel<>();

        // 查订单
        LeaseOrder order = leaseOrderRepository.GetAsync(
                Criteria.where("UFOrderNo").is(request.getOrderNo()).and("UID").is(uid)
        );

        if (order == null) {
            response.setCode(0);
            response.setMessage("订单不存在");
            return response;
        }

        // 查会员信息
        GetUserRequest getUserRequest = new GetUserRequest(request.getMallID(), null, uid);
        var userRes = clientUser.getUser(getUserRequest);

        if (userRes.getCode() != 1) {
            response.setCode(userRes.getCode());
            response.setMessage(userRes.getMessage());
            return response;
        }

        if (order.getUfStatus() != LeaseOrderStatus.WaitPay.getValue()) {
            response.setCode(0);
            response.setMessage("当前订单状态不允许取消");
            return response;
        }

        // 待支付状态
        if (order.getUfStatus() == LeaseOrderStatus.WaitPay.getValue()) {
            order.setUfStatus(LeaseOrderStatus.Close.getValue());
            order.setUpdateTime(LocalDateTime.now());
            String userName = userRes.getData() != null ? userRes.getData().getUserName() : "未知用户";
            logOperation(order, "业务系统", "用户取消使用费支付单", uid, userName);

            // 判断是否使用积分支付
            if (order.isOpenBonusExchange() && order.getUfUseBonus() != null && order.getUfUseBonus() > 0) {
                // 积分回滚
                ModifyVipBonusRevokeRequest bonusRevokeRequest = new ModifyVipBonusRevokeRequest();
                bonusRevokeRequest.setUserID(order.getUid());
                bonusRevokeRequest.setMallID(order.getMallId());
                bonusRevokeRequest.setRefID(order.getUfOrderNo());
                bonusRevokeRequest.setBonusAction(2101); // GoodsLease_Redu: 物品租借抵扣积分
                bonusRevokeRequest.setBonus(order.getUfUseBonus());
                bonusRevokeRequest.setRollBackRefID(order.getUfOrderNo() + "_Revoke");

                var bonusResult = clientUser.ModifyVipBonusRevoke(bonusRevokeRequest);

                if (bonusResult.getCode() == 1) {
                    order.setUfUseBonus(0.0); // 还原已使用积分
                    logOperation(order, "业务系统", "使用费支付超时，已抵扣积分回滚成功", SERVICE_UPDATOR_ID, SERVICE_UPDATOR);
                    leaseOrderRepository.ChangeUFStatusByOrderNoAsync(order);
                } else {
                    response.setCode(0);
                    response.setMessage("取消支付，积分回滚失败");
                    return response;
                }
            } else {
                // 未抵扣积分，直接变更状态
                leaseOrderRepository.ChangeUFStatusByOrderNoAsync(order);
            }
        } else {
            response.setCode(0);
            response.setMessage("该订单不能取消");
            return response;
        }

        response.setData(convertToLeaseOrdersModel(order));
        return response;
    }

    
    /**
     * 获取物品详情
     *
     * @param request 请求参数
     * @param uid     用户ID
     * @return 响应
     */
    public LeaseItemResponse getLeaseItemInfo(LeaseItemRequest request, long uid) {
        LeaseItemResponse response = new LeaseItemResponse();

        // 获取租赁配置
        LeaseConfig config = leaseConfigRepository.GetAsync(request.getMallID());

        // 获取物品信息
        LeaseItemInfo item = leaseItemInfoRepository.GetAsync(
                Criteria.where("MallID").is(request.getMallID()).and("_id").is(request.getId())
        );

        if (item == null) {
            response.setCode(0);
            response.setMessage("物品不存在");
            return response;
        }

        // 调用会员卡接口获取用户会员等级
        GetMallCardRequest cardRequest = new GetMallCardRequest();
        cardRequest.setUserID(uid);
        cardRequest.setMallID(request.getMallID());

        var cardResult = clientUser.getMallCard(cardRequest);
        if (cardResult.getCode() != 1) {
            response.setCode(0);
            response.setMessage("查询会员等级失败");
            return response;
        }

        long userCardTypeId = cardResult.getData().getCardTypeID() != null ?
                cardResult.getData().getCardTypeID().longValue() : 0L;

        // 转换为模型（基础字段）
        LeaseItemModel model = convertToLeaseItemModel(item);
        // 填充需要用户上下文的字段（cardTypeID / isForVIP / cardLevelCostList / bonusExchange）
        enrichLeaseItemModel(model, item, userCardTypeId, config);

        // 移除库存为0的地址
        if (model.getStockAddressList() != null) {
            model.getStockAddressList().removeIf(d -> d.getCount() == 0);
        }

        // leaseTimeLimitEF：详情接口使用 toHours()（截断整数），与列表接口保持差异化
        java.time.Duration leaseTimeLimitDuration = TimeSpanUtil.parse(item.getLeaseTimeLimit());
        if (leaseTimeLimitDuration != null) {
            model.setLeaseTimeLimitEF((double) leaseTimeLimitDuration.toHours());
        }

        response.setData(model);
        return response;
    }



    /**
     * 获取订单状态
     *
     * @param request 请求参数
     * @param uid     用户ID
     * @return 响应
     */
    public ResponseModel<LeaseStatusModel> getLeaseOrderStatus(LeaseResultRequest request, long uid) {
        ResponseModel<LeaseStatusModel> response = new ResponseModel<>();

        LeaseOrder order = leaseOrderRepository.GetAsync(
                Criteria.where("OrderNo").is(request.getOrderNo())
                        .and("MallID").is(request.getMallID())
                        .and("UID").is(uid)
        );

        if (order == null) {
            response.setCode(CodeEnum.SYSTEM_PARAM_ERROR.getCode());
            response.setMessage("订单不存在");
            return response;
        }

        LeaseStatusModel model = new LeaseStatusModel();
        model.setOrderNo(order.getOrderNo());
        model.setStatus(order.getStatus());

        // 处理归还地址
        if (order.getRemandAddress() != null) {
            model.setAddressId(order.getRemandAddress().getAddressId());
            model.setAddress(order.getRemandAddress().getAddressId());
        }

        response.setData(model);
        return response;
    }








    /**
     * 归还物品
     *
     * @param order 订单
     * @return 响应
     */
    public ResponseModel<Integer> remandItem(LeaseOrder order) {
        ResponseModel<Integer> result = new ResponseModel<>();
        LeaseConfig config = leaseConfigRepository.GetAsync(order.getMallId());

        if (order == null) {
            result.setCode(0);
            result.setMessage("订单不存在");
            return result;
        }

        // 存在支付信息
        if (order.getPayOrderId() != null && !order.getPayOrderId().isEmpty()) {
            // 退款
            order.setStatus(LeaseOrderStatus.Refunding.getValue());
            String refundOrderID = "ZJ_refund_" + order.getOrderNo();
            order.setRefundOrderId(refundOrderID);

            RefundRequest refundReq = new RefundRequest(
                    order.getAmount(),
                    SERVICE_UPDATOR_ID,
                    order.getPayOrderId(),
                    "订单完成,退还押金",
                    refundOrderID
            );

            logOperation(order, "C端", "确认归还，订单状态变更为:退款中", 0L, "自动退还押金");

            try {
                com.jd.mallcoo.invitelease.api.core.client.paycenter.PaymentBaseResponse<?> refundRes = clientPay.createRefund(refundReq);
                if (refundRes.getCode() == 1) {
                    order.setRemandTime(LocalDateTime.now());
                    leaseOrderRepository.Refund(order);
                } else {
                    order.setStatus(LeaseOrderStatus.RefundFailed.getValue());
                    logOperation(order, "C端", "退款失败，订单状态变更为:退款失败，" + refundRes.getCode() + ":" + refundRes.getMessage(), 0L, "自动退还押金");
                    leaseOrderRepository.RefundFaild(order);

                    // 发送归还退押金通知
                    if (order.getPayOrderId() != null && !order.getPayOrderId().isEmpty()) {
                        sendMessage(config, order, LeaseRemindType.Remand);
                    }

                    result.setCode(0);
                    result.setMessage(refundRes.getMessage());
                    return result;
                }
            } catch (Exception e) {
                logger.error("退款失败", e);
                order.setStatus(LeaseOrderStatus.RefundFailed.getValue());
                logOperation(order, "C端", "退款异常，订单状态变更为:退款失败", 0L, "自动退还押金");
                leaseOrderRepository.RefundFaild(order);
                result.setCode(0);
                result.setMessage("退款异常");
                return result;
            }
        } else if (!config.isOnlyReservation() && order.getAmount() == 0) {
            logOperation(order, "C端", "确认归还，订单状态变更为:已完成", 0L, "0押金");
            Criteria criteria = Criteria.where("MallID").is(order.getMallId())
                    .and("OrderNo").is(order.getOrderNo());
            Update update = new Update()
                    .set("Status", LeaseOrderStatus.Success.getValue())
                    .set("Logs", order.getLogs());
            leaseOrderRepository.UpdateOneAsync(criteria, update);
        } else {
            order.setStatus(LeaseOrderStatus.Success.getValue());
            logOperation(order, "C端", "确认归还，订单状态变更为:已完成", 0L, "自动退还押金");
        }

        // 发送归还退押金通知
        if (order.getPayOrderId() != null && !order.getPayOrderId().isEmpty()) {
            sendMessage(config, order, LeaseRemindType.Remand);
        }

        result.setCode(1);
        return result;
    }



    /**
     * 转换配置模型
     */
    private LeaseConfigModel convertToConfigModel(LeaseConfig config) {
        LeaseConfigModel model = new LeaseConfigModel();
        model.setMallID(config.getMallId());
        model.setOnlyReservation(config.isOnlyReservation());
        model.setLeaseCountLimit(config.getLeaseCountLimit());
        model.setDeliveryDeadline(config.getDeliveryDeadline());
        model.setInventoryReminder(config.isInventoryReminder());
        model.setInventoryLowNum(config.getInventoryLowNum());
        model.setAddress(config.getAddress());
        model.setInfo(config.getInfo());
        model.setOpenProtocol(config.isOpenProtocol());
        model.setLeaseProtocol(config.getLeaseProtocol());
        model.setBonusExchange(config.getBonusExchange());
        return model;
    }

    /**
     * 格式化日期时间
     */
    private String formatDateTime(LocalDateTime dateTime) {
        return dateTime != null ? dateTime.format(DATE_FORMATTER) : null;
    }

    /**
     * 解析日期时间字符串
     */
    private LocalDateTime parseDateTime(String dateTimeStr) {
        if (dateTimeStr == null || dateTimeStr.isEmpty()) {
            return null;
        }
        try {
            return LocalDateTime.parse(dateTimeStr, DATE_FORMATTER);
        } catch (Exception e) {
            return null;
        }
    }

    /**
     * 记录日志
     */
    private void logOperation(LeaseOrder order, String operation, String detail, long updatorID, String updator) {
        if (order.getLogs() == null) {
            order.setLogs(new ArrayList<>());
        }
        LeaseOrderRecordLog log = new LeaseOrderRecordLog();
        log.setOperation(detail);
        log.setUpdateTime(LocalDateTime.now());
        log.setUpdatorId(updatorID);
        log.setUpdator(updator);
        order.getLogs().add(log);
    }

    /**
     * 发送消息
     */
    private void sendMessage(LeaseConfig leaseConfig, LeaseOrder order, LeaseRemindType type) {
        String businessModuleId = "LeaseItem";
        String businessNodeId;
        
        switch (type) {
            case WaitLend:
                // 待出借
                businessNodeId = "LeaseWaitLend";
                break;
            case WaitRemand:
                // 待归还
                businessNodeId = "LeaseWaitRemand";
                break;
            default:
                return;
        }
        
        try {
            // 需支付押金时，预约时间同步为支付时间
            if (!leaseConfig.isOnlyReservation() && order.getPayTime() != null) {
                order.setReservationTime(order.getPayTime());
            }
            
            // 基础参数字典
            Map<String, String> parameters = new HashMap<>();
            parameters.put("LName", order.getLName());
            parameters.put("Address", leaseConfig.getAddress());
            parameters.put("OrderNo", order.getOrderNo());
            parameters.put("OrderTime", order.getCreateTime().format(DATE_FORMATTER));
            parameters.put("ReservationTime", order.getReservationTime().format(DATE_FORMATTER));
            // 提货截止时间
            parameters.put("LeaseLimitTime", order.getReservationTime().plusMinutes((long)(leaseConfig.getDeliveryDeadline() * 60)).format(DATE_FORMATTER));
            
            if (order.getLeaseTime() != null) {
                parameters.put("LeaseTime", order.getLeaseTime().format(DATE_FORMATTER));
            }
            if (order.getRemandLimitTime() != null) {
                parameters.put("RemandLimitTime", order.getRemandLimitTime().format(DATE_FORMATTER));
            }
            // 归还时间
            if (order.getRemandTime() != null) {
                parameters.put("RemandTime", order.getRemandTime().format(DATE_FORMATTER));
            }
            
            try {
                // 异步发送消息
                new Thread(() -> {
                    try {
                        com.jd.mallcoo.invitelease.api.core.client.msg2.dto.SendMessageRequest request =
                            new com.jd.mallcoo.invitelease.api.core.client.msg2.dto.SendMessageRequest();
                        request.MallId = order.getMallId();
                        request.Module = businessModuleId;
                        request.Event = businessNodeId;
                        
                        com.jd.mallcoo.invitelease.api.core.client.msg2.dto.UserAuth userAuth =
                            new com.jd.mallcoo.invitelease.api.core.client.msg2.dto.UserAuth();
                        userAuth.UserId = order.getUid();
                        request.UserAuth = userAuth;
                        
                        com.jd.mallcoo.invitelease.api.core.client.msg2.dto.OrderCollection orderCollection =
                            new com.jd.mallcoo.invitelease.api.core.client.msg2.dto.OrderCollection();
                        orderCollection.BusinessId = order.getOrderNo();
                        orderCollection.RelationId = String.valueOf(order.getId());
                        request.Order = orderCollection;
                        
                        request.Parameters = parameters;
                        
                        messageCenterClient.sendMessage(request);
                    } catch (Exception e) {
                        logger.error("发送租借消息失败", e);
                    }
                }).start();
                
            } catch (Exception e) {
                logger.error("启动消息发送线程失败", e);
            }
            
        } catch (Exception ex) {
            StringBuilder exceptionStr = new StringBuilder();
            if (leaseConfig != null) {
                exceptionStr.append("MallID:【").append(leaseConfig.getMallId()).append("】；");
            }
            if (order != null) {
                exceptionStr.append("Order:【").append(order.getId()).append("】【")
                    .append(order.getMallId()).append("】【").append(order.getStatus()).append("】；");
            }
            exceptionStr.append("错误原因：").append(ex.getMessage());
            logger.error(exceptionStr.toString(), ex);
        }
    }

    /**
     * 填充需要用户上下文的字段：cardTypeID、isForVIP、cardLevelCostList、bonusExchange
     *
     * @param model          待填充的模型（由 convertToLeaseItemModel 已完成基础字段转换）
     * @param item           数据库物品实体
     * @param userCardTypeID 当前用户的会员卡类型ID
     * @param config         租借配置（可为 null，此时跳过 bonusExchange 填充）
     */
    private void enrichLeaseItemModel(LeaseItemModel model, LeaseItemInfo item,
                                      long userCardTypeID, LeaseConfig config) {
        // 1. 当前用户卡级ID
        model.setCardTypeID(userCardTypeID);

        // 2. 构建全量 CardLevelCostList（押金 + 使用费 双维度）
        List<CardLevelCostModel> costList = new ArrayList<>();
        if (item.getCardLevelAmountList() != null && !item.getCardLevelAmountList().isEmpty()
                && item.getServiceCharge() != null
                && item.getServiceCharge().getCardLevelMoneyList() != null
                && !item.getServiceCharge().getCardLevelMoneyList().isEmpty()) {

            for (CardLevelMoney amount : item.getCardLevelAmountList()) {
                CardLevelMoney money = item.getServiceCharge().getCardLevelMoneyList().stream()
                        .filter(x -> x.getCardID() == amount.getCardID())
                        .findFirst()
                        .orElse(null);
                if (money != null) {
                    CardLevelCostModel costModel = new CardLevelCostModel();
                    costModel.setCardID(amount.getCardID());
                    costModel.setTitle(amount.getTitle());
                    costModel.setAmount(amount.getMoney());
                    costModel.setMoney(money.getMoney());
                    // 当前用户卡级置顶
                    if (amount.getCardID() == userCardTypeID) {
                        costList.add(0, costModel);
                    } else {
                        costList.add(costModel);
                    }
                }
            }
        }

        // 3. 会员专享：筛选 costList 并判断 isForVIP
        if (item.isOpenMemberCardConfig() && item.getMemberCardConfigList() != null
                && !item.getMemberCardConfigList().isEmpty()) {

            // 只有开启会员专享时才暴露 memberCardConfigList（与原 getLeaseItemInfo 行为一致）
            model.setMemberCardConfigList(ModelConverterUtil.toVos(item.getMemberCardConfigList(), MemberCardConfigModel.class));

            boolean isVIP = item.getMemberCardConfigList().stream()
                    .anyMatch(d -> d.getId() == userCardTypeID);
            model.setForVIP(isVIP);

            List<CardLevelCostModel> vipCostList = new ArrayList<>();
            for (MemberCardConfig configInfo : item.getMemberCardConfigList()) {
                CardLevelCostModel cost = costList.stream()
                        .filter(x -> x.getCardID() == configInfo.getId())
                        .findFirst()
                        .orElse(null);
                if (cost != null) {
                    if (cost.getCardID() == userCardTypeID) {
                        vipCostList.add(0, cost);
                    } else {
                        vipCostList.add(cost);
                    }
                }
            }
            model.setCardLevelCostList(vipCostList);
        } else {
            model.setCardLevelCostList(costList);
        }

        // 4. 如果 cardLevelCostList 仍为空，兜底填入默认费用项
        if (model.getCardLevelCostList() == null || model.getCardLevelCostList().isEmpty()) {
            List<CardLevelCostModel> defaultList = new ArrayList<>();
            CardLevelCostModel defaultCost = new CardLevelCostModel();
            defaultCost.setTitle("费用");
            defaultCost.setCardID(0L);
            defaultCost.setAmount(item.getAmount());
            defaultCost.setMoney(item.getServiceCharge() != null && item.getServiceCharge().getMoney() != null
                    ? item.getServiceCharge().getMoney().doubleValue() : 0.0);
            defaultList.add(defaultCost);
            model.setCardLevelCostList(defaultList);
        }

        // 5. 积分兑换比例（需开启积分抵扣且 config 不为空）
        if (item.isOpenBonusExchange() && config != null) {
            model.setBonusExchange(config.getBonusExchange());
        }
    }

    /**
     * 转换租借物品模型
     */
    private LeaseItemModel convertToLeaseItemModel(LeaseItemInfo item) {
        LeaseItemModel model = new LeaseItemModel();
        model.setId(item.getId());
        model.setAmount(item.getAmount());
        model.setName(item.getName());
        model.setImage(item.getImage());
        model.setInventory(item.getInventory());
        model.setLeaseLimit(item.getLeaseLimit());
        model.setLeaseDateLimit(item.getLeaseDateLimit());
        model.setLeaseTimeLimit(item.getLeaseTimeLimit());
        model.setDateLimitType(item.getDateLimitType());
        model.setOpenMemberCardConfig(item.isOpenMemberCardConfig());
        model.setOpenBonusExchange(item.isOpenBonusExchange());
        model.setServiceCharge(ModelConverterUtil.toVo(item.getServiceCharge(), ServiceChargeModel.class));
        model.setStockAddressList(ModelConverterUtil.toVos(item.getStockAddressList(), StockAddressModel.class));
        model.setItemRemark(item.getItemRemark());
        model.setUpgradeUrl(item.getUpgradeUrl() != null ? item.getUpgradeUrl() : "");
        if (item.getOverTimeMoney() != null) {
            model.setOverTimeMoney(item.getOverTimeMoney().doubleValue());
        }
        // memberCardConfigList 由 enrichLeaseItemModel 按 isOpenMemberCardConfig 条件设置
        // 转换Duration为小时
        java.time.Duration leaseTimeLimitDuration = TimeSpanUtil.parse(item.getLeaseTimeLimit());
        if (leaseTimeLimitDuration != null) {
            model.setLeaseTimeLimitEF(leaseTimeLimitDuration.toSeconds() / 3600.0);
        }
        return model;
    }

    /**
     * 恢复库存
     * 对应 C# 代码：RevertStock
     *
     * @param config     租借配置
     * @param order      租借订单
     * @param addressId  地址ID
     */
    private void revertStock(LeaseConfig config, LeaseOrder order, String addressId) {
        try {
            // 查租借物品
            LeaseItemInfo item = leaseItemInfoRepository.GetAsync(
                Criteria.where("MallID").is(order.getMallId())
                    .and("_id").is(order.getLid())
            );
            if (item != null) {
                // 获取库存地址
                StockAddress address = null;
                if (item.getStockAddressList() != null) {
                    address = item.getStockAddressList().stream()
                            .filter(d -> d.getAddressId().equals(addressId))
                            .findFirst()
                            .orElse(null);
                }
                // 增加库存
                leaseItemInfoRepository.IncInventory(order.getLid(), order.getNum(), address);
                
                // 租借数量限制 - 更新物品租借数量
                if (item.getLeaseLimit() > 0) {
                    bookStatisticsRepository.UpdateBookCount(
                        order.getMallId(),
                        order.getLid(),
                        order.getUid(),
                        -order.getNum()
                    );
                }
                
                // 租借物品总数限制 - 更新总租借数量
                if (config.getLeaseCountLimit() > 0) {
                    bookStatisticsRepository.UpdateAllBookCount(
                        order.getMallId(),
                        order.getUid(),
                        -order.getNum()
                    );
                }
            }
        } catch (Exception e) {
            logger.error("恢复库存失败", e);
        }
    }


    /**
     * 转换订单模型
     */
    private LeaseOrdersModel convertToLeaseOrdersModel(LeaseOrder order) {
        LeaseOrdersModel model = new LeaseOrdersModel();
        
        // 基础字段
        model.setId(order.getId());
        model.setMallID(order.getMallId());
        model.setLID(order.getLid());
        model.setLName(order.getlName());
        model.setOrderNo(order.getOrderNo());
        model.setUID(order.getUid());
        model.setMobile(order.getMobile());
        model.setCardNo(order.getCardNo());
        model.setNum(order.getNum());
        model.setAmount(order.getAmount());
        
        // 时间字段
        model.setReservationTime(formatDateTime(order.getReservationTime()));
        model.setPayTime(formatDateTime(order.getPayTime()));
        model.setLeaseTime(formatDateTime(order.getLeaseTime()));
        model.setRemandTime(formatDateTime(order.getRemandTime()));
        model.setCreateTime(formatDateTime(order.getCreateTime()));
        model.setUpdateTime(formatDateTime(order.getUpdateTime()));
        model.setRemandLimitTime(formatDateTime(order.getRemandLimitTime()));
        
        // 支付相关字段
        model.setPayType(order.getPayType());
        model.setPayOrderID(order.getPayOrderId());
        model.setPaymentPlatformTradeNo(order.getPaymentPlatformTradeNo());
        model.setStatus(order.getStatus());
        
        // 支付结束时间：如果状态为待支付，返回创建时间+20分钟
        if (order.getStatus() == LeaseOrderStatus.WaitPay.getValue() && order.getCreateTime() != null) {
            LocalDateTime payEndTime = order.getCreateTime().plusMinutes(20);
            model.setPayEndTime(formatDateTime(payEndTime));
        }
        
        // 使用费相关字段
        model.setUFUseBonus(order.getUfUseBonus());
        model.setUFAmount(order.getUfAmount());
        model.setUFStatus(order.getUfStatus());
        model.setUFPayOrderID(order.getUfPayOrderId());
        model.setUFCreateTime(formatDateTime(order.getUfCreateTime()));
        
        // 使用费支付结束时间：如果状态为待支付且创建时间不为空，返回创建时间+20分钟
        if (order.getUfStatus() == LeaseOrderStatus.WaitPay.getValue() && order.getUfCreateTime() != null) {
            LocalDateTime ufPayEndTime = order.getUfCreateTime().plusMinutes(20);
            model.setUFPayEndTime(formatDateTime(ufPayEndTime));
        }
        
        // 其他字段
        model.setOverTimeMoney(order.getOverTimeMoney());
        model.setOpenBonusExchange(order.isOpenBonusExchange());
        
        // 复杂对象转换
        model.setServiceCharge(ModelConverterUtil.toVo(order.getServiceCharge(), ServiceChargeModel.class));
        model.setReceivekAddress(ModelConverterUtil.toVo(order.getReceivekAddress(), StockAddressModel.class));
        model.setRemandAddress(ModelConverterUtil.toVo(order.getRemandAddress(), StockAddressModel.class));
        
        return model;
    }



    /**
     * 更新租借数据
     *
     * @param request 请求参数
     * @return 响应
     */
    public LeaseConfigResponse updateBookStatisticsLID(LeaseConfigRequest request) {
        LeaseConfigResponse response = new LeaseConfigResponse();
        
        // TODO: 实现更新租借数据的逻辑
        
        LeaseConfigModel model = new LeaseConfigModel();
        model.setMallID(request.getMallID());
        response.setData(model);
        return response;
    }



    /**
     * 生成4位随机码
     */
    private String create4Code() {
        return String.format("%04d", random.nextInt(10000));
    }

    /**
     * 租借提醒类型（内部使用）
     */
    private enum LeaseRemindType {
        WaitLend,    // 待出借
        WaitRemand,  // 待归还
        Remand       // 归还
    }
}