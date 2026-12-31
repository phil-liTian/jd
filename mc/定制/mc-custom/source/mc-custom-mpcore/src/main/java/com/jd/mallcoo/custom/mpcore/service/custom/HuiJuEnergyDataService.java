package com.jd.mallcoo.custom.mpcore.service.custom;

import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.context.AnalysisContext;
import com.alibaba.excel.event.AnalysisEventListener;
import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.enums.hj.*;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.FileUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.response.hjenergy.SceneCarbonRes;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.member.BonusChangeImportDto;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.*;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.extData.CertificateRecordExcelDto;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.extData.ChangeRecordExcelDto;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.extData.UserInfoExcelDto;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.extData.UserRankExcelDto;
import com.jd.mallcoo.custom.mp.contract.request.shangjia.ImportPlateNoReq;
import com.jd.mallcoo.custom.mp.contract.request.shangjia.PlateNoExcelDto;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.*;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.mpcore.client.paycenter.ClientPay;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.AnyRequest;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.ThirdApi;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetUserRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.OrderConciseOperateLogRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.hj.energy.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.hj.energy.data.*;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.RedisUtils;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.CommonUploadUtil;
import com.jd.mallcoo.custom.mpcore.utils.ExcelUtil;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.ShopInfo;
import com.jd.mallcoo.custom.pojo.mongo.bonus.BonusChangeBatch;
import com.jd.mallcoo.custom.pojo.mongo.bonus.BonusChangeRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.community.CommunityArticle;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.data.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.hj_lease.HJLeaseOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.shangjia.PlateNoBindingRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.TaikooMemberSynchronize;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.apache.poi.ss.formula.functions.T;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.RequestBody;

import java.io.File;
import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;
import java.util.stream.StreamSupport;

@Service
public class HuiJuEnergyDataService extends ServiceBase {
    private static final int BATCH_SIZE = 100;
    private static final int UPDATE_BATCH_SIZE = 10;

    @Autowired
    ClientUser clientUser;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private CommonUploadUtil commonUploadUtil;
    @Autowired
    private ExtHJUserInfoRepository extHJUserInfoRepository;
    @Autowired
    private ExtHJUserRankRepository extHJUserRankRepository;
    @Autowired
    private ExtHJChangeRecordRepository extHJChangeRecordRepository;
    @Autowired
    private ExtHJCerRecordRepository extHJCerRecordRepository;
    @Autowired
    private ExtHJBindCarInfoRepository extHJBindCarInfoRepository;
    @Autowired
    private OrderConciseOperateLogRepository operateLogRepository;

    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    @Autowired
    private HJGreenEnergyConfigRepository greenEnergyConfigRepository;
    @Autowired
    private HJTaskConfigRepository taskConfigRepository;
    @Autowired
    private HJTaskProgressRepository taskProgressRepository;
    @Autowired
    private HJExchangeOrderRepository exchangeDetailRepository;
    @Autowired
    private HJEnergyDetailRepository energyDetailRepository;
    @Autowired
    private HJCarbonDetailRepository carbonDetailRepository;
    @Autowired
    private HJUserEnergyRepository userEnergyRepository;

    //猫酷发碳 单位 kg
    private static final Double BRING_CAP_SCENE_CARBON = 0.0948;
    private static final Double WALKING_SCENE_CARBON = 0.0001666;//0.7 * 0.238 / 1000;;

    //region 导入绿能数据
    /**
     * 导入一期绿能数据
     */
    public BizResult<Boolean> importUpdateData(ImportEnergyDataReq request){
        if(StringUtils.isEmpty(request.getFileUrl()) || StringUtils.isEmpty(request.getFileName()) || request.getDataType() == 0){
            throw new BizException(-2, "参数异常");
        }

        CompletableFuture.runAsync( () -> {
//                asyncService.asyncDo(() -> {
            //region 下载
            String localFile = "";
            try {
                localFile = FileUtil.downloadHttpUrl(request.getFileUrl(), "EXTHuiJuEnergyDataTemp/".concat(String.valueOf(request.getMallID())), request.getFileName());
            } catch (Exception ex) {
                var log = new ConciseOperateLog(getCurrUser().getId(), request.getFileName(), LocalDateTime.now(), String.format("下载失败：%s", ex.getMessage()));
                operateLogRepository.save(request.getMallID(), DateTimeUtil.getTimeOfNow(), EXTHJUserInfo.class.getName(), log);
                throw new BizException(0, "执行失败：".concat(ex.getMessage()));
            }
            //endregion

            switch (request.getDataType()){
                case 1:
                    importUserInfoData(localFile);
                    break;
                case 2:
                    importUserRankData(localFile);
                    break;
                case 3:
                    importChangeRecordData(localFile);
                    break;
                case 4:
                    importCertificateRecordData(localFile);
                    break;
            }
        });

        //endregion
        return new BizResult<>(true);
    }

    public void importUserInfoData(String localFile){

        java.util.concurrent.atomic.AtomicInteger counter = new java.util.concurrent.atomic.AtomicInteger();

        try{
            EasyExcel.read(localFile, UserInfoExcelDto.class, new AnalysisEventListener<UserInfoExcelDto>() {
                /**
                 * 单次缓存的数据量
                 */
                public static final int BATCH_COUNT = 100;
                /**
                 * 临时存储集合
                 */
                private List<EXTHJUserInfo> batchList = new ArrayList<>();

                @Override
                public void invoke(UserInfoExcelDto dataItem, AnalysisContext analysisContext) {
                    counter.incrementAndGet();

                    if (!StringUtils.isEmpty(dataItem.getPhone()) && !StringUtils.isEmpty(dataItem.getOpenID())
                            && !StringUtils.isEmpty(dataItem.getActivityID()) && !StringUtils.isEmpty(dataItem.getMallId())) {
                        try {
                            EXTHJUserInfo nowRecord = EXTHJUserInfo.CreateEntity(EXTHJUserInfo.class);
                            nowRecord.setMobile(dataItem.getPhone());
                            nowRecord.setMallid(Long.valueOf(dataItem.getMallId()));
                            nowRecord.setActivationTime(dataItem.getFirstTime());
                            nowRecord.setActivityID(dataItem.getActivityID());
                            nowRecord.setOpenID(dataItem.getOpenID());
                            nowRecord.setCreateTime(LocalDateTime.now());
                            batchList.add(nowRecord);
                        } catch (Exception exception) {
                            var log = new ConciseOperateLog(getCurrUser().getId(), dataItem.getOpenID(), LocalDateTime.now(), String.format("进表失败：%s", exception.getMessage()));
                            operateLogRepository.save(Long.valueOf(dataItem.getActivityID()), dataItem.getOpenID(), EXTHJUserInfo.class.getName(), log);
                        }
                    }

                    if (batchList.size() >= BATCH_COUNT) {
                        // 批量保存
                        extHJUserInfoRepository.batchSaveEntity(batchList);
                        batchList.clear();
                    }
                }

                @Override
                public void doAfterAllAnalysed(AnalysisContext analysisContext) {
                    // 所有数据解析完成，执行保存操作
                    if (batchList.size() > 0)
                        extHJUserInfoRepository.batchSaveEntity(batchList);
                    batchList.clear();

                    FileUtil.deleteFile(localFile);
                }
            }).sheet(0).doRead();

        }catch (Exception exception){
            var log = new ConciseOperateLog(getCurrUser().getId(), localFile, LocalDateTime.now(), String.format("读取文件失败：%s", exception.getMessage()));
            operateLogRepository.save(10008L, DateTimeUtil.getTimeOfNow(), EXTHJUserInfo.class.getName(), log);
        }

    }

