package com.jd.mallcoo.tuan.service.core.service;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.service.contract.dto.GoodsLimitActivityResultModel;
import com.jd.mallcoo.tuan.service.contract.dto.TuanGoodsDetailModel;
import com.jd.mallcoo.tuan.service.contract.request.AddUserBuyChanceRequest;
import com.jd.mallcoo.tuan.service.contract.request.GetActivityListByIdsRequest;
import com.jd.mallcoo.tuan.service.contract.request.GetGoodsLimitActivityListRequest;
import com.jd.mallcoo.tuan.service.contract.response.GoodsLimitActivityListResultModel;
import com.jd.mallcoo.tuan.service.contract.response.TuanActivityDetailResultl;
import com.jd.mallcoo.tuan.service.core.client.MarketingApiClient;
import com.jd.mallcoo.tuan.service.core.client.dto.GetQuotaChanceInfoListModel;
import com.jd.mallcoo.tuan.service.core.client.request.GetQuotaChanceInfoListRequest;
import com.jd.mallcoo.tuan.service.core.repository.mongo.CategoryRepository;
import com.jd.mallcoo.tuan.service.core.repository.mongo.TuanActivityRepository;
import com.jd.mallcoo.tuan.service.core.repository.mongo.TuanActivityRuleRepository;
import com.jd.mallcoo.tuan.service.core.repository.mongo.TuanRepository;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.task.TaskConstant;
import com.jd.mallcoo.tuan.common.task.TaskInfo;
import com.jd.mallcoo.tuan.common.utils.EnumUtil;
import com.jd.mallcoo.tuan.common.utils.ResponseUtil;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.pojo.mongo.Category;
import com.jd.mallcoo.tuan.pojo.mongo.TuanActivity;
import com.jd.mallcoo.tuan.pojo.mongo.TuanActivityRule;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.jd.mallcoo.tuan.pojo.mongo.base.IncBaseEntity;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.TimeUnit;
import java.util.stream.Collectors;

@Service
public class TuanActivityService {

    @Autowired
    private MarketingApiClient marketingApiClient;
    @Autowired
    private RedissonClient redissonClient;
    @Autowired
    private TaskCenter taskCenter;
    @Autowired
    private TuanActivityRepository tuanActivityRep;
    @Autowired
    private CategoryRepository categoryRepository;
    @Autowired
    private TuanActivityRuleRepository tuanActivityRuleRep;
    @Autowired
    private TuanRepository tuanRepository;

    private static final int QueryMaximumLimit = 100;
    @Value("${url.config.TuanGoodsList.LinkUrl}")
    private String GoodsListUrl;
    @Value("${url.config.TuanDetail.LinkUrl}")
    private String tuanDetailLinkUrl;

    /**
     * 获取商品限购机会活动列表
     */
    public ResultVO<GoodsLimitActivityListResultModel> getGoodsLimitChanceActivityList(GetGoodsLimitActivityListRequest param) {
        GoodsLimitActivityListResultModel resultModel = new GoodsLimitActivityListResultModel();

        // 进行机会查询
        GetQuotaChanceInfoListRequest request = new GetQuotaChanceInfoListRequest();
        request.setMallID(param.getMallID());
        request.setName(param.getName());
        request.setPaging(param.isPaging());
        request.setPageIndex(param.getPageIndex());
        request.setPageSize(param.getPageSize());

        var activityResponse = marketingApiClient.getGoodsLimitChanceActivityList(request);

        var res = ResponseUtil.getDataOrThrow(activityResponse);

        List<GetQuotaChanceInfoListModel> dict = res.getActivityList();
        resultModel.setCount(res.getTotalSize());
        var activiyList = dict.stream()
                .filter(p -> p.getType() == TuanActivityType.GlobalLimitBuy.getCode())
                .toList();
        if (!activiyList.isEmpty()) {
            dict.forEach(x -> {
                GoodsLimitActivityResultModel tDto = new GoodsLimitActivityResultModel();
                tDto.setID(x.getId());
                tDto.setName(x.getName());
                tDto.setTagName(x.getTagName());
                tDto.setCreateTime(x.getCreateTime());
                tDto.setType(x.getType());
                tDto.setMallId(x.getMallId());
                tDto.setGoodsNumber(x.getGoodsNumber());
                resultModel.getActivityList().add(tDto);
            });
        }
        return ResultVOUtil.success(resultModel);
    }

