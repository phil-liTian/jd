package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.date.LocalDateTimeUtil;
import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.custom.common.enums.message.ChannelEnum;
import com.jd.mallcoo.custom.common.enums.message.FieldArgEnum;
import com.jd.mallcoo.custom.common.enums.message.SendResultEnum;
import com.jd.mallcoo.custom.common.enums.xinghe.BindSourceEnum;
import com.jd.mallcoo.custom.common.enums.xinghe.UnBindTypeEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.*;
import com.jd.mallcoo.custom.common.utils.mqconfig.MqMessageUtil;
import com.jd.mallcoo.custom.contract.base.*;
import com.jd.mallcoo.custom.contract.base.mq.MQBindAndUnBindCarRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQUseCancelNotifyRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQUseCouponRequest;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.contract.dto.xinghe.*;
import com.jd.mallcoo.custom.contract.request.common.ComponentRequest;
import com.jd.mallcoo.custom.contract.request.xinghe.BindAndUnBindCarRequest;
import com.jd.mallcoo.custom.contract.request.xinghe.EvaluateAnswerRequest;
import com.jd.mallcoo.custom.contract.request.xinghe.ShopTuanListRequest;
import com.jd.mallcoo.custom.contract.request.xinghe.UsualProblemListRequest;
import com.jd.mallcoo.custom.contract.request.xinghe.*;
import com.jd.mallcoo.custom.core.client.cmx.ClientCmx;
import com.jd.mallcoo.custom.core.client.cmx.dto.AccountManagerDto;
import com.jd.mallcoo.custom.core.client.cmx.dto.GetAccountManagerByUserIdRequest;
import com.jd.mallcoo.custom.core.client.consume.ConsumeClient;
import com.jd.mallcoo.custom.core.client.consume.dto.ConsumeRequestV2;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.GetCouponByVCodeParam;
import com.jd.mallcoo.custom.core.client.custom.CustomExtConfigClient;
import com.jd.mallcoo.custom.core.client.custom.dto.BIConditionModel;
import com.jd.mallcoo.custom.core.client.custom.dto.GetBIReportRequest;
import com.jd.mallcoo.custom.core.client.custom.dto.UsePageModel;
import com.jd.mallcoo.custom.core.client.dto.BaseResponseModel;
import com.jd.mallcoo.custom.core.client.enterprisewx.ClientEnterpriseWx;
import com.jd.mallcoo.custom.core.client.enterprisewx.dto.CorpCustomerDto;
import com.jd.mallcoo.custom.core.client.enterprisewx.dto.GetCorpCustomerByMcUserIdRequest;
import com.jd.mallcoo.custom.core.client.enterprisewx.dto.WeComResponseModel;
import com.jd.mallcoo.custom.core.client.gift.GiftClient;
import com.jd.mallcoo.custom.core.client.gift.dto.GetGiftInfosByIDListRequest;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.*;
import com.jd.mallcoo.custom.core.client.park.ClientPark;
import com.jd.mallcoo.custom.core.client.park.dto.BindCarConfigResponse;
import com.jd.mallcoo.custom.core.client.park.dto.GetBindCarConfigRequest;
import com.jd.mallcoo.custom.core.client.park.dto.UnBindCarRequest;
import com.jd.mallcoo.custom.core.client.shopping.ShoppingClient;
import com.jd.mallcoo.custom.core.client.shopping.dto.GetDetailListRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.tuan.ClientTuan;
import com.jd.mallcoo.custom.core.client.tuan.dto.GetShopTuanListRequest;
import com.jd.mallcoo.custom.core.client.tuan.dto.TuanListResult;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.common.CustomComponentRepository;
import com.jd.mallcoo.custom.core.repository.mongo.message.AMNotifySettingRepository;
import com.jd.mallcoo.custom.core.repository.mongo.message.NotifyRecordRepository;
import com.jd.mallcoo.custom.core.repository.mongo.xinghe.*;
import com.jd.mallcoo.custom.core.service.MqSendService;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.core.service.sendchannel.ISendProvider;
import com.jd.mallcoo.custom.core.service.sendchannel.dto.ReceiverDto;
import com.jd.mallcoo.custom.core.service.sendchannel.dto.SendParamDto;
import com.jd.mallcoo.custom.core.service.sendchannel.dto.SendResultDto;
import com.jd.mallcoo.custom.core.service.sendchannel.dto.TemplateDto;
import com.jd.mallcoo.custom.pojo.mongo.custom.message.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghe.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.redisson.api.RedissonClient;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.ApplicationContext;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.RequestBody;
import reactor.util.function.Tuple2;
import reactor.util.function.Tuples;

import javax.annotation.Resource;
import java.text.DecimalFormat;
import java.time.*;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.concurrent.*;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2023-10-25
 */
@Service
public class XingHeService extends ServiceBase {
    @Autowired
    private ClientTuan clientTuan;
    @Autowired
    private ClientCoupon clientCoupon;
    @Autowired
    private ConsumeClient consumeClient;
    @Autowired
    private ClientUser clientUser;
    @Resource
    private MqMessageUtil mqMessageUtil;

    @Autowired
    private ClientPark clientPark;
    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private ShopActRepository shopActRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;
    @Autowired
    private  BindCarRepository bindCarRepository;
    @Autowired
    private BindCarSettingRepository bindCarSettingRepository;
    //region 商户

    /**
     * 获取商户团购列表
     *
     * @return
     */
    public BizCurrentTimeResult getShopTuanList(ShopTuanListRequest request) {
        if (CollectionUtils.isEmpty(request.getShopIds())) {
            return new BizCurrentTimeResult(0, "请输入商户id");
        }
        Map<Long, List<TuanListResult.TuanResultModel>> result = new HashMap<>();
        if (request.getNotUseCache() == null || !request.getNotUseCache()) {
            var list = shopActRepository.getList(request.getMallID(), request.getShopIds(), 1);
            if (!CollectionUtils.isEmpty(list)) {
                Map<Long, List<ShopAct>> groupedByShopId = list.stream()
                        .collect(Collectors.groupingBy(ShopAct::getShopId));
                groupedByShopId.forEach((shopId, group) -> {
                    //region 判断有没有空数据
                    boolean exists = group.stream().anyMatch(item -> StringUtils.isEmpty(item.getActData()));
                    //endregion
                    if (exists && group.size() == 1) {
                        result.put(shopId, new ArrayList<>());
                    }
                    if (!exists) {
                        result.put(shopId, group.stream().map(x -> {
                            return JsonUtil.string2Obj(x.getActData(), TuanListResult.TuanResultModel.class);
                        }).collect(Collectors.toList()));
                    }
                });
            }
        }

        List<Callable<Tuple2<Long, List<TuanListResult.TuanResultModel>>>> tasks = new ArrayList<>();
        for (long shopId : request.getShopIds()) {
            if (!result.containsKey(shopId)) {
                tasks.add(new Callable() {
                    @Override
                    public Tuple2<Long, List<TuanListResult.TuanResultModel>> call() {
                        try {
                            GetShopTuanListRequest getShopTuanListRequest = new GetShopTuanListRequest();
                            getShopTuanListRequest.setShopId(shopId);
                            getShopTuanListRequest.setMallId(request.getMallID());
                            var result = clientTuan.getShopTuanList(getShopTuanListRequest);
                            shopActRepository.batchDelete(request.getMallID(), shopId);
                            if (result.getCode() != 1) {
                                return Tuples.of(shopId, new ArrayList<>());
                            }
                            if (result.getData() == null || CollectionUtils.isEmpty(result.getData().Tuans)) { //表示没有数据
                                ShopAct act = new ShopAct();
                                act.setMallid(request.getMallID());
                                act.setShopId(shopId);
                                act.setActData("");
                                act.setType(1);
                                act.setCreateTime(LocalDateTime.now());
                                shopActRepository.saveEntity(act);
                                return Tuples.of(shopId, new ArrayList<>());
                            }
                            List<ShopAct> actList = new ArrayList<>();
                            result.getData().Tuans.forEach(item -> {
                                ShopAct act = new ShopAct();
                                act.setMallid(request.getMallID());
                                act.setShopId(shopId);
                                act.setActData(JsonUtil.obj2String(item));
                                act.setType(1);
                                act.setCreateTime(LocalDateTime.now());
                                actList.add(act);
                            });
                            if (!CollectionUtils.isEmpty(actList)) {
                                shopActRepository.batchInsert(actList);
                            }
                            return Tuples.of(shopId, result.getData().Tuans);
                        } catch (Exception ex) {
                            return Tuples.of(shopId, new ArrayList<>());
                        }
                    }
                });
            }
        }
        if (!CollectionUtils.isEmpty(tasks)) {
            try {
                // 创建一个线程池
                ThreadPoolExecutor executor = (ThreadPoolExecutor) Executors.newFixedThreadPool(tasks.size());
                try {
                    // 并发执行任务
                    List<Future<Tuple2<Long, List<TuanListResult.TuanResultModel>>>> futureResults = executor.invokeAll(tasks);
                    // 处理任务结果
                    for (Future<Tuple2<Long, List<TuanListResult.TuanResultModel>>> futureResult : futureResults) {
                        try {
                            Tuple2<Long, List<TuanListResult.TuanResultModel>> data = futureResult.get();
                            if (data != null && data.getT1() != null) {
                                result.put(data.getT1(), data.getT2());
                            }
                        } catch (ExecutionException e) {

                        }
                    }
                } catch (Exception ex) {

                } finally {
                    // 关闭线程池
                    executor.shutdown();
                }
            } catch (Exception ex) {

            }


        }
        return new BizCurrentTimeResult(result);
    }
    //endregion

    //region 组件信息

    @Autowired
    private CustomComponentRepository customComponentRepository;

    /**
     * 获取组件内容
     *
     * @return
     */
    public Object getComponent(ComponentRequest request) throws JsonProcessingException {

        var component = customComponentRepository.getComponent(request.getMallID(), "XingHe_Home_Page_Config");
        String content = "";
        if (component != null && !StringUtils.isEmpty(component.getComponentContent())) {
            content = component.getComponentContent();
        }
        ObjectMapper objectMapper = new ObjectMapper();
        JsonNode rootNode = objectMapper.readTree(content);
        //首页banner
        if (request.getCode().equals("XingHe_Home_Banner")) {
            if (StringUtils.isEmpty(content)) {
                return new ArrayList<>();
            }
            return rootNode.get("Banner");
        }
        //首页banner
        if (request.getCode().equals("XingHe_Home_Top")) {
            if (StringUtils.isEmpty(content)) {
                return new ArrayList<>();
            }
            return rootNode.get("Top");
        }
        if (request.getCode().equals("XingHe_Home_GiftCategorys")) {
            Map<String, String> item = new HashMap<>();
            if (!StringUtils.isEmpty(content)) {
                item.put("GiftCategoryID", rootNode.get("GiftCategoryId").asText(""));
            } else {
                item.put("GiftCategoryID", "");
            }
            return item;
        }
        if (request.getCode().equals("XingHe_UserCenter_CZK")) {
            Map<String, Boolean> item = new HashMap<>();
            if (!StringUtils.isEmpty(content)) {
                item.put("HasShowPaymentCode", rootNode.get("HasShowPaymentCode").asBoolean(false));
                item.put("HasShowBindCard", rootNode.get("HasShowBindCard").asBoolean(false));
                item.put("HasShowMyCardBag", rootNode.get("HasShowMyCardBag").asBoolean(false));
            } else {
                item.put("HasShowPaymentCode", false);
                item.put("HasShowBindCard", false);
                item.put("HasShowMyCardBag", false);
            }
            return item;
        }
        if (request.getCode().equals("XingHe_Home_DataStream")) {
            if (StringUtils.isEmpty(content)) {
                return new ArrayList<>();
            }
            return rootNode.get("DataList");
        }
        return new ArrayList<>();
    }
    //endregion

