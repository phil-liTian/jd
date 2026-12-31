import _ from 'lodash'
import store from '@/store'
import comV3Js from '@/components/search/com_v3'
import { commlogicjs } from '@panasonic/bi-common'
import metadataJs from '@/script/metadataModules/index.js'

let searchJs = {
  // 不同事件源 数据结构不一样
  async addEvent(conditiondata, eventid, analysistype = 'behavior') {
    if (analysistype == 'behavior') {
      return await searchJs.behaviorData(conditiondata, eventid)
    } else if (analysistype == 'attribute') {
      return searchJs.attributeData(conditiondata, eventid)
    }
  },
  async behaviorData(conditiondata, eventid) {
    const entityCategorys = store.state.entityCategorys
    let event = ''
    conditiondata.find(x => {
      event = x.events.find(ev => ev.id == eventid)
      return event
    })
    event = await metadataJs.ensureHasDetail(event, { source: 'behavior' })

    // 选择事件时，将字段分为事件字段和属性字段， 数值(Int、Double，ID), 时间(Date) , 文本
    // 字段显示顺序： 数值 ＞ Date > 文本（string）
    // 文本显示顺序：按元数据中配置的字段显示顺序
    // 数值显示顺序：固定指标＞自定义指标＞数值指标（按元数据中配置的字段显示顺序）
    // 先将指标按 fixedMeasures ＞ targetMeasures ＞ propertyGroups 顺序集合一起，并按 文本＞数值 排序，然后筛选字段。
    const fixedMeasures =
      (event.fixedMeasures &&
        event.fixedMeasures.map(x => {
          x.fieldType = 'fixed'
          return x
        })) ||
      []
    const targetMeasures =
      (event.targetMeasures &&
        event.targetMeasures.map(x => {
          x.fieldType = 'target'
          return x
        })) ||
      []
    let allFields = [...targetMeasures]
    if (event.propertyGroups) {
      event.propertyGroups.forEach(x => {
        const newproperties = x.properties.map(p => {
          p.fieldType = 'property'
          if (p.isDetailData && p.detailEventProperties && p.detailEventProperties.length) {
            p.detailEventProperties.forEach(detail => {
              detail.fieldType = 'property'
            })
          }
          return p
        })
        allFields = allFields.concat(newproperties)
      })
    }

    const numItems = allFields.filter(x => ['ID', 'Int', 'Double'].includes(x.dataType))
    const dateItems = allFields.filter(x => x.dataType === 'Date')
    const stringItems = allFields.filter(x => !['Date', 'ID', 'Int', 'Double'].includes(x.dataType))
    const sortFields = [...numItems, ...dateItems, ...stringItems]

    let fieldList = []
    const categoryList = [{ code: 'event', name: '事件' }, ...entityCategorys]
    categoryList.forEach(x => {
      const filterproperties = sortFields.filter(p => p.category === x.code)
      const newfilterproperties = x.code == 'event' ? [...fixedMeasures, ...filterproperties] : filterproperties
      if (newfilterproperties && newfilterproperties.length) {
        const item = {
          groupCode: x.code,
          groupName: x.name + '字段',
          properties: newfilterproperties,
        }
        fieldList.push(item)
      }
    })

    const newlist = {
      id: event.id,
      code: event.code,
      name: event.name,
      actors: event.actors,
      description: event.description,
      isRealtime: event.isRealtime,
      fieldList,
      popVisible: false,
    }
    return newlist
  },
  async addAttributeEvent(conditiondata, eventid) {
    const entityCategorys = store.state.entityCategorys
    let event = conditiondata.find(x => x.code == eventid)
    event = await metadataJs.ensureHasDetail(event, { source: 'attribute' })
    // 选择事件时，将字段分为事件字段和属性字段，
    // 字段显示顺序：Date > 文本（string） ＞ 数值
    // 文本显示顺序：按元数据中配置的字段显示顺序
    // 数值显示顺序：固定指标＞自定义指标＞数值指标（按元数据中配置的字段显示顺序）
    // 先将指标按 fixedMeasures ＞ targetMeasures ＞ propertyGroups 顺序集合一起，并按 文本＞数值 排序，然后筛选字段。
    const fixedMeasures =
      (event.fixedMeasures &&
        event.fixedMeasures.map(x => {
          x.fieldType = 'fixed'
          return x
        })) ||
      []
    const allFields =
      (event.entities &&
        event.entities.map(x => {
          x.fieldType = 'property'
          return x
        })) ||
      []

    const dateItems = allFields.filter(x => x.dataType === 'Date')
    const stringItems = allFields.filter(x => x.dataType === 'String')
    const nonStringItems = allFields.filter(x => !['Date', 'String'].includes(x.dataType))
    const sortFields = [...fixedMeasures, ...nonStringItems, ...dateItems, ...stringItems]
    let fieldList = []
    const item = {
      groupCode: event.code,
      groupName: event.name + '字段',
      properties: sortFields,
    }
    fieldList.push(item)

    const newlist = {
      id: event.id,
      code: event.code,
      name: event.name,
      actors: event.actors,
      description: event.description,
      isRealtime: event.isRealtime,
      fieldList,
      popVisible: false,
    }
    return newlist
  },
  initFields(item) {
    let list = searchJs.initFieldList(item)
    return list
  },
  initFieldList(events) {
    let list = events.map(x => {
      return {
        id: x.id,
        code: x.code,
        groupName: x.name,
        child: x.fieldList,
      }
    })
    return list
  },
  initComputeFields(list, computeFields, analysistype = 'behavior') {
    list.forEach(x => {
      const findItem = x.child.find(c => analysistype == 'attribute' || c.groupCode == 'event')
      const findCompute = computeFields.filter(c => c.eventID == x.id)
      if (findItem) {
        findItem.properties = findItem.properties.filter(p => !p.isComputedField).concat(findCompute)
      }
    })
    return list
  },
  // 指标拖拽和回显
  dragMeasureEnd(list, item) {
    const entityCategorys = store.state.entityCategorys
    const categoryList = [{ code: 'event', name: '事件' }, { code: 'entity', name: '用户' }, ...entityCategorys]
    const newitem = _.cloneDeep(item)
    const showOprates = searchJs.initMeasureOprate(item)
    newitem.showOprates = showOprates
    newitem.timestamp = Date.now() + Math.random() * 1000
    // 默认指标操作数据
    let findFirstAgg = ''
    const allSelected = list
      .filter(x => x.code == newitem.code && (x.id == newitem.id || !newitem.id))
      .map(x => {
        return {
          code: x.code,
          aggregation: x.operateObj.aggregation,
          target: x.operateObj.target,
        }
      })
      .map(x => {
        return x.target ? x.aggregation + '_' + x.target : x.aggregation
      })
    if (newitem.aggregations && newitem.aggregations.length && allSelected.length) {
      findFirstAgg = newitem.aggregations.find(x => {
        return x.target ? !allSelected.includes(x.code + '_' + x.target) : !allSelected.includes(x.code)
      })
    } else {
      findFirstAgg = (newitem.aggregations && newitem.aggregations[0]) || ''
    }
    const issame = searchJs.isMeasureSame(item)
    const findcategory = categoryList.find(cate => cate.code == item.category)
    const typename = findcategory ? `(${findcategory.name})` : '(用户)'
    const newname = issame ? newitem.name + typename : newitem.name

    const operateObj = {
      // 聚合方式
      aggregation: findFirstAgg && findFirstAgg.code,
      aggname: findFirstAgg && findFirstAgg.name,
      target: findFirstAgg && findFirstAgg.target,
      // 数据格式
      format: {
        digit:
          item && item.displayType && ['TWO_DECIMAL', 'PERCENTAGE', 'PERCENTAGE_DIRECT'].includes(item.displayType)
            ? 2
            : item && item.displayType && ['PERCENTAGE_INTERGER', 'INTEGER'].includes(item.displayType)
            ? 0
            : null,
        percent:
          (item.displayType && ['PERCENTAGE', 'PERCENTAGE_DIRECT', 'PERCENTAGE_INTERGER', 'PERCENTAGE_TWO_DECIMAL_STRICT'].includes(item.displayType)) || false,
        thousands: true,
      },
      countUnit: 'none',
      unitSuffix: item.unit || '',
      // 数值过滤
      showMeasure: true,
      filterMeasure: false,
      filterType: '',
      start: null,
      end: null,
      // 重命名
      renameValue: newname,
      originalValue: newname,
      originalMeasureName: newitem.name,
    }
    newitem.operateObj = operateObj
    return newitem
  },
  isMeasureSame(item) {
    const behaviorMeta = store.state.behaviorMeta
    let findevent = searchJs.getEvent(item.id)

    const filterpropertyGroups = findevent && findevent.propertyGroups.filter(c => c.properties.find(p => p.name === item.name))
    return filterpropertyGroups && filterpropertyGroups.length > 1
  },
  initMeasureOprate(item) {
    const fixedOprates = [
      {
        name: '数据格式',
        code: 'format',
      },
      {
        name: '数据过滤',
        code: 'datafilter',
      },
      {
        name: '重命名',
        code: 'rename',
      },
    ]
    const showOprates =
      item.aggregations && item.aggregations.length
        ? [
            {
              name: '聚合方式',
              code: 'aggmethod',
              aggregations: item.aggregations,
            },
            ...fixedOprates,
          ]
        : fixedOprates

    return showOprates
  },
  // 指标组件 根据定义，得到回显数据，如果多事件 拼上事件名
  async initBehaviorMeasure({ propevents, setting, analysistype, propSearchParam }) {
    const computeFields = propSearchParam?.computeFields || []
    const behaviorMeta = store.state.behaviorMeta
    let mealist = []
    // 使用Promise.all等待所有异步操作完成
    await Promise.all(
      propevents.map(async x => {
        if (x.type === 'Expression') {
          const pushitm = searchJs.getExpressionMeasureItem(x)
          mealist.push(pushitm)
        } else {
          let event = ''
          behaviorMeta.find(b => {
            event = b.events.find(ev => ev.id == x.id)
            return event
          })
          event = await metadataJs.ensureHasDetail(event, { source: 'behavior' })
          x.measures.forEach(m => {
            const pushitm = searchJs.getMeasureItem({ eventlen: propevents.length, event, item: x, mea: m, analysistype, computeFields })
            mealist.push(pushitm)
          })
        }
      })
    )
    mealist.sort((a, b) => a.sequence - b.sequence)
    // operateObj
    mealist.forEach((x, i) => {
      if (x.code === 'Expression') {
        const findset = setting.propGroupSet && setting.propGroupSet.props.find(p => p.alias == 'f' + x.sequence)
        x.operateObj = {
          format: findset
            ? findset.dataFormat.format
            : {
                digit: null,
                percent: false,
                thousands: true,
              },
          countUnit: findset ? findset.dataFormat.countUnit : 'none',
          unitSuffix: findset ? findset.dataFormat.unitSuffix : '',

          // 数值过滤
          showMeasure: findset ? findset.dataFilter.showMeasure : true,
          filterMeasure: findset ? findset.dataFilter.filterMeasure : false,
          filterType: findset ? findset.dataFilter.filterType : '',
          start: findset ? findset.dataFilter.start : null,
          end: findset ? findset.dataFilter.end : null,
        }
      } else {
        let findset =
          setting.propGroupSet &&
          setting.propGroupSet.props.find(p => {
            return (
              (!p.id || (p.id && p.id == x.id)) &&
              p.code == x.code &&
              (!p.aggregation || (p.aggregation && p.aggregation == x.operateObj.aggregation && (!p.target || (p.target && p.target == x.operateObj.target))))
            )
          })
        if (!findset) {
          findset = setting.propGroupSet && setting.propGroupSet.props.find(p => p.alias == 'm' + x.sequence)
        }
        // if (!findset || findset.rename.originalValue != x.operateObj.originalValue) {
        //   findset = setting.propGroupSet && setting.propGroupSet.props.find(p => p.rename.originalValue == x.operateObj.originalValue)
        // }
        if (propevents.length == 1 && findset && findset.rename && findset.rename.renameValue.includes(x.eventname + '的')) {
          findset.rename.renameValue = findset.rename.renameValue.replace(x.eventname + '的', '')
        }
        x.fullAlias = findset && findset.fullAlias
        x.operateObj = {
          ...x.operateObj,
          // 数据格式
          format: findset
            ? findset.dataFormat.format
            : {
                digit: null,
                percent: false,
                thousands: true,
              },
          countUnit: findset ? findset.dataFormat.countUnit : 'none',
          unitSuffix: findset ? findset.dataFormat.unitSuffix : '',
          // 数值过滤
          showMeasure: findset ? findset.dataFilter.showMeasure : true,
          filterMeasure: findset ? findset.dataFilter.filterMeasure : false,
          filterType: findset ? findset.dataFilter.filterType : '',
          start: findset ? findset.dataFilter.start : null,
          end: findset ? findset.dataFilter.end : null,
          // 重命名
          renameValue: findset ? findset.rename.renameValue : x.operateObj.renameValue,
          originalValue: x.operateObj.originalValue,
        }
      }
    })
    return mealist
  },
  async initAttributeMeasure({ propevents, setting, analysistype, propSearchParam }) {
    const computeFields = propSearchParam?.computeFields || []
    const attributeMeta = store.state.attributeMeta
    let mealist = []
    let event = attributeMeta.find(x => x.code == propevents.category)
    event = await metadataJs.ensureHasDetail(event, { source: 'attribute' })
    propevents.measures.forEach(m => {
      const pushitm = searchJs.getMeasureItem({ eventlen: 1, event, item: propevents, mea: m, analysistype, computeFields })
      mealist.push(pushitm)
    })

    mealist.sort((a, b) => a.sequence - b.sequence)
    // operateObj
    mealist.forEach((x, i) => {
      if (x.code === 'Expression') {
        const findset = setting.propGroupSet && setting.propGroupSet.props.find(p => p.alias == 'f' + i)
        x.operateObj = {
          format: findset
            ? findset.dataFormat.format
            : {
                digit: null,
                percent: false,
                thousands: true,
              },
          countUnit: findset ? findset.dataFormat.countUnit : 'none',
          unitSuffix: findset ? findset.dataFormat.unitSuffix : '',

          // 数值过滤
          showMeasure: findset ? findset.dataFilter.showMeasure : true,
          filterMeasure: findset ? findset.dataFilter.filterMeasure : false,
          filterType: findset ? findset.dataFilter.filterType : '',
          start: findset ? findset.dataFilter.start : null,
          end: findset ? findset.dataFilter.end : null,
        }
      } else {
        let findset =
          setting.propGroupSet &&
          setting.propGroupSet.props.find(p => {
            return (
              (!p.id || (p.id && p.id == x.id)) &&
              p.code == x.code &&
              (!p.aggregation || (p.aggregation && p.aggregation == x.operateObj.aggregation && (!p.target || (p.target && p.target == x.operateObj.target))))
            )
          })

        if (!findset) {
          findset = setting.propGroupSet && setting.propGroupSet.props.find(p => p.alias == 'm' + x.sequence)
        }
        // if (!findset || findset.rename.originalValue != x.operateObj.originalValue) {
        //   findset = setting.propGroupSet && setting.propGroupSet.props.find(p => p.rename.originalValue == x.operateObj.originalValue)
        // }
        if (findset && findset.rename && findset.rename.renameValue.includes(x.eventname + '的')) {
          findset.rename.renameValue = findset.rename.renameValue.replace(x.eventname + '的', '')
        }
        x.fullAlias = findset && findset.fullAlias
        x.operateObj = {
          ...x.operateObj,
          // 数据格式
          format: findset
            ? findset.dataFormat.format
            : {
                digit: null,
                percent: false,
                thousands: true,
              },
          countUnit: findset ? findset.dataFormat.countUnit : 'none',
          unitSuffix: findset ? findset.dataFormat.unitSuffix : '',
          // 数值过滤
          showMeasure: findset ? findset.dataFilter.showMeasure : true,
          filterMeasure: findset ? findset.dataFilter.filterMeasure : false,
          filterType: findset ? findset.dataFilter.filterType : '',
          start: findset ? findset.dataFilter.start : null,
          end: findset ? findset.dataFilter.end : null,
          // 重命名
          renameValue: findset ? findset.rename.renameValue : x.operateObj.renameValue,
          originalValue: x.operateObj.originalValue,
        }
      }
    })
    return mealist
  },
  getMeasureItem({ eventlen, event, item, mea, analysistype, computeFields }) {
    computeFields.forEach(x => {
      if (!x.aggregations) {
        x.isCommon = true
        x.isComputedField = true
        x.displayType = 'INTEGER'
        x.usages = ['Measure', 'Group', 'Filter']
        x.aggregations = [
          {
            code: 'sum',
            name: '总和',
          },
          {
            code: 'average',
            name: '均值',
          },
          {
            code: 'max',
            name: '最大值',
          },
          {
            code: 'min',
            name: '最小值',
          },
          {
            code: 'uniqueAvg',
            name: '人均值',
            target: 'user',
          },
          {
            code: 'uniqueAvg',
            name: '店均值',
            target: 'shop',
          },
          {
            code: 'dayAvg',
            name: '日均',
          },
          {
            code: 'monthAvg',
            name: '月均',
          },
        ]
      }
    })
    let allFields = []
    if (analysistype == 'behavior') {
      allFields = [...(event.fixedMeasures || []), ...(event.targetMeasures || [])]
      if (event.propertyGroups) {
        event.propertyGroups.forEach(x => (allFields = allFields.concat(comV3Js.getDetailProperties(x.properties))))
      }
    } else if (analysistype == 'attribute') {
      allFields = [...(event.fixedMeasures || []), ...(event.entities || [])]
    }

    let findfield = allFields.find(x => x.code == mea.code)
    if (computeFields && computeFields.length && !findfield) {
      findfield = computeFields.find(x => x.code == mea.code)
    }
    if (findfield && findfield.aggregations) {
      findfield.aggregations.forEach(x => {
        if (x.code.includes('_target_')) {
          x.code = x.code.split('_target_')[0]
        }
      })
    }
    let findFirstAgg = ''
    if (mea.aggregation) {
      findFirstAgg = findfield?.aggregations?.find(
        x => (!x.target && mea.aggregation === x.code) || (x.target && mea.aggregation == x.code && mea.target === x.target)
      )
    }

    const showOprates = searchJs.initMeasureOprate(findfield)
    const showname = eventlen > 1 ? event.name + '的' + findfield.name : findfield.name
    return {
      ...findfield,
      id: item.id,
      eventname: event.name,
      usage: 'Measure',
      showOprates,
      operateObj: {
        // 聚合方式
        aggregation: findFirstAgg && findFirstAgg.code,
        aggname: findFirstAgg && findFirstAgg.name,
        target: findFirstAgg && findFirstAgg.target,

        renameValue: showname,
        originalValue: showname,
        originalMeasureName: findfield.name,
      },
      timestamp: Date.now() + Math.random() * 1000,
      sequence: mea.sequence,
    }
  },
  getExpressionMeasureItem(item) {
    const newitem = {
      name: item.expression.title,
      code: 'Expression',
      dataType: 'Double',
      usage: 'Measure',
      expression: item,
      showOprates: [
        {
          name: '指标定义',
          code: 'measuredefinition',
        },
        {
          name: '数据格式',
          code: 'format',
        },
        {
          name: '数据过滤',
          code: 'datafilter',
        },
      ],
      sequence: item.expression.sequence,
    }
    return newitem
  },
  // 如果多事件 未重命名的指标前缀加上事件名称
  reInitMeasureList(list, ismore) {
    list.forEach(x => {
      if (x.code == 'Expression') return
      if (ismore) {
        if (x.operateObj.originalValue.includes(x.eventname)) return
        if (x.operateObj.renameValue == x.operateObj.originalValue) {
          x.operateObj.originalValue = x.eventname + '的' + x.operateObj.originalValue
          x.operateObj.renameValue = x.eventname + '的' + x.name
        } else {
          x.operateObj.originalValue = x.eventname + '的' + x.operateObj.originalValue
        }
      } else {
        if (x.name == x.eventname + '的' + x.operateObj.originalMeasureName) {
          x.operateObj.originalValue = x.operateObj.originalMeasureName
          x.operateObj.renameValue = x.operateObj.originalMeasureName
        } else if (x.operateObj.originalValue == x.eventname + '的' + x.name) {
          x.operateObj.originalValue = x.operateObj.originalMeasureName
          x.operateObj.renameValue = x.name
        } else {
          x.operateObj.originalValue = x.operateObj.originalMeasureName
          x.operateObj.renameValue = x.name
        }
      }
    })
  },
  //
  // 分组拖拽和回显
  //
  dragGroupEnd(list, item, timepreset) {
    let newitem = _.cloneDeep(item)
    const showOprates = searchJs.initGroupOprate()
    newitem.showOprates = showOprates.filter(
      x => (x.code == 'groupset' && ['Date', 'Double', 'Int', 'Tag', 'String'].includes(item.dataType)) || x.code !== 'groupset'
    )
    newitem.timestamp = Date.now() + Math.random() * 1000

    // 默认指标操作数据
    let findFirstAgg = ''
    const allSelected = list
      .filter(x => x.code == newitem.code)
      .map(x => {
        return {
          code: x.code,
          aggregation: x.operateObj.aggregation,
          target: x.operateObj.target,
        }
      })
    if (newitem.aggregations && newitem.aggregations.length && allSelected.length) {
      findFirstAgg = newitem.aggregations.find(x => {
        let isok = false
        allSelected.forEach(s => {
          if (s.aggregation != x.code || (s.aggregation == x.code && s.target != x.target)) {
            isok = true
          }
        })
        return isok
      })
    } else {
      findFirstAgg = (newitem.aggregations && newitem.aggregations[0]) || ''
    }

    const operateObj = {
      // 分组设置
      // 分组过滤
      hideUnknown: false,
      // 重命名
      renameValue: newitem.name,
      originalValue: newitem.name,
    }
    newitem.operateObj = operateObj

    if (newitem.dataType == 'String') {
      newitem.preset = 'raw_value'
    } else if (newitem.dataType == 'Date') {
      let firstpreset = timepreset[0].modes[0]
      newitem.mode = firstpreset.modeCode
      newitem.preset = firstpreset.presets[1].code
    } else if (['Double', 'Int'].includes(newitem.dataType)) {
      let firstpreset = timepreset[1].modes[0]
      newitem.mode = firstpreset.modeCode
      newitem.preset = firstpreset.presets[0].code
    } else if (['Tag', 'Medal', 'TagEx', 'Segment'].includes(newitem.dataType)) {
      newitem.tags = []
      newitem.tags = []
    }
    if (['Double', 'Int'].includes(newitem.dataType)) {
      let spetimearea = [
        {
          alias: '1以下(不含1)',
          start: '-∞',
          end: 1,
        },
        {
          alias: '1以上(含1)',
          start: 1,
          end: '+∞',
        },
      ]
      newitem.ranges = spetimearea
    }

    if (newitem.dataType == 'Tag') {
      newitem.mode = 'current'
      newitem.tags = []
      newitem.presetname = '自定义'
    }
    if (newitem.dataType == 'Medal') {
      newitem.mode = 'current'
      newitem.tags = []
    }

    newitem.name_width = searchJs.getStringWidth(newitem.name)
    return newitem
  },

  initGroupOprate() {
    const showOprates = [
      {
        name: '分组设置',
        code: 'groupset',
      },
      {
        name: '分组格式',
        code: 'groupformat',
      },
      {
        name: '分组过滤',
        code: 'groupfilter',
      },
      {
        name: '重命名',
        code: 'rename',
      },
    ]
    return showOprates
  },
  // 分组组件 根据定义，得到回显数据
  async initBehaviorGroupEcho({ propevents, propgroups, setting, analysistype, propSearchParam }) {
    const computeFields = propSearchParam?.computeFields || []
    const behaviorMeta = store.state.behaviorMeta
    let mealist = []
    // 如果分组有 eventID 则找到对应的event，如果没有 则取指标第一个 event
    const promises = propgroups.map(async x => {
      let event = null
      const eventID = x.eventID ? x.eventID : propevents.find(p => p.id)?.id || ''

      if (eventID) {
        const behavior = behaviorMeta.find(b => {
          event = b.events.find(ev => ev.id == eventID)
          return !!event
        })

        if (event) {
          event = await metadataJs.ensureHasDetail(event, { source: 'behavior' })
          let pushitm = searchJs.getGroupItem({ event, item: x, analysistype, computeFields })
          pushitm.name_width = searchJs.getStringWidth(pushitm.name)
          mealist.push(pushitm)
        }
      }
    })

    await Promise.all(promises)
    // mealist.sort((a, b) => a.sequence - b.sequence)
    mealist.forEach((x, i) => {
      const findset = setting.propGroupSet && setting.propGroupSet.groups.find(p => p.alias == 'g' + i)
      x.operateObj = {
        ...x.operateObj,
        hideUnknown: findset ? findset.hideUnknown : false,
        groupformat: findset ? findset.groupformat : [],
        dataType: findset && findset.dataType,
        // 重命名
        renameValue: findset ? findset.rename.renameValue : x.operateObj.renameValue,
        originalValue: x.operateObj.originalValue,
      }
    })
    return mealist
  },
  async initAttributeGroupEcho({ propevents, propgroups, setting, analysistype, propSearchParam }) {
    const computeFields = propSearchParam?.computeFields || []
    const attributeMeta = store.state.attributeMeta
    let mealist = []
    const promises = propgroups.map(async x => {
      let event = attributeMeta.find(attr => attr.code == propevents.category)
      event = await metadataJs.ensureHasDetail(event, { source: 'attribute' })
      let pushitm = searchJs.getGroupItem({ event, item: x, analysistype, computeFields })

      pushitm.name_width = searchJs.getStringWidth(pushitm.name)
      mealist.push(pushitm)
    })

    await Promise.all(promises)
    // mealist.sort((a, b) => a.sequence - b.sequence)
    mealist.forEach((x, i) => {
      const findset = setting.propGroupSet && setting.propGroupSet.groups.find(p => p.alias == 'g' + i)
      x.operateObj = {
        ...x.operateObj,
        hideUnknown: findset ? findset.hideUnknown : false,
        // 重命名
        renameValue: findset ? findset.rename.renameValue : x.operateObj.renameValue,
        originalValue: x.operateObj.originalValue,
      }
    })
    return mealist
  },
  getGroupItem({ event, item, analysistype, computeFields }) {
    const metaEnums = store.state.metaEnums
    const newitem = _.cloneDeep(item)
    let showOprates = searchJs.initGroupOprate()
    showOprates = showOprates.filter(x => (x.code == 'groupset' && ['Date', 'Double', 'Int', 'Tag', 'String'].includes(item.dataType)) || x.code !== 'groupset')
    let allFields = []
    if (analysistype == 'behavior') {
      allFields = [...(event.fixedMeasures || []), ...(event.targetMeasures || [])]
      if (event.propertyGroups) {
        event.propertyGroups.forEach(x => {
          const newproperties = comV3Js.getDetailProperties(x.properties)
          allFields = allFields.concat(newproperties)
        })
      }
    } else {
      allFields = [...(event.fixedMeasures || []), ...(event.entities || [])]
    }

    let findfield = allFields.find(x => x.code == item.code)

    if (computeFields && computeFields.length && !findfield) {
      findfield = computeFields.find(x => x.code == item.code)
    }

    if (newitem.ranges) {
      newitem.ranges.forEach(r => {
        if (!r.start && r.start != 0 && !r.values) {
          r.start = '-∞'
        } else if (!r.end && r.end != 0 && !r.values) {
          r.end = '+∞'
        }
      })
    }
    if (newitem.tagGroups) {
      newitem.tags = newitem.tagGroups
    }
    //累计区间
    if (newitem.preset === 'agg_number_range') {
      if (newitem.ranges && newitem.ranges[0] && newitem.ranges[0].start == null) {
        newitem.intervalRadio = 'down'
      } else {
        newitem.intervalRadio = 'up'
      }
    }
    if (!newitem.preset && newitem.dataType == 'String') {
      newitem.preset = 'raw_value'
    }

    // 如果是枚举属性 从枚举列表查找是否有对应code 组成 enumsvalues
    if (newitem.ranges) {
      if (findfield && findfield.enums && findfield.enums.length > 0) {
        findfield.enumsvalues = JSON.parse(JSON.stringify(newitem.ranges))
        const enumsDatas = commlogicjs.initEnumsData(findfield.enums, metaEnums)
        newitem.ranges.forEach((rag, ragidx) => {
          const vals = rag.values
          const newvals = vals.map((val, validx) => {
            const findval = enumsDatas.find(fd => {
              const fdcodes = fd.code.split('[,,*]')
              return fdcodes.includes(val)
            })
            if (findval) {
              findfield.enumsvalues[ragidx].values[validx] = findval.code
              return findval.nameCN
            } else {
              return val
            }
          })
          rag.values = newvals
        })
        newitem.ranges = newitem.ranges
      } else {
        newitem.ranges = newitem.ranges
      }
    }

    // 回显 分组操作 数据
    return {
      ...findfield,
      id: event.id,
      privateID: item.eventID, // 是否公用属性 null/公用，25001/私有
      eventname: event.name,
      operateObj: {
        // 重命名
        renameValue: (findfield && findfield.name) || '',
        originalValue: (findfield && findfield.name) || '',
      },
      showOprates,
      timestamp: Date.now() + Math.random() * 1000,
      ...newitem,
    }
  },

  // 重组当前分组 每次根据指标 获取最新 事件集合 得到最新属性的对象，如果分组是共有的且在公有属性里
  checkGroup(analysistype, fieldsList, groupData, eventList) {
    const entityCategorys = store.state.entityCategorys
    const categoryList = [{ code: 'event', name: '事件' }, { code: 'entity', name: '用户' }, ...entityCategorys]

    let newlist = []
    fieldsList.forEach(x => {
      const findcategory = categoryList.find(cate => cate.code == x.category)
      groupData.forEach(g => {
        const issame = g.child.filter(c => {
          const findpro = c.properties.find(p => {
            return p.name === x.name || p.name + '(事件)' === x.name || p.name + '(' + findcategory.name + ')' === x.name
          })
          return findpro
        })
        g.child.forEach(c => {
          // const findcategory = categoryList.find(cate => cate.code == c.groupCode)
          let findproperties = c.properties.find(p => (x.privateID ? (x.privateID == g.id || !g.id) && p.code === x.code : p.code === x.code))
          if (x.isComputedField && !newlist.find(n => n.code == x.code)) {
            findproperties = x
          }
          if (findproperties) {
            if ((!g.id && !x.privateID) || (!g.id && x.privateID)) {
              let newx = _.cloneDeep(x)
              newx.timestamp = Date.now() + Math.random() * 1000
              if (!newx.isComputedField) {
                newx.privateID = null
              }
              if (issame && issame.length > 1) {
                const typename = findcategory ? `(${findcategory.name})` : ''
                newx.operateObj.originalValue = findproperties.name
                newx.operateObj.renameValue = findproperties.name + typename
                newx.name = newx.operateObj.renameValue
              }
              newlist.push(newx)
            } else if (g.id) {
              let typename = ''
              if (issame && issame.length > 1) {
                typename = findcategory ? `(${findcategory.name})` : ''
              }
              let newx = _.cloneDeep(x)
              newx.timestamp = Date.now() + Math.random() * 1000
              newx.privateID = g.id
              newx.operateObj.renameValue =
                x.operateObj.renameValue === findproperties.name || !x.privateID
                  ? g.groupName + '的' + findproperties.name + typename
                  : x.operateObj.renameValue + typename
              newx.name = newx.operateObj.renameValue
              newlist.push(newx)
            }
          }
        })
      })
    })
    return newlist
  },

  // 获取事件
  getEvent(id) {
    const behaviorMeta = store.state.behaviorMeta
    let findevent = ''
    behaviorMeta.find(x => {
      findevent = x.events.find(evt => evt.id == id)
      return findevent
    })
    return findevent
  },
  // 获取字符串dom真实宽度
  getStringWidth(string) {
    // 创建临时元素
    let $span = document.createElement('span')
    document.body.appendChild($span)
    $span.innerText = string
    // 获取渲染后元素的宽度
    const width = $span.offsetWidth
    // 删除临时元素
    document.body.removeChild($span)
    return width
  },
}

export default searchJs
