<template>
    <div>
        <el-upload class="avatar-uploader" action="#" :show-file-list="false" :before-upload="beforeUpload"
            :http-request="handleiconSuccess">
            <template v-if="value">
                <div style="display: flex;align-items: flex-end;">
                    <img :src="value" class="image">
                    <el-button type="primary" @click.stop="delImage">删除</el-button>
                </div>

            </template>
            <template v-else>
                <div>
                    <div class="upload">
                        <div class="image">
                            <!-- <i class="el-icon-plus"></i> -->
                            <el-icon class="avatar-uploader-icon">
                                <Plus />
                            </el-icon>
                        </div>

                    </div>
                    <slot></slot>
                </div>

            </template>
        </el-upload>
    </div>
</template>
<script>
import { uploadSuccess } from "@/utils/img";
import { Plus } from '@element-plus/icons-vue'
const foreM = 1024 * 1024 * 4; //4M
const $imageType = ['image/png', 'image/jpg', 'image/jpeg']
export default {
    data() {
        return {
        }
    },
    props: {
        value: {
            type: String,
            default: ''
        }
    },
    methods: {
        beforeUpload(file) {
            if (file.size > foreM) {
                this.$message.error('图片大小不能超过4M')
                return false
            }
            if (!$imageType.includes(file.type)) {
                this.$message.error('图片格式不正确')
                return false
            }
            return true
        },
        delImage() {
            this.$emit("update:value", '');
        },
        async handleiconSuccess(file) {
            try {
                let res = await uploadSuccess(file, { size: 4 });
                this.$emit("update:value", res.prev);
                return true;
            } catch (err) {
                this.$message({ message: err, type: "warning" });
            }
        },
    }
}
</script>
<style lang="scss" scoped>
.upload {
    display: flex;
    align-items: flex-end;
}

.image {
    width: 100px;
    height: 100px;
    display: flex;
    align-items: center;
    justify-content: center;
    border: 1px #dcdfe6 dashed;
    margin-right: 20px;
    color: #8c939d;
}

.avatar-uploader .el-upload {
    border: 1px dashed #d9d9d9;
    border-radius: 6px;
    cursor: pointer;
    position: relative;
    overflow: hidden;
}

.avatar-uploader .el-upload:hover {
    border-color: #409EFF;
}

.avatar-uploader-icon {
    font-size: 28px;
    color: #8c939d;
    width: 100px;
    height: 100px;
    line-height: 178px;
    text-align: center;
    border: 1px #dcdfe6 dashed;
}
</style>