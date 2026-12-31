package com.jd.mallcoo.sms.center.service.core.service;

import com.alibaba.excel.EasyExcel;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.multimedia.upload.client.model.FileRes;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.sms.center.common.data.BalanceNoticeSupplier;
import com.jd.mallcoo.sms.center.common.utils.FileUtil;
import com.jd.mallcoo.sms.center.common.utils.ModelConverterUtil;
import com.jd.mallcoo.sms.center.pojo.mongo.base.MallInfo;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsBalanceNotice;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.contract.response.notice.SmsBalanceDto;
import com.jd.mallcoo.sms.center.service.core.Utils.CustomCellWriteHandler;
import com.jd.mallcoo.sms.center.service.core.client.pmsapi.PmsServiceClient;
import com.jd.mallcoo.sms.center.service.core.client.pmsapi.dto.GetByMallIdRequest;
import com.jd.mallcoo.sms.center.service.core.client.pmsapi.dto.MallOperateInfoDetailDTO;
import com.jd.mallcoo.sms.center.service.core.client.thirdapi.ThirdApiClient;
import com.jd.mallcoo.sms.center.service.core.client.thirdapi.TrdHttpClient;
import com.jd.mallcoo.sms.center.service.core.client.thirdapi.dto.AnyHttpRequest;
import com.jd.mallcoo.sms.center.service.core.client.thirdapi.dto.AnyRequest;
import com.jd.mallcoo.sms.center.service.core.client.thirdapi.dto.sms.SmsBalanceModel;
import com.jd.mallcoo.sms.center.service.core.client.thirdapi.dto.sms.SmsBalanceParam;
import com.jd.mallcoo.sms.center.service.core.repository.mongo.BalanceNoticeRepo;
import com.jd.mallcoo.sms.center.service.core.repository.mongo.SmsSettingRepo;
import com.jd.mallcoo.sms.center.service.core.service.async.AsyncService;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import reactor.util.function.Tuple2;
import reactor.util.function.Tuples;

import java.io.File;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2024-02-22
 */
@Service
public class BalanceService {

    @Autowired
    private AsyncService asyncService;

    @Autowired
    private BalanceNoticeRepo balanceNoticeRepo;

    @Autowired
    private SmsSettingRepo smsSettingRepo;
    @Value("${upload.service.url}")
    private String uploadServiceUrl;

    @Autowired
    private ThirdApiClient thirdApi;

    @Autowired
    private TrdHttpClient trdHttpClient;

    @Autowired
    private PmsServiceClient pmsServiceClient;
    //region  短信中心余额提醒
    /**
     * 发送短信中心余额提醒通知
     * @return
     */
    public BizResult notice()
    {
        //获取所有通知
        asyncService.asyncDo(()->{
            balanceNotice();
        });
        return new BizResult();
    }

