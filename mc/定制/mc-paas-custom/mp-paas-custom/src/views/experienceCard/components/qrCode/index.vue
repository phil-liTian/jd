<template>
    <el-dialog title="二维码下载" v-model="dialogVisible" width="60%" :before-close="onClose" destroy-on-close>
        <el-table :data="tableData" style="width: 100%">
            <el-table-column prop="cm" label="二维码边长(cm)" />
            <el-table-column prop="px" label="像素值(像素)" />
            <el-table-column prop="m" label="建议扫描距离(米)" />
            <el-table-column prop="m" label="" width="120">
                <template #default="scope">
                    <el-button type="info" plain @click="upload(scope.row)">下载</el-button>
                </template>
            </el-table-column>
        </el-table>
        <template #footer>
            <el-button @click="onClose">关 闭</el-button>
        </template>
    </el-dialog>
</template>
<script setup lang="ts">
import { getPathWxaCode, acquireWxMiniAppList } from '@/api/experienceCard-api'
import { ElMessage } from 'element-plus'
defineOptions({
    name: 'QrCodeDialog'
})
const tableData = ref([{
    cm: '9cm',
    value: 280,
    px: '280*280',
    m: '0.5m'
}, {
    cm: '12cm',
    value: 344,
    px: '344*344',
    m: '0.8m'
}, {
    cm: '15cm',
    value: 430,
    px: '430*430',
    m: '1m'
}, {
    cm: '30cm',
    value: 860,
    px: '860*860',
    m: '1.5m'
}, {
    cm: '50cm',
    value: 1280,
    px: '1280*1280',
    m: '2.5m'
}])
const { mallId } = defineProps<{
    mallId: string | number | null,
}>()

const dialogVisible = defineModel()

const onClose = () => {
    dialogVisible.value = false
}
const getAppid = async () => {
    const params = {
        mallID: mallId,
        IsPublish: false
    }
    const { d: { Code, Data } } = await acquireWxMiniAppList(params)
    if (Code === 1) {
        return Data.appID
    }
}
const upload = async (data: any) => {
    const appid = await getAppid()
    const { d: { Data } } = await getPathWxaCode({
        MiniAppId: appid, //测试 wxc6ac84df8ca8e32e 正式 wxc1f0da607b34c3bd
        MallId: mallId,
        CodeWidth: data.value,
        Path: url.value,
        LineColor: null,
        IsHyaline: false,
        AutoColor: false
    })
    if (Data?.imageBASE64Data) {
        const a = document.createElement('a')
        a.href = `data:image/png;base64,${Data.imageBASE64Data}`
        a.download = `会员体验卡小程序码_${data.cm}.png`
        a.click()
    }else{
        console.error('获取小程序码失败')
        ElMessage.error('下载小程序码失败')
    }

}
const url = ref('')
const setUrl = (path: string) => {
    url.value = path
}
defineExpose({ setUrl })
</script>