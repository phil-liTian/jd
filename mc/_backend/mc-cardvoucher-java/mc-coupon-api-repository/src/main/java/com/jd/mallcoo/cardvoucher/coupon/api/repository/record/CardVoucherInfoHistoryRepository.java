package com.jd.mallcoo.cardvoucher.coupon.api.repository.record;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.MergeParam;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoHistory;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券信息【冷表】仓储
 * 对应 C#: CardVoucherInfo_historyRepositoryAsync (Mc.Coupon.API.Repository.Record)
 */
@Repository
public class CardVoucherInfoHistoryRepository extends ExtCardVoucherBaseRepository<CardVoucherInfoHistory, Long> {

    /**
     * 获取老用户的所有券的基本信息集合【券合并接口专用】
     */
    public List<CardVoucherInfoHistory> getListByOldUserID(MergeParam request) {
        QueryWrapper<CardVoucherInfoHistory> qw = new QueryWrapper<>();
        qw.eq("MallID", request.getMallID())
                .eq("UserID", request.getOldUserID());
        qw.select("id", "CVRID");
        qw.last("LIMIT 9999");
        return getList(qw);
    }

    /**
     * 合并当前用户所有的券
     */
    public void merge(MergeParam request, List<Long> couponIds) {
        UpdateWrapper<CardVoucherInfoHistory> uw = new UpdateWrapper<>();
        uw.eq("MallID", request.getMallID())
                .in("id", couponIds)
                .set("UserID", request.getNewUserID())
                .set("OriginalUID", request.getOldUserID())
                .set("UpdateTime", LocalDateTime.now());

        if (request.getUserName() != null && !request.getUserName().isEmpty()) {
            uw.set("UserName", request.getUserName());
        }
        if (request.getNickName() != null && !request.getNickName().isEmpty()) {
            uw.set("NickName", request.getNickName());
        }
        if (request.getCardNo() != null && !request.getCardNo().isEmpty()) {
            uw.set("CardNo", request.getCardNo());
        }
        if (request.getMobile() != null && !request.getMobile().isEmpty()) {
            uw.set("Mobile", request.getMobile());
        }

        updateMany(uw);
    }
}