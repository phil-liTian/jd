import chartStyleSetList from './chartStyleData.js'
// 图表切换 默认数据

let themeSet = {
  chartMainColor: '0',
  categoryColor: '0',
}
var groupBy = (array, f) => {
  const groups = {}
  array.forEach(function(o) {
    const group = JSON.stringify(f(o))
    groups[group] = groups[group] || []
    groups[group].push(o)
  })
  return Object.keys(groups).map(function(group) {
    return groups[group]
  })
}
var initStyle = type => {
  let list = chartStyleSetList[type].flatMap(x => [...x.list])
  const grouped = groupBy(list, function(item) {
    return [item.code]
  })
  var mulit = grouped.filter(x => x.length > 1)
  if (mulit.length > 0) {
    alert('JSON code 有重复的，查看console')
    return
  }
  let styleSet = {}
  list.forEach(item => {
    styleSet[item.code] = item.defaultValue
  })
  chartStyleSetList[type].forEach(item => {
    if (!item.dependency || item.dependency(styleSet, type)) {
      item.list.forEach(x => {
        if (x.dependency && !x.dependency(styleSet, type)) delete styleSet[x.code]
      })
    } else {
      item.list.forEach(x => delete styleSet[x.code])
    }
  })
  return styleSet
}

let chartStyleSetInitList = {
  table: {
    type: 'table',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('table')
    },
    themeSet: themeSet,
  },
  table_segment: {
    type: 'table_segment',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('table_segment')
    },
    themeSet: themeSet,
  },
  table_more: {
    type: 'table_more',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('table_more')
    },
    themeSet: themeSet,
  },
  table_hotmap: {
    type: 'table_hotmap',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('table_hotmap')
    },
    themeSet: themeSet,
  },
  table_path: {
    type: 'table_path',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('table_path')
    },
    themeSet: themeSet,
  },
  card: {
    type: 'card',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('card')
    },
    themeSet: themeSet,
  },
  pie: {
    type: 'pie',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('pie')
    },
    themeSet: themeSet,
  },
  line: {
    type: 'line',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('line')
    },
    themeSet: themeSet,
  },
  bar: {
    type: 'bar',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('bar')
    },
    themeSet: themeSet,
  },
  bar_line: {
    type: 'bar_line',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('bar_line')
    },
    themeSet: themeSet,
  },
  biaxial_graph: {
    type: 'biaxial_graph',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('biaxial_graph')
    },
    themeSet: themeSet,
  },
  multiaxialLine: {
    type: 'multiaxialLine',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('multiaxialLine')
    },
    themeSet: themeSet,
  },
  multiaxialBar: {
    type: 'multiaxialBar',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('multiaxialBar')
    },
    themeSet: themeSet,
  },
  radar: {
    type: 'radar',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('radar')
    },
    themeSet: themeSet,
  },
  funnel: {
    type: 'funnel',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('funnel')
    },
    themeSet: themeSet,
  },
  scatter: {
    type: 'scatter',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('scatter')
    },
    themeSet: themeSet,
  },
  gauge: {
    type: 'gauge',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('gauge')
    },
    themeSet: themeSet,
  },
  bubble: {
    type: 'bubble',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('bubble')
    },
    themeSet: themeSet,
  },
  relation: {
    type: 'relation',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('relation')
    },
    themeSet: themeSet,
  },
  sankey: {
    type: 'sankey',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('sankey')
    },
    themeSet: themeSet,
  },
  map: {
    type: 'map',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('map')
    },
    themeSet: themeSet,
  },
  wordcloud: {
    type: 'wordcloud',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('wordcloud')
    },
    themeSet: themeSet,
  },
  treemap: {
    type: 'treemap',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('treemap')
    },
    themeSet: themeSet,
  },
  map3d: {
    type: 'map3d',
    nameCN: '',
    nameEN: '',
    get styleSet() {
      return initStyle('map3d')
    },
    themeSet: themeSet,
  },
  sunburst: {
    type: 'sunburst',
    name: '',
    get styleSet() {
      return initStyle('sunburst')
    },
    themeSet: themeSet,
    moreSet: {},
  },
  customrectangle: {
    type: 'customrectangle',
    name: '',
    get styleSet() {
      return initStyle('customrectangle')
    },
    themeSet: themeSet,
    moreSet: {},
  },
}

export default chartStyleSetInitList
