package com.jd.mallcoo.cardvoucher.mp.repository.sendcoupon;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInCouponInfo;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 后台发券详情表仓储
 * 对应 C#: MPPutInCouponInfoRepositoryAsync (Mc.CardVoucher.MP.Repository.SendCoupon)
 */
@Repository
public class MPPutInCouponInfoRepository extends ExtCardVoucherBaseRepository<MPPutInCouponInfo, Long> {

    /**
     * 查询cvrID是否存在
     *
     * @param mpPicRid 后台发券ID
     * @param cvrid cvrid
     * @return 数量
     */
    public long getPutInfoCount(long mpPicRid, long cvrid) {
        QueryWrapper<MPPutInCouponInfo> qw = new QueryWrapper<>();
        qw.eq("MPPICRID", mpPicRid).eq("CVRID", cvrid);
        return count(qw);
    }

    /** @deprecated 使用 {@link #getPutInfoCount(long, long)} */
    @Deprecated
    public long getPutInfoCount(long mallId, long mpPicRid, long cvrid) {
        return getPutInfoCount(mpPicRid, cvrid);
    }

    /**
     * 获取后台发券详细
     *
     * @param mpPicRid 后台发券模板ID
     * @return 后台发券详情列表
     */
    public List<MPPutInCouponInfo> getPutInfoList(long mpPicRid) {
        QueryWrapper<MPPutInCouponInfo> qw = new QueryWrapper<>();
        qw.eq("MPPICRID", mpPicRid);
        return getList(qw);
    }

    /** @deprecated 使用 {@link #getPutInfoList(long)} */
    @Deprecated
    public List<MPPutInCouponInfo> getPutInfoList(long mallId, long mpPicRid) {
        return getPutInfoList(mpPicRid);
    }

    /**
     * 获取后台发券详细统计量
     *
     * @param mpPicRid 后台发券模板ID
     * @return 数量
     */
    public long getPutInfoListCount(long mpPicRid) {
        QueryWrapper<MPPutInCouponInfo> qw = new QueryWrapper<>();
        qw.eq("MPPICRID", mpPicRid).in("`Rank`", List.of(0, 1));
        return count(qw);
    }

    /** @deprecated 使用 {@link #getPutInfoListCount(long)} */
    @Deprecated
    public long getPutInfoListCount(long mallId, long mpPicRid) {
        return getPutInfoListCount(mpPicRid);
    }

    /**
     * 获取最大Rank
     *
     * @param mpPicRid 后台发券模板ID
     * @return 最大Rank
     */
    public int getMaxRank(long mpPicRid) {
        QueryWrapper<MPPutInCouponInfo> qw = new QueryWrapper<>();
        qw.eq("MPPICRID", mpPicRid).orderByDesc("`Rank`");
        MPPutInCouponInfo selEntity = get(qw);
        if (selEntity != null) {
            return selEntity.getRank() + 1;
        }
        return 1;
    }

    /** @deprecated 使用 {@link #getMaxRank(long)} */
    @Deprecated
    public int getMaxRank(long mallId, long mpPicRid) {
        return getMaxRank(mpPicRid);
    }

    /**
     * 根据CVRID删除数据
     *
     * @param cvrId 券模板ID
     * @param mppicrid 后台发券规则ID
     */
    public void delInfoByCVRID(long cvrId, long mppicrid) {
        QueryWrapper<MPPutInCouponInfo> qw = new QueryWrapper<>();
        qw.eq("MPPICRID", mppicrid).eq("CVRID", cvrId);
        MPPutInCouponInfo findEn = get(qw);
        boolean isDel = true;
        if (findEn != null && (findEn.getRank() == 0 || findEn.getRank() == 1)) {
            QueryWrapper<MPPutInCouponInfo> maxRankQw = new QueryWrapper<>();
            maxRankQw.eq("MPPICRID", mppicrid).orderByDesc("`Rank`");
            MPPutInCouponInfo findMaxRankEn = get(maxRankQw);
            if (findMaxRankEn != null && findMaxRankEn.getRank() != findEn.getRank()) {
                modifyInfoByMpID(mppicrid, findMaxRankEn.getRank(), 1);
            } else {
                isDel = false;
            }
        }
        if (isDel) {
            delete(qw);
        } else {
            UpdateWrapper<MPPutInCouponInfo> uw = new UpdateWrapper<>();
            uw.eq("MPPICRID", mppicrid).eq("CVRID", cvrId)
                    .set("CVRID", 0);
            updateMany(uw);
        }
    }

