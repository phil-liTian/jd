import Vue from 'vue'

import BiInput from '@/components/Plugins/BiInputs'
Vue.use(BiInput)
Vue.component('BiInput', BiInput)

import { extDatetime, showDatetime, singleDatetime, measureDialog, groupPopper } from '@panasonic/bi-common'
Vue.use(extDatetime)
Vue.use(showDatetime)
Vue.use(singleDatetime)
Vue.use(measureDialog)
Vue.use(groupPopper)
Vue.component('extDatetime', extDatetime)
Vue.component('showDatetime', showDatetime)
Vue.component('singleDatetime', singleDatetime)
Vue.component('measureDialog', measureDialog)
Vue.component('groupPopper', groupPopper)

import bi_echarts from '@cdp/bi-echarts'
Vue.use(bi_echarts.vueBiEchatsObj)

import { subscribePlan } from '@cdp/bi-subscribe'
Vue.use(subscribePlan)
Vue.component('subscribePlan', subscribePlan)
