declare module "types/global" {
  type BasePager = {
    // 当前页码
    pageNum?: number;
    // 每页显示
    pageSize?: number;
    // 总数
    total?: number;
  };
}
