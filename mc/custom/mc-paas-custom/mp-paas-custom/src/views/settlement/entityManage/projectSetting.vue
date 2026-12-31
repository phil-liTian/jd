<template>
  <section>
    <!-- 输入框和按钮已移到父组件中，此组件只负责弹窗内容 -->
    <div class="d-inner">
      <div class="left-tab">
        <div class="tab-item" :class="{ active: active === 1 }" @click="selectActive(1)">
          <el-badge :value="groupNumber" :max="99" :hidden="groupNumber <= 0">
            <div class="p">集</div>
            <div class="p">团</div>
          </el-badge>
        </div>
        <!-- <div v-if="userType != 8" class="tab-item" :class="{ active: active === 2 }" @click="selectActive(2)">
          <el-badge :value="projectNumber" :max="99" :hidden="projectNumber <= 0">
            <div class="p">项</div>
            <div class="p">目</div>
          </el-badge>
        </div> -->
      </div>
      <div class="right-body">
        <section v-show="active === 1">
          <div class="flex-box">
            <div class="flex-item" style="width: 216px">
              <div class="h">集团选择</div>
              <div class="g-box">
                <el-input v-model="searchData" placeholder="请输入集团名称" :prefix-icon="Search" size="large"
                  style="width: 100%" class="inner-input" />
                <div class="g-list">
                  <div v-for="(item, index) in groupList" :key="index" class="g-i" :class="{
                    active: groupActive === index,
                    hidden: item.hidden,
                  }" @click="showGroupTree(item.code, index)">
                    <div class="s">
                      {{ item.name }}
                      <i v-if="!props.readonly && (item.indeterminate || item.checked)" class="inner-i">
                        <el-icon><Check /></el-icon>
                      </i>
                    </div>
                  </div>
                </div>
              </div>
            </div>
            <div class="flex-item r">
              <div class="h">{{ groupActiveName }}组织选择</div>
              <div class="g-box">
                <div class="g-list r-list">
                  <el-tree ref="groupTreeRef" class="group-tree" :data="groupTree" :props="groupPops" node-key="id"
                    :show-checkbox="!props.readonly" default-expand-all :filter-node-method="filterGroupNode"
                    @check-change="handleCheckChange" />
                </div>
              </div>
            </div>
          </div>
        </section>
        <!-- <section v-show="active === 2">
          <div class="flex-box">
            <div class="flex-item r">
              <div class="h">商场选择</div>
              <el-input v-model="searchProjectData" placeholder="请输入项目名称" :prefix-icon="Search" size="large"
                style="width: 622px" class="inner-input" />
              <div class="g-box">
                <div class="mall-i r-list" style="height: 490px">
                  <el-tree ref="projectTreeRef" class="projectTree" :data="projectTree" :props="projectPops"
                    node-key="id" :show-checkbox="!props.readonly" :default-expanded-keys="projectTreeValue"
                    :filter-node-method="filterProjectNode" @check-change="handleCheckChangeProject">
                    <template #default="{ node }">
                      <span class="custom-tree-node">
                        <span :title="node.label">{{ node.label }}</span>
                      </span>
                    </template>
                  </el-tree>
                </div>
              </div>
            </div>
          </div>
        </section> -->
      </div>
    </div>
  </section>
</template>

<script setup lang="ts">
import { ref, reactive, computed, onMounted, watch, nextTick } from 'vue'
import { ElMessage } from 'element-plus'
import { Check, Search } from '@element-plus/icons-vue'
import { getInnerGroupList, getInnerGroupProjectList, getOrgListByIds } from '@/api/settlement'

// Props定义
interface Props {
  orgIdList?: number[]
  mallIdList?: number[]
  readonly?: boolean
  userType?: string | number
  orgName?: string
  userId?: string | number
}

const props = withDefaults(defineProps<Props>(), {
  orgIdList: () => [],
  mallIdList: () => [],
  readonly: false,
  userType: '',
  orgName: '',
  userId: ''
})

// Emits定义
const emit = defineEmits<{
  saveOrgSelect: [result: { orgIds: number[], mallIds: number[], orgName: string, orgNodes: any | null }]
}>()

