
<template>
    <el-form @submit.native.prevent="submitForm" :model="formData" ref="formDataRef" size="large" clearable
        label-width="200px">
        <el-form-item label="纳税人识别号" prop="salesTaxNo" :rules="{ required: true, message: '请输入纳税人识别号', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.salesTaxNo" placeholder="请输入纳税人识别号"></el-input>
        </el-form-item>
        <el-form-item label="企业名称" prop="salesTaxName" :rules="{ required: true, message: '请输入企业名称', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.salesTaxName" placeholder="请输入企业名称"></el-input>
        </el-form-item>
        <el-form-item label="法人名称" prop="company.legalName"
            :rules="{ required: true, message: '请输入法人名称', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.legalName" placeholder="请输入法人名称"></el-input>
        </el-form-item>
        <el-form-item label="区域选择" prop="company.regionCode" :rules="{ required: true, message: '请选择区域', trigger: 'blur' }">
            <el-select style="width:198px;" v-model="formData.company.regionCode" @change="selectCitys" placeholder="选择省">
                <el-option v-for="item in provinces" :key="item.regionCode" :label="item.areaName"
                    :value="item.regionCode" />
            </el-select>
            &nbsp;
            <el-select style="width:198px;" v-model="formData.company.cityName" placeholder="选择城市">
                <el-option v-for="item in citys" :key="item.areaName" :label="item.areaName" :value="item.areaName" />
            </el-select>
        </el-form-item>

        <el-form-item label="联系人名称" prop="company.linkMan"
            :rules="{ required: true, message: '请输入联系人名称', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.linkMan" placeholder="请输入联系人名称"></el-input>
        </el-form-item>
        <el-form-item label="联系人邮箱" prop="company.linkEmail"
            :rules="{ required: true, message: '请输入联系人邮箱', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.linkEmail" placeholder="请输入联系人邮箱"></el-input>
        </el-form-item>
        <el-form-item label="联系人手机" prop="company.linkMobile"
            :rules="{ required: true, message: '请输入联系人手机', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.linkMobile" placeholder="请输入联系人手机"></el-input>
        </el-form-item>
        <el-form-item label="企业经营地址" prop="company.address"
            :rules="{ required: true, message: '请输入企业经营地址', trigger: 'blur' }">
            <el-input class="wd-400" v-model="formData.company.address" placeholder="请输入企业经营地址"></el-input>
        </el-form-item>

        <el-form-item label="开票人姓名" prop="company.kprName">
            <el-input class="wd-400" v-model="formData.company.kprName" placeholder="请输入开票人姓名"></el-input>
        </el-form-item>
        <el-form-item label="收款人姓名" prop="company.skrName">
            <el-input class="wd-400" v-model="formData.company.skrName" placeholder="请输入收款人姓名"></el-input>
        </el-form-item>
        <el-form-item label="复核人姓名" prop="company.fhrName">
            <el-input class="wd-400" v-model="formData.company.fhrName" placeholder="请输入复核人姓名"></el-input>
        </el-form-item>
        <el-form-item label="备用字段" prop="invoiceDesc">
            <el-input class="wd-400" v-model="formData.invoiceDesc" placeholder="用于开票时同步传送至开票商"></el-input>
        </el-form-item>
        <el-form-item label="优惠政策标识" prop="company.preferentialMark"
            :rules="{ required: true, message: '请选择优惠政策标识', trigger: 'blur' }">
            <el-select v-model="formData.company.preferentialMark" :style="{ width: '400px' }" placeholder="请选择优惠政策标识">
                <el-option label="不使用优惠政策" value="0"></el-option>
                <el-option label="使用优惠政策" value="1"></el-option>
            </el-select>
        </el-form-item>
        <el-form-item v-if="formData.company.preferentialMark == 1" label="增值税特殊管理" prop="company.invoiceTerminalCode">
            <el-select v-model="formData.company.invoiceTerminalCode" :style="{ width: '400px' }" placeholder="请选择">
                <el-option label="免税" value="免税"></el-option>
                <el-option label="100%先征后退" value="100%先征后退"></el-option>
                <el-option label="50%先征后退" value="50%先征后退"></el-option>
                <el-option label="不征税" value="不征税"></el-option>
                <el-option label="先征后退" value="先征后退"></el-option>
                <el-option label="即征即退100%" value="即征即退100%"></el-option>
                <el-option label="即征即退30%" value="即征即退30%"></el-option>
                <el-option label="即征即退50%" value="即征即退50%"></el-option>
                <el-option label="即征即退70%" value="即征即退70%"></el-option>
                <el-option label="按3%易征收" value="按3%易征收"></el-option>
                <el-option label="按5%简易征收" value="按5%简易征收"></el-option>
                <el-option label="按5%简易征收减按1.5%计征" value="按5%简易征收减按1.5%计征"></el-option>
                <el-option label="稀土产品" value="稀土产品"></el-option>
                <el-option label="简易征收" value="简易征收"></el-option>
                <el-option label="超税负12%即征即退" value="超税负12%即征即退"></el-option>
                <el-option label="超税负3%即征即退" value="超税负3%即征即退"></el-option>
                <el-option label="超税负6%即征即退" value="超税负6%即征即退"></el-option>
                <el-option label="超税负8%即征即退" value="超税负8%即征即退"></el-option>
            </el-select>
        </el-form-item>
        <el-form-item label="发票类型" prop="company.invoiceDeviceType"
            :rules="{ required: true, message: '请选择发票类型', trigger: 'blur' }">
            <el-select v-model="formData.company.invoiceDeviceType" :style="{ width: '400px' }" placeholder="请选择发票类型">
                <el-option label="增值税专用发票" :value="'81'"></el-option>
                <el-option label="普通发票" :value="'82'"></el-option>
            </el-select>
        </el-form-item>

        <el-form-item label="特定约束类型" prop="company.bankNo">
            <el-select v-model="formData.company.bankNo" :style="{ width: '400px' }" placeholder="请选择特定约束类型">
                <el-option label="普通发票" :value="'00'"></el-option>
                <el-option label="不动产经营租赁服务" :value="'06'"></el-option>
            </el-select>
        </el-form-item>

        <div v-if="formData.company.bankNo == '06'">
            <el-form-item label="不动产地址" prop="company.devAppKey">
                <el-input class="wd-400" v-model="formData.company.devAppKey" placeholder="请输入不动产地址"></el-input>
            </el-form-item>
            <el-form-item label="不动产详细地址" prop="company.deviceNo">
                <el-input class="wd-400" v-model="formData.company.deviceNo" placeholder="请输入不动产详细地址"></el-input>
            </el-form-item>
            <el-form-item label="跨地市标识" prop="company.photoBase64">
                <el-select v-model="formData.company.photoBase64" :style="{ width: '400px' }" placeholder="请选择跨地市标识">
                    <el-option label="否" :value="'N'"></el-option>
                    <el-option label="是" :value="'Y'"></el-option>
                </el-select>
            </el-form-item>
            <el-form-item label="产权证书号" prop="company.devAppSecret">
                <el-input class="wd-400" v-model="formData.company.devAppSecret" placeholder="请输入产权证书号"></el-input>
            </el-form-item>
            <el-form-item label="单位" prop="company.taxControlUrl">
                <el-select v-model="formData.company.taxControlUrl" :style="{ width: '400px' }" placeholder="请选择单位">
                    <el-option label="平方千米" :value="'平方千米'"></el-option>
                    <el-option label="平方米" :value="'平方米'"></el-option>
                    <el-option label="公顷" :value="'公顷'"></el-option>
                    <el-option label="亩" :value="'亩'"></el-option>
                    <el-option label="h㎡" :value="'h㎡'"></el-option>
                    <el-option label="k㎡" :value="'k㎡'"></el-option>
                    <el-option label="㎡" :value="'㎡'"></el-option>
                </el-select>
            </el-form-item>
            <el-form-item label="数量" prop="realPropertyRentInfo.num">
                <el-input class="wd-400" v-model="formData.realPropertyRentInfo.num" placeholder="请输入发票票面展示数量"/>
                <div style="padding-left: 10px;color: #a0a0a0;">注：如配置数量则发票票面 “ 数量”将显示此配置数量，如不填写则由默认为合并开票的订单数</div>
            </el-form-item>
        </div>

        <el-form-item>
            <el-button type="primary" native-type="submit">保 存</el-button>
        </el-form-item>
    </el-form>
