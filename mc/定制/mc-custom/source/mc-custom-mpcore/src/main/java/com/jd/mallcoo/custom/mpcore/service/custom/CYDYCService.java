package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.util.ArrayUtil;
import com.jd.mallcoo.custom.common.enums.BizStatusEnum;
import com.jd.mallcoo.custom.common.enums.ShopRentalTypeEnum;
import com.jd.mallcoo.custom.common.enums.UserStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.common.utils.StatusUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.cydyc.*;
import com.jd.mallcoo.custom.mp.contract.request.henglong.BonusConfigRequest;
import com.jd.mallcoo.custom.mp.contract.response.cydyc.ShopRentalApplyResponse;
import com.jd.mallcoo.custom.mp.contract.response.cydyc.ShopRentalConfigResponse;
import com.jd.mallcoo.custom.mp.contract.response.cydyc.ShopRentalContentResponse;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.QryMonthCarInfoPageRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.cydyc.ShopRentalApplyRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.cydyc.ShopRentalConfigRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.cydyc.ShopRentalContentRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.cydyc.ImageFile;
import com.jd.mallcoo.custom.pojo.mongo.custom.cydyc.ShopRentalConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.cydyc.ShopRentalContent;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import net.sf.jsqlparser.schema.Database;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collections;
import java.util.LinkedList;
import java.util.List;

import static cn.hutool.core.text.CharSequenceUtil.isEmpty;

@Service
public class CYDYCService extends ServiceBase {

    @Autowired
    private ShopRentalApplyRepository  shopRentalApplyRepository;

    @Autowired
    private ShopRentalConfigRepository shopRentalConfigRepository;

    @Autowired
    private ShopRentalContentRepository shopRentalContentRepository;

    /*获取全局配置大图*/
    public BizResult<ShopRentalConfigResponse> getRentalGlobalConfig(BaseMallIDRequest request){
        Criteria criteria = Criteria.where("ShopRentalType").is(0).and("MallID")
                .is(request.getMallID());
        var config = shopRentalConfigRepository.queryOne(criteria);
        ShopRentalConfigResponse result = new ShopRentalConfigResponse();
        BeanUtils.copyProperties(config, result);
        if(config != null){
            return new BizResult<>(result);
        }
        throw new BizException(0, "未找到配置信息");
    }

    /*保存全局配置大图*/
    public BizResult<ShopRentalConfigResponse> saveRentalConfig(ShopRentalGlobalConfigRequest request){
        //实体构建
        ShopRentalConfig entity = ShopRentalConfig.CreateEntity(ShopRentalConfig.class);
        BeanUtils.copyProperties(request, entity);
        entity.setMallid(request.getMallID());
        defaualVal(entity);

//        //判断是否是修改
//        ShopRentalGlobalConfigRequest req = new ShopRentalGlobalConfigRequest();
//        req.setMallID(request.getMallID());
//        ShopRentalConfig globalConfig = shopRentalConfigRepository.getRentalGlobalConfig(request);
//        if (globalConfig != null) {
//            entity.setId(globalConfig.getId());
//        }
        //修改或新增
        ShopRentalConfig globalConfigSaveOrUpdate = shopRentalConfigRepository.saveEntity(entity);
        ShopRentalConfigResponse result = new ShopRentalConfigResponse();
        BeanUtils.copyProperties(globalConfigSaveOrUpdate, result);
        result.setBizStatusStr(BizStatusEnum.getDesc(globalConfigSaveOrUpdate.getBizStatus()));
        result.setShopRentalTypeStr(ShopRentalTypeEnum.getDesc(globalConfigSaveOrUpdate.getShopRentalType()));
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>(result);
    }

    /*获取配置列表*/
    public BizResult<List<ShopRentalConfigResponse>> getShopRentalConfig(BaseMallIDRequest request){

        var list = getShopRentalConfigList(request.getMallID());
        if(!list.isEmpty()){
            return new  BizResult<>(list);
        }
        throw new BizException(0, "未找到配置信息");
    }

    /*获取配置列表*/
    public List<ShopRentalConfigResponse> getShopRentalConfigList(long mid){
        Criteria criterlia = Criteria.where("ShopRentalType").ne(0).and("MallID")
                .is(mid).and("IsDel").is(false);
        Query query = new Query(criterlia);
        query.with(Sort.by(Sort.Direction.DESC, "Rank"));
        var configs = shopRentalConfigRepository.query(query);
        List<ShopRentalConfigResponse> shopRentalConfigList = new ArrayList<>();
        if (!configs.isEmpty()) {
            for (var item : configs) {
                ShopRentalConfigResponse e = new ShopRentalConfigResponse();
                BeanUtils.copyProperties(item, e);
                e.setShopRentalTypeStr(ShopRentalTypeEnum.getDesc(e.getShopRentalType()));
                e.setBizStatusStr(BizStatusEnum.getDesc(item.getBizStatus()));
                shopRentalConfigList.add(e);
            }
        }
        return shopRentalConfigList;
    }


