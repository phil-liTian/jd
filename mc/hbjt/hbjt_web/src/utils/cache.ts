export default {
  /**
   * 设置项目
   * @param name
   * @param value
   */
  setItem(name: string, value: any) {
    try {
      const str = typeof value === 'string' ? value : JSON.stringify(value);
      localStorage.setItem(name, str);
    } catch (e) {
      console.error(e);
    }
  },

  /**
   * 获取值
   * @param name
   */
  getItem(name: string) {
    return localStorage.getItem(name);
  },
  /**
   * 移除值
   * @param name
   */
  removeItem(name: any) {
    if (!name) {
      return;
    }
    if (typeof name === 'string') {
      localStorage.removeItem(name);
    } else if (Array.isArray(name)) {
      name.forEach((o) => {
        localStorage.removeItem(o);
      });
    } else {
      console.error('不支持的key类型:', name);
    }
  },

  /**
   * 清空
   */
  clearAll() {
    localStorage.clear();
  },

  /**
   * 是否包含
   * @param key
   */
  hasItem(key: string) {
    return !!localStorage.getItem(key);
  },

  /**
   * 给集合中追加值
   */
  appendList(key: string, name: string, value: any) {
    const item = JSON.parse(localStorage.getItem(key) || '{}');
    item[name] = value;
    localStorage.setItem(key, JSON.stringify(item));
  },

  /**
   * 获取集合列表
   * @param key
   * @param name
   */
  getListItem(key: string, name: string) {
    const item = JSON.parse(localStorage.getItem(key) || '{}');
    return item[name];
  },
};
