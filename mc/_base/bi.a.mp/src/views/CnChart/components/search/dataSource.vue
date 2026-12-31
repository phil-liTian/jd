<template>
  <div class="dataSource">
    <div class="data-l">
      <div class="item" :class="{ active: activeIdx == 1 }" @click="checkEvent(1)"><i class="iconfont icondongzuo"></i>事件</div>
      <div class="item" :class="{ active: activeIdx == 2 }" @click="checkEvent(2)"><i class="iconfont iconshiti"></i>主体</div>
      <div class="item" :class="{ active: activeIdx == 3 }" @click="checkEvent(3)"><i class="iconfont iconqiapianxingshi"></i>卡片</div>
    </div>
    <div class="data-m">
      <div class="data-search-box">
        <el-input v-model="searchWords" clearable placeholder="请输入关键字" @input="filtKeyup" />
        <i v-if="activeIdx == 3" class="iconfont iconshuaxin" @click="refresh"></i>
      </div>
      <el-tree
        class="datasource-tree"
        v-if="showTreeData.length"
        ref="treeRef"
        :data="showTreeData"
        :props="defaultProps"
        :height="320"
        :highlight-current="true"
        default-expand-all
        :filter-node-method="filterNode"
        @node-click="nodeClick"
      >
        <template #default="{ node, data }">
          <span
            class="custom-tree-node"
            :class="{
              active: checkInfo && ((checkInfo.id && data.id == (checkInfo && checkInfo.id)) || (data.code && data.code == (checkInfo && checkInfo.code))),
            }"
          >
            <span>{{ data.name }}</span>
            <span v-if="data.hash" style="margin-left: 5px; color: #999">({{ data.id }})</span>
          </span>
        </template>
      </el-tree>
    </div>
    <div class="data-r" v-if="checkInfo">
      <div class="title">
        <i v-if="activeIdx == 1" class="iconfont icondongzuo"></i>
        <i v-if="activeIdx == 2" class="iconfont iconshiti"></i>
        <i v-if="activeIdx == 3" class="iconfont iconqiapianxingshi"></i>
        <div>
          <h4>{{ checkInfo.name }}{{ activeIdx == 3 ? `(${checkInfo.id})` : '' }}</h4>
        </div>
      </div>
      <!-- <div class="desc" v-if="checkInfo.description">描述：{{ checkInfo.description }}</div> -->
      <div class="fields">
        <!-- <h3>表字段</h3> -->
        <ul>
          <template v-for="item in checkInfo.fieldList">
            <li v-for="(field, index) in item.properties" :key="index">
              <i class="iconfont" :class="dataTypeIconDicts[field.dataType] || 'iconAa'" />
              <span>{{ field.name }}</span>
            </li>
          </template>
        </ul>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, watch } from 'vue'
import { ElTreeV2, ElMessage } from 'element-plus'
import _ from 'lodash'
import storGlobal from '@/stores/global'
import datajs from '@/jsondatas/staticdata'
const globalStore = storGlobal()
import searchJs from './searchjs'
import metadataJs from '@/script/metadataModules/index.js'
import { getComplexreportMetadataDetail } from '@/api/biapi'
const dataTypeIconDicts = datajs.dataTypeIconDicts

const { behaviorMeta, attributeMeta } = globalStore

// tree
interface Tree {
  id: string
  name: string
  children?: Tree[]
}
const activeIdx = ref(1)
const searchWords = ref('')
const treeRef = ref()
const filtKeyup = () => {}
const showTreeData: any = ref([])
const treeData: any = ref([])
const defaultProps = {
  children: 'children',
  label: 'name',
  value: 'id',
}
const defaultexpandedkeys = ref([])

const getCardList = async () => {
  const complexreportCardList = await globalStore.complexreportCardList
  let newSortList = []
  const filterList = ['behavior', 'attribute', 'segment', 'template']
  filterList.forEach((x) => {
    const findItem = complexreportCardList.find((c) => c.category == x)
    if (findItem) {
      newSortList.push(findItem)
    }
  })
  const cardilist = newSortList.map((x) => {
    return {
      name: x.name,
      category: x.category,
      children: x.bookmarks.map((c) => {
        c.metaType = 'bookmark'
        return c
      }),
    }
  })
  treeData.value.forEach((x) => {
    if (x.id == 3) {
      x.children = cardilist
    }
  })
  showTreeData.value = cardilist
}

