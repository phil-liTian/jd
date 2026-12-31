package com.jd.mallcoo.cardvoucher.mp.repository.couponcenter;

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
     * 按平台查询全部核销规则版本
     *
     * @param platformID   模板 ID
     * @param platformType 平台类型
     */
    public List<VerificationRule> getListByPlatform(long platformID, int platformType) {
        QueryWrapper<VerificationRule> qw = new QueryWrapper<>();
        qw.eq("PlatformID", platformID)
                .eq("PlatformType", platformType);
        return getList(qw);
    }

    /**
     * 根据版本ID集合获取对应的核销商户信息
     *
     * @param versionIDs 版本ID集合
     * @return 核销规则列表
     */
    public List<VerificationRule> getListByVersionIDs(List<Long> versionIDs) {
        QueryWrapper<VerificationRule> qw = new QueryWrapper<>();
        qw.in("_id", versionIDs);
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
        qw.eq("_id", versionID);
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
        qw.in("_id", versionIDs).select("_id", "JoinMallList");
        return getList(qw);
    }

    /**
     * 保存券模板中推送的核销商户信息
     *
     * @param vr           核销规则实体
     * @param isApplyToAll 是否全部变更（true：全部变更，false：以后新发出去的券变更）
     * @return 核销规则
     */
    public VerificationRule saveRule(VerificationRule vr, boolean isApplyToAll) {
        QueryWrapper<VerificationRule> qw = new QueryWrapper<>();
        qw.eq("MallID", vr.getMallID())
                .eq("PlatformID", vr.getPlatformID())
                .eq("PlatformType", vr.getPlatformType())
                .orderByDesc("_id");

        // TODO(mongo-to-mysql): 原MongoDB使用 mongoTemplate.findOne(query.withReadPreference(ReadPreference.primaryPreferred())) 强制读主库
        VerificationRule data = get(qw);

        if (data == null) {
            insert(vr);
            return vr;
        }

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

        if (joinRepeat(data.getJoinMallList(), vr.getJoinMallList(),
                data.getJoinShopList(), vr.getJoinShopList())) {
            QueryWrapper<VerificationRule> readQw = new QueryWrapper<>();
            readQw.eq("_id", data.getId());

            UpdateWrapper<VerificationRule> uw = new UpdateWrapper<>();
            uw.eq("_id", data.getId())
                    .set("JoinMallList", vr.getJoinMallList())
                    .set("JoinShopList", vr.getJoinShopList());
            findOneAndUpdate(readQw, uw);
            return data;
        }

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
        boolean isRepeat = joinMallRepeat(oldJoinMallList, newJoinMallList);
        if (!isRepeat) {
            return false;
        }

        return joinShopRepeat(oldJoinShopList, newJoinShopList);
    }
}
