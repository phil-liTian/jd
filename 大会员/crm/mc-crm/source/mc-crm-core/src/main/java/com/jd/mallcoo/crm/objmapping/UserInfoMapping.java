package com.jd.mallcoo.crm.objmapping;

import com.jd.mallcoo.crm.contract.response.dto.UserInfoChangeHistoryDTO;
import com.jd.mallcoo.crm.contract.response.dto.UserInfoChangeItemDTO;
import com.jd.mallcoo.crm.contract.response.dto.UserInfoDTO;
import com.jd.mallcoo.crm.pojo.UserInfo;
import com.jd.mallcoo.crm.pojo.UserInfoChangeHistory;
import com.jd.mallcoo.crm.pojo.UserInfoChangeItem;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.time.LocalDate;
import java.time.ZoneId;
import java.util.Date;
import java.util.List;

@Mapper
public interface UserInfoMapping {

    UserInfoMapping INSTANCE = Mappers.getMapper(UserInfoMapping.class);

    default LocalDate date2LocalDate(Date date) {
        if (date == null) {
            return null;
        }
        return date.toInstant().atZone(ZoneId.systemDefault()).toLocalDate();
    }

    default Date localDate2Date(LocalDate localDate) {
        if (localDate == null) {
            return null;
        }
        return Date.from(localDate.atTime(0, 0, 0).atZone(ZoneId.of("GMT+8")).toInstant());
    }

    UserInfoDTO toDTO(UserInfo source);

    UserInfo toEntity(UserInfoDTO dto);


    List<UserInfoChangeHistoryDTO> toChangeHistoryDtos(List<UserInfoChangeHistory> entities);

    List<UserInfoChangeItemDTO> toChangeItemsDtos(List<UserInfoChangeItem> entities);
}
