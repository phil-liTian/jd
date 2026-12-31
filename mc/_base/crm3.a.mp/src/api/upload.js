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
  baseURL:
    process.env.NODE_ENV == "development"
      ? process.env.VUE_APP_BASE_API_FN
      : window.MallcooApi.crmapi, // url = base url + request url
  timeout: 50000, // request timeout
  withCredentials: true,
  headers: {
    "Content-Type": "multipart/form-data"
  }
});

export function UpLoad(data) {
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

export function UpFile(url, data) {
  return new Promise(function (resolve, reject) {
    return servicefile({
      method: "post",
      data,
      url,
    })
      .then((res) => {
        resolve(res.data);
      })
      .catch((e) => reject(e));
  });
}
