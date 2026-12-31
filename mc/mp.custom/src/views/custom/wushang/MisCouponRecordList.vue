<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" url="/wushang/misCouponRecordList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="发放状态">
                                <el-select v-model="searchData.status" filterable clearable placeholder="请选择武发放状态">
                                    <el-option v-for="item in statusList" :key="item.val" :value="item.val"
                                        :label="item.txt"></el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="猫酷券模板编号">
                                <el-input v-model="searchData.ruleNo" clearable placeholder="请选择输入券模板编号"></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="手机号">
                                <el-input v-model="searchData.mobile" clearable placeholder="请输入手机号"></el-input>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>

            <!-- <template #ActionBtn>
                <el-button plain size="small" @click="edit()" type="primary">新增</el-button>
            </template> -->

            <template #TableContent>
                <el-table-column prop="mallCouponName" label="猫酷券名称"></el-table-column>
                <el-table-column prop="ruleNo" width="180" label="猫酷券模板编号"></el-table-column>
                <el-table-column prop="mobile" width="180" label="手机号"></el-table-column>
                <el-table-column prop="refId" label="外部编号"></el-table-column>
                <el-table-column prop="misCouponName" label="海鼎券名称"></el-table-column>
                <el-table-column prop="misCouponCode" label="海鼎券id"></el-table-column>
                <el-table-column prop="sendTime" label="发放时间"></el-table-column>
                <el-table-column prop="status" label="发放状态">
                    <template slot-scope="{ row }">
                        <span> {{ row.status == 1 ? "成功" : "失败" }} </span>
                    </template>
                </el-table-column>
                <el-table-column prop="id" width="280" label="最后修改人/修改时间">
                    <template slot-scope="{ row }">
                        <span> {{ row.updator == null ? "" : `【${row.updator}】` }}{{ row.updateTime }} </span>
                    </template>
                </el-table-column>
                <el-table-column prop="applyTimeStr" label="操作">
                    <template slot-scope="{ row }">
                        <el-button v-if="row.status != 1" @click="retryMisCoupon(row.id)" type="text" size="small">重试
                        </el-button>
                    </template>
                </el-table-column>
            </template>
        </customTable>

    </customLayout>
</template>
<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";

import { mapGetters } from "vuex";
import { CustomV3request } from "@/api/customv3Api";

export default {
    components: {
        customTable,
        customLayout
    },
    data() {
        return {
            statusList: [{
                val: 0,
                txt: "未发放"
            }, {
                val: 1,
                txt: "发放成功"
            }, {
                val: 2,
                txt: "发放失败"
            }],
            searchData: {
                crmactcode: null
            }
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
    },
    methods: {
        retryMisCoupon(id) {
            this.$confirm("是否重试发券?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            }).then(() => {
                CustomV3request({ id: id }, "/WuShang/retryMisCoupon").then(res => {
                    if (res.d.data) {
                        this.$refs.customTab.getList();
                        this.$message({
                            type: "success",
                            message: "重试成功!"
                        });
                    } else {
                        this.$message.error(res.e);
                    }
                })
            }).catch(() => {
                this.$message({
                    type: "info",
                    message: "已取消重试"
                });
            });
        },

    }
};
</script>
<style lang="scss" scoped>
</style>
