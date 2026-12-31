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
      groups: [{ eventID: null, mode: '', code: 'is_member', dataType: 'String', category: 'event' }],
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
        code: 'is_member',
        dataType: 'String',
        eventID: null,
        mode: '',
      },
    ]
    wrapper1.vm.groupTemp = [
      {
        code: 'is_member',
        name: '当天是否会员',
        unit: '',
        category: 'event',
        dataType: 'String',
        aggregations: [{ code: 'distinct', name: '去重值' }],
        eventID: '',
        showname: '当天是否会员',
        popVisible: false,
        selected: true,
      },
    ]
    expect(wrapper1.vm.exportgroup()).toEqual(msg)
  })
})