    //region  查询问题
    @Autowired
    private UsualProblemRepository usualProblemRepository;

    @Autowired
    private UsualProblemScoreRecordRepository usualProblemScoreRecordRepository;

    /**
     * 获取问题
     *
     * @param request
     * @return
     */
    public BizResult<Pager<UsualProblemDto>> getUsualProblemList(UsualProblemListRequest request) {
        var list = usualProblemRepository.getUsualProblemId(request);
        if (!StringUtils.isEmpty(request.getQuestion())) {
            list = list.stream().filter(item -> item.getQuestion().contains(request.getQuestion())
                    || (!CollectionUtils.isEmpty(item.getKeywords()) && item.getKeywords().stream().anyMatch(x -> request.getQuestion().contains(x)))).collect(Collectors.toList());
        }
        var result = new Pager<>(1, request.getPageSize(), 0, new ArrayList<>());
        if (!CollectionUtils.isEmpty(list)) {
            List<Long> ids = new ArrayList<>();
            if (request.getPageSize() > list.size()) {
                ids = list.stream().map(x -> x.getId()).collect(Collectors.toList());
            } else {
                Random random = new Random();
                for (int i = 0; i < request.getPageSize(); i++) {
                    int randomIndex = random.nextInt(list.size() - i);
                    ids.add(list.get(randomIndex).getId());
                    // 将已选中的元素与最后一个未选中的元素交换位置
                    UsualProblem temp = list.get(list.size() - i - 1);
                    list.set(list.size() - i - 1, list.get(randomIndex));
                    list.set(randomIndex, temp);
                }
            }
            var problemList = usualProblemRepository.getUsualProblemListByIds(ids);
            var resultData = ModelConverterUtil.toVos(problemList, UsualProblemDto.class);
            if (LoginUtil.getUserId() != null && LoginUtil.getUserId() > 0) {
                var records = usualProblemScoreRecordRepository.getRecords(request.getMallID(), LoginUtil.getUserId(), ids);
                if (!CollectionUtils.isEmpty(records)) {
                    resultData.forEach(item -> {
                        var record = records.stream().filter(x -> x.getProblemId() == item.getId()).findFirst().orElse(null);
                        if (record != null) {
                            item.setCommentType(record.getCommentType());
                        }
                    });
                }
            }
            result = new Pager(1, request.getPageSize(), list.size(), resultData);
        }
        return new BizResult(result);
    }

    /**
     * @param request
     * @return
     */
    public BizResult evaluateAnswer(EvaluateAnswerRequest request) {

        var card = getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        var record = new UsualProblemScoreRecord();
        record.setCreateTime(LocalDateTime.now());
        record.setUpdateTime(LocalDateTime.now());
        record.setProblemId(request.getId());
        record.setMallid(request.getMallID());
        record.setCommentType(request.getCommentType());
        record.setUserId(LoginUtil.getUserId());
        record.setCardNo(card.getCardNo());
        var oldRecord = usualProblemScoreRecordRepository.getRecord(request.getMallID(), LoginUtil.getUserId(), request.getId());
        if (oldRecord != null) {
            if (oldRecord.getCommentType() != record.getCommentType()) {
                record = usualProblemScoreRecordRepository.UpdateUsualProblemScoreRecord(record);
                if (record == null) {
                    return new BizResult(0, "操作失败");
                }
                usualProblemRepository.updateCommentCount(record.getProblemId(), oldRecord.getCommentType() == 1 ? 1L : 1L, oldRecord.getCommentType() == 1 ? 1L : 1L);
            }
        } else {
            record = usualProblemScoreRecordRepository.saveEntity(record);
            if (record.getId() <= 0) {
                return new BizResult(0, "操作失败");
            }
            usualProblemRepository.updateCommentCount(record.getProblemId(), request.getCommentType() == 1 ? 1L : null, request.getCommentType() == 1 ? null : 1L);
        }
        return new BizResult();
    }
    //endregion

    //region 榜单
    @Autowired
    private BillboardRepository billboardRepository;

    @Autowired
    private BillboardDetailsRepository billboardDetailsRepository;

    @Autowired
    private GiftClient giftClient;

    @Autowired
    private MallClient mallClient;

    @Autowired
    private ShoppingClient shoppingClient;

    @Value("${mall.site.domain.m}")
    private String m_site_domain_url;

    @Autowired
    private CustomExtConfigClient customExtConfigClient;

    /**
     * 获取榜单
     *
     * @return
     */
    public BizResult<List<ShoppingMallListDto>> getBillboardList(BaseMallIDRequest request) {
        var list = billboardRepository.getShoppingMallList(request.getMallID());
        return new BizResult<>(ModelConverterUtil.toVos(list, ShoppingMallListDto.class));
    }

    /**
     * 榜单详情
     *
     * @param request
     * @return
     */
    public BizResult<List<ShoppingMallListDetailsDto>> getBillboardDetails(@RequestBody IdRequest request) {
        var billboard = billboardRepository.getShoppingMallList(request.getMallID(), request.getId());
        if (billboard == null) {
            return new BizResult<>(0, "榜单不存在");
        }
        List<BillboardDetails> list = new ArrayList<>();
        if (billboard.getDataType() == 0) {
            list = billboardDetailsRepository.getList(request.getMallID(), request.getId());
        } else {
            list = getBIBillboardDetails(billboard);
        }
        if (CollectionUtils.isEmpty(list)) {
            return new BizResult<>(new ArrayList<>());
        }
        if (billboard.getType() == 2) {//商户
            return getShopBillboard(billboard, list);
        }
        if (billboard.getType() == 3) {//积分换礼
            return getGiftBillboard(billboard, list);
        }
        if (billboard.getType() == 1) {//电商
            return getShoppingBillboard(billboard, list);
        }

        return new BizResult<>(new ArrayList<>());
    }

    /**
     * 获取bi榜单数据
     *
     * @return
     */
    public List<BillboardDetails> getBIBillboardDetails(Billboard billboard) {
        GetBIReportRequest getBIReportRequest = new GetBIReportRequest();
        getBIReportRequest.setMallId(10000);
        //region 查询条件
        BIConditionModel condition = new BIConditionModel();
        condition.setCode("mallid");
        condition.setOperator("in");
        condition.setValues(new ArrayList<>() {{
            add(String.valueOf(billboard.getMallid()));
        }});
        getBIReportRequest.setConditions(new ArrayList<>() {{
            add(condition);
        }});
        //endregion
        //region 时间
        if (billboard.getStartTime() == null || billboard.getEndTime() == null) {
            return new ArrayList<>();
        }
        getBIReportRequest.setEndTime(billboard.getEndTime());
        getBIReportRequest.setStartTime(billboard.getStartTime());
        //endregion
        UsePageModel usePageModel = new UsePageModel();
        usePageModel.setPageIndex(1);
        usePageModel.setPageSize(50);
        usePageModel.setDirection("desc");
        if (billboard.getType() == 1) {
            getBIReportRequest.setApiKey("XingHe_ShoppingSalesVolume_Top");
            if (billboard.getDataType() == 1) {
                usePageModel.setAlias("totalcount_503008");
            } else if (billboard.getDataType() == 2) {
                usePageModel.setAlias("payment_amount_sum_503008");
            } else {
                return new ArrayList<>();
            }
        } else if (billboard.getType() == 2) {
            getBIReportRequest.setApiKey("XingHe_ShopSalesVolume_Top");
            if (billboard.getDataType() == 1) {
                usePageModel.setAlias("payment_amount_sum_503008");
            } else {
                return new ArrayList<>();
            }
        } else if (billboard.getType() == 3) {
            getBIReportRequest.setApiKey("XingHe_GiftSalesVolume_Top");
            if (billboard.getDataType() == 1) {
                usePageModel.setAlias("totalcount_15005");
            } else {
                return new ArrayList<>();
            }
        }
        getBIReportRequest.setUsePage(usePageModel);
        var biRes = customExtConfigClient.getBIReport(getBIReportRequest);
        if (biRes.getCode() == 1 && !CollectionUtils.isEmpty(biRes.getData())) {
            List<BillboardDetails> result = new ArrayList<>();
            for (var date : biRes.getData()) {
                try {
                    var item = new BillboardDetails();
                    Map entity = (Map) date;
                    if (entity != null) {
                        if (billboard.getType() == 1) {
                            item.setRefId(Long.valueOf(entity.get("goods_id_dim").toString()).longValue());
                            item.setRefName(entity.get("pt_name_dim").toString());
                        } else if (billboard.getType() == 2) {
                            item.setRefId(Long.valueOf(entity.get("_shop_id_dim").toString()).longValue());
                            item.setRefName(entity.get("_shop_name_dim").toString());
                        } else if (billboard.getType() == 3) {
                            item.setRefId(Long.valueOf(entity.get("gift_id_dim").toString()).longValue());
                            item.setRefName(entity.get("gift_name_dim").toString());
                        }
                    }
                    result.add(item);
                } catch (Exception ex) {
                }
            }
            return result;
        }
        return new ArrayList<>();

    }

    /**
     * 获取礼品榜数据
     *
     * @param models
     * @return
     */
    private BizResult<List<ShoppingMallListDetailsDto>> getGiftBillboard(Billboard billboard, List<BillboardDetails> models) {
        var result = ModelConverterUtil.toVos(models, ShoppingMallListDetailsDto.class, (oldData, newData) -> {
            var date = (ShoppingMallListDetailsDto) newData;
            date.setUrl(m_site_domain_url + "a/gift/" +
                    billboard.getMallid() + "/detail?gid=" + date.getRefId());
            date.setType(billboard.getType());
        });
        List<Long> ids = models.stream().map(x -> x.getRefId()).collect(Collectors.toList());
        GetGiftInfosByIDListRequest getGiftInfosByIDListRequest = new GetGiftInfosByIDListRequest();
        getGiftInfosByIDListRequest.MallID = billboard.getMallid();
        getGiftInfosByIDListRequest.GiftInfoIdLst = ids;
        var giftRes = giftClient.GetGiftInfosByGiftInfoIdLst(getGiftInfosByIDListRequest);
        if (giftRes.Code != 1) {
            return new BizResult<>(giftRes.Code, giftRes.Message);
        }
        if (CollectionUtils.isEmpty(giftRes.Data)) {
            return new BizResult<>(new ArrayList<>());
        }
        for (var gift : giftRes.Data) {
            var item = result.stream().filter(x -> gift.getId().equals(x.getRefId())).findFirst().orElse(null);
            if (item != null) {
                item.setRefName(gift.getN());
                item.setRefPhoto(StringUtils.isEmpty(gift.getTn()) ? gift.getP() : gift.getTn());
                item.setPrice(gift.getPayMoney());
                item.setBonus(gift.getB());
            }
        }
        return new BizResult<>(result);
    }