    /* 分页 获取 获取租赁申请列表*/
    public BizResult<Pager<ShopRentalApplyResponse>> getRentalApplyList(ShopRentalApplyRequest request){
        Pager<ShopRentalApplyResponse> pageInfo = shopRentalApplyRepository.qryShopRentalApplyPage(request);
        // 查询 关注配置 拼接数据
        var configList = getShopRentalConfigList(request.getMallID());
        for (ShopRentalApplyResponse apply : pageInfo.getData()) {
            if (apply.getCreateTime() != null) {
                apply.setApplyTimeStr(DateTimeUtil.getLocalDateTimeToStr(apply.getCreateTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if(!configList.isEmpty()){
                String des = "";
                for (ShopRentalConfigResponse config : configList) {
                    if(apply.getFollowType() != null && !apply.getFollowType().isEmpty()){
//                        int[] types = apply.getFollowType().stream().mapToInt(Integer::valueOf).toArray();
//                        boolean contains = ArrayUtil.contains(types, (int)config.getId());//数组中是否包含元素
//                        if(contains){
//                            des += config.getCategoryName() + ";";
//                        } //同下
                        if(apply.getFollowType().contains(Integer.valueOf((int)config.getId()))){
                            des += config.getCategoryName() + "；";
                        }
                    }
                }
                apply.setFollowTypeDes(des);
            }
        }
        return new BizResult<>(pageInfo);
    }


    /* 分页 获取 获取 租赁 内容 列表*/
    public BizResult<Pager<ShopRentalContentResponse>> getRentalContentList(ShopRentalContentRequest request){
        Pager<ShopRentalContentResponse> pageInfo = shopRentalContentRepository.qryShopRentalContentPage(request);
        var configList = getShopRentalConfigList(request.getMallID());

        for (ShopRentalContentResponse content : pageInfo.getData()) {
            if (content.getCreateTime() != null) {
                content.setCreateTimeStr(DateTimeUtil.getLocalDateTimeToStr(content.getCreateTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (content.getUpdateTime() != null) {
                content.setUpdateTimeStr(DateTimeUtil.getLocalDateTimeToStr(content.getUpdateTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (content.getStartTime() != null) {
                content.setStartTimeStr(DateTimeUtil.getLocalDateTimeToStr(content.getStartTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (content.getEndTime() != null) {
                content.setEndTimeStr(DateTimeUtil.getLocalDateTimeToStr(content.getEndTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if(!configList.isEmpty()){
                for (ShopRentalConfigResponse config : configList) {
                    if(content.getConfigID() != null && content.getConfigID() == config.getId()){
                        content.setConfigName( config.getCategoryName());
                    }
                }
            }
        }

        return new BizResult<>(pageInfo);
    }

    /*获取 租赁内容 详情*/
    public BizResult<ShopRentalContentResponse> getRentalContentDetail(ShopRentalContentDetailRequest request){
        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getContentId()).and("MallID")
                .is(request.getMallID());
        var content = shopRentalContentRepository.queryOne(criteria);
        if(content != null){
//            ShopRentalContentResponse result = new ShopRentalContentResponse();
//            BeanUtils.copyProperties(content, result);
//            result.setDetailImageList(new ArrayList<>());
//            for(var item :content.getDetailImageList()){
//                com.jd.mallcoo.custom.mp.contract.response.cydyc.ImageFile imageFile=new com.jd.mallcoo.custom.mp.contract.response.cydyc.ImageFile();
//                BeanUtils.copyProperties(item,imageFile);
//                result.getDetailImageList().add(imageFile);
//            }
//
            ShopRentalContentResponse result = ModelConverterUtil.toVo(content, ShopRentalContentResponse.class);

            if (content.getStartTime() != null) {
                result.setStartTimeStr(DateTimeUtil.getLocalDateTimeToStr(content.getStartTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            if (content.getEndTime() != null) {
                result.setEndTimeStr(DateTimeUtil.getLocalDateTimeToStr(content.getEndTime(), DateTimeUtil.DATETIME_FORMAT));
            }
            return new BizResult<>(result);
        }
        throw new BizException(0, "未找到配置信息");
    }


    /*保存 租赁 内容*/
    public BizResult<Boolean> saveRentalContent(SaveContentDetailRequest request){
        //实体构建
        ShopRentalContent entity = ShopRentalContent.CreateEntity(ShopRentalContent.class);
        BeanUtils.copyProperties(request, entity);
        entity.setDetailImageList(new ArrayList<>());
        for (var img : request.getDetailImageList()) {
            ImageFile imgcopy = new ImageFile(img.getName(), img.getUrl());
            entity.getDetailImageList().add(imgcopy);
        }
        entity.setMallid(request.getMallID());
        if (StringUtils.isNotEmpty(request.getStartTimeStr())){
            entity.setStartTime(DateTimeUtil.getLocalDateTimeFromStr(request.getStartTimeStr(), DateTimeUtil.DATETIME_FORMAT));
        }
        if (StringUtils.isNotEmpty(request.getEndTimeStr())){
            entity.setEndTime(DateTimeUtil.getLocalDateTimeFromStr(request.getEndTimeStr(), DateTimeUtil.DATETIME_FORMAT));
        }
        defaualVal(entity);

        //修改或新增
        ShopRentalContent globalConfigSaveOrUpdate = shopRentalContentRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>(true);
    }
}
