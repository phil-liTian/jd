package com.jd.mallcoo.synccore.repository.saas;


import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.pojo.DataSyncLog;
import com.jd.mallcoo.crm.pojo.saas.ShopSaas;
import com.jd.mallcoo.synccore.repository.dao.DataSyncLogMapper;
import com.jd.mallcoo.synccore.repository.dao.ShopSaasMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class DataSyncLogRepository {

    @Resource
    private DataSyncLogMapper dataSyncLogMapper;

    /**
     * 插入数据
     * @param dataSyncLog
     * @return
     */
    public boolean insert(DataSyncLog dataSyncLog) {
        return dataSyncLogMapper.insert(dataSyncLog) == 1;
    }

    /**
     * 插入数据
     * @param sourceTableName
     * @param sourceDataId
     * @param targetTableName
     * @param logType
     * @param message
     * @return
     */
    public boolean insert(String sourceTableName,String sourceDataId,String targetTableName,int logType,String message) {

        DataSyncLog dataSyncLog=new DataSyncLog();

        dataSyncLog.setSourceTableName(sourceTableName);
        dataSyncLog.setSourceDataId(sourceDataId);
        dataSyncLog.setTargetTableName(targetTableName);
        dataSyncLog.setLogType(logType);
        dataSyncLog.setMessage(message);

        return dataSyncLogMapper.insert(dataSyncLog) == 1;
    }

}
