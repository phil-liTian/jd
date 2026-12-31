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

import filterCom from '@/components/search/filter/index.vue'

describe('filterCom', () => {
  let wrapper1
  beforeEach(() => {
    const paramfilter = {
      filter: {
        operator: 'and',
        conditions: [
          {
            eventID: null,
            code: '_birthday',
            mode: 'Normal',
            operator: 'day_inrange',
            dataType: 'Date',
            category: 'user',
            tags: [],
            values: ['0427', '0719'],
            quantity: 2,
          },
        ],
      },
      source: 'entity',
      eventIds: ['user'],
    }

    wrapper1 = mount(filterCom, {
      store,
      localVue,
      propsData: { paramfilter },
      stubs: {
        transition: false,
      },
    })
  })
  it('filterCom2', () => {
    const msg = {
      operator: 'and',
      conditions: [
        {
          eventID: null,
          code: '_birthday',
          mode: 'Normal',
          operator: 'day_inrange',
          dataType: 'Date',
          category: 'user',
          tags: [],
          values: ['0427', '0719'],
          quantity: 2,
        },
      ],
    }
    wrapper1.vm.showFilter = [
      {
        code: '_birthday',
        name: '生日',
        unit: '',
        category: 'user',
        dataType: 'Date',
        aggregations: [{ code: 'distinct', name: '去重值' }],
        dataOperators: [
          {
            modeCode: 'Normal',
            modeName: '具体日期',
            operators: [
              { code: 'is_not_null', name: '有值', quantity: 0, canMultiple: false, canAutoComplete: false },
              { code: 'is_null', name: '无值', quantity: 0, canMultiple: false, canAutoComplete: false },
              { code: 'day_between', name: '区间', quantity: 2, canMultiple: false, canAutoComplete: false },
              { code: 'day_inrange', name: '日度区间', quantity: 2, canMultiple: false, canAutoComplete: false },
            ],
          },
          {
            modeCode: 'Relative',
            modeName: '相对日期',
            operators: [
              { code: 'Today', name: '今天', quantity: 0, canMultiple: false, canAutoComplete: false },
              { code: 'Tomorrow', name: '明天', quantity: 0, canMultiple: false, canAutoComplete: false },
              { code: 'ThisWeek', name: '本周', quantity: 0, canMultiple: false, canAutoComplete: false },
              { code: 'ThisMonth', name: '本月', quantity: 0, canMultiple: false, canAutoComplete: false },
              { code: 'ThisYear', name: '本年', quantity: 0, canMultiple: false, canAutoComplete: false },
              { code: 'NextWeek', name: '下周', quantity: 0, canMultiple: false, canAutoComplete: false },
              { code: 'NextMonth', name: '下个月', quantity: 0, canMultiple: false, canAutoComplete: false },
              { code: '>', name: '距今大于', quantity: 1, canMultiple: false, canAutoComplete: false },
              { code: '>=', name: '距今大于等于', quantity: 1, canMultiple: false, canAutoComplete: false },
              { code: '<', name: '距今小于', quantity: 1, canMultiple: false, canAutoComplete: false },
              { code: '<=', name: '距今小于等于', quantity: 1, canMultiple: false, canAutoComplete: false },
              { code: '[]', name: '距今区间', quantity: 2, canMultiple: false, canAutoComplete: false },
              { code: 'GreaterThanOrEqualsNextMonthToday', name: '晚于等于下月今日', quantity: 0, canMultiple: false, canAutoComplete: false },
            ],
          },
        ],
        operators: [
          { code: 'is_not_null', name: '有值', quantity: 0, canMultiple: false, canAutoComplete: false },
          { code: 'is_null', name: '无值', quantity: 0, canMultiple: false, canAutoComplete: false },
          { code: 'day_between', name: '区间', quantity: 2, canMultiple: false, canAutoComplete: false },
          { code: 'day_inrange', name: '日度区间', quantity: 2, canMultiple: false, canAutoComplete: false },
        ],
        mode: 'Normal',
        modeCode: 'Normal',
        operator: 'day_inrange',
        canAutoComplete: false,
        canMultiple: false,
        quantity: 2,
        values: [
          ['04', '27'],
          ['07', '19'],
        ],
        tags: [],
        eventID: null,
        showname: '生日',
        popVisible: false,
      },
    ]
    expect(wrapper1.vm.exportfilter()).toEqual(msg)
  })
})
