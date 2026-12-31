package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.date.DateTime;
import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.util.CollectionUtils;
import com.google.common.base.Joiner;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.FileUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.gh.GreenConventionShopDto;
import com.jd.mallcoo.custom.mp.contract.dto.gh.InviteRecordDto;
import com.jd.mallcoo.custom.mp.contract.dto.huexi.OwnerDto;
import com.jd.mallcoo.custom.mp.contract.request.gh.GreenConventionShopListRequest;
import com.jd.mallcoo.custom.mp.contract.request.gh.InviteRecordRequest;
import com.jd.mallcoo.custom.mp.contract.request.huaxi.OwnerListRequest;
import com.jd.mallcoo.custom.mp.contract.request.huaxi.UpdateOwnerRequest;
import com.jd.mallcoo.custom.mp.contract.request.huaxi.UpdateOwnerStatusRequest;
import com.jd.mallcoo.custom.mpcore.client.dto.BaseMcAPIResponse;
import com.jd.mallcoo.custom.mpcore.client.mpMallClient.MpServiceClient;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.gh.GHGreenConventionShopRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.huaxi.HuaXiOwnerRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.huaxi.OwnerInviteRepository;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.CommonUploadUtil;
import com.jd.mallcoo.custom.mpcore.utils.EasyExcelUtils;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.huaxi.HuaXiOwner;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.mall.contract.service.GetExportRequest;
import com.jd.mallcoo.mall.contract.service.UpdateExportRequest;
import com.jd.mallcoo.mall.contract.service.dto.ExportDTO;
import com.jd.mallcoo.mall.contract.service.dto.ExportSimDTO;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.multimedia.upload.client.model.FileRes;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.io.File;
import java.io.InputStream;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.function.Consumer;
import java.util.function.Function;
import java.util.regex.Pattern;

/**
 * @author liuxiaoqing45
 * @date 2024-08-07
 */
@Service
public class GHService extends ServiceBase {

    //region 业主
    @Autowired
    private HuaXiOwnerRepository huaXiOwnerRepository;

    @Autowired
    private ClientUser clientuser;

    @Autowired
    private AsyncService asyncService;

    @Autowired
    private MpServiceClient mpServiceClient;

    @Autowired
    private CommonUploadUtil commonUploadUtil;

    @Autowired
    private OwnerInviteRepository ownerInviteRepository;

    @Autowired
    private GHGreenConventionShopRepository ghGreenConventionShopRepository;

    /**
     *获取列表
     * @param request
     * @return
     */
    public BizResult<Pager<OwnerDto>> getOwnerList(OwnerListRequest request){
        List<Criteria> cris=new ArrayList<>();
        cris.add(Criteria.where("MallID").is(request.getMallID()));
        if(!StringUtils.isEmpty(request.getMobile())){
            cris.add(Criteria.where("Mobile").is(request.getMobile()));
        }
        if(!StringUtils.isEmpty(request.getCardMobile())){
            cris.add(new Criteria().orOperator(Criteria.where("CardMobile").is(request.getCardMobile()),
                    Criteria.where("CardMobile").is("").and("Mobile").is(request.getCardMobile())));
        }
        Criteria criteria=new Criteria().andOperator(cris);
        var result = huaXiOwnerRepository.getPage(request.getPageIndex(),request.getPageSize(),
                criteria, OwnerDto.class, DBConsts.CREATE_TIME);
        return new BizResult(result);
    }

