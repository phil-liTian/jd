<template>
    <customLayout>
        <el-form ref="dataForm" label-width="180px" style="margin-top: 20px;" :model="formData">
            <div style="width: 1300px;">
                <el-form-item label="查询时间" prop="queryYearValue" style="width:700px"
                    :rules='[{ required: true, message: "请输入查询时间", trigger: "blur" }]'>
                    <el-date-picker v-model="formData.queryYearValue" type="year" placeholder="选择年" format="yyyy" value-format="yyyy">
                    </el-date-picker>
                </el-form-item>
                <el-form-item label="visa金额时间" prop="dateValue" style="width:700px"
                    :rules='[{ required: true, message: "请输入visa金额时间", trigger: "blur" }]'>
                    <el-date-picker v-model="formData.dateValue" type="daterange" range-separator="至"
                        start-placeholder="开始日期" format="yyyy-MM-dd" value-format="yyyy-MM-dd" end-placeholder="结束日期">
                    </el-date-picker>
                </el-form-item>
                <el-form-item label="总金额时间" prop="totalValue" style="width:700px"
                    :rules='[{ required: true, message: "请输入总金额时间", trigger: "blur" }]'>
                    <el-date-picker v-model="formData.totalValue" type="daterange" range-separator="至"
                        start-placeholder="开始日期" format="yyyy-MM-dd" value-format="yyyy-MM-dd" end-placeholder="结束日期">
                    </el-date-picker>
                </el-form-item>
                <el-form-item style="margin-top: 20px">
                    <el-button size="medium" class="wd-80" type="primary" @click="submitForm()">保存</el-button>
                    <el-button size="medium" class="wd-80" @click="$router.go(-1)">取消</el-button>
                </el-form-item>
            </div>
        </el-form>
    </customLayout>
</template>

<script>


import customLayout from "@/components/customLayout";
import coupon from "@/components/Coupon";
import { mapGetters } from "vuex";
import { getVisaConfig, addVisaConfig, getConsumeConfig, addConsumeConfig,addQueryYearConfig,getQueryYearConfig } from "@/api/bandao-api";
export default {
    components: {
        customLayout,
        coupon
    },
    data() {
        return {
            formData: {
                dateValue: '',
                totalValue: '',
                queryYearValue: '',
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

        };
    },
    mounted() { },
    async created() {
        getVisaConfig({}).then(res => {
            if (res.m === 1 && res.d.bizCode == 1) {
                var configValue = res.d.data.configValue
                var configObj = JSON.parse(configValue);
                this.formData.dateValue = [configObj.StartTime, configObj.EndTime]
            } else {
                //this.$message.error(res.e || res.d.msg)
            }
        })
        getConsumeConfig({}).then(res => {
            if (res.m === 1 && res.d.bizCode == 1) {
                var configValue = res.d.data.configValue
                var configObj = JSON.parse(configValue);
                this.formData.totalValue = [configObj.StartTime, configObj.EndTime]
            } else {
                //this.$message.error(res.e || res.d.msg)
            }
        })
        getQueryYearConfig({}).then(res => {
            if (res.m === 1 && res.d.bizCode == 1) {
                var configValue = res.d.data.configValue
                this.formData.queryYearValue = configValue
            } else {
                //this.$message.error(res.e || res.d.msg)
            }
        })
    },

    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        submitForm() {
            this.$refs["dataForm"].validate(valid => {
                console.log(this.formData)
                if (valid) {
                    addVisaConfig({ configValue: JSON.stringify({ StartTime: this.formData.dateValue[0], EndTime: this.formData.dateValue[1] }) }).then(res => {
                        if (res.m === 1 && res.d.data) {
                            this.$message.success("保存成功")
                            //location.reload(true);
                        } else {
                            this.$message.error(res.e || res.d.msg)
                        }
                    })
                    addConsumeConfig({ configValue: JSON.stringify({ StartTime: this.formData.totalValue[0], EndTime: this.formData.totalValue[1] }) }).then(res => {
                        if (res.m === 1 && res.d.data) {
                            this.$message.success("保存成功")
                            //location.reload(true);
                        } else {
                            this.$message.error(res.e || res.d.msg)
                        }
                    })
                    addQueryYearConfig({ configValue: this.formData.queryYearValue }).then(res => {
                        if (res.m === 1 && res.d.data) {
                            this.$message.success("保存成功")
                            //location.reload(true);
                        } else {
                            this.$message.error(res.e || res.d.msg)
                        }
                    })
                } else {
                    return false;
                }
            });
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