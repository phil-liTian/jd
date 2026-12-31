<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>
            <div class="mg-con-box">
                <div class="mg-edit-box">
                    <el-form ref="searchData" :model="searchData" label-width="180px">
                        <el-form-item label="券码：" prop="vCode"
                            :rules="{ required: true, message: '请输入待作废券码', trigger: 'blur' }">
                            <el-input v-model="searchData.vCode" placeholder="请输入待作废券码" style="width: 250px"
                                type="text"></el-input>
                            &nbsp;&nbsp;&nbsp;&nbsp;
                            <el-button type="info" plain @click="getCouponInfo()" size="medium">查询</el-button>
                        </el-form-item>
                    </el-form>
                    <el-form ref="formData" v-if="showCouponInfo" :model="formData" label-width="220px">
                        <el-form-item label="券名称：" prop="couponName">
                            <span>{{ formData.couponName }}</span>
                        </el-form-item>
                        <el-form-item label="用户昵称：" prop="nickName">
                            <span>{{ formData.nickName }}</span>
                        </el-form-item>
                        <el-form-item label="用户ID：" prop="userId">
                            <span>{{ formData.userId }}</span>
                        </el-form-item>
                        <el-form-item label="用户手机号：" prop="mobile">
                            <span>{{ formData.mobile }}</span>
                        </el-form-item>
                        <el-form-item label="作废原因：" prop="remark">
                            <el-input v-model="formData.remark" placeholder="请输入作废原因" style="width: 250px"
                                type="text"></el-input>
                        </el-form-item>

                        <el-form-item style="margin-top: 20px">
                            <el-button size="medium" type="primary" @click="cancelByVCode">作废券</el-button>
                        </el-form-item>

                    </el-form>
                </div>
            </div>
        </div>
    </div>
</template>

<script>
import { mapGetters } from "vuex";
import { GetCouponInfo, CancelByVCodes } from "@/api/shangjia-api";

export default {
    components: {},
    data() {
        return {
            showCouponInfo: false,
            searchData: {
                vCode: ""
            },
            formData: {
                vCode: '',
                userId: null,
                mobile: '',
                userName: '',
                nickName: '',
                couponName: '',
                subtitle: '',
                remark: '',
            }
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        getCouponInfo() {
            let newStr = this.searchData.vCode.replace(/\s/g, "");
            this.searchData.vCode = newStr;
            this.$refs.searchData.validate(valid => {
                if (valid) {
                    this.searchData.mallID = this.mallID;
                    GetCouponInfo(this.searchData).then(res => {
                        if (res.m == 1) {
                            if (res.d.bizCode == 1) {
                                this.showCouponInfo = true;
                                this.formData = res.d.data;
                                this.formData.couponName = res.d.data.cardVoucherRuleName;

                            } else {
                                this.$message.error(res.d.msg);
                            }
                        } else {
                            this.$message.error(res.e);
                        }
                    });
                }
            });
        },
        cancelByVCode() {
            this.formData.mallID = this.mallID;
            this.formData.vCode = this.searchData.vCode;
            CancelByVCodes(this.formData).then(res => {
                if (res.m == 1) {
                    if (res.d.bizCode == 1) {
                        this.$message({
                            message: "保存成功",
                            type: "success",
                            onClose: () => {
                                this.searchData.vCode = '';
                                this.showCouponInfo = false;
                            }
                        });

                    } else {
                        this.$message.error(res.d.msg);
                    }
                } else {
                    this.$message.error(res.e);
                }
            });
        }
    }
};


</script>
