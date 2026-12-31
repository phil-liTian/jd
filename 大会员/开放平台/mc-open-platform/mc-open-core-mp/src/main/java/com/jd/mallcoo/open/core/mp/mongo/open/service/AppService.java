package com.jd.mallcoo.open.core.mp.mongo.open.service;

import com.jd.mallcoo.mallservice.contract.client.MallServiceClient;
import com.jd.mallcoo.mallservice.contract.service.GetMallInfoRequest;
import com.jd.mallcoo.open.common.utils.EncryptionUtil;
import com.jd.mallcoo.open.common.utils.IDHelper;
import com.jd.mallcoo.open.contract.mpapi.*;
import com.jd.mallcoo.open.contract.mpapi.dto.AppDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.AppKeyDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.AppListDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.AppNotifyDTO;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mp.mongo.open.mapper.AppMapper;
import com.jd.mallcoo.open.repository.open.AppKeyRepository;
import com.jd.mallcoo.open.repository.open.AppNotifyRepository;
import com.jd.mallcoo.open.repository.open.AppRepository;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.App;
import com.jd.mallcoo.open.model.mongo.open.entity.AppKey;
import com.jd.mallcoo.open.model.mongo.open.entity.AppNotify;
import com.jd.mallcoo.open.model.mongo.open.entity.DeveloperInfo;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.BooleanUtils;
import org.bson.types.ObjectId;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 应用管理
 *
 * @author zhangzhiheng19
 */
@Service
public class AppService {

    DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd");

    @Autowired
    private AppRepository appRepository;

    @Autowired
    private AppKeyRepository appKeyRepository;

    @Autowired
    private DeveloperInfoService developerInfoService;

    @Autowired
    private MallServiceClient mallServiceClient;

    @Autowired
    private AppNotifyRepository appNotifyRepository;

    @Autowired
    private ApiNotifyService apiNotifyService;

    /**
     * 查询分页列表
     *
     * @param request
     * @return
     */
    public BizResult<Pager<AppListDTO>> getPageList(GetAppListPageRequest request) {

        // 如果输入的appId不对，后面mongo将String转成ObjectId会报错
        if (StringUtils.hasLength(request.getId()) && !ObjectId.isValid(request.getId())) {
            var list = new ArrayList<AppListDTO>();
            var pager = new Pager<>(request.getPageIndex(), request.getPageSize(), 0, list);
            return BizResultBuilder.Success(pager);
        }

        // 分页查询应用信息
        var pager = appRepository.pageList(request);
        var data = AppMapper.INSTANCE.toAppListDTO(pager);
        if (CollectionUtils.isEmpty(pager.getData())) {
            return BizResultBuilder.Success(data);
        }

        // 查询开发者列表
        List<DeveloperInfo> developerList;
        if (request.getDevId() != null) {
            developerList = developerInfoService.getList(request.getDevId());
        } else {
            var devIdList = data.getData().stream().map(AppListDTO::getDevId).collect(Collectors.toList());
            developerList = developerInfoService.getList(devIdList);
        }

        // 组装最后的数据
        data.getData().forEach(appListDTO -> {
            var developer = developerList.stream().filter(developerInfo -> developerInfo.getId() == appListDTO.getDevId())
                    .findFirst().orElse(new DeveloperInfo());
            appListDTO.setDevName(developer.getName());
            appListDTO.setValidateString(BooleanUtils.isTrue(appListDTO.getIsPerpetual()) ? "永久有效" :appListDTO.getBeginTime().format(formatter) + " 至 " + appListDTO.getEndTime().format(formatter));
        });

        return BizResultBuilder.Success(data);
    }

    /**
     * 查询详情
     *
     * @param request
     * @return
     */
    public BizResult<AppDTO> getDetail(GetAppRequest request) {

        var app = appRepository.getById(request.getId());

        if (app == null) {
            return BizResultBuilder.Create(BizCodeEnum.DATA_IS_NULL);
        }

        var result = AppMapper.INSTANCE.toAppDTO(app);

        // 查询密钥列表
        var keyList = appKeyRepository.findListByAppIdAndDevId(result.getDevId(), result.getId());
        result.setAppKeyDTOList(AppMapper.INSTANCE.toAppKeyDTO(keyList));

        if (!app.getIsPerpetual()) {
            List<LocalDateTime> effectiveDate = new ArrayList<>(2);
            effectiveDate.add(app.getBeginTime());
            effectiveDate.add(app.getEndTime());
            result.setEffectiveDate(effectiveDate);
        }

        return BizResultBuilder.Success(result);
    }

