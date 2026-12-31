package com.jdd.mallcoo.crm.risk.control.mp.service;

import cn.hutool.core.collection.CollUtil;
import cn.hutool.core.thread.ThreadFactoryBuilder;
import com.jdd.mallcoo.crm.risk.control.code.BizCodeEnum;
import com.jdd.mallcoo.crm.risk.control.entity.Project;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBonusRule;
import com.jdd.mallcoo.crm.risk.control.code.MpBizCodeEnum;
import com.jdd.mallcoo.crm.risk.control.entity.RiskSetting;
import com.jdd.mallcoo.crm.risk.control.mp.domain.CategorySimple;
import com.jdd.mallcoo.crm.risk.control.mp.domain.ProjectSimple;
import com.jdd.mallcoo.crm.risk.control.mp.domain.RiskBonusRulePageParam;
import com.jdd.mallcoo.crm.risk.control.mp.domain.ShopSimple;
import com.jdd.mallcoo.crm.risk.control.enums.BizStatusEnum;
import com.jdd.mallcoo.crm.risk.control.mp.objmapping.RiskBonusRuleMapping;
import com.jdd.mallcoo.crm.risk.control.mp.repository.ProjectRepository;
import com.jdd.mallcoo.crm.risk.control.mp.repository.RiskBonusRuleRepository;
import com.jdd.mallcoo.crm.risk.control.mp.repository.RiskSettingRepository;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.CategoryDataService;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.ProjectDataService;
import com.jdd.mallcoo.crm.risk.control.mp.service.common.ShopDataService;
import com.jdd.mallcoo.risk.control.common.Page;
import com.jdd.mallcoo.risk.control.common.constant.BizConstant;
import com.jdd.mallcoo.risk.control.common.exception.BizException;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskBonusRuleInsertRequest;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskBonusRulePageRequest;
import com.jdd.mallcoo.risk.control.mp.contract.request.RiskBonusRuleUpdateRequest;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskBonusRuleWrapperDTO;
import com.jdd.mallcoo.risk.control.mp.contract.response.dto.RiskUserAuditHistoryDTO;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.validation.constraints.NotNull;
import java.util.*;
import java.util.concurrent.*;
import java.util.stream.Collectors;

