<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" :SearchFun="searchList"
            downloadUrl="/XADYC/exportMemberDiscountList" uploadUrl="/XADYC/importXADYCMemberDiscount">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="品牌名称">
                                <el-input v-model="searchData.brands" placeholder="请输入品牌名称"></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="楼层">
                                <el-input v-model="searchData.floor" placeholder="请输入楼层"></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="商户位置">
                                <el-input v-model="searchData.storeLocation" placeholder="请输入商户位置"></el-input>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>

            <template #ActionBtn>
                <el-button plain size="small" @click="edit()" type="primary">新增</el-button>
            </template>

            <template #TableContent>
                <el-table-column prop="storeLocation" label="商户位置"></el-table-column>
                <el-table-column prop="floor" width="180" label="楼层"></el-table-column>
                <el-table-column prop="brands" width="180" label="品牌名称"></el-table-column>
                <el-table-column prop="color" label="背景色">
                    <template slot-scope="{ row }">
                        <el-color-picker :disabled="true" v-model="row.color" show-alpha></el-color-picker>
                    </template>
                </el-table-column>
                <el-table-column prop="zhiZunKaDiscount" width="100" label="至尊卡优惠"></el-table-column>
                <el-table-column prop="cuiCanKaDiscount" width="100" label="璀璨卡优惠"></el-table-column>
                <el-table-column prop="binFenKaDiscount" width="100" label="缤纷卡优惠"></el-table-column>
                <el-table-column prop="pointPay" width="120" label="是否积分支付">
                    <template slot-scope="{ row }">
                        <span> {{ row.pointPay ? "是" : "否" }} </span>
                    </template>
                </el-table-column>
                <el-table-column prop="tel" width="120" label="电话"></el-table-column>
                <el-table-column prop="remark1" label="备注1"></el-table-column>
                <el-table-column prop="remark2" label="备注2"></el-table-column>
                <el-table-column prop="remark3" label="备注3"></el-table-column>
                <el-table-column prop="remark4" label="备注4"></el-table-column>
                <el-table-column prop="remark5" label="备注5"></el-table-column>
                <el-table-column prop="id" width="280" label="最后修改人/修改时间">
                    <template slot-scope="{ row }">
                        <span> 【{{ row.updator }}】{{ row.updateTime }} </span>
                    </template>
                </el-table-column>
                <el-table-column width="100" prop="applyTimeStr" fixed="right" label="操作">
                    <template slot-scope="{ row }">
                        <el-button @click="edit(row)" type="text" size="small">编辑</el-button>
                        <el-button @click="del(row.id)" type="text" size="small">删除</el-button>
                    </template>
                </el-table-column>
            </template>
        </customTable>
        <el-dialog width="30%" title="编辑会员折扣" :visible.sync="showEdit">
            <el-form label-position="right" label-width="130px" :model="formData">
                <el-form-item label="品牌名称">
                    <el-input :disabled="formData.id" v-model="formData.brands" placeholder="请输入品牌名称"></el-input>
                </el-form-item>
                <el-form-item label="商户位置">
                    <el-input v-model="formData.storeLocation" placeholder="请输入商户位置"></el-input>
                </el-form-item>
                <el-form-item label="楼层">
                    <el-input v-model="formData.floor" placeholder="请输入楼层"></el-input>
                </el-form-item>
                <el-form-item label="背景色">
                    <el-color-picker v-model="formData.color" show-alpha></el-color-picker>
                </el-form-item>
                <el-form-item label="至尊卡折扣">
                    <el-input v-model="formData.zhiZunKaDiscount" placeholder="请输入至尊卡折扣"></el-input>
                </el-form-item>
                <el-form-item label="璀璨卡折扣">
                    <el-input v-model="formData.cuiCanKaDiscount" placeholder="请输入璀璨卡折扣"></el-input>
                </el-form-item>
                <el-form-item label="缤纷卡折扣">
                    <el-input v-model="formData.binFenKaDiscount" placeholder="请输入缤纷卡折扣"></el-input>
                </el-form-item>
                <el-form-item label="是否积分支付">
                    <el-switch v-model="formData.pointPay">
                    </el-switch>
                </el-form-item>
                <el-form-item label="电话">
                    <el-input v-model="formData.tel" placeholder="请输入电话"></el-input>
                </el-form-item>
                <el-form-item label="备注1">
                    <el-input v-model="formData.remark1" placeholder="请输入备注1"></el-input>
                </el-form-item>
                <el-form-item label="备注2">
                    <el-input v-model="formData.remark2" placeholder="请输入备注2"></el-input>
                </el-form-item>
                <el-form-item label="备注3">
                    <el-input v-model="formData.remark3" placeholder="请输入备注3"></el-input>
                </el-form-item>
                <el-form-item label="备注4">
                    <el-input v-model="formData.remark4" placeholder="请输入备注4"></el-input>
                </el-form-item>
                <el-form-item label="备注5">
                    <el-input v-model="formData.remark5" placeholder="请输入备注5"></el-input>
                </el-form-item>
            </el-form>
            <div slot="footer" class="dialog-footer">
                <el-button @click="showEdit = false">取 消</el-button>
                <el-button type="primary" @click="Save">确 定</el-button>
            </div>
        </el-dialog>
    </customLayout>
</template>
<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";

import { mapGetters } from "vuex";
import { getMemberDiscountList, saveXADYCMemberDiscount, delXADYCMemberDiscount } from "@/api/xadyc-api";
export default {
    components: {
        customTable,
        customLayout
    },
    data() {
        return {
            formData: {
                storeLocation: null,
                floor: null,
                brands: null,
                color: null,
                zhiZunKaDiscount: null,
                cuiCanKaDiscount: null,
                binFenKaDiscount: null,
                pointPay: null,
                tel: null,
                remark1: null,
                remark2: null,
                remark3: null,
                remark4: null,
                remark5: null
            },
            searchData: {
            },
            showEdit: false
        };
    },
    computed: {
        ...mapGetters(["mallId"]),
    },
    methods: {
        searchList: getMemberDiscountList,
        async edit(row) {
            if (row) {
                this.formData = row
            } else {
                this.formData = {
                    storeLocation: null,
                    floor: null,
                    brands: null,
                    color: null,
                    zhiZunKaDiscount: null,
                    cuiCanKaDiscount: null,
                    binFenKaDiscount: null,
                    pointPay: null,
                    tel: null,
                    remark1: null,
                    remark2: null,
                    remark3: null,
                    remark4: null,
                    remark5: null
                };
            }
            this.showEdit = true;
        },
        del(id) {
            this.$confirm("是否删除折扣?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            }).then(() => {
                delXADYCMemberDiscount({ id: id }).then(res => {
                    if (res.d.data) {
                        this.$refs.customTab.getList();
                        this.$message({
                            type: "success",
                            message: "删除成功!"
                        });
                    } else {
                        this.$message.error(res.e);
                    }
                })
            }).catch(() => {
                this.$message({
                    type: "info",
                    message: "已取消删除"
                });
            });
        },
        async Save() {
            let res = await saveXADYCMemberDiscount(this.formData)
            if (res.m == 1) {
                if (res.d.bizCode == 1) {
                    this.showEdit = false
                    this.$message.success("保存成功");
                    this.$refs.customTab.getList()
                } else {
                    this.$message.error(res.d.msg)
                }
            } else {
                this.$message.error(res.e)
            }
        },
    }
};
</script>
<style lang="scss" scoped>

</style>
