package com.jd.mallcoo.crm.mp.service;

import java.math.BigDecimal;

import com.google.common.collect.Lists;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.common.utils.ResultVOUtil;
import com.jd.mallcoo.crm.contract.response.dto.RiskSettingResultDTO;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.StatisticRuleTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.client.RiskControlApi;
import com.jd.mallcoo.crm.mp.contract.request.ConsBonusLimitRuleRequest;
import com.jd.mallcoo.crm.mp.contract.request.ConsBonusLimitRuleSaveRequest;
import com.jd.mallcoo.crm.mp.contract.request.ConsBonusLimitRuleStatusRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.CategorySimple2;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.ShopCommercialSimple;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.ShopSimple;
import com.jd.mallcoo.crm.mp.domain.CategoryLevelSimple;
import com.jd.mallcoo.crm.mp.domain.ConsBonusLimitRulePageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ConsBonusLimitRuleWrapper;
import com.jd.mallcoo.crm.mp.objmapping.CategoryMapping;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Optional;
import java.util.stream.Collectors;

@Service
public class ConsBonusLimitRuleService {

    @Resource
    private ConsBonusLimitRuleRepository consBonusLimitRuleRepository;
    @Resource
    private ProjectRepository projectRepository;

    @Resource
    private ShopRepository shopRepository;

    @Resource
    private CategoryRepository categoryRepository;

    @Resource
    private ConsBonusLimitDetailRepository consBonusLimitDetailRepository;

    @Resource
    private ConsBonusLimitBusinessRepository consBonusLimitBusinessRepository;
    @Resource
    private RiskControlApi riskControlApi;

    /**
     * 查询风控基础设置-集团层
     *
     * @param projectId
     * @return
     */
    public RiskSettingResultDTO getRiskSetting(Long projectId) {
        Project projectItem = projectRepository.getById(projectId);
        if (projectItem == null || projectItem.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(BizCodeEnum.PROJECT_NOT_EXIST);
        }
        ResultVO<BizResult<RiskSettingResultDTO>> riskCheckRes = riskControlApi.getRiskSetting(projectItem.getGroupId());
        return ResultVOUtil.getData(riskCheckRes);
    }

    //region 分页查询
    public Page<ConsBonusLimitRuleWrapper> getWrapperPage(ConsBonusLimitRulePageQueryParam param) {
        List<ConsBonusLimitRuleWrapper> list = new ArrayList<>();
        long totalCount = consBonusLimitRuleRepository.selectWrapperCount(param);
        if (totalCount > 0) {
            list = consBonusLimitRuleRepository.selectWrapperList(param);
        }

        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }
    //endregion

    //region 修改状态
    public boolean changeBizStatus(ConsBonusLimitRuleStatusRequest request, BizStatusEnum bizStatusEnum) {
        ConsBonusLimitRule bonusRule = consBonusLimitRuleRepository.selectById(request.getId());
        if (bonusRule == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR);
        }

        bonusRule.setId(request.getId());
        bonusRule.setBizStatus(bizStatusEnum.getCode());

        //region 解冻的时候判断选择的商户或者业态是否被其他规则选择，如果选择则提示不能解冻

