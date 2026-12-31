package com.jd.mallcoo.tuan.api.core.service;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.api.contract.dto.CategoryDto;
import com.jd.mallcoo.tuan.api.contract.dto.TuanBuyLimitDto;
import com.jd.mallcoo.tuan.api.contract.dto.TuanLabelItem;
import com.jd.mallcoo.tuan.api.contract.dto.TuanListModelItem;
import com.jd.mallcoo.tuan.api.contract.request.GetTuanByShopRequest;
import com.jd.mallcoo.tuan.api.contract.request.GetTuanListRequest;
import com.jd.mallcoo.tuan.api.contract.response.TuanListByShopModel;
import com.jd.mallcoo.tuan.api.contract.response.TuanModelListItem;
import com.jd.mallcoo.tuan.api.core.repository.mongo.TuanRepository;
import com.jd.mallcoo.tuan.api.core.repository.redis.UserBuyCountRepository;
import com.jd.mallcoo.tuan.common.cache.RedisService;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.task.TaskConstant;
import com.jd.mallcoo.tuan.common.task.TaskInfo;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.jd.mallcoo.tuan.pojo.mongo.model.Remark;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.Duration;
import java.time.LocalDateTime;
import java.time.ZoneId;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.concurrent.TimeUnit;

@Service
public class TuanService {

    private final static Logger log = LoggerFactory.getLogger(TuanService.class);

    @Autowired
    private TuanRepository tuanRepository;
    @Autowired
    private UserBuyCountRepository userBuyCountRepository;
    @Autowired
    private RedissonClient redissonClient;
    @Autowired
    private RedisService redisService;
    @Autowired
    private TaskCenter taskCenter;

    /**
     * 根据条件查询
     *
     * @param request      入参
     * @param categoryDtos 分类列表
     * @return 团购列表响应
     */
    public ResultVO<TuanModelListItem> getTuanList(GetTuanListRequest request, List<CategoryDto> categoryDtos) {
        TuanModelListItem item = new TuanModelListItem();
        if (request == null || request.getMallID() < 1) {
            return ResultVOUtil.fail(CodeEnum.SYSTEM_PARAM_ERROR);
        }

        List<TuanOffer> tuanList = tuanRepository.getTuanOfferList(request.getMallID(), request.getCategoryID(), request.getSearchType(), request.getName(), request.getTuanType(), request.getShowType(), request.getTuanSort(), request.getPageIndex(), request.getPageSize());
        if (tuanList == null || tuanList.isEmpty()) {
            return ResultVOUtil.success(item);
        }

        item.setTuanListModelItems(getListModelItems(tuanList, categoryDtos));
        return ResultVOUtil.success(item);
    }

