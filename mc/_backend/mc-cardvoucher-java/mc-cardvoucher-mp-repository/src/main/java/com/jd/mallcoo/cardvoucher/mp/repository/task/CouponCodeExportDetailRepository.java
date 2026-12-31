package com.jd.mallcoo.cardvoucher.mp.repository.task;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportDetail;
import com.jd.mallcoo.cardvoucher.mp.repository.base.MPExtCardVoucherBaseRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.mapper.CouponCodeExportDetailMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券码导出任务明细查询仓储（MP 侧 Excel 生成用，MySQL / MyBatis-Plus）
 * 数据库: Coupon_Ext.CouponCodeExportDetail
 */
@Repository
public class CouponCodeExportDetailRepository extends MPExtCardVoucherBaseRepository<CouponCodeExportDetail, Long> {

    @Autowired
    private CouponCodeExportDetailMapper couponCodeExportDetailMapper;

    /**
     * 统计某任务的明细总条数（用于 Excel 分页总数）。
     *
     * @param taskId 任务ID
     */
    public long countByTaskId(long taskId) {
        QueryWrapper<CouponCodeExportDetail> qw = new QueryWrapper<>();
        qw.eq("TaskID", taskId);
        return count(qw);
    }

    /**
     * 按 id 升序分页取某任务的明细（Excel 逐页写出）。
     *
     * @param taskId 任务ID
     * @param offset 起始偏移
     * @param limit  每页条数
     */
    public List<CouponCodeExportDetail> getPageByTaskId(long taskId, int offset, int limit) {
        return getList(buildPageWhere(taskId, offset, limit));
    }

    /**
     * 明细分页查询条件：{@code TaskID = taskId ORDER BY id ASC LIMIT offset, limit}。
     * 提取为包可见方法以便无数据库单测断言 SQL 片段。
     *
     * @param taskId 任务ID
     * @param offset 起始偏移
     * @param limit  每页条数
     */
    QueryWrapper<CouponCodeExportDetail> buildPageWhere(long taskId, int offset, int limit) {
        QueryWrapper<CouponCodeExportDetail> qw = new QueryWrapper<>();
        qw.eq("TaskID", taskId)
                .orderByAsc("id")
                .last("LIMIT " + offset + ", " + limit);
        return qw;
    }
}