    private Integer exportType=20077;
    /**
     * 导入业主
     * @return
     */
    public BizResult importOwner(InputStream inputStream, long mallId) {
        //region
        GetExportRequest getExportRequest = new GetExportRequest();
        getExportRequest.setExportType(exportType);
        ResultVO<BizResult<ExportDTO>> export = mpServiceClient.getExport(getExportRequest);
        long downloadId = 0;
        if (export.code == 1 && export.data.bizCode == 1 && export.data.getData() != null) {
            downloadId = export.data.getData().getId();
        } else {
            AddExportRequest addExportRequest = new AddExportRequest();
            addExportRequest.setUserID(getCurrUser().getId());
            addExportRequest.setUserName(getCurrUser().getName());
            addExportRequest.setMallID(mallId);
            addExportRequest.setExportType(exportType);
            addExportRequest.setFilterExp(DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()));
            addExportRequest.setGroupID(0L);
            ResultVO<BizResult<ExportSimDTO>> bizResultResultVO = mpServiceClient.addExport(addExportRequest);
            if (bizResultResultVO.code == 0 || bizResultResultVO.data.bizCode == 0 || bizResultResultVO.data.getData() == null) {
                throw new BizException(0, bizResultResultVO.data.getMsg());
            }
            downloadId = bizResultResultVO.data.getData().getId();
            if (downloadId == 0) {
                throw new BizException(0, bizResultResultVO.data.getData().getMsg());
            }
        }
        long finalDownloadId = downloadId;
        asyncService.asyncDo(() -> {
            try {
                EasyExcelUtils.handle(inputStream, 0, 1, bathSaveOwner(mallId, finalDownloadId), checkOwner(), UpdateOwnerRequest.class);
            } catch (Exception ex) {
                UpdateExportRequest updateExportRequest = new UpdateExportRequest();
                updateExportRequest.setId(finalDownloadId);
                updateExportRequest.setStatus(4);
                updateExportRequest.setDesc("处理文件报错：" + ex.getMessage());
            }
        });
        return new BizResult();
    }

    /**
     * 导出业主
     * @param request
     * @return
     */
    public BizResult exportOwner(OwnerListRequest request){
        //region
        GetExportRequest getExportRequest = new GetExportRequest();
        getExportRequest.setExportType(exportType);
        ResultVO<BizResult<ExportDTO>> export = mpServiceClient.getExport(getExportRequest);
        long downloadId = 0;
        if (export.code == 1 && export.data.bizCode == 1 && export.data.getData() != null) {
            downloadId = export.data.getData().getId();
        } else {
            AddExportRequest addExportRequest = new AddExportRequest();
            addExportRequest.setUserID(getCurrUser().getId());
            addExportRequest.setUserName(getCurrUser().getName());
            addExportRequest.setMallID(request.getMallID());
            addExportRequest.setExportType(exportType);
            addExportRequest.setFilterExp(JsonUtil.obj2String(new HashMap<String, Object>() {{
                put("Mobile", request.getMobile());
                put("MallID", request.getMallID());
            }}));
            addExportRequest.setGroupID(0L);
            ResultVO<BizResult<ExportSimDTO>> bizResultResultVO = mpServiceClient.addExport(addExportRequest);
            if (bizResultResultVO.code == 0 || bizResultResultVO.data.bizCode == 0 || bizResultResultVO.data.getData() == null) {
                throw new BizException(0, bizResultResultVO.data.getMsg());
            }
            downloadId = bizResultResultVO.data.getData().getId();
            if (downloadId == 0) {
                throw new BizException(0, bizResultResultVO.data.getData().getMsg());
            }
        }
        long finalDownloadId = downloadId;
        asyncService.asyncDo(() -> {
            try {
                Criteria criteria = Criteria.where("MallID")
                        .is(request.getMallID());
                if(!StringUtils.isEmpty(request.getMobile())){
                    criteria = criteria.and("Mobile").is(request.getMobile());
                }
                var data = huaXiOwnerRepository.query(criteria, query -> query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID)));
                List<String> exportField=new ArrayList(){
                    {
                        add("mobile");
                        add("userName");
                        add("address");
                        add("cardNo");
                        add("statusName");
                    }
                };
                commonUploadUtil.exportExcel(ModelConverterUtil.toVos(data, OwnerDto.class),finalDownloadId,exportField,
                        "业主导出"+ DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx",OwnerDto.class);
            } catch (Exception ex) {
                UpdateExportRequest updateExportRequest = new UpdateExportRequest();
                updateExportRequest.setId(finalDownloadId);
                updateExportRequest.setStatus(4);
                updateExportRequest.setDesc("导出失败：" + ex.getMessage());
            }
        });
        return new BizResult();
    }
    /**
     * 保存数据
     * @param request
     */
    public BizResult<OwnerDto> updateOwner(UpdateOwnerRequest request) {
        var owner = ModelConverterUtil.toVo(request, HuaXiOwner.class);
        defaualVal(owner);
        owner.setStatus(1);
        owner.setMallid(request.getMallId());
        var oldOwner=huaXiOwnerRepository.getOwnerByMobile(request.getMallId(), request.getMobile());
        if (oldOwner!=null) {//已存在
            return new BizResult<>(0,"重复添加",ModelConverterUtil.toVo(oldOwner, OwnerDto.class));
        } else {
            owner = huaXiOwnerRepository.saveEntity(owner);
            if(owner.getId()>0){
                var cardConfig = getExtConfig(owner.getMallid(), "GH_Owner");
                if (StringUtils.isEmpty(cardConfig)) {
                    huaXiOwnerRepository.addLog(owner.getId(), new OperateLog(0, "系统功能", LocalDateTime.now(), "未查询到可调整的卡"));
                } else {
                    var cardConfigList = cardConfig.split("\\|");
                    owner=updateCard(owner,cardConfig);
                }
                var result = ModelConverterUtil.toVo(owner, OwnerDto.class);
                return new BizResult<>(result);
            }else{
                return new BizResult<>(0,"添加失败");
            }

        }
    }

    /**
     * 变更卡等级
     * @return
     */
    public HuaXiOwner updateCardType(HuaXiOwner owner,Integer cardTypeId,String cardTypeTitle,String  cardConfig) {
        //region 判断会员是否存在
        BaseMcAPIResponse<GetMallCardResponse> cardRes=null;
        if (owner.getUserId() == null || owner.getUserId() <= 0) {
            cardRes = clientuser.getMallCard(new GetMallCardRequest(owner.getMallid(), 0, "", owner.getMobile()));
            if (cardRes.getCode() == 1) {
                owner = huaXiOwnerRepository.updateCardBefore(owner.getId(), cardRes.getData().getUID(), cardRes.getData().getCardNo(),
                        cardRes.getData().getCardTypeID(), cardRes.getData().getCardTitle(), new OperateLog(0, "系统功能", LocalDateTime.now(), "获取会员信息成功"));
            }
        }
        //endregion
        if (owner.getUserId() != null && owner.getUserId() > 0 && cardTypeId != null) {
            UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
            updateMallCardRequest.setMallId(owner.getMallid());
            updateMallCardRequest.setuId(owner.getUserId());
            Map<String, String> map = new HashMap<>();
            map.put("MemberCardConfigID", String.valueOf(cardTypeId));
            map.put("GraderecordRemark", "定制功能：业主-手动调整卡级");
            updateMallCardRequest.setUpdateDic(map);
            var updateCardRes = clientuser.updateMallCard(updateMallCardRequest);
            if (updateCardRes.getCode() != 1) {
                //return new BizResult(updateCardRes.getCode(), updateCardRes.getMessage());
                owner = huaXiOwnerRepository.addLog(owner.getId(), new OperateLog(0,
                        "系统功能", LocalDateTime.now(), "调整卡等级失败：" + updateCardRes.getMessage()));
            } else {
                owner = huaXiOwnerRepository.updateCard(owner.getId(), cardTypeId,
                        cardTypeTitle, new OperateLog(0, "系统功能", LocalDateTime.now(), "调整卡级成功"));
            }
        }
        //endregion
        return owner;
    }

    /**
     *变更会员且打标签
     *
     * @return
     */
    public HuaXiOwner updateCard(HuaXiOwner owner,String ownerConfig) {
        var ownerConfigArray = ownerConfig.split("\\|");
        //region 获取会员
        GetMallCardResponse mallCard = null;
        try {
            var cardRes = clientuser.getMallCard(new GetMallCardRequest(owner.getMallid(),
                    0, "", owner.getMobile()));
            if (cardRes.getCode() == 1 && cardRes.getData() != null) {
                owner = huaXiOwnerRepository.updateCardBefore(owner.getId(), cardRes.getData().getUID(),  cardRes.getData().getMobile(),cardRes.getData().getCardNo(),
                        cardRes.getData().getCardTypeID(), cardRes.getData().getCardTitle(), new OperateLog(0, "系统功能", LocalDateTime.now(), "获取会员信息成功"));
                mallCard = cardRes.getData();
            } else {
                huaXiOwnerRepository.addLog(owner.getId(), MessageFormat.format("获取会员卡等级失败:{0}",
                        JsonUtil.obj2String(cardRes)));
                //throw new BizException(0, "获取会员卡等级失败");
            }
        } catch (Exception ex) {
            huaXiOwnerRepository.addLog(owner.getId(), MessageFormat.format("获取会员卡等级异常:{0}", ex.getMessage()));
            //throw new BizException(0, "获取会员卡等级异常");
        }
        //endregion
        try {
            //region 获取商场卡配置 &判断是否升降级
            List<MemberCardConfigModel> mallCardSetting = null;
            try {
                var mallCardSettingRes = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(owner.getMallid()));
                if (mallCardSettingRes.getCode() != 1 || mallCardSettingRes.getData() == null) {
                    huaXiOwnerRepository.addLog(owner.getId(), MessageFormat.format("获取商场卡配置失败:{0}", JsonUtil.obj2String(mallCardSettingRes)));
                    throw new BizException(0, "获取商场卡配置失败");
                }
                mallCardSetting = mallCardSettingRes.getData();
                huaXiOwnerRepository.addLog(owner.getId(), "获取商场卡配置成功");
            } catch (Exception ex) {
                huaXiOwnerRepository.addLog(owner.getId(), MessageFormat.format("获取商场卡配置异常:{0}", ex.getMessage()));
                throw new BizException(0, "获取商场卡配置异常");
            }
            var tagCardLevel = mallCardSetting.stream().filter(x -> Long.valueOf(ownerConfigArray[0]).equals(x.getId())).findAny();
            if (tagCardLevel.isEmpty()) {
                huaXiOwnerRepository.addLog(owner.getId(), MessageFormat.format("调整卡等级失败:{0}", "目标卡等级错误"));
                throw new BizException(0, "调整卡等级失败:目标卡等级错误");
            }
            if (tagCardLevel.get().getCardLevel() <= mallCard.getCardLevel()) {
                huaXiOwnerRepository.addLog(owner.getId(), MessageFormat.format("调整卡等级失败:{0}", "会员等级等于或高于业主卡等级"));
                throw new BizException(0, "调整卡等级失败:会员等级等于或高于业主卡等级");
            }
            //endregion
            //region 变更卡等级
            try {
                UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
                updateMallCardRequest.setMallId(owner.getMallid());
                updateMallCardRequest.setuId(owner.getUserId());
                Map<String, String> map = new HashMap<>();
                map.put("MemberCardConfigID", ownerConfigArray[0]);
                map.put("GraderecordRemark", "定制功能：业主-手动调整卡级");
                updateMallCardRequest.setUpdateDic(map);
                var updateCardRes = clientuser.updateMallCard(updateMallCardRequest);
                if (updateCardRes.getCode() != 1) {
                    huaXiOwnerRepository.addLog(owner.getId(), MessageFormat.format("调整卡等级失败:{0}", updateCardRes.getMessage()));
                } else {
                    owner = huaXiOwnerRepository.updateCard(owner.getId(), Integer.parseInt(ownerConfigArray[0]),
                            ownerConfigArray[1], new OperateLog(0, "系统功能", LocalDateTime.now(), "调整卡级成功"));
                }
            } catch (Exception ex) {
                huaXiOwnerRepository.addLog(owner.getId(), MessageFormat.format("调整卡等级异常:{0}", ex.getMessage()));
            }
            //endregion
        }catch (Exception ex){

        }


        //region 打标签
        try {
            HuaXiOwner finalOwner = owner;
            var userTags = clientuser.GetMemberTagByUserID(new GetMemberTagByUserIDRequest() {{
                setUserId(finalOwner.getUserId());
                setMallid(finalOwner.getMallid());
            }});
            if (userTags.getCode() != 1) {
                throw new BizException(0, userTags.getMessage());
            } else {
                if (userTags.getData().getMemberTagList().stream().noneMatch(x -> x.getId().equals(Long.valueOf(ownerConfigArray[4])))) {
                    var addTag = clientuser.addMemberTag(new AddMemberTagRequest() {{
                        setMallID(finalOwner.getMallid());
                        setMobile(finalOwner.getMobile());
                        setMemberTagIDList(new ArrayList<>() {{
                            add(Long.valueOf(ownerConfigArray[0]));
                        }});
                        setRemark("业主认证");
                    }});
                    if (addTag.getCode() == 1) {
                        huaXiOwnerRepository.addLog(owner.getId(), MessageFormat.format("打标签成功:{0}", ownerConfigArray[0]));
                    } else {
                        huaXiOwnerRepository.addLog(owner.getId(), MessageFormat.format("打标签失败:{0}，{1}", ownerConfigArray[0], addTag.getMessage()));
                        //throw new BizException(0, "打标签失败:" + addTag.getMessage());
                    }
                } else {
                    huaXiOwnerRepository.addLog(owner.getId(), MessageFormat.format("无需打标签:{0}", ownerConfigArray[0]));
                }
            }
        } catch (Exception ex) {
            huaXiOwnerRepository.addLog(owner.getId(), "打标签异常:" + ex.getMessage());
            //throw new BizException(0, "打标签异常:" + ex.getMessage());
        }
        //endregion
        return owner;
    }
    /**
     * 更新业主状态
     * @param request
     * @return
     */
    public BizResult updateOwnerStatus(UpdateOwnerStatusRequest request) {
        if (request.getStatus() != 1 && request.getStatus() != 2) {
            return new BizResult(0, "参数异常");
        }
        var owner = huaXiOwnerRepository.getOwner(request.getMallID(), request.getId());
        if (owner == null) {
            return new BizResult(0, "业主不存在");
        }
        owner = huaXiOwnerRepository.updateStatus(request.getMallID(), request.getId(), request.getStatus(),
                new OperateLog(getCurrUser().getId(), getCurrUser().getName(), LocalDateTime.now(), "变更状态为" + (request.getStatus() == 1 ? "正常" : "禁用")));
        if (owner == null) {
            return new BizResult(0, "操作失败");
        }
        var cardConfig = getExtConfig(owner.getMallid(), "GH_Owner");
        if (StringUtils.isEmpty(cardConfig)) {
            return new BizResult(0, "配置异常");
        }
        if (owner.getStatus() == 1) {
            owner = updateCard(owner, cardConfig);
        } else if (owner.getStatus() == 2) {
            owner = updateCardType(owner, request.getCardTypeId(), request.getCardTypeTitle(), cardConfig);
            HuaXiOwner finalOwner = owner;
            asyncService.asyncDo(() -> {
                var cardConfigList = cardConfig.split("\\|");
                var userTags = clientuser.GetMemberTagByUserID(new GetMemberTagByUserIDRequest() {{
                    setMallid(finalOwner.getMallid());
                    setUserId(finalOwner.getUserId());
                }});
                if (userTags.getCode() == 1 && userTags.getData().getMemberTagList().stream().anyMatch(x -> x.getId().equals(Long.valueOf(cardConfigList[2])))) {
                    clientuser.DeleteMemberTag(new DeleteMemberTagRequest() {{
                        setMallID(finalOwner.getMallid());
                        setMobile(finalOwner.getMobile());
                        setMemberTagIDList(new ArrayList<>() {{
                            add(Long.valueOf(cardConfigList[4]));
                        }});
                        setRemark("禁用业主身份");
                    }});
                }
            });
        }
        return new BizResult();
    }

    @Value("${upload.service.url}")
    private String uploadServiceUrl;
    /**
     *批量执行数据
     * @param mallId
     * @return
     */
    private Consumer<List<UpdateOwnerRequest>> bathSaveOwner(long mallId, long finalDownloadId) {
        return list -> {
            //region
            UpdateExportRequest updateExportRequest = new UpdateExportRequest();
            //endregion
            try {
                List<OwnerDto> results = new ArrayList<>();
                for (var item : list) {
                    var ownerItem = ModelConverterUtil.toVo(item, OwnerDto.class);
                    try {
                        item.setMallId(mallId);
                        var updateOwnerRes = updateOwner(item);
                        if(updateOwnerRes.getBizCode()!=1){
                            if(updateOwnerRes.getData()!=null){
                                ownerItem=updateOwnerRes.getData();
                            }
                            ownerItem.setRemarks(updateOwnerRes.getMsg());
                        }else{
                            ownerItem=updateOwnerRes.getData();
                        }

                    } catch (Exception ex) {
                        ownerItem.setRemarks("操作失败" + ex.getMessage());
                    }
                    results.add(ownerItem);
                }
                var localFilePath = "/tmp/" + "业主导入执行结果" + DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx";
                File file = new File(localFilePath);
                if (!file.getParentFile().exists()) {
                    file.getParentFile().mkdirs();
                }
                EasyExcel.write(localFilePath, OwnerDto.class).sheet("sheet1").doWrite(results);
                try {
                    com.jd.mallcoo.multimedia.upload.client.UploadUtil uploadUtil = new com.jd.mallcoo.multimedia.upload.client.UploadUtil();
                    FileRes fileRes = uploadUtil.uploadFile(uploadServiceUrl, "public", localFilePath, AuthTypeEnum.SECRET);
                    if (!StringUtils.isEmpty(fileRes.getErr())) {
                        updateExportRequest.setId(finalDownloadId);
                        updateExportRequest.setStatus(4);
                        updateExportRequest.setDesc("生成文件失败-上传失败：" + fileRes.getErr());
                    } else {
                        var downLoadUrl = fileRes.getFullPath() + "?alias=" + new File(localFilePath).getName();
                        updateExportRequest.setId(finalDownloadId);
                        updateExportRequest.setStatus(3);
                        updateExportRequest.setDesc("业主导入执行结果");
                        updateExportRequest.setDownloadUrl(downLoadUrl);
                    }
                } catch (Exception ex) {
                    updateExportRequest.setId(finalDownloadId);
                    updateExportRequest.setStatus(4);
                    updateExportRequest.setDesc("生成文件失败-上传失败：" + ex.getMessage());
                } finally {
                    FileUtil.deleteDir(new File(localFilePath));
                }
            } catch (Exception ex) {
                updateExportRequest.setId(finalDownloadId);
                updateExportRequest.setStatus(4);
                updateExportRequest.setDesc("生成文件失败-上传失败：" + ex.getMessage());
            } finally {
                mpServiceClient.updateExport(updateExportRequest);
            }
        };
    }

    /**
     * 获取数据
     * @return
     */
    private Function<List<UpdateOwnerRequest>, Boolean> checkOwner() {
        return list -> {
            if (CollectionUtils.isEmpty(list)) {
                return true;
            }
            // 错误信息列表
            ArrayList<String> errorMsgList = new ArrayList<>();
            for (var item : list) {
                String msg = item.validate();
                if (StringUtils.isNotEmpty(msg)) {
                    errorMsgList.add(String.format("第%d行%s", item.getRowIndex(), msg));
                }
            }
            if (!errorMsgList.isEmpty()) {
                throw new BizException(0, Joiner.on(",").join(errorMsgList));
            }
            return true;
        };
    }
    //endregion

    //region 业主邀请
    public  BizResult<Pager<InviteRecordDto>>  getInviteRecordList(InviteRecordRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID)
                .is(request.getMallID());
        if(!StringUtils.isEmpty(request.getInviteMobile())){
            criteria = criteria.and("InviteMobile").is(request.getInviteMobile());
        }
        if(!StringUtils.isEmpty(request.getBeInviteMobile())){
            criteria = criteria.and("BeInviteMobile").is(request.getBeInviteMobile());
        }
        var result = ownerInviteRepository.getPage(request.getPageIndex(),request.getPageSize(),
                criteria, InviteRecordDto.class, DBConsts.CREATE_TIME);
        return new BizResult(result);
    }
    //endregion

    //region 绿色公约商户
     public BizResult<Pager<GreenConventionShopDto>> getGreenConventionShopList(GreenConventionShopListRequest request)
     {
         Criteria criteria = Criteria.where(DBConsts.MAll_ID)
                 .is(request.getMallID());
         if(!StringUtils.isEmpty(request.getShopCode())){
             Pattern pattern = Pattern.compile("^.*" + request.getShopCode() + ".*$", Pattern.CASE_INSENSITIVE);
             try {
                 criteria.orOperator(Criteria.where("ShopId")
                         .is(Long.parseLong(request.getShopCode())),Criteria.where("ShopCode")
                                 .is(request.getShopCode()),Criteria.where("ShopName")
                                         .regex(pattern)) ;
             }catch (Exception ex){
                 criteria.orOperator(Criteria.where("ShopCode")
                         .is(request.getShopCode()),Criteria.where("ShopName")
                         .regex(pattern)) ;
             }
         }
         var result = ghGreenConventionShopRepository.getPage(request.getPageIndex(),request.getPageSize(),
                 criteria, GreenConventionShopDto.class, DBConsts.CREATE_TIME);
         return new BizResult(result);
     }
    //endregion
}
