<template>
    <div class="box">
        <search ref="searchRef" @search="onSearch"></search>
        <div class="table-title">
            <div>兑换记录</div>
            <el-button type="primary" @click="exportHistory"
                v-if="checkPermission('experienceCardExchangeExport')">导出</el-button>
        </div>
        <div class="content">
            <el-table :data="tableData" border style="width: 100%">
                <el-table-column prop="activityId" label="活动ID" width="100">
                </el-table-column>
                <el-table-column prop="activityName" label="活动名称" width="120">
                </el-table-column>
                <el-table-column prop="createTime" label="兑换时间" width="170">
                </el-table-column>
                <el-table-column prop="exchangeProjectId" label="兑换项目ID" width="100">
                </el-table-column>
                <el-table-column prop="exchangeProjectName" label="兑换项目名称" width="120">
                </el-table-column>
                <el-table-column prop="projectRegionName" label="项目所属区域" width="120">
                </el-table-column>
                <el-table-column prop="cardTypeId" label="卡样类型ID" width="120"></el-table-column>
                <el-table-column prop="cardValidDays" label="体验卡有效天数" width="140">
                </el-table-column>
                <el-table-column prop="cardExpiryDate" label="体验卡有效期" width="160">
                    <template #default="scope">
                        <div>{{ scope.row.cardExpiryDate?.split(' ')[0] }}</div>
                    </template>
                </el-table-column>
                <el-table-column prop="userId" label="用户ID" width="120"></el-table-column>
                <el-table-column prop="userName" label="用户名称" width="120"></el-table-column>
                <el-table-column prop="userPhone" label="用户手机号" width="120"></el-table-column>
                <el-table-column prop="usedPassword" width="200" label="所用口令">
                </el-table-column>
                <el-table-column prop="usedRedemption" label="所用兑换码" width="120"></el-table-column>
            </el-table>
            <el-pagination @size-change="handleSizeChange" @current-change="handleCurrentChange"
                :current-page="page.pageIndex" :page-sizes="[10, 20, 30, 40]" :page-size="page.pageSize"
                layout="prev, pager, next,jumper,sizes,total" :total="page.total">
            </el-pagination>
        </div>
    </div>
</template>
<script setup lang="ts">
import search from './search.vue'
import { exportBlob } from '../../util/index.js'
import { getExchangeRecordList, downloadExchangeRecord } from '@/api/experienceCard-api'
const page = reactive({
    pageIndex: 1,
    pageSize: 10,
    total: 0
})
const tableData = ref([])
const formParams = ref({})
const searchRef = ref<any>(null)
const onSearch = (v: any) => {
    formParams.value = v
    page.pageIndex = 1
    getList()
}

const getList = async () => {
    const { data } = await getExchangeRecordList({
        pageIndex: page.pageIndex,
        pageSize: page.pageSize,
        ...formParams.value
    })
    tableData.value = data.data
    page.total = data.totalCount
}
const handleSizeChange = (v: number) => {
    page.pageSize = v
    getList()
}
const handleCurrentChange = (v: number) => {
    page.pageIndex = v
    getList()
}

const exportHistory = async () => {
    // const r = await downloadExchangeRecord({
    //     ...formParams.value
    // })
    exportBlob({...formParams.value},'/api/paas-custom/experience/downloadExchangeRecord')
}
const getData = () => {
    searchRef.value.onSearch()
}
defineExpose({
    getData
})
</script>
<style scoped lang="scss">
.content {
    margin-top: 10px;
}

.table-title {
    display: flex;
    margin: 15px 0;
    align-items: center;

    div:first-child {
        font-weight: bold;
        margin-right: 15px;
    }
}
</style>