    /**
     * 新增
     *
     * @return
     */
    public BizResult<Boolean> add(AddAppRequest request) {

        var app = AppMapper.INSTANCE.toApp(request);

        long projectId = 0;
        if (app.getOrgType() == 2) {
            projectId = getProjectConfigIdByMallId(app);
            if (projectId < 1) {
                return BizResultBuilder.Fail("获取项目信息失败");
            }
        } else if (app.getOrgType() == 1) {
            projectId = request.getMallGroupId();
        }

        app.setState(1);
        app = appRepository.addApp(app);

        // http head MD5签名密钥
        this.addAppKey(app.getId(), app.getDevId(), projectId);

        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 更新
     *
     * @return
     */
    public BizResult<Boolean> update(UpdateAppRequest request) {

        var app = AppMapper.INSTANCE.toApp(request);
        appRepository.updateApp(app);
        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 更新状态
     *
     * @return
     */
    public BizResult<Boolean> updateState(UpdateAppStateRequest request) {

        var app = AppMapper.INSTANCE.toApp(request);
        app.setId(request.getId());
        appRepository.updateState(app);
        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 增加密钥
     *
     * @param appId
     * @param devId
     */
    private AppKey addAppKey(String appId, long devId, long projectId) {

        // 增加密钥
        AppKey appKey = new AppKey();
        appKey.setPrivateKey(IDHelper.getBy16());
        appKey.setPublicKey(IDHelper.getBy6());
        appKey.setAppIdList(Arrays.asList(appId));
        appKey.setDevId(devId);
        appKey.setProjectId(projectId);
        appKey.setBodyKeyType(0);
        appKey.setBodyKey(EncryptionUtil.genAesSecretKey(256));
        return appKeyRepository.addAppKey(appKey);
    }

    /**
     * 校验开发者是否关联此基础应用类型
     *
     * @param baseAppTypeId
     * @return
     */
    public boolean checkBaseAppTypeHasExist(long baseAppTypeId) {

        return appRepository.existsByBaseAppTypeId(baseAppTypeId);
    }

    /**
     * 校验开发者是否关联此应用类型
     *
     * @param appTypeId
     * @return
     */
    public boolean checkAppTypeHasExist(long appTypeId) {

        return appRepository.existsByAppTypeId(appTypeId);
    }

    /**
     * 根据项目id查询对应的ConfigId
     *
     * @param app
     * @return
     */
    private Long getProjectConfigIdByMallId(App app) {

        GetMallInfoRequest getMallInfoRequest = new GetMallInfoRequest();
        getMallInfoRequest.setMallId(app.getMallId());
        var result = mallServiceClient.getMallInfo(getMallInfoRequest);
        if (result.code != 1) {
            return 0L;
        }

        var bizResult = result.data;
        if (bizResult == null || bizResult.getBizCode() != 1) {
            return 0L;
        }

        return bizResult.getData().getGroupID();
    }

    /**
     * 查询订阅通知列表
     *
     * @param appId
     */
    private List<AppNotifyDTO> getNotifyListByAppId(String appId) {

        var appNotifyList = appNotifyRepository.findListByAppId(appId);

        if (CollectionUtils.isEmpty(appNotifyList)) {
            return Collections.emptyList();
        }

        // 业务通知配置列表
        var appNotifyDTOList = new ArrayList<AppNotifyDTO>(appNotifyList.size());
        var apiNotifyList = apiNotifyService.getAllList();

        for (AppNotify appNotify : appNotifyList) {
            var appNotifyDTO = AppMapper.INSTANCE.toAppNotifyDTO(appNotify);
            var notify = apiNotifyList.stream()
                    .filter(apiNotify -> apiNotify.getId() == appNotify.getNotifyId()).findFirst().orElse(null);
            if (notify != null) {
                appNotifyDTO.setNotifyCode(notify.getCode());
                appNotifyDTO.setNotifyName(notify.getName());
                appNotifyDTO.setBizId(notify.getBizId());
                appNotifyDTO.setDocId(notify.getDocId());
            }
            appNotifyDTOList.add(appNotifyDTO);
        }

        return appNotifyDTOList;
    }

    /**
     * 查询订阅通知列表
     *
     * @param appId
     */
    public BizResult<List<AppNotifyDTO>> getNotifyList(String appId) {

        var list = this.getNotifyListByAppId(appId);
        return BizResultBuilder.Success(list);
    }

    /**
     * 添加订阅通知
     *
     * @return
     */
    public BizResult<AppNotifyDTO> addNotifySubscribe(AddAppNotifyRequest request) {

        var appNotify = AppMapper.INSTANCE.toAppNotify(request);
        // 新增订阅默认为关闭状态
        appNotify.setStatus(0);
        appNotify = appNotifyRepository.addAppNotify(appNotify);
        return BizResultBuilder.Success(AppMapper.INSTANCE.toAppNotifyDTO(appNotify));
    }

    /**
     * 编辑订阅通知
     *
     * @return
     */
    public BizResult<AppNotifyDTO> updateNotifySubscribe(UpdateAppNotifyRequest request) {

        var appNotify = AppMapper.INSTANCE.toAppNotify(request);
        appNotify = appNotifyRepository.updateAppNotify(appNotify);
        return BizResultBuilder.Success(AppMapper.INSTANCE.toAppNotifyDTO(appNotify));
    }

    /**
     * 更新订阅状态
     *
     * @return
     */
    public BizResult<AppNotifyDTO> updateNotifySubscribeStatus(UpdateStatusRequest request) {

        var appNotify = AppMapper.INSTANCE.toAppNotify(request);
        appNotify = appNotifyRepository.updateStatus(appNotify);
        return BizResultBuilder.Success(AppMapper.INSTANCE.toAppNotifyDTO(appNotify));
    }

    /**
     * 删除订阅通知
     *
     * @return
     */
    public BizResult<Boolean> deleteNotifySubscribe(DeleteRequest request) {

        appNotifyRepository.deleteById(request.getId());
        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 校验通知地址是否连通
     *
     * @return
     */
    public BizResult<Boolean> checkUrl(CheckUrlRequest request) {

        var result = HttpService.testUrlConnection(request.getUrl());
        return BizResultBuilder.Success(Boolean.valueOf(result));
    }

    /**
     * 重置密钥
     */
    public BizResult<List<AppKeyDTO>> updateAppKeys(String appId) {

        var keyList = appKeyRepository.findListByAppId(appId);
        var annulKey = appKeyRepository.updateAnnulInfo(keyList.get(0));
        keyList.remove(0);
        keyList.add(0, annulKey);
        var appKey = this.addAppKey(appId, annulKey.getDevId(), annulKey.getProjectId());
        keyList.add(0, appKey);
        return BizResultBuilder.Success(AppMapper.INSTANCE.toAppKeyDTO(keyList));
    }

}
