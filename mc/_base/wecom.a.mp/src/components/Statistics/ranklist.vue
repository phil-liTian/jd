<template>
  <div class="app-item-ranklistitem">
    <div class="anysic-layout" v-if="loading">
      <div class="content-loading">
        <div class="el-loading-spinner">
          <svg viewBox="25 25 50 50" class="circular">
            <circle cx="50" cy="50" r="20" fill="none" class="path"></circle>
          </svg>
        </div>
      </div>
    </div>

    <template v-else>
      <div class="rank-tit">
        <img class="rank-img" :src="settingData.imgUrl" />{{ settingData.title
        }}<el-popover v-if="settingData.description" width="200" trigger="hover" :content="settingData.description">
          <template #reference>
            <span class="rank-icontip"
              ><el-icon> <Warning /> </el-icon
            ></span>
          </template>
        </el-popover>
      </div>
      <div class="table-wrapper">
        <el-table :data="settingData.list" ref="multipleTable">
          <el-table-column
            v-for="item in settingData.columns"
            :key="item.label"
            :label="item.label"
            index
            :prop="item.prop"
            :width="item.prop === 'rows_rid' ? '100px' : ''"
          >
            <template #header>
              <span style="white-space: nowrap" :title="item.label">{{ item.label }}</span>
            </template>
            <template v-slot="scope">
              <span v-if="scope.column.no === 0" :class="['item-dot', { cur: scope.$index < 3 }]">{{ scope.$index + 1 }}</span>
            </template>
          </el-table-column>
          <template #empty>
            <div class="ranklist-nodata">
              <span>暂无数据</span>
            </div>
          </template>
        </el-table>
      </div>
    </template>
  </div>
</template>
<script lang="ts" setup>
import { ref, onMounted, watch, nextTick, computed } from 'vue'
import { useRoute } from 'vue-router'
import { getStatisticsDataApi } from '@/api/wecom/statistics'
import { Warning } from '@element-plus/icons-vue'

const route = useRoute()
const mallID = ref(route.query.mallID || 0)
const settingData: any = ref({})
const loading = ref(true)

interface Props {
  modelValue: any
}

const props = withDefaults(defineProps<Props>(), {
  modelValue: () => {
    return {}
  },
})

const defaultData = [
  {
    title: '客户添加排行榜',
    imgUrl: '/@pic/sp_mall/7egcae9f-bff4-4017-a077-256168aad644.png',
    type: 16,
    description: '',
    // columns: [
    //   {
    //     label: '排名',
    //     prop: '',
    //   },
    //   {
    //     label: '客户联系人',
    //     prop: '',
    //   },
    //   {
    //     label: '加群数',
    //     prop: '',
    //   },
    // ],
  },
  {
    title: '群用户新增排行榜',
    imgUrl: '/@pic/sp_mall/7ag5a2ed-1485-4f2a-94ab-d7c5e748bcce.png',
    type: 17,
    description: '',
    // columns: [
    //   {
    //     label: '排名',
    //     prop: '',
    //   },
    //   {
    //     label: '群主',
    //     prop: '',
    //   },
    //   {
    //     label: '群名称',
    //     prop: '',
    //   },
    //   {
    //     label: '加群数',
    //     prop: '',
    //   },
    // ],
  },
  {
    title: '客户聊天数排名',
    imgUrl: '/@pic/sp_mall/74g9a642-c2dd-4873-af22-57cc863c7015.png',
    type: 18,
    description: '',
    // columns: [
    //   {
    //     label: '排名',
    //     prop: '',
    //   },
    //   {
    //     label: '客户联系人',
    //     prop: '',
    //   },
    //   {
    //     label: '聊天数',
    //     prop: '',
    //   },
    // ],
  },
  {
    title: '聊天已回复占比',
    imgUrl: '/@pic/sp_mall/7dg7rd90-820c-4959-8fd0-c9d63724a1a9.png',
    type: 19,
    description: '',
    // columns: [
    //   {
    //     label: '排名',
    //     prop: '',
    //   },
    //   {
    //     label: '客户联系人',
    //     prop: '',
    //   },
    //   {
    //     label: '占比',
    //     prop: '',
    //   },
    // ],
  },
  {
    title: '回复时长',
    imgUrl: '/@pic/sp_mall/73gdrff2-92f8-42f4-bfeb-4aca53a18d85.png',
    type: 20,
    description: '',
    // columns: [
    //   {
    //     label: '排名',
    //     prop: '',
    //   },
    //   {
    //     label: '客户联系人',
    //     prop: '',
    //   },
    //   {
    //     label: '回复时长',
    //     prop: '',
    //   },
    // ],
  },
  {
    title: '发送消息数',
    imgUrl: '/@pic/sp_mall/70g5r6fa-48c9-4f78-a03c-50205dd280f4.png',
    type: 21,
    description: '',
    // columns: [
    //   {
    //     label: '排名',
    //     prop: '',
    //   },
    //   {
    //     label: '客户联系人',
    //     prop: '',
    //   },
    //   {
    //     label: '消息发送数',
    //     prop: '',
    //   },
    // ],
  },
]

