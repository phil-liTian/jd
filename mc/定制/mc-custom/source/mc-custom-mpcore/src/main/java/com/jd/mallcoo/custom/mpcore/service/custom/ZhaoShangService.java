package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.date.DateTime;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.dto.zhaoshang.AgreementAutoRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.zhaoshang.BaseDoorConfigDto;
import com.jd.mallcoo.custom.mp.contract.dto.zhaoshang.DoorConfigDto;
import com.jd.mallcoo.custom.mp.contract.dto.zhaoshang.OpenDoorRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.zhaoshang.AgreementAutoRecordPageRequest;
import com.jd.mallcoo.custom.mp.contract.request.zhaoshang.OpenDoorRecordPageRequest;
import com.jd.mallcoo.custom.mp.contract.request.zhaoshang.UpdateDoorConfigRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.zhaoshang.AgreementAutoRecordRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.zhaoshang.DoorConfigRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.zhaoshang.OpenDoorRecordRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.CommonUploadUtil;
import com.jd.mallcoo.custom.mpcore.utils.ExcelUtil;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhaoshang.DoorConfig;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-04-17
 */
@Service
public class ZhaoShangService extends ServiceBase {

    @Autowired
    private DoorConfigRepository accessControlConfigRepository;

    @Autowired
    private OpenDoorRecordRepository openDoorRecordRepository;

    @Autowired
    private AgreementAutoRecordRepository agreementAutoRecordRepository;

    @Autowired
    private CommonUploadUtil commonUploadUtil;

    /**
     * 获取配置
     *
     * @param request
     * @return
     */
    public BizResult<List<DoorConfigDto>> getConfigList(BaseMallIDRequest request) {
        var configs = accessControlConfigRepository.getConfigList(request.getMallID());
        return new BizResult(ModelConverterUtil.toVos(configs, DoorConfigDto.class));
    }

    /**
     * 更新配合
     *
     * @return
     */
    public BizResult updateConfig(UpdateDoorConfigRequest request) {
        var model = ModelConverterUtil.toVo(request, DoorConfig.class);
        defaualVal(model);
        model.setMallid(request.getMallID());
        if (model.getId() <= 0) {
            accessControlConfigRepository.saveEntity(model);
        } else {
            model= accessControlConfigRepository.updateConfig(model);
        }
        if(model==null||model.getId()<=0){
            return new BizResult(0,"更新失败");
        }
        return new BizResult(model);
    }

    /**
     * 获取配置
     * @param request
     * @return
     */
    public BizResult getConfig(BaseIdRequest request) {
        var model = accessControlConfigRepository.getConfig(request.getMallID(), request.getId());
        return new BizResult(ModelConverterUtil.toVo(model, DoorConfigDto.class));
    }

    /**
     *分页获取授权信息
     * @param request
     * @return
     */
    public BizResult<Pager<AgreementAutoRecordDto>> getAgreementAutoRecordPage(AgreementAutoRecordPageRequest request) {

        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        var now= LocalDateTime.now();
        if(request.getConfigId()!=null){
            criteria.and("ConfigId").is(request.getConfigId());
        }
        if (request.getTimeStart() != null&&request.getTimeEnd()!=null) {
            criteria.and("CreateTime").gte(request.getTimeStart()).lt(request.getTimeEnd());
        }else if(request.getTimeStart() != null){
            criteria.andOperator(Criteria.where("CreateTime").gte(request.getTimeStart()));
        }else if(request.getTimeEnd()!=null){
            criteria.andOperator(Criteria.where("CreateTime").lt(request.getTimeEnd()));
        }
        if(StringUtils.isNotEmpty(request.getKeyWord())){
            criteria=criteria.orOperator(Criteria.where("Mobile").is(request.getKeyWord()),Criteria.where("CardNo").is(request.getKeyWord()));
        }
        var model = agreementAutoRecordRepository.getPage(request.getPageIndex(), request.getPageSize(),criteria,AgreementAutoRecordDto.class,"CreateTime");
        return new BizResult(model);
    }

