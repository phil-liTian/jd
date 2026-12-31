<template>
    <customLayout>
        <el-form class="form" ref="form" :model="form" label-width="200px" size="large">
            <el-row>
                <el-col :span="10">
                    <el-form-item label="商场" prop="MallID"
                        :rules="{ required: true, message: '请选择商场', trigger: 'blur' }">
                        <!-- <el-select style="width: 100%" v-model="form.MallID" placeholder="请选择" clearable filterable>
                            <el-option v-for="item in mallList" :key="item.MallID"
                                :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID">
                            </el-option>
                        </el-select> -->
                        <mall-select v-model="form.MallID"></mall-select>
                    </el-form-item>
                </el-col>

            </el-row>
            <el-row>
                <el-col :span="10">
                    <el-form-item label="查询类型" prop="QueryType"
                        :rules="{ required: true, message: '请输入接口名称', trigger: 'blur' }">
                        <el-select style="width: 100%" v-model="form.QueryType" placeholder="请选择" clearable filterable>
                            <el-option label="手机号" :value="0"></el-option>
                            <el-option label="会员卡号" :value="1"></el-option>
                        </el-select>
                    </el-form-item>
                </el-col>
            </el-row>
            <el-row>
                <el-col :span="10">
                    <el-form-item label="查询信息" prop="ValueArgs">
                        <el-input v-model="form.Query" clearable></el-input>
                    </el-form-item>
                </el-col>

            </el-row>
            <el-form-item>
                <el-button type="primary" @click="onSubmit">调用</el-button>
            </el-form-item>
            <el-row>
                <el-col :span="18">
                    <el-form-item label-width="5px" label="" prop="ValueArgs">
                        <div class="code">
                            <!-- <CustomCode language="json" v-show="response.d.Code == 1" :code="response.d.Json">
                            </CustomCode> -->
                            <codeFormatter v-show="response.d.Code == 1" :code="response.d.Json">
                            </codeFormatter>
                            <div style="color: red;">{{ response.d.Message }}</div>
                        </div>
                    </el-form-item>
                </el-col>
            </el-row>
        </el-form>
    </customLayout>
</template>

<script>

import { QueryUser } from "@/api/interface"
import { GetMallList } from "@/api/customtools";
import customLayout from "@/components/customLayout";
import CustomCode from "@/components/code";
import MallSelect from "@/components/mallSelect";
import codeFormatter from "@/components/code/codeFormatter";

export default {
    components: {
        customLayout,
        CustomCode,
        codeFormatter,
        MallSelect
    },
    data() {
        return {
            codeKey: '',
            html: "",
            form: {
                MallID: null,
                Query: null,
                QueryType: 1
            },
            mallList: [],
            response: {
                "m": 1,
                "d": {
                    "Message": null,
                    "Code": 0,
                    "Json": ""
                },
                "e": ""
            },
            fieldDescription: [
                {
                    field: "CardNo",
                    type: "String",
                    description: "会员卡卡号"
                },
                {
                    field: "DisplayCardNo",
                    type: "String",
                    description: "用于显示的会员卡号"
                },
                {
                    field: "VipGrade",
                    type: "String",
                    description: "会员卡等级"
                },
                {
                    field: "VipGradeName",
                    type: "String",
                    description: "会员卡等级名称"
                },
                {
                    field: "UserName",
                    type: "String",
                    description: "姓名"
                },
                {
                    field: "IDCard",
                    type: "String",
                    description: "证件号码"
                },
                {
                    field: "Mobile",
                    type: "String",
                    description: "手机号"
                },
                {
                    field: "ApplyTime",
                    type: "DateTime",
                    description: "开卡时间"
                },
                {
                    field: "Gender",
                    type: "String",
                    description: "性别(1男2女性)"
                },
                {
                    field: "Birthday",
                    type: "DateTime",
                    description: "生日"
                },
                {
                    field: "Email",
                    type: "String",
                    description: "邮箱"
                },
                {
                    field: "Addresse",
                    type: "String",
                    description: "居住地址"
                },
                {
                    field: "Bonus",
                    type: "Double",
                    description: "拥有积分"
                },
                {
                    field: "CarNo",
                    type: "String",
                    description: "车牌号"
                },
                {
                    field: "Password",
                    type: "String",
                    description: "CRM会员卡密码"
                },
                {
                    field: "IsEnable",
                    type: "bool",
                    description: "状态(启用/禁用)"
                },
                {
                    field: "Other",
                    type: "String",
                    description: "自定义字段"
                }
            ]
        };
    },
    mounted() {
        GetMallList({}).then(response => {
            if (response.m == 1) {
                this.mallList = response.d;
            }
        });
    },
    methods: {
        onSubmit() {
            this.$refs["form"].validate(valid => {
                if (valid) {
                    QueryUser(this.form).then(res => {
                        let d = res.d.Json.split("\n")
                        for (let i in d) {
                            let item = d[i]
                            let field = this.fieldDescription.find(x => item.indexOf(`"${x.field}"`) != -1)
                            if (field) {
                                item += `//${field.type},${field.description}`;
                            }
                            d[i] = item
                        }
                        res.d.Json = d.join("\n")
                        this.response = res
                    })

                }
            });
        }
    },
    watch: {
    }
};
</script>

<style>
.form {
    margin-top: 10px;
}

.action {
    margin-top: 3px;
}

.action i {
    font-size: 25px;
    margin-bottom: 15px;
    color: #606266;
    transition: color .15s linear;
}

.code {
    margin-left: 10%;
    max-height: 700px;
    overflow-y: scroll;
}

.table {
    width: 100%;
    border-collapse: collapse;
    /* 合并边框 */
}

/* 设置表头样式 */
.table th {
    background-color: #f2f2f2;
    color: black;
    text-align: left;
    border: 1px solid #ddd;
}

/* 设置表格单元格样式 */
.table td {
    border: 1px solid #ddd;
}

/* 奇数行的背景色 */
.table tr:nth-child(odd) {
    background-color: #f9f9f9;
}

/* 偶数行的背景色 */
.table tr:nth-child(even) {
    background-color: #ffffff;
}

/* 鼠标悬停时的背景色 */
.table tr:hover {
    background-color: #f1f1f1;
}

.table tr td code {
    padding: 2px 4px;
    font-size: 90%;
    color: #c7254e;
    white-space: nowrap;
    background-color: #f9f2f4;
}

.el-form-item__content {
    line-height: 29px;
}
</style>