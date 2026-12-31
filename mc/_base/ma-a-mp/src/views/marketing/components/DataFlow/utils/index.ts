// 获取数组中的交集
function getIntersection(data) {
  // 将第一个数组转换为Set
  let set = new Set(data[0])

  // 遍历后续的数组，更新交集
  for (let i = 1; i < data.length; i++) {
    let currentSet = new Set(data[i])

    // 使用filter和has方法来创建交集
    set = new Set([...set].filter((item) => currentSet.has(item)))

    if (set.size === 0) {
      return []
    }
  }

  return [...set]
}

// 循环获取父节点的id和类型
const getParentIdsAndTypes = (item) => {
  const results: any = []

  const processNode = (nodes: any) => {
    for (const node of nodes) {
      if (node.children?.length) {
        const lastChildResult: any = getParentIdsAndTypes(node.children[node.children.length - 1])
        if (lastChildResult?.length) {
          results.push(...lastChildResult)
        }
      } else {
        results.push({ id: node.id, type: node.type, parentId: node.parentId })
      }
    }
  }

  if (['ab', 'decision', 'condition'].includes(item.nodeType)) {
    processNode(item.children || [])
  } else if (item.nodeType === 'normal') {
    results.push({ id: item.id, type: item.type, parentId: item.parentId })
  }

  return results
}

// 更新节点的的父子节点关系
const updateChildren = (nodes) => {
  for (const node of nodes) {
    node.index = nodes.indexOf(node) + 1

    if (['decision'].includes(node.parentNodeType)) {
      node.nodeIndex = node.index === 1 ? 1 : 0
    }

    if (['condition', 'ab'].includes(node.parentNodeType)) {
      node.nodeIndex = 1
    }

    if (node.children?.length) {
      updateNextChildrenParentId(node.children, node)
    }
  }
}
const updateNextChildrenParentId = (data, parent = null) => {
  if (data.length) {
    for (let i = 0; i < data.length; i++) {
      const prev = data[i]
      prev.index = i + 1

      const parents = getParentIdsAndTypes(prev)
      const parentIds = parents.map((item) => item.id)

      if (i === 0) {
        prev.nodeIndex = 1
        if (['decision'].includes(parent?.parentNodeType)) {
          prev.parentId = [parent.cid]
          prev.nodeIndex = parent.nodeIndex
        }

        if (['condition', 'ab'].includes(parent?.parentNodeType)) {
          prev.parentId = [parent.id]
        }
      }

      if (i < data.length - 1) {
        const next = data[i + 1]
        next.index = i + 2
        // 特殊情况
        if (['ab'].includes(next?.parentNodeType)) {
          next.parentId = [parent.id]
        } else {
          next.parentId = [...new Set(parentIds)]
        }
        next.nodeIndex = 1
      }

      if (prev.children?.length) {
        if (['condition', 'decision', 'ab'].includes(prev.nodeType)) {
          updateChildren(prev.children)
        } else {
          updateNextChildrenParentId(prev.children, prev)
        }
      }
    }
  }

  if (parent?.children?.length) {
    updateChildren(parent.children)
  }
}

// 获取子节点
const getNodeChildrens = (data, nodeData) => {
  const results: any = []

  const shouldIncludeNode = (item) => ![0, 'start', 'end'].includes(item.type)

  const processItem = (item, nodeData) => {
    const isMatch =
      nodeData.parentNodeType === 'decision'
        ? item.parentId?.includes(nodeData.cid) && item.nodeIndex === nodeData.nodeIndex
        : item.parentId?.includes(nodeData.id)

    if (isMatch && shouldIncludeNode(item)) {
      results.push({
        id: item.id,
        type: item.type,
        parentNodeType: item.parentNodeType,
      })
    }
    if (item.children?.length) {
      const childrenNodes = getNodeChildrens(item.children, nodeData)
      if (childrenNodes?.length) {
        results.push(...childrenNodes)
      }
    }
  }

  for (const node of data) {
    processItem(node, nodeData)
  }

  return results
}

// 根据节点id和节点类型获取节点信息
const getNodeByIdAndNodeType = (data, id, nodeType) => {
  const searchNode = (nodes) => {
    for (const node of nodes) {
      // 排除根节点和结束节点 (未来如果有改动再调整)
      if (node.id === id && node.nodeType === nodeType && !['start', 'end'].includes(node.type)) {
        return { parentList: nodes, nodeIndex: nodes.indexOf(node), nodeChildren: node.children }
      }
      if (node.children?.length) {
        const result: any = searchNode(node.children)
        if (result) {
          return result
        }
      }
    }
    return null
  }

  return searchNode(data)
}

