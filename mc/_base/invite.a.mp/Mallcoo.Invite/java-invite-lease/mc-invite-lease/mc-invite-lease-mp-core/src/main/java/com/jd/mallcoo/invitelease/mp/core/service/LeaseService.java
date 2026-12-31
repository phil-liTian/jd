package com.jd.mallcoo.invitelease.mp.core.service;

import com.jd.mallcoo.invitelease.common.Pager;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseDateLimitType;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseItemStatus;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseOrderStatus;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseRemindType;
import com.jd.mallcoo.invitelease.common.utils.ModelConverterUtil;
import com.jd.mallcoo.invitelease.common.utils.TimeSpanUtil;
import com.jd.mallcoo.invitelease.mp.contract.base.*;
import com.jd.mallcoo.invitelease.mp.contract.request.lease.*;
import com.jd.mallcoo.invitelease.mp.contract.response.lease.*;
import com.jd.mallcoo.invitelease.mp.contract.response.leaseoa.LeaseConfigModel;
import com.jd.mallcoo.invitelease.mp.contract.response.leaseoa.StockAddressModel;
import com.jd.mallcoo.invitelease.mp.core.client.msg2.MessageCenterClient;
import com.jd.mallcoo.invitelease.mp.core.client.mall.MallClient;
import com.jd.mallcoo.invitelease.mp.core.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.invitelease.mp.core.client.msg2.dto.OrderCollection;
import com.jd.mallcoo.invitelease.mp.core.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.invitelease.mp.core.client.msg2.dto.UserAuth;
import com.jd.mallcoo.invitelease.mp.core.client.paycenter.ClientPay;
import com.jd.mallcoo.invitelease.mp.core.client.paycenter.dto.RefundRequest;
import com.jd.mallcoo.invitelease.mp.core.client.user.ClientUser;
import com.jd.mallcoo.invitelease.mp.core.client.user.dto.GetMemberCardConfigRequest;
import com.jd.mallcoo.invitelease.mp.core.repository.mongo.lease.*;
import com.jd.mallcoo.invitelease.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.invitelease.pojo.mongo.lease.*;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;
import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.Duration;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.concurrent.CompletableFuture;

/**
 * 租借服务实现类
 * 对应 C# LeaseBusiness
 * 
 * 转换说明：
 * - C# 静态类 → Java 实例类（添加 @Service）
 * - C# ServiceContainer.Resolve → Spring 依赖注入
 * - C# async/await → Java 同步调用
 * - C# Task<T> → Java T
 * - C# DateTime → Java LocalDateTime
 * - C# decimal → Java BigDecimal
 */
@Service
public class LeaseService extends ServiceBase {

    private static final Logger logger = LoggerFactory.getLogger(LeaseService.class);

    @Autowired
    private LeaseConfigRepository configRepository;

    @Autowired
    private LeaseItemInfoRepository itemInfoRepository;

    @Autowired
    private LeaseOrderRepository orderRepository;

    @Autowired
    private BookStatisticsRepository bookRepository;

    @Autowired
    private ClientPay payServiceClient;

    @Autowired
    private ClientUser userServiceClient;

    @Autowired
    private MessageCenterClient messageServiceClient;

    @Autowired
    private MallClient mallClient;

    // ==================== 配置管理方法 ===================