    private List<TuanListModelItem> getListModelItems(List<TuanOffer> tuanOffers, List<CategoryDto> categoryDtos) {
        List<TuanListModelItem> list = new ArrayList<>();
        for (TuanOffer item : tuanOffers) {
            TuanListModelItem model = new TuanListModelItem();
            model.setId(item.getId());
            model.setName(item.getName());
            model.setType(item.getType());
            model.setCategoryName("");
            model.setStartTime(item.getBeginTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            model.setStarTimeStamp(item.getBeginTime().atZone(ZoneId.systemDefault()).toEpochSecond());
            model.setEndTime(item.getEndTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            model.setEndTimeStamp(item.getEndTime().atZone(ZoneId.systemDefault()).toEpochSecond());
            model.setMarketPrice(item.getMarketPrice());
            model.setPrice(item.getPrice());
            model.setBigImage(item.getBigImage());
            model.setSmallImage(item.getSmallImage());
            model.setTuanStatus(item.getBeginTime().isAfter(LocalDateTime.now()) ? 1 : (item.getEndTime().isBefore(LocalDateTime.now()) ? 3 : 2));
            model.setRemarks(new ArrayList<>());

            if (item.getRemarks() != null && !item.getRemarks().isEmpty()) {
                List<Remark> orderRemarks = item.getRemarks().stream()
                        .sorted((a, b) -> Integer.compare(b.getOrder(), a.getOrder()))
                        .toList();
                for (Remark remarkLabel : orderRemarks) {
                    TuanLabelItem labelItem = new TuanLabelItem();
                    labelItem.setText(remarkLabel.getText());
                    labelItem.setOrder(remarkLabel.getOrder());
                    model.getRemarks().add(labelItem);
                }
            }

            if (item.getType() == TuanType.Group.getCode()) {
                model.setPrice(item.getGroupPrice());
            }

            if (categoryDtos != null && !categoryDtos.isEmpty()) {
                categoryDtos.stream()
                        .filter(x -> x.getId().equals(item.getCategoryId()))
                        .findFirst().ifPresent(categoryEn -> model.setCategoryName(categoryEn.getName()));
            }
            list.add(model);
        }
        return list;
    }

    /**
     * 获取用户购买限制
     */
    public TuanBuyLimitDto getTuanUserBuyLimit(TuanOffer tuan, long userId) {
        TuanBuyLimitDto buyLimitDto = new TuanBuyLimitDto();
        buyLimitDto.setOpenLimit(false);

        //是否开启全局限购
        boolean isOpenLimit = false;
        //是否开启周期性限购
        boolean isOpenCyclicBuyLimit = false;
        //可购买数量
        int canBuyQuantity = 0;
        //限购数量
        int buyLimitQuantity = 0;
        //周期性限购数量
        int cyclicQuantity = 0;

        //是否开启单笔限购
        boolean isOpenSingleBuyLimit;

        if (tuan.getBuyLimitParams() != null) {
            isOpenLimit = tuan.getBuyLimitParams().getGeneralBuyLimit() > 0;
            //全局限购
            if (isOpenLimit) {
                buyLimitDto.setBuyLimitType(BuyLimitType.General.getCode());
                buyLimitQuantity = tuan.getBuyLimitParams().getGeneralBuyLimit();
                if (userId > 0) {
                    int userBuyCount = userBuyCountRepository.getBuyCount(tuan.getId(), userId);
                    int maxbuyQuantity = buyLimitQuantity - userBuyCount;
                    canBuyQuantity = Math.max(maxbuyQuantity, 0);
                } else {
                    canBuyQuantity = buyLimitQuantity;
                }
                if (canBuyQuantity <= 0) {
                    buyLimitDto.setOpenLimit(isOpenLimit);
                    buyLimitDto.setBuyableQuantity(canBuyQuantity);
                    buyLimitDto.setBuyLimitQuantity(buyLimitQuantity);
                    return buyLimitDto;
                }
            }
            if (tuan.getBuyLimitParams().getDayBuyLimit() > 0) {
                buyLimitDto.setBuyLimitType(BuyLimitType.Day.getCode());
                isOpenCyclicBuyLimit = true;
                cyclicQuantity = tuan.getBuyLimitParams().getDayBuyLimit();
            } else if (tuan.getBuyLimitParams().getWeekBuyLimit() > 0) {
                buyLimitDto.setBuyLimitType(BuyLimitType.Week.getCode());
                isOpenCyclicBuyLimit = true;
                cyclicQuantity = tuan.getBuyLimitParams().getWeekBuyLimit();
            } else if (tuan.getBuyLimitParams().getMonthBuyLimit() > 0) {
                buyLimitDto.setBuyLimitType(BuyLimitType.Month.getCode());
                isOpenCyclicBuyLimit = true;
                cyclicQuantity = tuan.getBuyLimitParams().getMonthBuyLimit();
            }
            //周期性限购
            if (isOpenCyclicBuyLimit) {
                //周期性可购买数量
                int cyclicBuyableQuantity = 0;

                if (userId > 0) {
                    //用户已购买数量
                    int userBuyCount = userBuyCountRepository.getTuanUserBuyCount(tuan.getId(), userId, cyclicQuantity, CommonEnum.getEnum(buyLimitDto.getBuyLimitType(), BuyLimitType.class));
                    int maxbuyQuantity = cyclicQuantity - userBuyCount;
                    cyclicBuyableQuantity = Math.max(maxbuyQuantity, 0);
                }
                //开启全局限购
                if (isOpenLimit) {
                    //周期性限购和全局限购两者取最小值
                    if (cyclicBuyableQuantity < canBuyQuantity) {
                        canBuyQuantity = cyclicBuyableQuantity;
                        buyLimitQuantity = cyclicQuantity;
                    } else {
                        buyLimitDto.setBuyLimitType(BuyLimitType.General.getCode());
                    }
                } else {
                    isOpenLimit = true;
                    buyLimitQuantity = cyclicQuantity;
                    canBuyQuantity = cyclicBuyableQuantity;
                }
            }
            //如果开启了单次限购
            isOpenSingleBuyLimit = tuan.getBuyLimitParams().getSingleBuyLimit() > 0;
            if (isOpenSingleBuyLimit) {
                if (isOpenLimit) {
                    //单次限购和之前得全局限量购或者周期性限购比较，取最小值
                    if (tuan.getBuyLimitParams().getSingleBuyLimit() < canBuyQuantity) {
                        canBuyQuantity = tuan.getBuyLimitParams().getSingleBuyLimit();
                        buyLimitQuantity = tuan.getBuyLimitParams().getSingleBuyLimit();
                        buyLimitDto.setBuyLimitType(BuyLimitType.SingleBuyLimit.getCode());
                    }
                } else {
                    canBuyQuantity = tuan.getBuyLimitParams().getSingleBuyLimit();
                    buyLimitQuantity = tuan.getBuyLimitParams().getSingleBuyLimit();
                    buyLimitDto.setBuyLimitType(BuyLimitType.SingleBuyLimit.getCode());
                }
            }
        }
        buyLimitDto.setOpenLimit(isOpenLimit);
        buyLimitDto.setBuyableQuantity(canBuyQuantity);
        buyLimitDto.setBuyLimitQuantity(buyLimitQuantity);
        return buyLimitDto;
    }

    /**
     * 查询商场的商家下是否存在有效的团购
     *
     * @param request 请求参数
     * @return 商家团购存在结果
     */
    public ResultVO<List<TuanListByShopModel>> getTuanByShop(GetTuanByShopRequest request) {
        if (request == null || request.getMallId() < 1 || request.getShopIdList() == null || request.getShopIdList().isEmpty()) {
            return ResultVOUtil.fail(CodeEnum.SYSTEM_PARAM_ERROR);
        }
        if (request.getShopIdList().size() > 50) {
            return ResultVOUtil.fail(CodeEnum.QueryNOReachedMaximum);
        }
        List<TuanListByShopModel> shopEnList = new ArrayList<>();
        TuanListByShopModel model;
        List<TuanOffer> list = tuanRepository.getTuanListByShop(request.getMallId(), request.getShopIdList());
        for (Long shopId : request.getShopIdList()) {
            model = new TuanListByShopModel();
            model.setShopId(shopId);
            if (list != null && !list.isEmpty()) {
                model.setExist(list.stream().anyMatch(x -> x.getShopIdList().contains(shopId)));
            } else {
                model.setExist(false);
            }
            shopEnList.add(model);
        }
        return ResultVOUtil.success(shopEnList);
    }

    public ResultVO<Integer> decreStock(Long tuanId, Integer stock, String orderId) {
        String lockresId = String.format("destock_%d_%s", tuanId, orderId);

        RLock lock = redissonClient.getLock(lockresId);
        try {
            if (!lock.tryLock(100, TimeUnit.MILLISECONDS)) {
                return ResultVOUtil.fail(CodeEnum.ResourceBusy);
            }

            String resId = String.format("tuandestock_%d_%s", tuanId, orderId);
            String resultString = redisService.getCacheObject(resId, String.class);

            if (resultString != null && !resultString.isEmpty()) {
                return ResultVOUtil.fail(CodeEnum.StockDecred);
            }
            Integer updated = tuanRepository.decreStock(tuanId, stock);
            if (updated == 1) {
                //TODO  和校长确定缓存时间
                redisService.setCacheObject(resId, "1", Duration.ofSeconds(1));
                return ResultVOUtil.success();
            }
        } catch (Exception e) {
            log.error("", e);
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
        return ResultVOUtil.fail(CodeEnum.TuanStockNotEnough);
    }

    public ResultVO<Integer> decreUserBuyLimit(Long tuanId, Long userId, Integer tuanBuyLimit, Integer count, String orderId) {
        Integer updatedCount = userBuyCountRepository.increBuyCount(tuanId, userId, count);
        if (updatedCount > tuanBuyLimit) {
            userBuyCountRepository.decreBuyCount(tuanId, userId, count);
            return ResultVOUtil.fail(CodeEnum.BuyLimit);
        }
        return ResultVOUtil.success();
    }

    /**
     * 扣用户购买次数
     */
    public ResultVO<Integer> decreTuanUserBuyLimit(TuanOffer tuan, Long userId, Integer count, BuyLimitType buyLimitType, LocalDateTime createTime) {
        //是否开启全局限购
        int tuanBuyLimit;
        if (buyLimitType == BuyLimitType.Day) {
            tuanBuyLimit = tuan.getBuyLimitParams().getDayBuyLimit();
        } else if (buyLimitType == BuyLimitType.Week) {
            tuanBuyLimit = tuan.getBuyLimitParams().getWeekBuyLimit();
        } else if (buyLimitType == BuyLimitType.Month) {
            tuanBuyLimit = tuan.getBuyLimitParams().getMonthBuyLimit();
        } else {
            tuanBuyLimit = tuan.getBuyLimitParams().getGeneralBuyLimit();
        }
        int updatedCount = userBuyCountRepository.increTuanBuyCount(tuan.getId(), userId, count, buyLimitType, createTime);
        if (updatedCount > tuanBuyLimit) {
            userBuyCountRepository.decreTuanBuyCount(tuan.getId(), userId, count, buyLimitType, createTime);
            return ResultVOUtil.fail(CodeEnum.BuyLimit);
        }
        return ResultVOUtil.success();
    }

    public void createRollbackStockTask(Long tuanId, Integer stock, String orderId, OrderStatus expectedStatus) {
        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.RollbackStockTaskKey);
        taskInfo.setId(orderId);
        Map<String, Object> context = new HashMap<>();
        context.put("stock", stock);
        context.put("tuanId", tuanId);
        context.put("expStatus", expectedStatus.getCode());
        taskInfo.setContext(context);
        taskCenter.createTask(taskInfo);
    }

    public void createRollbackUserBuyLimitTask(Long tuanId, Long userId, Integer count, String orderId, OrderStatus expectedStatus) {
        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.RollbackUserBuyCountTaskKey);
        taskInfo.setId(orderId);
        Map<String, Object> context = new HashMap<>();
        context.put("userId", userId);
        context.put("tuanId", tuanId);
        context.put("count", count);
        context.put("expStatus", expectedStatus.getCode());
        taskInfo.setContext(context);
        taskCenter.createTask(taskInfo);
    }

    /**
     * 回滚营销活动订单
     */
    public void createRollbackActivityOrder(Long tuanId, Long userId, Long mallId, String orderId, Boolean isAbnormalOrder) {
        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.RollbackActivityOrderTaskKey);
        taskInfo.setId(orderId);
        Map<String, Object> context = new HashMap<>();
        context.put("mallId", mallId);
        context.put("tuanId", tuanId);
        context.put("userId", userId);
        context.put("abnormalOrder", isAbnormalOrder);
        taskInfo.setContext(context);
        taskCenter.createTask(taskInfo);
    }

