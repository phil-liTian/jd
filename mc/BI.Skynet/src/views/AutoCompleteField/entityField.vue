<template>
  <div>
    <div class="page-search-c">
      <el-select filterable v-model.trim="entitySelect" @change="getlist" placeholder="请选择">
        <el-option v-for="item in categoryList" :key="item.name" :label="item.desc" :value="item.name"> </el-option>
      </el-select>
      <el-select clearable v-model="isVisible" filterable @change="filterList" placeholder="是否可见">
        <el-option label="可见" :value="true" key="1"> </el-option>
        <el-option label="不可见" :value="false" key="2"> </el-option>
      </el-select>
      <el-input v-model="keyword" autofocus @input="filterList" clearable placeholder="请输入关键字"></el-input>
    </div>
    <div class="page-content">
      <el-table :data="tableData" :max-height="maxHeight" :key="key" border style="width: 100%">
        <el-table-column prop="id" label="ID" width="120"> </el-table-column>
        <el-table-column prop="bizField" label="字段名称"> </el-table-column>
        <el-table-column prop="nameZh" label="中文描述"> </el-table-column>
        <el-table-column prop="expressionBiz" label="是否可见">
          <template #default="scope">
            {{ scope.row.isVisible ? '是' : '否' }}
          </template>
        </el-table-column>
        <el-table-column fixed="right" label="联想状态" width="100">
          <template #default="scope">
            <el-tooltip
              v-if="scope.row.config.status == 4 || scope.row.config.status == 0"
              class="item"
              effect="dark"
              :content="scope.row.config.remark"
              placement="top">
              <span :style="getStatusColor(scope.row.config.status)"
                >{{ scope.row.config.statustext }} <i class="el-icon-question"
              /></span>
            </el-tooltip>
            <span v-else :style="getStatusColor(scope.row.config.status)"> {{ scope.row.config.statustext }}</span>
          </template>
        </el-table-column>

        <el-table-column fixed="right" label="操作" v-if="$commJS._point('autoCompleteField_manage')" width="180">
          <template #default="scope">
            <div style="display: flex">
              <el-button type="text" v-if="scope.row.config.status == 1" @click="enableauto(scope.row)"
                >开启联想</el-button
              >
              <autocompleteConfig
                :config="scope.row.config"
                @save="loadConfigs"
                v-else-if="scope.row.config.status >= 3" />
              <el-button type="text" v-if="scope.row.config.status == 3" @click="sync(scope.row)">同步</el-button>
            </div>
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
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, reactive, onMounted } from 'vue'
import { getEntityCategories, getEntityFields, getConfigs, configure, syncData } from '@/api/autoCompleteField'
import autocompleteConfig from './autocompleteConfig.vue'
import { ElMessage, ElMessageBox, ElTreeV2, ElLoading } from 'element-plus'
export default defineComponent({
  name: 'EntityFields',
  components: { autocompleteConfig },
  setup() {
    let isVisible = ref()
    let maxHeight = ref(0)
    let keyword = ref('')
    let entitySelect = ref()
    let key = ref(0)
    let categoryList: any = reactive([])
    let originData: any = reactive([])
    let totalData: any = reactive([])
    let tableData: any = reactive([])
    let getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      maxHeight.value = height - 350
    }

    let page = reactive({
      sizes: [10, 20, 30, 50, 100],
      size: 0,
      index: 1,
      total: 0,
    })
    const statusjson: any = {
      0: '不支持',
      1: '未开启',
      2: '开启中',
      3: '已开启',
      4: '开启失败',
    }
    const getStatusColor = (status: any) => {
      if (status == 3) return { color: '#67c23a' }
      if (status == 4) return { color: 'red' }
    }
    const excludeField = (code: any) => {
      let excludeCodes = [
        'event_id',
        'user_id',
        '_uid',
        'order_id',
        'mobile',
        'time',
        'year',
        'month',
        'week',
        'day',
        'hour',
        'ts',
        'dt',
      ] //不支持配置
      return code.endsWith('_mid') || excludeCodes.includes(code)
    }
    const loadConfigs = async () => {
      let configs: any = await getConfigs('entity')
      originData.forEach((x: any) => {
        let key = `${x.entity}~${x.bizField}`
        let config = configs.find((c: any) => c.key == key)
        x.config = config || {
          entity: x.entity,
          field: x.bizField,
          category: 'entity',
          excludeValues: [],
          unionValues: [],
          status: 1,
        }
        if (x.hasEnum) {
          x.config.status = 3
        }
        x.config.excludeValues = x.config.excludeValues || []
        x.config.unionValues = x.config.unionValues || []
        x.config.statustext = statusjson[x.config.status]
      })
      key.value += 1
    }
    const sync = async (row: any) => {
      if (row.hasEnum) {
        ElMessage.success('数据同步请求已提交，请稍后!')
        return
      }
      let param = {
        entity: row.entity,
        field: row.bizField,
        category: 'entity',
      }
      await syncData(param)
      ElMessage.success('数据同步请求已提交，请稍后!')
    }
    const enableauto = async (row: any) => {
      let param = {
        field: row.config.field,
        entity: row.config.entity,
        category: row.config.category,
        status: 2,
      }
      await configure(param)
      await loadConfigs()
      ElMessage.success('联想开启中，请耐心等待!')
    }
    const getCategories = async () => {
      let res: any = await getEntityCategories()
      categoryList.push(...res)
      entitySelect.value = res[0].name
    }

    const getlist = async () => {
      let res: any = await getEntityFields(entitySelect.value)
      res = res.filter((x: any) => !excludeField(x.bizField))
      originData = [...res]
      totalData = [...res]
      page.index = 0
      page.total = totalData.length
      await loadConfigs()
      filterList()
    }

    const filterList = () => {
      totalData = [...originData]
      if (keyword.value && keyword.value.length > 0) {
        const keywords = keyword.value.toLowerCase().trim()
        totalData = totalData.filter(
          (x: any) =>
            x.id.toString().includes(keyword.value) ||
            x.nameZh?.toLowerCase().includes(keywords) ||
            x.bizField?.toLowerCase().includes(keywords)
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
    }
    const handleCurrentChange = (index: number) => {
      page.index = index
      handlePaging()
    }
    const handlePaging = () => {
      tableData.splice(0)
      tableData.push(...totalData.slice((page.index - 1) * page.size, page.index * page.size))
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
      categoryList,
      entitySelect,
      maxHeight,
      keyword,
      originData,
      totalData,
      tableData,
      page,
      handleSizeChange,
      handleCurrentChange,
      filterList,
      getlist,
      isVisible,
      getCategories,
      getStatusColor,
      loadConfigs,
      sync,
      enableauto,
      key,
    }
  },
})
</script>

<style scoped lang="scss">
.pageitem {
  .page-main {
    height: 100%;
    background: #fff;
    padding: 15px;
    padding-top: 70px;
    .page-content {
      height: calc(100% - 140px);
    }
    .page-search-c {
      align-items: center;
      justify-content: flex-end;
      display: flex;
      margin-bottom: 10px;
      .el-select {
        max-width: 200px;
        margin-right: 10px;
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
</style>
