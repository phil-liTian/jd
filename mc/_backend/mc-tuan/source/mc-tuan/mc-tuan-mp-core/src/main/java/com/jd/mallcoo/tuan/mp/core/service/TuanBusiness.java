package com.jd.mallcoo.tuan.mp.core.service;


import com.jd.mallcoo.mp.user.auth.enums.CMSUserType;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.common.task.TaskConstant;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.exception.BizException;
import com.jd.mallcoo.tuan.common.task.TaskInfo;
import com.jd.mallcoo.tuan.common.utils.EnumUtil;
import com.jd.mallcoo.tuan.common.utils.ResponseUtil;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.mp.contract.model.MallCardTypeObj;
import com.jd.mallcoo.tuan.mp.contract.model.TuanGoodsStateSubmitModel;
import com.jd.mallcoo.tuan.mp.contract.request.*;
import com.jd.mallcoo.tuan.mp.contract.response.*;
import com.jd.mallcoo.tuan.mp.core.client.PayCenterApiClient;
import com.jd.mallcoo.tuan.mp.core.client.PmsApiClient;
import com.jd.mallcoo.tuan.mp.core.client.UserApiClient;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.mp.core.client.VipApiClient;
import com.jd.mallcoo.tuan.mp.core.client.dto.JoinShop;
import com.jd.mallcoo.tuan.mp.core.client.dto.PlatformMallPayAccountModel;
import com.jd.mallcoo.tuan.mp.core.client.dto.PutInCouponEntity;
import com.jd.mallcoo.tuan.mp.core.client.dto.PutInEntity;
import com.jd.mallcoo.tuan.mp.core.client.request.*;
import com.jd.mallcoo.tuan.mp.core.client.response.*;
import com.jd.mallcoo.tuan.mp.core.objmapping.*;
import com.jd.mallcoo.tuan.mp.core.repository.mongo.*;
import com.jd.mallcoo.tuan.pojo.mongo.*;
import com.jd.mallcoo.tuan.pojo.mongo.model.Remark;
import com.jd.mallcoo.tuan.pojo.mongo.model.SharingConfig;
import com.jd.mallcoo.tuan.pojo.mongo.model.TuanCoupon;
import lombok.val;
import org.apache.commons.lang3.StringUtils;
import org.apache.commons.lang3.tuple.Triple;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.util.Pair;
import org.springframework.stereotype.Service;
import org.yaml.snakeyaml.util.Tuple;

