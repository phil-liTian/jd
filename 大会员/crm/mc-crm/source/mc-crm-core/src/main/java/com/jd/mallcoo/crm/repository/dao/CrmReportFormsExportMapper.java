package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.CrmReportFormsExport;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * <p>
 * 积分订单化导出任务表 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-23
 */
public interface CrmReportFormsExportMapper extends BaseMapper<CrmReportFormsExport> {

    List<CrmReportFormsExport> selectToDoList(@Param("count") int count);

    boolean updateCreaterStatus(@Param("id") Long id,@Param("createrStatus") int createrStatus);
}