    /**
     * 获取礼品榜数据
     *
     * @param models
     * @return
     */
    private BizResult<List<ShoppingMallListDetailsDto>> getShoppingBillboard(Billboard billboard, List<BillboardDetails> models) {
        var result = ModelConverterUtil.toVos(models, ShoppingMallListDetailsDto.class, (oldData, newData) -> {
            var date = (ShoppingMallListDetailsDto) newData;
            date.setUrl(m_site_domain_url + "a/shopping/" +
                    billboard.getMallid() + "/Product/Detail?id=" + date.getRefId());
            date.setType(billboard.getType());
        });
        List<Long> ids = models.stream().map(x -> x.getRefId()).collect(Collectors.toList());
        GetDetailListRequest getDetailListRequest = new GetDetailListRequest();
        getDetailListRequest.MallId = billboard.getMallid();
        getDetailListRequest.ProductIdList = ids;
        var shoppingRes = shoppingClient.GetDetailList(getDetailListRequest);
        if (shoppingRes.getCode() != 1) {
            return new BizResult<>(shoppingRes.getCode(), shoppingRes.getMessage());
        }
        if (CollectionUtils.isEmpty(shoppingRes.getData())) {
            return new BizResult<>(new ArrayList<>());
        }
        for (var shopping : shoppingRes.getData()) {
            var item = result.stream().filter(x -> shopping.ID == x.getRefId()).findFirst().orElse(null);
            if (item != null) {
                item.setRefName(shopping.Name);
                item.setRefPhoto(shopping.Photo);
                item.setPrice(shopping.Price);
                item.setBonus(shopping.Bonus);
            }
        }
        return new BizResult<>(result);
    }

    /**
     * 获取商户榜数据
     *
     * @param models
     * @return
     */
    private BizResult<List<ShoppingMallListDetailsDto>> getShopBillboard(Billboard billboard, List<BillboardDetails> models) {
        var result = ModelConverterUtil.toVos(models, ShoppingMallListDetailsDto.class, (oldData, newData) -> {
            var date = (ShoppingMallListDetailsDto) newData;
            date.setUrl(m_site_domain_url + "a/home/" +
                    billboard.getMallid() + "/shop/detail?id=" + date.getRefId());
            date.setType(billboard.getType());
        });
        List<Long> ids = models.stream().map(x -> x.getRefId()).collect(Collectors.toList());
        GetShopListByIDsRequest getShopListByIDsRequest = new GetShopListByIDsRequest();
        getShopListByIDsRequest.MallID = billboard.getMallid();
        getShopListByIDsRequest.shopIds = ids;
        var shopRes = mallClient.GetShopListByIDs(getShopListByIDsRequest);
        if (shopRes.getCode() != 1) {
            return new BizResult<>(shopRes.getCode(), shopRes.getMessage());
        }
        if (shopRes.getData() == null || CollectionUtils.isEmpty(shopRes.getData().ShopList)) {
            return new BizResult<>(new ArrayList<>());
        }
        for (var shop : shopRes.getData().ShopList) {
            var item = result.stream().filter(x -> x.getRefId() == shop.ShopID).findFirst().orElse(null);
            if (item != null) {
                item.setRefName(shop.Name);
                item.setRefPhoto(shop.Logo);
            }
        }
        return new BizResult<>(result);

    }
    //endregion

    //region 定制券核销自动积分

    @Value("${spring.profiles.active}")
    public String profilesActive;

    @Autowired
    private CouponConsumeRepository couponConsumeRepository;

    /**
     * 获取ext的mallId
     *
     * @return
     */
    public void checkMallIdByCouponConsume(long mallId) {
        long extMallId = 0L;
        switch (profilesActive) {
            case "product":
                extMallId = 12666;
                break;
            default:
                extMallId = 10000;
                break;
        }
        var extRes = getExtConfig(extMallId, "XINGHE_Coupon_Consume");
        if (StringUtils.isEmpty(extRes)) {
            throw new BizException(1, "未配置可使用的商场");
        }
        var mallIds = extRes.split(",");
        if (!Arrays.stream(mallIds).anyMatch(item -> item.equals(String.valueOf(mallId)))) {
            throw new BizException(1, "该商场无此功能");
        }
    }

    /**
     * 券核销事件
     *
     * @param request
     * @return
     */
    public BizResult<String> useCoupon(MQUseCouponRequest request) {
        //region  验证是否有该功能
        checkMallIdByCouponConsume(request.MallID);
        //endregion
        //region 根据入参判断是否符合消费积分的规则
        if (!request.Verification.equals(3)) {
            return new BizResult<>(1, "核销方不是商户");
        }
        //region 处理核销时间
        DateTimeFormatter formatter = DateTimeFormatter.ISO_DATE_TIME;
        ZonedDateTime zonedDateTime = ZonedDateTime.parse(request.OperatorTime, formatter);
        LocalDateTime operatorTime = zonedDateTime.toLocalDateTime();
        //endregion
        //region 处理数据
        var couponConsume = couponConsumeRepository.getCouponConsume(request.MallID, request.VCode, operatorTime);
        if (couponConsume != null) {
            return new BizResult<>(1, "重复核销");
        }
        couponConsume = new CouponConsume();
        couponConsume.setMallid(request.MallID);
        couponConsume.setUserId(request.UserID);
        couponConsume.setvCode(request.VCode);
        couponConsume.setOperatorShopId(request.OperatorShopID);
        couponConsume.setOperatorShopName(request.OperatorShopName);
        couponConsume.setOperatorTime(operatorTime);
        var refId = autoIncrementedStringRepository.getNextCode("CC" + request.MallID + "_",
                request.MallID, "XingHeCouponConsume", "RefID", 0L, "0000000000");
        couponConsume.setRefId(refId);
        couponConsume.setCreateTime(LocalDateTime.now());
        couponConsume.setUpdateTime(LocalDateTime.now());
        couponConsume.setStatus(0);
        couponConsume.setIsDel(false);
        couponConsume = couponConsumeRepository.saveEntity(couponConsume);
        if (couponConsume.getId() <= 0) {
            return new BizResult<>(0, "插入数据失败");
        }
        //endregion
        //region 获取券详情
        GetCouponByVCodeParam getCouponByVCodeParam = new GetCouponByVCodeParam();
        getCouponByVCodeParam.MallID = request.MallID;
        getCouponByVCodeParam.VCode = request.VCode;
        var couponRes = clientCoupon.GetCouponByVCode(getCouponByVCodeParam);
        if (couponRes.getCode() != 1) {
            couponConsume = couponConsumeRepository.UpdateStatus(couponConsume.getId(), null, couponRes.getMessage(), 2);
            return new BizResult<>(1, couponRes.getMessage());
        }
        if(couponRes.getData().SingleCosts<=0){
            couponConsume = couponConsumeRepository.UpdateStatus(couponConsume.getId(), couponRes.getData().SingleCosts, "单张成本小于或者等于0", 1);
            return new BizResult<>(1,"单张成本小于或者等于0");
        }else{
            couponConsume = couponConsumeRepository.UpdateStatus(couponConsume.getId(), couponRes.getData().SingleCosts, "", 5);
            return new BizResult<>(1,"插入数据成功，等待执行");
        }

        //endregion
        ////region  调用消费积分接口
        //ConsumeRequestV2 consumeRequestV2 = new ConsumeRequestV2();
        //consumeRequestV2.MallID = couponConsume.getMallid();
        //consumeRequestV2.UserID = couponConsume.getUserId();
        //consumeRequestV2.ShopID = couponConsume.getOperatorShopId();
        //consumeRequestV2.PayAmount = couponConsume.getAmount();
        //consumeRequestV2.TradeSerialNo = couponConsume.getvCode() + "_" + couponConsume.getOperatorTime().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"));
        //consumeRequestV2.TradeTime = couponConsume.getOperatorTime();
        //consumeRequestV2.IsComplate = true;
        //consumeRequestV2.Channel = 4;
        //consumeRequestV2.BonusChannel = 3;
        //consumeRequestV2.Desc = "现金券核销";
        //consumeRequestV2.TotalAmount = couponConsume.getAmount();
        //var consumeResult = consumeClient.ConsumeV2(consumeRequestV2);
        //if (consumeResult.getCode() != 1) {
        //    couponConsume = couponConsumeRepository.UpdateStatus(couponConsume.getId(), null, consumeResult.getMessage(), 4);
        //    return new BizResult(1, "消费积分失败");
        //}
        //couponConsume = couponConsumeRepository.UpdateStatus(couponConsume.getId(), null, "", 3, consumeResult.getData().TradeID);
        //return new BizResult();
        ////endregion
    }

    /**
     * 撤销核销事件
     * @param request
     */
    public BizResult useCancelCoupon(MQUseCancelNotifyRequest request) {
        //region  验证是否有该功能
        checkMallIdByCouponConsume(request.getMallId());
        //endregion
        var couponConsume = couponConsumeRepository.getLatestConsumeByCode(request.getMallId(), request.getvCode());
        if (couponConsume == null) {
            return new BizResult(1, "未获取到核销记录");
        }
        if (couponConsume.getStatus() != 3) {
            return new BizResult(1, "该核销记录消费积分未成功");
        }
        if (couponConsume.getReturnStatus() != 0) {
            return new BizResult(1, "该核销记录消费积分已操作退积分");
        }
        //region 处理核销时间
        DateTimeFormatter formatter = DateTimeFormatter.ISO_DATE_TIME;
        ZonedDateTime zonedDateTime = ZonedDateTime.parse(request.getUseCancelTime(), formatter);
        LocalDateTime useCancelTime = zonedDateTime.toLocalDateTime();
        //endregion
        couponConsume = couponConsumeRepository.UpdateReturnStatus(couponConsume.getId(), useCancelTime, 1, "");
        ReturnConsumeForOpenRequest returnConsumeForOpenRequest = new ReturnConsumeForOpenRequest();
        returnConsumeForOpenRequest.Channel = 1;
        returnConsumeForOpenRequest.ReturnAmount = couponConsume.getAmount();
        returnConsumeForOpenRequest.ReturnDateTime = couponConsume.getUseCancelTime();
        returnConsumeForOpenRequest.ReturnSerialNo = "return" + couponConsume.getvCode();
        returnConsumeForOpenRequest.UID = couponConsume.getUserId();
        SerialNumberWeak serialNumberWeak = new SerialNumberWeak();
        serialNumberWeak.MallID = couponConsume.getMallid();
        serialNumberWeak.Amount = couponConsume.getAmount();
        serialNumberWeak.DeviceID = "";
        serialNumberWeak.ShopID = couponConsume.getOperatorShopId();
        serialNumberWeak.TradeSerialNo = couponConsume.getvCode() + "_" + couponConsume.getOperatorTime().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"));
        serialNumberWeak.TradeTime = couponConsume.getOperatorTime();
        returnConsumeForOpenRequest.SerialNumberWeak = serialNumberWeak;
        var returnConsumeRes = clientUser.ReturnConsumeForOpen(returnConsumeForOpenRequest);
        if (returnConsumeRes.getCode() != 1) {
            couponConsume = couponConsumeRepository.UpdateReturnStatus(couponConsume.getId(), null, 3, returnConsumeRes.getMessage());
            return new BizResult(1, "退货退积分失败");
        }
        couponConsume = couponConsumeRepository.UpdateReturnStatus(couponConsume.getId(), null, 2, "");
        return new BizResult();
    }

