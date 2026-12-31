<template>
  <div class="catalog">
    <div class="catalog-head">
      <div class="catalog-head-left"><i class="iconfont icon-catalog"></i>目录</div>
      <div class="catalog-head-right" @click="closepop">
        <el-icon size="16">
          <arrowDown />
        </el-icon>
      </div>
    </div>
    <div class="catalog-list">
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
            <i v-if="data.category === 'folder'" class="iconfont icon-sucai"></i>
            <el-icon v-if="data.category === 'article'" size="16">
              <document />
            </el-icon>
            <span class="wordellipsis">{{ node.label }}</span>
          </span>
        </template>
      </el-tree>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, toRefs, onMounted, computed, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { GetAllmenu } from '@/api/docapi'
export default defineComponent({
  name: 'catalog',
  components: {},
  setup(props, context) {
    const route = useRoute()
    const router = useRouter()

    let state = reactive({
      navkey: 0,
      detailkey: 0,
      leftmenu: [],
      treeprops: { label: 'title' },
      expandedIds: [0],
      docID: route.query.docID,
    })
    const getlist = async () => {
      const res: any = await GetAllmenu()
      state.leftmenu = res
    }
    const init = async () => {
      await getlist()
      state.expandedIds = [Number(route.query.docID)]
    }
    const handleClick = (draggingNode: any) => {
      if (draggingNode.category === 'article') {
        router.push({ path: '/a/mdocs/mobile/detail', query: { docType: draggingNode.pid, docID: draggingNode.id } })
        state.docID = draggingNode.id
        context.emit('selectedArticle')
      }
    }
    const closepop = () => {
      context.emit('closepop')
    }

    onMounted(async () => {
      await init()
    })

    return {
      ...toRefs(state),
      handleClick,
      closepop,
    }
  },
})
</script>

<style lang="scss" scoped>
.catalog {
  height: 100%;
  .catalog-head {
    display: flex;
    align-items: center;
    line-height: 40px;
    border-bottom: 0.5px solid rgba(238, 238, 238, 1);
    .catalog-head-left {
      padding-left: 10px;
      font-weight: bold;
      font-size: 16px;
      i {
        margin-right: 5px;
      }
    }
    .catalog-head-right {
      flex: 1;
      padding: 0 10px;
      text-align: right;
    }
  }
  .catalog-list {
    height: 90%;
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
  }
}
</style>
