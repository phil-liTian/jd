function updateRelation(_this, newcard, idx, left) {
  //更新 如果是左侧 1，更新后有分组， 清空当前关联；2，更新后无分组，移到最后位置。 更新卡片分组/指标
  let card = {
    category: newcard.category,
    hash: newcard.hash,
    id: newcard.id,
    name: newcard.name,
  }
  if (left == 'left') {
    initleft(_this, newcard, idx, card)
  } else {
    initright(_this, newcard, idx, card)
  }
}

function initleft(_this, newcard, idx, card) {
  let [fristlist, ...fristelse] = _this.showRelation
  let lastlist = _this.showRelation[_this.showRelation.length - 1]
  const columnsGroup = newcard.columns.filter(col => {
    return col.usage == 'Group'
  })
  if (columnsGroup.length > 0) {
    let list = _this.showRelation[idx]
    list.join = list.join === 'cross' ? 'cross' : ''
    list.pairs = []
    list.leftCard = card
    list.leftcolumns = columnsGroup
    list.leftchange = false
    list.bridgeTable = [
      {
        leftmodel: '',
        rightmodel: '',
      },
    ]
  } else {
    fristlist = {
      join: 'cross',
      left: lastlist.right,
      leftCard: lastlist.rightCard,
      leftchange: lastlist.rightchange,
      leftcolumns: lastlist.rightcolumns,
      pairs: [],
      right: card.id,
      rightCard: card,
      rightcolumns: columnsGroup,
      bridgeTable: [
        {
          leftmodel: '',
          rightmodel: '',
        },
      ],
    }
    _this.showRelation = [...fristelse, fristlist]
  }
}

function initright(_this, newcard, idx, card) {
  const relationLen = _this.showRelation.length
  const columnsGroup = newcard.columns.filter(col => {
    return col.usage == 'Group'
  })
  let [fristlist, ...fristelse] = _this.showRelation
  let lastlist = _this.showRelation[relationLen - 1]

  // 如果是最后一项
  let list = _this.showRelation[idx]
  if (idx === relationLen - 1) {
    //更新后有分组
    if (columnsGroup.length > 0) {
      //左侧有分组
      if (list.leftcolumns.length > 0) {
        list.join = ''
        list.pairs = []
        list.rightCard = card
        list.rightcolumns = columnsGroup
        list.rightchange = false
        list.bridgeTable = [
          {
            leftmodel: '',
            rightmodel: '',
          },
        ]
      }
      //左侧无分组 移到最开始的位置
      if (list.leftcolumns.length === 0) {
        lastlist = {
          join: fristlist.leftcolumns.length === 0 ? 'cross' : '',
          left: lastlist.right,
          leftCard: card,
          leftchange: false,
          leftcolumns: columnsGroup,
          pairs: [],
          right: fristlist.left,
          rightCard: fristlist.leftCard,
          rightcolumns: [],
          bridgeTable: [
            {
              leftmodel: '',
              rightmodel: '',
            },
          ],
        }
        _this.showRelation.splice(relationLen - 1, 1)
        _this.showRelation.unshift(lastlist)
      }
    }
    //  更新后无分组
    else {
      list.join = 'cross'
      list.pairs = []
      list.rightCard = card
      list.rightcolumns = []
      list.rightchange = false
      list.bridgeTable = [
        {
          leftmodel: '',
          rightmodel: '',
        },
      ]
    }
  } else {
    let list_l = _this.showRelation[idx - 1]
    let list_r = _this.showRelation[idx + 1]
    // 如果是中间项  更新后有分组 (左边的有分组，左边的有分组), 更新后无分组 (左边的有分组，左边的无分组)
    if (columnsGroup.length > 0) {
      //左侧有分组
      if (list.leftcolumns.length > 0) {
        list.join = ''
        list.pairs = []
        list.rightCard = card
        list.rightcolumns = columnsGroup
        list.rightchange = false
        list.bridgeTable = [
          {
            leftmodel: '',
            rightmodel: '',
          },
        ]

        list_r.join = list_r.rightcolumns.length > 0 ? '' : 'cross'
        list_r.pairs = []
        list_r.leftCard = card
        list_r.leftcolumns = columnsGroup
        list_r.bridgeTable = [
          {
            leftmodel: '',
            rightmodel: '',
          },
        ]
      }
      //左侧无分组 移到最开始的位置 更新右侧关系的左侧卡片
      if (list.leftcolumns.length === 0) {
        list_r.left = list.left
        list_r.leftCard = list.leftCard
        list_r.leftchange = list.leftchange
        list_r.leftcolumns = list.leftcolumns

        const movelist = {
          join: fristlist.leftcolumns.length === 0 ? 'cross' : '',
          left: card.id,
          leftCard: card,
          leftchange: false,
          leftcolumns: columnsGroup,
          pairs: [],
          right: fristlist.left,
          rightCard: fristlist.leftCard,
          rightchange: false,
          rightcolumns: fristlist.leftcolumns,
          bridgeTable: [
            {
              leftmodel: '',
              rightmodel: '',
            },
          ],
        }

        _this.showRelation.splice(idx, 1)
        _this.showRelation.unshift(movelist)
      }
    } else {
      //更新后无分组
      // 右侧有分组 移到最后位置
      if (list_r.rightcolumns.length > 0) {
        list_r.join = ''
        list_r.pairs = []
        list_r.left = list.left
        list_r.leftCard = list.leftCard
        list_r.leftchange = list.leftchange
        list_r.leftcolumns = list.leftcolumns
        list_r.bridgeTable = [
          {
            leftmodel: '',
            rightmodel: '',
          },
        ]

        const movelist = {
          join: 'cross',
          left: lastlist.right,
          leftCard: lastlist.rightCard,
          leftchange: lastlist.rightchange,
          leftcolumns: lastlist.rightcolumns,
          pairs: [],
          right: card.id,
          rightCard: card,
          rightcolumns: columnsGroup,
          bridgeTable: [
            {
              leftmodel: '',
              rightmodel: '',
            },
          ],
        }

        _this.showRelation.splice(idx, 1)
        _this.showRelation.push(movelist)
      }
      // 右侧无分组
      if (list_r.rightcolumns.length === 0) {
        list.join = 'cross'
        list.pairs = []
        list.right = card.id
        list.rightCard = card
        list.rightchange = false
        list.rightcolumns = columnsGroup
        list.bridgeTable = [
          {
            leftmodel: '',
            rightmodel: '',
          },
        ]

        list_r.left = card.id
        list_r.leftCard = card
        list_r.leftchange = false
        list_r.leftcolumns = columnsGroup
      }
    }
  }
}

export default {
  updateRelation,
}
