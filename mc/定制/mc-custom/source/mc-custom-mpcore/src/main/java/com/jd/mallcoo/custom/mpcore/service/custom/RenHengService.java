package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.utils.FileUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.dto.renheng.CommunityInfoDto;
import com.jd.mallcoo.custom.mp.contract.dto.renheng.ComponentConfigModel;
import com.jd.mallcoo.custom.mp.contract.request.renheng.BatchImportCommunityRequest;
import com.jd.mallcoo.custom.mp.contract.request.renheng.CommunityInfoListRequest;
import com.jd.mallcoo.custom.mp.contract.request.renheng.ComponentConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.renheng.UpdateCommunityInfoRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.mpcore.repository.mongo.renheng.CommunityInfoRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.renheng.ComponentConfigRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.renheng.UserCommunityRepository;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.ExcelUtil;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.renheng.CommunityInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.renheng.ComponentConfig;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-07-13
 */
@Service
public class RenHengService extends ServiceBase {
    @Autowired
    private ComponentConfigRepository componentConfigRepository;

    /**
     * 获取组件配置
     *
     * @param request
     * @return
     */
    public BizResult getComponentConfig(BaseMallIDRequest request) {
        var config = componentConfigRepository.GetConfigByMallId(request.getMallID());
        if (config == null) {
            return new BizResult();
        } else {
            return new BizResult(ModelConverterUtil.toVo(config, ComponentConfigModel.class));
        }
    }

