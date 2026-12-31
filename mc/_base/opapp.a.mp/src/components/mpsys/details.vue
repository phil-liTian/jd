<template>
  <el-row :gutter="24">
    <el-col :span="6" :offset="0">
      <el-input v-model="searchData" placeholder="请输入" clearable></el-input>
    </el-col>
    <el-col :span="6" :offset="0">
      <el-button type="primary" @click="getList">搜索</el-button>
    </el-col>
  </el-row>
  <el-table :data="table.data" stripe style="margin-top: 20px">
    <template v-if="props.systype === 12">
      <el-table-column prop="ID" label="编号"></el-table-column>
      <el-table-column prop="Name" label="商户名称"></el-table-column>
      <el-table-column prop="Status" label="状态">
        <template #default="{ row }">
          <span :class="StatusClass[row.Status]">{{ Status[row.Status] }}</span>
        </template>
      </el-table-column>
    </template>
    <template v-if="props.systype === 23">
      <el-table-column prop="ID" label="编号"></el-table-column>
      <el-table-column prop="Name" label="团购名称"></el-table-column>
      <el-table-column prop="CategoryName" label="团购分类"></el-table-column>
      <el-table-column prop="Type" label="团购类型"></el-table-column>
      <el-table-column prop="Price" label="团购价"></el-table-column>
      <el-table-column prop="Stock" label="当前库存"></el-table-column>
      <el-table-column prop="StartTime" label="团购时间" width="170">
        <template #default="{ row }">
          <span>{{ `${row.StartTime} ${row.EndTime}` }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="UpdateTime" label="最后修改" width="170">
        <template #default="{ row }">
          <span>{{ `${row.UpdateTime}, ${row.Updator}` }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="Status" label="状态">
        <template #default="{ row }">
          <span :class="StatusClass[row.Status]">{{ Status[row.Status] }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="ShelfStatus" label="上下架">
        <template #default="{ row }">
          <span>{{ ShelfStatus[row.ShelfStatus] }}</span>
        </template>
      </el-table-column>
    </template>
    <template v-if="props.systype === 33">
      <el-table-column prop="ID" label="编号"></el-table-column>
      <el-table-column prop="Name" label="优惠名称"></el-table-column>
      <el-table-column prop="StartTime" label="优惠时间" width="170">
        <template #default="{ row }">
          <span>{{ `${row.StartTime} ${row.EndTime}` }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="ShowStartTime" label="展示时间" width="170">
        <template #default="{ row }">
          <span>{{ `${row.ShowStartTime || ''} ${row.ShowEndTime || ''}` }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="UpdateTime" label="最后修改" width="170">
        <template #default="{ row }">
          <span>{{ `${row.UpdateTime}, ${row.Updator}` }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="Status" label="状态">
        <template #default="{ row }">
          <span :class="StatusClass[row.Status]">{{ Status[row.Status] }}</span>
        </template>
      </el-table-column>
    </template>
    <template v-if="props.systype === 43">
      <el-table-column prop="ID" label="编号"></el-table-column>
      <el-table-column prop="Name" label="活动名称"></el-table-column>
      <el-table-column prop="StartTime" label="活动时间" width="170">
        <template #default="{ row }">
          <span>{{ `${row.StartTime} ${row.EndTime}` }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="ShowStartTime" label="展示时间" width="170">
        <template #default="{ row }">
          <span>{{ `${row.ShowStartTime || ''} ${row.ShowEndTime || ''}` }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="IsNeedSign" label="需报名">
        <template #default="{ row }">
          <span>{{ row.IsNeedSign ? '是' : '否' }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="UpdateTime" label="最后修改" width="170">
        <template #default="{ row }">
          <span>{{ `${row.UpdateTime}, ${row.Updator}` }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="Status" label="状态">
        <template #default="{ row }">
          <span :class="StatusClass[row.Status]">{{ Status[row.Status] }}</span>
        </template>
      </el-table-column>
    </template>
    <template v-if="props.systype === 52">
      <el-table-column prop="ID" label="编号"></el-table-column>
      <el-table-column prop="Name" label="商户名称"></el-table-column>
      <el-table-column prop="CommercialTypeName" label="业态"></el-table-column>
      <el-table-column prop="CommercialTypeName" label="楼层/铺位号">
        <template #default="{ row }">
          <p v-for="item in row.ShopFloorList" :key="item.FloorID">{{ item.FloorName }}<span v-if="item.DoorNo">/</span>{{ item.DoorNo }}</p>
        </template>
      </el-table-column>
      <el-table-column prop="Logo" label="Logo">
        <template #default="{ row }">
          <img :src="formatImgUrl(row.Logo, 50, 50)" v-if="row.Logo" />
        </template>
      </el-table-column>
      <el-table-column prop="Status" label="状态">
        <template #default="{ row }">
          <span :class="StatusClass[row.Status]">{{ Status[row.Status] }}</span>
        </template>
      </el-table-column>
    </template>
    <el-table-column prop="" label="操作" fixed="right">
      <template #default="{ row }">
        <el-button type="primary" link @click="selectHandle(row)">选择</el-button>
      </template>
    </el-table-column>
  </el-table>
  <el-pagination layout="total, prev, pager, next, jumper" :total="table.total" @current-change="handleCurrentChange" />
</template>

<script setup>
import { ref, reactive, defineProps, onMounted, defineEmits } from 'vue'
import { SysfunctionList } from '@/api/weixin/articleTemplate'
import { formatImgUrl } from '@/utils/img'
const Status = {
  1: '启用',
  0: '禁用',
  '-1': '删除',
}

const StatusClass = {
  1: 'status-green',
  0: 'status-orange',
  '-1': 'status-red',
}

const ShelfStatus = {
  1: '上架',
  0: '下架',
}
const emits = defineEmits(['getSelectData'])
const props = defineProps(['mallId', 'systype'])
const searchData = ref('')
const table = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  total: 0,
})
const handleCurrentChange = (val) => {
  table.pageIndex = val
  getList()
}
const getList = async () => {
  const res = await SysfunctionList({
    keyword: searchData.value,
    mallId: props.mallId,
    pageIndex: table.pageIndex,
    pageSize: table.pageSize,
    type: props.systype,
  })
  if (res) {
    table.data = res.DataList
    table.total = res.TotalCount
  }
}

const selectHandle = (row) => {
  emits('getSelectData', row)
}
onMounted(() => {
  getList()
})
</script>
