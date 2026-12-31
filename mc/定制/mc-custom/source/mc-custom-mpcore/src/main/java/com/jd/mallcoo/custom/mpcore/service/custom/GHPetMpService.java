package com.jd.mallcoo.custom.mpcore.service.custom;

import com.alibaba.excel.EasyExcel;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.dto.gh.GHPetExportDto;
import com.jd.mallcoo.custom.mp.contract.request.gh.pet.*;
import com.jd.mallcoo.custom.mp.contract.response.gh.pet.*;
import com.jd.mallcoo.custom.mpcore.client.mpMallClient.MpServiceClient;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.CommonUploadUtil;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GHPetAgreement;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GHPetBreed;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GHPetInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GHPetTag;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.mall.contract.service.GetExportRequest;
import com.jd.mallcoo.mall.contract.service.UpdateExportRequest;
import com.jd.mallcoo.mall.contract.service.dto.ExportDTO;
import com.jd.mallcoo.mall.contract.service.dto.ExportSimDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.io.InputStream;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.Arrays;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 光环集团宠物管理后台服务
 */
@Service
public class GHPetMpService extends ServiceBase {

    private static final Logger logger = LoggerFactory.getLogger(GHPetMpService.class);

    private static final int EXPORT_TYPE = 20136;

    @Autowired
    private MongoTemplate mongoTemplate;

    @Autowired
    private AsyncService asyncService;

    @Autowired
    private MpServiceClient mpServiceClient;

    @Autowired
    private CommonUploadUtil commonUploadUtil;

    /**
     * 分页查询宠物列表
     */
    public GHMpPetListResponse queryPetList(GHQueryPetListRequest request) {
        int pageIndex = request.getPageIndex() != null ? request.getPageIndex() : 1;
        int pageSize = request.getPageSize() != null ? request.getPageSize() : 20;

        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and("IsDel").ne(true);

        if (request.getPhone() != null && !request.getPhone().isEmpty()) {
            criteria.and("Phone").is(request.getPhone());
        }
        if (request.getCardNo() != null && !request.getCardNo().isEmpty()) {
            criteria.and("CardNo").is(request.getCardNo());
        }
        if (request.getPetName() != null && !request.getPetName().isEmpty()) {
            criteria.and("Name").is(request.getPetName());
        }

        Query query = new Query(criteria);
        long total = mongoTemplate.count(query, GHPetInfo.class);

        query.with(Sort.by(Sort.Direction.DESC, "CreateTime"))
                .skip((long) (pageIndex - 1) * pageSize)
                .limit(pageSize);
        List<GHPetInfo> list = mongoTemplate.find(query, GHPetInfo.class);

        GHMpPetListResponse response = new GHMpPetListResponse();
        DateTimeFormatter dtf = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        response.setList(list.stream().map(p -> {
            GHMpPetListResponse.MpPetItem item = new GHMpPetListResponse.MpPetItem();
            item.setId(p.getId());
            item.setUserId(p.getUserId());
            item.setUserName(p.getUserName());
            item.setPhone(p.getPhone());
            item.setCardNo(p.getCardNo());
            item.setPetName(p.getName());
            item.setBreedName(p.getBreedName());
            item.setType(p.getType());
            item.setGender(p.getGender());
            item.setWeight(p.getWeight());
            item.setAvatar(p.getAvatar());
            item.setBirthday(p.getBirthday());
            item.setTags(p.getTags() != null ? p.getTags() : new java.util.ArrayList<>());
            item.setStatus(p.getStatus());
            item.setCreateTime(p.getCreateTime() != null ? p.getCreateTime().format(dtf) : null);
            return item;
        }).collect(Collectors.toList()));
        response.setTotal((int) total);
        response.setPageIndex(pageIndex);
        response.setPageSize(pageSize);
        return response;
    }

