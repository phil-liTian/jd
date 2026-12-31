package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONArray;
import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.*;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.*;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardRequest;
import com.jd.mallcoo.custom.contract.dto.tianhuan.CardBackGroundResponse;
import com.jd.mallcoo.custom.contract.dto.tianhuan.GiftListResponse;
import com.jd.mallcoo.custom.contract.dto.tianhuan.GiftTypeResponse;
import com.jd.mallcoo.custom.contract.dto.tianhuan.Preferential;
import com.jd.mallcoo.custom.contract.dto.tianhuan.nationalCoupon.BannerDto;
import com.jd.mallcoo.custom.contract.dto.tianhuan.nationalCoupon.BaseNationalActivityDto;
import com.jd.mallcoo.custom.contract.dto.tianhuan.nationalCoupon.NationalActivityDto;
import com.jd.mallcoo.custom.contract.dto.tianhuan.nationalCoupon.NationalCategoryDto;
import com.jd.mallcoo.custom.contract.dto.tianhuan.xingdong.LevelInfoDto;
import com.jd.mallcoo.custom.contract.dto.tianhuan.xingdong.XingdongActivityDto;
import com.jd.mallcoo.custom.contract.dto.tianhuan.xingdong.XingdongRightsCategoryDto;
import com.jd.mallcoo.custom.contract.dto.tianhuan.xingdong.XingdongRightsDto;
import com.jd.mallcoo.custom.contract.request.th.nationalCoupon.*;
import com.jd.mallcoo.custom.contract.request.th.xingdong.CategoryListByActivityAndLevelRequest;
import com.jd.mallcoo.custom.contract.request.th.xingdong.ReceiveXingdongCouponRequest;
import com.jd.mallcoo.custom.contract.request.th.xingdong.RightsByCategoryRequest;
import com.jd.mallcoo.custom.core.client.bi.BIOpenService;
import com.jd.mallcoo.custom.core.client.bi.dto.UserTagsRequest;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponRequest;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponUserInfo;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.gift.GiftClient;
import com.jd.mallcoo.custom.core.client.gift.dto.GetGiftInfosByIDListRequest;
import com.jd.mallcoo.custom.core.client.gift.dto.GiftCategoryRequest;
import com.jd.mallcoo.custom.core.client.medal.MedalClient;
import com.jd.mallcoo.custom.core.client.medal.dto.MedalRequest;
import com.jd.mallcoo.custom.core.client.medal.dto.UserMedalRequest;
import com.jd.mallcoo.custom.core.client.promotion.PromotionClient;
import com.jd.mallcoo.custom.core.client.promotion.dto.GetBatchByIDListRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.core.repository.mongo.tianhuan.THCradBackGroundRepository;
import com.jd.mallcoo.custom.core.repository.mongo.tianhuan.THGiftRepository;
import com.jd.mallcoo.custom.core.repository.mongo.tianhuan.THGiftTypeRepository;
import com.jd.mallcoo.custom.core.repository.mongo.tianhuan.THPreferentialRepository;
import com.jd.mallcoo.custom.core.repository.mongo.tianhuan.nationalCoupon.*;
import com.jd.mallcoo.custom.core.repository.mongo.tianhuan.xingdong.XingdongActivityRepository;
import com.jd.mallcoo.custom.core.repository.mongo.tianhuan.xingdong.XingdongExchangeRecordRepository;
import com.jd.mallcoo.custom.core.repository.mongo.tianhuan.xingdong.XingdongRightsCategoryRepository;
import com.jd.mallcoo.custom.core.repository.mongo.tianhuan.xingdong.XingdongRightsRepository;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.THGift;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.THPreferential;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.xingdong.XingdongExchangeRecord;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.util.Pair;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.RequestBody;
import reactor.util.function.Tuple2;
import reactor.util.function.Tuples;

import java.nio.charset.StandardCharsets;
import java.security.KeyFactory;
import java.security.KeyPair;
import java.security.KeyPairGenerator;
import java.security.PrivateKey;
import java.security.PublicKey;
import java.security.SecureRandom;
import java.security.Signature;
import java.security.spec.PKCS8EncodedKeySpec;
import java.security.spec.X509EncodedKeySpec;
import java.text.MessageFormat;
import java.text.SimpleDateFormat;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.format.DateTimeFormatter;
import java.time.temporal.ChronoUnit;
import java.util.*;
import java.util.concurrent.ThreadLocalRandom;
import java.util.stream.Collectors;
import java.util.stream.IntStream;

@Service
public class THService extends ServiceBase {
    @Autowired
    private THCradBackGroundRepository thCradBackGroundRepository;
    @Autowired
    private THPreferentialRepository thPreferentialRepository;
    @Autowired
    private THGiftTypeRepository thGiftTypeRepository;
    @Autowired
    private THGiftRepository thGiftRepository;
    @Autowired
    private GiftClient giftClient;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private PromotionClient promotionClient;

    private static final Logger logger = LoggerFactory.getLogger(THService.class);

    public CardBackGroundResponse cardBackGround(BaseUserIdRequest request) {
        var mallcard = getCurrUserCard(request);
        var entity = thCradBackGroundRepository.queryOne(Criteria.where("CardTypeID").is(mallcard.getCardTypeID()));
        if (entity == null) {
            throw new BizException(0, "未找到背景图配置");
        }
        return new CardBackGroundResponse() {{
            setCradBackGround(entity.getCradBackGround());
        }};
    }


    public List<Preferential> preferentialList(BaseUserIdRequest request) {
        List<Preferential> result = new ArrayList<>();
        var mallcard = getCurrUserCard(request, false);
        var where = createMallIdCriteria(request).orOperator(Criteria.where("Status").is(1), Criteria.where("Status").is(2));
        var list = thPreferentialRepository.query(where);
        list = list.stream().sorted((o1, o2) -> {
            var CardTypeID = 0;
            if (mallcard != null) {
                CardTypeID = mallcard.getCardTypeID();
            }
            if (o1.weight(CardTypeID) <= o2.weight(CardTypeID)) {
                return 1;
            } else {
                return -1;
            }
        }).collect(Collectors.toList());
        for (THPreferential item : list) {
            result.add(new Preferential() {{
                setPreferentialId(item.getPreferentialId());
                setPreferentialImg(item.getPreferentialImg());
                setPreferentialName(item.getPreferentialName());
                setPreferentialSmallImg(item.getPreferentialSmallImg());
                setPreferentialSubTitle(item.getPreferentialSubTitle());
                setStartTime(item.getStartTime());
                setEndTime(item.getEndTime());
            }});
        }
        return result;

    }


    public List<GiftTypeResponse> giftType(BaseMallIDRequest request) {
        var where = createMallIdCriteria(request);
        var list = thGiftTypeRepository.query(where, GiftTypeResponse.class);
        var giftTypesRes = giftClient.GetGiftCategoryList(new GiftCategoryRequest() {{
            MallID = request.getMallID();
            PageIndex = 1;
            PageSize = 2000;
        }});
        if (giftTypesRes.Code == 1) {
            var typeids = list.stream().map(x -> x.getTypeId()).collect(Collectors.toList());
            giftTypesRes.Data = giftTypesRes.Data.stream().filter(x -> typeids.contains(x.ID)).collect(Collectors.toList());
            return giftTypesRes.Data.stream().map(x -> {
                GiftTypeResponse temp = new GiftTypeResponse();
                temp.setTypeId(x.ID);
                temp.setTypeName(x.Name);
                return temp;
            }).collect(Collectors.toList());

        } else {
            return list;
        }
    }

    public List<GiftListResponse> giftList(IdRequest request) {
        var where = createMallIdCriteria(request).and("TypeId").is(request.getId()).orOperator(Criteria.where("Status").is(1), Criteria.where("Status").is(-3));
        var data = thGiftRepository.getPage(new PageModel() {{
            setPageSize(4);
            setPageIndex(1);
        }}, where, GiftListResponse.class, q -> q.with(Sort.by(Sort.Direction.DESC, "OrderRank")));
        return data.getData();
    }

