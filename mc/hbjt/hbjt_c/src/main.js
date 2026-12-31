import Vue from 'vue'
import App from './App'
import store from './store'
import noMore from "@/components/noMore/noMore";

Vue.prototype.$store = store

const app = new Vue({
    store,
    ...App
})
Vue.component('no-more', noMore)
app.$mount()
Vue.prototype.$defaultImg = 'https://jtminio.chudaoyi.com/hbjt-prod/z7bw8uptrtgxlmtkxa6s.png'
Vue.prototype.$serviceAreaImg = 'https://jtminio.chudaoyi.com/hbjt-prod/t5o1qdm3x6bujoq54cyt.png'
Vue.prototype.$serviceAreaBannerImg = 'https://jtminio-uat.chudaoyi.com/hbjt-uat/430gxo93bnswjueax2dc.png'