    public void createRollbackCyclicUserBuyLimitTask(Long tuanId, Long userId, Integer count, String orderId, OrderStatus expectedStatus, BuyLimitType buyLimitType) {
        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.RollbackCyclicBuyCountTaskKey);
        taskInfo.setId(orderId);
        Map<String, Object> context = new HashMap<>();
        context.put("userId", userId);
        context.put("tuanId", tuanId);
        context.put("count", count);
        context.put("expStatus", expectedStatus.getCode());
        context.put("buyLimitType", buyLimitType.getCode());
        taskInfo.setContext(context);
        taskCenter.createTask(taskInfo);
    }

    public void createRollbackOfferedNumberTask(long groupId, String orderId, OrderStatus expectedStatus) {
        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.RollbackOfferedNumberTaskKey);
        taskInfo.setId(orderId);

        Map<String, Object> context = new HashMap<>();
        context.put("groupId", groupId);
        context.put("expStatus", expectedStatus.getCode());
        taskInfo.setContext(context);

        taskCenter.createTask(taskInfo);
    }

    public void createOfferedGroupFailedTask(long groupId, long tuanId, String orderId, long mallId) {
        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.OfferedGroupFailTaskKey);
        taskInfo.setId(orderId);

        Map<String, Object> context = new HashMap<>();
        context.put("groupId", groupId);
        context.put("tuanId", tuanId);
        context.put("mallId", mallId);
        context.put("offeredFailedTime", LocalDateTime.now().toString());
        taskInfo.setContext(context);

        taskCenter.createTask(taskInfo);
    }
}
