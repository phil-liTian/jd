<template>
    <customLayout>
        <el-form ref="ruleForm" :rules="rules" :model="formData" label-width="180px" style="margin-top: 20px;">
            <div style="width: 1300px;">
                <el-form-item label="奖励名称" prop="configName" style="width:700px">
                    <el-input placeholder="请输奖励名称" v-model="formData.configName"></el-input>
                </el-form-item>
                <!-- <el-form-item label="领取次数上限" prop="rewardLimitTimes" style="width:700px">
                    <el-input placeholder="请输入领取次数上限" v-model.number="formData.rewardLimitTimes">
                        <template slot="append">每人</template>
</el-input>
</el-form-item> -->
                <el-form-item v-if="checkPermission('Custom_PointReward')" label="积分奖励" prop="formData['pointReward']['hasReward']" style="width:700px">
                    <el-switch v-model="formData.pointReward.hasReward">
                    </el-switch>
                </el-form-item>
                <div v-show="formData.pointReward.hasReward&&checkPermission('Custom_PointReward')" class="Reward">

                    <el-form-item label="是否由业务传入奖励值" prop="formData['pointReward']['customPoint']" style="width:700px">
                        <el-switch v-model="formData.pointReward.customPoint">
                        </el-switch>
                    </el-form-item>

                    <el-form-item v-show="!formData.pointReward.customPoint" label="积分值"
                        prop="formData['pointReward']['point']" style="width:700px">
                        <el-input placeholder="请输入积分值" :min="1" v-model.number="formData.pointReward.point"> <template
                                slot="append">每次</template></el-input>
                    </el-form-item>
                    <el-form-item label="领取上限" prop="formData['pointReward']['limitPoint']" style="width:700px">
                        <el-input placeholder="请输入上限值" v-model.number="formData.pointReward.limitPoint">

                            <template slot="append">每人</template> </el-input>
                    </el-form-item>
                </div>
                <el-form-item v-if="checkPermission('Custom_CouponReward')"  label="券奖励" prop="Key" style="width:700px">
                    <el-switch v-model="formData.couponReward.hasReward">
                    </el-switch>
                </el-form-item>
                <div v-show="formData.couponReward.hasReward&&checkPermission('Custom_CouponReward')" class="Reward">
                    <el-form-item label="投放渠道" prop="formData['couponReward']['putChannelId']" style="width:700px">
                        <el-select v-model="formData.couponReward.putChannelId" filterable placeholder="请选择">
                            <el-option v-for="item in CouponChannel" :key="item.id" :label="item.channelName"
                                :value="item.channelId">
                            </el-option>
                        </el-select>
                    </el-form-item>
                    <el-form-item label="发放渠道" prop="formData['couponReward']['grantChannelId']" style="width:700px">
                        <el-select v-model="formData.couponReward.grantChannelId" filterable placeholder="请选择">
                            <el-option v-for="item in CouponChannel" :key="item.id" :label="item.channelName"
                                :value="item.channelId">
                            </el-option>
                        </el-select>
                    </el-form-item>

                    <el-form-item label="券列表：" prop="formData['couponReward']['couponInfoModels']" style="width: 700px">
                        <el-button size="small" icon="el-icon-plus" @click="showSelectCoupon = true"
                            type="primary">选择券</el-button>
                    </el-form-item>
                    <el-form-item>
                        <el-table :data="formData.couponReward.couponInfoModels" stripe>
                            <el-table-column prop="mallOrShopName" label="发放方名称" width="150"></el-table-column>
                            <el-table-column prop="ruleNo" label="券编号" width="180"></el-table-column>
                            <el-table-column prop="couponName" label="券名称" min-width="160"></el-table-column>
                            <el-table-column prop="storeCount" label="总库存" width="80"></el-table-column>
                            <el-table-column prop="storeOverCount" label="总可用" width="80"></el-table-column>
                            <el-table-column prop="putInCount" label="投放量" width="80">
                                <template slot-scope="{ row }">
                                    <el-input-number @change="()=>{row.remainCount=row.putInCount}" class="tab_input_num" v-if="!row.putID" v-model="row.putInCount"
                                        size="mini" :step="1" :step-strictly="true" :controls="false" :min="1"
                                        :max="row.storeOverCount">
                                    </el-input-number>
                                    <span v-else>
                                        {{ row.putInCount }}
                                    </span>
                                </template>
                            </el-table-column>
                            <el-table-column prop="remainCount" label="剩余量" width="80">

                                <template slot-scope="{ row }">
                                    <el-link v-if="formData.id > 0" type="primary"
                                        @click="UpPutInCount = true; couponRow = row">
                                        {{ row.remainCount }}
                                    </el-link>
                                    <span v-else>
                                        {{ row.remainCount }}
                                    </span>
                                </template>
                            </el-table-column>
                            <el-table-column prop="rewardCount" label="单次发放" width="80">

                                <template slot-scope="{ row }">
                                    <el-input-number class="tab_input_num" v-model="row.rewardCount" size="mini"
                                        :step="1" :step-strictly="true" :controls="false" :min="1"
                                        :max="row.remainCount">
                                    </el-input-number>
                                </template>
                            </el-table-column>
                            <el-table-column prop="limit" label="奖励上限" width="80">
                                <template slot-scope="{ row }">
                                    <el-input-number class="tab_input_num" v-model="row.limit" size="mini" :step="1"
                                        :step-strictly="true" :controls="false" :min="0" :max="row.remainCount">
                                    </el-input-number>
                                </template>
                            </el-table-column>

                            <el-table-column prop="" label="操作" width="80" fixed="right">

                                <template slot-scope="{ $index }">
                                    <el-button type="text" size="default"
                                        @click="formData.couponReward.couponInfoModels.splice($index, 1)">删除</el-button>
                                </template>
                            </el-table-column>
                        </el-table>
                    </el-form-item>
                </div>

                <el-form-item style="margin-top: 20px">
                    <el-button size="medium" class="wd-80" type="primary" @click="submitForm()">保存</el-button>
                    <el-button size="medium" class="wd-80" @click="$router.go(-1)">取消</el-button>
                </el-form-item>
            </div>

        </el-form>
        <el-dialog width="80%" height="800px" title="选择券" :visible.sync="showSelectCoupon" append-to-body>
            <coupon :obj="objConfig" :height="'600px'" @getSelectCoupon="SelectCoupon"> </coupon>
        </el-dialog>
        <el-dialog width="30%" title="修改单次发放量" :visible.sync="UpPutInCount" append-to-body>
            <el-input-number :step="1" :step-strictly="true" v-model="UpdatePutInCount"></el-input-number>
            <span slot="footer" class="dialog-footer">
                <el-button @click="
            UpPutInCount = false;
        UpdatePutInCount = 0;
        couponRow = null
            ">取 消</el-button>
                <el-button type="primary" @click="UpPutInCountClick">确 定</el-button>
            </span>
        </el-dialog>
    </customLayout>
