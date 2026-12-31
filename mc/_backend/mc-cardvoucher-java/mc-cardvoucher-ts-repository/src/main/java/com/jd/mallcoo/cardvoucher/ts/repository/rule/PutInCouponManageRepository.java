package com.jd.mallcoo.cardvoucher.ts.repository.rule;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.rule.PutInCouponManage;
import com.jd.mallcoo.cardvoucher.enums.Basic.CreateLevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.LevelType;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 投放券管理仓储
 * 对应 C#: PutInCouponManageRepositoryAsync
 */
@Repository
public class PutInCouponManageRepository extends CardVoucherBaseRepository<PutInCouponManage, Long> {

    /**
     * 通过投放券模板ID集合获取券投放详情集合
     *
     * @param idList 投放券模板ID集合
     * @return 券投放详情集合
     */
    public List<PutInCouponManage> getList(List<Long> idList) {
        QueryWrapper<PutInCouponManage> qw = new QueryWrapper<>();
        qw.in("id", idList);
        return getList(qw);
    }

    /**
     * 通过券投放ID集合查询券投放数据集合【发券接口专用】
     *
     * @param idList 投放券ID集合
     * @return 券投放数据集合
     */
    public List<PutInCouponManage> getListForSend(List<Long> idList) {
        QueryWrapper<PutInCouponManage> qw = new QueryWrapper<>();
        qw.in("id", idList).eq("State", State.Normal.getCode());
        return getList(qw);
    }

    /**
     * 操作剩余库存【发券接口使用】
     *
     * @param picmID     投放券模板ID
     * @param mallID     商场ID
     * @param groupID    集团ID
     * @param storeCount 库存【正数加，负数减】
     * @return 更新后的投放券管理
     */
    public PutInCouponManage operatingStoreOverCount(long picmID, long mallID, long groupID, int storeCount) {
        QueryWrapper<PutInCouponManage> qw = new QueryWrapper<>();
        qw.eq("id", picmID);

        UpdateWrapper<PutInCouponManage> uw = new UpdateWrapper<>();
        uw.eq("id", picmID)
                .eq("State", State.Normal.getCode());

        if (groupID > 0) {
            uw.eq("GroupID", groupID)
                    .eq("LevelType", LevelType.Group.getCode())
                    .eq("CreateLevelType", CreateLevelType.OneSelf.getCode());
        } else {
            uw.eq("MallID", mallID);
        }

        if (storeCount < 0) {
            uw.ge("StoreOverGount", Math.abs(storeCount));
        }

        uw.setSql("StoreOverGount = StoreOverGount + " + storeCount);

        return findOneAndUpdate(qw, uw);
    }

    /**
     * 操作领取撤销库存
     *
     * @param picmID 投放券模板ID
     * @param mallID 商场ID
     * @param count  数量【正数加，负数减】
     */
    public void operatingCancelCount(long picmID, long mallID, int count) {
        UpdateWrapper<PutInCouponManage> uw = new UpdateWrapper<>();
        uw.eq("id", picmID)
                .eq("MallID", mallID)
                .eq("State", State.Normal.getCode());

        if (count < 0) {
            uw.ge("CancelCount", Math.abs(count));
        }

        uw.setSql("CancelCount = CancelCount + " + count);
        updateOne(uw);
    }

    /**
     * 通过商场ID和投放券模板ID集合获取券投放详情集合
     *
     * @param mallID 商场ID
     * @param idList 投放券模板ID集合
     * @return 券投放详情集合
     */
    public List<PutInCouponManage> getList(long mallID, List<Long> idList) {
        QueryWrapper<PutInCouponManage> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID).in("id", idList);
        return getList(qw);
    }

    /**
     * 根据ID集合获取其对应的投放信息集合
     *
     * @param mallID 商场ID
     * @param ids    投放ID集合
     * @return 投放信息集合
     */
    public List<PutInCouponManage> getListByIDs(long mallID, List<Long> ids) {
        QueryWrapper<PutInCouponManage> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID).in("id", ids);
        return getList(qw);
    }
}
