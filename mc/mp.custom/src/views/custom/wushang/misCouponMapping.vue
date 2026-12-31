<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" :SearchFun="searchList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="MIS券">
                                <el-select v-model="searchData.misCouponId" filterable clearable placeholder="请选择勋章">
                                    <el-option v-for="item in MISCouponList" :key="item.id" :value="item.id"
                                        :label="item.name"></el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="猫酷券">
                                <el-select @change="mallcooCouponChange" clearable placeholder="请输入券模板名称"
                                    v-model="searchData.couponId" filterable remote :remote-method="remoteMethod">
                                    <el-option v-for="(item, index) in coupontemplate" :key="index" :label="item.Name"
                                        :value="item.ID">
                                        {{ item.RuleNo }}-{{ item.Name }}
                                    </el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>

            <template #ActionBtn>
                <el-button plain size="small" @click="edit()" type="primary">新增</el-button>
            </template>

            <template #TableContent>
                <el-table-column prop="id" width="80" label="ID"></el-table-column>
                <el-table-column prop="couponId" label="猫酷券模板ID"></el-table-column>
                <el-table-column prop="couponName" width="180" label="猫酷券名称"></el-table-column>
                <el-table-column prop="ruleNo" width="180" label="券模板"></el-table-column>
                <el-table-column prop="typeName" label="券类型"></el-table-column>
                <el-table-column prop="amount" label="券面额"></el-table-column>
                <el-table-column prop="misCouponName" label="MIS券名称"></el-table-column>
                <el-table-column prop="misCouponId" label="MIS券ID"></el-table-column>
                <el-table-column prop="id" width="280" label="最后修改人/修改时间"> <template slot-scope="{ row }">
                        <span> 【{{ row.updator }}】{{ row.updateTime }} </span>
                    </template></el-table-column>
                <el-table-column prop="applyTimeStr" label="操作">
                    <template slot-scope="{ row }">
                        <el-button @click="edit(row)" type="text" size="small">编辑</el-button>
                        <el-button @click="del(row.id)" type="text" size="small">删除</el-button>
                    </template>
                </el-table-column>
            </template>
        </customTable>
        <el-dialog width="30%" title="编辑MIS券映射" :visible.sync="showEdit">
            <el-form label-position="right" label-width="130px" :model="formData">
                <el-form-item label="MIS券">
                    <el-select style="width:55%" @change="MISCouponChange" v-model="formData.misCouponId" filterable
                        clearable placeholder="请选择MIS券">
                        <el-option v-for="item in MISCouponList" :key="item.id" :value="item.id" :label="item.name">
                            {{ item.name }}-{{ item.code }}
                        </el-option>
                    </el-select>
                </el-form-item>
                <el-form-item label="猫酷券">
                    <el-select style="width:55%" @change="mallcooCouponChange" clearable placeholder="请输入券模板名称"
                        v-model="formData.couponId" filterable remote :remote-method="remoteMethod">
                        <el-option v-for="(item, index) in coupontemplate" :key="index" :label="item.Name"
                            :value="item.ID">
                            {{ item.RuleNo }}-{{ item.Name }}
                        </el-option>
                    </el-select>
                </el-form-item>
                <el-form-item label="券面额" prop="amount">
                    <el-input :disabled="formData.misCouponFixed" style="width:55%" type="amount"
                        v-model.number="formData.amount" placeholder="单位(分)"></el-input>
                </el-form-item>
            </el-form>
            <div slot="footer" class="dialog-footer">
                <el-button @click="showEdit = false">取 消</el-button>
                <el-button type="primary" @click="SaveMapping">确 定</el-button>
            </div>
        </el-dialog>
    </customLayout>
</template>
<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";
import { formatImgUrl } from "@/utils";

import { mapGetters } from "vuex";
import { couponMappingList, saveCouponMapping, delCouponMapping, getMisCouponCategory } from "@/api/wushang";
import { getCouponRules } from "@/api/common"

