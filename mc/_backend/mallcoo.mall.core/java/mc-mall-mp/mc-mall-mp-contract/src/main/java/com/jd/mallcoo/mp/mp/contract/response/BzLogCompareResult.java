package com.jd.mallcoo.mp.mp.contract.response;

import lombok.Data;

import java.util.List;

/**
 * 业务日志对比结果
 * 对应 .NET: BzLogController.CompareDetails 返回的 { total, bzLogs }
 * <p>
 * queryType=1 时返回两条选中日志的对比，queryType=2 时返回当前日志与临近上一条的对比。
 *
 * @author mallcoo
 */
@Data
public class BzLogCompareResult {

    /**
     * 对比日志总数
     */
    private int total;

    /**
     * 对比日志列表
     */
    private List<BzLogModel> bzLogs;

    /**
     * 构造对比结果
     *
     * @param total  总数
     * @param bzLogs 日志列表
     */
    public BzLogCompareResult(int total, List<BzLogModel> bzLogs) {
        this.total = total;
        this.bzLogs = bzLogs;
    }
}
