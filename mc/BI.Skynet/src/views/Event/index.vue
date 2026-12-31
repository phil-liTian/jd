<template>
  <div class="pageitem" v-loading.fullscreen.lock="loading" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="pagebox">
      <div class="page-top-v2">
        <h2>事件管理</h2>
      </div>
      <div class="page-main">
        <div class="page-search dis_flex_between">
          <div class="page-top-r">
            <el-select clearable v-model="category" filterable @change="filterEvents" size="large" placeholder="事件分类">
              <el-option v-for="item in categories" :label="item.name" :value="item.id" :key="item.id"> </el-option>
            </el-select>
            <el-select clearable v-model="isAllProject" filterable @change="filterEvents" size="large" placeholder="适用项目">
              <el-option label="所有项目" value="1" key="1"> </el-option>
              <el-option label="指定项目" value="2" key="2"> </el-option>
            </el-select>
            <el-select clearable v-model="isDetail" filterable @change="filterEvents" size="large" placeholder="是否明细事件">
              <el-option label="明细事件" value="1" key="1"> </el-option>
              <el-option label="非明细事件" value="2" key="2"> </el-option>
            </el-select>
            <el-select clearable v-model="isVisible" filterable @change="filterEvents" size="large" placeholder="是否可见">
              <el-option label="可见" value="1" key="1"> </el-option>
              <el-option label="不可见" value="2" key="2"> </el-option>
            </el-select>
            <el-select clearable v-model="isRealtime" filterable @change="filterEvents" size="large" placeholder="是否实时">
              <el-option label="实时" value="1" key="1"> </el-option>
              <el-option label="非实时" value="2" key="2"> </el-option>
            </el-select>
            <el-input
              class="input_round"
              style="width: 175px"
              size="large"
              v-model.trim="keyword"
              clearable
              autofocus
              @input="filterEvents"
              placeholder="搜索事件ID/关键字">
              <template #prefix>
                <el-icon class="el-input__icon">
                  <search />
                </el-icon>
              </template>
            </el-input>
          </div>
          <el-button type="primary" round size="large" v-if="$commJS._point('event_manage')" @click="openDrawer">+ 新建组合事件</el-button>
        </div>
        <div class="page-content">
          <el-table ref="tableRef" :data="tableData" :max-height="maxHeight" size="default" fixed>
            <el-table-column prop="bievent" align="center" class-name="bievent_title_color" label="组合事件">
              <el-table-column prop="id" align="left" width="120" label="ID">
                <template #default="scope">
                  <el-button type="text" @click="redirectToField(scope.row)">{{ scope.row.id }}</el-button>
                </template>
              </el-table-column>
              <el-table-column prop="name" :show-overflow-tooltip="true" width="200" label="事件名称">
                <template #default="scope">
                  <el-icon class="el-icon-nocolor">
                    <i v-if="scope.row.isVisible" class="iconfont icon-xianshi"></i>
                    <i v-else class="iconfont icon-yincang"></i>
                  </el-icon>
                  <span>{{ scope.row.name }}</span>
                </template>
              </el-table-column>
              <el-table-column prop="nameZh" width="200" :show-overflow-tooltip="true" label="中文描述"> </el-table-column>
              <el-table-column prop="position" width="90" :show-overflow-tooltip="true" label="显示顺序"> </el-table-column>
            </el-table-column>
            <el-table-column
              v-for="(num, index) in Array(baseEventMaxSize).fill(1)"
              :key="index"
              class-name="storage_event_title_color"
              :label="`基础事件${index + 1}`"
              align="center">
              <el-table-column align="left" min-width="120" :label="`DB_${index + 1}`">
                <template #default="scope">
                  <div style="display: flex; align-items: center; white-space: nowrap">
                    <span> {{ getBaseEventId(scope.row, index) }}</span>
                    <el-icon
                      class="el-icon-nocolor"
                      @click="showBaseEvent(scope.row, index)"
                      size="11"
                      v-if="scope.row?.storageEvents.length > index && scope.row?.storageEvents[index].split(',')[0] > 0">
                      <Document />
                    </el-icon>
                  </div>
                </template>
              </el-table-column>
              <el-table-column v-if="source != 'ob'" align="left" min-width="120" :label="`API_${index + 1}`">
                <template #default="scope">
                  {{ getAPIEventId(scope.row, index) }}
                </template>
              </el-table-column>
            </el-table-column>
            <el-table-column v-if="$commJS._point('event_manage')" fixed="right" class-name="operate_title_color" align="center" width="80" label="操作">
              <el-table-column align="center" width="120">
                <template #default="scope">
                  <el-button type="text" @click="editCondEvent(scope.row)">编辑</el-button>
                  <el-button type="text" @click="delCondEvent(scope.row)">删除</el-button>
                </template>
              </el-table-column>
            </el-table-column>
          </el-table>
          <el-pagination
            small
            @size-change="handleSizeChange"
            @current-change="handleCurrentChange"
            :current-page="page.index"
            :page-sizes="page.sizes"
            :page-size="page.size"
            layout="total, sizes, prev, pager, next, jumper"
            :total="page.total">
          </el-pagination>
        </div>
      </div>
    </div>
    <CondEvent
      v-if="drawer.name == 'CondEvent'"
      :condEvent="drawer.param"
      :validateName="validateName"
      :validateDesc="validateDesc"
      :validateDescEN="validateDescEN"
      :validateId="validateId"
      @close="closeDrawer"
      @reload="reload">
    </CondEvent>
    <BaseEventDrawer
      v-if="drawer.name == 'BaseEvent'"
      :baseEvent="drawer.param.baseEvent"
      :condEvent="drawer.param.condEvent"
      :onlyShow="true"
      @close="closeDrawer"></BaseEventDrawer>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, reactive, onMounted } from 'vue'
