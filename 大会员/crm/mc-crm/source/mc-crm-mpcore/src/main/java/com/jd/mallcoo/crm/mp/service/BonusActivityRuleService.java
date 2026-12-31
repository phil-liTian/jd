package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.common.utils.BooleanIntegerMapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BonusActivityJoinTimeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.request.BonusRule.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.BonusActivityRulePageParam;
import com.jd.mallcoo.crm.mp.objmapping.BonusRuleManualMapping;
import com.jd.mallcoo.crm.mp.objmapping.BonusRuleMapping;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.pojo.BonusActivityRule;
import com.jd.mallcoo.crm.pojo.Category;
import com.jd.mallcoo.crm.pojo.MemberCardConfig;
import com.jd.mallcoo.crm.pojo.Shop;
import com.jd.mallcoo.crm.pojo.json.BarShopMallCategory;
import com.jd.mallcoo.crm.pojo.json.ExternalSystem;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 消费积分活动规则service
 *
 * @author gelian
 * @date 2020/9/10 17:22
 */
@Service
public class BonusActivityRuleService {

    @Autowired
    private BonusActivityRuleRepository bonusActivityRuleRepository;

    @Resource
    private MemberCardConfigRepository memberCardConfigRepository;

    @Resource
    private ProjectRepository projectRepository;

    @Autowired
    private CategoryRepository categoryRepository;

    @Autowired
    private ShopRepository shopRepository;


    @Autowired
    private BonusRuleManualMapping bonusRuleManualMapping;

    @Autowired
    private BooleanIntegerMapper booleanIntegerMapper;

    //region 获取消费积分活动规则列表，支持分页

