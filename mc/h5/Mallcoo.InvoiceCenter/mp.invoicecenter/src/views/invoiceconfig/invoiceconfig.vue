<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ $route.meta.title }}</h1>
            </div>
            <div class="mg-con-box">
                <div class="mg-edit-box">
                    <el-form :model="formData" status-icon size="large" clearable ref="formDataRef" label-width="200px">
                        <el-divider content-position="left">基础信息</el-divider>
                        <el-form-item label="开票业务" prop="businessType"
                            :rules="{ required: true, message: '请选择开票业务', trigger: 'blur' }">
                            <el-select v-model="formData.businessType" filterable :style="{ width: '400px' }"
                                placeholder="请选择开票业务">
                                <el-option v-for="(item, index) in businessTypeEnums" :label="getFormatLabel(item)"
                                    :value="item.dataValue"></el-option>
                            </el-select>
                        </el-form-item>

                        <el-form-item label="业务编号" prop="businessNumber">
                            <el-input class="wd-400" v-model="formData.businessNumber" clearable></el-input>
                            <span style="padding-left: 10px;color: #a0a0a0;">注：业务自定义编号，用于匹配开票配置，默认不填</span>
                        </el-form-item>
                        <el-form-item label="开票平台" prop="platform"
                            :rules="{ required: true, message: '请选择开票平台', trigger: 'blur' }">
                            <el-select v-model="formData.platform" filterable clearable :style="{ width: '400px' }"
                                placeholder="请选择开票平台">
                                <el-option v-for="(item, index) in platformTypeEnums" :label="getFormatLabel(item)"
                                    :value="item.dataValue"></el-option>
                            </el-select>
                        </el-form-item>
                        <el-divider v-if="formData.platform" content-position="left">开票注册/验证</el-divider>

                        <PlatForm1 ref="platformRef" v-if="formData.platform == 1" :data="formData" :mallid="mallId"
                            @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle"></PlatForm1>
                        <PlatForm2 ref="platformRef" v-else-if="formData.platform == 2" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm2>
                        <PlatForm3 ref="platformRef" v-else-if="formData.platform == 3" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm3>
                        <PlatForm4 ref="platformRef" v-else-if="formData.platform == 4" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm4>
                        <PlatForm5 ref="platformRef" v-else-if="formData.platform == 5" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm5>
                        <PlatForm6 ref="platformRef" v-else-if="formData.platform == 6" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm6>
                        <PlatForm7 ref="platformRef" v-else-if="formData.platform == 7" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm7>
                        <PlatForm8 ref="platformRef" v-else-if="formData.platform == 8" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm8>
                        <PlatForm9 ref="platformRef" v-else-if="formData.platform == 9" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm9>
                        <PlatForm10 ref="platformRef" v-else-if="formData.platform == 10" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm10>
                        <PlatForm11 ref="platformRef" v-else-if="formData.platform == 11" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm11>
                        <PlatForm12 ref="platformRef" v-else-if="formData.platform == 12" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm12>
                        <PlatForm13 ref="platformRef" v-else-if="formData.platform == 13" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm13>
                        <PlatForm14 ref="platformRef" v-else-if="formData.platform == 14" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm14>
                        <PlatForm15 ref="platformRef" v-else-if="formData.platform == 15" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm15>
                        <PlatForm16 ref="platformRef" v-else-if="formData.platform == 16" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm16>
                        <PlatForm17 ref="platformRef" v-else-if="formData.platform == 17" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm17>
                        <PlatForm18 ref="platformRef" v-else-if="formData.platform == 18" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm18>
                        <PlatForm19 ref="platformRef" v-else-if="formData.platform == 19" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm19>
                        <PlatForm20 ref="platformRef" v-else-if="formData.platform == 20" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm20>
                        <PlatForm21 ref="platformRef" v-else-if="formData.platform == 21" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm21>
                        <PlatForm22 ref="platformRef" v-else-if="formData.platform == 22" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm22>
                        <PlatForm23 ref="platformRef" v-else-if="formData.platform == 23" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm23>
                        <PlatForm24 ref="platformRef" v-else-if="formData.platform == 24" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm24>
                        <PlatForm25 ref="platformRef" v-else-if="formData.platform == 25" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm25>
                        <PlatForm26 ref="platformRef" v-else-if="formData.platform == 26" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm26>
                        <PlatForm27 ref="platformRef" v-else-if="formData.platform == 27" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm27>
                        <PlatForm28 ref="platformRef" v-else-if="formData.platform == 28" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm28>
                        <PlatForm29 ref="platformRef" v-else-if="formData.platform == 29" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm29>
                        <PlatForm30 ref="platformRef" v-else-if="formData.platform == 30" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatForm30>
                        <PlatFormCommon ref="platformRef" v-else-if="formData.platform > 30" :data="formData"
                            :mallid="mallId" @invoiceCheckHandle="invCheckHandle" @invoiceInitHandle="invInitHandle">
                        </PlatFormCommon>
                        <div v-if="formData.validate">
                            <el-divider content-position="left">开票信息配置</el-divider>

                            <el-form-item label="企业名称">
                                <span class="wd-400">{{ formData.salesTaxName }}</span>
                            </el-form-item>
                            <el-form-item label="纳税人识别号">
                                <span class="wd-400">{{ formData.salesTaxNo }}</span>
                            </el-form-item>
                            <div v-if="formData.platform == 1 && formData.status == 1">
                                <el-form-item label="平台编码">
                                    <span class="wd-400">{{ formData.platformCode }}</span>
                                </el-form-item>
                                <el-form-item label="注册码">
                                    <span class="wd-400">{{ formData.account }}</span>
                                </el-form-item>
                                <el-form-item label="授权码">
                                    <span class="wd-400">{{ formData.secret }}</span>
                                </el-form-item>
                            </div>

                            <el-form-item label="企业简称" prop="salesTaxShorter"
                                :rules="{ required: true, message: '请输入企业简称', trigger: 'blur' }">
                                <el-input class="wd-400" v-model="formData.salesTaxShorter" clearable></el-input>
                            </el-form-item>
                            <el-form-item label="联系电话" prop="salesTaxPhone"
                                :rules="{ required: true, message: '请输入联系电话', trigger: 'blur' }">
                                <el-input class="wd-400" v-model="formData.salesTaxPhone" clearable></el-input>
                            </el-form-item>
                            <el-form-item label="开票限额（元）" prop="maxInvoiceAmount"
                                :rules="{ required: true, message: '请输入开票限额', trigger: 'blur' }">
                                <el-input-number :precision="2" :step="0.01" :min="0"
                                    v-model="formData.maxInvoiceAmount"></el-input-number>
                                <span style="padding-left: 10px;color: #a0a0a0;">注：以票种核定的开票限额为准</span>
                            </el-form-item>
                            <el-form-item label="限制开票时间" prop="timeLimited">
                                <el-switch v-model="formData.timeLimited" />
                                <span style="padding-left: 10px;color: #a0a0a0;">注：开启后仅支持设置时间内开票</span>
                            </el-form-item>
                            <el-form-item label="" v-if="formData.timeLimited" prop="timeLimitedType"
                                :rules="{ required: true, message: '请选择限制类型', trigger: 'blur' }">
                                <el-radio-group v-model="formData.timeLimitedType" class="ml-4">
                                    <el-radio :label="1" size="large">仅开具交易时间 <el-input-number :precision="0" :step="1"
                                            :min="1" v-model="formData.timeLimitedValue" size="small"
                                            style="width:100px;"></el-input-number>天内的订单发票</el-radio>
                                    <el-radio :label="2" size="large">仅开具上月
                                        <el-select v-model="formData.stimeLimitedValue" placeholder="" size="small"
                                            style="width:100px;">
                                            <el-option v-for="item in 31" :key="item" :label="item + '号'"
                                                :value="item" />
                                        </el-select>之后的订单发票(不含所选时间，选择31号，则仅可开当月发票)</el-radio>
                                </el-radio-group>
                            </el-form-item>
                            <el-form-item label="开票备注" prop="openRemark">
                                <el-switch v-model="formData.openRemark" />
                            </el-form-item>

                            <el-form-item label="" prop="remark" v-if="formData.openRemark">
                                <el-input v-model="formData.remark" class="wd-400" type="textarea" maxlength="50"
                                    show-word-limit />
                                <span style="padding-left: 10px;color: #a0a0a0;">注：填写后，发票备注栏将注明备注信息</span>
                            </el-form-item>

                            <el-form-item label="发票接收方式">
                                <el-checkbox v-model="formData.email" label="邮箱" disabled size="large" />
                                <el-checkbox v-model="formData.weChat" label="微信卡包" size="large" />
                                <el-checkbox v-model="formData.alipay" label="支付宝发票管家" size="large" />
                            </el-form-item>

                            <el-form-item style="margin-top:30px;">
                                <el-button type="primary" @click="onSubmit">保存</el-button>
                                <el-button @click="$router.back()">返回</el-button>
                            </el-form-item>
                        </div>
                    </el-form>
                </div>
            </div>
        </div>
    </div>
