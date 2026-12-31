package com.jd.mallcoo.crm.mp.service;

import cn.hutool.core.collection.CollUtil;
import cn.hutool.core.lang.Tuple;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.common.utils.BooleanIntegerMapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BonusRuleLevelEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.request.BonusRule.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.BonusRulePageParam;
import com.jd.mallcoo.crm.mp.domain.CategoryLevelSimple;
import com.jd.mallcoo.crm.mp.objmapping.BonusRuleManualMapping;
import com.jd.mallcoo.crm.mp.objmapping.BonusRuleMapping;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.pojo.BonusRule;
import com.jd.mallcoo.crm.pojo.Category;
import com.jd.mallcoo.crm.pojo.MemberCardConfig;
import com.jd.mallcoo.crm.pojo.Shop;
import com.jd.mallcoo.crm.pojo.json.CategoryDouble;
import com.jd.mallcoo.crm.pojo.json.MccRule;
import com.jd.mallcoo.crm.pojo.json.RuleItem;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.Optional;
import java.util.stream.Collectors;

/**
 * 消费积分规则service
 *
 * @author gelian
 * @date 2020/9/8 16:15
 */
@Service
public class BonusConsumeRuleService {

    @Resource
    private BonusRuleRepository bonusRuleRepository;

    @Resource
    private MemberCardConfigRepository memberCardConfigRepository;

    @Resource
    private CategoryRepository categoryRepository;

    @Resource
    private ShopRepository shopRepository;

    @Resource
    private ProjectRepository projectRepository;

    @Resource
    private BonusRuleManualMapping bonusRuleManualMapping;

    @Resource
    private BooleanIntegerMapper booleanIntegerMapper;

    @Autowired
    private CategoryService categoryService;

    //region 获取消费积分规则列表，支持分页