const searchData = computed({
  get() {
    return props.modelValue
  },
  set() {},
})

watch(
  () => searchData.value,
  async (value) => {
    await nextTick()
    getData(value.type)
  },
  {
    immediate: true,
    deep: true,
  }
)

const getData = async (type: number) => {
  loading.value = true

  const d = JSON.parse(JSON.stringify(defaultData))

  let targetItem = d.find((item: any) => item.type == type)

  const res: any = await getStatisticsDataApi({
    mallId: mallID.value,
    type: searchData.value.type,
    startTime: searchData.value.date[0],
    endTime: searchData.value.date[1],
  })

  if (res?.bizCode === 1) {
    const result = res.data || {}

    let list: any = []
    let columns: any = []

    if (result.rows) {
      result.rows.forEach((item: any, index: number) => (item.rows_rid = index + 1))
      result.rows.filter((item: any) => item.g0 !== '-' && item.m0 > 0)
      list = result.rows
    }
    if (result.columns) {
      result.columns.unshift({ title: '排名', alias: 'rows_rid' })
      columns = result.columns.map((item: any) => {
        return {
          label: item.title,
          prop: item.alias,
        }
      })
    }

    if (result.description) {
      targetItem.description = result.description
    }

    targetItem.list = list
    targetItem.columns = columns
  } else {
    targetItem.list = []
    targetItem.columns = []
  }

  settingData.value = targetItem

  loading.value = false
}
</script>

<style lang="scss" scoped>
@import '@/styles/statistics.scss';

/* *表格背景透明 */
/* //透明化整体 */
.table-wrapper :deep(.el-table) {
  height: 287px;
}

.table-wrapper :deep(.el-table),
.el-table__expanded-cell {
  background-color: transparent !important;
  border: 0 !important;
}
/* //透明化行、单元格,删除表头下横线 */

.table-wrapper :deep(th) {
  font-size: 14px;
  color: #909399;
  font-weight: 400;
  border-bottom: 0 !important;
}

.table-wrapper :deep(td) {
  font-size: 16px;
  color: rgba(0, 0, 0, 0.65);
  font-weight: 400;
}

.table-wrapper :deep(.el-table__inner-wrapper) {
  &::before {
    height: 0;
  }
}

.table-wrapper :deep(tr),
.table-wrapper :deep(th),
.table-wrapper :deep(td) {
  background: transparent !important;
  // color: #fff;
  border-bottom: 0px;
  /* //删除表头下横线 */
}
/* //hover时样式 */
.table-wrapper :deep(.el-table) {
  tbody tr:hover > td {
    // background-color: #367f7f78 !important;
  }
}
/* // 表格内容(有用) */
.table-wrapper :deep(.el-table__row) {
  // background: #1439391c !important;
  // color: #46d4ff;
}
/**表格背景透明end */
.table-wrapper :deep(.el-table__row) {
  & > td {
    /* 去除表格线 */
    border: none;
  }
}
.table-wrapper :deep(.el-table) {
  th.el-table__cell.is-leaf {
    /* 去除上边框 */
    border-bottom: none !important;
  }
}
.table-wrapper :deep(.el-table__inner-wrapper) {
  &::before {
    /* 去除下边框 */
    height: 0;
  }
}

.app-item-ranklistitem {
  border: 1px solid rgba(228, 231, 237, 1);
  border-radius: 4px;
  padding: 20px 16px;
  width: 340px;
  margin-left: 14px;
  flex: 1;
  margin-bottom: 20px;

  .rank-tit {
    font-size: 16px;
    color: rgba(0, 0, 0, 0.85);
    line-height: 22px;
    font-weight: 500;
    margin-bottom: 12px;
    display: flex;
    align-items: center;
    font-weight: bold;
    .rank-icontip {
      margin-left: auto;
      color: #c0c4cc;
      cursor: pointer;
      font-size: 18px;
    }
  }

  .rank-img {
    width: 20px;
    height: 20px;
    border-radius: 10px;
    margin-right: 12px;
  }
}

.item-dot {
  border-radius: 10px;
  background: #f0f2f5;
  font-size: 12px;
  color: rgba(0, 0, 0, 0.65);
  padding: 3px 7px;

  &.cur {
    font-size: 12px;
    background-image: linear-gradient(139deg, #fecf3b 0%, #febf3b 100%);
    color: #fff;
  }
}

.el-table {
  --el-table-border-color: ;
}

.anysic-layout {
  width: 100%;
  height: 130px;

  .content {
    text-align: center;
    margin: 0 auto;

    .text {
      margin-top: 10px;
      color: #999;
    }
  }

  .content-loading {
    position: relative;
    height: 130px;
  }
}

.ranklist-nodata {
  text-align: center;
  color: #909399;

  span {
    margin-top: 120px;
    display: inline-block;
    padding-top: 15px;
    background: transparent url(/@pic/sp_mall/66x32f60-0cc7-44f0-84a7-abecd5897233.png) no-repeat center top;
    background-size: 47px 33px;
    font-size: 10px;
  }
}
</style>