// Refs
const groupTreeRef = ref()
const projectTreeRef = ref()

// Reactive数据
const active = ref(1)
const searchData = ref('')
const searchProjectData = ref('')
const groupList = ref<any[]>([])
const groupTree = ref<any[]>([])
const groupActive = ref(0)
const groupActiveName = ref('')
const groupNumber = ref(0)
const groupSelectNodes = ref<any[]>([])
const projectTree = ref<any[]>([])
const projectTreeValue = ref<number[]>([])
const projectNumber = ref(0)
const organizeList = ref<string[]>([])
const organizeOptions = ref<any[]>([])
const organizeNames = ref('')

// 计算属性
const groupPops = reactive({
  children: 'children',
  label: 'name',
})

const projectPops = reactive({
  children: 'children',
  label: 'name',
})

// 方法
const renderTree = (arr: any[], checkedlist: number[]) => {
  if (!arr || !arr.length) return []
  const p = arr.find((f) => !f.parentId && f.orgType == 1)
  if (!p) return []
  const list: any[] = []
  list.push({
    ...p,
    ...{ children: null, checked: !!checkedlist.includes(p.id) },
  })
  const roundFunc = (arr1: any[]) => {
    arr1.forEach((f1) => {
      const _f = arr
        .filter((f2) => f2.parentId == f1.id)
        .map((m) => {
          const obj = m
          obj.children = null
          obj.checked = !!checkedlist.includes(obj.id)
          return obj
        })
      if (_f.length) {
        _f.push({
          id: 'hide',
          name: '',
          children: null,
          code: null,
          checked: false,
        })
      }
      f1.children = _f.length ? _f : null
      if (f1.children && f1.children.length) {
        roundFunc(f1.children)
      }
    })
  }
  roundFunc(list)
  return list
}

const getGroupIds = (groupList: any[]) => {
  const checkedList = groupList.filter((f) => f.checked || f.indeterminate)
  if (!checkedList.length) {
    return {
      ids: [],
      codes: [],
    }
  }
  const ids: number[] = []
  const codes: number[] = []
  const roundFunc = (arr: any[], type?: string) => {
    if (!arr || !arr.length) return
    arr.forEach((f: any) => {
      if (type === 'first') f = f.node && f.node.length ? f.node[0] : {}
      if (f.checked && f.id !== 'hide') {
        ids.push(f.id)
        if (f.orgType == 3) {
          codes.push(f.code)
        }
      }
      roundFunc(f.children)
    })
  }
  roundFunc(checkedList, 'first')
  return {
    ids: ids,
    codes: codes,
  }
}

const findFirstNodes = (groups: any[]) => {
  if (!groups || !groups.length) return []
  const groupids = groups.map((m) => m.id)
  const groupsRootNode = groups.filter((f) => !groupids.includes(f.parentId))
  const groupNode = [...new Set(groupsRootNode.map((m) => m.groupId))]
  const list: any[] = []
  groupNode.forEach((f) => {
    const arr = groupsRootNode.filter((_f) => {
      if (_f.groupId != f) return false
      const hasType1 = groupsRootNode.find((fd) => fd.groupId == f && fd.type == 1)
      if (!_f.parentId && hasType1 && _f.type != 1) {
        return false
      }
      return true
    })
    const rootIds = arr.map((m) => m.id)
    const obj = {
      id: `group-${f}`,
      name: arr.map((m) => m.name).join(';'),
      groupId: f,
      children: groups.filter((g) => g.groupId == f),
    }
    list.push(obj)
  })
  return list
}

const getChildIds = (arr: any[]) => {
  if (!arr || !arr.length) return []
  let list: number[] = []
  arr.forEach((f) => {
    if (f.children && f.children.length) {
      list = list.concat(f.children.map((m) => m.id))
    }
  })
  return list
}

const closeDialog = () => {
  // 不再发送空数据，避免触发saveOrgSelect
  // 父组件会在confirmProjectDialog中关闭弹窗
}

