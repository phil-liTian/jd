import store from '@/store/index'
const relationJS = {
  async initchecksheet(sheet: any, checkedFields: any) {
    const loopcheck = (arr: any) => {
      arr.forEach((x: any) => {
        if (x.children && x.children.length > 0) {
          x.children.forEach((c: any) => {
            c.frontValues = x.frontValues ? [...x.frontValues, c.value] : [x.value, c.value]
            c.join = c.join || ''
            c.leftid = x.value
            if (c.conditions) {
              c.conditions = c.conditions
            } else {
              c.conditions = [
                {
                  tableId: c.value,
                  lefttable: x.value,
                  tableFieldId: null,
                  operator: '=',
                  values: [],
                },
              ]
            }
          })
          return loopcheck(x.children)
        }
      })
    }
    if (sheet && sheet.length == 1 && sheet[0].children.length == 0) {
      return sheet
    } else if (sheet && sheet.length == 1 && sheet[0].children.length > 0) {
      await loopcheck(sheet)
      return sheet
    }
  },
  paramtochecksheet(relation: any, leftDics: any) {
    const first = relation.joinHead
    const child = first.child
    let sheets: any = [
      {
        value: first.tableJoinSequence ? `${first.tableId}_${first.tableJoinSequence}` : `${first.tableId}_0`,
        tableJoinSequence: first.tableJoinSequence || 0,
        type: leftDics[first.tableId].type,
        dust: {
          accepts: [leftDics[first.tableId].type],
          lastDroppedItem: leftDics[first.tableId].label,
          newid: 0,
          value: first.tableJoinSequence ? `${first.tableId}_${first.tableJoinSequence}` : `${first.tableId}_0`,
          tableJoinSequence: first.tableJoinSequence || 0,
        },
        children: [],
      },
    ]

    const loopdust = (arr: any, item: any) => {
      const newarr = arr.map((x: any) => {
        x.value = x.tableJoinSequence ? `${x.tableId}_${x.tableJoinSequence}` : `${x.tableId}_0`
        x.leftid =
          item.value || (item.tableJoinSequence ? `${item.tableId}_${item.tableJoinSequence}` : `${item.tableId}_0`)
        x.type = leftDics[x.tableId].type
        x.children = []
        x.dust = {
          accepts: [leftDics[x.tableId].type],
          lastDroppedItem: leftDics[x.tableId].label,
          newid: 0,
          value: x.value,
        }
        if (x.child && x.child.length > 0) {
          x.children = loopdust(x.child, x)
        }
        if (item.frontValues) {
          x.frontValues = [...item.frontValues, x.value]
        } else {
          x.frontValues = x.leftid ? [x.leftid, x.value] : [x.value, x.value]
        }
        x.conditions = x.conditions.map((c: any) => {
          c.tableId = c.tableJoinSequence ? `${c.tableId}_${c.tableJoinSequence}` : `${c.tableId}_0`
          c.tableFieldId = c.tableJoinSequence ? `${c.tableFieldId}_${c.tableJoinSequence}` : `${c.tableFieldId}_0`
          c.values = c.values.map((cv: any) => {
            cv.tableId = cv.tableJoinSequence ? `${cv.tableId}_${cv.tableJoinSequence}` : `${cv.tableId}_0`
            cv.value = cv.tableJoinSequence ? `${cv.value}_${cv.tableJoinSequence}` : `${cv.value}_0`
            return cv
          })
          return c
        })
        return x
      })
      return newarr
    }

    if (child && child.length > 0) {
      sheets[0].children = loopdust(child, first)
    }
    return sheets
  },
  getSequence(id: any) {
    const oldTables = store.state.allTablesName
    const sameTables = oldTables.filter((x: any) => x.value == id)
    const sequences = sameTables.map((x: any) => x.tableJoinSequence)
    let newsequence = sameTables.length > 0 ? sameTables.length : 0
    if (sequences.includes(newsequence)) {
      newsequence = newsequence + 1
    }
    if (sequences.includes(newsequence)) {
      newsequence = newsequence + 1
    }
    return newsequence
  },
}

export default relationJS
