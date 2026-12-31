<template>
    <customLayout>

        <customTable ref="customTab" downloadUrl="/YiDiGangMp/downloadWhiteUser" v-model="searchData"
            :SearchFun="queryList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="会员手机号">
                                <el-input placeholder="会员手机号" v-model="searchData.mobile" clearable></el-input>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>
            <template #ActionBtn>
                <el-button plain size="small" @click="edit()" type="primary">新增用户</el-button>
                <el-upload class="upload-demo" :action="uploadUrl" :on-success="uploadFile" :show-file-list="false">
                    <el-button plain size="small" type="primary">导入</el-button>
                </el-upload>
            </template>

            <template #TableContent>
                <el-table-column prop="id" label="id"></el-table-column>
                <el-table-column prop="mobile" label="会员手机号"></el-table-column>
                <el-table-column prop="mobile" label="月租类型">
                    <template slot-scope="{ row }">
                        {{ typeTxt(row.type) }}
                    </template></el-table-column>
                <el-table-column prop="unit" label="价格单位">
                    <template slot-scope="{ row }">
                        {{ unitTxt(row.unit) }}
                    </template>
                </el-table-column>
                <!-- <el-table-column prop="toll" label="是否收费">
                    <template slot-scope="{ row }">
                        {{ row.toll ? '是' : '否' }}
                    </template>
                </el-table-column> -->
                <el-table-column prop="price" label="单价">
                    <template slot-scope="{ row }">
                        {{ row.toll ? row.price : "-" }} </template>
                </el-table-column>
                <el-table-column prop="mobile" label="单次最大办理时长">
                    <template slot-scope="{ row }">
                        {{ (row.unit == 2 ? "-" : row.integerVal + unitTxt(row.unit)) }} </template>
                </el-table-column>
                <el-table-column width="320" prop="begin" label="办理时间">
                    <template slot-scope="{ row }">
                        {{ row.effective }}~{{ row.expiration }}
                    </template>
                </el-table-column>
                <el-table-column prop="status" label="用户状态">
                    <template slot-scope="{ row }">
                        {{ row.status ? '启用' : '禁用' }}
                    </template>
                </el-table-column>
                <el-table-column prop="operation" label="操作">
                    <template slot-scope="{ row }">
                        <el-button type="text" size="small" @click="edit(row)">编辑</el-button>
                        <el-button type="text" size="small" @click="changeStaut(row.id, row.status == 1 ? 0 : 1)">
                            {{ row.status == 1 ? "禁用" : "启用" }}</el-button>
                        <el-button type="text" size="small" @click="del(row.id)">删除</el-button>
                    </template>
                </el-table-column>
            </template>
        </customTable>

        <el-dialog :visible.sync="showformData" width="40%" title="编辑白名单">
            <el-form label-position="right" :model="formData">
                <el-form-item label="用户手机号:" label-width="200px">
                    <el-input v-model="formData.mobile" autocomplete="off" style="width: 70%">
                    </el-input>
                </el-form-item>

                <el-form-item label="月租类型:" label-width="200px">
                    <el-select @change="YDGUserTypesChange" v-model="selectType" value-key="id" filterable remote
                        clearable="" reserve-keyword placeholder="请输入关键词" :remote-method="loadYDGUserTypes"
                        style="width: 70%">
                        <el-option v-for="item in YDGUserTypes" :key="item.id" :label="item.typeName" :value="item">
                        </el-option>
                    </el-select>
                </el-form-item>
                <el-form-item label="办理日期:" label-width="200px" prop="effective">
                    <custom-date-time ref="custom_effective_expiration" style="width: 70% !important;" v-model="formData"
                        beginKey="effective" endKey="expiration"></custom-date-time>
                </el-form-item>
                <el-form-item label="价格单位:" label-width="200px">
                    <el-select disabled v-model="formData.unit" placeholder="请选择" style="width: 70%">
                        <el-option v-for="item in unitType" :key="item.val" :label="item.txt" :value="item.val">
                        </el-option>
                    </el-select>
                </el-form-item>
                <!-- <el-form-item label="是否收费:" label-width="200px">
                    <el-switch v-model="formData.toll">
                    </el-switch>
                </el-form-item> -->
                <el-form-item label="单价:" label-width="200px">
                    <el-input type="number" v-model="formData.price" autocomplete="off" style="width: 70%">
                    </el-input>
                    <span>
                        元
                    </span>
                </el-form-item>
                <el-form-item v-show="formData.unit <= 1 || formData.unit == 3" label="单次最大办理时长:" label-width="200px">
                    <el-input v-model.number="formData.integerVal" autocomplete="off" style="width: 70%"></el-input>
                    <span>
                        {{ formData.unit == 0 ? "天" : "月" }}
                    </span>
                </el-form-item>
                <el-form-item v-show="formData.unit == 2" label="固定日期" label-width="200px">
                    <custom-date-time ref="custombeginEnd" style="width: 70% !important;" v-model="formData"
                        beginKey="begin" endKey="end"></custom-date-time>
                </el-form-item>

            </el-form>
            <span slot="footer" class="dialog-footer">
                <el-button type="primary" @click="save()">确认</el-button>
                <el-button @click="showformData = false">取消</el-button>
            </span>
        </el-dialog>
    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import {
    getWhiteList,
    saveWhiteUser,
    delWhiteUser,
    changeWhiteUserStauts,
    getYDGUserTypes
} from "@/api/yidifangCompany";