    /**
     *
     * @return
     */
    public BizResult<Long> executeConsume(){
        var couponConsume=couponConsumeRepository.getExecuteConsume();
        if(couponConsume==null){
            return new BizResult<>(1,"无可执行的数据",0L);
        }
        try {
            if(couponConsumeRepository.existsConsume(couponConsume)){
                couponConsumeRepository.UpdateStatus(couponConsume.getId(), null, "", 5);
                return new BizResult<>(1,"该消费，10s有重复提交的数据",couponConsume.getId());
            }
        }catch (Exception ex){
            couponConsumeRepository.UpdateStatus(couponConsume.getId(), null, "", 5);
            return new BizResult<>(1,"获取记录失败",couponConsume.getId());
        }

        //region  调用消费积分接口
        ConsumeRequestV2 consumeRequestV2 = new ConsumeRequestV2();
        consumeRequestV2.MallID = couponConsume.getMallid();
        consumeRequestV2.UserID = couponConsume.getUserId();
        consumeRequestV2.ShopID = couponConsume.getOperatorShopId();
        consumeRequestV2.PayAmount = couponConsume.getAmount();
        consumeRequestV2.TradeSerialNo = couponConsume.getvCode() + "_" + couponConsume.getOperatorTime().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"));
        consumeRequestV2.TradeTime = couponConsume.getOperatorTime();
        consumeRequestV2.IsComplate = true;
        consumeRequestV2.Channel = 4;
        consumeRequestV2.BonusChannel = 3;
        consumeRequestV2.Desc = "现金券核销";
        consumeRequestV2.TotalAmount = couponConsume.getAmount();
        var consumeResult = consumeClient.ConsumeV2(consumeRequestV2);
        if (consumeResult.getCode() != 1) {
            couponConsume = couponConsumeRepository.UpdateStatus(couponConsume.getId(), null, consumeResult.getMessage(), 4);
            return new BizResult<>(1, "消费积分失败",couponConsume.getId());
        }
        couponConsume = couponConsumeRepository.UpdateStatus(couponConsume.getId(), null, "", 3, consumeResult.getData().TradeID);
        return new BizResult<>(couponConsume.getId());
        //endregion
    }
    //endregion

    //region 客户经理企微通知

    @Autowired
    private ClientCmx clientCmx;
    @Autowired
    private AMNotifySettingRepository amNotifySettingRepository;
    @Autowired
    private NotifyRecordRepository notifyRecordRepository;
    @Autowired
    private ClientEnterpriseWx clientEnterpriseWx;
    @Autowired
    private ApplicationContext applicationContext;
    @Autowired
    @Qualifier("CustomRedissonClient")
    private RedissonClient redissonClient;

    public BizResult customerManagerNotify(MQConsumeBonus request) {
        var cache_key = RedisKeyHelper.getKey(RedisKeyHelper.XingHePrexKey, "ConsumeBonus", request.UserID.toString());
        String cacheVal = (String) redisUtils.get(cache_key);
        if (StringUtils.isNotBlank(cacheVal) && cacheVal.equals("0"))
            return BizResultUtil.fail("用户未配置专属的客户经理");
        var lock = redissonClient.getLock(RedisKeyHelper.getKey(RedisKeyHelper.XingHePrexKey, "ConsumeBonus", request.UserID.toString(),request.TradeID));
        try {
            lock.lock();
            var exist_record = notifyRecordRepository.queryOne(Criteria.where("MallID").is(request.MallID)
                    .and("BatchNo").is(request.TradeID));
            if(exist_record !=null)
                return BizResultUtil.fail("消费记录已存在");
            // 判断用户是否为重点客户
            BaseResponseModel<AccountManagerDto> accountManager_res = clientCmx.GetUserManager(new GetAccountManagerByUserIdRequest(request.MallID, request.UserID));
            if (accountManager_res.getCode() != 1 || accountManager_res.getData() == null
                    || accountManager_res.getData().getCmsUserID() == null
                    || accountManager_res.getData().getCmsUserID() == 0) {
                redisUtils.set(cache_key, "0", 60L);// 缓存一分钟
                return BizResultUtil.fail("用户无对应的客户经理");
            }
            redisUtils.set(cache_key, "1", 60L);// 缓存一分钟
            // 查询有效的模板
            Long mpUid = accountManager_res.getData().getCmsUserID();
            var settings = amNotifySettingRepository.getValidNotifySetting(request.MallID, mpUid);
            if (settings != null && settings.size() > 0) {
                List<NotifyRecord> records = new ArrayList<>();
                for (AMNotifySetting setting : settings) {

                    List<NotifyRecipient> notifyRecipients = setting.getNotifyRecipients()
                            .stream().filter(e -> mpUid.equals(e.getManagerId()) )
                            .collect(Collectors.toList());
                    if (CollectionUtils.isEmpty(notifyRecipients))
                        continue;
                    for (NotifyRecipient notifyRecipient: notifyRecipients) {
                        NotifyRecord notifyRecord = new NotifyRecord();
                        var recordNo = autoIncrementedStringRepository.getNextCode("NR", request.MallID,
                                "NotifyRecord", "RecordNo", "0000000000");
                        notifyRecord.setRecordNo(recordNo);
                        notifyRecord.setSettingId(setting.getId());
                        notifyRecord.setRecipient(notifyRecipient);
                        notifyRecord.setChannel(ChannelEnum.WeCom.getCode());
                        notifyRecord.setChannelName(ChannelEnum.WeCom.getDesc());
                        notifyRecord.setSendResult(SendResultEnum.UnKnow.getCode());
                        notifyRecord.setSendResultName(SendResultEnum.UnKnow.getDesc());
                        notifyRecord.setBatchNo(request.TradeID);
                        notifyRecord.setMallid(request.MallID);
                        notifyRecord.setDel(false);
                        notifyRecord.setCreateTime(LocalDateTime.now());
                        notifyRecord.setUpdateTime(LocalDateTime.now());
                        // 通知对象的企微信息
                        BaseResponseModel<WeComResponseModel<CorpCustomerDto>> corpCustomer_res
                                = clientEnterpriseWx.GetCorpCustomerByMcUserId(new GetCorpCustomerByMcUserIdRequest(request.MallID, request.UserID));
                        if (corpCustomer_res.getCode() == 1 && corpCustomer_res.getData() != null
                                && corpCustomer_res.getData().getCode() == 1 && corpCustomer_res.getData().getData() != null) {
                            notifyRecord.setWeComId(corpCustomer_res.getData().getData().getId());
                            notifyRecord.setWeComUserId(corpCustomer_res.getData().getData().getExternalUserId());
                        }
                        // 内容处理（默认取第一个模板）
                        NotifyTemplate template = setting.getTemplates().stream().findFirst().get();
                        setContentByTrade(request, template);
                        // 跳转地址(默认列表页)
                        template.setUrl(m_site_domain_url+"v/wecom/redirectPage?path=%2Fpages%2Fcustomer%2Fcustomer&mallId="+notifyRecord.getMallid());
                        if (notifyRecord.getWeComId()!=null&&notifyRecord.getWeComId()>0) {
                            // 跳转详情页
                            template.setUrl(m_site_domain_url+"v/wecom/redirectPage?path=%2Fpages%2FcorpUser%2Fdetail%3Fid%3D"+notifyRecord.getWeComId()+"&mallId="+notifyRecord.getMallid());
                        }
                        notifyRecord.setTemplate(template);
                        // 消费信息
                        UserConsumeInfo consumeInfo = new UserConsumeInfo();
                        consumeInfo.setBonus(request.Bonus);
                        consumeInfo.setAmount(request.Amount);
                        consumeInfo.setMobile(request.Mobile);
                        consumeInfo.setCardNo(request.CardNo);
                        consumeInfo.setUserName(request.UserName);
                        consumeInfo.setUserID(request.UserID);
                        consumeInfo.setShopCode(request.ShopCode);
                        consumeInfo.setShopName(request.ShopName);
                        consumeInfo.setShopID(request.ShopID);
                        notifyRecord.setConsumeInfo(consumeInfo);
                        records.add(notifyRecord);
                    }
                }
                if (!CollectionUtils.isEmpty(records)) {
                    // 先保存，采取定时发送的方式
                    notifyRecordRepository.saveEntities(records, records.size());
                }
                return BizResultUtil.success();
            }
        }
        finally {
            lock.unlock();
        }
        return BizResultUtil.fail("未配置有效的消息推送规则");
    }

    public BizResult weComSend() {
        var records = notifyRecordRepository.getNeedSendMsgs();
        for (var record : records) {
            // 获取处理器
            ISendProvider sendProvider = applicationContext.getBean("SendProvider_" + record.getTemplate().getChannel(), ISendProvider.class);
            SendResultDto result = new SendResultDto();
            result.setSuccess(false);
            result.setMessage("渠道不支持发送");
            if (sendProvider != null) {
                SendParamDto sendParamDto = new SendParamDto();
                sendParamDto.setMallId(record.getMallid());
                ReceiverDto receiverDto = new ReceiverDto();
                receiverDto.setReceiverId(record.getRecipient().getWeComId());
                receiverDto.setReceiverName(record.getRecipient().getWeComName());
                sendParamDto.setReceiver(receiverDto);
                TemplateDto templateDto = new TemplateDto();
                templateDto.setChannel(record.getTemplate().getChannel());
                templateDto.setMsgType(record.getTemplate().getMsgType());
                templateDto.setTitle(record.getTemplate().getTitle());
                templateDto.setContent(record.getTemplate().getContent());
                templateDto.setUrl(record.getTemplate().getUrl());
                sendParamDto.setTemplate(templateDto);
                result = sendProvider.send(sendParamDto);
            }
            // 更新发送结果
            HashMap<String, Object> update = new HashMap<>();
            update.put("reason", result.getMessage());

            var sendResult = result.isSuccess() ? SendResultEnum.SendSuccess : SendResultEnum.sendFail;
            update.put("sendResult", sendResult.getCode());
            update.put("sendResultName", sendResult.getDesc());
            notifyRecordRepository.updateFieldsById(record.getId(), update);
        }
        return BizResultUtil.success();
    }

