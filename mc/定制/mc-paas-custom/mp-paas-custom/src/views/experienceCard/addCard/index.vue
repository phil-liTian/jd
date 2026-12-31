<template>
    <div class="app-container" v-loading="loading">
        <div class="mg-box">
            <small-title :title="queryData.id ? '编辑活动' : '新建活动'"></small-title>
            <div>
                <el-steps style="max-width: 600px;margin: 0 auto;" :active="active" finish-status="success">
                    <el-step title="基础设置" />
                    <el-step title="口令设置" />
                </el-steps>
            </div>
            <div class="form">
                <el-form label-width="180px" :model="form" :rules="rules" ref="formRef">
                    <div v-show="active === 1">
                        <small-title title="基本信息"></small-title>
                        <el-form-item label="活动名称" prop="activityName">
                            <el-input v-model="form.activityName" style="width: 300px;" :maxlength="15"
                                show-word-limit></el-input>
                        </el-form-item>
                        <el-form-item label="活动有效期" style="width:480px" prop="activityStartTime">
                            <el-date-picker v-model="times" type="datetimerange" range-separator="至"
                                start-placeholder="开始日期" end-placeholder="结束日期" value-format="YYYY-MM-DD HH:mm:ss"
                                format="YYYY-MM-DD HH:mm:ss" @change="timeChange"
                                :default-time="[new Date().setHours(0, 0, 0, 0), new Date().setHours(23, 59, 59, 0)]">
                            </el-date-picker>

                        </el-form-item>
                        <el-form-item label="活动规则说明" prop="activityRuleDescription">
                            <mc-editor :key="editorkey" :init="initData" v-model="form.activityRuleDescription"
                                style="width: 800px;"></mc-editor>
                        </el-form-item>
                        <el-form-item label="选择投放项目" prop="deployProjects">
                            <el-select v-model="projectIds" placeholder="请选择" style="width: 300px;" multiple
                                @change="selectChange">
                                <el-option-group v-for="item in options" :key="item.label" :label="item.label">
                                    <el-option v-for="child in item.options" :key="child.value" :label="child.label"
                                        :value="child.value">
                                    </el-option>
                                </el-option-group>
                            </el-select>
                            <span style="color: red;margin-left: 10px;">请确保投放项目同属一个会员池</span>
                        </el-form-item>
                        <el-form-item label="输入投放体验卡样类型ID" prop="deployCardTypeId">
                            <el-input v-model="form.deployCardTypeId" style="width: 300px;" show-word-limit></el-input>
                        </el-form-item>
                        <el-form-item label="输入体验卡投放数量" prop="deployCardCount">
                            <el-input v-model.number="form.deployCardCount" style="width: 300px;"
                                show-word-limit></el-input>
                        </el-form-item>
                        <el-form-item label="体验卡领取后有效期" prop="cardValidDays">
                            <el-input v-model="form.cardValidDays" style="width: 300px;" show-word-limit></el-input>
                            &nbsp;天
                        </el-form-item>
                        <el-form-item label="活动背景图">
                            <upload v-model:value="form.activityImage">
                                <div style="color: #666666;margin-top: 15px;">
                                    注意：建议上传宽度750px，大小在4M以内的图片。仅支持PNG/JPG/JPEG格式，RGB模式</div>
                            </upload>
                        </el-form-item>
                        <el-form-item label="是否开启业主身份校验">
                            <el-switch v-model="switchValue" @change="onSwitchChange" :disabled="switchDisabled"/>
                        </el-form-item>
                        <small-title title="分享设置"></small-title>
                        <el-form-item label="显示图片">
                            <upload v-model:value="form.displayImage">
                                <div style="color: #666666;margin-top: 15px;">注意：请上传长宽比
                                    <span style="color: red;">5：4</span>
                                    ，大小在4M以内的图片。仅支持PNG/JPG/JPEG格式，RGB模式
                                </div>
                            </upload>
                        </el-form-item>
                        <el-form-item label="转发标题">
                            <el-input v-model="form.shareTitle" style="width: 300px;"></el-input>
                        </el-form-item>
                        <!-- <el-form-item label="转发内容">
                            <el-input v-model="form.shareContent" style="width: 300px;"></el-input>
                        </el-form-item> -->
                        <el-form-item>
                            <el-button type="primary" @click="onSaveOne">保存</el-button>
                            <el-button type="primary" @click="onNext">下一步</el-button>
                        </el-form-item>
                    </div>
                    <div v-if="active === 2">
                        <small-title title="口令设置"></small-title>
                        <psd-table :activityId="form.id" :activityName="form.activityName"></psd-table>
                        <div style="padding-left: 20px;">
                            <el-button type="primary" @click="onSaveTwo">保存</el-button>
                            <el-button type="primary" @click="onPre">上一步</el-button>
                        </div>
                    </div>
                </el-form>
            </div>
        </div>
    </div>
