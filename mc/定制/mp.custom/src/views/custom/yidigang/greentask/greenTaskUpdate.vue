<template>
    <customLayout>
        <el-form ref="ruleForm" :rules="rules" :model="formData" label-width="200px" style="margin-top: 20px;">
            <div style="width: 1100px;">
                <el-form-item label="任务名称" prop="name" style="width:700px">
                    <el-input :disabled="isLook" placeholder="请输活动名称" v-model="formData.name"></el-input>
                </el-form-item>
                <el-form-item label="任务有效时间" style="width:700px">
                    <custom-date-time :disabled="formData.id > 0" ref="orderTime" :width="500" v-model="formData"
                        beginKey="begin" endKey="end"></custom-date-time>
                </el-form-item>
                <el-form-item label="任务类型:" style="width:700px">
                    <el-select :disabled="formData.id > 0" v-model="formData.taskType" style="width: 100%" clearable
                        placeholder="请选择">
                        <el-option v-for="item in taskType.filter(x => (x.id >= 1 && x.id <= 6) || x.id >= 100)"
                            :key="item.id" :label="item.name" :value="item.id">
                        </el-option>
                    </el-select>
                </el-form-item>
                <!--写字楼认证-->
                <div v-if="formData.taskType == 1">

                    <el-form-item label="活动时间内认证奖励绿意值:" style="width:700px">
                        <el-input :disabled="isLook" type="number" v-model="formData.officeSpaceTask.greenValue"
                            autocomplete="off">
                        </el-input>
                    </el-form-item>
                    <el-form-item label="其他时间认证奖励绿意值:" style="width:700px">
                        <el-input :disabled="isLook" type="number" v-model="formData.officeSpaceTask.otherGreenValue"
                            autocomplete="off">
                        </el-input>
                    </el-form-item>
                </div>
                <!--助力分享-->
                <div v-if="formData.taskType == 2">
                    <el-form-item label="分享奖励绿意值:" style="width:700px">
                        <el-input :disabled="isLook" type="number" v-model="formData.shareTask.greenValue"
                            autocomplete="off">
                        </el-input>
                    </el-form-item>
                    <el-form-item label="分享奖励次数上限:" style="width:700px">
                        <el-input :disabled="isLook" type="number" v-model="formData.shareTask.shareLimit"
                            autocomplete="off">
                        </el-input>
                    </el-form-item>
                    <el-form-item label="助力奖励绿意值:" style="width:700px">
                        <el-input :disabled="isLook" type="number" v-model="formData.shareTask.assistance"
                            autocomplete="off">
                        </el-input>
                    </el-form-item>

                    <el-form-item label="助力奖励次数上限:" style="width:700px">
                        <el-input :disabled="isLook" type="number" v-model="formData.shareTask.assistanceLimit"
                            autocomplete="off">
                        </el-input>
                    </el-form-item>
                </div>
                <!--绿色步数-->
                <div v-if="formData.taskType == 3">
                    <el-form-item label="奖励绿意值:" style="width:700px">
                        <el-input :disabled="isLook" type="number" v-model="formData.stepTask.greenValue"
                            autocomplete="off">
                        </el-input>
                    </el-form-item>
                    <el-form-item label="步数要求:" style="width:700px">
                        <el-input :disabled="isLook" type="number" v-model="formData.stepTask.stepLimit"
                            autocomplete="off">
                        </el-input>
                    </el-form-item>
                </div>
                <!--绿色消费-->
                <div v-if="formData.taskType == 4">
                    <el-form-item label="消费商户:" style="width:700px">
                        <el-popover placement="top-start" width="900" trigger="hover"
                            :content="formatEllipsis(`${formData.consumerTask.shops.map(x => x.name).join('、')}`, 300)">
                            <el-link slot="reference" type="primary" @click="linkSelectClick">选择商户</el-link>
                        </el-popover>
                    </el-form-item>
                    <el-form-item label="普通用户奖励绿意值:" style="width:700px">
                        <el-input :disabled="isLook" type="number" v-model="formData.consumerTask.greenValue"
                            autocomplete="off">
                        </el-input>
                    </el-form-item>
                    <el-form-item label="写字楼用户奖励绿意值:" style="width:700px">
                        <el-input :disabled="isLook" type="number" v-model="formData.consumerTask.officeSpaceGreenValue"
                            autocomplete="off">
                        </el-input>
                    </el-form-item>
                    <el-form-item label="每日绿意值上限:" style="width:700px">
                        <el-input :disabled="isLook" type="number" v-model="formData.consumerTask.greenValueLimitDay"
                            autocomplete="off">
                        </el-input>
                    </el-form-item>
                    <el-form-item label="每日消费笔数上限:" style="width:700px">
                        <el-input :disabled="isLook" type="number" v-model="formData.consumerTask.timesLimit"
                            autocomplete="off">
                        </el-input>
                    </el-form-item>
                    <el-form-item label="每日每店铺消费笔数上限:" style="width:700px">
                        <el-input :disabled="isLook" type="number" v-model="formData.consumerTask.shopTimesLimit"
                            autocomplete="off">
                        </el-input>
                    </el-form-item>

                </div>
                <!--打卡任务-->
                <div v-if="formData.taskType == 5">
                    <!-- <el-form-item label="跳转链接:" style="width:700px">
                    <customSystem v-model="formData.clockTask.linkUrl"></customSystem>
                </el-form-item> -->
                    <el-form-item label="打卡点">
                        <el-link @click="addPoint()" type="primary">添加打卡点</el-link>
                        <el-table :data="formData.clockTask.checkpoints" border style="width: 100%">
                            <el-table-column prop="pointName" label="打卡点名称" width="300">
                            </el-table-column>
                            <el-table-column prop="greenValue" label="打卡绿意值" width="120">
                            </el-table-column>
                            <el-table-column prop="rewardId" label="打卡绿意值" width="300">
                                <template slot-scope="{row}">
                                    <Reward :disabled="isLook" width="100%" v-model="row.rewardId"></Reward>
                                </template>
                            </el-table-column>
                            <el-table-column label="操作">
                                <template slot-scope="{$index,row}">
                                    <el-button type="text" @click="editPoint(row)" size="small">编辑</el-button>
                                    <el-button v-if="row.ndb" type="text"
                                        @click="formData.clockTask.checkpoints.splice($index, 1)"
                                        size="small">删除</el-button>
                                </template>
                            </el-table-column>
                        </el-table>
                    </el-form-item>
                    <el-form-item label="完成方式:" style="width:700px">
                        <el-select :disabled="isLook" v-model="formData.clockTask.checkType" style="width: 100%"
                            clearable placeholder="请选择">
                            <el-option v-for="item in checkType" :label="item.name" :value="item.id"
                                :key="item.id"></el-option>
                        </el-select>
                    </el-form-item>
                    <el-form-item label="任务完成券奖励:" style="width:700px">
                        <Reward :disabled="isLook" width="100%" v-model="formData.clockTask.rewardId"></Reward>
                    </el-form-item>
                    <el-form-item label="任务完成绿意值奖励:" style="width:700px">
                        <el-input :disabled="isLook" type="number" v-model="formData.clockTask.greenValue"
                            autocomplete="off">
                        </el-input>
                    </el-form-item>
                </div>
                <!--报名活动-->
                <div v-if="formData.taskType == 6">
                    <el-form-item label="活动:" style="width:700px">
                        <customSys @input="activityInput" :resDesc="formData.activityTask.url" :SysComponent="detail43"
                            detailName="选择活动" v-model="formData.activityTask.activity" :detailType="43">
                        </customSys>
                    </el-form-item>
                    <el-form-item label="奖励绿意值:" style="width:700px">
                        <el-input :disabled="isLook" type="number" v-model="formData.activityTask.greenValue"
                            autocomplete="off">

                        </el-input>
                    </el-form-item>
                </div>
                <div v-if="formData.taskType == 100">
                    <el-form-item label="访问链接：" style="width:700px">
                        <system ref="editSys" :sysRes="linkConfig" :isEdit="false" :mallID="mallId" :isSelect="false">
                        </system>
                        <customSystem v-model="formData.visitTask.linkUrl"></customSystem>
                    </el-form-item>
                    <el-form-item label="奖励绿意值:" style="width:700px" prop="visitTask.greenValue">
                        <el-input :disabled="isLook" type="number" v-model="formData.visitTask.greenValue"
                            autocomplete="off">
                        </el-input>
                    </el-form-item>
                    <el-form-item label="每人奖励次数：" prop="visitTask.limitPerson" class="wd-600">
                        <el-input :disabled="isLook" type="number" v-model="formData.visitTask.limitPerson"
                            autocomplete="off">
                        </el-input>
                        <div style="font-size: 14px;color: #999;margin-left: 10px;">每个人限制的总奖励次数，0不限制</div>
                    </el-form-item>
                    <el-form-item label="每人每日奖励数量：" prop="visitTask.limitPersonByDay" class="wd-600">
                         <el-input :disabled="isLook" type="number" v-model="formData.visitTask.limitPersonByDay"
                            autocomplete="off">
                        </el-input>
                        <div style="font-size: 14px;color: #999;margin-left: 10px;">每个人每天限制的奖励次数，0不限制</div>
                    </el-form-item>
                </div>

                <el-form-item style="margin-top: 20px">
                    <el-button :disabled="isLook" size="medium" class="wd-80" type="primary"
                        @click="submitForm()">保存</el-button>
                    <el-button size="medium" class="wd-80" @click="$router.go(-1)">取消</el-button>
                </el-form-item>
            </div>
        </el-form>
        <select-shop ref="selectshop" v-model="formData.consumerTask.shops" @OK="btnOk">
        </select-shop>

        <el-dialog title="编辑打卡点" :visible.sync="showEditPoint" label-width="100px" width="30%">
            <el-form>
                <el-form-item label="打卡点名称:">
                    <el-input :disabled="isLook" style="width:400px" placeholder="请输打卡点名称"
                        v-model="showEditPointRow.pointName"></el-input>
                </el-form-item>
                <el-form-item label="赠送绿意值:">
                    <el-input :disabled="isLook" style="width:400px" type="number" placeholder="请输赠送绿意值"
                        v-model="showEditPointRow.greenValue"></el-input>
                </el-form-item>
            </el-form>
            <div slot="footer" class="dialog-footer">
                <el-button @click="showEditPoint = false">取 消</el-button>
                <el-button type="primary" @click="EditPointClick">确 定</el-button>
            </div>
        </el-dialog>
    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout";
