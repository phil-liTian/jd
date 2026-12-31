package com.jd.mallcoo.custom.mpcore.repository.mongo.hj;

import com.jd.mallcoo.custom.common.enums.hj.ServiceTypeEnum;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.huiju.ExportRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.huiju.ExportRecordRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.ExportRecord;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 荟聚导出记录
 */
@Repository
public class ExportRecordRepository extends BaseRepository<ExportRecord> {

    /**
     * 分页获取数据
     * @param request
     * @return
     */
    public Pager<ExportRecordDto> getExportRecordList(ExportRecordRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if(request.getServiceType()!=null){
            criteria.and("ServiceType").is(request.getServiceType());
        }
        Criteria cri=null;
        if(request.getTimeStart()!=null) {
            cri=Criteria.where(DBConsts.CREATE_TIME).gte(request.getTimeStart());
        }
        if(request.getTimeEnd()!=null){
            if(cri==null){
                cri=Criteria.where(DBConsts.CREATE_TIME).lt(request.getTimeEnd());
            }else{
                cri.lt(request.getTimeEnd());
            }
        }
        if(cri!=null){
            criteria.andOperator(cri);
        }
        Query query = new Query(criteria);
        long totalCount = mongoTemplate.count(query, ExportRecord.class);
        query.skip((request.getPageIndex() - 1) * request.getPageSize());
        query.limit(request.getPageSize());
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        List<ExportRecord> list = mongoTemplate.find(query, ExportRecord.class);
        var dto = ModelConverterUtil.toVos(list, ExportRecordDto.class);
        return new Pager<ExportRecordDto>(request.getPageIndex(), request.getPageSize(), totalCount, dto);
    }

    /**
     * 保存记录
     * @return
     */
    public ExportRecord saveExportRecord(ServiceTypeEnum type,long mallId,String data,List<String> exportField){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        ExportRecord record=ExportRecord.CreateEntity(ExportRecord.class);
        record.setCreateTime(LocalDateTime.now());
        record.setCreatorId(currentUser.getId());
        record.setCreator(currentUser.getName());
        record.setUpdateTime(LocalDateTime.now());
        record.setUpdatorId(currentUser.getId());
        record.setUpdator(currentUser.getName());
        record.setMallid(mallId);
        record.setServiceType(type.getCode());
        record.setExportSearchData(data);
        record.setExportField(exportField);
         return this.saveEntity(record);
    }

    /**
     * 保存记录
     * @return
     */
    public ExportRecord saveExportRecord(int typeCode,long mallId,String data,List<String> exportField){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        ExportRecord record=ExportRecord.CreateEntity(ExportRecord.class);
        record.setCreateTime(LocalDateTime.now());
        record.setCreatorId(currentUser.getId());
        record.setCreator(currentUser.getName());
        record.setUpdateTime(LocalDateTime.now());
        record.setUpdatorId(currentUser.getId());
        record.setUpdator(currentUser.getName());
        record.setMallid(mallId);
        record.setServiceType(typeCode);
        record.setExportSearchData(data);
        record.setExportField(exportField);
        return this.saveEntity(record);
    }
    public List<String> getExportFieldList(int serviceType,long mallId){
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("CreatorID").is(currentUser.getId()).and("ServiceType").is(serviceType);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        ExportRecord record = mongoTemplate.findOne(query, ExportRecord.class);
        if(record!=null&& !CollectionUtils.isEmpty(record.getExportField())){
           return  record.getExportField();
        }
        return  new ArrayList<>();
    }
}