    /** @deprecated 使用 {@link #delInfoByCVRID(long, long)} */
    @Deprecated
    public void delInfoByCVRID(long cvrId, long mallID, long mppicrid) {
        delInfoByCVRID(cvrId, mppicrid);
    }

    /**
     * 通过相关参数修改排序信息
     *
     * @param mppicrid 后台发券规则ID
     * @param rankBefore 原排序
     * @param rankAfter 新排序
     */
    public void modifyInfoByMpID(long mppicrid, int rankBefore, int rankAfter) {
        UpdateWrapper<MPPutInCouponInfo> uw = new UpdateWrapper<>();
        uw.eq("MPPICRID", mppicrid).eq("`Rank`", rankBefore)
                .set("`Rank`", rankAfter);
        updateMany(uw);
    }

    /** @deprecated 使用 {@link #modifyInfoByMpID(long, int, int)} */
    @Deprecated
    public void modifyInfoByMpID(long mallId, long mppicrid, int rankBefore, int rankAfter) {
        modifyInfoByMpID(mppicrid, rankBefore, rankAfter);
    }

    /**
     * 通过ID修改模板ID
     *
     * @param id id
     * @param cvrId 卡券模板ID
     * @param rank 排序
     * @return 是否成功
     */
    public boolean modifyCVRIDByID(Long id, long cvrId, int rank) {
        QueryWrapper<MPPutInCouponInfo> readQw = new QueryWrapper<>();
        readQw.eq("id", id);

        UpdateWrapper<MPPutInCouponInfo> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .set("CVRID", cvrId)
                .set("`Rank`", rank);
        MPPutInCouponInfo findEn = findOneAndUpdate(readQw, uw);
        return findEn != null;
    }

    /**
     * 删除数据
     *
     * @param mpcrid 后台发券规则ID
     */
    public void delOtherInfo(long mpcrid) {
        QueryWrapper<MPPutInCouponInfo> qw = new QueryWrapper<>();
        qw.eq("MPPICRID", mpcrid).notIn("`Rank`", List.of(0, 1));
        delete(qw);
    }

    /** @deprecated 使用 {@link #delOtherInfo(long)} */
    @Deprecated
    public void delOtherInfo(long mallId, long mpcrid) {
        delOtherInfo(mpcrid);
    }

    /**
     * 获取用户数量
     *
     * @param id 后台发券规则ID
     * @return 数量
     */
    public long countUser(long id) {
        QueryWrapper<MPPutInCouponInfo> qw = new QueryWrapper<>();
        qw.eq("MPPICRID", id).in("`Rank`", List.of(0, 1));
        return count(qw);
    }

    /**
     * 批量获取后台发券规则的投放用户数量。
     */
    public Map<Long, Long> countUsers(List<Long> ruleIds) {
        if (ruleIds == null || ruleIds.isEmpty()) {
            return Map.of();
        }

        QueryWrapper<MPPutInCouponInfo> qw = new QueryWrapper<>();
        qw.select("MPPICRID AS mppicrid", "COUNT(*) AS user_count")
                .in("MPPICRID", ruleIds)
                .in("`Rank`", List.of(0, 1))
                .groupBy("MPPICRID");

        Map<Long, Long> result = new HashMap<>();
        for (Map<String, Object> row : getMapper().selectMaps(qw)) {
            Number ruleId = (Number) row.get("mppicrid");
            Number userCount = (Number) row.get("user_count");
            result.put(ruleId.longValue(), userCount.longValue());
        }
        return result;
    }

    /** @deprecated 使用 {@link #countUser(long)} */
    @Deprecated
    public long countUser(long mallID, long id) {
        return countUser(id);
    }

    /**
     * 根据IDList查询
     *
     * @param idList ID集合
     * @return 后台发券详情列表
     */
    public List<MPPutInCouponInfo> getListByIdList(List<Long> idList) {
        QueryWrapper<MPPutInCouponInfo> qw = new QueryWrapper<>();
        qw.in("id", idList);
        return getList(qw);
    }

