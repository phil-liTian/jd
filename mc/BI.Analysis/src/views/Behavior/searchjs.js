let searchJs = {
  getFirstEvent(metadata) {
    let showTempData = []
    let notselected = []
    metadata.forEach(x => {
      notselected = notselected.concat(x.events)
    })
    let firstevent = notselected[0]
    let fms = searchJs.getAllAttr(firstevent)
    let curmea = firstevent.fixedMeasures && firstevent.fixedMeasures.length > 0 ? firstevent.fixedMeasures[0] : firstevent.propertyGroups[0].properties
    let list = {
      id: firstevent.id,
      name: firstevent.name,
      measures: [
        {
          code: curmea.code,
          dataType: curmea.dataType,
          category: curmea.category,
          aggregation: curmea.aggregations && curmea.aggregations.length > 0 ? curmea.aggregations[0].code : null,
        },
      ],
      options: fms,
      propertyGroups: fms[0].propertyGroups,
      popVisible: false,
    }
    showTempData.push(list)
    return showTempData
  },
  getAllAttr(event) {
    let fms = event.fixedMeasures
    let pgs = event.propertyGroups
    let eventAttr = pgs.find(p => {
      return p.groupCode == 'event'
    })
    let entityAttr = pgs.find(p => {
      return p.groupCode == 'entity'
    })
    fms = fms.length > 0 ? (eventAttr ? fms.concat(eventAttr.properties) : fms) : eventAttr.properties
    fms = fms.length > 0 ? (entityAttr ? fms.concat(entityAttr.properties) : fms) : entityAttr.properties
    return fms
  },
  exportevent(showTempData) {
    let event = null
    event = showTempData.map(x => {
      let measures = x.measures.map(m => {
        let mea = {
          code: m.code,
          text: x.name,
          dataType: m.dataType,
          category: m.category,
          aggregation: m.aggregation,
        }
        if (m.target) {
          mea.target = m.target
          let aggs = mea.aggregation.split('_target_')
          mea.aggregation = aggs[0]
        }
        return mea
      })
      return {
        id: x.id,
        measures: measures,
      }
    })

    return event
  },
}

export default searchJs
