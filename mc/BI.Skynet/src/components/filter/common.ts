const commonJS = {
  getgroupData(activeEvent: any, paramfilter: any) {
    let dats = []

    let pub1 = activeEvent.propertyGroups.find((x: any) => x.groupCode === 'event')
    let pub2 = activeEvent.propertyGroups.find((x: any) => x.groupCode === 'entity')
    let g: any = {
      groupName: activeEvent.name,
      child: [],
    }
    if (pub1 && pub1.properties) {
      const pub1item = {
        groupCode: 'event',
        groupName: '事件属性',
        properties: pub1.properties,
      }
      g.child.push(pub1item)
    }
    if (pub2 && pub2.properties) {
      const pub2item = {
        groupCode: 'entity',
        groupName: '实体属性',
        properties: pub2.properties,
      }
      g.child.push(pub2item)
    }
    dats.push(g)
    return dats
  },
}

export default commonJS
