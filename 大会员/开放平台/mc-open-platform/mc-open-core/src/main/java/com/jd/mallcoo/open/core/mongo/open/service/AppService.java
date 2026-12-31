package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.open.contract.service.GetAppListPageRequest;
import com.jd.mallcoo.open.contract.service.GetAppListRequest;
import com.jd.mallcoo.open.contract.service.GetAppRequest;
import com.jd.mallcoo.open.contract.service.dto.AppDTO;
import com.jd.mallcoo.open.contract.service.dto.AppSimDTO;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.core.mongo.open.mapper.AppMapper;
import com.jd.mallcoo.open.repository.open.AppKeyRepository;
import com.jd.mallcoo.open.repository.open.AppNotifyRepository;
import com.jd.mallcoo.open.repository.open.AppRepository;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.App;
import com.jd.mallcoo.open.model.mongo.open.entity.AppKey;
import com.jd.mallcoo.open.model.mongo.open.entity.AppNotify;
import com.jd.mallcoo.open.model.mongo.open.entity.DeveloperInfo;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author zhangzhiheng19
 */
@Service
public class AppService {

    @Autowired
    private AppRepository appRepository;

    @Autowired
    private AppNotifyRepository appNotifyRepository;

    @Autowired
    private DeveloperInfoService developerInfoService;

    @Autowired
    private ApiNotifyService apiNotifyService;

    @Autowired
    private AppKeyRepository appKeyRepository;

    /**
     * 查询分页列表
     *
     * @param request
     * @return
     */
    public BizResult<Pager<AppSimDTO>> getPageList(GetAppListPageRequest request) {

        var pager = appRepository.pageList(request);
        var data = AppMapper.INSTANCE.toAppListDTO(pager);

        var developerList = developerInfoService.getDevList(request.getDevId());
        data.getData().forEach(appSimDTO -> {
            var developer = developerList.stream().filter(developerInfo -> developerInfo.getId() == appSimDTO.getDevId())
                    .findFirst().orElse(new DeveloperInfo());
            appSimDTO.setDevName(developer.getName());
        });

        return BizResultBuilder.Success(data);
    }

    /**
     * 查询下拉列表
     *
     * @param request
     * @return
     */
    public BizResult<List<AppSimDTO>> getBriList(GetAppListRequest request) {

        var list = appRepository.findList(request);
        var data = AppMapper.INSTANCE.toAppListDTO(list);

        var developerList = developerInfoService.getDevList(request.getDevId());
        data.forEach(appSimDTO -> {
            var developer = developerList.stream().filter(developerInfo -> developerInfo.getId() == appSimDTO.getDevId())
                    .findFirst().orElse(new DeveloperInfo());
            appSimDTO.setDevName(developer.getName());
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
        return BizResultBuilder.Success(result);
    }

    /**
     * 查询密钥
     */
    public AppKey getSecretKey(String appId) {

        return appKeyRepository.getByAppId(appId);
    }

    /**
     * 查询应用订阅通知配置
     *
     * @param notifyId
     * @return
     */
    public List<AppNotify> getAppNotifyList(long notifyId, Integer status) {

        return appNotifyRepository.findListByNotifyIdAndStatus(notifyId, status);
    }

    /**
     * 筛选出状态正常，且开启了订阅通知的应用列表
     */
    public List<App> getAppList(List<String> appIdList) {

        // 筛选出状态正常的应用app列表
        var appList = appRepository.findListByIds(appIdList);
        return appList.stream().filter(this::checkAppIsNormal).collect(Collectors.toList());
    }

    /**
     * 校验应用是否是正常状态
     *
     * @param app
     * @return
     */
    private boolean checkAppIsNormal(App app) {

        // 状态是否正常
        if (app.getState() == 0) {
            return false;
        }

        // 应用是否到期
        if (!app.getIsPerpetual()) {
            //判断应用是否开始
            if (app.getBeginTime().isAfter(LocalDateTime.now())) {
                return false;
            }

            //判断应用是否过期
            if (app.getEndTime().isBefore(LocalDateTime.now())) {
                return false;
            }
        }

        return true;
    }
}
