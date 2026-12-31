<template>
  <div class="pageitem">
    <div class="page-top dis_flex">
      <h2>数据同步管理</h2>
    </div>
    <div class="page-main">
      <el-tabs v-model="activeName" @tab-click="handleClick">
        <el-tab-pane label="CRM数据" name="CRM"></el-tab-pane>
        <el-tab-pane label="清零积分数据" name="BONUS"></el-tab-pane>
      </el-tabs>
      <div class="page-search-c">
        <el-select v-model="synchroSelect" clearable placeholder="同步方式" @change="searchsynchro">
          <el-option v-for="item in synchroList" :key="item.value" :label="item.value" :value="item.value"> </el-option>
        </el-select>
        <el-input v-model="keyword" autofocus placeholder="请输入关键字" @input="searchsynchro"></el-input>
      </div>
      <div class="page-content" :key="tableKey">
        <el-table :data="showTableData" :max-height="maxHeight" border style="width: 100%">
          <el-table-column prop="mallID" label="商场ID" width="180"> </el-table-column>
          <el-table-column prop="mallName" label="商场名称"> </el-table-column>
          <el-table-column v-if="activeName == 'CRM'" prop="importSourceMode" label="同步方式"> </el-table-column>
          <el-table-column v-if="activeName == 'BONUS'" prop="bonusDataImportSourceMode" label="同步方式">
          </el-table-column>
          <el-table-column v-if="activeName == 'CRM'" prop="updateUserName" label="更新人" width="190">
          </el-table-column>
          <el-table-column v-if="activeName == 'CRM'" prop="updateTime" label="更新时间" width="190"> </el-table-column>

          <el-table-column v-if="activeName == 'BONUS'" prop="bdsUpdater" label="更新人" width="190"> </el-table-column>
          <el-table-column v-if="activeName == 'BONUS'" prop="bdsUpdateTime" label="更新时间" width="190">
          </el-table-column>

          <el-table-column v-if="$commJS._point('importSource_manage')" fixed="right" label="操作" width="120">
            <template #default="scope">
              <el-icon class="color_hign"><EditPen @click="edit(scope.row)" /></el-icon>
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
          :total="page.total"
        >
        </el-pagination>
      </div>
    </div>
    <el-drawer title="数据同步管理" v-model="drawer" direction="rtl" @close="cancel" :destroy-on-close="true">
      <div class="drawer-main">
        <el-form label-width="90px">
          <el-form-item label="Mall ID：">
            <span>{{ edititem.mallID }}</span>
          </el-form-item>
          <el-form-item label="商场名称：">
            <span>{{ edititem.mallName }}</span>
          </el-form-item>
          <el-form-item v-if="activeName == 'CRM'" label="同步方式：">
            <el-radio
              v-for="mode in crmImportSourceModes.modes"
              v-model="radiovalue"
              :key="mode"
              :label="mode"
              :value="mode"
            />
          </el-form-item>
          <el-form-item v-if="activeName == 'BONUS'" label="同步方式：">
            <el-radio
              v-for="mode in pointImportSourceModes.modes"
              v-model="radiovalue"
              :key="mode"
              :label="mode"
              :value="mode"
            />
          </el-form-item>
        </el-form>
      </div>
      <div class="footbtns">
        <el-button class="cancel" @click="cancel">取 消</el-button>
        <el-button type="primary" @click="submit">保 存</el-button>
      </div>
    </el-drawer>
  </div>
</template>

<script lang="ts">
import { defineComponent, ref, reactive, onMounted } from 'vue'
import { getProjectGroupToMallList, putProjectGroupToMall } from '@/api/elseapi'

export default defineComponent({
  name: 'Synchro',
  setup() {
    let activeName = ref('CRM')
    let tableKey = ref(0)
    let maxHeight = ref(0)
    let crmImportSourceModes = reactive({
      modes: ['MP', 'DP', 'DP3'],
      default: 'MP',
    })
    let pointImportSourceModes = reactive({
      modes: ['DP', 'DP3'],
      default: 'DP',
    })
    let getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      maxHeight.value = height - 230
    }

    let synchroSelect = ref('')
    let synchroList = [
      {
        value: 'MP',
      },
      {
        value: 'DP',
      },
      {
        value: 'DP3',
      },
    ]
    let keyword = ref('')
    const searchsynchro = () => {
      let filterData = []
      if (synchroSelect.value.length > 0) {
        filterData =
          activeName.value == 'CRM'
            ? originData.value.filter((x: any) => x.importSourceMode === synchroSelect.value)
            : originData.value.filter((x: any) => x.bonusDataImportSourceMode === synchroSelect.value)
      } else {
        filterData = originData.value
      }
      if (keyword.value.length > 0) {
        totalData.value = filterData.filter(
          (x: any) => x.mallID?.toString().includes(keyword.value) || x.mallName?.includes(keyword.value)
        )
      } else {
        totalData.value = filterData
      }
      page.total = totalData.value.length
      page.index = 1
      handlePaging()
    }

    const getlist = async () => {
      let res = (await getProjectGroupToMallList()) as any
      originData.value = res
      totalData.value = res
      page.total = totalData.value.length
      searchsynchro()
    }

    let originData = ref([{}])
    let totalData = ref([{}])
    let showTableData = ref([{}])
    let page = reactive({
      sizes: [10, 20, 30, 50, 100],
      size: 0,
      index: 1,
      total: 0,
    })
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
      showTableData.value = totalData.value.slice((page.index - 1) * page.size, page.index * page.size)
    }

    let drawer = ref(false)
    let radiovalue = ref('')
    let edititem: any = ref()
    const edit = (item: any) => {
      radiovalue.value = activeName.value == 'CRM' ? item.importSourceMode : item.bonusDataImportSourceMode
      edititem.value = item
      drawer.value = true
    }
    const cancel = () => {
      drawer.value = false
    }
    const submit = () => {
      const param = {
        importSourceMode: radiovalue.value,
        mallID: edititem.value.mallID,
        category: activeName.value,
      }
      putProjectGroupToMall(param).then(() => {
        drawer.value = false
        getlist()
      })
    }

    const handleClick = async (tab: any, event: any) => {
      tableKey.value++
      page.index = 1
      page.total = 0
      getlist()
    }

    onMounted(async () => {
      page.size = page.sizes[1]
      await getlist()
      getMaxHeight()
    })

    window.onresize = function () {
      getMaxHeight()
    }

    return {
      crmImportSourceModes,
      pointImportSourceModes,
      tableKey,
      activeName,
      handleClick,
      maxHeight,
      synchroSelect,
      synchroList,
      keyword,
      searchsynchro,
      showTableData,
      page,
      handleSizeChange,
      handleCurrentChange,
      drawer,
      radiovalue,
      edititem,
      edit,
      cancel,
      submit,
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
      margin-bottom: 16px;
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
</style>