    /**
     * 获取租借配置
     * 对应 C# Config
     *
     * @param request 请求参数
     * @return 配置模型
     */
    public ResponseModel<LeaseConfigModel> getConfig(BaseMallIdRequest request) {
        try {
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId());
            LeaseConfig config = configRepository.queryOne(criteria);
            LeaseConfigModel model = null;
            if (config == null) {
                model = new LeaseConfigModel();
                model.setMallID(request.getMallId());
            } else {
                model = ModelConverterUtil.toVo(config, LeaseConfigModel.class);
            }
            
            return ResponseModel.success(model);
        } catch (Exception ex) {
            logger.error("获取配置失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 保存配置
     * 对应 C# ConfigSave
     *
     * @param request 请求参数
     * @param user 当前用户
     * @return 响应结果
     */
    public ResponseModel<Void> configSave(LeaseConfigSaveRequest request, CMSUserDTO user) {
        try {
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId());
            LeaseConfig existingConfig = configRepository.queryOne(criteria);

            if (existingConfig == null) {
                // 新增配置
                LeaseConfig config = new LeaseConfig();
                config.setMallId(request.getMallId());
                config.setMallName("");
                config.setOnlyReservation(request.isOnlyReservation());
                config.setLeaseCountLimit(request.getLeaseCountLimit());
                config.setDeliveryDeadline(request.getDeliveryDeadline());
                config.setInventoryReminder(request.isInventoryReminder());
                config.setInventoryLowNum(request.getInventoryLowNum());
                config.setReminderMobiles(request.getReminderMobiles());
                config.setReminderBegin(request.getReminderBegin());
                config.setReminderEnd(request.getReminderEnd());
                config.setAddress(request.getAddress());
                config.setSameAddress(request.isSameAddress());
                config.setInfo(request.getInfo());
                config.setOverdueInfo(request.getOverdueInfo());
                config.setOpenProtocol(request.isOpenProtocol());
                config.setLeaseProtocol(request.getLeaseProtocol());
                config.setBonusExchange(request.getBonusExchange() != null ? request.getBonusExchange() : 100);
                config.setAddressList(ModelConverterUtil.toVos(request.getAddressList(), StockAddress.class));
                config.setCreatorId(user.getId());
                config.setCreator(user.getName());
                config.setCreateTime(LocalDateTime.now());
                config.setUpdateTime(LocalDateTime.now());
                configRepository.save(config);
            } else {
                // 更新配置
                LeaseConfig leaseConfig = existingConfig.ProxyClass();
                
                // 获取商场信息
                GetMallInfoRequest mallRequest = new GetMallInfoRequest();
                mallRequest.setMallid(request.getMallId());
                var mallResponse = mallClient.GetMallInfo(mallRequest);
                if (mallResponse != null && mallResponse.getData() != null) {
                    leaseConfig.setMallName(mallResponse.getData().MallName);
                } else {
                    leaseConfig.setMallName(request.getMallName());
                }
                leaseConfig.setOnlyReservation(request.isOnlyReservation());
                leaseConfig.setLeaseCountLimit(request.getLeaseCountLimit());
                leaseConfig.setDeliveryDeadline(request.getDeliveryDeadline());
                leaseConfig.setInventoryReminder(request.isInventoryReminder());
                leaseConfig.setInventoryLowNum(request.getInventoryLowNum());
                leaseConfig.setReminderMobiles(request.getReminderMobiles());
                leaseConfig.setReminderBegin(request.getReminderBegin());
                leaseConfig.setReminderEnd(request.getReminderEnd());
                leaseConfig.setAddress(request.getAddress());
                leaseConfig.setSameAddress(request.isSameAddress());
                leaseConfig.setInfo(request.getInfo());
                leaseConfig.setOverdueInfo(request.getOverdueInfo());
                leaseConfig.setOpenProtocol(request.isOpenProtocol());
                leaseConfig.setLeaseProtocol(request.getLeaseProtocol());
                if (request.getBonusExchange() != null) {
                    leaseConfig.setBonusExchange(request.getBonusExchange());
                }
                if (request.getAddressList() != null) {
                    leaseConfig.setAddressList(ModelConverterUtil.toVos(request.getAddressList(), StockAddress.class));
                }
                leaseConfig.setUpdatorId(user.getId());
                leaseConfig.setUpdator(user.getName());
                leaseConfig.setUpdateTime(LocalDateTime.now());
                configRepository.saveEntity(leaseConfig);
                
                // 更新各商品地址
                updateAddress(leaseConfig);
            }
            return ResponseModel.success(null);
        } catch (Exception ex) {
            logger.error("保存配置失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 更新各商品地址
     * 对应 C# UpdateAddressAsync
     *
     * @param leaseConfig 租借配置
     */
    private void updateAddress(LeaseConfig leaseConfig) {
        try {
            // 更新物品中地址
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(leaseConfig.getMallId())
                    .and("Status").ne(LeaseItemStatus.Delete.getValue());
            List<LeaseItemInfo> items = itemInfoRepository.GetListAsync(criteria);
            
            if (items != null && !items.isEmpty()) {
                if (leaseConfig.getAddressList() != null && !leaseConfig.getAddressList().isEmpty()) {
                    boolean isUpdate;
                    for (StockAddress address : leaseConfig.getAddressList()) {
                        for (LeaseItemInfo itemInfo : items) {
                            isUpdate = false;
                            LeaseItemInfo dbItemInfo = itemInfo.ProxyClass();
                            dbItemInfo.setStockAddressList(itemInfo.getStockAddressList());
                            if (itemInfo.getStockAddressList() != null) {
                                for (StockAddress addressInfo : dbItemInfo.getStockAddressList()) {
                                        if (Objects.equals(addressInfo.getAddressId(), address.getAddressId())) {
                                            isUpdate = true;
                                            addressInfo.setAddress(address.getAddress());
                                            addressInfo.setIsDefault(address.getIsDefault());
                                        }
                                    }
                            }
                            if (isUpdate) {
                                // 更新iteminfo
                                itemInfoRepository.saveEntity(dbItemInfo);
                            }
                        }
                    }
                }
            }
        } catch (Exception ex) {
            logger.error("更新各商品地址失败", ex);
        }
    }

    // ==================== 物品管理方法 ===================

    /**
     * 物品列表页面
     * 对应 C# ItemList
     *
     * @param request 请求参数
     * @return 列表数据
     */
    public ResponseModel<GetStocksModel> getAddressList(BaseMallIdRequest request) {
        try {
            GetStocksModel model = new GetStocksModel();
            
            // 获取库存地址 - 使用Repository的GetListAsync方法
            Criteria stockCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId());
            LeaseConfig leaseConfig = configRepository.queryOne(stockCriteria);
            if(leaseConfig != null && leaseConfig.getAddressList() != null && !leaseConfig.getAddressList().isEmpty()){
                model.setStocks(ModelConverterUtil.toVos(leaseConfig.getAddressList(), StockAddressModel.class));
            }
            return ResponseModel.success(model);
        } catch (Exception ex) {
            logger.error("获取物品服务点失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 获取物品列表数据
     * 对应 C# ItemListView
     *
     * @param request 请求参数
     * @return 列表视图数据
     */
    public ResponseModel<Pager<LeaseItemInfoModel>> getItemListView(ItemListRequest request) {
        try {
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId());
            
            // 物品名称过滤
            if (request.getName() != null && !request.getName().isEmpty()) {
                criteria = criteria.and("Name").regex(request.getName(), "i");
            }
            // 物品ID过滤
            if (request.getId() != null && request.getId() > 0) {
                criteria = criteria.and(DBConsts.ID).is(request.getId());
            }
            // 租借期限过滤
            if (request.getLeaseDateLimit() != null && request.getLeaseDateLimit() > 0) {
                criteria = criteria.and("LeaseDateLimit").is(request.getLeaseDateLimit());
            }
            // 状态过滤
            if (request.getStatus() != null && request.getStatus() > 0) {
                criteria = criteria.and("Status").is(request.getStatus());
            }else{
                criteria = criteria.and("Status").ne(3);
            }

            // 排序
            Sort sort;
            if (request.getSortType() != null) {
                switch (request.getSortType()) {
                    case 0: // IdDesc
                        sort = Sort.by(Sort.Direction.DESC, DBConsts.ID);
                        break;
                    case 1: // IdAsc
                        sort = Sort.by(Sort.Direction.ASC, DBConsts.ID);
                        break;
                    case 2: // RankDesc
                        sort = Sort.by(Sort.Direction.DESC, "Rank", DBConsts.ID);
                        break;
                    case 3: // RankAsc
                        sort = Sort.by(Sort.Order.asc("Rank"), Sort.Order.desc(DBConsts.ID));
                        break;
                    case 4: // InventoryDesc
                        sort = Sort.by(Sort.Order.desc("Inventory"), Sort.Order.desc(DBConsts.ID));
                        break;
                    case 5: // InventoryAsc
                        sort = Sort.by(Sort.Order.asc("Inventory"), Sort.Order.desc(DBConsts.ID));
                        break;
                    case 6: // DateAsc
                        sort = Sort.by(Sort.Direction.ASC, "CreateTime");
                        break;
                    case 7: // DateDesc
                        sort = Sort.by(Sort.Direction.DESC, "CreateTime");
                        break;
                    default:
                        sort = Sort.by(Sort.Direction.DESC, DBConsts.ID);
                        break;
                }
            } else {
                sort = Sort.by(Sort.Direction.DESC, DBConsts.ID);
            }

            var pageRequest = new BasePageRequest();
            pageRequest.setPageIndex(request.getPageIndex());
            pageRequest.setPageSize(request.getPageSize());
            var response = itemInfoRepository.getPageList(criteria, pageRequest, sort, LeaseItemInfoModel.class);

            return ResponseModel.success(response);

        } catch (Exception ex) {
            logger.error("获取物品列表数据失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 物品详情
     * 对应 C# ItemDetail
     *
     * @param request 请求参数
     * @return 详情数据
     */
    public ResponseModel<ItemDetailDataModel> getItemDetail(ItemDetailRequest request) {
        try {
            ItemDetailDataModel model = new ItemDetailDataModel();
            
            // 获取库存地址
            Criteria stockCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId());
            LeaseConfig leaseConfig = configRepository.queryOne(stockCriteria);
            if(leaseConfig != null && leaseConfig.getAddressList() != null && !leaseConfig.getAddressList().isEmpty()){
                model.setStocks(ModelConverterUtil.toVos(leaseConfig.getAddressList(), StockAddressModel.class));
            }

            // 获取会员卡配置
            GetMemberCardConfigRequest bonusRequest = new GetMemberCardConfigRequest();
            bonusRequest.setMallId(request.getMallId());
            var cardResult = userServiceClient.GetMemberCardConfig(bonusRequest);
            if (cardResult != null && cardResult.getCode() == 1) {
                model.setMemberCardConfigModelList(ModelConverterUtil.toVos(cardResult.getData(), MemberCardConfigModel.class));
            }

            // 如果有ID，获取物品信息
            if (request.getId() != null && request.getId() > 0) {
                Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId())
                        .and(DBConsts.ID).is(request.getId());
                LeaseItemInfo item = itemInfoRepository.queryOne(criteria);
                if (item != null) {
                    model.setItemInfo(ModelConverterUtil.toVo(item, LeaseItemInfoModel.class));
                    model.setStocks(ModelConverterUtil.toVos(item.getStockAddressList(), StockAddressModel.class));
                }
            }

            return ResponseModel.success(model);
        } catch (Exception ex) {
            logger.error("获取物品详情失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 物品编辑
     * 对应 C# ItemEdit
     *
     * @param request 请求参数
     * @return 编辑数据
     */
    public ResponseModel<ItemDetailDataModel> getItemEdit(ItemDetailRequest request) {
        return getItemDetail(request);
    }

    /**
     * 保存物品
     * 对应 C# ItemSave
     *
     * @param request 请求参数
     * @param user 当前用户
     * @return 响应结果
     */
    public ResponseModel<Void> itemSave(ItemSaveRequest request, CMSUserDTO user) {
        try {
            LeaseItemInfo itemInfo = new LeaseItemInfo();
            if(request.getId() != null && request.getId() > 0){
                Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId())
                        .and(DBConsts.ID).is(request.getId());
                LeaseItemInfo item = itemInfoRepository.queryOne(criteria);
                if(item == null){
                    return ResponseModel.error("未查询到当前物品");
                }
                itemInfo = item.ProxyClass();
            }

            itemInfo.setMallId(request.getMallId());
            itemInfo.setName(request.getName());
            itemInfo.setStatus(request.getStatus() != null ? request.getStatus() : LeaseItemStatus.OutShelves.getValue());
            itemInfo.setAmount(request.getAmount());
            itemInfo.setDateLimitType(request.getDateLimitType());
            itemInfo.setLeaseDateLimit(request.getLeaseDateLimit());
            
            // 图片
            itemInfo.setImage(request.getImage());
            
            // 单人重复租借数
            itemInfo.setLeaseLimit(request.getLeaseLimit());
            
            // 是否开启积分兑换
            itemInfo.setOpenBonusExchange(request.isOpenBonusExchange());
            
            // 会员卡样ID
            itemInfo.setCardLevelAmountList(new ArrayList<>());
            itemInfo.setStockAddressList(new ArrayList<>());

            // 物品租借说明
            itemInfo.setItemRemark(request.getItemRemark());
            
            // 是否开启会员专享配置
            itemInfo.setOpenMemberCardConfig(request.isOpenMemberCardConfig());
            
            // 引导升级页地址
            itemInfo.setUpgradeUrl(request.getUpgradeUrl());
            
            // 排序权重
            itemInfo.setRank(request.getRank() != null ? request.getRank() : 0);
            
            // 是否在列表显示
            itemInfo.setShow(request.isShow());
            
            // 提前关闭预约入口-分钟
            itemInfo.setLeaseTimeLimitNear(request.getLeaseTimeLimitNear() != null ? request.getLeaseTimeLimitNear() : 0);
            
            // 物品报失退货租借机会
            itemInfo.setLossReturned(request.isLossReturned());

            // 处理库存地址列表
            if (request.getStockAddressList() != null && !request.getStockAddressList().isEmpty()) {
                List<StockAddress> stockList = ModelConverterUtil.toVos(request.getStockAddressList(), StockAddress.class);
                itemInfo.setStockAddressList(stockList);
                // 计算库存总和 - itemInfo.StockAddressList.Sum(d => d.Count)
                int totalInventory = stockList.stream()
                        .map(StockAddress::getCount)
                        .filter(Objects::nonNull)
                        .mapToInt(Integer::intValue)
                        .sum();
                itemInfo.setInventory(totalInventory);
                itemInfo.setInventoryCount(totalInventory);
            }

            // 处理租借时间限制
            if (request.getDateLimitType() != null && request.getDateLimitType() == LeaseDateLimitType.FixedTimeInterval.getValue()) {
                // FixedTimeInterval: new TimeSpan((int)LeaseDateLimit, LeaseTimeLimit.Hours, LeaseTimeLimit.Minutes, 0)
                // LeaseTimeLimit 格式可能为 "14.22:00:00"（含天数）或 "22:00:00"（仅时分秒）
                if (request.getLeaseTimeLimit() != null && !request.getLeaseTimeLimit().isEmpty()) {
                    /*
                     * 新方式（推荐）：使用 TimeSpanUtil.parse()
                     * - 支持格式：'d.hh:mm:ss'（如 '14.22:00:00' 表示14天22小时）和 'hh:mm:ss'（如 '22:00:00'）
                     * - 自动识别天数部分，无需手动判断格式
                     * - 代码简洁，复用工具类逻辑
                     */
                    Duration timeLimitDuration = TimeSpanUtil.parse(request.getLeaseTimeLimit());
                    if (timeLimitDuration != null) {
                        int days = request.getLeaseDateLimit() != null ? request.getLeaseDateLimit() : 0;
                        if (days > 0) {
                            timeLimitDuration = timeLimitDuration.plusDays(days);
                        }
                        itemInfo.setLeaseTimeLimit(TimeSpanUtil.format(timeLimitDuration));
                    }
                    /*
                     * 原方式（已废弃）：手动 split 解析
                     * - 仅支持 'hh:mm' 格式，无法处理 'd.hh:mm:ss' 格式
                     * - 当 LeaseTimeLimit 为 '14.22:00:00' 时，会将 '14' 误解析为小时而非天数
                     * - 需要手动处理 'null' 字符串判断，代码冗余
                     * String[] timeParts = request.getLeaseTimeLimit().split(":");
                     * int days = request.getLeaseDateLimit() != null ? request.getLeaseDateLimit() : 0;
                     * int hours = timeParts.length > 0 && !"null".equals(timeParts[0]) ? Integer.parseInt(timeParts[0]) : 0;
                     * int minutes = timeParts.length > 1 && !"null".equals(timeParts[1]) ? Integer.parseInt(timeParts[1]) : 0;
                     * itemInfo.setLeaseTimeLimit(TimeSpanUtil.format(java.time.Duration.ofDays(days).plusHours(hours).plusMinutes(minutes)));
                     */
                }
            } else if (request.getDateLimitType() != null && request.getDateLimitType() == LeaseDateLimitType.EffectiveTime.getValue()) {
                // EffectiveTime: TimeSpan.FromHours(LeaseTimeLimitEF.Value)
                if (request.getLeaseTimeLimitEF() != null) {
                    itemInfo.setLeaseTimeLimit(TimeSpanUtil.format(java.time.Duration.ofHours(request.getLeaseTimeLimitEF().longValue())));
                }
            }

            itemInfo.setUpdatorId(user.getId());
            itemInfo.setUpdator(user.getName());
            itemInfo.setUpdateTime(LocalDateTime.now());
            
            // 处理服务费
            if (request.getServiceCharge() != null) {
                ServiceCharge serviceCharge = new ServiceCharge();
                serviceCharge.setServiceType(request.getServiceCharge().getServiceType());
                serviceCharge.setMoney(request.getServiceCharge().getMoney());
                // 处理不同卡级服务费
                if (request.getServiceCharge().getCardLevelMoneyList() != null) {
                    serviceCharge.setCardLevelMoneyList(ModelConverterUtil.toVos(
                        request.getServiceCharge().getCardLevelMoneyList(),
                        CardLevelMoney.class
                    ));
                }
                itemInfo.setServiceCharge(serviceCharge);
            }
            
            // 处理超时费用
            if (request.getOverTimeMoney() != null) {
                itemInfo.setOverTimeMoney(BigDecimal.valueOf(request.getOverTimeMoney()));
            }
            

            
            // 处理会员卡配置列表
            if (request.getMemberCardConfigList() != null && !request.getMemberCardConfigList().isEmpty()) {
                itemInfo.setMemberCardConfigList(ModelConverterUtil.toVos(request.getMemberCardConfigList(), MemberCardConfig.class));
            } else {
                itemInfo.setMemberCardConfigList(new ArrayList<>());
            }
            
            // 处理押金 使用费 卡级名称列表
            if (request.getCardLevelAmountList() != null && !request.getCardLevelAmountList().isEmpty()) {
                itemInfo.setCardLevelAmountList(ModelConverterUtil.toVos(request.getCardLevelAmountList(), CardLevelMoney.class));
            }else{
                itemInfo.setCardLevelAmountList(new ArrayList<>());
            }


            if (request.getId() == null || request.getId() == 0) {
                // 新增 - if (itemInfo.ID == 0)
                itemInfo.setCreatorId(user.getId());
                itemInfo.setCreator(user.getName());
                itemInfo.setCreateTime(LocalDateTime.now());
                itemInfo.setStatus(LeaseItemStatus.OutShelves.getValue());
                itemInfoRepository.save(itemInfo);
            } else {
                // 更新 - else
                itemInfoRepository.saveEntity(itemInfo);
            }

            return ResponseModel.success(null);
        } catch (Exception ex) {
            logger.error("保存物品失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 修改物品状态
     * 对应 C# ItemOnShelves, ItemOutShelves, ItemDelete
     *
     * @param request 请求参数
     * @param user 当前用户
     * @return 响应结果
     */
    public ResponseModel<Void> itemChangeStatus(ItemStatusRequest request, CMSUserDTO user) {
        try {
            if (request.getID() == null || request.getID() == 0 || request.getMallId() == 0) {
                return ResponseModel.error("参数错误");
            }

            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId())
                    .and(DBConsts.ID).is(request.getID());
            LeaseItemInfo item = itemInfoRepository.queryOne(criteria);
            if (item == null) {
                return ResponseModel.error("物品不存在");
            }
            LeaseItemInfo updateItem = item.ProxyClass();
            updateItem.setStatus(request.getStatus());
            updateItem.setUpdatorId(user.getId());
            updateItem.setUpdator(user.getName());
            updateItem.setUpdateTime(LocalDateTime.now());
            if(request.getStatus() == LeaseItemStatus.Delete.getValue()){
                updateItem.setDel(true);
            }
            itemInfoRepository.saveEntity(updateItem); // 使用save方法

            return ResponseModel.success(null);
        } catch (Exception ex) {
            logger.error("修改物品状态失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 修改物品排序
     * 对应 C# ItemChangeRank
     *
     * @param request 请求参数
     * @param user 当前用户
     * @return 响应结果
     */
    public ResponseModel<Void> itemChangeRank(ItemChangeRankRequest request, CMSUserDTO user) {
        try {
            if (request.getMallId() == 0 || request.getId() == 0 || request.getRank() == null) {
                return ResponseModel.error("参数错误");
            }

            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId())
                    .and(DBConsts.ID).is(request.getId());
            LeaseItemInfo item = itemInfoRepository.queryOne(criteria);
            if (item == null) {
                return ResponseModel.error("物品不存在");
            }
            LeaseItemInfo updateItem = item.ProxyClass();
            updateItem.setRank(request.getRank());
            updateItem.setUpdatorId(user.getId());
            updateItem.setUpdator(user.getName());
            updateItem.setUpdateTime(LocalDateTime.now());
            itemInfoRepository.saveEntity(updateItem); // 使用save方法

            return ResponseModel.success(null);
        } catch (Exception ex) {
            logger.error("修改物品排序失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 修改物品库存
     * 对应 C# ItemChangeInventory
     *
     * @param request 请求参数
     * @param user 当前用户
     * @return 响应结果
     */
    public ResponseModel<Void> itemChangeInventory(ItemChangeInventoryRequest request, CMSUserDTO user) {
        try {
            if (request.getMallId() == 0 || request.getId() == 0 || request.getNum() == null) {
                return ResponseModel.error("参数错误");
            }

            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId())
                    .and(DBConsts.ID).is(request.getId());
            LeaseItemInfo item = itemInfoRepository.queryOne(criteria);
            if (item == null) {
                return ResponseModel.error("物品不存在");
            }
            LeaseItemInfo updateItem = item.ProxyClass();
            updateItem.setInventory(item.getInventory() + request.getNum());
            updateItem.setInventoryCount(item.getInventoryCount() + request.getNum());
            updateItem.setUpdatorId(user.getId());
            updateItem.setUpdator(user.getName());
            updateItem.setUpdateTime(LocalDateTime.now());
            itemInfoRepository.saveEntity(updateItem); // 使用save方法

            return ResponseModel.success(null);
        } catch (Exception ex) {
            logger.error("修改物品库存失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 修改领取点库存
     * 对应 C# ItemChangeStockAddressInventory
     *
     * @param request 请求参数
     * @param user 当前用户
     * @return 响应结果
     */
    public ResponseModel<Void> itemChangeStockAddressInventory(ItemChangeStockAddressInventoryRequest request, CMSUserDTO user) {
        try {
            if (request.getMallId() == 0 || request.getID() == 0 ||
                request.getStockAddressList() == null) {
                return ResponseModel.error("参数错误");
            }

            if (request.getStockAddressList().isEmpty()) {
                return ResponseModel.error("库存地址列表不能为空");
            }

            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId())
                    .and(DBConsts.ID).is(request.getID());
            LeaseItemInfo item = itemInfoRepository.queryOne(criteria);
            if (item == null) {
                return ResponseModel.error("物品不存在");
            }
            LeaseItemInfo updateItem = item.ProxyClass();
            // 计算总库存
            int totalInventory = request.getStockAddressList().stream()
                    .map(StockAddressModel::getCount)
                    .filter(Objects::nonNull)
                    .mapToInt(Integer::intValue)
                    .sum();

            updateItem.setInventory(totalInventory);
            updateItem.setInventoryCount(totalInventory);
            updateItem.setStockAddressList(ModelConverterUtil.toVos(request.getStockAddressList(), StockAddress.class));
            updateItem.setUpdatorId(user.getId());
            updateItem.setUpdator(user.getName());
            updateItem.setUpdateTime(LocalDateTime.now());
            itemInfoRepository.saveEntity(updateItem); // 使用save方法

            return ResponseModel.success(null);
        } catch (Exception ex) {
            logger.error("修改领取点库存失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    // ==================== 订单管理方法 ===================

    /**
     * 订单列表页面
     * 对应 C# OrderList
     *
     * @param request 请求参数
     * @return 列表数据
     */
    public ResponseModel<OrderListDataModel> GetAddressList(BaseMallIdRequest request) {
        try {
            OrderListDataModel model = new OrderListDataModel();
            
            // 查询商场配置
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId());
            LeaseConfig config = configRepository.queryOne(criteria);
            
            // 暂时返回空列表，因为配置类的字段类型不同
            model.setAddressList(new ArrayList<>());
            if(config != null && config.getAddressList() != null && !config.getAddressList().isEmpty()){
                model.setAddressList(ModelConverterUtil.toVos(config.getAddressList(), StockAddressModel.class));
            }

            return ResponseModel.success(model);
        } catch (Exception ex) {
            logger.error("获取订单列表失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 订单列表数据
     * 对应 C# OrderListView
     *
     * @param request 请求参数
     * @return 列表视图数据
     */
    public ResponseModel<Pager<OrderListViewDataModel>> getOrderListView(OrderListRequest request) {
        try {
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId());
            
            // 订单号过滤 - 使用orderNo而不是serialNumber
            if (request.getOrderNo() != null && !request.getOrderNo().isEmpty()) {
                criteria = criteria.and("OrderNo").regex(request.getOrderNo(), "i");
            }
            // 手机号过滤
            if (request.getMobile() != null && !request.getMobile().isEmpty()) {
                criteria = criteria.and("Mobile").is(request.getMobile());
            }
            // 物品名称过滤
            if (request.getLName() != null && !request.getLName().isEmpty()) {
                criteria = criteria.and("LName").regex(request.getLName(), "i");
            }
            // 订单状态过滤
            if (request.getStatus() != null && request.getStatus() > 0) {
                criteria = criteria.and("Status").is(request.getStatus());
            }
            // 领取点过滤 - 使用receivekAddress.AddressId匹配
            if (request.getReceiveAddress() != null && !request.getReceiveAddress().isEmpty()) {
                criteria = criteria.and("ReceivekAddress.AddressId").is(request.getReceiveAddress());
            }
            // 归还地点过滤 - 使用remandAddress.AddressId匹配
            if (request.getRemandAddress() != null && !request.getRemandAddress().isEmpty()) {
                criteria = criteria.and("RemandAddress.AddressId").is(request.getRemandAddress());
            }
            // 会员卡号过滤
            if (request.getCardNo() != null && !request.getCardNo().isEmpty()) {
                criteria = criteria.and("CardNo").is(request.getCardNo());
            }
            // 支付类型过滤
            if (request.getPayType() != null && request.getPayType() > 0) {
                criteria = criteria.and("PayType").is(request.getPayType());
            }
            // 租借时间范围过滤
            if (request.getLeaseTimeStart() != null && request.getLeaseTimeEnd() != null) {
                criteria = criteria.and("LeaseTime").gte(request.getLeaseTimeStart()).lte(request.getLeaseTimeEnd());
            }
            // 支付时间范围过滤
           if (request.getPayTimeStart() != null && request.getPayTimeEnd() != null) {
                criteria = criteria.and("PayTime").gte(request.getPayTimeStart()).lte(request.getPayTimeEnd());
            }
            // 归还时间范围过滤
            if (request.getRemandTimeStart() != null && request.getRemandTimeEnd() != null) {
                criteria = criteria.and("RemandTime").gte(request.getRemandTimeStart()).lte(request.getRemandTimeEnd());
            }
            // 预约时间范围过滤
            if (request.getReservationTimeStart() != null && request.getReservationTimeEnd() != null) {
                criteria = criteria.and("ReservationTime").gte(request.getReservationTimeStart()).lte(request.getReservationTimeEnd());
            }

            var pageRequest = new BasePageRequest();
            pageRequest.setPageIndex(request.getPageIndex());
            pageRequest.setPageSize(request.getPageSize());
            var response = orderRepository.getPageList(criteria, pageRequest, DBConsts.CREATE_TIME, Sort.Direction.DESC, OrderListViewDataModel.class);

            return ResponseModel.success(response);

        } catch (Exception ex) {
            logger.error("获取订单列表数据失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 订单日志
     * 对应 C# OrderLog
     *
     * @param request 请求参数
     * @return 日志列表
     */
    public ResponseModel<List<LeaseOrderRecordLogModel>> getOrderLog(OrderLogRequest request) {
        try {
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId())
                    .and("OrderNo").is(request.getOrderNo());
            
            LeaseOrder orders = orderRepository.queryOne(criteria);
            if (orders == null) {
                return ResponseModel.error("订单不存在");
            }
            
            // 从订单中获取日志
            List<LeaseOrderRecordLog> logs = orders.getLogs();
            List<LeaseOrderRecordLogModel> logModels = ModelConverterUtil.toVos(logs, LeaseOrderRecordLogModel.class);

            return ResponseModel.success(logModels);
        } catch (Exception ex) {
            logger.error("获取订单日志失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }


    /**
     * 获取指定物品ID的库存地点
     * 对应 C# GetLeaseItemStockAddress
     *
     * @param lid 物品ID
     * @return 库存地点列表
     */
    public ResponseModel<List<StockAddressModel>> getLeaseItemStockAddress(Long lid) {
        try {
            // 查询物品信息
            Criteria itemCriteria = Criteria.where(DBConsts.ID).is(lid);
            LeaseItemInfo item = itemInfoRepository.queryOne(itemCriteria);

            if (item == null) {
                return ResponseModel.error("物品不存在");
            }

            // 转换库存地点列表
            List<StockAddressModel> stocks = new ArrayList<>();
            if (item.getStockAddressList() != null) {
                stocks = ModelConverterUtil.toVos(item.getStockAddressList(), StockAddressModel.class);
            }

            return ResponseModel.success(stocks);
        } catch (Exception ex) {
            logger.error("获取物品库存地点失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 获取订单物品库存地点
     * 对应 C# GetLeaseItemOrderStockAddress
     *
     * @param request 请求参数
     * @return 库存地点列表
     */
    public ResponseModel<List<StockAddressModel>> getLeaseItemOrderStockAddress(GetLeaseItemOrderStockAddressRequest request) {
        try {
            // 查询物品地点配置
            Criteria itemCriteria = Criteria.where(DBConsts.ID).is(request.getLid());
            LeaseItemInfo item = itemInfoRepository.queryOne(itemCriteria);

            if (item == null) {
                return ResponseModel.error("物品不存在");
            }

            List<StockAddressModel> stocks = new ArrayList<>();
            if (item.getStockAddressList() != null) {
                stocks = ModelConverterUtil.toVos(item.getStockAddressList(), StockAddressModel.class);
            }

            // 查询商场配置
            Criteria configCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId());
            LeaseConfig config = configRepository.queryOne(configCriteria);

            // 如果配置了领取和归还同一点，则将订单的领取点放到第一个
            if (config != null && config.isSameAddress()) {
                // 查询订单
                Criteria orderCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId())
                        .and("OrderNo").is(request.getOrderNo());
                LeaseOrder order = orderRepository.GetAsync(orderCriteria);

                if (order != null && order.getReceivekAddress() != null) {
                    // 查找领取点在列表中的位置
                    int index = -1;
                    for (int i = 0; i < stocks.size(); i++) {
                        if (stocks.get(i).getAddressId() != null &&
                                stocks.get(i).getAddressId().equals(order.getReceivekAddress().getAddressId())) {
                            index = i;
                            break;
                        }
                    }

                    // 如果找到，将其移动到列表第一个
                    if (index != -1) {
                        StockAddressModel address = stocks.get(index);
                        stocks.remove(index);
                        stocks.add(0, address);
                    }
                }
            }

            return ResponseModel.success(stocks);
        } catch (Exception ex) {
            logger.error("获取订单物品库存地点失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    // ==================== 业务操作方法 ===================

    /**
     * 租借物品
     * 对应 C# LeaseItem
     *
     * @param request 请求参数
     * @param user 当前用户
     * @return 响应结果
     */
    public ResponseModel<Void> leaseItem(LeaseItemRequest request, CMSUserDTO user) {
        try {
            // 获取配置
            Criteria configCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId());
            LeaseConfig config = configRepository.queryOne(configCriteria);
            if (config == null) {
                return ResponseModel.error("配置不存在");
            }

            // 获取订单
            Criteria orderCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId())
                    .and("OrderNo").is(request.getOrderNo());
            LeaseOrder order = orderRepository.GetAsync(orderCriteria);
            if (order == null) {
                return ResponseModel.error("订单不存在");
            }

            // 判断时间
            LocalDateTime tagTime = LocalDateTime.now().minusMinutes((long) (config.getDeliveryDeadline() * 60));
            int orderStatus = order.getStatus();
            
            if (orderStatus == LeaseOrderStatus.Reservation.getValue()) {
                if (order.getCreateTime().isBefore(tagTime)) {
                    return ResponseModel.error("租借到期,不再出借");
                }
            } else if (orderStatus == LeaseOrderStatus.WaitLend.getValue()) {
                if (order.getPayTime().isBefore(tagTime)) {
                    return ResponseModel.error("租借到期,不再出借");
                }
            } else {
                return ResponseModel.error("该订单不支持出借");
            }

            // 更新订单状态为待归还
            order.setStatus(LeaseOrderStatus.WaitRemand.getValue());
            order.getLogs().add(new LeaseOrderRecordLog("后台操作", "确认出借，订单状态变更为:待归还", user.getId(), user.getName()));
            order.setUpdatorId(user.getId());
            order.setUpdator(user.getName());
            orderRepository.LeaseByOrderNoAsync(order);

            return ResponseModel.success(null);
        } catch (Exception ex) {
            logger.error("租借物品失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 核销租借
     * 对应 C# CheckLeaseItem
     *
     * @param request 请求参数
     * @param user 当前用户
     * @return 响应结果
     */
    public ResponseModel<CheckLeaseItemModel> checkLeaseItem(CheckLeaseItemRequest request, CMSUserDTO user) {
        try {
            // 获取配置
            Criteria configCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId());
            LeaseConfig config = configRepository.queryOne(configCriteria);
            if (config == null) {
                return ResponseModel.error("配置不存在");
            }

            // 获取订单
            Criteria orderCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId())
                    .and("OrderNo").is(request.getOrderNo());
            LeaseOrder order = orderRepository.GetAsync(orderCriteria);
            if (order == null) {
                return ResponseModel.error("订单不存在");
            }

            // 判断时间
            LocalDateTime tagTime = LocalDateTime.now().minusMinutes((long) (config.getDeliveryDeadline() * 60));
            int orderStatus = order.getStatus();

            if (orderStatus == LeaseOrderStatus.Reservation.getValue()) {
                if (order.getCreateTime().isBefore(tagTime)) {
                    return ResponseModel.error("租借到期,不再出借");
                }
            } else if (orderStatus == LeaseOrderStatus.WaitLend.getValue()) {
                if (order.getPayTime().isBefore(tagTime)) {
                    return ResponseModel.error("租借到期,不再出借");
                }
            } else {
                return ResponseModel.error("该订单不支持出借");
            }

            // 计算应该归还的时间
            LocalDateTime remandTime = null;
            LocalDateTime now = LocalDateTime.now();
            int dateLimitType = order.getDateLimitType();
            java.time.Duration orderTimeLimit = TimeSpanUtil.parse(order.getLeaseTimeLimit());

            if (dateLimitType == LeaseDateLimitType.FixedTimeInterval.getValue()) {
                // 固定时段模式：计算到当天结束时间
                if (orderTimeLimit != null) {
                    remandTime = now.toLocalDate().atStartOfDay().plusSeconds(orderTimeLimit.getSeconds());
                }
            } else if (dateLimitType == LeaseDateLimitType.EffectiveTime.getValue()) {
                // 有效时长模式：直接加时长
                if (orderTimeLimit != null) {
                    remandTime = now.plusSeconds(orderTimeLimit.getSeconds());
                }
            }

            // 判断是否即将归还（1分钟内）
            CheckLeaseItemModel result = new CheckLeaseItemModel();
            boolean isSoonRemand = remandTime != null &&
                    Duration.between(now, remandTime).toMinutes() <= 1;
            result.setSuccess(true);
            result.setIsSoonRemand(isSoonRemand);

            return ResponseModel.success(result);
        } catch (Exception ex) {
            logger.error("核销租借失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 归还物品
     * 对应 C# RemandItem
     *
     * @param request 请求参数
     * @param user 当前用户
     * @return 响应结果
     */
    public ResponseModel<String> remandItem(RemandItemRequest request, CMSUserDTO user) {
        try {
            // 获取订单
            Criteria orderCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId())
                    .and("OrderNo").is(request.getOrderNo());
            LeaseOrder order = orderRepository.GetAsync(orderCriteria);
            if (order == null) {
                return ResponseModel.error("订单不存在");
            }

            // 判断状态
            if (order.getStatus() == LeaseOrderStatus.WaitUFPay.getValue()
                    || order.getStatus() == LeaseOrderStatus.Refunding.getValue()
                    || order.getStatus() == LeaseOrderStatus.Success.getValue()) {
                return ResponseModel.error("当前订单已完结，请勿重复操作");
            }

            // 判断是否可以归还
            if (order.getStatus() != LeaseOrderStatus.TimeOutWaitRemand.getValue()
                    && order.getStatus() != LeaseOrderStatus.WaitRemand.getValue()) {
                return ResponseModel.error("该订单不支持做归还操作");
            }

            // 获取配置
            Criteria configCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId());
            LeaseConfig config = configRepository.queryOne(configCriteria);
            
            // 获取物品信息
            Criteria itemCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId()).and(DBConsts.ID).is(order.getLid());
            LeaseItemInfo leaseItemInfo = itemInfoRepository.queryOne(itemCriteria);

            // 计算费用
            LocalDateTime now = LocalDateTime.now();
            BigDecimal useMoney = BigDecimal.ZERO;
            int serviceType = 0; // 0:按次, 1:按时长(元/半小时)
            
            if (order.getServiceCharge() != null) {
                useMoney = order.getServiceCharge().getMoney() != null ? order.getServiceCharge().getMoney() : BigDecimal.ZERO;
                serviceType = order.getServiceCharge().getServiceType();
            }
            
            // 按时长计算使用费
            if (serviceType == 1 && order.getLeaseTime() != null && order.getServiceCharge() != null && order.getServiceCharge().getMoney() != null) {
                double useTimeMinutes = Duration.between(order.getLeaseTime(), now).toMinutes() / 30.0;
                useMoney = BigDecimal.valueOf(useTimeMinutes).multiply(order.getServiceCharge().getMoney());
            }

            BigDecimal totalMoney = useMoney;

            // 判断超时费
            if (order.getRemandLimitTime() != null && now.isAfter(order.getRemandLimitTime())) {
                double overtimeMinutes = Duration.between(order.getRemandLimitTime(), now).toMinutes() / 30.0;
                BigDecimal overTime = BigDecimal.valueOf(overtimeMinutes).setScale(0, RoundingMode.UP);
                
                if (overtimeMinutes <= 1.0) {
                    overTime = BigDecimal.valueOf(overtimeMinutes).setScale(0, RoundingMode.DOWN);
                }
                
                if (leaseItemInfo != null && leaseItemInfo.getOverTimeMoney() != null) {
                    BigDecimal overMoney = overTime.multiply(leaseItemInfo.getOverTimeMoney()).setScale(2, RoundingMode.HALF_UP);
                    totalMoney = useMoney.add(overMoney);
                }
            }

            // 设置归还地址
            StockAddress remandAddress = new StockAddress();
            remandAddress.setAddressId(request.getAddressId());
            order.setRemandAddress(remandAddress);
            order.setRemandTime(LocalDateTime.now());
            order.setUpdatorId(user.getId());
            order.setUpdator(user.getName());

            // 已归还，待支付
            if (totalMoney.compareTo(BigDecimal.ZERO) > 0) {
                // 修改订单状态
                order.setStatus(LeaseOrderStatus.WaitUFPay.getValue());
                order.setUfAmount(totalMoney.doubleValue());
                order.getLogs().add(new LeaseOrderRecordLog("后台操作", "确认归还，订单状态变更为:已归还，待支付使用费", user.getId(), user.getName()));

                // 费用大于0，只更新归还地址信息，不更新库存
                // 对应 C# 代码：await LeaseBusiness.RemandUpdateOrderRemandAddress(config, order, addressId);
                remandUpdateOrderRemandAddress(order, request.getAddressId());

                // 归还物品
                orderRepository.RemandByOrderNoAsync(order);

                return ResponseModel.success("请提醒用户手机端支付租借使用费");

            } else {
                // 无费用直接完结订单
                order.getLogs().add(new LeaseOrderRecordLog("后台操作", "确认归还，无使用费，直接完结订单", user.getId(), user.getName()));

                // 存在支付信息，退押金
                if (order.getPayOrderId() != null && !order.getPayOrderId().isEmpty()) {
                    // 退款
                    order.setStatus(LeaseOrderStatus.Refunding.getValue());
                    String refundOrderID = "ZJ_refund_" + order.getOrderNo();
                    order.setRefundOrderId(refundOrderID);
                    order.getLogs().add(new LeaseOrderRecordLog("后台操作", "确认归还，订单状态变更为:退款中", user.getId(), user.getName()));

                    // 调用支付服务退款
                    RefundRequest refundRequest = new RefundRequest();
                    refundRequest.Amount = order.getAmount();
                    refundRequest.OperatorName = user.getName();
                    refundRequest.OperatorUserId = user.getId();
                    refundRequest.OrderNo = order.getPayOrderId();
                    refundRequest.RefundDes = "订单完成,退还押金";
                    refundRequest.RefundNo = refundOrderID;

                    var refundRes = payServiceClient.createRefund(refundRequest);

                    if (refundRes.getCode() == 1) {
                        // 退款成功
                        order.setRefundTime(LocalDateTime.now());
                        orderRepository.Refund(order);
                    } else {
                        // 退款失败
                        order.setStatus(LeaseOrderStatus.RefundFailed.getValue());
                        order.getLogs().add(new LeaseOrderRecordLog("后台操作",
                            "退款失败，订单状态变更为:退款失败，" + refundRes.getCode() + ":" + refundRes.getMessage(),
                            user.getId(), user.getName()));
                        orderRepository.RefundFaild(order);

                        // 更新库存
                        revertStock(config, order, request.getAddressId());

                        // 归还物品
                        orderRepository.RemandByOrderNoAsync(order);

                        // 发送归还退押金通知
                        if (order.getPayOrderId() != null && !order.getPayOrderId().isEmpty()) {
                            sendMessage(config, order, LeaseRemindType.Remand);
                        }

                        return ResponseModel.error(refundRes.getMessage());
                    }
                    // 退款回调需处理归还时的退款
                } else {
                    order.setStatus(LeaseOrderStatus.Success.getValue());
                    order.getLogs().add(new LeaseOrderRecordLog("后台操作", "确认归还，订单状态变更为:已完成", user.getId(), user.getName()));
                }

                // 更新库存
                revertStock(config, order, request.getAddressId());

                // 归还物品
                orderRepository.RemandByOrderNoAsync(order);

                // 发送归还退押金通知
                if (order.getPayOrderId() != null && !order.getPayOrderId().isEmpty()) {
                    sendMessage(config, order, LeaseRemindType.Remand);
                }

                return ResponseModel.success(null);
            }
        } catch (Exception ex) {
            logger.error("归还物品失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 逾期处理 - 强制退押金
     * 对应 C# OverItem
     * 不考虑是否已支付使用费
     *
     * @param request 请求参数
     * @param user 当前用户
     * @return 响应结果
     */
    public ResponseModel<Void> overItem(OverItemRequest request, CMSUserDTO user) {
        try {
            // 获取配置
            Criteria configCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId());
            LeaseConfig config = configRepository.queryOne(configCriteria);

            // 获取订单
            Criteria orderCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId())
                    .and("OrderNo").is(request.getOrderNo());
            LeaseOrder order = orderRepository.GetAsync(orderCriteria);
            if (order == null) {
                return ResponseModel.error("订单不存在");
            }

            // 判断状态 - 必须是已归还待支付使用费状态
            if (order.getStatus() != LeaseOrderStatus.WaitUFPay.getValue()) {
                return ResponseModel.error("该订单不支持做强制退押金操作");
            }

            order.setUpdatorId(user.getId());
            order.setUpdator(user.getName());

            // 存在支付信息，退押金
            if (order.getPayOrderId() != null && !order.getPayOrderId().isEmpty()) {
                // 退款
                order.setStatus(LeaseOrderStatus.Refunding.getValue());
                String refundOrderID = "ZJ_refund_" + order.getOrderNo();
                order.setRefundOrderId(refundOrderID);
                order.getLogs().add(new LeaseOrderRecordLog("后台操作", "强制退押金，订单状态变更为:退款中", user.getId(), user.getName()));

                // 调用支付服务退款
                RefundRequest refundRequest = new RefundRequest();
                refundRequest.Amount = order.getAmount();
                refundRequest.OperatorName = user.getName();
                refundRequest.OperatorUserId = user.getId();
                refundRequest.OrderNo = order.getPayOrderId();
                refundRequest.RefundDes = "强制退还押金";
                refundRequest.RefundNo = refundOrderID;

                var refundRes = payServiceClient.createRefund(refundRequest);

                if (refundRes.getCode() == 1) {
                    // 退款成功
                    order.setRefundTime(LocalDateTime.now());
                    orderRepository.Refund(order);
                } else {
                    // 退款失败
                    order.setStatus(LeaseOrderStatus.RefundFailed.getValue());
                    order.getLogs().add(new LeaseOrderRecordLog("后台操作",
                        "退款失败，订单状态变更为:退款失败，" + refundRes.getCode() + ":" + refundRes.getMessage(),
                        user.getId(), user.getName()));
                    orderRepository.RefundFaild(order);

                    // 更新库存
                    revertStock(config, order, null);

                    // 发送归还退押金通知
                    if (order.getPayOrderId() != null && !order.getPayOrderId().isEmpty()) {
                        sendMessage(config, order, LeaseRemindType.Remand);
                    }

                    return ResponseModel.error(refundRes.getMessage());
                }
                // 退款回调需处理归还时的退款
            } else {
                // 无退款，直接成功
                order.setStatus(LeaseOrderStatus.Success.getValue());
                order.getLogs().add(new LeaseOrderRecordLog("后台操作", "强制退押金，订单状态变更为:已完成", user.getId(), user.getName()));
                orderRepository.ChangeStatusByOrderNoAsync(order);
            }

            // 更新库存
            revertStock(config, order, null);

            // 发送归还退押金通知
            if (order.getPayOrderId() != null && !order.getPayOrderId().isEmpty()) {
                sendMessage(config, order, LeaseRemindType.Remand);
            }

            return ResponseModel.success(null);
        } catch (Exception ex) {
            logger.error("逾期处理失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 丢失处理 - 物品遗失操作
     * 对应 C# LossItem
     *
     * @param request 请求参数
     * @param user 当前用户
     * @return 响应结果
     */
    public ResponseModel<Void> lossItem(LossItemRequest request, CMSUserDTO user) {
        try {
            // 获取配置
            Criteria configCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId());
            LeaseConfig config = configRepository.queryOne(configCriteria);

            // 获取订单
            Criteria orderCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId())
                    .and("OrderNo").is(request.getOrderNo());
            LeaseOrder order = orderRepository.GetAsync(orderCriteria);
            if (order == null) {
                return ResponseModel.error("订单不存在");
            }

            // 判断状态
            if (order.getStatus() != LeaseOrderStatus.TimeOutWaitRemand.getValue()
                    && order.getStatus() != LeaseOrderStatus.WaitRemand.getValue()) {
                return ResponseModel.error("该订单不支持做遗失操作");
            }

            // 设置遗失备注和状态
            order.setLossRemark(request.getLossRemark());
            order.setStatus(LeaseOrderStatus.Loss.getValue());
            order.getLogs().add(new LeaseOrderRecordLog("后台操作", "遗失备注:" + order.getLossRemark() + "，订单状态变更为:已完成", user.getId(), user.getName()));
            order.setUpdatorId(user.getId());
            order.setUpdator(user.getName());

            // 更新订单状态
            orderRepository.ChangeStatusByOrderNoAsync(order);

            // 更新租借数量表 - 释放之前锁定的租借数量
            revertStockByBookStatistics(config, order);

            return ResponseModel.success(null);
        } catch (Exception ex) {
            logger.error("丢失处理失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 手动退款
     * 对应 C# Refund
     *
     * @param request 请求参数
     * @param user 当前用户
     * @return 响应结果
     */
    public ResponseModel<Void> refund(ManualRefundRequest request, CMSUserDTO user) {
        try {
            // 获取订单
            Criteria orderCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId())
                    .and("OrderNo").is(request.getOrderNo());
            LeaseOrder order = orderRepository.GetAsync(orderCriteria);
            if (order == null) {
                return ResponseModel.error("订单不存在");
            }

            // 检查订单状态
            int orderStatus = order.getStatus();
            if (orderStatus == LeaseOrderStatus.Refunding.getValue()) {
                return ResponseModel.error("退款中，无法重复申请");
            }
            if (orderStatus != LeaseOrderStatus.RefundFailed.getValue()) {
                return ResponseModel.error("该笔订单无法退款");
            }

            // 设置状态为退款中
            order.setStatus(LeaseOrderStatus.Refunding.getValue());
            order.setUpdatorId(user.getId());
            order.setUpdator(user.getName());

            // 退款单号结构 "ZJ_refund_" + LeaseOrder.OrderNo
            // 重试的退款单号结构 "ZJ_refund_" + LeaseOrder.OrderNo + "_" + 增量
            String oldRefundOrderID = order.getRefundOrderId();
            String newRefundOrderID;

            if (oldRefundOrderID == null || oldRefundOrderID.isEmpty()) {
                newRefundOrderID = "ZJ_refund_" + order.getOrderNo();
            } else {
                // 解析旧退款单号，生成新退款单号
                String[] parts = oldRefundOrderID.split("_");
                if (parts.length < 4) {
                    newRefundOrderID = oldRefundOrderID + "_1";
                } else {
                    try {
                        int retryCount = Integer.parseInt(parts[3]);
                        parts[3] = String.valueOf(retryCount + 1);
                        newRefundOrderID = String.join("_", parts);
                    } catch (NumberFormatException e) {
                        newRefundOrderID = oldRefundOrderID + "_1";
                    }
                }
            }

            order.setRefundOrderId(newRefundOrderID);
            order.getLogs().add(new LeaseOrderRecordLog("后台操作", "手动退款，订单状态变更为:退款中，旧退款单号：" + oldRefundOrderID,
                    user.getId(), user.getName()));

            // 调用支付服务退款
            RefundRequest refundRequest = new RefundRequest();
            refundRequest.Amount = order.getAmount();
            refundRequest.OperatorName = user.getName();
            refundRequest.OperatorUserId = user.getId();
            refundRequest.OrderNo = order.getPayOrderId();
            refundRequest.RefundDes = "退款失败，手动退款";
            refundRequest.RefundNo = newRefundOrderID;

            var refundRes = payServiceClient.createRefund(refundRequest);

            if (refundRes.getCode() == 1) {
                // 退款成功
                order.setRefundTime(LocalDateTime.now());
                orderRepository.Refund(order);
                return ResponseModel.success(null);
            } else {
                // 退款失败
                order.setStatus(LeaseOrderStatus.RefundFailed.getValue());
                order.getLogs().add(new LeaseOrderRecordLog("后台操作",
                    "手动退款失败，订单状态变更为:退款失败，" + refundRes.getCode() + ":" + refundRes.getMessage(),
                    user.getId(), user.getName()));
                orderRepository.RefundFaild(order);
                return ResponseModel.error(refundRes.getMessage());
            }
            // 退款回调需单独处理归还时的退款，默认为取消订单的退款
        } catch (Exception ex) {
            logger.error("退款失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 检查物品地址 - 查询当前地址是否有未完结订单
     * 对应 C# CheckItemAddress
     *
     * @param request 请求参数
     * @return 检查结果
     */
    public ResponseModel<String> checkItemAddress(CheckItemAddressRequest request) {
        try {
            // 参数校验
            if (request.getMallId() == 0 || request.getLid() == 0 ||
                request.getAddressID() == null || request.getAddressID().trim().isEmpty()) {
                return ResponseModel.error("参数错误");
            }
            
            // 查询物品信息
            Criteria itemCriteria = Criteria.where(DBConsts.ID).is(request.getLid())
                    .and(DBConsts.MAll_ID).is(request.getMallId());
            LeaseItemInfo item = itemInfoRepository.queryOne(itemCriteria);
            
            if (item == null) {
                // C# 版本返回 success: false，不返回 msg
                return ResponseModel.error("未查到物品");
            }

            if(item.getStatus() != LeaseItemStatus.OutShelves.getValue()){
                // C# 版本返回 success: true，msg: "当前物品状态异常"
                return ResponseModel.success("当前物品状态异常");
            }

            // 调用业务层方法检查当前地址是否有未完结订单
            List<LeaseOrder> orderList = orderRepository.GetListByAddressAsync(
                request.getMallId(),
                request.getLid(),
                request.getAddressID()
            );
            
            boolean hasUnfinishedOrder = orderList != null && !orderList.isEmpty();
            if(hasUnfinishedOrder){
                return ResponseModel.success("");
            }
            return ResponseModel.error("");
            
        } catch (Exception ex) {
            logger.error("检查物品地址失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    // ==================== 辅助方法 ===================

    /**
     * 生成订单编号
     */
    private String generateSerialNumber() {
        return "LEASE" + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS"));
    }

    /**
     * 检查并发送库存提醒
     */
    private void checkAndSendReminder(long mallId, LeaseItemInfo item, LeaseConfig config) {
        try {
            // 检查库存是否低于阈值
            if (config != null && item.getInventory() <= config.getInventoryLowNum()) {
                // TODO: 根据实际的SendMessageRequest和MessageCenterClient API实现
                logger.warn("物品【" + item.getName() + "】库存不足，当前库存：" + item.getInventory());
                // 暂时不发送消息，等待API确认
            }
        } catch (Exception ex) {
            logger.error("发送库存提醒失败", ex);
        }
    }

    /**
     * 租借流程 - 恢复库存
     * 对应 C# 代码：RevertStock
     *
     * @param config 租借配置
     * @param order 订单
     * @param addressId 归还地址ID
     */
    private void revertStock(LeaseConfig config, LeaseOrder order, String addressId) {
        try {
            // 增加库存
            itemInfoRepository.IncInventory(order.getLid(), order.getNum(), addressId);

            // 更新订单的归还地址
            Criteria itemCriteria = Criteria.where(DBConsts.MAll_ID).is(order.getMallId())
                    .and(DBConsts.ID).is(order.getLid());
            LeaseItemInfo leaseItem = itemInfoRepository.queryOne(itemCriteria);

            // 归还点
            if (addressId != null && leaseItem != null && leaseItem.getStockAddressList() != null && !leaseItem.getStockAddressList().isEmpty()) {
                StockAddress addressInfo = leaseItem.getStockAddressList().stream()
                        .filter(addr -> addressId.equals(addr.getAddressId()))
                        .findFirst()
                        .orElse(null);
                // 记录归还点
                if (addressInfo != null) {
                    order.setRemandAddress(addressInfo);
                    updateOrderRemandAddress(order);
                }
            }

            // 租借总数限制
            if (config != null && config.getLeaseCountLimit() > 0) {
                bookRepository.UpdateAllBookCount(order.getMallId(), order.getUid(), -order.getNum());
            }

            // 租借数量限制
            if (leaseItem != null && leaseItem.getLeaseLimit() > 0) {
                bookRepository.UpdateBookCount(order.getMallId(), order.getLid(), order.getUid(), -order.getNum());
            }
        } catch (Exception ex) {
            logger.error("恢复库存失败", ex);
        }
    }

    /**
     * 强制归还 - 恢复租借数量表 - 释放之前锁定的租借数量
     * 对应 C# 代码：RevertStockByBookStatistics
     *
     * @param config 租借配置
     * @param order 订单
     */
    private void revertStockByBookStatistics(LeaseConfig config, LeaseOrder order) {
        try {
            if (order.getLid() > 0) {
                Criteria itemCriteria = Criteria.where(DBConsts.MAll_ID).is(order.getMallId())
                        .and(DBConsts.ID).is(order.getLid());
                LeaseItemInfo leaseItem = itemInfoRepository.queryOne(itemCriteria);

                if (leaseItem != null && leaseItem.isLossReturned()) {
                    // 租借总数限制
                    if (config != null && config.getLeaseCountLimit() > 0) {
                        bookRepository.UpdateAllBookCount(order.getMallId(), order.getUid(), -order.getNum());
                    }
                    // 租借数量限制
                    if(leaseItem.getLeaseLimit() > 0) {
                        bookRepository.UpdateBookCount(order.getMallId(), order.getLid(), order.getUid(), -order.getNum());
                    }
                }
            }
        } catch (Exception ex) {
            logger.error("恢复租借数量表失败", ex);
        }
    }

    /**
     * 单独记录归还点，不归还库存
     * 对应 C# 代码：RemandUpdateOrderRemandAddress
     *
     * @param order 订单
     * @param addressId 归还地址ID
     */
    private void remandUpdateOrderRemandAddress(LeaseOrder order, String addressId) {
        try {
            Criteria itemCriteria = Criteria.where(DBConsts.MAll_ID).is(order.getMallId())
                    .and(DBConsts.ID).is(order.getLid());
            LeaseItemInfo leaseItem = itemInfoRepository.queryOne(itemCriteria);

            // 归还点
            if (leaseItem != null && leaseItem.getStockAddressList() != null && !leaseItem.getStockAddressList().isEmpty()) {
                StockAddress addressInfo = leaseItem.getStockAddressList().stream()
                        .filter(addr -> addressId.equals(addr.getAddressId()))
                        .findFirst()
                        .orElse(null);
                // 记录归还点
                if (addressInfo != null) {
                    order.setRemandAddress(addressInfo);
                    updateOrderRemandAddress(order);
                }
            }
        } catch (Exception ex) {
            logger.error("更新归还地址失败", ex);
        }
    }

    /**
     * 更新订单归还地址
     * 对应 C# 代码：RemandUpdateOrderRemandAddressAsync
     *
     * @param order 订单
     */
    private void updateOrderRemandAddress(LeaseOrder order) {
        try {
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(order.getMallId())
                    .and("OrderNo").is(order.getOrderNo());

            Update update = new Update()
                    .set("RemandAddress", order.getRemandAddress())
                    .set("RemandTime", LocalDateTime.now())
                    .set("UpdateTime", LocalDateTime.now());

            orderRepository.getMongoTemplate().updateFirst(new Query(criteria), update, LeaseOrder.class);
        } catch (Exception ex) {
            logger.error("更新订单归还地址失败", ex);
        }
    }

    /**
     * 发送消息
     * 对应 C# 代码：SendMessage
     *
     * @param leaseConfig 租借配置
     * @param order 订单
     * @param type 消息类型
     */
    private void sendMessage(LeaseConfig leaseConfig, LeaseOrder order, LeaseRemindType type) {
        try {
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
                case Remand:
                    // 已归还
                    businessNodeId = "LeaseRemand";
                    break;
                default:
                    return;
            }

            // 需支付押金时，预约时间同步为支付时间
            if (leaseConfig != null && !leaseConfig.isOnlyReservation()) {
                order.setReservationTime(order.getPayTime());
            }

            // 基础参数字典
            Map<String, String> parameters = new HashMap<>();
            parameters.put("LName", order.getLName());
            parameters.put("Address", leaseConfig != null ? leaseConfig.getAddress() : "");
            parameters.put("OrderNo", order.getOrderNo());
            parameters.put("OrderTime", order.getCreateTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            if (order.getReservationTime() != null) {
                parameters.put("ReservationTime", order.getReservationTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                // 提货截止时间
                if (leaseConfig != null) {
                    LocalDateTime leaseLimitTime = order.getReservationTime().plusMinutes((long)(leaseConfig.getDeliveryDeadline() * 60));
                    parameters.put("LeaseLimitTime", leaseLimitTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                }
            }
            if (order.getLeaseTime() != null) {
                parameters.put("LeaseTime", order.getLeaseTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            }
            if (order.getRemandLimitTime() != null) {
                parameters.put("RemandLimitTime", order.getRemandLimitTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            }
            // 归还时间
            if (order.getRemandTime() != null) {
                parameters.put("RemandTime", order.getRemandTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            }

            // 构建消息请求
            SendMessageRequest messageRequest =
                new SendMessageRequest();
            messageRequest.MallId = order.getMallId();
            messageRequest.Module = businessModuleId;
            messageRequest.Event = businessNodeId;
            
            UserAuth userAuth =
                new UserAuth();
            userAuth.UserId = order.getUid();
            userAuth.Mobile = order.getMobile();
            messageRequest.UserAuth = userAuth;
            
            OrderCollection orderCollection =
                new OrderCollection();
            orderCollection.BusinessId = order.getOrderNo();
            orderCollection.RelationId = String.valueOf(order.getId());
            messageRequest.Order = orderCollection;
            
            messageRequest.Parameters = parameters;

            // 异步发送消息
            CompletableFuture.runAsync(() -> {
                try {
                    messageServiceClient.sendMessage(messageRequest);
                } catch (Exception ex) {
                    logger.error("发送消息失败", ex);
                }
            });
        } catch (Exception ex) {
            logger.error("发送消息失败", ex);
        }
    }


    public ResponseModel<List<MemberCardConfigModel>> getResult(BaseMallIdRequest request) {

        // 获取会员卡配置
        GetMemberCardConfigRequest bonusRequest = new GetMemberCardConfigRequest();
        bonusRequest.setMallId(request.getMallId());
        var cardResult = userServiceClient.GetMemberCardConfig(bonusRequest);
        if (cardResult != null && cardResult.getCode() == 1) {
            var result = ModelConverterUtil.toVos(cardResult.getData(), MemberCardConfigModel.class);
            return ResponseModel.success(result);
        }
        return ResponseModel.error("未查询到会员卡信息");
    }

}