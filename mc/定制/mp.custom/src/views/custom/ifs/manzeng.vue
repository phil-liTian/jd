<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" :SearchFun="searchList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="配置名称">
                                <el-input style="width:55%" type="configName" v-model="searchData.configName"
                                    placeholder="配置名称"></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="满赠规则id">
                                <el-input style="width:55%" type="ibrId" v-model.number="searchData.ibrId"
                                    placeholder="满赠规则id">
                                </el-input>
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
                <el-table-column prop="ibrId" label="满赠规则id"></el-table-column>
                <el-table-column prop="configName" width="180" label="配置名称"></el-table-column>
                <el-table-column prop="id" width="280" label="最后修改人/修改时间">
                    <template slot-scope="{ row }">
                        <span> 【{{ row.updator }}】{{ row.updateTime }} </span>
                    </template>
                </el-table-column>
                <el-table-column prop="applyTimeStr" label="操作">
                    <template slot-scope="{ row }">
                        <el-button @click="edit(row)" type="text" size="small">编辑</el-button>
                        <el-button @click="del(row.id)" type="text" size="small">删除</el-button>
                    </template>
                </el-table-column>
            </template>
        </customTable>
        <el-dialog width="30%" title="满赠规则配置" :visible.sync="showEdit">
            <el-form label-position="right" label-width="130px" :model="formData">
                <el-form-item label="配置名称">
                    <el-input style="width:55%" type="configName" v-model.number="formData.configName"
                        placeholder="配置名称"></el-input>
                </el-form-item>
                <el-form-item label="满赠规则id" prop="ibrId">
                    <el-input style="width:55%" type="ibrId" v-model.number="formData.ibrId" placeholder="满赠规则id">
                    </el-input>
                </el-form-item>
            </el-form>
            <div slot="footer" class="dialog-footer">
                <el-button @click="showEdit = false">取 消</el-button>
                <el-button type="primary" @click="save">确 定</el-button>
            </div>
        </el-dialog>
    </customLayout>
</template>
<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";

import { mapGetters } from "vuex";
import { getManzengRuleList, saveManzengRule, delManzengRule } from "@/api/ifs-api";
import { getCouponRules } from "@/api/common"

export default {
    components: {
        customTable,
        customLayout
    },
    data() {
        return {
            formData: {
                configName: null,
                ibrId: null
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
    },
    methods: {
        searchList: getManzengRuleList,
        async edit(row) {
            if (row) {
                this.formData = row
            } else {
                this.formData = {
                    configName: null,
                    ibrId: null
                };
            }
            this.showEdit = true;
        },
        del(id) {
            this.$confirm("是否删除配置?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            }).then(() => {
                delManzengRule({ id: id }).then(res => {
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
        async save() {
            var res = await saveManzengRule(this.formData)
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
        async remoteMethod(query, row) {
            let requestModes = { platformRuleNo: query, pageIndex: 1, pageSize: 10 }
            let coupontemplates = await getCouponRules(requestModes)
            if (coupontemplates.m == 1 && coupontemplates.d.bizCode == 1) {
                this.coupontemplate = coupontemplates.d.data
                if (row) {
                    this.$nextTick(n => {
                        this.formData = row;
                    })
                }
            }
        },
        mallcooCouponChange(val) {
            console.info(this.formData)
            let temp = this.coupontemplate.filter(x => x.ID == val);
            this.formData.couponId = val
            if (temp.length == 1) {
                this.formData.couponName = temp[0].Name
                this.formData.ruleNo = temp[0].RuleNo
                this.formData.type = temp[0].Type
                this.formData.typeName = temp[0].TypeName
            }

        }
    }
};
</script>
<style lang="scss" scoped>
</style>
