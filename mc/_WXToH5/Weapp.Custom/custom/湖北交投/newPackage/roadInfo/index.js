import master from '../../utils/app/master'
import common from '../../utils/common.js'
import {
  getDistrictList,
  getTrafficList,
  getTrafficListCount
} from '../../extra/apis/hbjt'
import paginationBehaviors from '../../extra/behaviors/paginationBehaviors'
import {typeOptions1, typeOptions2, typeOptions3} from './options'
Page(
  master.build({
    behaviors: [paginationBehaviors],
    data: {
      currentTab: 1,
      currentStatus: 0,
      citySelect: '',
      keyword: '',
      tabOptions: [
        { label: '高速', value: 1 },
        { label: '收费站', value: 2 },
        { label: '服务区', value: 3 },
      ],
      typeOptions: [
        typeOptions1, typeOptions2, typeOptions3,
      ],
      cityOptions: [{ label: '全部城市', value: '' }],
      statusIcons: [
        '',
        'https://i1.chudy.cn/sp_mall/8004f0e4-1279-4873-a994-4c9341f81aff.png',
        'https://i1.chudy.cn/sp_mall/800ef0d7-f06d-40ec-a4bb-dedfa323c3c8.png',
        'https://i1.chudy.cn/sp_mall/850bf33e-51fe-408c-bf29-25010ee25e9b.png',
        'https://i1.chudy.cn/sp_mall/800df45b-96ba-47ca-9437-689443f8397f.png',
        'https://i1.chudy.cn/sp_mall/840bkd52-1a10-40bc-8962-2a50fe214a7f.png',
        'https://i1.chudy.cn/sp_mall/8700k2e4-f508-4168-8ad9-2634e32d71f3.png',
      ],
      statusIconsText: ['全部', '事故', '管制', '养护', '其他', '正常', '关闭'],
      directText: ['', '出口', '入口', '出入口'],
    },
    onLoad () {
      this.getDistrictList()
      this.init()
    },
    init () {
      this.data.pageIndex = 1
      this.data.list = []
      this.getList()
      this.getTrafficListCount()

    },
    inputHandler (e) {
      const {currentTarget:{dataset: {name}}  , detail: {value}} = e
      if(value === this.data[name]) {
        return
      }
      common.saAddEventArg({
        eventarg: ['a42998', 'c2c167', '1e361a'][value - 1]
      })
      
      this.setData({
        [name]: value,
      })
      if (name === 'currentTab') {
        this.setData({
          citySelect: '',
          currentStatus: '',
          keyword: '',
          scrollLeft: 0,
        })
      }
      if (name !== 'keyword') {
        this.init()
      }
      
    },
    inputFocusHandler() {
      common.saAddEventArg({
        eventarg: '172c09'
      })
    },

    getTrafficListCount () {
      const { currentTab, currentStatus, citySelect, keyword: name } = this.data
      getTrafficListCount({
        type: currentTab,
        name,
        cityCode: citySelect,
        roadConditionType: currentStatus || null,
      }).then(res => {
        if (res.d.bizCode !== 1) {
          return
        }
        const { TOTAL, ACCIDENT, CONTROL, MAINTENANCE, OTHER , CLOSED, NORMAL} = res.d.data
        const countMap = { 0: TOTAL, 1: ACCIDENT, 2: CONTROL, 3: MAINTENANCE, 4: OTHER, 5:NORMAL, 6:CLOSED }
        const updatedOptions = this.data.typeOptions[currentTab - 1].map(option => ({
          ...option,
          label: `${option.label.split('(')[0]}(${countMap[option.value] || 0})`,
        }))
        this.setData({
          [`typeOptions[${currentTab - 1}]`]: updatedOptions,
        })
      })
    },
    getDistrictList () {
      getDistrictList().then(res => {
        this.setData({
          cityOptions: [
            ...this.data.cityOptions,
            ...res.d.data?.map(n => ({
              label: n.district,
              value: n.code,
            })),
          ],
        })
      })
    },
    async getListApi (params) {
      const { currentTab, currentStatus, citySelect, keyword: name } = this.data
      const res = await getTrafficList({
        ...params,
        name,
        type: currentTab,
        cityCode: citySelect,
        roadConditionType: currentStatus || null,
      })
      return res.d.data.data?.map(n => ({
        ...n,
        maintainTimeStart: n.maintainTimeStart?.replace(/:\d\d$/, ''),
        maintainTimeEnd: n.maintainTimeEnd?.replace(/:\d\d$/, ''),
      }))
    },
  })
)
