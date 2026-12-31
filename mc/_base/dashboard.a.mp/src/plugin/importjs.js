import Vue from 'vue'
import BiInput from '@/components/Plugins/BiInputs'
Vue.use(BiInput)
Vue.component('BiInput', BiInput)

import { extDatetime, showDatetime } from '@panasonic/bi-common'
Vue.use(extDatetime)
Vue.use(showDatetime)
Vue.component('extDatetime', extDatetime)
Vue.component('showDatetime', showDatetime)

import bi_echarts from '@cdp/bi-echarts'
Vue.use(bi_echarts.vueBiEchatsObj)
import { subscribePlanAi } from '@cdp/bi-subscribe'
Vue.use(subscribePlanAi)
Vue.component('subscribePlan', subscribePlanAi)
