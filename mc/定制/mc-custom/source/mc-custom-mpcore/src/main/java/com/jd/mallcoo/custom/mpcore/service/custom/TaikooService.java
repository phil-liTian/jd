package com.jd.mallcoo.custom.mpcore.service.custom;

import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.context.AnalysisContext;
import com.alibaba.excel.event.AnalysisEventListener;
import com.jd.mallcoo.custom.common.enums.hj.TaskFormEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.FileUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.community.CommunityCircleDto;
import com.jd.mallcoo.custom.mp.contract.dto.yidigang.ImportWhiteUserRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.extData.UserInfoExcelDto;
import com.jd.mallcoo.custom.mp.contract.request.taikoo.*;
import com.jd.mallcoo.custom.mp.contract.response.taikoo.GetVIPDoorConfigRes;
import com.jd.mallcoo.custom.mp.contract.response.taikoo.GetVIPDoorRecordRes;
import com.jd.mallcoo.custom.mp.contract.response.taikoo.OneIdUserRelationDto;
import com.jd.mallcoo.custom.mp.contract.response.taikoo.TaikooMemberSyncRes;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetUserRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.PostUserRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.ProvincialAreasModel;
import com.jd.mallcoo.custom.mpcore.client.user.dto.UserPostCModel;
import com.jd.mallcoo.custom.mpcore.repository.mongo.OrderConciseOperateLogRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo.OneIdUserRelationRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo.TaikooMemberSynchronizeRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo.VIPDoorConfigRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.taikoo.VIPDoorRecordRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.EasyExcelUtils;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.data.EXTHJBindCarInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.data.EXTHJUserInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.shangjia.PlateNoBindingConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.OneIdUserRelation;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.TaikooLiVIPOpenDoorConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.TaikooMemberSynchronize;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.multipart.MultipartFile;

import java.io.IOException;
import java.io.InputStream;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.concurrent.CompletableFuture;
import java.util.regex.Pattern;

@Service
public class TaikooService extends ServiceBase {
    private static final int UPDATE_BATCH_SIZE = 10;


    @Autowired
    private ClientUser clientUser;
    @Autowired
    private TaikooMemberSynchronizeRepository taikooMemberSynchronizeRepository;
    @Autowired
    private VIPDoorConfigRepository vipDoorConfigRepository;
    @Autowired
    private VIPDoorRecordRepository recordRepository;
    @Autowired
    private OrderConciseOperateLogRepository operateLogRepository;
    @Autowired
    private OneIdUserRelationRepository oneIdUserRelationRepository;
    /* 获取 积分规则 列表*/
    public BizResult<Pager<TaikooMemberSyncRes>> getMemberSyncRecordList(MemberSyncRecordListReq request){
        Pager<TaikooMemberSyncRes> pageInfo = taikooMemberSynchronizeRepository.qryMemberSyncRecordPage(request);
        return new BizResult<>(pageInfo);
    }

    /* 获取 门禁 列表*/
    public BizResult<Pager<GetVIPDoorConfigRes>> getDoorConfigList(DoorConfigListReq request){
        Pager<GetVIPDoorConfigRes> pageInfo = vipDoorConfigRepository.qryDoorConfigPage(request);
        return new BizResult<>(pageInfo);
    }

    /* 保存 门禁 */
    public BizResult<Boolean> updateDoorConfig(UpdateDoorConfigReq request){

        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("DoorID").is(request.getDoorID()).and(DBConsts.ID).ne(request.getId());
        var configList = vipDoorConfigRepository.query(criteria);
        if(!CollectionUtils.isEmpty(configList)){
            throw new BizException(0, "当前门唯一编号已存在");
        }

        //实体构建
        TaikooLiVIPOpenDoorConfig entity = ModelConverterUtil.toVo(request, TaikooLiVIPOpenDoorConfig.class);
        entity = entity.CreateEntity(true);
        entity.setId(request.getId());
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        //修改或新增
        TaikooLiVIPOpenDoorConfig globalConfigSaveOrUpdate = vipDoorConfigRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>(true);
    }


    /* 删除 门禁 */
    public BizResult<Boolean> deleteDoorConfig(IdRequest request){

        TaikooLiVIPOpenDoorConfig entity = TaikooLiVIPOpenDoorConfig.CreateEntity(TaikooLiVIPOpenDoorConfig.class);
        entity.setId(request.getId());
        entity.setIsDel(true);
        defaualVal(entity);

        vipDoorConfigRepository.updateById(entity);
        return new BizResult<>(true);
    }