    private String setContentByTrade(MQConsumeBonus request, NotifyTemplate template) {
        EnumSet<FieldArgEnum> fieldArgEnumEnums = EnumSet.allOf(FieldArgEnum.class);
        String content = template.getContent();
        String title = Optional.of(template.getTitle()).orElse("");
        for (FieldArgEnum field : fieldArgEnumEnums) {
            if (content.contains("{{" + field.getCode() + "}}")) {
                // 替换该字符串
                content = content.replaceAll("\\{\\{" + field.getCode() + "\\}\\}", getFieldContent(field, request));
            }
            if (title.contains("{{" + field.getCode() + "}}")) {
                // 替换该字符串
                title = title.replaceAll("\\{\\{" + field.getCode() + "\\}\\}", getFieldContent(field, request));
            }
        }
        template.setTitle(title);
        template.setContent(content);
        return content;
    }

    private String getFieldContent(FieldArgEnum field, MQConsumeBonus request) {
        switch (field) {
            case Amount:
                return new DecimalFormat("#.##").format(request.Amount);
            case NotifyTime:
                return LocalDateTimeUtil.formatNormal(LocalDateTime.now());
            case Mobile:
                return MyStrUtil.maskMobile(Optional.ofNullable(request.Mobile).orElse(""));
            case UserName:
                UserBaseResponse<UserCModel> user_res = clientUser.getUser(new GetUserRequest(request.MallID, request.UserID));
                if(user_res.getCode()==1 && user_res.getData()!=null)
                    return Optional.ofNullable(user_res.getData().UserName).orElse("");
                return "";
            case CardNo:
                return Optional.ofNullable(request.CardNo).orElse("");
            case CardGrade: {
                var mallCardData = clientuser.getMallCard(new GetMallCardRequest(request.MallID, request.UserID, null, null));
                if (mallCardData.getCode() == 1 && mallCardData.getData() != null) {
                    return Optional.ofNullable(mallCardData.getData().getCardTitle()).orElse("");
                }
                return "";
            }
            case ConsumePrj:
            {
                ResponseModel<MallInfoModel> mall_res = mallClient.GetMallInfo(new GetMallInfoRequest(request.MallID));
                if(mall_res.getCode()==1 && mall_res.getData()!=null){
                    return mall_res.getData().MallName;
                }
                return "";
            }
            case ShopName:
                return Optional.ofNullable(request.ShopName).orElse("");
            default:
            {
                if(StringUtils.isNotBlank(request.TradeNo))
                    return request.TradeNo;
                if(StringUtils.isNotBlank(request.TradeSerialNo))
                    return request.TradeSerialNo;
                return "";
            }
        }
    }
    //endregion
    //region 绑定车牌
    /**
     * 根据mallId获取groupId
     * @param mallId
     * @return
     */
    public MallInfoModel getMallInfoByMallId(long mallId){
        var getMallInfoRequest=new GetMallInfoRequest();
        getMallInfoRequest.setMallid(mallId);
        var mallRes=mallClient.GetMallInfo(getMallInfoRequest);
        if(mallRes.getCode()!=1){
            throw new BizException(mallRes.getCode(), mallRes.getMessage());
        }else{
            return mallRes.getData();
        }
    }

    /**
     * 获取商场绑定车牌配置
     * @return
     */
    public BindCarConfigResponse.BindCarSetting getMallBindCarSetting(long mallId) {
        GetBindCarConfigRequest request = new GetBindCarConfigRequest();
        request.setMallId(mallId);
        var bindCarSettingRes = clientPark.getBindCarConfig(request);
        if (bindCarSettingRes.getCode() != 1) {
            throw new BizException(bindCarSettingRes.getCode(), bindCarSettingRes.getMessage());
        }
        if (bindCarSettingRes.getData() == null || bindCarSettingRes.getData().getBindCarSetting() == null) {
            return null;
        }
        return bindCarSettingRes.getData().getBindCarSetting();
    }
    /**
     * 绑定车牌和解绑车牌推送
     * @param request
     * @return
     */
    public BizResult MQBindAndUnBindCar(MQBindAndUnBindCarRequest request){
        //region 获取集团ID
        var mallINfo=getMallInfoByMallId(request.getMallId());
        long groupId = mallINfo.GroupID;
        //endregion
        //region 判断有没有加集团配置
        var groupSetting=bindCarSettingRepository.getGroupSetting(groupId);
        if(groupSetting==null){
            return new BizResult(0,"未设置集团配置，不同步数据");
        }
        //endregion
        //region 获取会员信息
        var userCard = getMallcard(new BaseUserIdRequest(request.getUserId(),request.getMallId()));
        //endregion

        //region 初始化PlateNo数据
        BindCar newPlateNo=new BindCar();
        // 商场集团信息
        newPlateNo.setMallid(request.getMallId());
        newPlateNo.setGroupId(groupId);
        newPlateNo.setMallName(mallINfo.MallName);
        //用户信息
        newPlateNo.setUserName(userCard.getUserName());
        newPlateNo.setMobile(userCard.getMobile());
        newPlateNo.setUserId(request.getUserId());
        newPlateNo.setPlateNo(request.getPlateNo());
        newPlateNo.setCarInputType(request.getCarInputType());
        newPlateNo.setBindTime(request.getTime());
        newPlateNo.setHasBind(true);
        newPlateNo.setDel(false);
        newPlateNo.setSource(BindSourceEnum.STANDARD_BIND.getCode());
        newPlateNo.setCreateTime(LocalDateTime.now());
        newPlateNo.setUpdateTime(LocalDateTime.now());
        //endregion
       var plateNo=bindCarRepository.getPlateNoByMallIdAndUserIdAndPlateNo(newPlateNo.getMallid(), newPlateNo.getUserId(), newPlateNo.getPlateNo());
       if(request.getAction()==1){//绑定车牌
           if(plateNo!=null&&plateNo.isHasBind()){
               return new BizResult(0,"已绑定");
           }else if(plateNo==null||!plateNo.getBindTime().equals(newPlateNo.getBindTime())){
               bindCarRepository.saveEntity(newPlateNo);
                if(newPlateNo.getId()<=0){
                    return new BizResult(0,"操作异常");
                }
           }
       }else if(request.getAction()==2){//解绑车牌
           if(plateNo==null){//添加数据
               newPlateNo.setUnBindTime(request.getTime());
               newPlateNo.setUnBindMallId(request.getMallId());
               newPlateNo.setUnBindType(3);
               newPlateNo.setHasBind(false);
               newPlateNo.setSource(BindSourceEnum.STANDARD_UNBIND.getCode());
               newPlateNo.setBindTime(null);
               bindCarRepository.saveEntity(newPlateNo);
           }else if(plateNo.isHasBind()){
               return unbindCar(groupId,request.getMallId(),
                       request.getUserId(),request.getCarInputType(),request.getPlateNo(), UnBindTypeEnum.STANDARD.getCode(),request.getTime());
           }else{
               return new BizResult(0,"已解绑");
           }
       }else{
           return new BizResult(0,"参数异常");
       }
       return new BizResult();
    }

