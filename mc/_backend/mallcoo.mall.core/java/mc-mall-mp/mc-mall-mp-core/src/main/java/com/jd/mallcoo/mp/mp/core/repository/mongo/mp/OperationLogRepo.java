package com.jd.mallcoo.mp.mp.core.repository.mongo.mp;

import com.jd.mallcoo.mp.mp.core.repository.mongo.base.SPMallBaseRepository;
import com.jd.mallcoo.mp.pojo.entity.other.OperationLog;
import org.springframework.stereotype.Repository;

/**
 * 操作日志 Repository
 * 对应 .NET: OperationLogRepo
 */
@Repository
public class OperationLogRepo extends SPMallBaseRepository<OperationLog, String> {
    // 基础 CRUD 操作已继承自父类
}