</template>

<script lang="ts">
import { defineComponent, ref, onMounted, watch } from 'vue';
import { getInvoiceConfig, regionList } from '@/api/invoice'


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
    name: 'PlatForm23',
    setup(props, context) {
        const formData = ref({
            company: {} as any,
            realPropertyRentInfo: {} as any
        } as any)
        const provinces = ref([] as any)
        const citys = ref([] as any)
        const formDataRef = ref<any>(null)

        const submitForm = (flag) => {
            formDataRef.value.validate((valid: any, fields: any) => {
                // 触发父组件的提交事件
                    context.emit('invoiceCheckHandle', formData.value,valid,flag);
            })

        }

        let selectCitys = async () => {
            // 父节点
            if (formData.value.company.regionCode) {
                // 换取areacode
                var ps = provinces.value.filter(p => p.regionCode == formData.value.company.regionCode)
                let cis: any = await regionList({ ParentID: ps[0].areaCode })

                if (cis.m == 1 && cis.d.bizCode) {
                    citys.value = cis.d.data
                    // 判断当前选中项(默认取第一个)
                    var selIs = cis.d.data.filter(c => c.areaName == formData.value.company.cityName)
                    if (selIs == null || selIs.length == 0) {
                        formData.value.company.cityName = cis.d.data[0].areaName
                    }
                }
            }
        }


        onMounted(async () => {
            console.log('onMounted', props.data)
            // 省市区加载
            let pros: any = await regionList({ AreaLevel: 1 })
            if (pros.m == 1 && pros.d.bizCode) {
                provinces.value = pros.d.data
            }

            let result: any = await getInvoiceConfig({ ...props.data, mallid: props.mallid })
            if (result.m == 1 && result.d.bizCode) {
                if(!result.d.data.company.preferentialMark){
                    result.d.data.company.preferentialMark = "0";
                }
                formData.value = result.d.data
            }
            context.emit('invoiceInitHandle', result.d.data,formDataRef.value);

            await selectCitys()
        })

        watch(() => props.data, (newValue) => {
            // 监听实时变化
            console.log(newValue.platform)
        }, { immediate: true, deep: true });

        return {
            formData,
            submitForm,
            formDataRef,
            provinces,
            citys,
            selectCitys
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
