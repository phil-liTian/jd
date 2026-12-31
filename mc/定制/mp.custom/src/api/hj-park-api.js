import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_CustomV3


//查询优惠配置
export function GetPromotionConfig(data){
    return request({
        url: baseUrl + "/HJPark/GetPromotionConfig",
        data,
    });
}
//更新优惠配置
export function UpdatePromotionConfig(data){
    return request({
        url: baseUrl + "/HJPark/UpdatePromotionConfig",
        data,
    });
}


