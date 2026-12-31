<template>
    <div style="padding-left: 20px;margin-bottom: 20px;">
        <el-button type="primary" @click="onShow('add')">添加口令</el-button>
        <el-table :data="tableData" border style="width: 100%;margin-top:15px">
            <el-table-column prop="id" label="口令编号" width="100">
            </el-table-column>
            <el-table-column prop="passwordContent" label="口令内容">
            </el-table-column>
            <el-table-column prop="times" label="口令有效时段" width="160">
                <template #default="scope">
                    <div>{{ scope.row.effectiveStartTime }}</div>
                    <div>{{ scope.row.effectiveEndTime }}</div>
                </template>
            </el-table-column>
            <el-table-column prop="passwordStatus" label="口令状态" width="100">
                <template #default="scope">
                    <div>{{ getPasswordStatus(scope.row.passwordStatus) }}</div>
                </template>
            </el-table-column>
            <el-table-column prop="publishStatus" label="发布状态" width="100">
                <template #default="scope">
                    <div>{{ getPublishStatus(scope.row.publishStatus) }}</div>
                </template>
            </el-table-column>
            <el-table-column label="操作" width="200">
                <template #default="scope">
                    <el-button type="text" size="small" @click="onShow('update', scope.row)">编辑</el-button>
                    <el-button type="text" size="small" @click="changeStatus(scope.row.id,scope.row.publishStatus === 1 ? 2 : 1)">{{ scope.row.publishStatus
                        == 1 ? '启用' : '禁用' }}</el-button>
                    <el-popconfirm title="确认删除吗？" placement="top-start" @confirm="changeStatus(scope.row.id,-1)">
                        <template #reference>
                            <el-button type="text" size="small">删除</el-button>
                        </template>
                    </el-popconfirm>

                </template>
            </el-table-column>
        </el-table>
        <div style="display: flex;flex-direction: row-reverse;">
            <el-pagination layout="prev, pager, next" :total="page.total" />
        </div>
        <!-- 弹窗 -->
        <el-dialog :title="modelStatus === 'add' ? '新增口令' : '编辑口令'" v-model="dialogVisible" width="60%"
            :before-close="onClose" destroy-on-close>
            <el-form label-width="180px" :model="form" :rules="rules" ref="formRef">
                <el-form-item label="口令内容" prop="passwordContent">
                    <el-input v-model="form.passwordContent" style="width: 300px;" :maxlength="30"
                        show-word-limit></el-input>
                </el-form-item>
                <el-form-item label="口令有效时间" prop="effectiveStartTime">
                    <el-date-picker v-model="times" type="datetimerange" range-separator="至" start-placeholder="开始日期"
                        end-placeholder="结束日期" value-format="YYYY-MM-DD HH:mm:ss" format="YYYY-MM-DD HH:mm:ss"
                        :default-time="[new Date().setHours(0, 0, 0, 0), new Date().setHours(23, 59, 59, 0)]"
                        @change="timeChange">
                    </el-date-picker>
                </el-form-item>
            </el-form>
            <template #footer>
                <el-button @click="onClose">取 消</el-button>
                <el-button type="primary" @click="onSave">保 存</el-button>
            </template>
        </el-dialog>
    </div>
</template>
<script setup lang="ts">
import { ElMessage } from 'element-plus'
import { saveExperiencePassword, getExperiencePasswordList, operateExperiencePassword } from '@/api/experienceCard-api'
const passwordStatusMap = {
    1: '待生效',
    2: '生效中',
    3: '已过期'
} as Record<string, string>
const publishStatusMap = {
    1: '禁用',
    2: '启用',
    '-1': '删除'
} as Record<string, string>

const getPasswordStatus = (val: unknown) => passwordStatusMap[String(val)] ?? ''
const getPublishStatus = (val: unknown) => publishStatusMap[String(val)] ?? ''
const modelStatus = ref('add')
const rawForm = {
    passwordContent: '',
    effectiveStartTime: '',
    effectiveEndTime: '',
    id: 0,
}
const { activityId, activityName } = defineProps({
    activityId: {
        type: Number,
        required: true,
        default: 0
    },
    activityName: {
        type: String,
        required: true,
        default: ''
    }
})
const tableData = ref([])
const dialogVisible = ref(false)
const form = ref({ ...rawForm })
const formRef = ref()
const times = ref<string[]>([])
const rules = {
    passwordContent: [{ required: true, message: '请输入口令内容', trigger: 'blur' }],
    effectiveStartTime: [{ required: true, message: '请选择口令有效时间', trigger: 'blur' }]
}
const page = ref({
    pageIndex: 1,
    pageSize: 10,
    total: 0
})
const onClose = () => {
    dialogVisible.value = false
}
const onShow = (status: string, item?: any) => {
    if (status === 'update') {
        form.value = { ...item }
        times.value = [item.effectiveStartTime, item.effectiveEndTime]
    } else {
        form.value = { ...rawForm }
        times.value = []
    }
    modelStatus.value = status
    dialogVisible.value = true
}

const timeChange = (val: [string, string]) => {
    if (!val || val.length < 2) {
        form.value.effectiveStartTime = ''
        form.value.effectiveEndTime = ''
        return
    }
    const [v1, v2] = val
    form.value.effectiveStartTime = v1
    form.value.effectiveEndTime = v2
}

//修改口令状态
const changeStatus = async (id:string |number,publishStatus:number) => {
    await operateExperiencePassword({ id, publishStatus})
    ElMessage.success('修改成功')
    getList()
}
const onSave = () => {
    formRef.value?.validate(async (vaild: boolean) => {
        if (vaild) {
            const params = {
                activityId,
                activityName
            }
            await saveExperiencePassword({ ...form.value, ...params })
            dialogVisible.value = false
            ElMessage.success(modelStatus.value === 'add' ? '添加成功' : '修改成功')
            getList()

        }
    })
}
//口令列表
const getList = async () => {
    const params = {
        activityId,
        // activityName,
        usePage:true,
        ...page.value
    }
    const { data }: any = await getExperiencePasswordList(params)
    tableData.value = data.data
    page.value.total = data.totalCount
    page.value.pageIndex = data.pageIndex

}
getList()
</script>