    /**
     * 增加用户额外购买机会
     */
    public ResultVO<Void> addUserExtraBuyChance(AddUserBuyChanceRequest param) {
        if (param == null || param.getMallID() <= 0 || param.getBusinessOrderId() == null || param.getBusinessOrderId().isEmpty() || param.getUserId() <= 0 || param.getActivityId() <= 0 || param.getCount() <= 0 || param.getBusinessType() == BuyChanceBusinessType.None.getCode() || param.getBusinessCode() == null || param.getBusinessCode().isEmpty()) {
            return ResultVOUtil.fail(CodeEnum.SYSTEM_PARAM_ERROR);
        }
        String resourceId = String.format("UserExtraBuyChance%d_%d", param.getMallID(), param.getUserId());
        RLock lock = redissonClient.getLock(resourceId);
        try {
            if (!lock.tryLock(1000, TimeUnit.MILLISECONDS)) {
                return ResultVOUtil.fail(CodeEnum.ResourceBusy);
            }

            // 插入异步任务
            Map<String, Object> context = new HashMap<>();
            context.put("MallID", param.getMallID());
            context.put("UserId", param.getUserId());
            context.put("ActivityId", param.getActivityId());
            context.put("Count", param.getCount());
            context.put("BusinessOrderId", param.getBusinessOrderId());
            context.put("BusinessType", param.getBusinessType().toString());
            context.put("BusinessCode", param.getBusinessCode());

            TaskInfo taskInfo = new TaskInfo();
            taskInfo.setKey(TaskConstant.AddUserExtraBuyChanceTaskKey);
            taskInfo.setId(param.getBusinessOrderId());
            taskInfo.setContext(context);

            taskCenter.createTask(taskInfo);
            return ResultVOUtil.success();
        } catch (Exception ex) {
            return ResultVOUtil.fail("未知异常:" + ex.getMessage());
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }

    /**
     * 根据Ids获取商品限购机会活动列表
     *
     * @param param 请求参数
     * @return 团购活动列表结果
     */
    public ResultVO<List<TuanActivityDetailResultl>> getTuanActivityListByIds(GetActivityListByIdsRequest param) {
        List<TuanActivityDetailResultl> result = new ArrayList<>();

        // 判断参数是否正确
        if (param == null || param.getActivityIDs() == null || param.getActivityIDs().isEmpty() || param.getMallId() <= 0) {
            return ResultVOUtil.fail(CodeEnum.SYSTEM_PARAM_ERROR);
        }

        // 最多传入50个
        if (param.getActivityIDs().size() > QueryMaximumLimit) {
            return ResultVOUtil.fail(CodeEnum.QueryNOReachedMaximum);
        }

        // 获取营销活动列表
        List<TuanActivity> activitylist = tuanActivityRep.doGetActivityListByIDs(param.getActivityIDs(), param.getMallId());
        if (activitylist == null || activitylist.isEmpty()) {
            return ResultVOUtil.success();
        }

        // C端商品列表地址
        String linkListUrl = String.format(GoodsListUrl, param.getMallId());

        // 是否展示团购
        if (param.isShowTuans()) {
            // 获取活动Id
            List<Long> activityIds = activitylist.stream().map(IncBaseEntity::getId).collect(Collectors.toList());
            // 获取商场团购分类
            List<Category> categoryList = categoryRepository.getCategoryList(param.getMallId());
            // 根据activityIds获取营销所有营销活动规则
            List<TuanActivityRule> activityRuleList = tuanActivityRuleRep.getActivityRuleByActivityIds(param.getMallId(), activityIds);

            for (TuanActivity item : activitylist) {
                TuanActivityDetailResultl tDto = new TuanActivityDetailResultl();
                tDto.setID(item.getId());
                tDto.setName(item.getName());
                tDto.setTagName(item.getTagName());
                tDto.setCreateTime(item.getCreateTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                tDto.setType(item.getType());
                tDto.setMallId(item.getMallId());
                tDto.setGoodsNumber(item.getGoodsNumber());
                tDto.setLimitType(item.getGoodsLimitType());
                tDto.setStatus(item.getStatus());
                tDto.setGoodsListUrl(linkListUrl);
                tDto.setGoodsList(new ArrayList<TuanGoodsDetailModel>());

                // 获取
                List<TuanActivityRule> ruleList = activityRuleList.stream()
                        .filter(p -> p.getActivityId() == item.getId())
                        .distinct()
                        .toList();

                if (!ruleList.isEmpty()) {
                    List<Long> tuanIds = ruleList.stream()
                            .map(TuanActivityRule::getTuanId)
                            .distinct()
                            .collect(Collectors.toList());
                    List<TuanOffer> tuanGoodsList = tuanRepository.doGetTuanListByTuanIDs(tuanIds, null, null, null, null);

                    tuanGoodsList.forEach(x -> {
                        Category category = categoryList.stream()
                                .filter(c -> c.getId() == x.getCategoryId())
                                .findFirst()
                                .orElse(new Category());
                        TuanGoodsDetailModel gDto = new TuanGoodsDetailModel();
                        gDto.setCategoryName(category.getName());
                        gDto.setTuanID(x.getId());
                        gDto.setTuanName(x.getName());
                        gDto.setTuanBeginTime(x.getBeginTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                        gDto.setTuanEndTime(x.getEndTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                        gDto.setTuanPrice(x.getPrice());
                        gDto.setTuanTypeName(EnumUtil.getDesc(x.getType(), TuanType.class));
                        gDto.setMallId(x.getMallId());
                        gDto.setShelfStatus(x.getShelfStatus());
                        gDto.setTuanStatusDesc(EnumUtil.getDesc(x.getStatus(), BizStatusEnum.class));
                        gDto.setShelfStatusDesc(EnumUtil.getDesc(x.getShelfStatus(), ShelfStatusType.class));
                        gDto.setTuanStock(x.getStock());
                        gDto.setGoodsDetailUrl(String.format(tuanDetailLinkUrl, x.getMallId(), x.getId()));
                        tDto.getGoodsList().add(gDto);
                    });
                }
                result.add(tDto);
            }
        } else {
            activitylist.forEach(item -> {
                TuanActivityDetailResultl tDto = new TuanActivityDetailResultl();
                tDto.setID(item.getId());
                tDto.setName(item.getName());
                tDto.setTagName(item.getTagName());
                tDto.setCreateTime(item.getCreateTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                tDto.setType(item.getType());
                tDto.setMallId(item.getMallId());
                tDto.setGoodsNumber(item.getGoodsNumber());
                tDto.setLimitType(item.getGoodsLimitType());
                tDto.setStatus(item.getStatus());
                tDto.setGoodsListUrl(linkListUrl);
                tDto.setGoodsList(new ArrayList<>());
                result.add(tDto);
            });
        }
        return ResultVOUtil.success(result);
    }
}
