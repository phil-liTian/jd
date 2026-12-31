package com.jd.mallcoo.crm.mp.service;

import cn.hutool.core.collection.CollUtil;
import cn.hutool.core.collection.ListUtil;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.client.BonusStatementClient;
import com.jd.mallcoo.crm.mp.client.model.bonusStatementClient.*;
import com.jd.mallcoo.crm.mp.contract.request.bonusstatement.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.ShopCommercialSimple;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.contract.response.dto.bonusstatement.BonusStatementDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.bonusstatement.GlobalConfigDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.bonusstatement.StatementUnitDTO;
import com.jd.mallcoo.crm.mp.objmapping.BonusRuleMapping;
import com.jd.mallcoo.crm.mp.objmapping.BonusStatementMapping;
import com.jd.mallcoo.crm.mp.repository.ProjectRepository;
import com.jd.mallcoo.crm.mp.repository.ShopRepository;
import com.jd.mallcoo.crm.pojo.Project;
import com.jd.mallcoo.crm.pojo.Shop;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.Optional;
import java.util.stream.Collectors;

/**
 * @author zhongjianxian
 * @date 2023-03-13
 */
@Service
public class BonusStatementService {
    private static final Logger logger = LoggerFactory.getLogger(BonusStatementService.class);

    @Resource
    private BonusStatementClient bonusStatementClient;

    @Resource
    private ShopRepository shopRepository;

    @Resource
    private ProjectRepository projectRepository;

    /**
     * 允许有积分结算功能的集团Id集合
     */
    @Value("${bonus-statement.group-ids:}")
    private List<Long> groupIds;

    /**
     * 获取结算单元列表
     *
     * @param request
     * @return
     */
    public BizResult<Page<StatementUnitDTO>> getStatementUnitList(StatementUnitPageRequest request) {
        GetStatementUnitListRequest _request = BonusStatementMapping.INSTANCE.toGetStatementUnitListRequest(request);
        if (request.getProjectId() != null && request.getProjectId() > 0L) {
            _request.setProjectIds(ListUtil.of(request.getProjectId()));
        } else if (request.getBonusPoolId() != null && request.getBonusPoolId() > 0L) {
            List<Long> projectIds = projectRepository.selectIdsByBusinessPoolId(request.getBonusPoolId());
            _request.setProjectIds(projectIds);
        }

        ResultVO<BizResult<com.jd.mallcoo.crm.mp.client.model.bonusStatementClient.Page<StatementUnitDto>>> getStatementUnitListResult = bonusStatementClient.getStatementUnitList(_request);
        if (getStatementUnitListResult.code != 1) {
            throw new BizException(getStatementUnitListResult.code, getStatementUnitListResult.msg);
        }
        if (getStatementUnitListResult.data.bizCode != 1) {
            throw new BizException(getStatementUnitListResult.data.bizCode, getStatementUnitListResult.data.msg);
        }
        var totalCount = getStatementUnitListResult.data.getData().getTotalCount();
        var data = getStatementUnitListResult.data.getData().getData();

        if (CollUtil.isEmpty(data)) {
            Page<StatementUnitDTO> page = new Page<>(request.getPageIndex(), request.getPageSize(), 0, null);
            return new BizResult<>(page);
        }

        List<Project> projects = projectRepository.queryListByGroupId(request.getGroupId());
        List<StatementUnitDTO> list = BonusStatementMapping.INSTANCE.toStatementUnitDTOList(data);
        list.forEach(item -> {
            Optional<Project> projectOpt = projects.stream().filter(p -> p.getId().equals(item.getProjectId())).findFirst();
            projectOpt.ifPresent(project -> item.setProjectName(project.getPjName()));
        });
        Page<StatementUnitDTO> page = new Page<>(request.getPageIndex(), request.getPageSize(), totalCount, list);
        return new BizResult<>(page);
    }