    /* 获取 开门记录 列表*/
    public BizResult<Pager<GetVIPDoorRecordRes>> getOpenRecordList(DoorRecordListReq request){
        Pager<GetVIPDoorRecordRes> pageInfo = recordRepository.qryDoorRecordPage(request);
        return new BizResult<>(pageInfo);
    }

    /**
     * 获取订单日志
     */
    public List<OperateLogDto> getRecordLogs(IdRequest request) {
        Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        var record = recordRepository.queryOne(whereCriteria);
        if (record == null) {
            throw new BizException(0, "订单不存在");
        }
        return ModelConverterUtil.toVos(record.getLogs(), OperateLogDto.class);
    }


    //region 处理数据

    public Boolean importWhiteUser(InputStream inputStream, Long mallID) {

        CompletableFuture.runAsync(()->{

            java.util.concurrent.atomic.AtomicInteger counter = new java.util.concurrent.atomic.AtomicInteger();

            try{
                EasyExcel.read(inputStream, TaikooUserInfoExcelDto.class, new AnalysisEventListener<TaikooUserInfoExcelDto>() {

                    @Override
                    public void invoke(TaikooUserInfoExcelDto dataItem, AnalysisContext analysisContext) {
                        counter.incrementAndGet();

                        if (!StringUtils.isEmpty(dataItem.getMobile())) {
                            try {
                                //region 查询用户信息
                                var user = clientUser.getUser(new GetUserRequest(mallID, dataItem.getMobile()));
                                //表示成功
                                if (user.getCode()==1)
                                {
                                    Map<String, String> map = new HashMap<>();
                                    map.put("Birthday", "");
                                    map.put("ProvincialAreas", "");

                                    PostUserRequest postUserRequest = new PostUserRequest();
                                    postUserRequest.setUserInfo(JsonUtil.obj2String(map));
                                    UserPostCModel userPostCModel = new UserPostCModel();
                                    userPostCModel.setMallID(mallID);
                                    userPostCModel.setMobile(dataItem.getMobile());
                                    userPostCModel.setID(user.getData().getId());
                                    userPostCModel.setBusinessSourceID(20023);
                                    userPostCModel.setBusinessSourceData(String.format("%s会员信息同步", ""));
                                    postUserRequest.setUserPostCModel(userPostCModel);
                                    var response = clientUser.postUser(postUserRequest);
                                    if (response.getCode() != 1 || response.getData() == null) {
                                        throw new BizException(-7, response.getMessage());
                                    }

                                }else {
                                    throw new BizException(user.getCode(), user.getMessage());
                                }
                                //endregion

                            } catch (Exception exception) {
                                var log = new ConciseOperateLog(getCurrUser().getId(), dataItem.getMobile(), LocalDateTime.now(), String.format("查询用户失败：%s", exception.getMessage()));
                                operateLogRepository.save(mallID, dataItem.getMobile(), TaikooUserInfoExcelDto.class.getName(), log);
                            }
                        }

                    }

                    @Override
                    public void doAfterAllAnalysed(AnalysisContext analysisContext) {
                        // 所有数据解析完成，执行保存操作
                    }
                }).sheet(0).doRead();

            }catch (Exception exception){
                var log = new ConciseOperateLog(getCurrUser().getId(), String.valueOf(mallID), LocalDateTime.now(), String.format("读取文件失败：%s", exception.getMessage()));
                operateLogRepository.save(mallID, DateTimeUtil.getTimeOfNow(), TaikooUserInfoExcelDto.class.getName(), log);
            }
        });

        return true;
    }


