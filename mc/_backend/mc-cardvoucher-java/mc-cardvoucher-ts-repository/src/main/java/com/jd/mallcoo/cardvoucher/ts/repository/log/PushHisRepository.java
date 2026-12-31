package com.jd.mallcoo.cardvoucher.ts.repository.log;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.info.PushHis;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 推送 - 仓储
 * 对应 C#: PushHisRepository
 */
@Repository
public class PushHisRepository extends ExtCardVoucherBaseRepository<PushHis, Long> {

    /**
     * 新增
     *
     * @param ct 券推送实体
     */
    public void add(PushHis ct) {
        insert(ct);
    }

    /**
     * 查询VCode是否已经存在
     *
     * @param uid       用户ID
     * @param nowadays  当前日期
     * @param pt        推送类型
     * @param mallID    商场ID
     * @return 推送记录列表
     */
    public List<PushHis> getList(long uid, long nowadays, int pt, long mallID) {
        QueryWrapper<PushHis> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID)
                .eq("UserID", uid)
                .eq("NowaDays", nowadays)
                .eq("PushType", pt);
        return getList(qw, 10000000);
    }

    /**
     * 修改推送状态
     *
     * @param uid          用户ID
     * @param nowadays     当前日期
     * @param pt           推送类型
     * @param mallID       商场ID
     * @param responseMsg  响应消息
     * @return 是否更新成功
     */
    public boolean updatePushHisState(long uid, long nowadays, int pt, long mallID, String responseMsg) {
        QueryWrapper<PushHis> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID)
                .eq("UserID", uid)
                .eq("NowaDays", nowadays)
                .eq("PushType", pt);

        UpdateWrapper<PushHis> uw = new UpdateWrapper<>();
        uw.eq("MallID", mallID)
                .eq("UserID", uid)
                .eq("NowaDays", nowadays)
                .eq("PushType", pt)
                .eq("PushState", 0)
                .set("PushState", 1)
                .set("ResponseMsgStr", responseMsg);

        PushHis result = findOneAndUpdate(qw, uw);
        return result != null;
    }
}
