<template>
    <div class="box">{{ title }}</div>
</template>
<script>
export default {
    props: ['title']
}

</script>
<style scoped lang="scss">
.box {
    border-bottom: 1px solid #e4e7ed;
    font-size: 16px;
    font-weight: 600;
    padding: 15px;
    margin-bottom: 20px;
}
</style>