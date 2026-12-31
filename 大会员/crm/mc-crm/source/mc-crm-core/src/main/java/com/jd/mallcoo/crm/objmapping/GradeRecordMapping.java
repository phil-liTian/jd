package com.jd.mallcoo.crm.objmapping;

import com.jd.mallcoo.crm.common.utils.BooleanIntegerMapper;
import com.jd.mallcoo.crm.contract.response.dto.GradeRecordDTO;
import com.jd.mallcoo.crm.pojo.GradeRecord;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.ZoneId;
import java.util.Date;
import java.util.List;

/**
 * @author zzc
 * 升降级记录对象转换
 */
@Mapper(uses = BooleanIntegerMapper.class)
public interface GradeRecordMapping {

    GradeRecordMapping INSTANCE = Mappers.getMapper(GradeRecordMapping.class);

    default Date localDate2Date(LocalDate localDate) {
        if (localDate == null) {
            return null;
        }
        return Date.from(localDate.atTime(0, 0, 0).atZone(ZoneId.of("GMT+8")).toInstant());
    }

    default Date localDateTime2Date(LocalDateTime localDateTime) {
        if (localDateTime == null) {
            return null;
        }
        return Date.from(localDateTime.atZone(ZoneId.of("GMT+8")).toInstant());
    }

    /**
     * convert to DTO
     *
     * @param list
     * @return
     */
    List<GradeRecordDTO> toDTO(List<GradeRecord> list);

    GradeRecordDTO toDTO(GradeRecord gradeRecord);
}
