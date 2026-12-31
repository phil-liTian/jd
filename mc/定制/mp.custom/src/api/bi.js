import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_Custom;

export function getTaikooliMallSalesImportToSPLBIProgress(data) {
    return request({
        url: baseUrl + "/BI/TaikooliMallSalesImportToSPLBI/Progress",
        data
    });
}