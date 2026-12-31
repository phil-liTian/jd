<template>
    <el-dialog title="兑换码导出" v-model="codeVisible" width="30%" :before-close="onClose" destroy-on-close>
        <div class="code-box">
            <div>活动名称: {{ itemData.activityName }}</div>
            <div>体验卡投放总量: {{ itemData.deployCardCount }}</div>
            <div>当前剩余可导出数量: {{ remainingCount }}</div>
            <div>导出 <el-input v-model.number="count" type="number" style="width: 100px;margin:0 10px" :maxlength="6" min="1" @input="handleCountInput"></el-input>个兑换码</div>
        </div>
        <template #footer>
            <div class="dialog-footer">
                <el-button @click="onClose">取 消</el-button>
                <el-button type="primary" @click="onSubmit">确 定</el-button>
            </div>
        </template>
    </el-dialog>
</template>
<script lang="ts" setup>
import { downloadExperienceRedemption } from '@/api/experienceCard-api'
import { ElMessage } from 'element-plus';
import { exportBlob } from '../../util/index.js'
defineOptions({
    name: 'CodeDialog'
})
const count = ref('') as any
const itemData = ref({} as any)
const codeVisible = defineModel()
const remainingCount = computed(()=>{
    return itemData.value.deployCardCount - itemData.value.exportRedemptionCount 
})

const emits = defineEmits(['search'])

const handleCountInput = () => {
    // 只允许输入正整数
    if(count.value) {
        count.value = Math.max(1, Math.floor(+count.value))
    }
}

const onClose = () => {
    codeVisible.value = false
}
const onSubmit = async () => {
    if(count.value<=0) {
        return ElMessage({
            message: '请输入导出数量',
            type: 'error'
        })
    }
    if(!itemData.value.id) {
        return ElMessage({
            message: '请选择活动',
            type: 'error'
        })
    }
    if(+count.value > +remainingCount.value) {
        return ElMessage({
            message: '超出最大导出数',
            type: 'error'
        })
    }
    // 导出兑换码接口
    // const a = document.createElement('a')
    // a.style.display = 'none'
    // a.href = `${import.meta.env.VITE_local}/api/paas-custom/experience/downloadExperiencePassword?activityId=${itemData.value.id}&count=${count.value}`
    // a.download = '兑换码.txt'
    // document.body.appendChild(a)
    // a.click()
    // ElMessage.success('导出成功')
    // const r = await downloadExperienceRedemption({activityId:itemData.value.id,count:count.value})
    exportBlob({activityId:itemData.value.id,count:count.value},'/api/paas-custom/experience/downloadExperienceRedemption')
    codeVisible.value = false
    emits('search')
}

const setCode = (item:any) => {
    itemData.value = item
}
defineExpose({
    setCode
})
</script>
<style scoped lang="scss">
.code-box{
    div{
        margin-bottom: 10px;
    }
}
</style>
