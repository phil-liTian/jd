<template>
  <div>
    <div class="page-search-c">
      <div class="dis_flex">
        <el-select size="large" clearable v-model="isVisible" filterable @change="filterEvents" placeholder="是否可见">
          <el-option label="可见" :value="true" key="1"> </el-option>
          <el-option label="不可见" :value="false" key="2"> </el-option>
        </el-select>
        <el-input class="input_round" size="large" v-model="keyword" autofocus @input="filterList" clearable placeholder="请输入关键字"></el-input>
      </div>
      <el-button type="primary" round size="large" @click="edit('')">+新建指标</el-button>
    </div>
    <div class="page-content">
      <el-table :data="tableData" :max-height="maxHeight" border style="width: 100%">
        <el-table-column prop="entity" label="所属实体" width="120"> </el-table-column>
        <el-table-column prop="name" label="指标名称" min-width="200">
          <template #default="scope">
            <div class="dis_flex">
              <el-icon class="el-icon-nocolor">
                <i v-if="scope.row.isVisible" class="iconfont icon-xianshi"></i>
                <i v-else class="iconfont icon-yincang"></i>
              </el-icon>
              <span>{{ scope.row.name }}</span>
            </div>
          </template>
        </el-table-column>
        <el-table-column prop="nameZh" label="中文描述" width="180"> </el-table-column>
        <el-table-column prop="expressionBiz" label="指标定义" min-width="300"> </el-table-column>
        <el-table-column prop="description" label="备注说明" min-width="200"> </el-table-column>
        <el-table-column prop="position" label="显示顺序" width="120"> </el-table-column>

        <el-table-column fixed="right" label="操作" width="80">
          <template #default="scope">
            <el-button v-if="$commJS._point('index_manage')" type="text" @click="edit(scope.row)">编辑</el-button>
            <!-- <el-icon class="color_hign">
              <EditPen @click="edit(scope.row)" />
            </el-icon> -->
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
      <Measuredrawer v-if="measuredrawerVisible" :entituActors="entituActors" :edititem="edititem" @close="measuredrawerVisible = false" @submit="submit" />
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, reactive, onMounted } from 'vue'
import _ from 'lodash'
import { getEntityActors, getEntityCommonMeasure } from '@/api/measure'
import Measuredrawer from './drawer.vue'
export default defineComponent({
  name: 'EventMeasureManage',
  components: { Measuredrawer },
  setup() {
    let maxHeight = ref(0)
    let keyword = ref('')
    let originData: any = reactive([])
    let totalData: any = reactive([])
    let tableData: any = reactive([])
    let getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      maxHeight.value = height - 330
    }

    const entituActors: any = ref([])
    // 获取实体列表
    getEntityActors().then((v) => {
      entituActors.value = v
    })

    let page = reactive({
      sizes: [10, 20, 30, 50, 100],
      size: 0,
      index: 1,
      total: 0,
    })
    const getlist = async () => {
      let res: any = await getEntityCommonMeasure()
      res = res.filter((x: any) => x.id != 1)
      originData = [...res]
      totalData = [...res]
      page.total = totalData.length
      handlePaging()
    }

    const filterList = () => {
      totalData = [...originData]
      if (keyword.value && keyword.value.length > 0) {
        const keywords = keyword.value.toLowerCase().trim()
        totalData = totalData.filter(
          (x: any) => x.id.toString().includes(keyword.value) || x.nameZh?.toLowerCase().includes(keywords) || x.name?.toLowerCase().includes(keywords)
        )
      }
      if (isVisible.value || isVisible.value === false) {
        totalData = totalData.filter((x: any) => x.isVisible == isVisible.value)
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

    const isVisible = ref()
    const filterEvents = () => {
      filterList()
    }

    const measuredrawerVisible = ref(false)
    const edititem = ref({})
    const edit = (row?: any) => {
      if (row) {
        edititem.value = _.cloneDeep(row)
      } else {
        edititem.value = {}
      }
      measuredrawerVisible.value = true
    }

    const submit = async () => {
      measuredrawerVisible.value = false
      await getlist()
    }

    onMounted(async () => {
      page.size = page.sizes[0]
      await getlist()
      getMaxHeight()
    })

    window.onresize = function () {
      getMaxHeight()
    }

    return {
      maxHeight,
      keyword,
      originData,
      totalData,
      tableData,
      page,
      measuredrawerVisible,
      edititem,
      entituActors,
      handleSizeChange,
      handleCurrentChange,
      filterList,
      edit,
      submit,
      isVisible,
      filterEvents,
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
      justify-content: space-between;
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
