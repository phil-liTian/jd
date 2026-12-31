package com.jd.mallcoo.tuan.mp.core.service;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.exception.BizException;
import com.jd.mallcoo.tuan.common.utils.JsonUtil;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.mp.contract.model.TuanGoodsStateSubmitModel;
import com.jd.mallcoo.tuan.mp.contract.response.EnterpriseConfigDTO;
import com.jd.mallcoo.tuan.mp.contract.response.TuanActivityGoodsModel;
import com.jd.mallcoo.tuan.mp.contract.response.TuanAndCategoryListResponse;
import com.jd.mallcoo.tuan.mp.core.client.EnterpriseApiClient;
import com.jd.mallcoo.tuan.mp.core.client.request.GetByMallIdRequest;
import com.jd.mallcoo.tuan.mp.core.client.request.BusinessConfigUpdateStatusRequest;
import com.jd.mallcoo.tuan.mp.core.client.response.BusinessConfigGetMallAuthorizeModel;
import com.jd.mallcoo.tuan.mp.core.objmapping.CategoryMapping;
import com.jd.mallcoo.tuan.mp.core.objmapping.EnterpriseConfigMapping;
import com.jd.mallcoo.tuan.mp.core.objmapping.TuanOfferMapping;
import com.jd.mallcoo.tuan.mp.core.repository.mongo.CategoryRepository;
import com.jd.mallcoo.tuan.mp.core.repository.mongo.EnterpriseConfigRepository;
import com.jd.mallcoo.tuan.mp.core.repository.mongo.EnterpriseConfigRuleRepository;
import com.jd.mallcoo.tuan.mp.core.repository.mongo.TuanRepository;
import com.jd.mallcoo.tuan.pojo.mongo.Category;
import com.jd.mallcoo.tuan.pojo.mongo.EnterpriseConfig;
import com.jd.mallcoo.tuan.pojo.mongo.EnterpriseConfigRule;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.util.Pair;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class EnterpriseBusiness {

    @Autowired
    private EnterpriseConfigRepository enterpriseConfigRep;
    @Autowired
    private EnterpriseConfigRuleRepository enterpriseConfigRuleRep;
    @Autowired
    private TuanRepository tuanRep;
    @Autowired
    private CategoryRepository categoryRep;
    @Autowired
    private EnterpriseApiClient enterpriseApiClient;
    @Autowired
    private TuanBusiness tuanBusiness;
    private static final Integer enterpriseBusinessCode = 3;

    /**
     * 分页获取企微配置
     */
    public ResultVO<Pager<EnterpriseConfigDTO>> getConfigList(long mallID, String name, String status, int pageIndex, int pageSize) {
        Pair<List<EnterpriseConfig>, Long> list = enterpriseConfigRep.getListPage(mallID, name, status, pageIndex, pageSize);
        List<EnterpriseConfigDTO> result = EnterpriseConfigMapping.INSTANCE.toDto(list.getFirst());
        return ResultVOUtil.success(new Pager<>(pageIndex, pageSize, list.getSecond(), result));
    }

    /**
     * 获取企微配置
     */
    public EnterpriseConfigDTO getConfigByID(Long id) {
        EnterpriseConfig enterpriseConfig = enterpriseConfigRep.get(id);
        return EnterpriseConfigMapping.INSTANCE.toDto(enterpriseConfig);
    }


    /**
     * 改变配置状态
     */
    public boolean changeConfigStatus(Long id, long uid, String name, Long mallId, Integer status) {
        EnterpriseConfig config = enterpriseConfigRep.get(id);
        if (config == null || config.getStatus() == BizStatusEnum.DELETED.getCode()) {
            throw new BizException(CodeEnum.FAIL.getCode(), "该企微配置不存在或已被删除");
        }
        if (config.getMallId() != mallId) {
            throw new BizException(CodeEnum.FAIL.getCode(), String.format("该企微配置不属于商场[%s]，删除失败", mallId));
        }
        config.setStatus(status);
        boolean res = enterpriseConfigRep.changeStatus(id, name, uid, status);
        if (res) {
            //更改配置版本
            enterpriseConfigRep.updateConfigVersion(id);
            if (status == BizStatusEnum.DELETED.getCode()) {
                //删除配置规则
                enterpriseConfigRuleRep.deleteManyRule(id, mallId, name, uid);
            }
        }
        return res;
    }

    /**
     * 获取企微配置
     */
    public TuanAndCategoryListResponse getConcreteConfigByID(long mallID, Long id) {
        List<EnterpriseConfigRule> ruleList = enterpriseConfigRuleRep.getListById(mallID, id);
        List<TuanOffer> tuanList = new ArrayList<>();
        if (!ruleList.isEmpty()) {
            //获取团购Id列表
            List<Long> tuanIds = ruleList.stream().map(EnterpriseConfigRule::getTuanId).distinct()
                    .collect(Collectors.toList());
            //获取团购列表
            tuanList = tuanRep.getTuanListByIds(tuanIds);
        }
        List<Category> categoryList = categoryRep.getList(mallID, null, null, null);
        TuanAndCategoryListResponse result = new TuanAndCategoryListResponse();
        result.setTuanList(TuanOfferMapping.INSTANCE.toDto(tuanList));
        result.setCategoryList(CategoryMapping.INSTANCE.toDto(categoryList));
        return result;
    }


    /**
     * 校验商场是否开通企微授权
     */
    public boolean checkMallAuthorize(long mallId) {
        GetByMallIdRequest request = new GetByMallIdRequest(mallId);
        ResultVO<BizResult<BusinessConfigGetMallAuthorizeModel>> res = enterpriseApiClient.getMallAuthorize(request);
        return res.code == 1 && res.data.getBizCode() == 1;
    }

    public Pager<TuanActivityGoodsModel> getCanSelectTuanList(long mallID, String type, Long id, String name, Integer pageIndex, Integer pageSize) {
        Pair<List<TuanOffer>, Long> tuple = tuanRep.getTuanListByName(mallID, name, false, pageIndex, pageSize);
        List<Category> categoryList = categoryRep.getList(mallID, null, null, null);

        List<TuanActivityGoodsModel> tuanListInfo = new ArrayList<>();
        for (TuanOffer item : tuple.getFirst()) {
            TuanActivityGoodsModel model = new TuanActivityGoodsModel();
            model.setTuanId(item.getId());
            model.setTuanName(item.getName());
            model.setTuanStock(item.getStock());
            model.setTuanTime(item.getBeginTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm"))
                    + "<br />" + item.getEndTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm")));
            model.setShelfStatusDesc(item.getShelfStatus() == ShelfStatusType.ShelfOn.getCode() ? "已上架" : "已下架");
            model.setTuanTypeName(CommonEnum.getEnum(item.getType(), TuanType.class).getDesc());
            model.setTuanPrice(item.getType() == TuanType.Group.getCode() ? item.getGroupPrice() : item.getPrice());
            model.setCategoryName(categoryList.stream().filter(x -> x.getId() == item.getCategoryId()).findFirst().map(Category::getName).orElse(""));
            model.setTuanStatusDesc(CommonEnum.getEnum(item.getStatus(), BizStatusEnum.class).getDesc());
            model.setTuanStatus(item.getStatus());
            model.setShelfStatus(item.getShelfStatus());
            model.setTuanStartTime(item.getBeginTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm")));
            model.setTuanEndTime(item.getEndTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm")));
            tuanListInfo.add(model);
        }
        return new Pager<>(pageIndex, pageSize, tuple.getSecond(), tuanListInfo);
    }

    /**
     * 活动修改
     */
    public ResultVO<Object> doEnterpriseEdit(EnterpriseConfigDTO configDTO, List<TuanGoodsStateSubmitModel> aiList, int initVersion, Long mallId) {
        EnterpriseConfig config = EnterpriseConfigMapping.INSTANCE.toPojo(configDTO);
        if (config == null || config.getMallId() != mallId) {
            return ResultVOUtil.fail(false, "商场与数据不匹配");
        }

        if (!CollectionUtils.isEmpty(aiList)) {
            List<Long> tuanIdList = aiList.stream().map(TuanGoodsStateSubmitModel::getTuanId).distinct()
                    .collect(Collectors.toList());

            List<TuanOffer> tuanList = tuanBusiness.getTuanListByIds(mallId, tuanIdList);
            if (tuanList == null || tuanList.size() != tuanIdList.size()) {
                return ResultVOUtil.fail(false, "商场与数据不匹配");
            }
        }

        LocalDateTime now = LocalDateTime.now();
        config.setUpdatorId(AuthContextUtil.getCurrentUser().getId());
        config.setUpdator(AuthContextUtil.getCurrentUser().getName());
        config.setUpdateTime(now);
        config.setChannel(EnterpriseChannel.WeChat.getCode());

        if (config.getExtended() == null) {
            config.setExtended(new HashMap<>());
        }
        config.getExtended().put("InitVersion", initVersion);
        config.setStatus(BizStatusEnum.FROZEN.getCode());
        config.setBusinessCode(enterpriseBusinessCode);

        List<Integer> allowState = Arrays.asList(1, 2);

        // 校验是否存在相同规则
        Pair<Boolean, String> tupleResult = isExistSameConfigRule(config,
                aiList.stream().filter(p -> allowState.contains(p.getState())).map(TuanGoodsStateSubmitModel::getTuanId)
                        .collect(Collectors.toList()));

        if (Boolean.TRUE.equals(tupleResult.getFirst())) {
            return ResultVOUtil.fail(false, tupleResult.getSecond());
        }

        if (config.getId() > 0) { //编辑
            //调用猫酷企微微信接口
            EnterpriseConfig originalConfig = enterpriseConfigRep.get(config.getId());
            if (originalConfig.getBusinessConfigId() != config.getBusinessConfigId()) {
                List<EnterpriseConfigRule> ruleList = enterpriseConfigRuleRep.getListById(AuthContextUtil.getContext().MallID, config.getId());
                List<Long> channelIdList = new ArrayList<>();
                if (ruleList != null && !ruleList.isEmpty()) {
                    channelIdList = ruleList.stream().map(EnterpriseConfigRule::getTuanId).distinct()
                            .collect(Collectors.toList());
                }
                //冻结企微状态
                businessConfigUpdateStatus(originalConfig.getBusinessConfigId(), channelIdList,
                        AuthContextUtil.getCurrentUser().getId(), AuthContextUtil.getCurrentUser().getName(),
                        EnterpriseBusinessConfigStatus.NotActive.getCode());
            }

            List<Long> tuanIds = new ArrayList<>();
            if (config.getType() == GoodsJoinType.SpecifyJoined.getCode()) {
                tuanIds = aiList.stream().filter(o -> o.getState() != 3).map(TuanGoodsStateSubmitModel::getTuanId).distinct()
                        .collect(Collectors.toList());
            }

            //激活企微状态
            businessConfigUpdateStatus(config.getBusinessConfigId(), tuanIds,
                    AuthContextUtil.getCurrentUser().getId(), AuthContextUtil.getCurrentUser().getName(),
                    EnterpriseBusinessConfigStatus.Actived.getCode());

            //更新企微配置
            updateConfig(config, aiList);

        } else { //新增
            if (config.getType() == GoodsJoinType.SpecifyJoined.getCode() && aiList.isEmpty()) {
                return ResultVOUtil.fail(false, "请添加商品信息");
            }

            List<Long> tuanIds = new ArrayList<>();
            if (config.getType() == GoodsJoinType.SpecifyJoined.getCode()) {
                tuanIds = aiList.stream().filter(o -> o.getState() != 3).map(TuanGoodsStateSubmitModel::getTuanId).distinct()
                        .collect(Collectors.toList());
            }

            //激活企微状态
            businessConfigUpdateStatus(config.getBusinessConfigId(), tuanIds,
                    AuthContextUtil.getCurrentUser().getId(), AuthContextUtil.getCurrentUser().getName(),
                    EnterpriseBusinessConfigStatus.Actived.getCode());

            config.setCreateTime(now);
            config.setStatus(BizStatusEnum.FROZEN.getCode());
            Pair<Boolean, String> tupleInsert = insertConfig(config, aiList);
            if (Boolean.FALSE.equals(tupleInsert.getFirst())) {
                return ResultVOUtil.fail(false, tupleInsert.getSecond());
            }
        }

        return ResultVOUtil.success(true);

    }

    /**
     * 判断规则是否已经存在
     */
    public Pair<Boolean, String> isExistSameConfigRule(EnterpriseConfig config, List<Long> tuanIdList) {
        //1.如果是指定团购
        if (config.getType() == GoodsJoinType.SpecifyJoined.getCode()) {
            // 一：判断是否存在指定团购长期有效得企微配置
            Pair<Boolean, Long> tupleResult = enterpriseConfigRuleRep.isExistLongTermRule(config, tuanIdList);
            if (Boolean.TRUE.equals(tupleResult.getFirst())) {
                //获取团购列表
                TuanOffer tuan = tuanRep.get(tupleResult.getSecond());
                return Pair.of(true, String.format("团购【%s】已参与相同时段得其他企微配置，请重新选择",
                        tuan.getName() != null ? tuan.getName() : ""));
            }
            //指定日期,判断是否存在指定团购固定期限重合得配置
            //长期有效,判断是否存在指定团购是否存在固定期限得企微配置
            Pair<Boolean, Long> tupleSameResult = enterpriseConfigRuleRep.isExistSameRule(config, tuanIdList);
            if (Boolean.TRUE.equals(tupleSameResult.getFirst())) {
                //获取团购列表
                TuanOffer tuan = tuanRep.get(tupleSameResult.getSecond());
                return Pair.of(true, String.format("团购【%s】已参与相同时段得其他企微配置，请重新选择",
                        tuan.getName() != null ? tuan.getName() : ""));
            }
        } else {
            //全部团购，长期有效得企微配置
            boolean checkResult = enterpriseConfigRep.isExistAllTuanLongTerm(config);
            if (checkResult) {
                return Pair.of(true, "存在相同时段、相同团购的企微配置，请检查后重试");
            }
            //全部团购，是否存在固定期限得企微配置
            checkResult = enterpriseConfigRep.isExistAllTuanSame(config);
            if (checkResult) {
                return Pair.of(true, "存在相同时段、相同团购的企微配置，请检查后重试");
            }
        }
        return Pair.of(false, "");
    }

    /**
     * 变更企业微信接口中的状态
     *
     * @param businessConfigId 企业配置ID
     * @param tuanIds          团购ID列表
     * @param uid              用户ID
     * @param uname            用户名
     * @param status           状态
     * @return 更新是否成功
     */
    public boolean businessConfigUpdateStatus(Long businessConfigId, List<Long> tuanIds,
                                              Long uid, String uname, Integer status) {
        BusinessConfigUpdateStatusRequest request = new BusinessConfigUpdateStatusRequest();
        request.setBusinessConfigId(businessConfigId);
        request.setStatus(status);
        request.setUpdator(uname);
        request.setUpdatorId(uid);
        request.setChannelIdList(tuanIds);

        ResultVO<BizResult<Void>> response = enterpriseApiClient.businessConfigUpdateStatus(request);

        return response.code == 1 && response.data.getBizCode() == 1;
    }

    /**
     * 编辑企微配置
     *
     * @param config   配置信息
     * @param ruleList 规则列表
     */
    public void updateConfig(EnterpriseConfig config, List<TuanGoodsStateSubmitModel> ruleList) {

        EnterpriseConfig uConfig = enterpriseConfigRep.get(config.getId());
        if (uConfig == null || uConfig.getStatus() == BizStatusEnum.DELETED.getCode()) {
            throw new BizException(CodeEnum.FAIL.getCode(), "该企微配置不存在或已被删除");
        }

        if (config.getMallId() != uConfig.getMallId()) {
            throw new BizException(CodeEnum.FAIL.getCode(), String.format("该企微配置属于商场[%d]，保存失败", uConfig.getMallId()));
        }

        if (uConfig.getVersion() != Integer.parseInt((String) config.getExtended().get("InitVersion"))) {
            throw new BizException(CodeEnum.FAIL.getCode(), "该企微配置信息已变更，请刷新页面");
        }

        // 更新配置信息
        uConfig.setName(config.getName());
        uConfig.setUpdateTime(LocalDateTime.now());
        uConfig.setVersion(uConfig.getVersion() + 1);
        uConfig.setMainTitle(config.getMainTitle());
        uConfig.setSubTitle(config.getSubTitle());
        uConfig.setAllowShowPages(config.getAllowShowPages());
        uConfig.setBusinessConfigId(config.getBusinessConfigId());
        uConfig.setShowBeginTime(config.getShowBeginTime());
        uConfig.setShowEndTime(config.getShowEndTime());
        uConfig.setPeriodType(config.getPeriodType());
        uConfig.setType(config.getType());
        uConfig.setBusinessCode(config.getBusinessCode());

        // 更新数据库
        enterpriseConfigRep.updateById(uConfig);

        // 删除旧配置规则
        enterpriseConfigRuleRep.deleteManyRule(config.getId(), config.getMallId(),
                config.getUpdator(), config.getUpdatorId());

        // 插入新配置规则
        insertRule(config, ruleList);
    }

    /**
     * 插入配置规则
     *
     * @param config   配置信息
     * @param ruleList 规则列表
     */
    public void insertRule(EnterpriseConfig config, List<TuanGoodsStateSubmitModel> ruleList) {
        if (ruleList == null || ruleList.isEmpty()) {
            return;
        }

        List<EnterpriseConfigRule> newRuleList = new ArrayList<>();

        for (TuanGoodsStateSubmitModel ai : ruleList) {
            EnterpriseConfigRule rule = new EnterpriseConfigRule();
            rule.setMallId(config.getMallId());
            rule.setIsDel(false);
            rule.setBusinessConfigId(config.getId());
            rule.setCreateTime(LocalDateTime.now());
            rule.setUpdateTime(LocalDateTime.now());
            rule.setShowBeginTime(config.getShowBeginTime());
            rule.setShowEndTime(config.getShowEndTime());
            rule.setPeriodType(config.getPeriodType());
            rule.setUpdatorId(config.getUpdatorId());
            rule.setUpdator(config.getUpdator());
            rule.setTuanId(ai.getTuanId());
            newRuleList.add(rule);
        }
        enterpriseConfigRuleRep.insertBatch(newRuleList);
    }


    /**
     * 插入企微配置
     *
     * @param config   配置信息
     * @param ruleList 规则列表
     * @return 包含操作结果和消息的元组
     */
    public Pair<Boolean, String> insertConfig(EnterpriseConfig config, List<TuanGoodsStateSubmitModel> ruleList) {
        // 插入配置
        enterpriseConfigRep.insert(config);

        // 如果配置插入成功,插入规则
        if (config.getId() > 0) {
            insertRule(config, ruleList);
        }

        return Pair.of(Boolean.TRUE, "保存成功");
    }

}