</template>

<script>


import customLayout from "@/components/customLayout";
import coupon from "@/components/Coupon";
import { mapGetters } from "vuex";
import { CouponChannelBRList, searchReward, saveRewardConfig } from "@/api/reward";
export default {
    components: {
        customLayout,
        coupon
    },
    data() {
        return {
            formData: {
                id: 0,
                configId: 0,
                configName: null,
                rewardLimitTimes: 0,
                pointReward: {
                    hasReward: false,
                    point: 0,
                    limitPoint: 0,
                },
                couponReward: {
                    hasReward: false,
                    putChannelId: null,
                    grantChannelId: null,
                    couponInfoModels: [
                    ]
                },
            },
            showSelectCoupon: false,
            UpPutInCount: false,
            objConfig: {
                url:
                    process.env.VUE_APP_COUPON_MP +
                    "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
                    this.$store.getters.mallId +
                    '&platformsToShow="1,3"&orgurl='
            },
            CouponChannel: [],
            UpdatePutInCount: 0,
            couponRow: null
        };
    },
    mounted() { },
    async created() {
        this.formData.id = this.$route.query.id || 0;
        if (this.formData.id > 0) {
            searchReward({ id: this.formData.id }).then(res => {
                if (res.m === 1 && res.d.bizCode == 1) {
                    this.formData = res.d.data
                } else {
                    this.$message.error(res.e || res.d.msg)
                }
            })
        }
        CouponChannelBRList({}).then(res => {
            this.CouponChannel = res.d.data
        })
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
            // if(this.formData.couponReward.hasReward){
            //     for(let item of this.formData.couponReward.couponInfoModels){
            //         rules[`formData['couponReward']['couponInfoModels'][${item.ruleID}]`]=[{ validator: this.couponRewardChannelId, trigger: "blur" }]
            //     }
            // }
            return rules;
        }
    },
    methods: {
        submitForm() {
            this.$refs["ruleForm"].validate(valid => {
                if (valid) {
                    saveRewardConfig(this.formData).then(res => {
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
        SelectCoupon(data) {
            this.showSelectCoupon = false;
            let couponInfo = data.returnItem;
            if (this.formData.couponReward.couponInfoModels.findIndex(x => x.ruleID == couponInfo.ID) >= 0) {
                this.$message.error(`请勿重复选择${couponInfo.Name}【${couponInfo.RuleNo}】`)
                return
            }

            this.formData.couponReward.couponInfoModels.push({
                ruleNo: couponInfo.RuleNo,
                putID: "",
                ruleID: couponInfo.ID, //券模板ID
                couponName: couponInfo.Name,
                storeCount: couponInfo.StoreCount,
                storeOverCount: couponInfo.StoreOverCount,
                subName: couponInfo.Subtitle,
                typeName: couponInfo.TypeName,
                type: couponInfo.Type,
                couponYXQ: couponInfo.YXQ,
                isPwdForVerify: couponInfo.IsPwdForVerify,
                putInCount: couponInfo.StoreOverCount,
                remainCount: couponInfo.StoreOverCount,
                mallOrShopName: couponInfo.MallOrShopName,
                rewardCount: 1,
                updatePutInCount: 0,
            })
        },
        PointRewardPoint(rule, value, callback) {
            if (this.formData.pointReward.hasReward && !this.formData.pointReward.customPoint) {
                if (!this.formData.pointReward.point || this.formData.pointReward.point <= 0) {
                    callback(new Error("奖励积分值不能为空"))
                }
            }
            callback()
        },
        couponRewardChannelId(rule, value, callback) {
            if (this.formData.couponReward.hasReward) {
                switch (rule.fullField) {
                    case "formData['couponReward']['putChannelId']":
                        if (!this.formData.couponReward.putChannelId || this.formData.couponReward.putChannelId <= 0) {
                            callback(new Error("投放渠道不能为空"))
                        }
                        break
                    case "formData['couponReward']['grantChannelId']":
                        if (!this.formData.couponReward.grantChannelId || this.formData.couponReward.grantChannelId <= 0) {
                            callback(new Error("发放放渠道不能为空"))
                        }
                        break
                    case "formData['couponReward']['couponInfoModels']":
                        if (!this.formData.couponReward.couponInfoModels || this.formData.couponReward.couponInfoModels.length == 0) {
                            callback(new Error("请选择券奖励"))
                        }
                        for (let item of this.formData.couponReward.couponInfoModels) {
                            if (!item.rewardCount) {
                                callback(new Error(`请填写【${item.couponName}】单次发放量`))

                            }
                        }
                        break

                }
            }
            callback()
        },
        UpPutInCountClick() {
            if (this.couponRow.storeOverCount >= this.UpdatePutInCount) {
                this.couponRow.remainCount += this.UpdatePutInCount
                this.couponRow.putInCount += this.UpdatePutInCount
                this.couponRow.updatePutInCount = this.UpdatePutInCount
                this.UpPutInCount = false;
            } else {
                this.$message.error("投放量不能大于可用数量");
            }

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

.tab_input_num {
    width: 60px;
}
</style>