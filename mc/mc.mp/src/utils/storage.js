export default {
    //存储
    set(key, value) {
        localStorage.setItem(key, JSON.stringify(value));
    },
    //取出数据
    get(key) {
        const res = localStorage.getItem(key);
        return res != 'undefined' ? JSON.parse(res) : '';
    },
    // 删除数据
    remove(key) {
        localStorage.removeItem(key);
    }
}