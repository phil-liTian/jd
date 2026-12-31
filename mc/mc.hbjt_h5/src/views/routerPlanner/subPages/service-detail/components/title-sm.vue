<template>
    <div :class="{ border: border }">
        <div class="title">
            {{ title }}
        </div>
        <div class="sub-title" v-if="subTitle">
            {{ subTitle }}
        </div>
    </div>

</template>
<script setup>
defineOptions({
    name: 'title-sm'
});

defineProps({
    title: {
        type: String,
        default: ''
    },
    subTitle: {
        type: String,
        default: ''
    },
    border: {
        type: Boolean,
        default: false
    }
});
</script>

<style lang="less" scoped>
.border {
    padding-bottom: 24px;
    border-bottom: 1px solid #E4E4E6;
}

.title {
    font-size: 30px;
    color: #191919;
    font-weight: 600;
    margin-bottom: 16px;
}

.sub-title {
    font-size: 22px;
    color: #6B6B6B;
    text-align: justify;
    font-weight: 400;
}
</style>