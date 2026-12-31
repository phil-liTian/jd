package com.jd.mallcoo.cardvoucher.ts.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.task.CouponCodeExportDetail;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Insert;
import org.apache.ibatis.annotations.Param;

import java.util.List;

@DS(DynamicDsConst.COUPON_EXT)
public interface CouponCodeExportDetailMapper extends BaseMapper<CouponCodeExportDetail> {

    /**
     * 多值 INSERT 批量插入明细（百万级补差专用，一条 SQL 插多行）。
     * VCode / FailReason 建插时留 NULL（发券结果回写时填充），列可空。
     *
     * @param list 单批明细（调用方控制单批条数，建议 ≤500）
     * @return 插入行数
     */
    @Insert("<script>"
            + "INSERT INTO CouponCodeExportDetail (TaskID, BusinessID, TraceID, SendState, RetryCount, CreateTime) VALUES "
            + "<foreach collection='list' item='d' separator=','>"
            + "(#{d.taskID}, #{d.businessID}, #{d.traceID}, #{d.sendState}, #{d.retryCount}, #{d.createTime})"
            + "</foreach>"
            + "</script>")
    int batchInsert(@Param("list") List<CouponCodeExportDetail> list);
}