const init = () => {
  const behaviorData = behaviorMeta.map((x, idx) => {
    return {
      name: x.groupName,
      id: idx + 1000,
      children: x.events.map((e) => {
        return {
          ...e,
          metaType: 'event',
        }
      }),
    }
  })
  treeData.value = [
    {
      name: '事件表',
      id: 1,
      children: behaviorData,
    },
    {
      name: '实体表',
      id: 2,
      children: attributeMeta.map((x, idx) => {
        return {
          ...x,
          id: idx + 10000,
          metaType: 'entity',
        }
      }),
    },
    {
      name: '卡片列表',
      id: 3,
      children: [],
    },
  ]
  defaultexpandedkeys.value = [1, 2, 3]
  checkEvent(1)
}
const filterNode = (value?: string, data?: Tree) => {
  if (!value || !data) return true
  return data.name!.includes(value) || (data.id && String(data.id).includes(value))
}
const nodeClick = async (item: any) => {
  if (item.code) {
    const newlist = await searchJs.addEvent(item)
    newlist.metaType = item.metaType
    checkInfo.value = newlist
  } else if (item.metaType == 'bookmark') {
    getComplexreportMetadataDetail(item.id).then((v) => {
      checkInfo.value = { ...v.data, metaType: 'bookmark' }
      checkInfo.value.fieldList = [
        {
          properties: v.data.columns.map((x) => {
            x.name = x.title
            return x
          }),
        },
      ]
    })
  }
}
const checkEvent = (item) => {
  activeIdx.value = item
  searchWords.value = ''
  checkInfo.value = null
  const children = treeData.value.find((x) => x.id == item).children
  if (item == 3 && !children.length) {
    getCardList()
  } else {
    showTreeData.value = children
  }
}
const refresh = async () => {
  await globalStore.setComplexreportCardList(true)
  getCardList()
}

const checkInfo = ref()
const exportCheckEvent = () => {
  if (!checkInfo.value) {
    ElMessage({
      type: 'error',
      message: `请选择数据源`,
    })
    return
  }
  if (checkInfo.value && checkInfo.value.metaType == 'bookmark') {
    const definition = JSON.parse(checkInfo.value.definition)
    // 同环比都改为 无对比 如果是对比改为无对比 时间留第一个
    let parameter = _.cloneDeep(definition.parameter)
    if (checkInfo.value.category == 'behavior' && parameter.contrastType !== 'Current') {
      parameter.contrastType = 'Current'
      parameter.timeRanges = [parameter.timeRanges[0]]
    }

    return {
      metaType: checkInfo.value.metaType,
      id: checkInfo.value.id,
      category: checkInfo.value.category,
      name: checkInfo.value.name,
      definition: checkInfo.value.definition,
      hash: checkInfo.value.hash,
      searchParam: parameter,
      chartSetting: definition.settings,
    }
  } else {
    return {
      metaType: checkInfo.value.metaType,
      id: checkInfo.value.id,
      code: checkInfo.value.code,
      name: checkInfo.value.name,
    }
  }
}

watch(searchWords, (val) => {
  treeRef.value!.filter(val)
})

onMounted(() => {
  init()
})
defineExpose({ exportCheckEvent })
</script>

<style lang="scss" scoped>
.dataSource {
  display: flex;
  // height: 400px;
  .data-l {
    padding: 20px 0;
    width: 150px;
    margin-left: -10px;
    h3 {
      margin-bottom: 5px;
    }
    .item {
      padding-left: 10px;
      line-height: 30px;
      cursor: pointer;
      &.active,
      &:hover {
        background: #f5f7fa;
        @include high_color1($theme-light);
      }
      i {
        display: inline-block;
        width: 20px;
      }
    }
  }
  .datasource-tree {
    overflow: auto;
  }
  .data-m {
    width: 300px;
    border-left: 1px solid #f2f2f2;
    border-right: 1px solid #f2f2f2;
    padding: 20px 10px;
    .data-search-box {
      display: flex;
      align-items: center;
      i {
        margin-left: 10px;
        cursor: pointer;
        color: #aaa;
        font-size: 14px;
        &:hover {
          @include high_color1($theme-light);
        }
      }
    }
  }
  .data-r {
    width: 350px;
    padding: 20px 10px;
    .title {
      margin-bottom: 8px;
      display: flex;
      align-items: center;
      i {
        font-size: 44px;
        margin-right: 5px;
        color: #aaa;
      }
      h4 {
        font-weight: bold;
        font-size: 16px;
        color: #333;
      }
      span {
        display: block;
        margin-top: 4px;
        color: #aaa;
      }
    }
    .desc {
      margin-bottom: 8px;
    }
    .fields {
      h3 {
        margin-bottom: 5px;
      }
      ul {
        max-height: 320px;
        overflow-y: auto;
        li {
          line-height: 30px;
          display: flex;
          align-items: center;
        }
        i {
          font-weight: normal;
          font-size: 10px;
          margin-right: 4px;
          color: #69b3ff;
          &.iconAa {
            color: #44a0ff;
          }
          &.iconshijianzhongbiao {
            color: #44a0ff;
          }
          &.iconhashjinghao {
            color: #fa6400;
          }
        }
      }
    }
  }
  :deep(.el-tree) {
    margin-top: 10px;
    height: 320px;
    .active {
      @include high_color1($theme-light);
    }
    .el-tree-node__content {
      padding-left: 0 !important;
      height: 30px !important;
      line-height: 30px;
    }
  }
}
</style>
