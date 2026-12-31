<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" url="/wushang/activityCodeList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="武商活动主题">
                                <el-select v-model="searchData.crmactcode" filterable clearable placeholder="请选择武商活动主题">
                                    <el-option v-for="item in actList" :key="item.actcode" :value="item.actcode"
                                        :label="`【${item.actcode}】${item.actname}`"></el-option>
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
                <el-table-column prop="id" label="活动类型">
                    <template slot-scope="{ row }">
                        <span v-if="row.type == 1">团购</span>
                        <span v-if="row.type == 2">积分换礼</span>
                        <span v-if="row.type == 3">车场</span>
                    </template>
                </el-table-column>
                <el-table-column prop="crmactcode" label="武商活动编号"></el-table-column>
                <el-table-column prop="crmactname" width="180" label="武商活动名称"></el-table-column>
                <el-table-column prop="mpActivityId" width="180" label="猫酷活动id">
                    <template slot-scope="{ row }">
                        <span v-if="row.type <= 2">{{  row.mpActivityId  }}</span>
                        <span v-else>-</span>
                    </template>
                </el-table-column>
                <el-table-column prop="mpActivityName" label="猫酷活动名称">
                    <template slot-scope="{ row }">
                        <span v-if="row.type <= 2">{{  row.mpActivityName  }}</span>
                        <span v-else>-</span>
                    </template>
                </el-table-column>
                <el-table-column prop="id" width="300" label="活动时间">
                    <template slot-scope="{ row }">
                        <span v-if="row.type == 3">{{  row.begin  }}-{{  row.end  }}</span>
                        <span v-else>-</span>
                    </template>
                </el-table-column>
                <el-table-column prop="id" width="280" label="最后修改人/修改时间">
                    <template slot-scope="{ row }">
                        <span> 【{{  row.updator  }}】{{  row.updateTime  }} </span>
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
        <el-dialog width="50%" title="编辑" :visible.sync="showEdit">
            <el-form label-position="right" label-width="130px" ref="save_form" :model="formData">
                <el-form-item label="活动类型">
                    <el-select @change="type_select" :style="{ width: '100%' }" v-model="formData.type" filterable
                        clearable placeholder="请选择活动类型">
                        <el-option v-for="item in ActivityType" :key="item.id" :value="item.id" :label="item.val">
                        </el-option>
                    </el-select>
                </el-form-item>
                <el-form-item label="武商活动主题">
                    <el-select :style="{ width: '100%' }" @change="wsActivitySelect" v-model="formData.crmactcode"
                        filterable clearable placeholder="请选择武商活动主题">
                        <el-option v-for="item in actList" :key="item.actcode" :value="item.actcode"
                            :label="`【${item.actcode}】${item.actname}`"></el-option>
                    </el-select>
                </el-form-item>
                <el-form-item v-if="formData.type == 1" label="团购">
                    <el-link @click="showdetail23 = true" type="primary">
                        {{  formData.mpActivityId ? formData.mpActivityName : "选择团购"  }}</el-link>
                </el-form-item>
                <el-form-item v-if="formData.type == 2" label="积分换礼">
                    <el-link @click="showdetail174 = true" type="primary">{{
                         formData.mpActivityId ? formData.mpActivityName : "选择礼品" 
                        }}</el-link>
                </el-form-item>
                <el-form-item v-if="formData.type == 3" label="活动时间">
                    <custom-date-time ref="custombeginEnd" v-model="formData" beginKey="begin" endKey="end">
                    </custom-date-time>
                </el-form-item>
                <el-form-item v-if="formData.type == 3" prop="worth" :rules="[
                    { required: true, message: '必填项', trigger: ['blur', 'change'] },
                ]" :label="worthtitle">
                    <el-input v-model="formData.worth" type="number"
                        :placeholder="`请输入${worthtitle}${formData.type == 3 ? '(元/积分)' : ''}`"></el-input>
                </el-form-item>
                <el-form-item v-if="formData.type == 2 || formData.type == 1" label="券价值">
                    <el-row style="margin-top: 10px;" :gutter="3" v-for="(item, index) in formData.couponConfig"
                        :key="index">
                        <el-col :span="11">
                            <el-select :style="{ width: '100%' }" @focus="mallcooCouponfocus(index)"
                                @change="mallcooCouponChange" clearable placeholder="请输入券模板名称" v-model="item.ruleNo"
                                filterable remote :remote-method="remoteMethod">
                                <el-option v-for="(item, index) in coupontemplate" :key="index" :label="item.Name"
                                    :value="item.RuleNo">
                                    {{  item.RuleNo  }}-{{  item.Name  }}
                                </el-option>
                            </el-select>
                        </el-col>
                        <el-col :span="6">
                            <el-input placeholder="请输入价值" type="number" v-model="item.price" clearable>
                            </el-input>
                        </el-col>
                        <el-col :span="1">
                            <el-button type="danger" @click="delcouponConfig(index)" icon="el-icon-delete" circle>
                            </el-button>
                        </el-col>
                    </el-row>
                    <el-row style="margin-top: 10px;">
                        <el-col :span="10">
                            <el-button @click="addCoupon">添加券</el-button>
                        </el-col>
                    </el-row>
                </el-form-item>
            </el-form>
            <div slot="footer" class="dialog-footer">
                <el-button @click="showEdit = false">取 消</el-button>
                <el-button type="primary" @click="save">确 定</el-button>
            </div>
            <el-dialog title="" :visible.sync="showdetail23" width="80%" center append-to-body>
                <detail23 :mallId="this.mallId.toString()" :detailType="23" @selectDetailHandle="stuanHandle">
                </detail23>
            </el-dialog>

            <el-dialog title="" :visible.sync="showdetail174" width="80%" center append-to-body>
                <detail174 :mallId="this.mallId.toString()" :detailType="174" @selectDetailHandle="giftHandle">
                </detail174>
            </el-dialog>
        </el-dialog>
    </customLayout>
