<template>
    <div class="app-container" v-loading="loading">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>
                    {{ this.$route.meta.title }}
                </h1>
            </div>

            <div class="mg-con-box">
                <div class="mg-edit-box">

                    <el-form ref="form" :rules="rules" :model="formData" label-width="180px" v-if="!loading">
                        <div class="mg-tit-bar-h-t">
                            <h3>1 基础信息</h3>
                        </div>

                        <el-form-item label="物品类型：" prop="deviceType" style="width: 700px" label-width="170px">
                            <el-select v-model="formData.deviceType" clearable placeholder="请选择物品类型" style="width: 100%"
                                @change="changeDeviceType">
                                <el-option v-for="item in deviceTypes" :key="item.value" :label="item.label"
                                    :value="item.value">
                                </el-option>
                            </el-select>
                        </el-form-item>

                        <el-form-item label="物品标题：" prop="title" style="width: 700px" label-width="170px">
                            <el-input v-model="formData.title" placeholder="例如：共享充电宝租借" type="text" maxlength="40"
                                show-word-limit></el-input>
                        </el-form-item>

                        <el-form-item label="物品图片：" prop="image" label-width="170px">
                            <custom-upload :height="210" :width="315" :check="false" :ShowSty="{
        width: 315,
        height: 210
    }" fKey="image" v-model="formData"></custom-upload>
                            <span class="el-upload__tip"
                                style="color: #f56c6c; background-color: #fef0f0; padding: 10px; border-radius: 4px">建议上传图片宽度尺寸为630*420PX的图片</span>
                        </el-form-item>

                        <!-- <el-form-item label="物品介绍：" label-width="170px" prop="itemDes" style="width: 700px;">
                            <quill-editor id="ydg01" ref="text" maxlength="15000" :value="formData.itemDes"
                                v-model="formData.itemDes" class="myQuillEditor wd-700" :height="180" />
                        </el-form-item> -->

                        <el-form-item label="使用说明：" label-width="170px" prop="usageInstructions" style="width: 700px;">
                            <quill-editor id="ydg02" ref="text" maxlength="15000" :value="formData.usageInstructions"
                                v-model="formData.usageInstructions" class="myQuillEditor wd-700" :height="180" />
                        </el-form-item>

                        <el-form-item label="费用说明：" label-width="170px" prop="feeDescription" style="width: 700px;">
                            <quill-editor id="ydg03" ref="text" maxlength="15000" :value="formData.feeDescription"
                                v-model="formData.feeDescription" class="myQuillEditor wd-700" :height="180" />
                        </el-form-item>

                        <el-form-item label="租借结束说明：" label-width="170px" prop="rentalEndDescription"
                            style="width: 700px;">
                            <quill-editor id="ydg04" ref="text" maxlength="15000" :value="formData.rentalEndDescription"
                                v-model="formData.rentalEndDescription" class="myQuillEditor wd-700" :height="180" />
                        </el-form-item>

                        <el-form-item label="租借协议：" label-width="170px" prop="rentalTerms" style="width: 700px;">
                            <quill-editor id="ydg05" ref="text" maxlength="15000" :value="formData.rentalTerms"
                                v-model="formData.rentalTerms" class="myQuillEditor wd-700" :height="180" />
                        </el-form-item>

                        <div class="mg-tit-bar-h">
                            <h3>2 租借方式</h3>
                        </div>

                        <el-form-item label="是否需要归还：" prop="returnType" label-width="170px">
                            <el-radio-group v-model="formData.returnType">
                                <el-radio :label="0">无需归还</el-radio>
                                <el-radio :label="1">需要归还</el-radio>
                            </el-radio-group>
                        </el-form-item>

                        <!-- <el-form-item label="计费方式：" prop="billingType" label-width="170px">
                        <el-radio-group v-model="formData.billingType">
                            <el-radio :label="0">免费租借</el-radio>
                            <el-radio :label="1">收费租赁</el-radio>
                        </el-radio-group>
                    </el-form-item> -->

                        <div v-if="formData.returnType != null && formData.returnType != 0">
                            <div class="mg-tit-bar-h">
                                <h3>3 押金</h3>
                            </div>
                            <el-form-item label="押金金额：" v-show="formData.depositAmountConfigs.length > 0"
                                prop="depositAmountConfigs">
                                <el-row v-for="(item, index) in formData.depositAmountConfigs" :key="index"
                                    style="padding-left: 10px;padding-bottom: 15px;">
                                    <el-col :span="3">{{ item.title }}</el-col>
                                    <el-col :span="2">
                                        <el-input type="number" min="0" v-model="item.amount"></el-input>
                                    </el-col>
                                    <el-col :span="1" style="padding-left: 20px;"> 元 </el-col>
                                    <el-col :span="4" style="padding-left: 20px;"> *如不收取押金 请将押金设置为0元 </el-col>
                                </el-row>
                            </el-form-item>
                        </div>

                        <div class="mg-tit-bar-h">
                            <h3>{{ formData.returnType != null && formData.returnType == 1 ? "4" : "3" }} 租借费用</h3>
                        </div>

                        <el-form-item label="计费方式：" prop="serviceType" label-width="170px">
                            <el-radio-group v-model="formData.serviceType" @change="changeRadio">
                                <el-radio :label="0" :disabled="formData.deviceType == 4">按次计费</el-radio>
                                <el-radio :label="1">按时计费</el-radio>
                            </el-radio-group>
                        </el-form-item>

                        <!-- 按次计费 -->
                        <div v-if="formData.serviceType != null && formData.serviceType == 0 && formData.deviceType != 4">
                            <el-form-item label="" prop="">
                                <div v-for="(item, index) in formData.serviceChargeList" :key="index"
                                    style="background-color: #f7f7f6; padding-top: 10px; margin-bottom: 20px;border-radius: 20px;">

                                    <el-row style="padding-left: 20px;padding-bottom: 15px;">
                                        <el-col style="width: 200px;">
                                            <el-input type="text" v-model="item.customTitle"
                                                placeholder="物品名"></el-input>
                                        </el-col>
                                        <el-col :span="1" style="padding-left: 20px;"> 每次 </el-col>
                                        <el-col :span="2">
                                            <el-input type="number" min="0" v-model="item.amount"></el-input>
                                        </el-col>
                                        <el-col :span="1" style="padding-left: 20px;"> 元 </el-col>
                                    </el-row>

                                    <el-row v-for="(costItem, costIndex) in item.serviceAmountConfigs" :key="costIndex"
                                        style="padding-left: 120px;padding-bottom: 15px;">
                                        <el-col :span="3">{{ costItem.title }}</el-col>
                                        <el-col :span="2" style="padding-left: 20px;"> 抵扣费用 </el-col>
                                        <el-col :span="2">
                                            <el-input type="number" min="0" v-model="costItem.amount"></el-input>
                                        </el-col>
                                        <el-col :span="1" style="padding-left: 20px;"> 元 </el-col>
                                    </el-row>

                                </div>

                            </el-form-item>
                        </div>

                        <!-- 按时计费 -->
                        <div v-if="formData.serviceType != null && formData.serviceType == 1">
                            <el-form-item label="" prop="">
                                <div v-for="(item, index) in formData.serviceChargeList" :key="index"
                                    style="background-color: #f7f7f6; padding-top: 10px; margin-bottom: 20px;border-radius: 20px;">

                                    <el-row style="padding-left: 20px;padding-bottom: 15px;">
                                        <el-col style="width: 200px;">
                                            <el-input type="text" v-model="item.customTitle"
                                                placeholder="物品名"></el-input>
                                        </el-col>
                                        <el-col :span="1" style="padding-right: 20px; text-align: right;"> 每 </el-col>
                                        <el-col :span="2">
                                            <el-input type="number" min="0" v-model="item.timeMinute"></el-input>
                                        </el-col>
                                        <el-col :span="1" style="padding-left: 20px;"> 分钟 </el-col>
                                        <el-col :span="2">
                                            <el-input type="number" min="0" v-model="item.amount"></el-input>
                                        </el-col>
                                        <el-col :span="1" style="padding-left: 20px;"> 元；</el-col>
                                        <el-col :span="1" style="text-align: center;"> 不足</el-col>
                                        <el-col :span="2">
                                            <el-input type="number" min="0" v-model="item.freeTimeMinute"></el-input>
                                        </el-col>
                                        <el-col :span="2" style="padding-left: 20px;"> 分钟免费；</el-col>
                                        <el-col :span="2" style="text-align: center;"> 按时计费封顶 </el-col>
                                        <el-col :span="2">
                                            <el-input type="number" min="0" v-model="item.maxMoney"></el-input>
                                        </el-col>
                                        <el-col :span="1" style="padding-left: 20px;"> 元； </el-col>
                                    </el-row>

                                    <el-row v-for="(costItem, costIndex) in item.serviceAmountConfigs" :key="costIndex"
                                        style="padding-left: 120px;padding-bottom: 15px;">
                                        <el-col :span="3">{{ costItem.title }}</el-col>
                                        <el-col :span="3" style="margin-right: 20px;text-align: right"> 单次最多抵扣时长
                                        </el-col>
                                        <el-col :span="2">
                                            <el-input type="number" min="0" v-model="costItem.timeMinute"></el-input>
                                        </el-col>
                                        <el-col :span="1" style="padding-left: 20px;"> 分钟 </el-col>
                                    </el-row>

                                </div>

                            </el-form-item>
                        </div>

                        <el-form-item label="会员抵扣优惠限制：" prop="allowMemberLimit" label-width="170px">
                            <el-checkbox v-model="formData.allowMemberLimit" :label="true">限制会员抵扣次数</el-checkbox>
                        </el-form-item>

                        <!-- 会员抵扣优惠限制 -->
                        <div v-if="formData.allowMemberLimit != null && formData.allowMemberLimit">
                            <el-form-item label="" prop="cumulativeDays">
                                <el-row>
                                    <el-col :span="2">
                                        <el-input type="number" min="0" v-model="formData.cumulativeDays"></el-input>
                                    </el-col>
                                    <el-col :span="2" style="padding-right: 20px; text-align: right;"> 天内，最多抵扣 </el-col>
                                    <el-col :span="2">
                                        <el-input type="number" min="0" v-model="formData.memberLimit"></el-input>
                                    </el-col>
                                    <el-col :span="1" style="padding-left: 20px;"> 次 </el-col>
                                </el-row>
                            </el-form-item>
                        </div>

                        <div class="mg-tit-bar-h">
                            <h3>{{ formData.returnType != null && formData.returnType == 1 ? "5" : "4" }} 优惠方式</h3>
                        </div>

                        <el-form-item label="积分抵扣：" prop="allowDeductionPoints" label-width="170px">
                            <el-checkbox v-model="formData.allowDeductionPoints"
                                :label="true">允许租借费用使用积分抵扣</el-checkbox>
                        </el-form-item>

                        <!-- 会员抵扣优惠限制 -->
                        <div v-if="formData.allowDeductionPoints != null && formData.allowDeductionPoints">
                            <el-form-item label="" prop="deductionBonus">
                                <el-row>
                                    <el-col style="width: 30px;"> 每 </el-col>
                                    <el-col :span="2">
                                        <el-input type="number" min="0" v-model="formData.deductionBonus"></el-input>
                                    </el-col>
                                    <el-col :span="2" style="text-align: center;"> 积分，抵扣 </el-col>
                                    <el-col :span="2">
                                        <el-input type="number" min="0" v-model="formData.deductionAmount"></el-input>
                                    </el-col>
                                    <el-col :span="1" style="padding-left: 20px;"> 元 </el-col>
                                </el-row>
                            </el-form-item>
                        </div>

                        <el-divider></el-divider>
                        <div class="top20">
                            <el-button type="primary" @click="saveConfig()" size="medium" class="wd-80">保 存</el-button>
                            <el-button @click="$router.go(-1)" size="medium" class="wd-80">取消</el-button>
                        </div>

                    </el-form>

                </div>

            </div>



        </div>

    </div>

