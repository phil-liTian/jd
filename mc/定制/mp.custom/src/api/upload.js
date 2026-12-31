import axios from "axios";
import store from "@/store";

// create an axios instance
const service = axios.create({
  baseURL: process.env.VUE_APP_UPLOAD_API, // url = base url + request url
  timeout: 50000, // request timeout
  // headers: { 'Content-Type': 'multipart/form-data' },
  headers: {
    "Content-Type": "multipart/form-data",
    SSOCookie: document.cookie
  }
  // headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
});
const servicefile = axios.create({
   baseURL: process.env.VUE_APP_Custom, // url = base url + request url
  timeout: 50000, // request timeout
  withCredentials: true,
  headers: {
    "Content-Type": "multipart/form-data"
  }
});

export function UpLoad(data) {
  return new Promise(function(resolve, reject) {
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

export function UpFile(data, param) {
  return new Promise(function(resolve, reject) {
    return servicefile({
      method: "post",
      data,
      url: 'Upload/UploadFile'
    })
      .then(res => {
        resolve(res.data);
      })
      .catch(e => reject(e));
  });
}
export function UpLoadDataUrl(data) {
  return new Promise(function(resolve, reject) {
    return service({
      method: "post",
      data,
      url:'UpLoad/UpLoadBase64'
    })
      .then(res => {
        resolve(res.data);
      })
      .catch(e => reject(e));
  });
}