/**
 * 异常积分规则
 *
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Service
public class RiskBonusRuleService {

    private static final Logger LOGGER = LoggerFactory.getLogger(RiskBonusRuleService.class);

    @Autowired
    private RiskBonusRuleRepository riskBonusRuleRepository;

    @Autowired
    private ShopDataService shopDataService;

    @Autowired
    private CategoryDataService categoryDataService;

    @Autowired
    private ProjectDataService projectDataService;

    @Autowired
    private ProjectRepository projectRepository;

    @Autowired
    private RiskSettingRepository riskSettingRepository;


    @Value("${crm.version}")
    private String crmVersion;

    /**
     * 分页查询异常积分规则
     *
     * @param request
     * @return
     */
    public Page<RiskBonusRuleWrapperDTO> getRiskBonusRules(@NotNull RiskBonusRulePageRequest request) {
        if (request.getGroupId() == null && request.getProjectId() == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "集团id和项目id不能同时为空");
        }

        RiskBonusRulePageParam param = RiskBonusRuleMapping.INSTANCE.toPageParam(request);
        long totalCount = riskBonusRuleRepository.countRiskBonusRule(param);
        List<RiskBonusRuleWrapperDTO> list = new ArrayList<>();
        if (totalCount > 0) {
            List<RiskBonusRule> tempList = riskBonusRuleRepository.listRiskBonusRule(param);

            Map<Long, List<ShopSimple>> shopMap = getShopMap(tempList);
            Map<Long, List<CategorySimple>> categoryMap = getCategoryMap(tempList);

            for (RiskBonusRule riskBonusRule : tempList) {
                RiskBonusRuleWrapperDTO wrapper = RiskBonusRuleMapping.INSTANCE.toWrapperDTO(riskBonusRule);
                wrapper.setCategoryNameList(new ArrayList<>());
                wrapper.setShopNameList(new ArrayList<>());

                if (riskBonusRule.getProjectId() > 0) {
                    // 当前规则包含的业态
                    List<CategorySimple> currentCategories = categoryMap.get(riskBonusRule.getProjectId());
                    if (!CollectionUtils.isEmpty(currentCategories)) {
                        currentCategories = currentCategories.stream()
                                .filter(t -> wrapper.getCategoryList().contains(t.getCode().longValue()))
                                .collect(Collectors.toList());
                        wrapper.setCategoryNameList(currentCategories.stream().map(CategorySimple::getName).collect(Collectors.toList()));
                    }

                    // 当前规则包含的商户
                    List<ShopSimple> currentShops = shopMap.get(riskBonusRule.getProjectId());
                    if (!CollectionUtils.isEmpty(currentShops)) {
                        currentShops = currentShops.stream()
                                .filter(t -> riskBonusRule.getShopList().contains(t.getId()))
                                .collect(Collectors.toList());
                        wrapper.setShopNameList(currentShops.stream().map(ShopSimple::getName).collect(Collectors.toList()));
                    }
                }

                list.add(wrapper);

                //赋值最新项目名称
                setProjectName(list);
            }
        }

        return new Page<>(request.getPageIndex(), request.getPageSize(), totalCount, list);
    }

    /**
     * 赋值最新项目名称
     *
     * @param list
     */
    private void setProjectName(List<RiskBonusRuleWrapperDTO> list) {
        if (crmVersion.equals(BizConstant.CRM_V2)) {
            //2.0私有化暂时不支持项目名称调整
            return;
        }
        List<Long> projectIds = list.stream().map(RiskBonusRuleWrapperDTO::getProjectId).distinct().collect(Collectors.toList());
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

    private Map<Long, List<CategorySimple>> getCategoryMap(List<RiskBonusRule> riskBonusRules) {
        if (CollectionUtils.isEmpty(riskBonusRules)) {
            return new HashMap<>();
        }

        List<Long> projectIds = riskBonusRules.stream()
                .filter(t -> t.getProjectId() > 0)
                .map(t -> t.getProjectId()).distinct().collect(Collectors.toList());

        Map<Long, List<CategorySimple>> map = new HashMap<>();

        List<Callable<Boolean>> tasks = new ArrayList<>();
        for (Long projectId : projectIds) {
            tasks.add(() -> {
                if (map.containsKey(projectId)) {
                    return true;
                }

                List<CategorySimple> categories = categoryDataService.listTopCategories(projectId);
                map.put(projectId, categories);
                return true;
            });
        }

        int poolSize = 10;
        ThreadFactory threadFactory = new ThreadFactoryBuilder().setNamePrefix("get-categories-").build();
        ThreadPoolExecutor executor = new ThreadPoolExecutor(poolSize, poolSize, 0L, TimeUnit.MILLISECONDS, new LinkedBlockingDeque<>(), threadFactory);
        try {
            executor.invokeAll(tasks);
        } catch (InterruptedException e) {
            LOGGER.warn("getCategoryMap ThreadPool invokeAll Error, Msg:{0}", e.getMessage());
        }

        return map;
    }

    private Map<Long, List<ShopSimple>> getShopMap(List<RiskBonusRule> riskBonusRules) {
        if (CollectionUtils.isEmpty(riskBonusRules)) {
            return new HashMap<>();
        }

        List<Long> projectIds = riskBonusRules.stream()
                .filter(t -> t.getProjectId() > 0)
                .map(t -> t.getProjectId()).distinct().collect(Collectors.toList());

        Map<Long, List<ShopSimple>> map = new HashMap<>();

        List<Callable<Boolean>> tasks = new ArrayList<>();
        for (Long projectId : projectIds) {
            tasks.add(() -> {
                if (map.containsKey(projectId)) {
                    return true;
                }

                List<ShopSimple> shops = shopDataService.listShops(projectId);
                map.put(projectId, shops);
                return true;
            });
        }

        int poolSize = 10;
        ThreadFactory threadFactory = new ThreadFactoryBuilder().setNamePrefix("get-shops-").build();
        ThreadPoolExecutor executor = new ThreadPoolExecutor(poolSize, poolSize, 0L, TimeUnit.MILLISECONDS, new LinkedBlockingDeque<>(), threadFactory);
        try {
            executor.invokeAll(tasks);
        } catch (InterruptedException e) {
            LOGGER.warn("getShopMap ThreadPool invokeAll Error, Msg:{0}", e.getMessage());
        }

        return map;
    }

    public RiskBonusRuleWrapperDTO getById(long id) {
        RiskBonusRule riskBonusRule = riskBonusRuleRepository.getById(id);
        if (riskBonusRule == null) {
            return null;
        }

        RiskBonusRuleWrapperDTO wrapper = RiskBonusRuleMapping.INSTANCE.toWrapperDTO(riskBonusRule);
        if (riskBonusRule.getProjectId() > 0) {
            List<ShopSimple> shops = shopDataService.listShops(riskBonusRule.getProjectId());
            List<CategorySimple> categories = categoryDataService.listTopCategories(riskBonusRule.getProjectId());

            // 当前规则包含的业态
            List<CategorySimple> currentCategories = categories.stream()
                    .filter(t -> wrapper.getCategoryList().contains(t.getCode()))
                    .collect(Collectors.toList());
            wrapper.setCategoryNameList(currentCategories.stream().map(CategorySimple::getName).collect(Collectors.toList()));
            // 当前规则包含的商户
            List<ShopSimple> currentShops = shops.stream()
                    .filter(t -> riskBonusRule.getShopList().contains(t.getId()))
                    .collect(Collectors.toList());
            wrapper.setShopNameList(currentShops.stream().map(ShopSimple::getName).collect(Collectors.toList()));

            //赋值最新项目名称//2.0私有化暂时不支持项目名称调整
            if (!crmVersion.equals(BizConstant.CRM_V2)) {
                var project = projectRepository.getById(riskBonusRule.getProjectId());
                wrapper.setProjectName(project.getPjName());
            }
        }

        return wrapper;
    }

    /**
     * 新增异常积分规则
     *
     * @param request
     * @return
     */
    public boolean insertRiskBonusRule(@NotNull RiskBonusRuleInsertRequest request) {
        // 产品说 不做判重
        RiskBonusRule entity = RiskBonusRuleMapping.INSTANCE.toEntity(request);
        if (request.getProjectId() != null && request.getProjectId() > 0L && StringUtils.isBlank(request.getProjectName())) {
            Project project = projectDataService.getById(entity.getProjectId());
            entity.setProjectName(project == null ? StringUtils.EMPTY : project.getPjName());
        }
        return riskBonusRuleRepository.insert(entity);
    }

    /**
     * 更新异常积分规则
     *
     * @param request
     * @return
     */
    public boolean updateRiskBonusRule(@NotNull RiskBonusRuleUpdateRequest request) {
        RiskBonusRule riskBonusRule = riskBonusRuleRepository.getById(request.getId());
        if (riskBonusRule == null) {
            throw new BizException(MpBizCodeEnum.RISK_BONUS_RULE_NOT_EXIST);
        }

        RiskBonusRule updatedEntity = RiskBonusRuleMapping.INSTANCE.toEntityByUpdate(request);
        if (updatedEntity.getProjectId() == null) {
            updatedEntity.setProjectId(0L);
        } else if (updatedEntity.getProjectId() > 0L) {
            Project project = projectDataService.getById(updatedEntity.getProjectId());
            updatedEntity.setProjectName(project == null ? StringUtils.EMPTY : project.getPjName());
        }

        return riskBonusRuleRepository.updateById(updatedEntity);
    }

    public boolean updateBizStatus(long id, BizStatusEnum bizStatusEnum) {
        RiskBonusRule riskBonusRule = riskBonusRuleRepository.getById(id);
        if (riskBonusRule == null) {
            throw new BizException(MpBizCodeEnum.RISK_BONUS_RULE_NOT_EXIST);
        }

        riskBonusRule.setBizStatus(bizStatusEnum.getCode());

        return riskBonusRuleRepository.updateById(riskBonusRule);
    }
}