// 构建组织节点层级结构的方法
const buildOrgNodes = (orgIds: number[]): any => {
  if (!orgIds.length) return null
  
  // 从所有groupList中收集所有的节点数据
  const allNodes: any[] = []
  groupList.value.forEach((group: any) => {
    if (group.node && group.node.length) {
      // 递归收集所有节点
      const collectNodes = (nodes: any[]) => {
        nodes.forEach((node: any) => {
          if (node.id !== 'hide') {
            allNodes.push(node)
            if (node.children && node.children.length) {
              collectNodes(node.children)
            }
          }
        })
      }
      collectNodes(group.node)
    }
  })
  
  if (!allNodes.length) return null
  
  // 创建节点映射
  const nodeMap = new Map<number, any>()
  allNodes.forEach((node: any) => {
    nodeMap.set(node.id, node)
  })
  
  // 找到所有选中的节点
  const selectedNodes = allNodes.filter((node: any) => orgIds.includes(node.id))
  if (!selectedNodes.length) return null
  
  // 获取所有相关的父节点ID
  const parentIds = new Set<number>()
  selectedNodes.forEach((node: any) => {
    let currentParentId = node.parentId
    while (currentParentId !== null && currentParentId !== undefined) {
      parentIds.add(currentParentId)
      const parentNode = nodeMap.get(currentParentId)
      if (parentNode) {
        currentParentId = parentNode.parentId
      } else {
        break
      }
    }
  })
  
  // 获取所有需要的节点（选中的节点 + 所有父节点）
  const allNeededIds = new Set([...orgIds, ...parentIds])
  const allNeededNodes = allNodes.filter((node: any) => allNeededIds.has(node.id))
  
  // 构建树形结构
  const buildTree = (parentId: number | null): any[] => {
    const children = allNeededNodes.filter((node: any) => node.parentId === parentId)
    
    return children.map((node: any) => {
      const nodeWithChildren: any = {
        id: node.id,
        code: node.code,
        parentId: node.parentId,
        name: node.name,
        leaf: node.leaf,
        orgType: node.orgType,
        children: []
      }
      
      // 递归构建子节点
      const childNodes = buildTree(node.id)
      if (childNodes.length > 0) {
        nodeWithChildren.children = childNodes
      }
      
      return nodeWithChildren
    })
  }
  
  // 从根节点开始构建树（parentId为null的节点）
  const orgNodes = buildTree(null)
  
  // 返回根节点对象（如果存在）
  if (orgNodes && orgNodes.length > 0) {
    return orgNodes[0] // 直接返回第一个根节点对象
  }
  
  return null
}

const submitHandle = async () => {
  if (props.readonly) {
    return
  }
  
  const orgIds = getGroupIds(groupList.value).ids
  const codes = getGroupIds(groupList.value).codes
  
  let mallIds: number[] = []
  let mallOptions: any[] = []
  
  if (projectTreeRef.value) {
    mallIds = projectTreeRef.value
      .getCheckedNodes()
      .filter((f: any) => f.groupId != null)
      .map((m: any) => m.id)
    
    mallOptions = projectTreeRef.value
      .getCheckedNodes()
      .filter((f: any) => f.groupId != null)
      .map((m: any) => {
        return {
          name: m.name,
          id: `project-${m.id}`,
          value: m.id,
        }
      })
  }
  
  projectTreeValue.value = mallOptions.map((m) => m.value)
  const groups = await getCheckGroups(orgIds)
  const orgGroups = findFirstNodes(groups)
  organizeOptions.value = [...orgGroups, ...mallOptions]
  organizeList.value = organizeOptions.value.map((m) => m.id)
  const orgName = organizeOptions.value.map((m) => m.name).join(',')
  organizeNames.value = filterNames(orgName)
  
  // 构建orgNodes层级结构
  const orgNodes = buildOrgNodes(orgIds)
  
  // 只发送一次数据，避免重复触发
  if (orgIds.length > 0 || mallIds.length > 0 || orgName) {
    emit('saveOrgSelect', {
      orgIds: orgIds,
      mallIds: [...codes, ...mallIds],
      orgName: orgName,
      orgNodes: orgNodes
    })
  }
}

const selectActive = (value: number) => {
  active.value = value
}

