import { defineStore } from 'pinia'
import Cookies from 'js-cookie'
import { routes as constantRoutes } from '@/router'
import { GetMenu, GetBasic, GetPermission, GetUserInfo } from '@/api/auth'
import { getProjectList } from '@/api/base'
import { getProjects } from '@/api/bimApi'
import { getToken, removeToken } from '@/utils/auth'

const routeList: any[] = []
constantRoutes.forEach((i) => {
  const p = i.path
  i.children &&
    i.children.forEach((j) => {
      routeList.push({ ...j, path: `${p}/${j.path}` })
    })
})
const getDefaultState = {
  token: getToken(),
  name: '',
  // 菜单集合
  menus: {},
  // 系统层级(运营-项目-集团)
  appId: '30',
  mallId: '',
  // 用户类型
  userType: '',
  mallInfo: {},
  userInfo: {},
  sysInfo: {},
  mallToDoList: [],
  // 咨询链接
  CustomerServiceUrl: '',
  // 项目一级菜单高亮索引
  siteId: 0,
  roles: [],
  projectList: [],
}

let isPendingProject = false
const appStore = defineStore('app', {
  state: () => {
    return {
      sidebar: {
        isShowToggle: true,
        opened: sessionStorage.getItem('sidebarOpened') == 'false' ? false : true,
        withoutAnimation: false,
        header: true,
        withoutMenu: false,
      },
      device: 'desktop',
      catch_components: [],
      childAppRoute: {},

      dictData: {},

      fixedHeader: true,
      sidebarLogo: true,
      // 环境变量
      env: 'production',
      // -t | -p
      env_show: '',

      routes: constantRoutes,
      routes_map: routeList,

      ...getDefaultState,
    }
  },
  actions: {
    toggleSideBar() {
      this.sidebar.opened = !this.sidebar.opened
      this.sidebar.withoutAnimation = false
      sessionStorage.setItem('sidebarOpened', this.sidebar.opened ? 'true' : 'false')
    },
    closeSideBar(data: any) {
      Cookies.set('sidebarStatus', '0')
      this.sidebar.opened = false
      this.sidebar.withoutAnimation = data.withoutAnimation
    },
    openSideBar() {
      this.sidebar.opened = true
      this.sidebar.withoutAnimation = true
    },
    showToggle(data: any) {
      this.sidebar.isShowToggle = data.isShow
    },
    toggleDevice(device: string) {
      this.device = device
    },
    cacheComponent(data: any) {
      this.catch_components = data
    },
    deleteComponent(data: any) {
      this.catch_components.some((item: string, index: number, arr: []) => {
        if (item === data) {
          arr.splice(index, 1)
        }
      })
    },
    setChildAppRoute(data: any) {
      this.childAppRoute = data
    },
    setLayout(data: any) {
      const { micro_to, child_to } = data
      const { layout1, layout2, layout3 } = micro_to.meta
      if (handleLayout(layout1, child_to)) {
        Cookies.set('sidebarStatus', '0')
        this.sidebar.opened = sessionStorage.getItem('sidebarOpened') == 'false' ? false : true
      } else {
        this.sidebar.opened = sessionStorage.getItem('sidebarOpened') == 'false' ? false : true
      }
      if (handleLayout(layout2, child_to)) {
        this.sidebar.header = false
      } else {
        this.sidebar.header = true
      }
      if (handleLayout(layout3, child_to)) {
        this.sidebar.withoutMenu = true
      } else {
        this.sidebar.withoutMenu = false
      }
    },

    setDictData(data: any) {
      this.dictData = data
    },

    changeSetting(data: any) {
      const { key, value } = data
      if (Object.prototype.hasOwnProperty.call(this, key)) {
        this[key] = value
      }
    },
    changeEnv(data: string) {
      let env = 'production'
      let envShow = ''
      if (data.indexOf('mp-t') > -1) {
        env = 'test'
        envShow = '-t'
      } else if (data.indexOf('mp-p') > -1) {
        env = 'pre'
        envShow = '-p'
      }
      this.env = env
      this.env_show = envShow
    },

    generateRoutes() {
      return new Promise((resolve) => {
        const accessedRoutes: any[] = []
        this.routes = constantRoutes.concat(accessedRoutes)
        resolve(accessedRoutes)
      })
    },

    // get user info
    getMenu(data: any) {
      return new Promise((resolve, reject) => {
        GetMenu(data)
          .then((response: any) => {
            const d = response.d || {}
            const { menuList, sysIcon, nameIcon, sysMenuType, sysName, sysUrl } = d
            const sysInfo = { sysIcon, nameIcon, sysMenuType, sysName, sysUrl }

            this.menus[this.appId] = menuList
            this.sysInfo = sysInfo

            resolve(d)
          })
          .catch((error: any) => {
            reject(error)
          })
      })
    },
    // 项目层 获取项目信息
    getBasic(data: any) {
      return new Promise((resolve, reject) => {
        GetBasic(data)
          .then((response: any) => {
            const { MallInfo, MallToDoList, CustomerServiceUrl } = response.d
            if (this.appId === '5') {
              this.mallInfo = {
                groupId: MallInfo.groupID,
                mallId: MallInfo.id,
                mallName: MallInfo.name,
                mallLogo: MallInfo.logo,
              }
              this.mallToDoList = MallToDoList
              this.CustomerServiceUrl = CustomerServiceUrl
            }
            resolve(response.d)
          })
          .catch((error: any) => {
            reject(error)
          })
      })
    },
    // 获取用户信息
    getUserInfo() {
      return new Promise((resolve, reject) => {
        GetUserInfo()
          .then((response: any) => {
            const data = (response && response.d) || {}
            const userInfo = (response && response.d) || {}
            this.userInfo = userInfo
            this.name = userInfo.Name
            this.userType = userInfo.AuthType
            resolve(data)
          })
          .catch((error: any) => {
            reject(error)
          })
      })
    },
    // 权限点
    getPermission() {
      return new Promise((resolve, reject) => {
        GetPermission({})
          .then((response: any) => {
            const roles = response.d
            this.roles = roles
            resolve(roles)
          })
          .catch((error: any) => {
            reject(error)
          })
      })
    },
    // remove token
    resetToken() {
      return new Promise((resolve) => {
        removeToken() // must remove  token  first
        Object.assign(this, getDefaultState)
        resolve(null)
      })
    },
    setAppid(appId: any) {
      return new Promise((resolve) => {
        this.appId = appId
        resolve(null)
      })
    },
    setMallId(mallId: any) {
      return new Promise((resolve) => {
        mallId = mallId || ''
        this.mallId = mallId && Number(mallId)
        resolve(null)
      })
    },
    resetMall(appId: any) {
      return new Promise((resolve) => {
        this.mallInfo = {
          groupId: '',
          mallId: '',
          mallName: '',
          mallLogo: '',
        }
        this.mallToDoList = []
        this.CustomerServiceUrl = ''
        delete this.menus[appId]
        resolve(null)
      })
    },
    // 获得一级菜单
    getFirstMenu(idx: any) {
      return new Promise((resolve) => {
        this.siteId = idx
        resolve(null)
      })
    },
    // 获取项目列表
    getProjectList() {
      return new Promise(async (resolve) => {
        if (this.projectList.length) {
          return resolve(this.projectList)
        }
        if (isPendingProject) return
        isPendingProject = true
        const res: any = await getProjectList({
          paging: {
            index: 0,
            size: 20,
          },
        })
        if (res?.data?.length) {
          const list = res.data
          this.projectList = list
          isPendingProject = false
          resolve(list)
        }
      })
    },
  },
})

function handleLayout(layout: any, child_to: any) {
  if (layout) {
    const { paths, isExclude } = layout
    const p = child_to.pathname
    if (paths?.length) {
      return (paths.some((s) => s.test(p)) && !isExclude) || (!paths.some((s) => s.test(p)) && isExclude)
    } else {
      return isExclude
    }
  }
  return false
}
function hasPermission(roles: any, route: any) {
  if (route.name) {
    return roles.some((role: any) => route.name === role)
  } else {
    return true
  }
}
export function filterAsyncRoutes(routes: any, roles: any) {
  const res: Array<any> = []
  routes.forEach((route: any) => {
    const tmp = { ...route }
    if (tmp.children) {
      tmp.children = filterAsyncRoutes(tmp.children, roles)
      if (tmp.children.length > 0) {
        res.push(tmp)
      }
    } else {
      if (hasPermission(roles, tmp)) {
        res.push(tmp)
      }
    }
  })

  return res
}
export default appStore
