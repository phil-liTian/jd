package com.jd.mallcoo.crm.job.quartz;

import com.jd.mallcoo.crm.job.quartz.entity.Triggers;
import com.jd.mallcoo.crm.job.quartz.vo.JobAndTrigger;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.time.Instant;
import java.time.LocalDateTime;
import java.time.ZoneId;

/**
 * @author yuanchengman
 * @date 2022-09-22
 */
@Mapper
public interface JobMapping {
    JobMapping INSTANCE = Mappers.getMapper(JobMapping.class);

    JobAndTrigger toJobAndTrigger(Triggers item);

    default LocalDateTime timestamp2LocalDateTime(Long timestamp) {
        if (timestamp == null) {
            return null;
        }

        Instant instant = Instant.ofEpochMilli(timestamp);
        ZoneId zone = ZoneId.systemDefault();
        return LocalDateTime.ofInstant(instant, zone);
    }
}
