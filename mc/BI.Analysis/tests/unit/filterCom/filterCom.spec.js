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
        conditions: [{ eventID: null, code: 'mallid', mode: '', operator: '=', dataType: 'String', category: 'event', tags: [], values: ['123'], quantity: 1 }],
      },
      source: 'behavior',
      eventIds: [25001],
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
  it('filterCom1', () => {
    const msg = {
      operator: 'and',
      conditions: [
        {
          eventID: null,
          code: 'mallid',
          mode: '',
          operator: '=',
          dataType: 'String',
          category: 'event',
          tags: [],
          values: ['123'],
          quantity: 1,
        },
      ],
    }
    wrapper1.vm.showFilter = [
      {
        code: 'mallid',
        name: 'Mall ID',
        unit: '',
        category: 'event',
        dataType: 'String',
        aggregations: [{ code: 'distinct', name: '去重值' }],
        operators: [
          { code: '=', name: '等于', quantity: 1, canMultiple: false, canAutoComplete: true },
          { code: '<>', name: '不等于', quantity: 1, canMultiple: false, canAutoComplete: true },
          { code: 'contains', name: '包含', quantity: 1, canMultiple: false, canAutoComplete: true },
          { code: 'not_contains', name: '不包含', quantity: 1, canMultiple: false, canAutoComplete: true },
          { code: 'regex_match', name: '正则匹配', quantity: 1, canMultiple: false, canAutoComplete: false },
          { code: 'regex_not_match', name: '正则不匹配', quantity: 1, canMultiple: false, canAutoComplete: false },
          { code: 'is_not_null', name: '有值', quantity: 0, canMultiple: false, canAutoComplete: false },
          { code: 'is_null', name: '无值', quantity: 0, canMultiple: false, canAutoComplete: false },
          { code: 'in', name: '在...之间', quantity: 1, canMultiple: true, canAutoComplete: true },
          { code: 'not_in', name: '不在...之间', quantity: 1, canMultiple: true, canAutoComplete: true },
        ],
        mode: '',
        modeCode: '',
        operator: '=',
        canAutoComplete: true,
        canMultiple: false,
        quantity: 1,
        values: ['123'],
        tags: [],
        eventID: null,
        showname: 'Mall ID',
        popVisible: false,
      },
    ]
    expect(wrapper1.vm.exportfilter()).toEqual(msg)
  })
})