    /**
     * 获取品种列表（按类型分组）
     */
    public GHMpBreedListResponse getBreedList(BaseMallIDRequest request) {
        Query query = new Query(Criteria.where("MallID").is(request.getMallID())
                .and("Status").is(1)
                .and("IsDel").ne(true))
                .with(Sort.by(Sort.Direction.ASC, "Sort"));
        List<GHPetBreed> all = mongoTemplate.find(query, GHPetBreed.class);
        GHMpBreedListResponse response = new GHMpBreedListResponse();
        response.setDogList(filterBreeds(all, "dog"));
        response.setCatList(filterBreeds(all, "cat"));
        response.setOtherList(filterBreeds(all, "other"));
        return response;
    }

    private List<GHMpBreedListResponse.BreedItem> filterBreeds(List<GHPetBreed> all, String type) {
        return all.stream()
                .filter(b -> type.equals(b.getType()))
                .map(b -> {
                    GHMpBreedListResponse.BreedItem item = new GHMpBreedListResponse.BreedItem();
                    item.setId(b.getId());
                    item.setName(b.getName());
                    item.setType(b.getType());
                    item.setSort(b.getSort());
                    return item;
                }).collect(Collectors.toList());
    }

    /**
     * 保存品种
     */
    public Boolean saveBreed(GHSaveBreedRequest request) {
        if (request.getId() != null && request.getId() > 0) {
            Query query = new Query(Criteria.where("_id").is(request.getId()));
            Update update = new Update()
                    .set("Name", request.getName())
                    .set("Type", request.getType())
                    .set("Sort", request.getSort() != null ? request.getSort() : 0)
                    .set("UpdateTime", LocalDateTime.now());
            mongoTemplate.updateFirst(query, update, GHPetBreed.class);
        } else {
            GHPetBreed breed = new GHPetBreed();
            breed.setMallid(request.getMallID());
            breed.setName(request.getName());
            breed.setType(request.getType());
            breed.setSort(request.getSort() != null ? request.getSort() : 0);
            breed.setStatus(1);
            breed.setCreateTime(LocalDateTime.now());
            breed.setUpdateTime(LocalDateTime.now());
            breed.setIsDel(false);
            mongoTemplate.insert(breed);
        }
        return true;
    }

    /**
     * 删除品种
     */
    public Boolean deleteBreed(GHDeleteBreedRequest request) {
        Query query = new Query(Criteria.where("_id").is(request.getId()));
        Update update = new Update().set("IsDel", true).set("UpdateTime", LocalDateTime.now());
        mongoTemplate.updateFirst(query, update, GHPetBreed.class);
        return true;
    }

    /**
     * 获取标签列表
     */
    public List<GHPetTagListResponse.TagItem> getTagList(BaseMallIDRequest request) {
        Query query = new Query(Criteria.where("MallID").is(request.getMallID())
                .and("IsDel").ne(true))
                .with(Sort.by(Sort.Direction.DESC, "CreateTime"));
        List<GHPetTag> tags = mongoTemplate.find(query, GHPetTag.class);
        return tags.stream().map(t -> {
            GHPetTagListResponse.TagItem item = new GHPetTagListResponse.TagItem();
            item.setId(t.getId());
            item.setName(t.getName());
            item.setUseCount(t.getUseCount() != null ? t.getUseCount() : 0);
            item.setIsEnable(t.getIsEnable());
            return item;
        }).collect(Collectors.toList());
    }

    /**
     * 保存标签
     */
    public Boolean saveTag(GHSavePetTagRequest request) {
        if (request.getId() != null && request.getId() > 0) {
            Query query = new Query(Criteria.where("_id").is(request.getId()));
            Update update = new Update()
                    .set("Name", request.getName())
                    .set("IsEnable", request.getIsEnable())
                    .set("UpdateTime", LocalDateTime.now());
            mongoTemplate.updateFirst(query, update, GHPetTag.class);
        } else {
            GHPetTag tag = new GHPetTag();
            tag.setMallid(request.getMallID());
            tag.setName(request.getName());
            tag.setIsEnable(request.getIsEnable() != null ? request.getIsEnable() : 1);
            tag.setUseCount(0);
            tag.setStatus(1);
            tag.setCreateTime(LocalDateTime.now());
            tag.setUpdateTime(LocalDateTime.now());
            tag.setIsDel(false);
            mongoTemplate.insert(tag);
        }
        return true;
    }