    /**
     * 更新省市区 数据
     */
    public Boolean updateDataProvincialAreas(Long mallID) {

        CompletableFuture.runAsync(()->{

            //当前商场绑卡总数
            Criteria totalCountCriteria = Criteria.where(DBConsts.MAll_ID).is(mallID).and("Province").is("山西省").and("City").is("太原市").and("Districts").is("迎泽区");
            long totalCount = taikooMemberSynchronizeRepository.count(totalCountCriteria);
            if(totalCount > 0){

                var totalPage = totalCount/UPDATE_BATCH_SIZE + 1;
                for (int i = 1; i <= totalPage; i++) {

                    var memberSynchronizePager = taikooMemberSynchronizeRepository.getPage(i, UPDATE_BATCH_SIZE, totalCountCriteria, TaikooMemberSynchronize.class);
                    if(!memberSynchronizePager.getData().isEmpty()) {
                        for (var memberSynchronizeInfo : memberSynchronizePager.getData()){
                            try {
                                //region 查询用户信息
                                var user = clientUser.getUser(new GetUserRequest(memberSynchronizeInfo.getMallid(), null, memberSynchronizeInfo.getUserID()));
                                //表示成功
                                if (user.getCode()==1)
                                {
                                    //验证现有 省市区
                                    if(StringUtils.isNotEmpty(user.getData().getProvincialAreas())){
                                        ProvincialAreasModel provincialAreasModel = JsonUtil.string2Obj(user.getData().getProvincialAreas(), ProvincialAreasModel.class);
                                        if(provincialAreasModel != null && provincialAreasModel.Province.equals(memberSynchronizeInfo.getProvince())
                                                && provincialAreasModel.City.equals(memberSynchronizeInfo.getCity())
                                                && provincialAreasModel.Districts.equals(memberSynchronizeInfo.getDistricts())){

                                            Map<String, String> map = new HashMap<>();
                                            map.put("ProvincialAreas", "");
                                            PostUserRequest postUserRequest = new PostUserRequest();
                                            postUserRequest.setUserInfo(JsonUtil.obj2String(map));
                                            UserPostCModel userPostCModel = new UserPostCModel();
                                            userPostCModel.setMallID(mallID);
                                            userPostCModel.setID(user.getData().getId());
                                            userPostCModel.setBusinessSourceID(20023);
                                            userPostCModel.setBusinessSourceData(String.format("%s会员信息同步", ""));
                                            postUserRequest.setUserPostCModel(userPostCModel);
                                            var response = clientUser.postUser(postUserRequest);
                                            if (response.getCode() != 1 || response.getData() == null) {
                                                throw new BizException(-7, response.getMessage());
                                            }
                                        }
                                    }

                                }else {
                                    throw new BizException(user.getCode(), user.getMessage());
                                }
                                //endregion

                            } catch (Exception exception) {
                                var log = new ConciseOperateLog(getCurrUser().getId(), memberSynchronizeInfo.getMobile(), LocalDateTime.now(), String.format("查询用户失败：%s", exception.getMessage()));
                                operateLogRepository.save(memberSynchronizeInfo.getMallid(), memberSynchronizeInfo.getMobile(), TaikooUserInfoExcelDto.class.getName(), log);
                            }
                        }
                    }
                }
            }
        });

        return true;
    }
    //endregion

    public Pager<OneIdUserRelationDto> oneIdList(OneIdUserRelationRequest request){
        var where = Criteria.where("virtualMallId").is(request.getMallID());
        if (!StringUtils.isEmpty(request.getMobile())) {
            where = where.and("mobile").is(request.getMobile());
        }
        if (!StringUtils.isEmpty(request.getProjectName())) {
            Pattern pattern = Pattern.compile("^.*" + request.getProjectName() + ".*$", Pattern.CASE_INSENSITIVE);
            where = where.and("projectName").regex(pattern);
        }
        if (request.getProjectUid() != null) {
            where = where.and("projectUId").is(request.getProjectUid());
        }
        if (request.getStatus() != null) {
            where = where.and("status").is(request.getStatus());
        }
        if (request.getCorrelationStartTime() != null && request.getCorrelationEndTime() != null) {
            where = where.and("correlationTime")
                    .gt(request.getCorrelationStartTime())
                    .lt(request.getCorrelationEndTime());
        }
        return   oneIdUserRelationRepository.getPage(request.getPageIndex(), request.getPageSize(), where, OneIdUserRelationDto.class, DBConsts.CREATE_TIME, null);
    }

    public Boolean unbindOneId(BaseIdRequest request){
        OneIdUserRelation oneIdUserRelation = oneIdUserRelationRepository.queryOne(Criteria.where(DBConsts.ID)
                .is(request.getId())
                .and("virtualMallId").is(request.getMallID()));
        if(oneIdUserRelation == null)
            throw new BizException("绑定关系不存在");
        oneIdUserRelation = oneIdUserRelation.CreateEntity();
        oneIdUserRelation.setStatus(0);
        oneIdUserRelation.setUnbindTime(LocalDateTime.now());
        defaualVal(oneIdUserRelation);
        oneIdUserRelationRepository.saveEntity(oneIdUserRelation);
        return true;
    }


}
