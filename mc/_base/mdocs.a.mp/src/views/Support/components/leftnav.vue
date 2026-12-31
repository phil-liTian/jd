<template>
  <div class="leftnav">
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

export default defineComponent({
  name: 'leftnav',
  components: {},
  setup() {
    const route = useRoute()
    const router = useRouter()

    let state = reactive({
      leftmenu: null,
      treeprops: { label: 'title' },
      docID: route.query.docID,
      expandedIds: [0],
    })

    const filterNode = () => {}
    const handleClick = (draggingNode: any) => {
      if (draggingNode.category === 'article') {
        router.push({ path: '/a/mdocs/Support/Detail', query: { docType: route.query.docType, docID: draggingNode.id } })
        state.docID = draggingNode.id
      }
    }

    const getlist = async () => {
      const res: any = await Getmenu(Number(route.query.docType))
      state.leftmenu = res
    }

    const init = async () => {
      const docpath = route.query.docType == '5' ? 'Doc' : 'Support'
      if (!route.query.docType) {
        router.push({ path: `/a/mdocs/${docpath}/Detail`, query: { docType: 1 } })
      }
      if (route.query.docType && !route.query.docID) {
        await getlist()
        let firstdoc = findgroup(state.leftmenu)
        if (!firstdoc) return
        firstdoc = filtergroup(firstdoc)
        if (firstdoc && firstdoc.length > 0) {
          router.push({ path: `/a/mdocs/${docpath}/Detail`, query: { docType: route.query.docType, docID: firstdoc[0].id } })
          state.expandedIds = [firstdoc[0].id]
        }
      } else {
        await getlist()
        state.expandedIds = [Number(route.query.docID)]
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

    let routeprojectID = computed(() => route.query.docType)
    let routedocID = computed(() => route.query.docID)
    watch(routeprojectID, (newValue, oldValue) => {
      if (route.query.docID) {
        state.docID = route.query.docID
      }
    })
    watch(routedocID, (newValue, oldValue) => {
      state.docID = route.query.docID
    })
    onMounted(async () => {
      await init()
    })
    return {
      ...toRefs(state),
      filterNode,
      handleClick,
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
</style>
