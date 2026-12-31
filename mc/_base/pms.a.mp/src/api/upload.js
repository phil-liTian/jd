import axios from "axios";
import store from "@/store";

// create an axios instance

const service = axios.create({
  baseURL: process.env.VUE_APP_UPLOAD_API, // url = base url + request url
  timeout: 50000, // request timeout
  // headers: { 'Content-Type': 'multipart/form-data' },
  headers: {
    "Content-Type": "application/json",
    SSOCookie: document.cookie
  }
  // headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
});

const servicedown = axios.create({
  baseURL: process.env.VUE_APP_UPLOAD_API, // url = base url + request url
  timeout: 50000, // request timeout
  // headers: { 'Content-Type': 'multipart/form-data' },
  headers: {
    "Content-Type": "application/json",
    SSOCookie: "ec051478-0f40-41fb-8377-6c013baba427"
  }
  // headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
});

// servicedown.interceptors.response.use(response => {
//   return response;
// });

const servicefile = axios.create({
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

export function DownLoad(opts) {
  const opts_mixin = { method: "get", ...opts };
  return new Promise(function(resolve, reject) {
    return servicedown(opts_mixin)
      .then(res => {
        resolve(res);
      })
      .catch(e => reject(e));
  });
}

export function UpFile(data, param) {
  return new Promise(function(resolve, reject) {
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