import {
    mapGetters
} from "vuex";
import customDateTime from "@/components/customDateTimeV2";
import SelectShop from "@/components/multiple_dialog/SelectShopV2"
import Reward from "@/components/Reward";
import {
    formatEllipsis
} from "@/utils/formatEllipsis";
import {
    customSystem,
    customSys
} from "@/components/customSystem/index";
import {
    v4 as uuidv4
} from 'uuid';
import handleClipboard from "@/utils/clipboard";
import detail43 from "mp.sys/src/System/detail43.vue"
import {
    getGreenTask,
    saveGreenTask
} from "@/api/yidifangCompany";
import {
    GetSysfunctionUrlByObj
} from "@/api/mall-api";
import taskType from "./taskType.json"

export default {
    components: {
        customLayout,
        customDateTime,
        SelectShop,
        customSystem,
        Reward,
        customSys
    },
    data() {
        return {
            formData: {
                id: 0,
                taskType: null,
                name: null,
                begin: null,
                end: null,
                officeSpaceTask: {
                    greenValue: null,
                    otherGreenValue: null
                },
                shareTask: {
                    greenValue: null,
                    assistance: null,
                    shareLimit: null,
                    assistanceLimit: null
                },
                stepTask: {
                    greenValue: null,
                    stepLimit: null
                },
                consumerTask: {
                    greenValue: null,
                    officeSpaceGreenValue: null,
                    shops: [],
                    greenValueLimitDay: null,
                    timesLimit: null,
                    shopTimesLimit: null
                },
                clockTask: {
                    greenValue: null,
                    linkUrl: null,
                    checkpoints: [],
                    checkType: null,
                    rewardId: null
                },
                activityTask: {
                    greenValue: null,
                    activity: null,
                    url: null
                },
                visitTask: {
                    greenValue: null,
                    linkUrl: null,
                    LimitPerson:null,
                    LimitPersonByDay:null
                }
            },
            taskType: taskType,
            checkType: [{
                name: "扫任意码完成任务",
                id: 1
            }, {
                name: "全部扫码完成",
                id: 2
            }, {
                name: "顺序全部扫码完成",
                id: 3
            },],
            showEditPointRow: {},
            showEditPoint: false,
            detail43: detail43,
            isLook: true
        };
    },
    mounted() { },
    async created() {
        this.formData.id = this.$route.query.id || 0;
        this.isLook = this.$route.query.isLook === "" ? false : (this.$route.query.isLook + "").toLowerCase() === "true";
        if (this.formData.id > 0) {
            getGreenTask({
                id: this.formData.id
            }).then(res => {
                if (res.m === 1 && res.d.bizCode == 1) {
                    switch (res.d.data.taskType) {
                        case 1:
                            this.formData.officeSpaceTask = res.d.data.task
                            break;
                        case 2:
                            this.formData.shareTask = res.d.data.task
                            break;
                        case 3:
                            this.formData.stepTask = res.d.data.task
                            break;
                        case 4:
                            this.formData.consumerTask = res.d.data.task
                            break;
                        case 5:
                            this.formData.clockTask = res.d.data.task
                            break;
                        case 6:
                            this.formData.activityTask = res.d.data.task
                            break;
                        case 100:
                            this.formData.visitTask = res.d.data.task
                            break;
                    }
                    this.formData.taskType = res.d.data.taskType
                    this.formData.name = res.d.data.name
                    this.formData.begin = res.d.data.begin
                    this.formData.end = res.d.data.end
                    // this.formData = res.d.data
                } else {
                    this.$message.error(res.e || res.d.msg)
                }
            })
        }
    },
    computed: {
        ...mapGetters(["mallId"]),
        rules: function () {
            let rules = {
                configName: [{
                    required: true,
                    message: "请输奖励名称",
                    trigger: "blur"
                }],
                rewardLimitTimes: [{
                    required: true,
                    message: "请输入领取次数上限",
                    trigger: "blur"
                }],
                "formData['pointReward']['point']": [{
                    validator: this.PointRewardPoint,
                    trigger: "blur"
                }],
                "formData['couponReward']['putChannelId']": [{
                    validator: this.couponRewardChannelId,
                    trigger: "change"
                }],
                "formData['couponReward']['grantChannelId']": [{
                    validator: this.couponRewardChannelId,
                    trigger: "change"
                }],
                "formData['couponReward']['couponInfoModels']": [{
                    validator: this.couponRewardChannelId,
                    trigger: "change"
                }]
            }
            return rules;
        }
    },
    methods: {
        formatEllipsis: formatEllipsis,
        submitForm() {
            this.$refs["ruleForm"].validate(valid => {
                if (valid) {
                    this.isLook = true
                    saveGreenTask(this.formData).then(res => {
                        if (res.m === 1 && res.d.data) {
                            this.$message.success("保存成功")
                            this.$router.go(-1)
                        } else {
                            this.$message.error(res.e || res.d.msg)
                        }
                    })
                } else {
                    return false;
                }
            });
        },
        btnOk(val) {
            this.formData.consumerTask.shops = val
        },
        linkSelectClick() {
            this.$refs.selectshop.open();
        },
        addPoint() {
            let point = {
                pointId: uuidv4().replace(/-/g, ""),
                pointName: null,
                ndb: true
            }
            this.editPoint(point, true)
        },
        editPoint(row, add) {
            this.showEditPoint = true
            this.showEditPointRow = row;
            this.showEditPointRow.add = add

        },
        copy(row, event) {
            handleClipboard(`https://m.mallcoo.cn/a/custom/${this.mallId}/greenEnergyIndex?clockInId=${this.formData.id}|${row.pointId}`, event);
        },
        CheckPointRecord(row) {
            // let query = { mallId: this.mallId, id: this.formData.id, pointId: row.pointId }
            // this.$router.push({ path: "/a/custom/tianhuan/CheckPointRecord", query });
        },
        EditPointClick() {
            if (this.showEditPointRow.add) {
                this.formData.clockTask.checkpoints.push({
                    ...this.showEditPointRow
                })
            }
            this.showEditPoint = false
        },
        activityInput(value) {
            this.formData.activityTask.activity = value
            GetSysfunctionUrlByObj({
                "CmsType": 1,
                "OptionType": 6,
                "OptionLevel1": 40,
                "OptionLevel2": 43,
                "RefID": value.ID,
                "MallID": this.mallId
            }).then(res => {
                this.formData.activityTask.url = res.data.Url
            })

        }
    }
};
</script>

<style lang="scss"></style>