import java.lang.reflect.Field;
import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class TuanBusiness {

    @Value("${url.config.TuanDetail.LinkUrl}")
    private String tuanDetailLinkUrl;
    @Value("${url.config.CouponVerificateConfig.LinkUrl}")
    private String couponVerificateConfig;
    @Value("${PaiedMembersOnlyMarketCode}")
    private String PaiedMembersOnlyMarketCode;
    @Value("${PaiedGroupMarketCode}")
    private String PaiedGroupMarketCode;

    @Autowired
    private TuanRepository tuanRep;
    @Autowired
    private TuanDetailRepository tuanDetailRep;
    @Autowired
    private TuanOfferLogRepository tuanOfferLogRep;
    @Autowired
    private CategoryRepository categoryRep;
    @Autowired
    private GlobalConfigRepository globalConfigRep;
    @Autowired
    private GoodsInfoRepository goodsInfoRep;
    @Autowired
    private Coupon2Service coupon2Service;
    @Autowired
    private UserApiClient userApiClient;
    @Autowired
    private VipApiClient vipApiClient;
    @Autowired
    private PmsApiClient pmsApiClient;
    @Autowired
    private PayCenterApiClient payCenterApiClient;
    @Autowired
    private SendGroupMsgTaskRepository msgRepo;
    @Autowired
    private GroupFoundRepository groupRep;
    @Autowired
    private TuanActivityRepository activityRep;
    @Autowired
    private TuanActivityRuleRepository activityRuleRep;
    @Autowired
    private TaskCenter taskCenter;


    public List<GetTuanListByIdsResponse> getTuanListByIds(GetTuanListByIdsRequest request) {
        List<GetTuanListByIdsResponse> result = new ArrayList<>();
        List<TuanOffer> tuanList = getTuanListByIds(request.getMallId(), request.getTuanIdList());
        List<Long> categoryIds = tuanList.stream().map(TuanOffer::getCategoryId).distinct().collect(Collectors.toList());
        List<Category> categoryList = categoryRep.getByIds(categoryIds);

        for (TuanOffer l : tuanList) {
            GetTuanListByIdsResponse response = new GetTuanListByIdsResponse();
            response.setCategoryName(categoryList.stream().filter(m -> m.getId() == l.getCategoryId()).findFirst().map(Category::getName).orElse(""));
            response.setEndTime(l.getEndTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            response.setID(l.getId());
            response.setName(l.getName());
            response.setPrice(l.getPrice());
            response.setShelfStatus(l.getShelfStatus());
            response.setStock(l.getStock());
            response.setType(EnumUtil.getDesc(l.getType(), TuanType.class));
            response.setUpdateTime(l.getUpdateTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            response.setUpdator(l.getUpdator());
            response.setStartTime(l.getBeginTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
            response.setStatus(l.getStatus());
            result.add(response);
        }

        return result;
    }

    public List<TuanOffer> getTuanListByIds(Long mallId, List<Long> tuanIds) {
        return tuanRep.getTuanListByIds(mallId, tuanIds);
    }

    public List<TuanOfferDto> getTuanByMallId(long mallID) {
        List<TuanOffer> listByMallId = tuanRep.getListByMallId(mallID);
        return TuanOfferMapping.INSTANCE.toDto(listByMallId);
    }

    public List<CategoryDto> getList(long mallId) {
        List<Category> list = categoryRep.getList(mallId, null);
        return CategoryMapping.INSTANCE.toDto(list);
    }

    public Pager<CategoryDto> getList(long mallID, String keyword, int pageIndex, int pageSize) {
        Pager<Category> pager = categoryRep.getPager(mallID, keyword, pageIndex, pageSize);
        for (Category datum : pager.getData()) {
            List<TuanOffer> tuanList = tuanRep.getList(datum.getMallId(), datum.getId());
            datum.setTuanCount(tuanList.size());
        }
        return CategoryMapping.INSTANCE.toDto(pager);
    }

    public PopListViewResponse getPopTuanList(long mallId, String tuanName, Integer categoryId, Integer type, int pageIndex, int pageSize) {
        Pager<TuanOffer> pager = tuanRep.getPopTuanList(mallId, tuanName, categoryId, type, pageIndex, pageSize);
        List<Category> categories = categoryRep.getList(mallId, null);
        List<CategoryDto> categoryDtos = CategoryMapping.INSTANCE.toDto(categories);
        List<PopTuanListResponse> list = new ArrayList<>();
        PopTuanListResponse tDto;

        for (TuanOffer tuan : pager.getData()) {
            tDto = new PopTuanListResponse();
            tDto.setId(tuan.getId());
            tDto.setTuanName(tuan.getName());
            tDto.setBeginTime(tuan.getBeginTime());
            tDto.setEndTime(tuan.getEndTime());
            tDto.setShowBeginTime(tuan.getShowBeginTime());
            tDto.setShowEndTime(tuan.getShowEndTime());
            tDto.setCategoryId(tuan.getCategoryId());
            tDto.setMallId(tuan.getMallId());
            tDto.setShelfStatus(tuan.getShelfStatus());
            tDto.setStatus(tuan.getStatus());
            tDto.setStock(tuan.getStock());
            tDto.setType(tuan.getType());
            tDto.setSmallImage(tuan.getSmallImage());
            tDto.setBigImage(tuan.getBigImage());
            tDto.setMarketPrice(tuan.getMarketPrice());
            tDto.setGroupPrice(tuan.getGroupPrice());
            tDto.setPrice(tuan.getPrice());
            tDto.setGroupMasterPrice(tuan.getGroupMasterPrice());
            list.add(tDto);
        }
        PopListViewResponse response = new PopListViewResponse();
        response.setTuanList(new Pager<>(pager.getPageIndex(), pager.getPageSize(), pager.getTotalCount(), list));
        response.setCategoryList(categoryDtos);
        return response;
    }

    /**
     * 根据MallId查询营销活动列表
     * @param param 团购活动参数
     * @return 营销活动分页列表
     */
    public Pager<TuanActivityDto> getChanceActivityListByMallId(TuanActivityParam param) {
        // 列表
        Pager<TuanActivity> pager = activityRep.getPage(param.getMallID(), param.getName(), param.getType(), param.getGoodsLimitType(), param.getPageIndex(), param.getPageSize());

        List<TuanActivityDto> result = new ArrayList<>();
        for (TuanActivity l : pager.getData()) {
            TuanActivityDto model = new TuanActivityDto();
            model.setId(l.getId());
            model.setCreateTime(l.getCreateTime());
            model.setTagName(l.getTagName());
            model.setType(l.getType());
            model.setTypeDesc(EnumUtil.getDesc(l.getType(), TuanActivityType.class));
            model.setGoodsNumber(l.getGoodsNumber());
            model.setStatus(l.getStatus());
            model.setStatusDesc(EnumUtil.getDesc(l.getStatus(), BizStatusEnum.class));
            model.setName(l.getName());
            model.setMallId(l.getMallId());
            result.add(model);
        }

        return new Pager<>(pager.getPageIndex(), pager.getPageSize(), pager.getTotalCount(), result);
    }

    /**
     * 获取可供选择的团购
     */
    public Pager<TuanActivityGoodsModel> getCanSelectTuanList(long mallID, Integer type, Long id, String name, Integer pageIndex, Integer pageSize) {

        if (type == null) {
            return new Pager<>(0, 0, 0, new ArrayList<>());
        }

        List<Long> tuanIdList = new ArrayList<>();
        List<TuanActivityRule> activityRuleList = activityRuleRep.getListById(mallID, 0, type);

        if (!activityRuleList.isEmpty()) {
            // 编辑时，可以查看所有未被选择的团购以及自己选择的团购
            if (id > 0) {
                tuanIdList = activityRuleList.stream()
                        .filter(p -> p.getActivityId() != id)
                        .map(TuanActivityRule::getTuanId)
                        .collect(Collectors.toList());
            } else {
                tuanIdList = activityRuleList.stream()
                        .map(TuanActivityRule::getTuanId)
                        .collect(Collectors.toList());
            }
        }

        Pager<TuanOffer> pager = tuanRep.getTuanListByNameAndTids(mallID, name, tuanIdList, pageIndex, pageSize);
        List<Category> categoryList = categoryRep.getList(mallID, null);

        List<TuanOffer> tuanList = pager.getData();
        List<TuanActivityGoodsModel> tuanListInfo = new ArrayList<>();
        for (TuanOffer item : tuanList) {
            TuanActivityGoodsModel tuanGoodsModel = new TuanActivityGoodsModel();
            tuanGoodsModel.setTuanId(item.getId());
            tuanGoodsModel.setTuanName(item.getName());
            tuanGoodsModel.setTuanStock(item.getStock());
            tuanGoodsModel.setTuanTime(item.getBeginTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm")) + "<br />" + item.getEndTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm")));
            tuanGoodsModel.setShelfStatusDesc(item.getShelfStatus() == ShelfStatusType.ShelfOn.getCode() ? "已上架" : "已下架");
            tuanGoodsModel.setTuanTypeName(EnumUtil.getDesc(item.getType(), TuanType.class));
            tuanGoodsModel.setTuanPrice(item.getType() == TuanType.Group.getCode() ? item.getGroupPrice() : item.getPrice());
            tuanGoodsModel.setCategoryName(categoryList.stream().filter(x -> x.getId() == item.getCategoryId()).findFirst().map(Category::getName).orElse(""));
            tuanGoodsModel.setTuanStatusDesc(EnumUtil.getDesc(item.getStatus(), BizStatusEnum.class));
            tuanGoodsModel.setTuanStatus(item.getStatus());
            tuanGoodsModel.setShelfStatus(item.getShelfStatus());
            tuanGoodsModel.setTuanStartTime(item.getBeginTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm")));
            tuanGoodsModel.setTuanEndTime(item.getEndTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm")));
            tuanListInfo.add(tuanGoodsModel);
        }

        return new Pager<>(pageIndex, pageSize, pager.getTotalCount(), tuanListInfo);
    }


    public TuanListViewResponse tuanListView(GetTuanListRequest request) {
        Pager<TuanOffer> pager = tuanRep.getTuanList(request);
        List<Category> categories = categoryRep.getList(request.getMallId(), null);
        Pager<TuanOfferDto> dtoPager = TuanOfferMapping.INSTANCE.toDto(pager);
        List<CategoryDto> categoryDtos = CategoryMapping.INSTANCE.toDto(categories);

        TuanListViewResponse response = new TuanListViewResponse();
        response.setTuanList(dtoPager);
        response.setCategoryList(categoryDtos);
        return response;
    }

    public CategoryDto getCategoryByID(Long id) {
        Category category = categoryRep.getById(id);
        return CategoryMapping.INSTANCE.toDto(category);
    }

    public Boolean doEditCategory(EditCategoryModel request) {
        boolean isExists = categoryRep.isExists(request.getId(), request.getMallId(), request.getName());
        if (isExists) {
            throw new BizException("分类名称已经存在");
        }
        Category pojo = CategoryMapping.INSTANCE.toPojo(request);
        return categoryRep.saveOrUpdate(pojo);
    }

    public boolean updateInList(long id, int inList) {
        return categoryRep.updateInList(id, inList == 1);
    }

    public Boolean changeCategoryStatus(long id, Integer status, long uid, String userName) {
        boolean b = categoryRep.changeStatus(id, status, uid, userName);
        if (b && Objects.equals(status, BizStatusEnum.DELETED.getCode())) {
            List<TuanOffer> list = tuanRep.getList(id, null);
            for (TuanOffer tuan : list) {
                TuanDetail tuanDetail = tuanDetailRep.getById(tuan.getId());
                TuanOfferLog tuanLog = new TuanOfferLog(tuan, tuanDetail);
                tuan.setShelfStatus(ShelfStatusType.ShelfOff.getCode());
                tuanRep.changeShelfStatus(tuan.getId(), ShelfStatusType.ShelfOff.getCode(), uid, userName);
                tuanRep.updateTuanVersion(tuan.getId());
                Map<Long, String> dic = new HashMap<>();
                dic.put(id, "ChangeCategoryStatus_Deleted");
                insertTuanOfferLog(tuanLog, tuan, tuanDetail, dic);
            }
        }
        return b;
    }


    /**
     * 验证分类下是否有已上架的团购
     */
    public Boolean validateTuanOffers(long id, Integer status) {
        if (Objects.equals(status, BizStatusEnum.DELETED.getCode())) {
            List<TuanOffer> list = tuanRep.getList(id, null);
            return list.isEmpty();
        }
        return true;
    }


    public GlobalConfigEditResponse globalConfigEdit(Long id, Long mallID) {
        var config = getGlobalConfig(mallID);

        var isOpenWxBusinessCircle = checkMallBusinessCirclePayChannelEnabled(mallID);

        var mallPlatformChannelPayAccounts = getMallPlatformChannelPayAccountList(mallID);

        // 卡券核销配置地址
        var couponVerificateConfigLinkUrl = String.format(couponVerificateConfig, mallID);

        GlobalConfigEditResponse response = new GlobalConfigEditResponse();
        response.setGlobalConfig(config);
        response.setIsOpenWxBusinessCircle(isOpenWxBusinessCircle);
        response.setMallPlatformChannelPayAccounts(mallPlatformChannelPayAccounts);
        response.setCouponVerificateConfigLinkUrl(couponVerificateConfigLinkUrl);
        return response;
    }

    /**
     * 添加修改
     */
    public void insertUpdateGlobalConfig(GlobalConfigDto configDto) {
        GlobalConfig config = GlobalConfigMapping.INSTANCE.toPojo(configDto);
        GlobalConfig globalConfig = globalConfigRep.getGlobalConfig(config.getMallID());
        if (globalConfig == null) {
            globalConfigRep.insert(config);
        } else {
            globalConfig.setTuanListType(config.getTuanListType());
            globalConfig.setRefundReadme(config.getRefundReadme());
            globalConfig.setShowSoldout(config.isShowSoldout());
            globalConfig.setCaptch(config.isCaptch());
            globalConfig.setCaptchForFlash(config.isCaptchForFlash());

            globalConfig.setCaptchForGroup(config.isCaptchForGroup());
            globalConfig.setCanMixedPay(config.isCanMixedPay());
            if (config.isCanMixedPay()) {
                globalConfig.setMinDeductAmount(config.getMinDeductAmount());
                globalConfig.setMinDeductScore(config.getMinDeductScore());
            }
            globalConfig.setShareContent(config.getShareContent());
            globalConfig.setSharePicture(config.getSharePicture());
            globalConfig.setShareTitle(config.getShareTitle());
            globalConfig.setIsOpenBuyerMsg(config.getIsOpenBuyerMsg());
            globalConfig.setPushMins(config.getPushMins());
            globalConfig.setImageShowType(config.getImageShowType());

            if (config.getSharingConfig() != null) {
                SharingConfig sharingConfig = new SharingConfig();
                sharingConfig.setEnableShareProfit(config.getSharingConfig().isEnableShareProfit());
                sharingConfig.setAutoShareHours(config.getSharingConfig().getAutoShareHours());
                sharingConfig.setMallCommissionMchId(config.getSharingConfig().getMallCommissionMchId());
                globalConfig.setSharingConfig(sharingConfig);
            }
            globalConfigRep.updateById(globalConfig);
        }
    }

    /**
     * 是否有人已发起拼团或者正在开团
     */
    public boolean isHasSpellingGroups(long mallID, long tuanId) {
        List<GroupFound> list = groupRep.getSpellingGroups(mallID, tuanId);
        return !list.isEmpty();
    }

    public Pager<TuanActivityDto> getActivityList(long mallID, String name, Integer type, int pageIndex, int pageSize) {
        Pager<TuanActivity> pager = activityRep.getPage(mallID, name, type, null, pageIndex, pageSize);
        return TuanActivityMapping.INSTANCE.toDto(pager);
    }

    /**
     * 改变营销活动状态
     */
    public boolean changeActivityStatus(long id, long uid, String uname, long mallId) {
        TuanActivity uTuan = activityRep.get(id);
        if (uTuan == null || uTuan.getStatus() == BizStatusEnum.DELETED.getCode()) {
            throw new BizException("该营销活动不存在或已被删除");
        }
        if (uTuan.getMallId() != mallId) {
            throw new BizException(String.format("该营销活动不属于商场[%s]，删除失败", mallId));
        }
        var res = activityRep.changeStatus(id, BizStatusEnum.DELETED.getCode(), uid, uname);
        if (res) {
            // 更改营销活动版本
            activityRep.updateActivityVersion(id);
            // 删除营销活动的营销规则
            activityRuleRep.deleteManyRule(id, mallId, uname, uid);
        }
        return res;
    }

    /**
     * 获取营销活动
     */
    public Triple<TuanActivity, List<TuanOffer>, List<Category>> getActivityByID(long mallID, long id) {
        TuanActivity activityInfo = activityRep.getById(id);
        List<TuanActivityRule> activityRuleList = activityRuleRep.getListById(mallID, id, null);
        List<TuanOffer> tuanList = new ArrayList<>();
        if (!activityRuleList.isEmpty()) {
            // 获取团购Id列表
            var tuanIds = activityRuleList.stream().map(TuanActivityRule::getTuanId).collect(Collectors.toList());
            // 获取团购列表
            tuanList = tuanRep.getTuanListByIds(tuanIds);
        }
        List<Category> categoryList = categoryRep.getList(mallID, null);
        return Triple.of(activityInfo, tuanList, categoryList);
    }


    public ResultVO<Void> doEditActivity(DoEditActivityRequest request) {
        TuanActivity activity = TuanActivityMapping.INSTANCE.toPojo(request.getActivity());

        List<TuanGoodsStateSubmitModel> aiList = request.getTuanGoodsStateSubmitModels();
        LocalDateTime now = LocalDateTime.now();
        activity.setUpdatorId(AuthContextUtil.getCurrentUser().getId());
        activity.setUpdator(AuthContextUtil.getCurrentUser().getName());
        activity.setUpdateTime(now);
        if (activity.getExtended() == null) {
            activity.setExtended(new HashMap<>());
        }
        activity.getExtended().put("InitVersion", request.getInitVersion());

        if (activity.getId() > 0) {
            // 编辑
            updateActivity(activity, aiList);
        } else {
            // 新增
            if (!aiList.isEmpty()) {
                activity.setCreatorId(AuthContextUtil.getCurrentUser().getId());
                activity.setCreator(AuthContextUtil.getCurrentUser().getName());
                activity.setCreateTime(now);
                activity.setStatus(BizStatusEnum.NORMAL.getCode());
                activity.setGoodsJoinType(GoodsJoinActivityType.SpecifyJoined.getCode());
                activity.setGoodsNumber(aiList.size());
                Pair<Boolean, String> tupleInsert = insertActivity(activity, aiList);
                if (!tupleInsert.getFirst()) {
                    return ResultVOUtil.fail(tupleInsert.getSecond());
                }
            } else {
                return ResultVOUtil.fail("请添加商品信息");
            }
        }
        return ResultVOUtil.success();
    }

    /**
     * 编辑营销活动
     *
     * @param activity         活动信息
     * @param activityRuleList 活动规则列表
     * @return 操作结果
     */
    public Map<Long, String> updateActivity(TuanActivity activity, List<TuanGoodsStateSubmitModel> activityRuleList) {
        Map<Long, String> dic = new HashMap<>();

        TuanActivity uActivity = activityRep.get(activity.getId());
        if (uActivity == null || uActivity.getStatus() == BizStatusEnum.DELETED.getCode()) {
            throw new BizException("该营销活动不存在或已被删除");
        }

        if (activity.getMallId() != uActivity.getMallId()) {
            throw new BizException(String.format("该团购属于商场[%s]，保存失败", uActivity.getMallId()));
        }

        if (uActivity.getVersion() != Integer.parseInt((String) activity.getExtended().get("InitVersion"))) {
            throw new BizException("该营销活动信息已变更，请刷新页面");
        }

        boolean isExistTagName = activityRep.isExistSameActivityTagName(activity.getMallId(), activity.getTagName(), activity.getId());
        if (isExistTagName) {
            throw new BizException("标签名称重复");
        }

        // 验证团购是否在其他营销活动中存在
        List<Long> addTuanIdlist = activityRuleList.stream()
                .filter(p -> p.getState() == 2)
                .map(TuanGoodsStateSubmitModel::getTuanId)
                .collect(Collectors.toList());

        if (!addTuanIdlist.isEmpty()) {
            boolean isExistRule = activityRuleRep.isExistSameActivityRule(activity.getMallId(), activity.getType(), addTuanIdlist, 0);
            if (isExistRule) {
                throw new BizException("商品信息已变更，请点击刷新按钮后重试");
            }
        }

        // 计算参加的活动商品数
        int addCount = addTuanIdlist.size();
        int deleteCount = (int) activityRuleList.stream().filter(it -> it.getState() == 3).count();
        int goodsNumber = uActivity.getGoodsNumber() + addCount - deleteCount;

        uActivity.setName(activity.getName());
        uActivity.setTagName(activity.getTagName());
        uActivity.setGoodsNumber(goodsNumber);
        uActivity.setExtraChanceDesc(activity.getExtraChanceDesc());
        uActivity.setVersion(uActivity.getVersion() + 1);

        // 更改营销活动
        activityRep.updateById(uActivity);

        for (TuanGoodsStateSubmitModel ai : activityRuleList) {
            TuanActivityRule rule;
            // 已有，忽略不计
            if (ai.getState() == 1) {
            } else if (ai.getState() == 2) {
                // 新增营销规则
                rule = new TuanActivityRule();
                rule.setMallId(activity.getMallId());
                rule.setStatus(BizStatusEnum.NORMAL.getCode());
                rule.setActivityId(activity.getId());
                rule.setActivityType(activity.getType());
                rule.setCreateTime(LocalDateTime.now());
                rule.setCreatorId(activity.getUpdatorId());
                rule.setCreator(activity.getUpdator());
                rule.setTuanId(ai.getTuanId());
                activityRuleRep.insert(rule);
            } else if (ai.getState() == 3) {
                // 删除营销规则
                activityRuleRep.deleteRule(ai.getTuanId(), activity.getId(), activity.getMallId(), activity.getUpdator(), activity.getUpdatorId());
            }
        }

        return dic;
    }

    /**
     * 插入营销活动
     *
     * @param activity         活动信息
     * @param activityRuleList 活动规则列表
     * @return 操作结果
     */
    public Pair<Boolean, String> insertActivity(TuanActivity activity, List<TuanGoodsStateSubmitModel> activityRuleList) {
        boolean isExistTagName = activityRep.isExistSameActivityTagName(activity.getMallId(), activity.getTagName(), 0);
        if (isExistTagName) {
            return Pair.of(false, "标签名称重复");
        }

        List<Long> tuanIdlist = activityRuleList.stream().map(TuanGoodsStateSubmitModel::getTuanId).collect(Collectors.toList());
        boolean isExistRule = activityRuleRep.isExistSameActivityRule(activity.getMallId(), activity.getType(), tuanIdlist, 0);
        if (isExistRule) {
            return Pair.of(false, "商品信息已变更，请点击刷新按钮后重试");
        }

        activityRep.insert(activity);
        if (activity.getId() > 0) {
            insertActivityRule(activity, activityRuleList);
        }

        return Pair.of(true, "保存成功");
    }

    /**
     * 插入营销活动规则
     *
     * @param activity         活动信息
     * @param activityRuleList 活动规则列表
     */
    public void insertActivityRule(TuanActivity activity, List<TuanGoodsStateSubmitModel> activityRuleList) {
        TuanActivityRule rule;
        for (TuanGoodsStateSubmitModel ai : activityRuleList) {
            if (ai.getState() == 2) {
                rule = new TuanActivityRule();
                rule.setMallId(activity.getMallId());
                rule.setStatus(BizStatusEnum.NORMAL.getCode());
                rule.setActivityId(activity.getId());
                rule.setActivityType(activity.getType());
                rule.setCreateTime(LocalDateTime.now());
                rule.setCreatorId(activity.getCreatorId());
                rule.setCreator(activity.getUpdator());
                rule.setTuanId(ai.getTuanId());
                activityRuleRep.insert(rule);
            }
        }
    }

    public TuanEditResponse tuanEdit(Long id, Long mallID) {
        TuanEditResponse response = new TuanEditResponse();
        if (id != null) { // 编辑
            Triple<TuanOffer, TuanDetail, List<GoodsInfo>> res = getTuanByID(mallID, id);
            boolean isUse = true;

            if (AuthContextUtil.getCurrentUser().getUserType() != CMSUserType.InnerUser.getCode()) {
                if (AuthContextUtil.getCurrentUser().getMallIdList() != null && !AuthContextUtil.getCurrentUser().getMallIdList().isEmpty()) {
                    try {
                        if (!AuthContextUtil.getCurrentUser().getMallIdList().contains(res.getLeft().getMallId())) {
                            TuanOfferDto tuan1 = new TuanOfferDto();
                            tuan1.setShelfStatus(ShelfStatusType.ShelfOn.getCode());
                            response.setTuanOffer(tuan1);
                            response.setTuanDetail(new TuanDetailDto());
                            response.setGoodsInfoList(new ArrayList<>());
                            isUse = false;
                        }
                    } catch (Exception ignored) {

                    }
                }
            }

            if (isUse) {
                response.setTuanOffer(TuanOfferMapping.INSTANCE.toDto(res.getLeft()));
                response.setTuanDetail(TuanDetailMapping.INSTANCE.toDto(res.getMiddle()));
                response.setGoodsInfoList(GoodsInfoMapping.INSTANCE.toDto(res.getRight()));
            }

            try {
                List<Map<String, String>> tuanLogs = getTuanLog(id);
                response.setTuanLogList(tuanLogs);

                String linkUrl = String.format(tuanDetailLinkUrl, mallID, id);
                response.setLinkUrl(linkUrl);
            } catch (Exception ignored) {

            }
        }

        List<MallCardTypeObj> cardList = getMemberCardList(mallID);
        response.setCardList(cardList);

        GlobalConfigDto globalConfig = getGlobalConfig(mallID);
        response.setGlobalConfigInfo(globalConfig);

        boolean isOpenMembershipOnlyService = getIsOpenMembershipOnlyService(mallID);
        response.setOpenMembershipOnlyService(isOpenMembershipOnlyService);

        boolean isOpenPaiedGroupService = getIsOpenPaiedGroupService(mallID);
        response.setOpenPaiedGroupService(isOpenPaiedGroupService);

        response.setCopyTuan(false);

        List<MallCardTypeObj> paidMembercardLevelList = getPaidMembersCardLevelList(mallID);
        response.setPaidMembercardLevelList(paidMembercardLevelList);
        return response;
    }


    public TuanEditResponse tuanCopy(Long id, Long mallID) {
        var res = getTuanByID(mallID, id);
        res.getLeft().setId(0L);
        res.getMiddle().setId(0L);
        res.getLeft().setShelfStatus(ShelfStatusType.ShelfOff.getCode());

        TuanEditResponse response = new TuanEditResponse();
        response.setTuanOffer(TuanOfferMapping.INSTANCE.toDto(res.getLeft()));
        response.setTuanDetail(TuanDetailMapping.INSTANCE.toDto(res.getMiddle()));

        var cardList = getMemberCardList(mallID);
        response.setCardList(cardList);

        var globalConfig = getGlobalConfig(mallID);
        response.setGlobalConfigInfo(globalConfig);

        var isOpenMembershipOnlyService = getIsOpenMembershipOnlyService(mallID);
        response.setOpenMembershipOnlyService(isOpenMembershipOnlyService);

        var isOpenPaiedGroupService = getIsOpenPaiedGroupService(mallID);
        response.setOpenPaiedGroupService(isOpenPaiedGroupService);

        response.setCopyTuan(true);

        var paidMembercardLevelList = getPaidMembersCardLevelList(mallID);
        response.setPaidMembercardLevelList(paidMembercardLevelList);
        return response;
    }

    public ResultVO<Void> doEditTuan(DoEditTuanRequest request) {
        TuanOfferDto tuan = request.getTuanOffer();
        TuanDetailDto td = request.getTuanDetail();
        List<GoodsInfoDto> giList = request.getGoodsInfos();

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        tuan.setUpdateId(currentUser.getId());
        tuan.setUpdator(currentUser.getName());

        if (tuan.getExtended() == null) {
            tuan.setExtended(new HashMap<>());
        }
        tuan.getExtended().put("BigImageWH", request.getBigImageWH());
        tuan.getExtended().put("SmallImageWH", request.getSmallImageWH());
        tuan.getExtended().put("ShareImageWH", request.getShareImageWH());
        tuan.getExtended().put("InitVersion", request.getInitVersion());
        tuan.getExtended().put("HShareImageWH", request.getHShareImageWH());

        Map<Long, String> dic;
        if (tuan.getId() > 0) {
            // 编辑
            dic = updateTuan(TuanOfferMapping.INSTANCE.toPojo(tuan), TuanDetailMapping.INSTANCE.toPojo(td));
        } else {
            // 新增
            tuan.setIsUseScope(true);
            tuan.setIsOpenScope(true);
            tuan.setCouponRuleIdList(new ArrayList<>());
            tuan.setScopeType(1);
            tuan.setTuanCoupons(new ArrayList<>());
            tuan.setShopIdList(new ArrayList<>());

            tuan.setCreateId(currentUser.getId());
            tuan.setCreateTime(LocalDateTime.now());
            tuan.setUpdateTime(LocalDateTime.now());
            tuan.setCreator(currentUser.getName());
            dic = insertTuan(TuanOfferMapping.INSTANCE.toPojo(tuan), TuanDetailMapping.INSTANCE.toPojo(td), GoodsInfoMapping.INSTANCE.toPojo(giList));
        }

        Map<Long, String> failResAdd = dic.entrySet().stream()
                .filter(entry -> !StringUtils.isEmpty(entry.getValue()))
                .collect(Collectors.toMap(Map.Entry::getKey, Map.Entry::getValue));

        if (!failResAdd.isEmpty()) {
            StringBuilder err = new StringBuilder();
            for (Map.Entry<Long, String> entry : failResAdd.entrySet()) {
                err.append(String.format("投放的团购商品ID(%d)失败：%s；<br/>", entry.getKey(), entry.getValue()));
            }
            return ResultVOUtil.fail(err.toString());
        }
        return ResultVOUtil.success();
    }

    /**
     * 更改团购状态
     */
    public boolean changeStatus(long id, Integer status, long uid, String uname) {
        TuanOffer uTuan = tuanRep.getById(id);
        if (uTuan == null) {
            throw new BizException("该团购不存在或已被删除");
        }
        TuanDetail uTd = tuanDetailRep.getById(id);
        if (uTd == null) {
            throw new BizException("该团购不存在或已被删除");
        }

        if (status == BizStatusEnum.NORMAL.getCode()) {
            List<GoodsInfo> goodsInfoList = goodsInfoRep.getListByTuanId(uTuan.getId());
            var notPutInList = goodsInfoList.stream().filter(x -> x.getCouponPutId() == 0).toList();
            if (!notPutInList.isEmpty()) {
                throw new BizException("团购券未投放成功，启用失败，请编辑团购");
            }
        }
        TuanOfferLog tuanLog = new TuanOfferLog(uTuan, uTd);
        uTuan.setStatus(status);
        var res = tuanRep.changeStatus(id, status, uid, uname);
        if (res) {
            uTuan.setVersion(uTuan.getVersion() + 1);
            uTuan.setUpdateId(uid);
            uTuan.setUpdator(uname);
            tuanRep.updateTuanVersion(id);
            insertTuanOfferLog(tuanLog, uTuan, uTd, null);

            if (status == BizStatusEnum.DELETED.getCode()) {
                // 插入返还券库存任务
                addReturnCouponStockTask(id, uTuan.getMallId());
            }
        }
        // 如果不是启用操作，则禁用预约提醒消息任务 2017-08-10
        if (status != BizStatusEnum.NORMAL.getCode()) {
            List<Long> idList = new ArrayList<>();
            idList.add(id);
            msgRepo.unabledByTuanId(idList);
        }
        return res;
    }

    /**
     * 更改团购上架状态
     */
    public List<String> changeShelfStatus(List<Long> ids, Integer status, long uid, String uname, List<Long> mallIdList) {
        List<String> errList = new ArrayList<>();
        if (ids != null && !ids.isEmpty()) {
            List<TuanOffer> tuanList = tuanRep.getByIds(ids);
            if (tuanList != null && !tuanList.isEmpty()) {
                List<Long> mallIdListFromTuan = tuanList.stream().map(TuanOffer::getMallId).distinct().toList();
                if (mallIdListFromTuan.size() != 1) {
                    errList.add(String.format("团购属于多个商场,不能直接%s", status == ShelfStatusType.ShelfOn.getCode() ? "上架" : "下架"));
                    return errList;
                }
                if (mallIdList != null && !mallIdList.isEmpty()) {
                    if (!mallIdList.contains(mallIdListFromTuan.get(0))) {
                        errList.add(String.format("非商场用户,不能%s团购操作", status == ShelfStatusType.ShelfOn.getCode() ? "上架" : "下架"));
                        return errList;
                    }
                }
            }
            for (Long id : ids) {
                TuanOffer uTuan = tuanRep.get(id);
                if (uTuan == null || uTuan.getStatus() == BizStatusEnum.DELETED.getCode()) {
                    errList.add(String.format("团购ID[%d]不存在或已被删除,%s失败", id, status == ShelfStatusType.ShelfOn.getCode() ? "上架" : "下架"));
                    continue;
                }
                TuanDetail uTd = tuanDetailRep.get(id);
                if (uTd == null) {
                    errList.add(String.format("团购ID[%d]不存在或已被删除,%s失败", id, status == ShelfStatusType.ShelfOn.getCode() ? "上架" : "下架"));
                    continue;
                }
                if (status == ShelfStatusType.ShelfOn.getCode()) {
                    if (uTuan.getStatus() != BizStatusEnum.NORMAL.getCode()) {
                        errList.add(String.format("团购ID[%d]上架失败，请先启用该团购", id));
                        continue;
                    }
                    Category category = categoryRep.get(uTuan.getCategoryId());
                    if (category == null || category.getStatus() != BizStatusEnum.NORMAL.getCode()) {
                        errList.add(String.format("团购ID[%d]上架失败，分类ID[%d]不存在", id, uTuan.getCategoryId()));
                        continue;
                    }
                }

                if (!Objects.equals(uTuan.getShelfStatus(), status)) {
                    TuanOfferLog tuanLog = new TuanOfferLog(uTuan, uTd);

                    uTuan.setShelfStatus(status);
                    var res = tuanRep.changeShelfStatus(id, status, uid, uname);
                    if (res) {
                        uTuan.setVersion(uTuan.getVersion() + 1);
                        uTuan.setUpdateId(uid);
                        uTuan.setUpdator(uname);
                        tuanRep.updateTuanVersion(id);
                        insertTuanOfferLog(tuanLog, uTuan, uTd, null);
                    }
                }
            }
            // 如果不是上架操作，则禁用预约提醒消息任务 2017-08-10
            if (status != ShelfStatusType.ShelfOn.getCode()) {
                msgRepo.unabledByTuanId(ids);
            }
        }
        return errList;
    }

    /**
     * 更改团购库存
     */
    public Map<Long, String> updateTuanStock(long id, int stock, int initVersion, long uid, String uname) {
        Map<Long, String> dic = new HashMap<>();
        if (stock == 0) {
            return dic;
        }

        TuanOffer uTuan = tuanRep.getById(id);
        if (uTuan == null) {
            throw new BizException("该团购不存在或已被删除");
        } else if (uTuan.getShelfStatus() == ShelfStatusType.ShelfOn.getCode()) {
            throw new BizException("该团购已上架，不能编辑库存");
        }
        TuanDetail uTd = tuanDetailRep.getById(id);
        if (uTd == null) {
            throw new BizException("该团购不存在或已被删除");
        }
        Category category = categoryRep.getById(uTuan.getCategoryId());
        if (category == null) {
            throw new BizException("该团购分类不存在");
        }
        if (uTuan.getVersion() != initVersion) {
            throw new BizException("该团购信息已变更，请刷新页面");
        }

        TuanOfferLog tuanLog = new TuanOfferLog(uTuan, uTd);

        uTuan.setStock(uTuan.getStock() + stock);

        List<GoodsInfo> goodsInfoList = goodsInfoRep.getListByTuanId(uTuan.getId());
        List<GoodsInfo> isPutInGoodsList = goodsInfoList.stream().filter(x -> x.getCouponPutId() != 0).collect(Collectors.toList());
        List<GoodsInfo> noPutInGoodsList = goodsInfoList.stream().filter(x -> x.getCouponPutId() == 0).collect(Collectors.toList());

        // 验证库存
        validCoupons(stock, isPutInGoodsList, dic);

        // 需要投放团购券
        if (!noPutInGoodsList.isEmpty()) {
            putInCoupon(uTuan, noPutInGoodsList, dic);
        }
        // 需要更新投放库存
        if (!isPutInGoodsList.isEmpty() && dic.entrySet().stream().filter(x -> !x.getValue().equals("")).collect(Collectors.toMap(Map.Entry::getKey, Map.Entry::getValue)).isEmpty()) {
            putInStockUpdate(uTuan, isPutInGoodsList, dic, stock);
        }

        if (!dic.entrySet().stream().filter(x -> !x.getValue().equals("")).collect(Collectors.toMap(Map.Entry::getKey, Map.Entry::getValue)).isEmpty()) {
            return dic;
        }
        var res = tuanRep.updateTuanStock(id, stock);
        if (res) {
            uTuan.setVersion(uTuan.getVersion() + 1);
            uTuan.setUpdateId(uid);
            uTuan.setUpdator(uname);
            tuanRep.updateTuanVersion(id);
            insertTuanOfferLog(tuanLog, uTuan, uTd, dic);
        }
        return dic;
    }

    /**
     * 新增团购
     *
     * @param tuan          团购信息
     * @param td            团购详情
     * @param goodsInfoList 商品信息列表
     * @return 新增结果
     */
    public Map<Long, String> insertTuan(TuanOffer tuan, TuanDetail td, List<GoodsInfo> goodsInfoList) {
        Map<Long, String> dic = new HashMap<>();
        Category category = categoryRep.getById(tuan.getCategoryId());
        if (category == null) {
            throw new BizException("该团购分类不存在");
        }

        // 验证库存
        validCoupons(tuan.getStock(), goodsInfoList, dic);
        tuan.setVersion(1);

        TuanOffer tuanofferEn = executeTuan(tuan, goodsInfoList);
        if (tuanofferEn != null) {
            tuan.setCouponRuleIdList(tuanofferEn.getCouponRuleIdList());
            tuan.setScopeType(tuanofferEn.getScopeType());
            tuan.setTuanCoupons(tuanofferEn.getTuanCoupons());
            tuan.setShopIdList(tuanofferEn.getShopIdList());
        }

        tuanRep.insert(tuan);
        if (tuan.getId() > 0) {
            td.setId(tuan.getId());
            tuanDetailRep.insert(td);
            for (GoodsInfo goodsInfo : goodsInfoList) {
                goodsInfo.setMallId(tuan.getMallId());
                goodsInfo.setTuanId(tuan.getId());
                goodsInfoRep.insert(goodsInfo);
            }
            categoryRep.updateTuanCount(tuan.getCategoryId(), 1);
            putInCoupon(tuan, goodsInfoList, dic);

            // 全局配置
            insertGlobalConfig(tuan);

            if (!dic.entrySet().stream()
                    .filter(x -> !StringUtils.isEmpty(x.getValue()))
                    .collect(Collectors.toMap(Map.Entry::getKey, Map.Entry::getValue)).isEmpty()) {
                tuanRep.changeStatus(tuan.getId(), BizStatusEnum.FROZEN.getCode());
            } else {
                tuanRep.changeStatus(tuan.getId(), BizStatusEnum.NORMAL.getCode());
            }

            TuanOfferLog tuanLog = new TuanOfferLog(tuan, td);
            insertTuanOfferLog(tuanLog, tuan, td, dic);
        }
        return dic;
    }

    /**
     * 更新团购
     *
     * @param tuan 团购信息
     * @param td   团购详情
     * @return 更新结果
     */
    public Map<Long, String> updateTuan(TuanOffer tuan, TuanDetail td) {
        Map<Long, String> dic = new HashMap<>();
        Category category = categoryRep.getById(tuan.getCategoryId());
        if (category == null) {
            throw new BizException("该团购分类不存在");
        }
        TuanOffer uTuan = tuanRep.getById(tuan.getId());
        if (uTuan == null) {
            throw new BizException("该团购不存在或已被删除");
        } else if (uTuan.getShelfStatus() == ShelfStatusType.ShelfOn.getCode()) {
            throw new BizException("该团购已上架，编辑失败");
        }
        if (tuan.getMallId() != uTuan.getMallId()) {
            throw new BizException(String.format("该团购属于商场[%d]，保存失败", uTuan.getMallId()));
        }
        TuanDetail uTd = tuanDetailRep.getById(tuan.getId());
        if (uTd == null) {
            throw new BizException("该团购详情不存在");
        }
        if (!Objects.equals(tuan.getExtended().get("InitVersion"), uTuan.getVersion())) {
            throw new BizException("该团购信息已变更，请刷新页面");
        }
        TuanOfferLog tuanLog = new TuanOfferLog(uTuan, uTd);
        Integer upStock = tuan.getStock() - uTuan.getStock();
        if (upStock != 0) {
            uTuan.setStock(tuan.getStock());

            List<GoodsInfo> goodsInfoList = goodsInfoRep.getListByTuanId(uTuan.getId());
            List<GoodsInfo> isPutInGoodsList = goodsInfoList.stream()
                    .filter(x -> x.getCouponPutId() != 0)
                    .collect(Collectors.toList());
            List<GoodsInfo> noPutInGoodsList = goodsInfoList.stream()
                    .filter(x -> x.getCouponPutId() == 0)
                    .collect(Collectors.toList());

            // 验证库存
            validCoupons(upStock, isPutInGoodsList, dic);

            // 需要投放团购券
            if (!noPutInGoodsList.isEmpty()) {
                putInCoupon(uTuan, noPutInGoodsList, dic);
            }

            // 需要更新投放库存
            if (!isPutInGoodsList.isEmpty() && dic.entrySet().stream()
                    .filter(x -> !StringUtils.isEmpty(x.getValue()))
                    .collect(Collectors.toMap(Map.Entry::getKey, Map.Entry::getValue)).isEmpty()) {
                putInStockUpdate(uTuan, isPutInGoodsList, dic, upStock);
            }

            if (!dic.entrySet().stream()
                    .filter(x -> !StringUtils.isEmpty(x.getValue()))
                    .collect(Collectors.toMap(Map.Entry::getKey, Map.Entry::getValue)).isEmpty()) {
                return dic;
            } else {
                tuanRep.updateTuanStock(uTuan.getId(), upStock);
            }
        }

        uTuan.setName(tuan.getName());
        uTuan.setCategoryId(tuan.getCategoryId());
        uTuan.setBuyLimit(tuan.getBuyLimit());
        uTuan.setMarketPrice(tuan.getMarketPrice());
        uTuan.setBeginTime(tuan.getBeginTime());
        uTuan.setEndTime(tuan.getEndTime());
        uTuan.setBigImage(tuan.getBigImage());
        uTuan.setSmallImage(tuan.getSmallImage());
        uTuan.setShowBeginTime(tuan.getShowBeginTime());
        uTuan.setShowEndTime(tuan.getShowEndTime());
        uTuan.setPreSaled(tuan.getPreSaled());
        uTuan.setWeight(tuan.getWeight());
        uTuan.setRemarks(tuan.getRemarks());
        uTuan.setUpdateId(tuan.getUpdateId());
        uTuan.setUpdator(tuan.getUpdator());
        uTuan.setUpdateTime(LocalDateTime.now());
        uTuan.setBuyerMessageRequired(tuan.getBuyerMessageRequired());
        uTuan.setBuyerMessageTip(tuan.getBuyerMessageTip());
        uTuan.setBuyerMessageTitle(tuan.getBuyerMessageTitle());
        uTuan.setAllowPaPayOnly(tuan.getAllowPaPayOnly());
        uTuan.setBuyMinLimit(tuan.getBuyMinLimit());
        uTuan.setIsNotShow(tuan.getIsNotShow());
        uTuan.setIsHidePresetBuy(tuan.getIsHidePresetBuy());
        uTuan.setVersion(uTuan.getVersion() + 1);
        uTuan.setBuyLimitParams(tuan.getBuyLimitParams());
        uTuan.setAllowShare(tuan.getAllowShare());

        tuanRep.updateById(uTuan);

        uTd.setDetail(td.getDetail());
        uTd.setReadme(td.getReadme());
        uTd.setSharePicture(td.getSharePicture());
        uTd.setShareTitle(td.getShareTitle());
        uTd.setShareContent(td.getShareContent());
        uTd.setHShareContent(td.getHShareContent());
        uTd.setHSharePicture(td.getHSharePicture());
        uTd.setHShareTitle(td.getHShareTitle());

        tuanDetailRep.updateById(uTd);

        insertTuanOfferLog(tuanLog, uTuan, uTd, dic);
        return dic;
    }

    public TuanOffer executeTuan(TuanOffer tuanOffer, List<GoodsInfo> goodsInfoList) {
        try {
            if (goodsInfoList != null && !goodsInfoList.isEmpty()) {
                List<Long> ruleIdList = goodsInfoList.stream()
                        .map(GoodsInfo::getCvrId)
                        .collect(Collectors.toList());
                List<List<Long>> couponIdGroup = getCouponRuleIDListGroup(ruleIdList, 20);
                Tuple<List<TuanCoupon>, List<Long>> couponTuple = executeTuanCouponRule(tuanOffer.getMallId(), couponIdGroup);
                if (couponTuple._1().isEmpty()) {
                    return tuanOffer;
                }
                tuanOffer.setCouponRuleIdList(ruleIdList);
                tuanOffer.setScopeType(!couponTuple._2().isEmpty() ? 2 : 1);
                tuanOffer.setTuanCoupons(couponTuple._1());
                tuanOffer.setShopIdList(getDistinctShopIDList(couponTuple._2()));
            }
        } catch (Exception ignored) {

        }
        return tuanOffer;
    }

    private List<List<Long>> getCouponRuleIDListGroup(List<Long> couponIdList, Integer maxLength) {
        List<List<Long>> list = new ArrayList<>();
        if (couponIdList.size() > maxLength) {
            List<Long> promotionCouponIDList = new ArrayList<>();
            for (Long couponId : couponIdList) {
                if (promotionCouponIDList.size() == maxLength) {
                    list.add(promotionCouponIDList);
                    promotionCouponIDList = new ArrayList<>();
                }
                promotionCouponIDList.add(couponId);
            }
            if (!promotionCouponIDList.isEmpty()) {
                list.add(promotionCouponIDList);
            }
        } else {
            list.add(couponIdList);
        }
        return list;
    }

    private Tuple<List<TuanCoupon>, List<Long>> executeTuanCouponRule(Long mallID, List<List<Long>> couponRulesGroup) {
        List<TuanCoupon> tuanCouponList = new ArrayList<>();
        List<Long> shopList = new ArrayList<>();
        try {
            if (couponRulesGroup == null || couponRulesGroup.isEmpty()) {
                return new Tuple<>(tuanCouponList, shopList);
            }
            for (List<Long> couponIds : couponRulesGroup) {
                GetJoinShopByRulesRequest request = new GetJoinShopByRulesRequest();
                request.setMallID(mallID);
                request.setRuleIDList(couponIds);

                List<GetJoinShopByRulesModel> couponResult = coupon2Service.getJoinShopByRules(request);
                for (GetJoinShopByRulesModel item : couponResult) {
                    TuanCoupon tuanCoupon = new TuanCoupon();
                    tuanCoupon.setIsMallCoupon(item.getVerification() != 3);
                    tuanCoupon.setCouponRuleId(item.getRuleID());
                    tuanCoupon.setShopIdList(item.getVerification() == 3 ?
                            item.getJoinShopList().stream().map(JoinShop::getId).collect(Collectors.toList()) :
                            new ArrayList<>());
                    tuanCouponList.add(tuanCoupon);

                    if (item.getVerification() == 3) {
                        shopList.addAll(item.getJoinShopList().stream().map(JoinShop::getId).toList());
                    }
                }
            }
        } catch (Exception ignored) {

        }
        return new Tuple<>(tuanCouponList, shopList);
    }

    private static List<Long> getDistinctShopIDList(List<Long> shops) {
        HashSet<Long> uniqueNumbers = new HashSet<>(shops);

        return new ArrayList<Long>(uniqueNumbers);
    }

    /**
     * 获取团购券
     *
     * @param stock         库存
     * @param goodsInfoList 商品信息列表
     * @param dic           结果字典
     */
    public void validCoupons(Integer stock, List<GoodsInfo> goodsInfoList, Map<Long, String> dic) {
        if (goodsInfoList == null || goodsInfoList.isEmpty()) {
            return;
        }
        List<GetCouponRuleListIn> couponRuleList = new ArrayList<>();
        goodsInfoList.forEach(gi -> {
            GetCouponRuleListIn item = new GetCouponRuleListIn();
            item.setCVRID(gi.getCvrId());
            item.setPutInID(gi.getCouponPutId());
            couponRuleList.add(item);
        });

        GetCouponRuleListParam param = new GetCouponRuleListParam();
        param.setGetCouponRuleInList(couponRuleList);

        List<GetCouponRuleListOut> resDatas = coupon2Service.getCouponRuleList(param);
        if (resDatas != null) {
            boolean hasInsufficientStock = resDatas.stream()
                    .anyMatch(x -> x.getStoreOverGount() < stock);
            if (hasInsufficientStock) {
                throw new BizException("团购券库存不足，请调整");
            }
        }
    }

    /**
     * 投放团购券
     *
     * @param tuan          团购信息
     * @param goodsInfoList 商品信息列表
     * @param dic           投放成功和失败信息
     */
    public void putInCoupon(TuanOffer tuan, List<GoodsInfo> goodsInfoList, Map<Long, String> dic) {
        if (tuan.getStock() == 0) {
            return;
        }
        if (goodsInfoList == null || goodsInfoList.isEmpty()) {
            return;
        }

        PutInCouponsParam param = new PutInCouponsParam();
        param.setMallID(tuan.getMallId());
        param.setUserID(tuan.getUpdateId());
        param.setUserName(tuan.getUpdator());
        param.setAddPutInCoupon(getPutInCouponEntityList(tuan, goodsInfoList, 0));

        Map<String, PutInEntity> res = coupon2Service.initPutInV2(param);
        for (GoodsInfo gi : goodsInfoList) {
            String key = tuan.getId() + "" + gi.getId();
            if (res != null && res.containsKey(key)) {
                PutInEntity item = res.get(key);
                dic.put(gi.getId(), "");
                gi.setCouponPutId(item.getPutInId());
            } else {
                dic.put(gi.getId(), "券异常");
            }
        }

        for (GoodsInfo goodsInfo : goodsInfoList) {
            goodsInfoRep.updateById(goodsInfo);
        }
    }

    /**
     * 修改投放库存
     *
     * @param tuan          团购信息
     * @param goodsInfoList 商品信息列表
     * @param dic           投放成功和失败信息
     * @param upStock       更新库存数量
     */
    public void putInStockUpdate(TuanOffer tuan, List<GoodsInfo> goodsInfoList, Map<Long, String> dic, Integer upStock) {
        if (upStock == 0) {
            return;
        }
        if (goodsInfoList == null || goodsInfoList.isEmpty()) {
            return;
        }

        PutInCouponsParam param = new PutInCouponsParam();
        param.setMallID(tuan.getMallId());
        param.setUserID(tuan.getUpdateId());
        param.setUserName(tuan.getUpdator());
        param.setUpdatePutInCoupon(getPutInCouponEntityList(tuan, goodsInfoList, upStock));

        Map<String, PutInEntity> res = coupon2Service.initPutInV2(param);
        for (GoodsInfo gi : goodsInfoList) {
            String key = tuan.getId() + "" + gi.getId();
            if (res != null && res.containsKey(key)) {
                PutInEntity item = res.get(key);
                if (!dic.containsKey(gi.getId())) {
                    dic.put(gi.getId(), "");
                }
            } else {
                dic.put(gi.getId(), "券异常");
            }
        }
    }

    private List<PutInCouponEntity> getPutInCouponEntityList(TuanOffer tuan, List<GoodsInfo> goodsInfoList, Integer stock) {
        List<PutInCouponEntity> putinCouponList = new ArrayList<>();

        goodsInfoList.forEach(gi -> {
            PutInCouponEntity entity = new PutInCouponEntity();
            entity.setCardVoucherRuleId(gi.getCvrId());
            entity.setPutInChannelId(4);
            entity.setStoreCount(stock != 0 ? stock : tuan.getStock());
            entity.setThirdPartyId(tuan.getId());
            entity.setThirdPartyName(tuan.getName());
            entity.setThirdPartyItemId(gi.getId());
            entity.setType(gi.getCardVoucherTypeId());
            entity.setEpMaxGet(tuan.getBuyLimit());
            entity.setId(gi.getCouponPutId());
            entity.setEdMaxGetInfinite(true);
            entity.setEpMaxGetInfinite(true);
            putinCouponList.add(entity);
        });

        return putinCouponList;
    }

    /**
     * 新增全局配置默认值
     */
    public void insertGlobalConfig(TuanOffer tuan) {
        GlobalConfig globalConfig = globalConfigRep.getGlobalConfig(tuan.getMallId());
        if (globalConfig == null) {
            GlobalConfig config = new GlobalConfig();
            config.setMallID(tuan.getMallId());
            config.setCanMixedPay(false);

            globalConfigRep.insert(config);
        }
    }

    private boolean getIsOpenPaiedGroupService(long mallID) {
        GetMaintRequest request = new GetMaintRequest(mallID, PaiedGroupMarketCode);
        ResultVO<BizResult<Void>> check = pmsApiClient.check(request);
        return ResponseUtil.isSuccess(check) && ResponseUtil.isSuccess(check.data);
    }

    private boolean getIsOpenMembershipOnlyService(long mallID) {
        GetMaintRequest request = new GetMaintRequest(mallID, PaiedMembersOnlyMarketCode);
        ResultVO<BizResult<Void>> check = pmsApiClient.check(request);
        return ResponseUtil.isSuccess(check) && ResponseUtil.isSuccess(check.data);
    }

    private boolean checkMallBusinessCirclePayChannelEnabled(long mallID) {
        MallPlatformPayChannelRequest request = new MallPlatformPayChannelRequest(1, mallID);
        ResponseModel<MallPlatformPayChannelResult> resultVO = payCenterApiClient.getMallPlatformPayChannel(request);
        if (resultVO.getCode() == 1 && resultVO.getData() != null && !resultVO.getData().getPlatformPayChannelList().isEmpty()) {
            // 需要所有渠道都支持分账，2025-07-14，这里有个问题，如果是只用微信小程序支付，但不支持分账的话，应该把分账功能关闭
            var wxBusinessCirclePayInfo = resultVO.getData().getPlatformPayChannelList().stream()
                    .filter(p -> p.getChannel() == PayChannel.WxBusinessCirclePay.getCode())
                    .findFirst()
                    .orElse(null);

            return wxBusinessCirclePayInfo != null && wxBusinessCirclePayInfo.getPayTargetList().contains(1);
        }
        return false;
    }

    private List<MallPlatformPayAccountModel> getMallPlatformChannelPayAccountList(long mallID) {
        List<MallPlatformPayAccountModel> result = new ArrayList<>();
        PlatformMallPayAccountRequest request = new PlatformMallPayAccountRequest(mallID, 1);
        ResponseModel<PlatformMallPayAccountResult> resultVO = payCenterApiClient.getPlatformMallPayAccounts(request);
        if (resultVO.getCode() == 1 && resultVO.getData() != null && !resultVO.getData().getMallPayAccounts().isEmpty()) {
            for (PlatformMallPayAccountModel itemChannel : resultVO.getData().getMallPayAccounts()) {
                MallPlatformPayAccountModel channelModel = new MallPlatformPayAccountModel();
                channelModel.setMchId(itemChannel.getMchId());
                channelModel.setChannelMchNo(itemChannel.getChannelMchNo());
                result.add(channelModel);
            }
        }
        return result;
    }

    private List<MallCardTypeObj> getMemberCardList(long mallID) {
        List<MallCardTypeObj> mallCards = new ArrayList<>();
        GetByMallIdRequest request = new GetByMallIdRequest(mallID);
        var res = userApiClient.getMemberCardConfig(request);
        if (res.code == 1 && res.data != null) {
            for (var mcc : res.data) {
                MallCardTypeObj mallCard = new MallCardTypeObj();
                mallCard.setId(mcc.getId());
                mallCard.setName(mcc.getTitle());
                mallCards.add(mallCard);
            }
        }
        return mallCards;
    }


    private List<MallCardTypeObj> getPaidMembersCardLevelList(long mallID) {
        List<MallCardTypeObj> mallCardsLevel = new ArrayList<>();
        GetByMallIdRequest request = new GetByMallIdRequest(mallID);
        var res = vipApiClient.getConfigByMallID(request);
        if (res.code == 1 && res.data != null) {
            //付费会员名称
            String paidMembersName = (res.data.getName() == null || res.data.getName().isEmpty()) ? "" : "(" + res.data.getName() + ")";
            if(res.data.getCardLevelList()!=null && res.data.getCardLevelList().size()>0) {
                for (var mcl : res.data.getCardLevelList()) {
                    MallCardTypeObj mallCard = new MallCardTypeObj();
                    mallCard.setId(mcl.getID());
                    mallCard.setName(mcl.getCardLevelName() + paidMembersName);
                    mallCardsLevel.add(mallCard);
                }
            }
        }
        return mallCardsLevel;
    }

    /**
     * 根据团购id查询团购信息，券信息
     */
    public Triple<TuanOffer, TuanDetail, List<GoodsInfo>> getTuanByID(long mallID, long id) {
        TuanOffer tuan = tuanRep.getById(id);
        TuanDetail td = tuanDetailRep.getById(id);
        List<GoodsInfo> giList = goodsInfoRep.getListByTuanId(id);

        //2.0升级
        List<GetCouponRuleListIn> couponRuleList = new ArrayList<>();
        //券Id集合
        List<Long> cardIds = new ArrayList<>();
        giList.forEach(gi -> {
            GetCouponRuleListIn item = new GetCouponRuleListIn();
            item.setCVRID(gi.getCvrId());
            item.setPutInID(gi.getCouponPutId());
            couponRuleList.add(item);

            cardIds.add(gi.getCvrId());
        });
        GetCouponRuleListParam param = new GetCouponRuleListParam();
        param.setGetCouponRuleInList(couponRuleList);

        List<GetCouponRuleListOut> resDatas = coupon2Service.getCouponRuleList(param);

        //券详情
        List<CVRByMallIDAndIDs> resCouponDataInfo = new ArrayList<>();
        if (mallID > 0 && !cardIds.isEmpty()) {
            resCouponDataInfo = coupon2Service.getBatchCVRByMallIDAndID(mallID, cardIds);
        }

        if (resDatas != null) {
            for (GoodsInfo gi : giList) {
                //获取券信息
                var coup = resDatas.stream().filter(x -> x.getID() == gi.getCvrId()).findFirst().orElse(null);
                if (coup == null)
                    continue;
                var coupDetail = resCouponDataInfo.stream().filter(o -> Objects.equals(o.getRuleNo(), coup.getRuleNo())).findFirst().orElse(null);
                if (gi.getExtended() == null)
                    gi.setExtended(new HashMap<>());
                gi.getExtended().put("CouponType", EnumUtil.getDesc(coup.getType(), CardVoucherType.class));
                gi.getExtended().put("CouponRuleNo", coup.getRuleNo());
                gi.getExtended().put("CouponName", coup.getName());
                gi.getExtended().put("Verification", coup.getVerification() == 3 ? "商家" : "商场");
                gi.getExtended().put("IsPwdForVerify", coup.getIsPwdForVerify() ? "是" : "否");
                gi.getExtended().put("ProvideShopList", coup.getJoinShopList().stream().map(JoinShop::getName).collect(Collectors.joining("，")));
                gi.getExtended().put("IsThirdVCode", coup.getIsThirdVCode() ? "是" : "否");
                gi.getExtended().put("StoreOverGount", coup.getPutInStoreOverGount());
                gi.getExtended().put("StoreGount", coup.getPutInStoreCount());

                //券有效期
                gi.getExtended().put("YXQ", coupDetail != null ? coupDetail.getExpDate() : null);
                gi.getExtended().put("FixedDateEnd", coupDetail != null ? coupDetail.getFixedDateEnd() : null);
                gi.getExtended().put("IsFixedDate", coupDetail != null && coupDetail.getIndateType() == 2);

                BigDecimal couponAmount = BigDecimal.valueOf(gi.getCouponAmount()).multiply(new BigDecimal("0.01")).setScale(2, RoundingMode.HALF_UP);
                gi.getExtended().put("CouponAmount", tuan.getEnableShareProfit() != null && tuan.getEnableShareProfit() == true ? couponAmount.toString() : "---");
                gi.getExtended().put("MallCommissionRate", tuan.getEnableShareProfit() != null && tuan.getEnableShareProfit() == true ? gi.getMallCommissionRate().toString() : "---");

                gi.getExtended().put("MallCommission", "---");

                double mallCommissionCent = 0;

                if (gi.getMallCommissionRate() != null && gi.getMallCommissionRate().compareTo(BigDecimal.ZERO) > 0) {
                    //计算抽佣金额，以分为单位
                    mallCommissionCent = Math.floor((gi.getCouponAmount() * gi.getMallCommissionRate().doubleValue()) / 100);
                    gi.getExtended().put("MallCommission", tuan.getEnableShareProfit() != null && tuan.getEnableShareProfit() == true ?
                            BigDecimal.valueOf(mallCommissionCent).multiply(new BigDecimal("0.01")).setScale(2, RoundingMode.HALF_UP).toString() : "---");
                }
                gi.getExtended().put("ShopShareAmount", tuan.getEnableShareProfit() != null && tuan.getEnableShareProfit() == true ?
                        BigDecimal.valueOf(gi.getCouponAmount() - mallCommissionCent).multiply(new BigDecimal("0.01")).setScale(2, RoundingMode.HALF_UP).toString() : "---");
            }
        }

        return Triple.of(tuan, td, giList);
    }

    /**
     * 修改团购排序权重
     */
    public boolean updateTuanWeight(long id, int weight, int initVersion, long uid, String uname) {
        TuanOffer uTuan = tuanRep.getById(id);
        if (uTuan == null) {
            throw new BizException("该团购不存在或已被删除");
        }

        TuanDetail uTd = tuanDetailRep.getById(id);
        if (uTd == null) {
            throw new BizException("该团购不存在或已被删除");
        }
        Category category = categoryRep.getById(uTuan.getCategoryId());
        if (category == null) {
            throw new BizException("该团购分类不存在");
        }
        if (uTuan.getVersion() != initVersion) {
            throw new BizException("该团购信息已变更，请刷新页面");
        }

        TuanOfferLog tuanLog = new TuanOfferLog(uTuan, uTd);

        var res = tuanRep.updateTuanWeight(id, weight);
        if (res) {
            uTuan.setVersion(uTuan.getVersion() + 1);
            uTuan.setUpdateId(uid);
            uTuan.setUpdator(uname);
            tuanRep.updateTuanVersion(id);
            insertTuanOfferLog(tuanLog, uTuan, uTd, null);
        }
        return res;
    }

    /**
     * 团购变更记录
     */
    public List<Map<String, String>> getTuanLog(long tuanID) {
        List<Map<String, String>> records = new ArrayList<>();
        List<TuanOfferLog> tuanOfferLogList = tuanOfferLogRep.getList(tuanID);
        for (TuanOfferLog tol : tuanOfferLogList) {
            Map<String, String> dic = new HashMap<>();
            Field[] props = TuanOfferLog.class.getDeclaredFields();
            for (int i = 0; i < props.length; i += 2) {
                props[i].setAccessible(true);
                props[i + 1].setAccessible(true);
                Object val1;
                Object val2;
                try {
                    val1 = props[i].get(tol);
                    val2 = props[i + 1].get(tol);
                } catch (IllegalAccessException e) {
                    continue;
                }
                if (val1 == null && val2 == null)
                    continue;
                boolean flag = false;
                if (tol.getVersion() == 1) {
                    flag = true;
                } else if (props[i].getName().equals("OriginalRemarks")) {
                    List<Remark> remarks = (List<Remark>) val1;
                    List<Remark> remarks1 = (List<Remark>) val2;
                    if (!remarks.isEmpty() ^ !remarks1.isEmpty())
                        flag = true;
                    else if (!remarks.isEmpty() && !remarks1.isEmpty()) {
                        if (remarks.size() != remarks1.size() || remarks.stream().noneMatch(x -> remarks1.stream().anyMatch(y -> y.getText().equals(x.getText()) && Objects.equals(y.getOrder(), x.getOrder())))) {
                            flag = true;
                        }
                    }
                } else if (!val1.equals(val2)) {
                    flag = true;
                }
                if (flag) {
                    String[] content = getPropertyContent(props[i + 1].getName(), val1, val2);
                    if (content.length == 0)
                        continue;
                    if (content[0] == null || content[0].isEmpty())
                        continue;
                    dic.put(content[0], content[1]);
                }
            }
            if (!dic.isEmpty()) {
                dic.put("Creator", tol.getCreator() + "，" + tol.getCreateTime().toString());
                records.add(dic);
            }
        }
        return records;
    }

    public GlobalConfigDto getGlobalConfig(long mallID) {
        return GlobalConfigMapping.INSTANCE.toDto(globalConfigRep.getGlobalConfig(mallID));
    }

    public boolean addReturnCouponStockTask(long tuanId, long mallId) {
        TaskInfo taskInfo = new TaskInfo();
        taskInfo.setKey(TaskConstant.ReturnCouponStockTaskKey);
        taskInfo.setId(String.valueOf(tuanId));
        taskInfo.setIsNeedGuid(true);

        Map<String, Object> context = new HashMap<>();
        context.put("MallID", mallId);
        taskInfo.setContext(context);

        return taskCenter.createTask(taskInfo);
    }


    /**
     * 新增团购变更记录
     *
     * @param tuanLog    团购日志
     * @param tuan       原团购
     * @param tuanDetail 团购详情
     * @param dic        变更字典
     * @return 团购变更记录
     */
    private TuanOfferLog insertTuanOfferLog(TuanOfferLog tuanLog, TuanOffer tuan, TuanDetail tuanDetail, Map<Long, String> dic) {
        tuanLog.setCurrentName(tuan.getName());
        tuanLog.setCurrentCategoryId(tuan.getCategoryId());
        tuanLog.setCurrentMarketPrice(tuan.getMarketPrice());
        tuanLog.setCurrentBeginTime(tuan.getBeginTime());
        tuanLog.setCurrentEndTime(tuan.getEndTime());
        tuanLog.setCurrentBigImage(tuan.getBigImage());
        tuanLog.setCurrentSmallImage(tuan.getSmallImage());
        tuanLog.setCurrentShowBeginTime(tuan.getShowBeginTime());
        tuanLog.setCurrentShowEndTime(tuan.getShowEndTime());
        tuanLog.setCurrentPreSaled(tuan.getPreSaled());
        tuanLog.setCurrentWeight(tuan.getWeight());
        tuanLog.setCurrentRemarks(tuan.getRemarks());
        tuanLog.setCurrentStock(tuan.getStock());
        tuanLog.setCurrentPrice(tuan.getPrice());
        tuanLog.setCurrentStatus(tuan.getStatus());
        tuanLog.setCurrentShelfStatus(tuan.getShelfStatus());
        tuanLog.setCreatorId(tuan.getUpdatorId());
        tuanLog.setCreator(tuan.getUpdator());
        tuanLog.setCurrentDetail(tuanDetail.getDetail());
        tuanLog.setCurrentReadme(tuanDetail.getReadme());
        tuanLog.setCurrentBuyLimit(tuan.getBuyLimit());

        tuanLog.setMessage(dic == null ? "" : dic.entrySet().stream()
                .map(entry -> entry.getKey() + "=" + entry.getValue())
                .collect(Collectors.joining(",")));
        tuanLog.setVersion(tuan.getVersion());
        tuanOfferLogRep.insert(tuanLog);

        return tuanLog;
    }

    private String[] getPropertyContent(String name, Object val, Object val1) {
        String[] content = new String[2];
        String desc = "";
        String up = "修改为";
        String text = val1 == null ? "" : val1.toString();
        switch (name) {
            case "CurrentName":
                desc = "团购名称";
                break;
            case "CurrentCategoryId":
                desc = "分类id";
                break;
            case "CurrentMarketPrice":
                desc = "市场价";
                break;
            case "CurrentBeginTime":
                desc = "有效开始时间";
                break;
            case "CurrentEndTime":
                desc = "有效结束时间";
                break;
            case "CurrentBigImage":
                desc = "大图";
                text = text.replace("/", "+");
                text = "<a class=\"btn btn-xs\" onclick=\"Edit.showImage('大图','" + text + "',738,410)\">[图片]</a>";
                break;
            case "CurrentSmallImage":
                desc = "小图";
                if (text == null || text.isEmpty())
                    break;
                text = text.replace("/", "+");
                text = "<a class=\"btn btn-xs\" onclick=\"Edit.showImage('小图','" + text + "',360,360)\">[图片]</a>";
                break;
            case "CurrentShowBeginTime":
                desc = "展示开始时间";
                break;
            case "CurrentShowEndTime":
                desc = "展示结束时间";
                break;
            case "CurrentPreSaled":
                desc = "预设购买人数";
                break;
            case "CurrentWeight":
                desc = "排序权重";
                break;
            case "CurrentRemarks":
                desc = "特殊状态";
                List<Remark> remarks1 = (List<Remark>) val1;
                text = remarks1.stream().map(x -> "[文字：" + x.getText() + "，排序：" + x.getOrder() + "]").collect(Collectors.joining(","));
                break;
            case "CurrentStock":
                desc = "库存";
                break;
            case "CurrentPrice":
                desc = "团购价";
                break;
            case "CurrentStatus":
                desc = "状态";
                int status = Integer.parseInt(text);
                text = (status == BizStatusEnum.NORMAL.getCode() ? "启用" : status == BizStatusEnum.FROZEN.getCode() ? "禁用" : "删除");
                break;
            case "CurrentShelfStatus":
                desc = "上下架状态";
                text = (text.equals(ShelfStatusType.ShelfOn.toString()) ? "上架" : "下架");
                break;
            case "CurrentDetail":
                desc = "详情";
                text = "<a class=\"btn btn-xs\" onclick=\"Edit.showDesc('详情','" + text + "')\">[详情]</a>";
                break;
            case "CurrentReadme":
                desc = "购买须知";
                text = "<a class=\"btn btn-xs\" onclick=\"Edit.showDesc('购买须知','" + text + "')\">[详情]</a>";
                break;
            case "CurrentBuyLimit":
                desc = "限购设置";
                break;
            default:
                break;
        }
        content[0] = desc;
        content[1] = text;
        return content;
    }

}
