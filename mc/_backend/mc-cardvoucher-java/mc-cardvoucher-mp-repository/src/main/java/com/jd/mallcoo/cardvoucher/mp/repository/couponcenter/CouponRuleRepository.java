package com.jd.mallcoo.cardvoucher.mp.repository.couponcenter;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.common.utils.BaseNumberUtil;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponRule;
import com.jd.mallcoo.cardvoucher.enums.Basic.BlevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CreateLevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.LevelType;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.mp.repository.mapper.CouponRuleMapper;
import com.jd.mallcoo.cardvoucher.repository.mongo.CouponCenterBaseRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券中心 - 券模板配置映射表仓储
 * 对应 C#: CouponRuleRepositoryAsync (Mc.CardVoucher.MP.Repository.CouponCenter)
 */
@Repository
public class CouponRuleRepository extends CouponCenterBaseRepository<CouponRule, Long> {

    @Autowired
    private CouponRuleMapper couponRuleMapper;


    /**
     * 券模板 编号/名称 自动补全
     *
     * @param mallId       商场ID
     * @param ruleNo       券模板编号
     * @param name         券模板名称
     * @param platformType 券渠道类别
     * @param groupId      集团ID
     * @param blevelType   所属方类别
     * @param shopId       商户ID查询（商户券）
     * @return 券模板列表
     */
    public List<CouponRule> autoCompleteSuggest(long mallId, String ruleNo, String name,
                                                int platformType, long groupId, int blevelType, long shopId) {
        QueryWrapper<CouponRule> qw = new QueryWrapper<>();

        if (BaseNumberUtil.gtZero(mallId)) {
            qw.eq("MallID", mallId);
        } else {
            qw.eq("GroupID", groupId);
        }

        if (BaseNumberUtil.gtZero(shopId)) {
            qw.eq("ShopID", shopId);
        }

        if (ruleNo != null && !ruleNo.isEmpty()) {
            qw.like("RuleNo", ruleNo);
        }

        if (name != null && !name.isEmpty()) {
            qw.like("Name", name);
        }

        if (BaseNumberUtil.gtZero(platformType)) {
            qw.eq("PlatformType", platformType);
        }

        addBlevelTypeCriteria(qw, blevelType);

        qw.select("_id", "RuleNo", "Name");
        qw.last("LIMIT 10");

        return getList(qw);
    }

    /**
     * 添加所属方类别查询条件
     */
    private void addBlevelTypeCriteria(QueryWrapper<CouponRule> qw, int blevelType) {
        if (blevelType <= 0) {
            return;
        }
        BlevelType blevelTypeEnum = CommonEnum.getEnum(blevelType, BlevelType.class);
        switch (blevelTypeEnum) {
            case Group:
                qw.eq("LevelType", LevelType.Group.getCode()).eq("CreateLevelType", CreateLevelType.OneSelf.getCode());
                break;
            case Mall:
                qw.eq("LevelType", LevelType.Mall.getCode()).eq("CreateLevelType", CreateLevelType.OneSelf.getCode());
                break;
            case GroupToMall:
                qw.eq("LevelType", LevelType.Group.getCode()).eq("CreateLevelType", CreateLevelType.Distribution.getCode());
                break;
            case Mall_GroupToMall_ShopToMall:
                qw.and(w -> w.eq("LevelType", LevelType.Mall.getCode())
                        .or(nested -> nested.eq("LevelType", LevelType.Group.getCode())
                                .eq("CreateLevelType", CreateLevelType.Distribution.getCode())));
                break;
            case Shop:
                qw.eq("LevelType", LevelType.Shop.getCode()).eq("CreateLevelType", CreateLevelType.OneSelf.getCode());
                break;
            case Mall_GroupToMall_Shop:
                qw.and(w -> w.eq("LevelType", LevelType.Mall.getCode())
                        .or(nested -> nested.eq("LevelType", LevelType.Shop.getCode()))
                        .or(nested2 -> nested2.eq("LevelType", LevelType.Group.getCode())
                                .eq("CreateLevelType", CreateLevelType.Distribution.getCode())));
                break;
        }
    }

    /**
     * 新增一条数据
     *
     * @param entity 券模板实体
     */
    public void add(CouponRule entity) {
        insert(entity);
    }

    /**
     * 修改指定数据的冗余字段值
     *
     * @param platformId 渠道券模板ID
     * @param name       券模板名
     */
    public void updateRedundance(long platformId, String name) {
        UpdateWrapper<CouponRule> uw = new UpdateWrapper<>();
        uw.eq("PlatformID", platformId).eq("PlatformType", 1)
                .set("Name", name);
        updateOne(uw);
    }
}
