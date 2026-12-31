<template>
    <div class="app-container" v-loading="loading">
        <div class="mg-box" v-if="!loading">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>
            <div class="mg-con-box">
                <el-form :model="formData" label-width="200px" ref="formData">
                    <el-form-item label="推荐位标题：" prop="RecommendCircleTitle" class="wd-700"
                        :rules="[{ required: true, message: '请填写推荐位标题', trigger: 'blur' }]">
                        <el-input v-model="formData.RecommendCircleTitle"></el-input>
                    </el-form-item>
                    <el-form-item label="塘推荐位：">
                        <el-button type="primary" @click="addCircles(3)"
                            v-if="formData.RecommendCircle.length < 3">添加</el-button>
                        <el-button type="primary" @click="addCircles(3)" v-else disabled>添加</el-button>
                    </el-form-item>
                    <el-form-item label="" prop="RecommendCircle"
                        :rules="[{ validator: validateArticleRecommendCircle, trigger: 'change' }]">
                        <el-table :data="formData.RecommendCircle">
                            <el-table-column label="序号" type="index">
                                <template slot-scope="{ $index }">
                                    {{ $index + 1 }}
                                </template>
                            </el-table-column>
                            <el-table-column label="推荐类型" prop="Type">
                                <template slot-scope="{row }">
                                    {{ typeData[row.Type] }}
                                </template>
                            </el-table-column>
                            <el-table-column label="塘ID" prop="CircleNo"></el-table-column>
                            <el-table-column label="塘名称" prop="CircleName"></el-table-column>
                            <el-table-column label="顺序">
                                <template slot-scope="{ $index }">
                                    <el-button type="primary" icon="el-icon-top" circle :disabled="$index == 0"
                                        @click="moveUpFuncItem($index, formData.RecommendCircle)"></el-button>
                                    <el-button type="primary" icon="el-icon-bottom" circle
                                        :disabled="$index == formData.RecommendCircle.length - 1"
                                        @click="moveDownFuncItem($index, formData.RecommendCircle)"></el-button>
                                </template>
                            </el-table-column>
                            <el-table-column label="操作">
                                <template slot-scope="{ row, $index }">
                                    <el-button type="text" size="small" @click="editCircles(row, $index)"
                                        v-if="row.Type == 3">编辑
                                    </el-button>
                                    <el-button type="text" size="small"
                                        @click="formData.RecommendCircle.splice($index, 1)"
                                        v-if="row.Type == 3">删除</el-button>
                                </template>
                            </el-table-column>
                        </el-table>
                    </el-form-item>
                    <el-form-item label="红塘榜标题：" prop="RedCircleListTitle" class="wd-700"
                        :rules="[{ required: true, message: '请填写红塘榜标题', trigger: 'blur' }]">
                        <el-input v-model="formData.RedCircleListTitle"></el-input>
                    </el-form-item>
                    <el-form-item label="白塘榜标题：" prop="WhiteCircleListTitle" class="wd-700"
                        :rules="[{ required: true, message: '请填写白塘榜标题', trigger: 'blur' }]">
                        <el-input v-model="formData.WhiteCircleListTitle"></el-input>
                    </el-form-item>
                    <el-form-item label="人工推荐：" prop="HasManualCircleList">
                        <el-switch v-model="formData.HasManualCircleList"></el-switch>
                    </el-form-item>
                    <el-form-item label="人工推荐塘：" v-if="formData.HasManualCircleList">
                        <el-button type="primary" @click="addCircles()"
                            v-if="formData.ManualCircleList.length < 6">添加</el-button>
                        <el-button type="primary" @click="addCircles()" v-else disabled>添加</el-button>
                    </el-form-item>
                    <el-form-item label="" prop="ManualCircleList" v-if="formData.HasManualCircleList"
                        :rules="[{ validator: validateArticleManualCircleList, trigger: 'change' }]">
                        <el-table :data="formData.ManualCircleList">
                            <el-table-column label="序号" type="index">
                                <template slot-scope="{ $index }">
                                    {{ $index + 1 }}
                                </template>
                            </el-table-column>
                            <el-table-column label="推荐类型" prop="Type">
                                <template slot-scope="{row }">
                                    {{ typeData[row.Type] }}
                                </template>
                            </el-table-column>
                            <el-table-column label="塘ID" prop="CircleNo"></el-table-column>
                            <el-table-column label="塘名称" prop="CircleName"></el-table-column>
                            <el-table-column label="顺序">
                                <template slot-scope="{ $index }">
                                    <el-button type="primary" icon="el-icon-top" circle :disabled="$index == 0"
                                        @click="moveUpFuncItem($index, formData.ManualCircleList)"></el-button>
                                    <el-button type="primary" icon="el-icon-bottom" circle
                                        :disabled="$index == formData.ManualCircleList.length - 1"
                                        @click="moveDownFuncItem($index, formData.ManualCircleList)"></el-button>
                                </template>
                            </el-table-column>
                            <el-table-column label="操作">
                                <template slot-scope="{ row, $index }">
                                    <el-button type="text" size="small" @click="editCircles(row, $index)">编辑
                                    </el-button>
                                    <el-button type="text" size="small"
                                        @click="formData.ManualCircleList.splice($index, 1)">删除</el-button>
                                </template>
                            </el-table-column>
                        </el-table>
                    </el-form-item>
                    <el-form-item style="margin-top: 20px">
                        <el-button type="primary" @click="submitForm()">保存</el-button>
                        <el-button @click="getConfig()">取消</el-button>
                    </el-form-item>
                </el-form>
            </div>
            <el-dialog :visible.sync="dialogVisible" :title="editItemData.dialogTile" v-if="dialogVisible">
                <el-form :model="editItemData" label-position="right" label-width="180px" ref="editItemData">
                    <el-form-item label="推荐类型：" prop="Type" style="width: 85%"
                        :rules="[{ required: true, message: '请选择推荐类型', trigger: 'blur' }]" v-if="editItemData.Type != 3">
                        <el-select v-model="editItemData.Type" filterable>
                            <el-option label="红塘榜" :value="4">
                            </el-option>
                            <el-option label="白塘榜" :value="5">
                            </el-option>
                        </el-select>
                    </el-form-item>
                    <el-form-item label="塘：" prop="CircleId" style="width: 85%"
                        :rules="[{ required: true, message: '请选择塘', trigger: 'blur' }]">
                        <el-select v-model="editItemData.CircleId" filterable remote reserve-keyword
                            placeholder="请输入塘Id或者塘名称" :remote-method="getSelectCircle" :loading="selectloading"
                            @change="changeCircle">
                            <el-option v-for="item in circleData" :key="item.CircleId"
                                :label="`${item.CircleName}【${item.CircleNo}】`" :value="item.CircleId">
                            </el-option>
                        </el-select>
                    </el-form-item>
                    <el-form-item label="塘Id：" prop="CircleNo" style="width: 85%" v-if="editItemData.CircleId">
                        {{ editItemData.CircleNo }}
                    </el-form-item>
                    <el-form-item label="塘名称：" prop="Title" style="width: 85%" v-if="editItemData.CircleId">
                        {{ editItemData.CircleName }}
                    </el-form-item>
                    <el-form-item>
                        <el-button type="primary" size="small" @click="saveEdit()">保存</el-button>
                        <el-button size="small" @click="dialogVisible = false">取消</el-button>
                    </el-form-item>
                </el-form>
            </el-dialog>
        </div>
    </div>