    /**
     * 更新组件内容
     *
     * @param request
     * @return
     */
    public BizResult updateComponentConfig(ComponentConfigRequest request) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var config = componentConfigRepository.GetConfigByMallId(request.getMallID());
        if (config == null) {
            //新增
            config = new ComponentConfig();
            config.setCombinedBanners(ModelConverterUtil.toVos(request.getCombinedBanners(), ComponentConfig.CombinedBannerInfo.class));
            config.setIcons(ModelConverterUtil.toVos(request.getIcons(), ComponentConfig.ImageTextInfo.class));
            config.setMallid(request.getMallID());
            config.setCreateTime(LocalDateTime.now());
            config.setCreator(currentUser.getName());
            config.setCreatorId(currentUser.getId());
            config.setUpdateTime(LocalDateTime.now());
            config.setUpdator(currentUser.getName());
            config.setUpdatorId(currentUser.getId());
            config = componentConfigRepository.saveEntity(config);
            if (config.getId() <= 0) {
                return new BizResult(0, "操作失败");
            }
        } else {
            config.setCombinedBanners(ModelConverterUtil.toVos(request.getCombinedBanners(), ComponentConfig.CombinedBannerInfo.class));
            config.setIcons(ModelConverterUtil.toVos(request.getIcons(), ComponentConfig.ImageTextInfo.class));
            config = componentConfigRepository.UpdateConfig(config);
            if (config == null) {
                return new BizResult(0, "操作失败");
            }
        }
        return new BizResult();
    }

    //region  社区
    @Autowired
    private UserCommunityRepository userCommunityRepository;

    @Autowired
    private CommunityInfoRepository communityInfoRepository;

    @Autowired
    private  AsyncService asyncService;

    /**
     * 分页获取社区
     *
     * @param request
     * @return
     */
    public BizResult getCommunityInfoList(CommunityInfoListRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ParentId").ne(0);
        if (StringUtils.isNotEmpty(request.getCommunityName())) {
            criteria.and("CommunityName").regex(".*" + request.getCommunityName() + ".*");
        }
        if (StringUtils.isNotEmpty(request.getCityName())) {
            criteria.and("CityName").is(request.getCityName());
        }
        Sort sort = Sort.by(Sort.Direction.DESC, DBConsts.ID);
        ISortFunction sortFunction = x -> x.with(sort);
        var result = communityInfoRepository.getPage(request.getPageIndex(), request.getPageSize(), criteria, CommunityInfoDto.class, sortFunction, null);
        return new BizResult(result);
    }

    /**
     * 编辑社区
     *
     * @return
     */
    public BizResult updateCommunityInfo(UpdateCommunityInfoRequest request) {
        if (StringUtils.isEmpty(request.getCommunityName())) {
            return new BizResult(0, "社区名称必须填写");
        }
        if (StringUtils.isEmpty(request.getCityName())) {
            return new BizResult(0, "城市名称必须填写");
        }
        if (communityInfoRepository.exists(request.getMallID(), request.getCityName(), request.getCommunityName(), request.getId())) {
            return new BizResult(0, "社区已存在");
        }
        Long oldParentId=null;
        var communityInfo = CommunityInfo.CreateEntity(CommunityInfo.class);
        if (request.getId() > 0) {
            communityInfo = communityInfoRepository.getCommunityInfoById(request.getId());
            if (communityInfo == null) {
                return new BizResult(0, "未查询到数据，不支持编辑");
            }
            oldParentId=communityInfo.getParentId();
            communityInfo = communityInfo.CreateEntity(true);
        }
        var cityInfo = communityInfoRepository.getCity(request.getMallID(), request.getCityName());
        if (cityInfo == null) {
            cityInfo = CommunityInfo.CreateEntity(CommunityInfo.class);
            cityInfo.setCityName(request.getCityName());
            cityInfo.setParentId(0);
            cityInfo.setMallid(request.getMallID());
            defaualVal(cityInfo);
            cityInfo = communityInfoRepository.saveEntity(cityInfo);
            if (cityInfo.getId() <= 0) {
                return new BizResult(0, "保存城市失败");
            }
        }
        communityInfo.setParentId(cityInfo.getId());
        communityInfo.setCommunityName(request.getCommunityName());
        communityInfo.setCityName(request.getCityName());
        communityInfo.setMallid(request.getMallID());
        defaualVal(communityInfo);
        communityInfo = communityInfoRepository.saveEntity(communityInfo);
        if (communityInfo == null || communityInfo.getId() <= 0) {
            return new BizResult(0, "编辑社区失败");
        }
        if(oldParentId!=null&&!communityInfoRepository.existsCommunityByParentId(communityInfo.getMallid(),communityInfo.getParentId())){
            communityInfoRepository.deleteCommunity(communityInfo.getMallid(),communityInfo.getParentId());
        }
        return new BizResult();
    }

    /**
     * 批量导入社区
     *
     * @return
     */
    public BizResult batchImportCommunityInfo(BatchImportCommunityRequest request) {
        //region 下载
        try {
            FileUtil.downloadHttpUrl(request.getFileUrl(), "batchImportCommunityTemp".concat(String.valueOf(request.getMallID())), request.getFileName());
        } catch (Exception ex) {
            return  new BizResult(0,"下载文件失败");
        }
        //endregion
        List<Object> data = null;
        //region 读取文件
        try {
            data = ExcelUtil.excelToObject(FileUtil.dirFilePath + "/batchImportCommunityTemp".concat(String.valueOf(request.getMallID())) + "/" +request.getFileName(), null, 2, UpdateCommunityInfoRequest.class);
        } catch (Exception ex) {
            return  new BizResult(0,"读取数据失败");
        }
        //endregion
        if (CollectionUtils.isEmpty(data)) {
            return  new BizResult(0,"未读取到可用数据");
        }
        long count = data.size();
        long successCount = 0L;
        List<Object> finalData = data;
        asyncService.asyncDo(()->{
            for (var item : finalData) {
                try {
                    UpdateCommunityInfoRequest updateRequest = (UpdateCommunityInfoRequest) item;
                    updateRequest.setMallID(request.getMallID());
                    updateCommunityInfo(updateRequest);
                }catch (Exception ex)
                {

                }
            }
        });
        return new BizResult();
    }

    /**
     * 删除社区
     * @param request
     * @return
     */
    public BizResult deleteCommunityInfo(IdRequest request){
        var communityInfo = communityInfoRepository.getCommunityInfoById(request.getId());
        if (communityInfo == null) {
            return new BizResult(0, "未查询到数据，删除失败");
        }
        communityInfo = communityInfoRepository.deleteCommunity(communityInfo.getMallid(),communityInfo.getId());
        if(communityInfo==null){
            return new BizResult(0, "删除失败");
        }
        if(!communityInfoRepository.existsCommunityByParentId(communityInfo.getMallid(),communityInfo.getParentId())){
            communityInfoRepository.deleteCommunity(communityInfo.getMallid(),communityInfo.getParentId());
        }
        return  new BizResult();
    }
    //endregion
}