    /**
     * 发送通知详情
     */
    private void balanceNotice() {
        //获取所有通知
        var balanceNotices=balanceNoticeRepo.getSmsBalanceNoticeList();
        if(CollectionUtils.isEmpty(balanceNotices)){
             return ;
        }

        //获取所有需要通知的项目
        var malls=balanceNotices.stream()
                .map(SmsBalanceNotice::getNoticeMalls) // 获取每个 SmsBalanceNotice 中的 noticeMalls
                .flatMap(List::stream)// 将多个 List<NoticeMall> 合并为一个流
                .collect(Collectors.toList()); // 将合并后的流转换为 List<NoticeMall>

        if(CollectionUtils.isEmpty(malls)){
            return ;
        }

        //获取所有需要通知的项目ID
        var mallIds=malls.stream().map(MallInfo::getMallId).collect(Collectors.toList());

        if(CollectionUtils.isEmpty(mallIds)){
            return ;
        }

        //根据合作的供应商和需要通知的项目id获取短信配置
        var smsSettings = smsSettingRepo.getBalanceNoticeSmsSettings(BalanceNoticeSupplier.Supplier,mallIds);

        if(CollectionUtils.isEmpty(smsSettings)){
            return ;
        }

        List<SmsBalanceDto> AllSmsBalances=new ArrayList<>();

        for (var notice: balanceNotices) {
             if(CollectionUtils.isEmpty(notice.getNoticeMalls())){
                 continue;
             }
            List<SmsBalanceDto> noticeSmsBalances=new ArrayList<>();
            StringBuilder builder = new StringBuilder();
            for (var mall:notice.getNoticeMalls()) {
                //获取该项目下的短信配置
                List<SmsSetting> smsSets = smsSettings.stream()
                        .filter(f -> f.getMallId() == mall.getMallId())
                        .collect(Collectors.toList());
                for (var smsSetItem: smsSets){
                    var smsBalance=AllSmsBalances.stream().filter(item->item.getId().equals(smsSetItem.getId())).findFirst().orElse(null);
                    if(smsBalance==null){
                        try {
                            smsBalance= ModelConverterUtil.toVo(smsSetItem,SmsBalanceDto.class,(oldObj,newObj)->{
                                var newModel=(SmsBalanceDto)newObj;
                                var oldModel=(SmsSetting)oldObj;
                                newModel.setSmsSendTypeName(oldModel.getSmsSendType().getDesc());
                                newModel.setOwnerName(oldModel.getOwner().getDesc());
                                newModel.setSmsTypeName(oldModel.getSmsType().getDesc());
                            });
                            AnyRequest anyRequest=new AnyRequest();
                            anyRequest.setMallId(11210);
                            anyRequest.setMethod("GetSmsBalance");
                            SmsBalanceParam param=new SmsBalanceParam(smsBalance.getSupplier(), smsBalance.getUserId(), smsBalance.getPassword());
                            // 创建 ObjectMapper 对象
                            ObjectMapper objectMapper = new ObjectMapper();
                            anyRequest.setArgs(Arrays.asList(objectMapper.writeValueAsString(param)));
                            var thirdResult =thirdApi.AnyMallCard(anyRequest);
                            if(thirdResult.getCode()!=1||thirdResult.getData()==null){
                                continue;
                            }
                            var smsBalanceResult =objectMapper.readValue(thirdResult.getData(), SmsBalanceModel.class);
                            smsBalance.setBalance(smsBalanceResult.getBalance());
                            smsBalance.setNumber(smsBalanceResult.getNumber());
                            String balance ="";
                            if(!StringUtils.isEmpty(smsBalance.getNumber())){
                               balance = smsBalance.getNumber() + "条";
                            }
                            if (!StringUtils.isEmpty(smsBalance.getBalance())) {
                                if(!StringUtils.isEmpty(balance)){
                                    balance += "；";
                                }
                                balance += smsBalance.getBalance() + "元";
                            }
                            smsBalance.setBalanceStr(balance);
                            AllSmsBalances.add(smsBalance);
                        }catch (Exception ex){
                            continue;
                        }
                    }
                    // 添加邮件内容
                    builder.append("<tr style='height:35px;line-height:35px;'>");
                    builder.append(String.format("<td style='width:80px;text-align:center'>%s</td>", smsBalance.getMallId()));
                    String mallName = smsBalance.getMallName().equals(mall.getMallName()) ? mall.getMallName() : mall.getMallName();
                    builder.append(String.format("<td style='width:200px;text-align:center'>%s</td>", mallName));
                    builder.append(String.format("<td style='width:100px;text-align:center'>%s</td>",smsBalance.getSmsSendTypeName()));
                    builder.append(String.format("<td style='width:100px;text-align:center'>%s</td>", smsBalance.getOwnerName()));
                    builder.append(String.format("<td style='width:100px;text-align:center'>%s</td>", smsBalance.getSupplier()));
                    builder.append(String.format("<td style='width:80px;text-align:center'>%s</td>", smsBalance.getUserId()));
                    builder.append(String.format("<td style='width:250px;text-align:center'>%s</td>", smsBalance.getSmsTypeName()));
                    builder.append(String.format("<td style='width:80px;text-align:center'>%s</td>", smsBalance.getBalanceStr()));
                    builder.append("</tr>");
                    noticeSmsBalances.add(smsBalance);
                }
            }
            if(CollectionUtils.isEmpty(noticeSmsBalances)){
                continue;
            }
            //上传文件到oss
            var upLoadFileRes=upLoadFile(noticeSmsBalances,notice.getNoticeUserName());
            if(!upLoadFileRes.getT1()){
                continue;
            }
            SendEmail(builder.toString(),notice.getNoticeUserName(),notice.getNoticeUserEmail(),upLoadFileRes.getT2());
        }
    }
    //endregion

    //region 销控-余额提醒
    /**
     * 发送通知-接销控
     * @return
     */
    public BizResult operateNotice(){
        //获取所有通知
        asyncService.asyncDo(()->{
            balanceNoticeByOperate();
        });
        return new BizResult();
    }

