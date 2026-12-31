package com.jd.paas.custom.task.core.dto;

import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/3/11 16:23
 * @Desc TODO
 */
@Data
public class OpenCardNotifyDto {
    private long UID;
    private long MallID;
    private String CardNo;
    private String Mobile;
}