    /**
     * 定时刷新列表状态
     *
     * @return
     */
    public Boolean updateListStatus() {
        asyncService.asyncDo(() -> {
            // 礼品 列表
            var giftOrders = thGiftRepository.query();//可兑换的礼品 及 null
            if (!giftOrders.isEmpty()) {
                var midList = giftOrders.stream().map(x -> x.getMallid()).distinct().collect(Collectors.toList());//test
                for (Long mid : midList) {
                    var giftIDs = giftOrders.stream().filter(x -> x.getMallid().equals(mid)).map(x -> x.getGiftId()).collect(Collectors.toList());
                    var nGiftList = giftClient.GetGiftInfosByGiftInfoIdLst(new GetGiftInfosByIDListRequest() {{
                        MallID = mid;
                        GiftInfoIdLst = giftIDs;
                    }});
                    if (nGiftList.Code == 1 && nGiftList.Data != null) {
                        //查询成功，更新礼品状态
                        for (var giftModel : nGiftList.Data) {
                            var orderModel = giftOrders.stream().filter(x -> x.getGiftId().equals(giftModel.getId())).findFirst().orElse(null);
                            if (orderModel != null) {
                                THGift dbModel = orderModel.CreateEntity();
                                dbModel.setStatus(giftModel.realStatus());
                                thGiftRepository.saveEntity(dbModel);
                                var count = thGiftRepository.count(Criteria.where("TypeId").is(orderModel.getTypeId()).and("Status").in(new ArrayList() {{
                                    add(1);
                                    add(-3);
                                }}));
                                if (count == 0) {
                                    var where = createMallIdCriteria(new BaseMallIDRequest() {{
                                        setMallID(orderModel.getMallid());
                                    }});
                                    where.and("TypeId").is(orderModel.getTypeId());
                                    var type = thGiftTypeRepository.queryOne(where);
                                    if (type != null) {
                                        thGiftTypeRepository.delById(type.CreateEntity());
                                    }
                                }

                            }

                        }
                    }
                }
            }

            //优惠列表
            var promotionOrders = thPreferentialRepository.query(); //启用
            if (!promotionOrders.isEmpty()) {
                var promotionIDs = promotionOrders.stream().map(x -> x.getPreferentialId()).collect(Collectors.toList());
                var nPromotionList = promotionClient.GetBatchByIDList(new GetBatchByIDListRequest() {{
                    setPromotionIDList(promotionIDs);
                }});
                if (nPromotionList.getCode() == 1 && nPromotionList.getData() != null) {
                    //查询成功，更新礼品状态
                    for (var promotionModel : nPromotionList.getData()) {
                        var orderModel = promotionOrders.stream().filter(x -> x.getPreferentialId().equals(promotionModel.getiD())).findFirst().orElse(null);
                        if (orderModel != null) {
                            THPreferential dbModel = orderModel.CreateEntity();
                            dbModel.setStatus(promotionModel.realStatus());
                            thPreferentialRepository.saveEntity(dbModel);
                        }

                    }
                }
            }

        });
        return true;
    }

    //region 天环变更美团点评来的用户的nickName到userName