    public void importUserRankData(String localFile){
        java.util.concurrent.atomic.AtomicInteger counter = new java.util.concurrent.atomic.AtomicInteger();

        try{
            EasyExcel.read(localFile, UserRankExcelDto.class, new AnalysisEventListener<UserRankExcelDto>() {
                /**
                 * 单次缓存的数据量
                 */
                public static final int BATCH_COUNT = 100;
                /**
                 * 临时存储集合
                 */
                private List<EXTHJUserRank> batchList = new ArrayList<>();

                @Override
                public void invoke(UserRankExcelDto dataItem, AnalysisContext analysisContext) {
                    counter.incrementAndGet();

                    if (!StringUtils.isEmpty(dataItem.getActivityID()) && !StringUtils.isEmpty(dataItem.getOpenID())) {
                        try {
                            EXTHJUserRank nowRecord = EXTHJUserRank.CreateEntity(EXTHJUserRank.class);
                            nowRecord.setActivityID(dataItem.getActivityID());
                            nowRecord.setOpenID(dataItem.getOpenID());
                            nowRecord.setTotalValue(Long.valueOf(dataItem.getTotalValue()));
                            nowRecord.setRemainingValue(Long.valueOf(dataItem.getRemainingValue()));
                            nowRecord.setUsingValue(Long.valueOf(dataItem.getUsingValue()));
                            nowRecord.setCreateTime(LocalDateTime.now());
                            batchList.add(nowRecord);
                        } catch (Exception exception) {
                            var log = new ConciseOperateLog(getCurrUser().getId(), dataItem.getOpenID(), LocalDateTime.now(), String.format("进表失败：%s", exception.getMessage()));
                            operateLogRepository.save(Long.valueOf(dataItem.getActivityID()), dataItem.getOpenID(), EXTHJUserRank.class.getName(), log);
                        }
                    }
                    if (batchList.size() >= BATCH_COUNT) {
                        // 批量保存
                        extHJUserRankRepository.batchSaveEntity(batchList);
                        batchList.clear();
                    }
                }
                @Override
                public void doAfterAllAnalysed(AnalysisContext analysisContext) {
                    // 所有数据解析完成，执行保存操作
                    if (batchList.size() > 0)
                        extHJUserRankRepository.batchSaveEntity(batchList);
                    batchList.clear();
                    FileUtil.deleteFile(localFile);
                }
            }).sheet(0).doRead();

        }catch (Exception exception){
            var log = new ConciseOperateLog(getCurrUser().getId(), localFile, LocalDateTime.now(), String.format("读取文件失败：%s", exception.getMessage()));
            operateLogRepository.save(10008L, DateTimeUtil.getTimeOfNow(), EXTHJUserInfo.class.getName(), log);
        }
    }

    public void importChangeRecordData(String localFile){
        java.util.concurrent.atomic.AtomicInteger counter = new java.util.concurrent.atomic.AtomicInteger();

        try{
            EasyExcel.read(localFile, ChangeRecordExcelDto.class, new AnalysisEventListener<ChangeRecordExcelDto>() {
                /**
                 * 单次缓存的数据量
                 */
                public static final int BATCH_COUNT = 100;
                /**
                 * 临时存储集合
                 */
                private List<EXTHJChangeRecord> batchList = new ArrayList<>();

                @Override
                public void invoke(ChangeRecordExcelDto dataItem, AnalysisContext analysisContext) {
                    counter.incrementAndGet();
                    if (!StringUtils.isEmpty(dataItem.getPhone()) && !StringUtils.isEmpty(dataItem.getOpenID())
                            && !StringUtils.isEmpty(dataItem.getIsCollect()) && dataItem.getIsCollect().equals("1")) {
                        try {
                            EXTHJChangeRecord nowRecord = EXTHJChangeRecord.CreateEntity(EXTHJChangeRecord.class);
                            nowRecord.setActivityID(dataItem.getActivityID());
                            nowRecord.setMobile(dataItem.getPhone());
                            nowRecord.setMallid(Long.valueOf(dataItem.getMallID()));
                            nowRecord.setOpenID(dataItem.getOpenID());
                            nowRecord.setRefRecordID(dataItem.getRefID());
                            nowRecord.setSourceType(Integer.valueOf(dataItem.getSourceType()));
                            nowRecord.setSourceTitle(dataItem.getSourceTitle());
                            nowRecord.setCollectTime(dataItem.getCollectTime());
                            nowRecord.setRemark(dataItem.getRemark());
                            nowRecord.setShopID(dataItem.getShopID());
                            nowRecord.setShopName(dataItem.getShopName());
                            nowRecord.setEnergyValue(Long.valueOf(dataItem.getEnergyValue()));
                            nowRecord.setCreateTime(LocalDateTime.now());
                            batchList.add(nowRecord);
                        } catch (Exception exception) {
                            var log = new ConciseOperateLog(getCurrUser().getId(), dataItem.getOpenID(), LocalDateTime.now(), String.format("进表失败：%s", exception.getMessage()));
                            operateLogRepository.save(Long.valueOf(dataItem.getActivityID()), dataItem.getRefID(), EXTHJChangeRecord.class.getName(), log);
                        }
                    }

                    if (batchList.size() >= BATCH_COUNT) {
                        // 批量保存
                        extHJChangeRecordRepository.batchSaveEntity(batchList);
                        batchList.clear();
                    }
                }
                @Override
                public void doAfterAllAnalysed(AnalysisContext analysisContext) {
                    // 所有数据解析完成，执行保存操作
                    if (batchList.size() > 0)
                        extHJChangeRecordRepository.batchSaveEntity(batchList);
                    batchList.clear();
                    FileUtil.deleteFile(localFile);
                }
            }).sheet(0).doRead();

        }catch (Exception exception){
            var log = new ConciseOperateLog(getCurrUser().getId(), localFile, LocalDateTime.now(), String.format("读取文件失败：%s", exception.getMessage()));
            operateLogRepository.save(10008L, DateTimeUtil.getTimeOfNow(), EXTHJUserInfo.class.getName(), log);
        }
    }

