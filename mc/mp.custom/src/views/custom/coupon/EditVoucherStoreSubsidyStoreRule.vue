<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>基础信息管理</h1>
            </div>

            <div class="mg-con-box">
                <div class="mg-edit-box">
                    <el-form ref="formData" :rules="rules" :model="formData" label-width="180px">
                        <el-form-item label="券规则名称:" prop="title" style="width: 606px">
                            <span>{{ formData.couponRuleNo }}</span>
                        </el-form-item>
                        <el-form-item label="券规则编号:" prop="title" style="width: 606px">
                            <span>{{ formData.couponRuleName }}</span>
                        </el-form-item>
                        <el-form-item label="单张成本:" prop="title" style="width: 606px">
                            <span>{{ formData.singleCosts }} 元</span>
                        </el-form-item>
                        <el-form-item label="单张补贴:" prop="title" style="width: 606px">
                            <span>{{ formData.subsidy }} 元</span>
                        </el-form-item>
                        <el-form-item label="面额:" prop="title" style="width: 606px">
                            <span>{{ formData.reduceMoney }} 元</span>
                        </el-form-item>

                        <el-table :data="formData.shops" :key="tableKey">
                            <el-table-column label="商家Id" prop="ShopId"></el-table-column>
                            <el-table-column label="商户名称" prop="ShopName"></el-table-column>
                            <el-table-column label="楼层铺位号" prop="Block"></el-table-column>
                            <el-table-column label="商户补贴比例(%)" prop="Ratio">
                                <template slot-scope="scope">
                                    <el-input-number v-model="scope.row.Ratio"></el-input-number>
                                </template>
                            </el-table-column>
                            <el-table-column label="最后修改" prop="">
                                <template slot-scope="scope">
                                    <span v-if="scope.row.UpdateTime">
                                        {{ scope.row.UpdateTime }},{{ scope.row.Updator }}
                                    </span>
                                </template>
                            </el-table-column>
                        </el-table>

                        <el-form-item style="margin-top: 20px">
                            <el-button size="medium" class="wd-80" type="primary" @click="submitForm()">保存</el-button>
                            <el-button size="medium" class="wd-80" @click="$router.go(-1)">取消</el-button>
                        </el-form-item>
                    </el-form>
                </div>
            </div>
        </div>
    </div>
</template>
<script>
import customUpload from "@/components/customUpload";
import customDateTime from "@/components/customDateTimeV2";
import QuillEditor from "@/components/QuillEditor";
import { formatImgUrl, uploadSuccess } from "@/utils";
import { mapGetters } from "vuex";

import { getVoucherStoreSubsidyCouponRuleDetail, editVoucherStoreSubsidyCouponRule } from "@/api/coupon-voucherstoresubsidy";

import { GetGiftActivityDetail, SaveGiftActivityConfig } from "@/api/dlsdgc-api";

export default {
    components: {
        customUpload,
        customDateTime,
        QuillEditor
    },
    data() {
        return {
            tableKey: Math.random(),
            formData: {
                id: 0,
                couponRuleId: 0,
                couponRuleName: '',
                couponRuleNo: '',
                shops: [],
            },
            ruleData: {
                mallId: 0,
                id: 0,
                couponRuleId: 0,
            },
        };
    },
    mounted() {
        this.formData.id = this.$route.query.id || 0;
        this.formData.couponRuleId = this.$route.query.cvrid || 0;
        this.formData.couponRuleNo = this.$route.query.cvrNo || 0;
        this.getDetail();
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        async getDetail() {
            await getVoucherStoreSubsidyCouponRuleDetail(this.formData).then(res => {
                if (res.m == 1 && res.d) {
                    this.formData.id = res.d.ID;
                    this.formData.couponRuleId = res.d.CouponRuleId;
                    this.formData.couponRuleNo = res.d.CouponRuleNo;
                    this.formData.couponRuleName = res.d.CouponRuleName;
                    this.formData.singleCosts = res.d.SingleCosts;
                    this.formData.subsidy = res.d.Subsidy;
                    this.formData.reduceMoney = res.d.ReduceMoney;
                    if (res.d.Shops) {
                        res.d.Shops.forEach(o => {
                            this.formData.shops.push(o);
                        })
                    }
                    //this.tableKey = Math.random();
                }
            });
        },
        getGiftActivityDetail() {

        },
        submitForm() {
            this.$refs.formData.validate(async (valid) => {
                this.formData.shops.forEach(o => {
                    if(o.Ratio<0){
                        valid = false;
                    }
                })
                if (valid) {
                    this.formData.mallID = this.mallId;
                    await editVoucherStoreSubsidyCouponRule(this.formData).then(o => {
                        if (o.m == 1) {
                            this.$message.success('保存成功');
                            this.$router.go(-1)
                        } else {
                            this.$message.error('保存失败');
                        }
                    });
                } else {
                    this.$message.error('补贴比例填写错误！');
                    return false;
                }
            });
        }
    }
};
</script>
  