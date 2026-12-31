import { createRouter, createWebHistory } from 'vue-router'
import HomeView from '../views/HomeView.vue'
import Storage from '@/utils/storage'
import { goAuthPage, goBack } from '@/utils/route'
const codeWhiteList = ['/getopenid']
import { useUserStore } from '@/stores/user'
import { useAppStore } from '@/stores/app'
import listenerBackHandler from '@/utils/pagelistenerback'

const routes = [
  {
    path: '/',
    name: 'home',
    component: HomeView,
  },
  {
    path: '/getopenid',
    name: 'getopenid',
    component: () => import(/* webpackChunkName: "GetOpenId" */ '../views/GetOpenId.vue'),
  },
  {
    path: '/survey/index',
    name: 'survey',
    component: () => import(/* webpackChunkName: "survey" */ '../views/survey/index.vue'),
    meta: {
      title: '问卷',
      mrk: 'wsk_custom/point/index',
      auth: true,
    },
  },
  {
    path: '/wecom/customService',
    name: 'customservice',
    component: () => import(/* webpackChunkName: "customservice" */ '../views/wecom/CustomService.vue'),
    meta: {
      title: '企微客服',
    },
  },
  {
    path: '/park/enjoyRoadTravel',
    name: 'enjoyRoadTravel',
    component: () => import(/* webpackChunkName: "enjoyRoadTravel" */ '../views/park/enjoyRoadTravel/index.vue'),
    meta: {
      title: '享道出行',
    },
  },
  {
    path: '/offline',
    name: 'offline',
    component: () => import(/* webpackChunkName: "Offline" */ '../views/Offline.vue'),
    meta: {
      title: '暂停服务',
    },
  },
  {
    path: '/park/oauth/fwsidentity',
    name: 'oauthFwsidentity',
    component: () => import(/* webpackChunkName: "oauthFwsidentity" */ '../views/park/oauth/fwsidentity.vue'),
    meta: {
      title: '',
    },
  },
  {
    path: '/manager/index',
    name: 'manager',
    component: () => import(/* webpackChunkName: "enjoyRoadTravel" */ '../views/manager/index.vue'),
    meta: {
      title: '客户经理',
    },
  },
  {
    path: '/manager/message',
    name: 'message',
    component: () => import(/* webpackChunkName: "enjoyRoadTravel" */ '../views/manager/message.vue'),
    meta: {
      title: '写留言',
    },
  },
  {
    path: '/general/errmsg',
    name: 'errmsg',
    component: () => import(/* webpackChunkName: "enjoyRoadTravel" */ '../views/general/errmsg.vue'),
    meta: {
      title: '信息页',
    },
  },
  {
    path: '/feedbackResult',
    name: 'feedbackResult',
    component: () => import(/* webpackChunkName: "enjoyRoadTravel" */ '../views/feedbackResult/index.vue'),
    meta: {
      title: '消费助手结果',
    },
  },
]

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes,
})

// 初始化一次
let appInitStatus = false
router.beforeEach(async (to, from, next) => {
  const userStore = useUserStore()
  const appStore = useAppStore()
  const queryToMid = to.query.mid
  const storageMid = Storage.getCookie('_mid')
  document.title = typeof to.meta.title === 'string' ? to.meta.title : ''
  console.log(router.getRoutes())
  if (!appInitStatus) {
    appInitStatus = true
    // 初始化store
    userStore.init()

    // 初次无mid直接报错
    if (!queryToMid) {
      location.href = `https://m.mallcoo.cn/a/home/error.html?aspxerrorpath=${to.href}`
      return
    }

    // 参数与缓存不等时,切换mid
    if (queryToMid !== storageMid) {
      userStore.cleanStorage()
      userStore.cleanSignStorage()
    }

    appStore.init(queryToMid)

    /*xxxxxxxxxxxxxx
      自动登录条件：微信环境| 非登录| code功能页(服务商auth，小程序获取公众号code)
    */
    if (
      appStore.isInsideWechat &&
      !userStore.token &&
      !codeWhiteList.some((ele) => {
        return ele.includes(to.path)
      }) &&
      !sessionStorage.getItem('wx_auth2_code')
    ) {
      const AuthCode = await userStore.wxGetCode()
      if (AuthCode) {
        sessionStorage.setItem('wx_auth2_code', AuthCode)
        await userStore.wxH5LoginPost(AuthCode)
        const q = to.query
        delete q.code
        delete q.appid
        delete q.state
        return next({ path: to.path, query: q })
      }
    } else {
      sessionStorage.removeItem('wx_auth2_code')
      listenerBackHandler.destroy()
    }
  }

  // 第二次无mid，自动补充
  if (!queryToMid) {
    to.query = { ...to.query, mid: appStore.mid }
    return next({ path: to.path, query: to.query })
  }

  if (!userStore.token && to.meta.auth) {
    return goAuthPage({ url: `${appStore.envConfig.domain}${to.href}` })
  }
  next()
})

// 页面回退监听
listenerBackHandler.initBack(() => {
  if (sessionStorage.getItem('wx_auth2_code')) {
    const appStore = useAppStore()
    if (appStore.isWxMPH5) {
      wx.miniProgram.navigateBack({
        delta: 1,
      })
    } else {
      if (appStore.isIOS) {
        history.go(-3)
      } else {
        history.go(-2)
      }
    }
  }
})

export default router