    public void importCertificateRecordData(String localFile){

        java.util.concurrent.atomic.AtomicInteger counter = new java.util.concurrent.atomic.AtomicInteger();

        try{
            EasyExcel.read(localFile, CertificateRecordExcelDto.class, new AnalysisEventListener<CertificateRecordExcelDto>() {
                /**
                 * 单次缓存的数据量
                 */
                public static final int BATCH_COUNT = 100;
                /**
                 * 临时存储集合
                 */
                private List<EXTHJCertificateRecord> batchList = new ArrayList<>();

                @Override
                public void invoke(CertificateRecordExcelDto dataItem, AnalysisContext analysisContext) {
                    counter.incrementAndGet();
                    if (!StringUtils.isEmpty(dataItem.getActivityID()) && !StringUtils.isEmpty(dataItem.getOpenID())) {
                        try {
                            EXTHJCertificateRecord nowRecord = EXTHJCertificateRecord.CreateEntity(EXTHJCertificateRecord.class);
                            nowRecord.setRefRecordID(dataItem.getRefID());
                            nowRecord.setOpenID(dataItem.getOpenID());
                            nowRecord.setType(Integer.valueOf(dataItem.getType()));
                            nowRecord.setTime(dataItem.getTime());
                            nowRecord.setActivityID(dataItem.getActivityID());
                            nowRecord.setCertificateNo(dataItem.getCertificateNo());
                            nowRecord.setValue(Double.valueOf(dataItem.getValue()));
                            nowRecord.setEnergyValue(Integer.valueOf(dataItem.getEnergyValue()));
                            nowRecord.setCreateTime(LocalDateTime.now());
                            batchList.add(nowRecord);
                        } catch (Exception exception) {
                            var log = new ConciseOperateLog(getCurrUser().getId(), dataItem.getOpenID(), LocalDateTime.now(), String.format("进表失败：%s", exception.getMessage()));
                            operateLogRepository.save(Long.valueOf(dataItem.getActivityID()), dataItem.getRefID(), EXTHJCertificateRecord.class.getName(), log);
                        }
                    }

                    if (batchList.size() >= BATCH_COUNT) {
                        // 批量保存
                        extHJCerRecordRepository.batchSaveEntity(batchList);
                        batchList.clear();
                    }
                }
                @Override
                public void doAfterAllAnalysed(AnalysisContext analysisContext) {
                    // 所有数据解析完成，执行保存操作
                    if (batchList.size() > 0)
                        extHJCerRecordRepository.batchSaveEntity(batchList);
                    batchList.clear();
                    FileUtil.deleteFile(localFile);
                }
            }).sheet(0).doRead();

        }catch (Exception exception){
            var log = new ConciseOperateLog(getCurrUser().getId(), localFile, LocalDateTime.now(), String.format("读取文件失败：%s", exception.getMessage()));
            operateLogRepository.save(10008L, DateTimeUtil.getTimeOfNow(), EXTHJUserInfo.class.getName(), log);
        }
    }
    //endregion

    //region 刷新一期绿能数据

