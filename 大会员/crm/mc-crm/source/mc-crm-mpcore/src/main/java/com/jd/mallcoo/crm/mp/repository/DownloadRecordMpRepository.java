package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.pojo.DownloadRecord;
import com.jd.mallcoo.crm.mp.repository.dao.DownloadRecordMpMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

@Repository
public class DownloadRecordMpRepository extends ServiceImpl<DownloadRecordMpMapper, DownloadRecord> {
    @Resource
    private DownloadRecordMpMapper mapper;

    public List<DownloadRecord> getDownloadRecordListByTaskId(Long taskId) {
        LambdaQueryWrapper<DownloadRecord> queryWrapper = new QueryWrapper<DownloadRecord>().lambda();
        queryWrapper.eq(DownloadRecord::getExportTaskId, taskId);
        return mapper.selectList(queryWrapper);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public void insertDownloadRecord(DownloadRecord downloadRecord) {
        mapper.insert(downloadRecord);
    }
}