        if (bizStatusEnum == BizStatusEnum.NORMAL) {
            List<ConsBonusLimitBusiness> consBonusLimitBusinessList = consBonusLimitBusinessRepository.getConsBonusLimitBusinessList(bonusRule.getProjectId(), bonusRule.getId());
            if (!CollectionUtils.isEmpty(consBonusLimitBusinessList)) {
                if (bonusRule.getRuleType().equals(StatisticRuleTypeEnum.SHOP.getCode())) {
                    var myBizIds = consBonusLimitBusinessList.stream().map(m -> m.getBizId()).distinct().collect(Collectors.toList());
                    List<ConsBonusLimitBusiness> consBonusLimitBusiness = consBonusLimitBusinessRepository.getConsBonusLimitBusinessByList(bonusRule.getProjectId(), myBizIds, request.getId(), StatisticRuleTypeEnum.SHOP);
                    if (!CollectionUtils.isEmpty(consBonusLimitBusiness)) {
                        List<Long> listSeleteIds = consBonusLimitBusiness.stream().map(m -> m.getBizId()).collect(Collectors.toList());
                        List<Shop> selectShops = shopRepository.getListByProjectIdIds(bonusRule.getProjectId(), listSeleteIds);
                        List<String> selectShopNames = selectShops.stream().map(m -> m.getName()).collect(Collectors.toList());
                        throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "该规则选择的商户" + JSON.toJSONString(selectShopNames) + "被其他规则已选中");
                    }
                } else if (bonusRule.getRuleType().equals(StatisticRuleTypeEnum.CATEGORY.getCode())) {
                    var myBizIds = consBonusLimitBusinessList.stream().map(m -> m.getBizId()).distinct().collect(Collectors.toList());
                    List<ConsBonusLimitBusiness> consBonusLimitBusiness = consBonusLimitBusinessRepository.getConsBonusLimitBusinessByList(bonusRule.getProjectId(), myBizIds, request.getId(), StatisticRuleTypeEnum.CATEGORY);
                    if (!CollectionUtils.isEmpty(consBonusLimitBusiness)) {
                        List<Long> listSeleteIds = consBonusLimitBusiness.stream().map(m -> m.getBizId()).collect(Collectors.toList());
                        List<Category> selectCategorys = categoryRepository.getListByCodes(bonusRule.getProjectId(), 2, listSeleteIds.stream().map(m -> m.intValue()).collect(Collectors.toList()));
                        List<String> selectCategoryNames = selectCategorys.stream().map(m -> m.getName()).collect(Collectors.toList());

                        throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "该规则选择的业态" + JSON.toJSONString(selectCategoryNames) + "被其他规则已选中");
                    }
                } else {
                    var myBizIds = consBonusLimitBusinessList.stream().map(m -> m.getBizId()).distinct().collect(Collectors.toList());
                    List<ConsBonusLimitBusiness> consBonusLimitBusiness = consBonusLimitBusinessRepository.getConsBonusLimitBusinessByList(bonusRule.getProjectId(), myBizIds, request.getId(), StatisticRuleTypeEnum.PROJECT);
                    if (!CollectionUtils.isEmpty(consBonusLimitBusiness)) {
                        throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "该项目已经存在了项目层规则的上限");
                    }
                }
            }
        }
        //endregion

        return consBonusLimitRuleRepository.updateById(bonusRule);
    }
    //endregion

    //region 保存
    public boolean saveConsBonusLimitRule(ConsBonusLimitRuleSaveRequest request) {
        if (request.getId() == null) {
            request.setId(0L);
        }
        if (request.getBonusRiskSetting() == null) {
            request.setBonusRiskSetting(0);
        }
        if (request.getConsBonusLimitSetting() == null) {
            request.setConsBonusLimitSetting(0);
        }
        if (request.getBonusRiskSetting() == 0) {
            request.setConsBonusLimitSetting(0);
        }
        if (request.getBonusRiskSetting() == 0) {
            request.setConsBonusLimitSetting(0);
        }
        Project projectItem = projectRepository.getById(request.getProjectId());
        if (projectItem == null || projectItem.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(BizCodeEnum.PROJECT_NOT_EXIST);
        }
        if (projectItem.getBizStatus().equals(BizStatusEnum.FREEZED.getCode())) {
            throw new BizException(BizCodeEnum.PROJECT_FREEZE);
        }

        if (CollectionUtils.isEmpty(request.getRuleDetail())) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "消费积分上限会员卡级限制规则为空");
        }

        bindRuleDetailDefaultValue(request);

        if (!request.getRuleDetail().stream().anyMatch(f -> f.getAmountDayMax().compareTo(BigDecimal.ZERO) == 1 ||
                f.getBonusDayMax().compareTo(BigDecimal.ZERO) == 1 ||
                f.getFrequencyDayMax().compareTo(BigDecimal.ZERO) == 1 ||
                f.getAmountMonthMax().compareTo(BigDecimal.ZERO) == 1 ||
                f.getBonusMonthMax().compareTo(BigDecimal.ZERO) == 1 ||
                f.getFrequencyMonthMax().compareTo(BigDecimal.ZERO) == 1 ||
                f.getAmountYearMax().compareTo(BigDecimal.ZERO) == 1 ||
                f.getBonusYearMax().compareTo(BigDecimal.ZERO) == 1 ||
                f.getFrequencyYearMax().compareTo(BigDecimal.ZERO) == 1)) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "消费积分上限会员卡级限制规则最少填一个");

        }

        List<Long> myBizIds = new ArrayList<>();
        if (request.getRuleType().equals(StatisticRuleTypeEnum.SHOP.getCode())) {
            if (CollectionUtils.isEmpty(request.getBizIds())) {
                throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "商户ID不能为空");
            }
            List<Shop> shopList = shopRepository.getListByProjectIdIds(request.getProjectId(), request.getBizIds());
            if (CollectionUtils.isEmpty(shopList)) {
                throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "选择的商户不正确");
            }

            List<ConsBonusLimitBusiness> consBonusLimitBusiness = consBonusLimitBusinessRepository.getConsBonusLimitBusinessByList(request.getProjectId(), request.getBizIds(), request.getId(), StatisticRuleTypeEnum.SHOP);
            if (!CollectionUtils.isEmpty(consBonusLimitBusiness)) {
                List<Long> listSeleteIds = consBonusLimitBusiness.stream().map(m -> m.getBizId()).collect(Collectors.toList());
                List<Shop> selectShops = shopRepository.getListByProjectIdIds(request.getProjectId(), listSeleteIds);
                List<String> selectShopNames = selectShops.stream().map(m -> m.getName()).collect(Collectors.toList());
                throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "选择的商户" + JSON.toJSONString(selectShopNames) + "被其他规则已选中");
            }
            myBizIds = shopList.stream().map(m -> m.getId().longValue()).collect(Collectors.toList());
        } else if (request.getRuleType().equals(StatisticRuleTypeEnum.CATEGORY.getCode())) {
            if (CollectionUtils.isEmpty(request.getBizIds())) {
                throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "业态ID不能为空");
            }
            List<Category> categoryList = categoryRepository.getListByCodes(request.getProjectId(), 2, request.getBizIds().stream().map(m -> m.intValue()).collect(Collectors.toList()));
            if (CollectionUtils.isEmpty(categoryList)) {
                throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "选择的业态不正确");
            }
            List<ConsBonusLimitBusiness> consBonusLimitBusiness = consBonusLimitBusinessRepository.getConsBonusLimitBusinessByList(request.getProjectId(), request.getBizIds(), request.getId(), StatisticRuleTypeEnum.CATEGORY);
            if (!CollectionUtils.isEmpty(consBonusLimitBusiness)) {
                List<Long> listSeleteIds = consBonusLimitBusiness.stream().map(m -> m.getBizId()).collect(Collectors.toList());
                List<Category> selectCategorys = categoryRepository.getListByCodes(request.getProjectId(), 2, listSeleteIds.stream().map(m -> m.intValue()).collect(Collectors.toList()));
                List<String> selectCategoryNames = selectCategorys.stream().map(m -> m.getName()).collect(Collectors.toList());

                throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "选择的业态" + JSON.toJSONString(selectCategoryNames) + "被其他规则已选中");
            }
            myBizIds = categoryList.stream().map(m -> m.getCode().longValue()).collect(Collectors.toList());

        } else {
            myBizIds.add(request.getProjectId());

            List<ConsBonusLimitBusiness> consBonusLimitBusiness = consBonusLimitBusinessRepository.getConsBonusLimitBusinessByList(request.getProjectId(), myBizIds, request.getId(), StatisticRuleTypeEnum.PROJECT);
            if (!CollectionUtils.isEmpty(consBonusLimitBusiness)) {
                throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "已经设置了项目层规则的上限");
            }
        }

        ConsBonusLimitRule bonusRule = null;
        //编辑
        if (request.getId() > 0) {
            bonusRule = consBonusLimitRuleRepository.selectById(request.getId());
            if (bonusRule == null || bonusRule.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
                throw new BizException(BizCodeEnum.PARAMS_ERROR);
            }
            bonusRule.setRuleName(request.getRuleName());
            bonusRule.setRuleType(request.getRuleType());
            bonusRule.setRemark(request.getRemark());
            bonusRule.setBonusRiskSetting(request.getBonusRiskSetting());
            bonusRule.setConsBonusLimitSetting(request.getConsBonusLimitSetting());
            consBonusLimitRuleRepository.updateById(bonusRule);
            consBonusLimitBusinessRepository.updateDelete(request.getProjectId(), request.getId(), myBizIds);

        } else {
            //添加
            bonusRule = new ConsBonusLimitRule();
            bonusRule.setGroupId(projectItem.getGroupId());
            bonusRule.setBonusPoolId(projectItem.getBonusPoolId());
            bonusRule.setProjectId(projectItem.getId());
            bonusRule.setBizStatus(BizStatusEnum.NORMAL.getCode());
            bonusRule.setIsDelete(0);
            bonusRule.setRuleName(request.getRuleName());
            bonusRule.setRuleType(request.getRuleType());
            bonusRule.setRemark(request.getRemark());
            bonusRule.setBonusRiskSetting(request.getBonusRiskSetting());
            bonusRule.setConsBonusLimitSetting(request.getConsBonusLimitSetting());
            consBonusLimitRuleRepository.insert(bonusRule);

        }


        for (var bizId : myBizIds) {
            ConsBonusLimitBusiness consBonusLimitBusiness = new ConsBonusLimitBusiness();
            consBonusLimitBusiness.setGroupId(projectItem.getGroupId());
            consBonusLimitBusiness.setBonusPoolId(projectItem.getBonusPoolId());
            consBonusLimitBusiness.setProjectId(projectItem.getId());
            consBonusLimitBusiness.setCreaterId(0L);
            consBonusLimitBusiness.setCreater("");
            consBonusLimitBusiness.setCreateTime(LocalDateTime.now());
            consBonusLimitBusiness.setUpdaterId(0L);
            consBonusLimitBusiness.setUpdater("");
            consBonusLimitBusiness.setUpdateTime(LocalDateTime.now());
            consBonusLimitBusiness.setLatestTime(LocalDateTime.now());
            consBonusLimitBusiness.setBizStatus(BizStatusEnum.NORMAL.getCode());
            consBonusLimitBusiness.setIsDelete(0);
            consBonusLimitBusiness.setRuleId(bonusRule.getId());
            consBonusLimitBusiness.setBizId(bizId);
            consBonusLimitBusinessInsertUpdate(consBonusLimitBusiness);
        }
        for (var myDetail : request.getRuleDetail()) {
            ConsBonusLimitDetail consBonusLimitDetail = new ConsBonusLimitDetail();
            consBonusLimitDetail.setGroupId(projectItem.getGroupId());
            consBonusLimitDetail.setBonusPoolId(projectItem.getBonusPoolId());
            consBonusLimitDetail.setProjectId(projectItem.getId());
            consBonusLimitDetail.setCreaterId(0L);
            consBonusLimitDetail.setCreater("");
            consBonusLimitDetail.setCreateTime(LocalDateTime.now());
            consBonusLimitDetail.setUpdaterId(0L);
            consBonusLimitDetail.setUpdater("");
            consBonusLimitDetail.setUpdateTime(LocalDateTime.now());
            consBonusLimitDetail.setLatestTime(LocalDateTime.now());
            consBonusLimitDetail.setBizStatus(BizStatusEnum.NORMAL.getCode());
            consBonusLimitDetail.setIsDelete(0);
            consBonusLimitDetail.setRuleId(bonusRule.getId());
            consBonusLimitDetail.setMemberCardConfigId(myDetail.getMemberCardConfigId());
            consBonusLimitDetail.setAmountDayMax(myDetail.getAmountDayMax());
            consBonusLimitDetail.setBonusDayMax(myDetail.getBonusDayMax());
            consBonusLimitDetail.setFrequencyDayMax(myDetail.getFrequencyDayMax());
            consBonusLimitDetail.setAmountMonthMax(myDetail.getAmountMonthMax());
            consBonusLimitDetail.setBonusMonthMax(myDetail.getBonusMonthMax());
            consBonusLimitDetail.setFrequencyMonthMax(myDetail.getFrequencyMonthMax());
            consBonusLimitDetail.setAmountYearMax(myDetail.getAmountYearMax());
            consBonusLimitDetail.setBonusYearMax(myDetail.getBonusYearMax());
            consBonusLimitDetail.setFrequencyYearMax(myDetail.getFrequencyYearMax());
            consBonusLimitDetailInsertUpdate(consBonusLimitDetail);
        }


        return true;
    }

    public boolean consBonusLimitBusinessInsertUpdate(ConsBonusLimitBusiness obj) {
        ConsBonusLimitBusiness consBonusLimitBusiness = consBonusLimitBusinessRepository.getConsBonusLimitBusiness(obj.getProjectId(), obj.getBizId(), obj.getRuleId());
        if (consBonusLimitBusiness == null) {
            return consBonusLimitBusinessRepository.insert(obj);
        } else {
            obj.setId(consBonusLimitBusiness.getId());
            obj.setBizStatus(BizStatusEnum.NORMAL.getCode());
            consBonusLimitBusinessRepository.update(obj);
        }
        return true;
    }

    private boolean consBonusLimitDetailInsertUpdate(ConsBonusLimitDetail obj) {
        if (obj.getAmountDayMax() == null) {
            obj.setAmountDayMax(new BigDecimal(0));
        }
        if (obj.getAmountMonthMax() == null) {
            obj.setAmountMonthMax(new BigDecimal(0));
        }
        if (obj.getAmountYearMax() == null) {
            obj.setAmountYearMax(new BigDecimal(0));
        }
        if (obj.getBonusDayMax() == null) {
            obj.setBonusDayMax(new BigDecimal(0));
        }
        if (obj.getBonusMonthMax() == null) {
            obj.setBonusMonthMax(new BigDecimal(0));
        }
        if (obj.getBonusYearMax() == null) {
            obj.setBonusYearMax(new BigDecimal(0));
        }
        if (obj.getFrequencyYearMax() == null) {
            obj.setFrequencyYearMax(new BigDecimal(0));
        }
        if (obj.getFrequencyDayMax() == null) {
            obj.setFrequencyDayMax(new BigDecimal(0));
        }
        if (obj.getFrequencyMonthMax() == null) {
            obj.setFrequencyMonthMax(new BigDecimal(0));
        }

        ConsBonusLimitDetail consBonusLimitBusiness = consBonusLimitDetailRepository.getConsBonusLimitDetail(obj.getProjectId(), obj.getMemberCardConfigId(), obj.getRuleId());
        if (consBonusLimitBusiness == null) {
            return consBonusLimitDetailRepository.insert(obj);
        } else {
            obj.setId(consBonusLimitBusiness.getId());
            return consBonusLimitDetailRepository.update(obj);
        }
    }

    private static void bindRuleDetailDefaultValue(ConsBonusLimitRuleSaveRequest request) {
        for (var item : request.getRuleDetail()) {
            if (item.getAmountDayMax() == null) {
                item.setAmountDayMax(BigDecimal.ZERO);
            }
            if (item.getBonusDayMax() == null) {
                item.setBonusDayMax(BigDecimal.ZERO);
            }
            if (item.getFrequencyDayMax() == null) {
                item.setFrequencyDayMax(BigDecimal.ZERO);
            }
            if (item.getAmountMonthMax() == null) {
                item.setAmountMonthMax(BigDecimal.ZERO);
            }
            if (item.getBonusMonthMax() == null) {
                item.setBonusMonthMax(BigDecimal.ZERO);
            }
            if (item.getFrequencyMonthMax() == null) {
                item.setFrequencyMonthMax(BigDecimal.ZERO);
            }
            if (item.getAmountYearMax() == null) {
                item.setAmountYearMax(BigDecimal.ZERO);
            }
            if (item.getBonusYearMax() == null) {
                item.setBonusYearMax(BigDecimal.ZERO);
            }
            if (item.getFrequencyYearMax() == null) {
                item.setFrequencyYearMax(BigDecimal.ZERO);
            }
        }
    }

    //endregion

    //region 根据ID查询
    public ConsBonusLimitRuleDTO getConsBonusLimitRule(ConsBonusLimitRuleRequest request) {
        ConsBonusLimitRule myConsBonusLimitRule = consBonusLimitRuleRepository.getById(request.getId());
        if (myConsBonusLimitRule == null || myConsBonusLimitRule.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "数据不存在");
        }
        List<ConsBonusLimitDetail> consBonusLimitDetailList = consBonusLimitDetailRepository.getConsBonusLimitDetailList(myConsBonusLimitRule.getProjectId(), myConsBonusLimitRule.getId());
        List<ConsBonusLimitBusiness> consBonusLimitBusinessList = consBonusLimitBusinessRepository.getConsBonusLimitBusinessList(myConsBonusLimitRule.getProjectId(), myConsBonusLimitRule.getId());

        ConsBonusLimitRuleDTO dto = new ConsBonusLimitRuleDTO();

        //region ConsBonusLimitRuleDTO赋值
        dto.setId(myConsBonusLimitRule.getId());
        dto.setGroupId(myConsBonusLimitRule.getGroupId());
        dto.setBonusPoolId(myConsBonusLimitRule.getBonusPoolId());
        dto.setProjectId(myConsBonusLimitRule.getProjectId());
        dto.setCreaterId(myConsBonusLimitRule.getCreaterId());
        dto.setCreater(myConsBonusLimitRule.getCreater());
        dto.setCreateTime(myConsBonusLimitRule.getCreateTime());
        dto.setUpdaterId(myConsBonusLimitRule.getUpdaterId());
        dto.setUpdater(myConsBonusLimitRule.getUpdater());
        dto.setUpdateTime(myConsBonusLimitRule.getUpdateTime());
        dto.setLatestTime(myConsBonusLimitRule.getLatestTime());
        dto.setBizStatus(myConsBonusLimitRule.getBizStatus());
        dto.setRuleName(myConsBonusLimitRule.getRuleName());
        dto.setRuleType(myConsBonusLimitRule.getRuleType());
        dto.setRemark(myConsBonusLimitRule.getRemark());
        dto.setConsBonusLimitDetailList(Lists.newArrayList());
        dto.setConsBonusLimitRuleShopList(Lists.newArrayList());
        dto.setConsBonusLimitRuleCategoryList(Lists.newArrayList());
        dto.setBonusRiskSetting(myConsBonusLimitRule.getBonusRiskSetting());
        dto.setConsBonusLimitSetting(myConsBonusLimitRule.getConsBonusLimitSetting());
        //endregion

        List<ConsBonusLimitDetailDTO> consBonusLimitDetaiDTOlList = new ArrayList<>();
        if (!CollectionUtils.isEmpty(consBonusLimitDetailList)) {
            for (var detail : consBonusLimitDetailList) {
                ConsBonusLimitDetailDTO detailDTO = new ConsBonusLimitDetailDTO();
                //region detailDTO 赋值
                detailDTO.setMemberCardConfigId(detail.getMemberCardConfigId());
                if (detail.getAmountDayMax().compareTo(BigDecimal.ZERO) == 1) {
                    detailDTO.setAmountDayMax(detail.getAmountDayMax());
                } else {
                    detailDTO.setAmountDayMax(null);
                }

                if (detail.getBonusDayMax().compareTo(BigDecimal.ZERO) == 1) {
                    detailDTO.setBonusDayMax(detail.getBonusDayMax());
                } else {
                    detailDTO.setBonusDayMax(null);
                }

                if (detail.getFrequencyDayMax().compareTo(BigDecimal.ZERO) == 1) {
                    detailDTO.setFrequencyDayMax(detail.getFrequencyDayMax());
                } else {
                    detailDTO.setFrequencyDayMax(null);
                }
                if (detail.getAmountMonthMax().compareTo(BigDecimal.ZERO) == 1) {
                    detailDTO.setAmountMonthMax(detail.getAmountMonthMax());
                } else {
                    detailDTO.setAmountMonthMax(null);
                }
                if (detail.getBonusMonthMax().compareTo(BigDecimal.ZERO) == 1) {
                    detailDTO.setBonusMonthMax(detail.getBonusMonthMax());
                } else {
                    detailDTO.setBonusMonthMax(null);
                }
                if (detail.getFrequencyMonthMax().compareTo(BigDecimal.ZERO) == 1) {
                    detailDTO.setFrequencyMonthMax(detail.getFrequencyMonthMax());
                } else {
                    detailDTO.setFrequencyMonthMax(null);
                }
                if (detail.getAmountYearMax().compareTo(BigDecimal.ZERO) == 1) {
                    detailDTO.setAmountYearMax(detail.getAmountYearMax());
                } else {
                    detailDTO.setAmountYearMax(null);
                }
                if (detail.getBonusYearMax().compareTo(BigDecimal.ZERO) == 1) {
                    detailDTO.setBonusYearMax(detail.getBonusYearMax());
                } else {
                    detailDTO.setBonusYearMax(null);
                }
                if (detail.getFrequencyYearMax().compareTo(BigDecimal.ZERO) == 1) {
                    detailDTO.setFrequencyYearMax(detail.getFrequencyYearMax());
                } else {
                    detailDTO.setFrequencyYearMax(null);
                }
                //endregion
                consBonusLimitDetaiDTOlList.add(detailDTO);
            }
        }
        dto.setConsBonusLimitDetailList(consBonusLimitDetaiDTOlList);

        if (!CollectionUtils.isEmpty(consBonusLimitBusinessList)) {
            if (myConsBonusLimitRule.getRuleType().equals(StatisticRuleTypeEnum.CATEGORY.getCode())) {
                List<ConsBonusLimitRuleCategoryDTO> consBonusLimitRuleCategoryList = new ArrayList<>();
                var bizIds = consBonusLimitBusinessList.stream().map(m -> m.getBizId().intValue()).distinct().collect(Collectors.toList());
                List<Category> categoryList = categoryRepository.getListByCodes(myConsBonusLimitRule.getProjectId(), 2, bizIds);
                if (!CollectionUtils.isEmpty(categoryList)) {
                    var parentIds = categoryList.stream().map(m -> m.getParentId()).distinct().collect(Collectors.toList());
                    List<Category> parentCategoryList = categoryRepository.getListByCodes(myConsBonusLimitRule.getProjectId(), 1, parentIds);

                    for (var category : categoryList) {
                        var p_category = parentCategoryList.stream().filter(f -> f.getCode().equals(category.getParentId())).findFirst().orElse(null);

                        ConsBonusLimitRuleCategoryDTO categoryDTO = new ConsBonusLimitRuleCategoryDTO();
                        categoryDTO.setCode(category.getCode());
                        categoryDTO.setName(category.getName());
                        categoryDTO.setLevel(category.getLevel());
                        categoryDTO.setParentId(category.getParentId());
                        if (p_category == null) {
                            categoryDTO.setParentName(category.getParentId().toString());
                        } else {
                            categoryDTO.setParentName(p_category.getName());
                        }
                        consBonusLimitRuleCategoryList.add(categoryDTO);
                    }
                }
                dto.setConsBonusLimitRuleCategoryList(consBonusLimitRuleCategoryList);
            } else if (myConsBonusLimitRule.getRuleType().equals(StatisticRuleTypeEnum.SHOP.getCode())) {
                List<ConsBonusLimitRuleShopDTO> consBonusLimitRuleShopList = new ArrayList<>();
                var bizIds = consBonusLimitBusinessList.stream().map(m -> m.getBizId()).distinct().collect(Collectors.toList());
                List<Shop> shopList = shopRepository.getListByProjectIdIds(myConsBonusLimitRule.getProjectId(), bizIds);
                if (!CollectionUtils.isEmpty(shopList)) {
                    for (var shopItem : shopList) {
                        ConsBonusLimitRuleShopDTO consBonusLimitRuleShopDTO = new ConsBonusLimitRuleShopDTO();
                        consBonusLimitRuleShopDTO.setShopId(shopItem.getId());
                        consBonusLimitRuleShopDTO.setShopName(shopItem.getName());
                        consBonusLimitRuleShopDTO.setPinyin(shopItem.getPinyin());
                        consBonusLimitRuleShopDTO.setShopCode(shopItem.getShopCode());
                        consBonusLimitRuleShopDTO.setCommercialTypeId(shopItem.getCommercialTypeId());
                        consBonusLimitRuleShopDTO.setCommercialTypeName(shopItem.getCommercialTypeName());
                        consBonusLimitRuleShopDTO.setSubCommercialTypeId(shopItem.getSubCommercialTypeId());
                        consBonusLimitRuleShopDTO.setSubCommercialTypeName(shopItem.getSubCommercialTypeName());
                        consBonusLimitRuleShopList.add(consBonusLimitRuleShopDTO);
                    }
                }
                dto.setConsBonusLimitRuleShopList(consBonusLimitRuleShopList);
            }
        }
        return dto;
    }
    //endregion

    //region 查询所有商户（剔除已选择的）
    //查询所有商户（剔除已选择的）
    public List<ShopCommercialSimple> getShopByShopNameOrSearchNum(Long projectId, Long ruleId, String shopNameOrSearchNum) {
        Project projectItem = projectRepository.getById(projectId);
        if (projectItem == null || projectItem.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(BizCodeEnum.PROJECT_NOT_EXIST);
        }
        var shopList = shopRepository.getShopByShopNameOrSearchNum(projectItem.getGroupId(), projectId, shopNameOrSearchNum);
        List<ConsBonusLimitBusiness> consBonusLimitBusinessByList = consBonusLimitBusinessRepository.getConsBonusLimitBusinessByList(projectId, ruleId, StatisticRuleTypeEnum.SHOP);
        if (!CollectionUtils.isEmpty(consBonusLimitBusinessByList)) {
            var noShopId = consBonusLimitBusinessByList.stream().map(m -> m.getBizId()).distinct().collect(Collectors.toList());
            shopList = shopList.stream().filter(f -> !noShopId.contains(f.getId())).collect(Collectors.toList());
        }
        List<ShopCommercialSimple> list = new ArrayList<>();
        if (!CollectionUtils.isEmpty(shopList)) {
            for (var shopItem : shopList) {
                if (list.stream().anyMatch(a -> a.getCategoryId().equals(shopItem.getCommercialTypeId()))) {
                    var simple = list.stream().filter(f -> f.getCategoryId().equals(shopItem.getCommercialTypeId())).findFirst().orElse(null);
                    ShopSimple shopSimple = new ShopSimple();
                    shopSimple.setId(shopItem.getId());
                    shopSimple.setName(shopItem.getName());
                    simple.getShops().add(shopSimple);
                } else {
                    ShopCommercialSimple simple = new ShopCommercialSimple();
                    simple.setCategoryId(shopItem.getCommercialTypeId());
                    simple.setCategoryName(shopItem.getCommercialTypeName());
                    simple.setShops(new ArrayList<>());
                    ShopSimple shopSimple = new ShopSimple();
                    shopSimple.setId(shopItem.getId());
                    shopSimple.setName(shopItem.getName());
                    simple.getShops().add(shopSimple);
                    list.add(simple);
                }
            }
        }
        return list;
    }
    //endregion

    //region 查询所有业态（剔除已选择的）

    /**
     * 查询项目下的业态（层级结构）
     *
     * @param projectId 项目id
     * @param ruleId    规则ID
     * @return
     */
    public List<CategorySimple2> getSimpleList(Long projectId, Long ruleId, String categoryName) {
        List<CategorySimple2> list = new ArrayList<>();

        Project projectItem = projectRepository.getById(projectId);
        if (projectItem == null || projectItem.getBizStatus().equals(BizStatusEnum.DELETED.getCode())) {
            throw new BizException(BizCodeEnum.PROJECT_NOT_EXIST);
        }
        List<Category> categories = categoryRepository.selectAllProjectIdByName(projectId, 2, categoryName);
        if (CollectionUtils.isEmpty(categories)) {
            return list;
        }
        List<ConsBonusLimitBusiness> consBonusLimitBusinessByList = consBonusLimitBusinessRepository.getConsBonusLimitBusinessByList(projectId, ruleId, StatisticRuleTypeEnum.CATEGORY);
        if (!CollectionUtils.isEmpty(consBonusLimitBusinessByList)) {
            var noCategoryId = consBonusLimitBusinessByList.stream().map(m -> m.getBizId().intValue()).distinct().collect(Collectors.toList());
            categories = categories.stream().filter(f -> !noCategoryId.contains(f.getCode())).collect(Collectors.toList());
        }
        if (CollectionUtils.isEmpty(categories)) {
            return list;
        }

        List<Integer> parentIds = categories.stream().map(m -> m.getParentId()).distinct().collect(Collectors.toList());

        List<Category> firstCategories = categoryRepository.getListByCodes(projectId, 1, parentIds);

        for (Category firstCategory : firstCategories) {
            List<Category> secondCategories = categories.stream().filter(t -> t.getParentId().equals(firstCategory.getCode())).collect(Collectors.toList());
            //List<CategoryLevelSimple> childs = CategoryMapping.INSTANCE.toLevelSimpleList(secondCategories);
            secondCategories = Optional.ofNullable(secondCategories).orElse(new ArrayList<>());
            CategorySimple2 simple = new CategorySimple2();
            simple.setId(firstCategory.getCode().longValue());
            simple.setName(firstCategory.getName());
            simple.setAllChildren(false);
            simple.setSubCategories(new ArrayList<>());
            if (!CollectionUtils.isEmpty(secondCategories)) {
                for (var childCategory : secondCategories) {
                    CategorySimple2 simple_child = new CategorySimple2();
                    simple_child.setId(childCategory.getCode().longValue());
                    simple_child.setName(childCategory.getName());
                    simple_child.setAllChildren(false);
                    simple_child.setSubCategories(new ArrayList<>());
                    simple.getSubCategories().add(simple_child);
                }
            }
            list.add(simple);
        }

        return list;
    }
    //endregion
}
