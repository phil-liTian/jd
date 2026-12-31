import axios from 'axios'
import store from '@/store'

// create an axios instance
const service = axios.create({
  baseURL: process.env.VUE_APP_UPLOAD_API, // url = base url + request url
  timeout: 50000, // request timeout
  // headers: { 'Content-Type': 'multipart/form-data' },
  headers: { 'Content-Type': 'multipart/form-data' },
  // headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
})
const servicefile = axios.create({
  baseURL: process.env.NODE_ENV == "development" ? 
          process.env.VUE_APP_BASE_API_RISK : 
          window.MallcooApi.riskapi,
  //baseURL: process.env.VUE_APP_BASE_API_RISK,
  // baseURL:
  //   process.env.NODE_ENV == "development"
  //     ? process.env.VUE_APP_BASE_API_RISK
  //     : window.MallcooApi.crmapi, 
  timeout: 50000, // request timeout
  withCredentials:true,
  headers: { 
  'Content-Type': 'multipart/form-data'
},
})


export function UpLoad(data) {
  return new Promise(function(resolve, reject) {
    // axios
    //   .post('https://upload.mallcoo.cn', data, { headers: { 'Content-Type': false } })
    //   .then(res => {
    //     resolve(res)
    //   })
    //   .catch(e => reject(e))
    //service.defaults.headers['groupId'] = groupId
    return service({
      method: 'post',
      data,
    })
      .then(res => {
        resolve(res.data)
      })
      .catch(e => reject(e))
  })
}

export function UpFile(url, data) {
  const { groupId, projectId, appId } = store.getters;

  delete servicefile.defaults.headers["groupId"];
  delete servicefile.defaults.headers["projectId"];

  if (appId == 8) {
    servicefile.defaults.headers["groupId"] = groupId;
  } else if (appId == 11) {
    servicefile.defaults.headers["groupId"] = groupId;
    servicefile.defaults.headers["projectId"] = projectId;
  }
  else{
    servicefile.defaults.headers["groupId"] = groupId;
    servicefile.defaults.headers["projectId"] = projectId;
  }
  return new Promise(function(resolve, reject) {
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


