车场.net 6版本

## 项目模块说明

### Mc.Park.ThirdParty - 第三方车场对接层

该模块是停车系统对接所有第三方车场厂商的核心层，包含170+个Service实现文件，覆盖100+个车场厂商。

**核心能力：**
- 查询停车费（GetParkingPaymentInfo）
- 支付停车费（PayParkingFee）
- 查询空余车位数（GetFreeSpaceNum）
- 模糊找车（GetCarLocInfoList）
- 车位预定（BookCarPlace）
- 车场流量查询（GetTraffic）

**架构模式：** 接口(IParkService) + 基类(BaseParkService) + 各厂商实现

**知识库和Skill文档：** 见 `.joycode/skills/third-party-parking/`