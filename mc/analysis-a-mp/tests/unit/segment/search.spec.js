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

import search2 from '@/views/Segment/search.vue'

describe('Segment', () => {
  let wrapper1
  beforeEach(() => {
    const basicInfo = { nameCN: '', nameEN: '', content: '' }
    const parameter = {
      category: 'user',
      sampling: null,
      paging: null,
      filter: {
        entity: {
          operator: 'and',
          conditions: [{ code: '_age', mode: '__vue_devtool_undefined__', values: [12], operator: '>', dataType: 'Int', category: 'user', tags: [] }],
        },
        behavior: {
          operator: 'and',
          events: [
            {
              id: 25001,
              mode: 'Common',
              filter: null,
              groups: [],
              measure: { code: 'fixed_event_id_count', values: [1], operator: '>' },
              hasDone: true,
              timeRange: { start: '2019-01-01', end: '2019-12-31', mode: 'Absolute' },
            },
          ],
        },
      },
    }
    wrapper1 = mount(search2, {
      store,
      localVue,
      propsData: { basicInfo, parameter },
      stubs: {
        transition: false,
      },
    })
  })
  it('search', () => {
    const msg = {
      category: 'user',
      sampling: null,
      paging: null,
      filter: {
        entity: { operator: 'and', conditions: [{ code: '_age', values: [12], operator: '>', dataType: 'Int', category: 'user', tags: [] }] },
        behavior: {
          operator: 'and',
          events: [
            {
              id: 25001,
              mode: 'Common',
              filter: null,
              groups: [],
              measure: { code: 'fixed_event_id_count', values: [1], operator: '>' },
              hasDone: true,
              timeRange: { start: '2019-01-01', end: '2019-12-31', mode: 'Absolute' },
            },
          ],
        },
      },
    }
    expect(wrapper1.vm.mapToSegment()).toEqual(msg)
  })
})
