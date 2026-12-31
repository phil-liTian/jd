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

import search from '@/views/Behavior/Search.vue'

describe('search', () => {
  let wrapper1
  beforeEach(() => {
    const searchOption = {
      paging: null,
      filter: {
        operator: 'and',
        conditions: [
          { eventID: null, code: 'is_weekday', mode: '', operator: 'is_not_null', dataType: 'String', category: 'event', tags: [], values: [], quantity: 0 },
        ],
      },
      events: [{ id: 25001, measures: [{ code: 'fixed_user_mid_distinct', text: 'CRM会员消费', dataType: 'ID', category: 'user', aggregation: null }] }],
      groups: [{ eventID: null, mode: '', code: 'action_type', dataType: 'String', category: 'event' }],
      contrastType: 'Current',
      enableHistory: false,
      timeRanges: [{ mode: 'Relative', relative: { unit: 'Day', defines: [{ unitValue: '-14' }] } }],
    }
    wrapper1 = mount(search, {
      store,
      localVue,
      propsData: { searchOption },
      stubs: {
        transition: false,
      },
    })
  })
  it('search', () => {
    const msg = {
      paging: null,
      filter: {
        operator: 'and',
        conditions: [
          {
            eventID: null,
            code: 'is_weekday',
            mode: '',
            operator: 'is_not_null',
            dataType: 'String',
            category: 'event',
            tags: [],
            values: [],
            quantity: 0,
          },
        ],
      },
      events: [
        {
          id: 25001,
          measures: [
            {
              code: 'fixed_user_mid_distinct',
              text: 'CRM会员消费',
              dataType: 'ID',
              category: 'user',
              aggregation: null,
            },
          ],
        },
      ],
      groups: [
        {
          eventID: null,
          mode: '',
          code: 'action_type',
          dataType: 'String',
          category: 'event',
        },
      ],
      contrastType: 'Current',
    }
    expect(wrapper1.vm.getQuery()).toEqual(msg)
  })
})