    /**
     * 获取结算单元列表
     *
     * @param request
     * @return
     */
    public BizResult<StatementUnitDTO> getStatementUnit(StatementUnitGetRequest request) {
        GetStatementUnitRequest _request = BonusStatementMapping.INSTANCE.toGetStatementUnitRequest(request);
        ResultVO<BizResult<StatementUnitDto>> getStatementUnitResult = bonusStatementClient.getStatementUnit(_request);
        if (getStatementUnitResult.code != 1) {
            throw new BizException(getStatementUnitResult.code, getStatementUnitResult.msg);
        }
        if (getStatementUnitResult.data.bizCode != 1) {
            throw new BizException(getStatementUnitResult.data.bizCode, getStatementUnitResult.data.msg);
        }

        var data = BonusStatementMapping.INSTANCE.toStatementUnitDTO(getStatementUnitResult.data.getData());

        return new BizResult<>(data);
    }

    /**
     * 保存结算单元列表
     *
     * @param request
     * @return
     */
    public BizResult<?> saveStatementUnit(StatementUnitSaveRequest request) {
        SaveStatementUnitRequest _request = BonusStatementMapping.INSTANCE.toSaveStatementUnitRequest(request);
        _request.setUpdateId(AuthContextUtil.getCurrentUser().getId());
        _request.setUpdater(AuthContextUtil.getCurrentUser().getName());
        ResultVO<BizResult> saveStatementUnitResult = bonusStatementClient.saveStatementUnit(_request);
        if (saveStatementUnitResult.code != 1) {
            throw new BizException(saveStatementUnitResult.code, saveStatementUnitResult.msg);
        }
        if (saveStatementUnitResult.data.bizCode != 1) {
            throw new BizException(saveStatementUnitResult.data.bizCode, saveStatementUnitResult.data.msg);
        }

        return new BizResult();
    }

    /**
     * 删除结算单元列表
     *
     * @param request
     * @return
     */
    public BizResult<?> delStatementUnit(StatementUnitDelRequest request) {
        DelStatementUnitRequest _request = BonusStatementMapping.INSTANCE.toDelStatementUnitRequest(request);
        _request.setUpdateId(AuthContextUtil.getCurrentUser().getId());
        _request.setUpdater(AuthContextUtil.getCurrentUser().getName());
        ResultVO<BizResult<Boolean>> delStatementUnitResult = bonusStatementClient.delStatementUnit(_request);
        if (delStatementUnitResult.code != 1) {
            throw new BizException(delStatementUnitResult.code, delStatementUnitResult.msg);
        }
        if (delStatementUnitResult.data.bizCode != 1) {
            throw new BizException(delStatementUnitResult.data.bizCode, delStatementUnitResult.data.msg);
        }

        return new BizResult();
    }

    /**
     * 保存结算单位分摊比例配置
     *
     * @param request
     * @return
     */
    public BizResult<?> saveStatementUnitRateConfig(StatementUnitRateConfigSaveRequest request) {
        SaveStatementUnitRateConfigRequest _request = BonusStatementMapping.INSTANCE.toSaveStatementUnitRateConfigRequest(request);
        _request.setUpdateId(AuthContextUtil.getCurrentUser().getId());
        _request.setUpdater(AuthContextUtil.getCurrentUser().getName());
        ResultVO<BizResult> saveStatementUnitRateConfigResult = bonusStatementClient.saveStatementUnitRateConfig(_request);
        if (saveStatementUnitRateConfigResult.code != 1) {
            throw new BizException(saveStatementUnitRateConfigResult.code, saveStatementUnitRateConfigResult.msg);
        }
        if (saveStatementUnitRateConfigResult.data.bizCode != 1) {
            throw new BizException(saveStatementUnitRateConfigResult.data.bizCode, saveStatementUnitRateConfigResult.data.msg);
        }

        return new BizResult();
    }

