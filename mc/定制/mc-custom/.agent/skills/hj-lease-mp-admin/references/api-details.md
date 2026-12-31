# 荟聚物品租借 MP后台接口详细说明

## 1. 物品配置接口

### 1.1 查询租借物品列表
- **接口**: `POST /HJLease/GetLeaseItemList`
- **权限**: HJ_LEASE_LIST
- **Request**:
```java
class GetLeaseItemListRequest extends BasePageRequest {
    private String title;      // 物品名称(模糊查询)
    private Integer status;    // 物品状态: 1=上架, 2=下架
    private Integer pageIndex; // 页码
    private Integer pageSize;  // 每页条数
}
```
- **Response**:
```java
class GetLeaseItemResponse {
    private Long id;
    private Integer deviceType;      // 物品类型: 1=车, 2=雨伞, 3=轮椅, 4=柜子, 5=纸巾机
    private String title;            // 标题
    private String image;            // 图片
    private String itemDes;          // 物品介绍
    private Integer returnType;      // 租借方式: 0=无需归还, 1=需要归还
    private Integer billingType;     // 计费方式: 0=免费, 1=收费
    private Integer status;          // 状态: 1=上架, 2=下架
    private LocalDateTime createTime;
    private LocalDateTime updateTime;
}
```

### 1.2 获取物品详情
- **接口**: `POST /HJLease/GetLeaseItemDetail`
- **权限**: HJ_LEASE_LIST
- **Request**:
```java
class IdRequest {
    private Long id;       // 物品ID
    private Long mallID;   // 商场ID
}
```
- **Response**: GetLeaseItemDetailResponse (包含完整物品信息及会员卡配置)

### 1.3 修改物品状态
- **接口**: `POST /HJLease/ChangeLeaseItemStatus`
- **权限**: HJ_LEASE_ITEM
- **Request**:
```java
class UpdateLeaseItemStatusRequest {
    private Long id;       // 物品ID
    private Long mallID;   // 商场ID
    private Integer status; // 状态: 1=上架, 2=下架, -1=删除
}
```

### 1.4 保存/更新物品
- **接口**: `POST /HJLease/UpdateLeaseItem`
- **权限**: HJ_LEASE_ITEM
- **Request**: UpdateLeaseItemRequest (完整物品信息)
- **重要约束**:
  - 每种deviceType只能存在一个物品
  - 上架前必须完善所有必填字段

---

## 2. 订单管理接口

### 2.1 获取租借订单列表
- **接口**: `POST /HJLease/GetLeaseOrderList`
- **权限**: HJ_LEASE_ITEM_ORDER
- **Request**:
```java
class GetLeaseOrderListRequest extends BasePageRequest {
    private String itemTitle;        // 物品名称
    private Integer deviceType;      // 设备类型
    private Integer orderStatus;     // 订单状态
    private String deviceNo;         // 设备编号
    private String orderNo;          // 订单编号
    private String mobile;           // 手机号
    private LocalDateTime timeStart; // 租借开始时间
    private LocalDateTime timeEnd;   // 租借结束时间
}
```

### 2.2 管理员操作遗失
- **接口**: `POST /HJLease/LossByAdmin`
- **权限**: HJ_LEASE_ITEM_ORDER_LOSS
- **条件**: 订单状态必须是"已出借，待归还"(status=6)
- **Request**: IdRequest (订单ID和商场ID)

### 2.3 管理员操作归还
- **接口**: `POST /HJLease/RemandByAdmin`
- **权限**: HJ_LEASE_ITEM_ORDER_REMAND
- **条件**: 订单状态必须是"待出借"/"已出借待归还"/"已归还待支付使用费"
- **Request**:
```java
class RemandByAdminRequest extends IdRequest {
    private LocalDateTime endTime; // 归还时间
}
```
- **处理逻辑**:
  - 待出借/已出借待归还: 直接结单
  - 已归还待支付: 计算使用费，等待用户支付

### 2.4 导出订单
- **接口**: `GET /HJLease/ExportLeaseOrderList`
- **权限**: HJ_LEASE_ITEM_ORDER_EXPORT
- **返回**: Excel文件下载

### 2.5 获取订单日志
- **接口**: `POST /HJLease/GetLeaseOrderLogs`
- **权限**: HJ_LEASE_ITEM_ORDER
- **Request**: IdRequest

---

## 3. 权限说明

| 权限标识 | 说明 |
|---------|------|
| HJ_LEASE_LIST | 租借物品列表/详情查看 |
| HJ_LEASE_ITEM | 物品状态修改/物品保存 |
| HJ_LEASE_ITEM_ORDER | 订单列表/订单详情/订单日志 |
| HJ_LEASE_ITEM_ORDER_LOSS | 管理员操作遗失 |
| HJ_LEASE_ITEM_ORDER_REMAND | 管理员操作归还 |
| HJ_LEASE_ITEM_ORDER_EXPORT | 订单导出 |

---

## 4. 订单状态流转

```
[待支付押金] ──支付押金──> [待出借] ──出借──> [已出借待归还]
                                              │
                            ┌─────────────────┼─────────────────┐
                            │                 │                 │
                        用户归还         管理员遗失       超时未还
                            │                 │                 │
                            ▼                 ▼                 ▼
                    [已归还待支付]    [遗失]           [交易关闭]
                            │
                        支付使用费
                            │
                            ▼
                    [交易完成] ──退押金──> [押金退款中] ──> [交易完成]
```

---

## 5. 核心业务逻辑

### 5.1 押金退还
- 仅"需要归还"类型的订单会退还押金
- 退款原路返回，1-7个工作日到账

### 5.2 使用费退还
- "无需归还"订单结单时退还已支付的使用费
- 会员权益(抵扣次数)和积分会自动回滚

### 5.3 物品类型限制
- 每种deviceType只能存在一个有效物品
- 上架新物品前需先下架原有物品