    /**
     * 绑定车牌
     * @return
     */
    public  BizResult<BindCarResultDto> bindCar(BindAndUnBindCarRequest request){
        //region 获取会员信息
        var userCard = getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        //endregion
        //region 获取集团ID
        long groupId=request.getGroupId();
        String mallName=request.getMallName();
        if(request.getGroupId()<=0||StringUtils.isEmpty(mallName)){
            var mallINfo=getMallInfoByMallId(request.getMallID());
            groupId = mallINfo.GroupID;
            mallName=mallINfo.MallName;
        }
        //endregion
        //region 判断车牌是否被绑定
        var bindPlateNos=bindCarRepository.getPlateNoByPlateNo(groupId, request.getCarInputType(),request.getPlateNo());
        var unUser=bindPlateNos.stream().filter(x->!LoginUtil.getUserId().equals(x.getUserId())).findFirst().orElse(null);
        if(unUser!=null) {
            BindCarResultDto result = new BindCarResultDto();
            result.setMobile(formatPhoneNumber(unUser.getMobile(), 3, 4));
            try {
                var mallRes = mallClient.GetMallInfo(new GetMallInfoRequest(request.getMallID()));
                if (mallRes.getCode() == 1 && mallRes.getData() != null) {
                    result.setTel(mallRes.getData().Telphone);
                }
            } catch (Exception ex) {

            }
            return new BizResult(1155, "", result);
        }
        //endregion
        //region 获取绑定车牌配置
        var groupSetting=bindCarSettingRepository.getGroupSetting(groupId);
        var mallSetting=getMallBindCarSetting(request.getMallID());
        //endregion
        //region  计算总绑定车牌数
        //region 获取集团下的该用户绑定的车牌号
        var groupPlateNo=bindCarRepository.getPlateNoByGroupId(groupId,LoginUtil.getUserId());
        List<BindCar> uniqueGroupPlateNo = groupPlateNo.stream()
                .collect(Collectors.groupingBy(
                        obj -> obj.getCarInputType() + "_" + obj.getPlateNo(), // 复合键
                        Collectors.collectingAndThen(
                                Collectors.toList(), // 将每组的元素收集到List中
                                list -> list.get(0) // 选择每组的第一个元素
                        )
                )).values().stream().collect(Collectors.toList());
        if(groupSetting!=null&&groupSetting.getBindCarNumber()<=uniqueGroupPlateNo.size()&&!uniqueGroupPlateNo.stream().anyMatch(x->x.getPlateNo().equals(request.getPlateNo()))){
           return new BizResult(0,"集团车辆绑定达到上限");
        }
        //endregion
        //region 该商场绑定的车牌
        var mallPlateNo=groupPlateNo.stream().filter(x->x.mallid.equals(request.getMallID())).collect(Collectors.toList());
        if(mallSetting!=null&&mallSetting.getBindCarNumber()<=mallPlateNo.size()&&!mallPlateNo.stream().anyMatch(x->x.getPlateNo().equals(request.getPlateNo()))){
            return new BizResult(0,"车辆绑定达到上限");
        }
        if(mallPlateNo.stream().anyMatch(x->x.getCarInputType().equals(request.getCarInputType())&&x.getPlateNo().equals(request.getPlateNo()))){
            return new BizResult(0,"车辆重复绑定");
        }
        //endregion
        //endregion
        //region 计算当月绑定次数
        //region 集团
        var groupBindCarList=   bindCarRepository.getBindCarCountByMonth(groupId,LoginUtil.getUserId());
        if(groupSetting!=null&&groupSetting.getMonthNumberLimited()>0&&groupSetting.getMonthNumberLimited()<=groupBindCarList.size()){
            return new BizResult(0,"集团当月车辆绑定次数达到上限");
        }
        //endregion
        //region 商场
        var mallBindCarList= groupBindCarList.stream().filter(x->x.getMallid().equals(request.getMallID())).collect(Collectors.toList());
        if(mallSetting!=null&&mallSetting.getNumberLimited()>0&&mallSetting.getNumberLimited()<=mallBindCarList.size()){
            return new BizResult(0,"当月车辆绑定次数达到上限");
        }
        //endregion
        //endregion
        //region 计算车牌每月被人绑定的次数
        if(groupSetting.getMonthPlateNoNumberLimited()>0||groupSetting.getMonthPlateNoBindUserNumberLimited()>0){
            var plateNoBindCarList=bindCarRepository.getBindCarCountByMonthAndCar(groupId,request.getPlateNo(),request.getCarInputType());
            if(!CollectionUtils.isEmpty(plateNoBindCarList)&&groupSetting.getMonthPlateNoNumberLimited()>0&&groupSetting.getMonthPlateNoNumberLimited()<=plateNoBindCarList.size()){
                return new BizResult(0,"该车牌已达到绑定次数上限");
            }
            if(!CollectionUtils.isEmpty(plateNoBindCarList)&&groupSetting.getMonthPlateNoBindUserNumberLimited()>0){
                Map<Long, List<BindCar>> groupedByUserID = plateNoBindCarList.stream()
                        .collect(Collectors.groupingBy(BindCar::getUserId));
                if(!groupedByUserID.containsKey(LoginUtil.getUserId())&&groupSetting.getMonthPlateNoBindUserNumberLimited()<=groupedByUserID.size()){
                    return new BizResult(0,"该车牌已达到绑定人数上限");
                }
            }
        }
        //endregion
        //region 初始化PlateNo数据
        BindCar newPlateNo=new BindCar();
        // 商场集团信息
        newPlateNo.setMallid(request.getMallID());
        newPlateNo.setGroupId(groupId);
        newPlateNo.setMallName(mallName);
        //用户信息
        newPlateNo.setUserName(userCard.getUserName());
        newPlateNo.setMobile(userCard.getMobile());
        newPlateNo.setUserId(LoginUtil.getUserId());
        //车牌信息
        newPlateNo.setPlateNo(request.getPlateNo());
        newPlateNo.setBindTime(LocalDateTime.now());
        newPlateNo.setCarInputType(request.getCarInputType());
        newPlateNo.setHasBind(true);
        newPlateNo.setDel(false);
        newPlateNo.setSource(BindSourceEnum.CUSTOM_USER.getCode());
        newPlateNo.setCreateTime(LocalDateTime.now());
        newPlateNo.setUpdateTime(LocalDateTime.now());
        //endregion
        bindCarRepository.saveEntity(newPlateNo);
        com.jd.mallcoo.custom.core.client.park.dto.BindCarRequest bindCarRequest=new com.jd.mallcoo.custom.core.client.park.dto.BindCarRequest();
        bindCarRequest.setMallId(request.getMallID());
        bindCarRequest.setBindTime(newPlateNo.getBindTime());
        bindCarRequest.setCarInputType(newPlateNo.getCarInputType());
        bindCarRequest.setPlateNo(newPlateNo.getPlateNo());
        bindCarRequest.setUserId(newPlateNo.getUserId());
        var bindCarRes=clientPark.BindCarCustomV1(bindCarRequest);
        bindCarRepository.updateLog(newPlateNo.getId(),bindCarRes.getCode()==1?"成功":"失败："+bindCarRes.getMessage(),"");
        if(bindCarRes.getCode()!=1){//绑定失败，删除记录
            bindCarRepository.updateBindStatus(newPlateNo.getId(),true);
        }
        return new BizResult(bindCarRes.getCode(),bindCarRes.getMessage());
    }
    public static String formatPhoneNumber(String phoneNumber, int showLeadingDigits, int showTrailingDigits) {
        try {
            // 移除所有非数字字符
            String digitsOnly = phoneNumber.replaceAll("[^\\d]", "");

            // 确保手机号长度足够
            if (digitsOnly.length() < showLeadingDigits + showTrailingDigits) {
                return phoneNumber;
            }

            // 获取前几位和后几位数字
            String leadingDigits = digitsOnly.substring(0, showLeadingDigits);
            String trailingDigits = digitsOnly.substring(digitsOnly.length() - showTrailingDigits);

            // 计算需要隐藏的星号数量
            int starsCount = digitsOnly.length() - showLeadingDigits - showTrailingDigits;
            String stars = "*".repeat(starsCount);

            // 返回格式化后的手机号
            return leadingDigits + stars + trailingDigits;
        }catch (Exception EX){
            return phoneNumber;
        }

    }
    /**
     * 解绑
     * @return
     */
    public BizResult unBindCar(BindAndUnBindCarRequest request){
        //region 获取集团ID
        var mallINfo=getMallInfoByMallId(request.getMallID());
        long groupId = mallINfo.GroupID;
        //endregion
       return unbindCar(groupId,request.getMallID(),LoginUtil.getUserId(),request.getCarInputType(),request.getPlateNo(), UnBindTypeEnum.CUSTOM_USER.getCode(),LocalDateTime.now());
    }

    public BizResult unbindCar(long groupId,long mallId,long userId,int carInputType,String plateNo,int unBindType,LocalDateTime unBindTime){
        //region 获取集团下的该用户绑定的车牌号
        var groupPlateNo=bindCarRepository.getPlateNoByGroupId(groupId,userId, carInputType,plateNo);
        //endregion
        //region 解绑车牌
        BindCar unBindPlateNo=new BindCar();
        unBindPlateNo.setUnBindTime(unBindTime);
        unBindPlateNo.setUnBindMallId(mallId);
        unBindPlateNo.setUnBindType(unBindType);
        unBindPlateNo.setHasBind(false);
        bindCarRepository.BatchUnBind(groupPlateNo.stream().map(x->x.getId()).collect(Collectors.toList()), unBindPlateNo);
        //endregion
        //region 循环解绑车牌
        for (var plateNoItem: groupPlateNo) {
            try {
                UnBindCarRequest unBindCarRequest=new UnBindCarRequest();
                unBindCarRequest.setMallId(plateNoItem.getMallid());
                unBindCarRequest.setCarInputType(plateNoItem.getCarInputType());
                unBindCarRequest.setPlateNo(plateNoItem.getPlateNo());
                unBindCarRequest.setUserId(LoginUtil.getUserId());
                var bindCarRes=clientPark.UnBindCar(unBindCarRequest);
                bindCarRepository.updateLog(plateNoItem.getId(),"",bindCarRes.getCode()==1?"成功":bindCarRes.getMessage());
            }catch (Exception ex){
                bindCarRepository.updateLog(plateNoItem.getId(),"",ex.getMessage());
            }

        }
        //endregion
        return new BizResult();
    }
    /**
     * 获取当前集团下绑定的车牌号
     * @return
     */
    public BizResult<BindCarDto> getBindCar(BaseMallIDRequest request) {
        BindCarDto result = new BindCarDto();
        //region 获取集团ID
        var mallINfo = getMallInfoByMallId(request.getMallID());
        long groupId = mallINfo.GroupID;
        //endregion
        //region 获取绑定车牌配置
        //region 获取绑定车牌配置
        var groupSetting = bindCarSettingRepository.getGroupSetting(groupId);
        var mallSetting = getMallBindCarSetting(request.getMallID());
        //endregion
        //endregion
        //region 获取集团下的该用户绑定的车牌号
        var groupPlateNo = bindCarRepository.getPlateNoByGroupId(groupId, LoginUtil.getUserId());
        //endregion
        List<BindCar> uniqueGroupPlateNo = groupPlateNo.stream()
                .collect(Collectors.groupingBy(
                        obj -> obj.getCarInputType() + "_" + obj.getPlateNo(), // 复合键
                        Collectors.collectingAndThen(
                                Collectors.toList(), // 将每组的元素收集到List中
                                list -> list.get(0) // 选择每组的第一个元素
                        )
                )).values().stream().collect(Collectors.toList());
        if (groupSetting != null) {
            result.setBindCarTotalByGroup(groupSetting.getBindCarNumber());
        }
        if (mallSetting != null) {
            result.setBindCarTotalByMall(mallSetting.getBindCarNumber());
        }
        result.setGroupPlateNo(uniqueGroupPlateNo.stream().map(x -> {
            BindCarDto.PlateNoInfo plateNoInfo = new BindCarDto.PlateNoInfo();
            plateNoInfo.setPlateNo(x.getPlateNo());
            plateNoInfo.setCarInputType(x.getCarInputType());
            return plateNoInfo;
        }).collect(Collectors.toList()));
        if(!CollectionUtils.isEmpty(result.getGroupPlateNo())){
            result.setBindCarCountByGroup(result.getGroupPlateNo().size());
        }
        result.setMallPlateNo(groupPlateNo.stream().filter(x -> x.getMallid().equals(request.getMallID())).map(x -> {
            BindCarDto.PlateNoInfo plateNoInfo = new BindCarDto.PlateNoInfo();
            plateNoInfo.setPlateNo(x.getPlateNo());
            plateNoInfo.setCarInputType(x.getCarInputType());
            return plateNoInfo;
        }).collect(Collectors.toList()));
        if(!CollectionUtils.isEmpty(result.getMallPlateNo())){
            result.setBindCarCountByMall(result.getMallPlateNo().size());
        }
        //获取剩余次数
        //region 计算当月绑定次数
        //region 集团
        var groupBindCarList=   bindCarRepository.getBindCarCountByMonth(groupId,LoginUtil.getUserId());
        if(groupSetting!=null&&groupSetting.getMonthNumberLimited()>0){
            result.setSurplusTimesOfMonthByGroup(groupSetting.getMonthNumberLimited()-groupBindCarList.size());
            result.setMonthNumberLimitedByGroup(groupSetting.getMonthNumberLimited());
        }
        //endregion
        //region 商场
        var mallBindCarList= groupBindCarList.stream().filter(x->x.getMallid().equals(request.getMallID())).collect(Collectors.toList());
        if(mallSetting!=null&&mallSetting.getNumberLimited()>0){
            result.setSurplusTimesOfMonthByMall(mallSetting.getNumberLimited()-mallBindCarList.size());
            result.setMonthNumberLimitedByMall(mallSetting.getNumberLimited());
        }
        //endregion
        return new BizResult<>(result);
    }