    /**
     * 批量新增
     *
     * @param entityList 实体列表
     */
    public void addList(List<MPPutInCouponInfo> entityList) {
        insertBatch(entityList);
    }

    /**
     * 批量新增（异步）
     *
     * @param entityList 实体列表
     */
    public void addListAsync(List<MPPutInCouponInfo> entityList) {
        insertBatch(entityList);
    }

    /**
     * 后台分页查询发券详情集合
     *
     * @param entity 后台发券详情实体
     * @param pageSize 数量
     * @param pageIndex 页数
     * @param selecEnableNull 是否查询启用等于Null的数据
     * @return Tuple(数据列表, 总数)
     */
    public Tuple getByMPPutInCouponInfoPageList(MPPutInCouponInfo entity, int pageSize, int pageIndex, boolean selecEnableNull) {
        QueryWrapper<MPPutInCouponInfo> countQw = getSelectWhere(entity, selecEnableNull);
        countQw.in("`Rank`", List.of(0, 1));
        long count = count(countQw);

        QueryWrapper<MPPutInCouponInfo> qw = getSelectWhere(entity, selecEnableNull);
        qw.in("`Rank`", List.of(0, 1));
        int skip = (pageIndex - 1) * pageSize;
        qw.orderByDesc("id");
        qw.last("LIMIT " + skip + ", " + pageSize);
        List<MPPutInCouponInfo> dataList = getList(qw);
        return new Tuple(dataList, count);
    }

    /**
     * 后台分页查询发券详情集合（不分页统计）
     *
     * @param entity 后台发券详情实体
     * @param pageSize 数量
     * @param pageIndex 页数
     * @param selecEnableNull 是否查询启用等于Null的数据
     * @return 后台发券详情列表
     */
    public List<MPPutInCouponInfo> getByMPPutInCouponInfoList(MPPutInCouponInfo entity, int pageSize, int pageIndex, boolean selecEnableNull) {
        QueryWrapper<MPPutInCouponInfo> qw = getSelectWhere(entity, selecEnableNull);
        qw.in("`Rank`", List.of(0, 1));
        int skip = (pageIndex - 1) * pageSize;
        qw.orderByDesc("id");
        qw.last("LIMIT " + skip + ", " + pageSize);
        return getList(qw);
    }

    /**
     * 获取查询条件
     *
     * @param entity 后台发券详情表
     * @param selecEnableNull 是否查询启用等于Null的数据
     * @return 查询条件
     */
    private QueryWrapper<MPPutInCouponInfo> getSelectWhere(MPPutInCouponInfo entity, boolean selecEnableNull) {
        QueryWrapper<MPPutInCouponInfo> qw = new QueryWrapper<>();

        if (entity.getCardNumber() != null && !entity.getCardNumber().isEmpty()) {
            qw.eq("CardNumber", entity.getCardNumber());
        }
        if (entity.getCardVoucherInfoID() > 0) {
            qw.eq("CVIID", entity.getCardVoucherInfoID());
        }
        if (entity.getIsEnable() != null || selecEnableNull) {
            qw.eq("IsEnable", entity.getIsEnable());
        }
        if (entity.getIsSend() != null) {
            qw.eq("IsSend", entity.getIsSend());
        }
        if (entity.getIsSuccess() != null) {
            qw.eq("IsSuccess", entity.getIsSuccess());
        }
        if (entity.getMpPutInCouponRuleID() > 0) {
            qw.eq("MPPICRID", entity.getMpPutInCouponRuleID());
        }
        if (entity.getPhoneNumber() != null && !entity.getPhoneNumber().isEmpty()) {
            qw.eq("PhoneNumber", entity.getPhoneNumber());
        }
        if (entity.getUserID() > 0) {
            qw.eq("UserID", entity.getUserID());
        }

        return qw;
    }

    /**
     * 删除所有【后台发券模板ID】下的投放用户信息
     *
     * @param mppicrID 后台发券模板ID
     */
    public void deleteByMPPICRIDAll(long mppicrID) {
        QueryWrapper<MPPutInCouponInfo> qw = new QueryWrapper<>();
        qw.eq("MPPICRID", mppicrID);
        delete(qw);
    }