</template>

<script lang="ts">
import { defineComponent, onMounted, reactive, ref } from 'vue'
import { useStore } from 'vuex'
import { useRouter } from 'vue-router'
import { ElMessageBox, ElMessage } from 'element-plus'
import { Edit, Plus } from '@element-plus/icons-vue'
import { saveCompany, saveInvoiceConfig, getInvoiceConfig } from '@/api/invoice'
import { getBasicDataConfigList } from '@/api/basicdata'
import PlatForm1 from './platformview/platform_1.vue';
import PlatForm2 from './platformview/platform_2.vue';
import PlatForm3 from './platformview/platform_3.vue';
import PlatForm4 from './platformview/platform_4.vue';
import PlatForm5 from './platformview/platform_5.vue';
import PlatForm6 from './platformview/platform_6.vue';
import PlatForm7 from './platformview/platform_7.vue';
import PlatForm8 from './platformview/platform_8.vue';
import PlatForm9 from './platformview/platform_9.vue';
import PlatForm10 from './platformview/platform_10.vue';
import PlatForm11 from './platformview/platform_11.vue';
import PlatForm12 from './platformview/platform_12.vue';
import PlatForm13 from './platformview/platform_13.vue';
import PlatForm14 from './platformview/platform_14.vue';
import PlatForm15 from './platformview/platform_15.vue';
import PlatForm16 from './platformview/platform_16.vue';
import PlatForm17 from './platformview/platform_17.vue';
import PlatForm18 from './platformview/platform_18.vue';
import PlatForm19 from './platformview/platform_19.vue';
import PlatForm20 from './platformview/platform_20.vue';
import PlatForm21 from './platformview/platform_21.vue';
import PlatForm22 from './platformview/platform_22.vue';
import PlatForm23 from './platformview/platform_23.vue';
import PlatForm24 from './platformview/platform_24.vue';
import PlatForm25 from './platformview/platform_25.vue';
import PlatForm26 from './platformview/platform_26.vue';
import PlatForm27 from './platformview/platform_27.vue';
import PlatForm28 from './platformview/platform_28.vue';
import PlatForm29 from './platformview/platform_29.vue';
import PlatForm30 from './platformview/platform_30.vue';
import PlatFormCommon from './platformview/platform_common.vue';

