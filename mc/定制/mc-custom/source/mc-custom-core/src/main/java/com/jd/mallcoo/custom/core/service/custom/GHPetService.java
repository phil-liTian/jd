package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.request.gh.GHDeletePetRequest;
import com.jd.mallcoo.custom.contract.request.gh.GHGetPetDetailRequest;
import com.jd.mallcoo.custom.contract.request.gh.GHSavePetRequest;
import com.jd.mallcoo.custom.contract.response.gh.GHPetAgreementResponse;
import com.jd.mallcoo.custom.contract.response.gh.GHPetBreedListResponse;
import com.jd.mallcoo.custom.contract.response.gh.GHPetDetailResponse;
import com.jd.mallcoo.custom.contract.response.gh.GHPetListResponse;
import com.jd.mallcoo.custom.contract.response.gh.GHPetTagListResponse;
import com.jd.mallcoo.custom.core.client.user.dto.AddMemberTagRequest;
import com.jd.mallcoo.custom.core.client.user.dto.DeleteMemberTagRequest;
import com.jd.mallcoo.custom.core.repository.mongo.gh.GHPetInfoRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GHPetAgreement;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GHPetBreed;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GHPetInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GHPetTag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 光环集团宠物管理 C端服务
 * Service 层只做业务编排,MongoDB 操作全部下沉到 GHPetInfoRepository。
 */
@Service
public class GHPetService extends ServiceBase {

    @Autowired
    private GHPetInfoRepository ghPetInfoRepository;

    /**
     * 获取品种列表
     */
    public GHPetBreedListResponse getBreedList(BaseMallIDRequest request) {
        List<GHPetBreed> breeds = ghPetInfoRepository.findActiveBreeds(request.getMallID());
        GHPetBreedListResponse response = new GHPetBreedListResponse();
        response.setList(breeds.stream().map(b -> {
            GHPetBreedListResponse.BreedItem item = new GHPetBreedListResponse.BreedItem();
            item.setId(b.getId());
            item.setName(b.getName());
            item.setType(b.getType());
            item.setSort(b.getSort());
            return item;
        }).collect(Collectors.toList()));
        return response;
    }

    /**
     * 获取当前会员宠物列表
     */
    public GHPetListResponse getPetList(BaseUserIdRequest request) {
        List<GHPetInfo> pets = ghPetInfoRepository.findActivePetsByUser(
                request.getMallID(), request.getUserId());
        GHPetListResponse response = new GHPetListResponse();
        DateTimeFormatter dtf = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        response.setList(pets.stream().map(p -> {
            GHPetListResponse.PetItem item = new GHPetListResponse.PetItem();
            item.setId(p.getId());
            item.setName(p.getName());
            item.setBreedName(p.getBreedName());
            item.setType(p.getType());
            item.setGender(p.getGender());
            item.setBirthday(p.getBirthday());
            item.setAvatar(p.getAvatar());
            item.setStatus(p.getStatus());
            item.setCreateTime(p.getCreateTime() != null ? p.getCreateTime().format(dtf) : null);
            item.setTags(p.getTags() != null ? p.getTags() : new ArrayList<>());
            return item;
        }).collect(Collectors.toList()));
        return response;
    }

