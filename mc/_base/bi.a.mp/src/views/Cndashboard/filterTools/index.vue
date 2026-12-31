<template>
  <!-- 头部筛选器 -->
  <div class="filterTools" v-if="chartData.length">
    <template v-for="chartItem in chartData">
      <div class="filter-item" @mouseleave="mouseleaveGridItem">
        <component
          :is="temps[chartItem.definition.settings.elementSet.content.filterType + 'Filter']"
          :propFilterInfo="chartItem"
          :key="changeItem.chartkey"
          @changeitem="changeItem($event, chartItem)"
        />
        <!-- 设置 -->
        <div class="setting">
          <div class="set-btn">
            <cardSet
              :propitem="chartItem"
              :propactiveid="activeid"
              @activebtn="activebtn(chartItem)"
              @delete="deleteItem(chartItem)"
              @moveFilter="moveFilter"
              @widthChange="widthChange($event, chartItem)"
              @updatebookmark="updatebookmark($event, chartItem)"
            />
          </div>
        </div>
      </div>
    </template>
    <view>
      <div class="foot-btns">
        <el-button round class="cancel filter-bt" @click="reset">重置</el-button>
        <el-button type="primary" class="filter-bt" round @click="search">查询</el-button>
      </div>
    </view>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import selectFilter from '@/components/filter/selectFilter.vue'
import dateFilter from '@/components/filter/dateFilter.vue'
import conditionFilter from '@/components/filter/conditionFilter.vue'
import cardSet from '@/components_dashboard/cardSet/index.vue'
import bus from '@/plugin/bus'
import { getBookmark } from '@/api/biapi'
const router = useRouter()
const route = useRoute()
const chartData: any = ref([]) //卡片数据
const activeid = ref('') //当前选中卡片
const emit = defineEmits(['deletebookmark', 'moveFilter'])
const temps = {
  selectFilter: selectFilter,
  dateFilter: dateFilter,
  conditionFilter: conditionFilter,
}
const props = defineProps<{
  propBookmarks?: any
}>()
const updatebookmark = async (data, item) => {
  const bookmarkRes = await getBookmark(data.id)
  const bookmark = props.propBookmarks.find((x) => x.id == data.id)
  bookmark.definition = bookmarkRes.data.definition
  const elementSet = JSON.parse(data.definition.settings.elementSet)
  item.definition.settings.elementSet = elementSet
  item.searchData = []
}

const changeItem = (item: any, data: any) => {
  item.forEach((element) => {
    element.filterId = data.id
  })
  data.searchData = item
}
const activebtn = (item) => {
  activeid.value = !activeid.value ? item.id : ''
}
const mouseleaveGridItem = () => {
  activeid.value = ''
}
const deleteItem = (item) => {
  const findidx = chartData.value.findIndex((x) => x.id == item.id)
  chartData.value.splice(findidx, 1)
  emit('deletebookmark', item)
}
const widthChange = (val, item) => {
  item.definition.settings.elementSet.content.filterConfig.filterWidth = val
}
// 重置 恢复到 初始化状态
const reset = () => {
  chartData.value.forEach((element) => {
    element.searchData = []
  })
}
const search = () => {
  const data = []
  const searchData: any = [] //查询入参
  chartData.value.forEach((element) => {
    element.searchData.forEach((ele) => {
      data.push(JSON.parse(JSON.stringify(ele)))
    })
  })
  data.forEach((element) => {
    const idx = searchData.findIndex((f) => f.id === element.id)
    idx > -1 ? (searchData[idx].dataSets = searchData[idx].dataSets.concat(element.dataSets)) : searchData.push(element)
  })
  bus.emit('filtertools-end', searchData)
}
const moveFilter = () => {
  emit('moveFilter')
}
onMounted(() => {
  props.propBookmarks.forEach((element: any) => {
    const definition = JSON.parse(element.definition)
    definition.settings.elementSet = JSON.parse(definition.settings.elementSet)
    chartData.value.push({
      id: element.id,
      category: element.category,
      name: element.name,
      definition,
      chartkey: new Date().getTime(),
      searchData: [],
    })
  })
})
</script>

<style lang="scss">
.filterTools {
  width: 100%;
  @include theme_bg1($theme-light);
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  .filter-bt {
    margin-top: 7px;
    margin-bottom: 7px;
  }
  .filter-item {
    display: flex;
    align-items: center;
    position: relative;
    margin-top: 7px;
    margin-bottom: 7px;
    padding-right: 35px;
    .setting {
      width: 25px;
      margin-right: 10px;
      position: absolute;
      right: 0;
      top: 5px;
    }
    .set-btn {
      display: none;
      i {
        color: #adb5bd;
      }
      .grid-item-set {
        margin-left: 0;
      }
    }
    &:hover {
      .set-btn {
        display: block;
        &:hover {
          .iconfont-btn {
            @include high_color1($highcolor-cheng);
          }
        }
      }
    }
  }
}
</style>
