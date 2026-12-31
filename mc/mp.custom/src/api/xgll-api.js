import { request } from "@/utils/request";
const baseUrlV3 = process.env.VUE_APP_CustomV3


export function slcBindCardList(data) {
    return request({
        url: baseUrlV3 + "/xgll/slcBindCardList",
        data,
    });
}

export function downloadSlcBindCard(data){
    return request({
        url:baseUrlV3+"/xgll/downloadSlcBindCard",
        data
    })

}





