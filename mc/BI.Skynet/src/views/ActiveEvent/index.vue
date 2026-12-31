<template>
  <div class="pageitem" v-loading="loading">
    <div class="page-top dis_flex">
      <h2>活跃事件管理</h2>
      <div class="page-top-r">
        <el-input v-model.trim="keyword" autofocus clearable placeholder="请输入关键字" @input="searchEvt" />
      </div>
    </div>
    <div class="page-main">
      <div class="page-search dis_flex" v-if="$commJS._point('active_manage')">
        <el-button @click="add('')">+新建活跃事件</el-button>
        <el-button class="commonbtn" link @click="add('common')"> 通用活跃事件 </el-button>
      </div>
      <div class="page-content">
        <el-table :data="showList" :max-height="maxHeight" border style="width: 100%">
          <el-table-column prop="projectID" label="项目ID" width="180" />
          <el-table-column prop="projectName" label="项目名称" min-width="180" />
          <el-table-column label="活跃事件定义" min-width="180">
            <template #default="scope">
              <ul class="eventList">
                <li v-for="(event, evtidx) in scope.row.definitionList" v-show="evtidx < 10" :key="event.id">
                  {{ event.name }}
                </li>
                <el-popover popper-class="eventmorepopover" placement="bottom-start" :width="600" trigger="click">
                  <template #reference>
                    <el-button v-if="scope.row.definitionList.length > 10" link>更多</el-button>
                  </template>
                  <ul class="popeventList">
                    <li v-for="event in scope.row.definitionList" :key="event.id">{{ event.name }}</li>
                  </ul>
                </el-popover>
              </ul>
            </template>
          </el-table-column>
          <el-table-column prop="remark" label="备注" min-width="180" />
          <el-table-column v-if="$commJS._point('active_manage')" fixed="right" label="操作" width="100">
            <template #default="scope">
              <el-icon>
                <EditPen @click="edit(scope.row)" />
              </el-icon>
              <el-icon>
                <CopyDocument @click="copy(scope.row)" />
              </el-icon>
              <el-icon class="icon_i" @click="del(scope.row)">
                <Delete />
              </el-icon>
            </template>
          </el-table-column>
        </el-table>
        <el-pagination
          @size-change="handleSizeChange"
          @current-change="handleCurrentChange"
          :current-page="paging.index + 1"
          :page-sizes="[10, 20, 30, 40]"
          :page-size="paging.size"
          layout="total, sizes, prev, pager, next, "
          :total="paging.availCnt">
        </el-pagination>
      </div>
    </div>

    <!-- 新建/编辑 活跃事件 -->
    <addEditDrawer v-if="addDrawer" :addDrawer="addDrawer" :isCommon="isCommon" :propInfo="editrow" @cancelDrawer="cancelDrawer" @submitDrawer="submitDrawer" />

    <el-drawer title="事件分区编辑" v-model="drawer" direction="rtl" :destroy-on-close="true" size="600px">
      <div class="drawer-main"></div>
      <div class="footbtns">
        <el-button class="cancel" @click="cancel">取 消</el-button>
        <el-button type="primary" @click="submit">保 存</el-button>
      </div>
    </el-drawer>

    <!-- 复制活跃事件 -->
    <el-dialog class="copydialog" v-model="copyVisible" title="复制到其它项目" @close="closeDialog">
      <copy-active :ref="setcopyref" :activeIds="activeIds" v-if="copyVisible" />
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="copyVisible = false">取 消</el-button>
          <el-button type="primary" @click="saveCopy"> 保 存 </el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive, computed, watch } from 'vue'
import { useStore } from 'vuex'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import addEditDrawer from './addEditDrawer.vue'
import copyActive from './copyActive.vue'

import { getProjects } from '@/api/eventfield'
import {
  getActiveeventMetadata,
  getActiveeventOperator,
  getActiveeventEnum,
  getActiveeventList,
  deleteActiveevent,
  getActiveeventDetail,
  postActiveeventCopy,
  getActiveeventProjectIDs,
} from '@/api/activeevent'

const store = useStore()

let maxHeight = ref(0)
let getMaxHeight = () => {
  let height = document.documentElement.clientHeight
  maxHeight.value = height - 280
}

// 初始
let loading = ref(true)
// 元数据
let activeMeta = ref([])
activeMeta.value = store.state.activeeventMetadata
let activeOperator = store.state.activeOperator
let projectList = store.state.projectList
let activeEnums = store.state.activeEnums
let allEvents = ref([])

// 头部字段
let keyword = ref('')
const searchEvt = _.debounce(
  () => {
    getList()
  },
  500,
  {
    trailing: true,
  }
)
let isCommon = ref('')
const add = (item?: string) => {
  isCommon.value = item || ''
  if (item) {
    getActiveeventDetail({ projectID: -1 }).then((v) => {
      editrow.value = v
      addDrawer.value = true
    })
  } else {
    addDrawer.value = true
  }
}