    /**
     * 保存宠物(新增或编辑),新增时自动打标签
     */
    public Boolean savePet(GHSavePetRequest request) {
        var mallcard = getMallcard(request, false);
        var currUser = getCurrUser(request, false);
        String memberName = mallcard != null ? mallcard.getUserName() : null;
        String memberNickName = currUser != null ? currUser.getNickName() : null;
        String memberMobile = mallcard != null ? mallcard.getMobile() : null;
        String memberCardNo = mallcard != null ? mallcard.getCardNo() : null;

        // BreedId 为空时:先按名称匹配已有品种;匹配不到则归为 other 并新建
        if (request.getBreedId() == null && request.getBreedName() != null && !request.getBreedName().isEmpty()) {
            GHPetBreed existing = ghPetInfoRepository.findBreedByName(
                    request.getMallID(), request.getBreedName());
            if (existing != null) {
                request.setBreedId(existing.getId());
            } else {
                request.setType("other");
                GHPetBreed newBreed = new GHPetBreed();
                newBreed.setMallid(request.getMallID());
                newBreed.setName(request.getBreedName());
                newBreed.setType("other");
                newBreed.setSort(999);
                newBreed.setStatus(1);
                newBreed.setCreateTime(LocalDateTime.now());
                newBreed.setUpdateTime(LocalDateTime.now());
                newBreed.setIsDel(false);
                ghPetInfoRepository.insertBreed(newBreed);
                request.setBreedId(newBreed.getId());
            }
        }

        if (request.getId() != null && request.getId() > 0) {
            GHPetInfo pet = new GHPetInfo();
            pet.setId(request.getId());
            pet.setName(request.getName());
            pet.setBreedId(request.getBreedId());
            pet.setBreedName(request.getBreedName());
            pet.setType(request.getType());
            pet.setGender(request.getGender());
            pet.setAvatar(request.getAvatar());
            pet.setBirthday(request.getBirthday());
            pet.setWeight(request.getWeight());
            pet.setTags(request.getTags());
            pet.setUserName(memberName);
            pet.setNickName(memberNickName);
            pet.setPhone(memberMobile);
            pet.setCardNo(memberCardNo);
            ghPetInfoRepository.updatePetInfo(pet);
        } else {
            GHPetInfo pet = new GHPetInfo();
            pet.setMallid(request.getMallID());
            pet.setUserId(request.getUserId());
            pet.setName(request.getName());
            pet.setBreedId(request.getBreedId());
            pet.setBreedName(request.getBreedName());
            pet.setType(request.getType());
            pet.setGender(request.getGender());
            pet.setAvatar(request.getAvatar());
            pet.setBirthday(request.getBirthday());
            pet.setWeight(request.getWeight());
            pet.setTags(request.getTags());
            pet.setUserName(memberName);
            pet.setNickName(memberNickName);
            pet.setPhone(memberMobile);
            pet.setCardNo(memberCardNo);
            pet.setStatus(1);
            pet.setCreateTime(LocalDateTime.now());
            pet.setUpdateTime(LocalDateTime.now());
            pet.setIsDel(false);
            ghPetInfoRepository.insertPet(pet);
            addPetTag(request);
        }
        return true;
    }

    /**
     * 删除宠物:软删除(Status 改为 0,记录保留),
     * 删除后统计剩余有效宠物,若为 0 则移除会员标签。
     */
    public Boolean deletePet(GHDeletePetRequest request) {
        GHPetInfo pet = ghPetInfoRepository.findActivePetById(request.getPetId());
        if (pet == null || !pet.getUserId().equals(request.getUserId())) {
            throw new BizException(0, "宠物不存在");
        }
        ghPetInfoRepository.softDeletePet(request.getPetId());

        long remainCount = ghPetInfoRepository.countActivePetsByUser(
                request.getMallID(), request.getUserId());
        logger.info("deletePet done petId={}, userId={}, remainCount={}",
                request.getPetId(), request.getUserId(), remainCount);
        if (remainCount == 0) {
            removePetTag(request);
        }
        return true;
    }

    /**
     * 获取宠物详情
     */
    public GHPetDetailResponse getPetDetail(GHGetPetDetailRequest request) {
        GHPetInfo pet = ghPetInfoRepository.findActivePetByIdAndUser(
                request.getPetId(), request.getUserId());
        if (pet == null) {
            throw new BizException(0, "宠物不存在");
        }
        GHPetDetailResponse response = new GHPetDetailResponse();
        response.setId(pet.getId());
        response.setName(pet.getName());
        response.setBreedId(pet.getBreedId());
        response.setBreedName(pet.getBreedName());
        response.setType(pet.getType());
        response.setGender(pet.getGender());
        response.setBirthday(pet.getBirthday());
        response.setWeight(pet.getWeight());
        response.setAvatar(pet.getAvatar());
        response.setStatus(pet.getStatus());
        response.setTags(pet.getTags() != null ? pet.getTags() : new ArrayList<>());
        return response;
    }

