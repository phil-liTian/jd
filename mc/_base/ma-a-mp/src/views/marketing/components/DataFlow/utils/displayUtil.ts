// 定义类型
interface Option {
  label: string
  value: string
  code?: string // 可选属性
  name?: string // 可选属性
  unit?: string // 可选属性
}

interface Condition {
  userConditionProps: any[]
  valTypeOperators: any[]
  valTypeDate: any[]
  valTypeUserDate: any[]
  marketingEvents: any[]
}

interface RuleData {
  code: string // 新增属性
  sumTypeData: Option[]
  smData: Option[]
  rangeData: Option[]
  opData: Option[]
}

// 通用 HTML 拼接函数
const renderHtml = (content: string, color: string) => `'<span style="color: ${color};">${content}</span>'`
const renderHtmlJoin = (content: string, color: string) => `<span style="color: ${color};">${content}</span>`

// 获取日期周期名称
const getDateCycleName = (value: string): string => {
  const optionsDateCycle: Option[] = [
    { label: '日', value: 'day' },
    { label: '周', value: 'week' },
    { label: '月', value: 'month' },
    { label: '年', value: 'year' },
  ]
  return optionsDateCycle.find((item) => item.value === value)?.label || ''
}

// 获取相对状态名称
const getRelativeState = (targetData: any[], code: string): string => {
  return targetData.find((item) => item.code === code)?.name || ''
}

// 获取营销条件
const getMarketingCondition = (targetData: any[], code: string): any[] => {
  return targetData?.find((item) => item.code === code)?.props || []
}

// 渲染条件
const getCondition = (condition: Condition, operatorData: string, conditionsData: any[], sendEvent?: string): string => {
  const { userConditionProps, valTypeOperators, valTypeDate, valTypeUserDate, marketingEvents } = condition

  let sHTML = ''
  conditionsData?.forEach((item, index, arr) => {
    let iHtml = ''
    let conditons: any = []
    if (sendEvent) {
      conditons = getMarketingCondition(marketingEvents, sendEvent)
    } else {
      conditons = userConditionProps
    }
    const codeItem = conditons.find((item2) => item2.code === item.code)
    const codeName = renderHtml(codeItem?.name || '', '#45A697')

    const operator = valTypeOperators.find((item2) => item2.code === item.operator)?.name || ''
    if (['istrue', 'isfalse'].includes(item.operator)) {
      const operatorName = renderHtml(operator, '#E6A23C')
      iHtml += `${codeName}${operatorName}`
    } else {
      const dateOptions = valTypeDate.filter((item2) => item2.showIn.includes(item.code))
      let value = ''
      if (item.operator === 'relativeLater') {
        value = `在${item.relativeState === 'before' ? '过去' : item.relativeState === 'after' ? '未来' : ''}${renderHtml(
          item.values?.length ? item.values[0] : '',
          '#E6A23C'
        )}天内`
      } else if (['derange', 'inrange'].includes(item.operator)) {
        const value1 = item.values[0] !== undefined ? item.values[0] : ''
        const value2 = item.values[1] !== undefined ? item.values[1] : ''
        value = renderHtml(`${value1} ~ ${value2}`, '#E6A23C')
      } else {
        if (codeItem?.valType === 'date') {
          value = renderHtml(
            item.cycle
              ? `${item.values[0]}${getDateCycleName(item.cycle)}${getRelativeState(valTypeUserDate, item.relativeState)}`
              : dateOptions.find((item2) => item2.code === item.values[0])?.name || '',
            '#E6A23C'
          )
        } else {
          value = renderHtml(item.values?.join(', '), '#E6A23C')
        }
      }
      const operatorName = renderHtml(operator, '')
      iHtml += `${codeName}${operatorName}${value}`
    }
    if (index !== arr.length - 1) {
      iHtml += renderHtmlJoin(operatorData === 'and' ? '且' : '或', '#F56C6C')
    }
    sHTML += `<div class="desc">${iHtml}</div>`
  })
  return sHTML
}

// 渲染规则
const getRule = (eventSumUIData: RuleData[], operatorData: number, conditionsData: any[], codeData: string): string => {
  const { sumTypeData = [], smData = [], rangeData = [], opData = [] } = eventSumUIData.find((item) => item.code === codeData) || {}
  let sHTML = ''

  conditionsData.forEach((item, index, arr) => {
    const sumTypeName = sumTypeData.find((item2) => item2.code === item.sumType)?.name || ''
    const smTypeName = smData.find((item2) => item2.code === item.smType)?.name || ''
    const rangeTypeName = rangeData.find((item2) => item2.code === item.rangeType)?.name || ''
    const opDataName = opData.find((item2) => item2.code === item.op)?.name || ''
    const unit = sumTypeData.find((item2) => item2.code === item.sumType)?.unit || ''

    let iHtml = `${sumTypeName}: ${smTypeName ? "'" + smTypeName + "'" : ''}${renderHtml(rangeTypeName, '#45A697')}`
    iHtml += `${item.rangeType === 'past_days' ? "'" + item.rangeFixed + '天累计' + "'" : ''}'${opDataName}'`

    const value1 = item.values[0] !== undefined ? item.values[0] : ''
    const value2 = item.values[1] !== undefined ? item.values[1] : ''

    if (['range', 'terange'].includes(item.op)) {
      iHtml += `<div style="display: inline-block;">${renderHtml(`${value1} ~ ${value2}`, '#E6A23C')}</div>`
    } else {
      iHtml += `<div style="display: inline-block;">${renderHtml(value1, '#E6A23C')}</div>`
    }

    iHtml += unit

    if (index !== arr.length - 1) {
      iHtml += renderHtmlJoin(operatorData === 0 ? '且' : '或', '#F56C6C')
    }
    sHTML += `<div class="desc">${iHtml}</div>`
  })
  return sHTML
}

// 渲染标签
const getTag = (targetData: any[][]): string => {
  if (!targetData) return ''
  let sHTML = ''
  targetData.forEach((item, index, arr) => {
    const d = item.map((item2) => renderHtml(item2, '#45A697'))
    if (item.length > 1) {
      sHTML += `(${d.join(renderHtmlJoin('或', '#F56C6C'))})`
    } else {
      sHTML += d.join('')
    }
    sHTML += index !== arr.length - 1 ? ` ${renderHtmlJoin('且', '#F56C6C')} ` : ''
  })
  return sHTML
}

// 渲染勋章
const getMedal = (targetData: any[][]): string => {
  if (!targetData) return ''
  let sHTML = ''
  targetData.forEach((item, index, arr) => {
    const d = item.map((item2) => renderHtml(item2.medalName, '#45A697'))
    if (item.length > 1) {
      sHTML += `(${d.join(renderHtmlJoin('或', '#F56C6C'))})`
    } else {
      sHTML += d.join('')
    }
    sHTML += index !== arr.length - 1 ? ` ${renderHtmlJoin('且', '#F56C6C')} ` : ''
  })
  return sHTML
}

export default {
  getCondition,
  getRule,
  getTag,
  getMedal,
  renderHtml,
  renderHtmlJoin,
}
