import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_CustomV3
const baseUrltaikooli = process.env.VUE_APP_Taikooli

export function qryTaskConfigPage(data) {
    return request({
        url: baseUrl + '/SHJLMp/qryTaskConfigPage',
        method: 'post',
        data,
    })
}

export function qryBaseConfig(data) {
    return request({
        url: baseUrl + '/SHJLMp/qryBaseConfig',
        method: 'post',
        data,
    })
}

export function updateBaseConfig(data) {
    return request({
        url: baseUrl + '/SHJLMp/updateBaseConfig',
        method: 'post',
        data,
    })
}

export function saveTaskConfig(data) {
    return request({
        url: baseUrl + '/SHJLMp/saveTaskConfig',
        method: 'post',
        data,
    })
}

export function updateTaskConfig(data) {
    return request({
        url: baseUrl + '/SHJLMp/updateTaskConfig',
        method: 'post',
        data,
    })
}

export function qryTaskConfigDetail(data) {
    return request({
        url: baseUrl + '/SHJLMp/qryTaskConfigDetail',
        method: 'post',
        data,
    })
}

export function qryUserManagerPage(data) {
    return request({
        url: baseUrl + '/SHJLMp/qryUserManagerPage',
        method: 'post',
        data,
    })
}

export function updateUserManager(data) {
    return request({
        url: baseUrl + '/SHJLMp/updateUserManager',
        method: 'post',
        data,
    })
}

export function qryUserManagerDetail(data) {
    return request({
        url: baseUrl + '/SHJLMp/qryUserManagerDetail',
        method: 'post',
        data,
    })
}

export function qryTaskStatisticsPage(data) {
    return request({
        url: baseUrl + '/SHJLMp/qryTaskStatisticsPage',
        method: 'post',
        data,
    })
}

export function qryAwardToPeoplePage(data) {
    return request({
        url: baseUrl + '/SHJLMp/qryAwardToPeoplePage',
        method: 'post',
        data,
    })
}

export function qryAwardInfoPage(data) {
    return request({
        url: baseUrl + '/SHJLMp/qryAwardInfoPage',
        method: 'post',
        data,
    })
}

export function GetShops(data) {
    return request({
        url: baseUrltaikooli+"/Shop/GetShops",
        data
    });
}

export function updateAwardInfo(data) {
    return request({
        url: baseUrl + '/SHJLMp/updateAwardInfo',
        method: 'post',
        data,
    })
}

export function qryTaskInfoPage(data) {
    return request({
        url: baseUrl + '/SHJLMp/qryTaskInfoPage',
        method: 'post',
        data,
    })
}

export function qryTaskInfoToPeoplePage(data) {
    return request({
        url: baseUrl + '/SHJLMp/qryTaskInfoToPeoplePage',
        method: 'post',
        data,
    })
}

export function batchExamineTask(data) {
    return request({
        url: baseUrl + '/SHJLMp/batchExamineTask',
        method: 'post',
        data,
    })
}

export function qryTaskInfoDetailPage(data) {
    return request({
        url: baseUrl + '/SHJLMp/qryTaskInfoDetailPage',
        method: 'post',
        data,
    })
}