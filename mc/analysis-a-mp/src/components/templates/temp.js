import metadataJs from '@/script/metadataModules/index.js'

async function eventtemp(_this, allevents, param_event) {
  let first = allevents.find(k => {
    return k.id == param_event[0].id
  })
  first = await metadataJs.ensureHasDetail(first, { source: 'template' })
  let firstOptions = (first && first.fixedMeasures) || []
  let firstproperties = first ? (first && first.propertyGroups[0].properties).filter(x => x.usages && x.usages.includes('Measure')) || [] : []
  firstOptions = first && first.fixedMeasures.length > 0 ? firstOptions.concat(firstproperties) : firstproperties

  let cur = param_event.find(ed => {
    return ed.id == param_event[0].id
  })

  let measures =
    cur && cur.measures
      ? cur.measures.map(x => {
          if (x.target) {
            x.aggregation = x.aggregation + '_target_' + x.target
          }
          return x
        })
      : []
  measures.forEach(m => {
    const findmea = firstOptions.find(x => x.code == m.code)
    let showname = findmea && findmea.name
    if (findmea && m.aggregation) {
      const findAgg = findmea.aggregations.find(ag => ag.code == m.aggregation)
      showname = findmea.name + '的' + findAgg.name
    }
    _this.$set(m, 'showname', showname)
    _this.$set(m, 'swatchdom', 0)
  })

  return {
    id: first && first.id,
    name: first && first.name,
    measures: measures,
    options: firstOptions,
    propertyGroups: first && first.propertyGroups,
    popVisible: false,
  }
}

export default {
  eventtemp,
}
