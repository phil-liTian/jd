import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_CustomV3
// export function uploadShopInfoExt(data) {
//     return request({
//         url: baseUrl + "/JLCF/ShopInfoExt/Upload",
//         data,
//     });
// }

export function updateShopInfoExt(data) {
    return request({
        url: baseUrl + "/JLCF/ShopInfoExt/Update",
        data,
    });
}


export function deleteShopInfoExt(data) {
    return request({
        url: baseUrl + "/JLCF/ShopInfoExt/Delete",
        data,
    });
}

export function getShopInfoExtPage(data){
    return request({
        url: baseUrl + "/JLCF/ShopInfoExt/GetPage",
        data,
    });
}

import axios from "axios";

// create an axios instance
const service = axios.create({
  baseURL: process.env.VUE_APP_CustomV3, // url = base url + request url
  timeout: 50000, // request timeout
  headers: {
    "Content-Type": "multipart/form-data",
  }
});


export function uploadShopInfoExt(data) {
  return new Promise(function(resolve, reject) {
    return service({
      method: "post",
      data,
       url: '/JLCF/ShopInfoExt/Upload'
    })
      .then(res => {
        resolve(res.data);
      })
      .catch(e => reject(e));
  });
}