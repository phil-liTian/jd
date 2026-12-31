<template>
  <div class="leftTree">
    <div class="tree">
      <div class="tree-box">
        <el-scrollbar>
          <el-tree
            ref="treeref"
            v-if="leftMenu && leftMenu.length"
            :data="leftMenu"
            node-key="id"
            icon-class=""
            :props="{
              children: 'children',
              label: 'name',
            }"
            draggable
            :allow-drop="allowDrop"
            :allow-drag="allowDrag"
            :default-expanded-keys="expandedid"
            @node-drag-end="handleDragEnd"
            @node-click="nodeClickDebounce"
            @node-contextmenu="nodecontextmenu"
          >
            <template #default="{ node, data }">
              <span class="slottree" :class="{ notfolder: data.nodeType !== 'Folder', currentid: data.id == currentid && data.nodeType === 'Page' }">
                <el-icon><CaretRight v-if="data.nodeType === 'Folder'" /></el-icon>
                <span v-if="data.isOutsideUrl" @click="tourl(data, data.url)">{{ node.label }}</span>
                <span v-if="!data.isOutsideUrl">{{ node.label }}</span>
              </span>
            </template>
          </el-tree>
        </el-scrollbar>
      </div>
    </div>
    <!-- 右键操作 -->
    <rightClickOperation :key="rightInfo.editMenuTop" v-if="openeditMenu" :propsRightInfo="rightInfo" @edit="isShowDialog = true" />
    <!-- 新增 -->
    <div v-if="commonJs._point('BI报表_文件夹_新建') || commonJs._point('BI报表_仪盘表_新建') || commonJs._point('DS_F0007')" class="addbtn dis_flex_center">
      <addmenu :propsEditInfo="rightInfo" />
    </div>
    <editFileDialog v-if="isShowDialog" :propsFileInfo="rightInfo" @changeMenu="changeMenu" @close="isShowDialog = false" />
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, watch, nextTick } from 'vue'
import _ from 'lodash'
import bus from '@/plugin/bus'
import { useRouter, useRoute } from 'vue-router'
import BI_config from '@/utils/config'
import commonJs from '@/script/common'
import addmenu from './addmenu.vue'
import rightClickOperation from './rightClickOperation.vue'
import editFileDialog from './editFileDialog.vue'
import storGlobal from '@/stores/global'
import { rectifyOrder } from '@/api/baseapi'
const globalStore = storGlobal()
const router = useRouter()
const route = useRoute()

const projectID = route.query.projectID

const props = defineProps<{
  dashboard?: any
}>()

// tree
const treeref = ref(null)
const leftMenu = ref([])
const currentid = ref()
const expandedid = ref([])
const openeditMenu = ref(false)
const rightInfo = ref({})
const isShowDialog = ref(false)

const nodeClickDebounce = _.debounce(
  (e) => {
    nodeClick(e)
  },
  500,
  {
    leading: true,
    trailing: true,
  },
)
const nodeClick = (e) => {
  // pageType  0：普通报表, 1：url, 2：复杂报表

  if (e.nodeType === 'Folder') {
  } else if (e.pageType == 2) {
    currentid.value = e.id
    router.push({ path: '/dashboard', query: { dashboardID: e.id, projectID } })
  } else if (e.pageType == 1) {
    const url = router.resolve({ name: e.pageHref })
    window.open(url.location.name, '_blank')
  } else if (e.pageType === 0) {
    const url = `${BI_config.dashboardUrl}${BI_config.dashboardProxy}/Index/${projectID}?projectID=${projectID}#/${e.id}`
    window.location.href = url
  }
}
//右键
const nodecontextmenu = (event, dropNode) => {
  openeditMenu.value = true
  rightInfo.value.editMenuTop = event.clientY - 40 + 'px'
  console.log(event)
  rightInfo.value.clickNode = dropNode
  if (dropNode.nodeType === 'Folder') {
    rightInfo.value.isFile = true
  } else {
    rightInfo.value.isFile = false
  }

  if (dropNode.isOutsideUrl) {
    rightInfo.value.isLinks = true
  } else {
    rightInfo.value.isLinks = false
  }
}
const handleDragEnd = () => {
  let param = {
    projectID: projectID,
  }
  rectifyOrder(param, leftMenu.value)
}