    /** @deprecated 使用 {@link #deleteByMPPICRIDAll(long)} */
    @Deprecated
    public void deleteByMPPICRIDAll(long mallID, long mppicrID) {
        deleteByMPPICRIDAll(mppicrID);
    }

    /**
     * 删除单个投放用户信息
     *
     * @param mppicrID 后台发券任务ID
     * @param userID 用户ID
     * @param mobile 手机号
     * @param cardNo 会员卡号
     */
    public void delete(long mppicrID, long userID, String mobile, String cardNo) {
        QueryWrapper<MPPutInCouponInfo> qw = new QueryWrapper<>();
        qw.eq("MPPICRID", mppicrID)
                .eq("UserID", userID).eq("PhoneNumber", mobile).eq("CardNumber", cardNo);
        delete(qw);
    }

    /** @deprecated 使用 {@link #delete(long, long, String, String)} */
    @Deprecated
    public void delete(long mallID, long mppicrID, long userID, String mobile, String cardNo) {
        delete(mppicrID, userID, mobile, cardNo);
    }

    /**
     * 根据条件删除数据
     *
     * @param mppid 后台发券规则ID
     * @param userID 用户ID
     * @param phoneNumber 手机号码
     * @param cardNumber 会员卡号
     */
    public void delAddUser(long mppid, long userID, String phoneNumber, String cardNumber) {
        QueryWrapper<MPPutInCouponInfo> qw = new QueryWrapper<>();
        qw.eq("MPPICRID", mppid)
                .eq("UserID", userID).eq("PhoneNumber", phoneNumber).eq("CardNumber", cardNumber);
        delete(qw);
    }

    /** @deprecated 使用 {@link #delAddUser(long, long, String, String)} */
    @Deprecated
    public void delAddUser(long mppid, long mallID, long userID, String phoneNumber, String cardNumber) {
        delAddUser(mppid, userID, phoneNumber, cardNumber);
    }

    /**
     * 处理验证失败的数据
     *
     * @param idList 后台发券详情ID集合
     */
    public void handleFailData(List<Long> idList) {
        UpdateWrapper<MPPutInCouponInfo> uw = new UpdateWrapper<>();
        uw.in("id", idList)
                .set("IsEnable", false)
                .set("`Desc`", "用户不存在或已冻结");
        updateMany(uw);
    }

    /**
     * 处理重复的数据
     *
     * @param idList 后台发券详情ID集合
     */
    public void handleRepeatData(List<Long> idList) {
        UpdateWrapper<MPPutInCouponInfo> uw = new UpdateWrapper<>();
        uw.in("id", idList)
                .set("IsEnable", false)
                .set("`Desc`", "重复用户");
        updateMany(uw);
    }