const getGroupList = async () => {
  try {
    const res = await getInnerGroupList(props.userId)
    if (res && res.d && res.d.length) {
      const allGroupids = [...new Set(groupSelectNodes.value.map((m) => m.groupId))]
      groupList.value = res.d.map((m: any) => {
        const obj: any = m
        if (props.orgIdList.includes(m.id)) {
          obj.checked = true
          obj.indeterminate = false
          obj.showItem = true
        } else if (allGroupids.includes(m.code)) {
          obj.checked = false
          obj.indeterminate = true
          obj.showItem = true
        } else {
          obj.checked = false
          obj.indeterminate = false
          obj.showItem = false
        }
        obj.active = false
        obj.hidden = false
        obj.node = []
        obj.nodeKeys = []
        obj.nodeCheckedKeys = groupSelectNodes.value.filter((f) => f.groupId == m.code).map((_m: any) => _m.id)
        return obj
      })
      
      if (props.readonly) {
        groupList.value = groupList.value.filter((f) => f.showItem)
        if (!groupList.value.length) {
          selectActive(2)
        }
      }
      
      if (allGroupids.length) {
        allGroupids.forEach((f: any, i: number) => {
          const index = groupList.value.findIndex((_f: any) => _f.code === f)
          const show = i === 0
          showGroupTree(groupList.value[index].code, index, undefined, show)
        })
      } else {
        showGroupTree(groupList.value[0].code, 0)
      }
    }
  } catch (error) {
    console.error('获取集团列表失败:', error)
  }
}

const handleCheckChange = () => {
  if (!groupTreeRef.value) return
  
  const checkedKeys = groupTreeRef.value.getCheckedKeys()
  if (checkedKeys.includes('hide') && !checkedKeys.includes(groupList.value[groupActive.value].id)) {
    groupTreeRef.value.setCheckedKeys(checkedKeys.filter((f: string) => f !== 'hide'))
  }
  
  const halfCheckedKeys = groupTreeRef.value.getHalfCheckedKeys()
  const firstNodeKey = groupTree.value[0]?.id
  
  if (firstNodeKey) {
    if (checkedKeys.find((f: string) => f == firstNodeKey)) {
      groupList.value[groupActive.value].indeterminate = false
      groupList.value[groupActive.value].checked = true
    } else if (halfCheckedKeys.find((f: string) => f == firstNodeKey)) {
      groupList.value[groupActive.value].indeterminate = true
      groupList.value[groupActive.value].checked = false
    } else {
      groupList.value[groupActive.value].checked = false
      groupList.value[groupActive.value].indeterminate = false
    }
  }
  
  clearOtherGroup(groupActive.value)
  groupList.value[groupActive.value].nodeCheckedKeys = checkedKeys
  setSyncNodeKeys(checkedKeys)
  countGroupNumber()
}

const showGroupTree = async (code: number, index: number, isSetCheckedGroup?: boolean, show?: boolean) => {
  if (show !== undefined && !show) {
    try {
      const res = await getInnerGroupProjectList(code, props.userId)
      if (res && res.d && res.d.length) {
        groupList.value[index].node = renderTree(res.d, props.orgIdList)
        groupList.value[index].nodeKeys = res.d.map((m: any) => m.id)
      }
    } catch (error) {
      console.error('获取集团项目列表失败:', error)
    }
  } else {
    groupActive.value = index
    groupActiveName.value = groupList.value[index].name
    
    if (groupList.value[index].node && groupList.value[index].node.length) {
      groupTree.value = groupList.value[index].node
      if (isSetCheckedGroup !== undefined) {
        setCheckedGroupKeys(isSetCheckedGroup, groupList.value[index].nodeKeys)
      }
      
      if (groupList.value[index].nodeCheckedKeys.length) {
        groupTreeRef.value?.setCheckedKeys(groupList.value[index].nodeCheckedKeys)
      } else {
        groupTreeRef.value?.setCheckedKeys([])
      }
      
      nextTick(() => {
        groupTreeRef.value?.filter('')
      })
    } else {
      try {
        const res = await getInnerGroupProjectList(code, props.userId)
        if (res && res.d && res.d.length) {
          groupTree.value = renderTree(res.d, props.orgIdList)
          groupList.value[index].node = renderTree(res.d, props.orgIdList)
          groupList.value[index].nodeKeys = res.d.map((m: any) => m.id)
          
          if (isSetCheckedGroup !== undefined) {
            setCheckedGroupKeys(isSetCheckedGroup, groupList.value[index].nodeKeys)
          }
          
          if (groupList.value[index].nodeCheckedKeys.length) {
            groupTreeRef.value?.setCheckedKeys(groupList.value[index].nodeCheckedKeys)
          } else {
            groupTreeRef.value?.setCheckedKeys([])
          }
          
          countGroupNumber()
          nextTick(() => {
            groupTreeRef.value?.filter('')
          })
        }
      } catch (error) {
        console.error('获取集团项目列表失败:', error)
      }
    }
  }
}

