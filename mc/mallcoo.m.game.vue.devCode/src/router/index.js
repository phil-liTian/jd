import Vue from 'vue'
import store from '@/store/index'
import VueRouter from 'vue-router'
import Home from '@/views/dan/Home.vue'
import { alert } from '@/utils/alert'
import jsCookie from 'js-cookie'
import { mcv } from '@/utils/'
import { getQueryVariable } from '@/utils/index'
Vue.use(VueRouter)
const routes = [
  {
    path: '/dan',
    name: 'Home',
    component: Home,
    meta: {
      isView: true,
      name: 'wsk_AppStore_Smash_ActDetail',
      cnName: '砸金蛋',
    },
  },
  {
    path: '/eggTwisting',
    name: 'eggTwisting',
    component: () => import('@/views/eggTwisting/index.vue'),
    meta: {
      isView: true,
      name: 'wsk_AppStore_Twist_ActDetail',
      cnName: '扭蛋机',
    },
  },
  {
    path: '/wheel',
    name: 'wheel',
    component: () => import('@/views/wheel/index.vue'),
    meta: {
      isView: true,
      name: 'wsk_AppStore_Rotary_ActDetail',
      cnName: '大转盘',
    },
  },
  {
    path: '/shake',
    name: 'shake',
    component: () => import('@/views/shake/index.vue'),
    meta: {
      isView: true,
      name: 'wsk_AppStore_Shake_ActDetail',
      cnName: '摇一摇',
    },
  },
  {
    path: '/scratch',
    name: 'scratch',
    component: () => import('@/views/scratch/index.vue'),
    meta: {
      isView: true,
      name: 'wsk_AppStore_Scratch_ActDetail',
      cnName: '刮刮乐',
    },
  },
  {
    path: '/blindboxlist',
    name: 'blindboxlist',
    component: () => import('@/views/blindbox/list.vue'),
    meta: {
      isView: true,
      name: 'wsk_AppStore_Xbox_ActList',
      cnName: '盲盒列表',
    },
  },
  {
    path: '/blindboxdetial',
    name: 'blindboxdetial',
    component: () => import('@/views/blindbox/detail.vue'),
    meta: {
      isView: true,
      name: 'wsk_AppStore_Xbox_ActDetail',
      cnName: '盲盒详情',
    },
  },
  {
    path: '/slotmachine',
    name: 'slotmachine',
    component: () => import('@/views/slotmachine/index.vue'),
    meta: { isView: true, name: 'wsk_AppStore_Slotmachine_ActDetail' },
  },
  //任务抽奖页面
  {
    path: '/tasklist',
    name: 'tasklist',
    component: () => import('@/views/task/list.vue'),
    meta: { isView: true, name: 'wskApp_Store_TaskList_ActList' },
  },
  {
    path: '/taskprizelist',
    name: 'taskprizelist',
    component: () => import('@/views/task/prizelist.vue'),
    meta: { isView: true, name: '' },
  },
  {
    path: '/taskdetails',
    name: 'taskdetails',
    component: () => import('@/views/task/details.vue'),
    meta: { isView: true, name: 'wskApp_Store_Task_ActDetail' },
  },
  {
    path: '/taskhelp',
    name: 'taskhelp',
    component: () => import('@/views/task/help.vue'),
    meta: { isView: false, name: '' },
  },
  {
    path: '/command',
    name: 'command',
    component: () => import('@/views/wordofcommand/index.vue'),
    meta: { isView: true, name: 'wskApp_Store_Command_ActDetail' },
  },
  {
    path: '/guessinglist',
    name: 'guessing',
    component: () => import('@/views/guessing/list.vue'),
    meta: { isView: true, name: 'wskApp_Store_Guessing_ActList' },
  },
  {
    path: '/guessingdetails',
    name: 'guessingdetails',
    component: () => import('@/views/guessing/details.vue'),
    meta: { isView: true, name: 'wskApp_Store_Guessing_ActDetail' },
  },
  {
    path: '/guessingprizelist',
    name: 'guessingprizelist',
    component: () => import('@/views/guessing/prizelist.vue'),
    meta: { isView: true, name: 'wskapp_store_guessing_actlist' },
  },
  {
    path: '/lotterylist',
    name: 'lotterylist',
    component: () => import('@/views/lottery/list/index.vue'),
    meta: { isView: false, name: '' },
  },
  {
    path: '/lotterydetail',
    name: 'lotterydetail',
    component: () => import('@/views/lottery/detail/index.vue'),
    meta: { isView: false, name: '' },
  },
  {
    path: '/mylottery',
    name: 'mylottery',
    component: () => import('@/views/lottery/mylottery/index.vue'),
    meta: { isView: false, name: '' },
  },
]

const router = new VueRouter({
  mode: 'history',
  base: process.env.VUE_APP_DOMAIN,
  routes,
})

//做一些权限校验

router.beforeEach((to, from, next) => {
  // 初始化
  if (!store.state.mallId) {
    mcv.init(to, store)
  }

  let mallId = to.query.mallId,
    token = jsCookie.get('_token')
  //首先判断是否有mallID
  if (!mallId) {
    alert('错误')
    window.history.back()
    return
  } else {
    localStorage.setItem('mallId', mallId)
  }

  // store中缓存来源宿主环境的埋点信息
  const trackOpts = getQueryVariable('trackOpts')
  if (trackOpts) {
    try {
      store.commit('setTrackOpts', JSON.parse(decodeURIComponent(trackOpts)))
    } catch (error) {
      console.log(error)
    }
  }

  //判断当前宿主环境
  if (getQueryVariable('app') == 'alipay') {
    store.commit('setApp', getQueryVariable('app'))
    store.commit('setToken', to.query.token)
  } else if (getQueryVariable('app') == 'uniH5') {
    store.commit('setApp', getQueryVariable('app'))
    store.commit('setToken', to.query.token)
  }

  //清除上一个页面的弹窗
  if (document.body.contains(document.querySelector('.alert'))) {
    Array.from(document.getElementsByClassName('alert')).forEach((item) => {
      item && item.remove && item.remove()
    })
  }

  //清除上一个页面alert
  if (document.body.contains(document.querySelector('.pop-all-bg'))) {
    Array.from(document.getElementsByClassName('pop-all-bg')).forEach(
      (item) => {
        item && item.remove && item.remove()
      }
    )
    Array.from(document.getElementsByClassName('alert')).forEach((item) => {
      item && item.remove && item.remove()
    })
  }

  next()
})

export default router