    /**
     * 检查重复的用户数据（批量）
     *
     * @param userIdList 用户ID集合
     * @param mppicrID 后台发券模板ID
     * @param mallID 商场ID
     * @return 后台发券详情列表
     */
    public List<MPPutInCouponInfo> checkRepeatUserData(List<Long> userIdList, long mppicrID, long mallID) {
        QueryWrapper<MPPutInCouponInfo> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID).eq("MPPICRID", mppicrID)
                .in("UserID", userIdList).eq("IsEnable", true);
        return getList(qw);
    }

    /**
     * 检查重复的用户数据（单个）
     *
     * @param userId 用户ID
     * @param mppicrID 后台发券模板ID
     * @param mallID 商场ID
     * @return 后台发券详情
     */
    public MPPutInCouponInfo checkRepeatUserData(long userId, long mppicrID, long mallID) {
        QueryWrapper<MPPutInCouponInfo> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID).eq("MPPICRID", mppicrID)
                .eq("UserID", userId).eq("IsEnable", true);
        return get(qw);
    }

    /**
     * 检查重复的用户数据（单个，带券模板ID）
     *
     * @param userId 用户ID
     * @param mppicrID 后台发券模板ID
     * @param mallID 商场ID
     * @param cvrid 券模板ID
     * @return 后台发券详情
     */
    public MPPutInCouponInfo checkRepeatUserData(long userId, long mppicrID, long mallID, long cvrid) {
        QueryWrapper<MPPutInCouponInfo> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID).eq("MPPICRID", mppicrID)
                .eq("UserID", userId).eq("IsEnable", true)
                .and(w -> w.eq("CVRID", cvrid).or(nested -> nested.eq("CVRID", 0)));
        return get(qw);
    }

    /**
     * 发券后的更新
     *
     * @param entity 后台发券详情
     * @return 后台发券详情
     */
    public MPPutInCouponInfo sendCouponToUpdate(MPPutInCouponInfo entity) {
        MPPutInCouponInfo mppici = get(new QueryWrapper<MPPutInCouponInfo>().eq("id", entity.getId()));

        String desc = entity.getDesc();
        if (desc != null && !desc.isEmpty()) {
            desc = desc + "；";
        } else {
            desc = String.format("原始【UserID】：[%d]；原始【PhoneNumber】：[%s]；原始【CardNumber】：[%s]；原始【CardVoucherInfoID】：[%d]",
                    mppici.getUserID(), mppici.getPhoneNumber(), mppici.getCardNumber(), entity.getCardVoucherInfoID());
        }

        QueryWrapper<MPPutInCouponInfo> readQw = new QueryWrapper<>();
        readQw.eq("id", entity.getId());

        UpdateWrapper<MPPutInCouponInfo> uw = new UpdateWrapper<>();
        uw.eq("id", entity.getId())
                .set("IsEnable", true)
                .set("IsSend", entity.getIsSend())
                .set("IsSuccess", entity.getIsSuccess())
                .set("CVIID", entity.getCardVoucherInfoID())
                .set("NickName", entity.getNickName())
                .set("`Desc`", desc);
        return findOneAndUpdate(readQw, uw);
    }

    /**
     * 发券后的更新（X版本）
     *
     * @param entity 后台发券详情
     * @return 后台发券详情
     */
    public MPPutInCouponInfo sendCouponToUpdateX(MPPutInCouponInfo entity) {
        QueryWrapper<MPPutInCouponInfo> findQw = new QueryWrapper<>();
        findQw.eq("MallID", entity.getMallID())
                .eq("MPPICRID", entity.getMpPutInCouponRuleID())
                .eq("`Rank`", entity.getRank())
                .eq("UserID", entity.getUserID())
                .eq("PhoneNumber", entity.getPhoneNumber())
                .eq("CardNumber", entity.getCardNumber());
        MPPutInCouponInfo mppici = get(findQw);

        String desc = entity.getDesc();
        if (desc != null && !desc.isEmpty()) {
            desc = desc + "；";
        }
        desc += String.format("原始【UserID】：[%d]；原始【PhoneNumber】：[%s]；原始【CardNumber】：[%s]",
                mppici.getUserID(), mppici.getPhoneNumber(), mppici.getCardNumber());

        QueryWrapper<MPPutInCouponInfo> readQw = new QueryWrapper<>();
        readQw.eq("MallID", entity.getMallID())
                .eq("MPPICRID", entity.getMpPutInCouponRuleID())
                .eq("`Rank`", entity.getRank())
                .eq("UserID", entity.getUserID())
                .eq("PhoneNumber", entity.getPhoneNumber())
                .eq("CardNumber", entity.getCardNumber());

        UpdateWrapper<MPPutInCouponInfo> uw = new UpdateWrapper<>();
        uw.eq("MallID", entity.getMallID())
                .eq("MPPICRID", entity.getMpPutInCouponRuleID())
                .eq("`Rank`", entity.getRank())
                .eq("UserID", entity.getUserID())
                .eq("PhoneNumber", entity.getPhoneNumber())
                .eq("CardNumber", entity.getCardNumber())
                .set("IsEnable", true)
                .set("IsSend", entity.getIsSend())
                .set("IsSuccess", entity.getIsSuccess())
                .set("PhoneNumber", entity.getPhoneNumber())
                .set("UserID", entity.getUserID())
                .set("CVIID", entity.getCardVoucherInfoID())
                .set("NickName", entity.getNickName())
                .set("`Desc`", desc);
        return findOneAndUpdate(readQw, uw);
    }

    /**
     * 简单Tuple实现
     */
    public static class Tuple {
        private final List<MPPutInCouponInfo> list;
        private final long count;

        public Tuple(List<MPPutInCouponInfo> list, long count) {
            this.list = list;
            this.count = count;
        }

        public List<MPPutInCouponInfo> getList() {
            return list;
        }

        public long getCount() {
            return count;
        }
    }
}