</template>
<script>
import customSystem from "@/components/custom-system";
import customUpload from "@/components/customUpload";
import { mapGetters } from "vuex";
import { formatImgUrl } from "@/utils";
import { getConfig, getSelectCircle, updateRecommendCircles } from "@/api/community-api";

export default {
    components: {
        customSystem,
        customUpload
    },
    data() {
        return {
            formData: {
                ID: 0,
                RecommendCircle: [],
                RecommendCircleTitle: "",
                RedCircleListTitle: "",
                WhiteCircleListTitle: "",
                HasManualCircleList: false,
                ManualCircleList: []
            },
            editItemData: {},
            loading: false,
            dialogVisible: false,
            circleData: [],
            selectloading: false,
            typeData: {
                1: "大标签推荐",
                2: "小标签推荐",
                3: "人工推荐",
                4: "红塘榜",
                5: "白塘榜"
            },
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
        this.getConfig();
    },
    methods: {
        validateArticleRecommendCircle(rule, value, callback) {
            if (!value.some(function (item, index) { return item.Type == 3 })) {
                callback(new Error("塘推荐位缺少人工推荐"))
            }
            callback();
        },
        validateArticleManualCircleList(rule, value, callback) {
            if (!value || value.length < 6) {
                callback(new Error("各榜需要配置3个塘"))
            }
            if (value.filter(function (item, index) {
                return item.Type == 4
            }).length > 3) {
                callback(new Error("各榜最多可配3个塘"))
            } 
             if (value.filter(function (item, index) {
                return item.Type == 5
            }).length > 3) {
                callback(new Error("各榜最多可配3个塘"))
            }
            callback();
        },
        changeCircle(e) {
            if (e) {
                var circle = this.circleData.find(x => x.CircleId == e);
                this.editItemData.CircleId = circle.CircleId;
                this.editItemData.CircleName = circle.CircleName;
                this.editItemData.CircleNo = circle.CircleNo;
            } else {
                this.editItemData.CircleId = null;
                this.editItemData.CircleName = "";
                this.editItemData.CircleNo = "";
            }
        },
        moveUpFuncItem(index, data) {
            data[index] = data.splice(index - 1, 1, data[index])[0];
        },
        moveDownFuncItem(index, data) {
            data[index] = data.splice(index + 1, 1, data[index])[0];
        },
        addCircles(type) {
            this.editItemData = _.cloneDeep({
                CircleId: null,
                CircleNo: "",
                CircleName: "",
                Type: type || "",
                dialogTile: "新增推荐",
            });
            this.dialogVisible = true;
        },
        saveEdit() {
            this.$refs.editItemData.validate(async valid => {
                if (valid) {
                    var circle = { ...this.editItemData };
                    if (circle.Type == 3) {
                        var recommendCircle = this.formData.RecommendCircle || [];
                        if (typeof circle.index != 'undefined') {
                            recommendCircle[circle.index] = _.cloneDeep(circle)
                        } else {
                            if (recommendCircle.some(function (item, index) { return item.Type == 3 })) {
                                this.$message.error("塘推荐位人工仅限1条");
                                return
                            }
                            recommendCircle.push(circle);
                        }
                        this.formData.RecommendCircle = _.cloneDeep(recommendCircle);
                    } else if (circle.Type == 4 || circle.Type == 5) {
                        var manualCircleList = this.formData.ManualCircleList || [];
                        if (typeof circle.index != 'undefined') {
                            if (manualCircleList.filter(function (item, index) {
                                return item.Type == circle.Type &&
                                    index != circle.index
                            }).length >= 3) {
                                this.$message.error("各榜最多可配3个塘");
                                return
                            }
                            if (manualCircleList.some(function (item, index) {
                                return item.Type == circle.Type &&
                                    item.CircleId == circle.CircleId && index != circle.index
                            })) {
                                this.$message.error("各榜下已有该塘，请重新选择");
                                return
                            }
                            manualCircleList[circle.index] = _.cloneDeep(circle)
                        } else {
                            if (manualCircleList.filter(function (item, index) { return item.Type == circle.Type }).length >= 3) {
                                this.$message.error("各榜最多可配3个塘");
                                return
                            }
                            if (manualCircleList.some(function (item, index) {
                                return item.Type == circle.Type &&
                                    item.CircleId == circle.CircleId
                            })) {
                                this.$message.error("各榜下已有该塘，请重新选择");
                                return
                            }
                            manualCircleList.push(circle)
                        }
                        this.formData.ManualCircleList = _.cloneDeep(manualCircleList);
                    } else {
                        this.$message.error("参数异常");
                        return
                    }
                    this.dialogVisible = false;
                }
            });
        },
        editCircles(row, index) {
            debugger
            this.getSelectCircle(row.CircleNo)
            this.editItemData = _.cloneDeep({
                ...row,
                index: index,
                dialogTile: "编辑推荐",
            });
            this.dialogVisible = true;
        },
        getConfig() {
            this.loading = true;
            getConfig({ MallID: this.mallId }).then(res => {
                if (res.m == 1) {
                    if (res.d.bizCode == 1) {
                        if (res.d.data) {
                            res.d.data.RecommendCircle = res.d.data.RecommendCircle || [
                                {
                                    Type: 1,
                                    CircleId: 0,
                                    CircleName: "",
                                    CircleNo: ""
                                },
                                {
                                    Type: 2,
                                    CircleId: 0,
                                    CircleName: "",
                                    CircleNo: ""
                                }
                            ]
                            res.d.data.HasManualCircleList = res.d.data.HasManualCircleList || false,
                                res.d.data.ManualCircleList = res.d.data.HasManualCircleList ? res.d.data.ManualCircleList : []
                            this.formData = _.cloneDeep(res.d.data);
                        }
                        this.loading = false;
                    } else {
                        this.$message.error(res.d.msg);
                    }
                } else {
                    this.$message.error(res.m);
                }
            });
        },
        async submitForm() {
            this.$refs.formData.validate(async valid => {
                if (valid) {
                    updateRecommendCircles(this.formData).then(res => {
                        if (res.m == 1) {
                            if (res.d.bizCode == 1) {
                                this.$message.success("保存成功");
                                this.getConfig();
                            } else {
                                this.$message.error(res.d.msg);
                            }
                        } else {
                            this.$message.error(res.m);
                        }
                    });
                }
            });
        },
        getSelectCircle(keyword) {
            if (keyword) {
                this.selectloading = true
                getSelectCircle({ MallID: this.mallId, Keyword: keyword }).then(res => {
                    if (res.m == 1) {
                        if (res.d.bizCode == 1) {
                            if (res.d.data && res.d.data.data) {
                                this.circleData = _.cloneDeep(res.d.data.data);
                                console.log(this.circleData)
                            }
                        } else {
                            this.circleData = [];
                        }
                    } else {
                        this.circleData = [];
                    }
                    this.selectloading = false
                });
            } else {
                this.circleData = [];
            }
        }
    }
};
</script>
<style lang="scss" scoped>

</style>