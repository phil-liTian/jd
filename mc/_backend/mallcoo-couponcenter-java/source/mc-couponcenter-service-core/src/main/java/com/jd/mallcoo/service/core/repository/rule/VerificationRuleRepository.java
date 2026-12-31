package com.jd.mallcoo.service.core.repository.rule;

import com.jd.mallcoo.pojo.entity.JoinMall;
import com.jd.mallcoo.pojo.entity.JoinShop;
import com.jd.mallcoo.pojo.rule.VerificationRule;
import com.jd.mallcoo.service.core.repository.base.CouponBaseRepository;
import com.jd.mallcoo.service.core.repository.base.CouponCenterBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.stream.Collectors;

/**
 * 核销规则表 仓储
 */
@Repository
public class VerificationRuleRepository extends CouponCenterBaseRepository<VerificationRule, Long> {

    /**
     * 根据版本ID集合和商户ID，获取包含此商户的一批版本
     *
     * @param versionIDs 版本ID集合
     * @param shopID     核销商户ID
     * @return
     */
    public List<VerificationRule> getListByVersionIDsAndShopID(List<Long> versionIDs, long shopID) {
        Query query = new Query(Criteria.where("_id").in(versionIDs));
        if (shopID > 0) {
            query.addCriteria(Criteria.where("JoinShopList.ID").is(shopID));
        }
        return super.getList(query);
    }

    /**
     * 根据版本ID集合获取对应的核销商户信息
     *
     * @param versionIDs 版本ID集合
     * @return
     */
    public List<VerificationRule> getListByVersionIDs(List<Long> versionIDs) {
        return super.getList(new Query(Criteria.where("_id").in(versionIDs)));
    }

    /**
     * 根据版本ID获取对应的核销商户信息
     *
     * @param versionID 版本ID
     * @return
     */
    public VerificationRule getByVerisionID(long versionID) {
        return super.get(new Query(Criteria.where("_id").is(versionID)));
    }

    /**
     * 保存券模板中推送的核销商户信息
     *
     * @param vr           核销规则实体
     * @param isApplyToAll 是否全部变更（true：全部变更，false：以后新发出去的券变更）
     * @return
     */
    public VerificationRule saveRule(VerificationRule vr, boolean isApplyToAll) {
        // 没有则直接新增，有则做变更判断（直接获取最新的一个版本）
        Query query = new Query(Criteria.where("PlatformID").is(vr.getPlatformID())
                .and("PlatformType").is(vr.getPlatformType()));
        VerificationRule data = super.get(query);

        // 1. 一个对应版本都没有，则直接新增一个版本
        if (data == null) {
            insert(vr);
            return vr;
        }

        // 2. 已经有版本存在，
        // a. 如果要求应用到全部券，则直接变更已有的所有版本（不做新增）
        if (isApplyToAll) {
            Update update = new Update().set("JoinMallList", vr.getJoinMallList())
                    .set("JoinShopList", vr.getJoinShopList());
            super.updateMany(query, update);

            data.setJoinShopList(vr.getJoinShopList());
            return data;
        }

        // b. 如果要求以后新发出去的券变更，则可能要新增一个版本
        // 判断核销商场或商户是否做了变更（如果没有变更，则更新当前版本（可能商户名称或Logo变了））
        if (joinRepeat(data.getJoinMallList(), vr.getJoinMallList(), data.getJoinShopList(), vr.getJoinShopList())) {
            Update update = new Update().set("JoinMallList", vr.getJoinMallList())
                    .set("JoinShopList", vr.getJoinShopList());
            super.findOneAndUpdate(new Query(Criteria.where("_id").is(data.getId())), update);
            return data;
        }
        // 否则需要新增一个版本
        insert(vr);
        return vr;
    }

    /**
     * 判断核销商场/商户是否变更
     *
     * @param oldJoinMallList 老的适用商场集合
     * @param newJoinMallList 后台最新编辑的适用商场集合
     * @param oldJoinShopList 老的的核销商户集合
     * @param newJoinShopList 后台最新编辑的核销商户集合
     * @return true：完全重复，false：有差异
     */
    private boolean joinRepeat(List<JoinMall> oldJoinMallList, List<JoinMall> newJoinMallList,
                               List<JoinShop> oldJoinShopList, List<JoinShop> newJoinShopList) {
        if (oldJoinMallList == null) {
            oldJoinMallList = List.of();
        }
        if (oldJoinShopList == null) {
            oldJoinShopList = List.of();
        }

        // 适用商场是否变更判断
        List<Long> oldJoinMallIDList = oldJoinMallList.stream().map(JoinMall::getID).distinct().collect(Collectors.toList());
        List<Long> newJoinMallIDList = newJoinMallList.stream().map(JoinMall::getID).distinct().collect(Collectors.toList());

        boolean isRepeat = oldJoinMallIDList.containsAll(newJoinMallIDList) && oldJoinMallIDList.size() == newJoinMallIDList.size();
        if (!isRepeat) {
            return false;
        }

        // 核销商户是否变更判断
        List<Long> oldJoinShopIDList = oldJoinShopList.stream().map(JoinShop::getID).distinct().collect(Collectors.toList());
        List<Long> newJoinShopIDList = newJoinShopList.stream().map(JoinShop::getID).distinct().collect(Collectors.toList());

        return oldJoinShopIDList.containsAll(newJoinShopIDList) && oldJoinShopIDList.size() == newJoinShopIDList.size();
    }
}