    /**
     * 积分结算单重新计算
     *
     * @param request
     * @return
     */
    public BizResult<Page<BonusStatementDTO>> reCalculteBonusStatement(BonusStatementReCalculteRequest request) {
        ReCalculteBonusStatementRequest _request = BonusStatementMapping.INSTANCE.toReCalculteBonusStatementRequest(request);
        _request.setUpdateId(AuthContextUtil.getCurrentUser().getId());
        _request.setUpdater(AuthContextUtil.getCurrentUser().getName());
        var saveStatementUnitRateConfigResult = bonusStatementClient.reCalculteBonusStatement(_request);
        if (saveStatementUnitRateConfigResult.code != 1) {
            throw new BizException(saveStatementUnitRateConfigResult.code, saveStatementUnitRateConfigResult.msg);
        }
        if (saveStatementUnitRateConfigResult.data.bizCode != 1) {
            throw new BizException(saveStatementUnitRateConfigResult.data.bizCode, saveStatementUnitRateConfigResult.data.msg);
        }

        return new BizResult<>();
    }

    /**
     * 获取积分结算单列表
     *
     * @param request
     * @return
     */
    public BizResult<Page<BonusStatementDTO>> getBonusStatementList(BonusStatementListGetRequest request) {
        GetBonusStatementListRequest _request = BonusStatementMapping.INSTANCE.toGetBonusStatementListRequest(request);
        var saveStatementUnitRateConfigResult = bonusStatementClient.getBonusStatementList(_request);
        if (saveStatementUnitRateConfigResult.code != 1) {
            throw new BizException(saveStatementUnitRateConfigResult.code, saveStatementUnitRateConfigResult.msg);
        }
        if (saveStatementUnitRateConfigResult.data.bizCode != 1) {
            throw new BizException(saveStatementUnitRateConfigResult.data.bizCode, saveStatementUnitRateConfigResult.data.msg);
        }
        var totalCount = saveStatementUnitRateConfigResult.data.getData().getTotalCount();
        var data = saveStatementUnitRateConfigResult.data.getData().getData();

        if (CollUtil.isEmpty(data)) {
            Page<BonusStatementDTO> page = new Page<>(request.getPageIndex(), request.getPageSize(), 0, null);
            return new BizResult<>(page);
        }

        List<BonusStatementDTO> list = BonusStatementMapping.INSTANCE.toBonusStatementDtoList(data);
        Page<BonusStatementDTO> page = new Page<>(request.getPageIndex(), request.getPageSize(), totalCount, list);
        return new BizResult<>(page);
    }

    /**
     * 导出积分结算单列表
     *
     * @param request
     * @return
     */
    public BizResult<?> exportExcelsBonusStatement(BonusStatementexportExcelsRequest request) {
        ExportExcelsBonusStatementRequest _request = BonusStatementMapping.INSTANCE.toExportExcelsBonusStatementRequest(request);
        _request.setUpdateId(AuthContextUtil.getCurrentUser().getId());
        _request.setUpdater(AuthContextUtil.getCurrentUser().getName());
        var saveStatementUnitRateConfigResult = bonusStatementClient.exportExcelsBonusStatement(_request);
        if (saveStatementUnitRateConfigResult.code != 1) {
            throw new BizException(saveStatementUnitRateConfigResult.code, saveStatementUnitRateConfigResult.msg);
        }
        if (saveStatementUnitRateConfigResult.data.bizCode != 1) {
            throw new BizException(saveStatementUnitRateConfigResult.data.bizCode, saveStatementUnitRateConfigResult.data.msg);
        }
        return new BizResult<>();
    }