</template>
<script>
import customLayout from "@/components/customLayout";
import customTable from "@/components/customTableV2";

import { mapGetters } from "vuex";
import { CustomV3request } from "@/api/customv3Api";
import detail23 from "@/components/System/detail23.vue"; //团购详情
import detail174 from "@/components/System/detail174.vue"; //礼品详情
import customDateTime from "@/components/customDateTimeV2";
import { getCouponRules } from "@/api/common"

export default {
    components: {
        customTable,
        customLayout,
        detail23,
        detail174,
        customDateTime
    },
    data() {
        return {
            coupontemplate: [],
            actList: [],
            platformTypes: [
                5, 3, 6
            ],
            lockplatformTypes: false,
            worthtitle: "价值",
            ActivityType: [
                {
                    id: 1,
                    val: "团购"
                },
                {
                    id: 2,
                    val: "积分换礼"
                },
                {
                    id: 3,
                    val: "车场"
                }
            ],
            showdetail23: false,
            showdetail174: false,
            formData: {
                begin: null,
                end: null,
                crmactarea: null,
                crmactcode: null,
                crmactname: null,
                crmacttype: null,
                crmbranchcode: null,
                crmbranchname: null,
                crmenddate: null,
                crmendtime: null,
                crmexchangeUpPoint: null,
                crmpointLevel: null,
                crmpointStart: null,
                crmrate: null,
                crmstartdate: null,
                crmstarttime: null,
                crmstatus: null,
                id: 0,
                mpActivityId: null,
                mpActivityName: null,
                type: null,
                worth: 0
            },
            searchData: {
                crmactcode: null
            },
            showEdit: false,
            formDatacouponConfig_index: null
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
        CustomV3request({}, "/wushang/getActinfo").then(res => {
            if (res.m == 1 && res.d.bizCode == 1) {
                res.d.data.actList.splice(0,0,{actname:"st",actcode:"st"})
                this.actList = res.d.data.actList;
            }
        });
    },
    methods: {
        async edit(row) {
            if (row) {
                for (let item of row.couponConfig) {
                    debugger
                    await this.remoteMethod(item.ruleNo, row)
                }
                this.formData = row;
            } else {
                this.formData = {
                    begin: null,
                    end: null,
                    crmactarea: null,
                    crmactcode: "st",
                    crmactname: "st",
                    crmacttype: null,
                    crmbranchcode: null,
                    crmbranchname: null,
                    crmenddate: null,
                    crmendtime: null,
                    crmexchangeUpPoint: null,
                    crmpointLevel: null,
                    crmpointStart: null,
                    crmrate: null,
                    crmstartdate: null,
                    crmstarttime: null,
                    crmstatus: null,
                    id: 0,
                    mpActivityId: null,
                    mpActivityName: null,
                    type: null,
                    worth: null,
                    couponConfig: []
                };
            }
            this.showEdit = true;
        },
        del(id) {
            this.$confirm("是否删除活动?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            })
                .then(() => {
                    CustomV3request({ id: id }, "/WuShang/delActivityCode").then(res => {
                        if (res.d.data) {
                            this.$refs.customTab.getList();
                            this.$message({
                                type: "success",
                                message: "删除成功!"
                            });
                        } else {
                            this.$message.error(res.e);
                        }
                    });
                })
                .catch(() => {
                    this.$message({
                        type: "info",
                        message: "已取消删除"
                    });
                });
        },
        async save() {
            this.$refs.save_form.validate(async (valid) => {
                if (valid) {
                    let res = await CustomV3request(this.formData, "/WuShang/saveActivityCode");
                    if (res.m == 1) {
                        if (res.d.bizCode == 1) {
                            this.$message.success("保存成功");
                            this.$refs.customTab.getList();
                            this.showEdit = false;
                        } else {
                            this.$message.error(res.d.msg);
                        }
                    } else {
                        this.$message.error(res.e);
                    }
                }
            })
        },
        stuanHandle(select_row) {
            if (select_row) {
                this.formData.mpActivityId = select_row.ID;
                this.formData.mpActivityName = select_row.Name;
                this.showdetail23 = false;
            }
        },
        giftHandle(select_row) {
            if (select_row) {
                this.formData.mpActivityId = select_row.ID;
                this.formData.mpActivityName = select_row.Name;
                this.showdetail174 = false;
            }
        },
        wsActivitySelect(val) {
            if (val) {
                let temp = this.actList.filter(x => x.actcode == val);
                if (temp.length >= 1) {
                    for (let item in temp[0]) {
                        this.formData["crm" + item] = temp[0][item];
                    }
                }
            }
            console.info(val);
        },
        type_select(val) {
            if (val == 3) {
                this.worthtitle = "单价";
            } else {
                this.worthtitle = "价值";
            }
        },
        addCoupon() {
            this.formData.couponConfig.push({
                ruleNo: null,
                ruleName: null,
                price: null
            })
        },
        mallcooCouponChange(val) {
            for (let index in this.formData.couponConfig) {
                if (this.formDatacouponConfig_index != index && this.formData.couponConfig[index].ruleNo == val) {
                    this.$message.warning("券码重复");
                    this.formData.couponConfig[this.formDatacouponConfig_index].ruleNo = null
                    return
                }
            }
            let temp = this.coupontemplate.filter(x => x.RuleNo == val);
            if (temp.length == 1) {
                this.formData.couponConfig[this.formDatacouponConfig_index].ruleName = temp[0].Name
                this.formData.couponConfig[this.formDatacouponConfig_index].ruleNo = temp[0].RuleNo
                this.formData.couponConfig[this.formDatacouponConfig_index].couponId = temp[0].ID
            }
        },
        mallcooCouponfocus(index) {
            this.formDatacouponConfig_index = index
        },
        async remoteMethod(query, row, paramter, index = 0) {
            let requestModes = { platformRuleNo: query, pageIndex: 1, pageSize: 10 }
                if (paramter) {
                    requestModes = paramter
                }
                let coupontemplates = await getCouponRules(requestModes)
                if (coupontemplates.m == 1 && coupontemplates.d.bizCode == 1) {
                    if (coupontemplates.d.data == null || coupontemplates.d.data.length == 0)  {
                        if(this.platformTypes.length  > index) {
                             requestModes.platformType = this.platformTypes[index]
                            this.lockplatformTypes = true
                            this.remoteMethod(query, row, requestModes, index+ 1)
                        }
                       
                    } else {
                        this.coupontemplate = coupontemplates.d.data
                        this.lockplatformTypes = false
                    }
                    if (row) {
                        this.$nextTick(n => {
                            this.formData = row;
                        })
                    }
                }
        },
        delcouponConfig(index) {
            this.formData.couponConfig.splice(index, 1)
        }
    }
};
</script>
<style lang="scss" scoped>
</style>
