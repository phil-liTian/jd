package com.jd.mallcoo.crm.repository;

import com.jd.mallcoo.crm.pojo.MemberUpdeTask;
import com.jd.mallcoo.crm.repository.dao.MemberUpdeTaskMapper;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.time.LocalDateTime;

@Service
public class MemberUpDeTaskRepository {
    @Resource
    private MemberUpdeTaskMapper mapper;

    public int update(long id, int runNumber, String errMessage, int syncState) {
        MemberUpdeTask updateDto = new MemberUpdeTask();
        updateDto.setId(id);
        updateDto.setRunNumber(runNumber);
        updateDto.setErrMessage(errMessage);
        updateDto.setSyncState(syncState);
        updateDto.setUpdateTime(LocalDateTime.now());

        return mapper.updateById(updateDto);
    }

    public int insert(MemberUpdeTask task) {
        return mapper.insert(task);
    }
}