    /**
     * 全局配置保存
     *
     * @param request
     * @return
     */
    public BizResult<?> saveGlobalConfig(GlobalConfigSaveRequest request) {
        SaveGlobalConfigRequest _request = BonusStatementMapping.INSTANCE.toSaveGlobalConfigRequest(request);
        _request.setUpdateId(AuthContextUtil.getCurrentUser().getId());
        _request.setUpdater(AuthContextUtil.getCurrentUser().getName());
        ResultVO<BizResult> saveStatementUnitRateConfigResult = bonusStatementClient.saveGlobalConfig(_request);
        if (saveStatementUnitRateConfigResult.code != 1) {
            throw new BizException(saveStatementUnitRateConfigResult.code, saveStatementUnitRateConfigResult.msg);
        }
        if (saveStatementUnitRateConfigResult.data.bizCode != 1) {
            throw new BizException(saveStatementUnitRateConfigResult.data.bizCode, saveStatementUnitRateConfigResult.data.msg);
        }

        return new BizResult();
    }

    /**
     * 获取全局配置
     *
     * @param request
     * @return
     */
    public BizResult<GlobalConfigDTO> getGlobalConfig(GlobalConfigGetRequest request) {
        GetGlobalConfigRequest _request = BonusStatementMapping.INSTANCE.toGetGlobalConfigRequest(request);
        ResultVO<BizResult<GlobalConfigDto>> getGlobalConfigResult = bonusStatementClient.getGlobalConfig(_request);
        if (getGlobalConfigResult.code != 1) {
            throw new BizException(getGlobalConfigResult.code, getGlobalConfigResult.msg);
        }
        if (getGlobalConfigResult.data.bizCode != 1) {
            throw new BizException(getGlobalConfigResult.data.bizCode, getGlobalConfigResult.data.msg);
        }

        var data = getGlobalConfigResult.data.getData();

        return new BizResult(BonusStatementMapping.INSTANCE.toGlobalConfigDTO(data));
    }

    public BizResult<List<ShopCommercialSimple>> getShopList(GetShopListRequest request) {
        List<Shop> list = shopRepository.getList(request.getProjectId());
        if (CollUtil.isEmpty(list)) {
            return new BizResult<>();
        }

        list = list.stream().filter(t -> t.getBizStatus() == BizStatusEnum.NORMAL.getCode()).collect(Collectors.toList());

        GetOldShopListRequest _request = new GetOldShopListRequest();
        _request.setProjectId(request.getProjectId());
        _request.setUnitId(request.getUnitId());
        ResultVO<BizResult<List<Long>>> getOldShopListResult = bonusStatementClient.getOldShopList(_request);
        if (getOldShopListResult.code != 1) {
            throw new BizException(getOldShopListResult.code, getOldShopListResult.msg);
        }
        if (getOldShopListResult.data.bizCode != 1) {
            throw new BizException(getOldShopListResult.data.bizCode, getOldShopListResult.data.msg);
        }
        var data = getOldShopListResult.data.getData();

        if (CollUtil.isNotEmpty(data)) {
            for (Long shopId : data) {
                list.removeIf(s -> s.getId().equals(shopId));
            }
        }

        if (CollUtil.isEmpty(list)) {
            return new BizResult<>();
        }

        Map<Integer, List<Shop>> query = list.stream().collect(Collectors.groupingBy(Shop::getCommercialTypeId));

        List<ShopCommercialSimple> shopCommercialSimples = new ArrayList<>();
        query.entrySet().forEach(x -> {
            ShopCommercialSimple shopCommercialSimple = new ShopCommercialSimple();
            shopCommercialSimple.setCategoryId(x.getValue().get(0).getCommercialTypeId());
            shopCommercialSimple.setCategoryName(x.getValue().get(0).getCommercialTypeName());
            shopCommercialSimple.setShops(BonusRuleMapping.INSTANCE.toShopSimples(x.getValue()));
            shopCommercialSimples.add(shopCommercialSimple);
        });

        return new BizResult<>(shopCommercialSimples);
    }

    /**
     * 当前集团是否可以使用积分结算功能
     *
     * @param groupId 集团Id
     * @return
     */
    public BizResult<Boolean> isUsable(Long groupId) {
        if (groupId == null) {
            return new BizResult<>(false);
        }

        boolean usable = CollUtil.isNotEmpty(groupIds) && groupIds.contains(groupId);
        return new BizResult<>(usable);
    }
}
