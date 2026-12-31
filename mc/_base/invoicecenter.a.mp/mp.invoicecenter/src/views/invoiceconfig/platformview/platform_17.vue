
<template>
    <el-form @submit.native.prevent="submitForm" :model="formData" ref="formDataRef" size="large" clearable
        label-width="200px">
        <el-form-item label="用户名" prop="account" :rules="{ required: true, message: '请输入用户名', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.account" placeholder="请输入用户名"></el-input>
        </el-form-item>
        <el-form-item label="用户密码" prop="secret" :rules="{ required: true, message: '请输入用户密码', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.secret" type="password" placeholder="请输入用户密码"></el-input>
        </el-form-item>
        <el-form-item label="验证秘钥" prop="saltValue" :rules="{ required: true, message: '请输入验证秘钥', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.saltValue" type="password" placeholder="请输入验证秘钥"></el-input>
        </el-form-item>
        <el-form-item label="业务系统编码" prop="company.devAppKey"
            :rules="{ required: true, message: '请输入业务系统编码', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.devAppKey" placeholder="请输入业务系统编码"></el-input>
        </el-form-item>
        <el-form-item label="业务系统名称" prop="company.devAppSecret"
            :rules="{ required: true, message: '请输入业务系统名称', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.devAppSecret" placeholder="请输入业务系统名称"></el-input>
        </el-form-item>
        <el-form-item label="开票人OA账号" prop="company.invoiceTypeCode"
            :rules="{ required: true, message: '请输入开票人OA账号', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.invoiceTypeCode" placeholder="请输入开票人OA账号"></el-input>
        </el-form-item>
        <el-form-item label="项目号" prop="company.orgCode" :rules="{ required: true, message: '请输入项目号', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.orgCode" placeholder="请输入项目号"></el-input>
        </el-form-item>
        <el-form-item label="纳税人识别号" prop="salesTaxNo" :rules="{ required: true, message: '请输入纳税人识别号', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.salesTaxNo" placeholder="请输入纳税人识别号"></el-input>
        </el-form-item>
        <el-form-item label="销方名称" prop="salesTaxName" :rules="{ required: true, message: '请输入销方名称', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.salesTaxName" placeholder="请输入销方名称"></el-input>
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
        <el-form-item label="发票类型" prop="company.invoiceDeviceType"
            :rules="{ required: true, message: '请选择发票类型', trigger: 'blur' }">
            <el-select v-model="formData.company.invoiceDeviceType" :style="{ width: '400px' }" placeholder="请选择发票类型">
                <el-option label="电子普票" :value="'51'"></el-option>
                <el-option label="数电普票" :value="'21'"></el-option>
                <el-option label="数电专票" :value="'22'"></el-option>
            </el-select>
        </el-form-item>
        <div v-if="formData.company.invoiceDeviceType==null||formData.company.invoiceDeviceType=='51'">
            <el-form-item label="开票点编码" prop="company.invoiceTerminalCode" :rules="{ required: true, message: '请输入开票点编码', trigger: 'blur' }">
                <el-input class="wd-400" v-model="formData.company.invoiceTerminalCode" placeholder="请输入开票点编码"></el-input>
            </el-form-item>
            <el-form-item label="税控盘编号" prop="company.taxDiskNo"
                :rules="{ required: true, message: '请输入税控盘编号', trigger: 'blur' }">
                <el-input class="wd-400" v-model="formData.company.taxDiskNo" placeholder="请输入税控盘编号"></el-input>
            </el-form-item>
        </div>
       <div v-else>
            <el-form-item label="是否使用优惠政策" prop="company.preferentialMark"
                :rules="{ required: true, message: '请选择是否使用优惠政策', trigger: 'blur' }">
                <el-select v-model="formData.company.preferentialMark" :style="{ width: '400px' }" placeholder="请选择是否使用优惠政策">
                    <el-option label="不使用" value="0"></el-option>
                    <el-option label="使用优惠政策" value="1"></el-option>
                </el-select>
            </el-form-item>
            <el-form-item label="不动产地址(省/直辖市)" prop="realPropertyRentInfo.realPropertyAddress">
                <el-input class="wd-400" v-model="formData.realPropertyRentInfo.realPropertyAddress" placeholder="请输入不动产所在省(直辖市)"></el-input>
            </el-form-item>
            <el-form-item label="不动产地址(市/区)" prop="realPropertyRentInfo.remark1">
                <el-input class="wd-400" v-model="formData.realPropertyRentInfo.remark1" placeholder="请输入不动产所在市(区)"></el-input>
            </el-form-item>
            <el-form-item label="不动产详细地址" prop="realPropertyRentInfo.detailAddress">
                <el-input class="wd-400" v-model="formData.realPropertyRentInfo.detailAddress" placeholder="请输入不动产详细地址"></el-input>
            </el-form-item>
            <el-form-item label="跨地市标识" prop="realPropertyRentInfo.crossCityFlag">
                <el-select v-model="formData.realPropertyRentInfo.crossCityFlag" :style="{ width: '400px' }" placeholder="请选择跨地市标识">
                    <el-option label="否" :value="'N'"></el-option>
                    <el-option label="是" :value="'Y'"></el-option>
                </el-select>
            </el-form-item>
            <el-form-item label="产权证书号" prop="realPropertyRentInfo.certificateNumber">
                <el-input class="wd-400" v-model="formData.realPropertyRentInfo.certificateNumber" placeholder="请输入产权证书号，不存在输入‘无’"></el-input>
            </el-form-item>
            <el-form-item label="单位" prop="realPropertyRentInfo.unit">
                <el-select v-model="formData.realPropertyRentInfo.unit" :style="{ width: '400px' }" placeholder="请选择单位">
                    <el-option label="平方千米" value="平方千米"></el-option>
                    <el-option label="平方米" value="平方米"></el-option>
                    <el-option label="公顷" value="公顷"></el-option>
                    <el-option label="亩" value="亩"></el-option>
                    <el-option label="h㎡" value="h㎡"></el-option>
                    <el-option label="k㎡" value="k㎡"></el-option>
                    <el-option label="㎡" value="㎡"></el-option>
                </el-select>
            </el-form-item>
       </div>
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
    name: 'PlatForm17',
    setup(props, context) {
        const formData = ref({
            company: {} as any,
            realPropertyRentInfo: {} as any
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