    /**
     * 天环变更美团点评来的用户的nickName到userName
     *
     * @param request
     * @return
     */
    public BizResult MQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request) {
        if (request.getDataSource() != null && (request.getDataSource().equals(25) || request.getDataSource().equals(26))) {
            var extRes = getExtConfig(request.getMallId(), "TIANHUAN_MT_DP_UserName");
            if (StringUtils.isEmpty(extRes)) {
                throw new BizException(1, "未配置可使用的商场");
            }
            if (extRes.equals("1")) {
                //查询用户
                var user = getCurrUser(new BaseUserIdRequest() {{
                    setMallID(request.getMallId());
                    setUserId(request.getUserId());
                }});
                //查询会员
                var mallCard = getMallcard(new BaseUserIdRequest() {
                    {
                        setMallID(request.getMallId());
                        setUserId(request.getUserId());
                    }
                });
                if (StringUtils.isEmpty(mallCard.getUserName())) {
                    PostUserRequest postUserRequest = new PostUserRequest();
                    Map<String, String> map = new HashMap<>();
                    map.put("UserName", user.getNickName());
                    postUserRequest.setUserInfo(JSON.toJSONString(map));
                    postUserRequest.setUserPostCModel(new UserPostCModel() {{
                        setMallID(request.getMallId());
                        setID(request.getUserId());
                    }});
                    var updateRes = clientuser.postUser(postUserRequest);
                    return new BizResult(updateRes.getCode(), updateRes.getMessage());
                } else {
                    return new BizResult(1, "会员信息中姓名已存在");
                }
            } else {
                return new BizResult(1, "该商场未开启该功能");
            }
        } else {
            return new BizResult(1, "开卡来源不是美团或者点评");
        }
    }
    //endregion

    //region 全民惠
    @Autowired
    private NationalActivityRepository nationalActivityRepository;

    @Autowired
    private NationalCategoryBannerRepository nationalCategoryBannerRepository;

    @Autowired
    private NationalCategoryRepository nationalCategoryRepository;

    @Autowired
    private NationalActivityPutRepository nationalActivityPutRepository;

    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    @Autowired
    private NationalExchangeRecordRepository nationalExchangeRecordRepository;

    @Autowired
    private NationalExchangeStatisticsRepository nationalExchangeStatisticsRepository;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private RedisUtils redisTemplate;

    @Autowired
    private BIOpenService biOpenService;

    @Autowired
    private NationalCategoryBannerRecordRepository nationalCategoryBannerRecordRepository;

    @Autowired
    private NationalUserRepository nationalUserRepository;

    @Autowired
    private NationalStockRuleRepository nationalStockRuleRepository;

    @Autowired
    private NationalChangeStockRecordRepository nationalChangeStockRecordRepository;

    /**
     * 活动列表
     *
     * @param request 活动列表请求参数
     * @return 活动列表数据
     */
    public BizResult<List<BaseNationalActivityDto>> getActivityList(ActivityListRequest request) {
        //分类查询
        var category = nationalCategoryRepository.queryById(request.getCategoryId());
        if (category == null || category.getIsDel() || !category.getMallid().equals(request.getMallID())) {
            return new BizResult<>(1000, "活动已下架");
        }
        if (category.getStatus() != ActivityStatusEnum.NORMAL.getCode()) {
            return new BizResult<>(1000, "活动已下架");
        }
        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and(DBConsts.IS_DEL).is(false)
                .and("CategoryId").is(request.getCategoryId())
                .and("ActivityStatus").is(ActivityStatusEnum.NORMAL.getCode())
                .and("ActivityIsShow").is(true);
        Query query = new Query(criteria);
        query.skip((long) (request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, "ActivityRank"));
        var records = nationalActivityPutRepository.query(query);
        List<BaseNationalActivityDto> result = new ArrayList<>();
        if (!CollectionUtils.isEmpty(records)) {
            List<Long> activityIds = records.stream().map(NationalActivityPut::getActivityId).collect(Collectors.toList());
            List<NationalActivity> activities = nationalActivityRepository.query(Criteria.where(DBConsts.ID).in(activityIds));
            for (NationalActivityPut nationalActivityPut : records) {
                var activity = activities.stream().filter(x -> x.getId() == nationalActivityPut.getActivityId()).findFirst().orElseThrow();
                var activityDto = ModelConverterUtil.toVo(activity, BaseNationalActivityDto.class);
                //activityDto.setId(nationalActivityPut.getId());
                result.add(activityDto);
            }
        }
        return new BizResult<>(result);
    }

    /**
     * 获取分类详情
     *
     * @param request
     * @return
     */
    public BizResult<NationalCategoryDto> getCategory(IdRequest request) {
        var category = nationalCategoryRepository.queryById(request.getId());
        if (category == null || category.getIsDel() || !category.getMallid().equals(request.getMallID())) {
            return new BizResult<>(1000, "活动已下架");
        }
        if (category.getStatus() != ActivityStatusEnum.NORMAL.getCode()) {
            return new BizResult<>(1000, "活动已下架");
        }
        return new BizResult<>(ModelConverterUtil.toVo(category, NationalCategoryDto.class));
    }

    /**
     * 活动详情
     */
    public BizResult<NationalActivityDto> getActivity(ActivityRequest request) {
//        var activityPut = nationalActivityPutRepository.queryById(request.getActivityPutId());
//        if(activityPut==null){
//            return new BizResult<>(0,"活动不存在");
//        }
        var activity = nationalActivityRepository.queryById(request.getActivityPutId());
        if (activity == null) {
            return new BizResult<>(1000, "活动已下架");
        }
        if (activity.getStatus() != ActivityStatusEnum.NORMAL.getCode()) {
            return new BizResult<>(1000, "活动已下架");
        }
        var result = ModelConverterUtil.toVo(activity, NationalActivityDto.class);
        //region 校验勋章是否符合
        if(result.isHasMedal()){
            var medalRes=medalClient.getUserMedalListByUserID(new UserMedalRequest(request.getMallID(), LoginUtil.getUserId()));
            if(medalRes.getCode()==1&&medalRes.getData()!=null){
                var medal=medalRes.getData().stream().filter(x->x.getMedalID()==result.getMedalId()).findFirst().orElse(null);
                if(medal!=null){
                    result.setHasMedal(true);
                    result.setMedalName(medal.getMedalName());
                }
            }
            if(StringUtils.isEmpty(result.getMedalName())){
                MedalRequest medalRequest=new MedalRequest();
                medalRequest.setId(result.getMedalId());
                var medalInfoRes=medalClient.getMedalList(medalRequest);
                if(medalInfoRes.getCode()==1&&medalInfoRes.getData()!=null&&!CollectionUtils.isEmpty(medalInfoRes.getData().getData())){
                    var medal=medalInfoRes.getData().getData().stream().filter(x->x.getId()==result.getMedalId()).findFirst().orElse(null);
                    if(medal!=null){
                        result.setMedalName(medal.getName());
                    }
                }
            }
        }

        //endregion
        if (!CollectionUtils.isEmpty(result.getCardTypeIds())) {
            var mallCardSettingRes = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
            if (!CollectionUtils.isEmpty(mallCardSettingRes.getData())) {
                result.setCardTypeLimit(mallCardSettingRes.getData().stream().filter(item -> result.getCardTypeIds().contains(item.getId())).collect(Collectors.toList()));
            }
        }
        return new BizResult<>(result);
    }

    /**
     * 获取全民惠配置
     *
     * @return
     */
    public Map<String, String> getNationalCouponConfig(long mallId) {
        var extConfig = customExtConfigClient.
                GetMallExtentionConfig(new GetMallExtentionConfigRequest(mallId, "TH_NationalCoupon"));
        if (extConfig.getCode() != 1 || extConfig.getData() == null || StringUtils.isEmpty(extConfig.getData().getConfigValue())) {
            throw new BizException(0, "未查询配置");
        }
        ObjectMapper mapper = new ObjectMapper();
        try {
            return mapper.readValue(extConfig.getData().getConfigValue(), new TypeReference<Map<String, String>>() {
            });
        } catch (Exception e) {
            throw new BizException(0, "配置错误");
        }
    }

    /**
     * 获取Ticket
     *
     * @param request 获取Ticket
     * @return 返回Ticket明细
     * @throws Exception 异常
     */
    public BizResult<Map<String, String>> getTicket(TicketRequest request) throws Exception {
        var extConfig = getNationalCouponConfig(request.getMallID());
        // 构造 JSON 字符串
        Map<String, String> map = new HashMap<>();
        map.put("msg_sender", extConfig.get("msg_sender"));
        map.put("timestamp", String.valueOf(System.currentTimeMillis() / 1000));
        map.put("nonce_str", UUID.randomUUID().toString().replace("-", ""));
        map.put("sign_type", "RSA");
        map.put("auth_scope", "base_info");
        map.put("callback_params", Base64.getEncoder()
                .encodeToString(("appid=" + request.getAppId()).getBytes(java.nio.charset.StandardCharsets.UTF_8)));
        map.put("callback_type", "wxmini");
        map.put("appid", request.getAppId());
        var sign = signSha1WithRsa(map, extConfig.get("private_key"));
        //var result=buildPlain(map);
        map.put("sign", sign);
        verifySha1WithRsa(map, sign, extConfig.get("public_key"));
        //region 获取openid
        var user = nationalUserRepository.getUser(request.getMallID(), LoginUtil.getUserId());
        if (user != null) {
            map.put("openId", Base64.getEncoder().encodeToString(user.getOpenId().getBytes(StandardCharsets.UTF_8)));
        }
        //endregion
        return new BizResult<>(map);
    }

    /**
     * 获取banner
     *
     * @param request 入参
     * @return 返回轮播图
     */
    public BizResult<List<BannerDto>> getBanner(@RequestBody BannerRequest request) {
        //分类查询
        var category = nationalCategoryRepository.queryById(request.getCategoryId());
        if (category == null || category.getIsDel() || !category.getMallid().equals(request.getMallID())) {
            return new BizResult<>(1000, "活动已下架");
        }
        if (category.getStatus() != ActivityStatusEnum.NORMAL.getCode()) {
            return new BizResult<>(1000, "活动已下架");
        }
        int userType = 0;//未登录
        if (LoginUtil.getUserId() != null && LoginUtil.getUserId() > 0) {
            userType = 1;//已登录用户
        }
        if (LoginUtil.getUserId() != null && LoginUtil.getUserId() > 0) {
            var cardNo = getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()), false);
            if (cardNo != null) {
                userType = 2;//会员
            }
        }
        var now = LocalDateTime.now();
        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and(DBConsts.IS_DEL).is(false)
                .and("CategoryId").is(request.getCategoryId())
                .and("StartTime").lt(now)
                .and("EndTime").gt(now);
        if (userType == 0) {
            criteria = criteria.and("UserGroup").in(UserGroupEnum.VISITOR.getCode(), UserGroupEnum.NOT_MEMBER.getCode(), UserGroupEnum.NONE.getCode());
        } else if (userType == 1) {
            criteria = criteria.and("UserGroup").in(UserGroupEnum.USER.getCode(), UserGroupEnum.NOT_MEMBER.getCode(), UserGroupEnum.NONE.getCode());
        } else {
            criteria = criteria.and("UserGroup").in(UserGroupEnum.MEMBER.getCode(), UserGroupEnum.NONE.getCode());
        }
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "Rank"));
        var banners = nationalCategoryBannerRepository.query(query);
        if (!CollectionUtils.isEmpty(banners) && (!StringUtils.isEmpty(request.getOpenId()) || LoginUtil.getUserId() != null || LoginUtil.getUserId() != 0)) {
            var records = nationalCategoryBannerRecordRepository.getRecordList(request.getMallID(), LoginUtil.getUserId(), request.getOpenId(), request.getCategoryId());
            List<NationalCategoryBanner> finalBanners = banners;
            asyncService.asyncDo(() -> {
                //更新信息
                List<Pair<Query, Update>> updateRecords = finalBanners.stream()
                        .map(u -> {
                            Criteria criteriaItem = Criteria.where(DBConsts.MAll_ID).is(u.getMallid())
                                    .and("MiniOpenId").is(request.getOpenId())
                                    .and("CategoryId").is(u.getCategoryId())
                                    .and("BannerId").is(u.getId());
                            if (LoginUtil.getUserId() != null) {
                                criteriaItem = criteriaItem.and("UserId").in(0, LoginUtil.getUserId());
                            }
                            Update update = new Update()
                                    .set("UserId", LoginUtil.getUserId() == null ? 0 : LoginUtil.getUserId());
                            // 如果整个对象字段很多，也可以反射成 Map 再 set
                            return Pair.of(new Query(criteriaItem), update);
                        })
                        .collect(Collectors.toList());
                nationalCategoryBannerRecordRepository.execute(updateRecords);
            });
            if (!CollectionUtils.isEmpty(records)) {
                Set<Long> existedIds = records.stream()
                        .map(NationalCategoryBannerRecord::getBannerId)
                        .collect(Collectors.toSet());
                // 2. 过滤 banners
                banners = banners.stream()
                        .filter(b -> b.getTrigger() == TriggerEnum.EACH_TIME.getCode() || (b.getTrigger() == TriggerEnum.FIRST_TIME.getCode() && !existedIds.contains(b.getId())))
                        .collect(Collectors.toList());
            }

        }
        return new BizResult<>(ModelConverterUtil.toVos(banners, BannerDto.class));
    }

    /**
     * 领券
     *
     * @return
     */
    public BizResult<String> receiveCoupon(ReceiveCouponRequest request){
        String redisKey = String.format("TianHuan_YinLian_SendCoupon:%d_%d_%d", request.getMallID(), LoginUtil.getUserId(), request.getActivityPutId());
        if (!redisTemplate.getLock(redisKey, LoginUtil.getUserId(), 5000L)) {
            throw new BizException(0, "操作频繁，稍后再试");
        }
        //region 获取openid
        var user = nationalUserRepository.getUser(request.getMallID(), LoginUtil.getUserId());
        if (user != null) {
            request.setOpenId(Base64.getEncoder().encodeToString(user.getOpenId().getBytes(StandardCharsets.UTF_8)));
        }
        //endregion
        //查询配置
        var extConfig = getNationalCouponConfig(request.getMallID());
//        //查询分类是否存在
//        var activityPut = nationalActivityPutRepository.queryById(request.getActivityPutId());
//        if (activityPut == null || activityPut.getIsDel()) {
//            return new BizResult<>(0, "券活动不存在");
//        }
//        //分类查询
//        var category = nationalCategoryRepository.queryById(activityPut.getCategoryId());
//        if (category == null || category.getIsDel()) {
//            return new BizResult<>(0, "活动分类不存在");
//        }
//        if (category.getStatus() != ActivityStatusEnum.NORMAL.getCode()) {
//            return new BizResult<>(0, "活动分类已下架");
//        }
        //券活动查询
        var activity = nationalActivityRepository.queryById(request.getActivityPutId());
        if (activity == null || activity.getIsDel()) {
            return new BizResult<>(0, "券活动不存在");
        }
        if (activity.getStatus() != ActivityStatusEnum.NORMAL.getCode()) {
            return new BizResult<>(0, "券活动已下架");
        }
        //获取会员信息
        var cardInfo = getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        //等级限制判断
        if (!CollectionUtils.isEmpty(activity.getCardTypeIds())) {
            if (!activity.getCardTypeIds().contains((long) cardInfo.getCardTypeID())) {
                return new BizResult<>(0, "该券活动只支持" + activity.getCardTypeNames() + "等级兑换");
            }
        }
        //BI标签判断
        if (!CollectionUtils.isEmpty(activity.getBiTag())) {
            var userRes = biOpenService.GetUserTags(new UserTagsRequest() {
                {
                    setMallID(request.getMallID());
                    setUid(LoginUtil.getUserId());
                }
            });
            if (userRes.getStatus() != 1) {
                return new BizResult<>(0, "兑换失败，您不符合兑换条件");
            }
            if (userRes.getStatus() == 1 && !CollectionUtils.isEmpty(userRes.getTags())) {
                NationalActivity finalActivity1 = activity;
                if (userRes.getTags().stream().noneMatch(x -> finalActivity1.getBiTag().contains(MessageFormat.format("{0}:{1}", StringUtils.isNotEmpty(x.getTag_group()) ? x.getTag_group() : "", x.getTag_name())))) {
                    return new BizResult<>(0, "兑换失败，您不符合兑换条件");
                }
            }
        }
        //region 校验勋章是否符合
        if(activity.isHasMedal()){
            var medalRes=medalClient.getUserMedalListByUserID(new UserMedalRequest(request.getMallID(), LoginUtil.getUserId()));
            NationalActivity finalActivity2 = activity;
            if(medalRes.getCode()!=1||medalRes.getData()==null||medalRes.getData().stream().noneMatch(x->x.getMedalID()== finalActivity2.getMedalId())){
                return new BizResult<>(0,"不符合参与条件");
            }
        }
        //endregion
        //初始化数据
        NationalExchangeRecord record = new NationalExchangeRecord();
        record.setMallid(request.getMallID());
        record.setRecordNo(autoIncrementedStringRepository.getNextCode("MC_YL_", request.getMallID(), "THNationalExchangeRecord", "RecordNo", "0000000"));
        record.setUserId(cardInfo.getUID());
        record.setActivityId(activity.getId());
        record.setActivityName(activity.getName());
        record.setDiscountAmount(activity.getDiscountAmount());
//        record.setCategoryId(category.getId());
//        record.setCategoryName(category.getName());
        record.setOpenId(request.getOpenId());
        record.setActivityThirdId(activity.getThirdId());
        record.setStatus(0);
        record.setCardNo(cardInfo.getCardNo());
        record.setMobile(cardInfo.getMobile());
        record.setBonusStatus(0);
        record.setSendCouponStatus(0);
        record.setBonus(activity.getBonus());
        record.setPaymentMethod(activity.getPaymentMethod());
        record.setCount(1);
        record.setMiniOpenId(request.getMiniOpenId());
        defaultVal(record);
        //限购限制
        if (activity.getExchangeLimit() != null) {
            ExchangeLimit(activity, record);
        }
        //region 保存数据
        var nationalActivity = nationalActivityRepository.updateUsableCount(record.getMallid(), record.getActivityId(), -1);
        if (nationalActivity == null) {
            //回滚限购
            nationalExchangeStatisticsRepository.rollbackStatistics(record);
            return new BizResult<>(0, "库存不足");
        }
        nationalExchangeRecordRepository.saveEntity(record);
        if (record.getId() <= 0) {
            return new BizResult<>(0, "系统异常");
        }
        //endregion
        //region 扣减积分
        if (record.getBonus() > 0) {
            String modifyVipBonusMessage = "";
            try {
                //region 入参处理
                BonusPostRequest bonusPost = new BonusPostRequest();
                bonusPost.setBonus(-record.getBonus());
                bonusPost.setBonusAction(1002);
                bonusPost.setBonusTime(LocalDateTime.now());
                bonusPost.setCreatorID(record.getUserId());
                bonusPost.setMallID(record.getMallid());
                bonusPost.setReason("全民惠");
                bonusPost.setUserID(record.getUserId());
                bonusPost.setCost(0);
                bonusPost.setPwd("");
                bonusPost.setRefID(String.format("%s_%d_%d", record.getRecordNo(), record.getMallid(), record.getId()));
                //endregion
                var modifyVipBonusRes = clientUser.ModifyVipBonus(bonusPost);
                if (modifyVipBonusRes.getCode() == 1) {
                    record.setBonusStatus(BonusStatusEnum.SUCCESS.getCode());
                    modifyVipBonusMessage = "扣减积分成功";
                } else {
                    record.setBonusStatus(BonusStatusEnum.FAIL.getCode());
                    record.setStatus(RecordStatusEnum.FAIL.getCode());
                    record.setRemarks(modifyVipBonusRes.getMessage());
                    modifyVipBonusMessage = "扣减积分失败:" + modifyVipBonusRes.getMessage();
                }
            } catch (Exception ex) {
                record.setBonusStatus(BonusStatusEnum.TimeOut.getCode());
                record.setStatus(RecordStatusEnum.FAIL.getCode());
                record.setRemarks("扣减积分异常");
                modifyVipBonusMessage = ex.getMessage();
            }
            nationalExchangeRecordRepository.updateStatus(
                    record.getId(),
                    record.getStatus(),
                    record.getBonusStatus(),
                    null,
                    record.getRemarks(),
                    new ConciseOperateLog(cardInfo.getUID(), cardInfo.getUserName(), LocalDateTime.now(),
                            "扣减积分结果：" + modifyVipBonusMessage));
        }
        if (record.getStatus() == BonusStatusEnum.FAIL.getCode()) {
            return new BizResult<>(0, record.getRemarks());
        }
        //endregion
        //region 发券
        String sendCouponMessage = "";
        String coupon_no = "";
        String failMessage = "";
        try {
            //region 发券入参
            // 毫秒时间戳
            long timestampMs = System.currentTimeMillis();
            // 时间格式器
            SimpleDateFormat sdf1 = new SimpleDateFormat("yyyyMMddHHmmss");
            SimpleDateFormat sdf2 = new SimpleDateFormat("yyyyMMdd");
            SimpleDateFormat sdf3 = new SimpleDateFormat("yyyyMMddHHmmssSSS");

            TreeMap<String, String> data = new TreeMap<>();
            data.put("msg_type", "10");
            data.put("msg_txn_code", "106040");
            data.put("msg_crrltn_id", String.valueOf(timestampMs));
            data.put("msg_flg", "0");
            data.put("msg_sender", extConfig.get("msg_sender"));
            data.put("msg_time", sdf1.format(new Date()));
            data.put("msg_sys_sn", String.valueOf(timestampMs));
            data.put("msg_ver", "0.2");
            data.put("sign_type", "RSA");

            // 调用签名（此处仅示例）
            data.put("sign", signSha1WithRsa(data, extConfig.get("private_key")));

            data.put("sp_chnl_no", extConfig.get("msg_sender"));
            data.put("sp_order_no", String.valueOf(record.getMallid()) + "_" + sdf3.format(new Date()));
            data.put("order_date", sdf2.format(new Date()));
            data.put("event_no", record.getActivityThirdId());
            data.put("buy_quantity", "1");
            data.put("custom_info", String.valueOf(record.getMallid()) + "_" + record.getId());
            data.put("issue_user_id", record.getOpenId());
            //endregion
            var sendCouponRes = thirdApi.AnyMallCard(new AnyRequest() {
                {
                    setArgs(List.of(buildPlain(data)));
                    setMethod("GetMarketingCoupon");
                    setMallID(request.getMallID());
                }
            });
            failMessage = sendCouponRes.getMessage();
            if (sendCouponRes.getCode() == 1) {
                record.setStatus(RecordStatusEnum.SUCCESS.getCode());
                record.setSendCouponStatus(SendCouponStatusEnum.SUCCESS.getCode());
                sendCouponMessage = "领券成功";
                coupon_no = sendCouponRes.getData();
            } else {
                if (sendCouponRes.getCode() == -1) {
                    record.setSendCouponStatus(SendCouponStatusEnum.TIMEOUT.getCode());
                } else {
                    record.setSendCouponStatus(SendCouponStatusEnum.FAIL.getCode());
                }
                record.setStatus(RecordStatusEnum.FAIL.getCode());
                record.setRemarks(sendCouponRes.getMessage());
                sendCouponMessage = "领券失败：" + sendCouponRes.getMessage();
            }
        } catch (Exception ex) {
            record.setSendCouponStatus(SendCouponStatusEnum.FAIL.getCode());
            record.setStatus(RecordStatusEnum.FAIL.getCode());
            record.setRemarks("领券异常");
            sendCouponMessage = "领券异常：" + ex.getMessage();
        }
        nationalExchangeRecordRepository.updateStatus(
                record.getId(),
                record.getStatus(),
                null,
                record.getSendCouponStatus(),
                record.getRemarks(),
                coupon_no,
                new ConciseOperateLog(cardInfo.getUID(), cardInfo.getUserName(), LocalDateTime.now(),
                        "领券结果：" + sendCouponMessage));
        //endregion
        if (record.getStatus() == RecordStatusEnum.FAIL.getCode()) {
            //region 失败回滚积分
            if (record.getBonusStatus() == BonusStatusEnum.SUCCESS.getCode()) {
                var revokeMessage = "";
                try {
                    ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest = new ModifyVipBonusRevokeRequest();
                    modifyVipBonusRevokeRequest.setMallID(record.getMallid());
                    modifyVipBonusRevokeRequest.setUserID(record.getUserId());
                    modifyVipBonusRevokeRequest.setBonusAction(1002);
                    modifyVipBonusRevokeRequest.setBonus(record.getBonus());
                    modifyVipBonusRevokeRequest.setRollBackRefID(String.format("%s_%d_%d_Revoke", record.getRecordNo(), record.getMallid(), record.getId()));
                    modifyVipBonusRevokeRequest.setRefID(String.format("%s_%d_%d", record.getRecordNo(), record.getMallid(), record.getId()));
                    var revokeResult = clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
                    if (revokeResult.getCode() == 1) {
                        record.setBonusStatus(BonusStatusEnum.ROLLBACK_SUCCESS.getCode());
                    } else {
                        record.setBonusStatus(BonusStatusEnum.ROLLBACK_FAIL.getCode());
                    }
                    revokeMessage = JsonUtil.obj2String(revokeResult);
                } catch (Exception ex) {
                    record.setBonusStatus(BonusStatusEnum.ROLLBACK_TIMEOUT.getCode());
                    revokeMessage = ex.getMessage();
                }
                record = nationalExchangeRecordRepository.updateStatus(
                        record.getId(),
                        null,
                        record.getBonusStatus(),
                        null,
                        "",
                        new ConciseOperateLog(cardInfo.getUID(), cardInfo.getUserName(), LocalDateTime.now(),
                                "回滚积分：" + revokeMessage));
            }
            //endregion
            //region 回滚库存
            //回滚限购
            nationalExchangeStatisticsRepository.rollbackStatistics(record);
            activity = nationalActivityRepository.updateUsableCount(record.getMallid(), record.getActivityId(), 1);
            nationalExchangeRecordRepository.updateStatus(
                    record.getId(),
                    null,
                    "",
                    new ConciseOperateLog(cardInfo.getUID(), cardInfo.getUserName(), LocalDateTime.now(),
                            "回滚库存"));
            if (!StringUtils.isEmpty(failMessage) && failMessage.equals("批次预算耗尽")) {
                NationalActivity finalActivity = activity;
                asyncService.asyncDo(() -> {
                    if (finalActivity.getUsableCount() > 0) {
                        NationalChangeStockRecord changeStockRecord = new NationalChangeStockRecord();
                        changeStockRecord.setActivityId(finalActivity.getId());
                        changeStockRecord.setMallid(finalActivity.getMallid());
                        changeStockRecord.setCreateTime(LocalDateTime.now());
                        changeStockRecord.setRuleId(0);
                        changeStockRecord.setStockCount(-finalActivity.getUsableCount());
                        changeStockRecord.setRemarks("批次预算耗尽");
                        changeStockCount(changeStockRecord);
                    }
                });
            }
            //endregion
            return new BizResult<>(0, record.getRemarks());
        } else {
            //插入openid
            nationalUserRepository.saveUser(record.getMallid(), record.getUserId(), record.getOpenId());
            return new BizResult<>();
        }
    }

    /**
     * 限制
     *
     * @param activity 活动详情
     * @param record   用户id
     */
    public void ExchangeLimit(NationalActivity activity, NationalExchangeRecord record) {
        if (activity.getExchangeLimit().getLimitPerson() > 0) {
            var list = nationalExchangeRecordRepository.getCountByPerson(activity.getMallid(), record.getUserId(), record.getActivityId(), record.getMiniOpenId());
            if (list.stream().filter(x -> !StringUtils.isEmpty(x.getMiniOpenId()) && x.getMiniOpenId().equals(record.getMiniOpenId())).count() + record.getCount() >
                    activity.getExchangeLimit().getLimitPerson()) {
                throw new BizException(0, "每人可兑换数量已达上限");
            }
            if (list.stream().filter(x -> x.getUserId() == record.getUserId()).count() + record.getCount() >
                    activity.getExchangeLimit().getLimitPerson()) {
                throw new BizException(0, "每人可兑换数量已达上限");

            }
        }
        if (activity.getExchangeLimit().getLimitPersonByDay() > 0) {
            var list = nationalExchangeRecordRepository.getCountByPersonAndDay(activity.getMallid(), record.getUserId(), record.getActivityId(), record.getMiniOpenId());
            if (list.stream().filter(x -> !StringUtils.isEmpty(x.getMiniOpenId()) && x.getMiniOpenId().equals(record.getMiniOpenId())).count() + record.getCount() >
                    activity.getExchangeLimit().getLimitPersonByDay()) {
                throw new BizException(0, "每人每日可兑换数量已达上限");
            }
            if (list.stream().filter(x -> x.getUserId() == record.getUserId()).count() + record.getCount() >
                    activity.getExchangeLimit().getLimitPersonByDay()) {
                throw new BizException(0, "每人每日可兑换数量已达上限");
            }
        }
        if(activity.getExchangeLimit().isHasCustomMonthConfig()) {//自定义
            var now = LocalDateTime.now();
            var time=Tuples.of(activity.getCreateTime(),activity.getExchangeLimit().getPutInTime());
            if(!now.isBefore(activity.getExchangeLimit().getPutInTime())){
                time=getGetTimePeriod(activity.getExchangeLimit().getPutInTime(),activity.getExchangeLimit().getMonthInterval(),now);
            }
            var records=nationalExchangeRecordRepository.getCountByTime(activity.getMallid(), record.getUserId(), record.getActivityId(), record.getMiniOpenId(), time.getT1(), time.getT2());
            if(records.size()>activity.getExchangeLimit().getMonthlyLimit()){
                throw new BizException(0,"本周期内您已领取，请于"+time.getT2().plusDays(-1).format(DateTimeFormatter.ofPattern("yyyy-MM-dd"))+"后再领");

            }
        }
        var statistics = nationalExchangeStatisticsRepository.exchangeStatistics(activity.getMallid(), activity.getId(), record.getCreateTime(), record.getCount(), activity.getExchangeLimit().getLimitDay());
        if (statistics == null) {
            asyncService.asyncDo(() -> {
                var newActivity = nationalActivityRepository.queryById(activity.getId());
                if (newActivity.getUsableCount() > 0) {
                    NationalChangeStockRecord changeStockRecord = new NationalChangeStockRecord();
                    changeStockRecord.setActivityId(newActivity.getId());
                    changeStockRecord.setMallid(newActivity.getMallid());
                    changeStockRecord.setCreateTime(LocalDateTime.now());
                    changeStockRecord.setRuleId(0);
                    changeStockRecord.setStockCount(-newActivity.getUsableCount());
                    changeStockRecord.setRemarks("本活动每日可兑换数量已达上限");
                    changeStockCount(changeStockRecord);
                }
            });
            throw new BizException(0, "本活动每日可兑换数量已达上限");
        }
    }
    //region 加密

    /**
     * 生成 RSA 密钥对（1024 位）
     * <p>
     * 返回的公钥、私钥均为 16 进制字符串，格式与 {@link #loadPublicKey(String)}、
     * {@link #loadPrivateKey(String)} 兼容，可直接用于 {@link #signSha1WithRsa}、
     * {@link #verifySha1WithRsa} 等签名/验签方法。
     *
     * @return Map，包含 public_key、private_key 两个字段（均为 16 进制字符串）
     * @throws Exception 生成异常
     */
    public BizResult<Map<String, String>> generateKeyPair() throws Exception {
        KeyPairGenerator generator = KeyPairGenerator.getInstance("RSA");
        generator.initialize(1024, new SecureRandom());
        KeyPair keyPair = generator.generateKeyPair();

        // 公钥：X509 编码 -> 16 进制
        String publicKeyHex = bytesToHex(keyPair.getPublic().getEncoded());
        // 私钥：PKCS8 编码 -> 16 进制
        String privateKeyHex = bytesToHex(keyPair.getPrivate().getEncoded());

        Map<String, String> result = new HashMap<>();
        result.put("public_key", publicKeyHex);
        result.put("private_key", privateKeyHex);
        return new BizResult<>(result);
    }

    /**
     * 2. 16 进制私钥字符串 -> PrivateKey
     */
    public static PrivateKey loadPrivateKey(String hexPrivateKey) throws Exception {
        // 去掉可能的空格、回车
        hexPrivateKey = hexPrivateKey.replaceAll("\\s+", "");
        byte[] keyBytes = hexToBytes(hexPrivateKey);

        PKCS8EncodedKeySpec keySpec = new PKCS8EncodedKeySpec(keyBytes);
        KeyFactory kf = KeyFactory.getInstance("RSA");
        return kf.generatePrivate(keySpec);
    }

    /**
     * 1. 16 进制公钥字符串 -> PublicKey
     */
    public static PublicKey loadPublicKey(String hexPublicKey) throws Exception {
        hexPublicKey = hexPublicKey.replaceAll("\\s+", "");
        byte[] keyBytes = hexToBytes(hexPublicKey);

        X509EncodedKeySpec keySpec = new X509EncodedKeySpec(keyBytes);
        KeyFactory kf = KeyFactory.getInstance("RSA");
        return kf.generatePublic(keySpec);
    }

    /**
     * 2. SHA1WithRSA 验签
     *
     * @param params    原文（即排序后 key=value&…）
     * @param cryptoHex 16 进制签名
     * @param publicKey 公钥
     * @return true=验签通过，false=失败
     */
    public boolean verifySha1WithRsa(Map<String, String> params,
                                     String cryptoHex,
                                     String publicKey) throws Exception {
        Signature signature = Signature.getInstance("SHA1withRSA");
        signature.initVerify(loadPublicKey(publicKey));
        signature.update(buildPlain(params).getBytes(StandardCharsets.UTF_8));
        byte[] signBytes = hexToBytes(cryptoHex);
        return signature.verify(signBytes);
    }

    /**
     * 3. SHA1WithRSA 签名
     */
    public String signSha1WithRsa(Map<String, String> params, String privateKey) throws Exception {
        Signature signature = Signature.getInstance("SHA1withRSA");
        signature.initSign(loadPrivateKey(privateKey));
        signature.update(buildPlain(params).getBytes(StandardCharsets.UTF_8));
        byte[] signed = signature.sign();
        return bytesToHex(signed);   // 返回 16 进制字符串
    }

    /**
     * 1. 参数排序 & 拼接
     */
    public static String buildPlain(Map<String, String> params) {
        // 按字段名字母表升序排序（TreeMap 天然支持）
        SortedMap<String, String> sorted = new TreeMap<>(params);

        StringBuilder sb = new StringBuilder();
        for (Map.Entry<String, String> e : sorted.entrySet()) {
            if (sb.length() > 0) sb.append('&');
            sb.append(e.getKey()).append('=').append(e.getValue());
        }
        return sb.toString();
    }

    /**
     * --- 工具方法：bytes <-> hex ---
     *
     * @param hex
     * @return
     */
    private static byte[] hexToBytes(String hex) {
        int len = hex.length();
        byte[] out = new byte[len >> 1];
        for (int i = 0, j = 0; j < len; i++) {
            int f = Character.digit(hex.charAt(j), 16) << 4;
            f |= Character.digit(hex.charAt(j + 1), 16);
            out[i] = (byte) (f & 0xFF);
            j += 2;
        }
        return out;
    }

    /**
     * --- 工具方法： hex <-> bytes ---
     *
     * @param bytes
     * @return
     */
    private static String bytesToHex(byte[] bytes) {
        StringBuilder sb = new StringBuilder(bytes.length * 2);
        for (byte b : bytes) {
            sb.append(String.format("%02x", b & 0xFF));
        }
        return sb.toString();
    }
    //endregion

    //region

    /**
     * 券核销推送
     *
     * @param request 入参
     * @return 出参
     */
    public BizResult<Map<String, String>> couponUseNotify(Map<String, String> request) throws Exception {
        // 1. 判 null
        if (request == null) {
            throw new BizException("请求参数为空");
        }
        var sign = request.getOrDefault("sign", "");

        // 3. 真正移除 Map 中 value 为 null 的条目（若需要）
        request.entrySet().removeIf(e -> StringUtils.isEmpty(e.getValue()) || e.getValue().trim().equals("null") || e.getKey().equals("sign"));
//         // 2. 判断 msg_ver 是否存在
//         if (!request.containsKey("msg_ver")) {
//             throw new BizException("缺少必要参数 msg_ver");
//         }
//         if (!request.containsKey("coupon_no") && !request.containsKey("custom_info")) {
//             throw new BizException("缺少必要参数 coupon_no和custom_info");
//         }

        NationalExchangeRecord record = null;
        NationalExchangeRecord recordInfo = null;
        if (request.containsKey("coupon_no")) {
            record = nationalExchangeRecordRepository.getRecord(request.get("coupon_no"));
        }
        if (record == null && !request.containsKey("custom_info")) {
            throw new BizException("缺少必要参数custom_info");
        }
        if (request.containsKey("custom_info")) {
            try {
                String custom_info = request.get("custom_info");
                var custom_info_array = custom_info.split("_");
                long mallId = Long.parseLong(custom_info_array[0]);
                long recordId = Long.parseLong(custom_info_array[1]);
                recordInfo = nationalExchangeRecordRepository.getRecord(mallId, recordId);
            } catch (Exception ex) {
            }
        }
        if (record == null && recordInfo == null) {
            throw new BizException("缺少必要参数custom_info");
        }
        if (record != null && recordInfo != null && record.getId() != recordInfo.getId()) {
            throw new BizException("参数异常custom_info和coupon_no关系不正确");
        }
        if (record == null) {
            record = recordInfo;
        }
        Map<String, String> extConfig = getNationalCouponConfig(record.getMallid());
        if (extConfig.containsKey("yinLian_public_key")) {
            if (verifySha1WithRsa(request, sign, extConfig.get("yinLian_public_key"))) {
                throw new BizException("验签失败");
            }
        }
        try {
            //record.setAllAmount(request.getOrDefault("orig_amt",""));
            //record.setPaymentAmount(request.getOrDefault("pay_amt",""));
            //record.setDiscountAmount(request.getOrDefault("discount_amt",""));
            //record.setPointAmount(request.getOrDefault("point_amt",""));
            record.setSerialNo(request.getOrDefault("req_serial_no", ""));
            DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyyMMddHHmmss");
            record.setUseTime(LocalDateTime.parse(request.getOrDefault("txn_date", "") + request.getOrDefault("txn_time", ""), formatter));
            nationalExchangeRecordRepository.updateUseInfo(record);
            return new BizResult<>(getCouponUseNotifyResult(request, extConfig, "成功"));
        } catch (Exception ex) {
            return new BizResult<>(1, "处理参数错误", getCouponUseNotifyResult(request, extConfig, "成功"));
        }
    }


    /**
     * 获取回调
     *
     * @return
     */
    public Map<String, String> getCouponUseNotifyResult(Map<String, String> request, Map<String, String> extConfig, String message) throws Exception {
        SimpleDateFormat sdf1 = new SimpleDateFormat("yyyyMMddHHmmss");
        Map<String, String> map = new HashMap<>();
        map.put("msg_type", "10");
        map.put("msg_txn_code", "106040");
        map.put("msg_crrltn_id", request.getOrDefault("msg_crrltn_id", ""));
        map.put("msg_flg", "1");
        map.put("msg_sender", extConfig.get("msg_sender"));
        map.put("msg_time", sdf1.format(new Date()));
        map.put("msg_sys_sn", request.getOrDefault("msg_sys_sn", ""));
        map.put("msg_ver", "0.1");
        map.put("msg_rsp_code", "0000");
        map.put("msg_rsp_desc", message);
        // 调用签名（此处仅示例）
        map.put("sign", signSha1WithRsa(map, extConfig.get("private_key")));
        return map;
    }

    /**
     * 释放库存job
     *
     * @return
     */
    public BizResult<String> releaseInventoryJob() {
        asyncService.asyncDo(() -> {
            // 今天
            LocalDate today = LocalDate.now();          // 2025-10-29
            String mmdd = today.format(DateTimeFormatter.ofPattern("MM-dd")); // 10-29
            String day = String.valueOf(today.getDayOfMonth());              // 29
            String week = String.valueOf(today.getDayOfWeek().getValue());    // 3（周一=1）
            String full = today.toString();             // 2025-10-29
            LocalTime now = LocalTime.now();
            int minutes = now.getMinute();            // 0-59
            int halfHours = minutes / 30;             // 0 或 1
            LocalTime floor = now.withMinute(halfHours * 30).withSecond(0).withNano(0);
            String hhmm = floor.format(DateTimeFormatter.ofPattern("HH:mm"));
            long lastId = 0;
            Criteria c1 = Criteria.where("RuleType").is(1).and("Years").in(mmdd);
            Criteria c2 = Criteria.where("RuleType").is(2).and("Months").in(day);
            Criteria c3 = Criteria.where("RuleType").is(3).and("Weeks").in(week);
            Criteria c4 = Criteria.where("RuleType").is(4).and("FixedTimes").in(full);
            int count = 0;
            do {
                Query query = new Query(
                        Criteria.where("Status").is(1).and(DBConsts.ID).gt(lastId).and("ExecuteTime").is(hhmm)
                                .andOperator(new Criteria().orOperator(c1, c2, c3, c4))
                );
                query.with(Sort.by(Sort.Direction.ASC, DBConsts.ID));
                query.limit(100);
                var list = nationalStockRuleRepository.query(query);
                count = list.size();
                for (var item : list) {
                    lastId = item.getId();
                    try {
                        if (nationalChangeStockRecordRepository.existsById(item.getMallid(), item.getId())) {
                            continue;
                        }
                        NationalChangeStockRecord record = new NationalChangeStockRecord();
                        record.setActivityId(item.getActivityId());
                        record.setRuleId(item.getId());
                        record.setStockCount(0);
                        record.setCreateTime(LocalDateTime.now());
                        record.setMallid(item.getMallid());
                        if (item.getStockReleaseType().equals(1)) {
                            record.setStockCount(item.getStockCount());
                        } else if (item.getStockReleaseType().equals(2)) {
                            if (item.getMaxStockCount() == 0 && item.getMinStockCount() == 0) {
                                item.setMaxStockCount(item.getAllRemainStockCount());
                            }
                            record.setStockCount(ThreadLocalRandom.current().nextLong(item.getMinStockCount(), item.getMaxStockCount() + 1));
                        }
                        record.setRemarks("自动释放库存");
                        if (record.getStockCount() != 0) {
                            var ruleItem = nationalStockRuleRepository.updateStockCount(item.getMallid(), item.getId(), -record.getStockCount());
                            if (ruleItem == null) {
                                record.setStockCount(0);
                                record.setRemarks("自动释放库存:扣减释放库存失败");
                            }
                        }
                        boolean isSuccess = changeStockCount(record);
                        if (!isSuccess & record.getStockCount() != 0) {
                            nationalStockRuleRepository.updateStockCount(item.getMallid(), item.getId(), record.getStockCount());
                        }
                    } catch (Exception e) {
                        logger.warn("异步执行释放库存失败：" + e.getMessage());
                    }

                }
            } while (count == 100);
        });
        return new BizResult<>();
    }


    public boolean changeStockCount(NationalChangeStockRecord record) {
        if (record.getStockCount() != 0) {
            var activity = nationalActivityRepository.updateStockCount(record.getMallid(), record.getActivityId(), record.getStockCount());
            if (activity == null) {
                record.setHasSuccess(false);
                record.setRemarks(record.getRemarks() + ":" + "失败");
            } else {
                record.setHasSuccess(true);
                record.setRemarks(record.getRemarks() + ":" + "成功");
            }
        } else {
            record.setHasSuccess(true);
        }
        record = nationalChangeStockRecordRepository.saveEntity(record);
        if (record.getId() > 0) {
            return record.isHasSuccess();
        } else {
            return false;
        }
    }
    //endregion
    //endregion

    //region 型动计划
    @Autowired
    private XingdongActivityRepository xingdongActivityRepository;

    @Autowired
    private XingdongRightsCategoryRepository xingdongRightsCategoryRepository;

    @Autowired
    private XingdongRightsRepository xingdongRightsRepository;

    @Autowired
    private XingdongExchangeRecordRepository xingdongExchangeRecordRepository;

    @Autowired
    private MedalClient medalClient;

    @Autowired
    private ClientCoupon clientCoupon;

    /**
     * 获取活动详情
     * @param request
     * @return
     */
    public BizResult<XingdongActivityDto> getXingdongActivity(IdRequest request) {
        var result=getXingdongActivity(request.getMallID(),request.getId());
        if (!CollectionUtils.isEmpty(result.getCardTypeIds())) {
            var mallCardSettingRes = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
            if (!CollectionUtils.isEmpty(mallCardSettingRes.getData())) {
                result.setCardTypeLimit(mallCardSettingRes.getData().stream().filter(item -> result.getCardTypeIds().contains(item.getId())).collect(Collectors.toList()));
            }
        }
        return new BizResult<>(result);
    }

    /**
     * 获取活动
     * @return
     */
    public XingdongActivityDto getXingdongActivity(long mallId,long id){
        var activity = xingdongActivityRepository.queryById(id);
        if (activity == null || activity.getIsDel() || activity.getMallid() !=mallId||activity.getStatus()!=1) {
            throw new BizException(10001, "活动筹备中请耐心等待");
        }
        var currentDate=LocalDateTime.now();
        if(currentDate.isBefore(activity.getStartTime())||currentDate.isAfter(activity.getEndTime())){
            throw new BizException(10001,"活动筹备中请耐心等待");
        }
        var result=ModelConverterUtil.toVo(activity, XingdongActivityDto.class);
        //region 获取勋章
        var medalRes=medalClient.getUserMedalListByUserID(new UserMedalRequest(mallId, LoginUtil.getUserId()));
        if(medalRes.getCode()==1&&medalRes.getData()!=null){
            result.getLevels().forEach(item ->
                    item.setNeedMedal(
                            medalRes.getData().stream()
                                    .anyMatch(x -> x.getMedalID() == item.getMedalId())
                    )
            );
            if(!CollectionUtils.isEmpty(result.getLevels())){
                // 找到最后一个needMedal为true的索引
                int lastTrueIndex = IntStream.range(0, result.getLevels().size())
                        .filter(i -> result.getLevels().get(i).isNeedMedal()) // 假设有isNeedMedal()方法
                        .reduce((first, second) -> second) // 获取最后一个索引
                        .orElse(-1);

                // 根据最后一个true的位置设置ProgressStatus
                if (lastTrueIndex != -1) {
                    IntStream.range(0, result.getLevels().size()).forEach(i -> {
                        LevelInfoDto item = result.getLevels().get(i); // 请替换YourLevelType为实际的类型
                        if (i < lastTrueIndex) {
                            item.setProgressStatus(2);
                        } else if (i == lastTrueIndex) {
                            item.setProgressStatus(1);
                        } else {
                            item.setProgressStatus(0);
                        }
                    });
                }
            }
        }
        //endregion
        return result;
    }
    /**
     * 根据活动ID和等级ID获取分类列表
     *
     * @param request 包含活动ID和等级ID的请求
     * @return 活动分类列表
     */
    public BizResult<List<XingdongRightsCategoryDto>> getCategoryListByActivityAndLevel(CategoryListByActivityAndLevelRequest request) {
        // 查询活动信息
        var activity = getXingdongActivity(request.getMallID(),request.getActivityId());
        // 使用Repository方法查询分类列表
        var categories = xingdongRightsCategoryRepository.getCategoryList(request.getActivityId(), request.getLevel());
        return new BizResult<>( ModelConverterUtil.toVos(categories, XingdongRightsCategoryDto.class));
    }
    /**
     * 获取权益详情
     * @param request 包含权益ID的请求
     * @return 权益详情
     */
    public BizResult<XingdongRightsDto> getRightsDetail(IdRequest request) {
        var rights = xingdongRightsRepository.queryById(request.getId());
        if (rights == null || rights.getMallid() != request.getMallID() || rights.getStatus() != 1) {
            return new BizResult<>(0, "权益不存在");
        }
        var dto = ModelConverterUtil.toVo(rights, XingdongRightsDto.class);
        // 通过权益 → 分类 → 活动，判断是否达标
        try {
            var category = xingdongRightsCategoryRepository.queryById(rights.getCategoryId());
            if (category != null) {
                var activity = getXingdongActivity(request.getMallID(), category.getActivityId());
                if (activity != null && activity.getLevels() != null
                        && category.getLevel() < activity.getLevels().size()) {
                    var level = activity.getLevels().get(category.getLevel());
                    dto.setProgressStatus(level.getProgressStatus());
                }
            }
        } catch (Exception e) {
            // 活动异常不影响权益详情返回，默认0未达标
        }
        return new BizResult<>(dto);
    }

    /**
     * 根据分类ID获取权益信息
     *
     * @param request 包含分类ID的请求
     * @return 权益信息列表和总数
     */
    public BizResult<Pager<XingdongRightsDto>> getRightsByCategoryId(RightsByCategoryRequest request) {
        var category=xingdongRightsCategoryRepository.queryById(request.getCategoryId());
        if(category==null||category.getMallid()!=request.getMallID()||category.getStatus()!=1){
            return new BizResult<>(10001,"活动筹备中请耐心等待");
        }
        var currentDate=LocalDateTime.now();
        var activity=getXingdongActivity(request.getMallID(),category.getActivityId());
        LevelInfoDto level=activity.getLevels().size()<=category.getLevel()?null:activity.getLevels().get(category.getLevel());
        if(level==null){
            return new BizResult<>(10001,"活动筹备中请耐心等待");
        }
        //boolean needMedal=false;
        //region 校验勋章是否符合
        //var medalRes=medalClient.getUserMedalListByUserID(new UserMedalRequest(request.getMallID(), LoginUtil.getUserId()));
        //if(medalRes.getCode()==1&&medalRes.getData()!=null&&medalRes.getData().stream().anyMatch(x->x.getMedalID()==level.getMedalId())){
        //    needMedal=true;
        //}
        //endregion
        var where = Criteria.where("MallID").is(request.getMallID()).and("Status").is(1)
                .and("CategoryId").is(request.getCategoryId());
        if(level.getProgressStatus()!=1){
            where=where.and("IsShow").is(true);
        }
        ISortFunction sort= x->x.with(Sort.by(Sort.Direction.DESC, "Rank")).with(Sort.by(Sort.Direction.ASC, DBConsts.ID));
        var result=xingdongRightsRepository.getPage(request.getPageIndex(),request.getPageSize(),
                where,
                XingdongRightsDto.class, sort,null);
        if(level.getProgressStatus()==1){//判断是否领取过
            if(!CollectionUtils.isEmpty(result.getData())){
                var records=xingdongExchangeRecordRepository.getCountByPersonAndTimePeriod(request.getMallID(),LoginUtil.getUserId(),result.getData()
                        .stream()
                        .map(XingdongRightsDto::getId)
                        .collect(Collectors.toList()));
                if(!CollectionUtils.isEmpty(records)){
                    for(var item:result.getData()) {
                        item.setType(category.getType());
                        // 已领取过，从首次领取日期的月第一天开始算周期
                        var firstRecord = xingdongExchangeRecordRepository.getFirstRecord(request.getMallID(), LoginUtil.getUserId(), item.getId());
                        if(firstRecord!=null){
                            var firstRecordMonthStart = firstRecord.getCreateTime().withDayOfMonth(1).toLocalDate().atStartOfDay();
                            var timePeriod = getGetTimePeriod(firstRecordMonthStart, item.getMonthInterval(), currentDate);
                            item.setReceiveCount( records.stream()
                                    .filter(r -> !r.getCreateTime().isBefore(timePeriod.getT1()) &&
                                            r.getCreateTime().isBefore(timePeriod.getT2()))
                                    .count());
                        } else {
                            item.setReceiveCount(0);
                        }
                    }
                }
            }
        }
        return new BizResult<>(result);
    }

    /**
     * 领取券
     * @param request
     * @return
     */
    public BizResult<String> receiveXingdongCoupon(@RequestBody ReceiveXingdongCouponRequest request)
    {
        String redisKey = String.format("TianHuan_Xingdong_SendCoupon:%d_%d_%d", request.getMallID(), LoginUtil.getUserId(), request.getRightsId());
        if (!redisTemplate.getLock(redisKey, LoginUtil.getUserId(), 5000L)) {
            throw new BizException(0, "操作频繁，稍后再试");
        }
        try {
            //获取会员信息
            var cardInfo = getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
            var rights = xingdongRightsRepository.queryById(request.getRightsId());
            if (rights == null || rights.getMallid() != request.getMallID() || rights.getStatus() != 1) {
                return new BizResult<>(10001, "活动筹备中请耐心等待");
            }
            var category = xingdongRightsCategoryRepository.queryById(rights.getCategoryId());
            if (category == null || category.getMallid() != request.getMallID() || category.getStatus() != 1) {
                return new BizResult<>(10001, "活动筹备中请耐心等待");
            }
            var activity = getXingdongActivity(request.getMallID(),category.getActivityId());
            if(CollectionUtils.isEmpty(activity.getLevels())||activity.getLevels().size()<=category.getLevel()){
                return new BizResult<>(0, "参数异常");
            }
            var level = activity.getLevels().get(category.getLevel());
            //等级限制判断
            if (!CollectionUtils.isEmpty(activity.getCardTypeIds())) {
                if (!activity.getCardTypeIds().contains((long) cardInfo.getCardTypeID())) {
                    return new BizResult<>(0, "活动仅" + activity.getCardTypeNames() + "可享");
                }
            }
            //region 校验勋章是否符合
            if(level.getProgressStatus()==0){
                return new BizResult<>(10002, "您暂未达成本等级，请达成后再尝试领取");
            }
            if(level.getProgressStatus()==2){
                return new BizResult<>(0, "您的等级不符合");
            }
            if(level.getProgressStatus()!=1){
                return new BizResult<>(0, "未知的异常");
            }
            //var medalRes = medalClient.getUserMedalListByUserID(new UserMedalRequest(request.getMallID(), LoginUtil.getUserId()));
            //if (medalRes.getCode() != 1 || medalRes.getData() == null || medalRes.getData().stream().noneMatch(x -> x.getMedalID() == level.getMedalId())) {
            //    return new BizResult<>(10002, "您暂未达成本等级，请达成后再尝试领取");
            //}
            //endregion
            //region 判断是否领取过
            var currentDate = LocalDateTime.now();
            if (currentDate.isBefore(activity.getStartTime()) || currentDate.isAfter(activity.getEndTime())) {
                return new BizResult<>(10001, "活动筹备中请耐心等待");
            }
            // 查询用户对该权益的首次成功领取记录
            var firstRecord = xingdongExchangeRecordRepository.getFirstRecord(request.getMallID(), LoginUtil.getUserId(), request.getRightsId());
            if (firstRecord == null) {
                // 未领取过，直接可以领取
            } else {
                // 已领取过，从首次领取日期的月第一天开始算周期
                var firstRecordMonthStart = firstRecord.getCreateTime().withDayOfMonth(1).toLocalDate().atStartOfDay();
                var timePeriod = getGetTimePeriod(firstRecordMonthStart, rights.getMonthInterval(), currentDate);
                var records = xingdongExchangeRecordRepository.getCountByPersonAndTimePeriod(request.getMallID(), LoginUtil.getUserId(), request.getRightsId(), timePeriod.getT1(), timePeriod.getT2());
                if (records.size() >= rights.getMonthlyLimit()) {
                    String periodDesc;
                    int monthInterval = rights.getMonthInterval();
                    if (monthInterval >= 12) {
                        periodDesc = "活动期";
                    } else if (monthInterval == 1) {
                        periodDesc = "每月";
                    } else if (monthInterval > 1) {
                        periodDesc = "每" + monthInterval + "月";
                    } else {
                        periodDesc = "每月";
                    }
                    return new BizResult<>(10003, "本周期内您已领取，" + periodDesc + "限领1次");
                }
            }
            //endregion
            //region 初始化数据
            var record = new XingdongExchangeRecord();
            record.setRecordNo(autoIncrementedStringRepository.getNextCode("TH_XD_", request.getMallID(), "THXingdongExchangeRecord", "RecordNo", "0000000"));
            record.setMallid(request.getMallID());
            record.setUserId(LoginUtil.getUserId());
            record.setRightsId(request.getRightsId());
            record.setCreateTime(LocalDateTime.now());
            record.setRightsName(rights.getName());
            record.setRightsCategoryId(category.getId());
            record.setRightsCategoryName(category.getName());
            record.setActivityId(activity.getId());
            record.setActivityName(activity.getName());
            record.setRightsType(category.getType());
            record.setStatus(0);
            record.setMobile(cardInfo.getMobile());
            record.setCardNo(cardInfo.getCardNo());
            record.setSendCouponStatus(0);
            record.setOpenId(request.getOpenId());
            record.setMiniOpenId(request.getMiniOpenId());
            record.setCouponNo(record.getCouponNo());
            record.setIsDel(false);
            record.setLogs(new ArrayList<>() {{
                add(new ConciseOperateLog(0, "", LocalDateTime.now(), "创建领取单"));
            }});
            record = xingdongExchangeRecordRepository.saveEntity(record);
            if (record.getId() <= 0) {
                return new BizResult<>(0, "领取失败");
            }
            //endregion
            //region 发券
            if (record.getRightsType() == 1) {//全民惠活动
                ReceiveCouponRequest receiveCouponRequest = new ReceiveCouponRequest();
                receiveCouponRequest.setMallID(request.getMallID());
                receiveCouponRequest.setMiniOpenId(request.getMiniOpenId());
                receiveCouponRequest.setOpenId(request.getOpenId());
                receiveCouponRequest.setActivityPutId(rights.getCouponId());
                var result = receiveCoupon(receiveCouponRequest);
                if (result.bizCode == 1) {
                    xingdongExchangeRecordRepository.updateStatus(record.getId(), 2, 2, "发券成功", new ConciseOperateLog(0, "", LocalDateTime.now(), "发券成功"));
                } else {
                    xingdongExchangeRecordRepository.updateStatus(record.getId(), 1, 1, "发券失败" + result.msg, new ConciseOperateLog(0, "", LocalDateTime.now(), "发券失败" + result.msg));
                }
                return result;
            } else {//发猫酷券
                //region 保存数据
                var xingdongRights = xingdongRightsRepository.updateUsableCount(record.getMallid(), record.getRightsId(), -1);
                if (xingdongRights == null) {
                    return new BizResult<>(0, "库存不足");
                }
                //region 发券
                List<SendCouponUserInfo> userCouponList = new ArrayList<>();
                SendCouponUserInfo userCoupon = new SendCouponUserInfo();
                userCoupon.PICMID = rights.getCouponPutId();
                userCoupon.UserID = LoginUtil.getUserId();
                userCoupon.TraceID = record.getRecordNo() + "_" + rights.getCouponId();
                userCoupon.BussinessID = record.getRecordNo() + "_" + rights.getCouponId();
                userCouponList.add(userCoupon);
                SendCouponRequest sendCouponRequest = new SendCouponRequest();
                sendCouponRequest.MallID = request.getMallID();
                sendCouponRequest.ReceiveState = 1;
                sendCouponRequest.ChangeChannel = 79;
                sendCouponRequest.IsAllSuccess = true;
                sendCouponRequest.ChangePlatform = 11;
                sendCouponRequest.UserList = userCouponList;
                try {
                    var sendCoupon = clientCoupon.SendCoupon(sendCouponRequest);
                    if (sendCoupon.getCode() != 1) {
                        xingdongRightsRepository.updateUsableCount(record.getMallid(), record.getActivityId(), 1);
                        xingdongExchangeRecordRepository.updateStatus(record.getId(), 1, 1, "发券失败", new ConciseOperateLog(0, "", LocalDateTime.now(), "发券失败：" + sendCoupon.getMessage()));
                    } else if (sendCoupon.getData() == null || sendCoupon.getData().size() != 1) {
                        xingdongRightsRepository.updateUsableCount(record.getMallid(), record.getActivityId(), 1);
                        xingdongExchangeRecordRepository.updateStatus(record.getId(), 1, 1, "发券失败", new ConciseOperateLog(0, "", LocalDateTime.now(), "券返回参数异常：".concat(JSONArray.toJSON(sendCoupon).toString())));
                    }else{
                        xingdongExchangeRecordRepository.updateStatus(record.getId(), 2, 2, "发券成功", new ConciseOperateLog(0, "", LocalDateTime.now(), "发券成功"));
                    }
                } catch (Exception ex) {
                    xingdongRightsRepository.updateUsableCount(record.getMallid(), record.getActivityId(), 1);
                    xingdongExchangeRecordRepository.updateStatus(record.getId(), 1, 1, "发券异常", new ConciseOperateLog(0, "", LocalDateTime.now(), "发券异常：".concat(ex.getMessage())));
                }
            }
            //endregion
            return new BizResult<>();
        }finally {
            redisTemplate.releaseLock(redisKey);
        }
    }

    public static Tuple2<LocalDateTime, LocalDateTime> getGetTimePeriod(
            LocalDateTime startTime,
            int monthInterval,
            LocalDateTime currentDate) {

        // 1. 计算从 startTime 到 currentDate 的总完整月数
        long totalMonths = startTime.until(currentDate, ChronoUnit.MONTHS);

        // 2. 当前周期序号（从 0 开始）
        long currentPeriodIndex = totalMonths / monthInterval;

        // 3. 当前周期的开始时间
        LocalDateTime periodStart = startTime.plusMonths(currentPeriodIndex * monthInterval);

        // 4. 当前周期的结束时间（不包含）
        LocalDateTime periodEnd = periodStart.plusMonths(monthInterval);

        return Tuples.of(periodStart, periodEnd);
    }
    //endregion
}
