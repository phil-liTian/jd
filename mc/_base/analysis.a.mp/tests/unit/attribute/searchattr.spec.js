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

import search2 from '@/views/Attribute/Search.vue'

describe('Attsearch', () => {
  let wrapper1
  beforeEach(() => {
    const searchParam = {
      category: 'user',
      paging: null,
      filter: null,
      measures: [{ code: 'fixed_user_mid_distinct', text: '用户', dataType: 'ID', category: 'user' }],
      groups: [],
    }
    const hideunit = true
    wrapper1 = mount(search2, {
      store,
      localVue,
      propsData: { searchParam, hideunit },
      stubs: {
        transition: false,
      },
    })
  })
  it('Attsearch', () => {
    const msg = {
      category: 'user',
      filter: null,
      groups: [],
      measures: [
        {
          aggregation: undefined,
          category: 'user',
          code: 'fixed_user_mid_distinct',
          dataType: 'ID',
          text: '用户',
        },
      ],
      paging: null,
    }
    expect(wrapper1.vm.getQuery()).toEqual(msg)
  })
})
