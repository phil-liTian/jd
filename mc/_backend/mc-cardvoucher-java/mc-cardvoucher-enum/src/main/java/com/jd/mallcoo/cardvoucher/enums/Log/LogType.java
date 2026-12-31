package com.jd.mallcoo.cardvoucher.enums.Log;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 日志类型
 */
public enum LogType implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 新增
     */
    Add(1, "新增"),

    /**
     * 修改
     */
    Update(2, "修改"),

    /**
     * 删除
     */
    Delete(3, "删除"),

    /**
     * 导入
     */
    Import(4, "导入"),

    /**
     * 修改库存
     */
    UpdateStoreCount(5, "修改库存"),

    /**
     * 统计
     */
    Statistics(6, "统计"),

    /**
     * 修改状态
     */
    UpdateState(7, "修改状态"),

    /**
     * 接口
     */
    API(8, "接口"),

    /**
     * 导入数据发现已经删除然后自动恢复
     */
    ImportDeleteRecovery(9, "导入数据发现已经删除然后自动恢复"),


    SubmitApproval(10,"提交审批"),
    SubmitApprovalRevoke(11,"提交审批撤销"),
    ApprovalRejection(12,"审批驳回"),
    ApprovalPass(13,"审批通过"),
    ;

    private final int code;
    private final String desc;

    LogType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