    private void balanceNoticeByOperate(){
        //根据合作的供应商和需要通知的项目id获取短信配置
        var smsSettings = smsSettingRepo.getBalanceNoticeSmsSettings(BalanceNoticeSupplier.Supplier,null);
        if(CollectionUtils.isEmpty(smsSettings)){
            return ;
        }
        //所有要发的消息
        List<SmsBalanceDto> allSmsBalances=new ArrayList<>();
        // 根据mallId分组
        Map<Long, List<SmsSetting>> smsSettingMaps = smsSettings.stream()
                .collect(Collectors.groupingBy(SmsSetting::getMallId));
        // 循环查询数据信息
        smsSettingMaps.forEach((mallId, smsSettingList) -> {
                    try {
                        //region 获取运营信息
                        GetByMallIdRequest getByMallIdRequest = new GetByMallIdRequest();
                        getByMallIdRequest.setMallId(mallId);
                        getByMallIdRequest.setPageSize(1);
                        getByMallIdRequest.setPageIndex(1);
                        var getOperateInfoRes = pmsServiceClient.getOperateInfo(getByMallIdRequest);
                        if (getOperateInfoRes.data != null && getOperateInfoRes.data.data != null) {
                            MallOperateInfoDetailDTO mallOperateInfoDetailDTO = getOperateInfoRes.data.data;
                            String noticeUserName = StringUtils.isEmpty(mallOperateInfoDetailDTO.getCustManagerName()) ? mallOperateInfoDetailDTO.getCustManager() : mallOperateInfoDetailDTO.getCustManagerName();
                            String noticeUserMail = mallOperateInfoDetailDTO.getCustManagerEmail();
                            if (!StringUtils.isEmpty(noticeUserName) && !StringUtils.isEmpty(noticeUserMail)) {
                                for (var smsSetItem :
                                        smsSettingList) {
                                    try {
                                        var smsBalance = ModelConverterUtil.toVo(smsSetItem, SmsBalanceDto.class, (oldObj, newObj) -> {
                                            var newModel = (SmsBalanceDto) newObj;
                                            var oldModel = (SmsSetting) oldObj;
                                            newModel.setSmsSendTypeName(oldModel.getSmsSendType().getDesc());
                                            newModel.setOwnerName(oldModel.getOwner().getDesc());
                                            newModel.setSmsTypeName(oldModel.getSmsType().getDesc());
                                        });
                                        AnyRequest anyRequest = new AnyRequest();
                                        anyRequest.setMallId(11210);
                                        anyRequest.setMethod("GetSmsBalance");
                                        SmsBalanceParam param = new SmsBalanceParam(smsBalance.getSupplier(), smsBalance.getUserId(), smsBalance.getPassword());
                                        // 创建 ObjectMapper 对象
                                        ObjectMapper objectMapper = new ObjectMapper();
                                        anyRequest.setArgs(Arrays.asList(objectMapper.writeValueAsString(param)));
                                        var thirdResult = thirdApi.AnyMallCard(anyRequest);
                                        if (thirdResult.getCode() != 1 || thirdResult.getData() == null) {
                                            continue;
                                        }
                                        var smsBalanceResult = objectMapper.readValue(thirdResult.getData(), SmsBalanceModel.class);
                                        smsBalance.setBalance(smsBalanceResult.getBalance());
                                        smsBalance.setNumber(smsBalanceResult.getNumber());
                                        String balance = "";
                                        if (!StringUtils.isEmpty(smsBalance.getNumber())) {
                                            balance = smsBalance.getNumber() + "条";
                                        }
                                        if (!StringUtils.isEmpty(smsBalance.getBalance())) {
                                            if (!StringUtils.isEmpty(balance)) {
                                                balance += "；";
                                            }
                                            balance += smsBalance.getBalance() + "元";
                                        }
                                        smsBalance.setBalanceStr(balance);
                                        smsBalance.setNoticeUserMail(noticeUserMail);
                                        smsBalance.setNoticeUserName(noticeUserName);
                                        allSmsBalances.add(smsBalance);
                                    } catch (Exception ex) {
                                        continue;
                                    }
                                }
                            }
                        }
                        //endregion
                    }catch (Exception ex){

                    }
        });

        //判断发送的数据是否为空
        if(CollectionUtils.isEmpty(allSmsBalances)){
           return;
        }

        //分组获取发送数据的详情
        Map<String, List<SmsBalanceDto>> notices=allSmsBalances.stream()
                .collect(Collectors.groupingBy(SmsBalanceDto::getNoticeUserMail));

        //循环发送邮件
        notices.forEach((mail, smsBalances) ->{
            try {
                List<SmsBalanceDto> noticeSmsBalances=new ArrayList<>();
                StringBuilder builder = new StringBuilder();
                for (var smsBalance: smsBalances){
                    // 添加邮件内容
                    builder.append("<tr style='height:35px;line-height:35px;'>");
                    builder.append(String.format("<td style='width:80px;text-align:center'>%s</td>", smsBalance.getMallId()));
                    String mallName = smsBalance.getMallName();
                    builder.append(String.format("<td style='width:200px;text-align:center'>%s</td>", mallName));
                    builder.append(String.format("<td style='width:100px;text-align:center'>%s</td>",smsBalance.getSmsSendTypeName()));
                    builder.append(String.format("<td style='width:100px;text-align:center'>%s</td>", smsBalance.getOwnerName()));
                    builder.append(String.format("<td style='width:100px;text-align:center'>%s</td>", smsBalance.getSupplier()));
                    builder.append(String.format("<td style='width:80px;text-align:center'>%s</td>", smsBalance.getUserId()));
                    builder.append(String.format("<td style='width:250px;text-align:center'>%s</td>", smsBalance.getSmsTypeName()));
                    builder.append(String.format("<td style='width:80px;text-align:center'>%s</td>", smsBalance.getBalanceStr()));
                    builder.append("</tr>");
                    noticeSmsBalances.add(smsBalance);
                }
                if(!CollectionUtils.isEmpty(noticeSmsBalances)){
                    var notice=noticeSmsBalances.get(0);
                    //上传文件到oss
                    var upLoadFileRes=upLoadFile(noticeSmsBalances,notice.getNoticeUserName());
                    if(upLoadFileRes.getT1()){
                        SendEmail(builder.toString(),notice.getNoticeUserName(),notice.getNoticeUserMail(),upLoadFileRes.getT2());
                    }
                }
            }catch (Exception ex){

            }
        });
    }
    //endregion
    /**
     * 上传文件
     * @return
     */
    public Tuple2<Boolean,String> upLoadFile(List<SmsBalanceDto> data, String noticeName) {
        String fileName = String.format("%s.xlsx", LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")));
        var localFilePath = "/tmp/smsBalance/" + fileName;
        try {
            File file = new File(localFilePath);
            if (!file.getParentFile().exists()) {
                file.getParentFile().mkdirs();
            }
            EasyExcel.write(localFilePath, SmsBalanceDto.class).registerWriteHandler(new CustomCellWriteHandler()).sheet("sheet1").doWrite(data);
            com.jd.mallcoo.multimedia.upload.client.UploadUtil uploadUtil = new com.jd.mallcoo.multimedia.upload.client.UploadUtil();
            FileRes fileRes = uploadUtil.uploadFile(uploadServiceUrl, "public", localFilePath, AuthTypeEnum.SECRET);
            if (!StringUtils.isEmpty(fileRes.getErr())) {
                return Tuples.of(false, "生成文件失败-上传失败：" + fileRes.getErr());
            } else {
                var downLoadUrl = fileRes.getFullPath() + "?alias=" + new File(localFilePath).getName();
                return Tuples.of(true, downLoadUrl);
            }
        }catch (Exception ex)
        {
            return Tuples.of(false, "生成文件失败-上传失败：" + ex.getMessage());
        }finally {
            FileUtil.deleteDir(new File(localFilePath));
        }
    }

    /**
     * 邮件发送发送者ID
     */
    private final String EMAIL_SENDER_ID = "3";
    /**
     * 发邮件
     */
    public void SendEmail(String emailContent, String noticeUserName, String noticeUserMail, String excelPath){
        LocalDateTime now = LocalDateTime.now();
        DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy年MM月dd日HH时");
        String time = now.format(formatter);

        StringBuilder builder = new StringBuilder();
        builder.append("<div style='margin-left:50px;'>");
        builder.append(String.format("<p>%s：</p>", noticeUserName));
        builder.append(String.format("<p><span style='margin-left:25px'>您好，截止%s，您管理的项目短信余额情况如下。如余额不足请及时充值。</span><a href='%s'>点我查看/下载</a></p>", time, excelPath));
        builder.append("<table>");
        builder.append("<thead>");
        builder.append("<tr style='height:35px;line-height:35px; background-color:#eee;'>");
        builder.append("<th style='width:80px;text-align:center;'>项目ID</th>");
        builder.append("<th style='width:200px;text-align:center;'>项目</th>");
        builder.append("<th style='width:100px;text-align:center;'>发送类型</th>");
        builder.append("<th style='width:100px;text-align:center;'>所属</th>");
        builder.append("<th style='width:100px;text-align:center;'>供应商</th>");
        builder.append("<th style='width:100px;text-align:center;'>账号</th>");
        builder.append("<th style='width:80px;text-align:center;'>短信类型</th>");
        builder.append("<th style='width:250px;text-align:center;'>短信余额</th>");
        builder.append("</tr>");
        builder.append("</thead>");
        builder.append("<tbody style='font-size:13px'>");
        builder.append(emailContent);
        builder.append("</tbody>");
        builder.append("</table>");
        builder.append("</div>");
        AnyHttpRequest anyRequest=new AnyHttpRequest();
        anyRequest.setMallId(10000);
        anyRequest.setMethod("SendEmail");
        anyRequest.setRequestObj(Arrays.asList(builder.toString(),"1",EMAIL_SENDER_ID,"短信余额通知",noticeUserMail));
        var thirdResult =trdHttpClient.Any(anyRequest);
    }

}