    /**
     * 删除标签
     */
    public Boolean deleteTag(GHDeletePetTagRequest request) {
        Query query = new Query(Criteria.where("_id").is(request.getId()));
        Update update = new Update().set("IsDel", true).set("UpdateTime", LocalDateTime.now());
        mongoTemplate.updateFirst(query, update, GHPetTag.class);
        return true;
    }

    /**
     * 获取协议
     */
    public GHMpAgreementResponse getAgreement(BaseMallIDRequest request) {
        Query query = new Query(Criteria.where("MallID").is(request.getMallID())
                .and("IsDel").ne(true));
        GHPetAgreement agreement = mongoTemplate.findOne(query, GHPetAgreement.class);
        GHMpAgreementResponse response = new GHMpAgreementResponse();
        if (agreement != null) {
            response.setTitle(agreement.getTitle());
            response.setContent(agreement.getContent());
            response.setStatus(agreement.getStatus());
        }
        return response;
    }

    /**
     * 保存协议
     */
    public Boolean saveAgreement(GHSaveAgreementRequest request) {
        Query findQuery = new Query(Criteria.where("MallID").is(request.getMallID())
                .and("IsDel").ne(true));
        GHPetAgreement existing = mongoTemplate.findOne(findQuery, GHPetAgreement.class);
        if (existing != null) {
            Update update = new Update()
                    .set("Title", request.getTitle())
                    .set("Content", request.getContent())
                    .set("Status", 1)
                    .set("UpdateTime", LocalDateTime.now());
            mongoTemplate.updateFirst(new Query(Criteria.where("_id").is(existing.getId())), update, GHPetAgreement.class);
        } else {
            GHPetAgreement agreement = new GHPetAgreement();
            agreement.setMallid(request.getMallID());
            agreement.setTitle(request.getTitle());
            agreement.setContent(request.getContent());
            agreement.setStatus(1);
            agreement.setCreateTime(LocalDateTime.now());
            agreement.setUpdateTime(LocalDateTime.now());
            agreement.setIsDel(false);
            mongoTemplate.insert(agreement);
        }
        return true;
    }

    /**
     * 批量导入品种（从Excel文件）
     * 模板格式：D列=狗品种，F列=猫品种，第一行为标题
     */
    public Boolean importBreeds(InputStream inputStream, Long mallID) {
        List<Map<Integer, String>> dataList = EasyExcel.read(inputStream).sheet(0).doReadSync();
        if (dataList == null || dataList.isEmpty()) {
            throw new BizException(0, "文件数据为空");
        }
        int sort = 0;
        for (int i = 1; i < dataList.size(); i++) {
            Map<Integer, String> row = dataList.get(i);
            String dogName = row.get(3);
            String catName = row.get(5);
            if (dogName != null && !dogName.trim().isEmpty()) {
                insertBreed(mallID, dogName.trim(), "dog", sort);
            }
            if (catName != null && !catName.trim().isEmpty()) {
                insertBreed(mallID, catName.trim(), "cat", sort);
            }
            sort++;
        }
        return true;
    }

    private void insertBreed(Long mallID, String name, String type, int sort) {
        GHPetBreed breed = new GHPetBreed();
        breed.setMallid(mallID);
        breed.setName(name);
        breed.setType(type);
        breed.setSort(sort);
        breed.setStatus(1);
        breed.setCreateTime(LocalDateTime.now());
        breed.setUpdateTime(LocalDateTime.now());
        breed.setIsDel(false);
        mongoTemplate.insert(breed);
    }