export default defineComponent({
    components: {
        PlatForm1,
        PlatForm2,
        PlatForm3,
        PlatForm4, PlatForm5, PlatForm6, PlatForm7, PlatForm8, PlatForm9, PlatForm10, PlatForm11,
        PlatForm12, PlatForm13, PlatForm14, PlatForm15, PlatForm16, PlatForm17, PlatForm18, PlatForm19,
        PlatForm20, PlatForm21, PlatForm22, PlatForm23, PlatForm24, PlatForm25, PlatForm26, PlatForm27,
        PlatForm28, PlatForm29, PlatForm30, PlatFormCommon
    },
    setup(props, context) {
        const store = useStore()
        const router = useRouter()
        let mallId: number = store.getters.mallId
        let aid: any = ref<any>(0)
        const formDataRef = ref<any>(null)
        let businessTypeEnums = ref([])
        let platformTypeEnums = ref([])
        let platformRef = ref(null);

        let formData: any = ref({
            businessType: 1,
            timeLimitedType: 1,
            validate: false
        })

        var onSubmit = function () {
            // 父页面的保存，触发子页面的保存操作
            console.log(platformRef)
            if (platformRef.value) {
                console.log(platformRef.value)
                platformRef.value.submitForm(true);
            }
            else {
                doSubmit()
            }
        }

        var doSubmit = function () {
            formDataRef.value.validate(async (valid: any, fields: any) => {
                if (valid) {
                    console.log('totalsubmit', formData.value)

                    let data: any = { ...formData.value, MallID: mallId }
                    let result: any = await saveInvoiceConfig(data)
                    if (result.m == 1 && result.d.bizCode == 1) {
                        ElMessage({
                            type: 'success',
                            message: '保存成功',
                            duration: 1500,
                            onClose: () => {
                                router.back();
                            }
                        })

                    } else {
                        ElMessage({
                            type: 'error',
                            message: result.d.msg,
                        })
                    }
                }
            })
        }

        let initEnumData = async () => {
            var bte: any = await getBasicDataConfigList({ dataType: 1, MallID: mallId })
            businessTypeEnums.value = bte.d.data
            var ise: any = await getBasicDataConfigList({ dataType: 2, MallID: mallId })
            platformTypeEnums.value = ise?.d?.data
        }

        let getFormatLabel = (item) => {
            if (item.dataType == 1)
                return "[" + item.dataValue + "]" + item.dataName
            else
                return "[" + item.trdMallID + "_" + item.dataValue + "]" + item.dataName
        }

        onMounted(async () => {
            initEnumData()
            if (router.currentRoute.value.query.id && router.currentRoute.value.query.id != '0') {
                aid.value = router.currentRoute.value.query.id
                // 加载信息
                let result: any = await getInvoiceConfig({ id: aid.value, mallid: mallId })
                if (result.m == 1 && result.d.bizCode) {
                    formData.value = result.d.data
                }
            }
        })

        let invCheckHandle = async (par: any, valid, subFlag) => {
            if (!valid) {
                // 校验不通过
                return;
            }

            if (subFlag && subFlag == true) {
                doSubmit()
            }
            console.log(par)
            // form表单转对象
            let result: any = await saveCompany({ ...formData.value, ...par, mallId: mallId })
            if (result.m == 1 && result.d.bizCode == 1) {
                formData.value = result.d.data
            }
            else {
                ElMessage({
                    type: 'error',
                    message: result.d.msg,
                })
            }
        }

        


        let invInitHandle = (data, formDataRef) => {
            console.log('切换开票平台', data)
            console.log(data, formDataRef)
            platformRef.value = formDataRef
            if (data == null) {
                var def = {
                    businessType: formData.value.businessType,
                    timeLimitedType: 1,
                    validate: false,
                    platform: formData.value.platform,
                    businessNumber: formData.value.businessNumber,
                    email: true,
                    id: formData.value.id,
                    mallid: mallId
                }
                formData.value = def
                return
            }
            data.email = true
            formData.value = data
        }

        return {
            aid,
            formData,
            formDataRef,
            platformTypeEnums,
            businessTypeEnums,
            onSubmit,
            mallId,
            invCheckHandle,
            invInitHandle,
            getFormatLabel,
            platformRef
        }
    },
})
</script>

<style lang="scss" scoped>
.el-divider--horizontal {
    width: 65%;
}

.el-divider__text {
    font-size: 18px;
    font-weight: 600;
    left: 34% !important;
}

.mg-edit-box {
    padding-top: 0px;
}


.el-radio-group,
.el-radio {
    display: block !important;
}
</style>