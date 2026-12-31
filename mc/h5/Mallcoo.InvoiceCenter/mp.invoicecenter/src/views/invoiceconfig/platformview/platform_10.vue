
<template>
    <el-form @submit.native.prevent="submitForm" :model="formData" ref="formDataRef" size="large" clearable
        label-width="200px">
        <el-form-item label="账号" prop="account" :rules="{ required: true, message: '请输入账号', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.account" placeholder="请输入账号"></el-input>
        </el-form-item>
        <el-form-item label="密码" prop="secret" :rules="{ required: true, message: '请输入密码', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.secret" placeholder="请输入密码"></el-input>
        </el-form-item>
        <el-form-item label="纳税人识别号" prop="salesTaxNo" :rules="{ required: true, message: '请输入纳税人识别号', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.salesTaxNo" placeholder="请输入纳税人识别号"></el-input>
        </el-form-item>
        <el-form-item label="销方名称" prop="salesTaxName" :rules="{ required: true, message: '请输入销方名称', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.salesTaxName" placeholder="请输入销方名称"></el-input>
        </el-form-item>
        
        <el-form-item>
            <el-button type="primary" native-type="submit">保 存</el-button>
        </el-form-item>
    </el-form>
</template>

<script lang="ts">
import { defineComponent, ref, onMounted, watch } from 'vue';
import { getInvoiceConfig } from '@/api/invoice'


export default defineComponent({
    props: {
        data: {
            type: Object,
            required: true
        },
        mallid: {
            type: Number,
            required: true
        }
    },
    name: 'PlatForm10',
    setup(props, context) {
        const formData = ref({
            company: {} as any
        } as any)
        const formDataRef = ref<any>(null)

        const submitForm = (flag) => {
            formDataRef.value.validate((valid: any, fields: any) => {
                // 触发父组件的提交事件
                    context.emit('invoiceCheckHandle', formData.value,valid,flag);
            })

        }

        onMounted(async () => {
            console.log('onMounted', props.data)
            let result: any = await getInvoiceConfig({ ...props.data, mallid: props.mallid })
            if (result.m == 1 && result.d.bizCode) {
                formData.value = result.d.data
            }
            context.emit('invoiceInitHandle', result.d.data,formDataRef.value);
        })

        watch(() => props.data, (newValue) => {
            // 监听实时变化
            // console.log(newValue.platform)
        }, { immediate: true, deep: true });

        return {
            formData,
            submitForm,
            formDataRef
        };
    },
});
</script>

<style scoped>
.avatar-uploader .avatar {
    width: 178px;
    height: 178px;
    display: block;
}
</style>
<style>
.avatar-uploader .el-upload {
    border: 1px dashed #ccc;
    border-radius: 6px;
    cursor: pointer;
    position: relative;
    overflow: hidden;
    transition: var(--el-transition-duration-fast);
}

.avatar-uploader .el-upload:hover {
    border-color: var(--el-color-primary);
}

.el-icon.avatar-uploader-icon {
    font-size: 28px;
    color: #8c939d;
    width: 178px;
    height: 178px;
    text-align: center;
}
</style>
