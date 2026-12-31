package com.jd.mallcoo.mp.repository.doris;

import com.jd.mallcoo.mp.contract.request.ManualEvaluationSetCreateRequest;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/** Doris 订单与订单明细联表查询。 */
public interface DorisOrderMapper {
    List<DorisOrderRow> getManualSampleBatch(
            @Param("request") ManualEvaluationSetCreateRequest request,
            @Param("lastId") Long lastId,
            @Param("bizStatus") Integer bizStatus,
            @Param("limit") int limit);
}
