<template>
  <div>
    <div class="dialog-search-box">
      <el-form ref="form" size="large" class="mg-b-20" label-width="100px">
        <el-row :gutter="24" class="mg-b-10">
          <el-col :span="8">
            <el-form-item label="团购名称">
              <el-input v-model.trim="searchData.keyword" placeholder="请输入" clearable></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="分类">
              <el-select v-model="searchData.categoryId" filterable clearable placeholder="请选择" class="mg-l-10">
                <el-option
                  v-for="item in cateGoryData"
                  :key="item.ID"
                  :label="item.Name"
                  :value="item.ID"
                  :class="item.Level == 1 ? 'select-c-title' : 'select-c-context'"
                >
                </el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="团购类型">
              <el-select v-model="searchData.dataType" filterable clearable placeholder="请选择" class="mg-l-10">
                <el-option label="团购" :value="1"> </el-option>
                <el-option label="拼团" :value="2" v-if="mSysfunction.activityRuleId == activityRuleIdP || mSysfunction.gLimitedRuleId === gLimitedRuleIdP"> </el-option>
                <el-option label="秒杀" :value="3"> </el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item>
              <el-button size="middle" type="primary" round @click="searchHandle">搜索</el-button>
            </el-form-item>
          </el-col>
        </el-row>
      </el-form>
    </div>
    <div class="dialog-result-box">
      <el-table
        v-loading="table.loading"
        :data="table.data"
        ref="multipleTable"
        stripe
        @select="selectHandle"
        @select-all="selectAllHandle"
        @selection-change="handleSelectionChange"
      >
        <el-table-column type="selection" width="55" :selectable="selectableHandle"> </el-table-column>
        <el-table-column prop="ID" label="编号" width="80"></el-table-column>
        <el-table-column prop="Name" label="团购名称" width="180"></el-table-column>
        <el-table-column prop="CategoryName" label="团购分类" width="100"></el-table-column>
        <el-table-column prop="Type" label="团购类型" width="100"></el-table-column>
        <el-table-column prop="Price" label="团购价" width="100"></el-table-column>
        <el-table-column prop="Stock" label="当前库存" width="100"></el-table-column>
        <el-table-column label="团购时间" width="180">
          <template v-slot="{ row }">
            <p>{{ row.StartTime }}</p>
            <p>{{ row.EndTime }}</p>
          </template>
        </el-table-column>
        <el-table-column prop="UpdateTime" label="最后修改" width="200">
          <template v-slot="{ row }">
            <span>{{ row.UpdateTime }}</span> <span v-if="row.Updator">,{{ row.Updator }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="Name" label="状态" width="80">
          <template v-slot="{ row }">
            <span :class="StatusClass[row.Status]">{{ Status[row.Status] }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="Name" label="上下架" width="80">
          <template v-slot="{ row }">
            {{ ShelfStatus[row.ShelfStatus] }}
          </template>
        </el-table-column>
      </el-table>
    </div>
    <div class="dialog-pagination-box">
      <el-pagination
        v-show="table.total > 0"
        :total="table.total"
        :current-page="page.pageIndex"
        :page-size="page.pageSize"
        layout="total, prev, pager, next, jumper"
        @current-change="paginationFunc"
      ></el-pagination>
    </div>
  </div>
</template>
<script lang="ts">
import { defineComponent, ref, reactive, onMounted } from 'vue'
import { useStore } from 'vuex'
import _ from 'lodash'
import { getCategory, getDetail, activityGoodsCheckList } from '@/api/market'
import { Status, StatusClass, ShelfStatus, mSysfunction, sortCateGory } from '@/utils/tuan'
interface suobject {
  [propName: number]: any[]
}
export default defineComponent({
  //团购详情
  name: 'TuanDetail',
  props: {
    selectedData: {
      type: Array,
      default: () => [],
    },
    activityRuleId: {
      type: Number,
      default: 0,
    },
    gLimitedRuleId: {
      type: Number,
      default: 0,
    },
  },
  setup(props) {
    const store = useStore()
    let selectedData = ref(props.selectedData)
    let activityRuleIdP = ref(props.activityRuleId)
    let gLimitedRuleIdP = ref(props.activityRuleId)
    //存储已经选中要删除的数据
    let deleteData = ref([])
    let originselected = selectedData.value && selectedData.value.length ? selectedData.value.map((item: any) => item.goodsId) : []

    let searchData = reactive({
      keyword: '',
      categoryId: '',
      dataType: '',
    })
    let cateGoryData = ref([])
    let table = reactive({
      loading: true,
      data: [],
      total: 0,
    })
    let page = reactive({
      pageIndex: 1,
      pageSize: 6,
    })

    let selectedValue = ref([])
    let checkedgoods: any = ref([])

    let initdata = _.cloneDeep(selectedData.value)
    if (initdata) {
      initdata.forEach((item: any) => {
        item.ID = item.goodsId
        delete item.goodsId
      })
    }

    ;(selectedValue as any).value = initdata

    let o: suobject = {}
    let selectedO = reactive(o)

    let multipleTable = ref(null)

    let loadCateGory = async () => {
      let mallID = store.getters.mallId
      let res: any = await getCategory({ mallID, mSysfunction: mSysfunction.MallGrouponCategory })
      let data = res?.d
      ;(cateGoryData as any).value = sortCateGory(data)
    }

    let getListDetail = async () => {
      let mallId = store.getters.mallId
      let type = 23
      let dataType = searchData.dataType
      dataType = !dataType && activityRuleIdP.value == mSysfunction.pGroupActivityRuleId ? '13' : dataType
      let submitdata = { ...searchData, ...page, type, mallId, dataType }
      table.loading = true
      let res: any = await getDetail(submitdata)
      let data = res.d?.DataList || []
      let goodsList = data.map((item: any) => item.ID)

      table.total = res.d?.TotalCount
      table.data = data || []
      table.loading = false

      if (!goodsList || !goodsList.length) {
        return
      }

      let checkeddata = { mallId, goodsList, activityRuleId: activityRuleIdP.value, businessType: mSysfunction.businessType }
      let checkedresult: any = await activityGoodsCheckList(checkeddata)
      let goodsarr = checkedresult.d || []
      let checkedarr = goodsarr.filter((item: any) => item.isActivityGoods) || []
      let goodsid = checkedarr.map((item: any) => item.goodsId)
      checkedgoods.value = goodsid.filter((item: any) => !originselected.includes(item))
    }

    let searchHandle = async () => {
      page.pageIndex = 1
      await getListDetail()
      initSelectHandle()
    }

    let paginationFunc = async (cur: number) => {
      page.pageIndex = cur
      await getListDetail()
      initSelectHandle()
    }

    let handleSelectionChange = (val = []) => {}

    let selectHandle = (sel: any, row: any) => {
      let arr = sel.filter((item: any) => item)
      //记录每页选中的数据
      let pagenum: number = page.pageIndex
      //单个是否选中
      let selected = sel.length && sel.indexOf(row) !== -1
      let goodid: number = row.ID
      let isHasO = originselected.includes(goodid)
      let isHasD = (deleteData.value as any).includes(goodid)

      if (!selected && isHasO) {
        ;(deleteData.value as any).push(goodid)
      }

      if (selected && isHasD) {
        _.remove(deleteData.value, function (value: number) {
          return value == goodid
        })
      }

      selectedO[pagenum] = [...arr]
      let arr2 = Object.values(selectedO)
      arr2 = arr2.reduce((total, item) => total.concat(item), [])
      ;(selectedValue as any).value = arr2
    }

    let selectAllHandle = (sel: any) => {
      let arr = sel.filter((item: any) => item)
      //记录每页选中的数据
      let pagenum: number = page.pageIndex

      if (!arr.length) {
        let darr = selectedO[pagenum]
        darr.forEach((item: any) => {
          if (originselected.includes(item.ID)) {
            ;(deleteData.value as any).push(item.ID)
          }
        })
      } else {
        let darr = selectedO[pagenum]
        darr.forEach((item: any) => {
          if ((deleteData.value as any).includes(item.ID)) {
            _.remove(deleteData.value, function (value: number) {
              return value == item.ID
            })
          }
        })
      }
      selectedO[pagenum] = [...arr]
      let arr2 = Object.values(selectedO)
      arr2 = arr2.reduce((total, item) => total.concat(item), [])
      ;(selectedValue as any).value = arr2
    }

    let initSelectHandle = () => {
      let pagenum: number = page.pageIndex
      let data = table.data
      // 选中的商品id都找出来(不包括已经标记为isDelete 1的)
      let goodidsarr: any[] =
        selectedValue.value && selectedValue.value
          ? selectedValue.value.map((item: any) => {
              if (item.isDelete != 1) {
                return item.ID
              }
            })
          : []

      //选中的商品在每页table.data中的索引
      let indexarr: any[] =
        data && data.length
          ? data.map((item: any, index: number) => {
              if (goodidsarr.includes(item.ID)) return index
            })
          : []

      let itemarr: any[] = data.filter((item: any) => {
        return goodidsarr.includes(item.ID)
      })

      selectedO[pagenum] = [...itemarr]

      //根据索引找到table.data里的数据选中
      if (indexarr.length) {
        indexarr.forEach((val) => {
          ;(multipleTable as any).value.toggleRowSelection(data[val])
        })
      }
    }

    let selectableHandle = (row: any) => {
      return !checkedgoods.value.includes(row.ID)
    }
    onMounted(async () => {
      loadCateGory()
      await getListDetail()
      initSelectHandle()
    })

    return {
      activityRuleIdP,
      gLimitedRuleIdP,
      mSysfunction,
      searchData,
      cateGoryData,
      table,
      page,
      Status,
      StatusClass,
      ShelfStatus,
      deleteData,
      selectedValue,
      selectedO,
      searchHandle,
      paginationFunc,
      handleSelectionChange,
      multipleTable,
      initSelectHandle,
      selectHandle,
      selectAllHandle,
      checkedgoods,
      originselected,
      selectableHandle,
    }
  },
})
</script>
