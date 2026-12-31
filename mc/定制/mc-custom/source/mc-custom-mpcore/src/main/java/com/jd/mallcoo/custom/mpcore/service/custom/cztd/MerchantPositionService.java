package com.jd.mallcoo.custom.mpcore.service.custom.cztd;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.cztd.GetMerchantPositionRequest;
import com.jd.mallcoo.custom.mp.contract.request.cztd.SaveMerchantMapConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.cztd.SaveMerchantPositionDetailRequest;
import com.jd.mallcoo.custom.mp.contract.request.dlsdgc.ChangeGiftActivityRequest;
import com.jd.mallcoo.custom.mp.contract.response.cztd.GetMerchantMapConfigResponse;
import com.jd.mallcoo.custom.mp.contract.response.cztd.GetMerchantPositionResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.cztd.MerchantMapRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.cztd.MerchantPositionRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.cztd.merchant.MerchantMapConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.cztd.merchant.MerchantPositionConfig;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;


/**
 * 商户配置服务接口
 */
@Service
public class MerchantPositionService extends ServiceBase {

    @Autowired
    private MerchantMapRepository mapRepository;

    @Autowired
    private MerchantPositionRepository positionRepository;


    /**
     * 获取地图配置
     */
    public GetMerchantMapConfigResponse getMerchantMapConfig(BaseMallIDRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        var config = mapRepository.queryOne(criteria);
        if(config != null) {
            var result = ModelConverterUtil.toVo(config, GetMerchantMapConfigResponse.class);
            return result;
        }
        return null;
    }


    /*保存配置*/
    public GetMerchantMapConfigResponse saveMerchantMapConfig(SaveMerchantMapConfigRequest request){
        //实体构建
        MerchantMapConfig entity = MerchantMapConfig.CreateEntity(MerchantMapConfig.class);
        BeanUtils.copyProperties(request, entity);
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        //修改或新增
        MerchantMapConfig globalConfigSaveOrUpdate = mapRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }

        GetMerchantMapConfigResponse result = new GetMerchantMapConfigResponse();
        BeanUtils.copyProperties(globalConfigSaveOrUpdate, result);
        return result;
    }


    /* 分页 获取 获取 租赁 内容 列表*/
    public BizResult<Pager<GetMerchantPositionResponse>> getMerchantPositionList(GetMerchantPositionRequest request){
        Pager<GetMerchantPositionResponse> pageInfo = positionRepository.qryMerchantPositionPage(request);

        return new BizResult<>(pageInfo);
    }



    /*获取 详情*/
    public BizResult<GetMerchantPositionResponse> getMerchantPositionDetail(BaseIdRequest request){
        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getId()).and("MallID")
                .is(request.getMallID());
        var content = positionRepository.queryOne(criteria);
        if(content != null){
            GetMerchantPositionResponse result = ModelConverterUtil.toVo(content, GetMerchantPositionResponse.class);

            return new BizResult<>(result);
        }
        throw new BizException(0, "未找到配置信息");
    }


    /** 修改 状态*/
    public BizResult<Boolean> changeMerchantPositionStatus(ChangeGiftActivityRequest request){

        MerchantPositionConfig entity = MerchantPositionConfig.CreateEntity(MerchantPositionConfig.class);
        if (request.getStatus() != null){
            if (request.getStatus() == 1) {
                //上线
                entity.setStatus(1);
            }else if (request.getStatus() == 0){
                //下线
                entity.setStatus(0);
            }else if (request.getStatus() == -1){
                //删除
                entity.setIsDel(true);
            }
            entity.setId(request.getId());
            MerchantPositionConfig queryById = positionRepository.queryById(entity);
            if (queryById == null) {
                throw new BizException(0, "此配置信息不存在！");
            }
            defaualVal(entity);
            if (positionRepository.updateById(entity)) {
                return new BizResult<>(true);
            }
            throw new BizException(0, "操作失败！");
        }
        throw new BizException(0, "此操作不存在！");

    }


    /*保存 商户配置 内容*/
    public BizResult<Boolean> saveMerchantPositionDetail(SaveMerchantPositionDetailRequest request){
        //实体构建
        MerchantPositionConfig entity = MerchantPositionConfig.CreateEntity(MerchantPositionConfig.class);
        BeanUtils.copyProperties(request, entity);
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        //校验ShopID是否已存在（同一版本类型下只能存在一条数据）
        Criteria criteria = Criteria.where("ShopID").is(request.getShopID())
                .and(DBConsts.MAll_ID).is(request.getMallID())
                .and(DBConsts.ID).ne(request.getId())
                .and("VersionType").is(request.getVersionType());
        MerchantPositionConfig existingConfig = positionRepository.queryOne(criteria);
        if (existingConfig != null) {
            throw new BizException(0, "商户位置信息已存在，ShopID: " + request.getShopID() + "，版本类型: " + (request.getVersionType() == 1 ? "A版本" : "B版本"));
        }

        //修改或新增
        MerchantPositionConfig globalConfigSaveOrUpdate = positionRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>(true);
    }


}