    /**
     * 获取消费积分规则列表，支持分页
     *
     * @param request 接口入参
     * @return
     */
    public BizResult<Page<BonusRuleDTO>> getPage(GetBonusRulePageRequest request) {
        if (request.getCategoryId() == null && request.getSubCategoryId() != null) {
            Category subCategory = categoryRepository.getById(request.getSubCategoryId());
            if (subCategory != null && subCategory.getBizStatus() == BizStatusEnum.NORMAL.getCode()) {
                Category category = categoryRepository.selectByCode(subCategory.getGroupId(), subCategory.getProjectId(), subCategory.getParentId());
                if (category == null) {
                    throw new BizException(MpBizCodeEnum.CATEGORY_NOT_EXISTS.getCode(), "一级业态不存在");
                }
                request.setCategoryId(category.getId());
            }
        }

        BonusRulePageParam param = BonusRuleMapping.INSTANCE.toBonusRulePageParam(request);
        Tuple tuple = bonusRuleRepository.selectPage(param);
        List<BonusRuleDTO> bonusRuleDTOS = handlePageResult(tuple.get(0));
        Long totalCount = tuple.get(1);

        //结果集拼接
        Page<BonusRuleDTO> page = new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, bonusRuleDTOS);
        return new BizResult<>(page);
    }

    /**
     * 消费积分规则列表分页接口 拼接结果集
     *
     * @param bonusRules
     * @return
     */
    private List<BonusRuleDTO> handlePageResult(List<BonusRule> bonusRules) {
        if (bonusRules.size() == 0) {
            return new ArrayList<>();
        }

        List<Long> categroyIdList = new ArrayList<>();
        List<Long> shopIdList = new ArrayList<>();
        List<Long> cardIdList = new ArrayList<>();

        bonusRules.forEach(x -> {
            //业态id集合
            if (x.getCategoryList() != null) {
                categroyIdList.addAll(x.getCategoryList());
            }
            //商户id集合
            if (x.getShopList() != null) {
                shopIdList.addAll(x.getShopList());
            }
            //会员卡id集合
            if (x.getMccRuleList() != null) {
                List<Long> mccIds = x.getMccRuleList().stream().map(mccRule -> mccRule.getMccId()).distinct().collect(Collectors.toList());
                cardIdList.addAll(mccIds);
            }
        });

        //获取业态信息
        //List<Category> categories = selectCategorieListByIds(categroyIdList);
        List<CategoryLevelSimple> categories = categoryService.getSimpleList(bonusRules.get(0).getGroupId(), bonusRules.get(0).getProjectId());
        //获取商户信息
        List<Shop> shops = selectShopListByIds(shopIdList);
        //获取会员卡配置集合
        List<MemberCardConfig> cardConfigs = selectCardListByIds(cardIdList);

        //拼接结果集
        List<BonusRuleDTO> bonusRuleDTOS = new ArrayList<>();
        for (BonusRule bonusRule : bonusRules) {

            BonusRuleDTO bonusRuleDTO = bonusRuleManualMapping.toBonusRuleDTO(bonusRule);

            //规则层级处理
            handleRuleLevelResult(bonusRuleDTO, bonusRule, shops, categories);

            //会员卡配置处理
            handleMccRuleResult(bonusRuleDTO, bonusRule.getMccRuleList(), cardConfigs);

            //积分规则明细处理
            bonusRuleDTO.setRuleItems(BonusRuleMapping.INSTANCE.toRuleItemDTOs(bonusRule.getRuleItemList()));

            bonusRuleDTOS.add(bonusRuleDTO);
        }

        return bonusRuleDTOS;
    }

    private List<MemberCardConfig> selectCardListByIds(List<Long> cardIds) {
        if (cardIds.size() == 0) {
            return new ArrayList<>();
        }
        return memberCardConfigRepository.selectListByIds(cardIds);
    }

    private List<Shop> selectShopListByIds(List<Long> shopIds) {
        if (shopIds.size() == 0) {
            return new ArrayList<>();
        }
        return shopRepository.getListByIds(shopIds);
    }

    private List<Category> selectCategorieListByIds(List<Long> categroyIds) {
        if (categroyIds.size() == 0) {
            return new ArrayList<>();
        }
        return categoryRepository.getListByIds(categroyIds);
    }

    /**
     * 规则层级结果处理
     *
     * @param bonusRuleDTO
     * @param bonusRule
     */
    private void handleRuleLevelResult(BonusRuleDTO bonusRuleDTO, BonusRule bonusRule
            , List<Shop> shops, List<CategoryLevelSimple> categories) {
        switch (BonusRuleLevelEnum.getEnum(bonusRule.getRuleLevel())) {
            case MALL:
                bonusRuleDTO.setCategories(null);
                bonusRuleDTO.setShops(null);
                break;
            case COMMERICIAL:
                if (CollUtil.isNotEmpty(bonusRule.getCategoryDoubleList())) {
                    List<CategorySimple2> categoryList = new ArrayList<>();
                    for (CategoryDouble category : bonusRule.getCategoryDoubleList()) {
                        CategorySimple2 simple2 = new CategorySimple2();
                        Optional<CategoryLevelSimple> first = categories.stream()
                                .filter(t -> t.getId().equals(category.getCategoryId()))
                                .findFirst();
                        if (first.isEmpty()) {
                            continue;
                        }

                        simple2.setId(category.getCategoryId());
                        simple2.setName(first.get().getName());

                        List<CategorySimple2> subList = new ArrayList<>();
                        if (CollUtil.isNotEmpty(category.getSubCategoryId())) {
                            for (Long subCategoryId : category.getSubCategoryId()) {
                                Optional<CategoryLevelSimple> subFirst = first.get().getChildren().stream()
                                        .filter(t -> t.getId().equals(subCategoryId))
                                        .findFirst();
                                if (subFirst.isEmpty()) {
                                    continue;
                                }
                                CategorySimple2 subSimple2 = new CategorySimple2();
                                subSimple2.setId(subCategoryId);
                                subSimple2.setName(subFirst.get().getName());
                                subSimple2.setAllChildren(false);
                                subSimple2.setSubCategories(new ArrayList<>());
                                subList.add(subSimple2);
                            }
                        }
                        simple2.setAllChildren(CollUtil.isEmpty(subList));
                        simple2.setSubCategories(subList);

                        categoryList.add(simple2);
                    }
                    bonusRuleDTO.setCategories(categoryList);
                } else if (CollUtil.isNotEmpty(bonusRule.getCategoryList())) {
                    List<CategoryLevelSimple> nowCategories = categories.stream()
                            .filter(x -> bonusRule.getCategoryList().contains(x.getId()))
                            .collect(Collectors.toList());
                    List<CategorySimple2> categoryList = new ArrayList<>();
                    for (CategoryLevelSimple category : nowCategories) {
                        CategorySimple2 simple2 = new CategorySimple2();
                        simple2.setId(category.getId());
                        simple2.setName(category.getName());
                        simple2.setAllChildren(false);
                        simple2.setSubCategories(new ArrayList<>());
                        categoryList.add(simple2);
                    }
                    bonusRuleDTO.setCategories(categoryList);
                }
                bonusRuleDTO.setShops(null);
                break;
            case SHOP:
                if (bonusRule.getShopList() != null && bonusRule.getShopList().size() > 0) {
                    List<Shop> nowShops = shops.stream().filter(x -> bonusRule.getShopList().contains(x.getId())).collect(Collectors.toList());
                    bonusRuleDTO.setShops(BonusRuleMapping.INSTANCE.toShopSimples(nowShops));
                }
                break;
        }

    }

    /**
     * 会员卡配置信息赋值
     *
     * @param bonusRuleDTO
     * @param mccRules
     * @param cardConfigs
     */
    private void handleMccRuleResult(BonusRuleDTO bonusRuleDTO, List<MccRule> mccRules, List<MemberCardConfig> cardConfigs) {
        if (mccRules == null || mccRules.size() == 0) {
            return;
        }

        List<Long> mccIds = mccRules.stream().map(mccRule -> mccRule.getMccId()).distinct().collect(Collectors.toList());

        List<MemberCardConfig> itemCardConfigs = cardConfigs.stream().filter(x -> mccIds.contains(x.getId())).collect(Collectors.toList());
        List<MccRuleDTO> mccRuleDTOs = new ArrayList<>();

        itemCardConfigs.forEach(cardConfig -> {
            Optional<BigDecimal> multipleOptionl = mccRules.stream().filter(mccRule -> mccRule.getMccId().equals(cardConfig.getId())).map(mccRule -> mccRule.getMultiple()).findFirst();

            MccRuleDTO mccRuleDTO = new MccRuleDTO();
            mccRuleDTO.setCardId(cardConfig.getId());
            mccRuleDTO.setTitle(cardConfig.getTitle());
            mccRuleDTO.setMultiple(multipleOptionl.get());
            mccRuleDTOs.add(mccRuleDTO);
        });
        bonusRuleDTO.setCardBonusRules(mccRuleDTOs);
    }
    //endregion

    /**
     * 禁用/启用/删除 指定消费积分规则
     *
     * @param request
     * @param bizStatusEnum 禁用/启用/删除 状态
     * @return
     */
    public boolean changeBizStatus(ChangeConsumeRuleStatusRequest request, BizStatusEnum bizStatusEnum) {
        BonusRule bonusRule = bonusRuleRepository.selectById(request.getId());
        if (bonusRule == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR);
        }

        bonusRule.setId(request.getId());
        bonusRule.setBizStatus(bizStatusEnum.getCode());

        return bonusRuleRepository.updateById(bonusRule);
    }

    /**
     * 获取一条指定的消费积分规则明细
     *
     * @param request
     * @return
     */
    public BizResult<BonusRuleDTO> getBonusRule(GetBonusConsumeRuleRequest request) {
        BonusRule bonusRule = bonusRuleRepository.selectById(request.getId());
        if (bonusRule == null) {
            return new BizResult<>(BizCodeEnum.PARAMS_ERROR.getCode(), BizCodeEnum.PARAMS_ERROR.getDesc());
        }
        List<BonusRule> bonusRules = new ArrayList<>();
        bonusRules.add(bonusRule);

        List<BonusRuleDTO> bonusRuleDTOS = handlePageResult(bonusRules);
        return new BizResult<>(bonusRuleDTOS.get(0));
    }

    //region 获取消费积分规则得会员卡列表

    /**
     * 获取消费积分规则得会员卡列表
     *
     * @param request 接口入参
     * @return
     */
    public BizResult<List<MccRuleDTO>> getBonusRuleCardList(GetBonusRuleCardRequest request) {
        List<MccRuleDTO> mccRuleDTOS = new ArrayList<>();

        if (request.getId() != null && request.getId() > 0) {
            BonusRule bonusRule = bonusRuleRepository.selectById(request.getId());
            if (bonusRule == null) {
                return new BizResult<>(BizCodeEnum.PARAMS_ERROR.getCode(), "参数错误，数据不存在");
            }

            mccRuleDTOS = getCardList(request.getId(), request.getGroupId(), request.getProjectId(), bonusRule.getRuleLevel());
        } else {
            //新增未选择任何层级时，会员卡列表为空。调用场景：新增规则初始化时/新增规则变更层级时
            if (request.getRuleLevel() != null) {
                mccRuleDTOS = getCardList(null, request.getGroupId(), request.getProjectId(), request.getRuleLevel());
            }
        }

        return new BizResult<>(mccRuleDTOS);
    }

    /**
     * 根据规则层级获取可选的会员卡。
     * 获取总的，保留自己，排除异已
     *
     * @param id        消费积分规则Id
     * @param groupId   集团Id
     * @param projectId 项目Id
     * @param ruleLevel 规则层级
     * @return
     */
    private List<MccRuleDTO> getCardList(Long id, Long groupId, Long projectId, Integer ruleLevel) {
        List<MemberCardConfig> allList = memberCardConfigRepository.selectListByProject(groupId, projectId);

        //商场层时，对已配置过的卡进行排除
        if (ruleLevel == BonusRuleLevelEnum.MALL.getCode()) {
            //同层级已经配置过的卡
            List<BonusRule> settedtemp = bonusRuleRepository.selectListByProjectAndRuleLevel(groupId, projectId, ruleLevel);
            List<Long> settedList = new ArrayList<>();
            settedtemp.forEach(x -> {
                if (x.getMccRuleList() != null && x.getMccRuleList().size() > 0) {
                    settedList.addAll(x.getMccRuleList().stream().map(mccRule -> mccRule.getMccId()).distinct().collect(Collectors.toList()));
                }
            });
            List<Long> distSettedList = settedList.stream().distinct().collect(Collectors.toList());

            //自身选择的会员卡
            List<Long> myList = new ArrayList<>();
            if (id != null) {
                BonusRule rule = bonusRuleRepository.selectById(id);
                if (rule != null && rule.getMccRuleList() != null && rule.getMccRuleList().size() > 0) {
                    myList = rule.getMccRuleList().stream().map(x -> x.getMccId()).collect(Collectors.toList());
                }
            }

            //排除同层级已经配置过的卡，不排除自身选择的会员卡
            List<Long> finalMyList = myList;
            distSettedList.removeIf(x -> finalMyList.contains(x));
            List<Long> finalDistSettedList = distSettedList;
            allList.removeIf(x -> finalDistSettedList.contains(x.getId()));
        }

        //结果集拼接
        List<MccRuleDTO> mccRuleDTOS = new ArrayList<>();
        allList.forEach(x -> {
            MccRuleDTO mccRuleDTO = new MccRuleDTO();
            mccRuleDTO.setCardId(x.getId());
            mccRuleDTO.setTitle(x.getTitle());
            mccRuleDTOS.add(mccRuleDTO);
        });

        return mccRuleDTOS;
    }
    //endregion

    /**
     * 动态生成积分规则的业态列表
     *
     * @param request 接口入参
     * @return
     */
    public BizResult<List<CategorySimple2>> getBonusRuleCategoryList(GetBonusRuleCategoryRequest request) {
        /**
         * 新增时，选中业态层级后；/变更所选会员卡时；
         * 编辑业态层级规则时，初始化进入时/变更所选会员卡时；
         */

        if (request.getSelCardIds() == null || request.getSelCardIds().size() == 0) {
            //没有选中会员卡类型时
            return new BizResult<>();
        }

        //获取总的商场业态
        List<CategoryLevelSimple> simpleList = categoryService.getSimpleList(request.getGroupId(), request.getProjectId());
        //List<Category> allList = categoryRepository.getMainList(request.getGroupId(), request.getProjectId(), 0L);

        //业态层级已经配置过的业态（不包含自身选择的业态）
        List<BonusRule> settedtemp = bonusRuleRepository.selectListByCardIds(request.getGroupId(), request.getProjectId(), request.getSelCardIds());
        List<BonusRule> needBonusRules = settedtemp.stream()
                .filter(x -> (CollUtil.isNotEmpty(x.getCategoryList()) || CollUtil.isNotEmpty(x.getCategoryDoubleList()))
                        && (request.getId() == null || !x.getId().equals(request.getId())))
                .collect(Collectors.toList());
        List<Long> settedList = new ArrayList<>();
        needBonusRules.forEach(x -> {
            settedList.addAll(x.getCategoryList());
        });
        List<Long> distSettedList = settedList.stream().distinct().collect(Collectors.toList());

        List<CategorySimple2> result = new ArrayList<>();
        for (CategoryLevelSimple category : simpleList) {
            boolean disable = distSettedList.contains(category.getId()) ||
                    needBonusRules.stream().anyMatch(t -> t.getCategoryDoubleList().stream().anyMatch(p -> p.getCategoryId().equals(category.getId()) && CollUtil.isEmpty(p.getSubCategoryId())));
            if (disable) {
                continue;
            }

            CategorySimple2 categorySimple = new CategorySimple2();
            categorySimple.setId(category.getId());
            categorySimple.setName(category.getName());
            categorySimple.setAllChildren(true);

            List<CategorySimple2> subCategorySimpleList = new ArrayList<>();
            List<CategoryLevelSimple> subCategories = category.getChildren();
            for (CategoryLevelSimple subCategory : subCategories) {
                boolean subDisable = needBonusRules.stream().anyMatch(t -> t.getCategoryDoubleList().stream().anyMatch(p -> p.getCategoryId().equals(category.getId())
                        && CollUtil.isNotEmpty(p.getSubCategoryId())
                        && p.getSubCategoryId().contains(subCategory.getId())));
                if (subDisable) {
                    categorySimple.setAllChildren(false);
                    continue;
                }

                CategorySimple2 subCategorySimple = new CategorySimple2();
                subCategorySimple.setId(subCategory.getId());
                subCategorySimple.setName(subCategory.getName());
                subCategorySimple.setSubCategories(null);
                subCategorySimpleList.add(subCategorySimple);
            }
            if (CollUtil.isEmpty(subCategorySimpleList)) {
                continue;
            }

            categorySimple.setSubCategories(subCategorySimpleList);
            result.add(categorySimple);
        }

        return new BizResult<>(result);
    }

    /**
     * 动态生成积分规则的商户列表
     *
     * @param request 接口入参
     * @return
     */
    public BizResult<List<ShopCommercialSimple>> getBonusRuleShopList(GetBonusRuleShopRequest request) {
        List<Shop> list = new ArrayList<>();
        if (request.getSelCardIds() != null && request.getSelCardIds().size() > 0) {
            list = shopRepository.getList(request.getGroupId(), request.getProjectId());

            //排除已配置规则的商户，不排除自身选择的商户（会员卡与商户对）
            List<BonusRule> allSetted = bonusRuleRepository.selectListByCardIds(request.getGroupId(), request.getProjectId(), request.getSelCardIds());
            List<BonusRule> setted = allSetted.stream().filter(x -> request.getId() != null ? !x.getId().equals(request.getId()) : true).collect(Collectors.toList());

            List<Shop> finalList = list;
            setted.forEach(x -> {
                if (x.getShopList() != null && x.getShopList().size() > 0) {
                    finalList.removeIf(s -> x.getShopList().contains(s.getId()));
                }
            });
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

    //region 新增/修改 消费积分规则

    /**
     * 新增/修改 消费积分规则
     *
     * @param request 接口入参
     * @return
     */
    public boolean createOrUpdateBonusRule(UpdateBonusConsumeRuleRequest request) {

        //会员卡配置实体转换
        List<MccRule> mccRules = getMccRules(request.getCardBonusRules());

        //积分明细规则实体转换
        List<RuleItem> ruleItems = getRuleItems(request.getRuleItems());

        //新增
        if (request.getId() == null || request.getId() < 0) {
            return insert(request, mccRules, ruleItems);
        }
        //编辑
        else {
            return update(request, mccRules, ruleItems);
        }
    }

    /**
     * 会员卡配置实体转换
     *
     * @param cardBonusRuleDTOS
     * @return
     */
    private List<MccRule> getMccRules(List<CardBonusRuleDTO> cardBonusRuleDTOS) {
        List<MccRule> mccRules = new ArrayList<>();
        cardBonusRuleDTOS.forEach(x -> {
            MccRule mccRule = new MccRule();
            mccRule.setMccId(x.getCardId());
            mccRule.setMultiple(x.getMultiple());
            mccRules.add(mccRule);
        });
        return mccRules;
    }

    /**
     * 积分明细规则实体转换
     *
     * @param ruleItemDTOs
     * @return
     */
    private List<RuleItem> getRuleItems(List<RuleItemDTO> ruleItemDTOs) {
        List<RuleItem> ruleItems = new ArrayList<>();
        ruleItemDTOs.forEach(x -> {
            RuleItem ruleItem = new RuleItem();
            ruleItem.setId(x.getId());
            ruleItem.setBeginTotalAmount(x.getBeginTotalAmount());
            ruleItem.setEndTotalAmount(x.getEndTotalAmount());
            ruleItem.setBonus(x.getBonus());
            ruleItem.setUnit(x.getUnit());
            ruleItems.add(ruleItem);
        });
        return ruleItems;
    }

    /**
     * 新增消费积分规则
     *
     * @param request
     * @param mccRules
     * @param ruleItems
     * @return
     */
    private boolean insert(UpdateBonusConsumeRuleRequest request, List<MccRule> mccRules, List<RuleItem> ruleItems) {
        BonusRule bonusRule = new BonusRule();
        bonusRule.setGroupId(request.getGroupId());
        bonusRule.setBonusPoolId(projectRepository.selectBonusPoolIdByProjectId(request.getProjectId()));
        bonusRule.setProjectId(request.getProjectId());
        bonusRule.setRuleName(request.getRuleName());
        bonusRule.setRuleLevel(request.getRuleLevel());
        bonusRule.setEffectiveTime(request.getEffectiveTime());
        bonusRule.setIsSimpleRuleMode(booleanIntegerMapper.booleanToInteger(request.getIsSimpleRuleMode()));
        bonusRule.setComputingMode(request.getComputingMode());
        bonusRule.setMbrDesc(request.getDesc());
        bonusRule.setMccRuleList(mccRules);
        bonusRule.setCategoryList(request.getCategoryIds() != null ? request.getCategoryIds() : new ArrayList<>());
        bonusRule.setCategoryDoubleList(CollUtil.isEmpty(request.getCategoryDoubles()) ? new ArrayList<>() : request.getCategoryDoubles());
        bonusRule.setShopList(request.getShopIds() != null ? request.getShopIds() : new ArrayList<>());
        bonusRule.setRuleItemList(ruleItems);

        return bonusRuleRepository.insert(bonusRule);
    }

    /**
     * 编辑指定消费积分规则
     *
     * @param request
     * @param mccRules
     * @param ruleItems
     * @return
     */
    private boolean update(UpdateBonusConsumeRuleRequest request, List<MccRule> mccRules, List<RuleItem> ruleItems) {
        BonusRule bonusRule = bonusRuleRepository.selectById(request.getId());

        bonusRule.setId(request.getId());
        bonusRule.setRuleName(request.getRuleName());
        bonusRule.setEffectiveTime(request.getEffectiveTime());
        bonusRule.setIsSimpleRuleMode(booleanIntegerMapper.booleanToInteger(request.getIsSimpleRuleMode()));
        bonusRule.setComputingMode(request.getComputingMode());
        bonusRule.setMccRuleList(mccRules);
        bonusRule.setCategoryList(new ArrayList<>()); // 该功能上线后，保存时将老的业态选择数据清空
        bonusRule.setCategoryDoubleList(request.getCategoryDoubles());
        bonusRule.setShopList(request.getShopIds());
        bonusRule.setRuleItemList(ruleItems);

        return (bonusRuleRepository.updateInfo(bonusRule) == 1);

    }
    //endregion
}
