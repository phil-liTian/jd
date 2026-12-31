interface SiteData {
  ID: number;
  Name: string;
  SiteID: number;
}

export class SiteDataManager {
  private list: SiteData[];
  private siteIdMap: Map<number, SiteData[]>;

  constructor(initialData: SiteData[] = []) {
    this.list = initialData;
    this.siteIdMap = new Map<number, SiteData[]>();
    this.buildSiteIdMap();
  }

  /**
   * 构建站点ID映射缓存
   * 当数据量较大时（如3000+元素），Map结构比数组过滤性能更优
   */
  private buildSiteIdMap(): void {
    // 清空现有映射
    this.siteIdMap.clear();

    // 遍历列表构建Map
    for (const item of this.list) {
      const siteId = item.SiteID;
      if (!this.siteIdMap.has(siteId)) {
        this.siteIdMap.set(siteId, []);
      }
      this.siteIdMap.get(siteId)!.push(item);
    }
  }

  /**
   * 根据siteId获取对应的一维数组
   * @param siteId - 可以是单个数字或数字数组
   * @returns 返回对应siteId的一维数组
   */
  private getSiteIds(siteId: number | number[]): number[] {
    // 如果输入是单个数字，转换为数组
    return Array.isArray(siteId) ? siteId : [siteId];
  }

  /**
   * 根据siteId过滤列表数据
   * @param siteId - 可以是单个数字或数字数组
   * @returns 返回过滤后的列表数据
   */
  public filterBySiteId(siteId: number | number[]): SiteData[] {
    const siteIds = this.getSiteIds(siteId);

    // 使用Map缓存提升性能，避免每次遍历整个数组
    const result: SiteData[] = [];

    for (const id of siteIds) {
      const items = this.siteIdMap.get(id);
      if (items) {
        result.push(...items);
      }
    }

    return result;
  }

  /**
   * 获取指定站点ID的所有数据
   * @param siteId - 站点ID
   * @returns 返回该站点ID对应的所有数据
   */
  public getDataBySiteId(siteId: number): SiteData[] {
    return this.siteIdMap.get(siteId) || [];
  }

  /**
   * 重新构建缓存（当list数据发生变化时调用）
   */
  public rebuildCache(): void {
    this.buildSiteIdMap();
  }

  /**
   * 获取所有可用的站点ID
   * @returns 返回所有唯一的站点ID数组
   */
  public getAllSiteIds(): number[] {
    return Array.from(this.siteIdMap.keys());
  }

  /**
   * 更新数据列表
   * @param newData - 新的数据列表
   */
  public updateData(newData: SiteData[]): void {
    this.list = newData;
    this.rebuildCache();
  }

  /**
   * 添加新的数据项
   * @param item - 要添加的数据项
   */
  public addItem(item: SiteData): void {
    this.list.push(item);
    this.rebuildCache();
  }

  /**
   * 获取当前数据列表
   * @returns 当前所有数据
   */
  public getAllData(): SiteData[] {
    return [...this.list];
  }
}