// 当前节点是否是内部节点的最后一个子节点
const isInnerLastChildren = (data, id, nodeType) => {
  for (let i = 0; i < data.length; i++) {
    const item = data[i]
    if (item.id === id && item.nodeType === nodeType && i === data.length - 1) {
      return true
    }
    if (item.children?.length) {
      const isMatch = isInnerLastChildren(item.children, id, nodeType)
      if (isMatch) {
        return true
      }
    }
  }
  return false
}

// 当前节点是否是外部节点的最后一个子节点
const isOutsideLastChildren = (data, id) => {
  for (let i = 0; i < data.length; i++) {
    const item = data[i]
    if (item?.id === id && i === data.length - 1) {
      return true
    }
    if (item.children?.length) {
      const isMatch = isOutsideLastChildren(item.children, id)
      if (isMatch) {
        return true
      }
    }
  }
  return false
}

// 获取当前节点的父亲节点的nodeType
const getNodeParentNodeType = (data, id, currentParent = null) => {
  for (const item of data) {
    if (item.id === id) {
      return currentParent
    }
    if (item.children?.length) {
      const result: any = getNodeParentNodeType(item.children, id, item)
      if (result) {
        return result
      }
    }
  }
  return null
}

const getNodeChildrensByParentIds = (data, parentIds) => {
  if (!parentIds.length) return []
  const targetNode: any = []
  for (const node of data) {
    const isMatch = !node.parentNodeType && !['end'].includes(node.type) && parentIds.every((item) => node.parentId?.includes(item)) 
    if (isMatch) {
      targetNode.push({
        id: node.id,
        type: node.type,
      })
    }
    if (node.children?.length) {
      const result: any = getNodeChildrensByParentIds(node.children, parentIds)
      if (result?.length) {
        targetNode.push(...result)
      }
    }
  }
  return targetNode
}

// 根据节点id和节点类型获取节点信息
const getNodeById = (data, id, parentsList, parentsItemNodeIndex) => {
  for (let i = 0; i < data.length; i++) {
    const item = data[i]
    if (item.id === id && !['start', 'end'].includes(item.type)) {
      return {
        parentList: data,
        nodeIndex: i,
        type: item.type,
        nodeChildren: item.children,
        parentsList,
        parentsItemNodeIndex,
      }
    }
    if (item.children?.length) {
      const result: any = getNodeById(item.children, id, data, i)
      if (result) {
        return result
      }
    }
  }
  return null
}

const findNode = (children, id) => {
  for (const item of children) {
    if (item.id === id) {
      return item
    }
    if (item.children?.length) {
      const result: any = findNode(item.children, id)
      if (result) {
        return result
      }
    }
  }
  return null
}

const getOnceMaxPutRuleNode = (data, parentIds) => {
  if (!parentIds?.length) return []

  // 检查是否存在匹配的操作类型
  const isMatchData = (filters) => filters.some((item) => ['everyEQMulti', 'IntegraleveryEQMulti'].includes(item.op))

  // 使用 Set 去除重复的项
  const uniqueById = (arr) => [...new Set(arr.map((item) => item.id))].map((id) => arr.find((item) => item.id === id)).filter((item) => item !== undefined)

  // 获取当前节点的匹配状态
  const getMatchValue = (node) =>
    (node.config?.multiEventRules || []).some((rule) => isMatchData(rule.eventRuleFilters)) ||
    (node.config?.eventRule?.eventRuleFilters && isMatchData(node.config.eventRule.eventRuleFilters))

  const results = []

  // 查找匹配的父节点
  for (const parentId of parentIds) {
    const findNode = data.find((item) => item.id === parentId)
    if (findNode && [3, 4, 5].includes(findNode.type)) {
      results.push({ id: findNode.id, isMatch: getMatchValue(findNode) })
    }
  }

  return uniqueById(results) // 去除重复项（基于 id）
}

export default {
  getIntersection,
  getParentIdsAndTypes,
  getNodeChildrens,
  getNodeByIdAndNodeType,
  getNodeParentNodeType,
  getNodeChildrensByParentIds,
  getNodeById,
  isInnerLastChildren,
  isOutsideLastChildren,
  updateNextChildrenParentId,
  findNode,
  getOnceMaxPutRuleNode,
}