    /**
     * 获取 C 端标签列表
     */
    public GHPetTagListResponse getTagList(BaseMallIDRequest request) {
        List<GHPetTag> tags = ghPetInfoRepository.findActiveTags(request.getMallID());
        GHPetTagListResponse response = new GHPetTagListResponse();
        response.setList(tags.stream().map(t -> {
            GHPetTagListResponse.TagItem item = new GHPetTagListResponse.TagItem();
            item.setId(t.getId());
            item.setName(t.getName());
            return item;
        }).collect(Collectors.toList()));
        return response;
    }

    /**
     * 获取服务协议
     */
    public GHPetAgreementResponse getAgreement(BaseMallIDRequest request) {
        GHPetAgreement agreement = ghPetInfoRepository.findActiveAgreement(request.getMallID());
        if (agreement == null) {
            throw new BizException(0, "协议未配置");
        }
        GHPetAgreementResponse response = new GHPetAgreementResponse();
        response.setTitle(agreement.getTitle());
        response.setContent(agreement.getContent());
        return response;
    }

    private void addPetTag(BaseUserIdRequest request) {
        Long tagId = getExtConfig(request.getMallID(), "GH_Pet_TagId",
                v -> (v == null || v.isBlank()) ? null : Long.parseLong(v.trim()));
        if (tagId == null) return;
        try {
            String mobile = null;
            var mallcard = getMallcard(request, false);
            if (mallcard != null) {
                mobile = mallcard.getMobile();
            } else {
                var currUser = getCurrUser(request, false);
                if (currUser != null) mobile = currUser.Mobile;
            }
            if (mobile == null || mobile.isEmpty()) {
                logger.warn("addPetTag skip: no mobile, userId={}", request.getUserId());
                return;
            }
            AddMemberTagRequest tagReq = new AddMemberTagRequest();
            tagReq.setMallID(request.getMallID());
            tagReq.setMobile(mobile);
            tagReq.setMemberTagIDList(new ArrayList<>() {{ add(tagId); }});
            tagReq.setRemark("宠物认证自动打标签");
            clientuser.addMemberTag(tagReq);
        } catch (Exception e) {
            logger.warn("addPetTag failed, userId={}", request.getUserId(), e);
        }
    }

    private void removePetTag(BaseUserIdRequest request) {
        Long tagId = getExtConfig(request.getMallID(), "GH_Pet_TagId",
                v -> (v == null || v.isBlank()) ? null : Long.parseLong(v.trim()));
        if (tagId == null) return;
        try {
            String mobile = null;
            var mallcard = getMallcard(request, false);
            if (mallcard != null) {
                mobile = mallcard.getMobile();
            } else {
                var currUser = getCurrUser(request, false);
                if (currUser != null) mobile = currUser.Mobile;
            }
            if (mobile == null || mobile.isEmpty()) {
                logger.warn("removePetTag skip: no mobile, userId={}", request.getUserId());
                return;
            }
            DeleteMemberTagRequest tagReq = new DeleteMemberTagRequest();
            tagReq.setMallID(request.getMallID());
            tagReq.setMobile(mobile);
            tagReq.setMemberTagIDList(new ArrayList<>() {{ add(tagId); }});
            tagReq.setRemark("宠物清空自动删除标签");
            clientuser.DeleteMemberTag(tagReq);
        } catch (Exception e) {
            logger.warn("removePetTag failed, userId={}", request.getUserId(), e);
        }
    }
}
