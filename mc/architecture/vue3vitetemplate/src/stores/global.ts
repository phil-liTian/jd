import { defineStore } from 'pinia'
import Cookies from 'js-cookie'
import { GetUserInfo, GetPermission, GetBasic, GetMenu } from '@/api/auth'

const globalStore = defineStore('global', {
  state: () => ({
    token: Cookies.get('mp_session'),
    name: '',
    permissions: [],
    appId: '4',
    mallId: '',
    mallInfo: {},
    userInfo: {},
    mallToDoList: [],
    roles: [],
    menus: {},
    sysInfo: {},
    // 环境变量
    env: 'production',
    // -t | -p
    env_show: '',
  }),
  getters: {},
  actions: {
    init() {
      this.token = Cookies.get('mp_session')
      this.name = ''
      this.permissions = []
      this.appId = '4'
      this.mallId = ''
      this.mallInfo = {}
      this.userInfo = {}
      this.mallToDoList = []
      this.roles = []
      this.menus = {}
      this.sysInfo = {}
      // 环境变量
      this.env = 'production'
      // -t | -p
      this.env_show = ''
    },
    async GetMenuFunc(data: any) {
      const res: any = await GetMenu(data)
      if (res.m === 1 && res.d) {
        const { menuList, sysIcon, nameIcon, sysMenuType, sysName, sysUrl } = res.d
        const sysInfo = { sysIcon, nameIcon, sysMenuType, sysName, sysUrl }
        console.log('menuList', menuList)

        this.menus[this.appId] = menuList
        this.sysInfo = sysInfo
      }
    },
    async getUserInfoFunc() {
      const res: any = await GetUserInfo()
      if (res.m === 1 && res.d) {
        this.userInfo = res.d.userInfo
        this.name = res.d.userInfo.Name
      }
    },
    async getPermissionFunc() {
      const res: any = await GetPermission()
      if (res.m === 1 && res.d) {
        let roles = res.d
        //筛选 siteID5, 32, 72,
        // roles = roles.filter((i: any) => [52].includes(i.SiteID))
        this.roles = roles
      }
    },
    async getBasicFunc(data: any) {
      const res: any = await GetBasic(data)
      if (res.m === 1 && res.d) {
        const { MallInfo, MallToDoList } = res.d
        if (this.appId === '4') {
          this.mallInfo = MallInfo
          this.MallToDoList = MallToDoList
        }
      }
    },
    resetToken() {
      return new Promise((resolve) => {
        // removeToken()
        this.token = ''
        this.name = ''
        this.permissions = []
        this.appId = '4'
        this.mallId = ''
        this.mallInfo = {}
        this.userInfo = {}
        this.mallToDoList = []
        this.roles = []
        this.menus = {}
        this.sysInfo = {}
        resolve(null)
      })
    },
    setMallId(mallId: number) {
      this.mallId = mallId
    },
    setAppId(appId: string) {
      this.appId = appId
    },
    changeEnv(locationhost: string) {
      let env = 'production'
      let envShow = ''
      if (locationhost.indexOf('mp-t') > -1) {
        env = 'test'
        envShow = '-t'
      } else if (locationhost.indexOf('mp-p') > -1) {
        env = 'pre'
        envShow = '-p'
      }
      this.env = env
      this.env_show = envShow
    },
  },
})

export default globalStore