const setCheckedGroupKeys = (val: boolean, keys: number[]) => {
  if (!groupTreeRef.value) return
  
  if (val) {
    groupTreeRef.value.setCheckedKeys(keys)
    groupList.value[groupActive.value].nodeCheckedKeys = keys
    setSyncNodeKeys(keys)
  } else {
    groupTreeRef.value.setCheckedKeys([])
    groupList.value[groupActive.value].nodeCheckedKeys = []
    setSyncNodeKeys([])
  }
  countGroupNumber()
}

const clearOtherGroup = (index: number) => {
  if (props.userType !== 8) return
  groupList.value.forEach((f, i) => {
    if (i === index) return
    if (f.checked || f.indeterminate) {
      f.indeterminate = false
      f.checked = false
      f.nodeCheckedKeys = []
    }
  })
}

const countGroupNumber = () => {
  const checkedList = groupList.value.filter((f) => f.checked || f.indeterminate)
  groupNumber.value = checkedList.length
}

const setSyncNodeKeys = (keys: any[]) => {
  const roundFunc = (arr: any[]) => {
    if (!arr || !arr.length) return
    arr.forEach((f: any) => {
      if (keys.includes(f.id)) {
        f.checked = true
      } else {
        f.checked = false
      }
      roundFunc(f.children)
    })
  }
  roundFunc(groupList.value[groupActive.value].node)
}

const getProjectList = async () => {
  try {
    // 这里应该调用真实的API获取项目列表
    // 由于getSingleProjectList API不存在，我们使用空数组
    projectTree.value = []
    projectTreeRef.value?.setCheckedKeys(projectTreeValue.value)
    nextTick(() => {
      projectTreeRef.value?.filter('')
    })
  } catch (error) {
    console.error('获取项目列表失败:', error)
  }
}

const filterProjectNode = (value: string, data: any) => {
  if (!props.readonly) {
    if (!value) return true
    return data.name.indexOf(value) !== -1
  } else {
    if (!value) return projectTreeValue.value.includes(data.id)
    return projectTreeValue.value.includes(data.id) && data.name.indexOf(value) !== -1
  }
}

const handleCheckChangeProject = () => {
  if (!projectTreeRef.value) return
  
  const checkedNodes = projectTreeRef.value.getCheckedNodes()
  projectNumber.value = checkedNodes.filter((f: any) => f.groupId != null).length
}

const getProjectMessage = async (list: number[]) => {
  if (!list || !list.length) return []
  
  try {
    // 这里应该调用真实的API获取项目信息
    // 由于getSingleProjectList和getProjectByIds API不存在，返回空数组
    // 在实际项目中，这里应该调用真实的API
    return []
  } catch (error) {
    console.error('获取项目信息失败:', error)
    return []
  }
}

const getOrgnazeList = async () => {
  try {
    const groups = await getCheckGroups(props.orgIdList)
    const orgGroups = findFirstNodes(groups)
    groupNumber.value = orgGroups.length
    
    const projects = await getProjectMessage(props.mallIdList)
    projectNumber.value = projects.length
    projectTreeValue.value = projects.map((m: any) => m.value)
    
    organizeOptions.value = [...orgGroups, ...projects]
    organizeList.value = organizeOptions.value.map((m) => m.id)
    const orgName = organizeOptions.value.map((m) => m.name).join(',')
    organizeNames.value = filterNames(orgName)
  } catch (error) {
    console.error('获取组织架构列表失败:', error)
  }
}