    /**
     * 刷新一期绿能数据
     */
    public BizResult<Boolean> updateData(ImportEnergyDataReq request){

        CompletableFuture.runAsync( () -> {
//                asyncService.asyncDo(() -> {

            //一期用户总数
            Criteria totalCountCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
            long totalCount = extHJUserInfoRepository.count(totalCountCriteria);
            if(totalCount > 0){
                var totalPage = totalCount/UPDATE_BATCH_SIZE + 1;
                for (int i = 1; i <= totalPage; i++){
                    var userInfoPager = extHJUserInfoRepository.getPage(i, UPDATE_BATCH_SIZE, totalCountCriteria, EXTHJUserInfo.class, DBConsts.ID);
                    if(!userInfoPager.getData().isEmpty()) {

                        for (var userInfo : userInfoPager.getData()) {
                            try {
                                //验证当前手机号是否存在
                                Criteria mobileWhere = Criteria.where(DBConsts.MAll_ID).is(userInfo.getMallid()).and("Mobile").is(userInfo.getMobile());
                                HJUserEnergy userEnergy = userEnergyRepository.queryOne(mobileWhere);
                                if(userEnergy == null){
                                    //新数据，查询基本信息
                                    var userData = clientUser.getUser(new GetUserRequest(userInfo.getMallid(), userInfo.getMobile()));
                                    if (userData.getCode() == 1) {
                                        LocalDateTime activationTime = null;
                                        try {
                                            activationTime = DateTimeUtil.getLocalDateTimeFromStr(userInfo.getActivationTime(), "M/d/yy H:m");
                                        }catch (Exception ignored){

                                        }
                                        if(activationTime == null){
                                            try {
                                                activationTime = DateTimeUtil.getLocalDateTimeFromStr(userInfo.getActivationTime(), "yyyy-M-d H:m");
                                            }catch (Exception exception){

                                            }
                                        }

                                        //创建
                                        userEnergy = HJUserEnergy.CreateEntity(HJUserEnergy.class);
                                        userEnergy.setMallid(userInfo.getMallid());
                                        userEnergy.setUserId(userData.getData().getId());
                                        userEnergy.setMobile(userData.getData().getMobile());
                                        userEnergy.setUserName(userData.getData().getUserName());
                                        userEnergy.setNickName(userData.getData().getNickName());
                                        userEnergy.setActivationTime(activationTime);
                                        userEnergy.setTotalEnergyValue(0L);
                                        userEnergy.setTotalCarbonValue(0L);
                                        userEnergy.setActivationSource(EnergyActivationSourceEnum.DATA_SOURCE.getCode());
                                        userEnergy.setDataSource(EnergyDataSourceEnum.DATA_SOURCE.getCode());
                                        userEnergy = userEnergyRepository.saveEntity(userEnergy);

                                    }else{
                                        //查不到用户
                                        var log = new ConciseOperateLog(0, userInfo.getMobile(), LocalDateTime.now(), String.format("查询用户失败：%s", userData.getMessage()));
                                        operateLogRepository.save(Long.valueOf(userInfo.getMallid()), userInfo.getOpenID(), EXTHJUserInfo.class.getName(), log);
                                        continue;
                                    }
                                }

                                Criteria rankWhere = Criteria.where("ActivityID").is(userInfo.getActivityID()).and("OpenID").is(userInfo.getOpenID());

                                //region 同步排名表
                                //查询，历史排名
                                EXTHJUserRank userRank = extHJUserRankRepository.queryOne(rankWhere);
                                if(userRank != null){
                                    //同步总绿能值、剩余绿能
                                    userEnergyRepository.dataModifyGreenEnergy(userEnergy.getId(), userRank.getTotalValue(), userRank.getRemainingValue());
                                    //endregion
                                }


                                //region 同步证书记录表
                                //查询，历史证书
                                List<EXTHJCertificateRecord> userCerList = extHJCerRecordRepository.query(rankWhere);
                                if(!CollectionUtils.isEmpty(userCerList)){
                                    for (EXTHJCertificateRecord userCer : userCerList) {
                                        LocalDateTime exchangeTime = null;
                                        try {
                                            exchangeTime = DateTimeUtil.getLocalDateTimeFromStr(userCer.getTime(), "M/d/yy H:m");
                                        }catch (Exception ignored){

                                        }
                                        if(exchangeTime == null){
                                            try {
                                                exchangeTime = DateTimeUtil.getLocalDateTimeFromStr(userCer.getTime(), "yyyy-M-d H:m");
                                            }catch (Exception exception){

                                            }
                                        }

                                        //同步 兑换记录 HJExchangeDetail
                                        if(userCer.getType().equals(6)){
                                            //兑换树苗
                                            HJExchangeDetail exchangeDetail = HJExchangeDetail.CreateEntity(HJExchangeDetail.class);
                                            exchangeDetail.setMallid(userInfo.getMallid());
                                            exchangeDetail.setExchangeNo(userCer.getCertificateNo());
                                            exchangeDetail.setUserId(userEnergy.getUserId());
                                            exchangeDetail.setMobile(userEnergy.getMobile());
                                            exchangeDetail.setExchangeTime(exchangeTime);
                                            exchangeDetail.setExchangeType(ExchangeTypeEnum.SAPLING.getCode());
                                            exchangeDetail.setExchangeValue(1D);
                                            exchangeDetail.setEnergyValue(-userCer.getEnergyValue());
                                            exchangeDetail.setExchangeContent("公益种树");
                                            exchangeDetail.setExchangeStatus(ExchangeDetailStatusEnum.SUCCESS.getCode());
                                            exchangeDetail.setDataSource(EnergyDataSourceEnum.DATA_SOURCE.getCode());
                                            exchangeDetailRepository.saveEntity(exchangeDetail);

                                            //同步 绿能账户 HJUserEnergy 兑碳次数、兑换碳值、碳总值、兑换树苗次数
                                            //更新兑换树苗次数
                                            userEnergyRepository.dataModifyExchangeSapling(userEnergy.getId(), 1);

                                        }else if(userCer.getType().equals(7)){
                                            //兑换碳
                                            //同步 兑碳记录 HJCarbonDetail
                                            HJCarbonDetail carbonInfo = HJCarbonDetail.CreateEntity(HJCarbonDetail.class);
                                            carbonInfo.setMallid(userInfo.getMallid());
                                            carbonInfo.setUserId(userEnergy.getUserId());
                                            carbonInfo.setMobile(userEnergy.getMobile());
                                            carbonInfo.setTaskName("捐绿色能量 支持碳中和");
                                            var energyNo = autoIncrementedStringRepository.
                                                    getNextCode("111", 100000, HJCarbonDetail.class.getName(), "CarbonNo", 0L, "000000");
                                            carbonInfo.setCarbonNo(energyNo);
                                            carbonInfo.setTaskForm(TaskFormEnum.EXCHANGE.getCode());
                                            //达成值 == 消耗值
                                            carbonInfo.setAchievementValue(userCer.getEnergyValue());
                                            //兑换碳值 kg
                                            carbonInfo.setCarbonValue(userCer.getValue());
                                            carbonInfo.setRefOrderID(userCer.getRefRecordID());
                                            carbonInfo.setGrantStatus(CarbonDetailStatusEnum.SUCCESS.getCode());
                                            carbonInfo.setDataSource(EnergyDataSourceEnum.DATA_SOURCE.getCode());
                                            carbonInfo.setExchangeTime(exchangeTime);
                                            carbonDetailRepository.saveEntity(carbonInfo);

                                            //同步 绿能账户 HJUserEnergy 兑碳次数、兑换碳值、碳总值、兑换树苗次数
                                            //更新兑碳值、兑碳次数、碳总值
                                            userEnergyRepository.modifyCarbonValue(carbonInfo.getMallid(), carbonInfo.getUserId(), carbonInfo.getCarbonValue(), carbonInfo.getTaskForm());

                                            //HJExchangeDetail 兑换记录
                                            var exchangeNo = autoIncrementedStringRepository.
                                                    getNextCode(""+DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), DateTimeUtil.yyyyMMddHHmmss), 100000, HJExchangeDetail.class.getName(), "ExchangeNo", 0L, "0000");
                                            HJExchangeDetail exchangeDetail = HJExchangeDetail.CreateEntity(HJExchangeDetail.class);
                                            exchangeDetail.setMallid(userInfo.getMallid());
                                            exchangeDetail.setExchangeNo(exchangeNo);
                                            exchangeDetail.setUserId(userEnergy.getUserId());
                                            exchangeDetail.setMobile(userEnergy.getMobile());
                                            exchangeDetail.setExchangeTime(exchangeTime);
                                            exchangeDetail.setExchangeType(ExchangeTypeEnum.CARBON.getCode());
                                            exchangeDetail.setExchangeValue(userCer.getValue());
                                            exchangeDetail.setEnergyValue(-userCer.getEnergyValue());
                                            exchangeDetail.setExchangeContent("捐绿色能量 支持碳中和");
                                            exchangeDetail.setExchangeStatus(ExchangeDetailStatusEnum.SUCCESS.getCode());
                                            exchangeDetail.setDataSource(EnergyDataSourceEnum.DATA_SOURCE.getCode());
                                            exchangeDetailRepository.saveEntity(exchangeDetail);
                                        }
                                    }
                                }
                                //endregion

                                //region 同步变更表
                                //查询，历史变更
                                List<EXTHJChangeRecord> userChangeList = extHJChangeRecordRepository.query(rankWhere);
                                if(!CollectionUtils.isEmpty(userChangeList)){
                                    for (EXTHJChangeRecord userChange : userChangeList) {
                                        var collectTime = DateTimeUtil.getLocalDateTimeFromStr(userChange.getCollectTime(), "yyyyMMddHHmmss-- ::");

                                        //同步 绿能明细 HJGreenEnergyDetail
                                        HJGreenEnergyDetail energyDetail = HJGreenEnergyDetail.CreateEntity(HJGreenEnergyDetail.class);
                                        energyDetail.setMallid(userInfo.getMallid());
                                        energyDetail.setUserId(userEnergy.getUserId());
                                        energyDetail.setMobile(userEnergy.getMobile());
                                        energyDetail.setTaskNo("9999");
                                        energyDetail.setTaskName(userChange.getSourceTitle());
                                        switch (userChange.getSourceType()){
                                            case 11:
                                                energyDetail.setTaskForm(TaskFormEnum.UpgradeMembership.getCode());
                                                energyDetail.setTaskClassification(TaskClassificationEnum.NewUser.getCode());
                                                break;
                                            case 12:
                                                energyDetail.setTaskForm(TaskFormEnum.ReturnGreenConsumption.getCode());
                                                energyDetail.setTaskClassification(TaskClassificationEnum.GreenConsumption.getCode());
                                                break;
                                            case 1:
                                                energyDetail.setTaskForm(TaskFormEnum.SignIn.getCode());
                                                energyDetail.setTaskClassification(TaskClassificationEnum.GreenLiving.getCode());
                                                break;
                                            case 2:
                                                energyDetail.setTaskForm(TaskFormEnum.Walking.getCode());
                                                energyDetail.setTaskClassification(TaskClassificationEnum.GreenTravel.getCode());
                                                break;
                                            case 16:
                                            case 3:
                                                energyDetail.setTaskForm(TaskFormEnum.Invite.getCode());
                                                energyDetail.setTaskClassification(TaskClassificationEnum.Invite.getCode());
                                                break;
                                            case 5:
                                            case 6:
                                                energyDetail.setTaskForm(TaskFormEnum.EXCHANGE.getCode());
                                                energyDetail.setTaskClassification(TaskClassificationEnum.EXCHANGE.getCode());
                                                energyDetail.setExchangeType(ExchangeTypeEnum.GIFT.getCode());
                                                break;
                                            case 7:
                                                energyDetail.setTaskForm(TaskFormEnum.GreenConsumption.getCode());
                                                energyDetail.setTaskClassification(TaskClassificationEnum.GreenConsumption.getCode());
                                                energyDetail.setExchangeType(ExchangeTypeEnum.CARBON.getCode());
                                                break;
                                            case 19:
                                                energyDetail.setTaskForm(TaskFormEnum.EnergyPayment.getCode());
                                                energyDetail.setTaskClassification(TaskClassificationEnum.GreenTravel.getCode());
                                                break;
                                            case 10:
                                                energyDetail.setTaskForm(TaskFormEnum.BringCup.getCode());
                                                energyDetail.setTaskClassification(TaskClassificationEnum.GreenLiving.getCode());
                                                break;
                                            case 14:
                                                energyDetail.setTaskForm(TaskFormEnum.BindEnergyPlate.getCode());
                                                energyDetail.setTaskClassification(TaskClassificationEnum.GreenTravel.getCode());
                                                break;
                                            case 13:
                                                energyDetail.setTaskForm(TaskFormEnum.BeInvite.getCode());
                                                energyDetail.setTaskClassification(TaskClassificationEnum.Invite.getCode());
                                                break;
                                            case 18:
                                                energyDetail.setTaskForm(TaskFormEnum.EXCHANGE.getCode());
                                                energyDetail.setTaskClassification(TaskClassificationEnum.EXCHANGE.getCode());
                                                energyDetail.setExchangeType(ExchangeTypeEnum.CARBON.getCode());
                                                break;
                                            case 15:
                                                energyDetail.setTaskForm(TaskFormEnum.EventEntry.getCode());
                                                energyDetail.setTaskClassification(TaskClassificationEnum.GreenLiving.getCode());
                                                break;
                                            case 17:
                                                energyDetail.setTaskForm(TaskFormEnum.EXCHANGE.getCode());
                                                energyDetail.setTaskClassification(TaskClassificationEnum.EXCHANGE.getCode());
                                                energyDetail.setExchangeType(ExchangeTypeEnum.SAPLING.getCode());
                                                break;
                                            case 71:
                                                energyDetail.setTaskForm(TaskFormEnum.CustomerServiceModifyEnergy.getCode());
                                                energyDetail.setTaskClassification(TaskClassificationEnum.ModifyEnergy.getCode());
                                                break;
                                            default:
                                                energyDetail.setTaskForm(TaskFormEnum.None.getCode());
                                                energyDetail.setTaskClassification(TaskClassificationEnum.None.getCode());
                                                break;
                                        }

                                        energyDetail.setRefID(userChange.getRefRecordID());
                                        energyDetail.setReason(userChange.getRemark());
                                        var detailNo = autoIncrementedStringRepository.
                                                getNextCode("111", 100000, HJGreenEnergyDetail.class.getName(), "EnergyNo", 0L, "000000");
                                        energyDetail.setEnergyNo(detailNo);
                                        energyDetail.setEnergyValue(userChange.getEnergyValue().intValue());
                                        energyDetail.setDataSource(EnergyDataSourceEnum.DATA_SOURCE.getCode());
                                        energyDetail.setCollectTime(collectTime);

                                        energyDetailRepository.saveEntity(energyDetail);
                                    }
                                }
                                //endregion
                            }catch (Exception exception){
                                var log = new ConciseOperateLog(0, userInfo.getMobile(), LocalDateTime.now(), String.format("一期数据进表异常：%s", exception.getMessage()));
                                operateLogRepository.save(Long.valueOf(userInfo.getMallid()), userInfo.getOpenID(), EXTHJUserInfo.class.getName(), log);
                            }
                        }
                    }
                }
            }

        });

        return new BizResult<>(true);
    }


    //endregion

    public BizResult<EXTHJCertificateRecord> checkData(ImportEnergyDataReq request){
        EXTHJCertificateRecord userCer = extHJCerRecordRepository.queryById(request.getDataType());
        var response = new EXTHJCertificateRecord();
        response.setTime(userCer.getTime());

        LocalDateTime exchangeTime = null;
        try {
            exchangeTime = DateTimeUtil.getLocalDateTimeFromStr(userCer.getTime(), "M/d/yy H:m");
        }catch (Exception ignored){

        }
        if(exchangeTime == null){
            try {
                exchangeTime = DateTimeUtil.getLocalDateTimeFromStr(userCer.getTime(), "yyyy-M-d H:m");
            }catch (Exception exception){

            }
        }
        if(exchangeTime == null){
            try {
                exchangeTime = DateTimeUtil.getLocalDateTimeFromStr(userCer.getTime(), request.getFileName());
            }catch (Exception exception){

            }
        }

        response.setCreateTime(exchangeTime);
        response.setUpdateTime(exchangeTime);

        return BizResultUtil.success(response);
    }

    //region 刷新历史车牌数据

    /**
     * 刷新历史车牌数据
     */
    public BizResult<Boolean> updateCarData(BaseMallIDRequest request){

        if(request.getMallID() == null){
            throw new BizException(-2, "参数异常");
        }

        CompletableFuture.runAsync( () -> {

            //当前商场绑车牌总数
            Criteria queryCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("Status").is(1).and("UID").ne(0).and("PlateNo").regex("^.{8}$").and("IsSync").ne(true);
            if(request.getMallID() == 10453){
                //北京荟聚 2023年9月10日到当前
                var startTime = LocalDateTime.of(2023,9,10,0,0,0);
                var endTime= LocalDateTime.now();
                Criteria endTimeWhere = Criteria.where("CreateTime").gte(startTime);
                Criteria startTimeWhere = Criteria.where("CreateTime").lte(endTime);
                queryCriteria.andOperator(startTimeWhere, endTimeWhere);
            }else if(request.getMallID() == 11842){
                //长沙荟聚则按照2023年8月31日到当前
                var startTime = LocalDateTime.of(2023,8,31,0,0,0);
                var endTime= LocalDateTime.now();
                Criteria endTimeWhere = Criteria.where("CreateTime").gte(startTime);
                Criteria startTimeWhere = Criteria.where("CreateTime").lte(endTime);
                queryCriteria.andOperator(startTimeWhere, endTimeWhere);
            }
            long totalCount = extHJBindCarInfoRepository.count(queryCriteria);
            var countLog = new ConciseOperateLog(0, "", LocalDateTime.now(), String.format("查询绑车牌数据：%d",totalCount));
            operateLogRepository.save(request.getMallID(), "", EXTHJBindCarInfo.class.getName(), countLog);

            if(totalCount > 0){
                //region 查询绿能任务
                Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("TaskStatus").is(TaskStatusEnum.NORMAL.getCode())
                        .and("taskForm").is(TaskFormEnum.BindEnergyPlate.getCode());
//                Criteria baseConfigWhere = Criteria.where(DBConsts.MAll_ID).is(10008).and("TaskStatus").is(TaskStatusEnum.NORMAL.getCode())
//                        .and("taskForm").is(TaskFormEnum.BindEnergyPlate.getCode());
                var taskConfig = taskConfigRepository.queryOne(baseConfigWhere);
                if(taskConfig == null || taskConfig.getTaskType() == null){
                    var log = new ConciseOperateLog(0, "", LocalDateTime.now(), String.format("未查询到相关配置"));
                    operateLogRepository.save(request.getMallID(), "", EXTHJBindCarInfo.class.getName(), log);
                    throw new BizException(0, "未查询到相关配置");
                }
                //endregion

                var pageSize = BATCH_SIZE;
                var count = 0;
                do {
                    var bindCarInfoPager = extHJBindCarInfoRepository.getPage(1, pageSize, queryCriteria, EXTHJBindCarInfo.class);
                    if(bindCarInfoPager == null || CollectionUtils.isEmpty(bindCarInfoPager.getData())){
                        count = 0;
                    }else {
                        count = bindCarInfoPager.getData().size();

                        for (var bindCarInfo : bindCarInfoPager.getData()) {
                            //todo 更新 isSync  字段
                            EXTHJBindCarInfo dbBindCarInfo = bindCarInfo.CreateEntity();
                            dbBindCarInfo.setSync(true);
                            dbBindCarInfo.setUpdateTime(LocalDateTime.now());
                            extHJBindCarInfoRepository.updateSync(dbBindCarInfo);

                            try {
                                if(bindCarInfo.getUserID() <= 0 || StringUtils.isEmpty(bindCarInfo.getPlateNo()) || bindCarInfo.getPlateNo().length() != 8){
                                    continue;
                                }
                                //region 查询任务限额
                                if(taskConfig.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
                                    long taskCount = taskProgressRepository.getCountByTaskNo(bindCarInfo.getMallID(), bindCarInfo.getUserID(), taskConfig.getTaskNo(), false, taskConfig.getTaskForm());
                                    //单次任务 //查询当前任务ID，所有已激活任务(待领取、领取成功、已过期)
                                    if(taskCount > 0){
                                        continue;
                                    }
                                }else if(taskConfig.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
                                    //周期任务，当日参与次数 【指定日期是否参与】
                                    long taskCount = taskProgressRepository.getCountByTaskNoAndTime(bindCarInfo.getMallID(), bindCarInfo.getUserID(), taskConfig.getTaskNo(), bindCarInfo.getCreateTime(), taskConfig.getTaskForm());
                                    if(taskConfig.getTaskLimit() != null && taskCount > 0 && taskConfig.getTaskLimit() > 0){
                                        if(taskCount >= taskConfig.getTaskLimit()){
                                            continue;
                                        }
                                    }

                                }
                                //endregion

                                //region 验证当前手机号是否存在
                                Criteria userIdWhere = Criteria.where(DBConsts.MAll_ID).is(bindCarInfo.getMallID()).and("UserId").is(bindCarInfo.getUserID());
                                HJUserEnergy userEnergy = userEnergyRepository.queryOne(userIdWhere);
                                if(userEnergy == null){
                                    //新数据，查询基本信息
                                    var userData = clientUser.getUser(new GetUserRequest(bindCarInfo.getMallID(), null, bindCarInfo.getUserID()));
                                    if (userData.getCode() == 1) {
                                        LocalDateTime activationTime = LocalDateTime.now();
                                        userEnergy = HJUserEnergy.CreateEntity(HJUserEnergy.class);
                                        userEnergy.setMallid(bindCarInfo.getMallID());
                                        userEnergy.setUserId(bindCarInfo.getUserID());
                                        userEnergy.setMobile(userData.getData().getMobile());
                                        userEnergy.setUserName(userData.getData().getUserName());
                                        userEnergy.setNickName(userData.getData().getNickName());
                                        userEnergy.setActivationTime(activationTime);
                                        userEnergy.setTotalEnergyValue(0L);
                                        userEnergy.setTotalCarbonValue(0L);
                                        userEnergy.setActivationSource(EnergyActivationSourceEnum.DATA_BIND_CAR.getCode());
                                        userEnergy.setDataSource(EnergyDataSourceEnum.BIND_CAR_DATA_SOURCE.getCode());
                                        userEnergy = userEnergyRepository.saveEntity(userEnergy);

                                    }else{
                                        //查不到用户
                                        var log = new ConciseOperateLog(bindCarInfo.getUserID(), "", LocalDateTime.now(), String.format("查询用户失败：%s", userData.getMessage()));
                                        operateLogRepository.save(bindCarInfo.getMallID(), bindCarInfo.getId(), EXTHJBindCarInfo.class.getName(), log);
                                        continue;
                                    }
                                }
                                //endregion

                                //region 车牌绑定事件
                                //任务进度表
                                //todo 关联 绑卡表 唯一值ID
                                HJTaskProgress inviteTask = HJTaskProgress.CreateEntity(HJTaskProgress.class);
                                var recordNo = autoIncrementedStringRepository.
                                        getNextCode("11", 100000, HJExchangeDetail.class.getName(), "RecordNo", 0L, "00000");
                                inviteTask.setMallid(bindCarInfo.getMallID());
                                inviteTask.setRecordNo(recordNo);
                                inviteTask.setUserId(bindCarInfo.getUserID());
                                inviteTask.setTaskNo(taskConfig.getTaskNo());
                                inviteTask.setTaskName(taskConfig.getTaskName());
                                inviteTask.setTaskIcon(taskConfig.getTaskIcon());
                                inviteTask.setStatusUpdateTime(bindCarInfo.getCreateTime());
                                inviteTask.setMobile(userEnergy.getMobile());
                                inviteTask.setTaskClassification(taskConfig.getTaskClassification());
                                inviteTask.setTaskForm(taskConfig.getTaskForm());
                                inviteTask.setEnergyValue(taskConfig.getTaskEnergy());
                                inviteTask.setAuditStatus(TaskAuditStatusEnum.NO_AUDIT.getCode());
                                inviteTask.setRewardResult(TaskRewardResultEnum.RECEIVED.getCode());//直接已领取
                                inviteTask.setAchievementValue(bindCarInfo.getPlateNo());
                                inviteTask.setAchievementValueDes(bindCarInfo.getPlateNo());
                                inviteTask.setDataSource(EnergyDataSourceEnum.BIND_CAR_DATA_SOURCE.getCode());
                                inviteTask.setRefID(bindCarInfo.getId());
                                //指定进表时间
                                inviteTask = taskProgressRepository.saveEntity(inviteTask, bindCarInfo.getCreateTime());
                                //endregion

                                //region 默认领取能量，创建绿能明细，累计账户能量
                                userEnergyRepository.modifyGreenEnergy(userEnergy.getId(), inviteTask.getEnergyValue());
                                //endregion

                                //region 绿能明细
                                HJGreenEnergyDetail energyDetail = HJGreenEnergyDetail.CreateEntity(HJGreenEnergyDetail.class);
                                energyDetail.setMallid(userEnergy.getMallid());
                                energyDetail.setUserId(userEnergy.getUserId());
                                energyDetail.setMobile(userEnergy.getMobile());
                                energyDetail.setTaskNo(inviteTask.getTaskNo());
                                energyDetail.setTaskRecordNo(inviteTask.getRecordNo());
                                energyDetail.setTaskRecordTime(bindCarInfo.getCreateTime());
                                energyDetail.setTaskName(inviteTask.getTaskName());
                                energyDetail.setTaskIcon(inviteTask.getTaskIcon());
                                var energyNo = autoIncrementedStringRepository.
                                        getNextCode("111", 100000, HJGreenEnergyDetail.class.getName(), "EnergyNo", 0L, "000000");
                                energyDetail.setEnergyNo(energyNo);
                                energyDetail.setEnergyValue(inviteTask.getEnergyValue());
                                energyDetail.setTaskClassification(inviteTask.getTaskClassification());
                                energyDetail.setTaskForm(inviteTask.getTaskForm());
                                energyDetail.setCollectTime(bindCarInfo.getCreateTime());
                                energyDetail.setDataSource(EnergyDataSourceEnum.BIND_CAR_DATA_SOURCE.getCode());
                                energyDetailRepository.saveEntity(energyDetail, bindCarInfo.getCreateTime());
                                //endregion

                            }catch (Exception exception){
                                var log = new ConciseOperateLog(bindCarInfo.getUserID(), "", LocalDateTime.now(), String.format("绑车牌数据进表异常：%s", exception.getMessage()));
                                operateLogRepository.save(bindCarInfo.getMallID(), bindCarInfo.getId(), EXTHJBindCarInfo.class.getName(), log);
                            }
                        }

                    }

                } while (count >= pageSize);

            }

        });

        return new BizResult<>(true);
    }
    //endregion

    //region 刷新步行碳数据

    /**
     * 刷新步行碳数据
     */
    public BizResult<Boolean> updateWalkingCarbon(BaseMallIDRequest request){

        CompletableFuture.runAsync( () -> {

            // 固定时间段 当前问题碳明细总数
            Criteria queryCriteria = Criteria.where("taskForm").is(TaskFormEnum.Walking.getCode()).and("GrantStatus").is(1).and("CarbonValue").gt(100);
            //test start time
            var startTime = LocalDateTime.of(2024,9,3,0,0,0);

//            var startTime = LocalDateTime.of(2024,11,13,0,0,0);
            var endTime= LocalDateTime.of(2024,11,18,21,8,59);;
            Criteria endTimeWhere = Criteria.where("CreateTime").gte(startTime);
            Criteria startTimeWhere = Criteria.where("CreateTime").lte(endTime);
            queryCriteria.andOperator(startTimeWhere, endTimeWhere);

            long totalCount = carbonDetailRepository.count(queryCriteria);
            var countLog = new ConciseOperateLog(0, "", LocalDateTime.now(), String.format("待刷新步行碳数据总条数：%d",totalCount));
            operateLogRepository.save(request.getMallID(), "", HJCarbonDetail.class.getName(), countLog);

            if(totalCount > 0){
                var carbonList = carbonDetailRepository.query(queryCriteria);
                if(!CollectionUtils.isEmpty(carbonList)){
                    for (var carbonInfo : carbonList) {

                        //todo 重算 步行碳值
                        var walkingCarbonValue = carbonInfo.getAchievementValue() * WALKING_SCENE_CARBON;
                        BigDecimal bd = new BigDecimal(Double.toString(walkingCarbonValue));
                        bd = bd.setScale(4, RoundingMode.HALF_UP);
                        double carbonValue = bd.doubleValue();

                        //todo 扣减 绿能账户 碳值
                        Boolean updateCarbon = userEnergyRepository.dataModifyCarbonValue(carbonInfo.getMallid(), carbonInfo.getUserId(), -carbonInfo.getCarbonValue());
                        if(updateCarbon){
                            //todo 更新  CarbonValue 字段
                            HJCarbonDetail dbCarbonInfo = carbonInfo.CreateEntity();
                            dbCarbonInfo.setCarbonValue(carbonValue);
                            carbonDetailRepository.saveEntity(dbCarbonInfo);

                            //todo 绿能账户 加 碳
                            userEnergyRepository.dataModifyCarbonValue(carbonInfo.getMallid(), carbonInfo.getUserId(), carbonValue);
                        }

                    }

                }

            }

        });

        return new BizResult<>(true);
    }

    //endregion



    //region 刷新步行碳数据

    /**
     * 刷新审核异常 数据
     */
    public BizResult<Boolean> updateAuditStatusData(BaseMallIDRequest request){

        CompletableFuture.runAsync( () -> {

            // 指定时间之内的 问题数据
            var endTime= LocalDateTime.of(2024,11,26,0,0,0);;
            Criteria queryCriteria = Criteria.where("AuditStatus").is(TaskAuditStatusEnum.SUCCESS).and("RewardResult").is(TaskRewardResultEnum.INIT_FAIL)
                    .and("AuditTime").lt(endTime);
            long totalCount = taskProgressRepository.count(queryCriteria);
            var countLog = new ConciseOperateLog(0, "", LocalDateTime.now(), String.format("待刷新审核异常数据总条数：%d",totalCount));
            operateLogRepository.save(request.getMallID(), "", HJTaskProgress.class.getName(), countLog);

            if(totalCount > 0){
                var taskProgressList = taskProgressRepository.query(queryCriteria);
                if(!CollectionUtils.isEmpty(taskProgressList)){
                    for (var taskInfo : taskProgressList) {

                        Criteria taskConfigWhere = Criteria.where(DBConsts.MAll_ID).is(taskInfo.getMallid()).and("TaskNo").is(taskInfo.getTaskNo());
                        HJTaskConfig taskConfig = taskConfigRepository.queryOne(taskConfigWhere);
                        if(taskConfig == null || taskConfig.getTaskType() == null){
                            var configLog = new ConciseOperateLog(taskInfo.getId(), taskInfo.getTaskName(), LocalDateTime.now(), String.format("未查询到任务配置：%s",taskInfo.getTaskNo()));
                            operateLogRepository.save(taskInfo.getMallid(), "", HJTaskConfig.class.getName(), configLog);
                            throw new BizException(0, "未查询到任务配置");
                        }

                        HJTaskProgress dbTaskProgress = taskInfo.CreateEntity();
                        dbTaskProgress.setRewardResult(TaskRewardResultEnum.WAIT_RECEIVE.getCode());

                        //todo 查询是否超上限，超上限之后改为 激活失败
                        if(taskConfig.getTaskType().equals(TaskTypeEnum.OneTimeTask.getCode())){
                            //单次任务
                            //查询当前任务ID，所有已激活任务(待领取、领取成功、已过期)
                            Long userTaskCount = taskProgressRepository.getCount(taskInfo.getMallid(), taskInfo.getId(), taskInfo.getTaskNo(), taskInfo.getUserId(), false, null);
                            if(userTaskCount > 0){
                                //激活失败
                                dbTaskProgress.setRewardResult(TaskRewardResultEnum.INIT_FAIL.getCode());
//                                dbTaskProgress.setReason("单次任务，触发上限");
                            }
                        }else if(taskConfig.getTaskType().equals(TaskTypeEnum.RecurringTask.getCode())){
                            //周期任务
                            //查询当前任务ID，当天 所有已激活任务(待激活、待领取、领取成功、已过期)
                            Long userTaskCount = taskProgressRepository.getCount(taskInfo.getMallid(), taskInfo.getId(), taskInfo.getTaskNo(), taskInfo.getUserId(), true, taskInfo.getCreateTime());
                            if(taskConfig.getTaskLimit() != null && userTaskCount >= taskConfig.getTaskLimit()){
                                //激活失败
                                dbTaskProgress.setRewardResult(TaskRewardResultEnum.INIT_FAIL.getCode());
//                                dbTaskProgress.setReason("周期任务，触发单日上限");
                            }
                        }

                        taskProgressRepository.saveEntity(dbTaskProgress);

                    }

                }

            }

        });

        return new BizResult<>(true);
    }

    //endregion

    //region  处理 用户账户
    public BizResult<Boolean> updateUserEnergyData(IdRequest request){

        CompletableFuture.runAsync( () -> {

            Criteria idWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
            HJUserEnergy mergedWallet = userEnergyRepository.queryOne(idWhere);
            if(mergedWallet != null){
                Criteria userWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserId").is(mergedWallet.getUserId())
                        .and(DBConsts.ID).ne(mergedWallet.getId());
                List<HJUserEnergy> userEnergyList = userEnergyRepository.query(userWhere);
                if(!CollectionUtils.isEmpty(userEnergyList)){
                    for (int i = 0; i < userEnergyList.size(); i++) {
                        HJUserEnergy wallet = userEnergyList.get(i);
                        userEnergyRepository.delById(wallet.getId());
                        //同步总绿能值、剩余绿能
                        userEnergyRepository.dataModifyGreenEnergy(mergedWallet.getId(), wallet.getTotalEnergyValue(), wallet.getRemainingEnergyValue());
                        //endregion
                    }


                }


            }

        });

        return new BizResult<>(true);
    }
    //endregion


    //region 更新TaskClassification为101的数据，将CreateTime的值赋值给CollectTime
    /**
     * 更新TaskClassification为101的数据，将CreateTime的值赋值给CollectTime
     * 采用游标方式处理，避免分页查询的弊端
     */
    public BizResult<Boolean> updateCollectTimeForTask101(BaseMallIDRequest request) {
        if (request.getMallID() == null) {
            throw new BizException(-2, "参数异常，商场ID不能为空");
        }

        CompletableFuture.runAsync(() -> {
            try {
                int totalUpdatedCount = 0;
                int batchSize = 1000; // 每批处理1000条数据
                Long lastProcessedId = 0L; // 游标起始ID
                boolean hasMore = true;

                while (hasMore) {
                    // 构建查询条件：TaskClassification为101且CollectTime为空，ID大于游标值
                    Criteria criteria = Criteria.where("TaskClassification").is(101)
                            .and("CollectTime").is(null).and("EnergyNo").is(null)
                            .and(DBConsts.ID).gt(lastProcessedId);

                    // 使用游标查询，按ID升序排列，限制批次大小
                    Query query = new Query(criteria);
                    query.with(Sort.by(Sort.Direction.ASC, DBConsts.ID)); // 按ID升序确保游标正确
                    query.limit(batchSize);

                    // 直接使用MongoTemplate查询，避免分页
                    List<HJGreenEnergyDetail> detailList = energyDetailRepository.query(query);

                    if (CollectionUtils.isEmpty(detailList)) {
                        hasMore = false;
                    } else {
                        // 批量更新当前批次的数据
                        int batchUpdatedCount = 0;
                        for (HJGreenEnergyDetail detail : detailList) {
                            if (detail.getCreateTime() != null) {
                                HJGreenEnergyDetail updateDetail = detail.CreateEntity();
                                var energyNo = autoIncrementedStringRepository.
                                        getNextCode("111", 100000, HJGreenEnergyDetail.class.getName(), "EnergyNo", 0L, "000000");
                                updateDetail.setEnergyNo(energyNo);
                                updateDetail.setCollectTime(detail.getCreateTime());
                                energyDetailRepository.saveEntity(updateDetail);
                                batchUpdatedCount++;
                                
                                // 更新游标为当前处理的记录ID
                                lastProcessedId = detail.getId();
                            }
                        }

                        totalUpdatedCount += batchUpdatedCount;

                        // 记录进度日志
                        var progressLog = new ConciseOperateLog(getCurrUser().getId(),
                                String.format("商场ID:%d", request.getMallID()),
                                LocalDateTime.now(),
                                String.format("更新进度：已处理%d条记录，当前批次更新%d条记录，游标ID：%d",
                                        totalUpdatedCount, batchUpdatedCount, lastProcessedId));
                        operateLogRepository.save(request.getMallID(), DateTimeUtil.getTimeOfNow(),
                                HJGreenEnergyDetail.class.getName(), progressLog);

                        // 如果当前批次数量小于批次大小，说明没有更多数据了
                        if (detailList.size() < batchSize) {
                            hasMore = false;
                        }
                    }
                }

                // 记录完成日志
                var log = new ConciseOperateLog(getCurrUser().getId(),
                        String.format("商场ID:%d", request.getMallID()),
                        LocalDateTime.now(),
                        String.format("更新TaskClassification为101的数据完成，共更新%d条记录", totalUpdatedCount));
                operateLogRepository.save(request.getMallID(), DateTimeUtil.getTimeOfNow(), HJGreenEnergyDetail.class.getName(), log);

            } catch (Exception exception) {
                var log = new ConciseOperateLog(getCurrUser().getId(),
                        String.format("商场ID:%d", request.getMallID()),
                        LocalDateTime.now(),
                        String.format("更新TaskClassification为101的数据失败：%s", exception.getMessage()));
                operateLogRepository.save(request.getMallID(), DateTimeUtil.getTimeOfNow(), HJGreenEnergyDetail.class.getName(), log);
            }
        });

        return new BizResult<>(true);
    }
    //endregion
}