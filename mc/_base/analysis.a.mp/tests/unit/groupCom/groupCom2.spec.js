import { shallowMount, mount, createLocalVue } from '@vue/test-utils'
import store from '../../datas/stateidx'
import Vuex from 'vuex'
import ElementUI from 'element-ui'
const localVue = createLocalVue()
localVue.use(ElementUI)
localVue.use(Vuex)

import commonJs from '@/script/common.js'
localVue.prototype.$commonJs = commonJs
import commJs2 from '@/script/common2.js'
localVue.prototype.$commJs2 = commJs2

import groupCom from '@/components/search/groupCom.vue'

describe('groupCom', () => {
  let wrapper1
  beforeEach(() => {
    const paramgroup = {
      groups: [
        { eventID: null, mode: '', code: 'import_source', dataType: 'String', category: 'event' },
        { eventID: null, mode: '', code: 'is_member', dataType: 'String', category: 'event' },
        { eventID: null, code: 'import_time', mode: 'Normal', preset: 'hour', dataType: 'Date', category: 'event' },
      ],
      source: 'behavior',
      eventIds: [25008],
    }
    wrapper1 = mount(groupCom, {
      store,
      localVue,
      propsData: { paramgroup },
      stubs: {
        transition: false,
      },
    })
  })
  it('groupCom1', () => {
    const msg = [
      {
        category: 'event',
        code: 'import_source',
        dataType: 'String',
        eventID: null,
        mode: '',
      },
      {
        category: 'event',
        code: 'is_member',
        dataType: 'String',
        eventID: null,
        mode: '',
      },
      { eventID: null, code: 'import_time', mode: 'Normal', preset: 'hour', dataType: 'Date', category: 'event' },
    ]

    wrapper1.vm.groupTemp = [
      {
        code: 'import_source',
        name: '导入来源',
        unit: '',
        category: 'event',
        dataType: 'String',
        aggregations: [{ code: 'distinct', name: '去重值' }],
        eventID: null,
        mode: '',
        preset: '',
        tags: '',
        ranges: '',
        showname: '导入来源',
        popVisible: false,
      },

      {
        code: 'is_member',
        name: '当天是否会员',
        unit: '',
        category: 'event',
        dataType: 'String',
        aggregations: [{ code: 'distinct', name: '去重值' }],
        eventID: null,
        mode: '',
        preset: '',
        tags: '',
        ranges: '',
        showname: '当天是否会员',
        popVisible: false,
      },
      {
        code: 'import_time',
        name: '导入时间',
        unit: '',
        category: 'event',
        dataType: 'Date',
        aggregations: [{ code: 'distinct', name: '去重值' }],
        eventID: null,
        mode: 'Normal',
        preset: 'hour',
        tags: '',
        ranges: '',
        showname: '导入时间',
        popVisible: false,
        visible: '',
      },
    ]
    expect(wrapper1.vm.exportgroup()).toEqual(msg)
  })
})
