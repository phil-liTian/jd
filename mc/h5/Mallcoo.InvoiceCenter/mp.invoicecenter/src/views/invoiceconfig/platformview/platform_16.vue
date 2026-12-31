
<template>
    <el-form @submit.native.prevent="submitForm" :model="formData" ref="formDataRef" size="large" clearable
        label-width="200px">
        <el-form-item label="应用账户" prop="account" :rules="{ required: true, message: '请输入应用账户', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.account" placeholder="请输入应用账户"></el-input>
        </el-form-item>
        <el-form-item label="签名秘钥" prop="secret" :rules="{ required: true, message: '请输入签名秘钥', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.secret" type="password" placeholder="请输入签名秘钥"></el-input>
        </el-form-item>
        <el-form-item label="加密秘钥" prop="company.devAppSecret"
            :rules="{ required: true, message: '请输入加密秘钥', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.devAppSecret" type="password" placeholder="请输入加密秘钥"></el-input>
        </el-form-item>
        <el-form-item label="纳税人识别号" prop="salesTaxNo" :rules="{ required: true, message: '请输入纳税人识别号', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.salesTaxNo" placeholder="请输入纳税人识别号"></el-input>
        </el-form-item>
        <el-form-item label="销方名称" prop="salesTaxName" :rules="{ required: true, message: '请输入销方名称', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.salesTaxName" placeholder="请输入销方名称"></el-input>
        </el-form-item>
        <el-form-item label="销方地址" prop="company.address" :rules="{ required: true, message: '请输入销方地址', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.address" placeholder="请输入销方地址"></el-input>
        </el-form-item>
        <el-form-item label="销方电话" prop="company.linkMobile"
            :rules="{ required: true, message: '请输入销方电话', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.linkMobile" placeholder="请输入销方电话"></el-input>
        </el-form-item>
        <el-form-item label="开票人姓名" prop="company.kprName"
            :rules="{ required: true, message: '请输入开票人姓名', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.kprName" placeholder="请输入开票人姓名"></el-input>
        </el-form-item>
        <el-form-item label="收款人姓名" prop="company.skrName">
            <el-input class="wd-400" v-model="formData.company.skrName" placeholder="请输入收款人姓名"></el-input>
        </el-form-item>
        <el-form-item label="复核人姓名" prop="company.fhrName">
            <el-input class="wd-400" v-model="formData.company.fhrName" placeholder="请输入复核人姓名"></el-input>
        </el-form-item>
        <el-form-item label="销方银行账号" prop="company.bankNo">
            <el-input class="wd-400" v-model="formData.company.bankNo" placeholder="请输入销方银行账号"></el-input>
        </el-form-item>
        <el-form-item label="税收分类编码版本号" prop="company.taxDiskNo"
            :rules="{ required: true, message: '请输入税收分类编码版本号', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.taxDiskNo" placeholder="请输入税收分类编码版本号"></el-input>
        </el-form-item>
       
        <el-form-item label="发票下载地址" prop="company.taxControlUrl"
            :rules="{ required: true, message: '请输入发票下载地址', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.taxControlUrl" placeholder="请输入发票下载地址"></el-input>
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
    name: 'PlatForm16',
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
