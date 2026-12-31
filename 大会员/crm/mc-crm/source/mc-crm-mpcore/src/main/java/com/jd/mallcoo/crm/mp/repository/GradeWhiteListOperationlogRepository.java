package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.repository.dao.GradeWhiteListOperationLogMapper;
import com.jd.mallcoo.crm.pojo.GradeWhiteListOperationlog;
import org.springframework.stereotype.Repository;

/**
 * 降级白名单移除记录仓储
 *
 * @author yuanchengman
 * @date 2023-02-14
 */
@Repository
public class GradeWhiteListOperationlogRepository extends ServiceImpl<GradeWhiteListOperationLogMapper, GradeWhiteListOperationlog> {
}
