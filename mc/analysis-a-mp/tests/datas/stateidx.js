import Vue from 'vue'
import Vuex from 'vuex'

Vue.use(Vuex)
import { behaviorMetadata } from './state/behavior'
import { attributeMetadata } from './state/attribute'
import { segmentMetadata } from './state/segment'

import { preset } from './state/preset'
import { operator } from './state/operator'

const store = new Vuex.Store({
  state: {
    basicInfo: {},
    grouppreset: preset,
    closeLeft: false, //开关
    pagecolor: {
      theme: '',
      mainColor: '',
    },
    pageunit: '', //计数单位
    behaviorMeta: behaviorMetadata, //事件 元数据
    attributeMeta: attributeMetadata, //实体 元数据
    segmentMeta: segmentMetadata, //分群 元数据
    scatterMeta: '', //分布 元数据
    operator: operator, //类型

    response: {}, //请求头
  },
  mutations: {},
  actions: {},
  modules: {},
})
export default store
