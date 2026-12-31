<template>
  <div class="searchdoc">
    <div class="searchinput" :class="{ hasbtn: keyword || keyword === 0 }">
      <el-input v-model="keyword" prefix-icon="el-icon-search" size="small" placeholder="搜索文档" />
      <el-button v-if="keyword || keyword === 0" type="primary" size="small" @click.stop="querySearch">搜索</el-button>
    </div>
    <div v-if="showbox" class="searchbox" v-loading="loading" @click.stop>
      <template v-if="searchdoclist && searchdoclist.length > 0">
        <el-tree
          :data="searchdoclist"
          node-key="id"
          :props="treeprops"
          default-expand-all
          @node-click="handleClick"
          :expand-on-click-node="false"
          draggable
          :allow-drop="allowDrop"
          :allow-drag="allowDrag"
        >
          <template #default="{ node, data }">
            <span class="custom-tree-node">
              <el-icon size="14">
                <folder v-if="data.category === 'folder'" />
                <document v-if="data.category === 'article'" />
              </el-icon>
              <span class="wordellipsis">{{ node.label }}</span>
            </span>
          </template>
        </el-tree>
      </template>
      <template v-else>
        <div class="nodata">暂无数据</div>
      </template>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, ref, toRefs, onMounted } from 'vue'
import { useStore } from 'vuex'
import { useRoute, useRouter } from 'vue-router'
import { PostOpersearch } from '@/api/docapi'

export default defineComponent({
  name: 'searchdoc',
  components: {},
  setup(props, context) {
    const router = useRouter()
    const store = useStore()
    let state = reactive({
      keyword: '',
      searchdoclist: [],
      treeprops: { label: 'title' },
      loading: false,
      showbox: false,
    })
    const querySearch = async () => {
      if (state.keyword) {
        state.showbox = true
      }
      state.loading = true
      const res: any = await PostOpersearch({ keyword: state.keyword })
      state.searchdoclist = res
      state.loading = false
    }
    const handleClick = (draggingNode: any) => {
      state.showbox = false
      context.emit('changedoc')
      router.push({ path: '/a/mdocs/Oper/doclist', query: { docType: draggingNode.majorType, docID: draggingNode.id } })
    }

    onMounted(async () => {
      document.addEventListener('click', function (e) {
        // 点击空白处让弹窗状态为显示
        state.showbox = false
      })
    })

    return {
      ...toRefs(state),
      querySearch,
      handleClick,
    }
  },
})
</script>

<style lang="scss" scoped>
.searchdoc {
  width: 100%;
  position: relative;
  .searchinput {
    display: flex;
    :deep(.el-input) {
      .el-input__inner {
        padding-left: 40px;
        font-size: 14px;
      }
      .el-input__prefix {
        left: 15px;
        font-size: 14px;
      }
    }
    .el-button {
      flex-shrink: 0;
      height: 32px;
    }
    &.hasbtn {
      :deep(.el-input) {
        .el-input__inner {
          border-radius: 4px 0 0 4px;
        }
      }
      .el-button {
        border-radius: 0 4px 4px 0;
      }
    }
  }
  .searchbox {
    position: absolute;
    top: 42px;
    left: 0;
    z-index: 2;
    width: 100%;
    min-height: 100px;
    max-height: 400px;
    overflow-y: auto;
    background: #fff;
    border: 1px solid #dcdfe6;
    padding: 10px;
    border-radius: 4px;
    box-shadow: 0 0 11px 0 rgb(0 0 0 / 12%);
    :deep(.el-tree) {
      .active {
        color: #38adff;
      }
      .custom-tree-node {
        display: flex;
        align-items: center;
        font-size: 14px;
        .el-icon {
          margin-right: 2px;
        }
        .wordellipsis {
          display: inline-block;
        }
      }
      .active {
        color: #38adff;
      }
    }
    .nodata {
      width: 100%;
      height: 100px;
      display: flex;
      align-items: center;
      justify-content: center;
      color: #aaa;
    }
  }
}
</style>
