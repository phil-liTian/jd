package com.jd.mallcoo.cardvoucher.ts.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;

@Mapper
@DS(DynamicDsConst.COUPON)
public interface UserExportTaskMapper extends BaseMapper<UserExportTask> {
}
