package com.jd.mallcoo.cardvoucher.mp.service.objmapping;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.audit.AuditRecordModel;
import com.jd.mallcoo.cardvoucher.entity.auditrule.AuditRuleRecord;
import org.mapstruct.Mapper;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface AuditRecordMapping {
    AuditRecordMapping INSTANCE = getMapper(AuditRecordMapping.class);

    AuditRecordModel toModel(AuditRuleRecord entity);
}