</template>

<script>
import customUpload from "@/components/customUpload";
import QuillEditor from "@/components/QuillEditor";
import { formatImgUrl } from "@/utils";
import { mapGetters } from "vuex";
import {
    GetLeaseItemDetail,
    UpdateLeaseItem
} from "@/api/hj-lease-api";

export default {
    components: {
        QuillEditor,
        customUpload
    },
    data() {
        return {
            loading: true,
            depositMemberCardList: [],
            costMemberCardList: [],
            oldDeviceType: 0,
            deviceTypes: [
                {
                    value: 1,
                    label: "车"
                },
                {
                    value: 2,
                    label: "雨伞"
                },
                {
                    value: 3,
                    label: "轮椅"
                },
                {
                    value: 4,
                    label: "柜子"
                },
                {
                    value: 5,
                    label: "纸巾机"
                }
            ],
            formData: {
                id: 0,
                deviceType: null,
                image: null,
                title: null,
                itemDes: null,
                rentalTerms: null,
                usageInstructions: null,
                feeDescription: null,
                rentalEndDescription: null,
                returnType: null,
                billingType: null,
                depositAmountConfigs: [],
                serviceType: null,
                serviceChargeList: [],
                allowMemberLimit: null,
                allowDeductionPoints: null,
                cumulativeDays: null,
                memberLimit: null,
                deductionBonus: null,
                deductionAmount: null,
                allowMaxDeductionPoints: null,
                deductionMaxAmount: null
            },
            rules: {
                deviceType: [{ required: true, message: "请选择设备类型", trigger: "blur" }],
                image: [{ required: true, message: "请上传物品图", trigger: "blur" }],
                returnType: [{ required: true, message: "请选择是否需要归还", trigger: "blur" }],
                serviceType: [{ required: true, message: "请选择计费方式", trigger: "blur" }]
            },
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
        this.formData.id = this.$route.query.id || 0;
        this.getLeaseItemDetail();
    },
    methods: {
        formatImgUrl(path, width, height) {
            return formatImgUrl(path, width, height);
        },
        changeDeviceType(e) {
            if (this.formData.serviceType === 1) {
                if (e === 4) {
                    this.formData.serviceChargeList = [
                       {
                            lockerType: 1,
                            customTitle: "大号柜子",
                            timeMinute: "",
                            amount: "",
                            serviceAmountConfigs: _.cloneDeep(this.costMemberCardList)
                        },
                        {
                            lockerType: 2,
                            customTitle: "中号柜子",
                            timeMinute: "",
                            amount: "",
                            serviceAmountConfigs: _.cloneDeep(this.costMemberCardList)
                        },
                        {
                            lockerType: 3,
                            customTitle: "小号柜子",
                            timeMinute: "",
                            amount: "",
                            serviceAmountConfigs: _.cloneDeep(this.costMemberCardList)
                        }
                    ];
                } else {
                    if (this.oldDeviceType == 4) {
                        this.formData.serviceChargeList = [
                            {
                                lockerType: 0,
                                customTitle: "",
                                timeMinute: "",
                                amount: "",
                                serviceAmountConfigs: _.cloneDeep(this.costMemberCardList)
                            }
                        ];
                    }
                }
            }
            this.oldDeviceType = e;
        },
        changeRadio(e) {
            //0 按次计费  1 按时计费
            if (e === 0) {
                this.formData.serviceChargeList = [
                    {
                        lockerType: 0,
                        customTitle: "",
                        amount: "",
                        serviceAmountConfigs: _.cloneDeep(this.costMemberCardList)
                    }
                ];
            } else if (e === 1) {
                if (this.formData.deviceType === 4) {
                    this.formData.serviceChargeList = [
                        {
                            lockerType: 1,
                            customTitle: "大号柜子",
                            timeMinute: "",
                            amount: "",
                            serviceAmountConfigs: _.cloneDeep(this.costMemberCardList)
                        },
                        {
                            lockerType: 2,
                            customTitle: "中号柜子",
                            timeMinute: "",
                            amount: "",
                            serviceAmountConfigs: _.cloneDeep(this.costMemberCardList)
                        },
                        {
                            lockerType: 3,
                            customTitle: "小号柜子",
                            timeMinute: "",
                            amount: "",
                            serviceAmountConfigs: _.cloneDeep(this.costMemberCardList)
                        }
                    ];
                } else {
                    this.formData.serviceChargeList = [
                        {
                            lockerType: 0,
                            customTitle: "",
                            timeMinute: "",
                            amount: "",
                            serviceAmountConfigs: _.cloneDeep(this.costMemberCardList)
                        }
                    ];
                }
            } else {
                this.formData.serviceChargeList = [];
            }
        },
        getLeaseItemDetail() {
            GetLeaseItemDetail({ id: this.formData.id }).then(response => {
                this.loading = false;
                if (response.m == 1 && response.d.bizCode == 1 && response.d.data != null) {
                    this.formData = response.d.data;

                    this.depositMemberCardList = _.cloneDeep(response.d.data.memberCardList);
                    this.costMemberCardList = _.cloneDeep(response.d.data.memberCardList);
                    // 要添加的新对象
                    var newMemberCard = {
                        cardTypeID: 0,
                        title: "非会员",
                        amount: ""
                    };
                    // 在数组开头添加新对象
                    this.depositMemberCardList.unshift(newMemberCard);

                    if (this.formData.serviceChargeList == null || this.formData.serviceChargeList.length == 0) {
                        this.formData.serviceChargeList = [
                            {
                                lockerType: 0,
                                customTitle: "",
                                amount: "",
                                serviceAmountConfigs: _.cloneDeep(this.costMemberCardList)
                            }
                        ];
                    }

                    if (this.formData.depositAmountConfigs == null || this.formData.depositAmountConfigs.length == 0) {
                        this.formData.depositAmountConfigs = _.cloneDeep(this.depositMemberCardList);
                    }
                }
            });
        },
        saveConfig() {
            this.$refs.form.validate(valid => {
                if (valid) {
                    this.formData.MallID = this.mallId;
                    UpdateLeaseItem(this.formData).then(res => {
                        if (res.m == 1) {
                            if (res.d.bizCode == 1) {
                                this.$message.success("保存成功");
                                this.$router.push(`leaseItemList?mallId=${this.mallId}`);
                            } else {
                                this.$message.error(res.d.msg);
                            }
                        } else {
                            this.$message.error(res.m);
                        }
                    });
                } else {
                    return false;
                }
            });
        },
    },
}
</script>

<style scoped>
.mg-tit-bar-h-t {
    display: flex;
    padding: 0px 20px;
    background-color: #fff;
    margin-bottom: 20px;
}

.mg-tit-bar-h {
    display: flex;
    /* justify-content: space-between; */
    /* height: 57px; */
    /* line-height: 57px; */
    padding: 0px 20px;
    border-top: 1px solid #e4e7ed;
    background-color: #fff;
    margin-bottom: 20px;
    /* 增加下方间距 */
}

.top20 {
    margin-top: 20px;
    margin-left: 170px;
    margin-bottom: 20px;
}
</style>