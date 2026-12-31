import Vue from 'vue'
import App from './App'
import { router, RouterMount } from './router.js'
import axios from '@/libs/utils/util/request.js'
import common from '@/libs/utils/common.js'
import siteCommon from '@/libs/utils/config/site'
import store from '@/store/index.js'
import filters from '@/libs/filters/index'
import Mixin from '@/libs/mixin/index'

// 全局公共样式
import '@/static/css/index.scss'

// 定制项目自动引入全局公共样式支持
const stylesFiles = require.context('./static/css', true, /c-.+\.scss$/)
stylesFiles.keys().forEach((item) => {
  const fileName = item.replace(/^\.\/(.*)\.\w+$/, '$1') + '.scss'
  require(`@/static/css/${fileName}`)
})

// #ifdef H5
import MixinUnionpay from '@/libs/mixin/unionpay'
import MixinWechat from '@/libs/mixin/wechat'
// import { setupGlobalRiskPop } from '@/libs/utils/util/global_risk_pop.js'
// #endif

// axios
Vue.prototype.$axios = axios

// common整个绑定到原型上
Vue.prototype.$common = common
Object.setPrototypeOf(Vue.prototype, common)

// cookie
Vue.prototype.$siteCommon = siteCommon

// store
Vue.prototype.$store = common.$store = store

// filters
Object.keys(filters).forEach((key) => {
  Vue.filter(key, filters[key])
})

// 公共的全局混入
Vue.mixin(Mixin)
// 云闪付环境的全局混入
if (window && window.isInsideWallet) {
  Vue.mixin(MixinUnionpay)
}
// 微信环境的全局混入
if (window && window.isInsideWechat) {
  Vue.mixin(MixinWechat)
}

Vue.use(router)

// #ifdef H5
import movebtn from '@/libs/utils/plugin/movebtn/index.js' //全局滑块按钮
Vue.use(movebtn)

Vue.config.errorHandler = function (err, vm, info) {
  if (window && window.__sgm__) {
    if (err) {
      try {
        const { message, stack } = err
        // 自定义上报Vue内部错误
        window.__sgm__.error({ msg: info + message, stack })
      } catch (e) {}
    }
  }
  console.log('errorHandler error:', err)
}
// #endif

Vue.config.ignoredElements = [...Vue.config.ignoredElements, 'wx-open-launch-weapp']

App.mpType = 'app'

const app = new Vue({
  ...App,
  store,
})

//v1.3.5起 H5端 你应该去除原有的app.$mount();使用路由自带的渲染方式
// #ifdef H5
// 风控弹窗全局单例：必须在路由守卫（appInit→wxH5LoginPost）触发前挂载，避免「启动即登录」命中风控时降级
// setupGlobalRiskPop(Vue, store)
RouterMount(app, router, '#app')
// #endif

// #ifndef H5
app.$mount() //为了兼容小程序及app端必须这样写才有效果
// #endif
