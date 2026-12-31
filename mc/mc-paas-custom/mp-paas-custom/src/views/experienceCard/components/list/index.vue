<template>
    <div class="box">
        <search @search="onSearch" :options="options"></search>
        <div class="content">
            <el-button type="primary" plain style="margin-bottom: 20px;" v-if="checkPermission('experienceCardActivityConfig')" @click="createActivity()">创建活动</el-button>
            <el-table :data="tableData" border style="width: 100%" show-overflow-tooltip>
                <el-table-column prop="id" label="活动ID" width="100">
                </el-table-column>
                <el-table-column prop="activityName" label="活动名称" width="120">
                </el-table-column>
                <el-table-column prop="createTime" label="发布时间" width="160">
                </el-table-column>
                <el-table-column label="活动有效期" width="160">
                    <template #default="scope">
                        <div style="padding: 10px 0;">
                            <div>{{ scope.row.activityStartTime }}</div>
                            <div>{{ scope.row.activityEndTime }}</div>
                        </div>
                    </template>
                </el-table-column>
                <el-table-column label="兑换模式" width="120">
                    <template #default="scope">
                        <div style="padding: 10px 0;">
                            <div>{{ scope.row.redemptionType == 1? '兑换码兑换': '口令兑换' }}</div>
                        </div>
                    </template>
                </el-table-column>
                <el-table-column prop="deployCardTypeName" label="会员卡等级名称" width="140">
                </el-table-column>
                <el-table-column prop="deployCardCount" label="体验卡投放总量" width="130">
                </el-table-column>
                <el-table-column prop="cardValidDays" label="体验卡有效期（天）" width="160">
                    <template #default="scope">
                        <div v-if="scope.row.deployCardType == 1">{{ scope.row.cardValidDays }}</div>
                        <div v-else style="padding: 10px 0;">
                            <div>{{ scope.row.cardValidStartTime }}</div>
                            <div>{{ scope.row.cardValidEndTime }}</div>
                        </div>
                    </template>
                </el-table-column>
                <el-table-column prop="exchangedCount" label="已兑换数量" width="120"></el-table-column>
                <el-table-column prop="deployProjects" label="可兑项目" width="150">
                    <template #default="scope">
                        {{scope.row.deployProjects?.map(item => item.deployProjectName).join('，')}}
                    </template>
                </el-table-column>
                <el-table-column prop="activityStatus" label="活动状态" width="100">
                    <template #default="scope">
                        <div>{{ activityStatusMap[scope.row.activityStatus] }}</div>
                    </template>
                </el-table-column>
                <el-table-column prop="updateTime" label="最后操作时间" width="200"></el-table-column>
                <el-table-column prop="updator" label="操作人" width="120"></el-table-column>
                <el-table-column label="操作" width="400" fixed="right">
                    <template #default="scope">
                        <el-button type="text" size="small" v-if="checkPermission('experienceCardActivityConfig')" @click="onPublish(scope.row)">{{
                            btnName(scope.row.activityStatus) }}</el-button>
                        <el-button type="text" size="small" style="margin-left: 0;"
                            @click="createActivity(scope.row.id)" v-if="checkPermission('experienceCardActivityConfig')">编辑</el-button>
                        <el-button type="text" size="small" style="margin-left: 0;" v-if="scope.row.activityStatus != 0"
                            @click="onCopy(scope.row)">复制链接</el-button>
                        <el-button type="text" size="small" style="margin-left: 0;" v-if="scope.row.activityStatus != 0"
                            @click="getQrcode(scope.row)">生成小程序码</el-button>
                            <!--  && checkPermission('experienceCardPasswordExport') --> 
                        <el-button type="text" size="small" style="margin-left: 0;" v-if="scope.row.activityStatus == 1 && (scope.row.redemptionType == 0 || !scope.row.redemptionType) && checkPermission('experienceCardPasswordExport')"
                            @click="getPassword(scope.row.id)">导出有效口令</el-button>
                            <!-- && checkPermission('experienceRedemptionExport') -->
                        <el-button type="text" size="small" style="margin-left: 0;" v-if="scope.row.activityStatus == 1 && scope.row.redemptionType == 1 && checkPermission('experienceRedemptionExport')"
                            @click="exportCode(scope.row)">导出兑换码</el-button>
                    </template>
                </el-table-column>

            </el-table>
            <el-pagination @size-change="handleSizeChange" @current-change="handleCurrentChange"
                :current-page="page.pageIndex" :page-sizes="[10, 20, 30, 40]" :page-size="page.pageSize"
                layout="prev, pager, next,jumper,sizes,total" :total="page.total">
            </el-pagination>
        </div>
    </div>
    <qr-code-dialog v-model="dialogVisible" ref="qrCodeRef" :mallId="currentMallId"></qr-code-dialog>
    <code-dialog v-model="codeVisible" ref="codeDialogRef" @search="onSearch"></code-dialog>