</template>
<script setup lang="ts">
import smallTitle from '../components/smallTitle/index.vue'
import { mcEditor } from 'mc_editor_v3'
import upload from '../components/upload/index.vue'
import psdTable from '../components/psdTable/index.vue'
import { saveExperienceActivity, innerList, getActivityDetail } from '@/api/experienceCard-api'
import type { FormInstance } from 'element-plus'
import { ElMessage } from 'element-plus'
import config from '@/utils/config'
const $route = useRoute()
const $router = useRouter()
interface FormType{
    id: number;
    activityName: string;
    activityStartTime: string;
    activityEndTime: string;
    activityRuleDescription: string;
    deployProjects: string;
    deployCardTypeId: string;
    deployCardTypeName: string;
    deployCardCount: string;
    cardValidDays: string;
    activityImage: string;
    displayImage: string;
    shareTitle: string;
    shareContent: string;
    activityStatus: number;
    industryList: null | string[];
}
const form = ref<FormType>({
    id: 0,
    activityName: '',       // 必填，活动名称
    activityStartTime: '', // 必填，活动有效开始时间
    activityEndTime: '',   // 必填，活动有效结束时间
    activityRuleDescription: '',    // 可选，活动规则说明
    deployProjects: '',       //投放项目ID 传给后端的字段
    deployCardTypeId: '',     // 可选，投放体验卡样类型ID
    deployCardTypeName: '',   // 可选，投放体验卡样类型名称
    deployCardCount: '',       // 可选，体验卡投放数量
    cardValidDays: '',         // 可选，体验卡领取后有效期
    activityImage: '',  // 可选，活动背景图
    displayImage: '',   // 可选，显示图片
    shareTitle: '',     // 可选，转发标题
    shareContent: '',   // 可选，转发内容
    activityStatus: 0, //0-待发布，1-启用，2-停用
    industryList:  null
})
const switchValue = ref(false)
const projectIds = ref([])
const loading = ref(false)
const times = ref<string[]>([])
const options = ref([] as { label: string, id: string, options: { label: string, value: string }[] }[])
let rawOptionsMap: Record<string, any> = {}
const active = ref(1)
const formRef = ref<FormInstance>()
const rules = {
    activityName: { required: true, message: '请输入活动名称', trigger: 'blur' },
    activityStartTime: { required: true, message: '请选择活动有效期', trigger: 'blur' },
    activityRuleDescription: { required: true, message: '请输入活动规则说明', trigger: 'blur' },
    deployProjects: { required: true, message: '请选择投放项目', trigger: 'blur' },
    deployCardTypeId: { required: true, message: '请输入投放体验卡样类型ID', trigger: 'blur' },
    deployCardCount: [{ required: true, message: '请输入体验卡投放数量', trigger: 'blur' }, { type: 'number', message: '请输入数字' }],
    cardValidDays: { required: true, message: '请输入体验卡领取后有效期', trigger: 'blur' }
}
const queryData = ref({
    mgroupID: '',
    // mallid: '',
    id: ''
})
const initData = {
    'images_upload_url': config.upload
}
const switchDisabled = computed(()=>queryData.value.id)
const onSwitchChange = (v:boolean)=>{
    if(v){
        form.value.industryList = ['OwnerCardExchangeSettingsModule']
    }else{
        form.value.industryList = null
    }
}
//格式化 选项结构
const formatSelectData = (data: any) => {
    let rootObj: any = {}
    data.forEach((i: any) => {
        if (i.orgType === 2 && i.id > 0) {
            rootObj[i.id] = {
                label: i.name,
                id: i.id,
            }
        }
    })
    data.forEach(i => {
        if (i.orgType === 3 && rootObj[i.parentId]) {
            (rootObj[i.parentId].options ??= []).push({
                label: i.name,
                value: i.code,
                ...i
            })
        }
    })
    return Object.values(rootObj)
}
//查询投放项目 下拉选项
const getSelectData = async () => {
    queryData.value = $route.query as typeof queryData.value
    const { d, m } = await innerList({}, queryData.value.mgroupID)
    if (m === 1) {
        d.forEach(i => {
            rawOptionsMap[i.code] = i;
        });
        options.value = formatSelectData(d) as any
    }
    if (queryData.value.id) {
        getDetail()
    }
}
// 查询详情
const editorkey = ref(0)
const getDetail = async () => {
    const { data } = await getActivityDetail({ id: queryData.value.id })
    form.value = { ...data }
    editorkey.value++
    if (data.deployProjects && data.deployProjects.length > 0) {
        projectIds.value = data.deployProjects.map((i: any) => i.deployProjectId)
    }
    if (data.activityStartTime && data.activityEndTime) {
        times.value = [data.activityStartTime, data.activityEndTime]
    }
    if(data.industryList){
        switchValue.value = true
    }
}
const selectChange = (v) => {
    const arr: any = []
    v.forEach(i => {
        const current = rawOptionsMap[i]
        if (current) {
            arr.push({
                deployProjectId: current.code,
                deployProjectName: current.name,
                projectRegionCode: rawOptionsMap[current.parentId]?.code || '',
                projectRegionName: rawOptionsMap[current.parentId]?.name || ''
            })
        }
    })
    form.value.deployProjects = arr
}
const timeChange = (val: [string, string]) => {
    if (!val || val.length < 2) {
        form.value.activityStartTime = ''
        form.value.activityEndTime = ''
        return
    }
    const [v1, v2] = val
    form.value.activityStartTime = v1
    form.value.activityEndTime = v2
}

const onNext = async () => {
    onSaveOne(() => {
        active.value = 2
    })
}
const onPre = () => {
    active.value = 1
}
const onSaveOne = (cb: () => void) => {
    formRef.value?.validate(async (vaild) => {
        if (vaild) {
            const { data } = await saveExperienceActivity(form.value)
            form.value.id = data
            ElMessage.success('保存成功')
            cb instanceof Function && cb()
        }
    })
}

const onSaveTwo = async () => {
    //返回列表
    $router.push({ name: 'experienceCard-experienceCardList', query: { mgroupID: queryData.value.mgroupID } })
}

getSelectData()
</script>
<style scoped lang="scss">
.app-container {
    margin-left: 0;
}

.form {
    // width: 67%;
}
</style>
