<template>
    <customLayout :customTitle="look ? `查看绿色能量活动` : `编辑绿色能量活动`">
        <el-form ref="ruleForm" :rules="rules" :model="formData" label-width="180px" style="margin-top: 20px;">
            <div style="width: 1100px;">
                <el-form-item label="活动名称" prop="name" style="width:700px">
                    <el-input placeholder="请输活动名称" v-model="formData.name"></el-input>
                </el-form-item>
                <el-form-item label="活动时间" style="width:700px">
                    <custom-date-time ref="orderTime" :width="520" v-model="formData" beginKey="begin"
                        endKey="end"></custom-date-time>
                </el-form-item>
                <el-form-item label="活动说明链接" prop="activeExplainUrl" style="width:700px">

                    <el-tooltip class="item" v-if="formData.linkUrl" effect="dark"
                        :disabled="formData.linkUrl.Url == null || formData.linkUrl.Url == ''"
                        :content="formData.linkUrl.ResDesc" placement="top">
                        <el-link @click="editLink(formData)" type="primary">{{
        formData.linkUrl.Url ? formData.linkUrl.Url : "选择链接"
    }}
                        </el-link>
                    </el-tooltip>
                    <el-link v-else @click="editLink(formData)" type="primary">选择链接</el-link>
                </el-form-item>
                <el-form-item label="绿色消费任务" prop="formData['spendConfig']['status']" style="width:700px">
                    <el-switch v-model="formData.spendConfig.status">
                    </el-switch>
                </el-form-item>
                <div v-show="formData.spendConfig.status" class="Reward">
                    <el-form-item label="图片" prop="name" style="width:700px">
                        <customUpload :Iconfontsize="48" :ShowSty="mateImgSty" :check="false" fKey="imgUrl"
                            v-model="formData.spendConfig">
                        </customUpload>
                    </el-form-item>
                    <el-form-item label="跳转地址" prop="linkUrl" style="width:700px">
                        <el-tooltip class="item" v-if="formData.spendConfig.linkUrl" effect="dark"
                            :disabled="formData.spendConfig.linkUrl.Url == null || formData.spendConfig.linkUrl.Url == ''"
                            :content="formData.spendConfig.linkUrl.ResDesc" placement="top">
                            <el-link @click="editLink(formData.spendConfig)" type="primary">{{
        formData.spendConfig.linkUrl.Url ? formData.spendConfig.linkUrl.Url : "选择链接"
    }}
                            </el-link>
                        </el-tooltip>
                        <el-link v-else @click="editLink(formData.spendConfig)" type="primary">选择链接</el-link>

                    </el-form-item>
                    <el-form-item label="任务说明" prop="linkUrl" style="width:700px">
                        <quill-editor id="ydg01" ref="text" v-model="formData.spendConfig.explain"
                            class="myQuillEditor wd-900" :height="220"></quill-editor>
                    </el-form-item>
                    <el-form-item label="消费商户" prop="formData['spendConfig']['shopIds']" style="width:700px">
                        <el-popover placement="top-start" width="900" trigger="hover"
                            :content="formatEllipsis(`${formData.spendConfig.shopIds.map(x => x.name).join('、')}`, 300)">
                            <el-link slot="reference" type="primary" @click="linkSelectClick">选择商户</el-link>
                        </el-popover>
                    </el-form-item>
                    <el-form-item label="品牌跳转地址" prop="brandLinkUrl" style="width:700px">
                        <el-tooltip class="item" v-if="formData.spendConfig.brandLinkUrl" effect="dark"
                            :disabled="formData.spendConfig.brandLinkUrl.Url == null || formData.spendConfig.brandLinkUrl.Url == ''"
                            :content="formData.spendConfig.brandLinkUrl.ResDesc" placement="top">
                            <el-link @click="editLink(formData.spendConfig, 'brandLinkUrl')" type="primary">{{
        formData.spendConfig.brandLinkUrl.Url ? formData.spendConfig.brandLinkUrl.Url : "选择链接"
    }}
                            </el-link>
                        </el-tooltip>
                        <el-link v-else @click="editLink(formData.spendConfig, 'brandLinkUrl')"
                            type="primary">选择链接</el-link>

                    </el-form-item>
                    <el-form-item label="每次消费赠送" prop="formData['spendConfig']['multiple']" style="width:700px">
                        <div>
                            <el-input-number class="tab_input_num" v-model="formData.spendConfig.multiple" size="mini"
                                :step="1" :step-strictly="true" :controls="false" :min="1">
                            </el-input-number>
                            倍积分，上限
                            <el-input-number class="tab_input_num" v-model="formData.spendConfig.rewardLimit"
                                size="mini" :step="1" :step-strictly="true" :controls="false" :min="1">
                            </el-input-number>
                            积分
                        </div>

                    </el-form-item>
                    <el-form-item label="每月累计消费" prop="formData['spendConfig']['spendTimes']" style="width:700px">
                        <div>
                            <el-input-number class="tab_input_num" v-model="formData.spendConfig.spendTimes" size="mini"
                                :step="1" :step-strictly="true" :controls="false" :min="1">
                            </el-input-number>
                            次，奖励:
                            <Reward width="251px" v-model="formData.spendConfig.spendTimesRewardId"></Reward>
                        </div>
                    </el-form-item>


                </div>
                <el-form-item label="绿动有礼" prop="formData['checkPointConfig']['status']" style="width:700px">
                    <el-switch v-model="formData.checkPointConfig.status">
                    </el-switch>
                </el-form-item>
                <div v-show="formData.checkPointConfig.status" class="Reward">
                    <el-form-item label="图片" prop="name" style="width:700px">
                        <customUpload :Iconfontsize="48" :ShowSty="mateImgSty" :check="false" fKey="imgUrl"
                            v-model="formData.checkPointConfig">
                        </customUpload>
                    </el-form-item>
                    <el-form-item label="跳转地址" prop="linkUrl" style="width:700px">
                        <el-tooltip class="item" v-if="formData.checkPointConfig.linkUrl" effect="dark"
                            :disabled="formData.checkPointConfig.linkUrl.Url == null || formData.checkPointConfig.linkUrl.Url == ''"
                            :content="formData.checkPointConfig.linkUrl.ResDesc" placement="top">
                            <el-link @click="editLink(formData.checkPointConfig)" type="primary">{{
        formData.checkPointConfig.linkUrl.Url ? formData.checkPointConfig.linkUrl.Url : "选择链接"
    }}
                            </el-link>
                        </el-tooltip>
                        <el-link v-else @click="editLink(formData.checkPointConfig)" type="primary">选择链接</el-link>

                    </el-form-item>
                    <el-form-item label="任务说明" prop="linkUrl" style="width:700px">
                        <quill-editor id="ydg02" ref="text" v-model="formData.checkPointConfig.explain"
                            class="myQuillEditor wd-900" :height="220"></quill-editor>
                    </el-form-item>
                    <el-form-item label="打卡阶段" prop="formData['checkPointConfig']['checkPointSteps']">
                        <div class="Step" v-for="Step, index in formData.checkPointConfig.checkPointSteps" :key="index">
                            <div style="height: 20px">
                                <span v-if="Step.stepId == 0" class="delStep"
                                    @click="formData.checkPointConfig.checkPointSteps.splice(index, 1)">
                                    x
                                </span>
                            </div>
                            <el-form-item label="时间段">
                                <custom-date-time ref="orderTime" :width="520"
                                    v-model="formData.checkPointConfig.checkPointSteps[index]" beginKey="begin"
                                    endKey="end"></custom-date-time>
                            </el-form-item>
                            <el-form-item label="打卡点">
                                <el-link @click="addStepPoint(Step)" type="primary">添加打卡点</el-link>
                                <el-table :data="Step.points" border style="width: 100%">
                                    <el-table-column prop="pointName" label="打卡点名称" width="300">
                                    </el-table-column>
                                    <el-table-column label="操作">
                                        <template slot-scope="{$index,row}">
                                            <el-button type="text" @click="editPoint(row)" size="small">编辑</el-button>
                                            <el-button v-if="Step.stepId == 0 || row.ndb" type="text"
                                                @click="Step.points.splice($index, 1)" size="small">删除</el-button>
                                            <el-button v-if="formData.id > 0" @click="copy(row, Step, $event)"
                                                type="text" size="small">【复制链接】</el-button>
                                            <el-button v-if="formData.id > 0&&checkPermission('THGreenActive_CheckPoint_Reward')" @click="CheckPointRecord(row)"
                                                type="text" size="small">【打卡记录】</el-button>
                                        </template>
                                    </el-table-column>
                                </el-table>
                            </el-form-item>

                            <el-form-item label="奖励">
                                <Reward width="251px" v-model="Step.rewardId"></Reward>
                            </el-form-item>

                        </div>
                        <el-link @click="addStep" type="primary">添加阶段</el-link>
                    </el-form-item>

                </div>
                <el-form-item label="低碳出行" prop="formData['tramsConfig']['status']" style="width:700px">
                    <el-switch v-model="formData.tramsConfig.status">
                    </el-switch>
                </el-form-item>
                <div v-show="formData.tramsConfig.status" class="Reward">

                    <el-form-item label="图片" prop="name" style="width:700px">
                        <customUpload :Iconfontsize="48" :ShowSty="mateImgSty" :check="false" fKey="imgUrl"
                            v-model="formData.tramsConfig">
                        </customUpload>
                    </el-form-item>
                    <el-form-item label="跳转地址" prop="linkUrl" style="width:700px">
                        <el-tooltip class="item" v-if="formData.tramsConfig.linkUrl" effect="dark"
                            :disabled="formData.tramsConfig.linkUrl.Url == null || formData.tramsConfig.linkUrl.Url == ''"
                            :content="formData.tramsConfig.linkUrl.ResDesc" placement="top">
                            <el-link @click="editLink(formData.tramsConfig)" type="primary">{{
        formData.tramsConfig.linkUrl.Url ? formData.tramsConfig.linkUrl.Url : "选择链接"
    }}
                            </el-link>
                        </el-tooltip>
                        <el-link v-else @click="editLink(formData.tramsConfig)" type="primary">选择链接</el-link>

                    </el-form-item>
                    <el-form-item label="任务说明" prop="linkUrl" style="width:700px">
                        <quill-editor id="ydg03" ref="text" v-model="formData.tramsConfig.explain"
                            class="myQuillEditor wd-900" :height="220"></quill-editor>
                    </el-form-item>
                    <el-form-item label="新能源停车奖励" prop="formData['spendConfig']['spendTimes']" style="width:700px">
                        <div>
                            <Reward width="251px" v-model="formData.tramsConfig.rewardId"></Reward>

                            每月上限
                            <el-input-number class="tab_input_num" v-model="formData.tramsConfig.rewardLimit"
                                size="mini" :step="1" :step-strictly="true" :controls="false" :min="1">
                            </el-input-number>
                            次
                        </div>
                    </el-form-item>
                </div>
                <el-form-item label="旧物新生" prop="formData['oldProperty']['status']" style="width:700px">
                    <el-switch v-model="formData.oldProperty.status">
                    </el-switch>
                </el-form-item>
                <div v-show="formData.oldProperty.status" class="Reward">
                    <el-form-item label="图片" prop="name" style="width:700px">
                        <customUpload :Iconfontsize="48" :ShowSty="mateImgSty" :check="false" fKey="imgUrl"
                            v-model="formData.oldProperty">
                        </customUpload>
                    </el-form-item>
                    <el-form-item label="跳转地址" prop="linkUrl" style="width:700px">
                        <el-tooltip class="item" v-if="formData.oldProperty.linkUrl" effect="dark"
                            :disabled="formData.oldProperty.linkUrl.Url == null || formData.oldProperty.linkUrl.Url == ''"
                            :content="formData.oldProperty.linkUrl.ResDesc" placement="top">
                            <el-link @click="editLink(formData.oldProperty)" type="primary">{{
        formData.oldProperty.linkUrl.Url ? formData.oldProperty.linkUrl.Url : "选择链接"
    }}
                            </el-link>
                        </el-tooltip>
                        <el-link v-else @click="editLink(formData.oldProperty)" type="primary">选择链接</el-link>
                    </el-form-item>
                    <el-form-item label="任务说明" prop="linkUrl" style="width:700px">
                        <quill-editor id="ydg04" ref="text" v-model="formData.oldProperty.explain"
                            class="myQuillEditor wd-900" :height="220"></quill-editor>
                    </el-form-item>

                </div>
                <el-form-item label="自带杯优惠" prop="formData['cupOffer']['status']" style="width:700px">
                    <el-switch v-model="formData.cupOffer.status">
                    </el-switch>
                </el-form-item>
                <div v-show="formData.cupOffer.status" class="Reward">
                    <el-form-item label="图片" prop="name" style="width:700px">
                        <customUpload :Iconfontsize="48" :ShowSty="mateImgSty" :check="false" fKey="imgUrl"
                            v-model="formData.cupOffer">
                        </customUpload>
                    </el-form-item>
                    <el-form-item label="跳转地址" prop="linkUrl" style="width:700px">
                        <el-tooltip class="item" v-if="formData.cupOffer.linkUrl" effect="dark"
                            :disabled="formData.cupOffer.linkUrl.Url == null || formData.cupOffer.linkUrl.Url == ''"
                            :content="formData.cupOffer.linkUrl.ResDesc" placement="top">
                            <el-link @click="editLink(formData.cupOffer)" type="primary">{{
        formData.cupOffer.linkUrl.Url ? formData.cupOffer.linkUrl.Url : "选择链接"
    }}
                            </el-link>
                        </el-tooltip>
                        <el-link v-else @click="editLink(formData.cupOffer)" type="primary">选择链接</el-link>
                    </el-form-item>
                    <el-form-item label="任务说明" prop="linkUrl" style="width:700px">
                        <quill-editor id="ydg05" ref="text" v-model="formData.cupOffer.explain"
                            class="myQuillEditor wd-900" :height="220"></quill-editor>
                    </el-form-item>


                </div>
                <el-form-item label="低碳好礼" prop="formData['lowCarbon']['status']" style="width:700px">
                    <el-switch v-model="formData.lowCarbon.status">
                    </el-switch>
                </el-form-item>
                <div v-show="formData.lowCarbon.status" class="Reward">
                    <el-form-item label="图片" prop="name" style="width:700px">
                        <customUpload :Iconfontsize="48" :ShowSty="mateImgSty" :check="false" fKey="imgUrl"
                            v-model="formData.lowCarbon">
                        </customUpload>
                    </el-form-item>
                    <el-form-item label="跳转地址" prop="linkUrl" style="width:700px">
                        <el-tooltip class="item" v-if="formData.lowCarbon.linkUrl" effect="dark"
                            :disabled="formData.lowCarbon.linkUrl.Url == null || formData.lowCarbon.linkUrl.Url == ''"
                            :content="formData.lowCarbon.linkUrl.ResDesc" placement="top">
                            <el-link @click="editLink(formData.cupOffer)" type="primary">{{
        formData.lowCarbon.linkUrl.Url ? formData.lowCarbon.linkUrl.Url : "选择链接"
    }}
                            </el-link>
                        </el-tooltip>
                        <el-link v-else @click="editLink(formData.lowCarbon)" type="primary">选择链接</el-link>
                    </el-form-item>
                    <el-form-item label="任务说明" prop="linkUrl" style="width:700px">
                        <quill-editor id="ydg06" ref="text" v-model="formData.lowCarbon.explain"
                            class="myQuillEditor wd-900" :height="220"></quill-editor>
                    </el-form-item>

                </div>


                <el-form-item style="margin-top: 20px">
                    <el-button size="medium" v-if="look == '1'" class="wd-80" type="primary"
                        @click="submitForm()">保存</el-button>
                    <el-button size="medium" class="wd-80" @click="$router.go(-1)">取消</el-button>
                </el-form-item>
            </div>
        </el-form>
        <select-shop ref="selectshop" v-model="formData.spendConfig.shopIds" @OK="btnOk">
        </select-shop>
        <el-dialog title="选择链接" :visible.sync="showlinkConfig">
            <system ref="editSys" :sysRes="linkConfig" :isEdit="true" :mallID="mallId" :isSelect="false"></system>
            <div slot="footer" class="dialog-footer">
                <el-button @click="showlinkConfig = false">取 消</el-button>
                <el-button type="primary" @click="linkConfigOk">确 定</el-button>
            </div>
        </el-dialog>

        <el-dialog title="编辑打卡点" :visible.sync="showEditPoint">
            <el-input placeholder="请输打卡点名称" v-model="showEditPointRow.pointName"></el-input>
            <div slot="footer" class="dialog-footer">
                <el-button @click="showEditPoint = false">取 消</el-button>
                <el-button type="primary" @click="showEditPoint = false">确 定</el-button>
            </div>
        </el-dialog>
    </customLayout>