export default {
    components: {
        customTable,
        customLayout
    },
    data() {
        return {
            MISCouponList: [],
            coupontemplate: [],
            formData: {
                couponId: null,
                couponName: null,
                id: null,
                ruleNo: null,
                type: null,
                typeName: null,
                misCouponAmount: null,
                misCouponCode: null,
                misCouponEffectBegin: null,
                misCouponEffectEnd: null,
                misCouponFixed: true,
                misCouponId: null,
                misCouponName: null,
                misCouponOrgCode: null,
                misCouponOrgName: null,
                misCouponType: null,
                misCouponValidity: null
            },
            searchData: {
            },
            showEdit: false
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
        getMisCouponCategory({}).then(res => {
            this.MISCouponList = res.d.data
        })
    },
    methods: {
        searchList: couponMappingList,
        async edit(row) {
            if (row) {
                await this.remoteMethod(row.ruleNo, row)
            } else {
                this.formData = {
                    couponId: null,
                    couponName: null,
                    id: null,
                    ruleNo: null,
                    type: null,
                    typeName: null,
                    misCouponAmount: null,
                    misCouponCode: null,
                    misCouponEffectBegin: null,
                    misCouponEffectEnd: null,
                    misCouponFixed: true,
                    misCouponId: null,
                    misCouponName: null,
                    misCouponOrgCode: null,
                    misCouponOrgName: null,
                    misCouponType: null,
                    misCouponValidity: null
                };
            }
            this.showEdit = true;
            
            console.info(this.formData)
        },
        del(id) {
            this.$confirm("是否删除映射?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            }).then(() => {
                delCouponMapping({ id: id }).then(res => {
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
        async SaveMapping() {
            let res = await saveCouponMapping(this.formData)
            if (res.m == 1) {
                if (res.d.bizCode == 1) {
                    this.$message.success("保存成功");
                    this.$refs.customTab.getList()
                } else {
                    this.$message.error(res.d.msg)
                }
            } else {
                this.$message.error(res.e)
            }
            this.showEdit = false
        },
        formatImgUrl: formatImgUrl,
        async remoteMethod(query, row) {
            let requestModes = { platformRuleNo: query, pageIndex: 1, pageSize: 10 }
            let coupontemplates = await getCouponRules(requestModes)
            if (coupontemplates.m == 1 && coupontemplates.d.bizCode == 1) {
                this.coupontemplate = coupontemplates.d.data
                if(row){
                this.$nextTick(n=> {
                    this.formData = row;
                })
                }
            }
        },
        mallcooCouponChange(val) {
            console.info(this.formData)
            let temp = this.coupontemplate.filter(x => x.ID == val);
            this.formData.couponId = val
            if (temp.length==1) {
                this.formData.couponName = temp[0].Name
                this.formData.ruleNo = temp[0].RuleNo
                this.formData.type = temp[0].Type
                this.formData.typeName = temp[0].TypeName
            }

        },
        MISCouponChange(val) {
            let temp = this.MISCouponList.filter(x => {
                return x.id == val
            })
            this.formData.misCouponAmount = temp[0].amount
            this.formData.misCouponCode = temp[0].code
            this.formData.misCouponEffectBegin = temp[0].effectBegin
            this.formData.misCouponEffectEnd = temp[0].effectEnd
            this.formData.misCouponFixed = temp[0].fixed
            if(this.formData.misCouponFixed){
                this.formData.amount=this.formData.misCouponAmount 
            }
            this.formData.misCouponId = val
            this.formData.misCouponName = temp[0].name
            this.formData.misCouponOrgCode = temp[0].orgCode
            this.formData.misCouponOrgName = temp[0].orgName
            this.formData.misCouponType = temp[0].type
            this.formData.misCouponValidity = temp[0].validity
        }
    }
};
</script>
<style lang="scss" scoped>
</style>