    /**
     * 绑定车牌变更
     * @param request
     * @return
     */
    public BizResult changeBindCar(ChangeBindCarRequest request) {
        //region 获取会员信息
        var user = getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        //endregion
        //region 获取集团ID
        var mallINfo = getMallInfoByMallId(request.getMallID());
        long groupId = mallINfo.GroupID;
        //endregion
        //region 查询车牌的绑定情况
        var bindPlateNos = bindCarRepository.getPlateNoByPlateNo(groupId, request.getCarInputType(), request.getPlateNo());
        //endregion
        //region 判断车牌是否被绑定当前用户绑定
        var unUser = bindPlateNos.stream().filter(x -> !LoginUtil.getUserId().equals(x.getUserId())).findFirst().orElse(null);
        if (unUser == null) {
           return new BizResult(0,"当前车牌号不支持换绑");
        }
        //endregion
        //region 解绑车牌
        //region 变更数据库
        BindCar unBindPlateNo=new BindCar();
        unBindPlateNo.setUnBindTime(LocalDateTime.now());
        unBindPlateNo.setUnBindMallId(request.getMallID());
        unBindPlateNo.setUnBindType(UnBindTypeEnum.OTHERS_CHANGE_UNBIND.getCode());
        unBindPlateNo.setHasBind(false);
        unBindPlateNo.setUnBindOperator(user.getMobile());
        bindCarRepository.BatchUnBind(bindPlateNos.stream().map(x->x.getId()).collect(Collectors.toList()), unBindPlateNo);
        //endregion
        //region 循环解绑车牌
        for (var plateNoItem: bindPlateNos) {
            try {
                UnBindCarRequest unBindCarRequest=new UnBindCarRequest();
                unBindCarRequest.setMallId(plateNoItem.getMallid());
                unBindCarRequest.setCarInputType(plateNoItem.getCarInputType());
                unBindCarRequest.setPlateNo(plateNoItem.getPlateNo());
                unBindCarRequest.setUserId(plateNoItem.getUserId());
                var bindCarRes=clientPark.UnBindCar(unBindCarRequest);
                bindCarRepository.updateLog(plateNoItem.getId(),"",bindCarRes.getCode()==1?"成功":bindCarRes.getMessage());
            }catch (Exception ex){
                bindCarRepository.updateLog(plateNoItem.getId(),"",ex.getMessage());
            }
        }
        //endregion
        //endregion
        //region 绑定车牌
        BindAndUnBindCarRequest bindCarRequest=new BindAndUnBindCarRequest();
        bindCarRequest.setCarInputType(request.getCarInputType());
        bindCarRequest.setMallID(request.getMallID());
        bindCarRequest.setPlateNo(request.getPlateNo());
        bindCarRequest.setGroupId(groupId);
        bindCarRequest.setMallName(mallINfo.MallName);
        return  bindCar(bindCarRequest);
        //endregion
    }
    //endregion
    //region service api

