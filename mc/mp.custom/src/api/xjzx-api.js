import { requestV2 } from "@/utils/request";
import axios from "axios";

const baseUrlv3 = process.env.VUE_APP_CustomV3;

// 下载二进制文件（Blob），不走业务拦截器
function downloadBlob(opts) {
    return axios({
        method: "post",
        withCredentials: true,
        timeout: 120000,
        responseType: "blob",
        headers: { "Content-Type": "application/json" },
        ...opts,
    });
}

// ====================== 新嘉中心-扫码升级会员等级 ======================

// 分页查询扫码升级活动列表
export function getXJZXQRUpgradeConfigList(data) {
    return requestV2({
        url: baseUrlv3 + "/XJZX/GetQRUpgradeConfigList",
        data,
    });
}

// 获取扫码升级活动配置详情
export function getXJZXQRUpgradeConfig(data) {
    return requestV2({
        url: baseUrlv3 + "/XJZX/GetQRUpgradeConfig",
        data,
    });
}

// 新增/编辑扫码升级活动配置
export function saveXJZXQRUpgradeConfig(data) {
    return requestV2({
        url: baseUrlv3 + "/XJZX/SaveQRUpgradeConfig",
        data,
    });
}

// 更新扫码升级活动状态
export function updateXJZXQRUpgradeConfigStatus(data) {
    return requestV2({
        url: baseUrlv3 + "/XJZX/UpdateQRUpgradeConfigStatus",
        data,
    });
}

// 批量生成二维码并导出ZIP压缩包
export function generateXJZXQRCodes(data) {
    return downloadBlob({
        url: baseUrlv3 + "/XJZX/GenerateQRCodes",
        data,
    });
}

// 分页查询扫码升级参与记录
export function getXJZXQRUpgradeRecordList(data) {
    return requestV2({
        url: baseUrlv3 + "/XJZX/GetQRUpgradeRecordList",
        data,
    });
}

// 查询升级状态枚举字典
export function getXJZXUpgradeStatusEnums(data) {
    return requestV2({
        url: baseUrlv3 + "/XJZX/GetUpgradeStatusEnums",
        data,
    });
}

// 导出扫码升级参与记录
export function exportXJZXQRUpgradeRecordList(data) {
    return downloadBlob({
        url: baseUrlv3 + "/XJZX/ExportQRUpgradeRecordList",
        data,
    });
}