import { mapGetters } from "vuex";

export default {
    components: {
        customTable,
        customDateTime,
        customLayout
    },
    mounted: function () {
        getYDGUserTypes(this.searchydguserType).then(res => {
            this.YDGUserTypes = res.d.data.data
            this.allwhiteYDGUserTypes=res.d.data.data
        })
    },

    data() {
        return {
            searchData: {
                mobile: null
            },
            formData: {
                mobile: null,
                unit: 0,
                toll: true,
                price: null,
                integerVal: null,
                begin: null,
                end: null,
                type: null,
                effective: null,
                expiration: null
            },
            unitType: [{
                txt: "天",
                val: 0
            }, {
                txt: "月",
                val: 1
            }, {
                txt: "固定日期",
                val: 2
            }, {
                txt: "打包价",
                val: 3
            }],
            showformData: false,
            YDGUserTypes: [],
            allwhiteYDGUserTypes:[],
            selectType: null,
            searchydguserType: { white: true, pageIndex: 1, pageSize: 10, typeName: null, status: 1 }

        };
    },
    computed: {
        ...mapGetters(["mallId"]),
        uploadUrl() {
            return process.env.VUE_APP_CustomV3 + "/YiDiGangMp/importWhiteUser?mallID=" + this.mallId;
        }
    },
    methods: {
        edit(row) {
            this.showformData = true
            if (row) {
                this.formData = row
                getYDGUserTypes({ ...this.searchydguserType, id: this.formData.type }).then(res => {
                    this.YDGUserTypes = res.d.data.data
                    if (this.formData.type) {
                        this.selectType = this.YDGUserTypes[0]
                    }
                })
                setTimeout(() => {
                    this.$refs.custom_effective_expiration.setVal([this.formData.effective, this.formData.expiration])
                }, 30);
            } else {
                this.formData = {
                    mobile: null,
                    unit: 0,
                    toll: true,
                    price: null,
                    integerVal: null,
                    begin: null,
                    end: null,
                    type: null,
                    effective: null,
                    expiration: null
                }
                this.selectType = null
            }
        },
        del(id) {
            this.$confirm("确定删除白名单吗?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            })
                .then(() => {
                    delWhiteUser({ id: id }).then(res => {
                        if (res.d.data) {
                            this.$message.success("删除成功")
                            this.$refs.customTab.getList();
                        }
                    })
                })
                .catch(() => { });
        },
        save() {
            saveWhiteUser(this.formData).then(res => {
                if (res.m == 1 && res.d.data) {
                    this.$message.success("保存成功")
                    this.$refs.customTab.getList();
                    this.showformData = false
                } else {
                    this.$message.error(res.d.msg)
                }
            })
        },
        queryList: getWhiteList,
        unitTxt(val) {
            let temp = this.unitType.filter(x => x.val == val);
            if (temp.length > 0) {
                return temp[0].txt
            }
        },
        changeStaut(id, status) {
            changeWhiteUserStauts({ id: id, status: status }).then(res => {
                if (res.d.data) {
                    this.$refs.customTab.getList();
                }
            })
        },
        uploadFile(res, file, fileList) {
            if (res.m==1&&res.d.bizCode==1) {
                this.$message.success("导入成功");
                this.$refs.customTab.getList();
            } else {
                this.$message.error(res.d.msg);
            }
        },
        loadYDGUserTypes(query) {
            this.searchydguserType.typeName = query
            getYDGUserTypes(this.searchydguserType).then(res => {
                this.YDGUserTypes = res.d.data.data
            })
        },
        YDGUserTypesChange(val) {
            this.formData.unit = val.unit
            this.formData.price = val.price
            this.formData.integerVal = val.integerVal
            this.formData.effective = val.effective
            this.formData.expiration = val.expiration
            this.$refs.custom_effective_expiration.setVal([val.effective, val.expiration])
            this.formData.type = val.id
            if (val.unit == 2) {
                this.formData.begin = val.begin
                this.formData.end = val.end
                setTimeout(() => {
                    this.$refs.custombeginEnd.setVal([val.begin, val.end])
                }, 50);
            }
        },
        typeTxt(type_id){
          let temp= this.allwhiteYDGUserTypes.find(x=>x.id===type_id)
          if(temp){
            return temp.typeName
          }
          return "";

        }
    }
};

</script>
<style scoped>
.upload-demo {
    display: inline-block;
    margin: 0 10px;
}
</style>
