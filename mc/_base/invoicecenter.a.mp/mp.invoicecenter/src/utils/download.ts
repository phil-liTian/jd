import axios from "axios";
const servicedown = axios.create({
  baseURL: process.env.VUE_APP_UPLOAD_API,
  timeout: 50000,
  headers: {
    "Content-Type": "application/json",
    SSOCookie: "ec051478-0f40-41fb-8377-6c013baba427"
  }
});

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

export function downloadFile(url, name = '') {
  if(!name) name = url
  DownLoad({
    url: url,
    params: { AuthType: 3 },
    responseType: "blob"
  }).then((res: any) => {
    let url = window.URL.createObjectURL(new Blob([res.data]));
    let link = document.createElement("a");
    link.style.display = "none";
    link.href = url;
    link.download = name;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
  });
}