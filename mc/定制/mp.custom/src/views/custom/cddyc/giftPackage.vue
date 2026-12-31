<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1 style="font-size:18px">{{ this.$route.meta.title }}</h1>
            </div>
            <div class="mg-search-box">
                <el-form ref="form" :model="form" label-width="120px" :rules="rules">
                    <div class="portlet-title">配置管理</div>

                    <el-form-item label="是否开启新人礼" label-width="170px" prop="hasOpenPackage">
                        <el-switch v-model="form.hasOpenPackage"></el-switch>
                    </el-form-item>
                    <el-form-item label="活动时间" label-width="170px" prop="startTime"
                        :rules="{ required: true, message: '请选择活动时间', trigger: 'blur' }">
                        <custom-date-time ref="custombeginEnd" v-model="form" beginKey="startTime"
                            endKey="endTime"></custom-date-time>
                    </el-form-item>
                    <el-form-item label="新人礼活动说明" label-width="170px" prop="info"
                        :rules="{ required: true, message: '请输入新人礼活动说明', trigger: 'blur' }">
                        <quill-editor id="ydg01" ref="text" v-model="form.info" class="myQuillEditor wd-600" />
                    </el-form-item>

                    <el-form-item label="券" label-width="170px"
                        :rules="[{ required: true, message: '请选择券', trigger: 'change' }]" prop="couponInfoList">
                        <el-button @click="selectCoupon()" type="primary">选择券</el-button>
                    </el-form-item>
                    <el-form-item label-width="170px" label="">
                        <el-table :data="form.couponInfoList" style="width: 100%" empty-text="暂未配置参数">
                            <el-table-column label="券编号" align="center">
                                <template slot-scope="{ row }">
                                    <el-form-item style="margin-bottom: 0px">
                                        {{ row.ruleID }}
                                    </el-form-item>
                                </template>
                            </el-table-column>

                            <el-table-column label="券名称" width="150" align="center">
                                <template slot-scope="{ row }">
                                    <el-form-item style="margin-bottom: 0px">
                                        {{ row.couponName }}
                                    </el-form-item>
                                </template>
                            </el-table-column>
                            <el-table-column label="券类型">
                                <template slot-scope="{ row }">
                                    <el-form-item style="margin-bottom: 0px">
                                        {{ row.typeName }}
                                    </el-form-item>
                                </template>
                            </el-table-column>
                            <el-table-column label="库存">
                                <template slot-scope="{ row }">
                                    <el-form-item style="margin-bottom: 0px">
                                        {{ row.storeCount }}
                                    </el-form-item>
                                </template>
                            </el-table-column>
                            <el-table-column label="可用库存">
                                <template slot-scope="{ row }">
                                    <el-form-item style="margin-bottom: 0px">
                                        {{ row.storeOverCount }}
                                    </el-form-item>
                                </template>
                            </el-table-column>
                            <!-- <el-table-column label="单次发放量" width="150">
                                <template slot-scope="{ row, $index }">
                                    <el-form-item v-if="row.putID <= 0" :prop="'couponInfoList[' + $index + '].rewardCount'"
                                        :rules="{ required: true, message: '请输入单次发放量', trigger: 'blur' }"
                                        style="margin-bottom: 0px">
                                        <el-input v-model="row.rewardCount" placeholder="请输入单次发放量" style="width: 100px"
                                            type="number" @change="putInCountChange(1, $index)"></el-input>
                                    </el-form-item>
                                    <el-form-item style="margin-bottom: 0px" v-else>
                                        <el-link type="primary" @click="showModify(1, $index)">{{ row.rewardCount }}
                                            &nbsp;&nbsp;<i class="el-icon-edit"></i></el-link>
                                    </el-form-item>
                                </template>
                            </el-table-column> -->
                            <el-table-column label="活动投放量" width="120">
                                <template slot-scope="{ row, $index }">
                                    <el-form-item v-if="row.putID <= 0" :prop="'couponInfoList[' + $index + '].putInCount'"
                                        :rules="{ required: true, message: '请输入投放量', trigger: 'blur' }"
                                        style="margin-bottom: 0px">
                                        <el-input v-model="row.putInCount" placeholder="请输入投放量" style="width: 100px"
                                            type="number" @change="putInCountChange(2, $index)"></el-input>
                                    </el-form-item>
                                    <el-form-item style="margin-bottom: 0px" v-else>
                                        <el-link type="primary" @click="showModify(2, $index)">{{ row.putInCount }}
                                            &nbsp;&nbsp;<i class="el-icon-edit"></i></el-link>
                                    </el-form-item>
                                </template>
                            </el-table-column>
                            <el-table-column label="活动剩余量" width="120">
                                <template slot-scope="{ row }">
                                    <el-form-item style="margin-bottom: 0px">
                                        {{ row.remainCount }}
                                    </el-form-item>
                                </template>
                            </el-table-column>
                            <el-table-column label="操作" width="120" fixed="right" align="center">
                                <template slot-scope="{ $index }">
                                    <el-button type="text" size="small" @click="delCoupon($index)">删除</el-button>
                                </template>
                            </el-table-column>
                        </el-table>
                    </el-form-item>


                </el-form>

                <el-divider></el-divider>
                <div class="top20">
                    <el-button type="primary" @click="saveConfig()" size="medium" class="wd-80">保 存</el-button>
                    <el-button @click="$router.go(-1)" size="medium" class="wd-80">取消</el-button>
                </div>
            </div>
        </div>

        <el-dialog width="80%" height="800px" title="选择券" :visible.sync="showSelectCouponVisible" append-to-body>
            <coupon :obj="objConfig" :height="'600px'" @getSelectCoupon="doSelectCoupon"> </coupon>
        </el-dialog>

        <!-- <el-dialog width="30%" title="修改投放量" :visible.sync="UpPutInCount" append-to-body>
            <el-input-number v-model="UpdatePutInCount"></el-input-number>
            <span slot="footer" class="dialog-footer">
                <el-button
                    @click="
                        UpPutInCount = false;
                    UpdatePutInCount = 0;">取消</el-button>
                <el-button type="primary" @click="UpPutInCountClick">确 定</el-button>
            </span>
        </el-dialog> -->


        <el-dialog width="30%" :title="modifyFormData.title" :visible.sync="modifyDialogVisible" append-to-body>
            <el-input-number v-model="modifyFormData.count" :precision="0"></el-input-number>
            <span slot="footer" class="dialog-footer">
                <el-button
                    @click="
                        modifyDialogVisible = false;
                                                                                                                                                                                  ">取
                    消</el-button>
                <el-button type="primary" @click="doModify">确 定</el-button>
            </span>
        </el-dialog>

    </div>
