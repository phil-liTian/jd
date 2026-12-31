package com.jd.mallcoo.crm.mp.objmapping;

import com.jd.mallcoo.crm.common.utils.BooleanIntegerMapper;
import com.jd.mallcoo.crm.mp.contract.request.BonusRule.GetBonusActivityRulePageRequest;
import com.jd.mallcoo.crm.mp.contract.request.BonusRule.GetBonusRulePageRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.*;
import com.jd.mallcoo.crm.mp.domain.BonusActivityRulePageParam;
import com.jd.mallcoo.crm.mp.domain.BonusRulePageParam;
import com.jd.mallcoo.crm.mp.domain.CategoryLevelSimple;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.pojo.json.BarShopMallCategory;
import com.jd.mallcoo.crm.pojo.json.ExternalSystem;
import com.jd.mallcoo.crm.pojo.json.RuleItem;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Mappings;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * 积分规则相关Mapping
 * @author gelian
 * @date 2020/9/8 10:45
 */
@Mapper(uses = BooleanIntegerMapper.class)
public interface BonusRuleMapping {
    BonusRuleMapping INSTANCE = Mappers.getMapper(BonusRuleMapping.class);

    //region 积分上限规则管理

    List<BonusLimitDTO> toBonusLimitDTOs(List<BonusLimit> entitys);

    BonusLimitDTO toBonusLimitShopDTO(BonusLimitShop bonusLimitShopEntity);

    //endregion

    //region 退货退积分规则管理

    ReturnBonusRuleDTO toReturnBonusRuleDTO(ReturnBonusRule entity);

    //endregion

    //region 消费积分规则

    BonusRulePageParam toBonusRulePageParam(GetBonusRulePageRequest request);

    List<RuleItemDTO> toRuleItemDTOs(List<RuleItem> ruleItems);

    List<ShopSimple> toShopSimples(List<Shop> shops);

    ShopSimple toShopSimple(Shop shop);

    List<CategorySimple> toCategorySimples(List<Category> categories);
    //endregion

    //region 消费活动积分规则

    BonusActivityRulePageParam toBonusActivityRulePageParam(GetBonusActivityRulePageRequest request);

    List<BarShopMallCategory> toBarShopMallCategorys(List<BarShopMallCategoryDTO> barShopMallCategoryDTOS);

    List<BarShopMallCategoryDTO> toBarShopMallCategoryDTOS(List<BarShopMallCategory> barShopMallCategories);

    List<ExternalSystem> toExternalSystems(List<ExternalSystemDTO> externalSystemDTOS);

    List<ExternalSystemDTO> toExternalSystemDTOS(List<ExternalSystem> externalSystems);

    //endregion

    BonusRuleSettingDTO toBonusRuleSettingDTO(BonusRuleSetting bonusRuleSetting);

    List<CategorySimple2> toCategorySimple2List(List<CategoryLevelSimple> selectList);

    @Mappings({
            @Mapping(source = "children", target = "subCategories")
    })
    CategorySimple2 toCategorySimple2(CategoryLevelSimple simple);
}
