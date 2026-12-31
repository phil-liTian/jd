<template>
  <section>
    <!-- <el-tooltip class="item" effect="dark" :content="selectNames" placement="top"> -->
    <el-input v-if="!readonly" ref="selectref" v-model="organizeNames" clearable placeholder="请选择" @clear="removeAll" />
    <!-- </el-tooltip> -->

    <!-- <el-button v-else type="text" @click="showDialog">

    </el-button> -->
    <div class="g-box">
      <div class="g-list">
        <el-tree ref="groupTree" class="group-tree" :data="groupTree" :props="groupPops" node-key="id"
          :show-checkbox="!readonly" default-expand-all :filter-node-method="filterGroupNode"
          @check-change="handleCheckChange" />
      </div>
    </div>
  </section>
</template>

<script>
import { getInnerGroupList, getInnerGroupProjectList, getSingleProjectList, getOrgListByIds, getProjectByIds } from '@/api/organization/organization'
import { Loading } from 'element-ui'
function renderTree (arr, checkedlist) {
  if (!arr || !arr.length) return
  const p = arr.find((f) => !f.parentId && f.orgType == 1)
  if (!p) return
  const list = []
  list.push({
    ...p,
    ...{ children: null, checked: !!checkedlist.includes(p.id) },
  })
  const roundFunc = (arr1) => {
    arr1.forEach((f1) => {
      const _f = arr
        .filter((f2) => f2.parentId == f1.id)
        .map((m) => {
          const obj = m
          m.names = m.orgType != 1 ? `${f1.name}/${m.name}` : m.name
          obj.children = null
          obj.checked = !!checkedlist.includes(obj.id)
          return obj
        })
      if (_f.length) {
        _f.push({
          id: 'hide',
          name: '',
          names: '',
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
  // list[0].children.push({
  //   id: 'hide',
  //   name: '',
  //   children: null,
  //   code: null,
  //   checked: false
  // })

  return list
}
function getGroupIds (groupList) {
  const checkedList = groupList.filter((f) => f.checked || f.indeterminate)
  if (!checkedList.length) {
    return {
      ids: [],
      codes: [],
    }
  }
  const ids = []
  const codes = []
  const roundFunc = (arr, type) => {
    if (!arr || !arr.length) return
    arr.forEach((f) => {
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

function findFirstNodes (groups) {
  if (!groups || !groups.length) return []
  const groupids = groups.map((m) => m.id) // 集团所有选中项id
  const groupsRootNode = groups.filter((f) => !groupids.includes(f.parentId)) // 根节点
  const groupNode = [...new Set(groupsRootNode.map((m) => m.groupId))] // 根节点id
  const list = []
  groupNode.forEach((f) => {
    const arr = groupsRootNode.filter((_f) => {
      // _f.groupId == f && ( !_f.parentId && _f.type != 1 ? false : true )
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
function restItemsByIds (ids, arr) { }
function getChildIds (arr) {
  if (!arr || !arr.length) return
  let list = []
  arr.forEach((f) => {
    if (f.children && f.children.length) {
      list = list.concat(f.children.map((m) => m.id))
    }
  })
  return list
}
export default {
  name: 'ProjectTree',
  props: {
    orgIdList: {
      // 集团下所有id(所有节点)
      type: Array,
      default: [],
    },
    mallIdList: {
      // 所有项目(包括集团下项目)id
      type: Array,
      default: [],
    },
    readonly: {
      type: Boolean,
      default: false,
    },
    userType: {
      type: [String, Number],
      default: '',
    },
    orgName: {
      type: String,
      default: '',
    },
    userId: {
      type: [String, Number],
      default: '',
    },
  },
  data () {
    return {
      visible: false,
      organizeList: [],
      organizeOptions: [],
      organizeNames: '',
      active: 1,
      searchData: '',
      groupList: [],
      groupTree: [],
      groupPops: {
        children: 'children',
        label: 'name',
      },
      groupActive: 0,
      groupActiveName: '',
      groupNumber: 0,
      groupSelectNodes: [],
      searchProjectData: '',
      projectTree: [],
      projectPops: {
        children: 'children',
        label: 'name',
      },
      projectNumber: 0,
      projectTreeValue: [],
      selectNames: '',
    }
  },
  watch: {
    searchData (val) {
      this.groupList.forEach((f) => {
        if (f.name.indexOf(val) > -1) {
          f.hidden = false
        } else {
          f.hidden = true
        }
      })
    },
    searchProjectData (val) {
      this.$refs.projectTree.filter(val)
    },
  },
  async created () {
    // console.log('调用created')
    //
    // if (!this.readonly) {
    //   await this.getOrgnazeList()
    // }
    // this.showDialog()
  },

  methods: {
    async initComHandler () {
      if (!this.readonly) {
        await this.getOrgnazeList()
      }
      this.showDialog()
    },
    closeDialog () {
      this.visible = false
      // this.groupTree = []
      // this.groupList = []
    },
    async showDialog () {
      !this.readonly && this.$refs.selectref?.blur()
      this.visible = true
      this.readonly && (await this.getOrgnazeList())

      this.getGroupList()
      // this.getProjectList()
    },
    emitMallIdList () {
      const codes = getGroupIds(this.groupList).codes
      this.$emit('update-mallIdList', {
        mallIds: [...codes],
      })
    },
    async submitHandle () {
      if (this.readonly) {
        this.closeDialog()
        return
      }
      const orgIds = getGroupIds(this.groupList).ids
      const codes = getGroupIds(this.groupList).codes
      // const mallIds = this.$refs.projectTree
      //   .getCheckedNodes()
      //   .filter((f) => f.groupId != null)
      //   .map((m) => m.id)
      // const mallOptions = this.$refs.projectTree
      //   .getCheckedNodes()
      //   .filter((f) => f.groupId != null)
      //   .map((m) => {
      //     return {
      //       name: m.name,
      //       id: `project-${m.id}`,
      //       value: m.id,
      //     }
      //   })
      // this.projectTreeValue = mallOptions.map((m) => m.value)
      let loadingInstance = Loading.service({
        lock: true,
        text: 'Loading',
        spinner: 'el-icon-loading',
        background: 'rgba(0, 0, 0, 0.7)',
      })
      const groups = await this.getCheckGroups(orgIds) // 获取所有选中节点的信息
      const orgGroups = findFirstNodes(groups) // 筛选所选集团项目根节点(汇总到集团)
      this.organizeOptions = [...orgGroups] // ...mallOptions
      this.organizeList = this.organizeOptions.map((m) => m.id)
      // this.selectNamesHanlder(this.organizeOptions)
      // console.log(this.organizeOptions, 'organizeOptions')
      const orgName = this.organizeOptions.map((m) => m.name).join(',')
      this.selectNames = orgName
      this.organizeNames = this.filterNames(orgName)
      this.$emit('saveOrgSelect', {
        orgIds: orgIds,
        mallIds: [...codes], //...mallIds
        orgName: orgName,
        organizeNames: this.organizeNames,
      })
      this.$nextTick(() => {
        // 以服务的方式调用的 Loading 需要异步关闭
        loadingInstance.close()
      })

      this.closeDialog()
    },
    removeAll () {
      this.organizeList = []
      this.organizeOptions = []
      this.$emit('saveOrgSelect', {
        orgIds: [],
        mallIds: [],
        orgName: '',
      })
      this.$nextTick(() => {
        this.getOrgnazeList()
      })
    },
    removeTags (val) {
      // this.organizeOptions.splice(this.organizeOptions.findIndex(f => f.id == val), 1)
      // 剩余集团id
      const restGroupIds = this.organizeList.filter((f) => f.match('group-')).map((m) => Number(m.split('group-')[1]))
      let orgIds = []
      let mallIds = this.mallIdList
      this.organizeOptions
        .filter((f) => restGroupIds.includes(f.groupId))
        .forEach((f) => {
          orgIds = orgIds.concat(f.children.map((m) => m.id))
        })
      if (val.match('group-')) {
        // 所有被删的code
        const deleteGroup = this.organizeOptions.find((f) => f.id == val)
        if (!deleteGroup) return
        const _codes = deleteGroup.children.map((m) => m.code)
        mallIds = mallIds.filter((f) => !_codes.includes(f))
      }
      if (val.match('project-')) {
        const _mallid = Number(val.split('project-')[1])
        if (!_mallid) return
        mallIds = mallIds.filter((f) => f != _mallid)
      }
      this.organizeOptions.splice(
        this.organizeOptions.findIndex((f) => f.id == val),
        1
      )
      const orgName = this.organizeOptions.map((m) => m.name).join(';')
      this.$emit('saveOrgSelect', {
        orgIds: orgIds,
        mallIds: mallIds,
        orgName: orgName,
      })
      this.$nextTick(() => {
        this.getOrgnazeList()
      })
    },
    selectActive (value) {
      this.active = value
    },
    async getGroupList () {
      getInnerGroupList(this.userId)
        .then((res) => {
          if (res && res.d && res.d.length) {
            const groupSelectNodes = this.groupSelectNodes
            const orgIdList = this.orgIdList
            const allGroupids = [...new Set(groupSelectNodes.map((m) => m.groupId))] // 有被选中节点的集团id
            this.groupList = res.d.map((m) => {
              const obj = m
              if (orgIdList.includes(m.id)) {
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
              obj.node = [] // 集团所有节点
              obj.nodeKeys = [] // 集团所有项目id
              obj.nodeCheckedKeys = groupSelectNodes.filter((f) => f.groupId == m.code).map((_m) => _m.id) // 集团被选中项目id
              return obj
            })
            // 查看模式下过滤集团列表
            if (this.readonly) {
              this.groupList = this.groupList.filter((f) => f.showItem)
              if (!this.groupList.length) {
                this.selectActive(2)
              }
            }
            // 首次渲染选中grouplist(没有默认选中第一个)
            if (allGroupids.length) {
              allGroupids.forEach((f, i) => {
                const index = this.groupList.findIndex((_f) => _f.code === f)
                const show = i === 0
                this.showGroupTree(this.groupList[index].code, index, undefined, show)
              })
            } else {
              this.showGroupTree(this.groupList[0].code, 0)
            }
          }
        })
        .catch((err) => { })
    },
    handleCheckChange () {
      // 设置左侧集团选中状态
      const checkedKeys = this.$refs.groupTree.getCheckedKeys()
      if (checkedKeys.includes('hide') && !checkedKeys.includes(this.groupList[this.groupActive].id)) {
        this.$refs.groupTree.setCheckedKeys(checkedKeys.filter((f) => f !== 'hide'))
      }
      const halfCheckedKeys = this.$refs.groupTree.getHalfCheckedKeys()
      const firstNodeKey = this.groupTree[0].id
      if (checkedKeys.find((f) => f == firstNodeKey)) {
        // 全选
        this.groupList[this.groupActive].indeterminate = false
        this.groupList[this.groupActive].checked = true
      } else if (halfCheckedKeys.find((f) => f == firstNodeKey)) {
        // 半选
        this.groupList[this.groupActive].indeterminate = true
        this.groupList[this.groupActive].checked = false
      } else {
        // 未选
        this.groupList[this.groupActive].checked = false
        this.groupList[this.groupActive].indeterminate = false
      }
      this.clearOtherGroup(this.groupActive)
      // 记录选中项
      this.groupList[this.groupActive].nodeCheckedKeys = checkedKeys
      this.setSyncNodeKeys(checkedKeys)
      this.countGroupNumber()
      // this.submitHandle()

      // 同步选择的项目id
      this.emitMallIdList()
    },
    showGroupTree (code, index, isSetCheckedGroup, show) {
      if (show !== undefined && !show) {
        getInnerGroupProjectList(code, this.userId)
          .then((res) => {
            if (res && res.d && res.d.length) {
              //如果选中的是区域账号则只加载区域的项目

              res.d = this.filterData(res)
              this.groupList[index].node = renderTree(res.d, this.orgIdList)

              this.groupList[index].nodeKeys = res.d.map((m) => m.id)
            }
          })
          .catch()
      } else {
        this.groupActive = index
        this.groupActiveName = this.groupList[index].name
        if (this.groupList[index].node.length) {
          this.groupTree = this.groupList[index].node
          if (isSetCheckedGroup !== undefined) {
            this.setCheckedGroupKeys(isSetCheckedGroup, this.groupList[index].nodeKeys)
          }
          if (this.groupList[index].nodeCheckedKeys.length) {
            this.$refs.groupTree.setCheckedKeys(this.groupList[index].nodeCheckedKeys)
          } else {
            this.$refs.groupTree.setCheckedKeys([])
          }
          this.$nextTick(() => {
            this.$refs.groupTree.filter('')
          })
        } else {
          getInnerGroupProjectList(code, this.userId)
            .then((res) => {
              if (res && res.d && res.d.length) {
                //如果选中的是区域账号则只加载区域的项目

                res.d = this.filterData(res)

                this.groupTree = renderTree(res.d, this.orgIdList)

                this.groupList[index].node = renderTree(res.d, this.orgIdList)
                this.groupList[index].nodeKeys = res.d.map((m) => m.id)
                if (isSetCheckedGroup !== undefined) {
                  this.setCheckedGroupKeys(isSetCheckedGroup, this.groupList[index].nodeKeys)
                }

                if (this.groupList[index].nodeCheckedKeys.length) {
                  this.$refs.groupTree.setCheckedKeys(this.groupList[index].nodeCheckedKeys)
                } else {
                  // this.groupList
                  this.$refs.groupTree.setCheckedKeys([])
                }
                this.countGroupNumber()
                this.$nextTick(() => {
                  this.$refs.groupTree.filter('')
                })
              }
            })
            .catch()
        }
      }
    },
    filterData (res) {
      let region = []

      if (this.userType == 8) {
        //创建区域账号
        const userOrgIdList = this.$store.getters.userInfo.OrgIDList
        const usermallIdlist = this.$store.getters.userInfo.MallIDList
        let parRegion = res.d.filter((f) => f.orgType == 1) || []
        if (userOrgIdList?.length) {
          region = res.d.filter((f) => userOrgIdList?.includes(f.id)) || []
        }
        if (usermallIdlist?.length) {
          region = [...region, ...(res.d.filter((f) => usermallIdlist?.includes(f.code)) || [])]
        }
        region = [...region, ...parRegion]
      } else {
        region = res.d
      }
      return region
    },
    setCheckedGroup (val, index, code) {
      // 点击check左侧集团
      this.clearOtherGroup(index)
      this.groupList[index].indeterminate = false
      if (this.groupActive === index) {
        // 点击当前集团
        this.setCheckedGroupKeys(val, this.groupList[index].nodeKeys)
      } else {
        // 点击其他集团
        this.showGroupTree(code, index, val)
      }
    },
    // 集团账号点击选中集团清空其他选中集团
    clearOtherGroup (index) {
      if (this.userType !== 6) return
      this.groupList.forEach((f, i) => {
        if (i === index) return
        if (f.checked || f.indeterminate) {
          f.indeterminate = false
          f.checked = false
          f.nodeCheckedKeys = []
        }
      })
    },
    setCheckedGroupKeys (val, keys) {
      if (val) {
        this.$refs.groupTree.setCheckedKeys(keys)
        this.groupList[this.groupActive].nodeCheckedKeys = keys
        this.setSyncNodeKeys(keys)
      } else {
        this.$refs.groupTree.setCheckedKeys([])
        this.groupList[this.groupActive].nodeCheckedKeys = []
        this.setSyncNodeKeys([])
      }
      this.countGroupNumber()
    },
    countGroupNumber () {
      const checkedList = this.groupList.filter((f) => f.checked || f.indeterminate)
      this.groupNumber = checkedList.length
    },
    setSyncNodeKeys (keys) {
      const roundFunc = (arr) => {
        if (!arr || !arr.length) return
        arr.forEach((f) => {
          if (keys.includes(f.id)) {
            f.checked = true
          } else {
            f.checked = false
          }
          roundFunc(f.children)
        })
      }
      roundFunc(this.groupList[this.groupActive].node)
    },
    getProjectList () {
      getSingleProjectList(this.userId)
        .then((res) => {
          if (res && res.d && res.d.length) {
            this.projectTree = res.d
            this.$refs.projectTree.setCheckedKeys(this.projectTreeValue)
            this.$nextTick(() => {
              this.$refs.projectTree.filter('')
            })
          }
        })
        .catch()
    },
    filterProjectNode (value, data) {
      if (!this.readonly) {
        if (!value) return true
        return data.name.indexOf(value) !== -1
      } else {
        if (!value) return this.projectTreeValue.includes(data.id)
        return this.projectTreeValue.includes(data.id) && data.name.indexOf(value) !== -1
      }
    },

    async getProjectMessage (list) {
      if (!list || !list.length) return []
      const res = await getSingleProjectList(this.userId)

      if (res && res.d && res.d.length) {
        const pList = getChildIds(res.d)
        const _list = list.filter((f) => pList.includes(f))
        const result = await getProjectByIds(_list)

        if (result && result.d && result.d.length) {
          return result.d.map((m) => {
            return {
              id: `project-${m.id}`,
              name: m.name,
              value: m.id,
            }
          })
        }
        return []
      }
      return []
    },
    async getOrgnazeList () {
      // 获取集团
      const groups = await this.getCheckGroups(this.orgIdList) // 获取所有选中节点的信息
      const orgGroups = findFirstNodes(groups) // 筛选所选集团项目根节点(汇总到集团)
      this.groupNumber = orgGroups.length
      // 获取单项目
      const projects = await this.getProjectMessage(this.mallIdList)
      this.projectNumber = projects.length
      this.projectTreeValue = projects.map((m) => m.value)
      // console.log(projects)
      this.organizeOptions = [...orgGroups, ...projects]
      this.organizeList = this.organizeOptions.map((m) => m.id)
      const orgName = this.organizeOptions.map((m) => m.name).join(',')
      this.organizeNames = this.filterNames(orgName)
    },
    async getCheckGroups (ids) {
      if (!ids || !ids.length) {
        this.groupSelectNodes = []
        return []
      }
      const res = await getOrgListByIds(ids)
      if (res && res.d && res.d.length) {
        this.groupSelectNodes = res.d
        return res.d
      }
      this.groupSelectNodes = []
      return []
    },
    filterGroupNode (value, data) {
      if (!this.readonly) return data.id !== 'hide' && !data.disabled
      return data.checked && data.id !== 'hide' && !data.disabled
    },
    filterNames (val) {
      // if (!val) return ''
      // if (val.length > 100) {
      //   return val.slice(0, 190) + '...'
      // } else {
      //   return val
      // }
      return val
    },
    //处理选中的区域集团展示规则(选择了集团则只展示集团，选择了区域则展示集团/区域，选择了部分区域的项目则展示集团/区域/(项目，项目 1)，)
    selectNamesHanlder (orgOptions) {
      if (orgOptions.length == 0) {
        return ''
      }
      const nowRegion = this.groupList[this.groupActive]
      let nodesChildren = nowRegion?.node
      orgOptions.forEach((item1) => {
        let findItem = {}
        nodesChildren[0].children?.find((item) => {
          const chilitem = item?.children?.find((f) => f.name === item1.name)
          if (chilitem) {
            findItem = chilitem
          }
        })
        if (findItem) {
          item1.names = findItem.names
        } else {
          item1.names = item1.name
        }
      })

      // this.groupList[this.groupActive]
    },
  },
}
</script>

<style lang="scss" scoped>
.proj-set {
  ::v-deep .el-dialog__body {
    padding: 0;
  }

  ::v-deep .el-dialog__footer {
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
    ::v-deep .el-input__inner {
      border-color: #dcdfe6 !important;
    }
  }
}

.g-box {
  position: relative;

  .g-list {
    padding: 10px;
    border: 1px solid #dcdfe6;
    border-top: 0;
    border-bottom-left-radius: 4px;
    border-bottom-right-radius: 4px;
    margin-top: -2px;
    height: 200px;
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
  ::v-deep .el-tree-node__children .el-tree-node {
    display: block;
    width: 33%;
    float: left;
  }

  ::v-deep .el-tree-node__children {
    line-height: normal;
  }

  ::v-deep .el-tree-node__children .el-tree-node__content {
    padding-right: 28px;
    height: 32px;
    line-height: 32px;
  }

  ::v-deep .el-tree-node {
    white-space: pre-wrap;
  }

  ::v-deep .custom-tree-node {
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
  }
}

.select-ref {
  ::v-deep .el-select__tags-text {
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
    max-width: 280px;
    display: inline-block;
  }

  ::v-deep .el-tag__close.el-icon-close {
    top: -6px;
  }
}
</style>