</template>


<script>
import QuillEditor from "@/components/QuillEditor";
import customDateTime from "@/components/customDateTimeV2";
import coupon from "@/components/Coupon";

import { mapGetters } from "vuex";
import {
    GetGiftPackageConfig,
    SaveGiftPackageConfig
} from "@/api/cddyc-api";

export default {
    components: {
        QuillEditor,
        coupon,
        customDateTime
    },
    data() {
        return {
            rules: {
            },
            objConfig: {
                url:
                    process.env.VUE_APP_COUPON_MP +
                    "/CVRuleTemp/SelCVRule/ListWhole?mallid=" +
                    this.$store.getters.mallId +
                    '&platformsToShow="1,3"&orgurl='
            },
            showSelectCouponVisible: false,
            form: {
                MallID: 0,
                ruleNo: "",
                hasOpenPackage: false,
                info: "",
                startTime: "",
                endTime: "",
                couponInfoList: [],
            },
            deleteCouponRuleList: [],
            modifyDialogVisible: false,
            modifyFormData: {
                title: "",
                type: 0,
                count: 0,
                index: 0
            },
            options: []
        }
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
        this.getConfig();
    },
    methods: {
        saveConfig() {
            this.$refs.form.validate(valid => {
                this.form.MallID = this.mallId;
                console.log("整理保存信息：", this.form);
                if (valid) {
                    SaveGiftPackageConfig(this.form).then(res => {
                        if (res.m == 1) {
                            if (res.d.bizCode == 1) {
                                this.$message.success("保存成功");
                                this.getConfig();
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
        getConfig() {
            GetGiftPackageConfig({}).then(res => {
                if (res.m == 1) {
                    if (res.d.bizCode == 1) {
                        this.form = res.d.data;
                        this.form.hasOpenPackage = res.d.data.hasOpenPackage;
                        this.form.info = (res.d.data.info != null) ? res.d.data.info : "";
                        this.form.couponInfoList = res.d.data.couponInfoList == null ? [] : res.d.data.couponInfoList;
                    } else {
                        this.$message.error(res.d.msg);
                    }
                } else {
                    this.$message.error(res.e);
                }
            })
        },
        selectCoupon() {
            this.showSelectCouponVisible = true;
        },
        doSelectCoupon(data) {
            if (!data || !data.returnItem) {
                this.$message.error("请选择券");
                return;
            }
            var couponInfo = data.returnItem;
            if (this.form.couponInfoList != null) {
                if (this.form.couponInfoList.some(item => item.ruleID == couponInfo.ID)) {
                    this.$message.error("该券已添加，请勿重复选择");
                    return;
                }
            }
            if (this.deleteCouponRuleList != null) {
                var delCouponIndex = this.deleteCouponRuleList.findIndex(
                    item => item.ruleID == couponInfo.ID //添加了已删除券
                );
                if (delCouponIndex > -1) {
                    this.$message.error("该券已投放，请先删除保存配置后重新选择投放");
                    return;
                }
            }
            this.form.couponInfoList.push({
                putID: 0,
                ruleID: couponInfo.ID, //券模板ID
                couponName: couponInfo.Name,
                storeCount: couponInfo.StoreCount,
                storeOverCount: couponInfo.StoreOverCount,
                type: couponInfo.Type,
                typeName: couponInfo.TypeName,
                putInCount: "",
                remainCount: "",
                rewardCount: "",
                isDel: false
            });
            console.log("整理券信息：", couponInfo);
            this.showSelectCouponVisible = false;
        },
        delCoupon(index) {
            var coupon = this.form.couponInfoList[index];
            if (coupon != null) {
                this.form.couponInfoList.splice(index, 1);
                if (coupon.putID && coupon.putID > 0) {
                    coupon.isDel = true;
                    this.deleteCouponRuleList.push(coupon);
                }
            }
        },
        putInCountChange(type, index) {
            if (type != 1 && type != 2) {
                return;
            }
            var coupon = this.form.couponInfoList[index];
            if (coupon != null) {
                if (type == 2) {
                    if (coupon.putInCount > coupon.storeOverCount) {
                        this.$message.error("该券可用库存不够");
                        coupon.putInCount = "";
                        return;
                    }
                    if (coupon.rewardCount > 0 && coupon.putInCount < coupon.rewardCount) {
                        this.$message.error("该券投放库存不足");
                        coupon.putInCount = "";
                        return;
                    }
                    coupon.putInCount = putInCount;
                    coupon.remainCount = putInCount;
                }

                if (type == 1 && coupon.putInCount > 0) {
                    if (coupon.putInCount < coupon.rewardCount) {
                        this.$message.error("该券投放库存不足");
                        coupon.rewardCount = "";
                        return;
                    }
                }
            }
        },
        showModify(type, index) {
            if (type != 1 && type != 2) {
                return;
            }
            this.modifyFormData = {
                title: type == 1 ? "调整单次发放量" : "调整券投放量",
                type: type,
                count: 0,
                index: index
            };
            this.modifyDialogVisible = true;
        },
        doModify() {
            if (!this.modifyFormData.count || this.modifyFormData.count == 0) {
                this.$message.error("请填写调整数量");
                return;
            }

            if (this.modifyFormData.type == 2) {
                if (
                    this.modifyFormData.index == null ||
                    this.form.couponInfoList.count <= this.modifyFormData.index
                ) {
                    this.$message.error("参数异常");
                    return;
                }
                var coupon = this.form.couponInfoList[this.modifyFormData.index];
                if (coupon == null) {
                    this.$message.error("参数异常");
                    return;
                }
                var modifyPutInCount = this.modifyFormData.count;
                if (modifyPutInCount > coupon.storeOverCount) {
                    this.$message.error("库存不够");
                    return;
                }
                coupon.remainCount = coupon.remainCount + modifyPutInCount;
                coupon.putInCount = coupon.putInCount + modifyPutInCount;
                coupon.updatePutInCount = coupon.updatePutInCount || 0;
                coupon.updatePutInCount = coupon.updatePutInCount + modifyPutInCount;
            } else {
                this.$message.error("参数异常");
                return;
            }
            this.modifyDialogVisible = false;
        },
    },
    created() {
    }

}

</script>

<style scoped>
.mg-search-box {
    margin-left: 60px;
    width: 67%;
}

.status {
    font-size: 28px;
    position: relative;
    top: 5px;
}

.status2 {
    color: rgb(255, 0, 0);
}

.status1 {
    color: rgb(132, 135, 138);
}

.status1 {
    color: #00fb00;
}

.statusfalse {
    color: red;
}

.top20 {
    margin-top: 20px;
    margin-left: 170px;
    margin-bottom: 20px;
}

.portlet-title {
    margin-bottom: 10px;
    padding: 0 10px;
    background: #eee;
    color: #666;
    font-size: 16px;
    line-height: 40px;
}
</style>