// 表格字段
let paging: any = ref({})
let showList: any = ref([])
const getList = () => {
  const listParam = {
    keywords: keyword.value,
    paging: {
      index: paging.value.index || 0,
      size: paging.value.size || 10,
    },
  }
  getActiveeventList(listParam).then((v: any) => {
    handleList(v.list)
    paging.value = v.paging
  })
}
const handleList = (list: any) => {
  showList.value = list.map((x: any) => {
    const findProject = projects.value.find((p: any) => p.projectID === x.projectID)
    x.projectName = findProject.name
    const events = JSON.parse(x.definition).events
    x.definitionList = events
      .map((evt: any) => {
        const findevt: any = allEvents.value.find((aevt: any) => aevt.id === evt.id)
        if (!findevt) return null
        return {
          id: findevt.id,
          name: findevt.name,
        }
      })
      .filter((x: any) => x)
    return x
  })
}
const handleSizeChange = (item: number) => {
  paging.value.size = item
  getList()
}
const handleCurrentChange = (item: number) => {
  paging.value.index = item - 1
  getList()
}
const edit = (item: any) => {
  editrow.value = _.cloneDeep(item)
  addDrawer.value = true
}
const del = (item: any) => {
  ElMessageBox.confirm('删除该活跃事件可能会影响相应的卡片数据查询，是否继续', '提示', {
    type: 'warning',
  })
    .then(() => {
      deleteActiveevent({ projectID: item.projectID }).then(() => {
        getList()
      })
    })
    .catch(() => {})
}

// 复制项目
let copyrefs: any = ref({})
let copyInfo = ref()
let copyVisible = ref(false)

const setcopyref = (el) => {
  if (el) {
    copyrefs.value['copyref'] = el
  }
}
let activeIds = ref([])
const copy = async (item: any) => {
  copyInfo.value = item
  const getres = await getActiveeventProjectIDs()
  activeIds.value = getres || []
  copyVisible.value = true
}
const closeDialog = () => {
  copyVisible.value = false
  copyInfo.value = null
}
const saveCopy = () => {
  const destProjectIDs = copyrefs.value['copyref'].exportCopyProject()
  const param = {
    sourceProjectID: copyInfo.value.projectID,
    destProjectIDs: destProjectIDs,
  }
  postActiveeventCopy(param).then(() => {
    copyVisible.value = false
    copyInfo.value = null
    getList()
  })
}

// 抽屉字段
let addDrawer = ref(false)
let editrow = ref()
const cancelDrawer = () => {
  editrow.value = null
  addDrawer.value = false
}
const submitDrawer = () => {
  editrow.value = null
  addDrawer.value = false
  getList()
}

const initEvent = () => {
  activeMeta.value.forEach((x: any) => {
    allEvents.value = allEvents.value.concat(x.events)
  })
}
// 项目列表
let projects: any = ref([])
if (!activeMeta.value.length) {
  Promise.all([getActiveeventMetadata(), getActiveeventOperator(), getActiveeventEnum(), getProjects()]).then((values: any) => {
    activeMeta.value = values[0].eventGroups
    store.commit('setActiveeventMetadata', values[0].eventGroups)
    store.commit('setActiveOperator', values[1])
    store.commit('setActiveEnums', values[2])
    store.commit('setProjectList', values[3])
    projects.value = values[3]
    initEvent()
    getList()
    loading.value = false
  })
} else {
  projects.value = projectList
  initEvent()
  getList()
  loading.value = false
}

getMaxHeight()
window.onresize = function () {
  getMaxHeight()
}
</script>

<style scoped lang="scss">
.pageitem {
  .page-main {
    height: 100%;
    background: #fff;
    padding: 15px;
    padding-top: 65px;
    .page-search {
      justify-content: space-between;
      padding-top: 0;
      .commonbtn {
        border: none;
      }
    }
    .page-content {
      height: calc(100% - 140px);
      .eventList {
        li {
        }
      }
    }
  }
  .el-icon {
    margin: 0 5px;
    cursor: pointer;
    color: #5f99ff;
  }
  .drawer-main {
    .dtlist {
      .item {
        display: flex;
        align-items: center;
        :deep(.el-date-picker),
        :deep(.el-date-editor) {
          margin: 0 10px;
        }
      }
    }
    > .el-button {
      margin-left: 30px;
    }
  }
}
</style>
<style lang="scss">
.dt-popper {
  .dtlist {
    .item {
      line-height: 28px;
      span {
        margin-right: 20px;
      }
    }
  }
}
.eventmorepopover {
  .popeventList {
    display: flex;
    flex-wrap: wrap;
    max-height: 300px;
    overflow-y: scroll;
    li {
      flex-shrink: 0;
      width: 33.3%;
      margin: 5px 0;
    }
  }
}
.el-overlay-dialog {
  display: flex;
  align-items: center;
  justify-content: center;
}
.el-dialog.copydialog {
  margin: 0;
  .el-dialog__header {
    .el-dialog__title {
      font-size: 14px;
      color: #72767b;
    }
  }
  .el-dialog__body {
    padding: 10px 20px;
  }
}
</style>
