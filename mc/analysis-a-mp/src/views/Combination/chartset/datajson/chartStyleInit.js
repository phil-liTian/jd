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
  word: {
    type: 'word',
    get styleSet() {
      return initStyle('word')
    },
  },
  table: {
    type: 'table',

    get styleSet() {
      return initStyle('table')
    },
    themeSet: themeSet,
  },
  table_more: {
    type: 'table_more',

    get styleSet() {
      return initStyle('table_more')
    },
    themeSet: themeSet,
  },
  table_hotmap: {
    type: 'table_hotmap',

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

    get styleSet() {
      return initStyle('card')
    },
    themeSet: themeSet,
  },
  pie: {
    type: 'pie',

    get styleSet() {
      return initStyle('pie')
    },
    themeSet: themeSet,
  },
  line: {
    type: 'line',

    get styleSet() {
      return initStyle('line')
    },
    themeSet: themeSet,
  },
  bar: {
    type: 'bar',

    get styleSet() {
      return initStyle('bar')
    },
    themeSet: themeSet,
  },
  bar_line: {
    type: 'bar_line',

    get styleSet() {
      return initStyle('bar_line')
    },
    themeSet: themeSet,
  },
  biaxial_graph: {
    type: 'biaxial_graph',
    get styleSet() {
      return initStyle('biaxial_graph')
    },
    themeSet: themeSet,
  },
  multiaxialLine: {
    type: 'multiaxialLine',

    get styleSet() {
      return initStyle('multiaxialLine')
    },
    themeSet: themeSet,
  },
  multiaxialBar: {
    type: 'multiaxialBar',

    get styleSet() {
      return initStyle('multiaxialBar')
    },
    themeSet: themeSet,
  },
  radar: {
    type: 'radar',

    get styleSet() {
      return initStyle('radar')
    },
    themeSet: themeSet,
  },
  funnel: {
    type: 'funnel',

    get styleSet() {
      return initStyle('funnel')
    },
    themeSet: themeSet,
  },
  scatter: {
    type: 'scatter',

    get styleSet() {
      return initStyle('scatter')
    },
    themeSet: themeSet,
  },
  gauge: {
    type: 'gauge',

    get styleSet() {
      return initStyle('gauge')
    },
    themeSet: themeSet,
  },
  bubble: {
    type: 'bubble',

    get styleSet() {
      return initStyle('bubble')
    },
    themeSet: themeSet,
  },
  relation: {
    type: 'relation',

    get styleSet() {
      return initStyle('relation')
    },
    themeSet: themeSet,
  },
  sankey: {
    type: 'sankey',

    get styleSet() {
      return initStyle('sankey')
    },
    themeSet: themeSet,
  },
  map: {
    type: 'map',

    get styleSet() {
      return initStyle('map')
    },
    themeSet: themeSet,
  },
  wordcloud: {
    type: 'wordcloud',

    get styleSet() {
      return initStyle('wordcloud')
    },
    themeSet: themeSet,
  },
  treemap: {
    type: 'treemap',

    get styleSet() {
      return initStyle('treemap')
    },
    themeSet: themeSet,
  },
  map3d: {
    type: 'map3d',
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