</template>
<script>
import search from './search.vue'
import { mapGetters } from 'vuex'
import { getExperienceActivityList, updateExperienceActivityStatus, downloadOffRecord, innerList } from '@/api/experienceCard-api'
import QrCodeDialog from '../qrCode/index.vue'
import CodeDialog from '../codeDialog/index.vue'
import { exportBlob } from '../../util/index.js'
let rawOptions = {}
export default {
    name: 'dyc-list',
    components: { search, QrCodeDialog, CodeDialog },
    data() {
        return {
            url: `${import.meta.env.VITE_mhost}a/custom/0/xadyc/memberExperienceCard`,
            dialogVisible: false,
            activityStatusMap: {
                0: '待发布',
                1: '启用',
                2: '停用'
            },
            tableData: [],
            options: [],
            codeVisible: false, //兑换码弹框
            page: {
                pageIndex: 1,
                pageSize: 10,
                total: 0
            },
            formParams: {},
            currentMallId: null //下载二维码的mallId
        }
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        exportCode(item){
            this.codeVisible = true
            this.$nextTick(()=>{
                this.$refs.codeDialogRef.setCode(item)
            })
        },
        async getSelectData() {
            const id = this.$route.query?.mgroupID || ''
            const { d, m } = await innerList({}, id)
            if (m === 1) {
                d.forEach(i => {
                    rawOptions[i.code] = i
                })
                this.options = d.filter(i => (i.orgType === 3 && i.parentId > 0 )).map(i => ({ label: i.name, value: i.code }))
                this.options.unshift({ label: '全部', value: '' })
            }
        },
        btnName(status) {
            if (status == 0) {
                return '发布'
            } else if (status == 1) {
                return '停用'
            } else {
                return '启用'
            }
        },
        async getPassword(id) {
            exportBlob({activityId: id },'/api/paas-custom/experience/downloadExperiencePassword')
        },
        //二维码
        getQrcode(item) {
            this.dialogVisible = true
            this.$nextTick(() => {
                if (item.deployProjects && item.deployProjects.length > 0) {
                   this.currentMallId = item.deployProjects[0]['deployProjectId']
                }
                const qrcode = `${this.url}?id=${item.id}&mallId=${this.currentMallId}`
                this.$refs.qrCodeRef.setUrl(qrcode)
            })
        },
        //发布
        async onPublish(item) {
            const { id, activityStatus } = item
            const params = {
                id
            }
            if (activityStatus == 0) {
                params.activityStatus = 1
            } else {
                params.activityStatus = activityStatus == 1 ? 2 : 1
            }
            await updateExperienceActivityStatus(params)
            this.$message.success('操作成功')
            this.getList()
        },
        async getList() {
            const { data } = await getExperienceActivityList({ ...this.page, ...this.formParams })
            this.tableData = data.data
            this.page.total = data.totalCount
        },
        createActivity(id) {
            const mgroupID = this.$route.query.mgroupID
            let params = {
                // mallid: this.mallId,
                mgroupID,
            }
            if (id) {
                params.id = id
            }
            this.$router.push({ name: 'experienceCard-addCard', query: params })
        },
        handleSizeChange(v) {
            this.page.pageSize = v
            this.getList()
        },
        handleCurrentChange(v) {
            this.page.pageIndex = v
            this.getList()
        },
        onSearch(v) {
            this.formParams = v
            this.page.pageIndex = 1
            this.getList()
        },
        //复制
        onCopy(r) {
            const mallid = r.deployProjects[0]?.deployProjectId
            const id = r.id
            const textarea = document.createElement('textarea');
            textarea.value = `${this.url}?id=${id}&mallId=${mallid}`
            document.body.appendChild(textarea);
            textarea.select();
            document.execCommand('copy');
            document.body.removeChild(textarea);
            this.$message.success('链接已复制到剪贴板');
        }
    },
    created() {
        this.getSelectData()
    }
}
</script>
<style scoped lang="scss">
.content {
    margin-top: 10px;
}
</style>