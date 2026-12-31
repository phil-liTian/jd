package com.jd.mallcoo.cardvoucher.mp.website.core;

import com.jd.mallcoo.cardvoucher.mp.website.config.WebConfig;
import com.jd.mallcoo.framework.utils.JsonUtil;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.HttpMethod;
import org.springframework.http.ResponseEntity;
import org.springframework.stereotype.Component;
import org.springframework.web.client.RestTemplate;

import javax.annotation.PostConstruct;
import java.util.ArrayList;
import java.util.List;

/**
 * 读取API客户端
 * 用于调用外部API接口获取数据
 */
@Slf4j
@Component
public class ReadApiClient {

    @Autowired
    private  RestTemplate restTemplate;
    private String loadUrl;

    // 单例模式
    private static ReadApiClient instance;
//
//    public ReadApiClient() {
//        this.restTemplate = new RestTemplate();
//        this.loadUrl = WebConfig.getLoadUrl();
//    }





    /**
     * 获取商场抽奖列表
     *
     * @param mid 商场ID
     * @return 抽奖列表
     */
    public List<InterfaceDataModel> getLotteryList(Long mid) {
        List<InterfaceDataModel> lotteryList = new ArrayList<>();
        
        try {
            String url = String.format("%s/api/lottery/GetLotteryList?mallID=%s&type=1", loadUrl, mid);
            ResponseEntity<String> response = restTemplate.exchange(
                    url, 
                    org.springframework.http.HttpMethod.GET, 
                    null, 
                    String.class
            );

            if (response.getStatusCode().is2xxSuccessful() && response.getBody() != null) {
                // 解析响应数据
                CResponseModel<List<LotterModel>> result = JsonUtil.parseObject(response.getBody(), 
                        new com.fasterxml.jackson.core.type.TypeReference<CResponseModel<List<LotterModel>>>() {});

                if (result != null && result.getCode() == 0 && result.getData() != null) {
                    List<LotterModel> list = result.getData();
                    for (LotterModel item : list) {
                        InterfaceDataModel model = new InterfaceDataModel();
                        model.setId(item.getId());
                        model.setName(item.getName());
                        model.setTypeName(getTypeName(item.getType()));
                        model.setTicketTime(item.getDisplayTimeBegin().format(java.time.format.DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + "|" +
                                item.getDisplayTimeEnd().format(java.time.format.DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                        if (item.getListDisplayTimeBegin() != null) {
                            model.setDisplayTime(item.getListDisplayTimeBegin().format(java.time.format.DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + "|" +
                                    item.getListDisplayTimeEnd().format(java.time.format.DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                        } else {
                            model.setDisplayTime("");
                        }
                        lotteryList.add(model);
                    }
                }
            }
        } catch (Exception e) {
            log.error("获取商场抽奖列表失败, mallID: {}", mid, e);
        }

        return lotteryList;
    }

    /**
     * 获取类型名称
     *
     * @param type 类型值
     * @return 类型名称
     */
    private String getTypeName(int type) {
        String str = "";
        switch (type) {
            case 4: // 大转盘
                str = "大转盘";
                break;
            case 5: // 刮刮乐
                str = "刮刮乐";
                break;
            case 6: // 老虎机
                str = "老虎机";
                break;
            case 9: // 摇一摇
                str = "摇一摇";
                break;
            default:
                break;
        }
        return str;
    }

    /**
     * 接口数据模型
     */
    public static class InterfaceDataModel {
        private Long id;
        private String name;
        private String typeName;
        private String ticketTime;
        private String displayTime;

        public Long getId() {
            return id;
        }

        public void setId(Long id) {
            this.id = id;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getTypeName() {
            return typeName;
        }

        public void setTypeName(String typeName) {
            this.typeName = typeName;
        }

        public String getTicketTime() {
            return ticketTime;
        }

        public void setTicketTime(String ticketTime) {
            this.ticketTime = ticketTime;
        }

        public String getDisplayTime() {
            return displayTime;
        }

        public void setDisplayTime(String displayTime) {
            this.displayTime = displayTime;
        }
    }

    /**
     * 抽奖模型
     */
    public static class LotterModel {
        private Long id;
        private String name;
        private int type;
        private java.time.LocalDateTime displayTimeBegin;
        private java.time.LocalDateTime displayTimeEnd;
        private java.time.LocalDateTime listDisplayTimeBegin;
        private java.time.LocalDateTime listDisplayTimeEnd;

        public Long getId() {
            return id;
        }

        public void setId(Long id) {
            this.id = id;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public int getType() {
            return type;
        }

        public void setType(int type) {
            this.type = type;
        }

        public java.time.LocalDateTime getDisplayTimeBegin() {
            return displayTimeBegin;
        }

        public void setDisplayTimeBegin(java.time.LocalDateTime displayTimeBegin) {
            this.displayTimeBegin = displayTimeBegin;
        }

        public java.time.LocalDateTime getDisplayTimeEnd() {
            return displayTimeEnd;
        }

        public void setDisplayTimeEnd(java.time.LocalDateTime displayTimeEnd) {
            this.displayTimeEnd = displayTimeEnd;
        }

        public java.time.LocalDateTime getListDisplayTimeBegin() {
            return listDisplayTimeBegin;
        }

        public void setListDisplayTimeBegin(java.time.LocalDateTime listDisplayTimeBegin) {
            this.listDisplayTimeBegin = listDisplayTimeBegin;
        }

        public java.time.LocalDateTime getListDisplayTimeEnd() {
            return listDisplayTimeEnd;
        }

        public void setListDisplayTimeEnd(java.time.LocalDateTime listDisplayTimeEnd) {
            this.listDisplayTimeEnd = listDisplayTimeEnd;
        }
    }
}