    /**
     * IMS 发消息
     */
    public BizResult sendMessage(BaseUserIdRequest request) {

        request.setUserId(LoginUtil.getUserId());
        //验证Redis
        String redisKey = String.format("XingHe_POC_Send_Message:%d_%d", request.getMallID(), request.getUserId());
        if(redisTemplate.exists(redisKey)){
            throw new BizException(10001, "您不能再参加该互动");
        }
        //验证会员
        var memberInfo = getMallcard(request, true);

        Map<String, String> parameters = new HashMap<>();
        parameters.put("MallID", String.valueOf(request.getMallID()));
        parameters.put("UserID", request.getUserId().toString());
        parameters.put("Mobile", memberInfo.getMobile());
        parameters.put("CreateTime", DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), DateTimeUtil.DATETIME_FORMAT));

        mqMessageUtil.sendMessage("XingHePOCSendMessage", parameters);

        //加缓存
        // 获取当前时间
        LocalDateTime now = LocalDateTime.now();
        LocalDateTime midnight = now.toLocalDate().atTime(LocalTime.MIDNIGHT).plusDays(1);
        // 计算当前时间到 第二天 0 点的时间差
        Duration duration = Duration.between(now, midnight);
        //发IMS 消息
        redisTemplate.set(redisKey, request.getUserId(), duration.toSeconds());

        return BizResultUtil.success();
    }
    //endregion

    //region 星河山姆券
    @Autowired
    private  ShanMuFreeParkingRepository shanMuFreeParkingRepository;
    @Autowired
    private MqSendService mqSendService;
    public  BizResult  freeParkingByPlateNo(FreeParkingByPlateNoRequest request) {
        //region 获取用户信息
        var userRes = getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        //endregion
        if(shanMuFreeParkingRepository.getShanMuFreeParkingByDay(request.getMallID(),LoginUtil.getUserId())!=null){
            return new BizResult(0,"领取失败，您已领过该优惠券");
        }
        //region 初始化数据
        ShanMuFreeParking shanMuFreeParking = new ShanMuFreeParking();
        shanMuFreeParking.setPlateNo(request.getPlateNo());
        shanMuFreeParking.setMobile(userRes.getMobile());
        shanMuFreeParking.setUserId(userRes.getID());
        shanMuFreeParking.setHasMqSend(false);
        shanMuFreeParking.setMallid(request.getMallID());
        shanMuFreeParking.setDel(false);
        shanMuFreeParking.setCreateTime(LocalDateTime.now());
        shanMuFreeParking.setUpdateTime(LocalDateTime.now());
        shanMuFreeParkingRepository.saveEntity(shanMuFreeParking);
        if (shanMuFreeParking.getId() <= 0) {
            return new BizResult(0, "系统内部异常");
        }
        //endregion
        //region 调用山姆接口
        ObjectMapper objectMapper = new ObjectMapper();
        JsonNode rootNode =null;
        try {
            var resp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMethod("FreeParkingByPlateNo");
                setMallID(request.getMallID());
                setArgs(Arrays.asList(request.getPlateNo()));
            }});
            resp.success();
            shanMuFreeParkingRepository.update(shanMuFreeParking.getId(),JsonUtil.obj2String(resp.getData()),null,"","");
            rootNode=objectMapper.readTree(resp.getData());
            JsonNode valueNode = rootNode.get("freeParking");
            if (valueNode != null) {
                String value = valueNode.asText(); // 假设值是文本类型
                 if(value.toLowerCase().equals("true")){
                     //region
                      try {
                          Map<String,Object> result=new HashMap<>();
                          result.put("PlateNo",shanMuFreeParking.getPlateNo());
                          result.put("UserID",shanMuFreeParking.getUserId());
                          result.put("MallID",shanMuFreeParking.getMallid());
                          result.put("Time",shanMuFreeParking.getCreateTime());
                          var mqResult=mqSendService.sendMessage("customtopic", "custom.xinghe.freeParking." + shanMuFreeParking.getMallid(), result);
                          shanMuFreeParkingRepository.update(shanMuFreeParking.getId(),"",mqResult,"","");
                          if(!mqResult){
                              return new BizResult(0, "发送停车券失败");
                          }
                      }catch (Exception ex){
                          shanMuFreeParkingRepository.update(shanMuFreeParking.getId(),"",null,ex.getMessage(),"");
                          return new BizResult(0,"发送停车券异常");
                      }
                     //endregion
                 }
            } else {
                return new BizResult(0,"数据异常");
            }
        }catch (Exception ex){
            shanMuFreeParkingRepository.update(shanMuFreeParking.getId(),"",null,"",ex.getMessage());
            return new BizResult(0, ex.getMessage());
        }
        //endregion
        return new BizResult(rootNode);
    }
    //endregion



    //region 黑卡升级
    @Autowired
    private  PreUpgradeBlackCardRecordRepository preUpgradeBlackCardRecordRepository;
    private  List<MallInfoSimpleModel> getGroupMallList(long mallId) {
        GetGroupMallRequest getGroupMallRequest = new GetGroupMallRequest();
        getGroupMallRequest.setMallId(mallId);
        var groupMallListRes = mallClient.GetGroupMallList(getGroupMallRequest);
        if (groupMallListRes.getCode() != 1) {
            throw new BizException(0, "未获取到同集团下的所有商场"+groupMallListRes.getMessage());
        }
        var result=groupMallListRes.getData().getList();
        if(CollectionUtils.isEmpty(result)){
            throw new BizException(0, "未获取到同集团下的所有商场");
        }
        result.addAll(
                Arrays.stream("南京星河COCO City,星盛商业,星河第三空间,中山天奕星河COCO City,鄂尔多斯星河COCO City,嘉兴星河COCO City,常州星河COCO City,厦门星河COCO Park,星河COCO Garden,深圳龙华星河iCO,深圳龙华星河COCO City,深圳龙岗星河COCO Park,深圳星河WORLD•COCO Park,深圳福田星河COCO Park,广州健康港星河COCO Park,广州南沙星河COCO Park,山水奥莱·六安星河COCO City,江阴星河COCO City,济宁星河iCO,日照星河iCO".split(","))
                        .map(x -> {
                            MallInfoSimpleModel mallInfoSimpleModel = new MallInfoSimpleModel();
                            mallInfoSimpleModel.setMallId(12066);
                            mallInfoSimpleModel.setMallName(x);
                            mallInfoSimpleModel.setGroupId(844);
                            return mallInfoSimpleModel; // 显式返回对象
                        })
                        .collect(Collectors.toList())
        );
        return result;
    }
    public BizResult pullingPreUpgradeBlackCard(long mallId){
        asyncService.asyncDo(()->{
            //region 获取集团商场
            var mallList=getGroupMallList(mallId);
            //endregion
            long groupId=mallList.get(0).getGroupId();
            GetBIReportRequest getBIReportRequest = new GetBIReportRequest();
            getBIReportRequest.setMallId(mallId);
            //region 查询条件
            getBIReportRequest.setConditions(new ArrayList<>());
            //endregion
            getBIReportRequest.setApiKey("XingHe_BlackCardUpgrade_365Consume");
            LocalDate newData= LocalDate.now();
            getBIReportRequest.setEndTime(LocalDateTime.of(newData.plusDays(-1),LocalTime.of(0,0,0)) );
            getBIReportRequest.setStartTime(getBIReportRequest.getEndTime().plusDays(-364));
            var yearRes=customExtConfigClient.getBIReport(getBIReportRequest);
            List<Map<String,String>> year=new ArrayList();
            if(yearRes.getCode() == 1 && !CollectionUtils.isEmpty(yearRes.getData())){
                for (var date : yearRes.getData()) {
                    Map entity = (Map) date;
                    year.add(entity);
                }
            }
            getBIReportRequest.setStartTime(getBIReportRequest.getEndTime());
            getBIReportRequest.setApiKey("XingHe_BlackCardUpgrade_YesterdayConsume");
            var yesterdayRes=customExtConfigClient.getBIReport(getBIReportRequest);
            List<Map<String,String>> yesterday=new ArrayList();
            if(yesterdayRes.getCode() == 1 && !CollectionUtils.isEmpty(yesterdayRes.getData())){
                for (var date : yesterdayRes.getData()) {
                    Map entity = (Map) date;
                    yesterday.add(entity);
                }
            }
            getBIReportRequest.setApiKey("XingHe_BlackCardUpgrade_User");
            getBIReportRequest.setEndTime(null);
            getBIReportRequest.setStartTime(null);
            var biRes = customExtConfigClient.getBIReport(getBIReportRequest);
            if (biRes.getCode() == 1 && !CollectionUtils.isEmpty(biRes.getData())) {
                List<PreUpgradeBlackCardRecord> result = new ArrayList<>();
                for (var date : biRes.getData()) {
                    PreUpgradeBlackCardRecord item = new PreUpgradeBlackCardRecord();
                    item.setCreateTime(LocalDateTime.now());
                    item.setUpdateTime(LocalDateTime.now());
                    item.setGroupId(groupId);
                    item.setMetadata(JsonUtil.obj2String(date));
                    try {
                        Map entity = (Map) date;
                        if (entity != null) {
                            item.setCardNo(getStringValue(entity,"_membercard_id_dim"));
                            item.setMobile(getStringValue(entity,"_mobile_dim"));
                            item.setCardOpenMallName(getStringValue(entity,"_card_source_dim"));
                            item.setLastConsumeMallName(getStringValue(entity,"userfeature_513_mallname_dim"));
                            item.setLastConsumeTime(getLocalDateTimeValue(entity,"userfeature_514_time_dim"));
                            item.setUserId(getLongValue(entity,"_uid_dim"));
                            item.setCardTypeNameBefore(getStringValue(entity,"_membercard_dim"));
                        }
                        if(!StringUtils.isEmpty(item.getCardOpenMallName())){
                            var cardOpenMall=mallList.stream().filter(x->x.getMallName().equals(item.getCardOpenMallName())).findFirst().orElse(null);
                            if(cardOpenMall!=null){
                                item.setCardOpenMallId(cardOpenMall.getMallId());
                            }
                        }
                        if(!StringUtils.isEmpty(item.getLastConsumeMallName())){
                            var cardOpenMall=mallList.stream().filter(x->x.getMallName().equals(item.getLastConsumeMallName())).findFirst().orElse(null);
                            if(cardOpenMall!=null){
                                item.setLastConsumeMallId(cardOpenMall.getMallId());
                            }
                        }
                        if(item.getLastConsumeMallId()>0){
                            if(!StringUtils.isEmpty(item.getCardNo())){
                                //region 获取会员信息
                                var mallCard=getMallcardByCardNo(item.getLastConsumeMallId(),item.getCardNo(),false);
                                if(mallCard!=null){
                                    item.setUserId(mallCard.getUID());
                                    item.setCardTypeIdBefore(mallCard.getCardTypeID());
                                    item.setCardTypeNameBefore(mallCard.getCardTitle());
                                }
                                //endregion 获取会员信息
                            }
                            if(item.getUserId()<=0&&!StringUtils.isEmpty(item.getMobile())){
                                //region 获取会员信息
                                var mallCard=getMallCardByMobile(item.getLastConsumeMallId(),item.getMobile(),false);
                                if(mallCard!=null){
                                    item.setUserId(mallCard.getUID());
                                    item.setCardNo(mallCard.getCardNo());
                                }
                                //endregion 获取会员信息
                            }
                            if(item.getUserId()>0){
                                //region 获取昵称
                                var user=getCurrUser(new BaseUserIdRequest(item.getUserId(),item.getLastConsumeMallId()),false);
                                if(user!=null){
                                    item.setNickName(user.getNickName());
                                }
                                //endregion

                            }
                        }
                        var yearInfo=year.stream().filter(x->x.containsKey("_membercard_id_dim")&&getStringValue(x,"_membercard_id_dim").equals(item.getCardNo())).findFirst().orElse(null);
                        if(yearInfo!=null){
                            item.setYearConsume(getStringValue(yearInfo,"payment_amount_sum_25001"));
                        }
                        var yesterdayInfo=yesterday.stream().filter(x->x.containsKey("_membercard_id_dim")&&getStringValue(x,"_membercard_id_dim").equals(item.getCardNo())).findFirst().orElse(null);
                        if(yesterdayInfo!=null){
                            item.setYesterdayConsume(getStringValue(yesterdayInfo,"payment_amount_sum_25001"));
                        }
                        item.setStatus(-1);
                        if(!StringUtils.isEmpty(item.getCardNo())&&item.getUserId()>0){
                            if(!preUpgradeBlackCardRecordRepository.existsPreUpgradeBlackCard(item.getGroupId(),item.getCardNo()))
                            {
                                item.setStatus(0);
                            }
                        }
                    } catch (Exception ex) {
                        item.setRemarks(ex.getMessage());
                    }finally {
                        preUpgradeBlackCardRecordRepository.saveEntity(item);
                    }
                }
            }
        });
        return new BizResult();
    }

    public BizResult pullingPreUpgradeBlackCardV2(long mallId) {
        asyncService.asyncDo(()->{
            //region 获取集团商场
            var mallList=getGroupMallList(mallId);
            //endregion
            long groupId=mallList.get(0).getGroupId();
            GetBIReportRequest getBIReportRequest = new GetBIReportRequest();
            getBIReportRequest.setMallId(mallId);
            //region 查询条件
            getBIReportRequest.setConditions(new ArrayList<>());
            //endregion
            getBIReportRequest.setApiKey("XingHe_BlackCardUpgrade_365Consume");
            LocalDate newData= LocalDate.now();
            getBIReportRequest.setEndTime(LocalDateTime.of(newData.plusDays(-1),LocalTime.of(0,0,0)) );
            getBIReportRequest.setStartTime(getBIReportRequest.getEndTime().plusDays(-364));
            var yearRes=customExtConfigClient.getBIReport(getBIReportRequest);
            List<Map<String,String>> year=new ArrayList();
            if(yearRes.getCode() == 1 && !CollectionUtils.isEmpty(yearRes.getData())){
                for (var date : yearRes.getData()) {
                    Map entity = (Map) date;
                    year.add(entity);
                }
            }
            getBIReportRequest.setStartTime(getBIReportRequest.getEndTime());
            getBIReportRequest.setApiKey("XingHe_BlackCardUpgrade_YesterdayConsume");
            var yesterdayRes=customExtConfigClient.getBIReport(getBIReportRequest);
            List<Map<String,String>> yesterday=new ArrayList();
            if(yesterdayRes.getCode() == 1 && !CollectionUtils.isEmpty(yesterdayRes.getData())){
                for (var date : yesterdayRes.getData()) {
                    Map entity = (Map) date;
                    yesterday.add(entity);
                }
            }
            getBIReportRequest.setApiKey("XingHe_BlackCardUpgrade_User");
            getBIReportRequest.setEndTime(null);
            getBIReportRequest.setStartTime(null);
            var biRes = customExtConfigClient.getBIReport(getBIReportRequest);
            if (biRes.getCode() == 1 && !CollectionUtils.isEmpty(biRes.getData())) {
                List<PreUpgradeBlackCardRecord> result = new ArrayList<>();
                for (var date : biRes.getData()) {
                    PreUpgradeBlackCardRecord item = new PreUpgradeBlackCardRecord();
                    item.setCreateTime(LocalDateTime.now());
                    item.setUpdateTime(LocalDateTime.now());
                    item.setGroupId(groupId);
                    item.setMetadata(JsonUtil.obj2String(date));
                    try {
                        Map entity = (Map) date;
                        if (entity != null) {
                            item.setCardNo(getStringValue(entity,"_membercard_id_dim"));
                            item.setMobile(getStringValue(entity,"_mobile_dim"));
                            item.setCardOpenMallName(getStringValue(entity,"_card_source_dim"));
                            item.setLastConsumeMallName(getStringValue(entity,"userfeature_540_mallname_dim"));
                            item.setLastConsumeTime(getLocalDateTimeValue(entity,"userfeature_541_time_dim"));
                            item.setUserId(getLongValue(entity,"_uid_dim"));
                            item.setCardTypeNameBefore(getStringValue(entity,"_membercard_dim"));
                        }
                        if(!StringUtils.isEmpty(item.getCardOpenMallName())){
                            var cardOpenMall=mallList.stream().filter(x->x.getMallName().equals(item.getCardOpenMallName())).findFirst().orElse(null);
                            if(cardOpenMall!=null){
                                item.setCardOpenMallId(cardOpenMall.getMallId());
                            }
                        }
                        if(!StringUtils.isEmpty(item.getLastConsumeMallName())){
                            var cardOpenMall=mallList.stream().filter(x->x.getMallName().equals(item.getLastConsumeMallName())).findFirst().orElse(null);
                            if(cardOpenMall!=null){
                                item.setLastConsumeMallId(cardOpenMall.getMallId());
                            }
                        }
                        if(item.getLastConsumeMallId()>0){
                            if(!StringUtils.isEmpty(item.getCardNo())){
                                //region 获取会员信息
                                var mallCard=getMallcardByCardNo(item.getLastConsumeMallId(),item.getCardNo(),false);
                                if(mallCard!=null){
                                    item.setUserId(mallCard.getUID());
                                    item.setCardTypeIdBefore(mallCard.getCardTypeID());
                                    item.setCardTypeNameBefore(mallCard.getCardTitle());
                                }
                                //endregion 获取会员信息
                            }
                            if(item.getUserId()<=0&&!StringUtils.isEmpty(item.getMobile())){
                                //region 获取会员信息
                                var mallCard=getMallCardByMobile(item.getLastConsumeMallId(),item.getMobile(),false);
                                if(mallCard!=null){
                                    item.setUserId(mallCard.getUID());
                                    item.setCardNo(mallCard.getCardNo());
                                }
                                //endregion 获取会员信息
                            }
                            if(item.getUserId()>0){
                                //region 获取昵称
                                var user=getCurrUser(new BaseUserIdRequest(item.getUserId(),item.getLastConsumeMallId()),false);
                                if(user!=null){
                                    item.setNickName(user.getNickName());
                                }
                                //endregion

                            }
                        }
                        var yearInfo=year.stream().filter(x->x.containsKey("_membercard_id_dim")&&getStringValue(x,"_membercard_id_dim").equals(item.getCardNo())).findFirst().orElse(null);
                        if(yearInfo!=null){
                            item.setYearConsume(getStringValue(yearInfo,"payment_amount_sum_25001"));
                        }
                        var yesterdayInfo=yesterday.stream().filter(x->x.containsKey("_membercard_id_dim")&&getStringValue(x,"_membercard_id_dim").equals(item.getCardNo())).findFirst().orElse(null);
                        if(yesterdayInfo!=null){
                            item.setYesterdayConsume(getStringValue(yesterdayInfo,"payment_amount_sum_25001"));
                        }
                        item.setStatus(-1);
                        if(!StringUtils.isEmpty(item.getCardNo())&&item.getUserId()>0){
                            if(!preUpgradeBlackCardRecordRepository.existsPreUpgradeBlackCard(item.getGroupId(),item.getCardNo()))
                            {
                                item.setStatus(0);
                            }
                        }
                    } catch (Exception ex) {
                        item.setRemarks(ex.getMessage());
                    }finally {
                        preUpgradeBlackCardRecordRepository.saveEntity(item);
                    }
                }
            }
        });
        return new BizResult();
    }
    public String getStringValue(Map entity,String key){
        if(entity.containsKey(key)){
            var value=entity.get(key);
             if(value==null){
                 return "";
             }else{
                 return value.toString();
             }
        }else{
            return "";
        }
    }

    public LocalDateTime getLocalDateTimeValue(Map entity,String key){
        var value=getStringValue(entity,key);
        if(StringUtils.isEmpty(value)){
            return null;
        }else{
            return  LocalDateTime.parse(value,  DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
        }
    }

    public long getLongValue(Map entity,String key){
        var value=getStringValue(entity,key);
        if(StringUtils.isEmpty(value)){
            return 0;
        }else{
            return  Long.parseLong(value);
        }
    }
    //endregion

}
