import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_CustomV3

//region 标签管理
export function communityTagList(data) {
    return request({
        url: baseUrl + "/HeYue/communityTagList",
        data,
    });
}
export function communityTagListV2(data) {
    return request({
        url: baseUrl + "/HeYue/communityTagListV2",
        data,
    });
}

export function saveCommunityTag(data) {
    return request({
        url: baseUrl + "/HeYue/saveCommunityTag",
        data,
    });
}
export function setRecommend(data) {
    return request({
        url: baseUrl + "/HeYue/setRecommend",
        data,
    });
}
export function delCommunityTag(data) {
    return request({
        url: baseUrl + "/HeYue/delCommunityTag",
        data,
    });
}
//endregion

//region 测评条款、测评分类

export function getClause(data) {
    return request({
        url: baseUrl + "/HYEvaluation/getClause",
        data,
    });
}

export function saveClause(data) {
    return request({
        url: baseUrl + "/HYEvaluation/saveClause",
        data,
    });
}

export function evaluationTypeList(data) {
    return request({
        url: baseUrl + "/HYEvaluation/evaluationTypeList",
        data,
    });
}

export function evaluationTypeListV2(data) {
    return request({
        url: baseUrl + "/HYEvaluation/evaluationTypeListV2",
        data,
    });
}

export function saveEvaluationType(data) {
    return request({
        url: baseUrl + "/HYEvaluation/saveEvaluationType",
        data,
    });
}

export function delEvaluationType(data) {
    return request({
        url: baseUrl + "/HYEvaluation/delEvaluationType",
        data,
    });
}
//endregion

//region 话题管理

export function topicList(data) {
    return request({
        url: baseUrl + "/HYCommunity/topicList",
        data,
    });
}
export function saveTopic(data) {
    return request({
        url: baseUrl + "/HYCommunity/saveTopic",
        data,
    });
}
export function changeExhibitStatus(data) {
    return request({
        url: baseUrl + "/HYCommunity/changeExhibitStatus",
        data,
    });
}
export function delTopic(data) {
    return request({
        url: baseUrl + "/HYCommunity/delTopic",
        data,
    });
}
export function unionActivity(data) {
    return request({
        url: baseUrl + "/HYCommunity/unionActivity",
        data,
    });
}

//endregion

//region 二维码 抽奖
export function qryQrCodeInfoPage(data) {
    return request({
        url: baseUrl + "/HeYue/qryQrCodeInfoPage",
        data,
    });
}
export function saveQrCodeInfo(data) {
    return request({
        url: baseUrl + "/HeYue/saveQrCodeInfo",
        data,
    });
}
export function updateQrCodeInfo(data) {
    return request({
        url: baseUrl + "/HeYue/updateQrCodeInfo",
        data,
    });
}
export function delQrCodeInfo(data) {
    return request({
        url: baseUrl + "/HeYue/delQrCodeInfo",
        data,
    });
}
export function qryQrCodeInfoDetail(data) {
    return request({
        url: baseUrl + "/HeYue/qryQrCodeInfoDetail",
        data,
    });
}
export function saveLuckyDrawInfo(data) {
    return request({
        url: baseUrl + "/HeYue/saveLuckyDrawInfo",
        data,
    });
}
export function delLuckyDrawInfo(data) {
    return request({
        url: baseUrl + "/HeYue/delLuckyDrawInfo",
        data,
    });
}
export function qryLuckyDrawInfoPage(data) {
    return request({
        url: baseUrl + "/HeYue/qryLuckyDrawInfoPage",
        data,
    });
}
//endregion

//region 评论
export function qryCommentInfoPage(data) {
    return request({
        url: baseUrl + "/HYCommunity/qryCommentInfoPage",
        data,
    });
}
export function upOrLowComment(data) {
    return request({
        url: baseUrl + "/HYCommunity/upOrLowComment",
        data,
    });
}
export function delComment(data) {
    return request({
        url: baseUrl + "/HYCommunity/delComment",
        data,
    });
}
export function updateComment(data) {
    return request({
        url: baseUrl + "/HYCommunity/updateComment",
        data,
    });
}
//endregion