    /**
     * 导出宠物列表到下载中心
     */
    public Boolean exportPetList(GHQueryPetListRequest request) {
        logger.info("开始导出宠物列表，请求参数：mallId={}", request.getMallID());

        // 1. 获取或创建导出任务（防止重复创建）
        GetExportRequest getExportRequest = new GetExportRequest();
        getExportRequest.setExportType(EXPORT_TYPE);
        ResultVO<BizResult<ExportDTO>> existExport = mpServiceClient.getExport(getExportRequest);
        long downloadId = 0;
        if (existExport != null && existExport.code == 1 && existExport.data != null
                && existExport.data.bizCode == 1 && existExport.data.getData() != null) {
            downloadId = existExport.data.getData().getId();
        } else {
            AddExportRequest addExportRequest = new AddExportRequest();
            addExportRequest.setUserID(getCurrUser().getId());
            addExportRequest.setUserName(getCurrUser().getName());
            addExportRequest.setMallID(request.getMallID());
            addExportRequest.setExportType(EXPORT_TYPE);
            addExportRequest.setFilterExp("宠物列表导出");
            addExportRequest.setGroupID(0L);
            ResultVO<BizResult<ExportSimDTO>> bizResultResultVO = mpServiceClient.addExport(addExportRequest);
            if (bizResultResultVO == null || bizResultResultVO.code == 0 || bizResultResultVO.data == null
                    || bizResultResultVO.data.bizCode == 0 || bizResultResultVO.data.getData() == null) {
                String errorMsg = (bizResultResultVO != null && bizResultResultVO.data != null)
                        ? bizResultResultVO.data.getMsg() : "创建导出任务失败";
                throw new BizException(0, errorMsg);
            }
            downloadId = bizResultResultVO.data.getData().getId();
            if (downloadId == 0) {
                throw new BizException(0, bizResultResultVO.data.getData().getMsg());
            }
        }

        long finalDownloadId = downloadId;

        // 2. 异步查询数据并导出
        asyncService.asyncDo(() -> {
            try {
                Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                        .and("IsDel").ne(true);
                if (request.getPhone() != null && !request.getPhone().isEmpty()) {
                    criteria.and("Phone").is(request.getPhone());
                }
                if (request.getCardNo() != null && !request.getCardNo().isEmpty()) {
                    criteria.and("CardNo").is(request.getCardNo());
                }
                if (request.getPetName() != null && !request.getPetName().isEmpty()) {
                    criteria.and("Name").is(request.getPetName());
                }
                List<GHPetInfo> list = mongoTemplate.find(
                        new Query(criteria).with(Sort.by(Sort.Direction.DESC, "CreateTime")),
                        GHPetInfo.class);

                logger.info("宠物列表导出，查询到 {} 条数据", list.size());

                List<GHPetExportDto> exportList = list.stream().map(pet -> {
                    GHPetExportDto dto = new GHPetExportDto();
                    dto.setPhone(pet.getPhone());
                    dto.setNickName(pet.getNickName());
                    dto.setCardNo(pet.getCardNo());
                    dto.setName(pet.getName());
                    dto.setType(pet.getType());
                    dto.setBreedName(pet.getBreedName());
                    dto.setGender(pet.getGender());
                    dto.setBirthday(pet.getBirthday());
                    dto.setWeight(pet.getWeight());
                    List<String> tags = pet.getTags();
                    dto.setTagsStr((tags != null && !tags.isEmpty()) ? String.join(",", tags) : "");
                    dto.setCreateTime(pet.getCreateTime() != null
                            ? pet.getCreateTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) : "");
                    return dto;
                }).collect(Collectors.toList());

                List<String> exportFields = Arrays.asList(
                        "phone", "nickName", "cardNo", "name", "type",
                        "breedName", "gender", "birthday", "weight", "tagsStr", "createTime"
                );
                String fileName = "宠物列表导出"
                        + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")) + ".xlsx";
                commonUploadUtil.exportExcel(exportList, finalDownloadId, exportFields, fileName, GHPetExportDto.class);

            } catch (Exception ex) {
                logger.warn("导出宠物列表失败", ex);
                UpdateExportRequest updateExportRequest = new UpdateExportRequest();
                updateExportRequest.setId(finalDownloadId);
                updateExportRequest.setStatus(4);
                updateExportRequest.setDesc("导出失败：" + ex.getMessage());
                mpServiceClient.updateExport(updateExportRequest);
            }
        });
        return true;
    }
}
