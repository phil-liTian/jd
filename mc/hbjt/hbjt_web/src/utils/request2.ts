import Axios from 'axios';
import { ElMessageBox } from 'element-plus';


const baseUrl = import.meta.env.VITE_APP_BASE_URL;

const axios = Axios.create({
  baseURL: baseUrl,
  timeout: 20000,
});

axios.defaults.headers['Content-Type'] = 'application/json;charset=utf-8'



axios.interceptors.request.use(config => {
  const token = localStorage.getItem('token');
  token && (config.headers['X-Litemall-Admin-Token'] = localStorage.getItem('token'));
  return config
}, (error) => Promise.reject(error));

let messageBoxFlag = 0

axios.interceptors.response.use((response: any) => {
  const res = response.data
  if (res.errno === 501) {
    localStorage.removeItem('token')
    if (messageBoxFlag === 0) {
      messageBoxFlag = 1 // 修改标记，打开 ElMessageBox
      ElMessageBox.alert('系统未登录，请重新登录', '错误', {
        confirmButtonText: '确定',
        type: 'error'
      }).then(() => {
        // store.dispatch('FedLogOut').then(() => {
        //   location.reload()
        // })
        messageBoxFlag = 0;
        (window as any).location = window.location.origin
      }).catch(() => {
        messageBoxFlag = 0
      })
    }
  } else if (res.errno === 502) {
    ElMessageBox.alert('系统内部错误，请联系管理员维护', '错误', {
      confirmButtonText: '确定',
      type: 'error'
    })
    return Promise.reject(response)
  } else if (res.errno === 503) {
    ElMessageBox.alert('请求业务目前未支持', '警告', {
      confirmButtonText: '确定',
      type: 'error'
    })
    return Promise.reject(response)
  } else if (res.errno === 504) {
    ElMessageBox.alert('更新数据已经失效，请刷新页面重新操作', '警告', {
      confirmButtonText: '确定',
      type: 'error'
    })
    return Promise.reject(response)
  } else if (res.errno === 505) {
    ElMessageBox.alert('更新失败，请再尝试一次', '警告', {
      confirmButtonText: '确定',
      type: 'error'
    })
    return Promise.reject(response)
  } else if (res.errno === 506) {
    ElMessageBox.alert('没有操作权限，请联系管理员授权', '错误', {
      confirmButtonText: '确定',
      type: 'error'
    })
    return Promise.reject(response)
  } else if (res.errno !== 0 && response.config.url.indexOf('exportData') === -1) {
    return Promise.reject(response)
  } else {
    return response
  }
});
export default axios;
