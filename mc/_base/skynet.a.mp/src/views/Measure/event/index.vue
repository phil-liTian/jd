<template>
  <div>
    <div class="page-search-c">
      <el-select size="large" clearable v-model="category" @change="filterList" filterable placeholder="事件分类">
        <el-option v-for="item in categories" :label="item.name" :value="item.id" :key="item.id"> </el-option>
      </el-select>
      <el-select size="large" clearable v-model="isAllProject" @change="filterList" filterable placeholder="适用项目">
        <el-option label="所有项目" value="1" key="1"> </el-option>
        <el-option label="指定项目" value="2" key="2"> </el-option>
      </el-select>
      <el-select size="large" clearable v-model="isVisible" @change="filterList" filterable placeholder="是否可见">
        <el-option label="可见" value="1" key="1"> </el-option>
        <el-option label="不可见" value="2" key="2"> </el-option>
      </el-select>
      <el-input class="input_round" size="large" v-model="keyword" autofocus @input="filterList" clearable placeholder="请输入关键字">
        <template #prefix>
          <el-icon class="el-input__icon">
            <search />
          </el-icon> </template
      ></el-input>
    </div>
    <div class="page-content">
      <el-table :data="tableData" :max-height="maxHeight" border style="width: 100%">
        <el-table-column prop="id" label="事件ID" width="150"> </el-table-column>
        <el-table-column prop="name" label="事件名称"
          ><template #default="scope">
            <div class="dis_flex">
              <el-icon class="el-icon-nocolor">
                <i v-if="scope.row.isVisible" class="iconfont icon-xianshi"></i>
                <i v-else class="iconfont icon-yincang"></i>
              </el-icon>
              <span>{{ scope.row.name }}</span>
            </div>
          </template>
        </el-table-column>
        <el-table-column prop="nameZh" label="中文描述"> </el-table-column>
        <el-table-column fixed="right" label="操作" width="80">
          <template #default="scope">
            <!-- <el-icon class="color_hign"><EditPen @click="edit(scope.row)" /></el-icon> -->
            <el-button v-if="$commJS._point('index_manage')" type="text" @click="edit(scope.row)">编辑</el-button>
          </template>
        </el-table-column>
      </el-table>
      <el-pagination
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
        :current-page="page.index"
        :page-sizes="page.sizes"
        :page-size="page.size"
        layout="total, sizes, prev, pager, next, "
        :total="page.total">
      </el-pagination>
      <Measuredrawer />
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, reactive, onMounted } from 'vue'
import { getEventCategories, getEventList } from '@/api/eventfield'
import Measuredrawer from './eventDrawer.vue'
import bus from '@/utils/mittbus'
export default defineComponent({
  name: 'EventMeasureManage',
  components: { Measuredrawer },
  setup() {
    let maxHeight = ref(0)
    let keyword = ref('')
    let category = ref()
    let isVisible = ref()
    let isAllProject = ref()
    let categories: any = reactive([])
    let originData: any = reactive([])
    let totalData: any = reactive([])
    let tableData: any = reactive([])
    let getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      console.log(height)

      maxHeight.value = height - 330
    }

    let getCategories = async () => {
      let res: any = await getEventCategories()
      categories.push(...res)
    }

    const getlist = async () => {
      let res: any = await getEventList()
      res = res.filter((x: any) => x.id != 1)
      originData = [...res]
      totalData = [...res]
      page.total = totalData.length
      handlePaging()
    }

    let page = reactive({
      sizes: [10, 20, 30, 50, 100],
      size: 0,
      index: 1,
      total: 0,
    })

    const filterList = () => {
      totalData = [...originData]
      if (category.value) {
        totalData = totalData.filter((x: any) => x.category == category.value)
      }
      if (isAllProject.value) {
        if (isAllProject.value == '1') {
          totalData = totalData.filter((x: any) => !x.projectIDs || x.projectIDs.length == 0)
        }
        if (isAllProject.value == '2') {
          totalData = totalData.filter((x: any) => x.projectIDs && x.projectIDs.length > 0)
        }
      }
      if (isVisible.value) {
        totalData = totalData.filter((x: any) => x.isVisible == (isVisible.value == '1'))
      }
      if (keyword.value && keyword.value.length > 0) {
        const keywords = keyword.value.toLowerCase().trim()
        totalData = totalData.filter(
          (x: any) => x.id.toString().includes(keyword.value) || x.nameZh?.toLowerCase().includes(keywords) || x.name?.toLowerCase().includes(keywords)
        )
      }
      page.total = totalData.length
      page.index = 1
      handlePaging()
    }

    const handleSizeChange = (size: number) => {
      page.size = size
      page.index = 1
      handlePaging()
      // getMaxHeight()
    }

    const handleCurrentChange = (index: number) => {
      page.index = index
      handlePaging()
    }

    const handlePaging = () => {
      tableData.splice(0)
      tableData.push(...totalData.slice((page.index - 1) * page.size, page.index * page.size))
    }

    const edit = (row: any) => {
      bus.emit('onEventMeasureDrawer', row)
    }

    onMounted(async () => {
      page.size = page.sizes[0]
      await getCategories()
      await getlist()
      getMaxHeight()
    })

    window.onresize = function () {
      getMaxHeight()
    }

    return {
      maxHeight,
      keyword,
      isVisible,
      category,
      isAllProject,
      originData,
      totalData,
      tableData,
      categories,
      page,
      handleSizeChange,
      handleCurrentChange,
      filterList,
      edit,
    }
  },
})
</script>

<style scoped lang="scss">
.pageitem {
  .page-main {
    background: #fff;
    padding: 15px;
    padding-top: 70px;
    .page-content {
      height: calc(100% - 140px);
    }
    .page-search-c {
      align-items: center;
      display: flex;
      margin-bottom: 10px;
      .el-select {
        max-width: 200px;
        margin-right: 16px;
      }
      .el-input {
        max-width: 200px;
        margin-right: 10px;
      }
    }
  }
  .icon {
    margin: 0 5px;
    cursor: pointer;
    color: #409eff;
  }
}
.el-icon-nocolor {
  margin-right: 5px;
  color: #909399;
}
.el-table {
  :deep(th.el-table__cell) {
    background-color: #f5f7fa !important;
  }
}
</style>