    /**
     *分页获取开门记录
     * @return
     */
    public BizResult<Pager<OpenDoorRecordDto>>  getOpenDoorRecordPage(OpenDoorRecordPageRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var now= LocalDateTime.now();
        if(request.getConfigId()!=null){
            criteria.and("ConfigId").is(request.getConfigId());
        }
        if (request.getTimeStart() != null&&request.getTimeEnd()!=null) {
            criteria.and("CreateTime").gte(request.getTimeStart()).lt(request.getTimeEnd());
        }else if(request.getTimeStart() != null){
            criteria.andOperator(Criteria.where("CreateTime").gte(request.getTimeStart()));
        }else if(request.getTimeEnd()!=null){
            criteria.andOperator(Criteria.where("CreateTime").lt(request.getTimeEnd()));
        }
        if(StringUtils.isNotEmpty(request.getKeyWord())){
            criteria=criteria.orOperator(Criteria.where("Mobile").is(request.getKeyWord()),Criteria.where("CardNo").is(request.getKeyWord()));
        }
        var model = openDoorRecordRepository.getPage(request.getPageIndex(), request.getPageSize(),criteria, OpenDoorRecordDto.class,DBConsts.ID);
        return new BizResult(model);
    }

    /**
     * 获取下拉配置
     * @param request
     * @return
     */
    public BizResult<List<BaseDoorConfigDto>> getSelectConfigList(BaseMallIDRequest request) {
        var configs = accessControlConfigRepository.getSelectConfigList(request.getMallID());
        return new BizResult(ModelConverterUtil.toVos(configs, BaseDoorConfigDto.class));
    }

    /**
     * 导出开门记录
     * @param request
     * @return
     */
    public  BizResult exportOpenDoorRecord(OpenDoorRecordPageRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and(DBConsts.IS_DEL).ne(true);
        if(request.getConfigId()!=null){
            criteria.and("ConfigId").is(request.getConfigId());
        }
        if (request.getTimeStart() != null&&request.getTimeEnd()!=null) {
            criteria.and("CreateTime").gte(request.getTimeStart()).lt(request.getTimeEnd());
        }else if(request.getTimeStart() != null){
            criteria.andOperator(Criteria.where("CreateTime").gte(request.getTimeStart()));
        }else if(request.getTimeEnd()!=null){
            criteria.andOperator(Criteria.where("CreateTime").lt(request.getTimeEnd()));
        }
        if(StringUtils.isNotEmpty(request.getKeyWord())){
            criteria=criteria.orOperator(Criteria.where("Mobile").is(request.getKeyWord()),Criteria.where("CardNo").is(request.getKeyWord()));
        }
        var list= ModelConverterUtil.toVos(openDoorRecordRepository.query(criteria),OpenDoorRecordDto.class);
        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(getCurrUser().getId());
        addExportRequest.setUserName(getCurrUser().getName());
        addExportRequest.setMallID(request.getMallID());
        addExportRequest.setExportType(20111);
        addExportRequest.setFilterExp(JsonUtil.obj2String(request));
        addExportRequest.setGroupID(0L);
        commonUploadUtil.exportExcel(list, addExportRequest,
                "开门记录" + DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx",
                ExcelUtil.XLSX, OpenDoorRecordDto.class);
        return new BizResult<>();
    }

    /**
     * 导出授权记录
     * @param request
     * @return
     */
    public  BizResult exportAgreementAutoRecord(AgreementAutoRecordPageRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var now= LocalDateTime.now();
        if(request.getConfigId()!=null){
            criteria.and("ConfigId").is(request.getConfigId());
        }
        if (request.getTimeStart() != null&&request.getTimeEnd()!=null) {
            criteria.and("CreateTime").gte(request.getTimeStart()).lt(request.getTimeEnd());
        }else if(request.getTimeStart() != null){
            criteria.andOperator(Criteria.where("CreateTime").gte(request.getTimeStart()));
        }else if(request.getTimeEnd()!=null){
            criteria.andOperator(Criteria.where("CreateTime").lt(request.getTimeEnd()));
        }
        if(StringUtils.isNotEmpty(request.getKeyWord())){
            criteria=criteria.orOperator(Criteria.where("Mobile").is(request.getKeyWord()),Criteria.where("CardNo").is(request.getKeyWord()));
        }
        var list= ModelConverterUtil.toVos(agreementAutoRecordRepository.query(criteria),AgreementAutoRecordDto.class);
        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(getCurrUser().getId());
        addExportRequest.setUserName(getCurrUser().getName());
        addExportRequest.setMallID(request.getMallID());
        addExportRequest.setExportType(20112);
        addExportRequest.setFilterExp(JsonUtil.obj2String(request));
        addExportRequest.setGroupID(0L);
        commonUploadUtil.exportExcel(list, addExportRequest,
                "授权记录" + DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx",
                ExcelUtil.XLSX, AgreementAutoRecordDto.class);
        return new BizResult<>();
    }
}