const getCheckGroups = async (ids: number[]) => {
  if (!ids || !ids.length) {
    groupSelectNodes.value = []
    return []
  }
  
  try {
    const res = await getOrgListByIds(ids)
    if (res && res.d && res.d.length) {
      groupSelectNodes.value = res.d
      return res.d
    }
    groupSelectNodes.value = []
    return []
  } catch (error) {
    console.error('获取选中组失败:', error)
    groupSelectNodes.value = []
    return []
  }
}

const filterGroupNode = (value: string, data: any) => {
  if (!props.readonly) return data.id !== 'hide' && !data.disabled
  return data.checked && data.id !== 'hide' && !data.disabled
}

const filterNames = (val: string) => {
  if (!val) return ''
  if (val.length > 16) {
    return val.slice(0, 16) + '...'
  } else {
    return val
  }
}

// Watches
watch(searchData, (val) => {
  groupList.value.forEach((f) => {
    if (f.name.indexOf(val) > -1) {
      f.hidden = false
    } else {
      f.hidden = true
    }
  })
})

watch(searchProjectData, (val) => {
  projectTreeRef.value?.filter(val)
})

// Lifecycle
onMounted(() => {
  if (!props.readonly) {
    // 延迟加载数据，确保props已经正确传递
    nextTick(() => {
      getOrgnazeList()
      getGroupList()
    })
  }
})

// 暴露方法给父组件
defineExpose({
  submitHandle,
  closeDialog
})
</script>

<style lang="scss" scoped>
.proj-set {
  :deep(.el-dialog__body) {
    padding: 0;
  }

  :deep(.el-dialog__footer) {
    border-top: 1px solid #eee;
  }
}

.d-inner {

  &::before,
  &::after {
    display: table;
    clear: both;
    content: '';
  }

  .left-tab {
    display: flex;
    border-bottom: 1px solid #e9ecef;
    padding: 20px 20px 15px;
  }

  .tab-item {
    padding: 0px 25px;
    text-align: center;
    cursor: pointer;

    &.active {
      color: #409eff;
    }

    .p {
      display: inline-block;
      line-height: 28px;
      font-size: 18px;
    }
  }

  .right-body {
    padding: 15px 5px;
    height: 100%;
    overflow-y: scroll;
  }
}

.flex-box {
  display: flex;
  padding-bottom: 20px;

  .flex-item {
    margin-left: 20px;
    display: flex;
    flex-direction: column;

    .h {
      line-height: 48px;
      font-size: 16px;
    }
  }

  .r {
    width: 100%;
    margin-right: 20px;
    overflow: hidden;
  }

  .inner-input {
    :deep(.el-input__inner) {
      border-color: #dcdfe6 !important;
    }
  }
}

.g-box {
  position: relative;

  .g-list {
    padding: 10px;
    border: 1px solid #dcdfe6;
    border-bottom-left-radius: 4px;
    border-bottom-right-radius: 4px;
    margin-top: -2px;
    height: 500px;
    overflow-y: scroll;
  }

  .g-i {
    width: 100%;
    overflow: hidden;
    cursor: pointer;
    margin-bottom: 12px;

    &.active {
      .s {
        color: #409eff;
      }
    }

    &.hidden {
      display: none;
    }

    .s {
      line-height: 28px;
      position: relative;
      padding-right: 20px;
    }

    .inner-i {
      position: absolute;
      right: 0px;
      top: 7px;
      color: #409eff;
      font-weight: bold;
    }

    label {
      float: left;
      line-height: 28px;
    }
  }

  .r-list {
    margin-top: 0px;
    height: 538px;
    overflow-y: scroll;
  }
}

.projectTree {
  :deep(.el-tree-node__children .el-tree-node) {
    display: block;
    width: 33%;
    float: left;
  }

  :deep(.el-tree-node__children) {
    line-height: normal;
  }

  :deep(.el-tree-node__children .el-tree-node__content) {
    padding-right: 28px;
    height: 32px;
    line-height: 32px;
  }

  :deep(.el-tree-node) {
    white-space: pre-wrap;
  }

  :deep(.custom-tree-node) {
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
  }
}
</style>