    /**
     * 获取消费积分活动规则列表，支持分页
     *
     * @param request 接口入参
     * @return
     */
    public BizResult<Page<BonusActivityRuleDTO>> getPage(GetBonusActivityRulePageRequest request) {
        BonusActivityRulePageParam param = BonusRuleMapping.INSTANCE.toBonusActivityRulePageParam(request);
        List<BonusActivityRule> bonusActivityRules = bonusActivityRuleRepository.selectPage(param);
        List<BonusActivityRuleDTO> bonusActivityRuleDTOS = handlePageResult(request, bonusActivityRules);
        Long totalCount = bonusActivityRuleRepository.countPage(param);

        Page<BonusActivityRuleDTO> page = new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, bonusActivityRuleDTOS);
        return new BizResult<>(page);
    }

    /**
     * 消费积分活动规则分页结果处理
     *
     * @param request
     * @param bonusActivityRules
     * @return
     */
    private List<BonusActivityRuleDTO> handlePageResult(GetBonusActivityRulePageRequest request, List<BonusActivityRule> bonusActivityRules) {
        //获取项目下的所有可用会员等级
        List<MemberCardConfig> cards = memberCardConfigRepository.selectListByProject(request.getGroupId(), request.getProjectId());

        List<BonusActivityRuleDTO> bonusActivityRuleDTOS = new ArrayList<>();
        bonusActivityRules.forEach(bonusActivityRule -> {
            BonusActivityRuleDTO bonusActivityRuleDTO = bonusRuleManualMapping.toBonusActivityRuleDTO(bonusActivityRule);
            //会员卡
            bonusActivityRuleDTO.setCardBonusRules(getCardBonusRules(bonusActivityRule.getMccIdList(), cards));

            //业态
            bonusActivityRuleDTO.setCategories(BonusRuleMapping.INSTANCE.toBarShopMallCategoryDTOS(bonusActivityRule.getCategoryList()));

            //商户
            bonusActivityRuleDTO.setShops(BonusRuleMapping.INSTANCE.toBarShopMallCategoryDTOS(bonusActivityRule.getShopList()));

            bonusActivityRuleDTOS.add(bonusActivityRuleDTO);
        });

        return bonusActivityRuleDTOS;
    }


    /**
     * 获取消费积分活动规则对应的会员卡信息
     *
     * @param mccIdList 会员卡Id集合
     * @param cards     会员卡集合
     * @return
     */
    public List<MccRuleDTO> getCardBonusRules(List<Long> mccIdList, List<MemberCardConfig> cards) {
        if (mccIdList == null) {
            return null;
        }

        List<MccRuleDTO> cardBonusRules = new ArrayList<>();

        List<MemberCardConfig> nowCards = cards.stream().filter(x -> mccIdList.contains(x.getId())).collect(Collectors.toList());
        nowCards.forEach(card -> {
            MccRuleDTO mccRuleDTO = new MccRuleDTO();
            mccRuleDTO.setCardId(card.getId());
            mccRuleDTO.setTitle(card.getTitle());
            cardBonusRules.add(mccRuleDTO);
        });

        return cardBonusRules;
    }
    //endregion

    /**
     * 禁用/启用 消费积分活动规则
     *
     * @param request
     * @param bizStatusEnum 禁用/启用 状态
     * @return
     */
    public BizResult ChangeRuleBizStatus(ChangeBonusActivityRuleStatusRequest request, BizStatusEnum bizStatusEnum) {
        BonusActivityRule bonusActivityRule = bonusActivityRuleRepository.selectById(request.getId());
        if (bonusActivityRule == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR);
        }

        bonusActivityRule.setId(request.getId());
        bonusActivityRule.setBizStatus(bizStatusEnum.getCode());

        bonusActivityRuleRepository.updateById(bonusActivityRule);

        return new BizResult();
    }

    //region 查看消费积分活动规则

    /**
     * 查看消费积分活动规则
     *
     * @param request
     * @return
     */
    public BizResult<BonusActivityRuleDetailDTO> getRuleDetail(GetActivityRuleDetailRequest request) {

        BonusActivityRule bonusActivityRule = bonusActivityRuleRepository.selectById(request.getId());
        BonusActivityRuleDetailDTO ruleDetailDTO = bonusRuleManualMapping.toBonusActivityRuleDetailDTO(bonusActivityRule);

        //业态
        ruleDetailDTO.setCategories(BonusRuleMapping.INSTANCE.toBarShopMallCategoryDTOS(bonusActivityRule.getCategoryList()));
        //商户
        ruleDetailDTO.setShops(BonusRuleMapping.INSTANCE.toBarShopMallCategoryDTOS(bonusActivityRule.getShopList()));

        return new BizResult<>(ruleDetailDTO);
    }

    //endregion

    /**
     * 消费积分活动规则加载业态和商户。
     *
     * @param request
     * @return
     */
    public BizResult<GetRuleCategoriesShopsDTO> getRuleCategoriesShops(GetActivityRuleCategoriesShopsRequest request) {
        List<Shop> shops = shopRepository.getList(request.getGroupId(), request.getProjectId());
        List<Category> categories = categoryRepository.getMainList(request.getGroupId(), request.getProjectId(), 0L);

        //结果集处理
        GetRuleCategoriesShopsDTO getRuleCategoriesShopsDTO = new GetRuleCategoriesShopsDTO();
        getRuleCategoriesShopsDTO.setCategories(BonusRuleMapping.INSTANCE.toCategorySimples(categories));
        getRuleCategoriesShopsDTO.setShops(new ArrayList<>());

        //商户
        Map<Integer, List<Shop>> groupedShops = shops.stream().collect(Collectors.groupingBy(Shop::getCommercialTypeId));
        groupedShops.keySet().forEach(categoryId -> {
            List<Shop> cShops = shops.stream().filter(x -> x.getCommercialTypeId().equals(categoryId)).collect(Collectors.toList());

            ShopIncludeCategoryDTO shopIncludeCategoryDTO = new ShopIncludeCategoryDTO();
            CategorySimple categorySimple = new CategorySimple();
            categorySimple.setId(categoryId.longValue());
            categorySimple.setName(cShops.get(0).getCommercialTypeName());
            shopIncludeCategoryDTO.setCategory(categorySimple);

            shopIncludeCategoryDTO.setShops(BonusRuleMapping.INSTANCE.toShopSimples(cShops));
            getRuleCategoriesShopsDTO.getShops().add(shopIncludeCategoryDTO);
        });

        return new BizResult<>(getRuleCategoriesShopsDTO);
    }


    //region 编辑消费积分活动规则

    /**
     * 编辑消费积分活动规则
     *
     * @param request 接口入参
     * @return
     */
    public BizResult updateRule(UpdateBonusActivityRuleRequest request) {
        //入参校验
        BizResult checkResult = checkUpdateRequest(request);
        if (checkResult.getBizCode() != BizCodeEnum.SUCCESS.getCode()) {
            return checkResult;
        }

        BonusActivityRule rule = handleRuleEntityByUpdate(request);
        //修改
        if (rule.getId() != null && rule.getId() > 0) {
            BonusActivityRule bonusActivityRule = bonusActivityRuleRepository.selectById(rule.getId());
            if (bonusActivityRule == null) {
                throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "编辑失败，数据不存在");
            }
            bonusActivityRuleRepository.updateInfo(rule);

        } else {   //新增
            bonusActivityRuleRepository.insert(rule);
        }

        return new BizResult();
    }

    /**
     * 拼接要编辑的消费积分活动规则实体
     *
     * @param request
     * @return
     */
    private BonusActivityRule handleRuleEntityByUpdate(UpdateBonusActivityRuleRequest request) {
        BonusActivityRule rule = new BonusActivityRule();
        rule.setId(request.getId());
        rule.setGroupId(request.getGroupId());
        rule.setProjectId(request.getProjectId());
        rule.setBonusPoolId(projectRepository.selectBonusPoolIdByProjectId(request.getProjectId()));
        rule.setRuleName(request.getRuleName());
        rule.setStartTime(request.getStartTime());
        rule.setEndTime(request.getEndTime());
        rule.setJoinTimeType(request.getJoinTime());
        rule.setJoinTimeDetail(request.getJoinTimeDetail());
        Integer isBirthDay = request.getBirthdayType() != null ? 1 : 0;
        rule.setIsBirthday(isBirthDay);
        rule.setBirthdayType(request.getBirthdayType());
        Integer isFilialBirthday = request.getFilialBirthdayType() != null ? 1 : 0;
        rule.setIsFilialBirthday(isFilialBirthday);
        rule.setFilialBirthdayType(request.getFilialBirthdayType());
        rule.setMccIdList(request.getMccIdList());
        List<ExternalSystem> externalSystems = BonusRuleMapping.INSTANCE.toExternalSystems(request.getExternalSystems());
        rule.setExternalSystemList(externalSystems);
        List<BarShopMallCategory> categorys = BonusRuleMapping.INSTANCE.toBarShopMallCategorys(request.getCategories());
        rule.setCategoryList(categorys);
        List<BarShopMallCategory> shops = BonusRuleMapping.INSTANCE.toBarShopMallCategorys(request.getShops());
        rule.setShopList(shops);
        rule.setEnjoyAlone(booleanIntegerMapper.booleanToInteger(request.getEnjoyAlone()));
        rule.setMultiple(request.getMultiple());
        rule.setActivityClearTimeType(request.getActivityClearTimeType());
        rule.setActivityClearTime(request.getActivityClearTime());
        rule.setClearDelayDays(request.getClearDelayDays());

        rule.setIsLimiteNum(booleanIntegerMapper.booleanToInteger(request.getIsLimiteNum()));
        rule.setLimiteType(request.getLimiteType());
        rule.setLimiteNum(request.getLimiteNum());
        rule.setAdditionalGiveBonusMax(request.getAdditionalGiveBonusMax());

        rule.setAllPayType(request.getAllPayType());
        rule.setPayTypeList(request.getPayTypeList());

        return rule;
    }

    /**
     * 修改消费积分活动规则的接口的入参校验
     *
     * @param request
     * @return
     */
    private BizResult checkUpdateRequest(UpdateBonusActivityRuleRequest request) {
        //#region 活动时间
        if(request.getStartTime() == null || request.getEndTime() == null){
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "活动时间不能为空");
        }
        if(request.getStartTime().equals(request.getEndTime()) || request.getStartTime().isAfter(request.getEndTime())){
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "活动结束时间要大于开始时间");
        }
        //#endregion


        //#region 参与时间校验
        if (request.getJoinTime() == BonusActivityJoinTimeEnum.THE_MONTH.getCode()
                || request.getJoinTime() == BonusActivityJoinTimeEnum.WEEKLY.getCode()) {
            if (request.getJoinTimeDetail() == null || request.getJoinTimeDetail().size() == 0) {
                return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "参与时间不能为空");
            }
        }
        //endregion

        //#region 会员等级校验
        if (request.getMccIdList() == null || request.getMccIdList().size() == 0) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "会员等级不能为空");
        }
        //endregion

        //#region 倍率
        if ((request.getCategories() == null || request.getCategories().size() == 0)
                && (request.getShops() == null || request.getShops().size() == 0)
                && (request.getMultiple() == null || request.getMultiple().compareTo(BigDecimal.ZERO) <= 0)) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "至少填写一个倍率规则");
        }
        //endregion

        //#region 参数次数校验
        if (request.getIsLimiteNum() != null && request.getIsLimiteNum()) {
            if (request.getLimiteType() == null || request.getLimiteType() <= 0) {
                return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "请输入参数次数限制的活动时间类型");
            }
            if (request.getLimiteNum() == null || request.getLimiteNum() <= 0) {
                return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "请输入参与次数限制的最多参与次数");
            }
        }
        //endregion

        //#region 支付方式校验
        if(request.getAllPayType()==null || request.getAllPayType()==0)
        {
            //非全选时，必须至少选择一个支付方式
            if(request.getPayTypeList()==null || request.getPayTypeList().size()==0)
            {
                return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "请至少选择一种支付方式");
            }
        }

        //#endregion

        return new BizResult();
    }
    //endregion
}
