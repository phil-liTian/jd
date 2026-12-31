package com.jd.mallcoo.cardvoucher.mp.repository.info;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.info.PushHis;
import com.jd.mallcoo.cardvoucher.enums.Basic.PushState;
import com.jd.mallcoo.cardvoucher.enums.Basic.PushType;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 推送-仓储
 * 对应 C#: PushHisRepository (Mc.CardVoucher.MP.Repository.Info)
 */
@Repository
public class PushHisRepository extends CardVoucherBaseRepository<PushHis, Long> {

    /**
     * 新增
     *
     * @param pushHis 券推送实体
     */
    public void add(PushHis pushHis) {
        insert(pushHis);
    }

    /**
     * 查询VCode是否已经存在
     *
     * @param userId   用户ID
     * @param nowadays 当前日期
     * @param pushType 推送类型
     * @param mallId   商场ID
     * @return 推送历史列表
     */
    public List<PushHis> getList(Long userId, Long nowadays, PushType pushType, Long mallId) {
        QueryWrapper<PushHis> qw = new QueryWrapper<>();
        qw.eq("MallID", mallId)
                .eq("UserID", userId)
                .eq("NowaDays", nowadays)
                .eq("PushType", pushType.getCode());
        return getList(qw);
    }

    /**
     * 修改推送状态
     *
     * @param userId      用户ID
     * @param nowadays    当前日期
     * @param pushType    推送类型
     * @param mallId      商场ID
     * @param responseMsg 响应消息
     * @return 是否更新成功
     */
    public boolean updatePushHisState(Long userId, Long nowadays, PushType pushType, Long mallId, String responseMsg) {
        QueryWrapper<PushHis> readQw = new QueryWrapper<>();
        readQw.eq("MallID", mallId)
                .eq("UserID", userId)
                .eq("NowaDays", nowadays)
                .eq("PushType", pushType.getCode())
                .eq("PushState", PushState.Waited.getCode());

        UpdateWrapper<PushHis> uw = new UpdateWrapper<>();
        uw.eq("MallID", mallId)
                .eq("UserID", userId)
                .eq("NowaDays", nowadays)
                .eq("PushType", pushType.getCode())
                .eq("PushState", PushState.Waited.getCode())
                .set("PushState", PushState.Pushed.getCode())
                .set("ResponseMsgStr", responseMsg);

        PushHis result = findOneAndUpdate(readQw, uw);
        return result != null;
    }
}
