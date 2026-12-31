package com.jd.mallcoo.custom.core.repository.mongo.message;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.message.AMNotifySetting;
import org.aspectj.weaver.ast.Var;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author : penghaiqing3
 * @date : 2024/6/14 16:02
 * @desc : 文件描述
 */
@Repository
public class AMNotifySettingRepository  extends BaseRepository<AMNotifySetting> {

    /**
     * 有效的发送配置
     * @param mallID
     * @param mpUid
     * @return
     */
    public List<AMNotifySetting> getValidNotifySetting(Long mallID, Long mpUid) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and(DBConsts.BIZSTATUS).is(1)
                .and("notifyNode").is(1)
                .and("notifyRecipients.managerId").is(mpUid);
        List<AMNotifySetting> settingList = query(criteria);
        return settingList.stream().filter(e -> e.getPeriodType() == 1
                || (e.getPeriodType() == 2 && e.getStartTime().isBefore(LocalDateTime.now()) && e.getEndTime().isAfter(LocalDateTime.now()))).collect(Collectors.toList());
    }
}
