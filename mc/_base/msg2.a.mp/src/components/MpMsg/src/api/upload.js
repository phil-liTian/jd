/*
 * @Descripttion: 
 * @Author: yangbinbin
 * @Date: 2023-03-24 17:53:35
 * @LastEditors: yangbinbin
 * @LastEditTime: 2023-03-27 15:47:34
 */
import axios from "axios";

let baseURL = process.env.VUE_APP_upload

// create an axios instance
const service = axios.create({
  baseURL, // url = base url + request url
  timeout: 50000, // request timeout
  // headers: { 'Content-Type': 'multipart/form-data' },
  headers: {
    "Content-Type": "multipart/form-data",
    SSOCookie: document.cookie
  }
  // headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
});
const servicefile = axios.create({
  timeout: 50000, // request timeout
  withCredentials: true,
  headers: {
    "Content-Type": "multipart/form-data"
  }
});

export function UpLoad (data) {
  return new Promise(function (resolve, reject) {
    return service({
      method: "post",
      data
    })
      .then(res => {
        resolve(res.data);
      })
      .catch(e => reject(e));
  });
}

export function UpFile (data, param) {
  return new Promise(function (resolve, reject) {
    return servicefile({
      method: "post",
      data,
      url: param
    })
      .then(res => {
        resolve(res.data);
      })
      .catch(e => reject(e));
  });
}
