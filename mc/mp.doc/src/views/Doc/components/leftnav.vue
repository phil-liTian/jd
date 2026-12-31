<template>
  <div class="leftnav">
    <!-- <div class="leftnav" :class="{ hastool: docType == 5 }">
    <div class="tools" v-if="docType == 5">
      <div class="tool-menu" @click="">
        <el-icon size="12" color="#c0c4cc" @click="isOpenTools = !isOpenTools">
          <caret-right />
        </el-icon>
        <el-icon size="16">
          <folder />
        </el-icon>
        <span>调试工具</span>
      </div>
      <div class="tools-list" :style="{ height: isOpenTools ? '128px' : 0 }">
        <div class="tool-item" v-for="(item, idx) in toolList" :class="{ active: toolType == item.type }">
          <el-icon size="16"> <document /> </el-icon><span @click="totool(item.type)">{{ item.name }}</span>
        </div>
      </div>
    </div> -->
    <el-tree
      :data="leftmenu"
      :props="treeprops"
      :default-expanded-keys="expandedIds"
      node-key="id"
      @node-click="handleClick"
      :expand-on-click-node="false"
      ref="tree"
    >
      <template #default="{ node, data }">
        <span class="custom-tree-node" :class="{ active: docID == data.id }">
          <el-icon size="16">
            <folder v-if="data.category === 'folder'" />
            <document v-if="data.category === 'article'" />
          </el-icon>
          <span class="wordellipsis">{{ node.label }}</span>
        </span>
      </template>
    </el-tree>
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, ref, toRefs, onMounted, computed, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { Getmenu } from '@/api/supportapi'
import config from '@/utils/config'

export default defineComponent({
  name: 'leftnav',
  components: {},
  setup() {
    const route = useRoute()
    const router = useRouter()

    let state = reactive({
      leftmenu: null,
      treeprops: { label: 'title' },
      docType: route.query.docType,
      docID: route.query.docID,
      toolType: route.query.toolType,
      expandedIds: [0],
      isOpenTools: false,
    })
    const toolList = [
      {
        name: '签名生成工具',
        type: 'sign',
      },
      {
        name: 'API调试工具',
        type: 'api',
      },
      {
        name: 'C端用户授权调试工具',
        type: 'client',
      },
      {
        name: '后台用户授权调试工具',
        type: 'mpuser',
      },
    ]

    const filterNode = () => {}
    const handleClick = (draggingNode: any) => {
      if (draggingNode.category === 'article') {
        router.push({ path: `/a/mdocs/Doc/Detail`, query: { docType: state.docType, docID: draggingNode.id } })
        state.docID = draggingNode.id
      }
    }

    const getlist = async () => {
      const res: any = await Getmenu(Number(state.docType))
      state.leftmenu = res
    }

    const init = () => {
      if (route.query.toolType) {
        state.isOpenTools = true
        state.expandedIds = []
        return
      }
      if (!state.docType) {
        router.replace({ path: `/a/mdocs/Doc/Detail`, query: { docType: 1 } })
      }
      if (state.docType && !state.docID) {
        let firstdoc = findgroup(state.leftmenu)
        if (!firstdoc) return
        firstdoc = filtergroup(firstdoc)
        if (firstdoc && firstdoc.length > 0) {
          router.replace({ path: `/a/mdocs/Doc/Detail`, query: { docType: state.docType, docID: firstdoc[0].id } })
          state.expandedIds = [firstdoc[0].id]
        }
      } else {
        state.expandedIds = [Number(state.docID)]
      }
    }
    const findgroup: any = (copymenu: any) => {
      for (let m of copymenu || []) {
        if (m.category === 'article') return [m]
        if (m.children) {
          const m_ = findgroup(m.children)
          if (m_) return [m_]
        }
      }
    }
    const filtergroup: any = (grouping: any) => {
      if (grouping && grouping[0].category === 'article') {
        return grouping
      } else {
        return filtergroup(grouping[0])
      }
    }

    const totool = (item: string) => {
      router.push({ path: `/a/mdocs/Doc/Detail/Tools`, query: { docType: state.docType, toolType: item } })
    }

    let routeprojectID = computed(() => route.query.docType)
    let routedocID = computed(() => route.query.docID || route.params.docID)
    let routetoolType = computed(() => route.query.toolType)
    watch(routeprojectID, (newValue, oldValue) => {
      if (route.query.docID) {
        state.docID = route.query.docID
      } else if (route.params.docID) {
        state.docID = route.params.docID
      }
    })
    watch(routedocID, (newValue, oldValue) => {
      state.docID = route.query.docID || route.params.docID
    })
    watch(routetoolType, (newValue, oldValue) => {
      state.toolType = route.query.toolType
    })
    onMounted(async () => {
      await getlist()
      await init()
    })
    return {
      ...toRefs(state),
      toolList,
      filterNode,
      handleClick,
      totool,
    }
  },
})
</script>
<style lang="scss" scoped>
.leftnav {
  width: 280px;
  height: 100%;
  background: #fafafa;
  position: absolute;
  left: 0;
  overflow: auto;
  :deep(.el-tree) {
    font-size: 16px;
    padding: 10px;
    background: #fafafa;
    .el-tree-node {
      .el-tree-node__content {
        height: 32px;
      }
    }
    .custom-tree-node {
      display: flex;
      align-items: center;
      font-size: 16px;
      width: calc(100% - 15px);
      .el-icon {
        margin-right: 3px;
        margin-top: 2px;
      }
      .wordellipsis {
        display: inline-block;
        width: 100%;
      }
    }
    .active {
      color: #38adff;
    }
  }
  &:hover::-webkit-scrollbar-thumb {
    border-radius: 8px;
    background-color: #c2c2c2;
  }
}

.hastool {
  .el-tree {
    padding-top: 0;
  }
}
.tools {
  padding-left: 20px;
  padding-top: 20px;
  cursor: pointer;
  .tool-menu {
    line-height: 32px;
    font-size: 16px;
    color: #606266;
    display: flex;
    align-items: center;
    &:hover {
      background: #f5f7fa;
    }
  }
  .el-icon {
    margin-right: 3px;
  }
  .tools-list {
    color: #606266;
    padding-left: 34px;
    line-height: 32px;
    transition: 0.3s ease-in-out;
    .tool-item {
      font-size: 16px;
      display: flex;
      align-items: center;
      &:hover {
        background: #f5f7fa;
      }
      &.active {
        color: #38adff;
        background: #f5f7fa;
      }
      span {
        flex: 1;
      }
    }
  }
}
</style>
