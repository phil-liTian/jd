import axios from 'axios'

const request = axios.create({
  baseURL: '/api',
  timeout: 30000,
})

// 响应拦截器：统一解包 { d: { data: [] } } 结构
request.interceptors.response.use(
  (response) => {
    return response.data?.d ?? response.data
  },
  (error) => {
    return Promise.reject(error)
  },
)

// 获取客户列表
export function getCustomerList() {
  return request.get('/customer', {
    params: { pageSize: 1000 },
  })
}

// 获取客户的项目列表
export function getAppList(customerId, vsVersion = 'Vue') {
  return request.get('/app', {
    params: {
      isDel: false,
      pageIndex: 1,
      pageSize: 50,
      customerId,
      vsVersion,
    },
  })
}

// 获取项目的最新部署分支
export function getDeployBranch(customerId, keyword) {
  return request.get('/deployapply', {
    params: {
      isDel: false,
      pageIndex: 1,
      pageSize: 10,
      customerId,
      keyword,
    },
  })
}

// 获取项目的所有分支/tag
export function getAppBranches(projectId, customerId, env = 2) {
  return request.get('/app/branches', {
    params: {
      projectId,
      env,
      customerId,
    },
  })
}

// 获取项目的appconfig配置
export function getAppConfig(customerId, projectId) {
  return request.get('/appconfig', {
    params: {
      customerId,
      projectId,
      forDeploy: true,
      pageSize: 0,
    },
  })
}

// 更新项目的appconfig配置
export function updateAppConfig(data) {
  return request.post('/appconfig', data)
}

// 自动发布项目
export function deployApp(data) {
  return request.post('/deployapply', data)
}