import { ElMessageBox, ElMessage } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
import CondEvent from './Drawers/condEvent.vue'
import BaseEventDrawer from './Drawers/baseEvent.vue'
import { CondEventSimple, SelectItem } from './class'
import { getEventCategories, getEventList, deleteCondEvent } from '@/api/eventfield'
import { Search } from '@element-plus/icons-vue'
import commJS from '@/scripts/common'
export default defineComponent({
  name: 'EventList',
  components: { CondEvent, BaseEventDrawer },
  setup() {
    const route = useRoute()
    let source = route.params.source || 'bi'
    //设置表格高度
    let maxHeight = ref(0)
    let baseEventMaxSize = ref(1)
    let tableRef = ref(null)
    let categories: SelectItem[] = reactive([])
    let originData = reactive<CondEventSimple[]>([])
    let totalData = reactive<CondEventSimple[]>([])
    let tableData = reactive<CondEventSimple[]>([])
    let drawer = reactive({ name: '', param: null }) as any
    let keyword = ref('')
    let category = ref()
    let isRealtime = ref()
    let isVisible = ref()
    let isAllProject = ref()
    let isDetail = ref()
    let loading = ref(false)
    let router = useRouter()
    let page = reactive({
      sizes: [10, 20, 30, 50, 100],
      size: 0,
      index: 1,
      total: 0,
    })
    let inputPage = ref()

    let getCategories = async () => {
      let res = (await getEventCategories()) as SelectItem[]
      categories.push(...res)
    }

    let getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      maxHeight.value = commJS._point('event_manage') ? height - 285 : height - 255
    }

    let filterEvents = () => {
      totalData.splice(0)
      totalData.push(...originData)
      if (isRealtime.value) {
        totalData = totalData.filter((x) => x.isRealtime == (isRealtime.value == '1'))
      }
      if (isVisible.value) {
        totalData = totalData.filter((x) => x.isVisible == (isVisible.value == '1'))
      }
      if (isAllProject.value == '1') {
        totalData = totalData.filter((x) => !x.projectIDs || x.projectIDs.length == 0)
      } else if (isAllProject.value == '2') {
        totalData = totalData.filter((x) => x.projectIDs && x.projectIDs.length > 0)
      }
      if (isDetail.value == '1') {
        totalData = totalData.filter((x) => x.isDetail)
      } else if (isDetail.value == '2') {
        totalData = totalData.filter((x) => !x.isDetail)
      }
      if (keyword.value.length > 0) {
        const keywords = keyword.value?.toLowerCase().trim()
        totalData = totalData.filter(
          (x) =>
            x.id?.toString().includes(keyword.value) ||
            x.nameZh?.toLowerCase().includes(keywords) ||
            x.name?.toLowerCase().includes(keywords) ||
            x.storageEvents.some((y) => y.includes(keywords))
        )
      }
      if (category.value > 0) {
        totalData = totalData.filter((x) => x.category == category.value)
      }
      page.total = totalData.length
      page.index = 1
      handlePaging()
    }

    let getdata = async () => {
      let res = (await getEventList('')) as CondEventSimple[]
      res = res.filter((x) => x.isVisible).concat(res.filter((x) => !x.isVisible))
      baseEventMaxSize.value = Math.max(...res.map((x) => x.storageEvents.length))
      originData.splice(0)
      totalData.splice(0)
      originData.push(...res)
      totalData.push(...res)
      page.total = totalData.length
      page.index = 1
      filterEvents()
    }

    let validateId = (id: number) => {
      return originData.filter((x: any) => x.id == id).length == 0
    }

    let validateName = (name: string, id?: any) => {
      if (id) return !originData.some((x: any) => x.id != id && x.name == name)
      return !originData.some((x: any) => x.name == name)
    }

    let validateDesc = (nameZh: string, id?: any) => {
      if (id) return !originData.some((x: any) => x.id != id && x.nameZh == nameZh)
      return !originData.some((x: any) => x.nameZh == nameZh)
    }

    let validateDescEN = (nameEn: string, id?: any) => {
      if (id) return !originData.some((x: any) => x.id != id && x.nameEn == nameEn)
      return !originData.some((x: any) => x.nameEn == nameEn)
    }

    let handlePaging = () => {
      let data = totalData.slice((page.index - 1) * page.size, page.index * page.size)
      tableData.splice(0)
      tableData.push(...data)
    }

    let handleSizeChange = (size: number) => {
      page.size = size
      page.index = 1
      handlePaging()
    }

    let handleCurrentChange = (index: number) => {
      page.index = index
      handlePaging()
    }

    let showBaseEvent = (itme: any, index: number) => {
      drawer.param = {
        condEvent: itme.id,
        baseEvent: itme.storageEvents[index].split(',')[0],
      }
      drawer.name = 'BaseEvent'
    }

    let editCondEvent = (item: any) => {
      drawer.param = item.id
      drawer.name = 'CondEvent'
    }

    let closeDrawer = () => {
      drawer.name = ''
      drawer.param = null
    }

    let openDrawer = () => {
      drawer.name = 'CondEvent'
      drawer.param = null
    }

    let reload = () => {
      loading.value = true
      getdata()
      setTimeout(() => {
        loading.value = false
        closeDrawer()
      }, 500)
    }

    let delCondEvent = (item: any) => {
      ElMessageBox.confirm('删除该组合事件可能导致BI数据应用侧页面报错，是否继续？', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        roundButton: true,
      })
        .then(async () => {
          await deleteCondEvent(item.id)
          getdata()
          ElMessage.success('删除成功')
        })
        .catch(() => {})
    }

    let redirectToField = (item: any) => {
      let { href } = router.resolve({
        path: `/${source}/Event/Filed/` + item.id,
        query: {},
      })
      window.open(href, '_blank')
    }

    let getBaseEventId = (row: CondEventSimple, index: number) => {
      if (index >= row.storageEvents.length) return ''
      let ids = row.storageEvents[index].split(',')
      return Number(ids[0]) > 0 ? ids[0].toString() + '_DB' : ''
    }

    let getAPIEventId = (row: CondEventSimple, index: number) => {
      if (index >= row.storageEvents.length) return ''
      let ids = row.storageEvents[index].split(',')
      return Number(ids[1]) > 0 ? ids[1].toString() + '_API' : ''
    }

    onMounted(async () => {
      console.log(commJS._point('123'))
      loading.value = true
      page.size = page.sizes[1]
      await getCategories()
      await getdata()
      loading.value = false
      getMaxHeight()
      window.onresize = () => {
        getMaxHeight()
      }
    })

    window.onresize = function () {
      getMaxHeight()
    }

    return {
      source,
      baseEventMaxSize,
      tableData,
      totalData,
      maxHeight,
      keyword,
      drawer,
      page,
      tableRef,
      loading,
      category,
      categories,
      isVisible,
      isRealtime,
      isAllProject,
      isDetail,
      getdata,
      getBaseEventId,
      getAPIEventId,
      validateName,
      validateDesc,
      validateId,
      validateDescEN,
      handleSizeChange,
      handleCurrentChange,
      closeDrawer,
      openDrawer,
      delCondEvent,
      editCondEvent,
      redirectToField,
      reload,
      filterEvents,
      showBaseEvent,
    }
  },
})
</script>

<style lang="scss" scoped>
.page-main {
  height: 100%;
  background: #fff;
  padding: 16px;
  border-radius: 0 0 10px 10px;
  .page-content {
    height: calc(100% - 155px);
  }
  .el-icon {
    margin: 0 5px;
    cursor: pointer;
    color: #5f99ff;
  }
  .el-icon-nocolor {
    margin: 0 5px;
    cursor: text;
    color: #333;
  }
}
.customClass {
  color: #5f99ff;
}
</style>
<style lang="scss">
.pageitem {
  padding: 32px 16px 16px 16px;
  .pagebox {
    background: #fff;
    border: 1px solid rgba(232, 236, 246, 1);
    border-radius: 10px;
  }
}
.column_title {
  font-weight: normal;
  color: #244159;
}
.first_column {
  padding-left: 10px !important;
}
.bievent_title_color {
  background-color: #5dd8d0 !important;
  > div {
    color: white;
  }
}
.storage_event_title_color {
  background-color: #95de64 !important;
  > div {
    color: white;
  }
}
.operate_title_color {
  background-color: #aaaaaa !important;
  > div {
    color: white;
  }
}
</style>
