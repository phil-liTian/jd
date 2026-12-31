package com.jd.mallcoo.crm.mp.objmapping;

import com.baomidou.mybatisplus.core.metadata.IPage;
import com.jd.mallcoo.crm.mp.contract.request.GetGradeCommentConfigListRequest;
import com.jd.mallcoo.crm.mp.contract.request.GetGradeWhiteListPageRequest;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusHistoryUserAuditDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.GradeCommentConfigDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.GetGradeCommentConfigListParam;
import com.jd.mallcoo.crm.mp.domain.GetGradeWhiteListPageParam;
import com.jd.mallcoo.crm.pojo.BonusHistoryUser;
import com.jd.mallcoo.crm.pojo.GradeCommentConfig;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2023-02-13
 */
@Mapper
public interface GradeCommentMapping {
    GradeCommentMapping INSTANCE = Mappers.getMapper(GradeCommentMapping.class);


    GradeCommentConfigDTO toGradeCommentConfigDTO(GradeCommentConfig item);

    List<GradeCommentConfigDTO> toGradeCommentConfigDTOs(List<GradeCommentConfig> items);

    GetGradeCommentConfigListParam toPageParam(GetGradeCommentConfigListRequest request);
}
