<template>
  <div class="searchdoc">
    <div class="searchinput" :class="{ hasbtn: keyword || keyword === 0 }">
      <el-input v-model="keyword" prefix-icon="el-icon-search" size="small" placeholder="搜索文档" />
      <el-button v-if="keyword || keyword === 0" type="primary" size="small" @click.stop="querySearch">搜索</el-button>
    </div>
    <div v-if="showbox" class="searchbox" v-loading="loading" @click.stop>
      <template v-if="searchdoclist && searchdoclist.length > 0">
        <ul class="tabs">
          <li v-for="(item, index) in searchdoclist" :key="index" :class="{ active: item.majorType == curdocs.majorType }" @click="curdocs = item">
            {{ item.name }}
          </li>
        </ul>
        <template v-for="(item, index) in curdocs.list" :key="index">
          <div class="item" @click="checkdoc(item)">
            <h3 class="wordellipsis">{{ item.title }}</h3>
            <div class="detail wordellipsis">{{ item.content }}</div>
          </div>
        </template>
      </template>
      <template v-else>
        <div class="nodata">暂无数据</div>
      </template>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, ref, toRefs, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import config from '@/utils/config'
import { PostDocsearch } from '@/api/supportapi'

export default defineComponent({
  name: 'searchdoc',
  components: {},
  setup() {
    const router = useRouter()
    let state = reactive({
      keyword: '',
      curdocs: {},
      searchdoclist: [],
      loading: false,
      showbox: false,
    })
    // 区分文档类型
    const typeList = [
      {
        name: 'updateList',
        title: '产品更新',
        code: 1,
      },
      {
        name: 'instructionList',
        title: '使用说明',
        code: 2,
      },
      {
        name: 'opercaseList',
        title: '运营指南',
        code: 3,
      },
      {
        name: 'problemList',
        title: '常见问题',
        code: 4,
      },
      {
        name: 'apiList',
        title: 'API文档',
        code: 5,
      },
      {
        name: 'insideDocs',
        title: '内部文档',
        code: 16,
      },
    ]
    const querySearch = async () => {
      if (state.keyword) {
        state.showbox = true
      }
      state.loading = true
      const res: any = await PostDocsearch({ keyword: state.keyword })

      state.searchdoclist = res || []
      state.curdocs = state.searchdoclist[0]
      state.loading = false
    }
    const checkdoc = (item: any) => {
      state.showbox = false
      if (item.majorType == 5) {
        router.push({ path: '/a/mdocs/Doc/Detail', query: { docType: item.majorType, docID: item.id } })
      } else {
        router.push({ path: '/a/mdocs/Support/Detail', query: { docType: item.majorType, docID: item.id } })
      }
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
      checkdoc,
    }
  },
})
</script>

<style lang="scss" scoped>
.searchdoc {
  width: 400px;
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
    width: 400px;
    min-height: 100px;
    max-height: 400px;
    overflow: auto;
    background: #fff;
    border: 1px solid #dcdfe6;
    padding: 10px;
    border-radius: 4px;
    &::-webkit-scrollbar-thumb {
      background-color: #c2c2c2;
    }
    .tabs {
      display: flex;
      margin-bottom: 10px;
      li {
        width: 20%;
        text-align: center;
        line-height: 24px;
        color: #aaa;
        cursor: pointer;
        &.active {
          color: #38adff;
        }
        &:hover {
          color: #38adff;
        }
      }
    }
    .item {
      margin-bottom: 10px;
      cursor: pointer;
      &:hover {
        background: #fafafa;
        h3 {
          color: #38adff;
        }
        .detail {
          // color: #38adff;
        }
      }
      h3 {
        font-weight: normal;
        line-height: 28px;
      }
      .detail {
        width: 100%;
        color: #aaa;
        line-height: 18px;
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
