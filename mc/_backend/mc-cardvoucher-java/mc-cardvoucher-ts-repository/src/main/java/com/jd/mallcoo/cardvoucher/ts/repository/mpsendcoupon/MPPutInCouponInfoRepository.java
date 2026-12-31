package com.jd.mallcoo.cardvoucher.ts.repository.mpsendcoupon;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInCouponInfo;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 后台发券详情表-异步仓储
 * 对应 C#: MPPutInCouponInfoRepositoryAsync
 */
@Repository
public class MPPutInCouponInfoRepository extends ExtCardVoucherBaseRepository<MPPutInCouponInfo, Long> {

    /**
     * 批量新增
     *
     * @param entityList 实体列表
     */
    public void addList(List<MPPutInCouponInfo> entityList) {
        insertBatch(entityList);
    }

    /**
     * 获取用户数量
     *
     * @param mallId 商场ID
     * @param id     后台发券规则ID
     * @return 用户数量
     */
    public long countUser(long mallId, long id) {
        QueryWrapper<MPPutInCouponInfo> qw = new QueryWrapper<>();
        qw.eq("MallID", mallId)
                .eq("MPPICRID", id)
                .in("Rank", 0, 1);
        return count(qw);
    }

    /**
     * 后台分页查询发券详情集合
     *
     * @param entity          后台发券详情实体
     * @param pageSize        数量
     * @param pageIndex       页数
     * @param selectEnableNull 是否查询启用等于Null的数据
     * @return 详情列表
     */
    public List<MPPutInCouponInfo> getByMPPutInCouponInfoList(MPPutInCouponInfo entity, int pageSize, int pageIndex, boolean selectEnableNull) {
        QueryWrapper<MPPutInCouponInfo> qw = getSelectWhere(entity, selectEnableNull);
        qw.in("Rank", 0, 1);

        int skip = (pageIndex - 1) * pageSize;
        qw.orderByDesc("id");
        qw.last("LIMIT " + skip + ", " + pageSize);

        return getList(qw);
    }

    /**
     * 获取查询条件
     *
     * @param entity           后台发券详情表
     * @param selectEnableNull 是否查询启用等于Null的数据
     * @return 查询条件
     */
    private QueryWrapper<MPPutInCouponInfo> getSelectWhere(MPPutInCouponInfo entity, boolean selectEnableNull) {
        QueryWrapper<MPPutInCouponInfo> qw = new QueryWrapper<>();
//        qw.eq("MallID", entity.getMallID());

        if (entity.getCardNumber() != null && !entity.getCardNumber().isEmpty()) {
            qw.eq("CardNumber", entity.getCardNumber());
        }

        if (entity.getCardVoucherInfoID() > 0) {
            qw.eq("CVIID", entity.getCardVoucherInfoID());
        }

        if (entity.getIsEnable() != null || selectEnableNull) {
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
     * 处理重复的数据
     *
     * @param idList 后台发券详情ID集合
     */
    public void handleRepeatData(List<Long> idList) {
        UpdateWrapper<MPPutInCouponInfo> uw = new UpdateWrapper<>();
        uw.in("id", idList)
                .set("IsEnable", false)
                .set("Desc", "重复用户");
        updateMany(uw);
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
                .set("Desc", "用户不存在或已冻结");
        updateMany(uw);
    }

    /**
     * 根据IDList查询
     *
     * @param idList 集合
     * @return 详情列表
     */
    public List<MPPutInCouponInfo> getListByIdList(List<Long> idList) {
        QueryWrapper<MPPutInCouponInfo> qw = new QueryWrapper<>();
        qw.in("id", idList);
        return getList(qw);
    }
}
