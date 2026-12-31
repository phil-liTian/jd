package com.jd.mallcoo.cardvoucher.coupon.api.repository.couponcenter;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.VerificationRule;
import com.jd.mallcoo.cardvoucher.entity.rule.JoinMall;
import com.jd.mallcoo.cardvoucher.entity.rule.JoinShop;
import com.jd.mallcoo.cardvoucher.repository.mongo.CouponCenterBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 核销规则表 仓储
 * 对应 C#: VerificationRuleRepositoryAsync (Mc.CardVoucher.MP.Repository.CouponCenter)
 */
@Repository
public class VerificationRuleRepository extends CouponCenterBaseRepository<VerificationRule, Long> {

    /**
     * 根据版本ID集合获取对应的核销商户信息
     *
     * @param versionIDs 版本ID集合
     * @return 核销规则列表
     */
    public List<VerificationRule> getListByVersionIDs(List<Long> versionIDs) {
        QueryWrapper<VerificationRule> qw = new QueryWrapper<>();
        qw.in("id", versionIDs);
        return getList(qw);
    }

    /**
     * 根据版本ID获取对应的核销商户信息
     *
     * @param versionID 版本ID
     * @return 核销规则
     */
    public VerificationRule getByVersionID(long versionID) {
        QueryWrapper<VerificationRule> qw = new QueryWrapper<>();
        qw.eq("id", versionID);
        return get(qw);
    }

    /**
     * 根据版本ID获取其对应的适用商场信息【批量】
     *
     * @param versionIDs 版本ID集合
     * @return 核销规则列表
     */
    public List<VerificationRule> getJoinMallListByIDs(List<Long> versionIDs) {
        QueryWrapper<VerificationRule> qw = new QueryWrapper<>();
        qw.in("id", versionIDs);
        qw.select("id", "JoinMallList");
        return getList(qw);
    }

    /**
     * 存券模板中推送的核销商户信息
     *
     * @param vr           核销规则实体
     * @param isApplyToAll 是否全部变更（true：全部变更，false：以后新发出去的券变更）
     * @return 核销规则
     */
    public VerificationRule saveRule(VerificationRule vr, boolean isApplyToAll) {
        // 没有则直接新增，有则做变更判断（直接获取最新的一个版本）
        QueryWrapper<VerificationRule>queryQw = new QueryWrapper<>();
        queryQw.eq("MallID", vr.getMallID())
                .eq("PlatformID", vr.getPlatformID())
                .eq("PlatformType", vr.getPlatformType())
                .orderByDesc("id");

        VerificationRule data = get(queryQw);

        // 1. 一个对应版本都没有，则直接新增一个版本
        if (data == null) {
            insert(vr);
            return vr;
        }

        // 2. 已经有版本存在
        // a. 如果要求应用到全部券，则直接变更已有的所有版本（不做新增）
        if (isApplyToAll) {
            UpdateWrapper<VerificationRule> uw = new UpdateWrapper<>();
            uw.eq("MallID", vr.getMallID())
                 .eq("PlatformID", vr.getPlatformID())
                    .eq("PlatformType", vr.getPlatformType())
                    .set("JoinMallList", vr.getJoinMallList())
                    .set("JoinShopList", vr.getJoinShopList());
            updateMany(uw);

            data.setJoinShopList(vr.getJoinShopList());
            return data;
        }

        // b. 如果要求以后新发出去的券变更，则可能要新增一个版本
        // 判断核销商场或商户是否做了变更（如果没有变更，则更新当前版本（可能商户名称或Logo变了））
        if (joinRepeat(data.getJoinMallList(), vr.getJoinMallList(),
                data.getJoinShopList(), vr.getJoinShopList())) {
            QueryWrapper<VerificationRule> readQw = new QueryWrapper<>();
            readQw.eq("id", data.getId());
            UpdateWrapper<VerificationRule> uw = new UpdateWrapper<>();
            uw.eq("id", data.getId())
                    .set("JoinMallList", vr.getJoinMallList())
                    .set("JoinShopList", vr.getJoinShopList());
            findOneAndUpdate(readQw, uw);
            return data;
        }

        // 否则需要新增一个版本
        insert(vr);
        return vr;
    }

    /**
     * 判断核销商场是否变更
     *
     * @param oldJoinMallList 老的适用商场集合
     * @param newJoinMallList 后台最新编辑的适用商场集合
     * @return true：完全重复，false：有差异
     */
    public boolean joinMallRepeat(List<JoinMall> oldJoinMallList, List<JoinMall> newJoinMallList) {
        if (oldJoinMallList == null) {
            oldJoinMallList = new java.util.ArrayList<>();
        }

        // 新、老适用商场ID不一致的，则表示肯定有变更
        List<Long> oldJoinMallIDList = oldJoinMallList.stream()
                .map(JoinMall::getId)
                .distinct()
                .toList();
        List<Long> newJoinMallIDList = newJoinMallList.stream()
                .map(JoinMall::getId)
                .distinct()
                .toList();

        return oldJoinMallIDList.containsAll(newJoinMallIDList)
                && oldJoinMallIDList.size() == newJoinMallIDList.size();
    }

    /**
     * 判断核销商户是否变更
     *
     * @param oldJoinShopList 老的核销商户集合
     * @param newJoinShopList 后台最新编辑的核销商户集合
     * @return true：完全重复，false：有差异
     */
    private boolean joinShopRepeat(List<JoinShop> oldJoinShopList, List<JoinShop> newJoinShopList) {
        if (oldJoinShopList == null) {
            oldJoinShopList = new java.util.ArrayList<>();
        }

        List<Long> oldJoinShopIDList = oldJoinShopList.stream()
                .map(JoinShop::getId)
                .distinct()
                .toList();
        List<Long> newJoinShopIDList = newJoinShopList.stream()
                .map(JoinShop::getId)
                .distinct()
                .toList();

        return oldJoinShopIDList.containsAll(newJoinShopIDList)
                && oldJoinShopIDList.size() == newJoinShopIDList.size();
    }

    /**
     * 判断核销商场/商户是否变更
     *
     * @param oldJoinMallList 老的适用商场集合
     * @param newJoinMallList 后台最新编辑的适用商场集合
     * @param oldJoinShopList 老的核销商户集合
     * @param newJoinShopList 后台最新编辑的核销商户集合
     * @return true：完全重复，false：有差异
     */
    private boolean joinRepeat(List<JoinMall> oldJoinMallList, List<JoinMall> newJoinMallList,
                               List<JoinShop> oldJoinShopList, List<JoinShop> newJoinShopList) {
        // 核销商场是否重复校验
        boolean isRepeat = joinMallRepeat(oldJoinMallList, newJoinMallList);
        if (!isRepeat) {
            return false;
        }

        return joinShopRepeat(oldJoinShopList, newJoinShopList);
    }
}