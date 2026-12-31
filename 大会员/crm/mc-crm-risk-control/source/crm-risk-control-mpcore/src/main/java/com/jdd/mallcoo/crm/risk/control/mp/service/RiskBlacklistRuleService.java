package com.jdd.mallcoo.crm.risk.control.mp.service;

import cn.hutool.core.collection.CollUtil;
import com.google.common.collect.Lists;

import com.alibaba.fastjson.JSON;
import com.jdd.mallcoo.crm.risk.control.code.BizCodeEnum;
import com.jdd.mallcoo.crm.risk.control.entity.Project;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBlacklistRule;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBlacklistRuleBusiness;
import com.jdd.mallcoo.crm.risk.control.enums.BizStatusEnum;
import com.jdd.mallcoo.crm.risk.control.enums.DataTypeEnum;
import com.jdd.mallcoo.crm.risk.control.enums.UserActionEnum;
import com.jdd.mallcoo.crm.risk.control.mp.domain.*;
import com.jdd.mallcoo.crm.risk.control.mp.objmapping.RiskBlacklistRuleMapping;
import com.jdd.mallcoo.crm.risk.control.mp.repository.ProjectRepository;
import com.jdd.mallcoo.crm.risk.control.mp.repository.RiskBlacklistRuleBusinessRepository;
import com.jdd.mallcoo.crm.risk.control.mp.repository.RiskBlacklistRuleRepository;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.CategoryDataService;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.ProjectDataService;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.ShopDataService;
import com.jdd.mallcoo.risk.control.common.Page;
import com.jdd.mallcoo.risk.control.common.constant.BizConstant;
import com.jdd.mallcoo.risk.control.common.exception.BizException;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskBlacklistRuleListRequest;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskBlacklistRulePageRequest;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskBlacklistRuleSaveRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskBlacklistRuleDTO;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskBlacklistRulePageDTO;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class RiskBlacklistRuleService {
    private static final Logger LOGGER = LoggerFactory.getLogger(RiskBlacklistRuleService.class);

    @Resource
    private RiskBlacklistRuleRepository riskBlacklistRuleRepository;

    @Resource
    private RiskBlacklistRuleBusinessRepository riskBlacklistRuleBusinessRepository;
    @Autowired
    private ProjectDataService projectDataService;

    @Autowired
    private ProjectRepository projectRepository;

    @Value("${crm.version}")
    private String crmVersion;
    @Autowired
    private ShopDataService shopDataService;

    @Autowired
    private CategoryDataService categoryDataService;

    /**
     * 查询异常积分规则列表
     *
     * @param request
     * @return
     */
    public List<RiskBlacklistRulePageDTO> getRiskBlacklistRuleList(@NotNull RiskBlacklistRuleListRequest request) {
        if (request.getGroupId() == null && request.getProjectId() == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "集团id和项目id不能同时为空");
        }
        List<RiskBlacklistRule> tempList = riskBlacklistRuleRepository.getRiskBlacklistRuleList(request.getGroupId(), request.getProjectId());
        List<RiskBlacklistRulePageDTO> list = new ArrayList<>();
        if (!CollectionUtils.isEmpty(tempList)) {
            for (RiskBlacklistRule riskBonusRule : tempList) {
                RiskBlacklistRulePageDTO wrapper = RiskBlacklistRuleMapping.INSTANCE.toWrapperDTO(riskBonusRule);
                wrapper.setRuleId(riskBonusRule.getId());
                wrapper.setProjectName("");
                list.add(wrapper);
            }
            //赋值最新项目名称
            setProjectName(list);
        }
        return list;
    }


    /**
     * 分页查询异常积分规则
     *
     * @param request
     * @return
     */
    public Page<RiskBlacklistRulePageDTO> getRiskBonusRules(@NotNull RiskBlacklistRulePageRequest request) {
        if (request.getGroupId() == null && request.getProjectId() == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "集团id和项目id不能同时为空");
        }
        RiskBlacklistRulePageParam param = RiskBlacklistRuleMapping.INSTANCE.toPageParam(request);
        long totalCount = riskBlacklistRuleRepository.countRiskBlacklistRule(param);
        List<RiskBlacklistRulePageDTO> list = new ArrayList<>();
        if (totalCount > 0) {
            List<RiskBlacklistRule> tempList = riskBlacklistRuleRepository.listRiskBlacklistRule(param);
            for (RiskBlacklistRule riskBonusRule : tempList) {
                RiskBlacklistRulePageDTO wrapper = RiskBlacklistRuleMapping.INSTANCE.toWrapperDTO(riskBonusRule);
                wrapper.setProjectName("");
                wrapper.setRuleId(riskBonusRule.getId());
                list.add(wrapper);
            }
            //赋值最新项目名称
            setProjectName(list);
        }

        return new Page<>(request.getPageIndex(), request.getPageSize(), totalCount, list);
    }

    /**
     * 赋值最新项目名称
     *
     * @param list
     */
    private void setProjectName(List<RiskBlacklistRulePageDTO> list) {
        if (crmVersion.equals(BizConstant.CRM_V2)) {
            //2.0私有化暂时不支持项目名称调整
            return;
        }
        List<Long> projectIds = list.stream().map(RiskBlacklistRulePageDTO::getProjectId).distinct().collect(Collectors.toList());
        List<ProjectSimple> projectBases = projectRepository.selectProjectNamesById(projectIds);
        if (CollUtil.isNotEmpty(projectBases)) {
            list.forEach(item -> {
                Optional<ProjectSimple> first = projectBases.stream().filter(t -> Objects.equals(t.getId(), item.getProjectId())).findFirst();
                first.ifPresent(projectBase -> {
                    item.setProjectName(projectBase.getProjectName());
                });
            });
        }
    }


    public boolean changeBizStatus(Long ruleId, BizStatusEnum bizStatusEnum) {
        RiskBlacklistRule bonusRule = riskBlacklistRuleRepository.selectById(ruleId);
        if (bonusRule == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR);
        }

        bonusRule.setId(ruleId);
        bonusRule.setBizStatus(bizStatusEnum.getCode());

        return riskBlacklistRuleRepository.updateById(bonusRule);
    }

    public RiskBlacklistRuleDTO getRiskBlacklistRule(Long ruleId) {
        RiskBlacklistRule riskBlacklistRule = riskBlacklistRuleRepository.selectById(ruleId);
        if (riskBlacklistRule == null || riskBlacklistRule.getBizStatus().intValue() == BizStatusEnum.DELETED.getCode()) {
            return null;
        }
        RiskBlacklistRuleDTO dto = new RiskBlacklistRuleDTO();
        dto.setRuleId(riskBlacklistRule.getId());
        dto.setGroupId(riskBlacklistRule.getGroupId());
        dto.setProjectId(riskBlacklistRule.getProjectId());
        dto.setRuleName(riskBlacklistRule.getRuleName());
        dto.setRuleType(riskBlacklistRule.getRuleType());
        dto.setCreaterType(riskBlacklistRule.getCreaterType());
        dto.setBlackRuleList(riskBlacklistRule.getBlackRuleList());
        dto.setStartTime(riskBlacklistRule.getStartTime());
        dto.setEndTime(riskBlacklistRule.getEndTime());
        dto.setLimitMark(Lists.newArrayList());
        dto.setApplyShop(riskBlacklistRule.getApplyShop());
        dto.setCboList(Lists.newArrayList());
        dto.setApplyRangeAddbonus(riskBlacklistRule.getApplyRangeAddbonus());
        dto.setApplyRangeUsebonus(riskBlacklistRule.getApplyRangeUsebonus());
        dto.setBonusSource(Lists.newArrayList());
        dto.setBonusActionList(Lists.newArrayList());
        dto.setProjectList(Lists.newArrayList());
        dto.setCategoryList(Lists.newArrayList());
        dto.setShopList(Lists.newArrayList());
        dto.setProjectName("");
        if (riskBlacklistRule.getProjectId().longValue() > 0) {
            var projectItem = projectDataService.getById(riskBlacklistRule.getProjectId());
            if (projectItem != null) {
                dto.setProjectName(projectItem.getPjName());
            }
        }
        if (!StringUtils.isEmpty(riskBlacklistRule.getLimitMark())) {
            dto.setLimitMark(JSON.parseArray(riskBlacklistRule.getLimitMark(), Integer.class));
        }
        if (!StringUtils.isEmpty(riskBlacklistRule.getCboList())) {
            dto.setCboList(JSON.parseArray(riskBlacklistRule.getCboList(), Integer.class));
        }
        if (!StringUtils.isEmpty(riskBlacklistRule.getLimitMark())) {
            dto.setLimitMark(JSON.parseArray(riskBlacklistRule.getLimitMark(), Integer.class));
        }
        if (!StringUtils.isEmpty(riskBlacklistRule.getBonusSource())) {
            dto.setBonusSource(JSON.parseArray(riskBlacklistRule.getBonusSource(), Integer.class));
        }
        List<Long> projectIds = new ArrayList<>();
        List<Long> shopIds = new ArrayList<>();
        List<Long> categoryIds = new ArrayList<>();
        List<Integer> bonusActionIds = new ArrayList<>();
        List<RiskBlacklistRuleBusiness> consBonusLimitBusinessByList = riskBlacklistRuleBusinessRepository.getRiskBlacklistRuleBusinessByList(riskBlacklistRule.getProjectId(), riskBlacklistRule.getId());
        if (!CollectionUtils.isEmpty(consBonusLimitBusinessByList)) {
            for (var item : consBonusLimitBusinessByList) {
                if (item.getDataType() != null && item.getDataType().intValue() == DataTypeEnum.PROJECT.getCode()) {
                    projectIds.add(item.getBizId());
                } else if (item.getDataType() != null && item.getDataType().intValue() == DataTypeEnum.CATEGORY.getCode()) {
                    categoryIds.add(item.getBizId());
                } else if (item.getDataType() != null && item.getDataType().intValue() == DataTypeEnum.SHOP.getCode()) {
                    shopIds.add(item.getBizId());
                } else if (item.getDataType() != null && item.getDataType().intValue() == DataTypeEnum.BONUSACTION.getCode()) {
                    bonusActionIds.add(item.getBizId().intValue());
                }
            }
        }
        dto.setShopList(shopIds);
        if (!CollectionUtils.isEmpty(dto.getShopList())) {
            List<ShopSimple> shops = shopDataService.listShops(riskBlacklistRule.getProjectId());

            // 当前规则包含的商户
            List<ShopSimple> currentShops = shops.stream()
                    .filter(t -> shopIds.contains(t.getId()))
                    .collect(Collectors.toList());
            dto.setShopNameList(currentShops.stream().map(ShopSimple::getName).collect(Collectors.toList()));
        }
        dto.setProjectList(projectIds);
        dto.setBonusActionList(bonusActionIds);
        dto.setCategoryList(categoryIds);
        if (!CollectionUtils.isEmpty(categoryIds)) {
            List<CategorySimple> categories = categoryDataService.listTopCategories(riskBlacklistRule.getProjectId());
            // 当前规则包含的业态
            List<CategorySimple> currentCategories = categories.stream()
                    .filter(t -> categoryIds.contains(t.getCode()))
                    .collect(Collectors.toList());
            dto.setCategoryNameList(currentCategories.stream().map(CategorySimple::getName).collect(Collectors.toList()));
        }

        return dto;
    }


    public boolean saveRiskBlacklistRule(RiskBlacklistRuleSaveRequest request) {
        Project projectItem = null;
        validationParame(request, projectItem);
        RiskBlacklistRule riskBlacklistRule_old = null;
        if (request.getRuleId().longValue() > 0) {
            riskBlacklistRule_old = riskBlacklistRuleRepository.selectById(request.getRuleId());
            if (riskBlacklistRule_old == null || riskBlacklistRule_old.getBizStatus().intValue() == BizStatusEnum.DELETED.getCode()) {
                throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "规则不存在");
            }
            if (riskBlacklistRule_old.getRuleType().intValue() != request.getRuleType().intValue()) {
                throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "规则层级不可编辑");
            }
        }

        RiskBlacklistRule riskBlacklistRule = new RiskBlacklistRule();
        riskBlacklistRule.setId(request.getRuleId());
        riskBlacklistRule.setGroupId(request.getGroupId());
        riskBlacklistRule.setProjectId(request.getProjectId());
        riskBlacklistRule.setBizStatus(BizStatusEnum.NORMAL.getCode());
        riskBlacklistRule.setRuleName(request.getRuleName());
        riskBlacklistRule.setRuleType(request.getRuleType());
        riskBlacklistRule.setBlackRuleList(request.getBlackRuleList());
        riskBlacklistRule.setRemark("");
        riskBlacklistRule.setStartTime(request.getStartTime());
        riskBlacklistRule.setEndTime(request.getEndTime());
        riskBlacklistRule.setLimitMark("[]");
        riskBlacklistRule.setApplyShop(0);
        riskBlacklistRule.setCboList("[]");
        riskBlacklistRule.setApplyRangeAddbonus(0);
        riskBlacklistRule.setApplyRangeUsebonus(0);
        riskBlacklistRule.setBonusSource("[]");
        riskBlacklistRule.setCreaterType(request.getCreaterType());

        DataTypeEnum myDataType = DataTypeEnum.PROJECT;
        List<Long> bizIds = null;

        if (!CollectionUtils.isEmpty(request.getCboList())) {
            riskBlacklistRule.setCboList(JSON.toJSONString(request.getCboList()));
        }
        if (request.getApplyShop() != null) {
            riskBlacklistRule.setApplyShop(request.getApplyShop());
        }
        if (request.getApplyRangeAddbonus() != null) {
            riskBlacklistRule.setApplyRangeAddbonus(request.getApplyRangeAddbonus());
        }
        if (request.getApplyRangeUsebonus() != null) {
            riskBlacklistRule.setApplyRangeUsebonus(request.getApplyRangeUsebonus());
        }

        //当为集团层的时候
        if (request.getRuleType().intValue() == 1) {
            if (request.getBlackRuleList().intValue() == UserActionEnum.REGISTER.getCode()) {
                riskBlacklistRule.setLimitMark(JSON.toJSONString(request.getLimitMark()));
            } else {
                bizIds = request.getProjectList();
                myDataType = DataTypeEnum.PROJECT;
            }
        } else {
            //禁止开卡
            if (request.getBlackRuleList().intValue() == UserActionEnum.REGISTER.getCode()) {
                riskBlacklistRule.setLimitMark(JSON.toJSONString(request.getLimitMark()));
            }
            //禁止增加积分（消费）
            else if (request.getBlackRuleList().intValue() == UserActionEnum.CONSUME.getCode()) {
                //riskBlacklistRule.setApplyShop(request.getApplyShop());
                if (request.getApplyShop().intValue() == 2) {
                    bizIds = request.getCategoryList();
                    myDataType = DataTypeEnum.CATEGORY;
                } else if (request.getApplyShop().intValue() == 3) {
                    bizIds = request.getShopList();
                    myDataType = DataTypeEnum.SHOP;
                }
            }
            //禁止增加积分（其他）
            else if (request.getBlackRuleList().intValue() == UserActionEnum.BONUS_OTHER.getCode()) {
                riskBlacklistRule.setApplyRangeAddbonus(request.getApplyRangeAddbonus());
                if (request.getApplyRangeAddbonus().intValue() == 2) {
                    bizIds = request.getBonusActionList().stream().map(Integer::longValue).collect(Collectors.toList());
                    myDataType = DataTypeEnum.BONUSACTION;
                }
            }
            // 禁止使用积分
            else if (request.getBlackRuleList().intValue() == UserActionEnum.BONUS_USE.getCode()) {
                riskBlacklistRule.setApplyRangeUsebonus(request.getApplyRangeUsebonus());
                bizIds = request.getBonusActionList().stream().map(Integer::longValue).collect(Collectors.toList());
                myDataType = DataTypeEnum.BONUSACTION;
            }
            //积分需要审核
            else {
                riskBlacklistRule.setBonusSource(JSON.toJSONString(request.getBonusSource()));
            }
        }
        if (riskBlacklistRule.getId().longValue() > 0) {
            //编辑
            riskBlacklistRuleRepository.updateById(riskBlacklistRule);
            riskBlacklistRuleBusinessRepository.updateDelete(request.getProjectId(), riskBlacklistRule.getId(), null);

        } else {
            riskBlacklistRuleRepository.insert(riskBlacklistRule);
        }

        if (!CollectionUtils.isEmpty(bizIds)) {
            for (var item : bizIds) {
                RiskBlacklistRuleBusiness blacklistRuleBusiness = new RiskBlacklistRuleBusiness();
                blacklistRuleBusiness.setId(0L);
                blacklistRuleBusiness.setGroupId(riskBlacklistRule.getGroupId());
                blacklistRuleBusiness.setProjectId(riskBlacklistRule.getProjectId());
                blacklistRuleBusiness.setBizStatus(BizStatusEnum.NORMAL.getCode());
                blacklistRuleBusiness.setRuleId(riskBlacklistRule.getId());
                blacklistRuleBusiness.setDataType(myDataType.getCode());
                blacklistRuleBusiness.setBizId(item);
                riskBlacklistRuleBusinessInsertUpdate(blacklistRuleBusiness);
            }
        }
        return true;
    }

    private boolean riskBlacklistRuleBusinessInsertUpdate(RiskBlacklistRuleBusiness obj) {
        RiskBlacklistRuleBusiness riskBlacklistRuleBusiness = riskBlacklistRuleBusinessRepository.getRiskBlacklistRuleBusiness(obj.getGroupId(), obj.getBizId(), obj.getRuleId(), obj.getDataType());
        if (riskBlacklistRuleBusiness == null) {
            return riskBlacklistRuleBusinessRepository.insert(obj);
        } else {
            obj.setId(riskBlacklistRuleBusiness.getId());
            obj.setBizStatus(BizStatusEnum.NORMAL.getCode());
            riskBlacklistRuleBusinessRepository.update(obj);
        }
        return true;
    }

    private void validationParame(RiskBlacklistRuleSaveRequest request, Project projectItem) {
        if (request.getRuleId() == null) {
            request.setRuleId(0L);
        }
        if (request.getGroupId() == null) {
            request.setGroupId(0L);
        }
        if (request.getProjectId() == null) {
            request.setProjectId(0L);
        }

        if (request.getGroupId().longValue() <= 0 && request.getProjectId().longValue() <= 0) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR);
        }
        if (!StringUtils.isNotBlank(request.getRuleName())) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "规则名称不能为空");
        }
        if (request.getStartTime() == null || request.getEndTime() == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "开始时间和结束时间不能为空");
        }
        if (request.getStartTime().isAfter(request.getEndTime())) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "开始时间不能大于结束时间");
        }
        if (request.getEndTime().isBefore(LocalDateTime.now())) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "结束时间不能小于当前时间");
        }

        if (request.getRuleType() == null || request.getRuleType().intValue() < 1 || request.getRuleType().intValue() > 2) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "规则层级参数错误");
        }
        if (request.getCreaterType() == null || request.getCreaterType().intValue() < 1 || request.getCreaterType().intValue() > 2) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "创建方参数错误");
        }

        if (request.getBlackRuleList() == null || request.getBlackRuleList().intValue() < 1 || request.getBlackRuleList().intValue() > 5) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "黑名单限制规则参数错误");
        }

        //当为集团层的时候
        if (request.getRuleType().intValue() == 1) {
            if (request.getBlackRuleList().intValue() == UserActionEnum.REGISTER.getCode()) {
                if (CollectionUtils.isEmpty(request.getLimitMark())) {
                    throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "限制标记必传");
                }
            } else {
                if (CollectionUtils.isEmpty(request.getProjectList())) {
                    throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "适用项目必传");
                }
            }
        } else {
            if (request.getProjectId().longValue() == 0) {
                throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "项目ID错误");
            }
            projectItem = projectDataService.getById(request.getProjectId());
            if (projectItem == null) {
                throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "项目ID错误");
            }
            request.setGroupId(projectItem.getGroupId());
            //禁止开卡
            if (request.getBlackRuleList().intValue() == UserActionEnum.REGISTER.getCode()) {
                if (CollectionUtils.isEmpty(request.getLimitMark())) {
                    throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "限制标记必传");
                }
            }
            //禁止增加积分（消费）
            else if (request.getBlackRuleList().intValue() == UserActionEnum.CONSUME.getCode()) {
                if (request.getApplyShop() == null) {
                    throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "适用商户必传");
                }
                if (request.getApplyShop().intValue() < 1 || request.getApplyShop().intValue() > 3) {
                    throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "适用商户参数错误");
                }
                if (request.getApplyShop().intValue() == 2) {
                    if (CollectionUtils.isEmpty(request.getCategoryList())) {
                        throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "业态集合必传");
                    }
                } else if (request.getApplyShop().intValue() == 3) {
                    if (CollectionUtils.isEmpty(request.getShopList())) {
                        throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "商户集合必传");
                    }
                }
            }
            //禁止增加积分（其他）
            else if (request.getBlackRuleList().intValue() == UserActionEnum.BONUS_OTHER.getCode()) {
                if (request.getApplyRangeAddbonus() == null) {
                    throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "适用范围必传");
                }
                if (request.getApplyRangeAddbonus().intValue() < 1 || request.getApplyRangeAddbonus().intValue() > 2) {
                    throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "适用范围参数错误");
                }

                if (request.getApplyRangeAddbonus().intValue() == 2) {
                    if (CollectionUtils.isEmpty(request.getBonusActionList())) {
                        throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "积分类型集合必传");
                    }
                }
            }
            // 禁止使用积分
            else if (request.getBlackRuleList().intValue() == UserActionEnum.BONUS_USE.getCode()) {
                if (request.getApplyRangeUsebonus() == null) {
                    throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "适用范围必传");
                }
                if (request.getApplyRangeUsebonus().intValue() < 1 || request.getApplyRangeUsebonus().intValue() > 2) {
                    throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "适用范围参数错误");
                }
                if (request.getApplyRangeUsebonus().intValue() == 2) {
                    if (CollectionUtils.isEmpty(request.getBonusActionList())) {
                        throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "积分类型集合必传");
                    }
                }
            }
            //积分需要审核
            else {
                if (CollectionUtils.isEmpty(request.getBonusSource())) {
                    throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "积分来源必传");
                }
            }
        }
    }
}
