
<template>
    <el-form @submit.native.prevent="submitForm" :model="formData" ref="formDataRef" size="large" clearable
        label-width="200px">
        <el-form-item label="用户账号" prop="account" :rules="{ required: true, message: '请输入用户账号', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.account" placeholder="请输入用户账号"></el-input>
        </el-form-item>
        <el-form-item label="用户密码" prop="secret" :rules="{ required: true, message: '请输入用户密码', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.secret" type="password" placeholder="请输入用户密码"></el-input>
        </el-form-item>
        <el-form-item label="用户盐值" prop="saltValue" :rules="{ required: true, message: '请输入用户盐值', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.saltValue" type="password" placeholder="请输入用户盐值"></el-input>
        </el-form-item>
        <el-form-item label="AppKey" prop="company.devAppKey"
            :rules="{ required: true, message: '请输入开发者AppKey', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.devAppKey" type="password" placeholder="请输入开发者AppKey"></el-input>
        </el-form-item>
        <el-form-item label="AppSecret" prop="company.devAppSecret"
            :rules="{ required: true, message: '请输入开发者AppSecret', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.devAppSecret" type="password" placeholder="请输入开发者AppSecret"></el-input>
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
        <el-form-item label="开票人姓名" prop="company.linkMan"
            :rules="{ required: true, message: '请输入开票人姓名', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.linkMan" placeholder="请输入开票人姓名"></el-input>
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
        <el-form-item label="开票设备" prop="company.invoiceDeviceType"
            :rules="{ required: true, message: '请选择开票设备', trigger: 'blur' }">
            <el-select v-model="formData.company.invoiceDeviceType" :style="{ width: '400px' }" placeholder="请选择开票设备">
                <el-option label="税控服务器" value="0"></el-option>
                <el-option label="税控盘" value="1"></el-option>
                <el-option label="凯盈盒子" value="3"></el-option>
                <el-option label="税务ukey" value="5"></el-option>
            </el-select>
        </el-form-item>

        <el-form-item label="税控盘编号" v-if="formData.company.invoiceDeviceType==1" prop="company.taxDiskNo">
            <el-input class="wd-400" v-model="formData.company.taxDiskNo" placeholder="请输入税控盘编号"></el-input>
        </el-form-item>

        <el-form-item label="发票类型" prop="company.invoiceTypeCode"
            :rules="{ required: true, message: '请选择发票类型', trigger: 'blur' }">
            <el-select v-model="formData.company.invoiceTypeCode" :style="{ width: '400px' }" placeholder="请选择发票类型">
                <el-option label="增值税专用发票" :value="'004'"></el-option>
                <el-option label="增值税普通发票" :value="'007'"></el-option>
                <el-option label="增值税电子发票" :value="'026'"></el-option>
                <el-option label="增值税卷式发票" :value="'025'"></el-option>
                <el-option label="增值税电子专用发票" :value="'028'"></el-option>
            </el-select>
        </el-form-item>

        <el-form-item label="是否使用优惠政策" prop="company.preferentialMark"
            :rules="{ required: true, message: '请选择是否使用优惠政策', trigger: 'blur' }">
            <el-select v-model="formData.company.preferentialMark" :style="{ width: '400px' }" placeholder="请选择是否使用优惠政策">
                <el-option label="不使用" value="0"></el-option>
            </el-select>
        </el-form-item>

        <el-form-item label="开票点编码" prop="company.invoiceTerminalCode"
            :rules="{ required: true, message: '请输入开票点编码', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.invoiceTerminalCode" placeholder="请输入开票点编码"></el-input>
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
    name: 'PlatForm7',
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
