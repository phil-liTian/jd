import { createApp } from 'vue'
import BiInput from '@/components/Plugins/BiInputs/index.vue'
import { extDatetime, showDatetime } from 'bi_common'
import bi_echarts from 'mallcoo_bi_echarts'
import { subscribePlan } from 'mallcoo_bi_subscribe'

// Create a Vue app instance
const app = createApp({})

// Install BiInput plugin
app.use(BiInput)
app.component('BiInput', BiInput)

// Install extDatetime and showDatetime plugins
app.use(extDatetime)
app.use(showDatetime)
app.component('extDatetime', extDatetime)
app.component('showDatetime', showDatetime)

// Install bi_echarts plugin
app.use(bi_echarts.vueBiEchatsObj)

// Install subscribePlan plugin
app.use(subscribePlan)
app.component('subscribePlan', subscribePlan)

// Mount the app to the DOM
app.mount('#app')
