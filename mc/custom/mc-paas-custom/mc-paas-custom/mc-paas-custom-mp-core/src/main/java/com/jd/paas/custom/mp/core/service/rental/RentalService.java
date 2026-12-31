package com.jd.paas.custom.mp.core.service.rental;

import com.alibaba.excel.EasyExcel;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.BizStatusEnum;
import com.jd.paas.custom.common.enums.CommonEnum;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.enums.ShopRentalTypeEnum;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.DateTimeUtil;
import com.jd.paas.custom.common.utils.JsonUtil;
import com.jd.paas.custom.common.utils.ModelConverterUtil;
import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.mp.contract.request.rental.*;
import com.jd.paas.custom.mp.contract.response.rental.*;
import com.jd.paas.custom.mp.core.repository.mongo.rental.ShopRentalApplyRepository;
import com.jd.paas.custom.mp.core.repository.mongo.rental.ShopRentalConfigRepository;
import com.jd.paas.custom.mp.core.repository.mongo.rental.ShopRentalContentRepository;
import com.jd.paas.custom.mp.core.service.ServiceUtil;
import com.jd.paas.custom.mp.core.service.dto.ShopRentalApplyExportDto;
import com.jd.paas.custom.pojo.mongo.rental.ImageFile;
import com.jd.paas.custom.pojo.mongo.rental.ShopRentalConfig;
import com.jd.paas.custom.pojo.mongo.rental.ShopRentalContent;
import org.apache.commons.lang3.StringUtils;
import org.apache.poi.util.IOUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.http.HttpHeaders;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.io.ByteArrayOutputStream;
import java.net.URLEncoder;
import java.text.SimpleDateFormat;
import java.util.*;

/**
 * @Author penghaiqing3
 * @Date 2025/3/14 13:43
 * @Desc TODO
 */
@Service
public class RentalService {
    private static Logger LOGGER = LoggerFactory.getLogger(RentalService.class);

    @Autowired
    private ShopRentalApplyRepository shopRentalApplyRepository;

    @Autowired
    private ShopRentalConfigRepository shopRentalConfigRepository;

    @Autowired
    private ShopRentalContentRepository shopRentalContentRepository;

    /*获取全局配置大图*/
    public BizResult<ShopRentalConfigResponse> getRentalGlobalConfig(BaseMallIdRequest request){
        Criteria criteria = Criteria.where("ShopRentalType").is(0).and("MallID")
                .is(request.getMallId());
        var config = shopRentalConfigRepository.queryOne(criteria);
        if(config == null)
            throw new BizException(0, "未找到配置信息");
        ShopRentalConfigResponse result = new ShopRentalConfigResponse();
        BeanUtils.copyProperties(config, result);
        return new BizResult<>(result);
    }

    /*保存全局配置大图*/
    public BizResult<ShopRentalConfigResponse> saveRentalConfig(ShopRentalGlobalConfigRequest request){
        //实体构建
        ShopRentalConfig entity = ShopRentalConfig.CreateEntity(ShopRentalConfig.class);
        BeanUtils.copyProperties(request, entity);
        entity.setMallid(request.getMallId());
        ServiceUtil.defaultVal(entity);
        LOGGER.info(JsonUtil.obj2String(entity));
        //修改或新增
        ShopRentalConfig globalConfigSaveOrUpdate = shopRentalConfigRepository.saveEntity(entity);
        LOGGER.info(JsonUtil.obj2String(globalConfigSaveOrUpdate));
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
    public BizResult<List<ShopRentalConfigResponse>> getShopRentalConfig(BaseMallIdRequest request){

        var list = getShopRentalConfigList(request.getMallId());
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
        if (!CollectionUtils.isEmpty(configs)) {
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
        var configList = getShopRentalConfigList(request.getMallId());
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
        var configList = getShopRentalConfigList(request.getMallId());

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
        Criteria criteria = Criteria.where(DBConst.ID).is(request.getContentId()).and("MallID")
                .is(request.getMallId());
        ShopRentalContent content = shopRentalContentRepository.queryOne(criteria);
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
        entity.setMallid(request.getMallId());
        if (StringUtils.isNotEmpty(request.getStartTimeStr())){
            entity.setStartTime(DateTimeUtil.getLocalDateTimeFromStr(request.getStartTimeStr(), DateTimeUtil.DATETIME_FORMAT));
        }
        if (StringUtils.isNotEmpty(request.getEndTimeStr())){
            entity.setEndTime(DateTimeUtil.getLocalDateTimeFromStr(request.getEndTimeStr(), DateTimeUtil.DATETIME_FORMAT));
        }
        ServiceUtil.defaultVal(entity);

        //修改或新增
        ShopRentalContent globalConfigSaveOrUpdate = shopRentalContentRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>(true);
    }

    /**
     * 导出
     * @param data
     * @return
     */
    public ResponseEntity<byte[]> export(List<ShopRentalApplyResponse> data) throws Exception {
        List<ShopRentalApplyExportDto> exportList = ModelConverterUtil.toVos(data, ShopRentalApplyExportDto.class);
        HttpHeaders header = new HttpHeaders();

        SimpleDateFormat format = new SimpleDateFormat("yyyyMMddHHmmss");
        var fileSuffix = "租赁申请记录".concat(format.format(new Date()));
        var name = fileSuffix.concat(".xlsx");
        Map<String, String> arguments = new HashMap<String, String>();
        arguments.put("xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        arguments.put("xls", "application/vnd.ms-excel");
        //
        String contentType = arguments.get(fileSuffix);
        header.add("Content-Type", (org.springframework.util.StringUtils.hasText(contentType) ? contentType : "application/x-download"));

        if(CollectionUtils.isEmpty(exportList)){
            String string = "数据为空";
            header.add("Content-Length", "0");
            header.add("Content-Disposition", "attachment;filename*=utf-8'zh_cn'" + URLEncoder.encode(name, "UTF-8"));
            return new ResponseEntity<>(string.getBytes(), header, HttpStatus.OK);
        }
        ByteArrayOutputStream outStream = new ByteArrayOutputStream();
        EasyExcel.write(outStream,ShopRentalApplyExportDto.class)
                .sheet("sheet1").doWrite(exportList);
        header.add("Content-Length", String.valueOf(outStream.size()));
        header.add("Content-Disposition", "attachment;filename*=utf-8'zh_cn'" + URLEncoder.encode(name, "UTF-8"));
        return new ResponseEntity<>(outStream.toByteArray(), header, HttpStatus.OK);
    }
}
