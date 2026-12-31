import axios from "axios";
import store from "@/store";
import config from "@/utils/config";

// create an axios instance
const service = axios.create({
  baseURL: config.uploadApi, // url = base url + request url
  timeout: 50000, // request timeout
  // headers: { 'Content-Type': 'multipart/form-data' },
  headers: {
    "Content-Type": "multipart/form-data",
    SSOCookie: document.cookie
  }
  // headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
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