const allowDrop = (draggingNode, dropNode, type) => {
  if (dropNode.data.nodeType === 'Folder' || draggingNode.data.nodeType === 'Page') {
    if (draggingNode.data.nodeType === 'Folder' || dropNode.data.nodeType === 'Page') {
      return type !== 'inner'
    } else {
      return true
    }
  }
}
const allowDrag = (draggingNode) => {
  return true
}

const tourl = (d: any, url: any) => {
  if (!(url.includes('https://') || url.includes('http://'))) {
  }
  window.open(url)
}

// 操作方法
const changeMenu = () => {
  bus.emit('update-menu')
}
const initdashboard = async () => {
  if (watchdashboard.value && watchdashboard.value.length) {
    leftMenu.value = watchdashboard.value
    let expandeds = watchdashboard.value.filter((x: any) => {
      if (currentid.value) {
        let filters = x.children.filter((c: any) => {
          return c.id == currentid.value
        })
        return x.id === currentid.value || (filters && filters.length > 0)
      } else {
        return (x.children && x.children.length > 0) || x.nodeType === 'Page'
      }
    })
    if (expandeds.length > 0) {
      expandedid.value.push(expandeds[0].id)
    }
    await nextTick()
    treeref.value.setCurrentKey(currentid.value)
    scrollHigh()
  }
}

// watch
let watchdashboard = computed(() => {
  return props.dashboard
})
watch(watchdashboard, () => {
  initdashboard()
})

const scrollHigh = () => {
  if (treeref.value) {
    const highlightedOption = treeref.value.$el.querySelector('.currentid')
    if (highlightedOption) {
      highlightedOption.scrollIntoView(true)
    }
  }
}
onMounted(() => {
  currentid.value = route.query.dashboardID
  document.addEventListener('click', (e) => {
    if (e.target.className != 'editMenu') {
      openeditMenu.value = false
    }
  })
})
</script>
<style lang="scss" scoped>
@import '@/assets/style/pages/leftNav.scss';
</style>

<style lang="scss">
.leftTree {
  .tree-box {
    height: 100%;
    padding-top: 15px;
    .el-scrollbar__wrap {
      .el-scrollbar__view {
        height: 100%;
        .el-tree {
          height: 100%;
        }
      }
    }
  }
  .el-tree {
    .el-tree-node {
      .el-tree-node__content {
        height: 34px;
        line-height: 34px;
        background: none;
        .el-tree-node__expand-icon {
          display: none;
        }
      }
      .currentid {
        span {
          font-size: 14px;
          @include high_color1($highcolor-cheng);
          font-weight: bold;
        }
      }
      &.is-expanded {
        .el-tree-node__content {
          .slottree {
            .el-icon {
              transform: rotate(90deg);
            }
          }
        }
      }
    }
    .el-tree-node__children {
      .el-tree-node {
        .el-tree-node__content {
          height: 34px;
          line-height: 34px;
          &:hover,
          &:focus {
            @include high_color1($highcolor-cheng);
            .el-tree-node__label {
              @include high_color1($highcolor-cheng);
            }
          }
          .el-tree-node__label {
            @include theme_color2($theme-light);
            font-weight: normal;
          }
        }
        &.is-current,
        &.is-checked {
          .el-tree-node__content {
            .el-tree-node__label {
              @include high_color1($highcolor-cheng);
            }
          }
        }
      }
    }
    .slottree {
      width: 100%;
      display: flex;
      align-items: center;
      span {
        display: inline-block;
        width: calc(100% - 40px);
        font-size: 14px;
        @include theme_color2($theme-light);
        font-weight: bold;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
      }
      i {
        display: inline-block;
        width: 24px;
        padding-left: 5px;
        font-size: 14px;
        color: #d1d1d1;
      }
      &.notfolder {
        span {
          font-weight: normal;
          max-width: 190px;
          overflow: hidden;
          text-overflow: ellipsis;
          white-space: nowrap;
        }
      }
    }
  }
}

.dialogfile {
  .el-dialog {
    .el-dialog__body {
      .el-form {
        .el-form-item {
          .el-form-item__label {
            line-height: 40px;
          }
          .el-form-item__content {
            line-height: 40px;
          }
          .el-textarea {
            min-height: 60px;
            font-size: 12px;
            textarea {
              min-height: 60px !important;
              background: none;
              border: none;
              resize: none;
              @include theme_color2($theme-dark);
            }
          }
        }
      }
    }
  }
}
</style>