</template>

<script>

import { saveTHGreenActive, searchTHGreenActive } from "@/api/tianhuan-api";
import { GetSysfunctionUrlByObj } from "@/api/mall-api";

import customLayout from "@/components/customLayout";
import { mapGetters } from "vuex";
import customDateTime from "@/components/customDateTimeV2";
import SelectShop from "@/components/multiple_dialog/SelectShopV2"
import customUpload from "@/components/customUpload";
import QuillEditor from "@/components/QuillEditor";
import Reward from "@/components/Reward";
import { formatImgUrl } from "@/utils";
import { formatEllipsis } from "@/utils/formatEllipsis";
import System from "mp.sys";
import { v4 as uuidv4 } from 'uuid';
import handleClipboard from "@/utils/clipboard";
export default {
    components: {
        customLayout,
        customDateTime,
        SelectShop,
        customUpload,
        System,
        QuillEditor,
        Reward
    },
    data() {
        return {
            taskConfigKey: null,
            showEditPoint: false,
            showEditPointRow: {},
            mateImgSty: { width: 200, height: 60 },
            showlinkConfig: false,
            taskConfig: null,
            linkConfig: {
                ID: null,
                MallID: null,
                CmsType: null,
                Url: null,
                OptionType: null,
                OptionTypeName: null,
                OptionLevel1: null,
                OptionLevel1Name: null,
                OptionLevel2: null,
                OptionLevel2Name: null,
                CategoryID: null,
                SubCategoryID: null,
                RefID: null,
                RefName: null,
                JsEvent: null,
                CategoryValue: null,
                Miniprogram: {
                    AppID: null,
                    Path: null,
                    ExtraData: null
                }
            },
            formData: {
                id: 0,
                name: null,
                linkUrl: null,
                spendConfig: {
                    status: false,
                    imgUrl: null,
                    linkUrl: null,
                    explain: null,
                    multiple: null,
                    rewardLimit: null,
                    spendTimes: null,
                    spendTimesRewardId: null,
                    shopIds: [],
                    brandLinkUrl: null
                },
                checkPointConfig: {
                    status: false,
                    imgUrl: null,
                    linkUrl: null,
                    explain: null,
                    checkPointSteps: []
                },
                tramsConfig: {
                    status: false,
                    imgUrl: null,
                    linkUrl: null,
                    explain: null,
                    rewardId: null,
                    rewardLimit: 0
                },
                oldProperty: {
                    status: false,
                    imgUrl: null,
                    linkUrl: null,
                    explain: null,
                },
                cupOffer: {
                    status: false,
                    imgUrl: null,
                    linkUrl: null,
                    explain: null,
                },
                lowCarbon: {
                    status: false,
                    imgUrl: null,
                    linkUrl: null,
                    explain: null,
                },
                begin: null,
                end: null
            },
            look: true
        };
    },
    mounted() {
    },
    async created() {
        this.formData.id = this.$route.query.id || 0;
        this.look = this.$route.query.look
        if (this.formData.id > 0) {
            searchTHGreenActive({ id: this.formData.id }).then(res => {
                if (res.m === 1 && res.d.bizCode == 1) {
                    this.formData = res.d.data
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
                configName: [{ required: true, message: "请输奖励名称", trigger: "blur" }],
                rewardLimitTimes: [{ required: true, message: "请输入领取次数上限", trigger: "blur" }],
                "formData['pointReward']['point']": [{ validator: this.PointRewardPoint, trigger: "blur" }],
                "formData['couponReward']['putChannelId']": [{ validator: this.couponRewardChannelId, trigger: "change" }],
                "formData['couponReward']['grantChannelId']": [{ validator: this.couponRewardChannelId, trigger: "change" }],
                "formData['couponReward']['couponInfoModels']": [{ validator: this.couponRewardChannelId, trigger: "change" }]
            }
            return rules;
        }
    },
    methods: {
        formatEllipsis: formatEllipsis,
        submitForm() {
            // console.info(this.formData)
            this.$refs["ruleForm"].validate(valid => {
                if (valid) {
                    saveTHGreenActive(this.formData).then(res => {
                        if (res.m === 1 && res.d.data) {
                            this.$message.success("保存成功")
                            this.$router.go(-1)
                        }
                    })
                } else {
                    return false;
                }
            });
        },
        btnOk(val) {
            console.info(val)
            this.formData.spendConfig.shopIds = val
        },
        linkSelectClick() {
            this.$refs.selectshop.open();
            // this.$refs.selectshop.selectDataChange(this.formData.spendConfig.shopIds);

        },
        editLink(taskConfig, key) {
            this.taskConfig = taskConfig;
            this.taskConfigKey = key;
            this.linkConfig = this.taskConfig.linkUrl;
            if (key) {
                this.linkConfig = this.taskConfig[key]
            }
            this.showlinkConfig = true;
        },
        linkConfigOk() {
            let config = this.$refs.editSys.getData();
            config.MallID = this.mallId;
            GetSysfunctionUrlByObj(config).then(res => {
                if (res.success) {
                    config.Url = res.data.Url;
                } else {
                    config.Url = "";
                }
                this.showlinkConfig = false;
                if (this.taskConfigKey) {
                    this.taskConfig[this.taskConfigKey] = { ...config }
                    this.taskConfigKey = null
                } else {
                    this.taskConfig.linkUrl = { ...config }
                }
                console.info(JSON.stringify(config))
            })
        },
        addStep() {
            this.formData.checkPointConfig.checkPointSteps.push({
                begin: null,
                end: null,
                points: [],
                rewardId: null,
                stepId: 0
            })
        },
        addStepPoint(Step) {
            let point = {
                pointId: uuidv4().replace(/-/g, ""),
                pointName: null,
                ndb: true
            }
            Step.points.push(point)
            this.editPoint(point)
        },
        editPoint(row) {
            console.info(row)
            this.showEditPoint = true
            this.showEditPointRow = row;

        },
        copy(row, Step, event) {
            handleClipboard(`https://m.mallcoo.cn/a/custom/${this.mallId}/greenEnergyIndex?clockInId=${this.formData.id}|${Step.stepId}|${row.pointId}`, event);
        },
        CheckPointRecord(row){
            let query = { mallId: this.mallId, id: this.formData.id,pointId:row.pointId }
            this.$router.push({ path: "/a/custom/tianhuan/CheckPointRecord", query });
        }
    }
};
</script>

<style lang="scss">
.Reward {
    border-top: 1px solid #e4e7ed;
    border-right: 1px solid #e4e7ed;
    border-bottom: 1px solid #e4e7ed;
    border-left: 1px solid #e4e7ed;
    padding: 10px 0 0 10px;
    // margin-left: 100px;
}

.delStep {
    float: right;
    position: absolute;
    right: 20px;
    color: red;
}

.delStep:hover {
    cursor: pointer;
}

.Step {
    border-radius: 10px;
    border: 1px solid rgb(177, 204, 204);
    margin: 0 10px 10px 0;
    padding: 0 10px
}
</style>